using System.Collections.Generic;

public class SpawnPointPrototype_Editor
{
	public static Dictionary<long, SpawnPointPrototype_Editor> mTemplateList = new Dictionary<long, SpawnPointPrototype_Editor>();

	public long id;

	public int mapId;

	public int spawntype;

	public float x;

	public float y;

	public float z;

	public float o;

	public int rateType;

	public string template = "";

	public int refreshCount;

	public int refreshInterval;

	public int isActive;

	public int param1;

	public string radius;

	public int refreshType;

	public string condition1;

	public int shenBingId;

	public string condition2;
}
