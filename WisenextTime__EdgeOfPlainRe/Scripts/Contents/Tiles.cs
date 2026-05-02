using System.Collections.Generic;
using EdgeOfPlain.Scripts.World;
using Godot;

namespace EdgeOfPlain.Scripts.Contents;

public class Tiles
{
	public static Dictionary<string,Tile> PreLoadIndexTiles()
	{
		var tiles = new Dictionary<string, Tile>
		{ 
			{ "Grass", new Tile("Grass")
				{
					Texture	= ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Grass.png")
				}
			},
			{
				"Dirt", new Tile("Dirt")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Dirt.png")
				}
			},{
				"Frozen", new Tile("Frozen")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Frozen.png")
				}
			},
			{
				"Water", new Tile("Water")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Water.png"),
					Type = Tile.TileType.Liquid
				}
			},
			{
				"Sand", new Tile("Sand")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Sand.png"),
				}
			},
			{
				"Stone", new Tile("Stone")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Stone.png"),
				}
			},
			{
				"Snow" , new Tile("Snow")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Snow.png"),
				}
			},
			{
				"Ice" , new Tile("Ice")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Ice.png"),
					Roughness = 0.6f,
				}
			},
			{
				"Muddy" , new Tile("Muddy")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Muddy.png"),
					DamagePerSec = 5,

				}
			},
			{
				"LuminousGrass" , new Tile("LuminousGrass")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/LuminousGrass.png"),
					CanLight = true,
					LightTexture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/LuminousGrass-Light.png"),
					LightColor = Colors.Cyan
				}
			},{
				"Magma" , new Tile("Magma")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Magma.png"),
					CanLight = true,
					LightTexture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/LuminousGrass-Light.png"),
					LightColor = Colors.Orange,
					IsLava =  true,
					DamagePerSec = 5
				}
			},
			{
				"Lava" , new Tile("Lava")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Lava.png"),
					CanLight = true,
					LightColor = Colors.Orange,
					LightTexture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Lava-Light.png"),
					IsLava =  true,
					DamagePerSec = 10,
					Type = Tile.TileType.Liquid
				}
			},
			{
				"Void" , new Tile("Void")
				{
					Texture = ResourceLoader.Load<Texture2D>("res://Assets/Textures/Tiles/Void.png"),
					Type = Tile.TileType.Void
				}
			}
		};
		return tiles;
	}
}