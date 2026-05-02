using Godot;

namespace EdgeOfPlain.Scripts.Map;

public struct GameMap
{
	public GameMap(Vector2I size)
	{
		Tiles = new string[size.X, size.Y];
		for (var x = 0; x < size.X; x++)
		{
			for (var y = 0; y < size.Y; y++)
			{
				Tiles[x, y] = "Void";
			}
		}

		Height = new int[size.X, size.Y];
	}

	public string Name;
	public string Author;
	public Vector2I Size => new Vector2I(Tiles.GetLength(0), Tiles.GetLength(1));
	public string[,] Tiles;
	public int[,] Height;
}