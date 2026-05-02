extends Node2D

var backgroundColor = Color(0.996, 0.784, 0.294)  # R: 254, G: 200, B: 75로 설정
var gridColor = Color(0, 0, 0)  # 검정색으로 설정
var gridSize = 40  # 격자 크기
var lineCount = 19  # 줄 개수

var stones = []  # 바둑알 저장을 위한 배열

func _draw():
	draw_background()
	draw_grid()
	for stone in stones:
		draw_stone(stone)

func draw_background():
	var width = get_viewport().size.x
	var height = get_viewport().size.y

	draw_rect(Rect2(0, 0, width, height), backgroundColor)

func draw_grid():
	var width = get_viewport().size.x
	var height = get_viewport().size.y

	var gridWidth = gridSize * lineCount
	var gridHeight = gridSize * lineCount

	# 격자 영역 그리기
	draw_rect(Rect2(0, 0, gridWidth, gridHeight), gridColor, false)

	# 수평선 그리기
	for i in range(lineCount):
		var y = (i + 1) * gridSize
		draw_line(Vector2(0, y), Vector2(gridWidth, y), gridColor, 1)

	# 수직선 그리기
	for j in range(lineCount):
		var x = (j + 1) * gridSize
		draw_line(Vector2(x, 0), Vector2(x, gridHeight), gridColor, 1)

func _input(event):
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and event.pressed:
		var clickPosition = event.position
		place_stone(clickPosition)

func place_stone(position):
	var x = int(position.x / gridSize) * gridSize + gridSize / 2
	var y = int(position.y / gridSize) * gridSize + gridSize / 2

	var stone = Vector2(x, y)
	stones.append(stone)

func draw_stone(stone):
	var x = stone.x
	var y = stone.y

	draw_circle(Vector2(x, y), gridSize / 2 - 2, gridColor)
