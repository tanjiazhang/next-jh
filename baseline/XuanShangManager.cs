using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class XuanShangManager : Singleton<XuanShangManager>
{
	public List<XuanShangQuest> m_AcceptedXuanShangQuests = new List<XuanShangQuest>();

	public List<XuanShangQuest> m_FailedXuanShangQuests = new List<XuanShangQuest>();

	public List<XuanShangQuest> m_FinishedXuanShangQuests = new List<XuanShangQuest>();

	public List<XuanShangQuest> m_XuanShangPlayerQuest = new List<XuanShangQuest>();

	public Dictionary<long, List<XuanShangQuest>> m_BangXuanShangQuests = new Dictionary<long, List<XuanShangQuest>>();

	private List<XuanShangQuest> m_NeedRemove = new List<XuanShangQuest>();

	private List<XuanShangQuest> m_NeedRemoveBang = new List<XuanShangQuest>();

	private float m_ManagerUpdateInterval = 0.25f;

	private float m_ManagerLastUpdateTime;

	private bool m_Inited;

	private double m_LastBangRefreshTime;

	private float m_BangRefreshInterval = 600f;

	public int m_LastUpdateCanRefreshCountTime = int.MinValue;

	private int m_CanRefreshCount;

	private float m_LastCheckFinishTime;

	private static readonly ProfilerMarker sNotifyEvent = new ProfilerMarker("XuanShangNotifyEvent");

	private float _passTime;

	private double _remainTime;

	public bool HasPlayerXuanShang => m_XuanShangPlayerQuest.Count > 0;

	public new void Init()
	{
		m_Inited = true;
		m_CanRefreshCount = 5;
		m_LastUpdateCanRefreshCountTime = int.MinValue;
	}

	public void AddRemove(XuanShangQuest xuanShangQuest)
	{
		m_NeedRemove.Add(xuanShangQuest);
	}

	public void AddRemoveBang(XuanShangQuest xuanShangQuest)
	{
		m_NeedRemoveBang.Add(xuanShangQuest);
	}

	public void ManagerUpdate()
	{
		if (WorldManager.Instance.m_PlayerEntity == null || MySceneManager.Instance.IsLoading() || GameSaving.Instance.IsLoadingData)
		{
			return;
		}
		if (!m_Inited)
		{
			Init();
		}
		if (Time.time - m_ManagerLastUpdateTime < m_ManagerUpdateInterval)
		{
			return;
		}
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				acceptedXuanShangQuest.ManagerUpdate();
				if (acceptedXuanShangQuest.IsTimeOver())
				{
					acceptedXuanShangQuest.DoFail();
					m_NeedRemove.Add(acceptedXuanShangQuest);
				}
			}
			if (m_NeedRemove.Count() > 0)
			{
				foreach (XuanShangQuest item in m_NeedRemove)
				{
					item.DestroyRefreshNpc();
					m_AcceptedXuanShangQuests.Remove(item);
				}
				m_NeedRemove.Clear();
				NotifyUI();
			}
			if (Time.time - m_LastCheckFinishTime > 2f)
			{
				foreach (XuanShangQuest acceptedXuanShangQuest2 in m_AcceptedXuanShangQuests)
				{
					if (!acceptedXuanShangQuest2.m_LastCanFinish)
					{
						acceptedXuanShangQuest2.CanFinish();
					}
				}
				m_LastCheckFinishTime = Time.time;
			}
		}
		if (m_NeedRemoveBang.Count <= 0)
		{
			return;
		}
		foreach (XuanShangQuest item2 in m_NeedRemoveBang)
		{
			if (m_BangXuanShangQuests.TryGetValue(item2.m_NpcId, out var value))
			{
				item2.DestroyRefreshNpc();
				value.Remove(item2);
			}
		}
		m_NeedRemoveBang.Clear();
	}

	public void NotifyEvent(MPEventArgs args)
	{
		using (sNotifyEvent.Auto())
		{
			for (int i = 0; i < m_AcceptedXuanShangQuests.Count; i++)
			{
				if (m_AcceptedXuanShangQuests[i].OnEvent(args) && m_AcceptedXuanShangQuests[i].m_XuanShangQuestState == XuanShangQuestState.Runing && m_AcceptedXuanShangQuests[i].CanFinish())
				{
					m_AcceptedXuanShangQuests[i].DoFinish();
				}
			}
		}
	}

	public bool IsFinished(XuanShangQuest xuanShangQuest)
	{
		return m_FinishedXuanShangQuests.Contains(xuanShangQuest);
	}

	public bool IsFinished(int xuanshangId)
	{
		return m_FinishedXuanShangQuests.Where((XuanShangQuest e) => e.m_ProtoId == xuanshangId).Count() > 0;
	}

	public bool IsAccepted(XuanShangQuest xuanShangQuest)
	{
		return m_AcceptedXuanShangQuests.Contains(xuanShangQuest);
	}

	public bool IsAccepted(int xuanshangId)
	{
		return m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_ProtoId == xuanshangId).Count() > 0;
	}

	public bool HasMarkedQuest()
	{
		return GetMarkedQuest() != null;
	}

	public XuanShangQuest GetMarkedQuest()
	{
		for (int i = 0; i < m_AcceptedXuanShangQuests.Count; i++)
		{
			if (m_AcceptedXuanShangQuests[i].IsMarked)
			{
				return m_AcceptedXuanShangQuests[i];
			}
		}
		return null;
	}

	public void CheckBangXuanShang(long checkNpcId)
	{
		int remainDayCount = Tools.GetRemainDayCount((float)(PlayerQuest.mainQuestTimeSecond - (double)m_LastUpdateCanRefreshCountTime));
		bool flag = false;
		if (remainDayCount >= 1)
		{
			m_LastUpdateCanRefreshCountTime = (int)PlayerQuest.mainQuestTimeSecond;
			m_CanRefreshCount = 5;
			flag = true;
		}
		if (flag)
		{
			List<XuanShangQuest> list = new List<XuanShangQuest>();
			foreach (long key in m_BangXuanShangQuests.Keys)
			{
				if (key != checkNpcId)
				{
					continue;
				}
				foreach (XuanShangQuest item in m_BangXuanShangQuests[key])
				{
					list.Add(item);
				}
				foreach (XuanShangQuest item2 in list)
				{
					if (item2.IsKaoWenQuest)
					{
						item2.DestroyRefreshNpc();
					}
					m_BangXuanShangQuests[key].Remove(item2);
				}
				if (Singleton<JailManager>.Instance != null && Singleton<JailManager>.Instance.IsGuanMenQuestNpc(key))
				{
					Singleton<JailManager>.Instance.InitJailRemainCount(Singleton<JailManager>.Instance.GetJailGroupIdByNpcId(key));
				}
				RefreshXuanShangWithPaiBie(checkNpcId);
				list.Clear();
			}
			foreach (XuanShangQuest failedXuanShangQuest in m_FailedXuanShangQuests)
			{
				failedXuanShangQuest.m_NotShowOnXuanShangBangView = true;
			}
			foreach (XuanShangQuest finishedXuanShangQuest in m_FinishedXuanShangQuests)
			{
				finishedXuanShangQuest.m_NotShowOnXuanShangBangView = true;
			}
		}
		if (m_LastBangRefreshTime <= 0.0 || !m_BangXuanShangQuests.ContainsKey(checkNpcId))
		{
			RefreshXuanShangWithPaiBie(checkNpcId);
		}
	}

	public void RefreshBangXuanShang(int refreshNpcId)
	{
		if (XuanShangBangPrototype.mTemplateListByNpcId.TryGetValue(refreshNpcId, out var _))
		{
			for (int i = 0; i < 6; i++)
			{
				RefreshOneBangXuanShangQuest(refreshNpcId);
			}
		}
		m_LastBangRefreshTime = PlayerQuest.mainQuestTimeSecond;
	}

	public void RefreshXuanShangWithPaiBie(long NpcId)
	{
		if (!XuanShangBangPrototype.m_XuangShangDataWithPaiBie.ContainsKey(NpcId))
		{
			return;
		}
		XuanShangBangPaiBieData xuanShangBangPaiBieData = XuanShangBangPrototype.m_XuangShangDataWithPaiBie[NpcId];
		int count = xuanShangBangPaiBieData.m_NpcXuanShangWithPaiBie.Count;
		if (count <= 0)
		{
			return;
		}
		int num = 6;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(NpcId);
		MenPaiEntity npcMenPai2 = Singleton<MenPaiManager>.Instance.GetNpcMenPai(WorldManager.Instance.m_PlayerEntity);
		if (npcMenPai != null && npcMenPai2 != null && npcMenPai.m_MenPaiId > 0 && npcMenPai.m_MenPaiId == npcMenPai2.m_MenPaiId)
		{
			int generateCount = ((count > 4) ? 1 : 2);
			foreach (KeyValuePair<int, List<XuanShangBangPrototype>> item in xuanShangBangPaiBieData.m_NpcXuanShangWithPaiBie)
			{
				if (item.Key > 0)
				{
					int num2 = GenerateXuanShangFromDataList(NpcId, generateCount, item.Value, item.Key);
					num -= num2;
				}
			}
		}
		if (num > 0 && xuanShangBangPaiBieData.m_NpcXuanShangWithPaiBie.ContainsKey(0))
		{
			List<XuanShangBangPrototype> list = xuanShangBangPaiBieData.m_NpcXuanShangWithPaiBie[0];
			if (list.Count > 0)
			{
				GenerateXuanShangFromDataList(NpcId, num, list);
			}
		}
		m_LastBangRefreshTime = PlayerQuest.mainQuestTimeSecond;
	}

	public int GenerateXuanShangFromDataList(long NpcId, int GenerateCount, List<XuanShangBangPrototype> DataList, int PaiBieId = 0)
	{
		int num = 0;
		for (int i = 0; i < GenerateCount; i++)
		{
			int num2 = 0;
			while (num2 < 3)
			{
				num2++;
				int xuanshangId = DataList[UnityEngine.Random.Range(0, DataList.Count)].xuanshangId;
				if (TryGenerateXuanShangQuest(NpcId, xuanshangId, PaiBieId) != null)
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public XuanShangQuest TryGenerateXuanShangQuest(long NpcId, int XuanShangPrototypeId, int PaiBieId = 0)
	{
		if (!IsEntrustEventAvailable(XuanShangPrototypeId, NpcId))
		{
			return null;
		}
		XuanShangQuest xuanShangQuest = new XuanShangQuest();
		if (xuanShangQuest.Init(XuanShangPrototypeId, NpcId, PaiBieId))
		{
			xuanShangQuest.m_InitTime += (float)UnityEngine.Random.Range(0, 100) * 0.0001f;
			if (!m_BangXuanShangQuests.ContainsKey(NpcId))
			{
				m_BangXuanShangQuests[NpcId] = new List<XuanShangQuest>();
			}
			m_BangXuanShangQuests[NpcId].Add(xuanShangQuest);
			m_CanRefreshCount--;
			return xuanShangQuest;
		}
		return null;
	}

	public XuanShangQuest GenerateAuctionRobQuest(long questPrototypeId, long targetNpcId, long itemId)
	{
		XuanShangQuest xuanShangQuest = new XuanShangQuest();
		if (xuanShangQuest.InitByAuctionRob(questPrototypeId, targetNpcId, itemId))
		{
			xuanShangQuest.m_InitTime += (float)UnityEngine.Random.Range(0, 100) * 0.0001f;
			if (!m_BangXuanShangQuests.ContainsKey(1L))
			{
				m_BangXuanShangQuests[1L] = new List<XuanShangQuest>();
			}
			m_BangXuanShangQuests[1L].Add(xuanShangQuest);
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.acceptxuanshang, Stringlang.GetStr(xuanShangQuest.Prototype.name)));
			AcceptXuanShangQuest(xuanShangQuest.m_NpcId, xuanShangQuest.m_UniqueId);
			return xuanShangQuest;
		}
		return null;
	}

	public bool IsEntrustEventAvailable(int EntrustEventPrototypeId, long NpcId)
	{
		EntrustEventPrototype value = null;
		if (!EntrustEventPrototype.mTemplateList.TryGetValue(EntrustEventPrototypeId, out value))
		{
			return false;
		}
		if (m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_ProtoId == EntrustEventPrototypeId).Count() > 0 && Tools.IsStrAvailable(value.GetConsignorName()))
		{
			return false;
		}
		if (value.flag > 0 && 1 << value.flag == 2)
		{
			foreach (KeyValuePair<long, List<XuanShangQuest>> bangXuanShangQuest in m_BangXuanShangQuests)
			{
				foreach (XuanShangQuest item in bangXuanShangQuest.Value)
				{
					if (item.m_ProtoId == value.id)
					{
						return false;
					}
				}
			}
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.m_ProtoId == value.id)
				{
					return false;
				}
			}
			foreach (XuanShangQuest failedXuanShangQuest in m_FailedXuanShangQuests)
			{
				if (failedXuanShangQuest.m_ProtoId == value.id)
				{
					return false;
				}
			}
			foreach (XuanShangQuest finishedXuanShangQuest in m_FinishedXuanShangQuests)
			{
				if (finishedXuanShangQuest.m_ProtoId == value.id)
				{
					return false;
				}
			}
		}
		if (value.refreshCondition != null && !AnswerViewNew.IsMatchMultCondition(value.refreshCondition, null))
		{
			return false;
		}
		return true;
	}

	public void CheckBangXuanShangNeedAddNewOne(int checkNpcId = -1)
	{
		foreach (long npcId in m_BangXuanShangQuests.Keys)
		{
			if (checkNpcId != -1)
			{
				if (checkNpcId == npcId)
				{
					int num = m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == npcId).Count();
					int num2 = 6 - m_BangXuanShangQuests[npcId].Count - num;
					for (int num3 = 0; num3 < num2; num3++)
					{
						RefreshOneBangXuanShangQuest(npcId);
					}
				}
			}
			else if (m_BangXuanShangQuests[npcId].Count < 6)
			{
				int num4 = m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == npcId).Count();
				int num5 = 6 - m_BangXuanShangQuests[npcId].Count - num4;
				for (int num6 = 0; num6 < num5; num6++)
				{
					RefreshOneBangXuanShangQuest(npcId);
				}
			}
		}
	}

	private void RefreshOneBangXuanShangQuest(long npcId)
	{
		if (!m_BangXuanShangQuests.ContainsKey(npcId))
		{
			m_BangXuanShangQuests[npcId] = new List<XuanShangQuest>();
		}
		if (!XuanShangBangPrototype.mTemplateListByNpcId.ContainsKey(npcId))
		{
			return;
		}
		List<XuanShangBangPrototype> list = XuanShangBangPrototype.mTemplateListByNpcId[npcId];
		int num = 0;
		for (int i = 0; i < 1; i++)
		{
			num++;
			if (num >= 10)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarningFormat("没有刷到符合条件的悬赏任务");
				}
				break;
			}
			XuanShangBangPrototype randomProptype = list[UnityEngine.Random.Range(0, list.Count)];
			EntrustEventPrototype value = null;
			if (!EntrustEventPrototype.mTemplateList.TryGetValue(randomProptype.xuanshangId, out value))
			{
				i--;
				continue;
			}
			if (m_BangXuanShangQuests[npcId].Select((XuanShangQuest e) => e.m_ProtoId).Contains(randomProptype.xuanshangId) && Tools.IsStrAvailable(value.GetConsignorName()))
			{
				i--;
				continue;
			}
			if (m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_ProtoId == randomProptype.xuanshangId).Count() > 0 && Tools.IsStrAvailable(value.GetConsignorName()))
			{
				i--;
				continue;
			}
			if (m_FinishedXuanShangQuests.Where((XuanShangQuest e) => e.m_ProtoId == randomProptype.xuanshangId).Count() > 0 && Tools.IsStrAvailable(value.GetConsignorName()))
			{
				i--;
				continue;
			}
			bool flag = true;
			if (value.flag > 0 && 1 << value.flag == 2)
			{
				foreach (KeyValuePair<long, List<XuanShangQuest>> bangXuanShangQuest in m_BangXuanShangQuests)
				{
					foreach (XuanShangQuest item in bangXuanShangQuest.Value)
					{
						if (item.m_ProtoId == value.id)
						{
							flag = false;
						}
					}
				}
				foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
				{
					if (acceptedXuanShangQuest.m_ProtoId == value.id)
					{
						flag = false;
					}
				}
				foreach (XuanShangQuest failedXuanShangQuest in m_FailedXuanShangQuests)
				{
					if (failedXuanShangQuest.m_ProtoId == value.id)
					{
						flag = false;
					}
				}
				foreach (XuanShangQuest finishedXuanShangQuest in m_FinishedXuanShangQuests)
				{
					if (finishedXuanShangQuest.m_ProtoId == value.id)
					{
						flag = false;
					}
				}
			}
			if (value.refreshCondition != null && !AnswerViewNew.IsMatchMultCondition(value.refreshCondition, null))
			{
				flag = false;
			}
			if (!flag)
			{
				i--;
				continue;
			}
			XuanShangQuest xuanShangQuest = new XuanShangQuest();
			if (xuanShangQuest.Init(value.id, npcId))
			{
				xuanShangQuest.m_InitTime += (float)UnityEngine.Random.Range(0, 100) * 0.0001f;
				m_BangXuanShangQuests[npcId].Add(xuanShangQuest);
				m_CanRefreshCount--;
			}
		}
	}

	public void AcceptXuanShangQuest(long npcId, string xuanShangUniqueId)
	{
		if (!m_BangXuanShangQuests.ContainsKey(npcId))
		{
			return;
		}
		XuanShangQuest xuanShangQuest = m_BangXuanShangQuests[npcId].Where((XuanShangQuest xuanShangQuest3) => xuanShangQuest3.m_UniqueId.Equals(xuanShangUniqueId)).FirstOrDefault();
		if (xuanShangQuest == null)
		{
			return;
		}
		XuanShangQuest xuanShangQuest2 = m_AcceptedXuanShangQuests.Where((XuanShangQuest xuanShangQuest3) => xuanShangQuest3.m_UniqueId.Equals(xuanShangUniqueId)).FirstOrDefault();
		if (xuanShangQuest2 != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("悬赏已经接取:{0} {1}", xuanShangQuest2.m_ProtoId, xuanShangQuest2.m_UniqueId);
			}
			return;
		}
		if (xuanShangQuest.m_AcceptTime <= 0.0)
		{
			xuanShangQuest.DoAccept();
			m_AcceptedXuanShangQuests.Add(xuanShangQuest);
			m_BangXuanShangQuests[npcId].Remove(xuanShangQuest);
		}
		MPEventArgs e = new MPEventArgs(MPETypes.XUANSHANGBANG_ACCEPT_ONE);
		e.Params.Add(xuanShangQuest);
		MPEventManager.Instance.AddNewEvent(e);
		NotifyUI();
	}

	public void FinishedXuanShangQuest(XuanShangQuest xuanShangQuest)
	{
		m_FinishedXuanShangQuests.Add(xuanShangQuest);
		AddRemove(xuanShangQuest);
		if (WorldManager.Instance.GetEntity(xuanShangQuest.m_NpcId) is NpcEntity { sectid: var sectid })
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_MenPaiXuanShangFinisheCount.ContainsKey(sectid))
			{
				WorldManager.Instance.m_PlayerEntity.m_MenPaiXuanShangFinisheCount[sectid] = 0;
			}
			WorldManager.Instance.m_PlayerEntity.m_MenPaiXuanShangFinisheCount[sectid]++;
			if (xuanShangQuest.m_PaiBieId > 0)
			{
				MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(sectid);
				int num = 0;
				if (menPaiEntity != null)
				{
					num = menPaiEntity.m_MenPaiId;
				}
				Singleton<MenPaiManager>.Instance.ModifyPaiBieHaoGan(num, xuanShangQuest.m_PaiBieId, 5);
				if (MenPaiPaiBie.m_MenPaiPaiBieTable.TryGetValue(xuanShangQuest.m_PaiBieId, out var value))
				{
					HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.haoganup, Stringlang.GetStr(value.name)));
				}
				if (MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(num, out var value2))
				{
					foreach (MenPaiPaiBie item in value2)
					{
						if (item.id != xuanShangQuest.m_PaiBieId)
						{
							Singleton<MenPaiManager>.Instance.ModifyPaiBieHaoGan(num, item.id, -5);
							HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.haogandown, Stringlang.GetStr(item.name)));
						}
					}
				}
			}
		}
		NotifyUI();
	}

	public void FailedXuanShangQuest(XuanShangQuest xuanShangQuest)
	{
		m_FailedXuanShangQuests.Add(xuanShangQuest);
		AddRemove(xuanShangQuest);
		NotifyUI();
	}

	public void CancelXuanShangQuest(long npcId, XuanShangQuest xuanShangQuest)
	{
		if (IsAccepted(xuanShangQuest))
		{
			xuanShangQuest.DoFail();
			m_AcceptedXuanShangQuests.Remove(xuanShangQuest);
		}
		m_BangXuanShangQuests[npcId].Remove(xuanShangQuest);
		XuanShangBangView.Instance.RefreshXuanShangBang(npcId);
	}

	public void MarkXuanShangQuest(long npcId, XuanShangQuest xuanShangQuest)
	{
		xuanShangQuest.MarkQuest();
		AcceptXuanShangQuest(npcId, xuanShangQuest.m_UniqueId);
	}

	public void NotifyUI()
	{
		MainView.instance?.RefreshQuest();
	}

	public List<XuanShangQuest> GetAcceptXuanShangQuestByMapGroupId(int mapGroupId)
	{
		return m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.Prototype.mapAreaGroupId == mapGroupId).ToList();
	}

	public bool TalkWithXuanShangFuZeRen(long npcid)
	{
		XuanShangQuest xuanShangQuest = m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == npcid && e.CanFinish(isAutoCheck: false)).FirstOrDefault();
		if (xuanShangQuest != null)
		{
			xuanShangQuest.DoFinish();
			return true;
		}
		return false;
	}

	public List<XuanShangQuest> GetAllXuanShangQuests()
	{
		List<XuanShangQuest> list = new List<XuanShangQuest>();
		list.AddRange(m_FinishedXuanShangQuests);
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"get finished xuanshang quest count: {m_FinishedXuanShangQuests.Count}");
		}
		list.AddRange(m_AcceptedXuanShangQuests);
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"get accepted xuanshang quest count: {m_AcceptedXuanShangQuests.Count}");
		}
		list.Sort(delegate(XuanShangQuest v1, XuanShangQuest v2)
		{
			if (v1.m_AcceptTime > v2.m_AcceptTime)
			{
				return 1;
			}
			return (v1.m_AcceptTime < v2.m_AcceptTime) ? (-1) : 0;
		});
		return list;
	}

	public List<XuanShangQuest> GetDoingZuiZhongXuanShangQuests()
	{
		List<XuanShangQuest> list = new List<XuanShangQuest>();
		list.AddRange(m_AcceptedXuanShangQuests.Where((XuanShangQuest e) => e.ZhuiZong));
		list.Sort(delegate(XuanShangQuest v1, XuanShangQuest v2)
		{
			if (v1.m_AcceptTime > v2.m_AcceptTime)
			{
				return 1;
			}
			return (v1.m_AcceptTime < v2.m_AcceptTime) ? (-1) : 0;
		});
		return list;
	}

	public List<XuanShangQuest> GetDoingXuanShangQuests()
	{
		List<XuanShangQuest> list = new List<XuanShangQuest>();
		list.AddRange(m_AcceptedXuanShangQuests);
		list.Sort(delegate(XuanShangQuest v1, XuanShangQuest v2)
		{
			if (v1.m_AcceptTime > v2.m_AcceptTime)
			{
				return 1;
			}
			return (v1.m_AcceptTime < v2.m_AcceptTime) ? (-1) : 0;
		});
		return list;
	}

	public void SetXuanShangQuestZhiYing(XuanShangQuest xuanShangQuest)
	{
		foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
		{
			acceptedXuanShangQuest.m_IsZhiYing = false;
			if (acceptedXuanShangQuest == xuanShangQuest)
			{
				acceptedXuanShangQuest.m_IsZhiYing = true;
			}
		}
	}

	public XuanShangQuest GetZhiYingXuanShangQuest()
	{
		foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
		{
			if (acceptedXuanShangQuest.m_IsZhiYing)
			{
				return acceptedXuanShangQuest;
			}
		}
		return null;
	}

	public bool CheckNpcIsXuanShangQuestTarget(NpcEntity npcEntity)
	{
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			CheckNpcIsTargetPo checkNpcIsTargetPo = new CheckNpcIsTargetPo
			{
				npcEntity = npcEntity,
				isTarget = false
			};
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.GetZhiYingTargetPos(out var _, fromCache: false, checkNpcIsTargetPo) && checkNpcIsTargetPo.isTarget)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckNpcIsXuanShangQuestTarget(NpcEntity npcEntity, out XuanShangQuest quest)
	{
		quest = null;
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			CheckNpcIsTargetPo checkNpcIsTargetPo = new CheckNpcIsTargetPo
			{
				npcEntity = npcEntity,
				isTarget = false
			};
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.GetZhiYingTargetPos(out var _, fromCache: false, checkNpcIsTargetPo) && checkNpcIsTargetPo.isTarget)
				{
					quest = acceptedXuanShangQuest;
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckNpcIsGuanMenQuestTarget(NpcEntity npcEntity)
	{
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			CheckNpcIsTargetPo checkNpcIsTargetPo = new CheckNpcIsTargetPo
			{
				npcEntity = npcEntity,
				isTarget = false
			};
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.IsGuanMenQuest && acceptedXuanShangQuest.GetZhiYingTargetPos(out var _, fromCache: false, checkNpcIsTargetPo) && checkNpcIsTargetPo.isTarget)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckNpcIsCreatedKaoWenQuestTarget(NpcEntity npcEntity, int groupId)
	{
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.IsZhuaBuQuest && npcEntity.guid == acceptedXuanShangQuest.m_NeedKillNpcItems[0].npcId)
				{
					return true;
				}
				if (acceptedXuanShangQuest.IsKaoWenQuest && npcEntity.guid == acceptedXuanShangQuest.m_NeedKillNpcItems[0].npcId)
				{
					return true;
				}
			}
		}
		List<XuanShangQuest> value = new List<XuanShangQuest>();
		switch (groupId)
		{
		case 1:
			m_BangXuanShangQuests.TryGetValue(75154L, out value);
			break;
		case 2:
			m_BangXuanShangQuests.TryGetValue(75155L, out value);
			break;
		}
		if (value == null || value.Count == 0)
		{
			return false;
		}
		foreach (XuanShangQuest item in value)
		{
			if (item.IsKaoWenQuest && npcEntity.guid == item.m_NeedKillNpcItems[0].npcId)
			{
				return true;
			}
		}
		return false;
	}

	public XuanShangQuest GetXuanShangQestByTargetNpc(NpcEntity npcEntity)
	{
		if (m_AcceptedXuanShangQuests.Count > 0)
		{
			CheckNpcIsTargetPo checkNpcIsTargetPo = new CheckNpcIsTargetPo
			{
				npcEntity = npcEntity,
				isTarget = false
			};
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest.GetZhiYingTargetPos(out var _, fromCache: false, checkNpcIsTargetPo) && checkNpcIsTargetPo.isTarget)
				{
					return acceptedXuanShangQuest;
				}
			}
		}
		return null;
	}

	public List<XuanShangQuest> GetXuanShangQuests(long NpcId)
	{
		List<XuanShangQuest> acceptedXuanShangQuests = Singleton<XuanShangManager>.Instance.m_AcceptedXuanShangQuests;
		acceptedXuanShangQuests = acceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == NpcId).ToList();
		acceptedXuanShangQuests.AddRange(Singleton<XuanShangManager>.Instance.m_FinishedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == NpcId));
		acceptedXuanShangQuests.AddRange(Singleton<XuanShangManager>.Instance.m_BangXuanShangQuests[NpcId]);
		acceptedXuanShangQuests = acceptedXuanShangQuests.Where((XuanShangQuest e) => !e.m_NotShowOnXuanShangBangView).ToList();
		HashSet<XuanShangQuest> hashSet = new HashSet<XuanShangQuest>();
		hashSet.UnionWith(acceptedXuanShangQuests);
		acceptedXuanShangQuests = hashSet.ToList();
		acceptedXuanShangQuests.Sort(delegate(XuanShangQuest v1, XuanShangQuest v2)
		{
			if (v1.m_InitTime == v2.m_InitTime)
			{
				return 0;
			}
			return (v1.m_InitTime > v2.m_InitTime) ? 1 : (-1);
		});
		return acceptedXuanShangQuests;
	}

	public string GetRefreshTime()
	{
		_passTime = (float)(PlayerQuest.mainQuestTimeSecond - (double)Singleton<XuanShangManager>.Instance.m_LastUpdateCanRefreshCountTime);
		_remainTime = Mathf.Max(0f, Tools.mDay / Tools.mMin * 1f + (float)Singleton<XuanShangManager>.Instance.m_LastUpdateCanRefreshCountTime);
		if (Tools.mDay / Tools.mMin <= _passTime)
		{
			return "";
		}
		return Tools.GetGameTimeDate(_remainTime);
	}

	public void OnQieCuoFinished(long winer, long loser)
	{
		if (CommonTipView.Instance == null)
		{
			HintUILayer.Instance.PushForm("CommonTipView");
		}
		RelationShipManager.Instance.AddQieCuo(winer, loser);
		bool flag = ((winer == WorldManager.Instance.m_PlayerEntity.guid) ? true : false);
		if (flag)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(loser) as NpcEntity;
			int[] sectGenreValue = npcEntity.m_NpcPrototype.sectGenreValue;
			if (sectGenreValue != null)
			{
				MenPai infoById = MenPai.GetInfoById(sectGenreValue[0]);
				if (infoById != null)
				{
					int num = 0;
					int jingjieGangLevel = npcEntity.jingjieGangLevel;
					if (jingjieGangLevel >= 7)
					{
						num = 4;
					}
					else if (jingjieGangLevel >= 5)
					{
						num = 3;
					}
					else if (jingjieGangLevel >= 3)
					{
						num = 2;
					}
					else if (jingjieGangLevel >= 1)
					{
						num = 1;
					}
					if (num > 0 && infoById.menpaidaibiItemId != 0)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(infoById.menpaidaibiItemId, num);
					}
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_QieCuoReward?.Invoke();
			WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = null;
			WorldManager.Instance.m_PlayerEntity.m_QieCuoDefeated = null;
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_QieCuoDefeated?.Invoke();
			WorldManager.Instance.m_PlayerEntity.m_QieCuoDefeated = null;
			WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = null;
		}
		Action action = delegate
		{
			if (winer == WorldManager.Instance.m_PlayerEntity.guid)
			{
				if (PlayerController.Instance.m_PlayerEntity.qiecuoFromType != NpcInteract.QieCuo_Type.Nomal)
				{
					PlayerController.Instance.m_PlayerEntity.qiecuoFromType = NpcInteract.QieCuo_Type.Nomal;
				}
				else
				{
					NpcController tempUnit = WorldManager.Instance.GetUnit(loser) as NpcController;
					if (tempUnit != null)
					{
						tempUnit.m_AutomatAIScript.m_bUpdateable = false;
						List<int> list = new List<int> { 5000121, 5000122, 5000123 };
						(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[0], loser, showInteract: false, useNpcName: true, isJuQing: false, isLeaveChat: true, delegate
						{
							tempUnit.m_AutomatAIScript.m_bUpdateable = true;
						});
					}
					RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, loser, 8);
				}
			}
			else if (PlayerController.Instance.m_PlayerEntity.qiecuoFromType != NpcInteract.QieCuo_Type.Nomal)
			{
				PlayerController.Instance.m_PlayerEntity.qiecuoFromType = NpcInteract.QieCuo_Type.Nomal;
			}
			else
			{
				NpcController tempUnit2 = WorldManager.Instance.GetUnit(winer) as NpcController;
				if (tempUnit2 != null)
				{
					tempUnit2.m_AutomatAIScript.m_bUpdateable = false;
					List<int> list2 = new List<int> { 5000126, 5000127, 5000128 };
					(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list2[0], winer, showInteract: false, useNpcName: true, isJuQing: false, isLeaveChat: true, delegate
					{
						tempUnit2.m_AutomatAIScript.m_bUpdateable = true;
					});
				}
				RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, winer, 1);
			}
		};
		XuanShangQuest xuanShangQuest = null;
		if (winer == WorldManager.Instance.m_PlayerEntity.guid && WorldManager.Instance.GetEntity(loser) is NpcEntity npcEntity2)
		{
			xuanShangQuest = GetXuanShangQestByTargetNpc(npcEntity2);
		}
		if (xuanShangQuest == null || !xuanShangQuest.IsZhuaBuQuest)
		{
			CommonTipView.Instance.OnQieCuoOver(flag, action);
		}
		UnitController unit = WorldManager.Instance.GetUnit(winer);
		UnitController unit2 = WorldManager.Instance.GetUnit(loser);
		foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
		{
			acceptedXuanShangQuest.OnQieCuo(unit.m_Entity, unit2.m_Entity);
		}
		NotifyUI();
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, 5);
	}

	public void OnNpcDead(UnitController attacker, UnitController unitController)
	{
		foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
		{
			if (acceptedXuanShangQuest.OnNpcDead(attacker, unitController))
			{
				m_NeedRemove.Add(acceptedXuanShangQuest);
			}
		}
		foreach (KeyValuePair<long, List<XuanShangQuest>> bangXuanShangQuest in m_BangXuanShangQuests)
		{
			foreach (XuanShangQuest item in bangXuanShangQuest.Value)
			{
				if (item.OnNpcDead(attacker, unitController))
				{
					m_NeedRemoveBang.Add(item);
				}
			}
		}
	}

	public void OnEntityRemove(NpcEntity npcEntity)
	{
		foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
		{
			if (acceptedXuanShangQuest.OnEntityRemoved(npcEntity))
			{
				m_NeedRemove.Add(acceptedXuanShangQuest);
			}
		}
		foreach (KeyValuePair<long, List<XuanShangQuest>> bangXuanShangQuest in m_BangXuanShangQuests)
		{
			foreach (XuanShangQuest item in bangXuanShangQuest.Value)
			{
				if (item.OnEntityRemoved(npcEntity))
				{
					m_NeedRemoveBang.Add(item);
				}
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_AcceptedXuanShangQuests.Count != 0)
		{
			data.WriteProperty("m_AcceptedXuanShangQuests_Count", m_AcceptedXuanShangQuests.Count);
			foreach (XuanShangQuest acceptedXuanShangQuest in m_AcceptedXuanShangQuests)
			{
				JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_AcceptedXuanShangQuests_" + m_AcceptedXuanShangQuests.IndexOf(acceptedXuanShangQuest));
				jsonWriterWrap.WriteObjectStart();
				acceptedXuanShangQuest.Save(jsonWriterWrap);
				jsonWriterWrap.WriteEndObject();
			}
		}
		if (m_FinishedXuanShangQuests.Count != 0)
		{
			data.WriteProperty("m_FinishedXuanShangQuests_Count", m_FinishedXuanShangQuests.Count);
			foreach (XuanShangQuest finishedXuanShangQuest in m_FinishedXuanShangQuests)
			{
				JsonWriterWrap jsonWriterWrap2 = data.NewJsonData("m_FinishedXuanShangQuests_" + m_FinishedXuanShangQuests.IndexOf(finishedXuanShangQuest));
				jsonWriterWrap2.WriteObjectStart();
				finishedXuanShangQuest.Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		if (m_FailedXuanShangQuests.Count != 0)
		{
			data.WriteProperty("m_FailedXuanShangQuests_Count", m_FailedXuanShangQuests.Count);
			foreach (XuanShangQuest failedXuanShangQuest in m_FailedXuanShangQuests)
			{
				JsonWriterWrap jsonWriterWrap3 = data.NewJsonData("m_FailedXuanShangQuests_" + m_FailedXuanShangQuests.IndexOf(failedXuanShangQuest));
				jsonWriterWrap3.WriteObjectStart();
				failedXuanShangQuest.Save(jsonWriterWrap3);
				jsonWriterWrap3.WriteEndObject();
			}
		}
		if (m_LastBangRefreshTime != 0.0)
		{
			data.WriteProperty("m_LastBangRefreshTime", m_LastBangRefreshTime);
		}
		if (m_BangXuanShangQuests.Count() > 0)
		{
			data.WritePropertyJson("m_BangXuanShangQuests_Keys", m_BangXuanShangQuests.Keys.ToList());
			foreach (KeyValuePair<long, List<XuanShangQuest>> bangXuanShangQuest in m_BangXuanShangQuests)
			{
				string name = "m_BangXuanShangQuests_" + bangXuanShangQuest.Key;
				JsonWriterWrap jsonWriterWrap4 = data.NewJsonData(name);
				jsonWriterWrap4.WriteObjectStart();
				jsonWriterWrap4.WriteProperty("listcount", bangXuanShangQuest.Value.Count);
				for (int i = 0; i < bangXuanShangQuest.Value.Count; i++)
				{
					XuanShangQuest xuanShangQuest = bangXuanShangQuest.Value[i];
					JsonWriterWrap jsonWriterWrap5 = jsonWriterWrap4.NewJsonData(i.ToString());
					jsonWriterWrap5.WriteObjectStart();
					xuanShangQuest.Save(jsonWriterWrap5);
					jsonWriterWrap5.WriteEndObject();
				}
				jsonWriterWrap4.WriteEndObject();
			}
		}
		data.WriteProperty("m_LastUpdateCanRefreshCountTime", m_LastUpdateCanRefreshCountTime);
		data.WriteProperty("m_CanRefreshCount", m_CanRefreshCount);
	}

	public void Load(JsonData data)
	{
		m_AcceptedXuanShangQuests.Clear();
		m_FinishedXuanShangQuests.Clear();
		m_FailedXuanShangQuests.Clear();
		m_BangXuanShangQuests.Clear();
		if (data.ContainsKey("m_AcceptedXuanShangQuests_Count"))
		{
			int num = (int)data["m_AcceptedXuanShangQuests_Count"];
			for (int i = 0; i < num; i++)
			{
				string text = "m_AcceptedXuanShangQuests_" + i;
				if (data.ContainsKey(text))
				{
					XuanShangQuest xuanShangQuest = new XuanShangQuest();
					xuanShangQuest.Load(data[text]);
					m_AcceptedXuanShangQuests.Add(xuanShangQuest);
				}
			}
		}
		if (data.ContainsKey("m_FinishedXuanShangQuests_Count"))
		{
			int num2 = (int)data["m_FinishedXuanShangQuests_Count"];
			for (int j = 0; j < num2; j++)
			{
				string text2 = "m_FinishedXuanShangQuests_" + j;
				if (data.ContainsKey(text2))
				{
					XuanShangQuest xuanShangQuest2 = new XuanShangQuest();
					xuanShangQuest2.Load(data[text2]);
					m_FinishedXuanShangQuests.Add(xuanShangQuest2);
				}
			}
		}
		if (data.ContainsKey("m_FailedXuanShangQuests_Count"))
		{
			int num3 = (int)data["m_FailedXuanShangQuests_Count"];
			for (int k = 0; k < num3; k++)
			{
				string text3 = "m_FailedXuanShangQuests_" + k;
				if (data.ContainsKey(text3))
				{
					XuanShangQuest xuanShangQuest3 = new XuanShangQuest();
					xuanShangQuest3.Load(data[text3]);
					m_FailedXuanShangQuests.Add(xuanShangQuest3);
				}
			}
		}
		if (data.ContainsKey("m_LastBangRefreshTime"))
		{
			double.TryParse(data["m_LastBangRefreshTime"].ToString(), out m_LastBangRefreshTime);
		}
		if (data.ContainsKey("m_BangXuanShangQuests_Keys"))
		{
			foreach (int item in JsonMapper.ToObject<List<int>>(data["m_BangXuanShangQuests_Keys"].ToString()))
			{
				m_BangXuanShangQuests[item] = new List<XuanShangQuest>();
				string prop_name = "m_BangXuanShangQuests_" + item;
				int num4 = (int)data[prop_name]["listcount"];
				for (int l = 0; l < num4; l++)
				{
					XuanShangQuest xuanShangQuest4 = new XuanShangQuest();
					xuanShangQuest4.Load(data["m_BangXuanShangQuests_" + item][l.ToString()]);
					m_BangXuanShangQuests[item].Add(xuanShangQuest4);
				}
			}
		}
		if (data.ContainsKey("m_LastUpdateCanRefreshCountTime"))
		{
			m_LastUpdateCanRefreshCountTime = (int)data["m_LastUpdateCanRefreshCountTime"];
		}
		if (data.ContainsKey("m_CanRefreshCount"))
		{
			m_CanRefreshCount = (int)data["m_CanRefreshCount"];
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}
}
