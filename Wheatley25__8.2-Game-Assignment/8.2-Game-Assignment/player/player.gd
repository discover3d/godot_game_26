extends CharacterBody3D

const SPEED = 9
const ACC = 0.1
const DE_ACCEL = 0.5
const MAX_SPEED = 40

# Get the gravity from the project settings to be synced with RigidBody nodes.
var gravity = ProjectSettings.get_setting("physics/3d/default_gravity")
var currentspeed = SPEED

func _physics_process(delta):
	# Add the gravity.
	if not is_on_floor():
		velocity.y -= gravity * delta
	if Input.is_action_pressed("acceleration"):
		currentspeed += ACC
	elif !Input.is_action_pressed("acceleration"):
		currentspeed -= DE_ACCEL
		
	print(currentspeed)
	
	if currentspeed < 0:
		currentspeed = 0
	elif currentspeed > MAX_SPEED:
		currentspeed = min(currentspeed, MAX_SPEED)
		
	if Input.is_action_pressed("left"):
		velocity.x = move_toward(velocity.x + ACC, 0, currentspeed)
	elif Input.is_action_pressed("right"):
		velocity.x = move_toward(velocity.x - ACC, 0, currentspeed)
	
	velocity.z = move_toward(0, velocity.z + currentspeed, currentspeed)
	
	move_and_slide()
