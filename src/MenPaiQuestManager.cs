using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiQuestManager
{
	private MenPaiEntity m_MenPai;

	public Dictionary<int, List<MenPaiQuest>> m_QuestDir = new Dictionary<int, List<MenPaiQuest>>();

	public List<MenPaiQuest> m_ExperienceList = new List<MenPaiQuest>();

	public double lastTimeRewards;

	public double lastMainQuestTimeSecond;

	public int m_MaxQuestCount = 8;

	public int andingThreshold = 70;

	public float andingMax = 0.5f;

	public MenPaiQuestManager(MenPaiEntity menPai)
	{
		m_MenPai = menPai;
	}

	public void UpdateQuest()
	{
		if (lastTimeRewards == 0.0)
		{
			lastTimeRewards = AppGame.Instance.GetRealGamePassTime();
		}
		int num = Mathf.CeilToInt((float)((double)AppGame.Instance.GetRealGamePassTime() - lastTimeRewards) / 900f) - 1;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				AddMenPaiEvent();
			}
			UpdateAttriDeduct();
			lastTimeRewards = AppGame.Instance.GetRealGamePassTime();
			lastMainQuestTimeSecond = AppGame.Instance.GetMainQuestTime();
		}
	}

	private void AddMenPaiEvent()
	{
		int num = UnityEngine.Random.Range(1, 4);
		List<MenPaiQuestProtype> infoByGroup = MenPaiQuestProtype.GetInfoByGroup(MenPaiQuestGroupType.事件);
		List<MenPaiQuest> list = new List<MenPaiQuest>();
		for (int i = 0; i < num; i++)
		{
			MenPaiQuest menPaiQuest = new MenPaiQuest();
			menPaiQuest.protypeId = infoByGroup[UnityEngine.Random.Range(0, infoByGroup.Count)].id;
			list.Add(menPaiQuest);
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].StartQuest();
			list[j].startTime = lastMainQuestTimeSecond;
			list[j].Finish();
		}
	}

	private void UpdateAttriDeduct()
	{
		MenPaiQuest menPaiQuest = new MenPaiQuest();
		menPaiQuest.protypeId = 6666;
		int curAttri = m_MenPai.AttriManager.GetCurAttri(MenPaiAttriType.人数);
		menPaiQuest.rewards2 = new int[3]
		{
			0,
			4,
			-curAttri
		};
		menPaiQuest.StartQuest();
		menPaiQuest.startTime = lastMainQuestTimeSecond;
		menPaiQuest.Finish();
		MenPaiQuest menPaiQuest2 = new MenPaiQuest();
		menPaiQuest2.protypeId = 6667;
		menPaiQuest2.rewards2 = new int[3]
		{
			0,
			5,
			-curAttri
		};
		menPaiQuest2.StartQuest();
		menPaiQuest2.startTime = lastMainQuestTimeSecond;
		menPaiQuest2.Finish();
		int curAttri2 = m_MenPai.AttriManager.GetCurAttri(MenPaiAttriType.安定);
		if (curAttri2 < andingThreshold)
		{
			float num = Mathf.Min((float)(curAttri2 - andingThreshold) * 1f / (float)andingThreshold, andingMax);
			int num2 = (int)((float)m_MenPai.AttriManager.GetCurAttri(MenPaiAttriType.人数) * num);
			MenPaiQuest menPaiQuest3 = new MenPaiQuest();
			menPaiQuest3.protypeId = 6668;
			menPaiQuest3.rewards2 = new int[3]
			{
				0,
				6,
				-num2
			};
			menPaiQuest3.StartQuest();
			menPaiQuest3.startTime = lastMainQuestTimeSecond;
			menPaiQuest3.Finish();
		}
		MenPaiShopStoreData menPaiStoreData = Singleton<ShopStoreSystem>.Instance.GetMenPaiStoreData(MenPai.GetInfoById(MenPaiView.MenPaiEntity.m_MenPaiId).shop);
		List<MenPaiShopStoreItemData> list = new List<MenPaiShopStoreItemData>();
		foreach (KeyValuePair<int, List<MenPaiShopStoreItemData>> item in menPaiStoreData.shopProtoDir)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				list.Add(item.Value[i]);
			}
		}
		List<MenPaiCangBaoGeListAdapterModle> list2 = list.Select((MenPaiShopStoreItemData e) => new MenPaiCangBaoGeListAdapterModle(e)).ToList();
		int num3 = 2;
		if (m_MenPai.GetBuildLevelByType(MenPaiBuildType.杏林堂) <= 3)
		{
			num3 = 2;
		}
		else if (m_MenPai.GetBuildLevelByType(MenPaiBuildType.杏林堂) <= 7)
		{
			num3 = 3;
		}
		else if (m_MenPai.GetBuildLevelByType(MenPaiBuildType.杏林堂) <= 10)
		{
			num3 = 4;
		}
		else if (m_MenPai.GetBuildLevelByType(MenPaiBuildType.杏林堂) <= 11)
		{
			num3 = 5;
		}
		int num4 = UnityEngine.Random.Range(0, list2.Count);
		if (num4 < list2.Count)
		{
			long pProtoId = list2[num4].data.item.m_pProtoId;
			MenPaiQuest menPaiQuest4 = new MenPaiQuest();
			menPaiQuest4.protypeId = 6669;
			menPaiQuest4.rewards2 = new int[3]
			{
				1,
				(int)pProtoId,
				num3
			};
			menPaiQuest4.StartQuest();
			menPaiQuest4.startTime = lastMainQuestTimeSecond;
			menPaiQuest4.Finish();
		}
	}

	public bool IsQuestNpc(long npcid)
	{
		List<MenPaiQuestGroupType> list = new List<MenPaiQuestGroupType>
		{
			MenPaiQuestGroupType.发展,
			MenPaiQuestGroupType.纳贤,
			MenPaiQuestGroupType.天工,
			MenPaiQuestGroupType.坊堂
		};
		for (int i = 0; i < list.Count; i++)
		{
			List<MenPaiQuest> questByGroup = GetQuestByGroup(list[i]);
			for (int j = 0; j < questByGroup.Count; j++)
			{
				if (questByGroup[j].npcId == npcid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CheckAllQuestRewards()
	{
		foreach (KeyValuePair<int, List<MenPaiQuest>> item in m_QuestDir)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				item.Value[i].CheckFinishCount();
			}
		}
	}

	public void RemoveAllQuestNew()
	{
		foreach (KeyValuePair<int, List<MenPaiQuest>> item in m_QuestDir)
		{
			if (item.Key < 4)
			{
				item.Value.Clear();
			}
		}
	}

	public List<MenPaiQuest> GetQuestByGroup(MenPaiQuestGroupType _group)
	{
		if (!m_QuestDir.ContainsKey((int)_group))
		{
			List<MenPaiQuest> value = new List<MenPaiQuest>();
			_ = 4;
			m_QuestDir.Add((int)_group, value);
		}
		for (int num = m_QuestDir[(int)_group].Count - 1; num >= 0; num--)
		{
			m_QuestDir[(int)_group][num].CheckRemove();
		}
		return m_QuestDir[(int)_group];
	}

	private static void InitQuestList(int group, List<MenPaiQuest> list)
	{
		List<MenPaiQuestProtype> list2 = new List<MenPaiQuestProtype>();
		list2.AddRange(MenPaiQuestProtype.groupDir[group]);
		int buildLevelByType = PlayerController.Instance.m_PlayerEntity.GetMenPai().GetBuildLevelByType((MenPaiBuildType)group);
		int num = 1;
		int num2 = 0;
		switch (buildLevelByType)
		{
		case 1:
		case 2:
			num2 = 0;
			num = 1;
			break;
		case 3:
		case 4:
		case 5:
			num2 = 0;
			num = 2;
			break;
		case 6:
		case 7:
			num2 = 1;
			num = 2;
			break;
		case 8:
		case 9:
			num2 = 1;
			num = 3;
			break;
		case 10:
		case 11:
			num2 = 2;
			num = 3;
			break;
		}
		for (int num3 = list2.Count - 1; num3 >= 0; num3--)
		{
			if (list2[num3].difficulty < num2 || list2[num3].difficulty > num)
			{
				list2.RemoveAt(num3);
			}
		}
		for (int i = 0; i < 5; i++)
		{
			MenPaiQuest menPaiQuest = new MenPaiQuest();
			MenPaiQuestProtype menPaiQuestProtype = list2[UnityEngine.Random.Range(0, list2.Count)];
			menPaiQuest.protypeId = menPaiQuestProtype.id;
			list2.Remove(menPaiQuestProtype);
			list.Add(menPaiQuest);
		}
	}

	public MenPaiQuest GetRandomQuest(MenPaiQuestGroupType _group)
	{
		List<MenPaiQuestProtype> list = new List<MenPaiQuestProtype>();
		list.AddRange(MenPaiQuestProtype.groupDir[(int)_group]);
		for (int i = 0; i < m_QuestDir[(int)_group].Count; i++)
		{
			list.Remove(m_QuestDir[(int)_group][i].GetProtype());
		}
		int buildLevelByType = PlayerController.Instance.m_PlayerEntity.GetMenPai().GetBuildLevelByType((MenPaiBuildType)_group);
		int num = 1;
		int num2 = 0;
		switch (buildLevelByType)
		{
		case 1:
		case 2:
			num2 = 0;
			num = 1;
			break;
		case 3:
		case 4:
		case 5:
			num2 = 0;
			num = 2;
			break;
		case 6:
		case 7:
			num2 = 1;
			num = 2;
			break;
		case 8:
		case 9:
			num2 = 1;
			num = 3;
			break;
		case 10:
		case 11:
			num2 = 2;
			num = 3;
			break;
		}
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			if (list[num3].difficulty < num2 || list[num3].difficulty > num)
			{
				list.RemoveAt(num3);
			}
		}
		MenPaiQuest menPaiQuest = new MenPaiQuest();
		MenPaiQuestProtype menPaiQuestProtype = list[UnityEngine.Random.Range(0, list.Count)];
		menPaiQuest.protypeId = menPaiQuestProtype.id;
		return menPaiQuest;
	}

	public bool CheckCanAddQuest()
	{
		List<MenPaiQuest> list = new List<MenPaiQuest>();
		list.AddRange(GetQuestByGroup(MenPaiQuestGroupType.纳贤));
		list.AddRange(GetQuestByGroup(MenPaiQuestGroupType.发展));
		list.AddRange(GetQuestByGroup(MenPaiQuestGroupType.天工));
		return list.Count < m_MaxQuestCount;
	}

	public void AddQuest(MenPaiQuestGroupType _group, MenPaiQuest data)
	{
		if (!m_QuestDir.ContainsKey((int)_group))
		{
			m_QuestDir.Add((int)_group, new List<MenPaiQuest>());
		}
		m_QuestDir[(int)_group].Add(data);
	}

	public void RemoveQuestByGuid(long _guid)
	{
		foreach (KeyValuePair<int, List<MenPaiQuest>> item in m_QuestDir)
		{
			for (int num = item.Value.Count - 1; num >= 0; num--)
			{
				if (item.Value[num].npcId == _guid)
				{
					item.Value.Remove(item.Value[num]);
				}
			}
		}
	}

	public void RemoveQuest(MenPaiQuestGroupType _group, MenPaiQuest data)
	{
		m_ExperienceList.Add(data);
		if (!m_QuestDir.ContainsKey((int)_group))
		{
			return;
		}
		for (int i = 0; i < m_QuestDir[(int)_group].Count; i++)
		{
			if (m_QuestDir[(int)_group][i].Equals(data) || m_QuestDir[(int)_group][i].npcId == data.npcId)
			{
				m_QuestDir[(int)_group].Remove(m_QuestDir[(int)_group][i]);
				break;
			}
		}
	}

	public void RemoveWarQuest()
	{
		m_QuestDir.Remove(8);
		m_QuestDir.Remove(9);
		m_QuestDir.Remove(7);
		m_QuestDir.Remove(4);
	}

	public void CheckQuest()
	{
		List<MenPaiQuest> list = new List<MenPaiQuest>();
		foreach (MenPaiQuest item in GetQuestByGroup(MenPaiQuestGroupType.发展))
		{
			if (item.protypeId == 1301)
			{
				list.Add(item);
			}
		}
		foreach (MenPaiQuest item2 in GetQuestByGroup(MenPaiQuestGroupType.天工))
		{
			if (item2.protypeId == 1501)
			{
				list.Add(item2);
			}
		}
		foreach (MenPaiQuest item3 in list)
		{
			m_QuestDir[item3.GetProtype().group].Remove(item3);
		}
		List<MenPaiQuest> list2 = new List<MenPaiQuest>();
		list2.AddRange(GetQuestByGroup(MenPaiQuestGroupType.纳贤));
		list2.AddRange(GetQuestByGroup(MenPaiQuestGroupType.发展));
		list2.AddRange(GetQuestByGroup(MenPaiQuestGroupType.天工));
		list2.AddRange(GetQuestByGroup(MenPaiQuestGroupType.坊堂));
		foreach (MenPaiQuest item4 in list2)
		{
			if (!m_MenPai.HaveWorker(item4.npcId))
			{
				m_QuestDir[item4.GetProtype().group].Remove(item4);
			}
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		if (m_QuestDir.Count <= 0)
		{
			return;
		}
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("m_QuestManager");
		jsonWriterWrap.WriteObjectStart();
		foreach (KeyValuePair<int, List<MenPaiQuest>> item in m_QuestDir)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(item.Key.ToString());
			jsonWriterWrap2.WriteObjectStart();
			jsonWriterWrap2.WritePropertyJson("list", item.Value);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		m_QuestDir.Clear();
		JsonData jsonData2 = jsonData["m_QuestManager"];
		try
		{
			foreach (string key in jsonData2.Keys)
			{
				if (key == "m_MenPaiQuestKyes" || key == "m_MenPaiQuestKeys")
				{
					continue;
				}
				List<MenPaiQuest> list = JsonMapper.ToObject<List<MenPaiQuest>>(jsonData2[key]["list"].ToString());
				foreach (MenPaiQuest item in list)
				{
					item.Transform();
				}
				int result = 0;
				if (!int.TryParse(key, out result))
				{
					string[] array = key.Split('_');
					if (array.Length == 2)
					{
						result = int.Parse(array[1]);
					}
				}
				m_QuestDir[result] = list;
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}
}
