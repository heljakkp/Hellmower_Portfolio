# Source: Octodemy, https://www.youtube.com/watch?v=ZyNi6veJwLg (2:08 - 4:33)

@tool
extends StyleBoxFlat
class_name StyleBoxFlatPlus

@export_group("NEGATIVE Expand Margins", "margin_")
@export_custom(PROPERTY_HINT_NONE, "suffix:px") var margin_left: int:
	set(value):
		margin_left = value
		expand_margin_left = value

@export_custom(PROPERTY_HINT_NONE, "suffix:px") var margin_top: int:
	set(value):
		margin_top = value
		expand_margin_top = value
		
@export_custom(PROPERTY_HINT_NONE, "suffix:px") var margin_right: int:
	set(value):
		margin_right = value
		expand_margin_right = value

@export_custom(PROPERTY_HINT_NONE, "suffix:px") var margin_bottom: int:
	set(value):
		margin_bottom = value
		expand_margin_bottom = value
