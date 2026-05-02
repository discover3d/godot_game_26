using Godot;

namespace EdgeOfPlain.Scripts.Utils;

public static class ColorProcess
{
	public static Color ChangeBrightness(Color color, float brightness)
	{
		color.ToHsv(out var h, out var s, out var v);
		v *= float.Clamp(brightness, 0, 1);
		return Color.FromHsv(h, s, v);
	}
}