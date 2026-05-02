using Godot;

namespace EdgeOfPlain.Scripts.Map;

public partial class GroundLayer : TileMapLayer
{
	public override void _Ready()
	{
		TileSet = Globals.Singleton.StandardTileSet;
		ResourceSaver.Save(TileSet, "res://test.res", ResourceSaver.SaverFlags.ChangePath);
	}

	public void LoadMapGroundLayer(string[,] content)
	{
		for (var x = 0; x < content.GetLength(0); x++)
		{
			for (var y = 0; y < content.GetLength(1); y++)
			{
				SetCell(new Vector2I(x, y), Globals.Singleton.TileSetIndexes[content[x, y]], Vector2I.Zero, 0);
			}
		}
	}
}