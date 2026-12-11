using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class StuntPrototype
{
	public long id;

	public long name;

	public int nameId;

	public long description;

	public int descriptionId;

	public int stunt_type;

	public int spellId;

	public int nextStuntId;

	public int level;

	public string icon;

	public string precondition;

	public long stunteffect;

	public long unlockcondition;

	public string inactiveIcon;

	public int type;

	public string addattri;

	public AnswerConditions[] condition;

	public int subType;

	public int value1;

	public int value2;

	public int value3;

	public string activeCondition;

	public int autoEquip;

	public int m_NewConditionTag;

	public List<NewCondDef> m_ActiveConditions = new List<NewCondDef>();

	public int m_NewCondCheckType;

	public List<int> m_AttriId = new List<int>();

	public static Dictionary<long, StuntPrototype> mTemplateList = new Dictionary<long, StuntPrototype>();

	public int ModId => DataMgr.GetModId(id);

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			StuntPrototype stuntPrototype = new StuntPrototype();
			int num = 0;
			long.TryParse(array[num++], out stuntPrototype.id);
			long.TryParse(array[num++], out stuntPrototype.name);
			int.TryParse(array[num++], out stuntPrototype.nameId);
			long.TryParse(array[num++], out stuntPrototype.description);
			int.TryParse(array[num++], out stuntPrototype.descriptionId);
			int.TryParse(array[num++], out stuntPrototype.stunt_type);
			int.TryParse(array[num++], out stuntPrototype.spellId);
			int.TryParse(array[num++], out stuntPrototype.nextStuntId);
			int.TryParse(array[num++], out stuntPrototype.level);
			stuntPrototype.icon = array[num++];
			stuntPrototype.precondition = array[num++];
			long.TryParse(array[num++], out stuntPrototype.stunteffect);
			long.TryParse(array[num++], out stuntPrototype.unlockcondition);
			stuntPrototype.inactiveIcon = array[num++];
			int.TryParse(array[num++], out stuntPrototype.type);
			stuntPrototype.addattri = array[num++];
			stuntPrototype.condition = GameManualData.ParseCondition(array[num++]);
			int.TryParse(array[num++], out stuntPrototype.subType);
			int.TryParse(array[num++], out stuntPrototype.value1);
			int.TryParse(array[num++], out stuntPrototype.value2);
			int.TryParse(array[num++], out stuntPrototype.value3);
			stuntPrototype.activeCondition = array[num++];
			int.TryParse(array[num++], out stuntPrototype.autoEquip);
			mTemplateList[stuntPrototype.id] = stuntPrototype;
			stuntPrototype.ParseCondition();
		}
	}

	public static string GetTableName()
	{
		return "stunt_proto";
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
				long.TryParse(array[num++], out value.description);
				long.TryParse(array[num++], out value.stunteffect);
				long.TryParse(array[num++], out value.unlockcondition);
			}
		}
	}

	public static StuntPrototype GetById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<StuntPrototype> GetByAttriType(AttriType attriType)
	{
		return (from e in mTemplateList
			where e.Value.stunt_type == (int)attriType
			select e.Value).ToList();
	}

	public void ParseCondition()
	{
		if (!Tools.IsStrAvailable(activeCondition))
		{
			return;
		}
		string[] array = activeCondition.Split("&");
		if (array.Length < 2)
		{
			return;
		}
		m_NewConditionTag = int.Parse(array[0]);
		string[] array2 = array[1].Split(";");
		List<int> list = new List<int>();
		string[] array3 = array2;
		for (int i = 0; i < array3.Length; i++)
		{
			string text = array3[i];
			NewCondDef newCondDef = new NewCondDef();
			newCondDef.m_Negation = text.EndsWith("!");
			if (newCondDef.m_Negation)
			{
				text = text.Substring(0, text.Length - 1);
			}
			string[] array4 = text.Split("|");
			if (array4.Length != 0)
			{
				newCondDef.m_NewConditionType = (NewConditionType)(1 << int.Parse(array4[0]));
				List<string> param = array4.ToList();
				newCondDef.ParseParam(param);
				newCondDef.ModId = ModId;
				if (!list.Contains((int)newCondDef.m_NewConditionType))
				{
					list.Add((int)newCondDef.m_NewConditionType);
				}
				m_ActiveConditions.Add(newCondDef);
			}
		}
		m_NewCondCheckType = list.Sum();
	}

	public bool IsNeedCheckActiveCondition(NewConditionType newConditionType)
	{
		if (m_NewCondCheckType > 0)
		{
			return ((uint)m_NewCondCheckType & (uint)newConditionType) != 0;
		}
		return false;
	}
}
