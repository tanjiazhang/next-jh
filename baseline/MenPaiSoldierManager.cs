using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MenPaiSoldierManager
{
	private MenPaiEntity m_MenPai;

	private Dictionary<long, MenPaiSoldierTeamInfo> m_SoldierTeamDict = new Dictionary<long, MenPaiSoldierTeamInfo>();

	private static List<MenPaiSoldierTeamInfo> removeList = new List<MenPaiSoldierTeamInfo>();

	public int TeamCount => m_SoldierTeamDict.Count;

	public MenPaiSoldierManager(MenPaiEntity menPai)
	{
		m_MenPai = menPai;
	}

	public void Update()
	{
		UpdateTeamSoldier();
	}

	public void UpdateTeamSoldier()
	{
		if (m_SoldierTeamDict.Count == 0)
		{
			return;
		}
		removeList.Clear();
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			item.Value.Update();
			if (item.Value.NeedRemove)
			{
				removeList.Add(item.Value);
			}
		}
		foreach (MenPaiSoldierTeamInfo remove in removeList)
		{
			m_SoldierTeamDict.Remove(remove.MainNpcId);
		}
	}

	public void ClearSoldierTeam(bool isWarStop = false)
	{
		if (m_SoldierTeamDict.Count == 0)
		{
			return;
		}
		if (!isWarStop)
		{
			List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
			foreach (MenPaiSoldierTeamInfo value in m_SoldierTeamDict.Values)
			{
				if (value.SoldierState == MenPaiSoldierState.战斗)
				{
					list.Add(value);
				}
			}
			if (list.Count > 0)
			{
				Singleton<MenPaiWarManager>.Instance.RemoveMenPaiTeam(list);
			}
		}
		m_SoldierTeamDict.Clear();
	}

	public List<MenPaiSoldierTeamInfo> GetTeamByTarget(int targetMenPai)
	{
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.HaveTargetMenPai && item.Value.TargetMenPaiId == targetMenPai)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void OnZhuShouMenPai(MenPaiSoldierTeamInfo info)
	{
		if (info.TargetMenPai == m_MenPai)
		{
			info.OnRemoveTeam();
			return;
		}
		if (info.TargetMenPai.IsMenRenFull())
		{
			info.SetMovePosition(info.GetRandomWayPoint(selfMenPai: false, Random.Range(0, 50)));
			return;
		}
		int remainMenRenCount = info.TargetMenPai.GetRemainMenRenCount();
		int count = info.GetAllNpc().Count;
		if (remainMenRenCount >= count)
		{
			info.OnRemoveTeam(isZhuShou: true);
			return;
		}
		info.OnNpcZhuShouTarget(remainMenRenCount);
		info.SetMovePosition(info.GetRandomWayPoint(selfMenPai: false, Random.Range(0, 50)));
	}

	public bool CheckNpcInTeam(long npcId)
	{
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.IsNpcInTeam(npcId))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsJoinWarNpc(long npcId)
	{
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.SoldierState == MenPaiSoldierState.战斗 && item.Value.IsNpcInTeam(npcId))
			{
				return true;
			}
		}
		return false;
	}

	public void AddSoldierTeam(MenPaiSoldierTeamInfo info)
	{
		if (!m_SoldierTeamDict.ContainsKey(info.MainNpcId))
		{
			m_SoldierTeamDict[info.MainNpcId] = info;
		}
	}

	public bool CreateAttckTeam()
	{
		List<long> allNpc = m_MenPai.GetAllNpc();
		int num = Random.Range(1, 4);
		if (allNpc.Count <= num)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			allNpc.RemoveAt(Random.Range(0, allNpc.Count));
		}
		int num2 = Mathf.CeilToInt(allNpc.Count / 5);
		num2 = Random.Range(1, num2 + 1);
		for (int j = 0; j < num2; j++)
		{
			List<long> list = new List<long>();
			for (int k = 0; k < 5; k++)
			{
				if (allNpc.Count == 0)
				{
					break;
				}
				int index = Random.Range(0, allNpc.Count);
				list.Add(allNpc[index]);
				allNpc.RemoveAt(index);
			}
			MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = new MenPaiSoldierTeamInfo(list[0], list, m_MenPai.m_MenPaiId, m_MenPai.m_CurEventMenPai);
			menPaiSoldierTeamInfo.SetState(MenPaiSoldierState.行军);
			AddSoldierTeam(menPaiSoldierTeamInfo);
		}
		return true;
	}

	public MenPaiSoldierTeamInfo CreateTeam(List<long> npcList = null)
	{
		if (npcList == null)
		{
			npcList = m_MenPai.GetAllNpc();
		}
		if (npcList.Count == 0)
		{
			return null;
		}
		while (npcList.Count > 5)
		{
			npcList.RemoveAt(Random.Range(0, npcList.Count));
		}
		return new MenPaiSoldierTeamInfo(npcList[0], npcList, m_MenPai.m_MenPaiId, m_MenPai.m_CurEventMenPai);
	}

	public bool CreateSupportTeam(int menPaiId)
	{
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.SoldierState == MenPaiSoldierState.驻守 && item.Value.TargetMenPai == m_MenPai)
			{
				item.Value.SetSupportTarget(menPaiId);
				return true;
			}
		}
		List<long> allNpc = m_MenPai.GetAllNpc();
		int num = Random.Range(1, 4);
		if (allNpc.Count <= num)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			allNpc.RemoveAt(Random.Range(0, allNpc.Count));
		}
		int num2 = Random.Range(1, 3);
		while (allNpc.Count > num2)
		{
			allNpc.RemoveAt(Random.Range(0, allNpc.Count));
		}
		MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = new MenPaiSoldierTeamInfo(allNpc[0], allNpc, m_MenPai.m_MenPaiId, menPaiId);
		menPaiSoldierTeamInfo.SetState(MenPaiSoldierState.支援);
		AddSoldierTeam(menPaiSoldierTeamInfo);
		return true;
	}

	public List<MenPaiSoldierTeamInfo> GetDefenderTeam()
	{
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.SoldierState == MenPaiSoldierState.待命)
			{
				list.Add(item.Value);
			}
		}
		if (list.Count == 0)
		{
			list = CreateDefenderTeam();
		}
		else if (list.Count > 5)
		{
			for (int num = list.Count - 1; num > 4; num--)
			{
				list.RemoveAt(num);
			}
		}
		return list;
	}

	private List<MenPaiSoldierTeamInfo> CreateDefenderTeam()
	{
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		List<long> allNpc = m_MenPai.GetAllNpc();
		if (m_MenPai.IsPlayerShiLi && allNpc.Count == 0)
		{
			return list;
		}
		List<long> list2 = new List<long>();
		NpcEntity npcEntity = null;
		long num = 0L;
		int num2 = 10;
		while (list2.Count < 5 && num2 > 0)
		{
			num = 0L;
			if (allNpc.Count > 0)
			{
				num = allNpc[0];
				allNpc.RemoveAt(0);
			}
			if (num == 0L)
			{
				if (m_MenPai.IsPlayerShiLi)
				{
					break;
				}
				npcEntity = Singleton<MenPaiWarManager>.Instance.CreateDefenderNpc(m_MenPai);
				if (npcEntity == null)
				{
					continue;
				}
				list2.Add(npcEntity.guid);
			}
			else
			{
				list2.Add(num);
			}
			num2--;
		}
		MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = new MenPaiSoldierTeamInfo(list2[0], list2, m_MenPai.m_MenPaiId, m_MenPai.m_MenPaiId);
		AddSoldierTeam(menPaiSoldierTeamInfo);
		list.Add(menPaiSoldierTeamInfo);
		return list;
	}

	public MenPaiSoldierTeamInfo GetSoldierTeam(long mainNpcId)
	{
		m_SoldierTeamDict.TryGetValue(mainNpcId, out var value);
		return value;
	}

	public List<MenPaiSoldierTeamInfo> GetVisibleTeam()
	{
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
		{
			if (item.Value.SoldierState != MenPaiSoldierState.战斗)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void Save(JsonWriterWrap jsonData)
	{
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("m_SoldierManager");
		jsonWriterWrap.WriteObjectStart();
		if (m_SoldierTeamDict.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_SoldierTeamDictKeys", m_SoldierTeamDict.Keys.ToList());
			foreach (KeyValuePair<long, MenPaiSoldierTeamInfo> item in m_SoldierTeamDict)
			{
				string name = $"m_SoldierTeamDictKeys_{item.Key}";
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(name);
				jsonWriterWrap2.WriteObjectStart();
				item.Value.Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		m_SoldierTeamDict.Clear();
		JsonData jsonData2 = jsonData["m_SoldierManager"];
		if (!jsonData2.ContainsKey("m_SoldierTeamDictKeys"))
		{
			return;
		}
		foreach (int item in JsonMapper.ToObject<List<int>>(jsonData2["m_SoldierTeamDictKeys"].ToString()))
		{
			string text = $"m_SoldierTeamDictKeys_{item}";
			if (jsonData2.ContainsKey(text))
			{
				MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = new MenPaiSoldierTeamInfo();
				menPaiSoldierTeamInfo.Load(jsonData2[text]);
				m_SoldierTeamDict[item] = menPaiSoldierTeamInfo;
			}
		}
	}
}
