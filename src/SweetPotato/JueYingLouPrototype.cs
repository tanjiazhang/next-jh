using System.Collections.Generic;

namespace SweetPotato;

public class JueYingLouPrototype
{
	public int id;

	public long name;

	public int npcid;

	public int shashoutype;

	public string headicon;

	public int jingjielevel;

	public static Dictionary<int, JueYingLouPrototype> mTemplateList = new Dictionary<int, JueYingLouPrototype>();

	public static string GetTableName()
	{
		return "jueyinglou";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			JueYingLouPrototype jueYingLouPrototype = new JueYingLouPrototype();
			int num = 0;
			int.TryParse(array[num++], out jueYingLouPrototype.id);
			long.TryParse(array[num++], out jueYingLouPrototype.name);
			int.TryParse(array[num++], out jueYingLouPrototype.npcid);
			int.TryParse(array[num++], out jueYingLouPrototype.shashoutype);
			int.TryParse(array[num++], out jueYingLouPrototype.jingjielevel);
			jueYingLouPrototype.headicon = array[num++];
			mTemplateList[jueYingLouPrototype.id] = jueYingLouPrototype;
		}
	}
}
