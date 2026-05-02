using EdgeOfPlain.Scripts.Type;
using Godot;

namespace EdgeOfPlain.Scripts.World;

public record Tile(string Id) : Content
{
	public string Name => Globals.SharedObject.Tr($"{SourceMod}.Tile.{Id}.Name");
	public string Description => Globals.SharedObject.Tr($"{SourceMod}.Tile.{Id}.Description");

	public enum TileType
	{
		Void,//Avoid all type of unit to pass.
		Land,//Avoid sea units.
		Bridge,//both sea and land units can pass.
		Liquid,//Only passable to sea units.
		Cliff,//The land units without ability to cross-cliff can't pass.
	}
	public required Texture2D Texture;
	public Vector2I Size = Vector2I.One;//The unit is lattice but not pixel.
	public TileType Type = TileType.Land;
	public float Roughness = 1f;//This will affect the units' acceleration.
	
	public bool IsLava;
	public int DamagePerSec;//Only effort when IsLava is true.

	public bool CanLight;
	public Texture2D LightTexture;
	public Color LightColor;
}