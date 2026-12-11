using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using AntiAddiction.StandAlone;
using Cinemachine;
using Excalibur;
using LitJson;
using ModSpace;
using Steamworks;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using rail;

public class AppGame : MonoBehaviour
{
	[Serializable]
	public struct IphoneXAdaptInfo
	{
		public enum AdaptType
		{
			Left,
			Right,
			Other
		}

		[SerializeField]
		public GameObject go;

		[SerializeField]
		public AdaptType type;

		[SerializeField]
		public Vector3 offset;

		[NonSerialized]
		public Vector3 oriPos;

		[NonSerialized]
		public Vector3 adaptPos;
	}

	private static AppGame _instance;

	public static bool IsIOSTiShen = false;

	public GameObject _ObjectRoot;

	public GameObject _RTTObjectRoot;

	public GameObject _SfxRoot;

	public GameObject _UiCamera;

	public GameObject _FormRoot;

	public GameObject _GridMapRoot;

	public bool IsPC;

	public bool CheckUpgrade;

	public float bgVolumePct = 1f;

	public long AcceptQuestId;

	public float m_FPS;

	public bool m_ShowFPS;

	public int MAXID;

	public long MINID;

	public bool EditAssetMode;

	public bool Editjianxia4;

	public bool mbTestBattle;

	public int printAnimId = -1;

	public bool mbLoadLoginScene;

	public UnityEngine.Color[] m_QualityColor;

	public bool showBattleLog;

	public int dbVersion = 1;

	public string dbVersionFilePath = "";

	public int serverDBVersion;

	public int serverGameVersion;

	public int dlcTestVersion;

	public int m_bfcm;

	public string newappurl = "";

	public bool debugOptiPanel;

	public bool m_UIGammaCorrect = true;

	public int m_QuickLoadEditor;

	[Header("经脉显示名字：")]
	public bool mbShouJingMaiName;

	[Header("各类点击声音")]
	public List<string> clickSountList = new List<string>();

	public bool mbRandomNpc;

	public bool mbPauseXiuXianAndPaoPao;

	public int growEventFinishTime;

	public bool DragPos;

	public bool hidenpc;

	public bool hidescene;

	public bool optimizeNpcBackHide = true;

	public bool optimizeNpcFarHide = true;

	public bool optimizeNpcUpdateInternal = true;

	public bool optimizeNpcCull = true;

	public bool optimizeCullScene = true;

	public bool optimizeShadow = true;

	public bool optimizeWater = true;

	[HideInInspector]
	public int m_LoadExtend = 1;

	public bool _loadDistant = true;

	public int distantDis = 4;

	public int quickTestMode = -1;

	public bool fullVersion;

	public List<long> m_AchievementList = new List<long>();

	public bool showRightTip = true;

	public string[] faceDataList;

	public string[] faceDataListBeiZhu;

	public bool showHeadIcon;

	public bool autoTalk;

	public bool shoubingViewReverse_lr;

	public bool shoubingViewReverse_ud;

	public bool openBgm = true;

	public int isJingjianghu;

	[Header("服务器地址")]
	public string m_ServerUrl;

	[Header("移动端")]
	public bool m_YiDongDuan;

	[Header("开启 WeGameSDK")]
	public bool m_IsWegame;

	[Header("开启 SteamSDK")]
	public bool m_IsSteamTest;

	[Header("开启TapTap SDK")]
	public bool m_IsTapTap;

	[Header("开启联想平台")]
	public bool m_IsLenovoLegionZoneGame;

	[Header("小黑盒")]
	public bool m_IsHey;

	[Header("使用新的登录动画")]
	public bool m_UseNewLoginTML;

	[Header("使用新新的登录动画")]
	public bool m_UseNewNewLoginTML;

	[Header("使用新新的初始化角色界面")]
	public bool m_UseNewInstantiateViewNewNew;

	[Header("使用新的解密界面")]
	public bool m_UseNewJieMiQuestViewNew;

	[Space(20f)]
	[Header("测试 Start")]
	public bool debug;

	[Header("自动对话测试标记")]
	public bool m_AutoTalkTest;

	[Header("移动端标记")]
	public bool m_MobileTest;

	[Header("测试身份线")]
	public bool OpenLine;

	public bool m_CameraLockSystem = true;

	public float percentValue = 90f;

	public bool m_SkipLoginTML;

	public Vector4 m_BlurTest;

	public bool m_LoadDBUseTask;

	public float TimeScale = -1f;

	public bool skipQingGongCheck;

	public bool skipShangChengCheck;

	[Header("牢笼F交互距离测试开启")]
	public bool m_JailTest;

	[Header("牢笼F交互距离测试范围")]
	public float m_JailFDis = 1f;

	[Header("测试 不执行的脚本")]
	public List<long> m_NoLoadScripts;

	[Header("测试 npc快速对话")]
	public bool m_QuickChat;

	[Header("测试 是否显示编辑模式：")]
	public bool showEditorMode;

	public EditorType editorType;

	[Header("测试 是否显示地图区域")]
	public bool showMapAreaMesh;

	public Transform mapAreaMesh;

	[Header("测试 是否显示封建迷信")]
	public bool showFengJianMiXin;

	[Header("测试 是否跳过争夺擂日期校验")]
	public bool skipZhengDuoLeiCheck;

	[Header("测试 是否跳过拍卖行日期校验")]
	public bool skipPaiMaiHangCheck;

	[Header("测试 是否跳过任务时限校验")]
	public bool skipQuestTimeCheck;

	[Header("测试 显示地图spawnpoint")]
	public bool mapShowSpawnpoint;

	[Header("配置已经打开的身份线")]
	public int openedCharacterLine = 1;

	[Header("强行测试数据标志")]
	public int forceOpenedLineTest;

	[Header("强行重写读档的版本号")]
	public int forceRewriteSaveFileVersion;

	public bool mapShowWaypoint;

	public Vector2 m_MapShowSpawnPointId;

	[Header("测试 骑马")]
	public bool testMa;

	public bool mbCreateFloyd;

	public GUIStyle labelStyle;

	private static GUIStyle s_VersionStyle;

	[Header("测试，需要打印或者断点的角色id:")]
	public int testRoleId;

	[Header("直接进入存档")]
	public bool m_QuickLoadSave;

	public int m_QuickLoadSaveIndex;

	public bool m_ScreenShot;

	[Header("测试，是否显示背包图鉴")]
	public bool bShowIllustratedHandbook = true;

	[Header("使用旧主界面")]
	public bool useOldMainView = true;

	[HideInInspector]
	public bool m_bNewGameLoad;

	[HideInInspector]
	public bool Is3DCamera = true;

	[HideInInspector]
	public float realDeltaTime;

	private bool __LockCameraView;

	[HideInInspector]
	public bool use2dHPBar;

	public GameSaving.GAME_DIFF m_GAME_DIFF = GameSaving.GAME_DIFF.GD_WULINXINXIU;

	[HideInInspector]
	public int graphicsMemorySize;

	[HideInInspector]
	public GRAPHICMEMORY_LEVEL graphicsMemoryLevel = GRAPHICMEMORY_LEVEL.GML_2;

	[HideInInspector]
	public GameSaving.PIC_QUALITY m_DefaultConstPic;

	[HideInInspector]
	public GameSaving.PIX_VALUE max_res = GameSaving.PIX_VALUE.PV_3840X2160;

	[HideInInspector]
	public bool m_LoadSceneFinished;

	[HideInInspector]
	private static float updateIphoneXInterval = 0f;

	[HideInInspector]
	public bool m_CanOpenLoadMoreMap;

	[HideInInspector]
	public bool m_bInitedGame;

	private DebugShow debugShow;

	private int initWidth;

	private int initHeight;

	private int antiResultCode = -1;

	private int antiResultType = -1;

	private float preTime;

	private static int loginMapId = 998;

	private float m_LastUpdateShowTime;

	private float m_UpdateShowDeltaTime = 0.3f;

	private int m_FrameUpdate;

	private static int mainThreadId;

	public bool useOldShop;

	private string platformOpenId = "None";

	private bool m_UseNewJingMaiSystem;

	private bool m_checkDLC;

	public bool useNew;

	[Header("随机生成用户云存档ID")]
	public bool randomCloudUserID;

	[Header("开启新拍卖行")]
	public bool UseNewAuctionHouse;

	[HideInInspector]
	public List<SweetPotato.AttriType> zhenShiJiangHuHideAttriType = new List<SweetPotato.AttriType>
	{
		SweetPotato.AttriType.YuanQi,
		SweetPotato.AttriType.JingShen,
		SweetPotato.AttriType.ZhuanZhu
	};

	private string logFilePath;

	public bool m_isShowGM;

	private byte[] playerLogBytes;

	[HideInInspector]
	public float m_CinemachineCoreTimeScale = 1f;

	private int m_SendCount = 1;

	[HideInInspector]
	public bool stripCharacterLineData;

	private GameSaving.GAME_TYPE m_CurGameType = GameSaving.GAME_TYPE.GT_ZHENSHI;

	private Action callback_RefreshBuyedAssets;

	private Action callback_BuyProduct;

	private Action callback_RefreshAllPurchasableProducts;

	private Action callback_AsyncCheckAllDlcsStateReady;

	private int saveClickCount;

	private float enableSaveTimer;

	private string IP;

	public static AppGame Instance => _instance;

	public bool loadDistant
	{
		get
		{
			if (m_LoadExtend <= 0)
			{
				return false;
			}
			return _loadDistant;
		}
		set
		{
			if (_loadDistant != value)
			{
				if (value)
				{
					_loadDistant = value;
				}
				else if ((bool)MySceneManager.Instance)
				{
					MySceneManager.Instance.m_UnoadDistantFlag = true;
				}
			}
		}
	}

	public bool m_OpenLine => false;

	public bool m_CheckDlc => true;

	[HideInInspector]
	public bool m_LockCameraView
	{
		get
		{
			if (m_MobileTest)
			{
				return false;
			}
			return __LockCameraView;
		}
		set
		{
			if (__LockCameraView != value)
			{
				__LockCameraView = value;
			}
		}
	}

	[HideInInspector]
	public Camera uiCamera => _UiCamera.GetComponent<Camera>();

	public bool CheckDLC => m_checkDLC;

	public bool UseNewJingMaiSystem
	{
		get
		{
			return m_UseNewJingMaiSystem;
		}
		set
		{
			m_UseNewJingMaiSystem = value;
		}
	}

	public bool DisableEscOnChat { get; set; }

	public static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == mainThreadId;

	public GameSaving.GAME_TYPE CurGameType
	{
		get
		{
			return m_CurGameType;
		}
		set
		{
			m_CurGameType = value;
		}
	}

	public bool IsZhenShiJiangHu => CurGameType == GameSaving.GAME_TYPE.GT_ZHENSHI;

	public bool IsXiaNeJianHu => CurGameType == GameSaving.GAME_TYPE.GT_XIANE;

	public bool IsDangMoJiangHu => CurGameType == GameSaving.GAME_TYPE.GT_DANGMO;

	public bool IsQuitingGame { get; set; }
	private bool m_ExitSaveRequested;

	[DllImport("user32.dll")]
	public static extern int SetCursorPos(int x, int y);

	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out Point pos);

	public void SetCursorPosDefault(int x, int y)
	{
		SetCursorPos(x, y);
	}

	public static Vector2 GetCursorPos()
	{
		Vector2 zero = Vector2.zero;
		GetCursorPos(out var pos);
		zero.x = pos.X;
		zero.y = pos.Y;
		return zero;
	}

	public static bool IsLowMemoryIphone()
	{
		return false;
	}

	public static Vector2 WorldToScreenPoint(Vector3 worldPoint)
	{
		return RectTransformUtility.WorldToScreenPoint(Instance.m_UIGammaCorrect ? Instance.uiCamera : null, worldPoint);
	}

	public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, out Vector2 localPoint)
	{
		Camera cam = (Instance.m_UIGammaCorrect ? Instance.uiCamera : null);
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, cam, out localPoint);
	}

	private static void DestroySprite(Sprite sprite)
	{
	}

	private void TextureRebuilt(UnityEngine.Font font)
	{
		UnityEngine.Debug.Log("Font TextureRebuilt: " + font.name);
	}

	private UnityEngine.Font LoadFont()
	{
		UnityEngine.Debug.Log("Font LoadFont Error");
		if (TMP_Settings.defaultFontAsset != null)
		{
			return TMP_Settings.defaultFontAsset.sourceFontFile;
		}
		return null;
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		string contents = $"{DateTime.Now}: {logString}\n{stackTrace}\n";
		File.AppendAllText(logFilePath, contents);
	}

	private void Awake()
	{
		UnityEngine.Debug.Log("AppGame Awake");
		Debuger.DiagFormat("AppGame Awake realtime={0}s frame={1}", Time.realtimeSinceStartup, Time.frameCount);
		if (m_IsLenovoLegionZoneGame)
		{
			base.gameObject.AddComponent<LegionZoneGameSDK>();
		}
		else if (m_IsHey)
		{
			base.gameObject.AddComponent<HeyboxUnityClient>();
		}
		SuperTextMesh.LoadFont = LoadFont;
		UnityEngine.Font.textureRebuilt += TextureRebuilt;
		UnityEngine.UI.Image.SpriteManagerCallBack = DestroySprite;
		mainThreadId = Thread.CurrentThread.ManagedThreadId;
		base.gameObject.GetOrAddComponent<ResourceManager>();
		if (m_IsSteamTest || m_IsWegame || m_IsTapTap)
		{
			mbTestBattle = false;
			m_bfcm = 0;
			m_UseNewNewLoginTML = true;
			m_UseNewInstantiateViewNewNew = true;
			m_UseNewJieMiQuestViewNew = true;
			m_AutoTalkTest = true;
			m_CameraLockSystem = true;
		}
		GameSaving.InitLocalFileCheck();
		if (Debuger.EnableLog)
		{
			Debuger.Log("Display.main.renderingWidth:" + Display.main.renderingWidth);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Display.main.renderingHeight:" + Display.main.renderingHeight);
		}
		if (Screen.resolutions != null && Screen.resolutions.Length != 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("Screen.resolutions[0].width:" + Screen.resolutions[0].width);
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("Screen.resolutions[0].height:" + Screen.resolutions[0].height);
			}
		}
		Debuger.Log("00000:" + Screen.currentResolution.width);
		Debuger.Log("11111:" + Screen.currentResolution.height);
		Debuger.Log("Application Version:" + Application.version);
		Debuger.Log("Application ProductName:" + Application.productName);
		Debuger.Log("Application CompanyName:" + Application.companyName);
		Debuger.Log("Platform PC :" + IsPC);
		CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
		m_CanOpenLoadMoreMap = SweetPotato.Tools.GetCanOpenLoadMoreMapByDevice();
		m_DefaultConstPic = SweetPotato.Tools.GetPictureQualityByDevice();
		if (m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_ULTRA)
		{
			QualitySettings.SetQualityLevel(5, applyExpensiveChanges: true);
		}
		else
		{
			QualitySettings.SetQualityLevel(4, applyExpensiveChanges: true);
		}
		Application.logMessageReceived += ErrorLogReceived;
		graphicsMemorySize = SystemInfo.graphicsMemorySize;
		string path = GameSaving.GetSavePath() + "config.txt";
		SweetPotato.Tools.GetGraphicDeviceName();
		QualitySettings.streamingMipmapsActive = true;
		Texture.streamingTextureDiscardUnusedMips = true;
		QualitySettings.streamingMipmapsMemoryBudget = 3072f;
		graphicsMemoryLevel = GRAPHICMEMORY_LEVEL.GML_0;
		optimizeCullScene = true;
		try
		{
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				if (array.Length >= 1 && int.TryParse(array[0], out var result) && result != 0)
				{
					graphicsMemorySize = result;
				}
				if (array.Length >= 3)
				{
					string s = array[1];
					string s2 = array[2];
					if (int.TryParse(s, out var result2) && int.TryParse(s2, out var result3) && result3 != 0)
					{
						QualitySettings.streamingMipmapsActive = result2 == 1;
						QualitySettings.streamingMipmapsMemoryBudget = result3;
					}
				}
				if (array.Length >= 4 && int.TryParse(array[3], out var result4))
				{
					optimizeCullScene = result4 == 1;
				}
				if (array.Length >= 5 && int.TryParse(array[3], out var result5) && result5 > 0)
				{
					QualitySettings.SetQualityLevel(result5, applyExpensiveChanges: true);
				}
			}
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("open config error:" + ex.Message);
			}
		}
		InitSetting();
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (Debuger.EnableLog)
		{
			Debuger.Log("qualityLevel:" + qualityLevel);
		}
		if (_instance != null)
		{
			UnityEngine.Object.DestroyImmediate(_instance.gameObject);
		}
		_instance = this;
		if (m_UIGammaCorrect)
		{
			Shader.EnableKeyword("GAMMA_CORRECT");
		}
		else
		{
			Shader.DisableKeyword("GAMMA_CORRECT");
			_UiCamera.GetComponent<Camera>().enabled = false;
			_UiCamera.GetComponent<HDCameraUI>().enabled = false;
		}
		optimizeNpcBackHide = true;
		optimizeNpcFarHide = true;
		optimizeNpcUpdateInternal = true;
		optimizeNpcCull = true;
		optimizeShadow = true;
		if (m_IsWegame)
		{
			InitWeGameManager();
		}
		if (m_IsTapTap)
		{
			base.gameObject.AddComponent<JHTapSDK>();
		}
		UseNewAuctionHouse = true;
	}

	private void ErrorLogReceived(string condition, string stacktrace, LogType type)
	{
		try
		{
			if (type == LogType.Exception)
			{
				UploadFile.SendClientErrorInfo($"ErrorLogReceived gameVersion:{SweetPotato.Tools.gameVersion};condition:{condition};stacktrace:{stacktrace}");
			}
		}
		catch (Exception)
		{
		}
	}

	public void SetUpscalingFilterFsr(bool useFsr)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("SetAntiAliasingFsr 未执行：非URP管线");
		}
	}

	public void SetAntiAliasingFxaa(int fxaa)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("SetAntiAliasing 当前渲染管线非 URP，未执行。");
		}
	}

	private void InitSetting()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("QualitySettings.streamingMipmapsMemoryBudget:" + QualitySettings.streamingMipmapsMemoryBudget);
		}
		if (graphicsMemoryLevel == GRAPHICMEMORY_LEVEL.GML_0)
		{
			QualitySettings.masterTextureLimit = 0;
		}
		else if (graphicsMemoryLevel == GRAPHICMEMORY_LEVEL.GML_1)
		{
			QualitySettings.masterTextureLimit = 1;
		}
		else if (graphicsMemoryLevel == GRAPHICMEMORY_LEVEL.GML_2)
		{
			QualitySettings.masterTextureLimit = 1;
		}
		else
		{
			QualitySettings.masterTextureLimit = 2;
		}
		if (GameSaving.Instance.m_PictureQuality == GameSaving.PIC_QUALITY.PQ_LOW || graphicsMemoryLevel == GRAPHICMEMORY_LEVEL.GML_3)
		{
			loadDistant = false;
		}
		DynamicResolutionHandler.SetDynamicResScaler(GetDynamicResolutionScalePCT, DynamicResScalePolicyType.ReturnsPercentage);
		m_DefaultConstPic = SweetPotato.Tools.GetPictureQualityByDevice();
		SetScreenPercent();
		SetUpscalingFilterFsr(GameSaving.Instance.atliasing != 0);
		SetAntiAliasingFxaa(GameSaving.Instance.fxaa);
	}

	public void SetScreenPercent()
	{
	}

	private IEnumerator StartScreenShot()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(2);
		while (!asyncOperation.isDone)
		{
			yield return null;
		}
		GameObject.Find("water").SetActive(value: false);
		Camera.main.gameObject.AddComponent<CinemachineBrain>();
		FormManager.InitPoolForm();
		_FormRoot.gameObject.GetOrAddComponent<FormManager>();
		MainUILayer.Instance.PushForm("FaceSetView");
	}

	private void Start()
	{
		Singleton<WorksShopManager>.Instance.Init();
		PlayerLogFileCheck();
		if (m_ScreenShot)
		{
			StartCoroutine(StartScreenShot());
		}
		else
		{
			StartGame();
		}
	}

	private void StartGame()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		base.gameObject.GetOrAddComponent<ResourceManager>();
		ResourceManager.Instance.PreLoadAssetBundle();
		Debuger.DiagFormat("PreLoadAssetBundle cost {0}ms", stopwatch.ElapsedMilliseconds);
		SceneManager.sceneLoaded += LoadFinishedScene;
		FormManager.InitPoolForm();
		Debuger.DiagFormat("InitPoolForm cost {0}ms", stopwatch.ElapsedMilliseconds);
		GetNewAppUrl();
		BeginGame();
		stopwatch.Stop();
		Debuger.DiagFormat("AppGame Start cost {0} ms", stopwatch.ElapsedMilliseconds);
	}

	private static bool SceneSingle(GameObject obj)
	{
		_ = obj.GetComponent<Camera>() != null;
		return false;
	}

	private void LoadFinishedScene(Scene scene, LoadSceneMode mode)
	{
		if (mode == LoadSceneMode.Additive)
		{
			return;
		}
		SweetPotato.Tools.TraverseAllGameObjects(scene, SceneSingle);
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			GameObject gameobjectByName = SweetPotato.Tools.GetGameobjectByName(rootGameObjects[i].transform, "Prefab_mountain_background_02 (12)");
			if (gameobjectByName != null)
			{
				gameobjectByName.gameObject.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
		if (m_ScreenShot)
		{
			return;
		}
		if (TimeScale != -1f)
		{
			Time.timeScale = TimeScale;
		}
		if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond += Time.deltaTime;
			WorldManager.Instance.m_PlayerEntity.m_GameRealTime += Time.unscaledDeltaTime;
		}
		realDeltaTime = Time.realtimeSinceStartup - preTime;
		preTime = Time.realtimeSinceStartup;
		m_FrameUpdate++;
		if (Time.realtimeSinceStartup - m_LastUpdateShowTime >= m_UpdateShowDeltaTime)
		{
			m_FPS = (float)m_FrameUpdate / (Time.realtimeSinceStartup - m_LastUpdateShowTime);
			m_FrameUpdate = 0;
			m_LastUpdateShowTime = Time.realtimeSinceStartup;
		}
		FormManager.Instance?.UpdateDelete();
		MPEventManager.Instance?.ManagerUpdate();
		if (Time.realtimeSinceStartup > (float)(m_SendCount * 200))
		{
			if (FPSDisplayPlayer.Instance != null)
			{
				UploadFile.UploadUserDeviceInfo(FPSDisplayPlayer.Instance.deviceInfo, FPSDisplayPlayer.Instance.fpstext);
			}
			m_SendCount++;
		}
		CinemachineCore.CurrentTimeOverride += Time.deltaTime * m_CinemachineCoreTimeScale;
		AnimationComponent.UpdateAssetObjectRef();
	}

	private void PlayerLogFileCheck()
	{
		string path = Path.Combine(Application.persistentDataPath, "Player-prev.log");
		if (File.Exists(path))
		{
			string text = File.ReadAllText(path);
			if (text.IndexOf("Crash!") != -1 || text.IndexOf("crash!") != -1)
			{
				playerLogBytes = File.ReadAllBytes(path);
				UploadFile.UploadPlayerLogFile(playerLogBytes);
			}
		}
	}

	public void CheckDlc()
	{
		if (m_IsWegame && RailManager.Initialized)
		{
			CheckWegameDlc();
		}
		else if (m_IsSteamTest)
		{
			CheckStreamDlc();
		}
		else if (m_IsHey)
		{
			CheckHeyDlc();
		}
		CheckFreeDlc();
		if (m_IsTapTap)
		{
			Instance.StartCoroutine(StartCheckTapTapDlc());
		}
		m_checkDLC = true;
	}

	private IEnumerator StartCheckTapTapDlc()
	{
		while (!JHTapSDK.Instance.IsInitialized || !JHTapSDK.Instance.IsLogin)
		{
			yield return null;
		}
		JHTapSDK.Instance.QueryDLCStatus(DLC_Prototype_Mobile.mDlcNameList.ToArray());
		while (!JHTapSDK.Instance.IsDlcCheckFinish)
		{
			yield return null;
		}
		CheckTapTapDlc();
	}

	private void CheckTapTapDlc()
	{
		ItemStorage itemStorage = null;
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_itemStorage != null)
		{
			itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		}
		foreach (KeyValuePair<int, DLC_Prototype_Mobile> mTemplate in DLC_Prototype_Mobile.mTemplateList)
		{
			if (mTemplate.Value.dlctype != 4 || (!JHTapSDK.Instance.HasDlc(mTemplate.Value.dlcId) && mTemplate.Value.unlock != 1))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(mTemplate.Value.itemids))
			{
				string[] array = mTemplate.Value.itemids.Split("&");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						UploadFile.m_ActivatedItemIdsFromDlc[result] = result2;
						if (itemStorage != null && ItemPrototype.GetItemPrototype(result) != null && itemStorage.GetItemCount(result) == 0)
						{
							itemStorage.CreateAndAddByItemId(result, result2, mbPopMsgBox: false);
						}
					}
				}
			}
			GameSaving.Instance.dlcCheckJiShu[mTemplate.Key] = 0;
		}
	}

	private void CheckWegameDlc()
	{
		foreach (KeyValuePair<int, DLC_Prototype> mTemplate in DLC_Prototype.mTemplateList)
		{
			if (mTemplate.Value.dlctype != 0)
			{
				continue;
			}
			bool flag = WeGame_IsOwnedDlc(int.Parse(mTemplate.Value.dlcId));
			WeGame_IsDlcInstalled(int.Parse(mTemplate.Value.dlcId));
			flag = flag || mTemplate.Value.unlock == 1;
			if (Debuger.EnableLog)
			{
				Debuger.Log(mTemplate.Value.dlcId + " hasdlc " + flag);
			}
			if (!flag)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(mTemplate.Value.itemids))
			{
				string[] array = mTemplate.Value.itemids.Split("&");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						UploadFile.m_ActivatedItemIdsFromDlc[result] = result2;
					}
				}
			}
			GameSaving.Instance.dlcCheckJiShu[mTemplate.Key] = 0;
		}
	}

	private void CheckStreamDlc()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		platformOpenId = SteamUser.GetSteamID().m_SteamID.ToString();
		SteamApps.GetDLCCount();
		foreach (KeyValuePair<int, DLC_Prototype> mTemplate in DLC_Prototype.mTemplateList)
		{
			if (mTemplate.Value.dlctype != 1 || (!SteamApps.BIsDlcInstalled((AppId_t)uint.Parse(mTemplate.Value.dlcId)) && mTemplate.Value.unlock != 1))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(mTemplate.Value.itemids))
			{
				string[] array = mTemplate.Value.itemids.Split("&");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						UploadFile.m_ActivatedItemIdsFromDlc[result] = result2;
					}
				}
			}
			GameSaving.Instance.dlcCheckJiShu[mTemplate.Key] = 0;
		}
	}

	private void CheckHeyDlc()
	{
		foreach (KeyValuePair<int, DLC_Prototype> mTemplate in DLC_Prototype.mTemplateList)
		{
			if (mTemplate.Value.dlctype != 8 || (0 == 0 && mTemplate.Value.unlock != 1))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(mTemplate.Value.itemids))
			{
				string[] array = mTemplate.Value.itemids.Split("&");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						UploadFile.m_ActivatedItemIdsFromDlc[result] = result2;
					}
				}
			}
			GameSaving.Instance.dlcCheckJiShu[mTemplate.Key] = 0;
		}
	}

	private void CheckFreeDlc()
	{
		if (Instance.m_MobileTest)
		{
			foreach (KeyValuePair<int, DLC_Prototype_Mobile> mTemplate in DLC_Prototype_Mobile.mTemplateList)
			{
				if (mTemplate.Value.dlctype == 3 && (false || mTemplate.Value.unlock == 1) && !string.IsNullOrEmpty(mTemplate.Value.itemids))
				{
					string[] array = mTemplate.Value.itemids.Split("&");
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split("|");
						if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
						{
							UploadFile.m_ActivatedItemIdsFromDlc[result] = result2;
						}
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<int, DLC_Prototype> mTemplate2 in DLC_Prototype.mTemplateList)
		{
			if (mTemplate2.Value.dlctype != 2 || (0 == 0 && mTemplate2.Value.unlock != 1) || string.IsNullOrEmpty(mTemplate2.Value.itemids))
			{
				continue;
			}
			string[] array = mTemplate2.Value.itemids.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split("|");
				if (array3.Length >= 2 && int.TryParse(array3[0], out var result3) && int.TryParse(array3[1], out var result4))
				{
					UploadFile.m_ActivatedItemIdsFromDlc[result3] = result4;
				}
			}
		}
	}

	private void OnDestroy()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	public void OnGUI()
	{
		if (m_ShowFPS)
		{
			labelStyle.normal.textColor = UnityEngine.Color.red;
			labelStyle.fontSize = 30;
			bool flag = false;
			bool flag2 = true;
			float num = 1f;
			float num2 = 0f;
			float num3 = 0f;
			if (Profiler.supported)
			{
				num2 = (float)Profiler.GetTotalAllocatedMemoryLong() / 1048576f;
				num3 = (float)Profiler.GetTotalReservedMemoryLong() / 1048576f;
			}
			string text = "fps:" + m_FPS + " SRP " + flag + " OM " + flag2 + " MU " + num2.ToString("F2") + " MR " + num3.ToString("F2") + " SC " + num;
			GUI.Label(new Rect(330f, 50f, 200f, 40f), text, labelStyle);
		}
		if (s_VersionStyle == null)
		{
			s_VersionStyle = new GUIStyle(GUI.skin.label);
			s_VersionStyle.fontSize = 16;
			s_VersionStyle.normal.textColor = new UnityEngine.Color(1f, 1f, 1f, 0.8f);
		}
		GUI.Label(new Rect(12f, (float)Screen.height - 26f, 260f, 22f), CustomVersion.Text, s_VersionStyle);
	}

	public void LoadFinishedData(bool isNewGame)
	{
		Singleton<NpcBubbleChatRegulator>.Instance.InitBubbleDataOnGameStart();
		ItemPrototype.InitRandomItems();
		ItemPrototype.InitJingYuZhuXuanZeItems();
		JingMai_graph.InitGraphNodes();
		JingJie_graph.InitGraphNodes();
		SweetPotato.MiJi_graph.InitGraphNodes();
		LianZhao_graph.InitGraphNodes();
		QingGong_graph.InitGraphNodes();
		NpcSpellDynamic.Init();
		MenPai.GetMenPaiTargets();
		Singleton<MenPaiManager>.Instance?.Init(isNewGame);
		RelationShipManager.Instance.InitNpcTendency();
		Loot_items.CheckGroup();
	}

	public void InitGame()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("InitGame start");
		}
		TestManagedHeap.printMemory();
		if (!m_bInitedGame)
		{
			_ = Time.realtimeSinceStartup;
			stripCharacterLineData = false;
			Singleton<SweetPotato.DataMgr>.Instance.InitCSV2();
			Singleton<LocalMgr>.Instance.LoadDB();
			LocalStringArray.Init();
			InitPhysic();
			InitGameRoot();
			InitManager();
			Application.targetFrameRate = -1;
			string deviceModel = SystemInfo.deviceModel;
			if (Debuger.EnableLog)
			{
				Debuger.Log("deviceType:" + deviceModel);
			}
			string savePath = GameSaving.GetSavePath();
			if (!Directory.Exists(savePath))
			{
				Directory.CreateDirectory(savePath);
			}
			string localPath = GameSaving.GetLocalPath();
			if (!Directory.Exists(localPath))
			{
				Directory.CreateDirectory(localPath);
			}
			initWidth = Screen.width;
			initHeight = Screen.height;
			GameSaving.Instance.ReadLocalFile();
			Instance.use2dHPBar = GameSaving.Instance.open2DHPBar;
			InitSetting();
			m_bInitedGame = true;
			if (Debuger.EnableLog)
			{
				Debuger.Log("InitGame end");
			}
			TestManagedHeap.printMemory();
		}
	}

	public void BeginGame(bool reinitcsv = false)
	{
		float diagT0 = Time.realtimeSinceStartup;
		SaveAutoSlotBeforeLeaving();
		Debuger.DiagFormat("BeginGame SaveAutoSlot cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
		Time.timeScale = 1f;
		if (m_bInitedGame && !reinitcsv)
		{
			GameSaving.Instance.ClearData();
			if (WorldManager.Instance.m_PlayerEntity != null)
			{
				WorldManager.Instance.m_PlayerEntity.OnDestroy();
				WorldManager.Instance.m_PlayerEntity = null;
			}
			WorldManager.Instance.DeleteAllGameObject();
			m_LastUpdateShowTime = Time.realtimeSinceStartup;
			GraphEnter();
		}
		else
		{
			if (CheckUpgrade)
			{
				GetLocalDBVersionAndFilepath();
			}
			base.gameObject.GetOrAddComponent<WorldManager>();
			base.gameObject.GetOrAddComponent<RandomNpcManager>();
			Debuger.DiagFormat("BeginGame RandomNpc cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
			base.gameObject.GetOrAddComponent<WayPointEventManager>();
			base.gameObject.GetOrAddComponent<GrowManager>();
			Debuger.DiagFormat("BeginGame Floyd cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
			base.gameObject.GetOrAddComponent<MySceneManager>();
			base.gameObject.GetOrAddComponent<RefreshManager>();
			base.gameObject.GetOrAddComponent<RelationShipManager>();
			base.gameObject.GetOrAddComponent<AutomatScriptManager>();
			Debuger.DiagFormat("BeginGame Automat cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
			_FormRoot.gameObject.GetOrAddComponent<FormManager>();
			base.gameObject.GetOrAddComponent<TimelineManager>();
			base.gameObject.GetOrAddComponent<VersionChangeManager>();
			base.gameObject.GetOrAddComponent<XunWenManager>();
			if (MoveComponent.USECUSTOMNAVMESH)
			{
				base.gameObject.GetOrAddComponent<NavMeshMgr>();
			}
		}
		Debuger.DiagFormat("BeginGame AddManagers cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
		if (m_UseNewNewLoginTML)
		{
			WorldManager.Instance.m_bEnteredMap = true;
			MySceneManager.Instance.loadRangeBigExtra = 1;
		}
		else
		{
			WorldManager.Instance.m_bEnteredMap = false;
		}
		if (!mbCreateFloyd)
		{
			Debuger.DiagFormat("BeginGame preLoadScene cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
			if (Instance.quickTestMode > -1)
			{
				GameSaving.Instance.Load(GameSaving.GetSavePath() + "savefile" + Instance.quickTestMode);
			}
			else
			{
				WorldManager.Instance.LoadScene(loginMapId);
			}
		}
	}

	public float GetDynamicResolutionScalePCT()
	{
		return percentValue;
	}

	public void AddDebugShow()
	{
		if (debugShow == null)
		{
			debugShow = base.gameObject.AddComponent<DebugShow>();
		}
	}

	public void GetNewAppUrl()
	{
		string url = UploadFile.serverurl + "/getnewappurl";
		WWWForm wForm = new WWWForm();
		StartCoroutine(SendGetNewAppUrl(url, wForm));
	}

	public void onAntiAddictionHandler(int resultCode, string msg)
	{
		antiResultCode = resultCode;
		if (Debuger.EnableLog)
		{
			Debuger.Log("onAntiAddictionHandler" + resultCode + " msg = " + msg);
		}
		if (resultCode == 1040)
		{
			AntiAddiction.StandAlone.AntiAddiction.getUserType();
			antiResultType = resultCode;
		}
	}

	public void CheckTapAnti()
	{
		if (antiResultCode != -1)
		{
			if (antiResultCode == 1030)
			{
				(MainUILayer.Instance.PushForm("SignView") as SignView).SetUnabelToPlay("用户在线时长到达防沉迷限制!");
			}
			else if (antiResultCode == 1050)
			{
				(MainUILayer.Instance.PushForm("SignView") as SignView).SetUnabelToPlay("用户游戏时间进入防沉迷宵禁时间段!");
			}
			antiResultCode = -1;
		}
	}

	public Camera InitRenderCamera()
	{
		Camera camera = new GameObject("3DObjectRenderCamera").AddComponent<Camera>();
		camera.clearFlags = CameraClearFlags.Color;
		camera.cullingMask = 65536;
		camera.transform.SetParent(base.transform);
		return camera;
	}

	public IEnumerator SendGetNewAppUrl(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("get new app url failed:" + postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("hasnewapp"))
			{
				switch ((int)jsonData["hasnewapp"])
				{
				case 0:
					if (Debuger.EnableLog)
					{
						Debuger.Log("no new app");
					}
					break;
				case 1:
					serverGameVersion = (int)jsonData["version"];
					newappurl = jsonData["newappurl"].ToString();
					break;
				}
			}
		}
		postData.Dispose();
	}

	public void GetServerDBVersion(Action action)
	{
		string url = UploadFile.serverurl + "/getdbfileversion";
		WWWForm wForm = new WWWForm();
		StartCoroutine(UploadFile.SendGetNewDBVersion(url, wForm, delegate(JsonData jsonData)
		{
			if (jsonData.ContainsKey("dbfileversion"))
			{
				serverDBVersion = (int)jsonData["dbfileversion"];
				action?.Invoke();
			}
		}));
	}

	public void CheckDBVersionAndDownloadFromServer()
	{
		if (serverDBVersion > dbVersion)
		{
			MessageBox.Instance.Show(LocalString.qingqiugengxin, delegate
			{
				DownLoadNewDB();
			});
		}
	}

	public void DownLoadNewDB()
	{
		string url = UploadFile.serverurl + "/dbfile/new";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("AppGameVersion", SweetPotato.Tools.gameVersion);
		wWWForm.AddField("AppDBVersion", dbVersion);
		StartCoroutine(UploadFile.SendDownloadNewDB(url, wWWForm, delegate(JsonData jsonData)
		{
			if (jsonData.ContainsKey("filename") && jsonData.ContainsKey("fileBase64Data"))
			{
				string text = jsonData["filename"].ToString();
				byte[] array = UploadFile.Decompress(Convert.FromBase64String(jsonData["fileBase64Data"].ToString()));
				string path = GameSaving.GetDBPersistentDataPath() + text;
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				FileStream fileStream = new FileStream(path, FileMode.Create);
				fileStream.Write(array);
				fileStream.Flush();
				fileStream.Close();
				BeginGame(reinitcsv: true);
			}
		}));
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("onAntiAddictionHandler onStop");
			}
			AntiAddiction.StandAlone.AntiAddiction.onStop();
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("onAntiAddictionHandler onResume");
			}
			AntiAddiction.StandAlone.AntiAddiction.onResume();
		}
	}

	public void GameOver(int gameEndId)
	{
		if (!(FormManager.Instance?.Find("EndingView") != null))
		{
			(MainUILayer.Instance.PushForm("EndingView") as EndingView).Show(gameEndId);
		}
	}

	private bool CanSaveAutoSlot()
	{
		return PlayerController.Instance != null && WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && !GameSaving.Instance.IsLoadingData;
	}

	public void SaveAutoSlotBeforeLeaving()
	{
		if (!CanSaveAutoSlot())
		{
			return;
		}
		GameSaving.Instance.SaveAutoSlotAsync(GameSaving.Instance.InitFileInfo(GameSaving.AutoSlotFileName));
	}

	public void RequestExitGame()
	{
		if (m_ExitSaveRequested)
		{
			return;
		}
		m_ExitSaveRequested = true;
		if (!CanSaveAutoSlot())
		{
			Application.Quit();
			return;
		}
		StartCoroutine(ExitSaveRoutine());
	}

	private IEnumerator ExitSaveRoutine()
	{
		SaveAutoSlotBeforeLeaving();
		while (!GameSaving.Instance.IsAutoSlotSaveDone)
		{
			yield return null;
		}
		Application.Quit();
	}

	public void SaveDataAuto(bool isFromQuest = false)
	{
		if ((GameSaving.Instance.m_AutoSave == 0 && !isFromQuest) || Singleton<GuanQiaManager>.Instance.IsRunning)
		{
			return;
		}
		DeleteOldAutoSave();
		FileInfoItemData fileInfoItemData = GameSaving.Instance.InitFileInfo(GameSaving.autosavefilename);
		fileInfoItemData.filename = GameSaving.autosavefilename + DateTime.Now.ToString("-yyyy-MM-dd-HH-mm-ss");
		string path = GameSaving.GetAutoSavePath() + fileInfoItemData.filename;
		if (File.Exists(path))
		{
			try
			{
				File.Delete(path);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				return;
			}
		}
		if (!Directory.Exists(GameSaving.GetAutoSavePath()))
		{
			Directory.CreateDirectory(GameSaving.GetAutoSavePath());
		}
		GameSaving.Instance.SaveHistoryAsync(fileInfoItemData);
	}

	public void DeleteOldAutoSave(bool fromFile = false)
	{
		GameSaving.Instance.WaitForAutoSlotSave();
		if (!Directory.Exists(GameSaving.GetAutoSavePath()))
		{
			Directory.CreateDirectory(GameSaving.GetAutoSavePath());
		}
		List<FileInfo> source = new DirectoryInfo(GameSaving.GetAutoSavePath()).GetFiles().ToList();
		FileInfo[] array = source.Where((FileInfo e) => !e.Name.EndsWith("json")).ToArray();
		FileInfo[] array2 = source.Where((FileInfo e) => e.Name.EndsWith("json")).ToArray();
		foreach (FileInfo fileInfo in array2)
		{
			try
			{
				if (!File.Exists(fileInfo.FullName.Replace(".json", "")))
				{
					File.Delete(fileInfo.FullName);
				}
			}
			catch
			{
			}
		}
		for (int num2 = 0; num2 < array.Length - 1; num2++)
		{
			for (int num3 = num2 + 1; num3 < array.Length; num3++)
			{
				if (array[num2].LastWriteTime < array[num3].LastWriteTime)
				{
					FileInfo fileInfo2 = array[num2];
					array[num2] = array[num3];
					array[num3] = fileInfo2;
				}
			}
		}
		int num4 = 0;
		int num5 = (fromFile ? 8 : 7);
		for (int num6 = 0; num6 < array.Length; num6++)
		{
			if (array[num6].Name.EndsWith("meta"))
			{
				continue;
			}
			num4++;
			if (num4 <= num5)
			{
				continue;
			}
			try
			{
				array[num6].Delete();
				if (File.Exists(array[num6].FullName + ".json"))
				{
					File.Delete(array[num6].FullName + ".json");
				}
			}
			catch
			{
			}
		}
	}

	private void GetLocalDBVersionAndFilepath()
	{
		int num = 0;
		string text = "";
		string dBPersistentDataPath = GameSaving.GetDBPersistentDataPath();
		if (!Directory.Exists(dBPersistentDataPath))
		{
			Directory.CreateDirectory(dBPersistentDataPath);
		}
		string[] files = Directory.GetFiles(dBPersistentDataPath);
		foreach (string text2 in files)
		{
			string fileName = Path.GetFileName(text2);
			if (!fileName.StartsWith("db"))
			{
				continue;
			}
			string pattern = "(?<=_)\\d+(?=\\.)";
			Match match = Regex.Match(fileName, pattern);
			if (match.Success)
			{
				int num2 = int.Parse(match.Value);
				if (num2 > num)
				{
					num = num2;
					text = text2;
				}
			}
		}
		if (num != 0 && num >= dbVersion)
		{
			dbVersion = num;
			dbVersionFilePath = text;
		}
	}

	private void GraphEnter()
	{
		Shader.EnableKeyword("USE_MY_SHADOW");
	}

	private void InitManager()
	{
		base.gameObject.AddComponent<MPEventManager>();
		base.gameObject.AddComponent<TutorialManager>();
		base.gameObject.AddComponent<EffectManager>();
	}

	private void InitGameRoot()
	{
		_FormRoot.gameObject.AddComponent<MiniMapTable>();
		_FormRoot.gameObject.AddComponent<RTTManager>();
	}

	private void InitPhysic()
	{
		Physics.IgnoreLayerCollision(9, 9);
	}

	public void InitSound()
	{
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist() || AudioController.m_IsInGameMode)
		{
			return;
		}
		AudioController.m_IsInGameMode = true;
		LoadFinishedProcessor loadFinishedProcessor = new LoadFinishedProcessor();
		loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor _params)
		{
			UnityEngine.Object.Instantiate((obj as GameObject).GetComponent<AudioController>());
			AudioController.SetCategoryVolume("Immediate Music ", 1f);
			AudioController.SetCategoryVolume("Sfx", 1f);
			AudioController.SetGlobalVolume(GameSaving.Instance.m_volumeGlobal);
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Music").Volume = (float)GameSaving.Instance.m_musicVolume;
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume = (float)GameSaving.Instance.m_soundVolume;
			SingletonMonoBehaviour<AudioController>.Instance.GetCategory(AudioCategoryEnum.Yuying).Volume = (float)GameSaving.Instance.m_yuyingVolume;
			for (int i = 0; i < AudioController.PlayMusics.Count; i++)
			{
				AudioController.PlayMusic(AudioController.PlayMusics[i]);
			}
			AudioController.PlayMusics.Clear();
		};
		ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/Audio/AudioController", loadFinishedProcessor);
	}

	public void SetPictureQuality(GameSaving.PIC_QUALITY quality)
	{
		GameSaving.CustomSetting customSetting = new GameSaving.CustomSetting
		{
			m_HuanJingGuangZheBi = GameSaving.Instance.m_HuanJingGuangZheBi,
			m_JieChuYinYing = GameSaving.Instance.m_JieChuYinYing,
			m_PingMuQuanJuGuangZhao = GameSaving.Instance.m_PingMuQuanJuGuangZhao,
			m_YinYingZhiLiang = GameSaving.Instance.m_YinYingZhiLiang,
			m_KangJuChi = GameSaving.Instance.m_KangJuChi,
			m_VSync = GameSaving.Instance.m_VSync,
			m_DLSS = GameSaving.Instance.m_DLSS,
			m_DynamicRes = GameSaving.Instance.m_DynamicRes
		};
		int lockFrameRate = GameSaving.Instance.m_LockFrameRate;
		Application.targetFrameRate = Mathf.Max(new List<int> { 30, 60, 90, 120 }[lockFrameRate], 30);
		Debuger.Log("framerate:" + Application.targetFrameRate);
		SettingViewNew.SetResolution(GameSaving.Instance.m_PIX_VALUE);
		StartCoroutine(WaitSetPictureQuality(quality, isCustom: true, customSetting));
		HDAdditionalCameraData component = Camera.main.GetComponent<HDAdditionalCameraData>();
		SweetPotato.Tools.SetLodDistance(GameSaving.Instance.m_LodDistance, component);
		SweetPotato.Tools.SetVolumetricLight(GameSaving.Instance.m_VolumetricLight, component);
		SweetPotato.Tools.SetSSS(GameSaving.Instance.m_SSS, component);
		SweetPotato.Tools.SetTextureFilter(GameSaving.Instance.m_TextureFilter, component);
		SweetPotato.Tools.SetMeshQuality(GameSaving.Instance.m_MeshQuality, component);
		SweetPotato.Tools.SetSSR(GameSaving.Instance.m_SSR, component);
		SweetPotato.Tools.SetFogQuality(GameSaving.Instance.m_FogQuality, component);
		SweetPotato.Tools.SetSSGI(GameSaving.Instance.m_PingMuQuanJuGuangZhao, component);
		SweetPotato.Tools.SetLoadMoreMap(GameSaving.Instance.m_LoadMoreMap, component);
		WorldManager.Instance.SetLightShadow(GameSaving.Instance.openShadow == 0);
	}

	public IEnumerator WaitSetPictureQuality(GameSaving.PIC_QUALITY quality, bool isCustom = false, GameSaving.CustomSetting customSetting = default(GameSaving.CustomSetting))
	{
		SweetPotato.Tools.SetPictureQuality(quality, isCustom: true, customSetting);
		HDAdditionalCameraData hdAdditionalCameraData = Camera.main.GetComponent<HDAdditionalCameraData>();
		bool oldvalue = hdAdditionalCameraData.allowDynamicResolution;
		hdAdditionalCameraData.allowDynamicResolution = false;
		yield return new WaitForEndOfFrame();
		hdAdditionalCameraData.allowDynamicResolution = oldvalue;
	}

	public void SetFrameLock(int frame)
	{
	}

	[Obsolete]
	public void ClosePBR()
	{
		if (WorldManager.Instance.m_CurMapinfo.type == 3)
		{
			return;
		}
		int num = 0;
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfTypeAll(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			if (!(gameObject != null))
			{
				continue;
			}
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Material[] sharedMaterials = componentsInChildren[j].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (!(material == null) && !(material.shader == null))
					{
						if (material.shader.name == "Sngx/Scene_Standard")
						{
							num++;
							material.shader = Shader.Find("Lod/Diffuse");
						}
						if (material.shader.name == "Sngx/Scene_Standard_Leaf")
						{
							num++;
							material.shader = Shader.Find("Lod/Leaf");
						}
						if (material.shader.name == "Sngx/Scene_Standard_AlphaTest")
						{
							num++;
							material.shader = Shader.Find("Lod/Alpha");
						}
					}
				}
			}
		}
	}

	[Obsolete]
	public void OpenPBR()
	{
		int num = 0;
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfTypeAll(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			if (!(gameObject != null))
			{
				continue;
			}
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Material[] sharedMaterials = componentsInChildren[j].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (!(material == null) && !(material.shader == null))
					{
						if (material.shader.name == "Lod/Diffuse")
						{
							num++;
							material.shader = Shader.Find("Sngx/Scene_Standard");
						}
						if (material.shader.name == "Lod/Leaf")
						{
							num++;
							material.shader = Shader.Find("Sngx/Scene_Standard_Leaf");
						}
						if (material.shader.name == "Lod/Alpha")
						{
							num++;
							material.shader = Shader.Find("Sngx/Scene_Standard_AlphaTest");
						}
					}
				}
			}
		}
	}

	[Obsolete]
	public void PostLoadScene()
	{
		SetPictureQuality(GameSaving.Instance.m_PictureQuality);
		SetFrameLock(GameSaving.Instance.m_FrameLocked);
	}

	public void ReplaceShader()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			if (!(gameObject != null))
			{
				continue;
			}
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Material[] sharedMaterials = componentsInChildren[j].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (!(material == null) && !(material.shader == null))
					{
						Shader shader = Shader.Find(material.shader.name);
						if (shader != null)
						{
							material.shader = shader;
						}
					}
				}
			}
		}
	}

	[Obsolete]
	public void AddCollider()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfTypeAll(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			if (!(gameObject != null) || !gameObject.name.Contains("root"))
			{
				continue;
			}
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				if (meshRenderer != null && !meshRenderer.gameObject.name.Contains("lod") && meshRenderer.gameObject.GetComponent<MeshCollider>() == null)
				{
					meshRenderer.gameObject.AddComponent<MeshCollider>();
				}
			}
		}
	}

	[Obsolete]
	public void SetQuality()
	{
		if (GameSaving.Instance.m_bIsHighP)
		{
			OpenPBR();
		}
		else
		{
			ClosePBR();
		}
	}

	public float GetGamePassTime()
	{
		return GetRealGamePassTime() * 120f;
	}

	public double GetMainQuestTime()
	{
		return PlayerQuest.mainQuestTimeSecond;
	}

	public void ForceAddMgrRefreshTime(float addTime)
	{
		GrowManager.Instance?.ForceAddRefreshTime(addTime);
		RandomNpcManager.Instance?.ForceAddRefreshTime(addTime);
		Singleton<VirtualEventManager>.Instance?.ForceAddRefreshTime(addTime);
	}

	public float GetRealGamePassTime()
	{
		return WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond;
	}

	public float GetRealPassTime()
	{
		return WorldManager.Instance.m_PlayerEntity.m_GameRealTime;
	}

	public IEnumerator EnumPlayAnim(string[] param)
	{
		if (param.Length < 3)
		{
			yield break;
		}
		int num = int.Parse(param[1]);
		UnitController unitController = WorldManager.Instance.GetUnit(num);
		if (!(unitController != null))
		{
			yield break;
		}
		while (!unitController.m_MeshComponent.IsLoadComplete())
		{
			yield return new WaitForSeconds(0f);
		}
		string animName = param[2];
		if (unitController.m_AnimationComponent != null && unitController.m_AnimationComponent.m_animators.Length != 0)
		{
			unitController.m_AnimationComponent.BreakPrimAnm();
			unitController.m_AnimationComponent.PlayPriAnim(animName);
			for (int i = 3; i < param.Length; i++)
			{
				string animName2 = param[i];
				unitController.m_AnimationComponent.PlayPriAnim(animName2);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogWarning("unitController.m_AnimationComponent == null");
		}
	}

	private void InitWeGameManager()
	{
		_ = RailManager.Initialized;
		if (RailManager.Instance != null)
		{
			RailManager.Instance.m_FangChengMiTip = OnWeGameFangChengMiTip;
			RailManager.Instance.m_OnRailEvent = OnWeGameOnRailEvent;
			WeGame_AsyncQueryIsOwnedDlcsOnServer();
			WeGame_AsyncCheckAllDlcsStateReady();
			platformOpenId = rail_api.RailFactory().RailPlayer().GetRailID()
				.id_.ToString();
		}
	}

	private void OnWeGameFangChengMiTip(bool closeGame)
	{
		MessageBox.Instance.Show(LocalString.fangchengmi, delegate
		{
			if (closeGame)
			{
				RequestExitGame();
			}
		}, confirmBtnOnly: true);
	}

	private void OnWeGameOnRailEvent(RAILEventID id, EventBase data)
	{
		if (data.result != RailResult.kSuccess)
		{
			return;
		}
		switch (id)
		{
		case RAILEventID.kRailEventInGamePurchaseAllPurchasableProductsInfoReceived:
			foreach (RailPurchaseProductInfo purchasable_product in (data as RailInGamePurchaseRequestAllPurchasableProductsResponse).purchasable_products)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("{0} RailInGamePurchaseRequestAllPurchasableProductsResponse railPurchaseProductInfo.product_id : {1}", purchasable_product.name, purchasable_product.product_id);
				}
			}
			callback_RefreshAllPurchasableProducts?.Invoke();
			callback_RefreshAllPurchasableProducts = null;
			break;
		case RAILEventID.kRailEventInGamePurchaseAllProductsInfoReceived:
		{
			foreach (RailPurchaseProductInfo all_product in (data as RailInGamePurchaseRequestAllProductsResponse).all_products)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("{0} RailInGamePurchaseRequestAllProductsResponse railPurchaseProductInfo.product_id : {1}", all_product.name, all_product.product_id);
				}
			}
			break;
		}
		case RAILEventID.kRailEventAssetsRequestAllAssetsFinished:
		{
			List<RailAssetInfo> assetinfo_list = (data as RequestAllAssetsFinished).assetinfo_list;
			UploadFile.buyedShangChengIds.Clear();
			foreach (RailAssetInfo item in assetinfo_list)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("{0} RequestAllAssetsFinished railAssetInfo.product_id : {1}", item.product_name, item.product_id);
				}
				UploadFile.buyedShangChengIds.Add((int)item.product_id);
			}
			callback_RefreshBuyedAssets?.Invoke();
			callback_RefreshBuyedAssets = null;
			break;
		}
		case RAILEventID.kRailEventInGamePurchasePurchaseProductsToAssetsResult:
			foreach (RailAssetInfo delivered_asset in (data as RailInGamePurchasePurchaseProductsToAssetsResponse).delivered_assets)
			{
				UploadFile.buyedShangChengIds.Add((int)delivered_asset.product_id);
			}
			callback_BuyProduct?.Invoke();
			callback_BuyProduct = null;
			break;
		case RAILEventID.kRailEventDlcCheckAllDlcsStateReadyResult:
			callback_AsyncCheckAllDlcsStateReady?.Invoke();
			callback_AsyncCheckAllDlcsStateReady = null;
			break;
		}
	}

	public void WeGame_RefreshAllPurchasableProducts(Action callback = null)
	{
		callback_RefreshAllPurchasableProducts = callback;
		rail_api.RailFactory().RailInGamePurchase().AsyncRequestAllPurchasableProducts("first get AsyncRequestAllPurchasableProducts");
	}

	public void WeGame_RefreshBuyedAssets(Action callback = null)
	{
		callback_RefreshBuyedAssets = callback;
		rail_api.RailFactory().RailAssetsHelper().OpenAssets()
			.AsyncRequestAllAssets("first get AsyncRequestAllAssets");
	}

	public void WeGame_BuyProduct(int productId, Action callback = null)
	{
		callback_BuyProduct = callback;
		rail_api.RailFactory().RailInGamePurchase().AsyncPurchaseProductsToAssets(new List<RailProductItem>
		{
			new RailProductItem
			{
				product_id = (uint)productId,
				quantity = 1u
			}
		}, "buy productId: " + productId);
	}

	public void WeGame_AsyncCheckAllDlcsStateReady(Action callback = null)
	{
		callback_AsyncCheckAllDlcsStateReady = callback;
		rail_api.RailFactory().RailDlcHelper().AsyncCheckAllDlcsStateReady(null);
	}

	public void WeGame_AsyncQueryIsOwnedDlcsOnServer(Action callback = null)
	{
		List<RailDlcID> list = new List<RailDlcID>();
		foreach (int buyedShangChengId in UploadFile.buyedShangChengIds)
		{
			list.Add(new RailDlcID
			{
				id_ = (ulong)buyedShangChengId
			});
		}
		rail_api.RailFactory().RailDlcHelper().AsyncQueryIsOwnedDlcsOnServer(list, null);
	}

	public bool WeGame_IsOwnedDlc(int wegameDlcId)
	{
		RailDlcID railDlcID = new RailDlcID();
		railDlcID.id_ = (ulong)wegameDlcId;
		if (rail_api.RailFactory().RailDlcHelper().IsOwnedDlc(railDlcID))
		{
			return true;
		}
		return false;
	}

	public bool WeGame_IsDlcInstalled(int wegameDlcId)
	{
		RailDlcID railDlcID = new RailDlcID();
		railDlcID.id_ = (ulong)wegameDlcId;
		if (rail_api.RailFactory().RailDlcHelper().IsDlcInstalled(railDlcID))
		{
			return true;
		}
		return false;
	}

	public void WaitLoadBattle(int id)
	{
		StartCoroutine(EWaitLoadBattle(id));
	}

	internal IEnumerator EWaitLoadBattle(int id)
	{
		yield return new WaitForSeconds(8f);
	}

	public bool IsEnterBattleable()
	{
		return false;
	}

	public bool IsSaveableNow(bool hasHint = true)
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_IsInCombat)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.jiaozhanwufacundang, bquest: true);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("无法存档 当前为战斗状态");
			}
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.m_CantAutoSave)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.jiaozhanwufacundang, bquest: true);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("无法存档 当前为战斗状态");
			}
			return false;
		}
		if (MenPaiWarManager.PLAYER_IN_WAR)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.menpaizhancundang, bquest: true);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("无法存档 当前为门派战状态");
			}
			return false;
		}
		if (WorldManager.Instance.m_IsInJuQing)
		{
			int num = 0;
			foreach (AutomatScript automatComponent in AutomatScriptManager.Instance.m_AutomatComponentList)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("无法存档 执行中的脚本id ： " + automatComponent.m_nScriptID);
				}
				num = (int)automatComponent.m_nScriptID;
			}
			if (Time.unscaledTime - enableSaveTimer > 30f)
			{
				saveClickCount = 0;
				enableSaveTimer = Time.unscaledTime;
			}
			else
			{
				saveClickCount++;
				if (saveClickCount >= 3)
				{
					saveClickCount = 0;
					return true;
				}
			}
			int num2 = 30 - (int)(Time.unscaledTime - enableSaveTimer);
			if (num > 0)
			{
				HintUILayer.Instance.PopMsgBox(string.Format(LocalString.jiaozhanwufacundang2, num, num2, 3 - saveClickCount), bquest: true);
			}
			else
			{
				WorldManager.Instance.CheckIsInJuQing();
				HintUILayer.Instance.PopMsgBox(string.Format(LocalString.juqingwufacundang, num2, 3 - saveClickCount), bquest: true);
			}
			return false;
		}
		if (AreaTriggerObject.pauseTriggerUpdate)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.yabiaowufacundang, bquest: true);
			return false;
		}
		if (Singleton<GuanQiaManager>.Instance != null && Singleton<GuanQiaManager>.Instance.IsRunning)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.quyuwufacundang, bquest: true);
			return false;
		}
		return true;
	}

	public List<List<T>> SplitList<T>(List<T> inputList, int chunkSize)
	{
		return (from x in inputList.Select((T item, int index) => new
			{
				Item = item,
				Index = index
			})
			group x by x.Index / chunkSize into x
			select x.Select(v => v.Item).ToList()).ToList();
	}

	public void ClearCoroutine()
	{
		StopAllCoroutines();
	}

	public void WaitFrameDo(int i, Action action)
	{
		StartCoroutine(WaitFrameDoIEnumerator(i, action));
	}

	public void WaitTimeDo(float i, Action action)
	{
		StartCoroutine(WaitTimeDoIEnumerator(i, action));
	}

	private IEnumerator WaitTimeDoIEnumerator(float waitTime, Action action)
	{
		yield return new WaitForSecondsRealtime(waitTime);
		action?.Invoke();
	}

	private IEnumerator WaitFrameDoIEnumerator(int waitFrameCount, Action action)
	{
		for (int i = 0; i < waitFrameCount; i++)
		{
			yield return null;
		}
		action?.Invoke();
	}

	public void SwtichBGM(bool isSwtich)
	{
		if (isSwtich)
		{
			AudioController.PlayMusic("jingjianghu");
		}
		else
		{
			AudioController.PlayMusic("xiayizhanjianghu");
		}
	}

	public void OpenFanBook()
	{
		OpenURLHack("http://jh.inmotiongame.com/portal/index/bug");
	}

	public void OpenHuoDong()
	{
		OpenURLHack("http://jh.inmotiongame.com/huodongall.html");
	}

	public void TuoLiKaSi()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		if (Singleton<GuanQiaManager>.Instance.IsRunning)
		{
			Singleton<GuanQiaManager>.Instance.OnDefeat(byKaSi: true);
		}
		else
		{
			List<WayPoint> list = (from e in WayPoint.mTemplateList
				where e.Value.flagTuoLiKaSi != 0
				select e.Value).ToList();
			if (list.Count <= 0)
			{
				return;
			}
			float num = 0f;
			int index = 0;
			int num2 = 0;
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				float num4 = Vector3.Magnitude(list[num3].position - PlayerController.Instance.Position);
				if (num3 == 0)
				{
					num = num4;
					num2 = num3;
				}
				else if (num4 < num)
				{
					index = num2;
					num = num4;
					num2 = num3;
				}
			}
			WorldManager.Instance.TeleportToPos(list[index].position);
		}
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
	}

	public CustomFaceInfo GetPlayerBaseFace()
	{
		string text = "";
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 3)
		{
			text = "ShuSheng";
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 4)
		{
			text = "LangZi";
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 5)
		{
			text = "WuMing";
		}
		CustomFaceInfo customFaceInfo = new CustomFaceInfo();
		try
		{
			string path = ResourcePath.GetPersistentPath() + "/FaceInfo/PlayerCustomFaceInfo" + text + ".txt";
			if (File.Exists(path))
			{
				byte[] bytes = File.ReadAllBytes(path);
				JsonData data = JsonMapper.ToObject(Encoding.UTF8.GetString(bytes));
				customFaceInfo.Load(data);
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
		return customFaceInfo;
	}

	private void OnApplicationQuit()
	{
		IsQuitingGame = true;
		GameSaving.Instance.WaitForAutoSlotSave();
		if (!m_ExitSaveRequested)
		{
			SaveAutoSlotBeforeLeaving();
		}
		GameSaving.Instance.WaitForAutoSlotSave();
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	private void OnDisable()
	{
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	public void SetMouseCursor(Texture2D cursorTex, bool inMidCenter = false, bool useTextureSize = false)
	{
		Vector2 hotspot = Vector2.zero;
		if (inMidCenter)
		{
			hotspot = new Vector2(cursorTex.width, cursorTex.height) * 0.5f;
		}
		Cursor.SetCursor(cursorTex, hotspot, useTextureSize ? CursorMode.ForceSoftware : CursorMode.Auto);
	}

	public string GetThirdPlatformOpenId()
	{
		return platformOpenId;
	}

	public string GetExtranetIp()
	{
		if (!string.IsNullOrEmpty(IP))
		{
			return IP;
		}
		try
		{
			WebClient webClient = new WebClient();
			webClient.Encoding = Encoding.Default;
			IP = webClient.DownloadString("http://checkip.amazonaws.com/");
			webClient.Dispose();
			IP = Regex.Replace(IP, "[\\r\\n]", "");
		}
		catch (Exception)
		{
		}
		return IP ?? string.Empty;
	}

	public static void OpenURLHack(string url)
	{
		Application.OpenURL(url);
	}

	public void OnAchievementComplete(long achievementId)
	{
		if (!m_AchievementList.Contains(achievementId))
		{
			m_AchievementList.Add(achievementId);
		}
	}
}
