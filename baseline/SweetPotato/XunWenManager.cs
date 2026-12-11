using System.Collections.Generic;
using System.Linq;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class XunWenManager : MonoBehaviour
{
	private static Dictionary<AttriType, List<AttriType>> attritypeDicList = new Dictionary<AttriType, List<AttriType>>();

	public static XunWenManager Instance;

	public Dictionary<long, XunWenInfo> m_XunWenDir = new Dictionary<long, XunWenInfo>();

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		List<List<int>> list = new List<List<int>>
		{
			new List<int> { 4, 5, 6, 7, 8, 9, 10, 11 },
			new List<int> { 50, 51, 52, 53, 54, 55 },
			new List<int> { 58, 59, 60, 61, 62, 63 },
			new List<int> { 12, 13, 14, 15, 16, 17, 18, 19 },
			new List<int> { 34, 35, 36, 37, 45, 47 },
			new List<int> { 42, 43, 44, 46, 48, 49 }
		};
		if (attritypeDicList.Count > 0)
		{
			return;
		}
		foreach (List<int> item in list)
		{
			foreach (int item2 in item)
			{
				attritypeDicList[(AttriType)item2] = item.Select((int e) => (AttriType)e).ToList();
			}
		}
	}

	public void Remove(long guid)
	{
		if (m_XunWenDir.ContainsKey(guid))
		{
			m_XunWenDir.Remove(guid);
		}
	}

	public void ManagerUpdate()
	{
		if (m_XunWenDir.Count <= 0)
		{
			return;
		}
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, XunWenInfo> item in m_XunWenDir)
		{
			if (item.Value == null)
			{
				list.Add(item.Key);
			}
			else if (AppGame.Instance.GetMainQuestTime() - item.Value.m_LastRefreshTime >= (double)(30f * Tools.mMin))
			{
				list.Add(item.Key);
			}
		}
		foreach (long item2 in list)
		{
			m_XunWenDir.Remove(item2);
		}
	}

	public void ClearData()
	{
		m_XunWenDir.Clear();
	}

	private void RefreshXunWen(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity) || npcEntity is PlayerEntity)
		{
			return;
		}
		int shengFen = (int)npcEntity.GetShengFen();
		int sectid = npcEntity.sectid;
		int jingjieGangLevel = npcEntity.jingjieGangLevel;
		List<XunWenPrototype> npcXunWens = GetNpcXunWens(shengFen, sectid, jingjieGangLevel);
		if (npcXunWens.Count <= 0)
		{
			return;
		}
		List<long> list = new List<long>();
		for (int i = 0; i < npcXunWens.Count; i++)
		{
			XunWenPrototype xunWenPrototype = npcXunWens[i];
			if (xunWenPrototype == null)
			{
				continue;
			}
			if (Random.Range(0f, 1f) < 0.5f)
			{
				list.Add(xunWenPrototype.id);
			}
			if (!string.IsNullOrEmpty(xunWenPrototype.shuxingids))
			{
				bool flag = true;
				foreach (AttriType item in (from e in xunWenPrototype.shuxingids.Split("|")
					select (AttriType)int.Parse(e)).ToList())
				{
					if (flag && attritypeDicList.ContainsKey(item) && IsShuXingZuZuiGao(item, attritypeDicList[item], npcEntity))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Remove(xunWenPrototype.id);
				}
			}
			if (list.Count >= 5)
			{
				break;
			}
		}
		if (list.Count > 0)
		{
			XunWenInfo xunWenInfo = new XunWenInfo();
			xunWenInfo.m_LastRefreshTime = AppGame.Instance.GetMainQuestTime();
			xunWenInfo.m_XunWenIds = list;
			if (m_XunWenDir.ContainsKey(guid))
			{
				m_XunWenDir[guid] = xunWenInfo;
			}
			else
			{
				m_XunWenDir.Add(guid, xunWenInfo);
			}
		}
	}

	private bool IsShuXingZuZuiGao(AttriType attriType, List<AttriType> group, NpcEntity npcEntity)
	{
		if (npcEntity == null || npcEntity.m_AttriManager == null)
		{
			return false;
		}
		AttriType attriType2 = AttriType.HpMax;
		int num = 0;
		foreach (AttriType item in group)
		{
			int attriResult = npcEntity.m_AttriManager.GetAttriResult(item);
			if (num < attriResult)
			{
				num = attriResult;
				attriType2 = item;
			}
		}
		return attriType == attriType2;
	}

	public List<long> GetNpcXunWenDatas(long guid)
	{
		List<long> result = new List<long>();
		if (!m_XunWenDir.ContainsKey(guid))
		{
			RefreshXunWen(guid);
		}
		if (m_XunWenDir.ContainsKey(guid))
		{
			result = m_XunWenDir[guid].m_XunWenIds;
		}
		return result;
	}

	private List<XunWenPrototype> GetNpcXunWens(int shenfenId, int menpaiId, int level)
	{
		new List<XunWenPrototype>();
		return (from e in XunWenPrototype.mTemplateList.Where(delegate(KeyValuePair<long, XunWenPrototype> e)
			{
				XunWenPrototype value = e.Value;
				return (value.identityIds.Contains(shenfenId) || value.identityIds.Contains(-1)) && (value.menpaiIds.Contains(menpaiId) || value.menpaiIds.Contains(-1)) && (value.levels.Contains(level) || value.levels.Contains(-1)) && ((value.condition == null || AnswerViewNew.IsMatchMultCondition(value.condition, null)) ? true : false);
			})
			select e.Value).ToList();
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("m_XunWenDir", m_XunWenDir);
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_XunWenDir"))
		{
			m_XunWenDir = JsonMapper.ToObject<Dictionary<long, XunWenInfo>>(data["m_XunWenDir"].ToString());
		}
	}
}
