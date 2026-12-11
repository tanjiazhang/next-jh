using System.Collections.Generic;
using System.Linq;
using LitJson;

namespace SweetPotato;

public class MiJiPage
{
	public static Dictionary<long, MiJiPage> mTemplateList = new Dictionary<long, MiJiPage>();

	public static Dictionary<int, int> mSpellNodeDic = new Dictionary<int, int>();

	public static long virtualMiJiPageId = 1000000L;

	public static int virtualSpellPassivePage = 0;

	public static int virtualXinfaStealPage = 0;

	public long id;

	public long groupId;

	public int pageId;

	public int type;

	public long misvalue;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 500000;

	public int ModId => DataMgr.GetModId(id);

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			MiJiPage miJiPage = new MiJiPage();
			int num = 0;
			long.TryParse(array[num++], out miJiPage.id);
			long.TryParse(array[num++], out miJiPage.groupId);
			int.TryParse(array[num++], out miJiPage.pageId);
			int.TryParse(array[num++], out miJiPage.type);
			long.TryParse(array[num++], out miJiPage.misvalue);
			miJiPage.pageId = 0;
			miJiPage.type = 0;
			DataMgr.ConditionMakeInt64(modId, ref miJiPage.id, IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref miJiPage.groupId, ItemPrototype.IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref miJiPage.misvalue, SpellPrototype.IsModReserve);
			mTemplateList.Add(miJiPage.id, miJiPage);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearModData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.ModId != 0)
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}

	public static void Save(JsonWriterWrap data)
	{
		data.WriteProperty("virtualMiJiPageId", virtualMiJiPageId);
		data.WriteProperty("virtualSpellPassivePage", virtualSpellPassivePage);
		data.WriteProperty("virtualXinfaStealPage", virtualXinfaStealPage);
		List<MiJiPageInfo> list = new List<MiJiPageInfo>();
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && IsVirtualMiJiPage(mTemplate.Key))
			{
				MiJiPageInfo miJiPageInfo = new MiJiPageInfo();
				miJiPageInfo.id = mTemplate.Value.id;
				miJiPageInfo.groupId = mTemplate.Value.groupId;
				miJiPageInfo.pageId = mTemplate.Value.pageId;
				miJiPageInfo.type = mTemplate.Value.type;
				miJiPageInfo.misvalue = mTemplate.Value.misvalue;
				list.Add(miJiPageInfo);
			}
		}
		if (list.Count > 0)
		{
			data.WritePropertyJson("virtualMiJiPageList", list);
		}
	}

	public static void Load(JsonData data)
	{
		if (data.Keys.Contains("virtualMiJiPageId"))
		{
			virtualMiJiPageId = long.Parse(data["virtualMiJiPageId"].ToString());
		}
		if (data.Keys.Contains("virtualSpellPassivePage"))
		{
			virtualSpellPassivePage = int.Parse(data["virtualSpellPassivePage"].ToString());
		}
		if (data.Keys.Contains("virtualXinfaStealPage"))
		{
			virtualXinfaStealPage = int.Parse(data["virtualXinfaStealPage"].ToString());
		}
		if (!data.Keys.Contains("virtualMiJiPageList"))
		{
			return;
		}
		foreach (MiJiPageInfo item in JsonMapper.ToObject<List<MiJiPageInfo>>(data["virtualMiJiPageList"].ToString()))
		{
			MiJiPage miJiPage = new MiJiPage();
			miJiPage.id = item.id;
			miJiPage.groupId = item.groupId;
			miJiPage.pageId = item.pageId;
			miJiPage.type = item.type;
			miJiPage.misvalue = item.misvalue;
			if (!mTemplateList.ContainsKey(miJiPage.id))
			{
				mTemplateList.Add(miJiPage.id, miJiPage);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("虚拟MiJiPage读档id重复");
			}
		}
		virtualMiJiPageId = mTemplateList.Keys.Max();
	}

	public static void ClearData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Key >= 1000000 && DataMgr.GetModId(mTemplate.Key) == 0)
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}

	public static List<MiJiPage> GetPageListByGroupId(long groupId)
	{
		List<MiJiPage> list = new List<MiJiPage>();
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Value == null || mTemplate.Value.groupId != groupId)
			{
				continue;
			}
			bool flag = false;
			foreach (MiJiPage item in list)
			{
				if (item.misvalue == mTemplate.Value.misvalue)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(mTemplate.Value);
			}
		}
		if (list.Count > 0)
		{
			int num = 1;
			List<MiJiPage> list2 = new List<MiJiPage>();
			for (int i = 0; i < list.Count; i++)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(list[i].misvalue);
				if (spellProtype != null && spellProtype.spellType == 0)
				{
					list[i].pageId = num++;
					list[i].type = ((spellProtype.spellType != 2) ? 1 : 3);
					MiJiPage miJiPage = new MiJiPage();
					miJiPage.misvalue = list[i].misvalue;
					miJiPage.pageId = num++;
					miJiPage.type = ((spellProtype.spellType == 2) ? 4 : 2);
					list2.Add(miJiPage);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(list[j].misvalue);
				if (spellProtype2 != null && spellProtype2.spellType == 2)
				{
					list[j].pageId = num++;
					list[j].type = ((spellProtype2.spellType != 2) ? 1 : 3);
					MiJiPage miJiPage2 = new MiJiPage();
					miJiPage2.misvalue = list[j].misvalue;
					miJiPage2.pageId = num++;
					miJiPage2.type = ((spellProtype2.spellType == 2) ? 4 : 2);
					list2.Add(miJiPage2);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				SpellPrototype spellProtype3 = SpellPrototype.GetSpellProtype(list[k].misvalue);
				if (spellProtype3 != null && spellProtype3.spellType != 0 && spellProtype3.spellType != 2)
				{
					list[k].pageId = num++;
					list[k].type = 5;
				}
			}
			list.AddRange(list2);
		}
		list.Sort((MiJiPage x, MiJiPage y) => x.pageId.CompareTo(y.pageId));
		return list;
	}

	public static MiJiPage GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static MiJiPage GetInfoBySpellId(long spellId)
	{
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.misvalue == spellId)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}

	public static string GetTableName()
	{
		return "miji_page";
	}

	public static bool CreateVirtualMiJiPage(long spellId, bool mbCheck = false)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return false;
		}
		if (spellProtype.spellType != 1 && spellProtype.spellType != 0)
		{
			return false;
		}
		NpcEntity npcEntity = null;
		npcEntity = ((!(LearnViewNew.Instance != null) || !LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity : LearnViewNew.Instance.npcEntity);
		if (npcEntity.m_SpellManager.IsLearntSpell(spellId))
		{
			return false;
		}
		if (!mbCheck)
		{
			if (!HaveVirtualMiJiPageBySpellId(spellId))
			{
				virtualMiJiPageId++;
				if (spellProtype.spellType == 1)
				{
					virtualSpellPassivePage++;
				}
				else
				{
					virtualXinfaStealPage++;
				}
				long mijiPageId = virtualMiJiPageId;
				int num = ((spellProtype.spellType == 1) ? virtualSpellPassivePage : virtualXinfaStealPage);
				StealMiJiPage stealMiJiPage = new StealMiJiPage();
				stealMiJiPage.mijiPageId = mijiPageId;
				stealMiJiPage.pageId = num;
				stealMiJiPage.spellId = spellId;
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.stealMiJiPages.Add(stealMiJiPage);
				AddStealMiJiPage(stealMiJiPage);
			}
			npcEntity.m_SpellManager.LearnSpell(spellId);
		}
		return true;
	}

	public static void AddStealMiJiPage(StealMiJiPage stealMiJiPage)
	{
		if (!mTemplateList.ContainsKey(stealMiJiPage.mijiPageId) && !HaveVirtualMiJiPageBySpellId(stealMiJiPage.spellId))
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(stealMiJiPage.spellId);
			if (spellProtype != null)
			{
				MiJiPage miJiPage = new MiJiPage();
				miJiPage.id = stealMiJiPage.mijiPageId;
				miJiPage.groupId = ((spellProtype.spellType == 1) ? 999 : 998);
				miJiPage.pageId = stealMiJiPage.pageId;
				miJiPage.type = ((spellProtype.spellType == 1) ? 5 : 6);
				miJiPage.misvalue = stealMiJiPage.spellId;
				mTemplateList.Add(miJiPage.id, miJiPage);
			}
		}
	}

	public static bool IsVirtualMiJiPage(long id)
	{
		MiJiPage infoById = GetInfoById(id);
		if (infoById != null)
		{
			if (infoById.id >= 100000)
			{
				return infoById.ModId == 0;
			}
			return false;
		}
		return false;
	}

	public static bool HaveVirtualMiJiPageBySpellId(long spellId)
	{
		foreach (KeyValuePair<long, MiJiPage> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.misvalue == spellId)
			{
				return true;
			}
		}
		return false;
	}
}
