using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class ChuanWenMgr
{
	public List<ChuanWenSlotData> tiggerCWList = new List<ChuanWenSlotData>();

	public Dictionary<int, ChuanWenSlotData> triggerGlobalDict = new Dictionary<int, ChuanWenSlotData>();

	public bool m_ShowZMD;

	public List<ChuanWenWaitShow> m_WaitShowZMDS = new List<ChuanWenWaitShow>();

	private bool m_Inited;

	private float m_ManagerUpdateInterval = 10f;

	private float m_ManagerLastUpdateTime;

	private int m_EventHandleCount;

	private int m_EventHandelCountFrame = 4;

	private LinkedList<MPEventArgs> m_EventArgsQue = new LinkedList<MPEventArgs>();

	private bool m_IsHaveNewChuanWen;

	private List<ChuanWenSlotData> needRemoveEntityRemove = new List<ChuanWenSlotData>();

	private Dictionary<long, ChuanWenProtoType> tempOfItem = new Dictionary<long, ChuanWenProtoType>();

	private Dictionary<int, List<int>> checkDic = new Dictionary<int, List<int>>
	{
		{
			2,
			new List<int> { 4, 5, 6, 7 }
		},
		{
			3,
			new List<int>
			{
				6, 7, 8, 9, 10, 11, 12, 13, 14, 15,
				16, 17, 18, 19, 20
			}
		},
		{
			4,
			new List<int>
			{
				4, 5, 6, 7, 8, 15, 17, 19, 20, 21,
				24, 25
			}
		}
	};

	private List<ChuanWenSlotData> needRemoveMiBao = new List<ChuanWenSlotData>();

	private float m_LastCheckMiBaoExistTime = float.MinValue;

	private Coroutine m_LastCheckMiBaoExistCoroutine;

	private Dictionary<int, List<ChuanWenSlotData>> existChuanWenSlotData = new Dictionary<int, List<ChuanWenSlotData>>();

	private static List<int> needRemove = new List<int>();

	public static float _LastDispatchOnRefreshChuanWenTime;

	public static Coroutine _Coroutine;

	public static event Action<ChuanWenSlotData> OnAddChuanWen;

	public static event Action<ChuanWenSlotData> OnRefreshChuanWen;

	public static event Action<ChuanWenSlotData> OnRemoveChuanWenMB;

	public static event Action<ChuanWenSlotData> OnShowCW;

	public void Init()
	{
		m_Inited = true;
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
	}

	public void Clear()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		m_EventArgsQue.Clear();
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.BAG_ADD_ITEM:
			if (args.Params.Count >= 2 && args.Params[0] is Item && args.Params[1] is NpcEntity npcEntity2)
			{
				if (npcEntity2 == null || npcEntity2.m_NpcPrototype == null)
				{
					return true;
				}
				if (npcEntity2.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_TEMPLATE)
				{
					return true;
				}
				m_EventArgsQue.AddLast(args);
				return true;
			}
			break;
		case MPETypes.ENTITY_CREATED:
		case MPETypes.ITEMLOOT_ONWORLD:
		case MPETypes.NPC_DUOQU_NPC:
			m_EventArgsQue.AddLast(args);
			return true;
		case MPETypes.ENTITY_REMOVED:
			if (args.Params.Count >= 0 && args.Params[0] is NpcEntity npcEntity)
			{
				MPEventArgs e = new MPEventArgs(MPETypes.ENTITY_REMOVED_BY_ID);
				e.Params.Add(npcEntity.guid);
				m_EventArgsQue.AddLast(e);
				return true;
			}
			break;
		case MPETypes.JingYuZhuStart:
			OnJingYuZhuStart();
			break;
		case MPETypes.JingYuZhuEnd:
			OnJingYuZhuFinish();
			break;
		}
		return true;
	}

	private bool OnMPEventHandlerReal(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.ENTITY_CREATED:
			if (args.Params.Count > 0 && args.Params[0] is NpcEntity && args.Params[0] is MineEntity)
			{
				MineEntity mineEntity = args.Params[0] as MineEntity;
				OnZhengCaiEntityCreated(mineEntity);
			}
			break;
		case MPETypes.ITEMLOOT_ONWORLD:
			if (args.Params.Count > 0 && args.Params[0] is LootItem)
			{
				LootItem lootItem = args.Params[0] as LootItem;
				if (lootItem.m_DeadGuid > 0 && lootItem.m_AttackGuid > 0)
				{
					OnMiBaoItemLoot(lootItem);
				}
			}
			break;
		case MPETypes.BAG_ADD_ITEM:
			if (args.Params.Count >= 2 && args.Params[0] is Item && args.Params[1] is NpcEntity npcEntity && npcEntity != null && npcEntity.m_NpcPrototype != null && npcEntity.m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_TEMPLATE)
			{
				OnMiBaoItemBeNpcGet(args.Params[0] as Item, args.Params[1] as NpcEntity);
				CheckMiBaoExist();
			}
			break;
		case MPETypes.NPC_DUOQU_NPC:
			if (args.Params.Count >= 3 && args.Params[0] is NpcEntity && args.Params[1] is NpcEntity && args.Params[2] is Item)
			{
				OnMiBaoItemBeNpcDuoQu(args.Params[0] as NpcEntity, args.Params[1] as NpcEntity, args.Params[2] as Item);
				CheckMiBaoExist();
			}
			break;
		case MPETypes.ENTITY_REMOVED_BY_ID:
			if (args.Params.Count >= 0)
			{
				long npcid = (long)args.Params[0];
				OnEntityRemove(npcid);
			}
			break;
		}
		return true;
	}

	private void OnEntityRemove(long npcid)
	{
		needRemoveEntityRemove.Clear();
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			if ((tiggerCW != null && tiggerCW.mbNpcId == npcid) || tiggerCW.zcNpcId == npcid || tiggerCW.mbAcNpcId == npcid || tiggerCW.mbBcNpcId == npcid || tiggerCW.mbBdqNpcId == npcid)
			{
				needRemoveEntityRemove.Add(tiggerCW);
			}
		}
		if (needRemoveEntityRemove == null)
		{
			return;
		}
		foreach (ChuanWenSlotData item in needRemoveEntityRemove)
		{
			tiggerCWList.Remove(item);
		}
	}

	private void OnMiBaoItemLoot(LootItem lootItem)
	{
		if (lootItem.m_WillAddItemId >= 37000 && lootItem.m_WillAddItemId < 39000)
		{
			return;
		}
		ChuanWenProtoType byTypeSubTypeAndItemId = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 0, lootItem.m_WillAddItemId);
		if (byTypeSubTypeAndItemId == null)
		{
			ItemPrototype value = null;
			if (!ItemPrototype.mTemplateList.TryGetValue(lootItem.m_WillAddItemId, out value))
			{
				return;
			}
			BaseProbability value2 = null;
			if (!BaseProbability.mTemplateList.TryGetValue(value.levelPro, out value2) || value2.probability == null || value2.probability.First().Key < 6)
			{
				return;
			}
			byTypeSubTypeAndItemId = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 0, 0L);
			if (byTypeSubTypeAndItemId == null)
			{
				return;
			}
		}
		if (byTypeSubTypeAndItemId.conditionid <= 0 || ConditionPrototype.GetInfoById(byTypeSubTypeAndItemId.conditionid).CheckAchievedState())
		{
			ChuanWenSlotData chuanWenSlotData = new ChuanWenSlotData();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("传闻秘宝掉落刷新事件 itemId:{0}", lootItem.m_LootItemid);
			}
			chuanWenSlotData.chuanwenPropId = byTypeSubTypeAndItemId.id;
			chuanWenSlotData.showTime = (int)PlayerQuest.mainQuestTimeSecond;
			chuanWenSlotData.x = lootItem.transform.position.x + UnityEngine.Random.Range(-5f, 5f);
			chuanWenSlotData.z = lootItem.transform.position.z + UnityEngine.Random.Range(-5f, 5f);
			chuanWenSlotData.y = lootItem.transform.position.y;
			chuanWenSlotData.mbItemId = lootItem.m_WillAddItemId;
			chuanWenSlotData.itemQuality = lootItem.m_Quality;
			chuanWenSlotData.mbNpcId = 0L;
			chuanWenSlotData.mbAcNpcId = lootItem.m_AttackGuid;
			chuanWenSlotData.mbBcNpcId = lootItem.m_DeadGuid;
			if (WorldManager.Instance.GetEntity(lootItem.m_AttackGuid) is NpcEntity npcEntity)
			{
				chuanWenSlotData.mbAcNpcName = Tools.GetEntityName(npcEntity);
			}
			if (WorldManager.Instance.GetEntity(lootItem.m_DeadGuid) is NpcEntity npcEntity2)
			{
				chuanWenSlotData.mbBcNpcName = Tools.GetEntityName(npcEntity2);
			}
			tiggerCWList.Add(chuanWenSlotData);
			m_IsHaveNewChuanWen = true;
			MainView.instance.SetChuanWenRed(m_IsHaveNewChuanWen);
			DispatchOnRefreshChuanWen(chuanWenSlotData);
			ShowChuanWenTip(chuanWenSlotData, byTypeSubTypeAndItemId);
		}
	}

	private void OnMiBaoItemBeNpcGet(Item item, NpcEntity npcEntity)
	{
		if (item == null)
		{
			return;
		}
		ChuanWenSlotData chuanWenSlotData = null;
		if (tiggerCWList.Count > 0)
		{
			for (int i = 0; i < tiggerCWList.Count; i++)
			{
				if (tiggerCWList[i].mbItemId == item.m_pProtoId && ChuanWenProtoType.GetChuanwenById(tiggerCWList[i].chuanwenPropId).subType == 0)
				{
					chuanWenSlotData = tiggerCWList[i];
					break;
				}
			}
		}
		if (chuanWenSlotData != null)
		{
			chuanWenSlotData.mbNpcId = npcEntity.guid;
			chuanWenSlotData.mbNpcName = Tools.GetEntityName(npcEntity);
			DispatchOnRefreshChuanWen(chuanWenSlotData);
		}
		else
		{
			if ((item.m_pProtoId >= 37000 && item.m_pProtoId < 39000) || npcEntity is PlayerEntity)
			{
				return;
			}
			if (!tempOfItem.TryGetValue(item.m_pProtoId, out var value))
			{
				value = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 1, item.m_pProtoId);
				tempOfItem[item.m_pProtoId] = value;
			}
			if (value == null)
			{
				if (item.m_Level < 5 || (item.Proto_NOS().type != 1 && !checkDic[item.Proto_NOS().type].Contains(item.Proto_NOS().subType)))
				{
					return;
				}
				if (!tempOfItem.TryGetValue(0L, out value))
				{
					value = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 1, 0L);
					tempOfItem[0L] = value;
				}
				if (value == null)
				{
					return;
				}
			}
			if (value.conditionid <= 0 || ConditionPrototype.GetInfoById(value.conditionid).CheckAchievedState())
			{
				ChuanWenSlotData chuanWenSlotData2 = new ChuanWenSlotData();
				chuanWenSlotData2.chuanwenPropId = value.id;
				chuanWenSlotData2.showTime = (int)PlayerQuest.mainQuestTimeSecond;
				chuanWenSlotData2.x = npcEntity.savePos.x + UnityEngine.Random.Range(-5f, 5f);
				chuanWenSlotData2.z = npcEntity.savePos.z + UnityEngine.Random.Range(-5f, 5f);
				chuanWenSlotData2.y = npcEntity.savePos.y;
				chuanWenSlotData2.mbItemId = item.m_pProtoId;
				chuanWenSlotData2.itemQuality = item.m_Quality;
				chuanWenSlotData2.mbNpcId = npcEntity.guid;
				chuanWenSlotData2.mbNpcName = Tools.GetEntityName(npcEntity);
				tiggerCWList.Add(chuanWenSlotData2);
				m_IsHaveNewChuanWen = true;
				MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
				DispatchOnRefreshChuanWen(chuanWenSlotData2);
				DataManager.ParseString(null, Stringlang.GetStr(value.desc), null, null, chuanWenSlotData2);
				ShowChuanWenTip(chuanWenSlotData2, value);
			}
		}
	}

	private void OnMiBaoItemBeNpcDuoQu(NpcEntity dqNpc, NpcEntity bdqNpc, Item _item)
	{
		if (_item == null || (_item.m_pProtoId >= 37000 && _item.m_pProtoId < 39000))
		{
			return;
		}
		needRemoveMiBao.Clear();
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			ChuanWenProtoType chuanwenById = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (tiggerCW.mbItemId == _item.m_pProtoId && tiggerCW.mbNpcId == dqNpc.guid && chuanwenById.subType != 2)
			{
				needRemoveMiBao.Add(tiggerCW);
			}
		}
		foreach (ChuanWenSlotData item in needRemoveMiBao)
		{
			tiggerCWList.Remove(item);
		}
		needRemoveMiBao.Clear();
		ChuanWenProtoType byTypeSubTypeAndItemId = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 2, _item.m_pProtoId);
		if (byTypeSubTypeAndItemId == null)
		{
			if (_item.m_Level < 5)
			{
				return;
			}
			byTypeSubTypeAndItemId = ChuanWenProtoType.GetByTypeSubTypeAndItemId(2, 2, 0L);
			if (byTypeSubTypeAndItemId == null)
			{
				return;
			}
		}
		if (byTypeSubTypeAndItemId.conditionid <= 0 || ConditionPrototype.GetInfoById(byTypeSubTypeAndItemId.conditionid).CheckAchievedState())
		{
			ChuanWenSlotData chuanWenSlotData = new ChuanWenSlotData();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("传闻秘宝npc夺取事件 itemId:{0} 夺取npcId:{1} 被夺取npcId:{2}", _item.m_pProtoId, dqNpc.guid, bdqNpc.guid);
			}
			chuanWenSlotData.chuanwenPropId = byTypeSubTypeAndItemId.id;
			chuanWenSlotData.showTime = (int)PlayerQuest.mainQuestTimeSecond;
			chuanWenSlotData.x = dqNpc.savePos.x + UnityEngine.Random.Range(-5f, 5f);
			chuanWenSlotData.z = dqNpc.savePos.z + UnityEngine.Random.Range(-5f, 5f);
			chuanWenSlotData.y = dqNpc.savePos.y;
			chuanWenSlotData.mbItemId = _item.m_pProtoId;
			chuanWenSlotData.itemQuality = _item.m_Quality;
			chuanWenSlotData.mbNpcId = dqNpc.guid;
			chuanWenSlotData.mbNpcName = Tools.GetEntityName(dqNpc);
			chuanWenSlotData.mbBdqNpcId = bdqNpc.guid;
			chuanWenSlotData.mbBdqNpcName = Tools.GetEntityName(bdqNpc);
			tiggerCWList.Add(chuanWenSlotData);
			m_IsHaveNewChuanWen = true;
			MainView.instance.SetChuanWenRed(m_IsHaveNewChuanWen);
			DispatchOnRefreshChuanWen(chuanWenSlotData);
			DataManager.ParseString(null, Stringlang.GetStr(byTypeSubTypeAndItemId.desc), null, null, chuanWenSlotData);
			ShowChuanWenTip(chuanWenSlotData, byTypeSubTypeAndItemId);
		}
	}

	public void OnJingYuZhuStart()
	{
		ChuanWenProtoType chuanWenProtoType = null;
		ChuanWenSlotData chuanWenSlotData = null;
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			chuanWenProtoType = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (chuanWenProtoType != null && chuanWenProtoType.type == 4 && chuanWenProtoType.subType == 9)
			{
				chuanWenSlotData = tiggerCW;
				break;
			}
		}
		chuanWenProtoType = ChuanWenProtoType.GetHuoDongProtoByType(ChuanWenHuoDongSubType.京谕珠);
		if (chuanWenProtoType != null)
		{
			if (chuanWenSlotData == null)
			{
				chuanWenSlotData = new ChuanWenSlotData();
			}
			chuanWenSlotData.chuanwenPropId = chuanWenProtoType.id;
			chuanWenSlotData.showTime = (int)PlayerQuest.mainQuestTimeSecond;
			tiggerCWList.Add(chuanWenSlotData);
			m_IsHaveNewChuanWen = true;
			MainView.instance.SetChuanWenRed(m_IsHaveNewChuanWen);
		}
	}

	public void OnJingYuZhuFinish()
	{
		ChuanWenSlotData chuanWenSlotData = null;
		ChuanWenProtoType chuanWenProtoType = null;
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			chuanWenProtoType = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (chuanWenProtoType != null && chuanWenProtoType.type == 4 && chuanWenProtoType.subType == 9)
			{
				chuanWenSlotData = tiggerCW;
				break;
			}
		}
		if (chuanWenSlotData != null)
		{
			tiggerCWList.Remove(chuanWenSlotData);
		}
	}

	private void CheckMiBaoExist()
	{
		m_LastCheckMiBaoExistTime = Time.time;
		if (m_LastCheckMiBaoExistCoroutine == null)
		{
			m_LastCheckMiBaoExistCoroutine = AppGame.Instance.StartCoroutine(AsyncCheckMiBaoExist());
		}
	}

	private IEnumerator AsyncCheckMiBaoExist()
	{
		while (Time.time - m_LastCheckMiBaoExistTime <= 1f)
		{
			yield return new WaitForEndOfFrame();
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("AsyncCheckMiBaoExist");
		}
		List<ChuanWenSlotData> list = new List<ChuanWenSlotData>();
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			ChuanWenProtoType chuanwenById = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (chuanwenById != null && chuanwenById.type == 2 && string.IsNullOrEmpty(chuanwenById.successContent) && string.IsNullOrEmpty(chuanwenById.failedContent) && tiggerCW.mbItemId > 0 && tiggerCW.mbNpcId > 0 && WorldManager.Instance.GetEntity(tiggerCW.mbNpcId) is NpcEntity { m_itemStorage: not null } npcEntity && npcEntity.m_itemStorage.GetItemCount(tiggerCW.mbItemId) <= 0)
			{
				list.Add(tiggerCW);
			}
		}
		foreach (ChuanWenSlotData item in list)
		{
			tiggerCWList.Remove(item);
		}
		yield return new WaitForEndOfFrame();
	}

	private void OnZhengCaiEntityCreated(MineEntity mineEntity)
	{
	}

	public void ManagerUpdate()
	{
		if (!m_Inited)
		{
			Init();
		}
		if (WorldManager.Instance.m_PlayerEntity == null || MySceneManager.Instance.IsLoading())
		{
			return;
		}
		if (m_EventArgsQue.Count > 0)
		{
			for (int i = 0; i < m_EventHandelCountFrame; i++)
			{
				if (m_EventArgsQue.Count > 0)
				{
					MPEventArgs value = m_EventArgsQue.First.Value;
					m_EventArgsQue.RemoveFirst();
					OnMPEventHandlerReal(value);
				}
			}
		}
		if (!(Time.time - m_ManagerLastUpdateTime < m_ManagerUpdateInterval))
		{
			m_ManagerLastUpdateTime = Time.time;
			AppGame.Instance.StartCoroutine(CheckHuoDong());
			CheckGlobalChuanWen();
		}
	}

	public IEnumerator CheckHuoDong()
	{
		if (!ChuanWenProtoType.mTemplateListTypeSubTypeDic.TryGetValue(4, out var subDic))
		{
			yield break;
		}
		foreach (KeyValuePair<int, List<ChuanWenSlotData>> existChuanWenSlotDatum in existChuanWenSlotData)
		{
			existChuanWenSlotDatum.Value.Clear();
		}
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			ChuanWenProtoType chuanwenById = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (chuanwenById != null && chuanwenById.type == 4)
			{
				if (!existChuanWenSlotData.ContainsKey(chuanwenById.subType))
				{
					existChuanWenSlotData[chuanwenById.subType] = new List<ChuanWenSlotData>();
				}
				existChuanWenSlotData[chuanwenById.subType].Add(tiggerCW);
			}
		}
		yield return null;
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		int curDay = playerEntity.m_GameTimeDay;
		int curMonth = playerEntity.m_GameTimeMonth;
		int curYear = playerEntity.m_GameTimeYear;
		if (subDic.TryGetValue(1, out var value))
		{
			ChuanWenSlotData chuanWenSlotData = null;
			if (existChuanWenSlotData.TryGetValue(1, out var value2))
			{
				chuanWenSlotData = value2.FirstOrDefault();
			}
			bool flag = true;
			if (chuanWenSlotData != null && chuanWenSlotData.createMonth == curMonth)
			{
				flag = false;
			}
			if (flag && curDay != 1)
			{
				flag = false;
			}
			if (flag)
			{
				ChuanWenProtoType chuanWenProtoType = value.FirstOrDefault();
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity) != null)
				{
					ChuanWenSlotData chuanWenSlotData2 = new ChuanWenSlotData();
					chuanWenSlotData2.chuanwenPropId = chuanWenProtoType.id;
					chuanWenSlotData2.showTime = (int)PlayerQuest.mainQuestTimeSecond;
					chuanWenSlotData2.createDay = curDay;
					chuanWenSlotData2.createMonth = curMonth;
					chuanWenSlotData2.createYear = curYear;
					tiggerCWList.Add(chuanWenSlotData2);
					if (value2 != null)
					{
						for (int i = 0; i < value2.Count() - 2; i++)
						{
							tiggerCWList.Remove(value2[i]);
						}
					}
					m_IsHaveNewChuanWen = true;
					MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
					DispatchOnRefreshChuanWen(chuanWenSlotData2);
				}
			}
		}
		yield return null;
		if (subDic.TryGetValue(2, out value))
		{
			foreach (KeyValuePair<long, MenPaiEntity> item in Singleton<MenPaiManager>.Instance.MenPaiDic)
			{
				if (item.Value.m_LastQieCuoTime <= 0.0)
				{
					continue;
				}
				int remainDayCount = Tools.GetRemainDayCount(PlayerQuest.mainQuestTimeSecond - item.Value.m_LastQieCuoTime);
				if (remainDayCount < 30 || remainDayCount > 40)
				{
					continue;
				}
				ChuanWenSlotData chuanWenSlotData3 = null;
				if (existChuanWenSlotData.TryGetValue(2, out var value3))
				{
					chuanWenSlotData3 = value3.FirstOrDefault();
				}
				bool flag2 = true;
				if (chuanWenSlotData3 != null && chuanWenSlotData3.createMonth == curMonth && chuanWenSlotData3.targetMenPaiId == item.Value.m_MenPaiId)
				{
					flag2 = false;
				}
				if (flag2 && curDay != 1)
				{
					flag2 = false;
				}
				if (!flag2)
				{
					continue;
				}
				ChuanWenProtoType chuanWenProtoType2 = value.FirstOrDefault();
				MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity);
				if (npcMenPai == null || !npcMenPai.IsCanQieCuo())
				{
					continue;
				}
				ChuanWenSlotData chuanWenSlotData4 = new ChuanWenSlotData();
				chuanWenSlotData4.chuanwenPropId = chuanWenProtoType2.id;
				chuanWenSlotData4.showTime = (int)PlayerQuest.mainQuestTimeSecond;
				chuanWenSlotData4.createDay = curDay;
				chuanWenSlotData4.createMonth = curMonth;
				chuanWenSlotData4.createYear = curYear;
				chuanWenSlotData4.targetMenPaiId = npcMenPai.m_MenPaiId;
				tiggerCWList.Add(chuanWenSlotData4);
				if (value3 != null)
				{
					for (int j = 0; j < value3.Count() - 2; j++)
					{
						tiggerCWList.Remove(value3[j]);
					}
				}
				m_IsHaveNewChuanWen = true;
				MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
				DispatchOnRefreshChuanWen(chuanWenSlotData4);
			}
		}
		yield return null;
		if (subDic.TryGetValue(3, out value))
		{
			ChuanWenSlotData chuanWenSlotData5 = null;
			if (existChuanWenSlotData.TryGetValue(3, out var value4))
			{
				chuanWenSlotData5 = value4.FirstOrDefault();
			}
			bool flag3 = true;
			if (chuanWenSlotData5 != null && chuanWenSlotData5.createMonth == curMonth)
			{
				flag3 = false;
			}
			if (flag3 && curDay != 1)
			{
				flag3 = false;
			}
			if (flag3)
			{
				ChuanWenProtoType chuanWenProtoType3 = value.FirstOrDefault();
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity) != null)
				{
					ChuanWenSlotData chuanWenSlotData6 = new ChuanWenSlotData();
					chuanWenSlotData6.chuanwenPropId = chuanWenProtoType3.id;
					chuanWenSlotData6.showTime = (int)PlayerQuest.mainQuestTimeSecond;
					chuanWenSlotData6.createDay = curDay;
					chuanWenSlotData6.createMonth = curMonth;
					chuanWenSlotData6.createYear = curYear;
					tiggerCWList.Add(chuanWenSlotData6);
					if (value4 != null)
					{
						for (int k = 0; k < value4.Count() - 2; k++)
						{
							tiggerCWList.Remove(value4[k]);
						}
					}
					m_IsHaveNewChuanWen = true;
					MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
					DispatchOnRefreshChuanWen(chuanWenSlotData6);
				}
			}
		}
		yield return null;
		if (subDic.TryGetValue(4, out value))
		{
			ChuanWenSlotData chuanWenSlotData7 = null;
			if (existChuanWenSlotData.TryGetValue(4, out var value5))
			{
				chuanWenSlotData7 = value5.FirstOrDefault();
			}
			bool flag4 = true;
			if (chuanWenSlotData7 != null && chuanWenSlotData7.createMonth == curMonth)
			{
				flag4 = false;
			}
			if (flag4 && curDay != 11)
			{
				flag4 = false;
			}
			if (flag4)
			{
				ChuanWenProtoType chuanWenProtoType4 = value.FirstOrDefault();
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity) != null)
				{
					ChuanWenSlotData chuanWenSlotData8 = new ChuanWenSlotData();
					chuanWenSlotData8.chuanwenPropId = chuanWenProtoType4.id;
					chuanWenSlotData8.showTime = (int)PlayerQuest.mainQuestTimeSecond;
					chuanWenSlotData8.createDay = curDay;
					chuanWenSlotData8.createMonth = curMonth;
					chuanWenSlotData8.createYear = curYear;
					tiggerCWList.Add(chuanWenSlotData8);
					if (value5 != null)
					{
						for (int l = 0; l < value5.Count() - 2; l++)
						{
							tiggerCWList.Remove(value5[l]);
						}
					}
					m_IsHaveNewChuanWen = true;
					MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
					DispatchOnRefreshChuanWen(chuanWenSlotData8);
				}
			}
		}
		yield return null;
		if (subDic.TryGetValue(5, out value))
		{
			ChuanWenSlotData chuanWenSlotData9 = null;
			if (existChuanWenSlotData.TryGetValue(5, out var value6))
			{
				chuanWenSlotData9 = value6.FirstOrDefault();
			}
			bool flag5 = true;
			if (chuanWenSlotData9 != null && chuanWenSlotData9.createMonth == curMonth)
			{
				flag5 = false;
			}
			if (flag5 && curDay != 21)
			{
				flag5 = false;
			}
			if (flag5)
			{
				ChuanWenProtoType chuanWenProtoType5 = value.FirstOrDefault();
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity) != null)
				{
					ChuanWenSlotData chuanWenSlotData10 = new ChuanWenSlotData();
					chuanWenSlotData10.chuanwenPropId = chuanWenProtoType5.id;
					chuanWenSlotData10.showTime = (int)PlayerQuest.mainQuestTimeSecond;
					chuanWenSlotData10.createDay = curDay;
					chuanWenSlotData10.createMonth = curMonth;
					chuanWenSlotData10.createYear = curYear;
					tiggerCWList.Add(chuanWenSlotData10);
					if (value6 != null)
					{
						for (int m = 0; m < value6.Count() - 2; m++)
						{
							tiggerCWList.Remove(value6[m]);
						}
					}
					m_IsHaveNewChuanWen = true;
					MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
					DispatchOnRefreshChuanWen(chuanWenSlotData10);
				}
			}
		}
		yield return null;
		if (subDic.TryGetValue(6, out value))
		{
			ChuanWenSlotData chuanWenSlotData11 = null;
			if (existChuanWenSlotData.TryGetValue(6, out var value7))
			{
				chuanWenSlotData11 = value7.FirstOrDefault();
			}
			bool flag6 = true;
			if (chuanWenSlotData11 != null && chuanWenSlotData11.createMonth == curMonth)
			{
				flag6 = false;
			}
			if (flag6 && curMonth != 6)
			{
				flag6 = false;
			}
			if (flag6)
			{
				ChuanWenProtoType chuanWenProtoType6 = value.FirstOrDefault();
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(playerEntity) != null)
				{
					ChuanWenSlotData chuanWenSlotData12 = new ChuanWenSlotData();
					chuanWenSlotData12.chuanwenPropId = chuanWenProtoType6.id;
					chuanWenSlotData12.showTime = (int)PlayerQuest.mainQuestTimeSecond;
					chuanWenSlotData12.createDay = curDay;
					chuanWenSlotData12.createMonth = curMonth;
					chuanWenSlotData12.createYear = curYear;
					tiggerCWList.Add(chuanWenSlotData12);
					if (value7 != null)
					{
						for (int n = 0; n < value7.Count() - 2; n++)
						{
							tiggerCWList.Remove(value7[n]);
						}
					}
					m_IsHaveNewChuanWen = true;
					MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
					DispatchOnRefreshChuanWen(chuanWenSlotData12);
				}
			}
		}
		yield return null;
		if (subDic.TryGetValue(7, out value))
		{
			ChuanWenSlotData chuanWenSlotData13 = null;
			if (existChuanWenSlotData.TryGetValue(7, out var value8))
			{
				chuanWenSlotData13 = value8.FirstOrDefault();
			}
			bool flag7 = true;
			if (chuanWenSlotData13 != null && chuanWenSlotData13.createMonth == curMonth)
			{
				flag7 = false;
			}
			if (flag7 && Singleton<BuYeJingManager>.Instance.m_PaiMaiHangDoing)
			{
				ChuanWenProtoType chuanWenProtoType7 = value.FirstOrDefault();
				ChuanWenSlotData chuanWenSlotData14 = new ChuanWenSlotData();
				chuanWenSlotData14.chuanwenPropId = chuanWenProtoType7.id;
				chuanWenSlotData14.showTime = (int)PlayerQuest.mainQuestTimeSecond;
				chuanWenSlotData14.createDay = curDay;
				chuanWenSlotData14.createMonth = curMonth;
				chuanWenSlotData14.createYear = curYear;
				tiggerCWList.Add(chuanWenSlotData14);
				if (value8 != null)
				{
					for (int num = 0; num < value8.Count() - 2; num++)
					{
						tiggerCWList.Remove(value8[num]);
					}
				}
				m_IsHaveNewChuanWen = true;
				if (MainView.instance != null)
				{
					MainView.instance.SetChuanWenRed(m_IsHaveNewChuanWen);
				}
				DispatchOnRefreshChuanWen(chuanWenSlotData14);
			}
		}
		yield return null;
		if (subDic.TryGetValue(8, out value))
		{
			ChuanWenSlotData chuanWenSlotData15 = null;
			if (existChuanWenSlotData.TryGetValue(8, out var value9))
			{
				chuanWenSlotData15 = value9.FirstOrDefault();
			}
			bool flag8 = true;
			if (chuanWenSlotData15 != null && chuanWenSlotData15.createMonth == curMonth)
			{
				flag8 = false;
			}
			if (flag8 && Singleton<BuYeJingManager>.Instance.CheckIsCanDoZhengDuoLei())
			{
				ChuanWenProtoType chuanWenProtoType8 = value.FirstOrDefault();
				ChuanWenSlotData chuanWenSlotData16 = new ChuanWenSlotData();
				chuanWenSlotData16.chuanwenPropId = chuanWenProtoType8.id;
				chuanWenSlotData16.showTime = (int)PlayerQuest.mainQuestTimeSecond;
				chuanWenSlotData16.createDay = curDay;
				chuanWenSlotData16.createMonth = curMonth;
				chuanWenSlotData16.createYear = curYear;
				tiggerCWList.Add(chuanWenSlotData16);
				if (value9 != null)
				{
					for (int num2 = 0; num2 < value9.Count() - 2; num2++)
					{
						tiggerCWList.Remove(value9[num2]);
					}
				}
				m_IsHaveNewChuanWen = true;
				MainView.instance?.SetChuanWenRed(m_IsHaveNewChuanWen);
				DispatchOnRefreshChuanWen(chuanWenSlotData16);
			}
		}
		while (tiggerCWList.Count > 50)
		{
			tiggerCWList.RemoveAt(0);
		}
	}

	private void CheckGlobalChuanWen()
	{
		double mainQuestTimeSecond = PlayerQuest.mainQuestTimeSecond;
		ChuanWenSlotData chuanWenSlotData = null;
		needRemove.Clear();
		Tools.GetGameTimeDate(mainQuestTimeSecond, out var year, out var month, out var day);
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ChuanWenProtoType> item in ChuanWenProtoType.m_GlobalChuanWen)
		{
			if (triggerGlobalDict.ContainsKey(item.Key))
			{
				chuanWenSlotData = triggerGlobalDict[item.Key];
				if (chuanWenSlotData == null)
				{
					needRemove.Add(item.Key);
				}
			}
			else if (item.Value.conditionShow != null && AnswerViewNew.IsMatchAnswerExtraConditions(item.Value.conditionShow))
			{
				ChuanWenSlotData chuanWenSlotData2 = new ChuanWenSlotData();
				chuanWenSlotData2.chuanwenPropId = item.Key;
				num = item.Value.conditionShow.answerValue[0].conditionValue1;
				num2 = item.Value.conditionShow.answerValue[0].conditionValue2;
				double mainQuestTimeByDate = Tools.GetMainQuestTimeByDate(year, num, num2);
				if (month < num || (num == month && day < num2))
				{
					mainQuestTimeByDate = Tools.GetMainQuestTimeByDate(year - 1, num, num2);
				}
				chuanWenSlotData2.showTime = (int)(mainQuestTimeByDate + (double)Tools.mMin);
				triggerGlobalDict.Add(item.Key, chuanWenSlotData2);
				m_IsHaveNewChuanWen = true;
			}
		}
		ChuanWenProtoType chuanWenProtoType = null;
		foreach (KeyValuePair<int, ChuanWenSlotData> item2 in triggerGlobalDict)
		{
			chuanWenProtoType = ChuanWenProtoType.GetChuanwenById(item2.Key);
			chuanWenSlotData = item2.Value;
			if (chuanWenProtoType == null || chuanWenSlotData == null)
			{
				needRemove.Add(item2.Key);
			}
			else if (chuanWenProtoType.limittime > 0 && mainQuestTimeSecond - (double)chuanWenSlotData.showTime >= (double)((float)chuanWenProtoType.limittime * Tools.mDay / 24f))
			{
				if (chuanWenProtoType.scriptEnd > 0)
				{
					AutomatScriptManager.Instance.ExeScript(chuanWenProtoType.scriptEnd, null, AutomatScript.ScriptType.ST_NONE);
				}
				needRemove.Add(item2.Key);
			}
		}
		foreach (int item3 in needRemove)
		{
			triggerGlobalDict.Remove(item3);
		}
	}

	public void OpenZMD(bool kai)
	{
		m_ShowZMD = kai;
		if (m_ShowZMD && m_WaitShowZMDS.Count > 0)
		{
			ChuanWenWaitShow chuanWenWaitShow = m_WaitShowZMDS.First();
			_ = chuanWenWaitShow.des;
			m_WaitShowZMDS.RemoveAt(0);
			ChuanWenProtoType chuanwenById = ChuanWenProtoType.GetChuanwenById(chuanWenWaitShow.typeId);
			ShowChuanWenTip(chuanWenWaitShow.data, chuanwenById);
		}
	}

	public static void DispatchOnRefreshChuanWen(ChuanWenSlotData data)
	{
		if (Time.time - _LastDispatchOnRefreshChuanWenTime < 1f)
		{
			if (_Coroutine != null)
			{
				AppGame.Instance.StopCoroutine(_Coroutine);
				_Coroutine = null;
			}
			_Coroutine = AppGame.Instance.StartCoroutine(WaitDispatchOnRefreshChuanWen(data));
		}
		else
		{
			if (ChuanWenMgr.OnRefreshChuanWen != null)
			{
				ChuanWenMgr.OnRefreshChuanWen(data);
			}
			_LastDispatchOnRefreshChuanWenTime = Time.time;
		}
	}

	private static IEnumerator WaitDispatchOnRefreshChuanWen(ChuanWenSlotData data)
	{
		while (Time.time - _LastDispatchOnRefreshChuanWenTime < 1f)
		{
			yield return new WaitForEndOfFrame();
		}
		if (ChuanWenMgr.OnRefreshChuanWen != null)
		{
			ChuanWenMgr.OnRefreshChuanWen(data);
		}
		_LastDispatchOnRefreshChuanWenTime = Time.time;
		_Coroutine = null;
	}

	public static void DispatchOnShowCW(ChuanWenSlotData data)
	{
		if (ChuanWenMgr.OnShowCW != null)
		{
			ChuanWenMgr.OnShowCW(data);
		}
	}

	private void ShowChuanWenTip(ChuanWenSlotData data, ChuanWenProtoType chuanWenProtoType)
	{
		string text = DataManager.ParseString(null, Stringlang.GetStr(chuanWenProtoType.desc), null, null, data);
		if (m_ShowZMD)
		{
			ChuanWenTipView chuanWenTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_CHUANWENTIPVIEW, "ChuanWenTipView") as ChuanWenTipView;
			if (!(chuanWenTipView != null))
			{
				return;
			}
			chuanWenTipView.SetContent(text, data);
			if (m_WaitShowZMDS.Count <= 0)
			{
				return;
			}
			foreach (ChuanWenWaitShow waitShowZMD in m_WaitShowZMDS)
			{
				chuanWenTipView.SetContent(waitShowZMD.des, data);
			}
			m_WaitShowZMDS.Clear();
		}
		else
		{
			ChuanWenWaitShow chuanWenWaitShow = new ChuanWenWaitShow();
			chuanWenWaitShow.des = text;
			chuanWenWaitShow.data = data;
			chuanWenWaitShow.typeId = chuanWenProtoType.id;
			m_WaitShowZMDS.Add(chuanWenWaitShow);
		}
	}

	public List<ChuanWenSlotData> GetCWTiggerDataListByType(ChuanWenType type)
	{
		List<ChuanWenSlotData> list = new List<ChuanWenSlotData>();
		List<ChuanWenSlotData> list2 = new List<ChuanWenSlotData>();
		double mainQuestTimeSecond = PlayerQuest.mainQuestTimeSecond;
		ChuanWenProtoType chuanWenProtoType = null;
		foreach (ChuanWenSlotData tiggerCW in tiggerCWList)
		{
			chuanWenProtoType = ChuanWenProtoType.GetChuanwenById(tiggerCW.chuanwenPropId);
			if (chuanWenProtoType != null && (type == ChuanWenType.ALL || chuanWenProtoType.type == (int)type))
			{
				if (chuanWenProtoType.limittime > 0 && (int)mainQuestTimeSecond - tiggerCW.showTime >= chuanWenProtoType.limittime)
				{
					list2.Add(tiggerCW);
				}
				else if (chuanWenProtoType.conditionShow == null || AnswerViewNew.IsMatchAnswerExtraConditions(chuanWenProtoType.conditionShow))
				{
					list.Add(tiggerCW);
				}
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			tiggerCWList.Remove(list2[i]);
		}
		foreach (KeyValuePair<int, ChuanWenSlotData> item in triggerGlobalDict)
		{
			chuanWenProtoType = ChuanWenProtoType.GetChuanwenById(item.Key);
			if (chuanWenProtoType == null)
			{
				continue;
			}
			switch (type)
			{
			case ChuanWenType.ALL:
				list.Add(item.Value);
				continue;
			case ChuanWenType.MiBao:
				if (chuanWenProtoType.type == 102)
				{
					list.Add(item.Value);
					continue;
				}
				break;
			}
			if (type == ChuanWenType.HuoDong && chuanWenProtoType.type == 104)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public bool IsHaveNewChuanWen()
	{
		return m_IsHaveNewChuanWen;
	}

	public void ClearNewChuanWen()
	{
		m_IsHaveNewChuanWen = false;
		MainView.instance?.SetChuanWenRed(show: false);
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("tiggerCWList1"))
		{
			tiggerCWList = JsonMapper.ToObject<List<ChuanWenSlotData>>(data["tiggerCWList1"].ToString());
		}
		if (data.ContainsKey("m_ShowZMD"))
		{
			m_ShowZMD = (bool)data["m_ShowZMD"];
		}
		data.ContainsKey("m_WaitShowZMDS_New");
		if (data.ContainsKey("m_IsHaveNewChuanWen"))
		{
			m_IsHaveNewChuanWen = (bool)data["m_IsHaveNewChuanWen"];
		}
		triggerGlobalDict.Clear();
		if (data.ContainsKey("triggerGlobalDict"))
		{
			triggerGlobalDict = JsonMapper.ToObject<Dictionary<int, ChuanWenSlotData>>(data["triggerGlobalDict"].ToString());
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (tiggerCWList.Count > 0)
		{
			data.WritePropertyJson("tiggerCWList1", tiggerCWList);
		}
		if (m_ShowZMD)
		{
			data.WriteProperty("m_ShowZMD", m_ShowZMD);
		}
		if (m_WaitShowZMDS.Count > 0)
		{
			data.WritePropertyJson("m_WaitShowZMDS_New", m_WaitShowZMDS);
		}
		data.WriteProperty("m_IsHaveNewChuanWen", m_IsHaveNewChuanWen);
		if (triggerGlobalDict.Count > 0)
		{
			data.WritePropertyJson("triggerGlobalDict", triggerGlobalDict);
		}
	}
}
