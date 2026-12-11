using System.Collections.Generic;

namespace SweetPotato;

public class IdentityPrototype : UIItemData
{
	public enum IdentityType
	{
		Begin = 1,
		Shenghuo = 1,
		Xueshi = 2,
		Jiyi = 3,
		Teshu = 4,
		Count = 5
	}

	public static Dictionary<int, IdentityPrototype> mTemplateList = new Dictionary<int, IdentityPrototype>();

	public int id;

	public int group;

	public int type;

	public long typeName;

	public int level;

	public long levelName;

	public long levelDes;

	public string getCondition;

	public long getConditionDes;

	public int nextid;

	public int param1;

	public long des1;

	public long des2;

	public string attriId;

	public List<int> m_AttriId = new List<int>();

	public static readonly int IGNORE_GROUP = 50;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			IdentityPrototype identityPrototype = new IdentityPrototype();
			int num = 0;
			int.TryParse(array[num++], out identityPrototype.id);
			int.TryParse(array[num++], out identityPrototype.group);
			int.TryParse(array[num++], out identityPrototype.type);
			long.TryParse(array[num++], out identityPrototype.typeName);
			int.TryParse(array[num++], out identityPrototype.level);
			long.TryParse(array[num++], out identityPrototype.levelName);
			long.TryParse(array[num++], out identityPrototype.levelDes);
			identityPrototype.getCondition = array[num++];
			long.TryParse(array[num++], out identityPrototype.getConditionDes);
			int.TryParse(array[num++], out identityPrototype.nextid);
			int.TryParse(array[num++], out identityPrototype.param1);
			long.TryParse(array[num++], out identityPrototype.des1);
			long.TryParse(array[num++], out identityPrototype.des2);
			identityPrototype.attriId = array[num++];
			mTemplateList[identityPrototype.id] = identityPrototype;
			identityPrototype.ParseAttriId();
		}
	}

	public static IdentityPrototype GetInfo(int id)
	{
		mTemplateList.TryGetValue(id, out var value);
		if (value == null)
		{
			DebugManager.ExDebugLogErrorFormat("identity没有id = {0}的数据", id);
		}
		return value;
	}

	public static string GetTypeName(int id)
	{
		IdentityPrototype info = GetInfo(id);
		if (info != null)
		{
			return Stringlang.GetStr(info.typeName);
		}
		return string.Empty;
	}

	public static string GetLevelName(int id)
	{
		IdentityPrototype info = GetInfo(id);
		if (info != null)
		{
			return Stringlang.GetStr(info.levelName);
		}
		return string.Empty;
	}

	public static List<IdentityPrototype> GetByGroup(int group)
	{
		List<IdentityPrototype> list = new List<IdentityPrototype>();
		foreach (IdentityPrototype value in mTemplateList.Values)
		{
			if (value.group == group)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static List<IdentityPrototype> GetByType(int type)
	{
		List<IdentityPrototype> list = new List<IdentityPrototype>();
		foreach (IdentityPrototype value in mTemplateList.Values)
		{
			if (value.type == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void ParseAttriId()
	{
		if (Tools.IsStrAvailable(attriId))
		{
			m_AttriId.Clear();
			string[] array = attriId.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				m_AttriId.Add(int.Parse(array[i]));
			}
		}
	}

	public static string GetTableName()
	{
		return "identity";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.typeName);
				long.TryParse(array[num++], out value.levelName);
				long.TryParse(array[num++], out value.levelDes);
				long.TryParse(array[num++], out value.getConditionDes);
				long.TryParse(array[num++], out value.des1);
				long.TryParse(array[num++], out value.des2);
			}
		}
	}
}
