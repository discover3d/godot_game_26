extends Node2D

const BOARD_SIZE = 15
const CELL_SIZE = 40
const Cell = preload("res://Scripts/Cell.gd")

var board = []

func _ready():
	create_board()

func create_board():
	for i in range(BOARD_SIZE):
		board.append([])
		for j in range(BOARD_SIZE):
			var cell = Cell.new()
			cell.position = Vector2(i * CELL_SIZE, j * CELL_SIZE)
			add_child(cell)
			board[i].append(cell)
