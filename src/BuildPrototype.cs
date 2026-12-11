using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class BuildPrototype
{
	public static Dictionary<int, BuildPrototype> mTemplateList = new Dictionary<int, BuildPrototype>();

	public static Dictionary<int, List<BuildPrototype>> groupDir = new Dictionary<int, List<BuildPrototype>>();

	public int id;

	public long name;

	public int group;

	public int type;

	public int npcprototype;

	public int itemid;

	public int count;

	public int attritype;

	public int attrinum;

	public string path;

	public string condition;

	public int interactRange;

	public int ouputtype;

	public int misvalue1;

	public int misvalue2;

	public int hide;

	public int maxcreatecount;

	public int parentType;

	public int misvalue3;

	public string headicon;

	public long desc;

	public int panelindex;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			BuildPrototype buildPrototype = new BuildPrototype();
			int num = 0;
			int.TryParse(array[num++], out buildPrototype.id);
			long.TryParse(array[num++], out buildPrototype.name);
			int.TryParse(array[num++], out buildPrototype.group);
			int.TryParse(array[num++], out buildPrototype.type);
			int.TryParse(array[num++], out buildPrototype.npcprototype);
			buildPrototype.path = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out buildPrototype.itemid);
			int.TryParse(array[num++], out buildPrototype.count);
			int.TryParse(array[num++], out buildPrototype.attritype);
			int.TryParse(array[num++], out buildPrototype.attrinum);
			buildPrototype.condition = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out buildPrototype.interactRange);
			int.TryParse(array[num++], out buildPrototype.misvalue1);
			int.TryParse(array[num++], out buildPrototype.misvalue2);
			int.TryParse(array[num++], out buildPrototype.ouputtype);
			int.TryParse(array[num++], out buildPrototype.hide);
			int.TryParse(array[num++], out buildPrototype.maxcreatecount);
			int.TryParse(array[num++], out buildPrototype.parentType);
			int.TryParse(array[num++], out buildPrototype.misvalue3);
			buildPrototype.headicon = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out buildPrototype.desc);
			int.TryParse(array[num++], out buildPrototype.panelindex);
			mTemplateList.Add(buildPrototype.id, buildPrototype);
			if (!groupDir.ContainsKey(buildPrototype.group))
			{
				groupDir.Add(buildPrototype.group, new List<BuildPrototype>());
			}
			groupDir[buildPrototype.group].Add(buildPrototype);
		}
	}

	public static string GetTableName()
	{
		return "buildprototype";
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

	public static BuildPrototype GetInfoById(int _id)
	{
		mTemplateList.TryGetValue(_id, out var value);
		return value;
	}

	public static BuildPrototype GetInfoByType(BuildType _type)
	{
		foreach (KeyValuePair<int, BuildPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.type == (int)_type)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}

	public static List<BuildPrototype> GetInfoByGroup(int _group, bool _checkshow = true)
	{
		List<BuildPrototype> list = new List<BuildPrototype>();
		if (groupDir.ContainsKey(_group))
		{
			list = groupDir[_group];
			if (_checkshow)
			{
				list = list.Where((BuildPrototype e) => !e.Hide() && !WorldManager.BUILD_REMOVE_LIST.Contains(e.id)).ToList();
			}
		}
		return list;
	}

	public bool Hide()
	{
		return hide == 1;
	}
}
