namespace SweetPotato;

public class LayerManager
{
	public static int layerDefault = 0;

	public static int layerWater = 4;

	public static int layerUI = 5;

	public static int layerUnActive = 6;

	public static int layerTree = 8;

	public static int Reflect = 10;

	public static int Refrect = 11;

	public static int layerSFX = 12;

	public static int layerCharactor = 13;

	public static int layerPlayer = 14;

	public static int layerWall = 16;

	public static int layerDemolish = 17;

	public static int layerDemolishDestroyed = 18;

	public static int layerWallSmall = 22;

	public static int layerZhanDouWall = 23;

	public static int ZhanDouZhongMenDaBiWall = 24;

	public static int layerBattleSpecial = 25;

	public static int layerOutline = 27;

	public static int layoutBuild = 28;

	public static int GetLayerUI()
	{
		return layerUI;
	}

	public static int GetLayerUnActive()
	{
		return layerUnActive;
	}

	public static int GetLayerSFX()
	{
		return layerSFX;
	}

	public static int GetLayerCharactor()
	{
		return layerCharactor;
	}

	public static int GetLayerOutline()
	{
		return layerOutline;
	}

	public static int GetReflect()
	{
		return Reflect;
	}

	public static int GetRefrect()
	{
		return Refrect;
	}
}
