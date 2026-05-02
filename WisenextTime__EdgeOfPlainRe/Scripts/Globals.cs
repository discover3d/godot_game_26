using System.Collections.Generic;
using System.Linq;
using EdgeOfPlain.Scripts.World;
using Godot;

namespace EdgeOfPlain.Scripts;

public class Globals
{
	private static readonly uint[] TileLayers = 
		[
			0b_10000,//Void
			0b_00001,//Land
			0b_01000,//Bridge
			0b_00010,//Liquid
			0b_00100,//Cliff
		];

	private static readonly (string name, Variant.Type type)[] TileData = 
		[
			("Roughness",Variant.Type.Float),
			("IsLava" , Variant.Type.Bool),
			("Dmg" , Variant.Type.Float),
		];

	private static ShaderMaterial TileGlowMaterial =>
		ResourceLoader.Load<ShaderMaterial>("res://Assets/Meterials/TileGlow.tres",
			cacheMode: ResourceLoader.CacheMode.Ignore);
	internal Globals() { }
	public static Globals Singleton => field ??= new Globals();
	public static GodotObject SharedObject => field ??= new GodotObject();

	public Dictionary<string, Tile> Tiles { get; private set; } = new();
	
	public TileSet StandardTileSet { get; private set; }
	public Dictionary<string, int> TileSetIndexes { get; private set; } = new();

	public void LoadIndexContents()
	{
		InitIndexTiles();
	}

	public void InitIndexTiles()
	{
		foreach (var tile in Contents.Tiles.PreLoadIndexTiles())
		{
			Tiles.Add(tile.Key, tile.Value);
		}
	}

	public void PreloadTileset()
	{
		StandardTileSet = new TileSet
		{
			TileShape = TileSet.TileShapeEnum.Isometric,
			TileSize = Vector2I.One * 32,
			TileLayout = TileSet.TileLayoutEnum.DiamondRight,
		};
		foreach (var tileLayer in TileLayers.Index())
		{
			StandardTileSet.AddPhysicsLayer(tileLayer.Index);
			StandardTileSet.SetPhysicsLayerCollisionLayer(tileLayer.Index, tileLayer.Item);
		}

		foreach (var value in TileData.Index())
		{
			StandardTileSet.AddCustomDataLayer(value.Index);
			StandardTileSet.SetCustomDataLayerName(value.Index, value.Item.name);
			StandardTileSet.SetCustomDataLayerType(value.Index, value.Item.type);
		}

		var index = 0;
		foreach (var tile in Tiles.Values)
		{
			var tileSetAtlas = new TileSetAtlasSource()
			{
				Texture = tile.Texture,
				TextureRegionSize = tile.Size * 32
			};
			StandardTileSet.AddSource(tileSetAtlas, index);
			TileSetIndexes.Add(tile.Id, index);
			index++;
			tileSetAtlas.CreateTile(Vector2I.Zero);
			var tileData = tileSetAtlas.GetTileData(Vector2I.Zero, 0);
			tileData.SetCustomData("IsLava",tile.IsLava);
			tileData.SetCustomData("Dmg", tile.DamagePerSec);
			tileData.SetCustomData("Roughness", tile.Roughness);
			if (!tile.CanLight) continue;
			var glow = TileGlowMaterial;
			glow.ResourceLocalToScene = true;
			glow.SetShaderParameter("LightTexture", tile.LightTexture);
			glow.SetShaderParameter("LightColor", tile.LightColor);
			tileData.Material = glow;
		}
	}
}