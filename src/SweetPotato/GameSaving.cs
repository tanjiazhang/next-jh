using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Excalibur;
using LitJson;
using SweetPotato.Identity;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class GameSaving
{
	public enum PIC_QUALITY
	{
		PQ_ULTRA,
		PQ_HIGH,
		PQ_MIDDLE,
		PQ_LOW,
		PQ_END
	}

	public enum PIX_VALUE
	{
		PV_1280X720,
		PV_1366X768,
		PV_1600X900,
		PV_1920X1080,
		PV_2560X1440,
		PV_3840X2160
	}

	public enum GAME_DIFF
	{
		GD_JIANGHUXIAOZU,
		GD_WULINXINXIU,
		GD_WUDAOZONGSHI,
		GD_GAISHIBAZHU,
		GD_DUBUTIANXIA
	}

	public enum GAME_TYPE
	{
		GT_NONE,
		GT_SHUANGWEN,
		GT_XIANE,
		GT_ZHENSHI,
		GT_DANGMO
	}

	public struct CustomSetting
	{
		public int m_HuanJingGuangZheBi;

		public int m_JieChuYinYing;

		public int m_PingMuQuanJuGuangZhao;

		public int m_YinYingZhiLiang;

		public int m_KangJuChi;

		public int m_VSync;

		public int m_DLSS;

		public int m_DynamicRes;

		public CustomSetting(int ao, int cantactShadow, int gi, int shadowQuality, int Antialiasing, int vsync, int dlss, int dynamicRes)
		{
			m_HuanJingGuangZheBi = ao;
			m_JieChuYinYing = cantactShadow;
			m_PingMuQuanJuGuangZhao = gi;
			m_YinYingZhiLiang = shadowQuality;
			m_KangJuChi = Antialiasing;
			m_VSync = vsync;
			m_DLSS = dlss;
			m_DynamicRes = dynamicRes;
		}
	}

	public class ModID
	{
		public ulong platformModId;

		public bool isNative;

		public int modId;
	}

	public float m_volumeSoundEffect = 1f;

	public float m_volumeGlobal = 1f;

	public string specialMapMusic = "";

	private static GameSaving mInstance = new GameSaving();

	public List<UIItemData> m_lstdata = new List<UIItemData>();

	public const int MaxFileNum = 8;

	private float m_lastSaveTime;

	public static string savefilename = "savefile";

	public static string autosavefilename = "autosavefile";

	public static string logfilename = "log.txt";

	public static string localfile = "localfile";

	public string m_bUsername;

	public string m_bPassword;

	public bool m_bIsHighP;

	public PIC_QUALITY m_PictureQuality;

	public Dictionary<PIC_QUALITY, int> m_PictureQualityLevelDic = new Dictionary<PIC_QUALITY, int>
	{
		{
			PIC_QUALITY.PQ_LOW,
			1
		},
		{
			PIC_QUALITY.PQ_MIDDLE,
			2
		},
		{
			PIC_QUALITY.PQ_HIGH,
			3
		},
		{
			PIC_QUALITY.PQ_ULTRA,
			5
		}
	};

	public GAME_DIFF m_GameDiff = GAME_DIFF.GD_WULINXINXIU;

	public bool m_IsFullScreen = true;

	public int m_PIX_VALUE = 5;

	public int m_HuanJingGuangZheBi;

	public int m_JieChuYinYing;

	public int m_PingMuQuanJuGuangZhao;

	public int m_YinYingZhiLiang;

	public int m_KangJuChi;

	public int m_VSync;

	public int m_DLSS;

	public int m_DynamicRes;

	public int m_OpenMagicCloth;

	public int openShadow = 1;

	public int m_LockFrameRate;

	public int m_LodDistance;

	public int m_VolumetricLight;

	public int m_SSS;

	public int m_TextureFilter;

	public int m_MeshQuality;

	public int m_SSR;

	public int m_FogQuality;

	public int m_LoadMoreMap;

	public int m_AutoSave;

	public int m_bNoCache = 1;

	private bool isStartNoCache = true;

	public int m_ShuBiaoLingMingDu = 50;

	public int m_GuangBiaoSuDu = 50;

	public int m_ShiJiaoSuDu = 100;

	public int m_CameraMoveSpeed = 50;

	public int m_screenPercentage = 50;

	public bool isCustom;

	public bool m_LockCameraView;

	public int m_grassDensity;

	public bool openDebug;

	public bool open2DHPBar;

	public bool hideAttriTip;

	public int npcloadDis;

	public int atliasing;

	public int fxaa;

	public int lockView;

	public int skillKeyScale;

	public int fontSize = 100;

	public bool closeChatBubble;

	public bool m_Diff1Complete;

	public bool m_Diff2Complete;

	public bool m_Diff3Complete;

	public bool m_Diff4Complete;

	public bool m_Diff5Complete;

	public int m_FrameLocked;

	public double m_musicVolume = 1.0;

	public double m_soundVolume = 1.0;

	public double m_yuyingVolume;

	public bool m_bShiMing;

	public string m_BirthDay = "";

	public bool bagAutoTidy;

	public int m_DLC_version;

	public PlayerRoleType m_playerRoleType = PlayerRoleType.Normal;

	public int m_playerTitleId;

	public List<Dictionary<int, int>> m_chooseAddFlagList = new List<Dictionary<int, int>>();

	public bool m_bShowJoyStickAlways;

	private bool m_bOpenPeiYin;

	private int m_GamePlusTime;

	public int saveFileVersion = -1;

	public int saveFileDBVersion = -1;

	public bool isAutoSaving;

	public bool defaultShowAnnounce = true;

	public Dictionary<int, int> dlcCheckJiShu = new Dictionary<int, int>();

	public List<string> openDlcs = new List<string>();

	public int ModIdMax = 1;

	public const int SAVE_FORMAT_VERSION_OLD = 76;

	public const int SAVE_FORMAT_VERSION_WITH_GAMETYPE = 77;

	public int currentDistanceIndex;

	public int viewDistanceIndex = -1;

	public List<long> itemListByKey = new List<long>();

	public bool autoPick;

	public bool pressToSkipChat = true;

	public int addTalentPoint;

	public List<ModID> useModels = new List<ModID>();

	public List<ChangeForceTime> changeForceInfos = new List<ChangeForceTime>();

	public bool gameWin;

	private static bool saveInPersistentDataPath = true;

	private static readonly ProfilerMarker Maker = new ProfilerMarker("Maker Save");

	private static readonly ProfilerMarker MakerLoad = new ProfilerMarker("Maker Load");

	public bool MbOpenPeiYin
	{
		get
		{
			return m_bOpenPeiYin;
		}
		set
		{
			m_bOpenPeiYin = value;
		}
	}

	public bool IsNoCacheResource
	{
		get
		{
			return isStartNoCache;
		}
		set
		{
			if (value != (m_bNoCache == 1))
			{
				m_bNoCache = (value ? 1 : 0);
				MessageBox.Instance.Show(LocalString.restartgame, null, confirmBtnOnly: true);
			}
		}
	}

	public static GameSaving Instance => mInstance;

	private readonly object m_AutoSlotLock = new object();
	private Thread m_AutoSlotThread;
	private readonly ManualResetEvent m_AutoSlotDone = new ManualResetEvent(initialState: true);
	private Exception m_AutoSlotError;

	public bool IsLoadingData { get; set; }

	public int GetGamePlusTime()
	{
		return m_GamePlusTime;
	}

	public void ClearData()
	{
		UploadFile.m_SendedError.Clear();
		m_DLC_version = 0;
		m_playerRoleType = PlayerRoleType.Normal;
		m_playerTitleId = 0;
		m_chooseAddFlagList.Clear();
		AutomatScriptManager.Instance.ClearScript();
		if (MainView.instance != null)
		{
			MainView.instance.m_MapPart?.ClearData();
		}
		MainUILayer.Instance.ClearAllForms();
		MapManager.Instance?.ClearData();
		WorldManager.Instance?.ClearData();
		MPEventManager.Instance?.ClearEvent();
		MySceneManager.Instance.Clear();
		TeamManager.Instance.ClearData();
		AnswerViewNew.isDialogueClosed = true;
		NpcChatView.ClearStaticData();
		AnswerViewNew.ClearStaticData();
		Dialoguelist.ClearData();
		SpellPrototype.ClearData();
		SpellEffect.ClearData();
		MiJiPage.ClearData();
		Singleton<BuYeJingManager>.Instance?.Clear();
		RefreshManager.Instance?.ClearData();
		RandomNpcManager.Instance?.ClearData();
		RelationShipManager.Instance?.ClearData();
		Singleton<NpcBubbleChatRegulator>.Instance?.Clear();
		Singleton<SectSystem>.Instance?.ReGenerateInstance();
		Singleton<BuYeJingManager>.Instance?.ReGenerateInstance();
		GrowManager.Instance?.ClearData();
		Singleton<XiaYunLuManager>.Instance?.ReGenerateInstance();
		XunWenManager.Instance?.ClearData();
		WayPointEventManager.Instance?.ClearData();
		Singleton<ShopStoreSystem>.Instance?.Clear();
		Singleton<ArtistrySystem>.Instance?.Clear();
		ConditionPrototype.Clear();
		Singleton<SystemState>.Instance?.Clear();
		Singleton<MapAreaEventManager>.Instance?.Clear();
		Singleton<XuanShangManager>.Instance?.Clear();
		Singleton<VirtualEventManager>.Instance?.Clear();
		Singleton<EntrustGlobalManager>.Instance?.Clear();
		Singleton<ShangChengManager>.Instance?.Clear();
		Singleton<FuBenManager>.Instance?.Clear();
		Singleton<WordEntryGlobalManager>.Instance?.Clear();
		EntrustManager.m_EntrustKilledNpc.Clear();
		EntrustManager.m_EntrustWinedNpc.Clear();
		EntrustManager.m_LifeSkillUseCount.Clear();
		EntrustManager.m_CanFiniseEntrustKeys.Clear();
		if (LoginViewNew.loadVirtualCamera != null)
		{
			UnityEngine.Object.Destroy(LoginViewNew.loadVirtualCamera);
			LoginViewNew.loadVirtualCamera = null;
		}
		Singleton<MenPaiManager>.Instance?.Clear();
		Singleton<MenPaiZhongMenDaBiManager>.Instance?.Clear();
		Singleton<GuanQiaManager>.Instance?.Clear();
		Singleton<MenPaiWarManager>.Instance?.Clear();
		Singleton<YunBiaoManager>.Instance?.Clear();
		Singleton<XiangShi>.Instance?.Clear();
		Singleton<QianXingManager>.Instance?.Clear();
		GameManualData.ClearData();
		Singleton<SpawnPonitGrid>.Instance?.Clear();
		Singleton<NpcConditionalDialogueManager>.Instance?.Clear();
		Singleton<QingLouManager>.Instance?.Clear();
		GC.Collect();
	}

	public void AddGamePlusTime()
	{
		m_GamePlusTime++;
	}

	public void GetDefaultFullScreenAndFbl()
	{
		if (AppGame.Instance.m_DefaultConstPic == PIC_QUALITY.PQ_ULTRA)
		{
			m_PIX_VALUE = 5;
		}
		else if (AppGame.Instance.m_DefaultConstPic == PIC_QUALITY.PQ_HIGH)
		{
			m_PIX_VALUE = 4;
		}
		else if (AppGame.Instance.m_DefaultConstPic == PIC_QUALITY.PQ_MIDDLE)
		{
			m_PIX_VALUE = 3;
		}
		else
		{
			m_PIX_VALUE = 3;
		}
		m_IsFullScreen = true;
		string graphicDeviceName = Tools.GetGraphicDeviceName();
		graphicDeviceName = graphicDeviceName.ToUpper();
		if (Debuger.EnableLog)
		{
			Debuger.Log("22222:" + Screen.currentResolution.width);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("33333:" + Screen.currentResolution.height);
		}
		if (Screen.currentResolution.width >= 3840)
		{
			if ((!graphicDeviceName.Contains("NVIDIA") || (!graphicDeviceName.Contains("4090") && !graphicDeviceName.Contains("4080") && (!graphicDeviceName.Contains("4070") || !graphicDeviceName.Contains("TI")) && !graphicDeviceName.Contains("3080") && !graphicDeviceName.Contains("3090"))) && (!graphicDeviceName.Contains("AMD") || !graphicDeviceName.Contains("RX") || (!graphicDeviceName.Contains("7900") && !graphicDeviceName.Contains("7950") && !graphicDeviceName.Contains("6950") && !graphicDeviceName.Contains("6900"))))
			{
				m_IsFullScreen = false;
				if (m_PIX_VALUE >= 4)
				{
					m_PIX_VALUE = 4;
				}
			}
		}
		else if (Screen.currentResolution.width >= 2560)
		{
			if ((!graphicDeviceName.Contains("NVIDIA") || (!graphicDeviceName.Contains("4090") && !graphicDeviceName.Contains("4080") && !graphicDeviceName.Contains("4070") && (!graphicDeviceName.Contains("4060") || !graphicDeviceName.Contains("TI")) && !graphicDeviceName.Contains("3090") && !graphicDeviceName.Contains("3080") && !graphicDeviceName.Contains("3070") && (!graphicDeviceName.Contains("3060") || !graphicDeviceName.Contains("TI")))) && (!graphicDeviceName.Contains("AMD") || !graphicDeviceName.Contains("RX") || (!graphicDeviceName.Contains("7900") && !graphicDeviceName.Contains("7950") && !graphicDeviceName.Contains("7800") && !graphicDeviceName.Contains("7850") && !graphicDeviceName.Contains("7700") && !graphicDeviceName.Contains("7750") && !graphicDeviceName.Contains("7600") && !graphicDeviceName.Contains("7650") && !graphicDeviceName.Contains("6900") && !graphicDeviceName.Contains("6950") && !graphicDeviceName.Contains("6800") && !graphicDeviceName.Contains("6850") && !graphicDeviceName.Contains("6700") && !graphicDeviceName.Contains("6750"))))
			{
				m_IsFullScreen = false;
				if (m_PIX_VALUE >= 3)
				{
					m_PIX_VALUE = 3;
				}
			}
		}
		else if (Screen.currentResolution.width >= 1920 && (!graphicDeviceName.Contains("NVIDIA") || (!graphicDeviceName.Contains("4090") && !graphicDeviceName.Contains("4080") && !graphicDeviceName.Contains("4070") && !graphicDeviceName.Contains("4060") && !graphicDeviceName.Contains("4050") && !graphicDeviceName.Contains("3090") && !graphicDeviceName.Contains("3080") && !graphicDeviceName.Contains("3070") && !graphicDeviceName.Contains("3060") && !graphicDeviceName.Contains("3050") && !graphicDeviceName.Contains("2080") && !graphicDeviceName.Contains("2070") && !graphicDeviceName.Contains("2060") && !graphicDeviceName.Contains("1080") && !graphicDeviceName.Contains("1070") && !graphicDeviceName.Contains("1660") && !graphicDeviceName.Contains("980"))) && (!graphicDeviceName.Contains("AMD") || !graphicDeviceName.Contains("RX") || (!graphicDeviceName.Contains("7900") && !graphicDeviceName.Contains("7950") && !graphicDeviceName.Contains("7800") && !graphicDeviceName.Contains("7850") && !graphicDeviceName.Contains("7700") && !graphicDeviceName.Contains("7750") && !graphicDeviceName.Contains("7600") && !graphicDeviceName.Contains("7650") && !graphicDeviceName.Contains("7500") && !graphicDeviceName.Contains("7550") && !graphicDeviceName.Contains("6900") && !graphicDeviceName.Contains("6950") && !graphicDeviceName.Contains("6800") && !graphicDeviceName.Contains("6850") && !graphicDeviceName.Contains("6700") && !graphicDeviceName.Contains("6750") && !graphicDeviceName.Contains("6600") && !graphicDeviceName.Contains("6650") && !graphicDeviceName.Contains("6500") && !graphicDeviceName.Contains("6550") && !graphicDeviceName.Contains("5800") && !graphicDeviceName.Contains("5850") && !graphicDeviceName.Contains("5700") && !graphicDeviceName.Contains("5750") && !graphicDeviceName.Contains("5600") && !graphicDeviceName.Contains("5650") && !graphicDeviceName.Contains("590") && !graphicDeviceName.Contains("580"))))
		{
			m_IsFullScreen = false;
			m_PIX_VALUE = 2;
		}
	}

	public void ReadLocalFile()
	{
		m_bUsername = "";
		m_bPassword = "";
		m_bIsHighP = true;
		m_PictureQuality = Tools.GetPictureQualityByDevice();
		GetDefaultFullScreenAndFbl();
		m_HuanJingGuangZheBi = Tools.GetDefaultAOByQuality(m_PictureQuality);
		m_JieChuYinYing = Tools.GetDefaultCantactShadowByQuality(m_PictureQuality);
		m_PingMuQuanJuGuangZhao = Tools.GetDefaultGIByQuality(m_PictureQuality);
		m_YinYingZhiLiang = Tools.GetDefaultShadowQualityByQuality(m_PictureQuality);
		m_KangJuChi = Tools.GetDefaultAntialiasingByQuality(m_PictureQuality);
		m_VSync = Tools.GetDefaultVSyncByQuality(m_PictureQuality);
		m_DLSS = Tools.GetDefaultDLSSByQuality(m_PictureQuality);
		m_DynamicRes = Tools.GetDefaultDynamicResByQuality(m_PictureQuality);
		m_OpenMagicCloth = Tools.GetDefaultOpenMagicClothByQuality(m_PictureQuality);
		m_LockFrameRate = Tools.GetDefaultLockFrameRate(m_PictureQuality);
		m_LodDistance = Tools.GetDefaultLodDistance(m_PictureQuality);
		m_VolumetricLight = Tools.GetDefaultVolumetricLight(m_PictureQuality);
		m_SSS = Tools.GetDefaultSSS(m_PictureQuality);
		m_TextureFilter = Tools.GetDefaultTextureFilter(m_PictureQuality);
		m_MeshQuality = Tools.GetDefaultMeshQuality(m_PictureQuality);
		m_SSR = Tools.GetDefaultSSR(m_PictureQuality);
		m_FogQuality = Tools.GetDefaultFogQuality(m_PictureQuality);
		m_LoadMoreMap = Tools.GetDefaultLoadMoreMap(m_PictureQuality);
		m_AutoSave = Tools.GetDefaultAutoSave(m_PictureQuality);
		m_screenPercentage = Tools.GetDefaultFenBianLv(m_PictureQuality);
		m_ShuBiaoLingMingDu = Tools.GetDefaultShuBiaoLingMingDu();
		m_grassDensity = Tools.GetDefaultGrassDensity(m_PictureQuality);
		MbOpenPeiYin = true;
		m_FrameLocked = 30;
		m_GamePlusTime = 0;
		itemListByKey.Clear();
		Singleton<InputKit>.Instance.InitKey(null);
		AppGame.Instance.SetPictureQuality(m_PictureQuality);
		AppGame.Instance.SetFrameLock(m_FrameLocked);
		AppGame.Instance.DisableEscOnChat = false;
		string path = GetLocalPath() + localfile;
		if (File.Exists(path))
		{
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(path, FileMode.Open);
			}
			catch (Exception ex)
			{
				if (fileStream != null)
				{
					fileStream.Close();
					fileStream = null;
				}
				UploadFile.SendClientErrorInfo($"ErrorLogReceived gameVersion:{Tools.gameVersion}; ReadLocalFile error:{ex.ToString() + ex.StackTrace.ToString()}");
				if (Debuger.EnableLog)
				{
					Debuger.LogError(ex);
				}
			}
			if (fileStream != null)
			{
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				try
				{
					JsonData jsonData = JsonMapper.ToObject(binaryReader.ReadString());
					if (jsonData.Keys.Contains("username") && jsonData["username"] != null)
					{
						m_bUsername = jsonData["username"].ToString();
					}
					if (jsonData.Keys.Contains("ps") && jsonData["ps"] != null)
					{
						m_bPassword = jsonData["ps"].ToString();
					}
					if (jsonData.Keys.Contains("IsHighP") && jsonData["IsHighP"].IsBoolean)
					{
						m_bIsHighP = (bool)jsonData["IsHighP"];
					}
					if (jsonData.Keys.Contains("pictureQuality2") && jsonData["pictureQuality2"].IsInt)
					{
						m_PictureQuality = (PIC_QUALITY)(int)jsonData["pictureQuality2"];
					}
					if (jsonData.Keys.Contains("showJoyStickAlways") && jsonData["showJoyStickAlways"].IsBoolean)
					{
						m_bShowJoyStickAlways = (bool)jsonData["showJoyStickAlways"];
					}
					if (jsonData.Keys.Contains("openPeiYin") && jsonData["openPeiYin"].IsBoolean)
					{
						MbOpenPeiYin = (bool)jsonData["openPeiYin"];
					}
					if (jsonData.Keys.Contains("ShiMing") && jsonData["ShiMing"].IsBoolean)
					{
						m_bShiMing = (bool)jsonData["ShiMing"];
					}
					if (jsonData.Keys.Contains("BirthDay"))
					{
						m_BirthDay = jsonData["BirthDay"].ToString();
					}
					if (jsonData.Keys.Contains("frameLocked") && jsonData["frameLocked"].IsInt)
					{
						m_FrameLocked = (int)jsonData["frameLocked"];
					}
					if (jsonData.Keys.Contains("music") && jsonData["music"].IsDouble)
					{
						m_musicVolume = (double)jsonData["music"];
					}
					if (jsonData.Keys.Contains("sound") && jsonData["sound"].IsDouble)
					{
						m_soundVolume = (double)jsonData["sound"];
					}
					if (jsonData.Keys.Contains("m_yuyingVolume") && jsonData["m_yuyingVolume"].IsDouble)
					{
						m_yuyingVolume = (double)jsonData["m_yuyingVolume"];
					}
					if (jsonData.Keys.Contains("dbVersion"))
					{
						AppGame.Instance.dbVersion = (int)jsonData["dbVersion"];
					}
					if (jsonData.Keys.Contains("achieve"))
					{
						string json = jsonData["achieve"].ToString();
						AchieveManager.Instance.achieve_progress = JsonMapper.ToObject<List<int>>(json);
					}
					if (jsonData.Keys.Contains("gameplustime") && jsonData["gameplustime"].IsInt)
					{
						m_GamePlusTime = (int)jsonData["gameplustime"];
					}
					foreach (int item in AchieveManager.Instance.achieve_progress)
					{
						if (jsonData.Keys.Contains(item.ToString()))
						{
							AchieveManager.Instance.achieve_progresswithgirls.Add(item, JsonMapper.ToObject<List<int>>(jsonData[item.ToString()].ToString()));
						}
					}
					if (jsonData.Keys.Contains("isfullscreen") && jsonData["isfullscreen"].IsBoolean && AppGame.Instance.IsPC)
					{
						m_IsFullScreen = (bool)jsonData["isfullscreen"];
					}
					if (jsonData.ContainsKey("m_PIX_VALUE"))
					{
						m_PIX_VALUE = (int)jsonData["m_PIX_VALUE"];
					}
					if (jsonData.ContainsKey("m_HuanJingGuangZheBi"))
					{
						m_HuanJingGuangZheBi = (int)jsonData["m_HuanJingGuangZheBi"];
					}
					if (jsonData.ContainsKey("m_JieChuYinYing"))
					{
						m_JieChuYinYing = (int)jsonData["m_JieChuYinYing"];
					}
					if (jsonData.ContainsKey("m_PingMuQuanJuGuangZhao"))
					{
						m_PingMuQuanJuGuangZhao = (int)jsonData["m_PingMuQuanJuGuangZhao"];
					}
					if (jsonData.ContainsKey("m_YinYingZhiLiang"))
					{
						m_YinYingZhiLiang = (int)jsonData["m_YinYingZhiLiang"];
					}
					if (jsonData.ContainsKey("m_KangJuChi"))
					{
						m_KangJuChi = (int)jsonData["m_KangJuChi"];
					}
					if (jsonData.ContainsKey("m_VSync"))
					{
						m_VSync = (int)jsonData["m_VSync"];
					}
					if (jsonData.ContainsKey("m_DLSS_N"))
					{
						m_DLSS = (int)jsonData["m_DLSS_N"];
						if (m_DLSS > 1)
						{
							m_DLSS = 1;
						}
					}
					if (jsonData.ContainsKey("m_DynamicRes"))
					{
						m_DynamicRes = (int)jsonData["m_DynamicRes"];
					}
					if (jsonData.ContainsKey("m_OpenMagicCloth"))
					{
						m_OpenMagicCloth = (int)jsonData["m_OpenMagicCloth"];
					}
					if (jsonData.ContainsKey("m_LockFrameRate"))
					{
						m_LockFrameRate = (int)jsonData["m_LockFrameRate"];
					}
					if (jsonData.ContainsKey("m_LodDistance"))
					{
						m_LodDistance = (int)jsonData["m_LodDistance"];
					}
					else
					{
						m_LodDistance = Tools.GetDefaultLodDistance(m_PictureQuality);
					}
					if (jsonData.ContainsKey("openShadow"))
					{
						openShadow = (int)jsonData["openShadow"];
					}
					else
					{
						openShadow = Tools.GetDefaultShadowEnable(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_VolumetricLight"))
					{
						m_VolumetricLight = (int)jsonData["m_VolumetricLight"];
					}
					else
					{
						m_VolumetricLight = Tools.GetDefaultVolumetricLight(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_SSS"))
					{
						m_SSS = (int)jsonData["m_SSS"];
					}
					else
					{
						m_SSS = Tools.GetDefaultSSS(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_LoadMoreMap"))
					{
						m_LoadMoreMap = (int)jsonData["m_LoadMoreMap"];
					}
					else
					{
						m_LoadMoreMap = Tools.GetDefaultLoadMoreMap(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_screenPercentage"))
					{
						m_screenPercentage = (int)jsonData["m_screenPercentage"];
					}
					else
					{
						m_screenPercentage = Tools.GetDefaultFenBianLv(m_PictureQuality);
					}
					if (jsonData.ContainsKey("isCustom"))
					{
						isCustom = (bool)jsonData["isCustom"];
					}
					else
					{
						isCustom = false;
					}
					if (jsonData.ContainsKey("m_grassDensity"))
					{
						m_grassDensity = (int)jsonData["m_grassDensity"];
					}
					else
					{
						m_grassDensity = Tools.GetDefaultGrassDensity(m_PictureQuality);
					}
					if (jsonData.ContainsKey("openDebug"))
					{
						openDebug = (bool)jsonData["openDebug"];
					}
					else
					{
						openDebug = false;
					}
					if (jsonData.ContainsKey("open2DHPBar"))
					{
						open2DHPBar = (bool)jsonData["open2DHPBar"];
					}
					else
					{
						open2DHPBar = Tools.GetDefault2DHpBarEnable(m_PictureQuality);
					}
					if (jsonData.ContainsKey("hideAttriTip"))
					{
						hideAttriTip = (bool)jsonData["hideAttriTip"];
					}
					else
					{
						hideAttriTip = false;
					}
					if (jsonData.ContainsKey("npcloadDis"))
					{
						npcloadDis = (int)jsonData["npcloadDis"];
					}
					else
					{
						npcloadDis = 0;
					}
					if (jsonData.ContainsKey("atliasing"))
					{
						atliasing = (int)jsonData["atliasing"];
					}
					else
					{
						atliasing = Tools.GetDefaultAntialiasingNew();
					}
					if (jsonData.ContainsKey("fxaa"))
					{
						fxaa = (int)jsonData["fxaa"];
					}
					else
					{
						fxaa = Tools.GetDefaultFXAA();
					}
					if (jsonData.ContainsKey("lockView"))
					{
						lockView = (int)jsonData["lockView"];
					}
					else
					{
						lockView = 0;
					}
					if (jsonData.ContainsKey("skillKeyScale"))
					{
						skillKeyScale = (int)jsonData["skillKeyScale"];
					}
					else
					{
						skillKeyScale = 0;
					}
					if (jsonData.ContainsKey("fontSize"))
					{
						fontSize = (int)jsonData["fontSize"];
					}
					else
					{
						fontSize = 100;
					}
					if (jsonData.ContainsKey("closeChatBubble"))
					{
						closeChatBubble = (bool)jsonData["closeChatBubble"];
					}
					else
					{
						closeChatBubble = false;
					}
					if (jsonData.ContainsKey("m_TextureFilter"))
					{
						m_TextureFilter = (int)jsonData["m_TextureFilter"];
					}
					else
					{
						m_TextureFilter = Tools.GetDefaultTextureFilter(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_MeshQuality"))
					{
						m_MeshQuality = (int)jsonData["m_MeshQuality"];
					}
					else
					{
						m_MeshQuality = Tools.GetDefaultMeshQuality(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_SSR"))
					{
						m_SSR = (int)jsonData["m_SSR"];
					}
					else
					{
						m_SSR = Tools.GetDefaultSSR(m_PictureQuality);
					}
					if (jsonData.ContainsKey("m_AutoSave"))
					{
						m_AutoSave = (int)jsonData["m_AutoSave"];
					}
					else
					{
						m_AutoSave = 0;
					}
					if (jsonData.ContainsKey("m_bNoCache"))
					{
						m_bNoCache = (int)jsonData["m_bNoCache"];
					}
					else
					{
						m_bNoCache = 1;
					}
					isStartNoCache = m_bNoCache == 1;
					if (jsonData.ContainsKey("m_ShuBiaoLingMingDu"))
					{
						m_ShuBiaoLingMingDu = (int)jsonData["m_ShuBiaoLingMingDu"];
					}
					else
					{
						m_ShuBiaoLingMingDu = 50;
					}
					if (jsonData.ContainsKey("m_GuangBiaoSuDu"))
					{
						m_GuangBiaoSuDu = (int)jsonData["m_GuangBiaoSuDu"];
					}
					else
					{
						m_GuangBiaoSuDu = 50;
					}
					if (jsonData.ContainsKey("m_ShiJiaoSuDu"))
					{
						m_ShiJiaoSuDu = (int)jsonData["m_ShiJiaoSuDu"];
					}
					else
					{
						m_ShiJiaoSuDu = 50;
					}
					if (jsonData.ContainsKey("m_CameraMoveSpeed"))
					{
						m_CameraMoveSpeed = (int)jsonData["m_CameraMoveSpeed"];
					}
					else
					{
						m_CameraMoveSpeed = 50;
					}
					if (jsonData.ContainsKey("m_FogQuality"))
					{
						m_FogQuality = (int)jsonData["m_FogQuality"];
					}
					else
					{
						m_FogQuality = Tools.GetDefaultFogQuality(m_PictureQuality);
					}
					if (AppGame.Instance.IsPC)
					{
						Singleton<InputKit>.Instance.InitKey(jsonData);
					}
					if (jsonData.Keys.Contains("bagAutoTidy"))
					{
						bagAutoTidy = (bool)jsonData["bagAutoTidy"];
					}
					if (jsonData.Keys.Contains("m_LockCameraView"))
					{
						AppGame.Instance.m_LockCameraView = (bool)jsonData["m_LockCameraView"];
					}
					m_LockCameraView = AppGame.Instance.m_LockCameraView;
					if (jsonData.Keys.Contains("m_AchievementList"))
					{
						AppGame.Instance.m_AchievementList = JsonMapper.ToObject<List<long>>(jsonData["m_AchievementList"].ToString());
					}
					if (jsonData.Keys.Contains("m_Diff1Complete"))
					{
						m_Diff1Complete = (bool)jsonData["m_Diff1Complete"];
					}
					if (jsonData.Keys.Contains("m_Diff2Complete"))
					{
						m_Diff2Complete = (bool)jsonData["m_Diff2Complete"];
					}
					if (jsonData.Keys.Contains("m_Diff3Complete"))
					{
						m_Diff3Complete = (bool)jsonData["m_Diff3Complete"];
					}
					if (jsonData.Keys.Contains("m_Diff4Complete"))
					{
						m_Diff4Complete = (bool)jsonData["m_Diff4Complete"];
					}
					if (jsonData.Keys.Contains("m_Diff5Complete"))
					{
						m_Diff5Complete = (bool)jsonData["m_Diff5Complete"];
					}
					if (jsonData.Keys.Contains("showRightTip"))
					{
						AppGame.Instance.showRightTip = (bool)jsonData["showRightTip"];
					}
					if (jsonData.Keys.Contains("showHeadIcon"))
					{
						AppGame.Instance.showHeadIcon = (bool)jsonData["showHeadIcon"];
					}
					if (jsonData.Keys.Contains("autoTalk"))
					{
						AppGame.Instance.autoTalk = (bool)jsonData["autoTalk"];
					}
					if (jsonData.Keys.Contains("shoubingViewReverse_lr"))
					{
						AppGame.Instance.shoubingViewReverse_lr = (bool)jsonData["shoubingViewReverse_lr"];
					}
					if (jsonData.Keys.Contains("shoubingViewReverse_ud"))
					{
						AppGame.Instance.shoubingViewReverse_ud = (bool)jsonData["shoubingViewReverse_ud"];
					}
					if (jsonData.Keys.Contains("openBgm"))
					{
						AppGame.Instance.openBgm = (bool)jsonData["openBgm"];
					}
					if (jsonData.Keys.Contains("m_CameraLockSystem"))
					{
						AppGame.Instance.m_CameraLockSystem = (bool)jsonData["m_CameraLockSystem"];
					}
					if (jsonData.Keys.Contains("isJingjianghu"))
					{
						AppGame.Instance.isJingjianghu = (int)jsonData["isJingjianghu"];
					}
					if (jsonData.Keys.Contains("faceDataList"))
					{
						AppGame.Instance.faceDataList = JsonMapper.ToObject<string[]>(jsonData["faceDataList"].ToString());
					}
					if (jsonData.Keys.Contains("faceDataListBeiZhu"))
					{
						AppGame.Instance.faceDataListBeiZhu = JsonMapper.ToObject<string[]>(jsonData["faceDataListBeiZhu"].ToString());
					}
					if (jsonData.Keys.Contains("openDlcs"))
					{
						openDlcs = JsonMapper.ToObject<List<string>>(jsonData["openDlcs"].ToString());
					}
					if (jsonData.Keys.Contains("changeForceInfos"))
					{
						changeForceInfos = JsonMapper.ToObject<List<ChangeForceTime>>(jsonData["changeForceInfos"].ToString());
					}
					if (jsonData.Keys.Contains("defaultShowAnnounce") && jsonData["defaultShowAnnounce"].IsBoolean)
					{
						defaultShowAnnounce = (bool)jsonData["defaultShowAnnounce"];
					}
					if (jsonData.Keys.Contains("useModels"))
					{
						useModels = JsonMapper.ToObject<List<ModID>>(jsonData["useModels"].ToString());
						foreach (ModID useModel in useModels)
						{
							useModel.modId = 0;
						}
					}
					if (jsonData.Keys.Contains("gameWin"))
					{
						gameWin = (bool)jsonData["gameWin"];
					}
					if (AppGame.Instance.m_MobileTest)
					{
						if (jsonData.Keys.Contains("viewDistance"))
						{
							viewDistanceIndex = (int)jsonData["viewDistance"];
						}
						else
						{
							viewDistanceIndex = -1;
						}
					}
					if (jsonData.Keys.Contains("itemListByKey"))
					{
						itemListByKey = JsonMapper.ToObject<List<long>>(jsonData["itemListByKey"].ToString());
					}
					autoPick = false;
					if (jsonData.Keys.Contains("autoPick"))
					{
						autoPick = (bool)jsonData["autoPick"];
					}
					pressToSkipChat = true;
					if (jsonData.Keys.Contains("pressToSkipChat"))
					{
						pressToSkipChat = (bool)jsonData["pressToSkipChat"];
					}
					addTalentPoint = 0;
					if (jsonData.Keys.Contains("addTalentPoint"))
					{
						addTalentPoint = (int)jsonData["addTalentPoint"];
					}
				}
				catch (Exception ex2)
				{
					UploadFile.SendClientErrorInfo($"ErrorLogReceived gameVersion:{Tools.gameVersion}; ReadLocalFile part2 error:{ex2.ToString() + ex2.StackTrace.ToString()}");
					if (Debuger.EnableLog)
					{
						Debuger.LogError(ex2);
					}
				}
				finally
				{
					binaryReader?.Close();
					fileStream.Close();
				}
			}
		}
		else
		{
			SaveLocalFile();
			ReadLocalFile();
			if (Debuger.EnableLog)
			{
				Debuger.LogError("文件没找到");
			}
		}
		m_bShowJoyStickAlways = false;
		AppGame.Instance.SetPictureQuality(m_PictureQuality);
		AppGame.Instance.SetFrameLock(m_FrameLocked);
	}

	public static void InitLocalFileCheck()
	{
		string sourceDir = Path.Combine(Application.dataPath, "Local");
		string text = Path.Combine(Application.dataPath, "Save2");
		string sourceDir2 = Path.Combine(text, "Auto");
		string persistentDataPath = Application.persistentDataPath;
		CopySpecificFile(sourceDir, "localfile");
		CopyDirectoryFiles(text, Path.Combine(persistentDataPath, "Save2"));
		CopyDirectoryFiles(sourceDir2, Path.Combine(persistentDataPath, "Save2/Auto"));
		saveInPersistentDataPath = true;
	}

	private static void CopySpecificFile(string sourceDir, string specificFileName)
	{
		string text = Path.Combine(sourceDir, specificFileName);
		string text2 = Path.Combine(Application.persistentDataPath, "Local");
		string text3 = Path.Combine(text2, specificFileName);
		if (!File.Exists(text))
		{
			return;
		}
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		if (File.Exists(text3))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("Specific file does alreay exist: " + text3);
			}
			return;
		}
		try
		{
			File.Copy(text, text3);
			if (Debuger.EnableLog)
			{
				Debuger.Log("Specific file Copyed: " + text + " to " + text3);
			}
		}
		catch (IOException ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Could not move specific file: " + ex.Message);
			}
		}
	}

	private static bool CopyDirectoryFiles(string sourceDir, string targetDir)
	{
		if (!Directory.Exists(sourceDir))
		{
			return true;
		}
		if (!Directory.Exists(targetDir))
		{
			Directory.CreateDirectory(targetDir);
		}
		string text = Path.Combine(Application.persistentDataPath, "SaveOldBackup");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string[] files = Directory.GetFiles(sourceDir);
		foreach (string text2 in files)
		{
			string fileName = Path.GetFileName(text2);
			string text3 = Path.Combine(targetDir, fileName);
			string destFileName = Path.Combine(text, fileName);
			if (File.Exists(text3))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarning("File already exists, skipping: " + text3);
				}
				continue;
			}
			try
			{
				File.Copy(text2, text3);
				if (Debuger.EnableLog)
				{
					Debuger.Log("File Copyed: " + text2 + " to " + text3);
				}
				File.Copy(text2, destFileName);
				File.Delete(text2);
			}
			catch (IOException ex)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("Could not move file: " + ex.Message);
				}
				return false;
			}
		}
		return true;
	}

	public void SaveLocalFile()
	{
		try
		{
			string path = GetLocalPath() + localfile;
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			using FileStream fileStream = new FileStream(path, FileMode.Create);
			using BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			if (fileStream == null)
			{
				return;
			}
			JsonData jsonData = new JsonData();
			if (!string.IsNullOrEmpty(m_bUsername))
			{
				jsonData["username"] = m_bUsername;
			}
			if (!string.IsNullOrEmpty(m_bPassword))
			{
				jsonData["ps"] = m_bPassword;
			}
			jsonData["IsHighP"] = m_bIsHighP;
			jsonData["pictureQuality2"] = (int)m_PictureQuality;
			jsonData["showJoyStickAlways"] = m_bShowJoyStickAlways;
			jsonData["openPeiYin"] = MbOpenPeiYin;
			jsonData["ShiMing"] = m_bShiMing;
			jsonData["BirthDay"] = m_BirthDay;
			jsonData["frameLocked"] = m_FrameLocked;
			jsonData["music"] = m_musicVolume;
			jsonData["sound"] = m_soundVolume;
			jsonData["m_yuyingVolume"] = m_yuyingVolume;
			jsonData["dbVersion"] = AppGame.Instance.dbVersion;
			jsonData["achieve"] = JsonMapper.ToJson(AchieveManager.Instance.achieve_progress);
			foreach (KeyValuePair<int, List<int>> achieve_progresswithgirl in AchieveManager.Instance.achieve_progresswithgirls)
			{
				jsonData[achieve_progresswithgirl.Key.ToString()] = JsonMapper.ToJson(achieve_progresswithgirl.Value);
			}
			jsonData["gameplustime"] = m_GamePlusTime;
			if (AppGame.Instance.IsPC)
			{
				Singleton<InputKit>.Instance.SaveKey(jsonData);
				jsonData["isfullscreen"] = m_IsFullScreen;
				jsonData["m_PIX_VALUE"] = m_PIX_VALUE;
			}
			jsonData["m_HuanJingGuangZheBi"] = m_HuanJingGuangZheBi;
			jsonData["m_JieChuYinYing"] = m_JieChuYinYing;
			jsonData["m_PingMuQuanJuGuangZhao"] = m_PingMuQuanJuGuangZhao;
			jsonData["m_YinYingZhiLiang"] = m_YinYingZhiLiang;
			jsonData["m_KangJuChi"] = m_KangJuChi;
			jsonData["m_VSync"] = m_VSync;
			jsonData["m_DLSS_N"] = m_DLSS;
			jsonData["m_DynamicRes"] = m_DynamicRes;
			jsonData["m_OpenMagicCloth"] = m_OpenMagicCloth;
			jsonData["m_LockFrameRate"] = m_LockFrameRate;
			jsonData["m_LodDistance"] = m_LodDistance;
			jsonData["m_VolumetricLight"] = m_VolumetricLight;
			jsonData["m_SSS"] = m_SSS;
			jsonData["m_TextureFilter"] = m_TextureFilter;
			jsonData["m_MeshQuality"] = m_MeshQuality;
			jsonData["m_SSR"] = m_SSR;
			jsonData["m_FogQuality"] = m_FogQuality;
			jsonData["m_LoadMoreMap"] = m_LoadMoreMap;
			jsonData["m_screenPercentage"] = m_screenPercentage;
			jsonData["isCustom"] = isCustom;
			jsonData["m_grassDensity"] = m_grassDensity;
			jsonData["openShadow"] = openShadow;
			jsonData["openDebug"] = openDebug;
			jsonData["open2DHPBar"] = open2DHPBar;
			jsonData["atliasing"] = atliasing;
			jsonData["fxaa"] = fxaa;
			jsonData["lockView"] = lockView;
			jsonData["skillKeyScale"] = skillKeyScale;
			jsonData["fontSize"] = fontSize;
			jsonData["closeChatBubble"] = closeChatBubble;
			jsonData["hideAttriTip"] = hideAttriTip;
			jsonData["npcloadDis"] = npcloadDis;
			jsonData["m_AutoSave"] = m_AutoSave;
			jsonData["m_bNoCache"] = m_bNoCache;
			jsonData["m_ShuBiaoLingMingDu"] = m_ShuBiaoLingMingDu;
			jsonData["m_GuangBiaoSuDu"] = m_GuangBiaoSuDu;
			jsonData["m_ShiJiaoSuDu"] = m_ShiJiaoSuDu;
			jsonData["m_CameraMoveSpeed"] = m_CameraMoveSpeed;
			jsonData["bagAutoTidy"] = bagAutoTidy;
			jsonData["m_LockCameraView"] = AppGame.Instance.m_LockCameraView;
			jsonData["m_Diff1Complete"] = m_Diff1Complete;
			jsonData["m_Diff2Complete"] = m_Diff2Complete;
			jsonData["m_Diff3Complete"] = m_Diff3Complete;
			jsonData["m_Diff4Complete"] = m_Diff4Complete;
			jsonData["m_Diff5Complete"] = m_Diff5Complete;
			if (AppGame.Instance.m_AchievementList.Count > 0)
			{
				jsonData["m_AchievementList"] = JsonMapper.ToJson(AppGame.Instance.m_AchievementList);
			}
			jsonData["showRightTip"] = AppGame.Instance.showRightTip;
			jsonData["showHeadIcon"] = AppGame.Instance.showHeadIcon;
			jsonData["autoTalk"] = AppGame.Instance.autoTalk;
			jsonData["shoubingViewReverse_lr"] = AppGame.Instance.shoubingViewReverse_lr;
			jsonData["shoubingViewReverse_ud"] = AppGame.Instance.shoubingViewReverse_ud;
			jsonData["openBgm"] = AppGame.Instance.openBgm;
			jsonData["isJingjianghu"] = AppGame.Instance.isJingjianghu;
			jsonData["m_CameraLockSystem"] = AppGame.Instance.m_CameraLockSystem;
			jsonData["faceDataList"] = JsonMapper.ToJson(AppGame.Instance.faceDataList);
			jsonData["faceDataListBeiZhu"] = JsonMapper.ToJson(AppGame.Instance.faceDataListBeiZhu);
			jsonData["openDlcs"] = JsonMapper.ToJson(openDlcs);
			jsonData["changeForceInfos"] = JsonMapper.ToJson(changeForceInfos);
			jsonData["defaultShowAnnounce"] = defaultShowAnnounce;
			jsonData["useModels"] = JsonMapper.ToJson(useModels);
			jsonData["gameWin"] = gameWin;
			if (AppGame.Instance.m_MobileTest && viewDistanceIndex > -1)
			{
				jsonData["viewDistance"] = viewDistanceIndex;
			}
			if (itemListByKey.Count > 0)
			{
				jsonData["itemListByKey"] = JsonMapper.ToJson(itemListByKey);
			}
			jsonData["autoPick"] = autoPick;
			jsonData["pressToSkipChat"] = pressToSkipChat;
			if (addTalentPoint > 0)
			{
				jsonData["addTalentPoint"] = addTalentPoint;
			}
			string value = jsonData.ToJson();
			binaryWriter.Write(value);
			binaryWriter.Flush();
			fileStream.Flush();
			binaryWriter.Close();
			fileStream.Close();
		}
		catch (Exception ex)
		{
			UploadFile.SendClientErrorInfo($"ErrorLogReceived gameVersion:{Tools.gameVersion}; SaveLocalFile error:{ex.ToString() + ex.StackTrace.ToString()}");
			if (Debuger.EnableLog)
			{
				Debuger.LogError(ex);
			}
		}
	}

	public static string GetAutoSavePath()
	{
		string text = GetSavePath() + "Auto/";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static string GetLocalPath()
	{
		if (saveInPersistentDataPath)
		{
			return Application.persistentDataPath + "/Local/";
		}
		return Application.dataPath + "/Local/";
	}

	public static string GetSavePath()
	{
		if (saveInPersistentDataPath)
		{
			return Application.persistentDataPath + "/Save2/";
		}
		return Application.dataPath + "/Save2/";
	}

	public static string GetDBPersistentDataPath()
	{
		return Application.persistentDataPath + "/DB/";
	}

	public FileInfoItemData InitFileInfo(string filename)
	{
		FileInfoItemData obj = new FileInfoItemData
		{
			name = WorldManager.Instance.m_PlayerEntity.m_name,
			saveTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
			gameTime = AppGame.Instance.GetRealGamePassTime(),
			bNull = false
		};
		Vector3 position = PlayerController.Instance.transform.position;
		obj.posX = position.x;
		obj.posZ = position.z;
		obj.filename = filename;
		return obj;
	}

	public void WriteLogFile(string str)
	{
		string text = GetSavePath() + logfilename;
		if (!File.Exists(text))
		{
			File.WriteAllText(text, str);
		}
		else if (new FileInfo(text).Length > 31457280)
		{
			File.WriteAllText(text, str);
		}
		else
		{
			File.AppendAllText(text, str);
		}
	}

	public void Save(FileInfoItemData fi, bool isAuto = false, bool isYun = false, bool isThreadSave = false)
	{
		string path = GetSavePath() + fi.filename;
		if (isAuto)
		{
			path = GetAutoSavePath() + fi.filename;
		}
		if (isYun)
		{
			path = GetSavePath() + fi.filename + "_Y";
		}
		string text = path + ".json.tmp";
		try
		{
			using (Maker.Auto())
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Restart();
				byte[] jsonBytes = BuildSaveJsonBytes(fi, stopwatch);
				byte[] metaBytes = BuildSaveMetaBytes(fi, stopwatch);
				WriteSaveFilesSync(path, text, jsonBytes, metaBytes);
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat($"Save WriteFile Cost {stopwatch.ElapsedMilliseconds} ms");
				}
			}
		}
		catch (Exception ex2)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("saving error " + ex2.Message + "\n This came from \n" + ex2.StackTrace);
			}
			UnityEngine.Debug.LogException(ex2);
			UnityEngine.Debug.LogException(new Exception("存档发生了错误 \n" + ex2.Message + "\n" + ex2.StackTrace));
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch (Exception ex3)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("删除json文件失败: " + ex3.Message);
				}
			}
		}
	}

	private byte[] BuildSaveJsonBytes(FileInfoItemData fi, Stopwatch stopwatch)
	{
		PlayerController.Instance.Sync2Entity();
		using MemoryStream stream = new MemoryStream();
		using (JsonStreamWriter writer = new JsonStreamWriter(stream, Encoding.UTF8))
		{
			JsonWriter jsonWriter = new JsonWriter(writer);
			jsonWriter.PrettyPrint = true;
			JsonWriterWrap jsonWriterWrap = new JsonWriterWrap();
			jsonWriterWrap.jsonWriter = jsonWriter;
			jsonWriterWrap.WriteObjectStart();
			jsonWriterWrap.WriteProperty("playername", WorldManager.Instance.m_PlayerEntity.m_name);
			jsonWriterWrap.WriteProperty("saveTime", fi.saveTime);
			jsonWriterWrap.WriteProperty("gameTime", fi.gameTime);
			jsonWriterWrap.WriteProperty("filename", fi.filename);
			jsonWriterWrap.WriteProperty("posX", fi.posX);
			jsonWriterWrap.WriteProperty("posZ", fi.posZ);
			jsonWriterWrap.WriteProperty("gameVersion", Tools.gameVersion);
			jsonWriterWrap.WriteProperty("dbVersion", AppGame.Instance.dbVersion);
			jsonWriterWrap.WriteProperty("m_GameDiff", (int)m_GameDiff);
			jsonWriterWrap.WriteProperty("m_volumeGlobal", m_volumeGlobal);
			jsonWriterWrap.WriteProperty("triggerMusic", specialMapMusic);
			jsonWriterWrap.WriteProperty("m_DLC_version", m_DLC_version);
			jsonWriterWrap.WriteProperty("m_playerRoleType", (int)m_playerRoleType);
			jsonWriterWrap.WriteProperty("m_playerTitleId", m_playerTitleId);
			jsonWriterWrap.WriteProperty("m_ItemIdGenerator", Item.m_ItemIdGenerator);
			Dialoguelist.Save(jsonWriterWrap);
			SpellPrototype.Save(jsonWriterWrap);
			SpellEffect.Save(jsonWriterWrap);
			MiJiPage.Save(jsonWriterWrap);
			if (EntrustManager.m_CanFiniseEntrustKeys.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_CanFiniseEntrustKeys", EntrustManager.m_CanFiniseEntrustKeys);
			}
			if (EntrustManager.m_LifeSkillUseCount.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_LifeSkillUseCount", EntrustManager.m_LifeSkillUseCount);
			}
			if (EntrustManager.m_EntrustWinedNpc.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_EntrustWinedNpc", EntrustManager.m_EntrustWinedNpc);
			}
			if (EntrustManager.m_EntrustKilledNpc.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_EntrustKilledNpc", EntrustManager.m_EntrustKilledNpc);
			}
			if (WorldManager.Instance.m_DeadEntityInfoDir.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_DeadEntityInfoDir", WorldManager.Instance.m_DeadEntityInfoDir);
			}
			if (WorldManager.Instance.m_CustomSpellSfx.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_CustomSpellSfx", WorldManager.Instance.m_CustomSpellSfx);
			}
			if (WorldManager.Instance.m_CustomWeaponSfx.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_CustomWeaponSfx", WorldManager.Instance.m_CustomWeaponSfx);
			}
			if (WorldManager.Instance.m_CustomQingGongAnim.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_CustomQingGongAnim", WorldManager.Instance.m_CustomQingGongAnim.Values.ToList());
			}
			if (ItemStorage.m_itemRandomCreateCount.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_itemRandomCreateCount", ItemStorage.m_itemRandomCreateCount);
			}
			jsonWriterWrap.WriteProperty("SHCS", WorldManager.Instance.m_SceneHourChangeStarted);
			jsonWriterWrap.WriteProperty("characterLine", WorldManager.Instance.m_CharacterLine);
			jsonWriterWrap.WriteProperty("CurGameType", (int)AppGame.Instance.CurGameType);
			jsonWriterWrap.WriteProperty("xiaonejianghu", AppGame.Instance.IsXiaNeJianHu);
			jsonWriterWrap.WriteProperty("zhenshijianghu", AppGame.Instance.IsZhenShiJiangHu);
			jsonWriterWrap.WriteProperty("m_CurrentDiffWin", WorldManager.Instance.m_CurrentDiffWin);
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData("playerentity");
			jsonWriterWrap2.WriteObjectStart();
			JsonWriterWrap jsonWriterWrap3 = jsonWriterWrap2.NewJsonData(WorldManager.Instance.m_PlayerEntity.guid.ToString());
			jsonWriterWrap3.WriteObjectStart();
			WorldManager.Instance.m_PlayerEntity.Save(jsonWriterWrap3);
			jsonWriterWrap3.WriteEndObject();
			jsonWriterWrap2.WriteEndObject();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat($"Save playerentity Cost {stopwatch.ElapsedMilliseconds} ms");
			}
			List<long> list = new List<long>();
			Dictionary<long, long> dictionary = new Dictionary<long, long>();
			JsonWriterWrap jsonWriterWrap4 = jsonWriterWrap.NewJsonData("Entitys");
			jsonWriterWrap4.WriteObjectStart();
			foreach (KeyValuePair<long, UnitEntity> item in WorldManager.Instance.GetEntityDir())
			{
				try
				{
					NpcEntity npcEntity = item.Value as NpcEntity;
					if (item.Value.IsNeedSave())
					{
						JsonWriterWrap jsonWriterWrap5 = jsonWriterWrap4.NewJsonData(item.Value.guid.ToString());
						jsonWriterWrap5.WriteObjectStart();
						UnitEntity value = item.Value;
						if (npcEntity != null && npcEntity.m_UnitController != null)
						{
							npcEntity.m_UnitController.Sync();
						}
						value.Save(jsonWriterWrap5);
						jsonWriterWrap5.WriteEndObject();
						list.Add(item.Value.guid);
					}
					if (npcEntity != null && item.Key != npcEntity.protoGuid && npcEntity.protoGuid != 0L)
					{
						dictionary.Add(item.Key, npcEntity.protoGuid);
					}
				}
				catch (Exception ex)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("entity {0} save error", item.Key);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat(ex.StackTrace);
					}
					throw ex;
				}
			}
			jsonWriterWrap4.WriteEndObject();
			jsonWriterWrap.WritePropertyJson("allentityids", list);
			jsonWriterWrap.WritePropertyJson("npcGuidProidDic", dictionary);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat($"Save saveEntitys Cost {stopwatch.ElapsedMilliseconds} ms");
			}
			jsonWriterWrap.WriteProperty("currentDistanceIndex", MainView.instance.currentInteractSelectIndex);
			Singleton<ShopStoreSystem>.Instance.Save(jsonWriterWrap);
			Singleton<ArtistrySystem>.Instance.Save(jsonWriterWrap);
			RelationShipManager.Instance.Save(jsonWriterWrap);
			Singleton<NpcBubbleChatRegulator>.Instance.Save(jsonWriterWrap);
			TeamManager.Instance.Save(jsonWriterWrap);
			RefreshManager.Instance.Save(jsonWriterWrap);
			RandomNpcManager.Instance.Save(jsonWriterWrap);
			ConditionPrototype.Save(jsonWriterWrap);
			MonoSingleton<ShotcutExecuter>.Instance.Save(jsonWriterWrap);
			Singleton<SystemState>.Instance.Save(jsonWriterWrap);
			Singleton<SectSystem>.Instance.Save(jsonWriterWrap);
			Singleton<MapAreaEventManager>.Instance.Save(jsonWriterWrap);
			Singleton<XuanShangManager>.Instance.Save(jsonWriterWrap);
			Singleton<VirtualEventManager>.Instance.Save(jsonWriterWrap);
			Singleton<BuYeJingManager>.Instance.Save(jsonWriterWrap);
			GrowManager.Instance.Save(jsonWriterWrap);
			Singleton<EntrustGlobalManager>.Instance.Save(jsonWriterWrap);
			Singleton<XiaYunLuManager>.Instance.Save(jsonWriterWrap);
			Singleton<ShangChengManager>.Instance.Save(jsonWriterWrap);
			Singleton<FuBenManager>.Instance.Save(jsonWriterWrap);
			Singleton<MenPaiManager>.Instance.Save(jsonWriterWrap);
			Singleton<MenPaiZhongMenDaBiManager>.Instance?.Save(jsonWriterWrap);
			Singleton<MenPaiWarManager>.Instance?.Save(jsonWriterWrap);
			XunWenManager.Instance.Save(jsonWriterWrap);
			Singleton<WordEntryGlobalManager>.Instance.Save(jsonWriterWrap);
			Singleton<JailManager>.Instance.Save(jsonWriterWrap);
			Singleton<QingLouManager>.Instance?.Save(jsonWriterWrap);
			Singleton<NpcConditionalDialogueManager>.Instance?.Save(jsonWriterWrap);
			Singleton<GameManualManager>.Instance?.Save(jsonWriterWrap);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat($"Save Managers Cost {stopwatch.ElapsedMilliseconds} ms");
			}
			jsonWriterWrap.WriteEndObject();
		}
		return stream.ToArray();
	}

	private byte[] BuildSaveMetaBytes(FileInfoItemData fi, Stopwatch stopwatch)
	{
		string playerName = WorldManager.Instance.m_PlayerEntity.m_name;
		string gameVersion = Tools.gameVersion.ToString();
		QuestLog doingQuestLogByRootId = WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingQuestLogByRootId(WorldManager.Instance.m_PlayerEntity.m_Quest.LockMainQuestRootId);
		long num = 0L;
		num = doingQuestLogByRootId?.m_questPro.Id ?? ((WorldManager.Instance.m_PlayerEntity.m_Quest.m_WaitAutoAcceptQuestIds.Count <= 0) ? 0 : (QuestPrototype.GetInfoById(WorldManager.Instance.m_PlayerEntity.m_Quest.m_WaitAutoAcceptQuestIds[0])?.Id ?? 0));
		fi.maintaskName = num.ToString();
		fi.modelId = WorldManager.Instance.m_PlayerEntity.modelClothesId;
		fi.gameType = AppGame.Instance.CurGameType;
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat($"Save CollectData Cost {stopwatch.ElapsedMilliseconds} ms");
		}
		stopwatch.Restart();
		using MemoryStream stream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(stream))
		{
			binaryWriter.Write(playerName);
			binaryWriter.Write(fi.saveTime);
			binaryWriter.Write(fi.gameTime.ToString());
			binaryWriter.Write(fi.posX.ToString());
			binaryWriter.Write(fi.posZ.ToString());
			binaryWriter.Write(fi.filename);
			binaryWriter.Write(gameVersion);
			int gameDiff = (int)m_GameDiff;
			binaryWriter.Write(gameDiff.ToString());
			binaryWriter.Write(fi.modelId.ToString());
			binaryWriter.Write(fi.maintaskName);
			if (Tools.gameVersion >= 77)
			{
				gameDiff = (int)fi.gameType;
				binaryWriter.Write(gameDiff.ToString());
			}
			binaryWriter.Flush();
		}
		return stream.ToArray();
	}

	private static void WriteSaveFilesSync(string path, string tmpJsonPath, byte[] jsonBytes, byte[] metaBytes)
	{
		File.WriteAllBytes(tmpJsonPath, jsonBytes);
		string text2 = path + ".json";
		if (File.Exists(text2))
		{
			File.Delete(text2);
		}
		File.Move(tmpJsonPath, text2);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.WriteAllBytes(path, metaBytes);
	}

	public const string AutoSlotFileName = "savefile7";

	public const int AutoSlotIndex = 7;

	public static string GetAutoSlotPath()
	{
		return GetSavePath() + AutoSlotFileName;
	}

	public bool IsAutoSlotSaveDone => m_AutoSlotDone.WaitOne(0);

	public Exception AutoSlotError => m_AutoSlotError;

	public void WaitForAutoSlotSave(int timeoutMs = 15000)
	{
		Thread thread;
		lock (m_AutoSlotLock)
		{
			thread = m_AutoSlotThread;
		}
		if (thread != null && thread.IsAlive)
		{
			thread.Join(timeoutMs);
		}
	}

	public void SaveAutoSlotAsync(FileInfoItemData fi)
	{
		SaveAsync(fi, GetAutoSlotPath());
	}

	public void SaveHistoryAsync(FileInfoItemData fi)
	{
		SaveAsync(fi, GetAutoSavePath() + fi.filename);
	}

	private void SaveAsync(FileInfoItemData fi, string path)
	{
		WaitForAutoSlotSave();
		if (!IsAutoSlotSaveDone)
		{
			return;
		}
		byte[] jsonBytes;
		byte[] metaBytes;
		try
		{
			using (Maker.Auto())
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Restart();
				jsonBytes = BuildSaveJsonBytes(fi, stopwatch);
				metaBytes = BuildSaveMetaBytes(fi, stopwatch);
			}
		}
		catch (Exception ex)
		{
			m_AutoSlotError = ex;
			return;
		}
		m_AutoSlotDone.Reset();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				WriteAtomic(path + ".json", jsonBytes);
				WriteAtomic(path, metaBytes);
				m_AutoSlotError = null;
			}
			catch (Exception ex2)
			{
				m_AutoSlotError = ex2;
			}
			finally
			{
				m_AutoSlotDone.Set();
			}
		});
		thread.IsBackground = true;
		thread.Name = "AutoSlotSave";
		lock (m_AutoSlotLock)
		{
			m_AutoSlotThread = thread;
		}
		thread.Start();
	}

	private static void WriteAtomic(string path, byte[] bytes)
	{
		string text = path + ".tmp";
		File.WriteAllBytes(text, bytes);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Move(text, path);
	}

	public async void Load(string path, JsonData preParseJsonData = null)
	{
		LoadingView.m_LoadTeleport = false;
		HintUILayer.Instance.PushForm("LoadingView");
		ClearData();
		Time.timeScale = 1f;
		IsLoadingData = true;
		JsonData jsonData = null;
		if (preParseJsonData != null)
		{
			jsonData = preParseJsonData;
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("Load From preParseJsonData");
			}
		}
		else if (File.Exists(path))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("Load From Path");
			}
			using FileStream input = new FileStream(path, FileMode.Open);
			using BinaryReader binaryReader = new BinaryReader(input);
			try
			{
				FileInfoItemData fileInfoItemData = new FileInfoItemData();
				fileInfoItemData.name = binaryReader.ReadString();
				fileInfoItemData.saveTime = binaryReader.ReadString();
				fileInfoItemData.gameTime = float.Parse(binaryReader.ReadString());
				fileInfoItemData.posX = float.Parse(binaryReader.ReadString());
				fileInfoItemData.posZ = float.Parse(binaryReader.ReadString());
				fileInfoItemData.filename = binaryReader.ReadString();
				int result = 76;
				try
				{
					string text = binaryReader.ReadString();
					if (!int.TryParse(text, out result))
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogWarning($"Failed to parse save file version '{text}'. Assuming old format ({76}).");
						}
						result = 76;
					}
				}
				catch (EndOfStreamException)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogWarning("Save file ended unexpectedly early while reading version. Assuming old format (" + 76 + ").");
					}
					result = 76;
				}
				fileInfoItemData.saveFileVersion = result;
				string text2 = binaryReader.ReadString();
				int result2 = 0;
				if (int.TryParse(text2, out result2))
				{
					fileInfoItemData.gameDiff = (GAME_DIFF)result2;
					int result3 = 0;
					string text3 = binaryReader.ReadString();
					if (int.TryParse(text3, out result3))
					{
						fileInfoItemData.modelId = result3;
						fileInfoItemData.maintaskName = binaryReader.ReadString();
					}
					else
					{
						fileInfoItemData.maintaskName = text3;
					}
				}
				else
				{
					fileInfoItemData.maintaskName = text2;
				}
				if (fileInfoItemData.saveFileVersion >= 77)
				{
					string text4 = binaryReader.ReadString();
					int result4 = 0;
					if (int.TryParse(text4, out result4))
					{
						fileInfoItemData.gameType = (GAME_TYPE)result4;
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogWarning("Could not parse gameType: '" + text4 + "'. Using default value.");
					}
				}
				if (fileInfoItemData.saveFileVersion < 77)
				{
					string json;
					if (binaryReader.BaseStream.Position == binaryReader.BaseStream.Length)
					{
						json = fileInfoItemData.maintaskName;
						fileInfoItemData.maintaskName = "";
					}
					else
					{
						json = binaryReader.ReadString();
					}
					jsonData = JsonMapper.ToObject(json);
				}
				else if (binaryReader.BaseStream.Position == binaryReader.BaseStream.Length)
				{
					if (File.Exists(path + ".json"))
					{
						using StreamReader reader = new StreamReader(path + ".json", Encoding.UTF8);
						jsonData = JsonMapper.ToObject(reader);
					}
					else
					{
						string json2 = binaryReader.ReadString();
						jsonData = JsonMapper.ToObject(json2);
					}
				}
				else
				{
					string json3 = binaryReader.ReadString();
					jsonData = JsonMapper.ToObject(json3);
					if (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length && Debuger.EnableLog)
					{
						Debuger.LogWarning("Unexpected data at end of save file after JSON string.");
					}
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		if (jsonData.Keys.Contains("playerentity"))
		{
			WorldManager.Instance.m_PlayerEntity.LoadUseModId(jsonData["playerentity"]["1"]);
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		FileInfoItemData fileInfoItemData2 = new FileInfoItemData();
		Singleton<EntrustGlobalManager>.Instance.Init();
		if (jsonData.Keys.Contains("maintaskName"))
		{
			fileInfoItemData2.maintaskName = jsonData["maintaskName"].ToString();
		}
		if (jsonData.Keys.Contains("playername"))
		{
			fileInfoItemData2.name = jsonData["playername"].ToString();
		}
		if (jsonData.Keys.Contains("saveTime"))
		{
			fileInfoItemData2.saveTime = jsonData["saveTime"].ToString();
		}
		if (jsonData.Keys.Contains("gameTime"))
		{
			fileInfoItemData2.gameTime = float.Parse(jsonData["gameTime"].ToString());
		}
		if (jsonData.Keys.Contains("posX"))
		{
			fileInfoItemData2.posX = float.Parse(jsonData["posX"].ToString());
		}
		if (jsonData.Keys.Contains("posZ"))
		{
			fileInfoItemData2.posZ = float.Parse(jsonData["posZ"].ToString());
		}
		if (jsonData.Keys.Contains("filename"))
		{
			fileInfoItemData2.filename = jsonData["filename"].ToString();
		}
		if (jsonData.Keys.Contains("gameVersion"))
		{
			saveFileVersion = (int)jsonData["gameVersion"];
			if (AppGame.Instance.forceRewriteSaveFileVersion > 10)
			{
				saveFileVersion = AppGame.Instance.forceRewriteSaveFileVersion;
			}
			VersionChange.Init();
		}
		if (jsonData.Keys.Contains("dbVersion"))
		{
			saveFileDBVersion = (int)jsonData["dbVersion"];
		}
		AppGame.Instance.StopAllCoroutines();
		WorldManager.Instance.StopAllCoroutines();
		RefreshManager.Instance?.StopUpdateRealIE();
		if (jsonData.Keys.Contains("m_GameDiff"))
		{
			m_GameDiff = (GAME_DIFF)(int)jsonData["m_GameDiff"];
			AppGame.Instance.m_GAME_DIFF = m_GameDiff;
		}
		if (jsonData.Keys.Contains("m_volumeGlobal"))
		{
			m_volumeGlobal = float.Parse(jsonData["m_volumeGlobal"].ToString());
		}
		if (jsonData.Keys.Contains("triggerMusic"))
		{
			specialMapMusic = jsonData["triggerMusic"].ToString();
		}
		if (jsonData.Keys.Contains("m_DLC_version"))
		{
			m_DLC_version = (int)jsonData["m_DLC_version"];
		}
		if (jsonData.Keys.Contains("m_playerTitleId"))
		{
			m_playerTitleId = (int)jsonData["m_playerTitleId"];
		}
		if (jsonData.Keys.Contains("m_ItemIdGenerator"))
		{
			Item.m_ItemIdGenerator = ulong.Parse(jsonData["m_ItemIdGenerator"].ToString());
		}
		Dialoguelist.Load(jsonData);
		SpellPrototype.Load(jsonData);
		SpellEffect.Load(jsonData);
		MiJiPage.Load(jsonData);
		if (jsonData.Keys.Contains("m_CanFiniseEntrustKeys"))
		{
			EntrustManager.m_CanFiniseEntrustKeys = JsonMapper.ToObject<List<string>>(jsonData["m_CanFiniseEntrustKeys"].ToString());
		}
		if (jsonData.Keys.Contains("m_LifeSkillUseCount"))
		{
			EntrustManager.m_LifeSkillUseCount = JsonMapper.ToObject<Dictionary<int, int>>(jsonData["m_LifeSkillUseCount"].ToString());
		}
		if (jsonData.Keys.Contains("m_EntrustWinedNpc"))
		{
			EntrustManager.m_EntrustWinedNpc = JsonMapper.ToObject<List<long>>(jsonData["m_EntrustWinedNpc"].ToString());
		}
		if (jsonData.Keys.Contains("m_EntrustKilledNpc"))
		{
			EntrustManager.m_EntrustKilledNpc = JsonMapper.ToObject<List<long>>(jsonData["m_EntrustKilledNpc"].ToString());
		}
		if (jsonData.Keys.Contains("m_DeadEntityInfoDir"))
		{
			WorldManager.Instance.m_DeadEntityInfoDir = JsonMapper.ToObject<Dictionary<long, DeadUnitEntityInfo>>(jsonData["m_DeadEntityInfoDir"].ToString());
			if (WorldManager.Instance.m_DeadEntityInfoDir != null)
			{
				List<long> list = new List<long> { 86001L, 86004L, 86010L, 86007L };
				List<long> list2 = new List<long>();
				foreach (KeyValuePair<long, DeadUnitEntityInfo> item29 in WorldManager.Instance.m_DeadEntityInfoDir)
				{
					if (list.Contains(item29.Value.protoGuid))
					{
						list2.Add(item29.Key);
					}
				}
				foreach (long item30 in list2)
				{
					WorldManager.Instance.m_DeadEntityInfoDir.Remove(item30);
				}
			}
		}
		if (jsonData.Keys.Contains("m_CustomSpellSfx"))
		{
			WorldManager.Instance.m_CustomSpellSfx = JsonMapper.ToObject<Dictionary<long, string>>(jsonData["m_CustomSpellSfx"].ToString());
			foreach (KeyValuePair<long, ItemPrototype> jiNengTeXiao in ItemPrototype.m_JiNengTeXiaoList)
			{
				if (int.TryParse(jiNengTeXiao.Value.miscvalue1, out var result5) && WorldManager.Instance.m_CustomSpellSfx.ContainsKey(result5))
				{
					WorldManager.Instance.m_CustomSpellSfx[result5] = jiNengTeXiao.Value.miscvalue2;
				}
			}
		}
		if (jsonData.Keys.Contains("m_CustomWeaponSfx"))
		{
			WorldManager.Instance.m_CustomWeaponSfx = JsonMapper.ToObject<Dictionary<int, long>>(jsonData["m_CustomWeaponSfx"].ToString());
		}
		WorldManager.Instance.m_CustomQingGongAnim.Clear();
		WorldManager.Instance.m_RepalceQingGongAnimMap.Clear();
		if (jsonData.Keys.Contains("m_CustomQingGongAnim"))
		{
			List<long> itemIds = JsonMapper.ToObject<List<long>>(jsonData["m_CustomQingGongAnim"].ToString());
			WorldManager.Instance.InitReplaceQingGongAnimMap(itemIds);
		}
		if (jsonData.Keys.Contains("m_itemRandomCreateCount"))
		{
			ItemStorage.m_itemRandomCreateCount = JsonMapper.ToObject<Dictionary<long, int>>(jsonData["m_itemRandomCreateCount"].ToString());
		}
		if (jsonData.Keys.Contains("SHCS"))
		{
			WorldManager.Instance.m_SceneHourChangeStarted = (bool)jsonData["SHCS"];
		}
		WorldManager.Instance.m_SceneHourChangeStarted = true;
		if (jsonData.Keys.Contains("characterLine"))
		{
			WorldManager.Instance.m_CharacterLine = (int)jsonData["characterLine"];
		}
		else
		{
			WorldManager.Instance.m_CharacterLine = 1;
		}
		AppGame.Instance.CurGameType = GAME_TYPE.GT_SHUANGWEN;
		if (jsonData.ContainsKey("CurGameType"))
		{
			AppGame.Instance.CurGameType = (GAME_TYPE)(int)jsonData["CurGameType"];
		}
		else
		{
			if (jsonData.Keys.Contains("xiaonejianghu") && (bool)jsonData["xiaonejianghu"])
			{
				AppGame.Instance.CurGameType = GAME_TYPE.GT_XIANE;
			}
			if (jsonData.Keys.Contains("zhenshijianghu") && (bool)jsonData["zhenshijianghu"])
			{
				AppGame.Instance.CurGameType = GAME_TYPE.GT_ZHENSHI;
			}
		}
		AppGame.Instance.UseNewJingMaiSystem = AppGame.Instance.IsZhenShiJiangHu;
		if (jsonData.Keys.Contains("m_CurrentDiffWin"))
		{
			WorldManager.Instance.m_CurrentDiffWin = (bool)jsonData["m_CurrentDiffWin"];
			if (WorldManager.Instance.m_CurrentDiffWin)
			{
				if (AppGame.Instance.m_GAME_DIFF == GAME_DIFF.GD_JIANGHUXIAOZU)
				{
					m_Diff1Complete = true;
				}
				else if (AppGame.Instance.m_GAME_DIFF == GAME_DIFF.GD_WULINXINXIU)
				{
					m_Diff2Complete = true;
				}
				else if (AppGame.Instance.m_GAME_DIFF == GAME_DIFF.GD_WUDAOZONGSHI)
				{
					m_Diff3Complete = true;
				}
				else if (AppGame.Instance.m_GAME_DIFF == GAME_DIFF.GD_GAISHIBAZHU)
				{
					m_Diff4Complete = true;
				}
				else if (AppGame.Instance.m_GAME_DIFF == GAME_DIFF.GD_DUBUTIANXIA)
				{
					m_Diff5Complete = true;
				}
			}
		}
		WorldManager.Instance.BeginGameStripCSV(isNewGame: false);
		if (jsonData.Keys.Contains("m_playerRoleType"))
		{
			m_playerRoleType = (PlayerRoleType)(int)jsonData["m_playerRoleType"];
		}
		if (jsonData.Keys.Contains("playerentity"))
		{
			WorldManager.Instance.m_bEnteredMap = true;
			MySceneManager.Instance.loadRangeBigExtra = 0;
			WorldManager.Instance.InitPlayerEntity();
			WorldManager.Instance.m_PlayerEntity.Load(jsonData["playerentity"]["1"]);
			WorldManager.Instance.LoadSceneFromSave();
			LoadComplete.SetLoginVirtulCamera(enable: false);
		}
		await Task.Yield();
		await Task.Delay(100);
		List<Task> tasks = new List<Task>();
		ConcurrentQueue<string> errorInfo = new ConcurrentQueue<string>();
		ConcurrentQueue<(long, UnitEntity)> addQueue = new ConcurrentQueue<(long, UnitEntity)>();
		if (jsonData.Keys.Contains("allentityids") && jsonData.Keys.Contains("Entitys"))
		{
			Stopwatch npcWatch = new Stopwatch();
			npcWatch.Start();
			WorldManager.Instance.m_EntityDirList.Clear();
			WorldManager.Instance.GetEntityDir().Clear();
			List<long> list3 = JsonMapper.ToObject<List<long>>(jsonData["allentityids"].ToString());
			JsonData entitysData = jsonData["Entitys"];
			Dictionary<long, long> npcGuidProidDic = new Dictionary<long, long>();
			if (jsonData.Keys.Contains("npcGuidProidDic"))
			{
				npcGuidProidDic = JsonMapper.ToObject<Dictionary<long, long>>(jsonData["npcGuidProidDic"].ToString());
			}
			if (list3.Count > 20000 && !RandomNpcManager.Instance.isClear)
			{
				RandomNpcManager.Instance.isClear = true;
			}
			int mineCount = 0;
			int triggerCount = 0;
			int buildCount = 0;
			int npcCount = 0;
			foreach (List<long> item31 in SplitList(list3, 55))
			{
				List<long> temp = item31;
				Task item = Task.Run(delegate
				{
					foreach (long item32 in temp)
					{
						try
						{
							string idStr = item32.ToString();
							JsonData entityData = entitysData[idStr];
							EntityType entityType = EntityType.P_NPC;
							if (entityData.ContainsKey("type"))
							{
								entityType = (EntityType)(int)entityData["type"];
							}
							switch (entityType)
							{
							case EntityType.P_NPC:
							{
								long num = item32;
								if (npcGuidProidDic.ContainsKey(item32))
								{
									num = npcGuidProidDic[item32];
								}
								NpcPrototype infoById = NpcPrototype.GetInfoById(num, mbShowLog: false);
								if (infoById != null && !VersionChange.deleteNpcProList.Contains(num))
								{
									NpcEntity npcEntity = null;
									switch (infoById.NpcSubType)
									{
									case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
									{
										MineEntity mineEntity = new MineEntity();
										mineEntity.Load(entityData);
										npcEntity = mineEntity;
										int num2 = mineCount;
										mineCount = num2 + 1;
										break;
									}
									case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
									{
										TreasureEntity treasureEntity = new TreasureEntity();
										treasureEntity.Load(entityData);
										npcEntity = treasureEntity;
										int num2 = triggerCount;
										triggerCount = num2 + 1;
										break;
									}
									case NpcPrototype.NPC_SUB_TYPE.NST_Build:
									{
										BuildEntity buildEntity = new BuildEntity();
										buildEntity.Load(entityData);
										npcEntity = buildEntity;
										int num2 = buildCount;
										buildCount = num2 + 1;
										break;
									}
									default:
									{
										npcEntity = new NpcEntity(item32, infoById);
										npcEntity.Load(entityData);
										int num2 = npcCount;
										npcCount = num2 + 1;
										break;
									}
									}
									if (npcEntity.m_NpcPrototypeBase != null)
									{
										addQueue.Enqueue((item32, npcEntity));
									}
								}
								break;
							}
							case EntityType.P_TRIGGER:
							{
								AreaTriggerEntity areaTriggerEntity = new AreaTriggerEntity();
								areaTriggerEntity.InitLoad();
								areaTriggerEntity.Load(entityData);
								if (Areatrigger.GetInfoById(areaTriggerEntity.tempid) != null)
								{
									addQueue.Enqueue((item32, areaTriggerEntity));
								}
								break;
							}
							default:
							{
								UnitEntity unitEntity = new UnitEntity();
								unitEntity.Load(entityData);
								addQueue.Enqueue((item32, unitEntity));
								break;
							}
							}
						}
						catch (Exception ex4)
						{
							if (Debuger.EnableLog)
							{
								Debuger.LogErrorFormat("{0} entity load error {1}", item32, ex4);
							}
							errorInfo.Enqueue($"{item32} entity load error {ex4} {ex4.StackTrace}");
						}
					}
				});
				tasks.Add(item);
			}
			await Task.WhenAll(tasks);
			foreach (var addPair in addQueue)
			{
				WorldManager.Instance.AddEntity(addPair.Item1, addPair.Item2);
			}
			WorldManager.Instance.RestoreUnitEntity();
			Debuger.DiagFormat("Load Npc Calc Time : " + npcWatch.ElapsedMilliseconds + "ms");
		}
		if (jsonData.Keys.Contains("currentDistanceIndex"))
		{
			MainView.instance.currentInteractSelectIndex = (int)jsonData["currentDistanceIndex"];
		}
		else
		{
			MainView.instance.currentInteractSelectIndex = 0;
		}
		foreach (Task item33 in tasks)
		{
			if (item33.Exception == null)
			{
				continue;
			}
			foreach (Exception innerException in item33.Exception.InnerExceptions)
			{
				errorInfo.Enqueue(innerException.StackTrace);
			}
		}
		try
		{
			JsonData data = jsonData;
			if (jsonData.ContainsKey("TeamManager"))
			{
				data = jsonData["TeamManager"];
			}
			TeamManager.Instance.Load(data);
		}
		catch (Exception ex2)
		{
			UnityEngine.Debug.LogError(ex2.ToString());
		}
		try
		{
			RelationShipManager.Instance.LoadComplete();
		}
		catch (Exception ex3)
		{
			UnityEngine.Debug.LogError(ex3.ToString());
		}
		tasks.Clear();
		Task item2 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("RefreshManager"))
				{
					data2 = jsonData["RefreshManager"];
				}
				RefreshManager.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item2);
		Task item3 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("ShopStoreSystem"))
				{
					data2 = jsonData["ShopStoreSystem"];
				}
				Singleton<ShopStoreSystem>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item3);
		Task item4 = Task.Run(delegate
		{
			try
			{
				JsonData json4 = jsonData;
				if (jsonData.ContainsKey("ArtistrySystem"))
				{
					json4 = jsonData["ArtistrySystem"];
				}
				Singleton<ArtistrySystem>.Instance.Load(json4);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item4);
		Task item5 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("RelationShipManager"))
				{
					data2 = jsonData["RelationShipManager"];
				}
				RelationShipManager.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item5);
		Task item6 = Task.Run(delegate
		{
			try
			{
				JsonData json4 = jsonData;
				if (jsonData.ContainsKey("NpcBubbleChatRegulator"))
				{
					json4 = jsonData["NpcBubbleChatRegulator"];
				}
				Singleton<NpcBubbleChatRegulator>.Instance.Load(json4);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item6);
		Task item7 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("ConditionPrototype"))
				{
					data2 = jsonData["ConditionPrototype"];
				}
				ConditionPrototype.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item7);
		Task item8 = Task.Run(delegate
		{
			try
			{
				JsonData jsonData2 = jsonData;
				if (jsonData.ContainsKey("ShotcutExecuter"))
				{
					jsonData2 = jsonData["ShotcutExecuter"];
				}
				Singleton<ShotcutJsonLoadHelper>.Instance.Load(jsonData2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item8);
		Task item9 = Task.Run(delegate
		{
			try
			{
				JsonData json4 = jsonData;
				if (jsonData.ContainsKey("SystemState"))
				{
					json4 = jsonData["SystemState"];
				}
				Singleton<SystemState>.Instance.Load(json4);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item9);
		Task item10 = Task.Run(delegate
		{
			try
			{
				JsonData json4 = jsonData;
				if (jsonData.ContainsKey("SectSystem"))
				{
					json4 = jsonData["SectSystem"];
				}
				Singleton<SectSystem>.Instance.Load(json4);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item10);
		Task item11 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("MapAreaEventManager"))
				{
					data2 = jsonData["MapAreaEventManager"];
				}
				Singleton<MapAreaEventManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item11);
		Task item12 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("XuanShangManager"))
				{
					data2 = jsonData["XuanShangManager"];
				}
				Singleton<XuanShangManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("xuanshang load error exception info: " + ex4.ToString());
				}
			}
		});
		tasks.Add(item12);
		Task item13 = Task.Run(delegate
		{
			try
			{
				JsonData baseData = jsonData;
				if (jsonData.ContainsKey("VirtualEventManagerX"))
				{
					baseData = jsonData["VirtualEventManagerX"];
				}
				Singleton<VirtualEventManager>.Instance.Load(baseData);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item13);
		Task item14 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("BuYeJingManager"))
				{
					data2 = jsonData["BuYeJingManager"];
				}
				Singleton<BuYeJingManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item14);
		Task item15 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("GrowManager"))
				{
					data2 = jsonData["GrowManager"];
				}
				GrowManager.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item15);
		Task item16 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("EntrustGlobalManager"))
				{
					data2 = jsonData["EntrustGlobalManager"];
				}
				Singleton<EntrustGlobalManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item16);
		Task item17 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("XiaYunLuManager"))
				{
					data2 = jsonData["XiaYunLuManager"];
				}
				Singleton<XiaYunLuManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item17);
		Task item18 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("ShangChengManager"))
				{
					data2 = jsonData["ShangChengManager"];
				}
				Singleton<ShangChengManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item18);
		Task item19 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("XunWenManager"))
				{
					data2 = jsonData["XunWenManager"];
				}
				XunWenManager.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item19);
		Task item20 = Task.Run(delegate
		{
			try
			{
				JsonData baseData = jsonData;
				if (jsonData.ContainsKey("FuBenManager"))
				{
					baseData = jsonData["FuBenManager"];
				}
				Singleton<FuBenManager>.Instance.Load(baseData);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item20);
		Task item21 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("WordEntryGlobalManager"))
				{
					data2 = jsonData["WordEntryGlobalManager"];
				}
				Singleton<WordEntryGlobalManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item21);
		Task item22 = Task.Run(delegate
		{
			try
			{
				JsonData baseData = jsonData;
				if (jsonData.ContainsKey("MenPaiManagerX"))
				{
					baseData = jsonData["MenPaiManagerX"];
				}
				Singleton<MenPaiManager>.Instance.Load(baseData);
				baseData = jsonData;
				if (jsonData.ContainsKey("MenPaiZhongMenDaBiManagerX"))
				{
					baseData = jsonData["MenPaiZhongMenDaBiManagerX"];
				}
				Singleton<MenPaiZhongMenDaBiManager>.Instance.Load(baseData);
				baseData = jsonData;
				if (jsonData.ContainsKey("MenPaiWarManager"))
				{
					baseData = jsonData["MenPaiWarManager"];
				}
				Singleton<MenPaiWarManager>.Instance.Load(baseData);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item22);
		Task item23 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("JailManager"))
				{
					data2 = jsonData["JailManager"];
				}
				Singleton<JailManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item23);
		Task item24 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("QingLouManagerX"))
				{
					data2 = jsonData["QingLouManagerX"];
				}
				Singleton<QingLouManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item24);
		Task item25 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("NpcConditionalDialogueManager"))
				{
					data2 = jsonData["NpcConditionalDialogueManager"];
				}
				Singleton<NpcConditionalDialogueManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item25);
		Task item26 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("GameManualManager"))
				{
					data2 = jsonData["GameManualManager"];
				}
				Singleton<GameManualManager>.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item26);
		Task item27 = Task.Run(delegate
		{
			try
			{
				Singleton<XiangShi>.Instance.LoadDaZuoPoint();
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item27);
		Task.WaitAll(tasks.ToArray());
		foreach (Task item34 in tasks)
		{
			if (item34.Exception == null)
			{
				continue;
			}
			foreach (Exception innerException2 in item34.Exception.InnerExceptions)
			{
				errorInfo.Enqueue(innerException2.StackTrace);
			}
		}
		tasks.Clear();
		Task item28 = Task.Run(delegate
		{
			try
			{
				JsonData data2 = jsonData;
				if (jsonData.ContainsKey("RandomNpcManager"))
				{
					data2 = jsonData["RandomNpcManager"];
				}
				RandomNpcManager.Instance.Load(data2);
			}
			catch (Exception ex4)
			{
				UnityEngine.Debug.LogError(ex4.ToString());
			}
		});
		tasks.Add(item28);
		await Task.WhenAll(tasks);
		foreach (Task item35 in tasks)
		{
			if (item35.Exception == null)
			{
				continue;
			}
			foreach (Exception innerException3 in item35.Exception.InnerExceptions)
			{
				errorInfo.Enqueue(innerException3.StackTrace);
			}
		}
		WorldManager.Instance.LoadSceneState();
		VersionChangeManager.Instance.AddData();
		Singleton<DataMgr>.Instance.LoadModData();
		Singleton<MenPaiWarManager>.Instance.MainThreadCheck();
		stopwatch.Stop();
		Debuger.DiagFormat("Load Total   Use " + stopwatch.ElapsedMilliseconds + "ms");
		foreach (string item36 in errorInfo)
		{
			UploadFile.SendClientErrorInfo("GameSavingError: " + item36);
		}
		jsonData = null;
		MonoSingleton<ShotcutExecuter>.Instance.Load();
		RefreshManager.Instance.LoadFinished();
		Singleton<SectSystem>.Instance.MovePlayerHaoGanToMenPaiEntity();
		MPEventManager.Instance.AddNewEvent(MPETypes.TeamMateChanged);
		GC.Collect();
		IsLoadingData = false;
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
}
