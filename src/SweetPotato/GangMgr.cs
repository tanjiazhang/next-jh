using System.Collections.Generic;

namespace SweetPotato;

public class GangMgr
{
	public static GangMgr Instance = new GangMgr();

	public List<int> m_MenPaiManagerNpc = new List<int>();

	public List<int> m_HouseManagerNpc = new List<int>();

	public int m_MenPaiShengWang;

	public bool JoinGang(GangType type, string gangname = "")
	{
		if (type == GangType.None)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_gang = type;
		WorldManager.Instance.m_PlayerEntity.m_GangName = gangname;
		MPEventManager.Instance.AddNewEvent(MPETypes.GANG_NAME, (ulong)WorldManager.Instance.m_PlayerEntity.guid);
		return true;
	}

	public void AddMenPaiShengWang(int shengwang)
	{
		m_MenPaiShengWang += shengwang;
		HintUILayer.Instance.PopMsgBox(string.Format(LocalString.getshengwang, shengwang));
	}

	public bool JoinGang(string gangname)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < 20000)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.coinno200);
			return false;
		}
		if (!m_HouseManagerNpc.Contains(185346) || !m_HouseManagerNpc.Contains(194564) || (!m_HouseManagerNpc.Contains(37930) && !m_HouseManagerNpc.Contains(37931) && !m_HouseManagerNpc.Contains(37932) && !m_HouseManagerNpc.Contains(37933)))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.industryunsatisfied);
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -20000);
		WorldManager.Instance.m_PlayerEntity.m_gang = GangType.GT_CUSTOM;
		WorldManager.Instance.m_PlayerEntity.m_GangName = gangname;
		MPEventManager.Instance.AddNewEvent(MPETypes.GANG_NAME, (ulong)WorldManager.Instance.m_PlayerEntity.guid);
		foreach (int item in m_HouseManagerNpc)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.GANG_NAME, (ulong)item);
		}
		foreach (int item2 in m_MenPaiManagerNpc)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.GANG_NAME, (ulong)item2);
		}
		return true;
	}

	public void QuitGag()
	{
		WorldManager.Instance.m_PlayerEntity.m_gang = GangType.None;
		MPEventManager.Instance.AddNewEvent(MPETypes.GANG_NAME, (ulong)WorldManager.Instance.m_PlayerEntity.guid);
	}

	public bool IsGangMember(int guid, GangType type)
	{
		if (WorldManager.Instance.IsPlayer(guid))
		{
			return WorldManager.Instance.m_PlayerEntity.m_gang == type;
		}
		return true;
	}

	public bool IsCustomGangMember(int id)
	{
		if (WorldManager.Instance.IsPlayer(id))
		{
			return true;
		}
		if (m_HouseManagerNpc.Contains(id))
		{
			return true;
		}
		if (m_MenPaiManagerNpc.Contains(id))
		{
			return true;
		}
		return false;
	}

	public string GetCustomGangName()
	{
		return WorldManager.Instance.m_PlayerEntity.m_GangName;
	}

	public void AddHouseManager(int npcid)
	{
		if (!m_HouseManagerNpc.Contains(npcid))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.newindustry);
			m_HouseManagerNpc.Add(npcid);
		}
	}

	public void RemoveHouseManager(int npcid)
	{
		m_HouseManagerNpc.Remove(npcid);
	}

	public bool HasMenPaiManager(int npcid)
	{
		return m_MenPaiManagerNpc.Contains(npcid);
	}

	public void AddMenPaiManager(int npcid)
	{
		if (NpcPrototype.mTemplateList.TryGetValue(npcid, out var value))
		{
			if (m_MenPaiManagerNpc.Contains(npcid))
			{
				HintUILayer.Instance.PopMsgBox(LocalString.npcjoined);
				return;
			}
			string nameStr = NpcPrototype.GetNameStr(npcid);
			HintUILayer.Instance.PopMsgBox(nameStr + LocalString.npcjoined2);
			m_MenPaiManagerNpc.Add(npcid);
			_ = value.miscValue;
		}
	}

	public void RemoveMenPaiManager(int npcid)
	{
		if (NpcPrototype.mTemplateList.TryGetValue(npcid, out var value))
		{
			m_MenPaiManagerNpc.Remove(npcid);
			_ = value.miscValue;
		}
	}
}
