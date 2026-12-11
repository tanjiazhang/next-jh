using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Excalibur;
using SweetPotato;
using SweetPotato.Identity;
using TMPro;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MapPart : MonoBehaviour
{
	public struct ShowedQuestCondKey : IEquatable<ShowedQuestCondKey>
	{
		public long questId;

		public long condId;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(ShowedQuestCondKey other)
		{
			if (questId == other.questId)
			{
				return condId == other.condId;
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			if (!(other is ShowedQuestCondKey))
			{
				return false;
			}
			return Equals((ShowedQuestCondKey)other);
		}

		public override int GetHashCode()
		{
			int num = (int)(questId ^ (questId >> 32));
			int num2 = (int)(condId ^ (condId >> 32));
			return (num * 397) ^ num2;
		}
	}

	public class RectTransformWrap
	{
		public RectTransform rect;

		public int npcCreateIndex;
	}

	public class ObjectPoolRect
	{
		public ObjectPoolBase<RectTransform> objCreator;

		public int npcCreateIndex;

		public ObjectPoolRect(int npcCreateIndex, ObjectPoolBase<RectTransform> objCreator)
		{
			this.npcCreateIndex = npcCreateIndex;
			this.objCreator = objCreator;
		}

		public RectTransformWrap CreateObj()
		{
			return new RectTransformWrap
			{
				rect = objCreator.CreateObj(),
				npcCreateIndex = npcCreateIndex
			};
		}

		public void FreeObj(RectTransform rt)
		{
			objCreator.FreeObj(rt);
		}
	}

	public GameObject ImageMask;

	public GameObject UIMapBlock;

	public RectTransform UIMapCameraDir;

	public RectTransform UIMapMainTaskCursor;

	public RectTransform UIMapSubTaskCursor;

	public RectTransform UIMapWeiTuoTaskCursor;

	public RectTransform UIMapXuanShangTaskCursor;

	public RectTransform UICustomMuBiaoCursor;

	public RectTransform UIMapZhiXiangBiaoCursor;

	public RectTransform UIMapPlayerCursor;

	public RectTransform UIMapNpcCursor;

	public RectTransform UIMapBossCursor;

	public RectTransform UIMapTeleportCursor;

	public RectTransform UIMapShopCursor;

	public RectTransform UIMapMuBiaoDianCursor;

	public RectTransform UIMapBoxCursor;

	public RectTransform UIBoxBaoZhangCursor;

	public RectTransform UICaoYaoCursor;

	public RectTransform UIKuangShiCursor;

	public RectTransform UIMapLive1Cursor;

	public RectTransform UIMapLive2Cursor;

	public RectTransform UIMapLive3Cursor;

	public RectTransform UIMapLive4Cursor;

	public RectTransform UIMapLive5Cursor;

	public RectTransform UIMapLive6Cursor;

	public RectTransform UIDaZuoCursor;

	public RectTransform UIMapFishpointCursor;

	public RectTransform UIMapXuanShangBangCursor;

	private RectTransformWrap daZuoCursor;

	private RectTransform daZuoZhiXiangBiao;

	public RectTransform UILine;

	public Vector2 m_BianYuanOffset;

	public Vector2 m_BianYuanZhiXiangBiaoOffset;

	private List<string> m_MapSpriteNames = new List<string>();

	private Dictionary<long, RectTransformWrap> m_MapNpcCursorTrans = new Dictionary<long, RectTransformWrap>();

	private Dictionary<ShowedQuestCondKey, RectTransform> m_MapQuestCursorTrans = new Dictionary<ShowedQuestCondKey, RectTransform>();

	private Dictionary<ShowedQuestCondKey, Vector3> m_MapQuestCondMapPos = new Dictionary<ShowedQuestCondKey, Vector3>();

	private Dictionary<object, Vector3> m_MapMuBiaoPosDic = new Dictionary<object, Vector3>();

	private Dictionary<object, RectTransformWrap> m_MapMuBiaoTrans = new Dictionary<object, RectTransformWrap>();

	private HashSet<object> m_ActiveMuBiaoDianKeys = new HashSet<object>();

	private Dictionary<object, RectTransform> m_MapZhiXiangBiaoDic = new Dictionary<object, RectTransform>();

	private string[][] m_SpritesNames = new string[10][];

	private static Dictionary<string, AssetObjectRef> m_LoadedSprites = new Dictionary<string, AssetObjectRef>();

	private Dictionary<int, RectTransform> m_MapBlockTrans = new Dictionary<int, RectTransform>();

	private List<RectTransform> m_ActiveMapBlocks = new List<RectTransform>();

	public float zoomScale = 1f;

	private int mapBlockCount;

	public float textureWidth;

	public float textureHeight;

	public int xCount = 24;

	public int yCount = 16;

	public Vector2 m_MapWorldOffset;

	private Vector2 scaledDragMapOffset;

	private Dictionary<long, Vector3> cachedNpcPos = new Dictionary<long, Vector3>();

	public HashSet<long> m_MarkPosChangedNpcIds = new HashSet<long>();

	public HashSet<long> m_MarkActiveChangedNpcIds = new HashSet<long>();

	public bool m_MarkActiveChangedNpcIdsShow;

	public HashSet<long> m_MarkUnActiveChangedNpcIds = new HashSet<long>();

	private Vector3 m_LastFramePlayerPos;

	private Vector3 m_LastPlayerDirection;

	private Vector3 m_LastCameraDirection;

	private PlayerController m_PlayerController;

	private Transform m_PlayerTransform;

	private float m_LastQuestUpdateTime;

	private float m_LastMuBiaoDianUpdateTime;

	private List<MapAreaEvent> m_MapAreaEventsTemp = new List<MapAreaEvent>();

	private float m_LastShowEntrustUpdateTime;

	private List<EntrustManager> m_CurrentShowEntrustManagers = new List<EntrustManager>();

	private HashSet<EntrustManager> m_ActiveEntrustManagers = new HashSet<EntrustManager>();

	private Dictionary<EntrustManager, RectTransform> m_CreatedEntrustManagerCursors = new Dictionary<EntrustManager, RectTransform>();

	private float m_LastShowXuanShangUpdateTime;

	private List<XuanShangQuest> m_CurrentShowXuanShangQuests = new List<XuanShangQuest>();

	private HashSet<XuanShangQuest> m_ActiveXuanShangQuests = new HashSet<XuanShangQuest>();

	private Dictionary<XuanShangQuest, RectTransform> m_CreatedXuanShangQuestCursors = new Dictionary<XuanShangQuest, RectTransform>();

	private Dictionary<object, float> m_NpcCheckIconTime = new Dictionary<object, float>();

	private Dictionary<object, bool> m_IsQuestCanFinishDic = new Dictionary<object, bool>();

	private RectTransform customMoBiaoRectTransform;

	private RectTransform customMuBiaoArrowRect;

	private float m_ZhiYingXianUpdateTime;

	private static readonly ProfilerMarker MapPart_ = new ProfilerMarker("MapPart");

	private static readonly ProfilerMarker MapPart_Quest = new ProfilerMarker("MapPart_Quest");

	private static readonly ProfilerMarker MapPart_WeiTuo = new ProfilerMarker("MapPart_WeiTuo");

	private static readonly ProfilerMarker MapPart_XuanShang = new ProfilerMarker("MapPart_XuanShang");

	private static readonly ProfilerMarker MapAreaEvent_Quest = new ProfilerMarker("MapAreaEvent_Quest");

	public bool m_ShowAllBlock;

	private Image timeQuan;

	private ObjectPoolBase<RectTransform> MapZhiXiangBiaoPools;

	private ObjectPoolBase<RectTransform> MapQuestCursorTransMainPools;

	private ObjectPoolBase<RectTransform> MapQuestCursorTransBranchPools;

	private ObjectPoolBase<RectTransform> XuanShangQuestCursorsPools;

	private ObjectPoolBase<RectTransform> WeiTuoPools;

	private Dictionary<int, ObjectPoolRect> createNpcRect = new Dictionary<int, ObjectPoolRect>();

	private List<GameObject> mCachePools = new List<GameObject>();

	private List<XuanShangQuest> m_NeedRemoveXuanShangQuests = new List<XuanShangQuest>();

	private List<EntrustManager> m_NeedRemoveEntrustManagers = new List<EntrustManager>();

	private List<RectTransform> pools = new List<RectTransform>();

	public GameObject mailTip;

	public TextMeshProUGUI mailUnReadCount;

	public Dictionary<long, RectTransformWrap> MapNpcCursorTrans => m_MapNpcCursorTrans;

	private void Start()
	{
		UIMapBlock.SetActivate(active: false);
		UIMapNpcCursor.SetActivate(active: false);
		UIMapBossCursor.SetActivate(active: false);
		UIMapTeleportCursor.SetActivate(active: false);
		UIMapMainTaskCursor.SetActivate(active: false);
		UIMapSubTaskCursor.SetActivate(active: false);
		UIMapWeiTuoTaskCursor.SetActivate(active: false);
		UIMapXuanShangTaskCursor.SetActivate(active: false);
		UIMapFishpointCursor.SetActivate(active: false);
		UIMapShopCursor.SetActivate(active: false);
		UIMapMuBiaoDianCursor.SetActivate(active: false);
		UIMapBoxCursor.SetActivate(active: false);
		UIBoxBaoZhangCursor.SetActivate(active: false);
		UICaoYaoCursor.SetActivate(active: false);
		UIKuangShiCursor.SetActivate(active: false);
		UICustomMuBiaoCursor.SetActivate(active: false);
		UIMapZhiXiangBiaoCursor.SetActivate(active: false);
		UIMapXuanShangBangCursor.SetActivate(active: false);
		UIMapLive1Cursor.SetActivate(active: false);
		UIMapLive2Cursor.SetActivate(active: false);
		UIMapLive3Cursor.SetActivate(active: false);
		UIMapLive4Cursor.SetActivate(active: false);
		UIMapLive5Cursor.SetActivate(active: false);
		UIMapLive6Cursor.SetActivate(active: false);
		UIDaZuoCursor.SetActivate(active: false);
		ImageMask.GetComponent<Button>().onClick.RemoveAllListeners();
		ImageMask.GetComponent<Button>().onClick.AddListener(delegate
		{
			MapManager.Instance.OpenOrCloseMap();
		});
		mapBlockCount = xCount * yCount;
		for (int num = 1; num <= mapBlockCount; num++)
		{
			m_MapSpriteNames.Add(num.ToString("D3"));
		}
		m_SpritesNames = new string[yCount][];
		int num2 = 0;
		int num3 = 0;
		for (int num4 = 1; num4 <= m_MapSpriteNames.Count; num4++)
		{
			if (m_SpritesNames[num3] == null)
			{
				m_SpritesNames[num3] = new string[xCount];
			}
			m_SpritesNames[num3][num2] = m_MapSpriteNames[num4 - 1];
			num2++;
			if (num2 >= xCount)
			{
				num3++;
				num2 = 0;
			}
			if (num3 >= yCount)
			{
				break;
			}
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		mailTip.SetActivate(active: false);
		ObjectPoolBase<RectTransform>.EnterFunc enterFunc = delegate(RectTransform t, bool isEnter)
		{
			t.SetActivate(isEnter);
		};
		ObjectPoolBase<RectTransform>.DeleteFunc deleteFunc = delegate(RectTransform t)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		};
		timeQuan = base.transform.FindChildCustom<Image>("timequan");
		MapZhiXiangBiaoPools = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapZhiXiangBiaoCursor, UIMapZhiXiangBiaoCursor.parent), enterFunc, deleteFunc);
		MapQuestCursorTransMainPools = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapMainTaskCursor, UIMapMainTaskCursor.parent), enterFunc, deleteFunc);
		MapQuestCursorTransBranchPools = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapSubTaskCursor, UIMapSubTaskCursor.parent), enterFunc, deleteFunc);
		XuanShangQuestCursorsPools = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapXuanShangTaskCursor, UIMapXuanShangTaskCursor.parent), enterFunc, deleteFunc);
		WeiTuoPools = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapWeiTuoTaskCursor, UIMapWeiTuoTaskCursor.parent), enterFunc, deleteFunc);
		ObjectPoolBase<RectTransform> objCreator = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapNpcCursor, UIMapNpcCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(1, new ObjectPoolRect(1, objCreator));
		ObjectPoolBase<RectTransform> objCreator2 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapBossCursor, UIMapBossCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(2, new ObjectPoolRect(2, objCreator2));
		ObjectPoolBase<RectTransform> objCreator3 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapTeleportCursor, UIMapTeleportCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(3, new ObjectPoolRect(3, objCreator3));
		ObjectPoolBase<RectTransform> objCreator4 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapShopCursor, UIMapShopCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(4, new ObjectPoolRect(4, objCreator4));
		ObjectPoolBase<RectTransform> objCreator5 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapMuBiaoDianCursor, UIMapMuBiaoDianCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(5, new ObjectPoolRect(5, objCreator5));
		ObjectPoolBase<RectTransform> objCreator6 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapBoxCursor, UIMapBoxCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(6, new ObjectPoolRect(6, objCreator6));
		ObjectPoolBase<RectTransform> objCreator7 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIBoxBaoZhangCursor, UIBoxBaoZhangCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(7, new ObjectPoolRect(7, objCreator7));
		ObjectPoolBase<RectTransform> objCreator8 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UICaoYaoCursor, UICaoYaoCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(8, new ObjectPoolRect(8, objCreator8));
		ObjectPoolBase<RectTransform> objCreator9 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIKuangShiCursor, UIKuangShiCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(9, new ObjectPoolRect(9, objCreator9));
		ObjectPoolBase<RectTransform> objCreator10 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UICustomMuBiaoCursor, UICustomMuBiaoCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(10, new ObjectPoolRect(10, objCreator10));
		ObjectPoolBase<RectTransform> objCreator11 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive1Cursor, UIMapLive1Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(11, new ObjectPoolRect(11, objCreator11));
		ObjectPoolBase<RectTransform> objCreator12 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive2Cursor, UIMapLive2Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(12, new ObjectPoolRect(12, objCreator12));
		ObjectPoolBase<RectTransform> objCreator13 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive3Cursor, UIMapLive3Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(13, new ObjectPoolRect(13, objCreator13));
		ObjectPoolBase<RectTransform> objCreator14 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive4Cursor, UIMapLive4Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(14, new ObjectPoolRect(14, objCreator14));
		ObjectPoolBase<RectTransform> objCreator15 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive5Cursor, UIMapLive5Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(15, new ObjectPoolRect(15, objCreator15));
		ObjectPoolBase<RectTransform> objCreator16 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapLive6Cursor, UIMapLive6Cursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(16, new ObjectPoolRect(16, objCreator16));
		ObjectPoolBase<RectTransform> objCreator17 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIDaZuoCursor, UIDaZuoCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(17, new ObjectPoolRect(17, objCreator17));
		ObjectPoolBase<RectTransform> objCreator18 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapFishpointCursor, UIMapFishpointCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(18, new ObjectPoolRect(18, objCreator18));
		ObjectPoolBase<RectTransform> objCreator19 = new ObjectPoolBase<RectTransform>(() => UnityEngine.Object.Instantiate(UIMapXuanShangBangCursor, UIMapXuanShangBangCursor.parent), enterFunc, deleteFunc);
		createNpcRect.Add(19, new ObjectPoolRect(19, objCreator19));
	}

	public void ClearData()
	{
		m_MapZhiXiangBiaoDic.Clear();
		if (m_MapQuestCursorTrans.Count > 0)
		{
			m_MapQuestCursorTrans.Clear();
		}
		m_MapQuestCondMapPos.Clear();
		m_IsQuestCanFinishDic.Clear();
		if (m_CreatedEntrustManagerCursors.Count > 0)
		{
			m_CreatedEntrustManagerCursors.Clear();
		}
		m_CurrentShowEntrustManagers.Clear();
		m_ActiveEntrustManagers.Clear();
		m_NeedRemoveEntrustManagers.Clear();
		if (m_CreatedXuanShangQuestCursors.Count > 0)
		{
			m_CreatedXuanShangQuestCursors.Clear();
		}
		m_CurrentShowXuanShangQuests.Clear();
		m_ActiveXuanShangQuests.Clear();
		m_NeedRemoveXuanShangQuests.Clear();
		if (m_MapNpcCursorTrans.Count > 0)
		{
			m_MapNpcCursorTrans.Clear();
		}
		cachedNpcPos.Clear();
		m_NpcCheckIconTime.Clear();
		m_MarkPosChangedNpcIds.Clear();
		m_MarkActiveChangedNpcIds.Clear();
		m_MarkUnActiveChangedNpcIds.Clear();
		m_MarkActiveChangedNpcIdsShow = false;
		if (m_MapMuBiaoTrans.Count > 0)
		{
			m_MapMuBiaoTrans.Clear();
		}
		m_MapMuBiaoPosDic.Clear();
		m_ActiveMuBiaoDianKeys.Clear();
		m_MapAreaEventsTemp.Clear();
		if (customMoBiaoRectTransform != null)
		{
			customMoBiaoRectTransform.SetActivate(active: false);
		}
		if (customMuBiaoArrowRect != null)
		{
			customMuBiaoArrowRect.SetActivate(active: false);
		}
		if (pools.Count > 0)
		{
			for (int i = 0; i < pools.Count; i++)
			{
				if (pools[i] != null)
				{
					pools[i].SetActivate(active: false);
				}
			}
		}
		daZuoCursor = null;
		if (daZuoZhiXiangBiao != null)
		{
			daZuoZhiXiangBiao.SetActivate(active: false);
		}
		if (m_MapBlockTrans.Count > 0)
		{
			m_MapBlockTrans.Clear();
			m_ActiveMapBlocks.Clear();
		}
		UILine?.SetActivate(active: false);
		MapZhiXiangBiaoPools?.Release();
		MapQuestCursorTransMainPools?.Release();
		MapQuestCursorTransBranchPools?.Release();
		XuanShangQuestCursorsPools?.Release();
		WeiTuoPools?.Release();
		foreach (KeyValuePair<int, ObjectPoolRect> item in createNpcRect)
		{
			item.Value?.objCreator?.Release();
		}
		createNpcRect.Clear();
		for (int j = 0; j < mCachePools.Count; j++)
		{
			if (mCachePools[j] != null)
			{
				UnityEngine.Object.Destroy(mCachePools[j]);
			}
		}
		mCachePools.Clear();
		foreach (KeyValuePair<string, AssetObjectRef> loadedSprite in m_LoadedSprites)
		{
			loadedSprite.Value.Del();
			loadedSprite.Value.TryRelease();
		}
		m_LoadedSprites.Clear();
		m_LastFramePlayerPos = Vector3.zero;
		m_LastPlayerDirection = Vector3.zero;
		m_LastCameraDirection = Vector3.zero;
		m_LastQuestUpdateTime = 0f;
		m_LastMuBiaoDianUpdateTime = 0f;
		m_LastShowEntrustUpdateTime = 0f;
		m_LastShowXuanShangUpdateTime = 0f;
		m_ZhiYingXianUpdateTime = 0f;
	}

	private void OnDestroy()
	{
		ClearData();
	}

	private void Update()
	{
		if (timeQuan != null)
		{
			timeQuan.material = null;
			timeQuan.transform.Rotate(new Vector3(0f, 0f, 2f));
		}
	}

	public static Sprite LoadOneSprite(string assetPath)
	{
		AssetObjectRef value = null;
		if (m_LoadedSprites.TryGetValue(assetPath, out value))
		{
			return value.Ref() as Sprite;
		}
		value = AssetObjectRef.CreateObj(ResourceManager.Instance.GetSprite(assetPath));
		m_LoadedSprites.Add(assetPath, value);
		return value.Ref() as Sprite;
	}

	public static void UnloadOneSprite(string assetPath)
	{
		AssetObjectRef value = null;
		if (m_LoadedSprites.TryGetValue(assetPath, out value))
		{
			value.Del();
			if (value.TryRelease(isIgnoreCheckTime: true))
			{
				m_LoadedSprites.Remove(assetPath);
			}
		}
	}

	private RectTransform CreatedOneMapBlockRectSprite(int index)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, RectTransform> mapBlockTran in m_MapBlockTrans)
		{
			if (mapBlockTran.Value == null || mapBlockTran.Value.gameObject == null || !mapBlockTran.Value.gameObject.activeSelf)
			{
				list.Add(mapBlockTran.Key);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				GameObject item = m_MapBlockTrans[item2].gameObject;
				item.SetActivate(active: false);
				mCachePools.Add(item);
				m_MapBlockTrans.Remove(item2);
				UnloadOneSprite("Prefab/UISprite/UIMapBlockNew/" + m_MapSpriteNames[item2]);
			}
		}
		int num = index % xCount;
		int num2 = index / xCount;
		Sprite sprite = LoadOneSprite("Prefab/UISprite/UIMapBlockNew/" + m_MapSpriteNames[index]);
		GameObject gameObject = null;
		if (mCachePools.Count > 0)
		{
			gameObject = mCachePools[mCachePools.Count - 1];
			mCachePools.RemoveAt(mCachePools.Count - 1);
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate(UIMapBlock, UIMapBlock.transform.parent);
		}
		gameObject.SetActive(value: true);
		gameObject.GetComponent<Image>().sprite = sprite;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		m_MapBlockTrans[index] = component;
		component.sizeDelta = new Vector2(textureWidth, textureHeight);
		component.anchoredPosition = new Vector2((float)num * textureWidth, (float)(yCount - num2) * textureHeight);
		return component;
	}

	public void RemoveQuestLog(QuestLog questLog)
	{
		if (questLog.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_MAIN && questLog.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_BRANCH)
		{
			return;
		}
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questLog.m_questPro.finish_condition_groupid);
		for (int i = 0; i < infoListByGroup?.Count; i++)
		{
			ConditionPrototype conditionPrototype = infoListByGroup[i];
			ShowedQuestCondKey key = new ShowedQuestCondKey
			{
				condId = conditionPrototype.id,
				questId = questLog.m_questPro.Id
			};
			if (m_MapQuestCursorTrans.TryGetValue(key, out var value))
			{
				MapZhiXiangBiaoPools.FreeObj(m_MapZhiXiangBiaoDic[value]);
				m_MapZhiXiangBiaoDic.Remove(value);
				if (questLog.GetQuestType() == QUEST_TYPE.QUEST_TYPE_MAIN)
				{
					MapQuestCursorTransMainPools.FreeObj(value);
				}
				else
				{
					MapQuestCursorTransBranchPools.FreeObj(value);
				}
				m_MapQuestCursorTrans.Remove(key);
			}
		}
	}

	public void ManagerUpdate()
	{
		using (MapPart_.Auto())
		{
			if (m_PlayerController == null || m_PlayerTransform == null)
			{
				m_PlayerController = PlayerController.Instance;
			}
			if (m_PlayerController == null)
			{
				return;
			}
			m_PlayerTransform = m_PlayerController.transform;
			Vector3 position = m_PlayerTransform.position;
			Vector3 forward = m_PlayerTransform.forward;
			Vector2 vector = WorldPositionToMapPosition(position);
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			bool flag = m_LastFramePlayerPos != position;
			if (m_LastPlayerDirection != forward)
			{
				m_LastPlayerDirection = forward;
				UIMapPlayerCursor.rotation = GetUnitMapDirection(WorldManager.Instance.m_PlayerEntity.m_UnitController);
			}
			if (CameraControllerNew.Instance != null)
			{
				Vector3 forward2 = CameraControllerNew.Instance.transform.forward;
				forward2.y = 0f;
				if (m_LastCameraDirection != forward2)
				{
					m_LastCameraDirection = forward2;
					float num = Vector3.Angle(Vector3.forward, forward2.normalized);
					if (Vector3.Cross(Vector3.forward, forward2.normalized).y > 0f)
					{
						num = 0f - num;
					}
					UIMapCameraDir.rotation = Quaternion.AngleAxis(num, Vector3.forward) * Quaternion.AngleAxis(270f, Vector3.forward);
				}
			}
			if (m_ShowAllBlock || flag)
			{
				float num2 = zoomScale;
				float num3 = zoomScale;
				float num4 = textureWidth * num2;
				float num5 = textureHeight * num3;
				for (int i = 0; i < m_MapSpriteNames.Count; i++)
				{
					RectTransform value = null;
					m_MapBlockTrans.TryGetValue(i, out value);
					GameObject gameObject = null;
					if (value != null)
					{
						gameObject = value.gameObject;
					}
					int num6 = i % xCount;
					int num7 = i / xCount;
					float num8 = (float)num6 * num4;
					float num9 = (float)(yCount - 1 - num7) * num5;
					if (m_ShowAllBlock || (MathF.Abs(num8 + num4 * 0.5f - vector.x) <= num4 && MathF.Abs(num9 + num5 * 0.5f - vector.y) <= num5))
					{
						if (value == null)
						{
							value = CreatedOneMapBlockRectSprite(i);
							gameObject = value.gameObject;
						}
						TextMeshProUGUI componentInChildren = value.GetComponentInChildren<TextMeshProUGUI>();
						if (componentInChildren != null)
						{
							componentInChildren.SetLocalText(i.ToString());
						}
						gameObject.SetActivate(active: true);
						value.anchoredPosition = new Vector2(num8 - vector.x, num9 - vector.y);
						value.sizeDelta = new Vector2(num4, num5);
						if (!m_ActiveMapBlocks.Contains(value))
						{
							m_ActiveMapBlocks.Add(value);
						}
						for (int j = 0; j < m_ActiveMapBlocks.Count; j++)
						{
							RectTransform rectTransform = m_ActiveMapBlocks[j];
							if (rectTransform.transform.GetSiblingIndex() != j)
							{
								rectTransform.transform.SetSiblingIndex(j);
							}
						}
					}
					else if (gameObject != null && gameObject.activeSelf)
					{
						gameObject.SetActive(value: false);
						if (m_ActiveMapBlocks.Contains(value))
						{
							m_ActiveMapBlocks.Remove(value);
						}
					}
				}
				foreach (KeyValuePair<long, RectTransformWrap> mapNpcCursorTran in m_MapNpcCursorTrans)
				{
					long key = mapNpcCursorTran.Key;
					if (daZuoCursor != null && mapNpcCursorTran.Value == daZuoCursor)
					{
						SetDaZuoZhiXiangCursor();
						continue;
					}
					if (daZuoCursor == null)
					{
						daZuoZhiXiangBiao.SetActivate(active: false);
					}
					if (!mapNpcCursorTran.Value.rect.gameObject.activeSelf)
					{
						continue;
					}
					Vector3 value2 = Vector3.zero;
					if ((m_MarkPosChangedNpcIds.Count > 0 && m_MarkPosChangedNpcIds.Contains(key)) || !cachedNpcPos.TryGetValue(key, out value2))
					{
						UnitController unit = WorldManager.Instance.GetUnit(key);
						if (unit == null || !(unit is NpcController))
						{
							continue;
						}
						NpcController npcController = unit as NpcController;
						value2 = WorldPositionToMapPosition(npcController.Position);
						cachedNpcPos[key] = value2;
					}
					mapNpcCursorTran.Value.rect.anchoredPosition = new Vector2(value2.x - vector.x, value2.y - vector.y);
				}
			}
			if (m_MarkActiveChangedNpcIds.Count > 0 || m_MarkActiveChangedNpcIdsShow)
			{
				if (m_MarkActiveChangedNpcIdsShow)
				{
					m_MarkActiveChangedNpcIds.AddRange(m_MapNpcCursorTrans.Keys);
					foreach (KeyValuePair<long, RectTransformWrap> mapNpcCursorTran2 in m_MapNpcCursorTrans)
					{
						if (createNpcRect.TryGetValue(mapNpcCursorTran2.Value.npcCreateIndex, out var value3))
						{
							value3.FreeObj(mapNpcCursorTran2.Value.rect);
						}
					}
					m_MapNpcCursorTrans.Clear();
				}
				foreach (long markActiveChangedNpcId in m_MarkActiveChangedNpcIds)
				{
					if (Excalibur.Singleton<XiangShi>.Instance != null && Excalibur.Singleton<XiangShi>.Instance.IsClosestPoint(markActiveChangedNpcId))
					{
						_ = (Vector3)WorldPositionToMapPosition(Excalibur.Singleton<XiangShi>.Instance.ClosestPoint.savePos);
						if (!m_MapNpcCursorTrans.ContainsKey(markActiveChangedNpcId))
						{
							m_MapNpcCursorTrans[markActiveChangedNpcId] = createNpcRect[17].CreateObj();
							daZuoCursor = m_MapNpcCursorTrans[markActiveChangedNpcId];
						}
						if (daZuoZhiXiangBiao == null)
						{
							daZuoZhiXiangBiao = UnityEngine.Object.Instantiate(UIMapZhiXiangBiaoCursor, UIMapZhiXiangBiaoCursor.parent);
							daZuoZhiXiangBiao.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozidingyi");
						}
						SetDaZuoZhiXiangCursor();
						continue;
					}
					UnitController unit2 = WorldManager.Instance.GetUnit(markActiveChangedNpcId);
					if (unit2 == null || !(unit2 is NpcController))
					{
						continue;
					}
					NpcController npcController2 = unit2 as NpcController;
					if (m_MapNpcCursorTrans.TryGetValue(npcController2.m_Entity.guid, out var value4))
					{
						Vector3 vector2 = WorldPositionToMapPosition(npcController2.Position);
						if (!value4.rect.gameObject.activeSelf)
						{
							value4.rect.SetActivate(active: true);
						}
						value4.rect.anchoredPosition = new Vector2(vector2.x - vector.x, vector2.y - vector.y);
						continue;
					}
					NpcPrototype.NPC_SUB_TYPE npcSubType = npcController2.m_Entity.m_NpcPrototype.NpcSubType;
					if (npcController2.m_Entity == null || npcController2.m_Entity == null || !npcController2.m_Entity.isActive)
					{
						continue;
					}
					bool flag2 = npcController2.m_NpcEntity.IsKeJiaoHuWuTi() && npcController2.m_NpcEntity.m_Type13IsJiaoHuGuo == 0;
					if ((npcController2.m_Entity.m_NpcPrototype.baseId == 3061 || (npcController2.m_Entity.m_NpcPrototypeBase != null && npcController2.m_Entity.m_NpcPrototypeBase.id == 3061)) && (npcController2.m_Entity.m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_LOCAL || npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT) && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG && (npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_DaZuo || Excalibur.Singleton<XiangShi>.Instance == null || !Excalibur.Singleton<XiangShi>.Instance.CanShowPoint(npcController2.guid)) && !flag2)
					{
						continue;
					}
					NpcEntity entity = npcController2.m_Entity;
					bool flag3 = false;
					if (entity.m_EntityType == EntityType.P_NPC)
					{
						if (npcController2.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT)
						{
							m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[18].CreateObj();
						}
						else if ((entity.m_NpcPrototype.npcAttribute & 0x10) != 0 && entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
						{
							m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[2].CreateObj();
						}
						else
						{
							switch (npcSubType)
							{
							case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
							{
								if (npcController2.m_Entity.m_NpcPrototype.miscValue3 > 0)
								{
									continue;
								}
								if (npcController2.m_Entity is TreasureEntity treasureEntity)
								{
									if (treasureEntity.m_nOpenedTimes > 0)
									{
										continue;
									}
									if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
									{
										RectTransformWrap value14 = createNpcRect[6].CreateObj();
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = value14;
									}
								}
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(9, out var value15) && !value15)
								{
									flag3 = true;
								}
								break;
							}
							case NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG:
								if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
								{
									m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[19].CreateObj();
								}
								break;
							case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
							{
								if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
								{
									RectTransformWrap rectTransformWrap5 = null;
									if (npcController2.m_Entity.m_NpcPrototype.miscValue >= 1 && npcController2.m_Entity.m_NpcPrototype.miscValue <= 6)
									{
										rectTransformWrap5 = createNpcRect[10 + npcController2.m_Entity.m_NpcPrototype.miscValue].CreateObj();
									}
									if (rectTransformWrap5 != null)
									{
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = rectTransformWrap5;
									}
								}
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(12, out var value13) && !value13)
								{
									flag3 = true;
								}
								break;
							}
							case NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT:
							{
								if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
								{
									m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[3].CreateObj();
								}
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(11, out var value12) && !value12)
								{
									flag3 = true;
								}
								break;
							}
							case NpcPrototype.NPC_SUB_TYPE.NST_DaZuo:
							{
								if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_entity.guid))
								{
									m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[17].CreateObj();
								}
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(13, out var value16) && !value16)
								{
									flag3 = true;
								}
								break;
							}
							default:
							{
								bool flag4 = npcController2.m_NpcEntity.IsCaoYao();
								bool flag5 = npcController2.m_NpcEntity.IsKuangShi();
								bool flag6 = false;
								flag4 = false;
								flag5 = false;
								if ((npcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && !npcController2.m_NpcEntity.IsRandomNpc() && !flag4 && !flag5 && !flag2 && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG) || string.IsNullOrEmpty(npcController2.m_NpcEntity.GetNpcName()) || !npcController2.m_Entity.IsJiaoHuNpc())
								{
									continue;
								}
								if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
								{
									List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
									List<NpcInteract> npcInteractsByNpcIdAndType2 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_COOK);
									List<NpcInteract> npcInteractsByNpcIdAndType3 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ELIXIR);
									List<NpcInteract> npcInteractsByNpcIdAndType4 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_WASH);
									List<NpcInteract> npcInteractsByNpcIdAndType5 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_DAB);
									List<NpcInteract> npcInteractsByNpcIdAndType6 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
									if ((npcInteractsByNpcIdAndType2 != null && npcInteractsByNpcIdAndType2.Count > 0) || (npcInteractsByNpcIdAndType3 != null && npcInteractsByNpcIdAndType3.Count > 0) || (npcInteractsByNpcIdAndType4 != null && npcInteractsByNpcIdAndType4.Count > 0) || (npcInteractsByNpcIdAndType5 != null && npcInteractsByNpcIdAndType5.Count > 0) || (npcInteractsByNpcIdAndType6 != null && npcInteractsByNpcIdAndType6.Count > 0))
									{
										RectTransformWrap rectTransformWrap = createNpcRect[4].CreateObj();
										Image component = rectTransformWrap.rect.GetComponent<Image>();
										if (npcInteractsByNpcIdAndType2.Count > 0)
										{
											component.sprite = Tools.GetIconSprite(IconType.IT_SHOP, "pengren");
										}
										else if (npcInteractsByNpcIdAndType3.Count > 0)
										{
											component.sprite = Tools.GetIconSprite(IconType.IT_SHOP, "liandan");
										}
										else if (npcInteractsByNpcIdAndType4.Count > 0)
										{
											component.sprite = Tools.GetIconSprite(IconType.IT_SHOP, "xilian");
										}
										else if (npcInteractsByNpcIdAndType5.Count > 0)
										{
											component.sprite = Tools.GetIconSprite(IconType.IT_SHOP, "qiaoshou");
										}
										else if (npcInteractsByNpcIdAndType6.Count > 0)
										{
											component.sprite = Tools.GetIconSprite(IconType.IT_SHOP, "20");
										}
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = rectTransformWrap;
									}
									else if (npcInteractsByNpcIdAndType != null && npcInteractsByNpcIdAndType.Count > 0)
									{
										foreach (NpcInteract item in npcInteractsByNpcIdAndType)
										{
											if (item.param0 > 0)
											{
												RectTransformWrap rectTransformWrap2 = createNpcRect[4].CreateObj();
												rectTransformWrap2.rect.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SHOP, npcInteractsByNpcIdAndType.First().param0.ToString());
												m_MapNpcCursorTrans[npcController2.m_Entity.guid] = rectTransformWrap2;
												break;
											}
										}
										if (!m_MapNpcCursorTrans.ContainsKey(npcController2.m_Entity.guid))
										{
											m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[1].CreateObj();
										}
										flag6 = true;
									}
									else if (flag4)
									{
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[8].CreateObj();
									}
									else if (flag5)
									{
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[9].CreateObj();
									}
									else if (flag2)
									{
										RectTransformWrap rectTransformWrap3 = createNpcRect[5].CreateObj();
										Image component2 = rectTransformWrap3.rect.GetComponent<Image>();
										component2.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "wenhao");
										component2.SetNativeSize();
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = rectTransformWrap3;
									}
									else
									{
										RectTransformWrap rectTransformWrap4 = createNpcRect[1].CreateObj();
										m_MapNpcCursorTrans[npcController2.m_Entity.guid] = rectTransformWrap4;
										Image component3 = rectTransformWrap4.rect.GetComponent<Image>();
										if (npcController2.CanAttack(PlayerController.Instance))
										{
											component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcHongMing");
										}
										else if (npcController2.m_NpcEntity.IsRandomNpc())
										{
											component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcTeShu");
										}
										else
										{
											component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcPuTong");
										}
										flag6 = true;
									}
								}
								if (!m_NpcCheckIconTime.TryGetValue(entity, out var value5))
								{
									m_NpcCheckIconTime[entity] = 0f;
									value5 = 0f;
								}
								if (!flag6 || (!(Time.time - value5 > 1f) && !m_MarkActiveChangedNpcIdsShow))
								{
									break;
								}
								m_NpcCheckIconTime[entity] = Time.time;
								List<NpcInteract> npcInteractsByNpcIdAndType7 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
								if (npcInteractsByNpcIdAndType7 != null && npcInteractsByNpcIdAndType7.Count > 0)
								{
									bool flag7 = false;
									foreach (NpcInteract item2 in npcInteractsByNpcIdAndType7)
									{
										if (item2.param0 > 0)
										{
											flag7 = true;
											break;
										}
									}
									if (flag7 && playerEntity.m_MapViewNewFilterToggle.TryGetValue(8, out var value6) && !value6)
									{
										flag3 = true;
									}
								}
								bool value10;
								if (npcController2.CanAttack(PlayerController.Instance))
								{
									if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(7, out var value7) && !value7)
									{
										flag3 = true;
									}
								}
								else if (npcController2.m_NpcEntity.IsRandomNpc())
								{
									if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(6, out var value8) && !value8)
									{
										flag3 = true;
									}
								}
								else if (flag2)
								{
									if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(5, out var value9) && !value9)
									{
										flag3 = true;
									}
								}
								else if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(4, out value10) && !value10)
								{
									flag3 = true;
								}
								npcInteractsByNpcIdAndType7 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
								if ((npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG || (npcInteractsByNpcIdAndType7 != null && npcInteractsByNpcIdAndType7.Count > 0)) && playerEntity.m_MapViewNewFilterToggle.TryGetValue(10, out var value11) && !value11)
								{
									flag3 = true;
								}
								m_MapNpcCursorTrans[npcController2.m_Entity.guid].rect.SetActivate(!flag3);
								Image component4 = m_MapNpcCursorTrans[npcController2.m_Entity.guid].rect.GetComponent<Image>();
								Sprite sprite = null;
								if (!(component4 != null))
								{
									break;
								}
								if (entity.m_EntrustManager != null && Excalibur.Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(entity.m_EntrustManager))
								{
									sprite = ((!Excalibur.Singleton<EntrustGlobalManager>.Instance.IsEntrustCanFinish(entity.m_EntrustManager)) ? Tools.GetIconSprite(IconType.IT_MAPICON, "gantanhao") : Tools.GetIconSprite(IconType.IT_MAPICON, "wenhao"));
								}
								if (sprite == null)
								{
									List<NpcInteract> npcInteractsByNpcIdAndType8 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
									List<NpcInteract> npcInteractsByNpcIdAndType9 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_COOK);
									List<NpcInteract> npcInteractsByNpcIdAndType10 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ELIXIR);
									List<NpcInteract> npcInteractsByNpcIdAndType11 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_WASH);
									List<NpcInteract> npcInteractsByNpcIdAndType12 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_DAB);
									List<NpcInteract> npcInteractsByNpcIdAndType13 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController2.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
									if ((npcInteractsByNpcIdAndType9 != null && npcInteractsByNpcIdAndType9.Count > 0) || (npcInteractsByNpcIdAndType10 != null && npcInteractsByNpcIdAndType10.Count > 0) || (npcInteractsByNpcIdAndType11 != null && npcInteractsByNpcIdAndType11.Count > 0) || (npcInteractsByNpcIdAndType12 != null && npcInteractsByNpcIdAndType12.Count > 0) || (npcInteractsByNpcIdAndType13 != null && npcInteractsByNpcIdAndType13.Count > 0) || (npcInteractsByNpcIdAndType8 != null && npcInteractsByNpcIdAndType8.Count > 0))
									{
										if (npcInteractsByNpcIdAndType9.Count > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, "pengren");
										}
										else if (npcInteractsByNpcIdAndType10.Count > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, "liandan");
										}
										else if (npcInteractsByNpcIdAndType11.Count > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, "xilian");
										}
										else if (npcInteractsByNpcIdAndType12.Count > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, "qiaoshou");
										}
										else if (npcInteractsByNpcIdAndType13.Count > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, "20");
										}
										else if (npcInteractsByNpcIdAndType8.Count > 0)
										{
											foreach (NpcInteract item3 in npcInteractsByNpcIdAndType8)
											{
												if (item3.param0 > 0)
												{
													sprite = Tools.GetIconSprite(IconType.IT_SHOP, npcInteractsByNpcIdAndType8.First().param0.ToString());
												}
											}
										}
									}
									if (sprite == null)
									{
										sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcPuTong");
										if (npcController2.CanAttack(PlayerController.Instance))
										{
											sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcHongMing");
										}
										else if (npcController2.m_NpcEntity.IsRandomNpc())
										{
											sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcTeShu");
										}
									}
								}
								if (component4.sprite != sprite)
								{
									component4.sprite = sprite;
								}
								break;
							}
							}
						}
					}
					else if (entity.m_EntityType == EntityType.P_TELEPORT)
					{
						m_MapNpcCursorTrans[npcController2.m_Entity.guid] = createNpcRect[3].CreateObj();
					}
					if (m_MapNpcCursorTrans.TryGetValue(npcController2.m_Entity.guid, out var value17))
					{
						Vector3 vector3 = WorldPositionToMapPosition(npcController2.Position);
						if (!value17.rect.gameObject.activeSelf && !flag3)
						{
							value17.rect.SetActivate(active: true);
						}
						value17.rect.anchoredPosition = new Vector2(vector3.x - vector.x, vector3.y - vector.y);
					}
				}
				m_MarkActiveChangedNpcIds.Clear();
				m_MarkActiveChangedNpcIdsShow = false;
			}
			if (m_MarkPosChangedNpcIds.Count > 0)
			{
				foreach (long markPosChangedNpcId in m_MarkPosChangedNpcIds)
				{
					m_MapNpcCursorTrans.TryGetValue(markPosChangedNpcId, out var value18);
					if (value18 == null || !value18.rect.gameObject.activeSelf)
					{
						continue;
					}
					UnitController unit3 = WorldManager.Instance.GetUnit(markPosChangedNpcId);
					GameObject gameObject2 = value18.rect.gameObject;
					if (unit3 == null)
					{
						if (gameObject2.activeSelf)
						{
							gameObject2.SetActive(value: false);
						}
					}
					else
					{
						Vector3 vector4 = WorldPositionToMapPosition(unit3.Position);
						value18.rect.anchoredPosition = new Vector2(vector4.x - vector.x, vector4.y - vector.y);
					}
				}
				m_MarkPosChangedNpcIds.Clear();
			}
			if (m_MarkUnActiveChangedNpcIds.Count > 0)
			{
				foreach (long markUnActiveChangedNpcId in m_MarkUnActiveChangedNpcIds)
				{
					m_MapNpcCursorTrans.TryGetValue(markUnActiveChangedNpcId, out var value19);
					if (value19 == null)
					{
						m_MapNpcCursorTrans.Remove(markUnActiveChangedNpcId);
					}
					else if (Excalibur.Singleton<XiangShi>.Instance == null || !Excalibur.Singleton<XiangShi>.Instance.IsClosestPoint(markUnActiveChangedNpcId))
					{
						m_MapNpcCursorTrans.Remove(markUnActiveChangedNpcId);
						if (createNpcRect.TryGetValue(value19.npcCreateIndex, out var value20))
						{
							value20.FreeObj(value19.rect);
						}
					}
				}
				m_MarkUnActiveChangedNpcIds.Clear();
			}
			using (MapPart_Quest.Auto())
			{
				if (Time.time - m_LastQuestUpdateTime >= 1f)
				{
					foreach (KeyValuePair<ShowedQuestCondKey, RectTransform> mapQuestCursorTran in m_MapQuestCursorTrans)
					{
						ShowedQuestCondKey key2 = mapQuestCursorTran.Key;
						RectTransform value21 = mapQuestCursorTran.Value;
						if (value21 != null && m_MapQuestCondMapPos.TryGetValue(key2, out var value22))
						{
							Vector2 anchoredPosition = new Vector2(value22.x - vector.x, value22.y - vector.y);
							if (m_BianYuanOffset != Vector2.zero && anchoredPosition.magnitude >= m_BianYuanOffset.magnitude)
							{
								anchoredPosition = anchoredPosition.normalized * m_BianYuanOffset.magnitude;
							}
							value21.anchoredPosition = anchoredPosition;
						}
					}
					m_LastQuestUpdateTime = Time.time;
				}
				List<QuestLog> doingMainBranchQuest = WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingMainBranchQuest(getFromChache: true);
				if (doingMainBranchQuest.Count > 0)
				{
					for (int k = 0; k < doingMainBranchQuest.Count; k++)
					{
						QuestLog questLog = doingMainBranchQuest[k];
						QuestPrototype questPro = questLog.m_questPro;
						if ((questPro.questType != QUEST_TYPE.QUEST_TYPE_MAIN && questPro.questType != QUEST_TYPE.QUEST_TYPE_BRANCH) || questPro.finish_condition_groupid <= 0)
						{
							continue;
						}
						List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questPro.finish_condition_groupid);
						for (int l = 0; l < infoListByGroup?.Count; l++)
						{
							ConditionPrototype conditionPrototype = infoListByGroup[l];
							ShowedQuestCondKey key3 = new ShowedQuestCondKey
							{
								condId = conditionPrototype.id,
								questId = questPro.Id
							};
							if (!conditionPrototype.NeedShowMapPart())
							{
								if (m_MapQuestCursorTrans.TryGetValue(key3, out var value23))
								{
									if (m_MapZhiXiangBiaoDic.ContainsKey(value23))
									{
										MapZhiXiangBiaoPools.FreeObj(m_MapZhiXiangBiaoDic[value23]);
										m_MapZhiXiangBiaoDic.Remove(value23);
									}
									if (questLog.GetQuestType() == QUEST_TYPE.QUEST_TYPE_MAIN)
									{
										MapQuestCursorTransMainPools.FreeObj(value23);
									}
									else
									{
										MapQuestCursorTransBranchPools.FreeObj(value23);
									}
									m_MapQuestCursorTrans.Remove(key3);
								}
								continue;
							}
							RectTransform rectTransform2 = null;
							Vector3 targetPos = conditionPrototype.GetTargetPos();
							if (targetPos.magnitude != 0f)
							{
								rectTransform2 = CreateOneTaskCursor(questLog, questPro, conditionPrototype);
							}
							if (!(rectTransform2 != null) || !(targetPos != Vector3.zero))
							{
								continue;
							}
							Vector2 vector5 = WorldPositionToMapPosition(targetPos);
							m_MapQuestCondMapPos[key3] = vector5;
							bool flag8 = false;
							bool value25;
							if (questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN && playerEntity.m_MapViewNewFilterToggle.TryGetValue(0, out var value24) && !value24)
							{
								rectTransform2.gameObject.SetActivate(active: false);
								flag8 = true;
							}
							else if (questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH && playerEntity.m_MapViewNewFilterToggle.TryGetValue(1, out value25) && !value25)
							{
								rectTransform2.gameObject.SetActivate(active: false);
								flag8 = true;
							}
							else
							{
								rectTransform2.gameObject.SetActivate(active: true);
							}
							bool flag9 = false;
							Vector2 anchoredPosition2 = new Vector2(vector5.x - vector.x, vector5.y - vector.y);
							if (m_BianYuanOffset != Vector2.zero && anchoredPosition2.magnitude >= m_BianYuanOffset.magnitude)
							{
								rectTransform2.anchoredPosition = anchoredPosition2.normalized * m_BianYuanOffset.magnitude;
								flag9 = true;
							}
							else
							{
								rectTransform2.anchoredPosition = anchoredPosition2;
							}
							RectTransform orElseCreateZhiXiangBiao = GetOrElseCreateZhiXiangBiao(rectTransform2, questLog);
							if (orElseCreateZhiXiangBiao != null)
							{
								orElseCreateZhiXiangBiao.anchoredPosition = anchoredPosition2.normalized * m_BianYuanZhiXiangBiaoOffset.magnitude;
								float num10 = Vector2.Angle(Vector2.up, anchoredPosition2.normalized);
								if (Vector3.Cross(Vector3.forward, anchoredPosition2.normalized).y > 0f)
								{
									num10 = 0f - num10;
								}
								orElseCreateZhiXiangBiao.rotation = Quaternion.AngleAxis(num10, Vector3.forward);
							}
							orElseCreateZhiXiangBiao.SetActivate(flag9 && !flag8);
						}
					}
				}
				using (MapPart_WeiTuo.Auto())
				{
					if (Time.time - m_LastShowEntrustUpdateTime >= 1f)
					{
						m_LastShowEntrustUpdateTime = Time.time;
						m_CurrentShowEntrustManagers = Excalibur.Singleton<EntrustGlobalManager>.Instance.GetNeedZhuiZhongEntrusts();
					}
					m_ActiveEntrustManagers.Clear();
					if (m_CurrentShowEntrustManagers.Count > 0)
					{
						foreach (EntrustManager currentShowEntrustManager in m_CurrentShowEntrustManagers)
						{
							if (!currentShowEntrustManager.GetZhiYingTargetPos(out var targetPos2, fromCache: true))
							{
								continue;
							}
							if (!m_CreatedEntrustManagerCursors.TryGetValue(currentShowEntrustManager, out var value26))
							{
								value26 = WeiTuoPools.CreateObj();
								m_CreatedEntrustManagerCursors[currentShowEntrustManager] = value26;
							}
							Vector3 vector6 = WorldPositionToMapPosition(targetPos2);
							bool flag10 = false;
							if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(3, out var value27) && !value27)
							{
								value26.SetActivate(active: false);
								flag10 = true;
							}
							else
							{
								value26.SetActivate(active: true);
							}
							bool flag11 = false;
							Vector2 anchoredPosition3 = new Vector2(vector6.x - vector.x, vector6.y - vector.y) + scaledDragMapOffset;
							if (m_BianYuanOffset != Vector2.zero && anchoredPosition3.magnitude >= m_BianYuanOffset.magnitude)
							{
								value26.anchoredPosition = anchoredPosition3.normalized * m_BianYuanOffset.magnitude;
								flag11 = true;
							}
							else
							{
								value26.anchoredPosition = anchoredPosition3;
							}
							m_ActiveEntrustManagers.Add(currentShowEntrustManager);
							RectTransform orElseCreateZhiXiangBiao2 = GetOrElseCreateZhiXiangBiao(value26, currentShowEntrustManager);
							if (orElseCreateZhiXiangBiao2 != null)
							{
								orElseCreateZhiXiangBiao2.anchoredPosition = anchoredPosition3.normalized * m_BianYuanZhiXiangBiaoOffset.magnitude;
								float num11 = Vector2.Angle(Vector2.up, anchoredPosition3.normalized);
								if (Vector3.Cross(Vector3.forward, anchoredPosition3.normalized).y > 0f)
								{
									num11 = 0f - num11;
								}
								orElseCreateZhiXiangBiao2.rotation = Quaternion.AngleAxis(num11, Vector3.forward);
							}
							orElseCreateZhiXiangBiao2.SetActivate(flag11 && !flag10);
						}
					}
					m_NeedRemoveEntrustManagers.Clear();
					foreach (KeyValuePair<EntrustManager, RectTransform> createdEntrustManagerCursor in m_CreatedEntrustManagerCursors)
					{
						EntrustManager key4 = createdEntrustManagerCursor.Key;
						if (!m_ActiveEntrustManagers.Contains(key4))
						{
							m_NeedRemoveEntrustManagers.Add(key4);
						}
					}
					if (m_NeedRemoveEntrustManagers != null)
					{
						foreach (EntrustManager needRemoveEntrustManager in m_NeedRemoveEntrustManagers)
						{
							if (m_CreatedEntrustManagerCursors.ContainsKey(needRemoveEntrustManager))
							{
								Transform key5 = m_CreatedEntrustManagerCursors[needRemoveEntrustManager];
								if (m_MapZhiXiangBiaoDic.ContainsKey(key5))
								{
									MapZhiXiangBiaoPools.FreeObj(m_MapZhiXiangBiaoDic[key5]);
									m_MapZhiXiangBiaoDic.Remove(key5);
								}
								WeiTuoPools.FreeObj(m_CreatedEntrustManagerCursors[needRemoveEntrustManager]);
								m_CreatedEntrustManagerCursors.Remove(needRemoveEntrustManager);
							}
						}
					}
				}
				using (MapPart_XuanShang.Auto())
				{
					if (Time.time - m_LastShowXuanShangUpdateTime >= 1f)
					{
						m_LastShowXuanShangUpdateTime = Time.time;
						m_CurrentShowXuanShangQuests = Excalibur.Singleton<XuanShangManager>.Instance.GetDoingZuiZhongXuanShangQuests();
					}
					m_ActiveXuanShangQuests.Clear();
					if (m_CurrentShowXuanShangQuests.Count > 0)
					{
						foreach (XuanShangQuest currentShowXuanShangQuest in m_CurrentShowXuanShangQuests)
						{
							if (!currentShowXuanShangQuest.GetZhiYingTargetPos(out var targetPos3, fromCache: true))
							{
								continue;
							}
							if (!m_CreatedXuanShangQuestCursors.TryGetValue(currentShowXuanShangQuest, out var value28))
							{
								value28 = XuanShangQuestCursorsPools.CreateObj();
								m_CreatedXuanShangQuestCursors[currentShowXuanShangQuest] = value28;
							}
							Vector3 vector7 = WorldPositionToMapPosition(targetPos3);
							bool flag12 = false;
							if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(2, out var value29) && !value29)
							{
								value28.SetActivate(active: false);
								flag12 = true;
							}
							else
							{
								value28.SetActivate(active: true);
							}
							bool flag13 = false;
							Vector2 anchoredPosition4 = new Vector2(vector7.x - vector.x, vector7.y - vector.y) + scaledDragMapOffset;
							if (m_BianYuanOffset != Vector2.zero && anchoredPosition4.magnitude >= m_BianYuanOffset.magnitude)
							{
								value28.anchoredPosition = anchoredPosition4.normalized * m_BianYuanOffset.magnitude;
								flag13 = true;
							}
							else
							{
								value28.anchoredPosition = anchoredPosition4;
							}
							m_ActiveXuanShangQuests.Add(currentShowXuanShangQuest);
							RectTransform orElseCreateZhiXiangBiao3 = GetOrElseCreateZhiXiangBiao(value28, currentShowXuanShangQuest);
							if (orElseCreateZhiXiangBiao3 != null)
							{
								orElseCreateZhiXiangBiao3.anchoredPosition = anchoredPosition4.normalized * m_BianYuanZhiXiangBiaoOffset.magnitude;
								float num12 = Vector2.Angle(Vector2.up, anchoredPosition4.normalized);
								if (Vector3.Cross(Vector3.forward, anchoredPosition4.normalized).y > 0f)
								{
									num12 = 0f - num12;
								}
								orElseCreateZhiXiangBiao3.rotation = Quaternion.AngleAxis(num12, Vector3.forward);
							}
							orElseCreateZhiXiangBiao3.SetActivate(flag13 && !flag12);
						}
					}
					m_NeedRemoveXuanShangQuests.Clear();
					foreach (KeyValuePair<XuanShangQuest, RectTransform> createdXuanShangQuestCursor in m_CreatedXuanShangQuestCursors)
					{
						XuanShangQuest key6 = createdXuanShangQuestCursor.Key;
						if (!m_ActiveXuanShangQuests.Contains(key6))
						{
							m_NeedRemoveXuanShangQuests.Add(key6);
						}
					}
					if (m_NeedRemoveXuanShangQuests != null)
					{
						foreach (XuanShangQuest needRemoveXuanShangQuest in m_NeedRemoveXuanShangQuests)
						{
							Transform key7 = m_CreatedXuanShangQuestCursors[needRemoveXuanShangQuest];
							if (m_MapZhiXiangBiaoDic.ContainsKey(key7))
							{
								MapZhiXiangBiaoPools.FreeObj(m_MapZhiXiangBiaoDic[key7]);
								m_MapZhiXiangBiaoDic.Remove(key7);
							}
							XuanShangQuestCursorsPools.FreeObj(m_CreatedXuanShangQuestCursors[needRemoveXuanShangQuest]);
							m_CreatedXuanShangQuestCursors.Remove(needRemoveXuanShangQuest);
						}
					}
				}
			}
			int num13 = 0;
			foreach (KeyValuePair<int, Dictionary<long, long>> onActiveBox in WorldManager.Instance.m_OnActiveBoxList)
			{
				foreach (KeyValuePair<long, long> item4 in onActiveBox.Value)
				{
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(item4.Value) as NpcEntity;
					TreasureEntity treasureEntity2 = npcEntity as TreasureEntity;
					if (npcEntity.isActive && treasureEntity2.m_nOpenedTimes <= 0)
					{
						if (!m_MapNpcCursorTrans.ContainsKey(npcEntity.guid))
						{
							m_MapNpcCursorTrans[npcEntity.guid] = createNpcRect[7].CreateObj();
						}
						Vector3 vector8 = WorldPositionToMapPosition(new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z));
						RectTransformWrap rectTransformWrap6 = m_MapNpcCursorTrans[npcEntity.guid];
						rectTransformWrap6.rect.SetActivate(active: true);
						rectTransformWrap6.rect.anchoredPosition = new Vector2(vector8.x - vector.x, vector8.y - vector.y) + scaledDragMapOffset;
						num13++;
					}
				}
			}
			using (MapAreaEvent_Quest.Auto())
			{
				if (Time.time - m_LastMuBiaoDianUpdateTime >= 1f)
				{
					m_LastMuBiaoDianUpdateTime = Time.time;
					m_MapAreaEventsTemp.Clear();
					m_MapMuBiaoPosDic.Clear();
					Excalibur.Singleton<MapAreaEventManager>.Instance.GetMapAreaEventNeedShowInQuest(ref m_MapAreaEventsTemp);
					foreach (MapAreaEvent item5 in m_MapAreaEventsTemp)
					{
						Dictionary<object, Vector3> muBiaoPosDic = item5.GetMuBiaoPosDic();
						m_MapMuBiaoPosDic.AddRange(muBiaoPosDic);
					}
				}
				m_ActiveMuBiaoDianKeys.Clear();
				foreach (KeyValuePair<object, Vector3> item6 in m_MapMuBiaoPosDic)
				{
					object key8 = item6.Key;
					Vector3 vector9 = WorldPositionToMapPosition(item6.Value);
					RectTransformWrap value30 = null;
					if (!m_MapMuBiaoTrans.TryGetValue(key8, out value30))
					{
						value30 = createNpcRect[5].CreateObj();
						value30.rect.SetActivate(active: true);
						m_MapMuBiaoTrans[key8] = value30;
					}
					if (value30 != null)
					{
						Vector2 anchoredPosition5 = new Vector2(vector9.x - vector.x, vector9.y - vector.y);
						if (m_BianYuanOffset != Vector2.zero && anchoredPosition5.magnitude >= m_BianYuanOffset.magnitude)
						{
							anchoredPosition5 = anchoredPosition5.normalized * m_BianYuanOffset.magnitude;
						}
						value30.rect.anchoredPosition = anchoredPosition5;
						m_ActiveMuBiaoDianKeys.Add(key8);
					}
				}
				List<RectTransformWrap> list = null;
				foreach (KeyValuePair<object, RectTransformWrap> mapMuBiaoTran in m_MapMuBiaoTrans)
				{
					object key9 = mapMuBiaoTran.Key;
					if (!m_ActiveMuBiaoDianKeys.Contains(key9))
					{
						if (list == null)
						{
							list = new List<RectTransformWrap>();
						}
						list.Add(mapMuBiaoTran.Value);
					}
				}
				if (list != null)
				{
					foreach (RectTransformWrap item7 in list)
					{
						if (createNpcRect.TryGetValue(item7.npcCreateIndex, out var value31))
						{
							value31.FreeObj(item7.rect);
						}
					}
				}
			}
			if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos != Vector3.zero)
			{
				if (customMoBiaoRectTransform == null)
				{
					customMoBiaoRectTransform = UnityEngine.Object.Instantiate(UICustomMuBiaoCursor, UICustomMuBiaoCursor.parent);
				}
				Vector2 vector10 = WorldPositionToMapPosition(WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos);
				bool active = false;
				Vector2 anchoredPosition6 = vector10 - vector + scaledDragMapOffset;
				if (m_BianYuanOffset != Vector2.zero && anchoredPosition6.magnitude >= m_BianYuanOffset.magnitude)
				{
					customMoBiaoRectTransform.anchoredPosition = anchoredPosition6.normalized * m_BianYuanOffset.magnitude;
					active = true;
				}
				else
				{
					customMoBiaoRectTransform.anchoredPosition = anchoredPosition6;
				}
				customMoBiaoRectTransform.SetActivate(active: true);
				RectTransform orElseCreateZhiXiangBiao4 = GetOrElseCreateZhiXiangBiao(customMoBiaoRectTransform, 0);
				if (orElseCreateZhiXiangBiao4 != null)
				{
					orElseCreateZhiXiangBiao4.anchoredPosition = customMoBiaoRectTransform.anchoredPosition.normalized * m_BianYuanZhiXiangBiaoOffset.magnitude;
					float num14 = Vector2.Angle(Vector2.up, anchoredPosition6.normalized);
					if (Vector3.Cross(Vector3.forward, anchoredPosition6.normalized).y > 0f)
					{
						num14 = 0f - num14;
					}
					orElseCreateZhiXiangBiao4.rotation = Quaternion.AngleAxis(num14, Vector3.forward);
				}
				orElseCreateZhiXiangBiao4.SetActivate(active);
			}
			else
			{
				customMoBiaoRectTransform.SetActivate(active: false);
				customMuBiaoArrowRect.SetActivate(active: false);
			}
			if (flag)
			{
				RefreshCustomTarget(vector);
			}
			if (flag || Time.time - m_ZhiYingXianUpdateTime >= 1f)
			{
				m_ZhiYingXianUpdateTime = Time.time;
				if (PlayerHintComponent.Instance != null && PlayerHintComponent.Instance.m_targetPos != Vector3.zero)
				{
					UILine.SetActivate(active: true);
					UILineMatching component5 = UILine.GetComponent<UILineMatching>();
					component5.SetStartPoint(UIMapPlayerCursor.anchoredPosition);
					Vector2 endPoint = WorldPositionToMapPosition(PlayerHintComponent.Instance.m_targetPos) - vector + scaledDragMapOffset;
					if (m_BianYuanOffset != Vector2.zero && endPoint.magnitude >= m_BianYuanOffset.magnitude)
					{
						endPoint = endPoint.normalized * m_BianYuanOffset.magnitude;
					}
					component5.SetEndPoint(endPoint);
					component5.Reset();
				}
				else
				{
					UILine.SetActivate(active: false);
				}
			}
			m_LastFramePlayerPos = position;
		}
	}

	private void SetDaZuoZhiXiangCursor()
	{
		if (daZuoCursor == null)
		{
			daZuoZhiXiangBiao.SetActivate(active: false);
			return;
		}
		daZuoCursor.rect.SetActivate(active: true);
		Vector2 vector = WorldPositionToMapPosition(PlayerController.Instance.Position);
		Vector3 vector2 = WorldPositionToMapPosition(Excalibur.Singleton<XiangShi>.Instance.ClosestPoint.savePos);
		Vector2 vector3 = new Vector2(vector2.x - vector.x, vector2.y - vector.y);
		if (vector3.magnitude >= m_BianYuanOffset.magnitude)
		{
			daZuoCursor.rect.anchoredPosition = vector3.normalized * m_BianYuanOffset.magnitude;
			if (daZuoZhiXiangBiao != null)
			{
				float num = Vector2.Angle(Vector2.up, vector3);
				num = ((Vector3.Cross(Vector3.up, vector3).z > 0f) ? num : (0f - num));
				daZuoZhiXiangBiao.anchoredPosition = vector3.normalized * m_BianYuanZhiXiangBiaoOffset.magnitude;
				daZuoZhiXiangBiao.rotation = Quaternion.AngleAxis(num, Vector3.forward);
			}
			daZuoZhiXiangBiao.SetActivate(active: true);
		}
		else
		{
			daZuoCursor.rect.anchoredPosition = vector3;
			daZuoZhiXiangBiao.SetActivate(active: false);
		}
	}

	public void ClearClosestDaZuoPoint()
	{
		daZuoCursor = null;
		daZuoZhiXiangBiao?.SetActivate(active: false);
	}

	public RectTransform GetPoolRect()
	{
		RectTransform rectTransform = null;
		if (pools.Count > 0)
		{
			rectTransform = pools[pools.Count - 1];
			pools.RemoveAt(pools.Count - 1);
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(UICustomMuBiaoCursor, UICustomMuBiaoCursor.parent);
		}
		return rectTransform;
	}

	public void PoolRect(RectTransform rect)
	{
		if (!(rect == null))
		{
			rect.SetActivate(active: false);
			pools.Add(rect);
		}
	}

	private void RefreshCustomTarget(Vector2 playerMapPos)
	{
		if (!(WorldManager.Instance != null) || WorldManager.Instance.m_PlayerEntity == null || WorldManager.Instance.m_PlayerEntity.m_customTargetInfos == null)
		{
			return;
		}
		foreach (CustomTargetInfoData customTargetInfo in WorldManager.Instance.m_PlayerEntity.m_customTargetInfos)
		{
			if (customTargetInfo.rectTransform == null)
			{
				customTargetInfo.rectTransform = GetPoolRect();
				string path = "Prefab/UISprite/UI_MapMark/标记" + customTargetInfo.data.index;
				customTargetInfo.rectTransform.GetComponent<Image>().sprite = ResourceManager.Instance.GetSprite(path);
				customTargetInfo.rectTransform.SetActivate(active: true);
				customTargetInfo.rectTransform.SetAsLastSibling();
				customTargetInfo.rectTransform.GetComponent<Image>().SetNativeSize();
			}
			Vector3 worldPos = new Vector3(customTargetInfo.data.posX, customTargetInfo.data.posY, customTargetInfo.data.posZ);
			Vector2 anchoredPosition = WorldPositionToMapPosition(worldPos) - playerMapPos + scaledDragMapOffset;
			customTargetInfo.rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private Quaternion GetUnitMapDirection(UnitController unit)
	{
		Vector3 direction = unit.Direction;
		direction.y = 0f;
		float num = Vector3.Angle(Vector3.forward, direction.normalized);
		if (Vector3.Cross(Vector3.forward, direction.normalized).y > 0f)
		{
			num = 0f - num;
		}
		return Quaternion.AngleAxis(num, Vector3.forward) * Quaternion.AngleAxis(90f, Vector3.forward);
	}

	private Vector2 WorldPositionToMapPosition(Vector3 worldPos)
	{
		Vector3 vector = worldPos;
		float z = vector.x + m_MapWorldOffset.x;
		float x = vector.z + m_MapWorldOffset.y;
		vector.x = x;
		vector.z = z;
		float num = 1f - (vector.x - -512f) / 3072f;
		float num2 = (vector.z - -256f) / 2560f;
		float x2 = num * textureWidth * (float)xCount * zoomScale;
		float y = num2 * textureHeight * (float)yCount * zoomScale;
		return new Vector2(x2, y);
	}

	private RectTransform CreateOneTaskCursor(QuestLog questLog, QuestPrototype quest, ConditionPrototype conditionPrototype)
	{
		ShowedQuestCondKey key = new ShowedQuestCondKey
		{
			questId = quest.Id,
			condId = conditionPrototype.id
		};
		if (!m_MapQuestCursorTrans.TryGetValue(key, out var value))
		{
			if (quest.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
			{
				m_MapQuestCursorTrans[key] = MapQuestCursorTransMainPools.CreateObj();
			}
			if (quest.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
			{
				value = MapQuestCursorTransBranchPools.CreateObj();
				m_MapQuestCursorTrans[key] = value;
			}
		}
		return value;
	}

	public void SetQuestCanFinish(object questObj, bool canFinish)
	{
		m_IsQuestCanFinishDic[questObj] = canFinish;
	}

	public RectTransform GetOrElseCreateZhiXiangBiao(object key, object questObj)
	{
		if (m_MapZhiXiangBiaoDic.TryGetValue(key, out var value))
		{
			return value;
		}
		value = MapZhiXiangBiaoPools.CreateObj();
		m_MapZhiXiangBiaoDic[key] = value;
		Image component = value.GetComponent<Image>();
		Sprite sprite = component.sprite;
		if (questObj is QuestLog questLog)
		{
			if (questLog.IsMainQuest())
			{
				sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozhuxian");
			}
			else if (questLog.IsSubQuest())
			{
				sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozhixian");
			}
		}
		else if (questObj is EntrustManager)
		{
			sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaoweituo");
		}
		else if (questObj is XuanShangQuest)
		{
			sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaoxuanshang");
		}
		else if (questObj is int && (int)questObj == 0)
		{
			sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozidingyi");
		}
		sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "biaocommon");
		component.sprite = sprite;
		return value;
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		MPETypes type = args.Type;
		if ((uint)(type - 88) <= 1u && mailTip != null)
		{
			int allUnReadCount = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetAllUnReadCount();
			mailTip.SetActive(allUnReadCount > 0);
			mailUnReadCount.SetLocalText(allUnReadCount.ToString());
		}
		return true;
	}
}
