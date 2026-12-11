using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class FuBen
{
	[GameSaveKey("1")]
	public long m_NpcId;

	[GameSaveKey("2")]
	public double m_FuBenCreateTime;

	[GameSaveKey("3")]
	public double m_FuBenExpireTime;

	[GameSaveKey("4")]
	public int m_FuBenId;

	[GameSaveKey("5")]
	public double m_FuBenStartTime;

	[GameSaveKey("6")]
	public int m_CreatedSpawnPointRealId;

	[GameSaveKey("7")]
	public List<long> m_CreatedNpcIds = new List<long>();

	[GameSaveKey("8")]
	public List<long> m_KilledNpcIds = new List<long>();

	[GameSaveKey("9")]
	public int m_CurrentBo;

	[GameSaveKey("10")]
	public ulong m_FuBenUnitId;

	public FuBenPrototype m_FuBenPrototype;

	private float m_CheckBoNpcTimer;

	private static int createdCount;

	private static int removedCount;

	public bool Init(NpcEntity npcEntity)
	{
		npcEntity.m_NeedSave = true;
		npcEntity.m_bNeedSave = true;
		npcEntity.mbSaveMapPos = true;
		npcEntity.savePos = npcEntity.savePos;
		m_FuBenUnitId = Singleton<FuBenManager>.Instance.m_FuBenIdGenerator++;
		m_NpcId = npcEntity.guid;
		m_FuBenCreateTime = PlayerQuest.mainQuestTimeSecond;
		int maxLevel = Mathf.Clamp(WorldManager.Instance.m_PlayerEntity.jingjieGangLevel + 2, 0, 13);
		Mathf.Clamp(WorldManager.Instance.m_PlayerEntity.jingjieGangLevel - 2, 0, 13);
		List<FuBenPrototype> byGroupId = FuBenPrototype.GetByGroupId(npcEntity.m_NpcPrototype.miscValue);
		List<FuBenPrototype> list = byGroupId.Where((FuBenPrototype e) => e.level <= maxLevel).ToList();
		Dictionary<int, List<FuBenPrototype>> dictionary = new Dictionary<int, List<FuBenPrototype>>();
		int num = int.MaxValue;
		foreach (FuBenPrototype item in byGroupId)
		{
			if (!dictionary.ContainsKey(item.level))
			{
				dictionary[item.level] = new List<FuBenPrototype>();
			}
			dictionary[item.level].Add(item);
			if (num > item.level)
			{
				num = item.level;
			}
		}
		if (list.Count <= 0 && dictionary.ContainsKey(num))
		{
			list.AddRange(dictionary[num]);
		}
		if (list.Count > 0)
		{
			m_FuBenPrototype = list[UnityEngine.Random.Range(0, list.Count)];
		}
		else
		{
			m_FuBenPrototype = byGroupId.FirstOrDefault();
			foreach (FuBenPrototype item2 in byGroupId)
			{
				if (m_FuBenPrototype.level > item2.level)
				{
					m_FuBenPrototype = item2;
				}
			}
		}
		m_FuBenId = m_FuBenPrototype.id;
		m_CurrentBo = 0;
		return true;
	}

	public void Update()
	{
		if (m_FuBenExpireTime > 0.0 && PlayerQuest.mainQuestTimeSecond > m_FuBenExpireTime)
		{
			bool flag = true;
			if (PlayerController.Instance != null && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity && Vector3.Distance(npcEntity.savePos, PlayerController.Instance.Position) <= 50f)
			{
				flag = false;
				m_FuBenExpireTime = PlayerQuest.mainQuestTimeSecond;
			}
			if (flag)
			{
				Singleton<FuBenManager>.Instance.OnFuBenExpire(this);
				return;
			}
		}
		if (Time.time - m_CheckBoNpcTimer >= 1f)
		{
			m_CheckBoNpcTimer = Time.time;
			CheckAndRefreshNextBo();
		}
		if (IsFinish())
		{
			Singleton<FuBenManager>.Instance.OnFuBenFinish(this);
		}
	}

	public void OnStart()
	{
		m_FuBenStartTime = PlayerQuest.mainQuestTimeSecond;
		if (m_FuBenPrototype.limitTime > 0f)
		{
			m_FuBenExpireTime = PlayerQuest.mainQuestTimeSecond + (double)m_FuBenPrototype.limitTime;
		}
		RefreshNextBo();
	}

	public void RefreshNextBo()
	{
		AppGame.Instance.StartCoroutine(RefreshNextBoIE());
	}

	private void addCreatedCount(int cnt)
	{
		createdCount += cnt;
		LogCreateAndRemove();
	}

	private void addRemovedCount(int cnt)
	{
		removedCount += cnt;
		LogCreateAndRemove();
	}

	private void LogCreateAndRemove()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogWarning("[副本]创建NPC总数:" + createdCount + "  删除NPC总数:" + removedCount + "  差值:" + (createdCount - removedCount) + " 时间:" + DateTime.Now);
		}
	}

	private IEnumerator RefreshNextBoIE()
	{
		yield return null;
		m_CurrentBo++;
		if (IsFinish())
		{
			yield break;
		}
		int index = m_CurrentBo - 1;
		m_CreatedNpcIds.Clear();
		m_KilledNpcIds.Clear();
		FuBenPrototype.NpcTemplateAndCount npcTemplateAndCount = m_FuBenPrototype.NpcTemplateAndCountList[index];
		List<int> spawnPointIdList = m_FuBenPrototype.spawnPointIdList;
		List<int> npcTemplateIds = npcTemplateAndCount.npcTemplateIds;
		for (int i = 0; i < npcTemplateAndCount.count; i++)
		{
			int spawnPointId = spawnPointIdList[UnityEngine.Random.Range(0, spawnPointIdList.Count)];
			int npcProtoId = npcTemplateIds[UnityEngine.Random.Range(0, npcTemplateIds.Count)];
			int num = RandomNpcManager.Instance.SingleRefreshByCostomNpcId(spawnPointId, npcProtoId);
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(num);
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item in npcGuidListRef)
				{
					m_CreatedNpcIds.Add(item.guid);
				}
			}
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			yield return null;
		}
		addCreatedCount(m_CreatedNpcIds.Count);
	}

	public void CheckAndRefreshNextBo()
	{
		if (!IsFinish() && IsFinishCurrentBo())
		{
			RefreshNextBo();
		}
	}

	public bool IsFinishCurrentBo()
	{
		foreach (long createdNpcId in m_CreatedNpcIds)
		{
			if (!m_KilledNpcIds.Contains(createdNpcId) && (!(WorldManager.Instance.GetEntity(createdNpcId) is NpcEntity npcEntity) || npcEntity.IsDead()))
			{
				m_KilledNpcIds.Add(createdNpcId);
			}
		}
		if (m_KilledNpcIds.Count == m_CreatedNpcIds.Count)
		{
			return true;
		}
		return false;
	}

	public bool IsFinish()
	{
		if (m_CurrentBo - 1 >= m_FuBenPrototype.NpcTemplateAndCountList.Count && IsFinishCurrentBo())
		{
			return true;
		}
		return false;
	}

	public void OnFinish()
	{
	}

	public void OnExpire()
	{
	}

	public void OnRemove()
	{
		if (m_CreatedNpcIds.Count > 0)
		{
			foreach (long item in m_CreatedNpcIds.Except(m_KilledNpcIds).ToList())
			{
				WorldManager.Instance.RemoveEntity(item, force: false, bSaveDeadEntity: false);
			}
		}
		addRemovedCount(m_CreatedNpcIds.Count);
		WorldManager.Instance.RemoveEntityEndOfFrame(m_NpcId);
	}

	public float GetFuBenRemainTime()
	{
		return Mathf.Max(0f, (float)(m_FuBenExpireTime - PlayerQuest.mainQuestTimeSecond));
	}

	public void OnNpcDead(NpcEntity npcEntity)
	{
		if (m_CreatedNpcIds.Contains(npcEntity.guid) && !m_KilledNpcIds.Contains(npcEntity.guid))
		{
			m_KilledNpcIds.Add(npcEntity.guid);
		}
		CheckAndRefreshNextBo();
	}

	public void Save(JsonWriterWrap itemData)
	{
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_NpcId"), m_NpcId);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenCreateTime"), m_FuBenCreateTime);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenExpireTime"), m_FuBenExpireTime);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenId"), m_FuBenId);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenStartTime"), m_FuBenStartTime);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_CreatedSpawnPointRealId"), m_CreatedSpawnPointRealId);
		itemData.WritePropertyJson(Tools.GetGameSaveKey(this, "m_CreatedNpcIds"), m_CreatedNpcIds);
		itemData.WritePropertyJson(Tools.GetGameSaveKey(this, "m_KilledNpcIds"), m_KilledNpcIds);
		itemData.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenUnitId"), m_FuBenUnitId.ToString());
	}

	public void Load(JsonData jsonData)
	{
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_NpcId")))
		{
			m_NpcId = (int)jsonData[Tools.GetGameSaveKey(this, "m_NpcId")];
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenCreateTime")))
		{
			m_FuBenCreateTime = double.Parse(jsonData[Tools.GetGameSaveKey(this, "m_FuBenCreateTime")].ToString());
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenExpireTime")))
		{
			m_FuBenExpireTime = double.Parse(jsonData[Tools.GetGameSaveKey(this, "m_FuBenExpireTime")].ToString());
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenId")))
		{
			m_FuBenId = (int)jsonData[Tools.GetGameSaveKey(this, "m_FuBenId")];
			m_FuBenPrototype = FuBenPrototype.GetById(m_FuBenId);
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenStartTime")))
		{
			m_FuBenStartTime = double.Parse(jsonData[Tools.GetGameSaveKey(this, "m_FuBenStartTime")].ToString());
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_CreatedSpawnPointRealId")))
		{
			m_CreatedSpawnPointRealId = (int)jsonData[Tools.GetGameSaveKey(this, "m_CreatedSpawnPointRealId")];
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_CreatedNpcIds")))
		{
			m_CreatedNpcIds = JsonMapper.ToObject<List<long>>(jsonData[Tools.GetGameSaveKey(this, "m_CreatedNpcIds")].ToString());
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_KilledNpcIds")))
		{
			m_KilledNpcIds = JsonMapper.ToObject<List<long>>(jsonData[Tools.GetGameSaveKey(this, "m_KilledNpcIds")].ToString());
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenUnitId")))
		{
			m_FuBenUnitId = ulong.Parse(jsonData[Tools.GetGameSaveKey(this, "m_FuBenUnitId")].ToString());
		}
	}
}
