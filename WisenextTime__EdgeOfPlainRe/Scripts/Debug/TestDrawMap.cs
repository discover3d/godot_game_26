using System.Collections.Generic;
using EdgeOfPlain.Scripts.Utils;
using EdgeOfPlain.Scripts.World;
using Godot;

namespace EdgeOfPlain.Scripts.Debug;

public partial class TestDrawMap : Control
{
	private TextureRect Preview => field ??= GetNode<TextureRect>("Preview");
	
	private int NoiseSeed => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Seed/Value").Value;
	private int NoiseSizeX => (int) GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Size/ValueX").Value;
	private int NoiseSizeY => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Size/ValueY").Value;
	private float NoiseFrequency => (float)GetNode<HSlider>("Generators/Noise/ScrollContainer/Options/Frequency/Value2").Value;
	
	private int NoiseMinHeight => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Height/ValueMin").Value;
	private int NoiseMaxHeight => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Height/ValueMax").Value;
	private int NoiseMinHumidity => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Humidity/ValueMin").Value;
	private int NoiseMaxHumidity => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Humidity/ValueMax").Value;
	private int NoiseMinTemperature => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Temperature/ValueMin").Value;
	private int NoiseMaxTemperature => (int)GetNode<SpinBox>("Generators/Noise/ScrollContainer/Options/Temperature/ValueMax").Value;

	private bool NoiseEnabledLavaLake => GetNode<CheckBox>("Generators/Noise/ScrollContainer/Options/EnabledLava").IsPressed();
	private bool NoiseEnabledLuminousGrass => GetNode<CheckBox>("Generators/Noise/ScrollContainer/Options/EnabledLuminousGrass").IsPressed();
	
	public Dictionary<string, Color> ColorMap = new()
	{
		{ "Grass", Colors.SeaGreen },
		{ "Dirt", Colors.DarkGoldenrod },
		{ "Sand", Colors.Khaki },
		{ "Stone", Colors.WebGray },
		{ "Water", Colors.DarkBlue },
		{ "LuminousGrass", Colors.Cyan },
		{ "Ice", Colors.LightBlue },
		{ "Lava", Colors.Orange },
		{ "Magma", Colors.DarkOrange },
		{ "Snow", Colors.White },
		{ "Muddy", Colors.SaddleBrown },
		{ "Frozen", Colors.Tan },
		{ "Void", Colors.Black }
	};
	
	public override void _EnterTree()
	{
		Loader.Launch();
	}

	public void StartGenNoiseMap()
	{
		var generator = new NoiseGenerator
		{
			Seed = NoiseSeed,
			Size = new Vector2I(NoiseSizeX, NoiseSizeY),
			Frequency = NoiseFrequency,
			MinHeight = NoiseMinHeight,
			MaxHeight = NoiseMaxHeight,
			MinHumidity = NoiseMinHumidity,
			MaxHumidity = NoiseMaxHumidity,
			MinTemperature = NoiseMinTemperature,
			MaxTemperature = NoiseMaxTemperature,
			EnabledLavaLake = NoiseEnabledLavaLake,
			EnabledLuminousGrass = NoiseEnabledLuminousGrass,
		};
		var map = generator.GenerateMap();
		var image = Image.CreateEmpty(NoiseSizeX, NoiseSizeY, false, Image.Format.Rgba8);
		for (var x = 0; x < NoiseSizeX; x++)
		{
			for (var y = 0; y < NoiseSizeY; y++)
			{
				image.SetPixel(x, y,
					ColorProcess.ChangeBrightness(ColorMap[map.Tiles[x, y]], (map.Height[x, y] + 10f) / 20f));
			}
		}

		Preview.Texture = ImageTexture.CreateFromImage(image);
	}
}