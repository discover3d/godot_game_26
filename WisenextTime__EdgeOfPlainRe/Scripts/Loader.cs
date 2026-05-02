namespace EdgeOfPlain.Scripts;

public class Loader
{
	public static void Launch()
	{
		Globals.Singleton.LoadIndexContents();
		Globals.Singleton.PreloadTileset();
	}
}