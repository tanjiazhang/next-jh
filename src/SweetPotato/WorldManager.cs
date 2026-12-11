using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Common;
using DG.Tweening;
using Excalibur;
using KWS;
using ModSpace;
using ProceduralWorlds.HDRPTOD;
using Steamworks;
using SweetPotato.JiGuan;
using SweetPotato.laoying;
using TheVegetationEngine;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SweetPotato;

public class WorldManager : MonoBehaviour, IWorldCullService
{
	public delegate object CallBackGetManager(NpcEntity npc);

	public static WorldManager Instance;

	public bool m_bEnterEditMode;

	public int m_LoadSceneTargetSceneIndex = -1;

	public PlayerEntity m_PlayerEntity;

	public Dictionary<long, UnitEntity> m_EntityDir = new Dictionary<long, UnitEntity>();

	public static List<LocatableController> TEMP = new List<LocatableController>();

	public Dictionary<long, DeadUnitEntityInfo> m_DeadEntityInfoDir = new Dictionary<long, DeadUnitEntityInfo>();

	public bool m_SceneHourChangeStarted;

	public int m_CharacterLine = 1;

	public bool m_CurrentDiffWin;

	public Dictionary<int, List<UnitEntity>> m_EntityDirList = new Dictionary<int, List<UnitEntity>>();

	public Dictionary<long, LocatableController> m_Dir = new Dictionary<long, LocatableController>();

	public List<LocatableController> m_DirList = new List<LocatableController>();

	public List<LocatableController> m_DirListForCull = new List<LocatableController>();

	public Dictionary<int, Dictionary<long, long>> m_NotActiveBoxList = new Dictionary<int, Dictionary<long, long>>();

	public Dictionary<int, Dictionary<long, long>> m_OnActiveBoxList = new Dictionary<int, Dictionary<long, long>>();

	public Dictionary<long, BuildEntity> m_BuildEntityDir = new Dictionary<long, BuildEntity>();

	public List<LootItem> m_LootItemDir = new List<LootItem>();

	public List<long> m_WillRemoveId = new List<long>();

	public List<long> m_WillRemoveUnitId = new List<long>();

	public Vector3 m_SavedCameraEularAngle = Vector3.zero;

	public Vector3 m_beforeBattleCameraEularAngle = Vector3.zero;

	public uint m_postbattleYed;

	public TouchInput m_TouchInput;

	[HideInInspector]
	public Texture M_MapTexture;

	public bool m_bLoadingScene;

	public bool m_bLoadingSceneMain;

	public List<int> m_TmpKilledList = new List<int>();

	public int m_postActiveChuanwen;

	public bool m_bHasDirectionInputed;

	public MapInitInfo m_MapInitInfo = new MapInitInfo();

	public Dictionary<string, GameObject> m_WorldGameObjects = new Dictionary<string, GameObject>();

	public Dictionary<string, List<GameObject>> m_WorldGameObjectsWithTag = new Dictionary<string, List<GameObject>>();

	public Dictionary<long, List<GameObject>> m_UnitInObjRectDic = new Dictionary<long, List<GameObject>>();

	public bool NeedInitEnitity = true;

	private MapInfo _CurMapinfo;

	public bool m_BlockEntity;

	public LoadSceneMode m_LoadSceneMode;

	private MainView m_mainView;

	public List<LaoYing> m_LaoYings = new List<LaoYing>();

	public bool m_bEnteredMap = true;

	public bool mbPlayFightMusic;

	public bool mbPlayMusicByJuQing;

	public bool mbPlaySpecialMusic;

	public bool mbPlayYouYinMusic;

	public PlayerVMFreeCamera m_PlayerVMFreeCamera;

	public CameraType m_CameraType;

	public CameraType m_LastCameraType;

	public bool m_IsFreezeTime;

	public bool m_HideNpc;

	public PlayerInputAction m_PlayerInputAction;

	public bool shouldToggleCursor;

	public Dictionary<long, NpcEntity> m_TeleportDir = new Dictionary<long, NpcEntity>();

	public bool isJumpBtnDown;

	public bool isJumpBtnHold;

	public bool isOpenGM;

	public bool needRefreshNpcItemSpecial = true;

	public bool postScriptExecuted;

	public Dictionary<long, string> m_CustomSpellSfx = new Dictionary<long, string>();

	public Dictionary<int, long> m_CustomWeaponSfx = new Dictionary<int, long>();

	public Dictionary<int, long> m_CustomQingGongAnim = new Dictionary<int, long>();

	public Dictionary<int, Dictionary<int, string>> m_RepalceQingGongAnimMap = new Dictionary<int, Dictionary<int, string>>();

	public Action OnLoadSceneFinish;

	private static bool isTouchMoveController = false;

	public bool m_CreateCube;

	public GameObject m_CameraLight;

	public GameObject m_SunLight;

	public GameObject m_CameraVolume;

	public GameObject m_CustomPassVolume;

	public GameObject m_TheVegetationEngine;

	public GameObject m_LPTerrainHuge;

	public int m_OpNpcCount;

	public HDAdditionalLightData m_MainLightData;

	public Volume[] m_LocalVolume;

	public bool m_EnteredWorld;

	public List<TodStruct> m_TodStructList = new List<TodStruct>();

	public GameObject m_TodParent;

	public bool m_LastCPVCheckDepth;

	public Transform m_PlayerTransform;

	private static readonly ProfilerMarker m_CreateObject = new ProfilerMarker("CreateObject");

	public CullingGroup m_CullingGroup;

	private BoundingSphere[] m_Spheres;

	private FPSDisplayPlayer m_FPSDisplayPlayer;

	public Color m_MainQuestColor;

	public Color m_SubQuestColor;

	public Color m_QiyuQuestColor;

	public Color m_EntrustQuestcolor;

	public Color m_XuanShangQuestcolor;

	public Color m_MapAreaEventColor;

	public Color F0F0F0Textcolor;

	public Color FF0000Textcolor;

	public bool useMouse = true;

	public AttriTypeLimit m_AttriTypeLimit;

	public bool isInCheckJingYuZhuRefreshEnum;

	public bool isInRefreshJingYuZhuInfosEnum;

	public bool m_bAutoSave;

	private static readonly ProfilerMarker m_Marker1 = new ProfilerMarker("m_Marker1");

	private static readonly ProfilerMarker m_Marker2 = new ProfilerMarker("m_Marker2");

	private static readonly ProfilerMarker m_Marker3 = new ProfilerMarker("m_Marker3");

	private int m_FramingCount;

	private int m_CalFramingCount;

	private static int[] FrameIndex = new int[9] { 0, 1, -1, 100, 101, 99, -100, -99, -101 };

	private static readonly ProfilerMarker npcsort = new ProfilerMarker("npcsort");

	private List<long> m_WillDeleteId = new List<long>();

	private static List<UnitEntity> createEntity = new List<UnitEntity>();

	private static readonly ProfilerMarker m_NpcMarker = new ProfilerMarker("Player");

	private static readonly ProfilerMarker m_NpcMarker1 = new ProfilerMarker("UpdateDistance");

	private static readonly ProfilerMarker m_NpcMarker2 = new ProfilerMarker("Npc");

	private static readonly ProfilerMarker m_NpcMarker3 = new ProfilerMarker("Other");

	private static readonly ProfilerMarker m_NpcMarker4 = new ProfilerMarker("Other4");

	private static readonly ProfilerMarker m_NpcMarker5 = new ProfilerMarker("Other5");

	private static readonly ProfilerMarker m_PlayerEntity1 = new ProfilerMarker("m_PlayerEntity");

	private static readonly ProfilerMarker MapManager1 = new ProfilerMarker("MapManager");

	private static readonly ProfilerMarker MapAreaEventManager1 = new ProfilerMarker("MapAreaEventManager");

	private static readonly ProfilerMarker XuanShangManager1 = new ProfilerMarker("XuanShangManager");

	private static readonly ProfilerMarker EntrustGlobalManager1 = new ProfilerMarker("EntrustGlobalManager");

	private static readonly ProfilerMarker VirtualEventManager1 = new ProfilerMarker("VirtualEventManager");

	private static readonly ProfilerMarker BuYeJingManager1 = new ProfilerMarker("BuYeJingManager");

	private static readonly ProfilerMarker FuBenManager1 = new ProfilerMarker("FuBenManager");

	private static readonly ProfilerMarker JailManager1 = new ProfilerMarker("JailManager");

	private static readonly ProfilerMarker GuanQiaManager1 = new ProfilerMarker("GuanQiaManager");

	private static readonly ProfilerMarker MenPaiWarManager1 = new ProfilerMarker("MenPaiWarManager");

	private static readonly ProfilerMarker HuaShanLunjianManager1 = new ProfilerMarker("HuaShanLunjianManager");

	private static readonly ProfilerMarker QingLouManager1 = new ProfilerMarker("QingLouManager1");

	private static readonly ProfilerMarker NpcConditionalDialogue1 = new ProfilerMarker("NpcConditionalDialogue1");

	private static readonly ProfilerMarker GameManualManager1 = new ProfilerMarker("GameManualManager1");

	private static readonly ProfilerMarker YunBiaoManager1 = new ProfilerMarker("YunBiaoManager1");

	private static readonly ProfilerMarker BuildManager1 = new ProfilerMarker("BuildManager1");

	private static readonly ProfilerMarker ListenerSpellManager1 = new ProfilerMarker("ListenerSpellManager1");

	private static readonly ProfilerMarker QianXingManager1 = new ProfilerMarker("QianXingManager1");

	private static readonly ProfilerMarker XunWenManager1 = new ProfilerMarker("XunWenManager1");

	private static readonly ProfilerMarker GrowManager1 = new ProfilerMarker("GrowManager1");

	private static readonly ProfilerMarker ShotcutExecuter1 = new ProfilerMarker("ShotcutExecuter1");

	private float m_ShadowTime;

	private int m_ShadowTimeByCount;

	private int m_TodIndex = -1;

	public bool m_waitFileView;

	private float m_AutoTrasnperentCD;

	private string shaderNameProp = "BOXOPHOBIC/The Vegetation Engine/Default/Prop Standard Lit";

	private string shaderNameLeaf = "BOXOPHOBIC/The Vegetation Engine/Default/Leaf Standard Lit";

	private string shaderNameLeaf1 = "BOXOPHOBIC/The Vegetation Engine/Default/Leaf Subsurface Lit";

	private List<GameObject> m_ListTransperentObjs;

	private static float SAVE_INTERVAL = 600f;

	private float autoSaveTime = SAVE_INTERVAL;

	private float m_curMusicVolume = 1f;

	public static List<long> BUILD_REMOVE_LIST = new List<long> { 2003L, 2013L, 2014L, 2018L };

	private GameObject m_TestObject;

	public NpcController TestMesh1npcController;

	public NpcController TestMesh1npcController2;

	private float m_LastSwitchTargetTime;

	private float m_LastSwitchTargetKeyHoldTime;

	private bool mbUIDrag;

	private bool m_ShoubingMoved;

	private Vector2 m_ShoubingMovedDir = Vector2.zero;

	private bool m_isShouBingMode;

	private bool isSteamDeck;

	private bool m_isShouBingKeyboard;

	public bool sendlogfile;

	public GameObject m_SceneCustomObj;

	public Dictionary<string, GameObject> m_SceneCustomObjDic = new Dictionary<string, GameObject>();

	private static HashSet<string> m_JiGuanCiLunName = new HashSet<string> { "jiguan_cilun_01", "jiguan_cilun_02", "jiguan_cilun_03", "jiguan_cilun_04", "jiguan_cilun_05", "jiguan_cilun_06" };

	public GameObject npcwallObj;

	private bool npcwallObjSet;

	private Material smokeMat;

	private Sequence freezeTimeSeq;

	public bool m_IsInJuQing;

	public bool m_IsConditionAnim;

	public List<long> TuiChuZhanDouHideNpcIds = new List<long>();

	private bool old_loadDistant;

	private bool old_loadDistant256Force;

	private int old_loadRangeBigExtra;

	public bool m_IsModSetSceneLoadDistance;

	public static List<SpawnPointPrototype> m_72000To80000SpawnPointPrototypes = new List<SpawnPointPrototype>();

	private static readonly ProfilerMarker sRandomMinDistanceSpawnPoint = new ProfilerMarker("WorldManager.RandomMinDistanceSpawnPoint");

	private static KDTree<SpawnPointPrototype> _waypointKDTree;

	private static List<SpawnPointPrototype> _randomWayCachePoint = new List<SpawnPointPrototype>();

	private readonly object _dictLock = new object();

	private Ray ray1;

	public MapInfo m_CurMapinfo
	{
		get
		{
			return _CurMapinfo;
		}
		private set
		{
			if (_CurMapinfo != value)
			{
				_CurMapinfo = value;
				EnterGameScene();
			}
		}
	}

	public int loaddis => 2500;

	public int removedis => 4900;

	public bool IsShouBingMode
	{
		get
		{
			return m_isShouBingMode;
		}
		set
		{
			if (m_isShouBingMode != value)
			{
				m_isShouBingMode = value;
				if (!m_isShouBingMode)
				{
					IsShouBingKeyboard = false;
					IsShouBingMainUIMouseShow = false;
				}
				Texture2D texture2D = ResourceManager.Instance.mouseTexs[value ? 1 : 0];
				if (texture2D != null)
				{
					AppGame.Instance.SetMouseCursor(texture2D, value, value);
				}
				SelectablePanel.IsShouBingMode = value;
				FormManager.Instance.OnReset(value);
				if (Debuger.EnableLog)
				{
					Debuger.Log("手柄鼠标模式");
				}
				MainUILayer.Instance.CheckShouBingLayer();
			}
		}
	}

	public bool IsSteamDeck
	{
		get
		{
			if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized)
			{
				isSteamDeck = SteamUtils.IsSteamRunningOnSteamDeck();
			}
			return isSteamDeck;
		}
		private set
		{
		}
	}

	public bool IsShouBingKeyboard
	{
		get
		{
			return m_isShouBingKeyboard;
		}
		set
		{
			if (m_isShouBingKeyboard == value)
			{
				return;
			}
			m_isShouBingKeyboard = value;
			if (m_isShouBingKeyboard)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("手柄键盘模式");
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.Log("手柄鼠标模式");
			}
			MainUILayer.Instance.CheckShouBingLayer();
		}
	}

	public bool IsShouBingMouse => !IsShouBingKeyboard;

	public bool IsShouBingMainUIMouseShow { get; set; }

	public bool IsPlayerTeamMember(long guid)
	{
		if (m_PlayerEntity == null)
		{
			return false;
		}
		return m_PlayerEntity.m_JoinTeamIdList.Contains(guid);
	}

	public int GetPlayerModID(ulong platformModId)
	{
		if (m_PlayerEntity == null)
		{
			return ++GameSaving.Instance.ModIdMax;
		}
		if (m_PlayerEntity.UseModIdKeyPair.TryGetValue(platformModId, out var value))
		{
			return value;
		}
		return ++GameSaving.Instance.ModIdMax;
	}

	public long calcuateNpcUnitMemory(CallBackGetManager func, string tag)
	{
		long num = 0L;
		long num2 = 0L;
		MMemoryUsageInfo result = default(MMemoryUsageInfo);
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			if (item.Value is NpcEntity npc)
			{
				object obj = func(npc);
				if (obj != null)
				{
					MMemoryUsageInfo usage = MemoryMeasurementUtility.Calculate(obj);
					result.Merge(usage);
					num += usage.IncludedMemory;
					num2++;
				}
			}
		}
		object obj2 = func(m_PlayerEntity);
		MMemoryUsageInfo mMemoryUsageInfo = default(MMemoryUsageInfo);
		if (obj2 != null)
		{
			mMemoryUsageInfo = MemoryMeasurementUtility.Calculate(obj2);
			num += mMemoryUsageInfo.IncludedMemory;
			num2++;
			result.Merge(mMemoryUsageInfo);
		}
		string text = MemoryMeasurementUtility.GenerateReport(result);
		string text2 = MemoryMeasurementUtility.GenerateReport(mMemoryUsageInfo);
		UnityEngine.Debug.LogFormat("calcuateNpcUnitMemory {0} plr\n" + text2, tag);
		UnityEngine.Debug.LogFormat("calcuateNpcUnitMemory {0}\n" + text, tag);
		UnityEngine.Debug.LogFormat("calcuateNpcUnitMemory {0} total {1}MB cnt {2} avg {3}", tag, (float)num * 1f / 1048576f, num2, (num2 == 0L) ? 0 : (num / num2));
		return num;
	}

	public void calcNpcMemory()
	{
		long num = 0L;
		long num2 = 0L;
		MMemoryUsageInfo result = default(MMemoryUsageInfo);
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			if (item.Value is NpcEntity obj)
			{
				MMemoryUsageInfo usage = MemoryMeasurementUtility.Calculate(obj);
				result.Merge(usage);
				num += usage.IncludedMemory;
				num2++;
			}
		}
		MMemoryUsageInfo result2 = default(MMemoryUsageInfo);
		if (m_PlayerEntity != null)
		{
			MMemoryUsageInfo mMemoryUsageInfo = MemoryMeasurementUtility.Calculate(m_PlayerEntity);
			num += mMemoryUsageInfo.IncludedMemory;
			num2++;
			result.Merge(mMemoryUsageInfo);
			result2 = mMemoryUsageInfo;
		}
		string text = MemoryMeasurementUtility.GenerateReport(result);
		string text2 = MemoryMeasurementUtility.GenerateReport(result2);
		UnityEngine.Debug.LogFormat("calcNpcMemory plr\n" + text2);
		UnityEngine.Debug.LogFormat("calcNpcMemory \n" + text);
		UnityEngine.Debug.LogFormat("calcNpcMemory total {0}MB cnt {1} avg {2}", (float)num * 1f / 1048576f, num2, (num2 == 0L) ? 0 : (num / num2));
	}

	public void calcNpcMgrMemory()
	{
		long num = 0L;
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_itemStorage, "itemStorage");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_SocialManager, "SocialManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_AttriManager, "AttriManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_JingMaiGraphMgr, "JingMaiGraphMgr");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_JingMaiWuZhangManager, "JingMaiWuZhangManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_JingMaiEditManager, "JingMaiEditManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_GuanTongManager, "GuanTongManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_JingJieGraphMgr, "JingJieGraphMgr");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_MiJiMgr, "MiJiMgr");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_SpellManager, "SpellManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_LianZhaoGraphMgr, "LianZhaoGraphMgr");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_WordEntryManager, "WordEntryManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_QingGongGraphMgr, "QingGongGraphMgr");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_StuntManager, "StuntManager");
		num += calcuateNpcUnitMemory((NpcEntity npc) => npc.m_EntrustManager, "EntrustManager");
		UnityEngine.Debug.LogFormat("calcNpcMemory allTotal {0}MB", (float)num * 1f / 1048576f);
	}

	public long calcuateSpellMangerMemory()
	{
		long num = 0L;
		long num2 = 0L;
		MMemoryUsageInfo result = default(MMemoryUsageInfo);
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			if (item.Value is NpcEntity { m_SpellManager: not null } npcEntity)
			{
				MMemoryUsageInfo usage = MemoryMeasurementUtility.Calculate(npcEntity.m_SpellManager);
				result.Merge(usage);
				num += usage.IncludedMemory;
				num2++;
			}
		}
		if (m_PlayerEntity.m_SpellManager != null)
		{
			MMemoryUsageInfo usage2 = MemoryMeasurementUtility.Calculate(m_PlayerEntity.m_SpellManager);
			num += usage2.IncludedMemory;
			num2++;
			result.Merge(usage2);
		}
		string text = MemoryMeasurementUtility.GenerateReport(result);
		UnityEngine.Debug.LogFormat("calcuateSpellMangerMemory \n" + text);
		UnityEngine.Debug.LogFormat("calcuateSpellMangerMemory total {0}MB cnt {1} avg {2}", (float)num * 1f / 1048576f, num2, (num2 == 0L) ? 0 : (num / num2));
		return num;
	}

	public long calculateItemMemory()
	{
		long num = 0L;
		long num2 = 0L;
		MMemoryUsageInfo result = default(MMemoryUsageInfo);
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			if (!(item.Value is NpcEntity { m_itemStorage: not null } npcEntity))
			{
				continue;
			}
			foreach (Item item2 in npcEntity.m_itemStorage.m_ItemLocker)
			{
				if (item2 != null)
				{
					MMemoryUsageInfo usage = MemoryMeasurementUtility.Calculate(item2);
					result.Merge(usage);
					num2++;
				}
			}
		}
		long num3 = 0L;
		foreach (Item item3 in m_PlayerEntity.m_itemStorage.m_ItemLocker)
		{
			if (item3 != null)
			{
				MMemoryUsageInfo usage2 = MemoryMeasurementUtility.Calculate(item3);
				result.Merge(usage2);
				num3++;
			}
		}
		string text = MemoryMeasurementUtility.GenerateReport(result);
		UnityEngine.Debug.LogFormat("calculateItemMemory \n" + text);
		UnityEngine.Debug.LogFormat("calculateItemMemory total {0}MB cnt {1} plrCnt{2} avg {3}", (float)result.IncludedMemory * 1f / 1048576f, num2, num3, (num2 + num3 == 0L) ? 0 : (num / (num2 + num3)));
		return result.IncludedMemory;
	}

	public Dictionary<long, NpcEntity> GetTeleportDir()
	{
		if (m_TeleportDir.Count == 0)
		{
			foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
			{
				if (item.Value is NpcEntity { m_NpcPrototype: not null } npcEntity && npcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
				{
					m_TeleportDir[npcEntity.guid] = npcEntity;
				}
			}
		}
		return m_TeleportDir;
	}

	public void UnloadUnusedAssets()
	{
		MySceneManager.Instance.UnloadAssets();
	}

	public void BeforeLoadScene()
	{
		if (m_Spheres != null)
		{
			for (int i = 0; i < m_Spheres.Length; i++)
			{
				m_Spheres[i].position = Vector3.zero;
			}
		}
		if (AppGame.Instance.optimizeNpcCull && m_CullingGroup != null)
		{
			m_CullingGroup.Dispose();
			m_CullingGroup = null;
		}
		FormManager.Instance.ClearAllForms();
		DeleteAllGameObject();
		UnloadUnusedAssets();
	}

	public void LoadScene(int mapId, MapInitInfo mapInitInfo = null)
	{
		m_MapInitInfo = mapInitInfo;
		if (m_MapInitInfo == null)
		{
			m_MapInitInfo = new MapInitInfo();
		}
		m_bLoadingScene = true;
		m_bLoadingSceneMain = true;
		LoadSceneRoutine(mapId);
	}

	public bool IsItemSpellSfxEnabed(Item item)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null && int.TryParse(itemPro.miscvalue1, out var result) && m_CustomSpellSfx.ContainsKey(result))
		{
			return true;
		}
		return false;
	}

	public void EnableItemSpellSfx(Item item, bool enable)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null && int.TryParse(itemPro.miscvalue1, out var result))
		{
			if (enable)
			{
				m_CustomSpellSfx.TryAdd(result, itemPro.miscvalue2);
			}
			else
			{
				m_CustomSpellSfx.Remove(result);
			}
		}
	}

	public bool IsItemWeaponSfxEnabed(Item item)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null)
		{
			if (Instance.m_CustomWeaponSfx.ContainsKey(itemPro.subType))
			{
				return Instance.m_CustomWeaponSfx[itemPro.subType] == itemPro.itemId;
			}
			return false;
		}
		return false;
	}

	public void EnableItemWeaponSfx(Item item, bool enable)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null)
		{
			if (enable)
			{
				m_CustomWeaponSfx[itemPro.subType] = itemPro.itemId;
			}
			else
			{
				m_CustomWeaponSfx.Remove(itemPro.subType);
			}
		}
	}

	public bool IsQingGongAnimEquiped(Item item)
	{
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro != null && m_CustomQingGongAnim.TryGetValue(int.Parse(itemPro.miscvalue1), out var value) && value == itemPro.itemId)
		{
			return true;
		}
		return false;
	}

	public string GetQingGongReplaceAnim(int misvalue1, int moveState)
	{
		if (m_RepalceQingGongAnimMap.ContainsKey(misvalue1) && m_RepalceQingGongAnimMap[misvalue1].ContainsKey(moveState))
		{
			return m_RepalceQingGongAnimMap[misvalue1][moveState];
		}
		return string.Empty;
	}

	public bool HasReplaceAnim(int misvalue1)
	{
		return m_RepalceQingGongAnimMap.ContainsKey(misvalue1);
	}

	public void InitReplaceQingGongAnimMap(List<long> itemIds)
	{
		foreach (long itemId in itemIds)
		{
			EquipCustomQingGongAnim(itemId, isEquip: true);
		}
	}

	public void EquipCustomQingGongAnim(long itemId, bool isEquip)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return;
		}
		int key = int.Parse(itemPrototype.miscvalue1);
		if (isEquip)
		{
			m_CustomQingGongAnim[key] = itemPrototype.itemId;
			string[] array = itemPrototype.miscvalue2.Split("|");
			string[] array2 = itemPrototype.miscvalue3.Split("|");
			if (array.Length != array2.Length && Debuger.EnableLog)
			{
				Debuger.LogError($"自定义轻功{itemPrototype.itemId}Miscvalue2和Miscvalue3数据配置错误");
			}
			if (m_RepalceQingGongAnimMap.ContainsKey(key))
			{
				m_RepalceQingGongAnimMap[key].Clear();
			}
			else
			{
				m_RepalceQingGongAnimMap.Add(key, new Dictionary<int, string>());
			}
			for (int i = 0; i < array.Length; i++)
			{
				m_RepalceQingGongAnimMap[key].Add(int.Parse(array[i]), array2[i]);
			}
		}
		else
		{
			m_CustomQingGongAnim.Remove(key);
			m_RepalceQingGongAnimMap.Remove(key);
		}
	}

	public int GetCharacterLine()
	{
		return m_CharacterLine + AppGame.Instance.forceOpenedLineTest;
	}

	public void ResetDemolishObjectByIndex(string index)
	{
		GameObject gameObject = null;
		GameObject[] rootGameObjects = SceneManager.GetSceneByName(index).GetRootGameObjects();
		if (rootGameObjects != null && rootGameObjects.Length != 0)
		{
			gameObject = rootGameObjects[0];
		}
		if (!(gameObject != null))
		{
			return;
		}
		List<DemolishObject> value = null;
		if (!DemolishObject.mTemplateBlockList.TryGetValue(index, out value))
		{
			return;
		}
		foreach (DemolishObject item in value)
		{
			Transform transform = gameObject.transform.Find(item.name);
			if (!(transform != null))
			{
				continue;
			}
			if (Instance.m_PlayerEntity.m_DesdroyedObject.Contains(item.id))
			{
				transform.gameObject.SetActive(value: false);
				continue;
			}
			transform.gameObject.SetActive(value: true);
			Tools.SetLayer(transform.gameObject, LayerManager.layerDemolish);
			for (int i = 0; i < transform.childCount; i++)
			{
				if (!transform.GetChild(i).name.ToLower().Contains("sfx_wj"))
				{
					transform.GetChild(i).gameObject.SetActive(value: true);
				}
			}
			Collider componentInChildren = transform.gameObject.GetComponentInChildren<Collider>();
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.GetOrAddComponent<Demolish>().SetDemolishId(item.id);
			}
		}
	}

	private void LoadSceneRoutine(int mapId, LoadSceneMode mode = LoadSceneMode.Single)
	{
		if (MiniMapTable.Instance != null)
		{
			MiniMapTable.Instance.Clear();
		}
		if (AutomatScriptManager.Instance != null)
		{
			AutomatScriptManager.Instance.ClearTriggerScript();
		}
		FormManager.Instance.ClearAllForms();
		m_TmpKilledList.Clear();
		BeforeLoadScene();
		if (CameraController.Instance != null)
		{
			UnityEngine.Object.Destroy(CameraController.Instance.gameObject);
		}
		MapInfo mapInfo = MapInfo.GetInfoById(mapId);
		if (mapId == 998 && !AppGame.Instance.m_bInitedGame && mapInfo == null)
		{
			mapInfo = new MapInfo();
			mapInfo.id = 998;
			mapInfo.type = 3;
			mapInfo.SceneNameid = 1;
		}
		_CurMapinfo = mapInfo;
		EnterGameScene();
		m_LoadSceneMode = mode;
		if (LoadingView.Instance == null)
		{
			LoadingView.m_LoadTeleport = false;
			HintUILayer.Instance.PushForm("LoadingView");
		}
	}

	public void EnterGameScene()
	{
		if (m_CurMapinfo != null && m_CurMapinfo.type != 3 && m_CurMapinfo.type != 0)
		{
			isTouchMoveController = false;
			MainUILayer.Instance.ClearAllForms();
			FormManager.Instance.UpdateDelete();
			MainUILayer.Instance.PushForm("BattleTipView");
			MainUILayer.Instance.PushForm("UnitIcon2DView");
			MainUILayer.Instance.PushForm("NpcBubbleChatView");
			MainUILayer.Instance.PushForm("SwitchView");
			if (!AppGame.Instance.m_MobileTest && AppGame.Instance.useOldMainView)
			{
				MainUILayer.Instance.PushForm("MainViewOld");
			}
			else
			{
				MainUILayer.Instance.PushForm("MainView");
			}
			m_TouchInput.InitJoyStick();
		}
	}

	public void BeginGameStripCSV(bool isNewGame)
	{
		AppGame.Instance.stripCharacterLineData = true;
		if (isNewGame)
		{
			Singleton<DataMgr>.Instance.ClearModDB();
		}
		GameObject[] rootGameObjects = SceneManager.GetSceneByName("art_6_world").GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject.name.Contains("shiwanwall") || gameObject.name.Equals("WaterDownNav") || gameObject.name.Equals("WateTopNav"))
			{
				gameObject.SetActivate(active: false);
			}
		}
		AppGame.Instance.mbRandomNpc = !AppGame.Instance.IsDangMoJiangHu;
		Singleton<DataMgr>.Instance.ReInitCSVData();
		Singleton<LocalMgr>.Instance.LoadDB();
		Singleton<DataMgr>.Instance.ReInitCharacterLineCSV();
		Singleton<WorksShopManager>.Instance.LoadModel();
		AppGame.Instance.LoadFinishedData(isNewGame);
		NpcSpellDynamic.Init();
		NeedInitEnitity = true;
		InitEntity(isNewGame);
		AchievementTrigger.InitAchievementMap(stripCharacter: true);
		int groupId = m_PlayerEntity.m_PlayerPrototype.groupId;
		PlayerPrototype playerInfoById = PlayerPrototype.GetPlayerInfoById(m_CharacterLine);
		if (playerInfoById != null)
		{
			m_PlayerEntity.InitManager();
			m_PlayerEntity.InitFromPlayerPrototype(playerInfoById);
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.ResetBodyAppearanceNew(groupId != playerInfoById.groupId);
		}
		TeamManager.Instance.InitData();
	}

	public void SetCurMapInfo(int mapinfoId)
	{
		m_CurMapinfo = MapInfo.GetInfoById(mapinfoId);
	}

	public void ClearData()
	{
		if (m_PlayerEntity != null)
		{
			m_PlayerEntity.m_ChuanwenMgr.Clear();
		}
		DeleteAllGameObject();
		if (CameraControllerNew.Instance != null)
		{
			CameraControllerNew.Instance.target = null;
		}
		m_DirList.Clear();
		m_DirListForCull.Clear();
		m_TmpKilledList.Clear();
		m_WillRemoveId.Clear();
		m_WillRemoveUnitId.Clear();
		TuiChuZhanDouHideNpcIds.Clear();
		m_LaoYings.Clear();
		m_EntityDir.Clear();
		m_EntityDirList.Clear();
		m_DeadEntityInfoDir.Clear();
		m_BuildEntityDir.Clear();
		m_NotActiveBoxList.Clear();
		m_OnActiveBoxList.Clear();
		m_LootItemDir.Clear();
		m_TeleportDir.Clear();
		m_CustomSpellSfx.Clear();
		m_CustomWeaponSfx.Clear();
		m_CustomQingGongAnim.Clear();
		m_RepalceQingGongAnimMap.Clear();
		m_WorldGameObjects.Clear();
		m_WorldGameObjectsWithTag.Clear();
		m_UnitInObjRectDic.Clear();
		m_SceneCustomObjDic.Clear();
		TEMP.Clear();
		if (AppGame.Instance.optimizeNpcCull && m_CullingGroup != null)
		{
			try
			{
				m_CullingGroup.Dispose();
			}
			catch
			{
			}
			m_CullingGroup = null;
			m_Spheres = null;
		}
		isInCheckJingYuZhuRefreshEnum = false;
		isInRefreshJingYuZhuInfosEnum = false;
	}

	public void LoadSceneFromSave()
	{
		AppGame.Instance.ClearCoroutine();
		if (Instance.m_CurMapinfo != null && Instance.m_CurMapinfo.type == 3)
		{
			SetCurMapInfo(1);
		}
		TeleportToPos(m_PlayerEntity.saveMapid, m_PlayerEntity.savePos, m_PlayerEntity.saveAngleY);
	}

	public void TeleportToCinematicMap(int mapid, Vector3 cameraPos, Vector3 cameraRot, float fov)
	{
		m_PlayerEntity.m_bTelePos = false;
		MapInitInfo mapInitInfo = new MapInitInfo();
		mapInitInfo.mapInitType = MAP_INIT_TYPE.MIT_CINEMATIC;
		mapInitInfo.cameraPos = cameraPos;
		mapInitInfo.cameraRot = cameraRot;
		mapInitInfo.cameraFov = fov;
		mapInitInfo.lastPlayerPos = PlayerController.Instance.transform.position;
		mapInitInfo.lastMapId = m_CurMapinfo.id;
		LoadScene(mapid, mapInitInfo);
	}

	public void TeleportFromCinematicMap2LastMap()
	{
		TeleportToPos(m_MapInitInfo.lastMapId, m_MapInitInfo.lastPlayerPos);
	}

	public void TeleportToPos(int mapid, Vector3 pos)
	{
		m_PlayerEntity.m_bTelePos = true;
		m_PlayerEntity.savePos = pos;
		LoadScene(mapid);
	}

	public void TeleportToPos(int mapid, Vector3 pos, float y)
	{
		m_PlayerEntity.m_bTelePos = true;
		m_PlayerEntity.savePos = pos;
		m_PlayerEntity.saveAngleY = y;
		LoadScene(mapid);
	}

	public void TeleportToPos(Vector3 pos, float y)
	{
		PlayerController.Instance.SetPosition(pos);
		PlayerController.Instance.transform.eulerAngles = new Vector3(0f, y, 0f);
	}

	public void TeleportToPos(Vector3 pos)
	{
		if (!MySceneManager.IsPositionInBlock(pos, MySceneManager.Instance.m_MySceneCollection.m_SceneConfigTerrain))
		{
			BlackScreenView blackScreenView = FormManager.Instance.Find("BlackScreenView") as BlackScreenView;
			if (blackScreenView != null && !blackScreenView.m_IsInHideBlackScreen)
			{
				LoadingView loadingView = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_LOADING) as LoadingView;
				if (loadingView != null)
				{
					HintUILayer.Instance.ForceRemoveForm(loadingView);
				}
				if (!blackScreenView.m_IsInShowBlackScreen)
				{
					DoTeleportToPos(pos);
					return;
				}
				blackScreenView.OnBlackScreenFinished += delegate
				{
					DoTeleportToPos(pos);
				};
				return;
			}
			m_bLoadingScene = true;
			LoadingView.m_LoadTeleport = true;
			(HintUILayer.Instance.FindOrElsePushForm("LoadingView") as LoadingView).m_LoadingState = LoadingView.ELoadingState.e_LoadingNone;
		}
		DoTeleportToPos(pos);
	}

	private void DoTeleportToPos(Vector3 pos)
	{
		Vector3 vector = pos;
		PlayerController.Instance.SetPosition(vector, findFhy: false);
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			UnitEntity value = item.Value;
			if (value != null && value is NpcEntity { m_Following: not false } npcEntity && IsPlayer(npcEntity.m_FollowNpcId) && Vector3.Distance(value.savePos, vector) >= 8f)
			{
				if (value.m_Controller != null)
				{
					value.m_Controller.SetPosition(vector, findFhy: false);
				}
				else
				{
					value.savePos = vector;
				}
			}
		}
		int teleportTargetGuid = InteractOther.TeleportTargetGuid;
		if (teleportTargetGuid > 0)
		{
			float o = (GetEntity(teleportTargetGuid) as NpcEntity).m_NpcPrototype.o;
			PlayerController.Instance.Rotation = Quaternion.Euler(new Vector3(0f, o, 0f));
			vector = Tools.GetForwardPostionWithinAngleDistance(PlayerController.Instance, 60f, 1f, 1f);
		}
		else
		{
			vector.x += UnityEngine.Random.Range(-1f, 1f);
			vector.z += UnityEngine.Random.Range(-1f, 1f);
		}
		vector.y += 2f;
		if (MoveComponent.GetPositionOnNavMesh(vector, out var hitPos, 10f))
		{
			vector = hitPos;
		}
		PlayerController.Instance.TransportSafePos(vector);
		InteractOther.TeleportTargetGuid = 0;
	}

	public Vector3 GetSceneArcharPos()
	{
		if (PlayerController.Instance != null)
		{
			return PlayerController.Instance.transform.position;
		}
		if (CameraController.Instance != null)
		{
			return CameraController.Instance.transform.position;
		}
		return Vector3.zero;
	}

	public void TeleportToBornPoint(int mapid, int bornid, float x = 0f, float y = 0f, float z = 0f, bool position = false)
	{
		Vector3 vector = new Vector3(0f, 0f, 0f);
		if (born_points.mTemplateList.TryGetValue(bornid, out var value))
		{
			m_PlayerEntity.m_bornPointId = bornid;
			vector = ((!position) ? new Vector3(value.x, value.y, value.z) : new Vector3(x, y, z));
			TeleportToPos(mapid, vector, value.o);
		}
	}

	public void AddBattleWinItem(int itemId, int count)
	{
		if (Instance.m_PlayerEntity != null && Instance.m_PlayerEntity.chacheWinItem != null && Instance.m_PlayerEntity.m_itemStorage != null)
		{
			int value = 0;
			if (itemId == 16111 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("itemId== 16111,count:{0}", count.ToString());
			}
			if (!Instance.m_PlayerEntity.chacheWinItem.TryGetValue(itemId, out value))
			{
				Instance.m_PlayerEntity.chacheWinItem.Add(itemId, 0);
			}
			Instance.m_PlayerEntity.chacheWinItem[itemId] += count;
			Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemId, count, mbPopMsgBox: false);
		}
	}

	public void DeleteAllNPC()
	{
		foreach (KeyValuePair<long, LocatableController> item in m_Dir)
		{
			if (item.Value.gameObject != null)
			{
				UnitController unitController = item.Value as UnitController;
				if (unitController != null && unitController.m_Entity.guid != 1)
				{
					unitController.Sync();
				}
			}
		}
		foreach (KeyValuePair<long, LocatableController> item2 in m_Dir)
		{
			if (item2.Value.gameObject != null && item2.Value.gameObject != PlayerController.Instance.gameObject)
			{
				UnityEngine.Object.Destroy(item2.Value.gameObject);
			}
		}
		m_DirListForCull.Clear();
		m_DirList.Clear();
		m_Dir.Clear();
		foreach (LootItem item3 in m_LootItemDir)
		{
			UnityEngine.Object.Destroy(item3.gameObject);
		}
		m_LootItemDir.Clear();
	}

	public void DeleteAllGameObject()
	{
		if (PlayerController.Instance?.m_HorseComponent != null)
		{
			PlayerController.Instance?.m_HorseComponent.Destroy();
		}
		PlayerController.Instance = null;
		foreach (KeyValuePair<long, LocatableController> item in m_Dir)
		{
			if (item.Value.gameObject != null)
			{
				UnitController unitController = item.Value as UnitController;
				if (unitController != null && unitController.m_Entity.guid != 1)
				{
					unitController.Sync();
				}
			}
		}
		foreach (KeyValuePair<long, LocatableController> item2 in m_Dir)
		{
			if (item2.Value.gameObject != null)
			{
				UnityEngine.Object.Destroy(item2.Value.gameObject);
			}
		}
		m_DirListForCull.Clear();
		m_DirList.Clear();
		m_Dir.Clear();
		m_NotActiveBoxList.Clear();
		m_OnActiveBoxList.Clear();
		foreach (LootItem item3 in m_LootItemDir)
		{
			if (!(item3 == null))
			{
				UnityEngine.Object.Destroy(item3.gameObject);
			}
		}
		m_LootItemDir.Clear();
		try
		{
			if (EffectManager.Instance != null)
			{
				EffectManager.Instance.DeInit();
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

	public void CreateWorld(bool fromLogin = false)
	{
		Singleton<LivingSystem>.Instance?.InitConfiguration();
		m_TouchInput.Init();
		if (m_PlayerEntity == null)
		{
			InitPlayerEntity();
		}
		CreateHero();
		CameraControllerNew component = Camera.main.GetComponent<CameraControllerNew>();
		if (component != null && PlayerController.Instance != null)
		{
			component.InitFromTarget(PlayerController.Instance.transform);
		}
	}

	public void CreateSpawnPoint()
	{
		foreach (KeyValuePair<long, SpawnPointPrototype> mTemplate in SpawnPointPrototype.mTemplateList)
		{
			SpawnPointPrototype value = mTemplate.Value;
			SpawnPointPrototype.REFRESH_TYPE refreshType = (SpawnPointPrototype.REFRESH_TYPE)value.refreshType;
			if ((uint)(refreshType - 10) <= 3u)
			{
				GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
				obj.GetComponent<Renderer>().material.color = new Color(0f, 0f, 1f, 0.5f);
				obj.transform.parent = AppGame.Instance._ObjectRoot.transform;
				obj.name = "SpawnPoint_" + value.id;
				obj.transform.position = new Vector3(value.x, value.y, value.z);
				obj.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
				obj.AddComponent<ShowEditObjID>();
				Tools.SetLayer(obj, LayerManager.layerCharactor);
			}
		}
	}

	private void UpdateTouchInput()
	{
		if (m_TouchInput != null)
		{
			m_TouchInput.Update();
		}
	}

	private void StopControllerMove()
	{
		if (!(MainViewSettings.Instance != null) || !MainViewSettings.Instance.ActiveSelf)
		{
			if (m_bHasDirectionInputed)
			{
				PlayerController.Instance.FinishMove();
				PlayerController.Instance.m_NextSpellRotation = Quaternion.identity;
				PlayerController.Instance.m_NextFindTargetDir = Vector3.zero;
				m_bHasDirectionInputed = false;
			}
			if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerStateComponent != null && PlayerController.Instance.m_PlayerStateComponent.IsMoving)
			{
				PlayerController.Instance.m_PlayerStateComponent.IsMoving = false;
			}
		}
	}

	private void ControllerPlayerMove(Vector3 delta)
	{
		if (MainViewSettings.Instance.ActiveSelf)
		{
			return;
		}
		if ((PlayerController.Instance.CanMove() || PlayerController.Instance.IsCastingMoveSpell()) && !PlayerController.Instance.DoingAction && !PlayerController.Instance.m_CanCombo)
		{
			PlayerController.Instance.Move(delta);
		}
		if (Camera.main != null)
		{
			Vector3 forward = Camera.main.transform.forward;
			Vector3 right = Camera.main.transform.right;
			forward.y = 0f;
			right.y = 0f;
			Vector3 vector = forward.normalized * delta.y + right.normalized * delta.x;
			PlayerController.Instance.m_NextFindTargetDir = vector;
			m_bHasDirectionInputed = true;
			if (delta.magnitude > 0f)
			{
				PlayerController.Instance.m_NextSpellRotation = Quaternion.LookRotation(vector);
			}
		}
	}

	private void MoveEnd()
	{
		isTouchMoveController = false;
		StopControllerMove();
	}

	private void MouseUp(Vector3 pos)
	{
		if (!Input.GetMouseButtonUp(1) && !AppGame.Instance.m_MobileTest)
		{
			isTouchMoveController = false;
			StopControllerMove();
		}
	}

	private void MouseDown(Vector3 e)
	{
	}

	private void MouseMove(Vector3 delta)
	{
		isTouchMoveController = true;
		ControllerPlayerMove(delta);
	}

	private void MouseRotate(Vector3 delta)
	{
		if (!AppGame.Instance.IsPC)
		{
			CameraControllerNew.Instance.SetCurFrameRotate(delta / 300f * GameSaving.Instance.m_ShuBiaoLingMingDu);
		}
	}

	private void MouseScale(float mouseScale)
	{
		CameraControllerNew.Instance.UpdateWheel(mouseScale);
	}

	public void LoadCameraAngle()
	{
		if (CameraController.Instance != null)
		{
			if (m_SavedCameraEularAngle != Vector3.zero)
			{
				CameraController.Instance.EularAngle = m_SavedCameraEularAngle;
				m_SavedCameraEularAngle = Vector3.zero;
			}
			if (m_beforeBattleCameraEularAngle != Vector3.zero)
			{
				CameraController.Instance.EularAngle = m_beforeBattleCameraEularAngle;
				m_beforeBattleCameraEularAngle = Vector3.zero;
			}
		}
	}

	public void CreateCamera()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("MainCamera");
		if (array.Length > 1)
		{
			for (int i = 0; i < array.Length - 1; i++)
			{
				UnityEngine.Object.Destroy(array[i]);
			}
		}
		CameraControllerNew cameraControllerNew = Camera.main.GetComponent<CameraControllerNew>();
		if (cameraControllerNew == null)
		{
			cameraControllerNew = Camera.main.gameObject.AddComponent<CameraControllerNew>();
		}
		cameraControllerNew.enabled = true;
		cameraControllerNew.collisionLayer = (1 << LayerManager.layerDefault) | 0x10000000;
		cameraControllerNew.playerLayer = 1 << LayerManager.layerCharactor;
		if (AppGame.Instance.optimizeNpcCull)
		{
			m_CullingGroup.targetCamera = Camera.main;
		}
	}

	public void CreateVMFreeCamera()
	{
		if (!(m_PlayerVMFreeCamera != null))
		{
			GameObject go = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/PlayerCMFreeLook.prefab"), AppGame.Instance.transform);
			m_PlayerVMFreeCamera = go.GetOrAddComponent<PlayerVMFreeCamera>();
			m_PlayerVMFreeCamera.SetEnable(enable: false);
		}
	}

	public void SetSpherePosition(Vector3 pos, int index)
	{
		if (AppGame.Instance.optimizeNpcCull && m_EnteredWorld && index != -1 && index < m_Spheres.Length)
		{
			m_Spheres[index].position = pos;
		}
	}

	public void SetTodEnable(bool enable)
	{
		if (!(m_TodParent == null))
		{
			m_TodParent.SetActive(enable);
		}
	}

	public void GetTodInfo()
	{
		m_TodStructList.Clear();
		m_TodParent = GameObject.Find("TodParent");
		for (int i = 0; i < m_TodParent.transform.childCount; i++)
		{
			string text = m_TodParent.transform.GetChild(i).name;
			string text2 = "HDRP Time Of Day ";
			if (!text.Contains(text2))
			{
				continue;
			}
			text = text.Replace(text2, "");
			float result;
			float time = (float.TryParse(text, out result) ? result : 0f);
			TodStruct todStruct = new TodStruct();
			todStruct.time = time;
			todStruct.todObject = m_TodParent.transform.GetChild(i).gameObject;
			if (todStruct.todObject != null)
			{
				todStruct.tod = todStruct.todObject.GetComponent<HDRPTimeOfDay>();
				todStruct.tod.m_enableSeasons = false;
				todStruct.tod.m_enableTimeOfDaySystem = false;
				todStruct.tod.UseAmbientAudio = false;
				todStruct.tod.UseRayTracing = false;
				todStruct.tod.TimeOfDayPostFxProfile.TimeOfDayPostFXData.m_postProcessingQuality = GeneralQuality.Low;
				todStruct.tod.TimeOfDayProfile.UnderwaterOverrideData.m_useOverrides = false;
				todStruct.tod.UseWeatherFX = false;
				todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_enableVolumetricFog = false;
				todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_fogQuality = GeneralQuality.Low;
				todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_useSSR = false;
				todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_ssrQuality = GeneralQuality.Low;
				Transform transform = Tools.FindChild(todStruct.todObject.transform, "Time Of Day Components");
				if (transform != null && transform.TryGetComponent<Volume>(out var component))
				{
					todStruct.todVolumeProfile = component.sharedProfile;
				}
				Transform transform2 = Tools.FindChild(todStruct.todObject.transform, "Wind Zone");
				if (transform2 != null)
				{
					transform2.gameObject.SetActive(value: false);
				}
				Transform transform3 = Tools.FindChild(todStruct.todObject.transform, "Weather Blend Volume");
				if (transform3 != null)
				{
					transform3.gameObject.SetActive(value: false);
				}
				Transform transform4 = Tools.FindChild(todStruct.todObject.transform, "Preset Manager");
				if (transform4 != null)
				{
					transform4.gameObject.SetActive(value: false);
				}
			}
			m_TodStructList.Add(todStruct);
		}
		GameObject gameObject = GameObject.Find("HDRP");
		if (gameObject != null)
		{
			m_LocalVolume = gameObject.GetComponentsInChildren<Volume>();
		}
		m_TodStructList.Sort((TodStruct t1, TodStruct t2) => t1.time.CompareTo(t2.time));
		if (m_TodStructList.Count > 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("Init TOD Finished");
			}
			else if (Debuger.EnableLog)
			{
				Debuger.Log("Init TOD Error");
			}
		}
	}

	public void EnterWorld()
	{
		if (AppGame.Instance.hidescene)
		{
			UnityEngine.Object.DestroyImmediate(GameObject.Find("water"));
		}
		Scene sceneByName = SceneManager.GetSceneByName(MoveComponent.USECUSTOMNAVMESH ? "art_6_world_NoNavMesh" : "art_6_world");
		if (sceneByName.IsValid())
		{
			SetSceneState(sceneByName);
		}
		GetTodInfo();
		SetSceneByTime();
		m_MainLightData = GameObject.Find("Sun")?.GetComponent<HDAdditionalLightData>();
		AppGame.Instance.SetPictureQuality(GameSaving.Instance.m_PictureQuality);
		if (m_MainLightData != null)
		{
			if (AppGame.Instance.graphicsMemoryLevel == GRAPHICMEMORY_LEVEL.GML_3)
			{
				m_MainLightData?.SetShadowResolutionLevel(1);
			}
			if (AppGame.Instance.optimizeShadow)
			{
				m_MainLightData.shadowUpdateMode = ShadowUpdateMode.OnDemand;
			}
			else
			{
				m_MainLightData.shadowUpdateMode = ShadowUpdateMode.EveryFrame;
			}
		}
		if (AppGame.Instance.optimizeWater)
		{
			GameObject gameObject = GameObject.Find("water");
			if (gameObject != null)
			{
				WaterSystem component = gameObject.GetComponent<WaterSystem>();
				if (component != null)
				{
					component.UseMultipleSimulations = false;
					component.ScreenSpaceReflectionResolutionQuality = WaterSystem.ScreenSpaceReflectionResolutionQualityEnum.Low;
					component.CubemapReflectionResolutionQuality = WaterSystem.CubemapReflectionResolutionQualityEnum.Low;
					component.CubemapUpdateInterval = 60f;
				}
			}
		}
		if (AppGame.Instance.optimizeNpcCull)
		{
			m_CullingGroup = new CullingGroup();
			m_Spheres = new BoundingSphere[1000];
			for (int i = 0; i < m_Spheres.Length; i++)
			{
				m_Spheres[i] = new BoundingSphere(Vector3.zero, 1f);
			}
			m_CullingGroup.onStateChanged = StateChangedMethod;
			m_CullingGroup.targetCamera = Camera.main;
			m_CullingGroup.SetBoundingSpheres(m_Spheres);
		}
		m_EnteredWorld = true;
	}

	public void SetCustomPassVolumeMatCheckDepth(bool checkDepth)
	{
		if (m_LastCPVCheckDepth == checkDepth || !(m_CustomPassVolume != null))
		{
			return;
		}
		foreach (CustomPass customPass in m_CustomPassVolume.GetComponent<CustomPassVolume>().customPasses)
		{
			if (customPass is DrawRenderersCustomPass drawRenderersCustomPass)
			{
				drawRenderersCustomPass.overrideMaterial.SetFloat("_CheckDepth", checkDepth ? 1 : 0);
				m_LastCPVCheckDepth = checkDepth;
				break;
			}
		}
	}

	private bool m_IsFromLogin = true;

	public void LoadSceneComplete(bool isFromLogin = false)
	{
		EnterWorld();
		UnloadUnusedAssets();
		postScriptExecuted = false;
		m_IsFromLogin = isFromLogin;
		Instance.CreateWorld(isFromLogin);
		CreateCamera();
		CreateVMFreeCamera();
		StartCoroutine(LoadPost());
		if (m_CameraLight == null)
		{
			UnityEngine.Object prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/CameraLight.prefab");
			m_CameraLight = UnityEngine.Object.Instantiate(prefabMix) as GameObject;
			m_CameraLight.name = "CameraLight";
		}
		if (m_CameraVolume == null)
		{
			UnityEngine.Object prefabMix2 = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/CameraVolume.prefab");
			m_CameraVolume = UnityEngine.Object.Instantiate(prefabMix2) as GameObject;
			m_CameraVolume.name = "CameraVolume";
		}
		if (m_CustomPassVolume == null)
		{
			UnityEngine.Object prefabMix3 = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Custom Pass Volume.prefab");
			m_CustomPassVolume = UnityEngine.Object.Instantiate(prefabMix3) as GameObject;
			m_CustomPassVolume.name = "CustomPassVolume";
			SetCustomPassVolumeMatCheckDepth(checkDepth: false);
		}
		if (m_TheVegetationEngine == null)
		{
			m_TheVegetationEngine = GameObject.Find("The Vegetation Engine");
		}
	}

	public IEnumerator LoadPost()
	{
		Stopwatch stopwatch = new Stopwatch();
		if (PlayerController.Instance != null)
		{
			if (SingletonMonoBehaviour<AudioController>.Instance != null)
			{
				GameSaving.Instance.m_soundVolume = SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume;
				SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume = 0f;
			}
			stopwatch.Restart();
			if (m_IsFromLogin)
			{
				LearnViewNew learnViewNew = null;
				try
				{
					learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
					if (learnViewNew != null)
					{
						learnViewNew.PreOpenAllView();
						learnViewNew.OnClickClose();
						learnViewNew.isPreOpen = false;
					}
				}
				catch (Exception message)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message);
					}
					if (learnViewNew != null && !learnViewNew.SafeClose())
					{
						learnViewNew.Close();
					}
				}
				Debuger.DiagFormat("preload LearnViewNew cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			while (!PlayerController.Instance.m_MeshComponent.IsLoadComplete())
			{
				yield return null;
			}
		}
		if (m_CurMapinfo.postScript != 0 && m_postbattleYed == 0)
		{
			AutomatScriptManager.Instance.ExeScript(m_CurMapinfo.postScript, null, AutomatScript.ScriptType.ST_MAPPOST);
		}
		if (m_postbattleYed != 0)
		{
			AutomatScriptManager.Instance.ExeScript(m_postbattleYed, null, AutomatScript.ScriptType.ST_MAPPOST);
			m_postbattleYed = 0u;
		}
		postScriptExecuted = true;
		stopwatch.Restart();
		StartCoroutine(AsyncPreLoadNpcInteractSprites());
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("preload  NpcInteract.mTemplateInteractGroup.Keys cost {0} ms", stopwatch.ElapsedMilliseconds);
		}
	}

	private IEnumerator AsyncPreLoadNpcInteractSprites()
	{
		foreach (int groupId in NpcInteract.mTemplateInteractGroup.Keys)
		{
			yield return null;
			Tools.GetIconSprite(IconType.IT_INTERACT, groupId.ToString());
		}
	}

	public void LoadPost2()
	{
		if (m_postActiveChuanwen != 0)
		{
			(HintUILayer.Instance.PushForm("NewChuanWenView") as NewChuanWenView).OnAddChuanWen(m_postActiveChuanwen);
			m_postActiveChuanwen = 0;
		}
	}

	public bool PlayerTransformIsLoad()
	{
		return m_PlayerTransform != null;
	}

	public GameObject CreateHero()
	{
		if (m_MapInitInfo != null && m_MapInitInfo.mapInitType == MAP_INIT_TYPE.MIT_CINEMATIC)
		{
			return null;
		}
		Vector3 zero = Vector3.zero;
		born_points born_points2 = null;
		zero = ((born_points2 == null) ? new Vector3(1161.422f, 418.96f, 1754.413f) : new Vector3(born_points2.x, born_points2.y, born_points2.z));
		GameObject gameObject = GameObject.Find("PlayerController");
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/Player_me.prefab"), zero, Quaternion.identity);
			gameObject.name = "PlayerController";
			if (AppGame.Instance != null && AppGame.Instance._ObjectRoot != null)
			{
				gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
			}
			if (born_points2 != null)
			{
				gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, born_points2.o, 0f));
			}
			gameObject.transform.position = zero;
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.layer = LayerManager.layerPlayer;
		}
		PlayerController playerController = Tools.ExtAddComp<PlayerController>(gameObject);
		AddToDir(1L, playerController);
		playerController.ConfigComponent();
		m_PlayerTransform = playerController.transform;
		return gameObject;
	}

	public void CheckAddBoxDir(UnitEntity unitEntity)
	{
		NpcEntity npcEntity = unitEntity as NpcEntity;
		if (npcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX && npcEntity.m_NpcPrototype.miscValue3 > 0)
		{
			int miscValue = npcEntity.m_NpcPrototype.miscValue2;
			if (!m_NotActiveBoxList.ContainsKey(miscValue))
			{
				m_NotActiveBoxList.Add(miscValue, new Dictionary<long, long>());
			}
			if (!m_NotActiveBoxList[miscValue].ContainsKey(npcEntity.guid))
			{
				m_NotActiveBoxList[miscValue][npcEntity.guid] = npcEntity.guid;
			}
		}
		if (unitEntity.isActive)
		{
			CheckActiveBoxDir(unitEntity);
		}
	}

	public void CheckActiveBoxDir(UnitEntity unitEntity)
	{
		NpcEntity npcEntity = unitEntity as NpcEntity;
		if (npcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX || npcEntity.m_NpcPrototype.miscValue3 <= 0)
		{
			return;
		}
		int miscValue = npcEntity.m_NpcPrototype.miscValue2;
		if (!m_OnActiveBoxList.ContainsKey(miscValue))
		{
			m_OnActiveBoxList.Add(miscValue, new Dictionary<long, long>());
		}
		if (m_OnActiveBoxList[miscValue].ContainsKey(npcEntity.guid))
		{
			return;
		}
		if (m_NotActiveBoxList.ContainsKey(miscValue))
		{
			m_NotActiveBoxList[miscValue].Remove(npcEntity.guid);
			if (m_NotActiveBoxList[miscValue].Count == 0)
			{
				m_NotActiveBoxList.Remove(miscValue);
			}
		}
		m_OnActiveBoxList[miscValue][npcEntity.guid] = npcEntity.guid;
	}

	public bool TryActivePropBoxMap(int Level, Dictionary<int, Dictionary<long, long>> PropBoxMapList)
	{
		if (PropBoxMapList.ContainsKey(Level))
		{
			List<long> list = PropBoxMapList[Level].Keys.ToList();
			if (list.Count == 0)
			{
				return false;
			}
			TreasureEntity treasureEntity = null;
			int num = 0;
			int num2 = Mathf.Min(list.Count, 19);
			while (num < num2)
			{
				num++;
				long key = list[UnityEngine.Random.Range(0, list.Count)];
				long guid = PropBoxMapList[Level][key];
				treasureEntity = Instance.GetEntity(guid) as TreasureEntity;
				if (treasureEntity != null && !treasureEntity.bWaitForOpen)
				{
					break;
				}
				treasureEntity = null;
			}
			if (treasureEntity == null)
			{
				return false;
			}
			treasureEntity.m_nOpenedTimes = 0;
			treasureEntity.bWaitForOpen = true;
			(treasureEntity.m_Controller as NpcController)?.m_AnimationComponent.PlayAnim("open", 0f, 0f, -1f);
			treasureEntity.isActive = true;
			Instance.CheckActiveBoxDir(treasureEntity);
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.findnewtreasure);
			Vector3 worldPos = treasureEntity.savePos;
			AppGame.Instance.WaitFrameDo(2, delegate
			{
				LearnViewNew.Instance.OnClickClose();
				AppGame.Instance.WaitFrameDo(2, delegate
				{
					MapManager.Instance?.OpenMapViewAndSetMapShowPos(worldPos);
				});
			});
			return true;
		}
		return false;
	}

	public void RemoveBuild(BuildEntity buildEntity)
	{
		RemoveObject(buildEntity.guid);
		if (m_EntityDirList.TryGetValue(buildEntity.m_nBlockIndex, out var value))
		{
			value.Remove(buildEntity);
		}
		RemoveEntity(buildEntity.guid);
	}

	public void RemoveObject(long id, bool mbImmediate = false)
	{
		if (m_Dir.TryGetValue(id, out var value))
		{
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(id);
			MiniMapTable.Instance.ShowLocatable(id, isShow: false);
			if (mbImmediate)
			{
				UnityEngine.Object.DestroyImmediate(value.gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
			value.m_entity.m_Controller = null;
			m_DirListForCull.Remove(value);
			m_DirList.Remove(value);
			m_Dir.Remove(id);
			WayPointEventManager.Instance.Remove(id);
			RefreshCullInfo();
			if (MonoSingleton<UpdateBossHP>.Instance != null && id == MonoSingleton<UpdateBossHP>.Instance.guid)
			{
				MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
			}
			if (Singleton<MenPaiWarManager>.Instance.IsNeedHideNpc(id))
			{
				value.m_entity.isActive = false;
				Singleton<MenPaiWarManager>.Instance.OnNpcHide(id);
			}
		}
	}

	public void CreateCinematicNpc()
	{
		foreach (int npc in m_MapInitInfo.npcList)
		{
			CreateNPCById(npc, npc);
		}
	}

	public void CreateTeamNPC()
	{
	}

	public void SyncDir()
	{
		foreach (KeyValuePair<long, LocatableController> item in m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null)
			{
				unitController.Sync();
			}
		}
	}

	public GameObject CreateHeroTemplate(PlayerEntity entity)
	{
		entity.isPlayerTemplate = true;
		entity.m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(entity.modelClothesId);
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/Player_me.prefab"));
		gameObject.name = $"creature{entity.guid}_1";
		gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
		gameObject.transform.position = Vector3.zero;
		gameObject.layer = LayerManager.layerCharactor;
		NpcController npcController = Tools.ExtAddComp<NpcController>(gameObject);
		AddToDir(entity.guid, npcController);
		npcController.realGuid = entity.guid;
		npcController.Init(entity);
		npcController.InitFromEntity();
		if (entity.m_NpcPrototypeBase != null)
		{
			npcController.m_MeshComponent.LoadMesh((uint)entity.m_NpcPrototypeBase.modelid);
			npcController.m_MeshComponent.LoadHead((uint)NpcPrototypeBase.GetHead(entity.m_NpcPrototypeBase.id));
			npcController.m_MeshComponent.LoadHair((uint)NpcPrototypeBase.GetHair(entity.m_NpcPrototypeBase.id));
			if (entity.m_itemStorage != null)
			{
				ItemEquip itemEquip = null;
				uint weaponId = entity.m_itemStorage.GetWeaponId(ref itemEquip);
				if (weaponId != 0)
				{
					if (itemEquip.subTypeId == 3)
					{
						entity.m_UnitController.m_FashionComponent.ShowWeapon(show: false);
						entity.m_UnitController.m_FashionComponent.SetWeaponAttach(0u);
					}
					else
					{
						npcController.m_MeshComponent.LoadWeapon(weaponId, itemEquip.dummyPoint);
					}
				}
				else
				{
					npcController.m_MeshComponent.LoadWeapon((uint)NpcPrototypeBase.GetWeapon(entity.m_NpcPrototypeBase.id));
				}
			}
		}
		npcController.SetObjectActive(entity.isActive);
		npcController.SetPosition(entity.savePos);
		if (entity.m_AttriManager != null)
		{
			entity.m_AttriManager.ResetFieldFull();
			entity.ApplyTalents();
			switch (GameSaving.Instance.m_GameDiff)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				npcController.CastEffect(910L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				npcController.CastEffect(930L, null, 0L);
				npcController.CastEffect(933L, null, 0L);
				npcController.CastEffect(934L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				npcController.CastEffect(950L, null, 0L);
				npcController.CastEffect(953L, null, 0L);
				npcController.CastEffect(954L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				npcController.CastEffect(970L, null, 0L);
				npcController.CastEffect(953L, null, 0L);
				npcController.CastEffect(954L, null, 0L);
				break;
			}
		}
		if (entity.m_GuanTongManager != null)
		{
			entity.m_GuanTongManager.InitLoad();
			if (entity.m_JingMaiEditManager != null)
			{
				entity.m_JingMaiEditManager.InitLoad();
			}
		}
		return gameObject;
	}

	public GameObject CreateNPCById(long id, long templateId)
	{
		NpcEntity npcEntity = null;
		if (m_Dir.ContainsKey(id))
		{
			if (m_Dir[id] != null)
			{
				return m_Dir[id].gameObject;
			}
			return null;
		}
		if (m_EntityDir.ContainsKey(id))
		{
			npcEntity = m_EntityDir[id] as NpcEntity;
			if (npcEntity != null && npcEntity.m_bDead)
			{
				return null;
			}
		}
		else
		{
			npcEntity = EntityFactory.CreateEntity(id, templateId) as NpcEntity;
			if (npcEntity != null)
			{
				Instance.AddEntity(npcEntity.guid, npcEntity);
			}
		}
		if (npcEntity == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("npcid:" + id + "不存在！");
			}
			return null;
		}
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
		gameObject.transform.position = Vector3.zero;
		gameObject.layer = LayerManager.layerCharactor;
		NpcController npcController = Tools.ExtAddComp<NpcController>(gameObject);
		AddToDir(id, npcController);
		npcController.Init(npcEntity);
		npcController.realGuid = id;
		npcController.ConfigComponent();
		if (npcController.m_NpcEntity.m_AttriManager != null)
		{
			switch (GameSaving.Instance.m_GameDiff)
			{
			case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
				npcController.CastEffect(910L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
				npcController.CastEffect(930L, null, 0L);
				npcController.CastEffect(933L, null, 0L);
				npcController.CastEffect(934L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
				npcController.CastEffect(950L, null, 0L);
				npcController.CastEffect(953L, null, 0L);
				npcController.CastEffect(954L, null, 0L);
				break;
			case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
				npcController.CastEffect(970L, null, 0L);
				npcController.CastEffect(953L, null, 0L);
				npcController.CastEffect(954L, null, 0L);
				break;
			}
		}
		if (npcController.m_NpcEntity.m_WordEntryManager != null)
		{
			npcController.m_NpcEntity.m_WordEntryManager.ReCalWordEntry();
			npcController.m_NpcEntity.m_AttriManager.SetDirty();
		}
		if (npcController.m_NpcEntity.m_GuanTongManager != null)
		{
			npcController.m_NpcEntity.m_GuanTongManager.InitLoad();
			if (npcController.m_NpcEntity.m_JingMaiEditManager != null)
			{
				npcController.m_NpcEntity.m_JingMaiEditManager.InitLoad();
			}
		}
		return gameObject;
	}

	public void AddToDir(long id, LocatableController locatableController)
	{
		if (m_Dir.ContainsKey(id))
		{
			DebugManager.ExDebugLogError("duplicate id");
		}
		m_DirListForCull.Add(locatableController);
		m_DirList.Add(locatableController);
		m_Dir.TryAdd(id, locatableController);
		RefreshCullInfo();
	}

	public void CreateObject(UnitEntity Entity)
	{
		using (m_CreateObject.Auto())
		{
			GameObject gameObject = null;
			switch (Entity.m_EntityType)
			{
			case EntityType.P_NPC:
			{
				NpcEntity npcEntity = Entity as NpcEntity;
				gameObject = CreateNPCById(npcEntity.guid, npcEntity.protoGuid);
				break;
			}
			case EntityType.P_TRIGGER:
				gameObject = CreateTriggerById(Entity.guid);
				break;
			case EntityType.P_TELEPORT:
				gameObject = CreateTelepotById(Entity.guid);
				break;
			case EntityType.P_PLAYER:
			{
				PlayerEntity entity = Entity as PlayerEntity;
				CreateHeroTemplate(entity);
				break;
			}
			}
			if (gameObject != null)
			{
				LocatableController component = gameObject.GetComponent<LocatableController>();
				if (component != null)
				{
					MainView.instance?.m_MapPart?.m_MarkActiveChangedNpcIds.Add(component.guid);
				}
			}
		}
	}

	public void SetMaterials(Renderer render, Material[] materials)
	{
		render.materials = materials;
	}

	public void AddWillRemoveId(long guid)
	{
		m_WillRemoveId.Add(guid);
	}

	public void AddWillRemoveUnitId(long guid)
	{
		m_WillRemoveUnitId.Add(guid);
	}

	public GameObject CreateTriggerById(long id)
	{
		if (Areatrigger.mTemplateList.TryGetValue(id, out var value))
		{
			GameObject obj = new GameObject();
			obj.transform.parent = AppGame.Instance._ObjectRoot.transform;
			obj.transform.position = Vector3.zero;
			obj.name = typeof(AreaTriggerObject).Name + value.id;
			AreaTriggerObject areaTriggerObject = Tools.ExtAddComp<AreaTriggerObject>(obj);
			areaTriggerObject.Init(value);
			areaTriggerObject.ConfigComponent();
			AddToDir(value.id, areaTriggerObject);
			return obj;
		}
		return null;
	}

	public GameObject CreateTelepotById(long id)
	{
		if (teleport_spot.mTemplateList.TryGetValue(id, out var value))
		{
			GameObject obj = new GameObject();
			obj.transform.parent = AppGame.Instance._ObjectRoot.transform;
			obj.transform.position = Vector3.zero;
			obj.name = typeof(TeleportController).Name + value.id;
			TeleportController teleportController = Tools.ExtAddComp<TeleportController>(obj);
			teleportController.m_teleportPrototype = value;
			teleportController.Init(m_EntityDir[id]);
			teleportController.ConfigComponent();
			AddToDir(id, teleportController);
			return obj;
		}
		return null;
	}

	public bool IsShangRen(long guid)
	{
		NpcController npc = GetNpc(guid);
		if (npc != null && (npc.m_NpcEntity.m_NpcPrototype.npcAttribute & 1) != 0)
		{
			return true;
		}
		return false;
	}

	public UnitController GetUnit(long guid, bool needCreate = false)
	{
		LocatableController value = null;
		m_Dir.TryGetValue(guid, out value);
		if (value == null)
		{
			if (Instance.IsPlayer(guid))
			{
				value = Instance.m_PlayerEntity.m_UnitController;
			}
			else
			{
				UnitEntity unitEntity = FindEntityInDir(guid);
				if (unitEntity != null)
				{
					value = unitEntity.m_Controller;
				}
			}
		}
		return value as UnitController;
	}

	public NpcController GetUnitByType(int type, int subtype, long guid)
	{
		List<NpcController> list = new List<NpcController>();
		if (type == 7)
		{
			foreach (LocatableController value in m_Dir.Values)
			{
				if (GetUnit(value.guid) as NpcController != null && NpcInteract.mTemplateListMerchant.ContainsKey(value.guid))
				{
					if (subtype <= 0 && NpcInteract.GetInfoById(NpcInteract.mTemplateListMerchant[value.guid]).param0 < 14)
					{
						list.Add(value as NpcController);
					}
					else if (NpcInteract.GetInfoById(NpcInteract.mTemplateListMerchant[value.guid]).param0 == subtype)
					{
						list.Add(value as NpcController);
					}
				}
			}
		}
		if (list.Count > 1)
		{
			NpcController npcController = GetUnit(guid) as NpcController;
			if (npcController != null && npcController.m_entity is NpcEntity npcEntity)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				for (long guid2 = list[index].guid; guid2 == npcEntity.targetOfRandomNpc; guid2 = list[index].guid)
				{
					index = UnityEngine.Random.Range(0, list.Count);
				}
				return list[index];
			}
		}
		else if (list.Count == 1)
		{
			return list[0];
		}
		return null;
	}

	public NpcEntity GetShopNpcEntityRandomByType(ShopType shoptype)
	{
		List<NpcEntity> list = new List<NpcEntity>();
		foreach (UnitEntity value in m_EntityDir.Values)
		{
			if (value is NpcEntity && NpcInteract.mTemplateListMerchant.ContainsKey(value.guid) && NpcInteract.GetInfoById(NpcInteract.mTemplateListMerchant[value.guid]).param0 == (int)shoptype)
			{
				list.Add(value as NpcEntity);
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}
		return null;
	}

	public List<NpcEntity> GetShopNpcEntityListById(long shopId)
	{
		List<NpcEntity> list = new List<NpcEntity>();
		foreach (UnitEntity value in m_EntityDir.Values)
		{
			if (value is NpcEntity npcEntity && npcEntity.m_NpcPrototype.shopID == shopId && npcEntity.isActive && npcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
			{
				list.Add(value as NpcEntity);
			}
		}
		return list;
	}

	public NpcController GetNpc(long guid)
	{
		LocatableController value = null;
		m_Dir.TryGetValue(guid, out value);
		return value as NpcController;
	}

	public LocatableController GetController(long guid)
	{
		LocatableController value = null;
		m_Dir.TryGetValue(guid, out value);
		return value;
	}

	public UnitEntity FindEntity(long guid)
	{
		UnitEntity value = null;
		if (m_PlayerEntity != null && guid == m_PlayerEntity.guid)
		{
			value = m_PlayerEntity;
		}
		m_EntityDir.TryGetValue(guid, out value);
		if (value == null)
		{
			UnitController unit = GetUnit(guid);
			if (unit != null)
			{
				value = unit.m_Entity;
			}
		}
		return value;
	}

	public UnitEntity GetEntity(long guid, bool mbFromUI = false)
	{
		UnitEntity unitEntity = null;
		if (m_PlayerEntity != null && guid == m_PlayerEntity.guid)
		{
			unitEntity = m_PlayerEntity;
		}
		unitEntity = FindEntityInDir(guid);
		if (unitEntity == null)
		{
			UnitController unit = GetUnit(guid);
			if (unit != null)
			{
				unitEntity = unit.m_Entity;
			}
		}
		if (mbFromUI && unitEntity == null)
		{
			if (Instance.m_DeadEntityInfoDir.ContainsKey(guid))
			{
				DeadUnitEntityInfo deadUnitEntityInfo = Instance.m_DeadEntityInfoDir[guid];
				if (deadUnitEntityInfo != null)
				{
					NpcPrototype infoById = NpcPrototype.GetInfoById(deadUnitEntityInfo.protoGuid);
					NpcEntity npcEntity = new NpcEntity(deadUnitEntityInfo.guid, infoById);
					npcEntity.guid = deadUnitEntityInfo.guid;
					npcEntity.protoGuid = deadUnitEntityInfo.protoGuid;
					npcEntity.m_NpcPrototype = infoById;
					npcEntity.m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(deadUnitEntityInfo.protoBaseId);
					npcEntity.SetDead(isDead: true);
					npcEntity.randomName = deadUnitEntityInfo.randomName;
					npcEntity.sectid = (short)deadUnitEntityInfo.sectid;
					npcEntity.genreid = deadUnitEntityInfo.genreid;
					npcEntity.introduceid = deadUnitEntityInfo.introduceid;
					npcEntity.SetNpcTalnets(deadUnitEntityInfo.m_TalentList);
					unitEntity = npcEntity;
				}
			}
			else if (Instance.m_EntityDir.ContainsKey(999999L))
			{
				unitEntity = Instance.m_EntityDir[999999L] as NpcEntity;
			}
		}
		if (AppGame.IsMainThread && unitEntity is NpcEntity)
		{
			NpcEntity npcEntity2 = unitEntity as NpcEntity;
			npcEntity2.InitComponent();
			if (!npcEntity2.m_bInitLoad)
			{
				npcEntity2.InitLoad();
			}
		}
		return unitEntity;
	}

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		WorldServices.RegisterCullService(this);
		m_TouchInput = new TouchInput();
		m_TouchInput.processGO = base.gameObject;
		m_TouchInput.MouseMoveRegion = new Vector2(0.5f, 1f);
		m_PlayerInputAction = new PlayerInputAction();
		base.gameObject.GetOrAddComponent<MouseSimulator>();
		m_FPSDisplayPlayer = base.gameObject.GetComponent<FPSDisplayPlayer>();
		if (m_FPSDisplayPlayer == null)
		{
			m_FPSDisplayPlayer = base.gameObject.AddComponent<FPSDisplayPlayer>();
		}
		ColorUtility.TryParseHtmlString("#ffd145", out m_MainQuestColor);
		ColorUtility.TryParseHtmlString("#87fc2e", out m_SubQuestColor);
		ColorUtility.TryParseHtmlString("#f077bb", out m_QiyuQuestColor);
		ColorUtility.TryParseHtmlString("#50bae6", out m_EntrustQuestcolor);
		ColorUtility.TryParseHtmlString("#F39C12", out m_XuanShangQuestcolor);
		ColorUtility.TryParseHtmlString("#02F8FF", out m_MapAreaEventColor);
		ColorUtility.TryParseHtmlString("#F0F0F0", out F0F0F0Textcolor);
		ColorUtility.TryParseHtmlString("#FF0000", out FF0000Textcolor);
	}

	private void OnChangeDevice(InputDevice device, InputDeviceChange change)
	{
		if (!(device is Mouse))
		{
			_ = device is Keyboard;
		}
	}

	private void OnEnable()
	{
		m_PlayerInputAction?.Main.Enable();
		InputSystem.onDeviceChange += OnChangeDevice;
	}

	private void OnDisable()
	{
		m_PlayerInputAction?.Main.Disable();
		m_PlayerInputAction?.UI.Disable();
		InputSystem.onDeviceChange -= OnChangeDevice;
	}

	private void Start()
	{
		if (ResourceManager.Instance.IsHasAssetbundle("MyAssets/myasset"))
		{
			m_AttriTypeLimit = ResourceManager.Instance.GetLoadedBundle("MyAssets/myasset")?.LoadAsset<AttriTypeLimit>("AttriTypeLimit");
		}
		Singleton<GameManualManager>.Instance.Init();
	}

	protected void OnDestroy()
	{
		WorldServices.UnregisterCullService(this);
		if (AppGame.Instance.optimizeNpcCull && m_CullingGroup != null)
		{
			m_CullingGroup.Dispose();
			m_CullingGroup = null;
		}
	}

	public void CheckJingYuZhuRefresh()
	{
		StartCoroutine(CheckJingYuZhuRefreshEnum());
	}

	public IEnumerator CheckJingYuZhuRefreshEnum()
	{
		List<EntrustEventPointPrototype> value = null;
		if (!EntrustEventPointPrototype.mTemplateListByType.TryGetValue(234, out value))
		{
			yield break;
		}
		int num = 0;
		int num2 = 0;
		List<JingYuZhuInfo> jingYuZhuInfos = Singleton<BuYeJingManager>.Instance.m_JingYuZhuInfos;
		for (int num3 = jingYuZhuInfos.Count - 1; num3 >= 0; num3--)
		{
			if (Instance.GetEntity(jingYuZhuInfos[num3].npcId) == null)
			{
				jingYuZhuInfos.RemoveAt(num3);
			}
			else if (jingYuZhuInfos[num3].isRandomNpc)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		if (num2 < 3)
		{
			if (value.Count < 3)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("随机找3个点type为233 EEPT_BUYEJING_JINGYUZHU 刷宝箱，点不够");
				}
				yield break;
			}
			try
			{
				for (int i = 0; i < 3; i++)
				{
					EntrustEventPointPrototype entrustEventPointPrototype = value[UnityEngine.Random.Range(0, value.Count)];
					if (Singleton<BuYeJingManager>.Instance.m_UsedJingYuZhuPoint.Contains(entrustEventPointPrototype.id))
					{
						i--;
						continue;
					}
					long realPointId = RandomNpcManager.Instance.SingleRefresh(400007L, needUpdateOnce: true);
					long num4 = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
					TreasureEntity treasureEntity = GetEntity(num4) as TreasureEntity;
					treasureEntity.savePos = entrustEventPointPrototype.GetPos();
					treasureEntity.SetUnitEntityActive(active: true);
					treasureEntity.bWaitForOpen = true;
					if (treasureEntity.m_UnitController != null && treasureEntity.m_UnitController is NpcController)
					{
						(treasureEntity.m_UnitController as NpcController).SetPosition(entrustEventPointPrototype.GetPos(), findFhy: false, savePos: true);
					}
					JingYuZhuInfo jingYuZhuInfo = new JingYuZhuInfo();
					jingYuZhuInfo.npcId = num4;
					jingYuZhuInfo.isRandomNpc = false;
					jingYuZhuInfo.posId = entrustEventPointPrototype.id;
					Singleton<BuYeJingManager>.Instance.m_JingYuZhuInfos.Add(jingYuZhuInfo);
				}
			}
			catch (Exception)
			{
			}
		}
		isInCheckJingYuZhuRefreshEnum = true;
		List<long> pointsByRange = SpawnPointPrototype.GetPointsByRange(800000L, 800200L);
		while (pointsByRange.Count > 0 && num < 2)
		{
			int index = UnityEngine.Random.Range(0, pointsByRange.Count);
			if (Singleton<BuYeJingManager>.Instance.m_UsedNpcSpawnPoint.Contains(pointsByRange[index]))
			{
				pointsByRange.RemoveAt(index);
				continue;
			}
			long num5 = RandomNpcManager.Instance.SingleRefresh(pointsByRange[index], needUpdateOnce: true);
			if (num5 == -1)
			{
				continue;
			}
			long num6 = RandomNpcManager.Instance.GetNpcGuidListFirst(num5);
			if (!(GetEntity(num6) is NpcEntity npcEntity))
			{
				continue;
			}
			if (npcEntity.m_itemStorage == null)
			{
				RemoveEntity(num6);
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"京谕珠刷新使用的spwanpoint{pointsByRange[index]}中的npc未能成功创建背包");
				}
				continue;
			}
			npcEntity.m_itemStorage.CreateAndAddByItemId(BuYeJingManager.m_JingYuZhuId, 1);
			JingYuZhuInfo jingYuZhuInfo2 = new JingYuZhuInfo();
			jingYuZhuInfo2.npcId = num6;
			jingYuZhuInfo2.isRandomNpc = true;
			jingYuZhuInfo2.spawnPointId = pointsByRange[index];
			num++;
			Singleton<BuYeJingManager>.Instance.m_JingYuZhuInfos.Add(jingYuZhuInfo2);
			Singleton<BuYeJingManager>.Instance.m_UsedNpcSpawnPoint.Add(pointsByRange[index]);
			pointsByRange.RemoveAt(index);
		}
		try
		{
			Singleton<BuYeJingManager>.Instance.m_JingYuZhuRefreshTime = PlayerQuest.mainQuestTimeSecond;
			Singleton<BuYeJingManager>.Instance.m_IsJingYuZhuEventRuning = true;
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("京瑜珠事件活动刷新");
			}
			Instance.m_PlayerEntity.m_MailManager.AddMail(45858L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_京谕珠散落至天下各处提示语, -1, LocalString.jingyuzhupost, 0, 5f, null, new List<long> { -2025L });
			MPEventManager.Instance.AddNewEvent(MPETypes.JingYuZhuStart);
		}
		catch
		{
		}
		isInCheckJingYuZhuRefreshEnum = false;
	}

	public void RefreshJingYuZhuInfos()
	{
		StartCoroutine(RefreshJingYuZhuInfosEnum());
	}

	public IEnumerator RefreshJingYuZhuInfosEnum()
	{
		int itemCount = Instance.m_PlayerEntity.m_itemStorage.GetItemCount(BuYeJingManager.m_JingYuZhuId);
		int remainJingYuZhuCount = Singleton<BuYeJingManager>.Instance.GetRemainJingYuZhuCount();
		if (remainJingYuZhuCount + itemCount >= 5)
		{
			yield break;
		}
		isInRefreshJingYuZhuInfosEnum = true;
		Singleton<BuYeJingManager>.Instance.m_UsedJingYuZhuPoint.Clear();
		int num = 5 - (remainJingYuZhuCount + itemCount);
		bool flag = false;
		List<long> pointsByRange = SpawnPointPrototype.GetPointsByRange(800000L, 800200L);
		while (pointsByRange.Count > 0 && num > 0)
		{
			int index = UnityEngine.Random.Range(0, pointsByRange.Count);
			if (Singleton<BuYeJingManager>.Instance.m_UsedNpcSpawnPoint.Contains(pointsByRange[index]))
			{
				pointsByRange.RemoveAt(index);
				continue;
			}
			long num2 = RandomNpcManager.Instance.SingleRefresh(pointsByRange[index], needUpdateOnce: true);
			if (num2 == -1)
			{
				continue;
			}
			long num3 = RandomNpcManager.Instance.GetNpcGuidListFirst(num2);
			if (!(GetEntity(num3) is NpcEntity npcEntity))
			{
				continue;
			}
			if (npcEntity.m_itemStorage == null)
			{
				RemoveEntity(num3);
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"京谕珠刷新使用的spwanpoint{pointsByRange[index]}中的npc未能成功创建背包");
				}
				continue;
			}
			npcEntity.m_itemStorage.CreateAndAddByItemId(BuYeJingManager.m_JingYuZhuId, 1);
			JingYuZhuInfo jingYuZhuInfo = new JingYuZhuInfo();
			jingYuZhuInfo.npcId = num3;
			jingYuZhuInfo.isRandomNpc = true;
			jingYuZhuInfo.spawnPointId = pointsByRange[index];
			num--;
			Singleton<BuYeJingManager>.Instance.m_JingYuZhuInfos.Add(jingYuZhuInfo);
			Singleton<BuYeJingManager>.Instance.m_UsedNpcSpawnPoint.Add(pointsByRange[index]);
			pointsByRange.RemoveAt(index);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("有新的持有京瑜珠NPC npcId:{0}", jingYuZhuInfo.npcId);
			}
			flag = true;
		}
		if (flag)
		{
			try
			{
				Instance.m_PlayerEntity.m_MailManager.AddMail(45858L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_京谕珠散落至天下各处提示语, -1, LocalString.jingyuzhupost, 0, 5f, null, new List<long> { -2025L });
			}
			catch
			{
			}
		}
		isInRefreshJingYuZhuInfosEnum = false;
	}

	public void RefreshCullInfo()
	{
		if (!m_EnteredWorld || !AppGame.Instance.optimizeNpcCull || m_CullingGroup == null)
		{
			return;
		}
		int num = 0;
		foreach (LocatableController item in m_DirListForCull)
		{
			if (num < m_Spheres.Length)
			{
				SetSpherePosition(item.transform.position, num);
				m_Spheres[num].radius = 1f;
				item.m_Index = num;
				num++;
			}
		}
		m_OpNpcCount = m_DirListForCull.Count;
		int num2 = m_DirListForCull.Count;
		if (AppGame.Instance.optimizeCullScene)
		{
			num = 0;
			foreach (SceneObjectForCull item2 in MySceneManager.Instance.m_DirSceneObjectListForCull)
			{
				m_Spheres[num + m_OpNpcCount].position = item2.position;
				m_Spheres[num + m_OpNpcCount].radius = item2.radius;
				item2.m_Index = num + m_OpNpcCount;
				if (item2.m_SceneBounder != null)
				{
					item2.m_SceneBounder.m_Index = num + m_OpNpcCount;
				}
				num++;
				num2++;
			}
		}
		m_CullingGroup.SetBoundingSphereCount(num2);
	}

	private void StateChangedMethod(CullingGroupEvent evt)
	{
		if (evt.index < m_OpNpcCount)
		{
			LocatableController locatableController = m_DirListForCull[evt.index];
			if (evt.hasBecomeVisible)
			{
				locatableController.CullMeshShow(enable: true);
				return;
			}
			if (evt.hasBecomeInvisible)
			{
				locatableController.CullMeshShow(enable: false);
				return;
			}
		}
		else if (AppGame.Instance.optimizeCullScene)
		{
			if (evt.hasBecomeVisible)
			{
				MySceneManager.Instance.m_DirSceneObjectListForCull[evt.index - m_OpNpcCount].sceneGameObject.SetActive(value: true);
				return;
			}
			if (evt.hasBecomeInvisible)
			{
				MySceneManager.Instance.m_DirSceneObjectListForCull[evt.index - m_OpNpcCount].sceneGameObject.SetActive(value: false);
				return;
			}
		}
		_ = evt.currentDistance;
		_ = evt.previousDistance;
	}

	public void UpdateEntityDistanceNew()
	{
		if (!(m_PlayerTransform == null) && (m_CurMapinfo == null || Instance.m_CurMapinfo.type != 3))
		{
			m_CalFramingCount = 0;
			m_FramingCount = (m_FramingCount + 1) % 9;
			int blockIndexByPos = Tools.GetBlockIndexByPos(m_PlayerTransform.position);
			UpdateEntityDistanceByBlock(blockIndexByPos + FrameIndex[m_FramingCount]);
			UpdateEntityDistanceInDir();
		}
	}

	public void UpdateEntityDistanceInDir()
	{
		int num = 0;
		foreach (LootItem item in m_LootItemDir)
		{
			if (!(item == null) && !(Time.realtimeSinceStartup < item.m_DistanceUpdateTime))
			{
				num = (num + 1) % 10;
				m_CalFramingCount++;
				Vector3 position = item.transform.position;
				item.m_DirToPlayer = position - m_PlayerTransform.position;
				item.m_DistanceSqr2Player = item.m_DirToPlayer.sqrMagnitude;
				item.m_DelayPosition = position;
				if (item.m_DistanceSqr2Player < 9f)
				{
					item.m_DistanceUpdateTime = 0f;
				}
				else if (item.m_DistanceSqr2Player < 100f)
				{
					item.m_DistanceUpdateTime = Time.realtimeSinceStartup + item.m_DistanceSqr2Player * 0.02f + (float)num * 0.02f;
				}
				else
				{
					item.m_DistanceUpdateTime = Time.realtimeSinceStartup + 3f + (float)num * 0.02f;
				}
			}
		}
		foreach (LocatableController dir in m_DirList)
		{
			if (Time.realtimeSinceStartup < dir.m_DistanceUpdateTime)
			{
				continue;
			}
			num = (num + 1) % 10;
			m_CalFramingCount++;
			Vector3 position2 = dir.transform.position;
			if (MenPaiView.Instance != null && dir.m_entity is BuildEntity)
			{
				continue;
			}
			dir.m_DirToPlayer = position2 - m_PlayerTransform.position;
			dir.m_DistanceSqr2Player = dir.m_DirToPlayer.sqrMagnitude;
			dir.m_DelayPosition = position2;
			if (dir.m_DistanceSqr2Player < 100f)
			{
				dir.m_DistanceUpdateTime = 0f;
			}
			else if (dir.m_DistanceSqr2Player < 900f)
			{
				dir.m_DistanceUpdateTime = Time.realtimeSinceStartup + dir.m_DistanceSqr2Player * 0.003f + (float)num * 0.02f;
			}
			else
			{
				dir.m_DistanceUpdateTime = Time.realtimeSinceStartup + 3f + (float)num * 0.02f;
			}
			if (dir.m_entity != null && dir.m_DistanceSqr2Player >= (float)dir.m_entity.m_RemoveDis)
			{
				dir.Sync();
				NpcController npcController = dir as NpcController;
				if (npcController != null && !npcController.m_MoveComponent.IsNavStop())
				{
					npcController.m_MoveComponent.StopAndSetDes();
				}
				m_WillDeleteId.Add(dir.m_entity.guid);
			}
		}
		for (int i = 0; i < m_WillDeleteId.Count; i++)
		{
			RemoveObject(m_WillDeleteId[i]);
		}
		m_WillDeleteId.Clear();
		using (npcsort.Auto())
		{
			m_DirList.Sort((LocatableController a, LocatableController b) => (a.m_DistanceSqr2Player >= b.m_DistanceSqr2Player) ? 1 : (-1));
			m_LootItemDir.Sort((LootItem a, LootItem b) => (a.m_DistanceSqr2Player >= b.m_DistanceSqr2Player) ? 1 : (-1));
		}
	}

	public void ShowHideOtherNpc(bool show)
	{
		AreaTriggerObject.pauseTriggerUpdate = !show;
		foreach (LocatableController dir in Instance.m_DirList)
		{
			if (dir.guid != Instance.m_PlayerEntity.guid)
			{
				dir.m_MeshComponent.SetObjectActive(show);
				if (dir.m_entity is NpcEntity npcEntity)
				{
					npcEntity.m_CanInteract = show;
				}
			}
		}
	}

	public void UpdateEntityDistanceByBlock(int blockId)
	{
		if (m_BlockEntity)
		{
			return;
		}
		int num = 0;
		float num2 = 0f;
		if (PlayerController.Instance != null)
		{
			num2 = PlayerController.Instance.m_PlayerStateComponent.ModifyLoadDistance();
		}
		if (!m_EntityDirList.TryGetValue(blockId, out var value))
		{
			return;
		}
		createEntity.Clear();
		for (int num3 = value.Count - 1; num3 >= 0; num3--)
		{
			UnitEntity unitEntity = value[num3];
			if (unitEntity == null || unitEntity.m_Controller != null || Time.realtimeSinceStartup < unitEntity.m_DistanceUpdateTime || !unitEntity.isActive)
			{
				continue;
			}
			m_CalFramingCount++;
			unitEntity.m_DistanceSqr2Player = (unitEntity.savePos - m_PlayerTransform.position).sqrMagnitude;
			float num4 = (float)unitEntity.m_LoadDis + num2;
			if (MenPaiView.Instance != null)
			{
				if (!(unitEntity is BuildEntity))
				{
				}
				continue;
			}
			if (unitEntity is BuildEntity buildEntity)
			{
				BuildPrototype buildPrototype = buildEntity.GetBuildPrototype();
				if (buildPrototype != null && buildPrototype.type == 9)
				{
					continue;
				}
			}
			if (unitEntity.m_DistanceSqr2Player < num4)
			{
				NpcEntity npcEntity = unitEntity as NpcEntity;
				if ((npcEntity == null || !npcEntity.IsRandomNpc() || !m_IsInJuQing) && (npcEntity == null || !npcEntity.IsDead()) && !m_Dir.ContainsKey(unitEntity.guid))
				{
					createEntity.Add(unitEntity);
				}
			}
			else if (unitEntity.m_DistanceSqr2Player < (float)(unitEntity.m_LoadDis + 100))
			{
				unitEntity.m_DistanceUpdateTime = 0f;
			}
			else if (unitEntity.m_DistanceSqr2Player < (float)(unitEntity.m_LoadDis + 900))
			{
				unitEntity.m_DistanceUpdateTime = Time.realtimeSinceStartup + unitEntity.m_DistanceSqr2Player * 0.003f + (float)num * 0.02f;
			}
			else
			{
				unitEntity.m_DistanceUpdateTime = Time.realtimeSinceStartup + 3f + (float)num * 0.02f;
			}
		}
		int num5 = Math.Min(createEntity.Count, 2);
		if (createEntity.Count > num5)
		{
			createEntity.Sort(delegate(UnitEntity a, UnitEntity b)
			{
				float sqrMagnitude = (a.savePos - m_PlayerTransform.position).sqrMagnitude;
				float sqrMagnitude2 = (b.savePos - m_PlayerTransform.position).sqrMagnitude;
				return sqrMagnitude.CompareTo(sqrMagnitude2);
			});
		}
		for (int num6 = 0; num6 < num5; num6++)
		{
			CreateObject(createEntity[num6]);
		}
	}

	public void UpdateEntityDistance()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		Vector3 position = PlayerController.Instance.transform.position;
		foreach (UnitEntity value3 in m_EntityDir.Values)
		{
			if (value3.isActive)
			{
				float sqrMagnitude = (value3._savePos - position).sqrMagnitude;
				if (sqrMagnitude < (float)value3.m_LoadDis)
				{
					if ((!(PlayerController.Instance != null) || PlayerController.Instance.m_AllowPlayerAction) && !Instance.m_Dir.ContainsKey(value3.guid))
					{
						CreateObject(value3);
					}
				}
				else
				{
					if (!(sqrMagnitude >= (float)value3.m_RemoveDis) || !Instance.m_Dir.TryGetValue(value3.guid, out var value))
					{
						continue;
					}
					if (value != null)
					{
						value.Sync();
						NpcController npcController = value as NpcController;
						if (npcController != null && !npcController.m_MoveComponent.IsNavStop())
						{
							npcController.m_MoveComponent.StopAndSetDes();
						}
					}
					Instance.RemoveObject(value3.guid);
				}
			}
			else
			{
				if (!Instance.m_Dir.TryGetValue(value3.guid, out var value2))
				{
					continue;
				}
				if (value2 != null)
				{
					value2.Sync();
					NpcController npcController2 = value2 as NpcController;
					if (npcController2 != null && !npcController2.m_MoveComponent.IsNavStop())
					{
						npcController2.m_MoveComponent.StopAndSetDes();
					}
				}
				Instance.RemoveObject(value3.guid);
			}
		}
	}

	public void RefreshShadow()
	{
		if (AppGame.Instance.optimizeShadow && m_MainLightData != null)
		{
			m_MainLightData.RequestSubShadowMapRendering(1);
			m_MainLightData.RequestSubShadowMapRendering(2);
			m_MainLightData.RequestSubShadowMapRendering(3);
			m_ShadowTime = 0f;
		}
	}

	public void SetSceneByTime()
	{
		_ = m_SceneHourChangeStarted;
		SetTodIndex(FindTimeDay(13f));
	}

	private int FindTimeDay(float time)
	{
		int result = m_TodStructList.Count - 1;
		for (int i = 0; i < m_TodStructList.Count; i++)
		{
			if (m_TodStructList[i].time > time)
			{
				return result;
			}
			result = i;
		}
		return result;
	}

	public void UpdateTod()
	{
		if (m_SceneHourChangeStarted)
		{
			float time = (float)((int)(PlayerQuest.mainQuestTimeSecond * (double)Tools.mMin + 43200.0) % 86400) * 1f / 3600f;
			int todIndex = FindTimeDay(time);
			SetTodIndex(todIndex);
		}
	}

	public void SetFixTod(float timeHour)
	{
		int todIndex = FindTimeDay(timeHour);
		SetTodIndex(todIndex);
	}

	private void SetTodIndex(int todindex)
	{
		if (todindex < 0 || todindex >= m_TodStructList.Count || m_TodIndex == todindex)
		{
			return;
		}
		m_TodIndex = todindex;
		for (int i = 0; i < m_TodStructList.Count; i++)
		{
			if (i == m_TodIndex)
			{
				m_TodStructList[i].todObject?.SetActive(value: true);
			}
			else
			{
				m_TodStructList[i].todObject?.SetActive(value: false);
			}
		}
	}

	public void UpdateShadowByCount()
	{
		if (AppGame.Instance.optimizeShadow && m_MainLightData != null)
		{
			m_MainLightData.RequestSubShadowMapRendering(0);
			if (m_ShadowTimeByCount == 0)
			{
				m_MainLightData.RequestSubShadowMapRendering(1);
				m_ShadowTimeByCount = 1;
			}
			else if (m_ShadowTimeByCount == 1)
			{
				m_MainLightData.RequestSubShadowMapRendering(2);
				m_ShadowTimeByCount = 2;
			}
			else if (m_ShadowTimeByCount == 2)
			{
				m_MainLightData.RequestSubShadowMapRendering(3);
				m_ShadowTimeByCount = 3;
			}
			else if (m_ShadowTimeByCount >= 3)
			{
				m_ShadowTimeByCount = 0;
			}
		}
	}

	public void UpdateShadow()
	{
		if (AppGame.Instance.optimizeShadow && m_MainLightData != null)
		{
			m_MainLightData.RequestSubShadowMapRendering(0);
			m_ShadowTime += Time.deltaTime;
			if (m_ShadowTime > 1f)
			{
				m_MainLightData.RequestSubShadowMapRendering(1);
				m_MainLightData.RequestSubShadowMapRendering(3);
				m_ShadowTime = 0f;
			}
			else if ((double)m_ShadowTime > 0.6)
			{
				m_MainLightData.RequestSubShadowMapRendering(1);
				m_MainLightData.RequestSubShadowMapRendering(2);
			}
			else if ((double)m_ShadowTime > 0.3)
			{
				m_MainLightData.RequestSubShadowMapRendering(1);
			}
		}
	}

	private void Update()
	{
		if (GameSaving.Instance.IsLoadingData)
		{
			return;
		}
		if (Gamepad.current != null && m_PlayerInputAction == null)
		{
			m_PlayerInputAction = new PlayerInputAction();
		}
		if (AppGame.Instance.mbCreateFloyd || Instance.m_bEnterEditMode || m_waitFileView)
		{
			return;
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F12))
		{
			m_FPSDisplayPlayer.show = !m_FPSDisplayPlayer.show;
			MainView.instance.m_FPSText.transform.parent.SetActivate(m_FPSDisplayPlayer.show);
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F11))
		{
			Singleton<EntrustGlobalManager>.Instance.NotifyUI();
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F2))
		{
			foreach (KeyValuePair<long, LocatableController> item in Instance.m_Dir)
			{
				item.Value.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
				Animator[] componentsInChildren = item.Value.gameObject.GetComponentsInChildren<Animator>();
				foreach (Animator obj in componentsInChildren)
				{
					obj.enabled = !obj.enabled;
				}
			}
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt))
		{
			Input.GetKeyDown(KeyCode.F9);
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.G))
		{
			UnloadUnusedAssets();
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F8))
		{
			HDAdditionalCameraData component = Camera.main.GetComponent<HDAdditionalCameraData>();
			if (Debuger.EnableLog)
			{
				Debuger.Log("stopNaNs:" + component.stopNaNs);
			}
		}
		UpdateTod();
		if ((m_FPSDisplayPlayer != null && m_FPSDisplayPlayer.ManagedUpdate()) || m_bLoadingSceneMain)
		{
			return;
		}
		UpdateShadowByCount();
		if (m_PlayerVMFreeCamera != null)
		{
			if (PlayerController.Instance != null && AppGame.Instance.m_LockCameraView && CameraControllerNew.Instance != null && CameraControllerNew.Instance.m_Camera_type == CameraCtrlType.Camera_Follow && LoginViewNew.Instance == null && InstantiateViewNew.Instance == null && InstantiateViewNewNew.Instance == null && InstantiateViewNewNew_mobile.Instance == null)
			{
				CameraControllerNew.Instance.enabled = false;
				m_PlayerVMFreeCamera.SetEnable(enable: true);
				m_PlayerVMFreeCamera.SetFollowTarget(PlayerController.Instance.transform);
			}
			else
			{
				CameraControllerNew.Instance.enabled = true;
				m_PlayerVMFreeCamera.SetEnable(enable: false);
			}
		}
		if (LoginViewNew.Instance != null || InstantiateViewNew.Instance != null)
		{
			if (!m_bLoadingScene)
			{
				UpdateKeyboardInput();
			}
			return;
		}
		using (m_NpcMarker.Auto())
		{
			if (m_PlayerEntity != null && m_PlayerEntity.m_Controller != null)
			{
				using (m_PlayerEntity1.Auto())
				{
					m_PlayerEntity.Update();
					TeamManager.Instance.ManagedUpdate();
				}
				using (MapManager1.Auto())
				{
					try
					{
						MapManager.Instance?.ManagerUpdate();
					}
					catch (Exception message)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message);
						}
					}
				}
				using (MapAreaEventManager1.Auto())
				{
					try
					{
						Singleton<MapAreaEventManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message2)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message2);
						}
					}
				}
				using (XuanShangManager1.Auto())
				{
					try
					{
						Singleton<XuanShangManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message3)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message3);
						}
					}
				}
				using (EntrustGlobalManager1.Auto())
				{
					try
					{
						Singleton<EntrustGlobalManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message4)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message4);
						}
					}
				}
				using (VirtualEventManager1.Auto())
				{
					try
					{
						Singleton<VirtualEventManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message5)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message5);
						}
					}
				}
				using (BuYeJingManager1.Auto())
				{
					try
					{
						Singleton<BuYeJingManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message6)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message6);
						}
					}
				}
				using (FuBenManager1.Auto())
				{
					try
					{
						Singleton<FuBenManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message7)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message7);
						}
					}
				}
				using (JailManager1.Auto())
				{
					try
					{
						Singleton<JailManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message8)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message8);
						}
					}
				}
				using (MenPaiWarManager1.Auto())
				{
					try
					{
						Singleton<MenPaiWarManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message9)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message9);
						}
					}
				}
				using (HuaShanLunjianManager1.Auto())
				{
					try
					{
						Singleton<HuaShanLunJianManager>.Instance?.ManagerUpdate();
					}
					catch (Exception message10)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message10);
						}
					}
				}
				using (QingLouManager1.Auto())
				{
					try
					{
						Singleton<QingLouManager>.Instance?.ManagedUpdate();
					}
					catch (Exception message11)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message11);
						}
					}
				}
				using (NpcConditionalDialogue1.Auto())
				{
					Singleton<NpcConditionalDialogueManager>.Instance.ManagedUpdate();
				}
				using (GameManualManager1.Auto())
				{
					Singleton<GameManualManager>.Instance.ManagedUpdate();
				}
				using (YunBiaoManager1.Auto())
				{
					try
					{
						Singleton<YunBiaoManager>.Instance?.ManagedUpdate();
					}
					catch (Exception message12)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message12);
						}
					}
				}
				using (BuildManager1.Auto())
				{
					try
					{
						Singleton<BuildManager>.Instance?.ManagedUpdate();
					}
					catch (Exception message13)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message13);
						}
					}
				}
				using (ListenerSpellManager1.Auto())
				{
					Singleton<ListenerSpellManager>.Instance.ManagedUpdate();
				}
				using (QianXingManager1.Auto())
				{
					Singleton<QianXingManager>.Instance.ManagedUpdate();
				}
				using (XunWenManager1.Auto())
				{
					XunWenManager.Instance?.ManagerUpdate();
				}
				using (GrowManager1.Auto())
				{
					GrowManager.Instance?.ManagerUpdate();
				}
				using (ShotcutExecuter1.Auto())
				{
					MonoSingleton<ShotcutExecuter>.Instance?.ManagerUpdate();
				}
			}
		}
		using (m_NpcMarker1.Auto())
		{
			UpdateEntityDistanceNew();
		}
		NpcController.m_nUpdateCounter = (NpcController.m_nUpdateCounter + 1) % 10;
		using (m_NpcMarker2.Auto())
		{
			TEMP.Clear();
			TEMP.AddRange(m_Dir.Values);
			foreach (LocatableController item2 in TEMP)
			{
				item2?.ManagedUpdate();
			}
			TEMP.Clear();
		}
		try
		{
			using (m_NpcMarker3.Auto())
			{
				AutomatScriptManager.Instance?.ManagerUpdate();
			}
			if (m_bLoadingScene)
			{
				return;
			}
			using (m_NpcMarker4.Auto())
			{
				using (m_NpcMarker5.Auto())
				{
					UpdateKeyboardInput();
				}
				if (CameraController.Instance != null && CameraController.Instance.m_Camera_type == CameraCtrlType.Camera_Anim)
				{
					return;
				}
				if (CinematicManager.Instance != null && !CinematicManager.Instance.IsPlayingCinematic())
				{
					UpdateTouchInput();
				}
				UpdateRemove();
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
		bool isInJuQing = m_IsInJuQing;
		m_IsInJuQing = IsInJuQing();
		if (isInJuQing != m_IsInJuQing)
		{
			if (m_IsInJuQing)
			{
				TuiChuZhanDou();
				PlayerXiaMa();
			}
			else
			{
				HuiFuZhanDou();
			}
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerStateComponent != null && (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE))
		{
			Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT);
			if (form != null && !form.IsClosed())
			{
				PlayerController.Instance.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				PlayerController.Instance.m_HorseComponent?.Destroy();
				AppGame.Instance.WaitFrameDo(1, delegate
				{
					PlayerController.Instance.m_HorseComponent?.Destroy();
				});
			}
		}
		if (IsShouBing() && !AppGame.Instance.m_LockCameraView)
		{
			AppGame.Instance.m_LockCameraView = true;
			Instance?.ShowOrHideCursor(show: false);
			Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: true);
			Instance?.m_PlayerVMFreeCamera?.SetFollowTarget(PlayerController.Instance.transform);
			Instance?.m_PlayerVMFreeCamera?.InitCameraDistance();
		}
		if (Gamepad.current == null && PlayerController.Instance != null && !PlayerController.Instance.isEnterHSLJ)
		{
			AppGame.Instance.m_LockCameraView = GameSaving.Instance.m_LockCameraView;
		}
	}

	public void PlayerXiaMa()
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerStateComponent != null && (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE))
		{
			PlayerController.Instance.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_HorseComponent?.Destroy();
			AppGame.Instance.WaitFrameDo(1, delegate
			{
				PlayerController.Instance.m_HorseComponent?.Destroy();
			});
		}
	}

	private void UpdateAutoTrasnperent()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		m_AutoTrasnperentCD += Time.fixedDeltaTime;
		if (m_AutoTrasnperentCD > 0.5f)
		{
			m_AutoTrasnperentCD = 0f;
			Vector3 position = CameraControllerNew.Instance.transform.position;
			Vector3 position2 = PlayerController.Instance.transform.position;
			RaycastHit[] array = Physics.RaycastAll(position, (position2 - position).normalized, (position2 - position).magnitude, 1 << LayerManager.layerDefault);
			UnityEngine.Debug.DrawRay(position, (position2 - position).normalized, Color.red);
			List<GameObject> list = new List<GameObject>();
			RaycastHit[] array2 = array;
			foreach (RaycastHit raycastHit in array2)
			{
				GameObject trasnperentObject = GetTrasnperentObject(raycastHit.collider.gameObject);
				list.Add(trasnperentObject);
			}
			SetTranspentObject(list);
		}
	}

	private void SetTranspentObject(List<GameObject> listObjs)
	{
		if (m_ListTransperentObjs != null)
		{
			foreach (GameObject listTransperentObj in m_ListTransperentObjs)
			{
				if (!(listTransperentObj != null))
				{
					continue;
				}
				Renderer[] componentsInChildren = listTransperentObj.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in componentsInChildren)
				{
					if (!(renderer != null))
					{
						continue;
					}
					Material[] materials = renderer.materials;
					foreach (Material material in materials)
					{
						if (material.shader.name.Equals(shaderNameProp) || material.shader.name.Equals(shaderNameLeaf) || material.shader.name.Equals(shaderNameLeaf1))
						{
							material.SetInt("_RenderMode", 0);
							TVEUtils.SetMaterialSettings(material);
						}
					}
				}
			}
		}
		foreach (GameObject listObj in listObjs)
		{
			if (!(listObj != null))
			{
				continue;
			}
			Renderer[] componentsInChildren = listObj.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				if (!(renderer2 != null))
				{
					continue;
				}
				Material[] materials = renderer2.materials;
				foreach (Material material2 in materials)
				{
					if (material2.shader.name.Equals(shaderNameProp) || material2.shader.name.Equals(shaderNameLeaf) || material2.shader.name.Equals(shaderNameLeaf1))
					{
						material2.SetInt("_RenderMode", 1);
						TVEUtils.SetMaterialSettings(material2);
					}
				}
			}
		}
		m_ListTransperentObjs = listObjs;
	}

	private GameObject GetTrasnperentObject(GameObject obj)
	{
		GameObject result = null;
		if (obj.GetComponent<LODGroup>() == null)
		{
			Transform parent = obj.transform.parent;
			if (parent == null)
			{
				return result;
			}
			if (parent.GetComponent<LODGroup>() == null)
			{
				Transform parent2 = obj.transform.parent.parent;
				if (parent2 == null)
				{
					return result;
				}
				if (parent2.GetComponent<LODGroup>() == null)
				{
					return result;
				}
				return parent2.gameObject;
			}
			return parent.gameObject;
		}
		return obj;
	}

	private void UpdateRemove()
	{
		if (m_WillRemoveId.Count > 0)
		{
			for (int i = 0; i < m_WillRemoveId.Count; i++)
			{
				RemoveEntity(m_WillRemoveId[i]);
			}
		}
		if (m_WillRemoveUnitId.Count > 0)
		{
			for (int j = 0; j < m_WillRemoveUnitId.Count; j++)
			{
				RemoveObject(m_WillRemoveUnitId[j]);
			}
			m_WillRemoveUnitId.Clear();
		}
	}

	public void UpdateAutoSave()
	{
		if (m_bAutoSave)
		{
			if (AppGame.Instance.IsSaveableNow(hasHint: false) && (MainUILayer.Instance.IsTopmostFormByName("JoystickView") || MainUILayer.Instance.IsTopmostFormByName("MainView")))
			{
				AppGame.Instance.SaveDataAuto();
				autoSaveTime = SAVE_INTERVAL;
				m_bAutoSave = false;
			}
			return;
		}
		autoSaveTime -= Time.deltaTime;
		if (autoSaveTime < 0f)
		{
			autoSaveTime = SAVE_INTERVAL;
			m_bAutoSave = true;
			if (Debuger.EnableLog)
			{
				Debuger.Log("m_bAutoSave111111111111111111111111111111111111111111111111");
			}
		}
	}

	public void UpdateVolume()
	{
	}

	public Vector3 GetUnitPosition(long guid)
	{
		LocatableController controller = GetController(guid);
		if (controller != null)
		{
			return controller.gameObject.transform.position;
		}
		return FindEntityInDir(guid)?.savePos ?? Vector3.zero;
	}

	public void InitEntity(bool isNewGame)
	{
		if (!NeedInitEnitity)
		{
			return;
		}
		NeedInitEnitity = false;
		Stopwatch stopwatch = new Stopwatch();
		GangMgr.Instance.m_HouseManagerNpc.Clear();
		GangMgr.Instance.m_MenPaiManagerNpc.Clear();
		GangMgr.Instance.m_MenPaiShengWang = 0;
		m_EntityDirList.Clear();
		m_EntityDir.Clear();
		m_BuildEntityDir.Clear();
		m_postbattleYed = 0u;
		stopwatch.Restart();
		if (isNewGame)
		{
			InitUnitEntity();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("InitUnitEntity end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
			stopwatch.Restart();
			InitTriggerEntity();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("InitTriggerEntity end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
			stopwatch.Restart();
			InitTeleportEntity();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("InitTeleportEntity end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
			stopwatch.Restart();
			RefreshManager.Instance.Init();
			Singleton<SpawnPonitGrid>.Instance.Clear();
			RefreshManager.Instance.RefreshNewGame();
			RefreshManager.Instance.RefreshInterval();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("RefreshManager end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
		}
		stopwatch.Restart();
		RandomNpcManager.Instance.Init();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("RandomNpcManager end cost {0} ms", stopwatch.ElapsedMilliseconds);
		}
		TestManagedHeap.printMemory();
	}

	public void InitPlayerEntity()
	{
		PlayerPrototype playerInfoById = PlayerPrototype.GetPlayerInfoById(Instance.m_CharacterLine);
		if (playerInfoById != null)
		{
			if (m_PlayerEntity != null)
			{
				m_PlayerEntity.OnDestroy();
				m_PlayerEntity = null;
			}
			m_PlayerEntity = new PlayerEntity();
			m_PlayerEntity.InitManager();
			m_PlayerEntity.InitFromPlayerPrototype(playerInfoById);
		}
	}

	public void DelayCreateNoActiveNpc(long npcId)
	{
		if (npcId == 0L)
		{
			return;
		}
		Instance.m_EntityDir.TryGetValue(npcId, out var value);
		if (value == null && !m_DeadEntityInfoDir.ContainsKey(npcId))
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(npcId, mbShowLog: false);
			if (infoById != null && infoById.isactive != 1 && (infoById.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL || infoById.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL))
			{
				Debuger.Log("DelayCreateNoActiveNpc CreateEntity npcId:" + npcId + " name:" + Stringlang.GetStr(infoById.nameId));
				EntityFactory.CreateEntity(infoById.id, infoById.id);
			}
		}
	}

	public void InitUnitEntity()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Restart();
		foreach (KeyValuePair<long, NpcPrototype> mTemplate in NpcPrototype.mTemplateList)
		{
			if (mTemplate.Value.isactive != 0 && (mTemplate.Value.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL || mTemplate.Value.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL))
			{
				EntityFactory.CreateEntity(mTemplate.Key, mTemplate.Key);
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("InitUnitEntityGlobal end cost {0} ms ", stopwatch.ElapsedMilliseconds);
		}
	}

	public void RestoreUnitEntity()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Restart();
		int num = 0;
		foreach (KeyValuePair<long, NpcPrototype> mTemplate in NpcPrototype.mTemplateList)
		{
			if ((mTemplate.Value.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL || mTemplate.Value.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL) && mTemplate.Value.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_Build && !m_EntityDir.ContainsKey(mTemplate.Key) && (mTemplate.Value.characterlineFlag <= 0 || (mTemplate.Value.characterlineFlag & m_CharacterLine) != 0) && !m_PlayerEntity.m_KilledNpc.Contains(mTemplate.Key) && !m_PlayerEntity.m_WinedNpc.Contains(mTemplate.Key) && !m_DeadEntityInfoDir.ContainsKey(mTemplate.Key))
			{
				EntityFactory.CreateEntity(mTemplate.Key, mTemplate.Key);
				num++;
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("Restore {0} UnitEntityGlobal end cost {1} ms ", num, stopwatch.ElapsedMilliseconds);
		}
	}

	public void CheckBuildEntity()
	{
		List<BuildEntity> list = new List<BuildEntity>();
		BuildPrototype buildPrototype = null;
		foreach (KeyValuePair<long, BuildEntity> item in m_BuildEntityDir)
		{
			buildPrototype = item.Value.GetBuildPrototype();
			if (buildPrototype.npcprototype == 76000)
			{
				list.Add(item.Value);
			}
			else if (!buildPrototype.Hide())
			{
				if (BUILD_REMOVE_LIST.Contains(buildPrototype.id))
				{
					list.Add(item.Value);
				}
				else if (!m_PlayerEntity.m_BuildGUidList.Contains(item.Key))
				{
					list.Add(item.Value);
				}
			}
		}
		foreach (BuildEntity item2 in list)
		{
			m_PlayerEntity.RemoveBuild(item2);
		}
	}

	public void RemoveEntity(long id, bool force = false, bool bSaveDeadEntity = true)
	{
		if (!force)
		{
			if (PlayerController.Instance != null && PlayerController.Instance.GetTempInteractNpc() != null && PlayerController.Instance.GetTempInteractNpc().guid == id && (Instance.GetEntity(id, mbFromUI: true) as NpcEntity).IsJiaohuNormalNpc())
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为主角当前交互NPC");
				}
				return;
			}
			if (TeamManager.Instance.HasTeamMember(id))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为主角队友");
				}
				return;
			}
			if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerEntity.GetMenPai().CheckNpcJoinWork(id))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为主角门人");
				}
				return;
			}
			if (!Singleton<MenPaiWarManager>.Instance.CanNpcRemove(id))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为门派战门人");
				}
				return;
			}
			if (Singleton<JailManager>.Instance.IsDaiRuYuNpc(id))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为待入狱Npc");
				}
				return;
			}
			if (Singleton<BuYeJingManager>.Instance.IsAuctionRobQuestNpc(id))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("移除NPC失败  原因：此NPC为竞拍事件npc");
				}
				return;
			}
			if (m_BuildEntityDir.ContainsKey(id))
			{
				m_BuildEntityDir.Remove(id);
			}
		}
		switch (id)
		{
		case 2029L:
		case 2030L:
		case 2031L:
		case 2032L:
		case 2033L:
		case 2034L:
		case 5018L:
		{
			StackTrace stackTrace = new StackTrace();
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"npc {id} remove stackinfo: {stackTrace.ToString()}");
			}
			break;
		}
		}
		UnitEntity value = null;
		if (m_EntityDir.TryGetValue(id, out value))
		{
			if ((value as NpcEntity).biaoGroupId > 0)
			{
				return;
			}
			value.Remove(bSaveDeadEntity);
			m_EntityDirList[value.m_nBlockIndex].Remove(value);
			m_EntityDir.Remove(id);
			if (value is AreaTriggerEntity)
			{
				Debuger.LogErrorFormat("AreaTriggerEntity;{0}被移除", id);
			}
			try
			{
				Singleton<BuYeJingManager>.Instance.CheckBuYeJi(value);
				TeamManager.Instance.OnDeadNpc(id);
				Singleton<EntrustGlobalManager>.Instance.OnNpcEntityRemoved(value);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		RemoveObject(id);
	}

	public void RemoveEntityEndOfFrame(long id)
	{
		AppGame.Instance.StartCoroutine(RemoveEntityEndOfFrameIE(id));
	}

	public void SetSceneObjectPosDic(float thetime, string tkey, List<string> tvalue)
	{
		StartCoroutine(WaitSetSceneObjectPosDic(thetime, tkey, tvalue));
	}

	public IEnumerator WaitSetSceneObjectPosDic(float thetime, string tkey, List<string> tvalue)
	{
		yield return new WaitForSeconds(thetime);
		m_PlayerEntity.m_SceneObjectPosDic[tkey] = tvalue;
	}

	private IEnumerator RemoveEntityEndOfFrameIE(long id)
	{
		yield return new WaitForEndOfFrame();
		RemoveEntity(id);
	}

	public bool AddDeadEntityInfo(UnitEntity unitEntity)
	{
		if (unitEntity == null)
		{
			return false;
		}
		NpcEntity npcEntity = unitEntity as NpcEntity;
		if (!npcEntity.IsRandomNpc())
		{
			List<NpcInteract> npcInteractsByNpcID = NpcInteract.GetNpcInteractsByNpcID(unitEntity.guid);
			int num = 0;
			for (int i = 0; i < npcInteractsByNpcID.Count; i++)
			{
				if (npcInteractsByNpcID[i].type == NpcInteract.INTERACT_TYPE.IT_ROB)
				{
					num++;
					break;
				}
			}
			if (num == 0)
			{
				return false;
			}
		}
		if (!m_DeadEntityInfoDir.ContainsKey(npcEntity.guid))
		{
			DeadUnitEntityInfo deadUnitEntityInfo = new DeadUnitEntityInfo();
			deadUnitEntityInfo.guid = npcEntity.guid;
			deadUnitEntityInfo.protoGuid = npcEntity.protoGuid;
			deadUnitEntityInfo.protoBaseId = npcEntity.m_NpcPrototypeBase.id;
			deadUnitEntityInfo.randomName = npcEntity.randomName;
			if (npcEntity.m_itemStorage != null)
			{
				deadUnitEntityInfo.weapondes = npcEntity.m_itemStorage.GetWeaponDes();
			}
			deadUnitEntityInfo.sectid = npcEntity.sectid;
			deadUnitEntityInfo.genreid = npcEntity.genreid;
			deadUnitEntityInfo.introduceid = npcEntity.introduceid;
			if (npcEntity.GetNpcTalents() != null)
			{
				deadUnitEntityInfo.m_TalentList.AddRange(npcEntity.GetNpcTalents());
			}
			Instance.m_DeadEntityInfoDir.Add(npcEntity.guid, deadUnitEntityInfo);
			return true;
		}
		return false;
	}

	public bool HasEntity(long guid)
	{
		return m_EntityDir.ContainsKey(guid);
	}

	public Dictionary<long, UnitEntity> GetEntityDir()
	{
		return m_EntityDir;
	}

	public UnitEntity FindEntityInDir(long guid)
	{
		DelayCreateNoActiveNpc(guid);
		UnitEntity value = null;
		m_EntityDir.TryGetValue(guid, out value);
		return value;
	}

	public void AddEntity(long guid, UnitEntity unitEntity, bool updateBlockIndex = true)
	{
		if (AppGame.Instance.hidenpc)
		{
			return;
		}
		if (!m_EntityDir.ContainsKey(guid))
		{
			m_EntityDir.Add(guid, unitEntity);
			unitEntity.m_nBlockIndex = Tools.GetBlockIndexByPos(unitEntity.savePos);
			if (m_EntityDirList.TryGetValue(unitEntity.m_nBlockIndex, out var value))
			{
				value.Add(unitEntity);
				return;
			}
			value = new List<UnitEntity>();
			value.Add(unitEntity);
			m_EntityDirList.Add(unitEntity.m_nBlockIndex, value);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("AddEntity:" + guid);
		}
	}

	public void ChangeEntityBlock(UnitEntity unitEntity)
	{
		if (m_EntityDir.ContainsKey(unitEntity.guid) && m_EntityDirList.TryGetValue(unitEntity.m_nLastBlockIndex, out var value))
		{
			value.Remove(unitEntity);
			if (m_EntityDirList.TryGetValue(unitEntity.m_nBlockIndex, out var value2))
			{
				value2.Add(unitEntity);
			}
			else
			{
				value2 = new List<UnitEntity>();
				value2.Add(unitEntity);
				m_EntityDirList.Add(unitEntity.m_nBlockIndex, value2);
			}
		}
		if (Instance.IsPlayer(unitEntity.guid))
		{
			RandomNpcManager.Instance.PlayerAreaRefresh();
		}
	}

	public void InitTriggerEntity()
	{
		foreach (KeyValuePair<long, Areatrigger> mTemplate in Areatrigger.mTemplateList)
		{
			if (mTemplate.Value.bSave == 1)
			{
				AreaTriggerEntity areaTriggerEntity = new AreaTriggerEntity();
				areaTriggerEntity.guid = mTemplate.Value.id;
				areaTriggerEntity.tempid = mTemplate.Value.id;
				areaTriggerEntity.count = mTemplate.Value.triggerCount;
				areaTriggerEntity.m_EntityType = EntityType.P_TRIGGER;
				areaTriggerEntity.saveMapid = mTemplate.Value.mapID;
				areaTriggerEntity.isActive = mTemplate.Value.isactive == 1;
				AddEntity(areaTriggerEntity.guid, areaTriggerEntity);
			}
		}
	}

	public void InitTeleportEntity()
	{
		foreach (KeyValuePair<long, teleport_spot> mTemplate in teleport_spot.mTemplateList)
		{
			UnitEntity unitEntity = new UnitEntity();
			unitEntity.guid = mTemplate.Value.id;
			unitEntity.isActive = mTemplate.Value.isactive == 1;
			unitEntity.m_EntityType = EntityType.P_TELEPORT;
			unitEntity.saveMapid = mTemplate.Value.mapId;
			AddEntity(unitEntity.guid, unitEntity);
		}
	}

	public void AddNpc2Entity(int startid, int endid)
	{
		foreach (KeyValuePair<long, NpcPrototype> mTemplate in NpcPrototype.mTemplateList)
		{
			if (mTemplate.Value.id >= startid && mTemplate.Value.id <= endid)
			{
				UnitEntity unitEntity = EntityFactory.CreateEntity(mTemplate.Key, mTemplate.Key);
				AddEntity(mTemplate.Key, unitEntity);
			}
		}
	}

	public void AddTrigger2Entity(int startid, int endid)
	{
		foreach (KeyValuePair<long, Areatrigger> mTemplate in Areatrigger.mTemplateList)
		{
			if (mTemplate.Value.id >= startid && mTemplate.Value.id <= endid && mTemplate.Value.bSave == 1)
			{
				AreaTriggerEntity areaTriggerEntity = new AreaTriggerEntity();
				areaTriggerEntity.guid = mTemplate.Value.id;
				areaTriggerEntity.tempid = mTemplate.Value.id;
				areaTriggerEntity.count = mTemplate.Value.triggerCount;
				areaTriggerEntity.m_EntityType = EntityType.P_TRIGGER;
				areaTriggerEntity.saveMapid = mTemplate.Value.mapID;
				areaTriggerEntity.isActive = mTemplate.Value.isactive == 1;
				AddEntity(areaTriggerEntity.guid, areaTriggerEntity);
			}
		}
	}

	public void AddTeleport2Entity(int startid, int endid)
	{
		foreach (KeyValuePair<long, teleport_spot> mTemplate in teleport_spot.mTemplateList)
		{
			if (mTemplate.Value.id >= startid && mTemplate.Value.id <= endid)
			{
				UnitEntity unitEntity = new UnitEntity();
				unitEntity.guid = mTemplate.Value.id;
				unitEntity.isActive = mTemplate.Value.isactive == 1;
				unitEntity.m_EntityType = EntityType.P_TELEPORT;
				unitEntity.saveMapid = mTemplate.Value.mapId;
				AddEntity(unitEntity.guid, unitEntity);
			}
		}
	}

	public bool IsHangZhou()
	{
		if (m_CurMapinfo != null && m_CurMapinfo.id == 2)
		{
			return true;
		}
		return false;
	}

	public bool IsPlayer(long guid)
	{
		if (m_PlayerEntity == null)
		{
			return false;
		}
		return guid == m_PlayerEntity.guid;
	}

	public bool IsHireNpc(long guid)
	{
		return false;
	}

	public bool IsGlobalNpc(int guid)
	{
		if (!(GetEntity(guid) is NpcEntity npcEntity))
		{
			return false;
		}
		if (npcEntity.m_NpcPrototype != null && npcEntity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL)
		{
			return true;
		}
		return false;
	}

	public bool IsCurFollowNpc(int guid)
	{
		return false;
	}

	public void PlayTestAnimAndSfx(string testanim, string testsfx)
	{
		Animator[] componentsInChildren = m_TestObject.GetComponentsInChildren<Animator>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Play(testanim, 0, 0f);
		}
		EffectManager.Instance.PlayEffect(PlayerController.Instance, testsfx, m_TestObject, follow: false, m_TestObject.transform.position, m_TestObject.transform.rotation, Vector3.one);
	}

	public void LoadTestMesh1(int npcBaseId)
	{
		NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(npcBaseId);
		NpcController component = CreateNPCById(UnityEngine.Random.Range(2000000000, 2100000000), 1001L).GetComponent<NpcController>();
		component.m_NpcEntity.m_NpcPrototypeBase = npcPrototypeBase;
		component.ConfigComponent();
		component.SetPosition(Camera.main.transform.position + Camera.main.transform.forward * 5f);
		component.gameObject.SetActive(value: true);
		TestMesh1npcController = component;
	}

	public void LoadTestMesh2(int npcBaseId)
	{
		NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(npcBaseId);
		NpcController component = CreateNPCById(UnityEngine.Random.Range(2000000000, 2100000000), 1001L).GetComponent<NpcController>();
		component.m_NpcEntity.m_NpcPrototypeBase = npcPrototypeBase;
		component.ConfigComponent();
		component.SetPosition(Camera.main.transform.position + Camera.main.transform.forward * 5f);
		component.gameObject.SetActive(value: true);
		TestMesh1npcController2 = component;
	}

	public void PlayTestMesh1Anim(string testanim)
	{
		TestMesh1npcController.m_AnimationComponent.PlayAnim(testanim);
	}

	private void ControllerMouseMove(Vector2 inputVector)
	{
		if (inputVector.magnitude > 0f)
		{
			Vector2 vector = new Vector2(inputVector.x, 0f - inputVector.y) * GameSaving.Instance.m_GuangBiaoSuDu;
			Vector2 vector2 = AppGame.GetCursorPos() + vector;
			AppGame.Instance.SetCursorPosDefault((int)vector2.x, (int)vector2.y);
		}
	}

	private void UpdateKeyboardInput()
	{
		if ((m_mainView != null && m_mainView.inputField != null && m_mainView.inputField.isFocused) || AppGame.Instance == null || m_bLoadingScene || (Instance.m_TouchInput != null && !Instance.m_TouchInput.Enable))
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.G) && Input.GetKeyDown(KeyCode.KeypadPeriod) && PlayerController.Instance != null && PlayerHintComponent.Instance != null && PlayerHintComponent.Instance.m_targetPos != Vector3.zero)
		{
			PlayerController.Instance.TransportSafePos(PlayerHintComponent.Instance.m_targetPos);
		}
		if (PlayerController.Instance != null && !PlayerController.Instance.DoingAction)
		{
			Vector3 vector = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f);
			if (m_PlayerInputAction != null)
			{
				if (m_PlayerInputAction.UI.enabled && m_PlayerInputAction.UI.GuangBiaoKongZhi != null)
				{
					Vector2 inputVector = m_PlayerInputAction.UI.GuangBiaoKongZhi.ReadValue<Vector2>();
					inputVector /= 4f;
					ControllerMouseMove(inputVector);
				}
				else if (m_PlayerInputAction.Main.enabled && IsShouBingMainUIMouseShow && m_PlayerInputAction.Main.Move != null)
				{
					Vector2 inputVector2 = m_PlayerInputAction.Main.Move.ReadValue<Vector2>();
					ControllerMouseMove(inputVector2);
				}
				if (m_PlayerInputAction.UI.enabled && m_PlayerInputAction.UI.QueRen != null && Instance.m_PlayerInputAction.UI.QueRen.WasReleasedThisFrame())
				{
					MouseSimulator.Instance.MouseClickSimulate();
				}
				if (Instance.IsShouBingMainUIMouseShow && m_PlayerInputAction.Main.enabled && m_PlayerInputAction.Main.Jump != null && Instance.m_PlayerInputAction.Main.Jump.WasReleasedThisFrame())
				{
					MouseSimulator.Instance.MouseClickSimulate();
				}
				if (m_PlayerInputAction.UI.enabled && m_PlayerInputAction.UI.Drag != null)
				{
					if (Instance.m_PlayerInputAction.UI.Drag.WasPerformedThisFrame())
					{
						MouseSimulator.Instance.LeftDown();
					}
					else if (Instance.m_PlayerInputAction.UI.Drag.WasReleasedThisFrame())
					{
						MouseSimulator.Instance.LeftUp();
					}
				}
				if (m_PlayerInputAction.UI.enabled && m_PlayerInputAction.UI.Scroll != null)
				{
					Vector2 vector2 = m_PlayerInputAction.UI.Scroll.ReadValue<Vector2>();
					if (vector2.magnitude > 0f)
					{
						Vector2 vector3 = new Vector2(vector2.x, vector2.y) * 2f;
						MouseSimulator.Instance.ScrollWheel(vector3.y);
					}
				}
				CheckShouBingMode();
			}
			float x = 0f;
			float y = 0f;
			if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveForward))
			{
				y = 1f;
			}
			else if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveBehind))
			{
				y = -1f;
			}
			if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveLeft))
			{
				x = -1f;
			}
			else if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveRight))
			{
				x = 1f;
			}
			m_ShoubingMoved = false;
			if (IsShouBingMode && !IsShouBingMainUIMouseShow && m_PlayerInputAction != null && m_PlayerInputAction.Main.Move != null)
			{
				m_ShoubingMovedDir = m_PlayerInputAction.Main.Move.ReadValue<Vector2>();
				if (m_ShoubingMovedDir.magnitude > 0f)
				{
					m_ShoubingMoved = true;
				}
			}
			if (PlayerController.Instance.GetAttackTargetController() != null && m_PlayerInputAction.Main.ShiJiaoKongZhi.triggered && (double)(Time.realtimeSinceStartup - m_LastSwitchTargetTime) > 0.3)
			{
				m_LastSwitchTargetTime = Time.realtimeSinceStartup;
				PlayerController.Instance.SwitchAttackTarget(TargetManager.TabSearchRange);
			}
			vector = new Vector3(x, y, 0f);
			if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveForward) || Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveLeft) || Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveBehind) || Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveRight) || m_ShoubingMoved)
			{
				vector.Normalize();
				if (PlayerController.Instance.HasFlag(15))
				{
					vector = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f);
				}
				if (m_ShoubingMoved)
				{
					m_PlayerInputAction.Main.Move.ReadValue<Vector2>();
					vector = m_ShoubingMovedDir;
				}
				vector.Normalize();
				ControllerPlayerMove(vector);
			}
			else if (!isTouchMoveController)
			{
				StopControllerMove();
			}
			if (Tools.HasOtherViewOpen())
			{
				StopControllerMove();
			}
			else if (IsEnabledMainShouBing() && !m_PlayerInputAction.Main.JiNeng4.WasPerformedThisFrame() && m_PlayerInputAction.Main.Attack != null && m_PlayerInputAction.Main.Attack.WasPerformedThisFrame())
			{
				PlayerController.Instance.RecodeInput(0);
			}
			if (Singleton<ExInputSystem>.Instance.GetKeyUp(KeyValue.ShowWordItemName))
			{
				StartCoroutine(EShowLootItemName());
				if (AppGame.Instance.m_LockCameraView && !Tools.HasOtherViewOpen(needCheckJustCloseForm: false))
				{
					ShowOrHideCursor(show: false);
				}
			}
			if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.ShowWordItemName))
			{
				foreach (LootItem item in m_LootItemDir)
				{
					if (!(item == null) && !(item.m_DistanceSqr2Player >= 400f))
					{
						item.m_UnitHead?.ShowName(mbShow: true);
					}
				}
				if (AppGame.Instance.m_LockCameraView && !Tools.HasOtherViewOpen(needCheckJustCloseForm: false))
				{
					ShowOrHideCursor(show: true);
				}
			}
			if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.LockEnemy) || (IsEnabledMainShouBing() && m_PlayerInputAction.Main.SuoDingMuBiao.WasPerformedThisFrame()))
			{
				m_LastSwitchTargetKeyHoldTime = Time.time;
			}
			if ((Singleton<ExInputSystem>.Instance.GetKey(KeyValue.LockEnemy) || (IsEnabledMainShouBing() && m_PlayerInputAction.Main.SuoDingMuBiao.WasPerformedThisFrame())) && Time.time - m_LastSwitchTargetKeyHoldTime >= 0.5f && PlayerController.Instance.JustGetAttackTarget() != 0L)
			{
				PlayerController.Instance.SetAttackTarget(0L);
			}
			if (Singleton<ExInputSystem>.Instance.GetKeyUp(KeyValue.LockEnemy) || (IsEnabledMainShouBing() && m_PlayerInputAction.Main.SuoDingMuBiao.WasPerformedThisFrame()))
			{
				AimTarget(isMobile: false);
			}
			if (Input.GetKeyDown(KeyCode.LeftAlt))
			{
				ShowOrHideCursor(!Cursor.visible);
			}
			if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.JiaoMa) || (Instance.IsEnabledMainShouBing() && Instance.m_PlayerInputAction.Main.ZhaoHuanMa.WasPerformedThisFrame()))
			{
				if (PlayerController.Instance.IsQianXing)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.canthorse);
					return;
				}
				JiaoMa();
			}
		}
		_ = AppGame.Instance.debugOptiPanel;
	}

	public bool IsShouBing()
	{
		return IsShouBingMode;
	}

	public bool IsOpenGM()
	{
		return isOpenGM;
	}

	public void CheckShouBingMode()
	{
		if (!IsShouBingMode && Gamepad.current != null && m_PlayerInputAction != null && (m_PlayerInputAction.Main.Move.WasPerformedThisFrame() || m_PlayerInputAction.UI.GuangBiaoKongZhi.WasPerformedThisFrame()))
		{
			IsShouBingMode = true;
		}
		if (IsShouBingMode)
		{
			if (Gamepad.current == null)
			{
				IsShouBingMode = false;
			}
			if (!IsSteamDeck && (Input.GetAxis("Mouse X") != 0f || Input.GetAxis("Mouse Y") != 0f))
			{
				IsShouBingMode = false;
			}
		}
		if (!IsShouBingMode)
		{
			return;
		}
		if (IsShouBingMouse)
		{
			if (m_PlayerInputAction.UI.enabled && (m_PlayerInputAction.UI.ToBack.WasPerformedThisFrame() || m_PlayerInputAction.UI.ToForward.WasPerformedThisFrame() || m_PlayerInputAction.UI.ToLeft.WasPerformedThisFrame() || m_PlayerInputAction.UI.ToRight.WasPerformedThisFrame()))
			{
				IsShouBingKeyboard = true;
			}
		}
		else if (IsShouBingKeyboard && m_PlayerInputAction.UI.GuangBiaoKongZhi.WasPerformedThisFrame())
		{
			IsShouBingKeyboard = false;
		}
		if (m_PlayerInputAction.Main.enabled && m_PlayerInputAction.Main.RightTrigger.WasPerformedThisFrame())
		{
			IsShouBingMainUIMouseShow = !IsShouBingMainUIMouseShow;
			MainUILayer.Instance.CheckShouBingLayer();
		}
	}

	public void LockUI(bool isEnable)
	{
		if (isEnable)
		{
			if (!Instance.IsShouBingMode)
			{
				Instance.ShowOrHideCursor(show: true, checkCameraLock: false);
				SelectablePanel.IsShouBingKeyboard = false;
				return;
			}
			Instance.m_PlayerInputAction.UI.Enable();
			Instance.m_PlayerInputAction.Main.Disable();
			ShowOrHideCursor(IsShouBingMouse, checkCameraLock: false);
			SelectablePanel.IsShouBingKeyboard = IsShouBingKeyboard;
		}
		else if (!Instance.IsShouBingMode)
		{
			if (AppGame.Instance.m_LockCameraView)
			{
				Instance.ShowOrHideCursor(show: false, checkCameraLock: false);
			}
			SelectablePanel.IsShouBingKeyboard = false;
		}
		else
		{
			Instance.m_PlayerInputAction.Main.Enable();
			Instance.m_PlayerInputAction.UI.Disable();
			ShowOrHideCursor(IsShouBingMainUIMouseShow, checkCameraLock: false);
			SelectablePanel.IsShouBingKeyboard = !IsShouBingMainUIMouseShow;
		}
	}

	public bool IsClickEscape()
	{
		return Input.GetKeyDown(KeyCode.Escape);
	}

	public bool IsClickJump()
	{
		bool result = false;
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Jump) || isJumpBtnDown || (Instance.IsEnabledMainShouBing() && !Instance.m_PlayerInputAction.Main.JiNeng4.WasPerformedThisFrame() && Instance.m_PlayerInputAction.Main.Jump.WasPerformedThisFrame()))
		{
			result = true;
		}
		return result;
	}

	public void LateUpdate()
	{
		isJumpBtnDown = false;
	}

	public bool IsJumpHold()
	{
		if (!Singleton<ExInputSystem>.Instance.GetKey(KeyValue.Jump) && !isJumpBtnHold)
		{
			if (Instance.IsEnabledMainShouBing() && !Instance.m_PlayerInputAction.Main.JiNeng1.WasPerformedThisFrame())
			{
				return Instance.m_PlayerInputAction.Main.KongZhongPiao.IsPressed();
			}
			return false;
		}
		return true;
	}

	public bool AimTarget(bool isMobile)
	{
		if (isMobile)
		{
			if (PlayerController.Instance.JustGetAttackTarget() != 0L)
			{
				PlayerController.Instance.SetAttackTarget(0L);
				return false;
			}
			if ((double)(Time.realtimeSinceStartup - m_LastSwitchTargetTime) > 0.3)
			{
				m_LastSwitchTargetTime = Time.realtimeSinceStartup;
				return PlayerController.Instance.SwitchAttackTarget(TargetManager.TabSearchRange);
			}
		}
		else if (Instance.IsEnabledMainShouBing())
		{
			if (PlayerController.Instance.JustGetAttackTarget() != 0L)
			{
				PlayerController.Instance.SetAttackTarget(0L);
				return false;
			}
			if ((double)(Time.realtimeSinceStartup - m_LastSwitchTargetTime) > 0.3)
			{
				m_LastSwitchTargetTime = Time.realtimeSinceStartup;
				return PlayerController.Instance.SwitchAttackTarget(TargetManager.TabSearchRange);
			}
		}
		else if (Time.time - m_LastSwitchTargetKeyHoldTime >= 0.5f)
		{
			if (PlayerController.Instance.JustGetAttackTarget() != 0L)
			{
				PlayerController.Instance.SetAttackTarget(0L);
				return false;
			}
		}
		else if ((double)(Time.realtimeSinceStartup - m_LastSwitchTargetTime) > 0.3)
		{
			m_LastSwitchTargetTime = Time.realtimeSinceStartup;
			return PlayerController.Instance.SwitchAttackTarget(TargetManager.TabSearchRange);
		}
		return false;
	}

	public void JiaoMa()
	{
		if (MainViewSettings.Instance != null && MainViewSettings.Instance.curUIType.Count != 0)
		{
			return;
		}
		if (PlayerController.Instance.m_HorseComponent.m_HorseController != null)
		{
			PlayerController.Instance.m_HorseComponent.CallHorse();
			return;
		}
		if (AppGame.Instance.testMa)
		{
			PlayerController.Instance.m_HorseComponent.CreateHorseThenCall();
			return;
		}
		PlayerEntity playerEntity = Instance.m_PlayerEntity;
		if (playerEntity == null)
		{
			return;
		}
		Item item = playerEntity.m_itemStorage.GetItem(9);
		if (item != null)
		{
			if (int.TryParse(item.Proto_NOS().miscvalue1, out var result))
			{
				ItemMaPrototype infoById = ItemMaPrototype.GetInfoById(result);
				if (infoById != null)
				{
					PlayerController.Instance.m_HorseComponent.CreateHorseThenCall(infoById.value1);
				}
			}
		}
		else
		{
			Tools.ShowItemUsedPop(LocalString.horseunweaponed);
		}
	}

	public void ShowOrHideCursor(bool show, bool checkCameraLock = true)
	{
		if (!(!AppGame.Instance.m_LockCameraView && checkCameraLock))
		{
			if (show)
			{
				Cursor.visible = true;
				FormManager.Instance.HideSelectedTip();
				Cursor.lockState = CursorLockMode.None;
				m_PlayerVMFreeCamera?.SetControl(canControl: false);
			}
			else if (!show)
			{
				Cursor.visible = false;
				Cursor.lockState = CursorLockMode.Locked;
				m_PlayerVMFreeCamera?.SetControl(canControl: true);
			}
		}
	}

	public void OnDrawGizmos()
	{
		if (PlayerController.Instance != null)
		{
			Gizmos.DrawLine(PlayerController.Instance.Position + Vector3.up * 0.5f, PlayerController.Instance.Position + Vector3.up * 0.5f + PlayerController.Instance.m_NextFindTargetDir.normalized);
		}
	}

	public IEnumerator EShowLootItemName()
	{
		yield return new WaitForSeconds(5f);
		foreach (LootItem item in m_LootItemDir)
		{
			item.m_UnitHead.ShowName(mbShow: false);
		}
	}

	public void RemoveNpcEquip(int npcId, int partId)
	{
		UnitEntity unitEntity = FindEntityInDir(npcId);
		if (unitEntity != null)
		{
			(unitEntity as NpcEntity).m_itemStorage.RemoveItemByPartId((ItemEquip.EQUIP_PART)partId);
		}
	}

	public void AddNpcEquip(int npcId, int itemId)
	{
		UnitEntity unitEntity = FindEntityInDir(npcId);
		if (unitEntity == null)
		{
			return;
		}
		NpcEntity npcEntity = unitEntity as NpcEntity;
		Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(itemId, 1);
		if (item != null)
		{
			ItemEquip equip = item.GetEquip();
			if (equip != null && npcEntity.m_itemStorage.EquipItem(item, bOn: true, (int)npcEntity.m_itemStorage.GetEquipSlotByPart((ItemEquip.EQUIP_PART)equip.partTypeId), mbRemove: false, 0L))
			{
				HintUILayer.Instance.PopMsgBox(string.Format(LocalString.dizigetweapon, ItemPrototype.GetNameStr(itemId)));
			}
		}
	}

	public GameObject AddBillBoard(string texturePath, Transform parent, float scale)
	{
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Quad);
		obj.transform.SetParent(parent);
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localScale = Vector3.one;
		Material material = new Material(Resources.Load("Shader/UI/MYUI-ImageTransparentNoZTest", typeof(Shader)) as Shader);
		Texture texture = ResourceManager.Instance.GetTexture(texturePath);
		material.SetTexture("_MainTex", texture);
		material.SetFloat("_ScaleX", scale);
		material.SetFloat("_ScaleY", scale);
		obj.GetComponent<MeshRenderer>().material = material;
		return obj;
	}

	public void LoadMapTexture(string textureName)
	{
		string path = "Texture/mapbound/" + textureName;
		M_MapTexture = Resources.Load(path, typeof(Texture)) as Texture;
	}

	public void ShowMapAndTouch(bool mbShow)
	{
		if (mbShow)
		{
			if (!CinematicManager.Instance.IsPlayingCinematic())
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.SHOW_MAINVIEW_GBMAP);
				MPEventManager.Instance.AddNewEvent(MPETypes.SHOW_MAINVIEW_HEAD_MENU_TANSUO);
				Instance.m_TouchInput.Enable = true;
				Instance.m_TouchInput.ShowVisible();
			}
		}
		else
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.HIDE_MAINVIEW_GBMAP);
			MPEventManager.Instance.AddNewEvent(MPETypes.HIDE_MAINVIEW_HEAD_MENU_TANSUO);
			Instance.m_TouchInput.HideInvisible();
		}
	}

	private bool IsTouchedUI()
	{
		bool result = false;
		if (Application.isMobilePlatform)
		{
			if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
			{
				result = true;
			}
		}
		else if (EventSystem.current.IsPointerOverGameObject())
		{
			result = true;
		}
		return result;
	}

	public static CollisionFlags GetCharacterControllerMove(out Vector3 returnPos, CharacterController characterController, Vector3 moveDis)
	{
		characterController.enabled = true;
		Vector3 vector = (returnPos = characterController.transform.position);
		CollisionFlags result = characterController.Move(moveDis);
		Vector3 position = characterController.transform.position;
		characterController.transform.localPosition = Vector3.zero;
		Vector3 vector2 = position - vector;
		returnPos += vector2;
		characterController.enabled = false;
		characterController.transform.position = vector;
		return result;
	}

	public static bool IsOnWater(Vector3 pos, float deep = 0.1f)
	{
		RaycastHit[] array = Physics.RaycastAll(pos + Vector3.up * 2f, -Vector3.up);
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			if (raycastHit.transform.gameObject.layer == LayerManager.layerDefault)
			{
				if (raycastHit.point.y > vector2.y)
				{
					vector2 = raycastHit.point;
				}
			}
			else if (raycastHit.transform.gameObject.layer == LayerManager.layerWater)
			{
				if (raycastHit.point.y > vector.y)
				{
					vector = raycastHit.point;
				}
			}
			else if (raycastHit.transform.gameObject.layer == LayerManager.layoutBuild && raycastHit.point.y > vector2.y)
			{
				vector2 = raycastHit.point;
			}
		}
		if (vector == Vector3.zero)
		{
			return false;
		}
		if (vector.y - deep > vector2.y && pos.y - vector.y <= 0.1f)
		{
			return true;
		}
		return false;
	}

	public static Vector3 GetWaterPos(Vector3 pos)
	{
		RaycastHit[] array = Physics.RaycastAll(pos + Vector3.up * 2f, -Vector3.up);
		Vector3 result = Vector3.zero;
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			if (raycastHit.transform.gameObject.layer == LayerManager.layerWater && raycastHit.point.y > result.y)
			{
				result = raycastHit.point;
			}
		}
		return result;
	}

	public void LoadSceneState()
	{
		CheckInitSceneState();
		InitSceneObjectAnimator();
		if (m_PlayerEntity != null)
		{
			foreach (KeyValuePair<string, int> item in m_PlayerEntity.m_SceneInteractiveState)
			{
				if (item.Key == "16_foxiang1")
				{
					GameObject gameObject = GameObject.Find(item.Key);
					if (gameObject == null || string.IsNullOrEmpty(item.Key))
					{
						DebugManager.ExDebugLogErrorFormat("场景中未找到名字叫{0}的物体", item.Key);
						return;
					}
					Animator animator = gameObject.GetComponent<Animator>();
					if (animator == null)
					{
						animator = gameObject.AddComponent<Animator>();
					}
					switch (item.Value)
					{
					case 1:
						animator.Play("foxiang_hui_Animation", 0, 0.99f);
						break;
					case 2:
						animator.Play("foxiang_Animation", 0, 0.99f);
						break;
					}
				}
			}
		}
		_ = PlayerController.Instance != null;
		InitSceneCustomObj();
		AppGame.Instance.m_LockCameraView = GameSaving.Instance.m_LockCameraView;
	}

	public void InitSceneCustomObj()
	{
		if (!(m_SceneCustomObj == null))
		{
			return;
		}
		m_SceneCustomObj = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/SceneCustomObj.prefab"));
		if (m_SceneCustomObj != null)
		{
			m_SceneCustomObj.name = "SceneCustomObj";
			for (int i = 0; i < m_SceneCustomObj.transform.childCount; i++)
			{
				Transform child = m_SceneCustomObj.transform.GetChild(i);
				m_SceneCustomObjDic[child.gameObject.name] = child.gameObject;
			}
		}
		if (m_PlayerEntity == null)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in m_PlayerEntity.m_SceneCustomObjStateDic)
		{
			if (m_SceneCustomObjDic.TryGetValue(item.Key, out var value))
			{
				value.SetActivate(item.Value);
			}
		}
	}

	private static bool SceneLoadFinished(GameObject obj)
	{
		string text = obj.name;
		if (text.Contains("Vulture") || text.Contains("qiyu_ying"))
		{
			Transform transform = obj.transform.FindChildCustom<Transform>("Cube");
			if (transform != null)
			{
				LaoYing orAddComponent = transform.transform.GetOrAddComponent<LaoYing>();
				if (!Instance.m_LaoYings.Contains(orAddComponent))
				{
					Instance.m_LaoYings.Add(orAddComponent);
				}
			}
			return true;
		}
		if (Instance.m_PlayerEntity != null && Instance.m_PlayerEntity.m_SceneObjectPosDic.Count > 0 && Instance.m_PlayerEntity.m_SceneObjectPosDic.TryGetValue(text, out var value))
		{
			if (value.Count >= 3)
			{
				float.TryParse(value[0], out var result);
				float.TryParse(value[1], out var result2);
				float.TryParse(value[2], out var result3);
				obj.transform.position = new Vector3(result, result2, result3);
			}
			return true;
		}
		if (Instance.m_PlayerEntity != null && Instance.m_PlayerEntity.m_NeedHideGameObjects2.Count > 0 && Instance.m_PlayerEntity.m_NeedHideGameObjects2.Contains(text))
		{
			obj.SetActive(value: false);
			return true;
		}
		if (m_JiGuanCiLunName.Contains(text))
		{
			Transform transform2 = obj.transform.FindChildCustom<Transform>("RotatingTrap");
			if (transform2 != null)
			{
				transform2.GetOrAddComponent<ColliderDamageComponent>();
			}
			else
			{
				Collider collider = obj.transform.FindFirstComponentInChildren<Collider>();
				if (collider != null)
				{
					collider.transform.GetOrAddComponent<ColliderDamageComponent>();
				}
			}
			return true;
		}
		return false;
	}

	public void SetSceneState(Scene scene)
	{
		Tools.TraverseAllGameObjects(scene, SceneLoadFinished);
		InitSceneCustomObj();
	}

	public void ShowOrHideCustomGameObject(string gameObjectName, bool show)
	{
		if (m_SceneCustomObjDic.TryGetValue(gameObjectName, out var value))
		{
			value.SetActivate(active: false);
		}
		if (m_PlayerEntity != null)
		{
			m_PlayerEntity.m_SceneCustomObjStateDic[gameObjectName] = show;
		}
	}

	private void CheckInitSceneState()
	{
		if (m_PlayerEntity != null)
		{
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("wuxingzhu"))
			{
				m_PlayerEntity.m_SceneInteractiveState["wuxingzhu"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("jiguan_murenzhuang"))
			{
				m_PlayerEntity.m_SceneInteractiveState["jiguan_murenzhuang"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("jiguan_murenzhuang_item"))
			{
				m_PlayerEntity.m_SceneInteractiveState["jiguan_murenzhuang_item"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("pinglumurenzhuang_skin (1)"))
			{
				m_PlayerEntity.m_SceneInteractiveState["pinglumurenzhuang_skin (1)"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("pinglumurenzhuang_skin (2)"))
			{
				m_PlayerEntity.m_SceneInteractiveState["pinglumurenzhuang_skin (2)"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("pinglumurenzhuang_skin (3)"))
			{
				m_PlayerEntity.m_SceneInteractiveState["pinglumurenzhuang_skin (3)"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("pinglumurenzhuang_skin (4)"))
			{
				m_PlayerEntity.m_SceneInteractiveState["pinglumurenzhuang_skin (4)"] = 0;
			}
			if (!m_PlayerEntity.m_SceneInteractiveState.ContainsKey("yewaisixiangzhen_skin"))
			{
				m_PlayerEntity.m_SceneInteractiveState["yewaisixiangzhen_skin"] = 0;
			}
		}
	}

	private void InitSceneObjectAnimator()
	{
		if (m_PlayerEntity == null || m_PlayerEntity.m_SceneObjectAnimDic.Count <= 0)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (KeyValuePair<string, List<string>> item in m_PlayerEntity.m_SceneObjectAnimDic)
		{
			GameObject gameObject = GameObject.Find(item.Key);
			if (gameObject == null)
			{
				continue;
			}
			Animator orAddComponent = gameObject.GetOrAddComponent<Animator>();
			List<string> value = item.Value;
			string text = null;
			string key = null;
			if (value.Count >= 1)
			{
				text = value[0];
			}
			if (value.Count >= 2)
			{
				key = value[1];
			}
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			RuntimeAnimatorController runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("Anim/SceneAction/" + text);
			if (runtimeAnimatorController == null)
			{
				continue;
			}
			orAddComponent.runtimeAnimatorController = runtimeAnimatorController;
			if (!m_PlayerEntity.m_SceneInteractiveState.TryGetValue(key, out var value2))
			{
				continue;
			}
			List<string> list = new List<string>(value);
			if (list.Count > 0)
			{
				list.RemoveAt(0);
			}
			if (list.Count > 0)
			{
				list.RemoveAt(0);
			}
			if (value2 < list.Count)
			{
				string text2 = list[value2];
				if (!string.IsNullOrEmpty(text2) && orAddComponent.HasState(0, Animator.StringToHash(text2)))
				{
					orAddComponent.Play(text2, 0, 0.99f);
					orAddComponent.SetFloat("State", value2);
				}
			}
		}
		stopwatch.Stop();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("InitSceneObjectAnimator cost {0}ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public void HideSavedGameObject()
	{
		StartCoroutine(HideSavedGameObjectCorutione());
	}

	private IEnumerator HideSavedGameObjectCorutione()
	{
		if (m_PlayerEntity == null || MySceneManager.Instance.IsLoading())
		{
			yield return new WaitForFixedUpdate();
		}
		for (int i = 0; i < m_PlayerEntity.m_NeedHideGameObjects.Count; i++)
		{
			GameObject gameObject = GameObject.Find(m_PlayerEntity.m_NeedHideGameObjects[i]);
			if (!(gameObject == null))
			{
				if (gameObject != null && gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
				if (i % 5 == 0)
				{
					yield return new WaitForFixedUpdate();
				}
			}
		}
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator WaitHideObject(float waitTime, GameObject hideObject)
	{
		if (waitTime > 0f)
		{
			yield return new WaitForSeconds(waitTime);
		}
		hideObject.SetActivate(active: false);
	}

	public IEnumerator WaitRemoveObject(float waitTime, long guid)
	{
		if (waitTime > 0f)
		{
			yield return new WaitForSeconds(waitTime);
		}
		Instance.RemoveObject(guid);
	}

	public void FreezeTime()
	{
		if (freezeTimeSeq != null)
		{
			freezeTimeSeq.Kill();
			freezeTimeSeq = null;
		}
		freezeTimeSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => Time.timeScale, delegate(float v)
		{
			Time.timeScale = v;
		}, 0f, 1f));
		PlayerQuest.FreezeTime = true;
		m_IsFreezeTime = true;
		DOTween.useSmoothDeltaTime = true;
		foreach (LocatableController dir in m_DirList)
		{
			NpcController npcController = dir as NpcController;
			if (npcController != null)
			{
				if (npcController.m_AutomatAIScript != null && npcController.m_AutomatAIScript.m_Loaded)
				{
					npcController.m_AutomatAIScript.m_bUpdateable = false;
				}
				if (npcController.m_AutomatChatScript != null && npcController.m_AutomatChatScript.m_Loaded)
				{
					npcController.m_AutomatChatScript.m_bUpdateable = false;
				}
				if (npcController.m_AutomatFightScript != null && npcController.m_AutomatFightScript.m_Loaded)
				{
					npcController.m_AutomatFightScript.m_bUpdateable = false;
				}
				WayPointEventManager.Instance.FreezeTime(npcController.guid);
			}
		}
	}

	public void UnFreezeTime()
	{
		if (freezeTimeSeq != null)
		{
			freezeTimeSeq.Kill();
			freezeTimeSeq = null;
		}
		freezeTimeSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => Time.timeScale, delegate(float v)
		{
			Time.timeScale = v;
		}, 1f, 1f));
		PlayerQuest.FreezeTime = false;
		m_IsFreezeTime = false;
		DOTween.useSmoothDeltaTime = false;
		foreach (LocatableController dir in m_DirList)
		{
			NpcController npcController = dir as NpcController;
			if (npcController != null)
			{
				if (npcController.m_AutomatAIScript != null && npcController.m_AutomatAIScript.m_Loaded)
				{
					npcController.m_AutomatAIScript.m_bUpdateable = true;
				}
				if (npcController.m_AutomatChatScript != null && npcController.m_AutomatChatScript.m_Loaded)
				{
					npcController.m_AutomatChatScript.m_bUpdateable = true;
				}
				if (npcController.m_AutomatFightScript != null && npcController.m_AutomatFightScript.m_Loaded)
				{
					npcController.m_AutomatFightScript.m_bUpdateable = true;
				}
				WayPointEventManager.Instance.UnFreezeTime(npcController.guid);
			}
		}
	}

	public void CheckIsInJuQing()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogError("call check juqing");
		}
		IsInJuQing(isCheck: true);
	}

	private bool IsInJuQing(bool isCheck = false)
	{
		if (isCheck && Debuger.EnableLog)
		{
			Debuger.LogError("start juqing check");
		}
		if (PlayerController.Instance == null)
		{
			return false;
		}
		if (m_IsConditionAnim)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : is condition anim");
			}
			return true;
		}
		if (GameSaving.Instance.isAutoSaving)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : is auto saving");
			}
			return true;
		}
		if (PlayerController.Instance.isEnterHSLJ)
		{
			return false;
		}
		if (!PlayerController.Instance.m_AllowPlayerAction)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : disable player action");
			}
			return true;
		}
		if (!PlayerController.Instance.m_CanCastSpell)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : disable cast spell");
			}
			return true;
		}
		if (PlayerController.Instance.m_bBanMoveByScript)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : ban move by script");
			}
			return true;
		}
		if (PlayerController.Instance != null)
		{
			if (Instance.m_PlayerEntity.m_ItemActionType == ItemActionType.None && !PlayerController.Instance.m_AllowPlayerAction)
			{
				if (isCheck && Debuger.EnableLog)
				{
					Debuger.LogError("juqing check : disable player action---1");
				}
				return true;
			}
			if (PlayerController.Instance.m_bBanMoveByScript)
			{
				if (isCheck && Debuger.EnableLog)
				{
					Debuger.LogError("juqing check : ban move by script---1");
				}
				return true;
			}
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if (npcChatView != null && npcChatView.m_IsJuQing)
		{
			if (isCheck && Debuger.EnableLog)
			{
				Debuger.LogError("juqing check : chat view dont close");
			}
			return true;
		}
		for (int i = 0; i < AutomatScriptManager.Instance.m_AutomatComponentList.Count; i++)
		{
			AutomatScript automatScript = AutomatScriptManager.Instance.m_AutomatComponentList[i];
			if (automatScript.m_ScriptType == AutomatScript.ScriptType.ST_TRIGGER || automatScript.m_ScriptType == AutomatScript.ScriptType.ST_DIALOG || automatScript.m_ScriptType == AutomatScript.ScriptType.ST_CONDITION || automatScript.m_ScriptType == AutomatScript.ScriptType.ST_QUEST || automatScript.m_ScriptType == AutomatScript.ScriptType.ST_NPC_CHAT || automatScript.m_ScriptType == AutomatScript.ScriptType.ST_NPC_INTREACT)
			{
				if (isCheck && Debuger.EnableLog)
				{
					Debuger.LogError($"juqing check : script type{(int)automatScript.m_ScriptType}");
				}
				return true;
			}
		}
		return false;
	}

	private void TuiChuZhanDou()
	{
		TuiChuZhanDouHideNpcIds.Clear();
		if (!(PlayerController.Instance != null) || !PlayerController.Instance.m_IsInCombat)
		{
			return;
		}
		PlayerController.Instance.SetInSightCombat(set: false);
		foreach (LocatableController dir in m_DirList)
		{
			if (!IsPlayer(dir.guid) && !Instance.m_PlayerEntity.m_BuKuaiNpcIds.Contains(dir.guid) && dir is NpcController npcController && (npcController.m_IsInSightCombat || npcController.m_IsInCombat))
			{
				if (npcController.m_AutomatFightScript != null)
				{
					npcController.m_AutomatFightScript.m_bUpdateable = false;
				}
				npcController.m_MeshComponent.SetObjectActive(state: false);
				TuiChuZhanDouHideNpcIds.Add(npcController.guid);
			}
		}
	}

	private void HuiFuZhanDou()
	{
		foreach (long tuiChuZhanDouHideNpcId in TuiChuZhanDouHideNpcIds)
		{
			if (Instance.GetEntity(tuiChuZhanDouHideNpcId) is NpcEntity npcEntity && npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.m_MeshComponent.SetObjectActive(state: true);
				if (npcEntity.m_UnitController.m_AutomatFightScript != null)
				{
					npcEntity.m_UnitController.m_AutomatFightScript.m_bUpdateable = true;
				}
			}
		}
		TuiChuZhanDouHideNpcIds.Clear();
	}

	private void ZhanTingZhanDouJiaoBen()
	{
	}

	public void SetSceneLoadDistance()
	{
		m_IsModSetSceneLoadDistance = true;
		old_loadDistant = AppGame.Instance.loadDistant;
		old_loadDistant256Force = MySceneManager.Instance.loadDistant256Force;
		old_loadRangeBigExtra = MySceneManager.Instance.loadRangeBigExtra;
		AppGame.Instance.loadDistant = true;
		MySceneManager.Instance.loadDistant256Force = true;
		MySceneManager.Instance.loadRangeBigExtra = 2;
	}

	public void UnSetSceneLoadDistance()
	{
		m_IsModSetSceneLoadDistance = false;
		AppGame.Instance.loadDistant = old_loadDistant;
		MySceneManager.Instance.loadDistant256Force = old_loadDistant256Force;
		MySceneManager.Instance.loadRangeBigExtra = old_loadRangeBigExtra;
	}

	public SpawnPointPrototype GetMinDistanceSpawnPointPrototype(Vector3 pos)
	{
		return RandomMinDistanceSpawnPoint(pos);
	}

	public SpawnPointPrototype RandomMinDistanceSpawnPoint(Vector3 pos, int minDistance = 0, int maxDistance = 1000)
	{
		List<SpawnPointPrototype> list = RandomMinDistanceSpawnPointList(pos, minDistance, maxDistance);
		if (list.Count == 0)
		{
			return null;
		}
		int index = new System.Random().Next(0, list.Count);
		return list[index];
	}

	public List<SpawnPointPrototype> RandomMinDistanceSpawnPointList(Vector3 pos, int minDistance = 0, int maxDistance = 1000, Func<SpawnPointPrototype, bool> filter = null)
	{
		float height = 0.9f;
		pos.y = height;
		using (sRandomMinDistanceSpawnPoint.Auto())
		{
			if (_waypointKDTree == null)
			{
				if (m_72000To80000SpawnPointPrototypes.Count == 0)
				{
					m_72000To80000SpawnPointPrototypes = (from e in SpawnPointPrototype.mTemplateList
						where e.Value.id >= 72000 && e.Value.id < 80000 && e.Value.isActive == 1
						select e.Value).ToList();
				}
				_waypointKDTree = new KDTree<SpawnPointPrototype>(m_72000To80000SpawnPointPrototypes, (SpawnPointPrototype p) => new Vector3(p.x, height, p.z));
			}
			_randomWayCachePoint.Clear();
			int num = minDistance + 50;
			List<SpawnPointPrototype> list = _randomWayCachePoint;
			for (; num <= maxDistance; num += 100)
			{
				_waypointKDTree.RadialSearch(pos, num, list);
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					if (Vector3.Distance(pos, new Vector3(list[num2].x, pos.y, list[num2].z)) < (float)minDistance)
					{
						list.RemoveAt(num2);
					}
					else if (filter != null && !filter(list[num2]))
					{
						list.RemoveAt(num2);
					}
				}
				if (list.Count > 0)
				{
					break;
				}
			}
			if (list.Count == 0)
			{
				list = m_72000To80000SpawnPointPrototypes;
			}
			return list;
		}
	}

	public bool CreateEntityByGM(long npcId)
	{
		NpcPrototype infoById = NpcPrototype.GetInfoById(npcId, mbShowLog: false);
		if (infoById.characterlineFlag != 0 && (infoById.characterlineFlag & Instance.GetCharacterLine()) == 0)
		{
			return false;
		}
		if (infoById != null)
		{
			if (infoById.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL)
			{
				Instance.RemoveEntity(npcId);
				EntityFactory.CreateEntity(infoById.id, infoById.id);
				return true;
			}
			if (infoById.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL)
			{
				Instance.RemoveEntity(npcId);
				EntityFactory.CreateEntity(infoById.id, infoById.id);
				return true;
			}
		}
		return false;
	}

	public UnitEntity CreateBuildEntityById(int _prototypeid)
	{
		NpcPrototype infoById = NpcPrototype.GetInfoById(_prototypeid, mbShowLog: false);
		if (infoById.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Build)
		{
			int num = RefreshManager.Instance.g_nGuid++;
			Instance.RemoveEntity(num);
			return EntityFactory.CreateEntity(num, infoById.id);
		}
		return null;
	}

	public void AddBuildEntity(BuildEntity build)
	{
		lock (_dictLock)
		{
			if (!m_BuildEntityDir.ContainsKey(build.guid))
			{
				m_BuildEntityDir.TryAdd(build.guid, build);
			}
		}
	}

	public void LogNpc()
	{
		Dictionary<EntityType, int> dictionary = new Dictionary<EntityType, int>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<long, UnitEntity> item in m_EntityDir)
		{
			if (dictionary.ContainsKey(item.Value.m_EntityType))
			{
				dictionary[item.Value.m_EntityType]++;
			}
			else
			{
				dictionary[item.Value.m_EntityType] = 1;
			}
			if (item.Value is NpcEntity)
			{
				NpcEntity obj = item.Value as NpcEntity;
				if (obj.IsRandomNpc())
				{
					num++;
				}
				if (obj.m_InitComponent)
				{
					num2++;
				}
				if (!obj.isActive)
				{
					num3++;
				}
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("场景中NPC数量统计：");
		}
		foreach (KeyValuePair<EntityType, int> item2 in dictionary)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("场景中NPC数量统计：类型{0} 数量{1}", item2.Key.ToString(), item2.Value);
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("场景中随机NPC数量统计：数量{0}", num);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("场景中已初始化NPC数量统计：数量{0}", num2);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("场景中未激活NPC数量统计：数量{0}", num3);
		}
	}

	public void SetLightShadow(bool enable)
	{
		foreach (TodStruct todStruct in m_TodStructList)
		{
			if (!(todStruct.dirLight == null))
			{
				todStruct.dirLight.shadows = (enable ? LightShadows.Hard : LightShadows.None);
			}
		}
	}

	private void MouseClick(Vector3 delta)
	{
		if (JingMaiEditView.Instance != null && JingMaiEditView.Instance.gameObject.activeSelf && JingMaiEditView.Instance.targetNpcEntity != null && JingMaiEditView.Instance.targetNpcEntity.m_JingMaiEditManager.mbEdit)
		{
			JingMaiEditView.Instance.targetNpcEntity.m_JingMaiEditManager.OnClickTile(delta);
		}
		ray1 = Camera.main.ScreenPointToRay(delta);
		if (m_CreateCube && Physics.Raycast(ray1, out var hitInfo, float.PositiveInfinity, -1))
		{
			Vector3 point = hitInfo.point;
			GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
			obj.transform.position = point;
			obj.name = "tmpcube";
			m_CreateCube = false;
		}
		if (Tools.IsPointerOverUIObject(Input.mousePosition))
		{
			return;
		}
		if (!CinematicManager.Instance.isPlay)
		{
			Ray ray = Camera.main.ScreenPointToRay(delta);
			UnityEngine.Debug.DrawRay(ray.origin, ray.direction);
			int layerMask = 1 << LayerManager.GetLayerCharactor();
			if (Physics.Raycast(ray, out var hitInfo2, float.PositiveInfinity, layerMask))
			{
				if (hitInfo2.collider == null)
				{
					return;
				}
				UnitController componentInParent = hitInfo2.collider.transform.parent.parent.gameObject.GetComponentInParent<UnitController>();
				if (componentInParent != null)
				{
					PlayerController.Instance.m_MarkedTarget = componentInParent.m_Entity.guid;
				}
				if (componentInParent is NpcController && PlayerController.Instance.CanAttack(componentInParent))
				{
					float num = TargetManager.TabSearchRange;
					if (PlayerController.Instance.GetAttackTarget() != 0L)
					{
						num = 15f;
					}
					if ((componentInParent.transform.position - PlayerController.Instance.transform.position).magnitude <= num)
					{
						PlayerController.Instance.SwtichTargetHide(componentInParent);
					}
				}
			}
			if (!AppGame.Instance.m_MobileTest)
			{
				PlayerController.Instance?.RecodeInput(0);
			}
			else if (Instance.useMouse)
			{
				PlayerController.Instance?.RecodeInput(0);
			}
		}
		UILayerStack.FormDecs[] allForm = MainUILayer.Instance.GetAllForm();
		for (int i = 0; i < allForm.Length; i++)
		{
			allForm[i].form.OnClickNotOverGameObject();
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (list.Count == 0 && !IsShouBing())
		{
			ShowOrHideCursor(Tools.HasOtherViewOpen());
		}
	}

	private void MouseDoubleClick(Vector3 delta)
	{
		if (!AppGame.Instance.IsPC && !(PlayerController.Instance == null))
		{
			PlayerController.Instance.SetCameraFollow(revertDistance: false);
		}
	}

	public bool IsEnabledMainShouBing()
	{
		if (m_PlayerInputAction != null && IsShouBingMode && m_PlayerInputAction.Main.enabled)
		{
			return !IsShouBingMainUIMouseShow;
		}
		return false;
	}
}
