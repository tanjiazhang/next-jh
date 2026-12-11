using System.Collections.Generic;
using SweetPotato;

public class AssemblyData : UIItemData
{
	public int id;

	public int itemId;

	public LivingType skillType;

	public string group;

	public int successRate;

	public int recipeId;

	public int money;

	public int time;

	public int vigor;

	public Dictionary<long, int> elements = new Dictionary<long, int>();

	public string specialItem;

	public int mainMatchCount;

	public Dictionary<long, int> fixedMaterial = new Dictionary<long, int>();

	public Dictionary<long, int> mainMaterial = new Dictionary<long, int>();

	public int request;

	public int isshenbin;

	public string menpai;
}
