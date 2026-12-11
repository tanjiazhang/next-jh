using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.VisualScripting;
using UnityEngine;

public class EntrustGlobalManager : Excalibur.Singleton<EntrustGlobalManager>
{
	private List<EntrustManager> m_WaitRemove = new List<EntrustManager>();

	private List<EntrustManager> m_WaitAdd = new List<EntrustManager>();

	private List<EntrustManager> m_DoingEntrusts = new List<EntrustManager>();

	public List<EntrustInfo> m_FinishedEntrust = new List<EntrustInfo>();

	public List<long> m_FinishedEntrustIds = new List<long>();

	public List<EntrustInfo> m_FialedEntrust = new List<EntrustInfo>();

	public HashSet<long> m_ClosedEntrustId = new HashSet<long>();

	public Dictionary<int, int> m_DayAreaEntrustCountDic = new Dictionary<int, int>();

	public Dictionary<int, int> m_QuYuLastRefreshTime = new Dictionary<int, int>();

	public List<int> m_FinishedGroups = new List<int>();

	private float m_LastCheckFinishTime;

	public new void Init()
	{
		m_FinishedEntrust.Clear();
		m_DoingEntrusts.Clear();
		m_FialedEntrust.Clear();
		m_QuYuLastRefreshTime.Clear();
	}

	public void ManagerUpdate()
	{
		if (m_WaitAdd.Count > 0)
		{
			foreach (EntrustManager item in m_WaitAdd)
			{
				AddEntrust(item);
			}
			m_WaitAdd.Clear();
		}
		if (m_WaitRemove.Count > 0)
		{
			foreach (EntrustManager item2 in m_WaitRemove)
			{
				m_DoingEntrusts.Remove(item2);
			}
			m_WaitRemove.Clear();
			NotifyUI();
		}
		if (m_DoingEntrusts.Count <= 0)
		{
			return;
		}
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.ManagerUpdate();
		}
		if (!(Time.time - m_LastCheckFinishTime > 2f))
		{
			return;
		}
		foreach (EntrustManager doingEntrust2 in m_DoingEntrusts)
		{
			if (!doingEntrust2.m_LastCanFinish)
			{
				doingEntrust2.CanFinishEntrust(doingEntrust2.m_CurrentEntrustEventId);
			}
		}
		m_LastCheckFinishTime = Time.time;
	}

	public void AddEntrust(EntrustManager entrustManager)
	{
		if (!m_DoingEntrusts.Contains(entrustManager))
		{
			m_DoingEntrusts.Add(entrustManager);
		}
		NotifyUI();
	}

	public bool CheckSameTypeEntrust(int type)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (EntrstManagerToEntrustInfo(doingEntrust).m_WaitLifeSkillUseAttritype == type)
			{
				return true;
			}
		}
		return false;
	}

	public void AddEntrustFromThread(EntrustManager entrustManager)
	{
		m_WaitAdd.Add(entrustManager);
	}

	public void RemoveEntrust(EntrustManager entrustManager)
	{
		m_WaitRemove.Add(entrustManager);
	}

	public void AcceptEntrust(EntrustManager entrustManager)
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("AcceptEntrust {0}", entrustManager.m_CurrentEntrustEventId);
		}
		NotifyUI();
	}

	public void FinishEntrust(EntrustManager entrustManager)
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("FinishEntrust {0}", entrustManager.m_CurrentEntrustEventId);
		}
		if (!m_FinishedEntrustIds.Contains(entrustManager.m_CurrentEntrustEventId))
		{
			m_FinishedEntrustIds.Add(entrustManager.m_CurrentEntrustEventId);
		}
		int sectid = entrustManager.m_UnitEntity.sectid;
		if (!WorldManager.Instance.m_PlayerEntity.m_MenPaiEntrustFinisheCount.ContainsKey(sectid))
		{
			WorldManager.Instance.m_PlayerEntity.m_MenPaiEntrustFinisheCount[sectid] = 0;
		}
		WorldManager.Instance.m_PlayerEntity.m_MenPaiEntrustFinisheCount[sectid]++;
		EntrustEventPrototype currentEntrustEvent = entrustManager.m_CurrentEntrustEvent;
		if (currentEntrustEvent.group > 0 && !m_FinishedGroups.Contains(currentEntrustEvent.group))
		{
			m_FinishedGroups.Add(currentEntrustEvent.group);
		}
		Excalibur.Singleton<MenPaiManager>.Instance?.OnEntrustFinished(entrustManager);
		EntrustInfo entrustInfo = EntrstManagerToEntrustInfo(entrustManager);
		entrustInfo.m_FinishTime = PlayerQuest.mainQuestTimeSecond;
		m_FinishedEntrust.Add(entrustInfo);
		NotifyUI();
	}

	public void FailEntrust(EntrustManager entrustManager)
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("FailEntrust {0}", entrustManager.m_CurrentEntrustEventId);
		}
		_ = entrustManager.m_CurrentEntrustEvent;
		Excalibur.Singleton<MenPaiManager>.Instance?.OnEntrustFailed(entrustManager);
		EntrustInfo entrustInfo = EntrstManagerToEntrustInfo(entrustManager);
		entrustInfo.m_FailedTime = PlayerQuest.mainQuestTimeSecond;
		m_FialedEntrust.Add(entrustInfo);
		NotifyUI();
	}

	public void NotifyUI()
	{
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			MainView.instance?.RefreshQuest();
		});
	}

	public EntrustInfo EntrstManagerToEntrustInfo(EntrustManager entrustManager)
	{
		EntrustInfo entrustInfo = new EntrustInfo();
		entrustInfo.m_AcceptTime = entrustManager.m_CurrentEntrustAcceptTime;
		entrustInfo.m_EntrustId = entrustManager.m_CurrentEntrustEventId;
		entrustInfo.m_NpcId = entrustManager.m_UnitEntity.guid;
		entrustInfo.m_NpcName = entrustManager.m_UnitEntity.GetNpcName();
		entrustInfo.m_WaitEntrustTargetItemId = entrustManager.GetDialogItemId();
		entrustInfo.m_WaitEntrustTargetItemCount = entrustManager.GetDialogItemCount();
		entrustInfo.m_WaitEntrustTargetItemMatchCount = entrustManager.GetDialogItemMatchCount();
		entrustInfo.m_WaitEntrustTargetNpcId = entrustManager.m_WaitEntrustTargetNpcId;
		entrustInfo.m_WaitLifeSkillUseAttritype = entrustManager.m_WaitLifeSkillUseAttritype;
		entrustInfo.m_WaitLifeSkillUseAttritypeCount = entrustManager.m_WaitLifeSkillUseAttritypeCount;
		entrustInfo.m_WaitEntrustKillNpcSwapointIdCount = entrustManager.m_WaitEntrustKillNpcSwapointIdCount;
		entrustInfo.m_RewardItems.AddRange(entrustManager.m_RewardItems);
		entrustInfo.m_RewardAttris.AddRange(entrustManager.m_RewardAttris);
		entrustInfo.m_ZuiZhong = entrustManager.ZhuiZong;
		entrustInfo.m_EntrustManager = entrustManager;
		entrustInfo.m_CanFinish = entrustManager.CanFinishEntrust(entrustManager.m_CurrentEntrustEventId);
		return entrustInfo;
	}

	public bool IsMaxAcceptEntrustCount()
	{
		if (m_DoingEntrusts.Count >= 20)
		{
			return true;
		}
		return false;
	}

	public List<EntrustInfo> GetAllEntrustInfos()
	{
		List<EntrustInfo> list = new List<EntrustInfo>();
		list.AddRange(m_FinishedEntrust);
		list.AddRange(m_DoingEntrusts.Select(delegate(EntrustManager e)
		{
			EntrustInfo entrustInfo = EntrstManagerToEntrustInfo(e);
			entrustInfo.m_FinishTime = 0.0;
			entrustInfo.m_FailedTime = 0.0;
			return entrustInfo;
		}));
		list.Sort((EntrustInfo v1, EntrustInfo v2) => (v1.m_AcceptTime > v2.m_AcceptTime) ? 1 : 0);
		return list;
	}

	public List<EntrustInfo> GetDoingZuiZhongEntrustInfo()
	{
		List<EntrustInfo> list = new List<EntrustInfo>();
		list.AddRange(from e in m_DoingEntrusts.Select(delegate(EntrustManager e)
			{
				EntrustInfo entrustInfo = EntrstManagerToEntrustInfo(e);
				entrustInfo.m_FinishTime = 0.0;
				entrustInfo.m_FailedTime = 0.0;
				return entrustInfo;
			})
			where e.m_ZuiZhong
			select e);
		list.Sort((EntrustInfo v1, EntrustInfo v2) => (v1.m_AcceptTime > v2.m_AcceptTime) ? 1 : 0);
		return list;
	}

	public List<EntrustInfo> GetDoingEntrustInfos()
	{
		List<EntrustInfo> list = new List<EntrustInfo>();
		list.AddRange(m_DoingEntrusts.Select(delegate(EntrustManager e)
		{
			EntrustInfo entrustInfo = EntrstManagerToEntrustInfo(e);
			entrustInfo.m_FinishTime = 0.0;
			entrustInfo.m_FailedTime = 0.0;
			return entrustInfo;
		}));
		list.Sort((EntrustInfo v1, EntrustInfo v2) => (v1.m_AcceptTime > v2.m_AcceptTime) ? 1 : 0);
		return list;
	}

	public void DoNpcChatEntrust(int guid)
	{
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			npcEntity.m_EntrustManager?.OnNpcChatEntrust();
		}
	}

	public bool IsEntrustIdAccepted(long entrustId)
	{
		return m_DoingEntrusts.Where((EntrustManager e) => e.m_CurrentEntrustEventId == entrustId).Count() > 0;
	}

	public bool IsEntrustIdAccepted(EntrustManager entrustManager)
	{
		return m_DoingEntrusts.Where((EntrustManager e) => e == entrustManager).Count() > 0;
	}

	public bool IsEntrustIdFinished(long entrustId)
	{
		return m_FinishedEntrustIds.Contains(entrustId);
	}

	public bool IsEntrustIdClosed(long entrustId)
	{
		return m_ClosedEntrustId.Contains(entrustId);
	}

	public EntrustInfo GetEntrustState(long _id)
	{
		List<EntrustInfo> doingEntrustInfos = Excalibur.Singleton<EntrustGlobalManager>.Instance.GetDoingEntrustInfos();
		for (int i = 0; i < doingEntrustInfos.Count; i++)
		{
			if (doingEntrustInfos[i].m_EntrustId == _id)
			{
				return doingEntrustInfos[i];
			}
		}
		return null;
	}

	public bool IsEntrustCanFinish(EntrustManager entrustManager)
	{
		return entrustManager.CanFinishEntrust(entrustManager.m_CurrentEntrustEventId);
	}

	public void ForceKillEntrust(int entrustId)
	{
		if (!m_ClosedEntrustId.Contains(entrustId))
		{
			m_ClosedEntrustId.Add(entrustId);
		}
		if (IsEntrustIdAccepted(entrustId))
		{
			EntrustManager entrustManager = m_DoingEntrusts.Where((EntrustManager e) => e.m_CurrentEntrustEventId == entrustId).FirstOrDefault();
			RemoveEntrust(entrustManager);
			entrustManager.ForceFinishEntrustDoNothing();
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnEntrustFinish();
		}
	}

	public void SetEntrustZhiYing(EntrustManager entrustManager)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.m_IsZhiYing = false;
			if (doingEntrust == entrustManager)
			{
				doingEntrust.m_IsZhiYing = true;
			}
		}
	}

	public EntrustManager GetNeedZhiYingEntrust()
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.m_IsZhiYing)
			{
				return doingEntrust;
			}
		}
		return null;
	}

	public List<EntrustManager> GetNeedZhuiZhongEntrusts()
	{
		List<EntrustManager> list = new List<EntrustManager>();
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.ZhuiZong)
			{
				list.Add(doingEntrust);
			}
		}
		return list;
	}

	public bool CheckNpcIsEntrustTarget(NpcEntity npcEntity)
	{
		if (m_DoingEntrusts.Count > 0)
		{
			CheckNpcIsTargetPo checkNpcIsTargetPo = new CheckNpcIsTargetPo
			{
				npcEntity = npcEntity,
				isTarget = false
			};
			foreach (EntrustManager doingEntrust in m_DoingEntrusts)
			{
				if (doingEntrust.GetZhiYingTargetPos(out var _, fromCache: false, checkNpcIsTargetPo) && checkNpcIsTargetPo.isTarget)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckNpsIsNeedQieCuo(NpcEntity npcEntity)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.m_CurrentEntrustEvent != null && doingEntrust.m_WaitEntrustTargetNpcId == npcEntity.guid && (doingEntrust.m_CurrentEntrustEvent.eventType == 28 || doingEntrust.m_CurrentEntrustEvent.eventType == 29))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckNpsIsNeedJueDou(NpcEntity npcEntity)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.m_CurrentEntrustEvent != null && doingEntrust.m_WaitEntrustTargetNpcId == npcEntity.guid && doingEntrust.m_CurrentEntrustEvent.eventType == 27)
			{
				return true;
			}
		}
		return false;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("m_FinishedEntrust_Count", m_FinishedEntrust.Count);
		for (int i = 0; i < m_FinishedEntrust.Count; i++)
		{
			string name = $"m_FinishedEntrust_{i}";
			JsonWriterWrap jsonWriterWrap = data.NewJsonData(name);
			jsonWriterWrap.WriteObjectStart();
			m_FinishedEntrust[i].Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		data.WriteProperty("m_FialedEntrust_Count", m_FialedEntrust.Count);
		for (int j = 0; j < m_FialedEntrust.Count; j++)
		{
			string name2 = $"m_FialedEntrust_{j}";
			JsonWriterWrap jsonWriterWrap2 = data.NewJsonData(name2);
			jsonWriterWrap2.WriteObjectStart();
			m_FialedEntrust[j].Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		data.WritePropertyJson("m_DayAreaEntrustCountDic", m_DayAreaEntrustCountDic);
		data.WritePropertyJson("m_FinishedEntrustIds", m_FinishedEntrustIds);
		data.WritePropertyJson("m_ClosedEntrustId", m_ClosedEntrustId.ToList());
		data.WritePropertyJson("m_QuYuLastRefreshTime", m_QuYuLastRefreshTime);
		if (m_FinishedGroups.Count > 0)
		{
			data.WritePropertyJson("m_FinishedGroups", m_FinishedGroups);
		}
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_FinishedEntrust_Count"))
		{
			int num = (int)data["m_FinishedEntrust_Count"];
			for (int i = 0; i < num; i++)
			{
				string text = $"m_FinishedEntrust_{i}";
				if (data.ContainsKey(text))
				{
					EntrustInfo entrustInfo = new EntrustInfo();
					entrustInfo.Load(data[text]);
					m_FinishedEntrust.Add(entrustInfo);
				}
			}
		}
		if (data.ContainsKey("m_FialedEntrust_Count"))
		{
			int num2 = (int)data["m_FialedEntrust_Count"];
			for (int j = 0; j < num2; j++)
			{
				string text2 = $"m_FialedEntrust_{j}";
				if (data.ContainsKey(text2))
				{
					EntrustInfo entrustInfo2 = new EntrustInfo();
					entrustInfo2.Load(data[text2]);
					m_FialedEntrust.Add(entrustInfo2);
				}
			}
		}
		if (data.ContainsKey("m_DayAreaEntrustCountDic"))
		{
			m_DayAreaEntrustCountDic = JsonMapper.ToObject<Dictionary<int, int>>(data["m_DayAreaEntrustCountDic"].ToString());
		}
		if (data.ContainsKey("m_FinishedEntrustIds"))
		{
			m_FinishedEntrustIds = JsonMapper.ToObject<List<long>>(data["m_FinishedEntrustIds"].ToString());
		}
		if (data.ContainsKey("m_ClosedEntrustId"))
		{
			m_ClosedEntrustId = Enumerable.ToHashSet(JsonMapper.ToObject<List<long>>(data["m_ClosedEntrustId"].ToString()));
		}
		if (data.ContainsKey("m_QuYuLastRefreshTime"))
		{
			m_QuYuLastRefreshTime = JsonMapper.ToObject<Dictionary<int, int>>(data["m_QuYuLastRefreshTime"].ToString());
		}
		if (data.ContainsKey("m_FinishedGroups"))
		{
			m_FinishedGroups = JsonMapper.ToObject<List<int>>(data["m_FinishedGroups"].ToString());
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}

	public void OnNpcDead(UnitController attacker, UnitController unitController)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckTargetNpcDead(attacker, unitController);
		}
		NotifyUI();
	}

	public void OnNpcWin(UnitController attacker, UnitController unitController)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckTargetNpcWin(attacker, unitController);
		}
		NotifyUI();
	}

	public void OnNpcEntityRemoved(UnitEntity unitEntity)
	{
		bool flag = false;
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			flag |= doingEntrust.CheckTargetNpcDead(null, null, unitEntity);
		}
		if (flag)
		{
			NotifyUI();
		}
	}

	public void OnItemUsed(Item item)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckItemUsed(item);
		}
		NotifyUI();
	}

	public void OnItemGet(Item item)
	{
		NotifyUI();
	}

	public void OnBookUsed(Item item)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckBookUsed(item);
		}
		NotifyUI();
	}

	public void OnZhiDianFinished(long guid, bool success)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckZhiDianFinished(guid, success);
		}
		NotifyUI();
	}

	public void OnBiDouFinished(long guid, bool success)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckBiDouFinished(guid, success);
		}
		NotifyUI();
	}

	public void OnQingJiaoFinished(long guid, bool success)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckQingJiaoFinished(guid, success);
		}
		NotifyUI();
	}

	public void OnPlayerZhiZuoItem(Item item)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckPlayerZhiZuoItem(item);
		}
		NotifyUI();
	}

	public void OnPlayerZhengSongItem(long npcid, int itemId)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			doingEntrust.CheckPlayerZhengSongItem(npcid, itemId);
		}
		NotifyUI();
	}

	public void OnNpcLeaveMenPai(long guid, int menpaiId)
	{
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.m_FromMenPaiId > 0 && doingEntrust.m_FromMenPaiId == menpaiId && doingEntrust.m_FromMenPaiNpcId == guid)
			{
				doingEntrust.FailEntrust();
			}
		}
	}

	public void OnPlayerLeaveMenPai(int menPaiId)
	{
		MenPaiEntity menPaiEntity = Excalibur.Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (menPaiEntity.menpaiEntrustList.Contains(doingEntrust.m_CurrentEntrustEventId))
			{
				doingEntrust.FailEntrust();
			}
		}
	}

	public bool IsNpcHaveEntrust(long guid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		return IsNpcHaveEntrust(npcEntity);
	}

	public bool IsNpcHaveEntrust(NpcEntity npcEntity)
	{
		if (npcEntity != null && npcEntity.m_EntrustManager != null && (npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId > 0 || npcEntity.m_EntrustManager.m_CurrentEntrustEventId > 0))
		{
			return true;
		}
		return false;
	}

	public bool IsNpcHaveWaitEntrust(NpcEntity npcEntity)
	{
		if (npcEntity != null && npcEntity.m_EntrustManager != null && npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId > 0 && npcEntity.m_EntrustManager.m_CurrentEntrustEventId == 0L)
		{
			return true;
		}
		return false;
	}

	public bool IsPlayerHasNpcEntrust(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity))
		{
			return false;
		}
		foreach (EntrustManager doingEntrust in m_DoingEntrusts)
		{
			if (doingEntrust.m_UnitEntity.guid == guid)
			{
				return true;
			}
		}
		return false;
	}

	public void ForceSetNpcWaitingAcceptEntrustId(long guid, long originGuid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(originGuid) as NpcEntity;
		if (npcEntity != null && npcEntity.m_EntrustManager != null && npcEntity2 != null && npcEntity2.m_EntrustManager != null)
		{
			npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId = npcEntity2.m_EntrustManager.m_WaitingAcceptEntrustEventId;
		}
	}

	public void ForceSetNpcWaitingAcceptEntrustId(long guid, VirtualEvent virtualEvent)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity { m_EntrustManager: not null } npcEntity))
		{
			return;
		}
		EntrustEventPrototype entrustEventPrototype = EntrustEventPrototype.mTemplateList[virtualEvent.m_ProtoId];
		if (entrustEventPrototype == null || entrustEventPrototype.eventAcceptAction.paramIntArr == null)
		{
			return;
		}
		EntrustEventPrototype.RandomNpcEventType eventType = (EntrustEventPrototype.RandomNpcEventType)entrustEventPrototype.eventType;
		if ((eventType != EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit && eventType != EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie) || entrustEventPrototype.eventAcceptAction.paramIntArr == null)
		{
			return;
		}
		int[] paramIntArr = entrustEventPrototype.eventAcceptAction.paramIntArr;
		if (paramIntArr.Length != 0)
		{
			int num = Random.Range(0, paramIntArr.Length);
			int num2 = paramIntArr[num];
			if (npcEntity.m_EntrustManager.m_VirtualEvent != null)
			{
				npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId = num2;
				npcEntity.m_EntrustManager.m_VirtualEvent = virtualEvent;
			}
		}
	}

	public void EnterNewDay()
	{
		m_DayAreaEntrustCountDic.Clear();
	}
}
