using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class QingLouManager : Singleton<QingLouManager>
{
	public Dictionary<int, long> workers = new Dictionary<int, long>();

	public List<WorkInfo> workTime = new List<WorkInfo>();

	public List<long> staffs = new List<long>();

	public int curGotMoney;

	public int maxMoney = 50000;

	public int intervalTime = 900;

	public List<long> items = new List<long>();

	private List<float> rate = new List<float> { 2f, 1.7f, 1.3f };

	private float baseRate = 0.2f;

	private List<int> removeJobs = new List<int>();

	public void ManagedUpdate()
	{
		if (MainView.instance == null)
		{
			return;
		}
		foreach (WorkInfo item in workTime)
		{
			if (!workers.ContainsKey(item.job))
			{
				continue;
			}
			item.UpdateTime();
			if (!(item.workedTime > (double)intervalTime))
			{
				continue;
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"npc id={item.npcId}结算");
			}
			item.Reset();
			if (curGotMoney < maxMoney)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(item.npcId, mbFromUI: true) as NpcEntity;
				int num = npcEntity.m_AttriManager.GetAttriResult(AttriType.QinYi) + npcEntity.m_AttriManager.GetAttriResult(AttriType.QiYi) + npcEntity.m_AttriManager.GetAttriResult(AttriType.ShuFa) + npcEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao);
				curGotMoney += (int)((float)num * baseRate * rate[item.job / 4]);
				curGotMoney = Mathf.Clamp(curGotMoney, 0, maxMoney);
			}
			if (items.Count >= 12)
			{
				continue;
			}
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(14901L);
			if (infoByGroupID.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("掉落道具组没有14901的配置！");
				}
				break;
			}
			int index = UnityEngine.Random.Range(0, infoByGroupID.Count);
			items.Add(infoByGroupID[index].id);
		}
	}

	public void OnNpcDead(NpcEntity entity)
	{
		int jobByNpc = GetJobByNpc(entity.guid);
		if (jobByNpc >= 0)
		{
			workers.Remove(jobByNpc);
		}
		for (int num = staffs.Count - 1; num >= 0; num--)
		{
			if (staffs[num] == entity.guid)
			{
				staffs.RemoveAt(num);
				Tools.ShowItemUsedPop(string.Format(LocalString.dead2, entity.GetNpcName()));
				break;
			}
		}
		for (int num2 = workTime.Count - 1; num2 >= 0; num2--)
		{
			if (workTime[num2].npcId == entity.guid)
			{
				workTime.RemoveAt(num2);
				break;
			}
		}
	}

	public void CheckDeadNpc()
	{
		removeJobs.Clear();
		foreach (KeyValuePair<int, long> worker in workers)
		{
			if (!(WorldManager.Instance.GetEntity(worker.Value) is NpcEntity npcEntity) || npcEntity.IsDead() || !staffs.Contains(worker.Value))
			{
				removeJobs.Add(worker.Key);
			}
		}
		foreach (WorkInfo item in workTime)
		{
			if (!workers.ContainsKey(item.job))
			{
				removeJobs.Add(item.job);
			}
		}
		foreach (int removeJob in removeJobs)
		{
			if (workers.ContainsKey(removeJob))
			{
				staffs.Remove(workers[removeJob]);
				workers.Remove(removeJob);
			}
			for (int num = workTime.Count - 1; num >= 0; num--)
			{
				if (workTime[num].job == removeJob)
				{
					WorldManager.Instance.GetEntity(workTime[num].npcId);
					if (Debuger.EnableLog)
					{
						Debuger.LogError($"guid:{workTime[num].npcId}已死亡！");
					}
					workTime.RemoveAt(num);
				}
			}
		}
		for (int num2 = staffs.Count - 1; num2 >= 0; num2--)
		{
			if (!(WorldManager.Instance.GetEntity(staffs[num2]) is NpcEntity npcEntity2) || npcEntity2.IsDead())
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"guid:{staffs[num2]}已死亡！");
				}
				staffs.RemoveAt(num2);
			}
		}
	}

	public long GetNpcByJob(int jobId)
	{
		if (workers.TryGetValue(jobId, out var value))
		{
			return value;
		}
		return 0L;
	}

	public int GetJobByNpc(long npcId)
	{
		foreach (KeyValuePair<int, long> worker in workers)
		{
			if (worker.Value == npcId)
			{
				return worker.Key;
			}
		}
		return -1;
	}

	public bool HasWork(long npcId)
	{
		return GetJobByNpc(npcId) >= 0;
	}

	public void AppointEntity(long npcId, int jobId)
	{
		int jobByNpc = GetJobByNpc(npcId);
		long npcByJob = GetNpcByJob(jobId);
		if (jobByNpc == jobId)
		{
			return;
		}
		if (npcByJob > 0)
		{
			workers.Remove(jobId);
			for (int i = 0; i < workTime.Count; i++)
			{
				if (workTime[i].npcId == npcByJob)
				{
					workTime.RemoveAt(i);
					break;
				}
			}
		}
		if (jobByNpc >= 0)
		{
			for (int j = 0; j < workTime.Count; j++)
			{
				if (workTime[j].npcId == npcId)
				{
					workTime[j].job = jobId;
					break;
				}
			}
			workers.Remove(jobByNpc);
		}
		else
		{
			WorkInfo item = new WorkInfo(npcId, jobId);
			workTime.Add(item);
		}
		workers.TryAdd(jobId, npcId);
	}

	public void Deploy(long npcid)
	{
		if (!IsDeployed(npcid))
		{
			staffs.Add(npcid);
			Tools.ShowItemUsedPop(LocalString.joinqinglou);
		}
	}

	public void Fire(long npcid)
	{
		if (HasWork(npcid))
		{
			int jobByNpc = GetJobByNpc(npcid);
			workers.Remove(jobByNpc);
			for (int i = 0; i < workTime.Count; i++)
			{
				if (workTime[i].npcId == npcid)
				{
					workTime.RemoveAt(i);
					break;
				}
			}
		}
		staffs.Remove(npcid);
	}

	public bool IsDeployed(long npcId)
	{
		return staffs.Contains(npcId);
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("QingLouManager");
		jsonWriterWrap.WriteObjectStart();
		if (workers.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("workers", workers);
		}
		if (workTime.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("workTime", workTime);
		}
		if (staffs.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("staffs", staffs);
		}
		if (curGotMoney > 0)
		{
			jsonWriterWrap.WriteProperty("curGotMoney", curGotMoney);
		}
		if (items.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("items", items);
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Clear()
	{
		ReGenerateInstance();
	}

	public void Load(JsonData data)
	{
		try
		{
			workers.Clear();
			staffs.Clear();
			workTime.Clear();
			curGotMoney = 0;
			items.Clear();
			if (data.ContainsKey("QingLouManager"))
			{
				JsonData jsonData = data["QingLouManager"];
				if (jsonData.ContainsKey("workers"))
				{
					workers = JsonMapper.ToObject<Dictionary<int, long>>(jsonData["workers"].ToString());
				}
				if (jsonData.ContainsKey("staffs"))
				{
					staffs = JsonMapper.ToObject<List<long>>(jsonData["staffs"].ToString());
				}
				if (jsonData.ContainsKey("workTime"))
				{
					workTime = JsonMapper.ToObject<List<WorkInfo>>(jsonData["workTime"].ToString());
				}
				if (jsonData.ContainsKey("curGotMoney"))
				{
					curGotMoney = int.Parse(jsonData["curGotMoney"].ToString());
				}
				if (jsonData.ContainsKey("items"))
				{
					items = JsonMapper.ToObject<List<long>>(jsonData["items"].ToString());
				}
				CheckDeadNpc();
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

	public void GetIncome()
	{
		if (curGotMoney > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, curGotMoney);
			curGotMoney = 0;
		}
		foreach (long item in items)
		{
			Loot_items infoById = Loot_items.GetInfoById(item);
			int probabilityById = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(infoById.lootItemid).quality);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(infoById.lootItemid, infoById.countMin, mbPopMsgBox: true, 0, probabilityById)?.CreateData(probabilityById);
		}
		items.Clear();
		foreach (WorkInfo item2 in workTime)
		{
			item2.Reset();
		}
	}
}
