using Godot;

[GlobalClass]
public partial class TowerPlacementComponent : Node3D
{
    // Три сцены башен
    [Export]
    public PackedScene[] TowerScenes { get; set; }
        = new PackedScene[3];

    // Расстояние строительства от игрока
    [Export]
    public float BuildDistance { get; set; } = 4f;

    // Высота центра башни над землёй
    [Export]
    public float TowerHeight { get; set; } = 1f;

    // Радиус проверки свободного места
    [Export]
    public float CheckRadius { get; set; } = 0.75f;
	
    private CharacterBody3D _player;
    private MeshInstance3D _preview;

    private StandardMaterial3D _previewMaterial;

    private int _selectedTower = 0;
    private bool _isBuilding = false;
    private bool _canBuild = false;
    private bool _placeRequested = false;

    private Vector3 _buildPosition;

    public bool IsBuilding => _isBuilding;

    public override void _Ready()
    {
        //GD.Print("=== TOWER PLACEMENT READY ===");

    	_player = GetParent<CharacterBody3D>();

    	//GD.Print($"Player: {_player.Name}");

    	CreatePreview();

    	//GD.Print("=== CREATE PREVIEW FINISHED ===");
    }

    // Создаём визуальную модель призрака
    private void CreatePreview()
{
    _preview = new MeshInstance3D();

    _preview.Mesh = new CylinderMesh
    {
        TopRadius = 0.25f,
        BottomRadius = 0.75f,
        Height = 2f
    };

    _previewMaterial = new StandardMaterial3D
    {
        Transparency =
            BaseMaterial3D.TransparencyEnum.Alpha,

        AlbedoColor =
            new Color(0f, 1f, 0f, 0.4f)
    };

    _preview.MaterialOverride = _previewMaterial;

    // СНАЧАЛА добавляем объект в дерево сцены
    AddChild(_preview);

    // ПОТОМ работаем с его свойствами
    _preview.Visible = false;
	UpdatePreviewMesh();

	/*
	GD.Print("=== CREATE PREVIEW ===");

	GD.Print($"Preview существует: {_preview != null}");

	GD.Print($"Preview внутри дерева: {_preview.IsInsideTree()}");

	GD.Print($"Родитель: {_preview.GetParent()?.Name}");
	*/
}
    public override void _Input(InputEvent @event)
    {
        // Отмена строительства
        if (_isBuilding &&
            @event.IsActionPressed("ui_cancel"))
        {
            CancelBuilding();
            GetViewport().SetInputAsHandled();
            return;
        }

        // Начало строительства или подтверждение
        if (@event.IsActionPressed("build_tower"))
        {
            if (!_isBuilding)
                StartBuilding();
            else
                _placeRequested = true;

            GetViewport().SetInputAsHandled();
            return;
        }

        if (!_isBuilding)
            return;

        // Выбор типа башни
        if (@event.IsActionPressed("tower_1"))
            SelectTower(0);
        else if (@event.IsActionPressed("tower_2"))
            SelectTower(1);
        else if (@event.IsActionPressed("tower_3"))
            SelectTower(2);
    }

    // Начало режима строительства
    private void StartBuilding()
    {
        _isBuilding = true;
        _preview.Visible = true;

        GD.Print("Режим строительства включён");
    }

    // Выбор башни
    private void SelectTower(int index)
    {
        _selectedTower = index;

    	// Меняем модель призрака
    	UpdatePreviewMesh();

    	GD.Print($"Выбрана башня: {index + 1}");
    }

    // Обновляем место строительства
    public override void _PhysicsProcess(double delta)
    {
        if (!_isBuilding)
            return;

        UpdatePreview();

        if (_placeRequested)
        {
            _placeRequested = false;
            PlaceTower();
        }
    }
	private void UpdatePreviewMesh()
	{
    	switch (_selectedTower)
    	{
        	case 0:
            	// Обычная башня — цилиндр
            	_preview.Mesh = new CylinderMesh
            	{
                	TopRadius = 0.25f,
                	BottomRadius = 0.75f,
                	Height = 2f
            	};
            	break;

        	case 1:
            	// Взрывная башня — сфера
            	_preview.Mesh = new SphereMesh
            	{
                	Radius = 0.9f,
                	Height = 1.8f
            	};
            	break;

        	case 2:
            	// Замораживающая башня — куб
            	_preview.Mesh = new BoxMesh
            	{
                	Size = new Vector3(1.5f, 2f, 1.5f)
            	};
            	break;
    	}
	}

    private void UpdatePreview()
    {
		if (_preview == null ||
        !GodotObject.IsInstanceValid(_preview) ||
        !_preview.IsInsideTree())
    {
        GD.PrintErr("Призрак отсутствует в дереве сцены!");
        return;
    }
        // Направление взгляда игрока
        Vector3 forward = -_player.GlobalBasis.Z;

        // Строим на горизонтальной плоскости
        forward.Y = 0;
        forward = forward.Normalized();

        // Точка перед игроком
        Vector3 point =
            _player.GlobalPosition
            + forward * BuildDistance;

        // Луч вниз для поиска поверхности
        var ray = PhysicsRayQueryParameters3D.Create(
            point + Vector3.Up * 8f,
            point + Vector3.Down * 8f
        );

        // Ищем поверхность на первом слое
        ray.CollisionMask = 1;

        var result = GetWorld3D()
            .DirectSpaceState.IntersectRay(ray);

        // Если поверхности нет, строить нельзя
        if (result.Count == 0)
        {
            _canBuild = false;
            _preview.Visible = false;
            return;
        }

        // Разрешаем строительство только на полу
        if (result["collider"].AsGodotObject()
            is not CollisionObject3D ground
            || !ground.IsInGroup("BuildGround"))
        {
            _canBuild = false;
            _preview.Visible = false;
            return;
        }

        Vector3 groundPosition =
            result["position"].AsVector3();

        _buildPosition = groundPosition
            + Vector3.Up * TowerHeight;

        _preview.Visible = true;
        _preview.GlobalPosition = _buildPosition;

        // Проверяем свободное место
        _canBuild = CheckBuildPosition();

        // Зелёный — можно, красный — нельзя
        // Цвет зависит от выбранной башни
		Color towerColor = _selectedTower switch
		{
    	0 => new Color(0f, 1f, 0f, 0.4f),
    	1 => new Color(1f, 0.5f, 0f, 0.4f),
    	2 => new Color(0f, 0.6f, 1f, 0.4f),
    	_ => new Color(1f, 1f, 1f, 0.4f)
		};

		// Если строить нельзя — красный цвет
		_previewMaterial.AlbedoColor = _canBuild ? towerColor: new Color(1f, 0f, 0f, 0.4f);
    }

    private bool CheckBuildPosition()
    {
        // Проверяем сферу вокруг будущей башни
        var sphere = new SphereShape3D
        {
            Radius = CheckRadius
        };

        var query = new PhysicsShapeQueryParameters3D
        {
            Shape = sphere,

            Transform = new Transform3D(
                Basis.Identity,
                _buildPosition
            ),

            // Проверяем слои 1 и 2
            CollisionMask = 3,

            CollideWithBodies = true,
            CollideWithAreas = false
        };

        // Исключаем самого игрока
        query.Exclude = new Godot.Collections.Array<Rid>
        {
            _player.GetRid()
        };

        var results = GetWorld3D()
            .DirectSpaceState.IntersectShape(query, 32);

        // Если пересечений нет — место свободно
        return results.Count == 0;
    }

    private void PlaceTower()
    {
        if (!_canBuild)
        {
            GD.Print("Здесь нельзя построить башню!");
            return;
        }

        PackedScene scene = TowerScenes[_selectedTower];

        if (scene == null)
        {
            GD.PrintErr("Не назначена сцена башни!");
            return;
        }

        // Создаём настоящую башню
        Node3D tower = scene.Instantiate<Node3D>();

        GetTree().CurrentScene.AddChild(tower);

        tower.GlobalPosition = _buildPosition;

        GD.Print("Башня построена!");

        CancelBuilding();
    }

    public void CancelBuilding()
    {
        _isBuilding = false;
        _placeRequested = false;
        _canBuild = false;

        _preview.Visible = false;

        GD.Print("Режим строительства выключен");
    }

    public override void _ExitTree()
    {
        // Удаляем временную модель при удалении игрока
        if (GodotObject.IsInstanceValid(_preview))
            _preview.QueueFree();
    }
}
