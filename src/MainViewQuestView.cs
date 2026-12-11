using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MainViewQuestView : SingletonMonoBehaviour<MainViewQuestView>
{
	public MainView m_MainView;

	public Button gameManualBtn;

	public RectTransform gameManualRedPoint;

	private float m_CheckGameManualRedPointTimer = 1f;

	private Dictionary<int, List<MainViewQuestListItemModel>> m_OSAModles = new Dictionary<int, List<MainViewQuestListItemModel>>();

	private List<MainViewQuestListItemModel> osa_modles = new List<MainViewQuestListItemModel>();

	private Dictionary<object, int> m_CachedZhuiZhongQuestIndex = new Dictionary<object, int>();

	public RectTransform[] questTypeCotent;

	public GameObject questItemPrefab;

	public GameObject conditionSlotPre;

	public RectTransform wholeQuestContent;

	public Transform questItemPoolTrans;

	public Transform conditionSlotPoolTrans;

	private ObjectPoolBase<GameObject> QuestItemPool;

	private ObjectPoolBase<GameObject> ConditionSlotPool;

	private int m_bRequestRefreshCounter = -1;

	private static readonly ProfilerMarker refreshOSA = new ProfilerMarker("RefreshOSA");

	private static readonly ProfilerMarker refreshOSA1 = new ProfilerMarker("RefreshOSA1");

	private new void Awake()
	{
		gameManualBtn.onClick.AddListener(delegate
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.GAME_MANUAL, "GameManualView");
		});
	}

	private void InitQuestItemPool()
	{
		if (QuestItemPool != null)
		{
			return;
		}
		ObjectPoolBase<GameObject>.CreateFunc createFunc = () => Object.Instantiate(questItemPrefab, questItemPoolTrans);
		ObjectPoolBase<GameObject>.EnterFunc enterFunc = delegate(GameObject t, bool isEnter)
		{
			if (!isEnter)
			{
				t.SetActivate(active: false);
				t.transform.SetParent(questItemPoolTrans);
			}
		};
		ObjectPoolBase<GameObject>.DeleteFunc deleteFunc = delegate(GameObject t)
		{
			Object.Destroy(t.gameObject);
		};
		QuestItemPool = new ObjectPoolBase<GameObject>(createFunc, enterFunc, deleteFunc);
	}

	private void InitConditionSlotPool()
	{
		if (ConditionSlotPool != null)
		{
			return;
		}
		ObjectPoolBase<GameObject>.CreateFunc createFunc = () => Object.Instantiate(conditionSlotPre, conditionSlotPoolTrans);
		ObjectPoolBase<GameObject>.EnterFunc enterFunc = delegate(GameObject t, bool isEnter)
		{
			if (!isEnter)
			{
				t.SetActivate(active: false);
				t.transform.SetParent(conditionSlotPoolTrans);
			}
		};
		ObjectPoolBase<GameObject>.DeleteFunc deleteFunc = delegate(GameObject t)
		{
			Object.Destroy(t.gameObject);
		};
		ConditionSlotPool = new ObjectPoolBase<GameObject>(createFunc, enterFunc, deleteFunc);
	}

	public GameObject CreateConditionSlot()
	{
		return ConditionSlotPool.CreateObj();
	}

	public void FreeConditionSlot(GameObject go)
	{
		ConditionSlotPool.FreeObj(go);
	}

	public void Open()
	{
		base.gameObject.SetActive(value: true);
		InitQuestItemPool();
		InitConditionSlotPool();
		Refresh();
	}

	public void Close()
	{
		base.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (m_bRequestRefreshCounter > 0)
		{
			m_bRequestRefreshCounter--;
			if (m_bRequestRefreshCounter <= 0)
			{
				Refresh();
				m_bRequestRefreshCounter = -1;
			}
		}
		if (m_CheckGameManualRedPointTimer > 0f)
		{
			m_CheckGameManualRedPointTimer -= Time.deltaTime;
			if (m_CheckGameManualRedPointTimer < 0f)
			{
				m_CheckGameManualRedPointTimer = 1f;
				gameManualRedPoint.gameObject.SetActive(Singleton<GameManualManager>.Instance.globalNeedShowNew);
			}
		}
	}

	public int GetZhuiZhongQuestIndex(object questObj, bool fromCache = true)
	{
		object obj = questObj;
		if (fromCache && m_CachedZhuiZhongQuestIndex.TryGetValue(obj, out var value))
		{
			return value;
		}
		if (questObj is EntrustManager entrustManager)
		{
			obj = Singleton<EntrustGlobalManager>.Instance.EntrstManagerToEntrustInfo(entrustManager);
		}
		for (int i = 0; i < osa_modles.Count; i++)
		{
			MainViewQuestListItemModel mainViewQuestListItemModel = osa_modles[i];
			if ((mainViewQuestListItemModel.m_QuestLog != null && mainViewQuestListItemModel.m_QuestLog.Equals(obj)) || (mainViewQuestListItemModel.m_EntrustInfo != null && mainViewQuestListItemModel.m_EntrustInfo.Equals(obj)) || (mainViewQuestListItemModel.m_XuanShangQuest != null && mainViewQuestListItemModel.m_XuanShangQuest.Equals(obj)) || (mainViewQuestListItemModel.m_MapAreaEvent != null && mainViewQuestListItemModel.m_MapAreaEvent.Equals(obj)))
			{
				m_CachedZhuiZhongQuestIndex[obj] = i;
				m_CachedZhuiZhongQuestIndex[questObj] = i;
				return i;
			}
		}
		return -1;
	}

	public void RequestRefresh(int finishCondId = -1)
	{
		m_bRequestRefreshCounter = 10;
	}

	public void Refresh(int finishCondId = -1)
	{
		if (m_MainView != null && m_MainView.isActiveAndEnabled)
		{
			RefreshQuestList();
		}
	}

	public static int CompareQuestType(QuestLog a, QuestLog b)
	{
		if (a.m_questPro.questType > b.m_questPro.questType)
		{
			return 1;
		}
		if (a.m_questPro.questType < b.m_questPro.questType)
		{
			return -1;
		}
		return 0;
	}

	private void RefreshOSAQuestModles()
	{
		PlayerQuest playerQuest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		List<QuestLog> list = (from e in playerQuest.GetDoingZuiZhong()
			where !playerQuest.IsQuestFinished(e.m_questPro.Id)
			select e).ToList();
		if (list.Count > 1)
		{
			list.Sort(CompareQuestType);
		}
		m_OSAModles.Clear();
		m_OSAModles[0] = new List<MainViewQuestListItemModel>();
		List<QuestLog> source = FilterQuestLog(list, QUEST_TYPE.QUEST_TYPE_MAIN);
		m_OSAModles[0].AddRange(source.Select((QuestLog e) => new MainViewQuestListItemModel
		{
			m_QuestLog = e
		}));
		m_OSAModles[1] = new List<MainViewQuestListItemModel>();
		List<QuestLog> source2 = FilterQuestLog(list, QUEST_TYPE.QUEST_TYPE_BRANCH);
		m_OSAModles[1].AddRange(source2.Select((QuestLog e) => new MainViewQuestListItemModel
		{
			m_QuestLog = e
		}));
		m_OSAModles[3] = new List<MainViewQuestListItemModel>();
		List<QuestLog> source3 = FilterQuestLog(list, QUEST_TYPE.QUEST_TYPE_GUSHI);
		m_OSAModles[3].AddRange(source3.Select((QuestLog e) => new MainViewQuestListItemModel
		{
			m_QuestLog = e
		}));
		List<QuestLog> source4 = FilterQuestLog(list, QUEST_TYPE.QUEST_TYPE_MENPAI);
		m_OSAModles[3].AddRange(source4.Select((QuestLog e) => new MainViewQuestListItemModel
		{
			m_QuestLog = e
		}));
		m_OSAModles[2] = new List<MainViewQuestListItemModel>();
		List<EntrustInfo> doingZuiZhongEntrustInfo = Singleton<EntrustGlobalManager>.Instance.GetDoingZuiZhongEntrustInfo();
		m_OSAModles[2].AddRange(doingZuiZhongEntrustInfo.Select((EntrustInfo e) => new MainViewQuestListItemModel
		{
			m_EntrustInfo = e
		}));
		m_OSAModles[4] = new List<MainViewQuestListItemModel>();
		List<XuanShangQuest> doingZuiZhongXuanShangQuests = Singleton<XuanShangManager>.Instance.GetDoingZuiZhongXuanShangQuests();
		m_OSAModles[4].AddRange(doingZuiZhongXuanShangQuests.Select((XuanShangQuest e) => new MainViewQuestListItemModel
		{
			m_XuanShangQuest = e
		}));
	}

	private List<QuestLog> FilterQuestLog(List<QuestLog> questLogs, QUEST_TYPE type)
	{
		List<QuestLog> list = new List<QuestLog>();
		for (int i = 0; i < questLogs.Count; i++)
		{
			QuestLog questLog = questLogs[i];
			if (questLog != null && questLog.m_questPro.questType == type && !list.Contains(questLog))
			{
				list.Add(questLogs[i]);
			}
		}
		return list;
	}

	private void RefreshQuestList()
	{
		RefreshOSAQuestModles();
		for (int i = 0; i < questTypeCotent.Length; i++)
		{
			RectTransform rectTransform = questTypeCotent[i];
			List<MainViewQuestListItemModel> list = m_OSAModles[i];
			rectTransform.parent.gameObject.SetActive(list.Count > 0);
			MainViewQuestItem mainViewQuestItem = null;
			for (int j = 0; j < list.Count; j++)
			{
				mainViewQuestItem = ((j >= rectTransform.childCount) ? QuestItemPool.CreateObj().GetComponent<MainViewQuestItem>() : rectTransform.GetChild(j).GetComponent<MainViewQuestItem>());
				mainViewQuestItem.transform.SetParent(rectTransform);
				mainViewQuestItem.SetActivate(active: true);
				mainViewQuestItem.SetData(list[j]);
			}
			for (int num = rectTransform.childCount - 1; num > list.Count - 1; num--)
			{
				QuestItemPool.FreeObj(rectTransform.GetChild(num).gameObject);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(wholeQuestContent);
		m_CachedZhuiZhongQuestIndex.Clear();
		int num2 = 0;
		foreach (KeyValuePair<int, List<MainViewQuestListItemModel>> oSAModle in m_OSAModles)
		{
			for (int k = 0; k < oSAModle.Value.Count; k++)
			{
				MainViewQuestListItemModel mainViewQuestListItemModel = oSAModle.Value[k];
				if (mainViewQuestListItemModel.m_QuestLog != null)
				{
					m_CachedZhuiZhongQuestIndex[mainViewQuestListItemModel.m_QuestLog] = num2;
				}
				if (mainViewQuestListItemModel.m_EntrustInfo != null)
				{
					m_CachedZhuiZhongQuestIndex[mainViewQuestListItemModel.m_EntrustInfo] = num2;
				}
				if (mainViewQuestListItemModel.m_XuanShangQuest != null)
				{
					m_CachedZhuiZhongQuestIndex[mainViewQuestListItemModel.m_XuanShangQuest] = num2;
				}
				num2++;
			}
		}
	}

	public void OnZuiZhongCondition()
	{
		for (int i = 0; i < questTypeCotent.Length; i++)
		{
			MainViewConditionSlotOfOSA[] componentsInChildren = questTypeCotent[i].GetComponentsInChildren<MainViewConditionSlotOfOSA>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].OnZuiZhongCondition();
			}
		}
	}

	private new void OnDestroy()
	{
		QuestItemPool?.Release();
		ConditionSlotPool?.Release();
	}
}
