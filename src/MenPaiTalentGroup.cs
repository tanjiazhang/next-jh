using System.Collections.Generic;
using SweetPotato;

public class MenPaiTalentGroup
{
	public int id;

	public string list;

	public int group;

	public static Dictionary<int, MenPaiTalentGroup> mTemplateList = new Dictionary<int, MenPaiTalentGroup>();

	public static Dictionary<int, List<MenPaiTalentGroup>> m_ListByGroup = new Dictionary<int, List<MenPaiTalentGroup>>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiTalentGroup menPaiTalentGroup = new MenPaiTalentGroup();
			int num = 0;
			int.TryParse(array[num++], out menPaiTalentGroup.id);
			menPaiTalentGroup.list = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out menPaiTalentGroup.group);
			mTemplateList.Add(menPaiTalentGroup.id, menPaiTalentGroup);
			if (!m_ListByGroup.ContainsKey(menPaiTalentGroup.group))
			{
				m_ListByGroup.Add(menPaiTalentGroup.group, new List<MenPaiTalentGroup>());
			}
			m_ListByGroup[menPaiTalentGroup.group].Add(menPaiTalentGroup);
		}
	}

	public static MenPaiTalentGroup GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static List<MenPaiTalentGroup> GetListByGroup(int groupid)
	{
		if (m_ListByGroup.ContainsKey(groupid))
		{
			return m_ListByGroup[groupid];
		}
		return null;
	}

	public static string GetTableName()
	{
		return "menpaitalentgroup";
	}
}
