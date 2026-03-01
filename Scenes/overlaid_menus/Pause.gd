extends Node

@export var pause_menu_scene: PackedScene

var pause_menu: OverlaidMenu = null
var _initial_focus_control: Control = null

func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		if is_instance_valid(pause_menu):
			return
		_open_pause_menu()


func _open_pause_menu() -> void:
	if pause_menu_scene == null:
		push_error("PauseMenuController: pause_menu_scene is null")
		return

	_initial_focus_control = get_viewport().gui_get_focus_owner()

	pause_menu = pause_menu_scene.instantiate()
	add_child(pause_menu)

	pause_menu.tree_exited.connect(_on_pause_menu_closed)


func _on_pause_menu_closed() -> void:
	pause_menu = null

	if is_inside_tree() and _initial_focus_control and is_instance_valid(_initial_focus_control):
		_initial_focus_control.grab_focus()

	_initial_focus_control = null
