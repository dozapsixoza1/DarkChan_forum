extends Node3D

var ui_layer: CanvasLayer
var status_label: Label
var camera: Camera3D

func _ready() -> void:
	_build_world()
	_build_ui()

func _mat(color: Color, metallic: float = 0.0, roughness: float = 0.7) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.metallic = metallic
	m.roughness = roughness
	return m

func _box(parent: Node3D, size: Vector3, pos: Vector3, material: Material, bevel: float = 0.0) -> MeshInstance3D:
	var mesh := BoxMesh.new()
	mesh.size = size
	var node := MeshInstance3D.new()
	node.mesh = mesh
	node.position = pos
	node.material_override = material
	parent.add_child(node)
	return node

func _cylinder(parent: Node3D, radius: float, height: float, pos: Vector3, material: Material) -> MeshInstance3D:
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	mesh.radial_segments = 24
	var node := MeshInstance3D.new()
	node.mesh = mesh
	node.position = pos
	node.material_override = material
	parent.add_child(node)
	return node

func _build_world() -> void:
	var dark := _mat(Color(0.035, 0.052, 0.075), 0.55)
	var wall := _mat(Color(0.085, 0.115, 0.15), 0.35)
	var steel := _mat(Color(0.20, 0.25, 0.30), 0.8, 0.32)
	var floor_mat := _mat(Color(0.10, 0.13, 0.16), 0.25)
	var orange := _mat(Color(1.0, 0.30, 0.075), 0.25)
	var glow := StandardMaterial3D.new()
	glow.albedo_color = Color(0.15, 0.72, 1.0)
	glow.emission_enabled = true
	glow.emission = Color(0.05, 0.38, 0.9)
	glow.emission_energy_multiplier = 2.4

	_box(self, Vector3(30, 0.5, 24), Vector3(0, -0.35, 0), floor_mat)
	_box(self, Vector3(30, 10, 0.7), Vector3(0, 4.7, -11.5), wall)
	_box(self, Vector3(0.7, 10, 24), Vector3(-14.7, 4.7, 0), dark)
	_box(self, Vector3(0.7, 10, 24), Vector3(14.7, 4.7, 0), dark)
	_box(self, Vector3(30, 0.5, 24), Vector3(0, 9.8, 0), dark)
	for x in [-12.0, -8.0, -4.0, 0.0, 4.0, 8.0, 12.0]:
		_box(self, Vector3(0.18, 9.4, 0.24), Vector3(x, 4.5, -11.05), steel)
		_box(self, Vector3(0.12, 0.12, 18), Vector3(x, 8.8, -1.5), glow)
	for z in [-8.0, -3.0, 2.0, 7.0]:
		_box(self, Vector3(28, 0.12, 0.12), Vector3(0, 0.03, z), steel)
	_box(self, Vector3(8.5, 0.28, 5.5), Vector3(0, 0.02, -1.0), steel)
	_box(self, Vector3(8.0, 0.08, 5.0), Vector3(0, 0.20, -1.0), dark)
	_box(self, Vector3(0.12, 0.04, 4.8), Vector3(-3.9, 0.27, -1.0), glow)
	_box(self, Vector3(0.12, 0.04, 4.8), Vector3(3.9, 0.27, -1.0), glow)

	# industrial side consoles and crates
	for side in [-1.0, 1.0]:
		for i in range(3):
			var p := Vector3(side * 10.0, 0.85, -5.0 + i * 4.2)
			_box(self, Vector3(2.8, 1.7, 2.2), p, dark)
			_box(self, Vector3(2.9, 0.12, 2.3), p + Vector3(0, 0.9, 0), steel)
			_box(self, Vector3(2.2, 0.06, 0.05), p + Vector3(0, 0.2, -1.13), orange)

	_build_imported_operator(Vector3(0, 0.0, -0.9))
	_add_asset("res://assets/buildings/industrial_building.glb", Vector3(-11.0, 0.0, -8.0), Vector3(1.4, 1.4, 1.4))
	_add_asset("res://assets/props/factory_crate.glb", Vector3(-7.0, 0.0, 2.8), Vector3(1.2, 1.2, 1.2))
	_add_asset("res://assets/props/factory_crate.glb", Vector3(7.0, 0.0, -5.8), Vector3(1.2, 1.2, 1.2))
	_add_asset("res://assets/props/industrial_pipe.glb", Vector3(10.0, 0.5, 4.0), Vector3(1.3, 1.3, 1.3))

	var env := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.38, 0.48, 0.62)
	environment.ambient_light_energy = 0.7
	environment.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	environment.fog_enabled = true
	environment.fog_light_color = Color(0.18, 0.25, 0.34)
	environment.fog_density = 0.012
	env.environment = environment
	add_child(env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -28, 0)
	sun.light_energy = 1.4
	sun.shadow_enabled = true
	add_child(sun)
	for x in [-8.0, 0.0, 8.0]:
		var light := OmniLight3D.new()
		light.position = Vector3(x, 7.5, -3.0)
		light.light_color = Color(0.20, 0.58, 1.0)
		light.light_energy = 2.0
		light.omni_range = 11.0
		add_child(light)

	camera = Camera3D.new()
	camera.position = Vector3(8.8, 5.2, 11.8)
	camera.look_at(Vector3(0, 2.3, -1.0), Vector3.UP)
	camera.fov = 48
	add_child(camera)
	camera.current = true

func _add_asset(path: String, pos: Vector3, scale_value: Vector3, rotation_value: Vector3 = Vector3.ZERO) -> Node3D:
	if not ResourceLoader.exists(path):
		return null
	var packed := load(path) as PackedScene
	if packed == null:
		return null
	var instance := packed.instantiate() as Node3D
	if instance == null:
		return null
	instance.position = pos
	instance.scale = scale_value
	instance.rotation = rotation_value
	add_child(instance)
	return instance

func _build_imported_operator(pos: Vector3) -> void:
	var operator := _add_asset("res://assets/characters/operator.glb", pos, Vector3(1.35, 1.35, 1.35), Vector3(0, PI, 0))
	if operator == null:
		_build_operator(pos)
		return
	var rifle := _add_asset("res://assets/weapons/assault_rifle.glb", pos + Vector3(0.55, 1.05, -0.15), Vector3(0.72, 0.72, 0.72), Vector3(0, PI * 0.5, 0))
	if rifle != null:
		rifle.rotation_degrees += Vector3(0, 0, -12)

func _build_operator(pos: Vector3) -> void:
	var operator := Node3D.new()
	operator.position = pos
	add_child(operator)
	var armor := _mat(Color(0.12, 0.16, 0.19), 0.45, 0.38)
	var armor_light := _mat(Color(0.25, 0.30, 0.32), 0.5, 0.35)
	var visor := _mat(Color(0.025, 0.09, 0.13), 0.8, 0.2)
	var cloth := _mat(Color(0.19, 0.22, 0.20), 0.0, 0.9)
	var steel := _mat(Color(0.20, 0.25, 0.30), 0.8, 0.32)
	var orange := _mat(Color(1.0, 0.30, 0.075), 0.25)
	# torso, vest and helmet use rounded capsule/sphere meshes for a character silhouette
	var torso_mesh := CapsuleMesh.new()
	torso_mesh.radius = 0.48
	torso_mesh.height = 1.45
	var torso := MeshInstance3D.new()
	torso.mesh = torso_mesh
	torso.position = Vector3(0, 1.65, 0)
	torso.material_override = cloth
	operator.add_child(torso)
	_box(operator, Vector3(0.98, 0.82, 0.42), Vector3(0, 1.72, -0.05), armor)
	var head := MeshInstance3D.new()
	var head_mesh := SphereMesh.new()
	head_mesh.radius = 0.34
	head_mesh.height = 0.68
	head.mesh = head_mesh
	head.position = Vector3(0, 2.72, 0)
	head.material_override = armor_light
	operator.add_child(head)
	var helmet := MeshInstance3D.new()
	var helmet_mesh := SphereMesh.new()
	helmet_mesh.radius = 0.39
	helmet_mesh.height = 0.48
	helmet.mesh = helmet_mesh
	helmet.position = Vector3(0, 2.91, 0)
	helmet.material_override = armor
	operator.add_child(helmet)
	_box(operator, Vector3(0.48, 0.16, 0.08), Vector3(0, 2.72, -0.31), visor)
	for side in [-1.0, 1.0]:
		var arm := MeshInstance3D.new()
		var arm_mesh := CapsuleMesh.new()
		arm_mesh.radius = 0.19
		arm_mesh.height = 0.95
		arm.mesh = arm_mesh
		arm.position = Vector3(side * 0.62, 1.72, -0.02)
		arm.rotation_degrees.z = side * -12
		arm.material_override = armor
		operator.add_child(arm)
		var leg := MeshInstance3D.new()
		var leg_mesh := CapsuleMesh.new()
		leg_mesh.radius = 0.23
		leg_mesh.height = 1.1
		leg.mesh = leg_mesh
		leg.position = Vector3(side * 0.25, 0.62, 0.04)
		leg.material_override = darken(armor)
		operator.add_child(leg)
	# stylized rifle silhouette across chest
	_box(operator, Vector3(1.65, 0.12, 0.14), Vector3(0.25, 1.72, -0.48), steel)
	_box(operator, Vector3(0.42, 0.18, 0.20), Vector3(-0.48, 1.72, -0.48), orange)
	_box(operator, Vector3(0.28, 0.34, 0.16), Vector3(0.55, 1.50, -0.48), darken(armor))

func darken(source: Material) -> Material:
	var m := _mat(Color(0.065, 0.085, 0.095), 0.3, 0.7)
	return m

func _build_ui() -> void:
	ui_layer = CanvasLayer.new()
	add_child(ui_layer)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	ui_layer.add_child(root)

	var top := ColorRect.new()
	top.color = Color(0.015, 0.025, 0.04, 0.88)
	top.anchor_right = 1.0
	top.offset_bottom = 78
	root.add_child(top)

	var logo := Label.new()
	logo.text = "DZX"
	logo.position = Vector2(38, 19)
	logo.add_theme_font_size_override("font_size", 29)
	logo.add_theme_color_override("font_color", Color(0.92, 0.96, 1))
	root.add_child(logo)
	var sub := Label.new()
	sub.text = "DEAD ZONE X  /  PRE-ALPHA"
	sub.position = Vector2(40, 51)
	sub.add_theme_font_size_override("font_size", 10)
	sub.add_theme_color_override("font_color", Color(0.25, 0.72, 0.95))
	root.add_child(sub)

	var profile := Label.new()
	profile.text = "GUEST  •  LEVEL 01"
	profile.anchor_left = 1.0
	profile.anchor_right = 1.0
	profile.offset_left = -245
	profile.offset_top = 27
	profile.add_theme_font_size_override("font_size", 15)
	profile.add_theme_color_override("font_color", Color(0.8, 0.86, 0.92))
	root.add_child(profile)

	var panel := ColorRect.new()
	panel.color = Color(0.012, 0.022, 0.035, 0.91)
	panel.anchor_top = 1.0
	panel.anchor_bottom = 1.0
	panel.offset_top = -150
	panel.anchor_right = 1.0
	root.add_child(panel)

	var mode := Label.new()
	mode.text = "ОБЫЧНЫЙ МАТЧ"
	mode.position = Vector2(42, 588)
	mode.add_theme_font_size_override("font_size", 13)
	mode.add_theme_color_override("font_color", Color(0.32, 0.74, 0.98))
	root.add_child(mode)
	var title := Label.new()
	title.text = "БЫСТРАЯ ИГРА"
	title.position = Vector2(40, 610)
	title.add_theme_font_size_override("font_size", 27)
	title.add_theme_color_override("font_color", Color(0.96, 0.98, 1))
	root.add_child(title)

	var play := _make_button("ИГРАТЬ", Vector2(40, 655), Vector2(220, 48), true)
	play.pressed.connect(_on_play)
	root.add_child(play)
	var loadout := _make_button("СНАРЯЖЕНИЕ", Vector2(280, 655), Vector2(170, 48))
	loadout.pressed.connect(func(): _show_status("СНАРЯЖЕНИЕ: скоро"))
	root.add_child(loadout)
	var settings := _make_button("НАСТРОЙКИ", Vector2(465, 655), Vector2(150, 48))
	settings.pressed.connect(func(): _show_status("НАСТРОЙКИ: прототип"))
	root.add_child(settings)

	status_label = Label.new()
	status_label.text = "ПРЕДАЛЬФА • ЛОББИ"
	status_label.anchor_left = 1.0
	status_label.anchor_right = 1.0
	status_label.offset_left = -310
	status_label.offset_top = -112
	status_label.offset_right = -35
	status_label.offset_bottom = -80
	status_label.add_theme_font_size_override("font_size", 13)
	status_label.add_theme_color_override("font_color", Color(0.45, 0.78, 0.98))
	root.add_child(status_label)

func _make_button(text_value: String, pos: Vector2, size: Vector2, primary: bool = false) -> Button:
	var b := Button.new()
	b.text = text_value
	b.position = pos
	b.size = size
	b.add_theme_font_size_override("font_size", 15)
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(0.06, 0.36, 0.56, 1) if primary else Color(0.07, 0.11, 0.16, 0.96)
	normal.border_width_left = 1
	normal.border_width_top = 1
	normal.border_width_right = 1
	normal.border_width_bottom = 1
	normal.border_color = Color(0.12, 0.66, 0.95) if primary else Color(0.22, 0.32, 0.40)
	normal.corner_radius_top_left = 5
	normal.corner_radius_top_right = 5
	normal.corner_radius_bottom_left = 5
	normal.corner_radius_bottom_right = 5
	b.add_theme_stylebox_override("normal", normal)
	var hover := normal.duplicate()
	hover.bg_color = Color(0.08, 0.48, 0.72) if primary else Color(0.12, 0.20, 0.27)
	b.add_theme_stylebox_override("hover", hover)
	b.add_theme_color_override("font_color", Color.WHITE)
	return b

func _on_play() -> void:
	_show_status("ПОИСК МАТЧА: ОНЛАЙН-РЕЖИМ ЕЩЁ НЕ ПОДКЛЮЧЁН")

func _show_status(value: String) -> void:
	if is_instance_valid(status_label):
		status_label.text = value
