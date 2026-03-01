extends Node

# Укажи сюда pause_menu.tscn в инспекторе
@export var pause_menu_scene: PackedScene

var pause_menu: OverlaidMenu = null

func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		# Если меню уже открыто, пусть само обработает ESC
		# (PauseMenu/OverlaidMenu уже умеет закрываться по cancel)
		if is_instance_valid(pause_menu):
			return
		
		_open_pause_menu()


func _open_pause_menu() -> void:
	if pause_menu_scene == null:
		push_error("PauseMenuController: pause_menu_scene не назначена в инспекторе.")
		return

	# Создаём новое меню и добавляем в сцену
	pause_menu = pause_menu_scene.instantiate()
	add_child(pause_menu)

	# Когда меню закроется и удалится (queue_free),
	# обнуляем ссылку, чтобы не было 'previously freed'
	pause_menu.tree_exited.connect(_on_pause_menu_closed)


func _on_pause_menu_closed() -> void:
	pause_menu = null
