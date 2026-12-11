using System.Collections.Generic;
using LitJson;
using SweetPotato;

public class EntrustInfo
{
	public long m_EntrustId;

	public double m_AcceptTime;

	public double m_FinishTime;

	public double m_FailedTime;

	public long m_NpcId;

	public string m_NpcName;

	public long m_WaitEntrustTargetItemId;

	public int m_WaitEntrustTargetItemCount;

	public int m_WaitEntrustTargetItemMatchCount;

	public long m_WaitEntrustTargetNpcId;

	public int m_WaitLifeSkillUseAttritype;

	public int m_WaitLifeSkillUseAttritypeCount;

	public int m_WaitEntrustKillNpcSwapointIdCount;

	public List<Item> m_RewardItems = new List<Item>();

	public Dictionary<int, int> m_RewardAttris = new Dictionary<int, int>();

	public bool m_ZuiZhong;

	public bool m_CanFinish;

	public EntrustManager m_EntrustManager;

	public override bool Equals(object obj)
	{
		if (obj is EntrustInfo entrustInfo && m_EntrustId == entrustInfo.m_EntrustId && m_AcceptTime == entrustInfo.m_AcceptTime && m_FinishTime == entrustInfo.m_FinishTime && m_FailedTime == entrustInfo.m_FailedTime && m_NpcId == entrustInfo.m_NpcId && m_NpcName == entrustInfo.m_NpcName && m_WaitEntrustTargetItemId == entrustInfo.m_WaitEntrustTargetItemId && m_WaitEntrustTargetItemCount == entrustInfo.m_WaitEntrustTargetItemCount && m_WaitEntrustTargetItemMatchCount == entrustInfo.m_WaitEntrustTargetItemMatchCount && m_WaitEntrustTargetNpcId == entrustInfo.m_WaitEntrustTargetNpcId && m_WaitLifeSkillUseAttritypeCount == entrustInfo.m_WaitLifeSkillUseAttritype && m_WaitLifeSkillUseAttritypeCount == entrustInfo.m_WaitLifeSkillUseAttritypeCount && m_WaitEntrustKillNpcSwapointIdCount == entrustInfo.m_WaitEntrustKillNpcSwapointIdCount && m_ZuiZhong == entrustInfo.m_ZuiZhong)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return $"{m_EntrustId}_{m_NpcId}_{m_ZuiZhong}".GetHashCode();
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_EntrustId != 0L)
		{
			data.WriteProperty("m_EntrustId", m_EntrustId);
		}
		if (m_AcceptTime != 0.0)
		{
			data.WriteProperty("m_AcceptTime", m_AcceptTime);
		}
		if (m_FinishTime != 0.0)
		{
			data.WriteProperty("m_FinishTime", m_FinishTime);
		}
		if (m_FailedTime != 0.0)
		{
			data.WriteProperty("m_FailedTime", m_FailedTime);
		}
		if (m_NpcId != 0L)
		{
			data.WriteProperty("m_NpcId", m_NpcId);
		}
		if (!string.IsNullOrEmpty(m_NpcName))
		{
			data.WriteProperty("m_NpcName", m_NpcName);
		}
		if (m_WaitEntrustTargetItemId != 0L)
		{
			data.WriteProperty("m_WaitEntrustTargetItemId", m_WaitEntrustTargetItemId);
		}
		if (m_WaitEntrustTargetItemCount != 0)
		{
			data.WriteProperty("m_WaitEntrustTargetItemCount", m_WaitEntrustTargetItemCount);
		}
		if (m_WaitEntrustTargetItemMatchCount != 0)
		{
			data.WriteProperty("m_WaitEntrustTargetItemMatchCount", m_WaitEntrustTargetItemMatchCount);
		}
		if (m_WaitEntrustTargetNpcId != 0L)
		{
			data.WriteProperty("m_WaitEntrustTargetNpcId", m_WaitEntrustTargetNpcId);
		}
		if (m_WaitLifeSkillUseAttritype != 0)
		{
			data.WriteProperty("m_WaitLifeSkillUseAttritype", m_WaitLifeSkillUseAttritype);
		}
		if (m_WaitLifeSkillUseAttritypeCount != 0)
		{
			data.WriteProperty("m_WaitLifeSkillUseAttritypeCount", m_WaitLifeSkillUseAttritypeCount);
		}
		if (m_WaitEntrustKillNpcSwapointIdCount != 0)
		{
			data.WriteProperty("m_WaitEntrustKillNpcSwapointIdCount", m_WaitEntrustKillNpcSwapointIdCount);
		}
		if (m_RewardItems.Count > 0)
		{
			data.WriteProperty("m_RewardItems_Count", m_RewardItems.Count);
			for (int i = 0; i < m_RewardItems.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_RewardItems_" + i);
				jsonWriterWrap.WriteObjectStart();
				m_RewardItems[i].Save(jsonWriterWrap);
				jsonWriterWrap.WriteEndObject();
			}
		}
		if (m_RewardAttris.Count > 0)
		{
			data.WritePropertyJson("m_RewardAttris", m_RewardAttris);
		}
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_EntrustId"))
		{
			m_EntrustId = (int)data["m_EntrustId"];
		}
		if (data.ContainsKey("m_AcceptTime"))
		{
			m_AcceptTime = double.Parse(data["m_AcceptTime"].ToString());
		}
		if (data.ContainsKey("m_FinishTime"))
		{
			m_FinishTime = double.Parse(data["m_FinishTime"].ToString());
		}
		if (data.ContainsKey("m_FailedTime"))
		{
			m_FailedTime = double.Parse(data["m_FailedTime"].ToString());
		}
		if (data.ContainsKey("m_NpcId"))
		{
			m_NpcId = (int)data["m_NpcId"];
		}
		if (data.ContainsKey("m_NpcName"))
		{
			m_NpcName = data["m_NpcName"].ToString();
		}
		if (data.ContainsKey("m_WaitEntrustTargetItemId"))
		{
			m_WaitEntrustTargetItemId = (int)data["m_WaitEntrustTargetItemId"];
		}
		if (data.ContainsKey("m_WaitEntrustTargetItemCount"))
		{
			m_WaitEntrustTargetItemCount = (int)data["m_WaitEntrustTargetItemCount"];
		}
		if (data.ContainsKey("m_WaitEntrustTargetItemMatchCount"))
		{
			m_WaitEntrustTargetItemMatchCount = (int)data["m_WaitEntrustTargetItemMatchCount"];
		}
		if (data.ContainsKey("m_WaitEntrustTargetNpcId"))
		{
			m_WaitEntrustTargetNpcId = (int)data["m_WaitEntrustTargetNpcId"];
		}
		if (data.ContainsKey("m_WaitLifeSkillUseAttritype"))
		{
			m_WaitLifeSkillUseAttritype = (int)data["m_WaitLifeSkillUseAttritype"];
		}
		if (data.ContainsKey("m_WaitLifeSkillUseAttritypeCount"))
		{
			m_WaitLifeSkillUseAttritypeCount = (int)data["m_WaitLifeSkillUseAttritypeCount"];
		}
		if (data.ContainsKey("m_WaitEntrustKillNpcSwapointIdCount"))
		{
			m_WaitEntrustKillNpcSwapointIdCount = (int)data["m_WaitEntrustKillNpcSwapointIdCount"];
		}
		m_RewardItems.Clear();
		if (data.ContainsKey("m_RewardItems_Count"))
		{
			int num = (int)data["m_RewardItems_Count"];
			for (int i = 0; i < num; i++)
			{
				if (data.ContainsKey("m_RewardItems_" + i))
				{
					Item item = new Item();
					item.Load(data["m_RewardItems_" + i]);
					if (item.GetItemPro() != null)
					{
						m_RewardItems.Add(item);
					}
				}
			}
		}
		m_RewardAttris.Clear();
		if (data.ContainsKey("m_RewardAttris"))
		{
			m_RewardAttris = JsonMapper.ToObject<Dictionary<int, int>>(data["m_RewardAttris"].ToString());
		}
	}
}
