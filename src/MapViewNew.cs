using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
// 还原补丁：原工程同时引用 DOTween 与 Unity.VisualScripting，反编译器丢失了类型限定
using Sequence = DG.Tweening.Sequence;
using Excalibur;
using SweetPotato;
using SweetPotato.Identity;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapViewNew : Form
{
	private struct AreaLevelAndName
	{
		public Vector3 centerWorldPos;

		public Vector3 centerMapPos;

		public string name;

		public int level;

		public string iconPath;

		public int shiliid;
	}

	public static MapViewNew Instance;

	public RectTransform bgMask;

	public RectTransform mask;

	public RectTransform maskSizeMark;

	public RectTransform bigmap;

	public RectTransform mapblock;

	public RectTransform mapBlackMask;

	public RectTransform UIMapPlayerCursor;

	public RectTransform UIMapNpcCursor;

	public RectTransform UIMapBossCursor;

	public RectTransform UIMapTeleportCursor;

	public RectTransform UIMapMainTaskCursor;

	public RectTransform UIMapSubTaskCursor;

	public RectTransform UIMapWeiTuoTaskCursor;

	public RectTransform UIMapXuanShangTaskCursor;

	public RectTransform UIMapFishpointCursor;

	public RectTransform UIMapShopCursor;

	public RectTransform UIMapMuBiaoDianCursor;

	public RectTransform UITempTargetCursor;

	public RectTransform UIMapFuBenCursor;

	public RectTransform UIMapBoxCursor;

	public RectTransform UIBoxBaoZhangCursor;

	public RectTransform UICaoYaoCursor;

	public RectTransform UIKuangShiCursor;

	public RectTransform UICustomMuBiaoCursor;

	public RectTransform UIMapXuanShangBangCursor;

	public RectTransform UILive1Cursor;

	public RectTransform UILive2Cursor;

	public RectTransform UILive3Cursor;

	public RectTransform UILive4Cursor;

	public RectTransform UILive5Cursor;

	public RectTransform UILive6Cursor;

	public RectTransform UIMapMenPaiNpcCursor;

	public RectTransform UIMenPaiWarCursor;

	public RectTransform UIArmySelectFrame;

	public RectTransform UIDaZuoCursor;

	public Sprite[] tipSprites;

	public Sprite[] tipSprites2;

	public Image[] tips;

	public GameObject[] tip1_imgs;

	public GameObject[] tip2_txts;

	public GameObject tip_ArmySelectMouse;

	public GameObject tip_ShiLiMouse;

	public RectTransform UILine;

	public RectTransform ArmyMoveLine;

	public Image ArmyMoveIcon;

	public RectTransform ArmySelectMoveLine;

	public Sprite[] armyIconSprites;

	public RectTransform UIMapAreaName;

	public MapFuBenDetailPanel m_MapFuBenDetailPanel;

	public Slider m_ZoomOut;

	public TextMeshProUGUI m_CurrentPlayerPosText;

	public ScrollRect m_LeftScrollView;

	private Sequence m_LeftScrollViewUpSequence;

	private Sequence m_LeftScrollViewDownSequence;

	public RectTransform m_LeftScrollViewContent;

	public RectTransform m_LeftScrollViewItemPrefab;

	public RectTransform m_LeftUpJianTou;

	private List<MapViewNewLeftScrollViewItem> m_CreatedMapViewNewLeftScrollViewItem = new List<MapViewNewLeftScrollViewItem>();

	private Vector2 m_LeftScrollViewOriginSize;

	public MapViewNewQuestNpcPanel m_MapViewNewQuestNpcPanel;

	public RectTransform m_MouseInLeftChecker;

	[HideInInspector]
	public Vector2 m_MouseInLeftCheckerOriginSize;

	public MapViewNewMapQuestTip m_MapViewNewMapQuestTip;

	private List<string> m_MapSpriteNames = new List<string>();

	private Dictionary<string, Sprite> m_LoadedSprites = new Dictionary<string, Sprite>();

	public Vector2 limitOffset;

	public float TeleportZoomScale = 0.6f;

	public float minZoomScale = 1f;

	public float maxZoomScale = 1.5f;

	public float zoomScaleDelta = 0.1f;

	public float zoomScaleSpeed = 2f;

	[SerializeField]
	private float shiLiMapZoomRate = 7.9f;

	public bool enableOutline;

	[SerializeField]
	private float zoomScale = 1f;

	private float originZoomScale = 1f;

	[SerializeField]
	private float targetZoomScale = 1f;

	private Vector2 bigmapOriginSize;

	public int xCount = 24;

	public int yCount = 16;

	public CanvasScaler canvasScaler;

	private Dictionary<int, RectTransform> m_MapBlockTransDicOfIndex = new Dictionary<int, RectTransform>();

	private Dictionary<int, string> m_MapBlockPathDicOfIndex = new Dictionary<int, string>();

	[HideInInspector]
	public Dictionary<long, RectTransform> m_MapMenPaiNpcCursorTrans = new Dictionary<long, RectTransform>();

	private Dictionary<int, RectTransform> m_MenPaiWarCursorTrans = new Dictionary<int, RectTransform>();

	[HideInInspector]
	public Dictionary<long, RectTransform> m_MapNpcCursorTrans = new Dictionary<long, RectTransform>();

	private Dictionary<string, RectTransform> m_MapQuestCursorTrans = new Dictionary<string, RectTransform>();

	private Dictionary<long, RectTransform> m_MapSpawnPointCursorTrans = new Dictionary<long, RectTransform>();

	private Dictionary<long, RectTransform> m_MapWayPointCursorTrans = new Dictionary<long, RectTransform>();

	private Dictionary<object, float> m_NpcCheckIconTime = new Dictionary<object, float>();

	private string[][] m_SpritesNames = new string[10][];

	private int mapBlockCount;

	public float textureWidth;

	public float textureHeight;

	private Vector2 lastMousePosition;

	private bool isDraging;

	[SerializeField]
	private Vector2 dragMapOffset;

	private bool doCloseAnim;

	private Sequence resetPosSequece;

	private Sequence cursorSequece;

	private Sequence openAnimSequece;

	private MapTipView mapTipView;

	private MapMark mapMark;

	private int GMClickCount;

	private float GMClickTime;

	private bool IsInGm;

	private float m_LastMuBiaoDianUpdateTime;

	private List<MapAreaEvent> m_MapAreaEventsTemp = new List<MapAreaEvent>();

	private Dictionary<object, Vector3> m_MapMuBiaoPosDic = new Dictionary<object, Vector3>();

	private Dictionary<object, RectTransform> m_MapMuBiaoTrans = new Dictionary<object, RectTransform>();

	private HashSet<object> m_ActiveMuBiaoDianKeys = new HashSet<object>();

	private Dictionary<int, List<AreaLevelAndName>> m_AreaLevelAndNameDics = new Dictionary<int, List<AreaLevelAndName>>();

	private int m_MaxLevel;

	private Dictionary<AreaLevelAndName, TextMeshProUGUI> m_CreatedAreaLevelAndNameDic = new Dictionary<AreaLevelAndName, TextMeshProUGUI>();

	private HashSet<AreaLevelAndName> m_ActiveAreaLevelAndName = new HashSet<AreaLevelAndName>();

	private float m_LastShowEntrustUpdateTime;

	private List<EntrustManager> m_CurrentShowEntrustManagers = new List<EntrustManager>();

	private HashSet<EntrustManager> m_ActiveEntrustManagers = new HashSet<EntrustManager>();

	private Dictionary<EntrustManager, RectTransform> m_CreatedEntrustManagerCursors = new Dictionary<EntrustManager, RectTransform>();

	private float m_LastShowXuanShangUpdateTime;

	private List<XuanShangQuest> m_CurrentShowXuanShangQuests = new List<XuanShangQuest>();

	private HashSet<XuanShangQuest> m_ActiveXuanShangQuests = new HashSet<XuanShangQuest>();

	private Dictionary<XuanShangQuest, RectTransform> m_CreatedXuanShangQuestCursors = new Dictionary<XuanShangQuest, RectTransform>();

	private Dictionary<RectTransform, List<Image>> m_QuestCursorIndexImages = new Dictionary<RectTransform, List<Image>>();

	private RectTransform customMoBiaoRectTransform;

	private Vector2 customMoBiaoRectTransformOriginSizeDelta;

	private Vector2 sizeDelta;

	private Dictionary<RectTransform, Vector3> targetsInfo = new Dictionary<RectTransform, Vector3>();

	private RectTransform selectedTarget;

	private float m_LastFuBenDianUpdateTime;

	private List<FuBenManager.FuBenMapInfo> m_FuBenMapInfoTemp = new List<FuBenManager.FuBenMapInfo>();

	private HashSet<object> m_ActiveFuBenKeys = new HashSet<object>();

	private Dictionary<object, RectTransform> m_FuBenTrans = new Dictionary<object, RectTransform>();

	private Sequence m_DoZoomInOutAnimSequence;

	public Vector2 m_MapWorldOffset;

	public Vector2 m_BigMapResolution;

	private Coroutine m_SetShowWorldPosCoroutine;

	private bool m_Teleport;

	public long lastSelectGuid;

	private Vector2 selectedVec;

	private GameObject selectedGo;

	public RectTransform[] rect_Mouse;

	public float[] mouseMoveSpeed;

	private KeyCode[] moveKeyCodeList = new KeyCode[4]
	{
		KeyCode.W,
		KeyCode.S,
		KeyCode.A,
		KeyCode.D
	};

	public float keySpeedRatio = 1f;

	public bool keyDown;

	public Dictionary<string, Image> m_ShiLiAreaTrans = new Dictionary<string, Image>();

	public Button btn_ShiLi;

	public Button btn_DiTu;

	public bool m_ShiLiActive;

	public float minalpha = 0.5f;

	public float maxAlpha = 1f;

	public float outlineWidth = 2f;

	public float outlineAlpha = 1f;

	public Color outlineColor;

	public MapShiLiSpriteInfo m_ShiLiInfo;

	public GameObject m_CurSelectShiLiItem;

	public RectTransform m_CurSelectMenPaiNpcCursor;

	public MenPaiSoldierTeamInfo m_CurSoldierTeamInfo;

	public RectTransform m_CurSelectMenPaiWarCursor;

	public bool m_IsHoverWarInfo;

	public MouseCursorType m_CurMouseCursorType;

	private bool isArmySelectDraging;

	private Vector2 dragStartPosition;

	public Texture2D[] mouseTex;

	public GameObject downButtonArea;

	public TMP_InputField input_FindNpc;

	public TMP_InputField input_X;

	public TMP_InputField input_Y;

	public Button btn_Find;

	public Button btn_FindState;

	public GameObject[] go_Find;

	public TextMeshProUGUI m_CurrentPosTitleText;

	public RectTransform playerCursorBtn;

	private bool findShow;

	public Button btn_Mark;

	public Sprite[] sp_MarkButton;

	private bool isMark;

	public bool isMobileLeftScrollSelected;

	private bool bMobileDrag = true;

	private bool bSetTarget = true;

	private Action m_CancelCursorSelectAction;

	private Vector3 m_TempTargetPos = -Vector3.one;

	private Vector2 m_TempTargetRectSize = Vector3.one;

	private TextMeshProUGUI txt_TempTargetGuide;

	private Dictionary<MenPaiSoldierTeamInfo, RectTransform> playerMenPaiSoldier = new Dictionary<MenPaiSoldierTeamInfo, RectTransform>();

	private Dictionary<MenPaiSoldierTeamInfo, RectTransform> selectedMenPaiSoldier = new Dictionary<MenPaiSoldierTeamInfo, RectTransform>();

	private Dictionary<RectTransform, UILineMatching> activeMoveLine = new Dictionary<RectTransform, UILineMatching>();

	private Dictionary<RectTransform, Image> activeIcon = new Dictionary<RectTransform, Image>();

	private Dictionary<RectTransform, UILineMatching> activeSelectMoveLine = new Dictionary<RectTransform, UILineMatching>();

	public bool isFromItem;

	private long m_TelePortGuid;

	// 任意点传送模式（V 切换）：开启后左键点地图空白处直接传送到该坐标
	private bool m_AnyPointTeleport;

	private const int AnyPointTeleportCost = 1000;

	private Vector3 curScreenPos;

	private float angle;

	private Vector2 scaledDragMapOffset;

	private Vector2 playerMapPos;

	private PlayerEntity playerEntity => WorldManager.Instance.m_PlayerEntity;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		canvasScaler = GetComponent<CanvasScaler>();
		mapblock.SetActivate(active: false);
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
		if (UITempTargetCursor != null)
		{
			m_TempTargetRectSize = UITempTargetCursor.sizeDelta;
			UITempTargetCursor.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				OnTempTargetRectMouseIn();
				OnTempTargetRectMouseClick();
			};
			txt_TempTargetGuide = UITempTargetCursor.GetComponentInChildren<TextMeshProUGUI>();
			UITempTargetCursor.SetActivate(active: false);
		}
		UIMapFuBenCursor.SetActivate(active: false);
		UIMapBoxCursor.SetActivate(active: false);
		UIBoxBaoZhangCursor.SetActivate(active: false);
		UICaoYaoCursor.SetActivate(active: false);
		UIKuangShiCursor.SetActivate(active: false);
		UICustomMuBiaoCursor.SetActivate(active: false);
		UILine.SetActivate(active: false);
		ArmyMoveLine.SetActivate(active: false);
		ArmyMoveIcon.SetActivate(active: false);
		ArmySelectMoveLine.SetActivate(active: false);
		UIMapXuanShangBangCursor.SetActivate(active: false);
		UILive1Cursor.SetActivate(active: false);
		UILive2Cursor.SetActivate(active: false);
		UILive3Cursor.SetActivate(active: false);
		UILive4Cursor.SetActivate(active: false);
		UILive5Cursor.SetActivate(active: false);
		UILive6Cursor.SetActivate(active: false);
		UIMenPaiWarCursor.SetActivate(active: false);
		UIArmySelectFrame.SetActivate(active: false);
		UIDaZuoCursor.SetActivate(active: false);
		SwitchTips(!WorldManager.Instance.IsShouBing());
		m_MapFuBenDetailPanel?.Close();
		UIMapAreaName.SetActivate(active: false);
		DragComponent component = mask.GetComponent<DragComponent>();
		component.On_BeginDrag = OnBeginDragMap;
		component.On_EndDrag = OnEndDragMap;
		component.On_Drag = OnDragMap;
		PointerInOutClickComponnet orAddComponent = mask.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = OnMouseClick;
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
		orAddComponent.On_MouseMove = OnMouseMove;
		orAddComponent.On_MouseDown = OnPointerMouseDown;
		orAddComponent.On_MouseUp = OnPointerMouseUp;
		if ((bool)input_X)
		{
			input_X.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				ExitMarkState();
				ExitLeftScrollSelectState();
				InvokeMapTipAction();
			};
		}
		if ((bool)input_Y)
		{
			input_Y.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				ExitMarkState();
				ExitLeftScrollSelectState();
				InvokeMapTipAction();
			};
		}
		if ((bool)downButtonArea)
		{
			downButtonArea.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				ExitMarkState();
				ExitLeftScrollSelectState();
				InvokeMapTipAction();
			};
		}
		bigmapOriginSize = bigmap.sizeDelta;
		originZoomScale = targetZoomScale;
		m_SpritesNames = new string[yCount][];
		m_MouseInLeftCheckerOriginSize = m_MouseInLeftChecker.sizeDelta;
		selectedVec = Vector3.zero;
		selectedGo = null;
		btn_ShiLi.SetActivate(active: true);
		btn_DiTu.SetActivate(active: false);
		btn_ShiLi.onClick.AddListener(SwitchType);
		btn_DiTu.onClick.AddListener(SwitchType);
		btn_Find.SetActivate(active: false);
		btn_Find.onClick.AddListener(OnFindClick);
		btn_FindState.onClick.AddListener(SwitchFindState);
		RefreshState();
		go_Find[0].SetActivate(active: false);
		go_Find[1].SetActivate(active: true);
		if ((bool)btn_Mark)
		{
			btn_Mark.onClick.AddListener(OnButtonMarkClick);
		}
		StartCoroutine(InitMapBlock());
		StartCoroutine(InitAllAreaLevelAndName());
		StartCoroutine(InitLeftScrollView());
		if (playerCursorBtn != null)
		{
			playerCursorBtn.GetComponent<Button>().onClick.AddListener(delegate
			{
				SetShowWorldPos(WorldManager.Instance.m_PlayerEntity.m_UnitController.Position);
				ExitMarkState();
				ExitLeftScrollSelectState();
				InvokeMapTipAction();
			});
		}
		input_FindNpc.onValueChanged.AddListener(FindNpc);
	}

	private void FindNpc(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			if (!(item.Value is NpcController npcController))
			{
				continue;
			}
			NpcPrototype.NPC_SUB_TYPE npcSubType = npcController.m_Entity.m_NpcPrototype.NpcSubType;
			if (npcController.m_Entity == null || npcController.m_Entity == null || !npcController.m_Entity.isActive)
			{
				continue;
			}
			bool flag = npcController.m_NpcEntity.IsKeJiaoHuWuTi() && npcController.m_NpcEntity.m_Type13IsJiaoHuGuo == 0;
			if ((npcController.m_Entity.m_NpcPrototype.baseId != 3061 && (npcController.m_Entity.m_NpcPrototypeBase == null || npcController.m_Entity.m_NpcPrototypeBase.id != 3061)) || (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT) || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG || (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DaZuo && Excalibur.Singleton<XiangShi>.Instance != null && Excalibur.Singleton<XiangShi>.Instance.CanShowPoint(npcController.guid, isBigMap: true)) || flag)
			{
				NpcEntity entity = npcController.m_Entity;
				if (entity.m_EntityType == EntityType.P_NPC && (npcController.m_Entity.m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_LOCAL || npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT) && entity.GetNpcName().Contains(value))
				{
					SetShowWorldPos2(entity.savePos, smooth: true, setTargetZoomScale: false);
					break;
				}
			}
		}
	}

	private IEnumerator InitMapBlock()
	{
		mapBlockCount = xCount * yCount;
		m_BigMapResolution = new Vector2((float)xCount * textureWidth, (float)yCount * textureHeight);
		for (int i = 1; i <= mapBlockCount; i++)
		{
			m_MapSpriteNames.Add(i.ToString("D3"));
		}
		int num = 0;
		int num2 = 0;
		for (int j = 1; j <= m_MapSpriteNames.Count; j++)
		{
			if (m_SpritesNames[num2] == null)
			{
				m_SpritesNames[num2] = new string[xCount];
			}
			m_SpritesNames[num2][num] = m_MapSpriteNames[j - 1];
			num++;
			if (num >= xCount)
			{
				num2++;
				num = 0;
			}
			if (num2 >= yCount)
			{
				break;
			}
		}
		int num3 = 0;
		for (num = 0; num < m_SpritesNames.Length; num++)
		{
			for (num2 = 0; num2 < m_SpritesNames[num].Length; num2++)
			{
				string text = "Prefab/UISprite/UIMapBlockNew/" + m_SpritesNames[num][num2];
				m_MapBlockPathDicOfIndex[num3] = text;
				if (num3 == 0)
				{
					m_LoadedSprites[text] = MapPart.LoadOneSprite(text);
					Sprite sprite = m_LoadedSprites[text];
					GameObject obj = UnityEngine.Object.Instantiate(mapblock.gameObject, mask);
					obj.SetActivate(active: false);
					obj.GetComponent<Image>().sprite = sprite;
					RectTransform component = obj.GetComponent<RectTransform>();
					m_MapBlockTransDicOfIndex[num3] = component;
					component.sizeDelta = new Vector2(textureWidth, textureHeight);
					component.anchoredPosition = new Vector2((float)num * textureWidth, (float)(yCount - 1 - num2) * textureHeight);
				}
				else
				{
					m_MapBlockTransDicOfIndex[num3] = null;
				}
				num3++;
			}
		}
		yield return new WaitForEndOfFrame();
	}

	private IEnumerator InitAllAreaLevelAndName()
	{
		foreach (KeyValuePair<int, MapAreaTitlePrototype> mTemplate in MapAreaTitlePrototype.mTemplateList)
		{
			_ = mTemplate.Key;
			MapAreaTitlePrototype value = mTemplate.Value;
			AreaLevelAndName item = new AreaLevelAndName
			{
				level = value.level,
				name = Stringlang.GetStr(value.name),
				centerWorldPos = value.pointPos,
				centerMapPos = value.mapPos,
				iconPath = value.iconPath,
				shiliid = value.shiliid
			};
			if (!m_AreaLevelAndNameDics.ContainsKey(item.level))
			{
				m_AreaLevelAndNameDics[item.level] = new List<AreaLevelAndName>();
			}
			m_AreaLevelAndNameDics[item.level].Add(item);
			m_MaxLevel = Mathf.Max(m_MaxLevel, item.level);
		}
		yield return null;
	}

	private IEnumerator InitLeftScrollView()
	{
		MapViewNewLeftScrollViewItem orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.主线);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.支线);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.悬赏);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.委托);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.固定NPC);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.问号NPC, isOn: false);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.随机NPC, isOn: false);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.红名NPC, isOn: false);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.商人);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.宝箱, isOn: false);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.悬赏接取人, isOn: false);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.车夫);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
		orAddComponent.SetData(MapViewNewLeftScrollViewItemType.生活);
		m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		string value = CustomDataInfo.GetValue(12);
		if (!value.Equals(string.Empty) && WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(int.Parse(value)))
		{
			orAddComponent = UnityEngine.Object.Instantiate(m_LeftScrollViewItemPrefab, m_LeftScrollViewContent).GetOrAddComponent<MapViewNewLeftScrollViewItem>();
			orAddComponent.SetData(MapViewNewLeftScrollViewItemType.修炼点, isOn: false);
			m_CreatedMapViewNewLeftScrollViewItem.Add(orAddComponent);
		}
		m_CreatedMapViewNewLeftScrollViewItem.Reverse();
		foreach (MapViewNewLeftScrollViewItem item in m_CreatedMapViewNewLeftScrollViewItem)
		{
			item.transform.SetAsLastSibling();
		}
		m_LeftScrollViewItemPrefab.SetActivate(active: false);
		yield return null;
	}

	private void LoadOneBlockSprite(int index)
	{
		if (m_MapBlockPathDicOfIndex.TryGetValue(index, out var value))
		{
			m_LoadedSprites[value] = MapPart.LoadOneSprite(value);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_VIEW_NEW;
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Map);
		m_MapViewNewQuestNpcPanel.Close();
		m_MapViewNewMapQuestTip.Hide();
		WorldManager.Instance.FreezeTime();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Map);
		m_MapViewNewQuestNpcPanel.Close();
		WorldManager.Instance.UnFreezeTime();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEnventHandler));
		RoleInteract.Instance?.otherInteract.OnCloseBtnClick();
		RoleInteract.Instance?.ActivateInteracts(active: true);
	}

	private bool OnMpEnventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			SwitchTips(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (!doCloseAnim)
		{
			AudioController.PlayBtn("system_ditu");
			doCloseAnim = false;
			CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
			bgMaskCanvasGroup.alpha = 0f;
			openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 1f, 0.5f));
			PlayerController.Instance.FinishMove();
			btn_Mark?.SetActivate(AppGame.Instance.m_MobileTest);
			if (!Excalibur.Singleton<MenPaiWarManager>.Instance.WarBegin)
			{
				btn_DiTu.SetActivate(active: false);
				btn_ShiLi.SetActivate(active: false);
			}
		}
	}

	public void OpenTelePortByItem(int dataId)
	{
		m_Teleport = true;
		isFromItem = true;
		m_TelePortGuid = dataId;
		RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
		if (roleInteract != null)
		{
			roleInteract.OnInit(null, RoleInteract.Instance.GetNpcInteracts(m_TelePortGuid), teleport: true);
			roleInteract.OnEnterTeleport();
		}
		OnSetTelePort(0L);
	}

	public void OpenTelePortByRoleInteract(long dataId)
	{
		m_Teleport = true;
		m_TelePortGuid = dataId;
		RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
		if (roleInteract != null)
		{
			roleInteract.OnInit(null, RoleInteract.Instance.GetNpcInteracts(m_TelePortGuid), teleport: true);
			roleInteract.OnEnterTeleport();
		}
		OnSetTelePort(0L);
	}

	public void OnSetTelePort(long guid = 0L)
	{
		if (m_MapNpcCursorTrans.ContainsKey(lastSelectGuid))
		{
			m_MapNpcCursorTrans[lastSelectGuid].DOScale(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
		}
		lastSelectGuid = guid;
		if (m_MapNpcCursorTrans.ContainsKey(guid))
		{
			m_MapNpcCursorTrans[guid].DOScale(2f, 0.3f).SetUpdate(isIndependentUpdate: true);
		}
		btn_ShiLi.SetActivate(active: false);
		targetZoomScale = TeleportZoomScale;
		RefreshCursorNames();
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		if (m_MapFuBenDetailPanel.isOpen)
		{
			m_MapFuBenDetailPanel.Close();
			return;
		}
		if (mapTipView != null && !mapTipView.SafeClose())
		{
			mapTipView.Close();
		}
		if (mapMark != null && !mapMark.SafeClose())
		{
			mapMark.Close();
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.5f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
				doCloseAnim = false;
			});
		CloseMapTipView();
		CloseMapMark();
		foreach (KeyValuePair<string, Sprite> loadedSprite in m_LoadedSprites)
		{
			if (loadedSprite.Value != null)
			{
				MapPart.UnloadOneSprite(loadedSprite.Key);
			}
		}
		m_LoadedSprites.Clear();
		Form form = FormManager.Instance.Find("LifeView");
		if (form != null)
		{
			form.SafeClose();
		}
	}

	protected override void OnClose()
	{
		m_AnyPointTeleport = false;
		CloseMapMark();
		base.OnClose();
		CloseMapTipView();
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			CancelArmyMoveSelect();
		}
	}

	public void OnClickResetPos()
	{
		if (resetPosSequece != null)
		{
			resetPosSequece.Kill();
			resetPosSequece = null;
		}
		resetPosSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		targetZoomScale = originZoomScale;
		resetPosSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			dragMapOffset = Vector2.Lerp(dragMapOffset, Vector2.zero, v);
		}, 1f, 0.5f)).AppendCallback(delegate
		{
			resetPosSequece.Kill();
			resetPosSequece = null;
		});
	}

	protected override void Update()
	{
		base.Update();
		if (m_Teleport)
		{
			UpdateTeleportDetails();
		}
		else
		{
			UpdateMapDetails();
		}
		UpdateKeyInput();
		UpdatePadInput();
		UpdateMouseMove();
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			if (Time.unscaledTime - GMClickTime <= 1f)
			{
				if (WorldManager.Instance.IsOpenGM() && GMClickCount >= 2)
				{
					HintUILayer.Instance.FindOrElsePushForm(FormType.GMView, "GMView");
					OnClickClose();
				}
				GMClickCount++;
				if (GMClickCount >= 20 && Input.GetKey(KeyCode.Space) && Input.GetKey(KeyCode.A))
				{
					IsInGm = true;
					WorldManager.Instance.isOpenGM = true;
					HintUILayer.Instance.FindOrElsePushForm(FormType.GMView, "GMView");
					OnClickClose();
				}
			}
			else
			{
				GMClickCount = 0;
			}
			GMClickTime = Time.unscaledTime;
		}
		SwitchTips(!WorldManager.Instance.IsShouBing());
		RefreshPlayerCursorBtn();
	}

	private void RefreshPlayerCursorBtn()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			playerCursorBtn.SetActivate(active: false);
		}
		else
		{
			if (playerCursorBtn == null)
			{
				return;
			}
			bool flag = Tools.SetUIInScreenEllipse(UIMapPlayerCursor, (float)Screen.width * 0.8f, (float)Screen.height * 0.8f, justCheck: true);
			playerCursorBtn.SetActivate(flag);
			if (!flag)
			{
				return;
			}
			Vector2 normalized = UIMapPlayerCursor.anchoredPosition.normalized;
			if (normalized.y == 0f)
			{
				curScreenPos = new Vector2((float)Screen.width * 0.4f * (float)((normalized.x >= 0f) ? 1 : (-1)), 0f);
			}
			else
			{
				float num = MathF.Abs(normalized.x / normalized.y);
				float num2 = (float)Screen.width * 1f / (float)Screen.height;
				if (num >= num2)
				{
					curScreenPos = new Vector2((float)Screen.width * 0.4f * (float)((normalized.x >= 0f) ? 1 : (-1)), (float)Screen.width * 0.4f / num * (float)((normalized.y >= 0f) ? 1 : (-1)));
				}
				else
				{
					curScreenPos = new Vector2((float)Screen.height * 0.4f * num * (float)((normalized.x >= 0f) ? 1 : (-1)), (float)Screen.height * 0.4f * (float)((normalized.y >= 0f) ? 1 : (-1)));
				}
			}
			playerCursorBtn.anchoredPosition = curScreenPos;
			angle = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
			playerCursorBtn.localRotation = Quaternion.Euler(0f, 0f, angle);
			playerCursorBtn.SetAsLastSibling();
		}
	}

	private void UpdateMouseMove()
	{
		if (isArmySelectDraging || AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int i = 0; i < rect_Mouse.Length; i++)
		{
			AppGame.ScreenPointToLocalPointInRectangle(rect_Mouse[i], Input.mousePosition, out var localPoint);
			if (rect_Mouse[i].rect.Contains(localPoint))
			{
				if (i <= 1)
				{
					dragMapOffset.y += mouseMoveSpeed[i];
				}
				else
				{
					dragMapOffset.x += mouseMoveSpeed[i];
				}
			}
		}
	}

	private void UpdatePadInput()
	{
		if (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.KuaiSuShiYong.WasPerformedThisFrame() && !m_Teleport)
		{
			MouseSimulator.Instance.MouseRightClickSimulate();
		}
	}

	private void UpdateShiLiRect()
	{
		float num = shiLiMapZoomRate * (zoomScale / maxZoomScale);
		float a = Mathf.Clamp(1f - (zoomScale - minZoomScale) / (maxZoomScale - minZoomScale), minalpha, maxAlpha);
		foreach (KeyValuePair<string, Image> shiLiAreaTran in m_ShiLiAreaTrans)
		{
			Image value = shiLiAreaTran.Value;
			value.enabled = m_ShiLiActive;
			value.transform.localScale = Vector3.one * num;
			Color color = value.color;
			color.a = a;
			value.color = color;
			Outline component = value.GetComponent<Outline>();
			component.enabled = enableOutline;
			component.effectColor = outlineColor;
			component.effectDistance = new Vector2(1f, -1f) * outlineWidth;
			value.SetActivate(m_ShiLiActive);
		}
		foreach (KeyValuePair<long, RectTransform> mapMenPaiNpcCursorTran in m_MapMenPaiNpcCursorTrans)
		{
			mapMenPaiNpcCursorTran.Value.SetActivate(m_ShiLiActive);
		}
		foreach (KeyValuePair<int, RectTransform> menPaiWarCursorTran in m_MenPaiWarCursorTrans)
		{
			menPaiWarCursorTran.Value.SetActivate(m_ShiLiActive);
		}
	}

	private void UpdatePlayerCursor()
	{
		UIMapPlayerCursor.anchoredPosition = Vector2.zero + scaledDragMapOffset;
		UIMapPlayerCursor.rotation = GetUnitMapDirection(WorldManager.Instance.m_PlayerEntity.m_UnitController);
		UIMapPlayerCursor.SetAsLastSibling();
	}

	private void UpdateGuideLine()
	{
		if (PlayerHintComponent.Instance != null && PlayerHintComponent.Instance.m_targetPos != Vector3.zero && PlayerHintComponent.Instance.TargetPosType != MainView.QuestHintCursorType.修炼点 && !m_ShiLiActive)
		{
			UILine.SetActivate(active: true);
			UILine.SetAsLastSibling();
			UILineMatching component = UILine.GetComponent<UILineMatching>();
			component.SetStartPoint(UIMapPlayerCursor.anchoredPosition);
			Vector2 endPoint = WorldPositionToMapPosition(PlayerHintComponent.Instance.m_targetPos) - playerMapPos + scaledDragMapOffset;
			component.SetEndPoint(endPoint);
			component.Reset();
		}
		else
		{
			UILine.SetActivate(active: false);
		}
	}

	private void UpdateMapDetails()
	{
		if (!m_isOpen || WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		DoZoomInOut();
		scaledDragMapOffset = dragMapOffset * zoomScale;
		bigmap.sizeDelta = zoomScale * bigmapOriginSize;
		playerMapPos = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
		bigmap.gameObject.SetActivate(active: false);
		float num = textureWidth * zoomScale;
		float num2 = textureHeight * zoomScale;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		List<RectTransform> list = new List<RectTransform>();
		for (int i = 0; i < m_MapBlockTransDicOfIndex.Count; i++)
		{
			RectTransform rectTransform = m_MapBlockTransDicOfIndex[i];
			int num7 = i % xCount;
			int num8 = i / xCount;
			float num9 = (float)num7 * num;
			float num10 = (float)(yCount - 1 - num8) * num2;
			if (MathF.Abs(num9 - playerMapPos.x + scaledDragMapOffset.x + num * 0.5f) <= maskSizeMark.rect.width + num && MathF.Abs(num10 - playerMapPos.y + scaledDragMapOffset.y + num2 * 0.5f) <= maskSizeMark.rect.height + num2)
			{
				if (rectTransform == null)
				{
					if (m_MapBlockPathDicOfIndex.TryGetValue(i, out var value) && m_LoadedSprites.TryGetValue(value, out var value2))
					{
						GameObject obj = UnityEngine.Object.Instantiate(mapblock.gameObject, mask);
						obj.SetActivate(active: false);
						Image component = obj.GetComponent<Image>();
						Color color = component.color;
						Color color2 = component.color;
						color2.a = 0f;
						component.color = color2;
						component.DOColor(color, 0.5f).SetUpdate(isIndependentUpdate: true);
						component.sprite = value2;
						rectTransform = obj.GetComponent<RectTransform>();
						m_MapBlockTransDicOfIndex[i] = rectTransform;
					}
					else
					{
						LoadOneBlockSprite(i);
					}
				}
				Vector2 anchoredPosition = new Vector2(num9 - playerMapPos.x, num10 - playerMapPos.y) + scaledDragMapOffset;
				if (rectTransform != null)
				{
					TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
					if (componentInChildren != null)
					{
						componentInChildren.SetLocalText(i.ToString());
					}
					rectTransform.gameObject.SetActivate(active: true);
					rectTransform.gameObject.name = i.ToString();
					rectTransform.anchoredPosition = anchoredPosition;
					rectTransform.sizeDelta = new Vector2(num, num2);
					list.Add(rectTransform);
				}
				if (num7 == 0)
				{
					num5 = anchoredPosition.x;
				}
				if (num7 == xCount - 1)
				{
					num6 = anchoredPosition.x + num;
				}
				if (yCount - 1 - num8 == 0)
				{
					num4 = anchoredPosition.y;
				}
				if (yCount - 1 - num8 == yCount - 1)
				{
					num3 = anchoredPosition.y + num2;
				}
			}
			else if (rectTransform != null)
			{
				rectTransform.SetActivate(active: false);
			}
		}
		UpdateShiLiRect();
		Vector2 zero = Vector2.zero;
		if (num5 != 0f && num5 > (0f - maskSizeMark.rect.width) * 0.5f + limitOffset.x)
		{
			zero.x = (0f - maskSizeMark.rect.width) * 0.5f + limitOffset.x - num5;
		}
		if (num4 != 0f && num4 > (0f - maskSizeMark.rect.height) * 0.5f + limitOffset.y)
		{
			zero.y = (0f - maskSizeMark.rect.height) * 0.5f + limitOffset.y - num4;
		}
		if (num6 != 0f && num6 < maskSizeMark.rect.width * 0.5f - limitOffset.x)
		{
			zero.x = maskSizeMark.rect.width * 0.5f - limitOffset.x - num6;
		}
		if (num3 != 0f && num3 < maskSizeMark.rect.height * 0.5f - limitOffset.y)
		{
			zero.y = maskSizeMark.rect.height * 0.5f - limitOffset.y - num3;
		}
		if (zero.magnitude != 0f)
		{
			foreach (RectTransform item in list)
			{
				item.anchoredPosition += zero;
			}
			dragMapOffset += zero / zoomScale;
			scaledDragMapOffset = dragMapOffset * zoomScale;
		}
		if (!m_ShiLiActive && (bool)mapBlackMask)
		{
			mapBlackMask.SetAsLastSibling();
		}
		List<RectTransform> showedNpcRect = NpcIcon();
		TelePortIcon(showedNpcRect);
		QuestIcon();
		EntrustIcon();
		XuanShangIcon();
		MapTargetPos();
		ZaoYuZhanIcon();
		MapAreaName();
		CustomPos();
		CustomPosList();
		UpdatePlayerCursor();
		UpdateGuideLine();
		UpdateSelectPlayerMenPaiSoldier();
		DrawArmyMoveLine();
		DrawArmySelectMoveLine();
		DrawArmySelectFrame();
	}

	private void TelePortIcon(List<RectTransform> showedNpcRect)
	{
		List<int> mNpcList = TeleportTrans.mNpcList;
		for (int i = 0; i < mNpcList.Count; i++)
		{
			NpcEntity entity = WorldManager.Instance.GetEntity(mNpcList[i]) as NpcEntity;
			if (entity == null || !entity.isActive)
			{
				continue;
			}
			if (!m_MapNpcCursorTrans.ContainsKey(entity.guid))
			{
				m_MapNpcCursorTrans[entity.guid] = UnityEngine.Object.Instantiate(UIMapTeleportCursor, mask.transform);
				// 传送地标属于地图关键点，名字常显，不再依赖鼠标悬停的 MapTipView
				EnsureCursorName(m_MapNpcCursorTrans[entity.guid], GetCursorDisplayName(entity));
				Vector2 rectOriginSizeData = m_MapNpcCursorTrans[entity.guid].localScale;
				RectTransform rect = m_MapNpcCursorTrans[entity.guid];
				if (AppGame.Instance.m_MobileTest)
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnNpcCorsurMouseIn(entity, rect, rectOriginSizeData);
						OnNpcCorsurClick(entity);
					}, null, null, entity.savePos, isTeleport: true);
				}
				else
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnNpcCorsurClick(entity);
					}, delegate
					{
						OnNpcCorsurMouseIn(entity, rect, rectOriginSizeData);
					}, delegate
					{
						OnNpcCorsurMouseOut(entity, rect, rectOriginSizeData);
					}, entity.savePos, isTeleport: true);
				}
			}
			Vector3 vector = WorldPositionToMapPosition(entity.savePos);
			RectTransform rectTransform = m_MapNpcCursorTrans[entity.guid];
			rectTransform.gameObject.SetActivate(active: true);
			bool flag = false;
			if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(11, out var value) && !value)
			{
				flag = true;
			}
			if (flag)
			{
				rectTransform.gameObject.SetActivate(active: false);
			}
			else
			{
				rectTransform.gameObject.SetActivate(active: true);
			}
			rectTransform.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
			rectTransform.SetAsLastSibling();
			showedNpcRect.Add(rectTransform);
		}
		foreach (KeyValuePair<long, RectTransform> mapNpcCursorTran in m_MapNpcCursorTrans)
		{
			if ((mapNpcCursorTran.Value.gameObject.activeSelf && !showedNpcRect.Contains(mapNpcCursorTran.Value)) || m_ShiLiActive)
			{
				mapNpcCursorTran.Value.gameObject.SetActivate(active: false);
			}
		}
	}

	// 地图关键点常显名字：给图标挂文本子标签，随图标一起移动、显隐和缩放
	private bool IsMapKeyPoint(NpcEntity entity)
	{
		if (entity == null || entity.m_NpcPrototype == null)
		{
			return false;
		}
		NpcPrototype.NPC_SUB_TYPE subType = entity.m_NpcPrototype.NpcSubType;
		if (subType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT || subType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION || subType == NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG)
		{
			return true;
		}
		NpcInteract.INTERACT_TYPE[] interactTypes = new NpcInteract.INTERACT_TYPE[6]
		{
			NpcInteract.INTERACT_TYPE.IT_SHOP,
			NpcInteract.INTERACT_TYPE.IT_COOK,
			NpcInteract.INTERACT_TYPE.IT_ELIXIR,
			NpcInteract.INTERACT_TYPE.IT_WASH,
			NpcInteract.INTERACT_TYPE.IT_DAB,
			NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG
		};
		foreach (NpcInteract.INTERACT_TYPE interactType in interactTypes)
		{
			List<NpcInteract> interacts = NpcInteract.GetNpcInteractsByNpcIdAndType(entity.m_NpcPrototype.id, interactType);
			if (interacts != null && interacts.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	// 与 MapTipView.Init(NpcEntity, teleport) 取同一份名字，保证常显与悬停显示一致
	private string GetCursorDisplayName(NpcEntity entity)
	{
		if (entity == null)
		{
			return "";
		}
		if (m_Teleport && PlayerController.Instance != null && PlayerController.Instance.m_PlayerEntity != null)
		{
			List<int> teleports = TeleportTrans.GetTeleports(PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID);
			if (teleports != null)
			{
				for (int i = 0; i < teleports.Count; i++)
				{
					TeleportTrans teleportInfo = TeleportTrans.GetInfo(teleports[i]);
					if (teleportInfo != null && teleportInfo.teleportTarget == entity.guid)
					{
						return Stringlang.GetStr(teleportInfo.detination);
					}
				}
			}
		}
		return entity.GetNpcName();
	}

	private void EnsureCursorName(RectTransform cursor, string displayName)
	{
		if (cursor == null || string.IsNullOrEmpty(displayName))
		{
			return;
		}
		Transform exist = cursor.Find("CursorName");
		if (exist != null)
		{
			TextMeshProUGUI existText = exist.GetComponent<TextMeshProUGUI>();
			if (existText != null)
			{
				existText.SetLocalText(displayName);
			}
			return;
		}
		TextMeshProUGUI template = UIMapAreaName.FindChildCustom<TextMeshProUGUI>();
		if (template == null)
		{
			return;
		}
		TextMeshProUGUI label = UnityEngine.Object.Instantiate(template, cursor);
		label.gameObject.name = "CursorName";
		// 模板带 LocalText（本地化 id 与字号设置），去掉后文本完全由本类控制
		LocalText localText = label.GetComponent<LocalText>();
		if (localText != null)
		{
			UnityEngine.Object.Destroy(localText);
		}
		RectTransform rect = label.rectTransform;
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(220f, 30f);
		rect.anchoredPosition = new Vector2(0f, -22f);
		label.enableAutoSizing = false;
		label.fontSize = 18f;
		label.overflowMode = TextOverflowModes.Overflow;
		label.raycastTarget = false;
		label.SetLocalText(displayName);
		label.gameObject.SetActivate(active: true);
	}

	// 进入传送态时地图图标可能已存在，统一刷新一次已有标签
	private void RefreshCursorNames()
	{
		foreach (KeyValuePair<long, RectTransform> pair in m_MapNpcCursorTrans)
		{
			if (pair.Value == null)
			{
				continue;
			}
			Transform label = pair.Value.Find("CursorName");
			if (label == null)
			{
				continue;
			}
			TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
			if (text == null)
			{
				continue;
			}
			NpcEntity entity = WorldManager.Instance.GetEntity(pair.Key) as NpcEntity;
			if (entity != null)
			{
				text.SetLocalText(GetCursorDisplayName(entity));
			}
		}
	}

	private List<RectTransform> NpcIcon()
	{
		List<RectTransform> list = new List<RectTransform>();
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			if (!(item.Value is NpcController))
			{
				continue;
			}
			NpcController npcController = (NpcController)item.Value;
			NpcPrototype.NPC_SUB_TYPE npcSubType = npcController.m_Entity.m_NpcPrototype.NpcSubType;
			if (npcController.m_Entity == null || npcController.m_Entity == null || !npcController.m_Entity.isActive)
			{
				continue;
			}
			bool flag = npcController.m_NpcEntity.IsKeJiaoHuWuTi() && npcController.m_NpcEntity.m_Type13IsJiaoHuGuo == 0;
			if ((npcController.m_Entity.m_NpcPrototype.baseId == 3061 || (npcController.m_Entity.m_NpcPrototypeBase != null && npcController.m_Entity.m_NpcPrototypeBase.id == 3061)) && (npcController.m_Entity.m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_LOCAL || npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT) && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG && (npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_DaZuo || Excalibur.Singleton<XiangShi>.Instance == null || !Excalibur.Singleton<XiangShi>.Instance.CanShowPoint(npcController.guid, isBigMap: true)) && !flag)
			{
				continue;
			}
		NpcEntity npcEntity = npcController.m_Entity;
		// 只在图标首次创建时取名并挂标签，避免每帧重复查交互表/传送表
		bool isNewCursor = !m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid);
		bool flag2 = false;
		bool flag3 = false;
		bool showTip = true;
			if (npcEntity.m_EntityType == EntityType.P_NPC)
			{
				if (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT)
				{
					if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
					{
						m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapFishpointCursor, mask.transform);
						flag3 = true;
						showTip = false;
					}
				}
				else if ((npcEntity.m_NpcPrototype.npcAttribute & 0x10) != 0 && npcEntity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
				{
					if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
					{
						m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapBossCursor, mask.transform);
						flag3 = true;
					}
				}
				else
				{
					switch (npcSubType)
					{
					case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
					{
						if (npcController.m_Entity.m_NpcPrototype.miscValue3 > 0 || npcController.m_Entity is TreasureEntity { m_nOpenedTimes: >0 })
						{
							continue;
						}
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
						{
							m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapBoxCursor, mask.transform);
						}
						if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(9, out var value12) && !value12)
						{
							flag2 = true;
						}
						break;
					}
					case NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG:
					{
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
						{
							m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapXuanShangBangCursor, mask.transform);
							flag3 = true;
						}
						if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(10, out var value14) && !value14)
						{
							flag2 = true;
						}
						break;
					}
					case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
					{
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
						{
							RectTransform original = new RectTransform();
							switch (npcController.m_Entity.m_NpcPrototype.miscValue)
							{
							case 1:
								original = UILive1Cursor;
								break;
							case 2:
								original = UILive2Cursor;
								break;
							case 3:
								original = UILive3Cursor;
								break;
							case 4:
								original = UILive4Cursor;
								break;
							case 5:
								original = UILive5Cursor;
								break;
							case 6:
								original = UILive6Cursor;
								break;
							}
							m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(original, mask.transform);
							flag3 = true;
						}
						if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(12, out var value13) && !value13)
						{
							flag2 = true;
						}
						break;
					}
					case NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT:
					{
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
						{
							m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapTeleportCursor, mask.transform);
							flag3 = true;
						}
						if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(11, out var value11) && !value11)
						{
							flag2 = true;
						}
						break;
					}
					case NpcPrototype.NPC_SUB_TYPE.NST_DaZuo:
					{
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_entity.guid))
						{
							m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIDaZuoCursor, mask.transform);
						}
						if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(13, out var value10) && !value10)
						{
							flag2 = true;
						}
						break;
					}
					default:
					{
						bool flag4 = npcController.m_NpcEntity.IsCaoYao();
						bool flag5 = npcController.m_NpcEntity.IsKuangShi();
						flag4 = false;
						flag5 = false;
						if ((npcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && !npcController.m_NpcEntity.IsRandomNpc() && !flag4 && !flag5 && !flag && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG) || string.IsNullOrEmpty(npcController.m_NpcEntity.GetNpcName()) || !npcController.m_Entity.IsJiaoHuNpc())
						{
							continue;
						}
						if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
						{
							List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
							List<NpcInteract> npcInteractsByNpcIdAndType2 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_COOK);
							List<NpcInteract> npcInteractsByNpcIdAndType3 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ELIXIR);
							List<NpcInteract> npcInteractsByNpcIdAndType4 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_WASH);
							List<NpcInteract> npcInteractsByNpcIdAndType5 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_DAB);
							List<NpcInteract> npcInteractsByNpcIdAndType6 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
							if ((npcInteractsByNpcIdAndType2 != null && npcInteractsByNpcIdAndType2.Count > 0) || (npcInteractsByNpcIdAndType3 != null && npcInteractsByNpcIdAndType3.Count > 0) || (npcInteractsByNpcIdAndType4 != null && npcInteractsByNpcIdAndType4.Count > 0) || (npcInteractsByNpcIdAndType5 != null && npcInteractsByNpcIdAndType5.Count > 0) || (npcInteractsByNpcIdAndType6 != null && npcInteractsByNpcIdAndType6.Count > 0))
							{
								RectTransform rectTransform = UnityEngine.Object.Instantiate(UIMapShopCursor, mask.transform);
								Image component = rectTransform.GetComponent<Image>();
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
								m_MapNpcCursorTrans[npcController.m_Entity.guid] = rectTransform;
							}
							else if (npcInteractsByNpcIdAndType != null && npcInteractsByNpcIdAndType.Count > 0)
							{
								foreach (NpcInteract item2 in npcInteractsByNpcIdAndType)
								{
									if (item2.param0 > 0)
									{
										RectTransform rectTransform2 = UnityEngine.Object.Instantiate(UIMapShopCursor, mask.transform);
										rectTransform2.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SHOP, npcInteractsByNpcIdAndType.First().param0.ToString());
										m_MapNpcCursorTrans[npcController.m_Entity.guid] = rectTransform2;
										break;
									}
								}
								if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
								{
									m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapNpcCursor, mask.transform);
								}
							}
							else if (flag4)
							{
								RectTransform value = UnityEngine.Object.Instantiate(UICaoYaoCursor, mask.transform);
								m_MapNpcCursorTrans[npcController.m_Entity.guid] = value;
							}
							else if (flag5)
							{
								RectTransform value2 = UnityEngine.Object.Instantiate(UIKuangShiCursor, mask.transform);
								m_MapNpcCursorTrans[npcController.m_Entity.guid] = value2;
							}
							else if (flag)
							{
								RectTransform rectTransform3 = UnityEngine.Object.Instantiate(UIMapMuBiaoDianCursor, mask.transform);
								Image component2 = rectTransform3.GetComponent<Image>();
								component2.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "wenhao");
								component2.SetNativeSize();
								m_MapNpcCursorTrans[npcController.m_Entity.guid] = rectTransform3;
							}
							else
							{
								RectTransform rectTransform4 = UnityEngine.Object.Instantiate(UIMapNpcCursor, mask.transform);
								m_MapNpcCursorTrans[npcController.m_Entity.guid] = rectTransform4;
								Image component3 = rectTransform4.GetComponent<Image>();
								if (npcController.CanAttack(PlayerController.Instance))
								{
									component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcHongMing");
								}
								else if (npcController.m_NpcEntity.IsRandomNpc())
								{
									component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcTeShu");
								}
								else
								{
									component3.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcPuTong");
								}
							}
							flag3 = true;
						}
						else
						{
							List<NpcInteract> npcInteractsByNpcIdAndType7 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
							if (npcInteractsByNpcIdAndType7 != null && npcInteractsByNpcIdAndType7.Count > 0)
							{
								bool flag6 = false;
								foreach (NpcInteract item3 in npcInteractsByNpcIdAndType7)
								{
									if (item3.param0 > 0)
									{
										flag6 = true;
										break;
									}
								}
								if (flag6 && playerEntity.m_MapViewNewFilterToggle.TryGetValue(8, out var value3) && !value3)
								{
									flag2 = true;
								}
							}
							bool value7;
							if (npcController.CanAttack(PlayerController.Instance))
							{
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(7, out var value4) && !value4)
								{
									flag2 = true;
								}
							}
							else if (npcController.m_NpcEntity.IsRandomNpc())
							{
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(6, out var value5) && !value5)
								{
									flag2 = true;
								}
							}
							else if (flag)
							{
								if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(5, out var value6) && !value6)
								{
									flag2 = true;
								}
							}
							else if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(4, out value7) && !value7)
							{
								flag2 = true;
							}
							npcInteractsByNpcIdAndType7 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
							if ((npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG || (npcInteractsByNpcIdAndType7 != null && npcInteractsByNpcIdAndType7.Count > 0)) && playerEntity.m_MapViewNewFilterToggle.TryGetValue(10, out var value8) && !value8)
							{
								flag2 = true;
							}
						}
						if (!m_NpcCheckIconTime.TryGetValue(npcEntity, out var value9))
						{
							m_NpcCheckIconTime[npcEntity] = 0f;
							value9 = 0f;
						}
						if (!(Time.unscaledTime - value9 > 1f))
						{
							break;
						}
						m_NpcCheckIconTime[npcEntity] = Time.unscaledTime;
						Image component4 = m_MapNpcCursorTrans[npcController.m_Entity.guid].GetComponent<Image>();
						Sprite sprite = null;
						if (!(component4 != null))
						{
							break;
						}
						if (npcEntity.m_EntrustManager != null && Excalibur.Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(npcEntity.m_EntrustManager))
						{
							sprite = ((!Excalibur.Singleton<EntrustGlobalManager>.Instance.IsEntrustCanFinish(npcEntity.m_EntrustManager)) ? Tools.GetIconSprite(IconType.IT_MAPICON, "gantanhao") : Tools.GetIconSprite(IconType.IT_MAPICON, "wenhao"));
							flag2 = false;
						}
						if (sprite == null && flag)
						{
							sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "wenhao");
						}
						if (sprite == null)
						{
							List<NpcInteract> npcInteractsByNpcIdAndType8 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP);
							List<NpcInteract> npcInteractsByNpcIdAndType9 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_COOK);
							List<NpcInteract> npcInteractsByNpcIdAndType10 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ELIXIR);
							List<NpcInteract> npcInteractsByNpcIdAndType11 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_WASH);
							List<NpcInteract> npcInteractsByNpcIdAndType12 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_DAB);
							List<NpcInteract> npcInteractsByNpcIdAndType13 = NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG);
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
									foreach (NpcInteract item4 in npcInteractsByNpcIdAndType8)
									{
										if (item4.param0 > 0)
										{
											sprite = Tools.GetIconSprite(IconType.IT_SHOP, npcInteractsByNpcIdAndType8.First().param0.ToString());
										}
									}
								}
							}
						}
						if (sprite == null)
						{
							sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcPuTong");
							if (npcController.CanAttack(PlayerController.Instance))
							{
								sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcHongMing");
							}
							else if (npcController.m_NpcEntity.IsRandomNpc())
							{
								sprite = Tools.GetIconSprite(IconType.IT_MAPICON, "npcTeShu");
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
			if (flag3)
			{
				RectTransform rect = m_MapNpcCursorTrans[npcController.m_Entity.guid];
				Vector2 rectOriginSizeData = rect.localScale;
				if (AppGame.Instance.m_MobileTest)
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnNpcCorsurMouseIn(npcEntity, rect, rectOriginSizeData, showTip);
						OnNpcCorsurClick(npcEntity);
					}, null, null, npcController.Position);
				}
				else
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnNpcCorsurClick(npcEntity);
					}, delegate
					{
						OnNpcCorsurMouseIn(npcEntity, rect, rectOriginSizeData, showTip);
					}, delegate
					{
						OnNpcCorsurMouseOut(npcEntity, rect, rectOriginSizeData);
					}, npcController.Position);
				}
			}
			if (npcEntity.m_EntityType == EntityType.P_TELEPORT)
			{
				if (!m_MapNpcCursorTrans.ContainsKey(npcController.m_Entity.guid))
				{
					m_MapNpcCursorTrans[npcController.m_Entity.guid] = UnityEngine.Object.Instantiate(UIMapTeleportCursor, mask.transform);
				}
				if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(11, out var value15) && !value15)
				{
					flag2 = true;
				}
			}
		Vector3 vector = GetUnitMapPosition(npcController);
		RectTransform rectTransform5 = m_MapNpcCursorTrans[npcController.m_Entity.guid];
		if (isNewCursor && IsMapKeyPoint(npcEntity))
		{
			EnsureCursorName(rectTransform5, GetCursorDisplayName(npcEntity));
		}
		if (flag2)
			{
				rectTransform5.gameObject.SetActivate(active: false);
			}
			else
			{
				rectTransform5.gameObject.SetActivate(active: true);
			}
			rectTransform5.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
			rectTransform5.SetAsLastSibling();
			list.Add(rectTransform5);
		}
		foreach (KeyValuePair<int, Dictionary<long, long>> onActiveBox in WorldManager.Instance.m_OnActiveBoxList)
		{
			foreach (KeyValuePair<long, long> item5 in onActiveBox.Value)
			{
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(item5.Value) as NpcEntity;
				TreasureEntity treasureEntity2 = npcEntity2 as TreasureEntity;
				if (npcEntity2.isActive && treasureEntity2.m_nOpenedTimes <= 0)
				{
					if (!m_MapNpcCursorTrans.ContainsKey(npcEntity2.guid))
					{
						RectTransform value16 = UnityEngine.Object.Instantiate(UIBoxBaoZhangCursor, mask.transform);
						m_MapNpcCursorTrans[npcEntity2.guid] = value16;
					}
					Vector3 vector2 = WorldPositionToMapPosition(new Vector3(npcEntity2.m_NpcPrototype.x, npcEntity2.m_NpcPrototype.y, npcEntity2.m_NpcPrototype.z));
					RectTransform rectTransform6 = m_MapNpcCursorTrans[npcEntity2.guid];
					if (!rectTransform6.gameObject.activeSelf)
					{
						rectTransform6.gameObject.SetActivate(active: true);
					}
					rectTransform6.anchoredPosition = new Vector2(vector2.x - playerMapPos.x, vector2.y - playerMapPos.y) + scaledDragMapOffset;
					rectTransform6.SetAsLastSibling();
					list.Add(rectTransform6);
				}
			}
		}
		return list;
	}

	private List<RectTransform> MenPaiNpcIcon()
	{
		List<RectTransform> list = new List<RectTransform>();
		List<long> list2 = new List<long>();
		foreach (KeyValuePair<long, MapAreaShiLiPrototype> mTemplate in MapAreaShiLiPrototype.mTemplateList)
		{
			MenPaiEntity menPai = Excalibur.Singleton<MenPaiManager>.Instance.GetMenPaiEntity(mTemplate.Key);
			if (menPai == null)
			{
				continue;
			}
			MenPaiSoldierManager soldierManager = menPai.SoldierManager;
			if (soldierManager == null)
			{
				continue;
			}
			foreach (MenPaiSoldierTeamInfo team in soldierManager.GetVisibleTeam())
			{
				m_MapMenPaiNpcCursorTrans.TryGetValue(team.MainNpcId, out var rect);
				if (rect == null)
				{
					rect = UnityEngine.Object.Instantiate(UIMapMenPaiNpcCursor, mask.transform);
					rect.transform.Find("Select").SetActivate(active: false);
					if (team.MainNpc != null)
					{
						rect.Find("mask").Find("icon").GetComponent<Image>()
							.sprite = Tools.GetIconSprite(IconType.IT_HEAD, team.MainNpc.GetHeadIcon().ToString());
					}
					m_MapMenPaiNpcCursorTrans[team.MainNpcId] = rect;
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnMenPaiNpcCursorSelect(rect, menPai, team.MainNpcId);
					}, delegate
					{
						OnMenPaiNpcCursorMouseIn(rect);
					}, delegate
					{
						OnMenPaiNpcCursorMouseOut(rect);
					}, (team.MainNpc == null) ? Vector3.zero : team.MainNpc.savePos);
					rect.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMenPaiNpcCursorClick;
					if (Excalibur.Singleton<MenPaiManager>.Instance.IsNpcHaveMenPai(WorldManager.Instance.m_PlayerEntity.guid) && Excalibur.Singleton<MenPaiManager>.Instance.IsPlayerShiLi(menPai.m_MenPaiId))
					{
						playerMenPaiSoldier[team] = rect;
					}
				}
				Image component = rect.Find("Frame").GetComponent<Image>();
				ColorUtility.TryParseHtmlString(MapAreaShiLiPrototype.GetColor(menPai.MainMenPaiId), out var color);
				component.color = color;
				Vector3 vector = GetUnitMapPosition(team.MainNpc);
				RectTransform rectTransform = m_MapMenPaiNpcCursorTrans[team.MainNpcId];
				if (false || !m_ShiLiActive)
				{
					rectTransform.gameObject.SetActivate(active: false);
				}
				else
				{
					rectTransform.gameObject.SetActivate(active: true);
				}
				rectTransform.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				rectTransform.SetAsLastSibling();
				list.Add(rectTransform);
				list2.Add(team.MainNpcId);
			}
		}
		List<long> list3 = new List<long>();
		if (m_MapMenPaiNpcCursorTrans.Count > 0)
		{
			foreach (KeyValuePair<long, RectTransform> mapMenPaiNpcCursorTran in m_MapMenPaiNpcCursorTrans)
			{
				if (!list2.Contains(mapMenPaiNpcCursorTran.Key))
				{
					list3.Add(mapMenPaiNpcCursorTran.Key);
				}
			}
		}
		if (list3.Count > 0)
		{
			for (int num = 0; num < list3.Count; num++)
			{
				if (m_CurSoldierTeamInfo != null && m_CurSoldierTeamInfo.MainNpcId == list3[num])
				{
					HideArmyPanel();
				}
				RectTransform key = m_MapMenPaiNpcCursorTrans[list3[num]];
				if (activeMoveLine.ContainsKey(key))
				{
					UnityEngine.Object.Destroy(activeMoveLine[key].gameObject);
					if (activeIcon.ContainsKey(key))
					{
						UnityEngine.Object.Destroy(activeIcon[key].gameObject);
					}
					activeMoveLine.Remove(key);
					activeIcon.Remove(key);
				}
				if (activeSelectMoveLine.ContainsKey(key))
				{
					UnityEngine.Object.Destroy(activeSelectMoveLine[key].gameObject);
					activeSelectMoveLine.Remove(key);
				}
				UnityEngine.Object.Destroy(m_MapMenPaiNpcCursorTrans[list3[num]].gameObject);
				m_MapMenPaiNpcCursorTrans.Remove(list3[num]);
			}
		}
		return list;
	}

	private void DrawArmyMoveLine()
	{
		if (!m_ShiLiActive)
		{
			ClearMoveLineAndIcon();
			return;
		}
		if (m_CurSelectMenPaiNpcCursor != null && m_CurSoldierTeamInfo != null)
		{
			DrawMoveLine(m_CurSelectMenPaiNpcCursor, m_CurSoldierTeamInfo);
		}
		if (selectedMenPaiSoldier.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> item in selectedMenPaiSoldier)
		{
			DrawMoveLine(item.Value, item.Key);
		}
	}

	private bool NeedDrawLine(MenPaiSoldierTeamInfo teamInfo)
	{
		if (teamInfo.SoldierState == MenPaiSoldierState.待命 || teamInfo.SoldierState == MenPaiSoldierState.战斗)
		{
			return false;
		}
		return true;
	}

	private void DrawMoveLine(RectTransform rect, MenPaiSoldierTeamInfo teamInfo)
	{
		if (NeedDrawLine(teamInfo))
		{
			Vector3 targetPos = teamInfo.TargetPos;
			int num = -1;
			switch (teamInfo.SoldierState)
			{
			case MenPaiSoldierState.行军:
			case MenPaiSoldierState.支援:
				num = 0;
				break;
			case MenPaiSoldierState.移动:
			case MenPaiSoldierState.驻守:
				num = 1;
				break;
			}
			activeMoveLine.TryGetValue(rect, out var value);
			if (value == null)
			{
				value = GetLine();
				activeMoveLine[rect] = value;
			}
			Vector2 vector = WorldPositionToMapPosition(targetPos) - playerMapPos + scaledDragMapOffset;
			value.SetActivate(active: true);
			value.transform.SetAsLastSibling();
			value.SetStartPoint(rect.anchoredPosition);
			value.SetEndPoint(vector);
			value.Reset();
			activeIcon.TryGetValue(rect, out var value2);
			if (value2 == null)
			{
				value2 = UnityEngine.Object.Instantiate(ArmyMoveIcon, mask);
				activeIcon[rect] = value2;
			}
			value2.SetActivate(active: true);
			value2.rectTransform.anchoredPosition = vector;
			value2.sprite = armyIconSprites[num];
			value2.SetNativeSize();
			value2.transform.SetAsLastSibling();
		}
	}

	private void ClearMoveLineAndIcon()
	{
		if (activeMoveLine.Count > 0)
		{
			foreach (KeyValuePair<RectTransform, UILineMatching> item in activeMoveLine)
			{
				if (activeIcon.ContainsKey(item.Key))
				{
					UnityEngine.Object.Destroy(activeIcon[item.Key].gameObject);
				}
				UnityEngine.Object.Destroy(item.Value.gameObject);
			}
		}
		activeMoveLine.Clear();
		activeIcon.Clear();
	}

	private void DrawArmySelectMoveLine()
	{
		if (!m_ShiLiActive)
		{
			ClearSelectMoveLine();
		}
		else
		{
			if (m_CurMouseCursorType == MouseCursorType.None)
			{
				return;
			}
			if (m_CurSelectMenPaiNpcCursor != null && m_CurSoldierTeamInfo != null)
			{
				DrawSelectMoveLine(m_CurSelectMenPaiNpcCursor);
			}
			if (selectedMenPaiSoldier.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> item in selectedMenPaiSoldier)
			{
				DrawSelectMoveLine(item.Value);
			}
		}
	}

	private void DrawSelectMoveLine(RectTransform rect)
	{
		activeSelectMoveLine.TryGetValue(rect, out var value);
		if (value == null)
		{
			value = GetLine();
			activeSelectMoveLine[rect] = value;
		}
		AppGame.ScreenPointToLocalPointInRectangle(mask, Input.mousePosition, out var localPoint);
		value.SetActivate(active: true);
		value.transform.SetAsLastSibling();
		value.SetStartPoint(rect.anchoredPosition);
		value.SetEndPoint(localPoint);
		value.Reset();
	}

	private void ClearSelectMoveLine()
	{
		if (activeSelectMoveLine.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<RectTransform, UILineMatching> item in activeSelectMoveLine)
		{
			UnityEngine.Object.Destroy(item.Value.gameObject);
		}
		activeSelectMoveLine.Clear();
	}

	private UILineMatching GetLine()
	{
		return UnityEngine.Object.Instantiate(ArmyMoveLine, mask).GetComponent<UILineMatching>();
	}

	private void DrawArmySelectFrame()
	{
		if (!m_ShiLiActive || !isArmySelectDraging)
		{
			UIArmySelectFrame.SetActivate(active: false);
			return;
		}
		UIArmySelectFrame.SetActivate(active: true);
		AppGame.ScreenPointToLocalPointInRectangle(mask, dragStartPosition, out var localPoint);
		AppGame.ScreenPointToLocalPointInRectangle(mask, Input.mousePosition, out var localPoint2);
		Vector2 vector = localPoint2 - localPoint;
		Vector2 pivot = Vector2.one * 0.5f;
		pivot.x = ((!(vector.x > 0f)) ? 1 : 0);
		pivot.y = ((!(vector.y > 0f)) ? 1 : 0);
		UIArmySelectFrame.pivot = pivot;
		UIArmySelectFrame.sizeDelta = new Vector2(Mathf.Abs(vector.x), Mathf.Abs(vector.y));
		UIArmySelectFrame.SetAsLastSibling();
	}

	private void UpdateSelectPlayerMenPaiSoldier()
	{
		if (playerMenPaiSoldier.Count == 0)
		{
			return;
		}
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		foreach (KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> item in playerMenPaiSoldier)
		{
			if (item.Value == null)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (selectedMenPaiSoldier.ContainsKey(list[i]))
				{
					m_ShiLiInfo.UpdateMultipleArmyPanel(list[i], isAdd: false);
					selectedMenPaiSoldier.Remove(list[i]);
					if (selectedMenPaiSoldier.Count == 0)
					{
						m_ShiLiInfo.ShowOrHideMultipleArmyPanel(isShow: false);
					}
				}
				playerMenPaiSoldier.Remove(list[i]);
			}
		}
		if (playerMenPaiSoldier.Count == 0 || !isArmySelectDraging || !m_ShiLiActive)
		{
			return;
		}
		foreach (KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> item2 in playerMenPaiSoldier)
		{
			Vector2 screenPoint = AppGame.Instance.uiCamera.WorldToScreenPoint(item2.Value.position);
			if (RectTransformUtility.RectangleContainsScreenPoint(UIArmySelectFrame, screenPoint, AppGame.Instance.uiCamera))
			{
				m_ShiLiInfo.ShowOrHideMultipleArmyPanel(isShow: true);
				m_ShiLiInfo.UpdateMultipleArmyPanel(item2.Key, isAdd: true);
				item2.Value.Find("Select").SetActivate(active: true);
				selectedMenPaiSoldier[item2.Key] = item2.Value;
				continue;
			}
			item2.Value.Find("Select").SetActivate(active: false);
			m_ShiLiInfo.UpdateMultipleArmyPanel(item2.Key, isAdd: false);
			if (selectedMenPaiSoldier.ContainsKey(item2.Key))
			{
				selectedMenPaiSoldier.Remove(item2.Key);
			}
		}
	}

	private void OnArmySelectFrameDragEnd()
	{
		if (selectedMenPaiSoldier.Count == 0)
		{
			m_ShiLiInfo.ShowOrHideMultipleArmyPanel(isShow: false);
		}
		else if (selectedMenPaiSoldier.Count == 1)
		{
			KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> keyValuePair = selectedMenPaiSoldier.ElementAt(0);
			OnMenPaiNpcCursorSelect(keyValuePair.Value, keyValuePair.Key.SelfMenPai, keyValuePair.Key.MainNpcId);
			selectedMenPaiSoldier.Clear();
		}
	}

	private void ClearSelectedMenPaiNpcCursor()
	{
		ClearMoveLineAndIcon();
		if (selectedMenPaiSoldier.Count > 0)
		{
			foreach (KeyValuePair<MenPaiSoldierTeamInfo, RectTransform> item in selectedMenPaiSoldier)
			{
				if (!(item.Value == null))
				{
					item.Value.Find("Select").SetActivate(active: false);
				}
			}
		}
		selectedMenPaiSoldier.Clear();
	}

	private void MenPaiWarIcon()
	{
		Dictionary<int, MenPaiWarInfo> activeWar = Excalibur.Singleton<MenPaiWarManager>.Instance.GetActiveWar();
		if (activeWar.Count > 0)
		{
			foreach (KeyValuePair<int, MenPaiWarInfo> battle in activeWar)
			{
				m_MenPaiWarCursorTrans.TryGetValue(battle.Key, out var rect);
				if (rect == null)
				{
					rect = UnityEngine.Object.Instantiate(UIMenPaiWarCursor, mask.transform);
					m_MenPaiWarCursorTrans[battle.Key] = rect;
					AddCursorAllEvent(rect, delegate(PointerEventData eventData)
					{
						OnMenPaiWarCursorSelect(eventData, rect, battle.Value);
					}, delegate
					{
						OnMenPaiWarCursorMouseIn(rect);
					}, delegate
					{
						OnMenPaiWarCursorMouseOut(rect);
					});
				}
				rect.SetActivate(m_ShiLiActive);
				rect.SetAsLastSibling();
				Vector2 vector = WorldPositionToMapPosition(MapAreaShiLiPrototype.GetBattlePos(battle.Key));
				rect.anchoredPosition = vector - playerMapPos + scaledDragMapOffset;
			}
		}
		List<int> list = new List<int>();
		if (m_MenPaiWarCursorTrans.Count > 0)
		{
			foreach (KeyValuePair<int, RectTransform> menPaiWarCursorTran in m_MenPaiWarCursorTrans)
			{
				if (!activeWar.ContainsKey(menPaiWarCursorTran.Key))
				{
					list.Add(menPaiWarCursorTran.Key);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (m_CurSelectMenPaiWarCursor != null && m_MenPaiWarCursorTrans[list[num]] == m_CurSelectMenPaiWarCursor)
			{
				HideWarInfoPanel();
			}
			UnityEngine.Object.Destroy(m_MenPaiWarCursorTrans[list[num]].gameObject);
			m_MenPaiWarCursorTrans.Remove(list[num]);
		}
	}

	private void CustomPosList()
	{
		RefreshCustomTarget();
	}

	private void CustomPos()
	{
		if (m_ShiLiActive)
		{
			customMoBiaoRectTransform?.SetActivate(active: false);
			UITempTargetCursor?.SetActivate(active: false);
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (m_TempTargetPos != -Vector3.one)
			{
				UITempTargetCursor.anchoredPosition = WorldPositionToMapPosition(m_TempTargetPos) - playerMapPos + scaledDragMapOffset;
				UITempTargetCursor.SetActivate(active: true);
				UITempTargetCursor.SetAsLastSibling();
			}
			else
			{
				UITempTargetCursor.SetActivate(active: false);
			}
		}
		if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos != Vector3.zero)
		{
			if (customMoBiaoRectTransform == null)
			{
				customMoBiaoRectTransform = UnityEngine.Object.Instantiate(UICustomMuBiaoCursor, mask.transform);
				customMoBiaoRectTransform.SetActivate(active: true);
				customMoBiaoRectTransformOriginSizeDelta = customMoBiaoRectTransform.sizeDelta;
				PointerInOutClickComponnet orAddComponent = customMoBiaoRectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
				if (!AppGame.Instance.m_MobileTest)
				{
					orAddComponent.On_MouseIn = delegate
					{
						OnCustomMuBiaoRectMouseIn(customMoBiaoRectTransform);
					};
					orAddComponent.On_MouseOut = delegate
					{
						OnCustomMuBiaoRectMouseOut(customMoBiaoRectTransform);
					};
				}
				orAddComponent.On_MouseClick = delegate
				{
					ExitMarkState();
					ExitLeftScrollSelectState();
					if (AppGame.Instance.m_MobileTest)
					{
						OnCustomMuBiaoRectMouseIn(customMoBiaoRectTransform);
					}
					OnCustomMuBiaoRectMouseClick(customMoBiaoRectTransform);
				};
			}
			customMoBiaoRectTransform.anchoredPosition = WorldPositionToMapPosition(WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos) - playerMapPos + scaledDragMapOffset;
			customMoBiaoRectTransform.SetActivate(active: true);
			customMoBiaoRectTransform.SetAsLastSibling();
		}
		else
		{
			customMoBiaoRectTransform.SetActivate(active: false);
		}
	}

	private void MapAreaName()
	{
		int item = m_MaxLevel;
		if (zoomScale < 2f)
		{
			item = 3;
		}
		if (zoomScale < 1.8f)
		{
			item = 2;
		}
		if (zoomScale < 1.5f)
		{
			item = 1;
		}
		if (zoomScale < 0.4f)
		{
			item = 0;
		}
		List<int> list = new List<int>();
		list.Add(item);
		list.Sort(delegate(int a, int b)
		{
			if (a < b)
			{
				return 1;
			}
			return (a > b) ? (-1) : 0;
		});
		m_ActiveAreaLevelAndName.Clear();
		foreach (int item2 in list)
		{
			int num = Mathf.Min(m_MaxLevel, item2);
			if (num == 4 || !m_AreaLevelAndNameDics.TryGetValue(num, out var value))
			{
				continue;
			}
			foreach (AreaLevelAndName item3 in value)
			{
				if (m_ShiLiActive && item3.shiliid > 0)
				{
					continue;
				}
				if (!m_CreatedAreaLevelAndNameDic.TryGetValue(item3, out var value2))
				{
					value2 = UnityEngine.Object.Instantiate(UIMapAreaName, mask.transform).FindChildCustom<TextMeshProUGUI>();
					string text = "";
					string text2 = item3.name;
					for (int num2 = 0; num2 < text2.Length; num2++)
					{
						text += text2[num2];
					}
					value2.SetLocalText(text);
					m_CreatedAreaLevelAndNameDic[item3] = value2;
					if (!string.IsNullOrEmpty(item3.iconPath))
					{
						Image component = value2.transform.parent.GetComponent<Image>();
						component.sprite = Tools.GetIconSprite(IconType.IT_MAPICON, item3.iconPath);
						component.SetNativeSize();
						component.color = new Color(1f, 1f, 1f, 1f);
					}
					else
					{
						value2.transform.parent.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
					}
				}
				Vector3 vector = WorldPositionToMapPosition(item3.centerWorldPos);
				value2.transform.parent.SetActivate(active: true);
				value2.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				value2.transform.parent.GetComponent<RectTransform>().SetAsLastSibling();
				m_ActiveAreaLevelAndName.Add(item3);
			}
		}
		LoadShiLiArea(scaledDragMapOffset, playerMapPos);
		List<AreaLevelAndName> list2 = null;
		foreach (KeyValuePair<AreaLevelAndName, TextMeshProUGUI> item4 in m_CreatedAreaLevelAndNameDic)
		{
			if (!m_ActiveAreaLevelAndName.Contains(item4.Key))
			{
				if (list2 == null)
				{
					list2 = new List<AreaLevelAndName>();
				}
				list2.Add(item4.Key);
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (AreaLevelAndName item5 in list2)
		{
			UnityEngine.Object.Destroy(m_CreatedAreaLevelAndNameDic[item5].transform.parent.gameObject);
			m_CreatedAreaLevelAndNameDic.Remove(item5);
		}
	}

	private List<object> ZaoYuZhanIcon()
	{
		if (Time.unscaledTime - m_LastFuBenDianUpdateTime >= 1f)
		{
			m_LastFuBenDianUpdateTime = Time.unscaledTime;
			m_FuBenMapInfoTemp = Excalibur.Singleton<FuBenManager>.Instance.GetFuBenInfoForMap();
		}
		m_ActiveFuBenKeys.Clear();
		foreach (FuBenManager.FuBenMapInfo fuBenMapInfo in m_FuBenMapInfoTemp)
		{
			Vector3 vector = WorldPositionToMapPosition(fuBenMapInfo.m_NpcEntity.savePos);
			if (!m_FuBenTrans.TryGetValue(fuBenMapInfo.m_FuBen, out var cursor))
			{
				cursor = UnityEngine.Object.Instantiate(UIMapFuBenCursor, mask.transform);
				cursor.SetActivate(active: true);
				m_FuBenTrans[fuBenMapInfo.m_FuBen] = cursor;
				Vector2 localScale = cursor.localScale;
				AddCursorPointerInOutClickEvent(cursor, delegate
				{
					OnFuBenMouseIn(cursor, localScale, fuBenMapInfo);
				}, null, null, fuBenMapInfo.m_NpcEntity.savePos);
			}
			if (cursor != null)
			{
				Vector2 anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				cursor.anchoredPosition = anchoredPosition;
				cursor.SetAsLastSibling();
				m_ActiveFuBenKeys.Add(fuBenMapInfo.m_FuBen);
			}
		}
		List<object> list = null;
		foreach (KeyValuePair<object, RectTransform> fuBenTran in m_FuBenTrans)
		{
			object key = fuBenTran.Key;
			if (!m_ActiveFuBenKeys.Contains(key))
			{
				if (list == null)
				{
					list = new List<object>();
				}
				list.Add(key);
			}
		}
		if (list != null)
		{
			foreach (object item in list)
			{
				UnityEngine.Object.Destroy(m_FuBenTrans[item].gameObject);
				m_FuBenTrans.Remove(item);
			}
		}
		return list;
	}

	private List<object> MapTargetPos()
	{
		if (Time.unscaledTime - m_LastMuBiaoDianUpdateTime >= 1f)
		{
			m_LastMuBiaoDianUpdateTime = Time.unscaledTime;
			m_MapAreaEventsTemp.Clear();
			m_MapMuBiaoPosDic.Clear();
			Excalibur.Singleton<MapAreaEventManager>.Instance.GetMapAreaEventNeedShowInQuest(ref m_MapAreaEventsTemp);
			foreach (MapAreaEvent item in m_MapAreaEventsTemp)
			{
				Dictionary<object, Vector3> muBiaoPosDic = item.GetMuBiaoPosDic();
				m_MapMuBiaoPosDic.AddRange(muBiaoPosDic);
			}
		}
		m_ActiveMuBiaoDianKeys.Clear();
		foreach (KeyValuePair<object, Vector3> item2 in m_MapMuBiaoPosDic)
		{
			object key = item2.Key;
			Vector3 vector = WorldPositionToMapPosition(item2.Value);
			if (!m_MapMuBiaoTrans.TryGetValue(key, out var value))
			{
				value = UnityEngine.Object.Instantiate(UIMapMuBiaoDianCursor, mask.transform);
				value.SetActivate(active: true);
				m_MapMuBiaoTrans[key] = value;
			}
			if (value != null)
			{
				Vector2 anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				value.anchoredPosition = anchoredPosition;
				value.SetAsLastSibling();
				m_ActiveMuBiaoDianKeys.Add(key);
			}
		}
		List<object> list = null;
		foreach (KeyValuePair<object, RectTransform> mapMuBiaoTran in m_MapMuBiaoTrans)
		{
			object key2 = mapMuBiaoTran.Key;
			if (!m_ActiveMuBiaoDianKeys.Contains(key2))
			{
				if (list == null)
				{
					list = new List<object>();
				}
				list.Add(key2);
			}
		}
		if (list != null)
		{
			foreach (object item3 in list)
			{
				UnityEngine.Object.Destroy(m_MapMuBiaoTrans[item3].gameObject);
				m_MapMuBiaoTrans.Remove(item3);
			}
		}
		return list;
	}

	private void XuanShangIcon()
	{
		if (Time.unscaledTime - m_LastShowXuanShangUpdateTime >= 1f)
		{
			m_LastShowXuanShangUpdateTime = Time.unscaledTime;
			m_CurrentShowXuanShangQuests = Excalibur.Singleton<XuanShangManager>.Instance.GetDoingZuiZhongXuanShangQuests();
		}
		m_ActiveXuanShangQuests.Clear();
		if (m_CurrentShowXuanShangQuests.Count > 0)
		{
			foreach (XuanShangQuest xuanShangQuest in m_CurrentShowXuanShangQuests)
			{
				if (!xuanShangQuest.GetZhiYingTargetPos(out var targetPos))
				{
					continue;
				}
				if (!m_CreatedXuanShangQuestCursors.TryGetValue(xuanShangQuest, out var cursorRectTransform))
				{
					cursorRectTransform = UnityEngine.Object.Instantiate(UIMapXuanShangTaskCursor, mask.transform);
					Vector2 localScale = cursorRectTransform.localScale;
					if (AppGame.Instance.m_MobileTest)
					{
						AddCursorPointerInOutClickEvent(cursorRectTransform, delegate
						{
							OnXuanShangMouseIn(cursorRectTransform, localScale, xuanShangQuest);
							OnXuanShangMouseClick(xuanShangQuest);
						}, null, null, targetPos);
					}
					else
					{
						AddCursorPointerInOutClickEvent(cursorRectTransform, delegate
						{
							OnXuanShangMouseClick(xuanShangQuest);
						}, delegate
						{
							OnXuanShangMouseIn(cursorRectTransform, localScale, xuanShangQuest);
						}, delegate
						{
							OnXuanShangMouseOut(cursorRectTransform, localScale, xuanShangQuest);
						}, targetPos);
					}
					m_CreatedXuanShangQuestCursors[xuanShangQuest] = cursorRectTransform;
					SetQuestIndex(xuanShangQuest, cursorRectTransform);
				}
				Vector3 vector = WorldPositionToMapPosition(targetPos);
				if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(2, out var value) && !value)
				{
					cursorRectTransform.SetActivate(active: false);
				}
				else
				{
					cursorRectTransform.SetActivate(active: true);
				}
				cursorRectTransform.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				cursorRectTransform.SetAsLastSibling();
				if (m_NpcCheckIconTime.TryGetValue(xuanShangQuest, out var value2) && Time.unscaledTime - value2 > 1f)
				{
					m_NpcCheckIconTime[xuanShangQuest] = Time.unscaledTime;
					SetQuestIndex(xuanShangQuest, cursorRectTransform);
				}
				else
				{
					m_NpcCheckIconTime[xuanShangQuest] = 0f;
				}
				m_ActiveXuanShangQuests.Add(xuanShangQuest);
			}
		}
		List<XuanShangQuest> list = null;
		foreach (KeyValuePair<XuanShangQuest, RectTransform> createdXuanShangQuestCursor in m_CreatedXuanShangQuestCursors)
		{
			XuanShangQuest key = createdXuanShangQuestCursor.Key;
			if (!m_ActiveXuanShangQuests.Contains(key))
			{
				if (list == null)
				{
					list = new List<XuanShangQuest>();
				}
				list.Add(key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (XuanShangQuest item in list)
		{
			UnityEngine.Object.Destroy(m_CreatedXuanShangQuestCursors[item]);
			m_CreatedXuanShangQuestCursors.Remove(item);
		}
	}

	private void EntrustIcon()
	{
		if (Time.unscaledTime - m_LastShowEntrustUpdateTime >= 1f)
		{
			m_LastShowEntrustUpdateTime = Time.unscaledTime;
			m_CurrentShowEntrustManagers = Excalibur.Singleton<EntrustGlobalManager>.Instance.GetNeedZhuiZhongEntrusts();
		}
		m_ActiveEntrustManagers.Clear();
		if (m_CurrentShowEntrustManagers.Count > 0)
		{
			foreach (EntrustManager entrustManager in m_CurrentShowEntrustManagers)
			{
				if (!entrustManager.GetZhiYingTargetPos(out var targetPos))
				{
					continue;
				}
				if (!m_CreatedEntrustManagerCursors.TryGetValue(entrustManager, out var cursorRectTransform))
				{
					cursorRectTransform = UnityEngine.Object.Instantiate(UIMapWeiTuoTaskCursor, mask.transform);
					Vector2 localScale = cursorRectTransform.localScale;
					if (AppGame.Instance.m_MobileTest)
					{
						AddCursorPointerInOutClickEvent(cursorRectTransform, delegate
						{
							OnWeiTuoMouseIn(cursorRectTransform, localScale, entrustManager);
							OnWeiTuoMouseClick(entrustManager);
						}, null, null, targetPos);
					}
					else
					{
						AddCursorPointerInOutClickEvent(cursorRectTransform, delegate
						{
							OnWeiTuoMouseClick(entrustManager);
						}, delegate
						{
							OnWeiTuoMouseIn(cursorRectTransform, localScale, entrustManager);
						}, delegate
						{
							OnWeiTuoMouseOut(cursorRectTransform, localScale, entrustManager);
						}, targetPos);
					}
					m_CreatedEntrustManagerCursors[entrustManager] = cursorRectTransform;
					SetQuestIndex(entrustManager, cursorRectTransform);
				}
				Vector3 vector = WorldPositionToMapPosition(targetPos);
				if (playerEntity.m_MapViewNewFilterToggle.TryGetValue(3, out var value) && !value)
				{
					cursorRectTransform.SetActivate(active: false);
				}
				else
				{
					cursorRectTransform.SetActivate(active: true);
				}
				cursorRectTransform.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
				cursorRectTransform.SetAsLastSibling();
				if (m_NpcCheckIconTime.TryGetValue(entrustManager, out var value2) && Time.unscaledTime - value2 > 1f)
				{
					m_NpcCheckIconTime[entrustManager] = Time.unscaledTime;
					SetQuestIndex(entrustManager, cursorRectTransform);
				}
				else
				{
					m_NpcCheckIconTime[entrustManager] = 0f;
				}
				m_ActiveEntrustManagers.Add(entrustManager);
			}
		}
		List<EntrustManager> list = null;
		foreach (KeyValuePair<EntrustManager, RectTransform> createdEntrustManagerCursor in m_CreatedEntrustManagerCursors)
		{
			EntrustManager key = createdEntrustManagerCursor.Key;
			if (!m_ActiveEntrustManagers.Contains(key))
			{
				if (list == null)
				{
					list = new List<EntrustManager>();
				}
				list.Add(key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (EntrustManager item in list)
		{
			UnityEngine.Object.Destroy(m_CreatedEntrustManagerCursors[item]);
			m_CreatedEntrustManagerCursors.Remove(item);
		}
	}

	private void QuestIcon()
	{
		List<QuestLog> doingMainBranchQuest = WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingMainBranchQuest();
		List<RectTransform> list = new List<RectTransform>();
		if (doingMainBranchQuest.Count > 0)
		{
			foreach (QuestLog item in doingMainBranchQuest)
			{
				QuestPrototype questPro = item.m_questPro;
				if ((questPro.questType != QUEST_TYPE.QUEST_TYPE_MAIN && questPro.questType != QUEST_TYPE.QUEST_TYPE_BRANCH) || questPro.finish_condition_groupid <= 0)
				{
					continue;
				}
				List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questPro.finish_condition_groupid);
				if (infoListByGroup == null)
				{
					continue;
				}
				foreach (ConditionPrototype item2 in infoListByGroup)
				{
					if (!item2.IsActiveIgnoreScript() || !item2.IsCanShow() || item2.IsAchievedIngoreScript())
					{
						continue;
					}
					RectTransform rectTransform = null;
					Vector3 targetPos = item2.GetTargetPos();
					if (targetPos.magnitude != 0f)
					{
						rectTransform = CreateOneTaskCursor(item, questPro, item2, targetPos);
					}
					if (rectTransform != null && targetPos != Vector3.zero)
					{
						Vector2 vector = WorldPositionToMapPosition(targetPos);
						bool value2;
						if (questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN && playerEntity.m_MapViewNewFilterToggle.TryGetValue(0, out var value) && !value)
						{
							rectTransform.gameObject.SetActivate(active: false);
						}
						else if (questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH && playerEntity.m_MapViewNewFilterToggle.TryGetValue(1, out value2) && !value2)
						{
							rectTransform.gameObject.SetActivate(active: false);
						}
						else
						{
							rectTransform.gameObject.SetActivate(active: true);
						}
						rectTransform.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
						rectTransform.SetAsLastSibling();
						list.Add(rectTransform);
						if (m_NpcCheckIconTime.TryGetValue(item, out var value3) && Time.unscaledTime - value3 > 1f)
						{
							m_NpcCheckIconTime[item] = Time.unscaledTime;
							SetQuestIndex(item, rectTransform);
						}
						else
						{
							m_NpcCheckIconTime[item] = 0f;
						}
					}
				}
			}
		}
		foreach (KeyValuePair<string, RectTransform> mapQuestCursorTran in m_MapQuestCursorTrans)
		{
			if ((mapQuestCursorTran.Value.gameObject.activeSelf && !list.Contains(mapQuestCursorTran.Value)) || m_ShiLiActive)
			{
				mapQuestCursorTran.Value.gameObject.SetActivate(active: false);
			}
		}
	}

	private void UpdateTeleportDetails()
	{
		if (!m_isOpen || WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		DoZoomInOut();
		scaledDragMapOffset = dragMapOffset * zoomScale;
		bigmap.sizeDelta = zoomScale * bigmapOriginSize;
		playerMapPos = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
		List<RectTransform> list = new List<RectTransform>();
		bigmap.gameObject.SetActivate(active: false);
		float num = textureWidth * zoomScale;
		float num2 = textureHeight * zoomScale;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		List<RectTransform> list2 = new List<RectTransform>();
		for (int i = 0; i < m_MapBlockTransDicOfIndex.Count; i++)
		{
			RectTransform rectTransform = m_MapBlockTransDicOfIndex[i];
			int num7 = i % xCount;
			int num8 = i / xCount;
			float num9 = (float)num7 * num;
			float num10 = (float)(yCount - 1 - num8) * num2;
			if (MathF.Abs(num9 - playerMapPos.x + scaledDragMapOffset.x + num * 0.5f) <= maskSizeMark.rect.width + num && MathF.Abs(num10 - playerMapPos.y + scaledDragMapOffset.y + num2 * 0.5f) <= maskSizeMark.rect.height + num2)
			{
				if (rectTransform == null)
				{
					if (m_MapBlockPathDicOfIndex.TryGetValue(i, out var value) && m_LoadedSprites.TryGetValue(value, out var value2))
					{
						GameObject obj = UnityEngine.Object.Instantiate(mapblock.gameObject, mask);
						obj.SetActivate(active: false);
						Image component = obj.GetComponent<Image>();
						Color color = component.color;
						Color color2 = component.color;
						color2.a = 0f;
						component.color = color2;
						component.DOColor(color, 0.5f).SetUpdate(isIndependentUpdate: true);
						component.sprite = value2;
						rectTransform = obj.GetComponent<RectTransform>();
						m_MapBlockTransDicOfIndex[i] = rectTransform;
					}
					else
					{
						LoadOneBlockSprite(i);
					}
				}
				Vector2 anchoredPosition = new Vector2(num9 - playerMapPos.x, num10 - playerMapPos.y) + scaledDragMapOffset;
				if (rectTransform != null)
				{
					TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
					if (componentInChildren != null)
					{
						componentInChildren.SetLocalText(i.ToString());
					}
					rectTransform.gameObject.SetActivate(active: true);
					rectTransform.gameObject.name = i.ToString();
					rectTransform.anchoredPosition = anchoredPosition;
					rectTransform.sizeDelta = new Vector2(num, num2);
					list2.Add(rectTransform);
				}
				if (num7 == 0)
				{
					num5 = anchoredPosition.x;
				}
				if (num7 == xCount - 1)
				{
					num6 = anchoredPosition.x + num;
				}
				if (yCount - 1 - num8 == 0)
				{
					num4 = anchoredPosition.y;
				}
				if (yCount - 1 - num8 == yCount - 1)
				{
					num3 = anchoredPosition.y + num2;
				}
			}
			else if (rectTransform != null)
			{
				rectTransform.SetActivate(active: false);
			}
		}
		UpdateShiLiRect();
		Vector2 zero = Vector2.zero;
		if (num5 != 0f && num5 > (0f - maskSizeMark.rect.width) * 0.5f + limitOffset.x)
		{
			zero.x = (0f - maskSizeMark.rect.width) * 0.5f + limitOffset.x - num5;
		}
		if (num4 != 0f && num4 > (0f - maskSizeMark.rect.height) * 0.5f + limitOffset.y)
		{
			zero.y = (0f - maskSizeMark.rect.height) * 0.5f + limitOffset.y - num4;
		}
		if (num6 != 0f && num6 < maskSizeMark.rect.width * 0.5f - limitOffset.x)
		{
			zero.x = maskSizeMark.rect.width * 0.5f - limitOffset.x - num6;
		}
		if (num3 != 0f && num3 < maskSizeMark.rect.height * 0.5f - limitOffset.y)
		{
			zero.y = maskSizeMark.rect.height * 0.5f - limitOffset.y - num3;
		}
		if (zero.magnitude != 0f)
		{
			foreach (RectTransform item in list2)
			{
				item.anchoredPosition += zero;
			}
			dragMapOffset += zero / zoomScale;
			scaledDragMapOffset = dragMapOffset * zoomScale;
		}
		List<int> teleports = TeleportTrans.GetTeleports((m_TelePortGuid == 0L) ? PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID : m_TelePortGuid);
		for (int j = 0; j < teleports.Count; j++)
		{
			NpcEntity entity = WorldManager.Instance.GetEntity(TeleportTrans.GetInfo(teleports[j]).teleportTarget) as NpcEntity;
			if (entity == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("未找到Entity id:{0}", TeleportTrans.GetInfo(teleports[j]).teleportTarget);
				}
				continue;
			}
			if (!m_MapNpcCursorTrans.ContainsKey(entity.guid))
			{
				m_MapNpcCursorTrans[entity.guid] = UnityEngine.Object.Instantiate(UIMapTeleportCursor, mask.transform);
				RectTransform rect = m_MapNpcCursorTrans[entity.guid];
				Vector2 rectOriginSizeData = rect.localScale;
				if (AppGame.Instance.m_MobileTest)
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnNpcCorsurMouseIn(entity, rect, rectOriginSizeData);
						OnTeleportClick(entity);
					}, delegate
					{
						InvokeMapTipAction();
					}, delegate
					{
						InvokeMapTipAction();
					}, entity.savePos, isTeleport: true);
				}
				else
				{
					AddCursorPointerInOutClickEvent(rect, delegate
					{
						OnTeleportClick(entity);
					}, delegate
					{
						OnNpcCorsurMouseIn(entity, rect, rectOriginSizeData);
					}, delegate
					{
						OnNpcCorsurMouseOut(entity, rect, rectOriginSizeData);
					}, entity.savePos, isTeleport: true);
				}
			}
			Vector3 vector = WorldPositionToMapPosition(entity.savePos);
			RectTransform rectTransform2 = m_MapNpcCursorTrans[entity.guid];
			rectTransform2.gameObject.SetActivate(active: true);
			rectTransform2.anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
			rectTransform2.SetAsLastSibling();
			list.Add(rectTransform2);
		}
		foreach (KeyValuePair<long, RectTransform> mapNpcCursorTran in m_MapNpcCursorTrans)
		{
			if (mapNpcCursorTran.Value.gameObject.activeSelf && !list.Contains(mapNpcCursorTran.Value))
			{
				mapNpcCursorTran.Value.gameObject.SetActivate(active: false);
			}
		}
		QuestIcon();
		XuanShangIcon();
		EntrustIcon();
		MapAreaName();
		UpdatePlayerCursor();
		UpdateGuideLine();
	}

	private void SwitchType()
	{
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			CancelArmyMoveSelect();
		}
		if (m_ShiLiActive)
		{
			HideShiLiPanel();
		}
		if (mapMark != null)
		{
			if (!mapMark.SafeClose())
			{
				mapMark.Close();
			}
			mapMark = null;
		}
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ShowYun(null, delegate
		{
			m_ShiLiActive = !m_ShiLiActive;
			mapBlackMask.SetActivate(!m_ShiLiActive);
			if (AppGame.Instance.m_MobileTest)
			{
				ExitMarkState();
				ExitLeftScrollSelectState();
				InvokeMapTipAction();
				btn_Mark?.SetActivate(!m_ShiLiActive);
			}
			btn_ShiLi.SetActivate(!m_ShiLiActive);
			btn_DiTu.SetActivate(m_ShiLiActive);
			m_LeftScrollView.SetActivate(!m_ShiLiActive);
			if (m_ShiLiActive)
			{
				foreach (KeyValuePair<RectTransform, Vector3> item in targetsInfo)
				{
					item.Key.SetActivate(active: false);
				}
			}
		});
	}

	public void LoadShiLiArea(Vector2 scaledDragMapOffset, Vector2 playerMapPos)
	{
		if (m_AreaLevelAndNameDics.TryGetValue(4, out var value))
		{
			foreach (AreaLevelAndName item in value)
			{
				if (!m_ShiLiAreaTrans.ContainsKey(item.name) && !item.iconPath.Equals(string.Empty) && Tools.GetIconSprite(IconType.IT_ShiLiArea, item.iconPath) != null)
				{
					MyImageEx component = UnityEngine.Object.Instantiate(m_ShiLiInfo.shiLiAreaPre, mask.transform).GetComponent<MyImageEx>();
					component.sprite = Tools.GetIconSprite(IconType.IT_ShiLiArea, item.iconPath);
					component.gameObject.name = "Map-" + item.name;
					m_ShiLiAreaTrans.Add(item.name, component);
					component.SetNativeSize();
				}
				if (m_ShiLiAreaTrans.ContainsKey(item.name))
				{
					Vector3 vector = WorldPositionToMapPosition(item.centerMapPos);
					m_ShiLiAreaTrans[item.name].GetComponent<RectTransform>().anchoredPosition = new Vector2(vector.x - playerMapPos.x, vector.y - playerMapPos.y) + scaledDragMapOffset;
					m_ShiLiAreaTrans[item.name].GetComponent<RectTransform>().SetAsLastSibling();
					ColorUtility.TryParseHtmlString(MapAreaShiLiPrototype.GetColor(Excalibur.Singleton<MenPaiManager>.Instance.GetMenPaiEntity(item.shiliid).MainMenPaiId), out var color);
					m_ShiLiAreaTrans[item.name].color = new Color(color.r, color.g, color.b, m_ShiLiAreaTrans[item.name].color.a);
				}
			}
			if (m_ShiLiActive)
			{
				foreach (AreaLevelAndName item2 in value)
				{
					if (!m_CreatedAreaLevelAndNameDic.TryGetValue(item2, out var value2))
					{
						value2 = UnityEngine.Object.Instantiate(UIMapAreaName, mask.transform).FindChildCustom<TextMeshProUGUI>();
						value2.SetLocalText(string.Empty);
						value2.transform.parent.name = item2.name;
						m_CreatedAreaLevelAndNameDic[item2] = value2;
						MapShiLiItem component2 = UnityEngine.Object.Instantiate(m_ShiLiInfo.shiLiNamePre, value2.transform.parent).GetComponent<MapShiLiItem>();
						component2.shiLiId = item2.shiliid;
						component2.name = item2.name;
						component2.Init();
						component2.transform.localPosition = Vector3.zero;
					}
					Vector3 vector2 = WorldPositionToMapPosition(item2.centerWorldPos);
					value2.transform.parent.SetActivate(active: true);
					value2.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(vector2.x - playerMapPos.x, vector2.y - playerMapPos.y) + scaledDragMapOffset;
					value2.transform.parent.GetComponent<RectTransform>().SetAsLastSibling();
					m_ActiveAreaLevelAndName.Add(item2);
				}
			}
		}
		MenPaiNpcIcon();
		MenPaiWarIcon();
	}

	private void RefreshCustomTarget()
	{
		if (m_ShiLiActive)
		{
			return;
		}
		Vector2 unitMapPosition = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
		Vector2 vector = dragMapOffset * zoomScale;
		if (!(WorldManager.Instance != null) || WorldManager.Instance.m_PlayerEntity == null || WorldManager.Instance.m_PlayerEntity.m_customTargetInfos == null)
		{
			return;
		}
		foreach (CustomTargetInfoData customTargetInfo in WorldManager.Instance.m_PlayerEntity.m_customTargetInfos)
		{
			Vector3 vector2 = new Vector3(customTargetInfo.data.posX, customTargetInfo.data.posY, customTargetInfo.data.posZ);
			RectTransform rect = FindRectByPos(vector2);
			if (rect != null)
			{
				targetsInfo[rect] = vector2;
			}
			else
			{
				rect = FindHideTarget();
				if (rect != null)
				{
					targetsInfo[rect] = vector2;
				}
				else
				{
					rect = UnityEngine.Object.Instantiate(UICustomMuBiaoCursor, mask.transform);
					targetsInfo.Add(rect, vector2);
					sizeDelta = rect.sizeDelta;
				}
			}
			PointerInOutClickComponnet orAddComponent = rect.GetOrAddComponent<PointerInOutClickComponnet>();
			if (!AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseIn = delegate(PointerEventData e)
				{
					OnCustomTargetRectMouseIn(e, rect);
				};
				orAddComponent.On_MouseOut = delegate
				{
					OnCustomTargetRectMouseOut(rect);
				};
			}
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = delegate(PointerEventData e)
				{
					if (!isMark)
					{
						OnButtonMarkClick();
					}
					OnCustomTargetRectMouseIn(e, rect);
					OnCustomTargetRectMouseOutRight(rect);
					MapMark.Instance.ChangeClearOneButtonState(isInteractable: true);
					ExitLeftScrollSelectState();
				};
			}
			else
			{
				orAddComponent.On_MouseClickRight = delegate
				{
					OnCustomTargetRectMouseOutRight(rect);
				};
			}
			rect.anchoredPosition = WorldPositionToMapPosition(vector2) - unitMapPosition + vector;
			string path = "Prefab/UISprite/UI_MapMark/标记" + customTargetInfo.data.index;
			rect.GetComponent<Image>().sprite = ResourceManager.Instance.GetSprite(path);
			rect.SetActivate(active: true);
			rect.SetAsLastSibling();
		}
	}

	private RectTransform FindRectByPos(Vector3 pos)
	{
		foreach (KeyValuePair<RectTransform, Vector3> item in targetsInfo)
		{
			if (item.Value.x == pos.x && item.Value.y == pos.y && item.Value.z == pos.z)
			{
				return item.Key;
			}
		}
		return null;
	}

	private void UpdateKeyInput()
	{
		if (Input.GetKeyDown(KeyCode.V) && WorldManager.Instance.m_PlayerEntity != null)
		{
			m_AnyPointTeleport = !m_AnyPointTeleport;
			Tools.ShowItemUsedPop(m_AnyPointTeleport ? "任意点传送已开启：左键点地图选位置，按 V 关闭" : "任意点传送已关闭");
		}
		if ((Input.GetKeyDown(KeyCode.Tab) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.Locate.IsPressed())) && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			SetShowWorldPos(WorldManager.Instance.m_PlayerEntity.m_UnitController.Position);
		}
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			Vector3 pos;
			if (findShow)
			{
				pos = GetInpuPos(input_X.text, input_Y.text);
			}
			else
			{
				pos = WorldManager.Instance.m_PlayerEntity.m_UnitController.Position;
				string text = $"{pos.x:F0}";
				string text2 = $"{pos.z:F0}";
				if (!input_X.text.Equals(text))
				{
					input_X.text = text;
				}
				if (!input_Y.text.Equals(text2))
				{
					input_Y.text = text2;
				}
			}
			string posAreaName = MapManager.Instance.GetPosAreaName(pos);
			if (!m_CurrentPosTitleText.text.Equals(posAreaName))
			{
				m_CurrentPosTitleText.SetLocalText(posAreaName);
			}
		}
		else
		{
			m_CurrentPlayerPosText.SetLocalText("");
		}
		RectTransform rectTransform = m_LeftScrollView.GetComponent<RectTransform>();
		if (m_LeftScrollViewOriginSize == Vector2.zero)
		{
			m_LeftScrollViewOriginSize = rectTransform.sizeDelta;
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(m_MouseInLeftChecker, Input.mousePosition, AppGame.Instance.uiCamera))
			{
				Vector2 sizeData = m_LeftScrollViewOriginSize;
				sizeData.y += 66 * (m_CreatedMapViewNewLeftScrollViewItem.Count - 5);
				if (rectTransform.sizeDelta != sizeData)
				{
					if (m_LeftScrollViewDownSequence != null && m_LeftScrollViewDownSequence.IsPlaying())
					{
						m_LeftScrollViewDownSequence.Kill();
						m_LeftScrollViewDownSequence = null;
					}
					if (m_LeftScrollViewUpSequence == null)
					{
						m_LeftScrollViewUpSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
						{
							rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, sizeData, v);
							m_LeftScrollView.verticalNormalizedPosition = 0f;
						}, 1f, 0.5f))
							.AppendCallback(delegate
							{
								m_LeftScrollViewUpSequence = null;
								rectTransform.sizeDelta = sizeData;
								m_LeftUpJianTou.SetActivate(active: false);
							});
					}
				}
			}
			else
			{
				if (rectTransform.sizeDelta != m_LeftScrollViewOriginSize)
				{
					if (m_LeftScrollViewUpSequence != null && m_LeftScrollViewUpSequence.IsPlaying())
					{
						m_LeftScrollViewUpSequence.Kill();
						m_LeftScrollViewUpSequence = null;
					}
					if (m_LeftScrollViewDownSequence == null)
					{
						m_LeftScrollViewDownSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
						{
							rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, m_LeftScrollViewOriginSize, v);
							m_LeftScrollView.verticalNormalizedPosition = 0f;
						}, 1f, 0.5f))
							.AppendCallback(delegate
							{
								m_LeftScrollViewDownSequence = null;
								rectTransform.sizeDelta = m_LeftScrollViewOriginSize;
								m_LeftUpJianTou.SetActivate(active: true);
							});
					}
				}
				if (m_MapViewNewQuestNpcPanel.isActiveAndEnabled)
				{
					m_MapViewNewQuestNpcPanel.Close();
					UnSelectAllMapViewNewLeftScrollViewItem();
				}
			}
		}
		keyDown = false;
		for (int num = 0; num < moveKeyCodeList.Length; num++)
		{
			if (Input.GetKey(moveKeyCodeList[num]) && !input_FindNpc.isFocused)
			{
				if (num <= 1)
				{
					dragMapOffset.y += mouseMoveSpeed[num] * keySpeedRatio;
				}
				else
				{
					dragMapOffset.x += mouseMoveSpeed[num] * keySpeedRatio;
				}
				keyDown = true;
			}
		}
		if (keyDown)
		{
			keySpeedRatio += 0.1f;
			keySpeedRatio = Mathf.Clamp(keySpeedRatio, 1f, 3f);
		}
		else
		{
			keySpeedRatio = 1f;
		}
	}

	private void DoZoomInOut()
	{
		if (m_Teleport && RoleInteract.Instance != null && RoleInteract.Instance.otherInteract.isActiveAndEnabled)
		{
			AppGame.ScreenPointToLocalPointInRectangle(RoleInteract.Instance.otherInteract.m_ScrollRect, Input.mousePosition, out var localPoint);
			if (RoleInteract.Instance.otherInteract.m_ScrollRect.rect.Contains(localPoint))
			{
				return;
			}
		}
		if (!m_IsHoverWarInfo)
		{
			m_ZoomOut.maxValue = maxZoomScale;
			m_ZoomOut.minValue = minZoomScale;
			m_ZoomOut.value = (float)LinerMap(zoomScale, minZoomScale, maxZoomScale, maxZoomScale, minZoomScale);
			TextMeshProUGUI textMeshProUGUI = m_ZoomOut.transform.FindChildCustom<TextMeshProUGUI>("zoomoutpercent");
			if (textMeshProUGUI != null)
			{
				float num = (zoomScale - minZoomScale) / (maxZoomScale - minZoomScale);
				textMeshProUGUI.SetLocalText(Mathf.Clamp(Mathf.RoundToInt(50f + 150f * num), 50, 200) + "%");
			}
			Zoom();
			if (Mathf.Abs(zoomScale - targetZoomScale) <= 0.01f)
			{
				zoomScale = targetZoomScale;
			}
			else
			{
				zoomScale = Mathf.Lerp(zoomScale, targetZoomScale, zoomScaleSpeed * Time.unscaledDeltaTime);
			}
		}
	}

	private void Zoom()
	{
		if (!WorldManager.Instance.useMouse)
		{
			return;
		}
		CanvasGroup canvasGroup = m_ZoomOut.GetOrAddComponent<CanvasGroup>();
		if (Input.mouseScrollDelta.magnitude > 0f)
		{
			bool flag = true;
			if (m_MapViewNewQuestNpcPanel.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(m_MapViewNewQuestNpcPanel.GetComponent<RectTransform>(), Input.mousePosition, AppGame.Instance.uiCamera))
			{
				flag = false;
			}
			if (!flag)
			{
				return;
			}
			if (Input.mouseScrollDelta.y > 0f)
			{
				targetZoomScale += zoomScaleDelta;
			}
			else
			{
				targetZoomScale -= zoomScaleDelta;
			}
			if (targetZoomScale > maxZoomScale)
			{
				targetZoomScale = maxZoomScale;
			}
			if (targetZoomScale < minZoomScale)
			{
				targetZoomScale = minZoomScale;
			}
			if (textureWidth * targetZoomScale * (float)xCount < maskSizeMark.rect.width)
			{
				targetZoomScale = maskSizeMark.rect.width / (float)xCount / textureWidth;
			}
			if (textureHeight * targetZoomScale * (float)yCount < maskSizeMark.rect.height)
			{
				targetZoomScale = maskSizeMark.rect.height / (float)yCount / textureHeight;
			}
			if (canvasGroup.alpha != 0f)
			{
				return;
			}
			if (m_DoZoomInOutAnimSequence != null)
			{
				m_DoZoomInOutAnimSequence.Kill();
				m_DoZoomInOutAnimSequence = null;
			}
			if (m_DoZoomInOutAnimSequence == null)
			{
				m_DoZoomInOutAnimSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
				{
					canvasGroup.alpha = v;
				}, 1f, 0.5f))
					.AppendInterval(1f)
					.AppendCallback(delegate
					{
						m_DoZoomInOutAnimSequence = null;
					});
			}
		}
		else if (m_DoZoomInOutAnimSequence == null)
		{
			m_DoZoomInOutAnimSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 0f, 0.5f))
				.AppendCallback(delegate
				{
					m_DoZoomInOutAnimSequence = null;
				});
		}
	}

	private void ZoomForMobile()
	{
		if (WorldManager.Instance.useMouse || Input.touchCount != 2)
		{
			return;
		}
		bSetTarget = false;
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		float num = Vector2.Distance(touch.position, touch2.position);
		float num2 = Vector2.Distance(touch.position - touch.deltaPosition, touch2.position - touch2.deltaPosition);
		float num3 = num - num2;
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"deltaScroll={num3}");
		}
		CanvasGroup canvasGroup = m_ZoomOut.GetOrAddComponent<CanvasGroup>();
		if (num3 != 0f)
		{
			targetZoomScale += num3 / 200f;
			if (targetZoomScale > maxZoomScale)
			{
				targetZoomScale = maxZoomScale;
			}
			if (targetZoomScale < minZoomScale)
			{
				targetZoomScale = minZoomScale;
			}
			if (textureWidth * targetZoomScale * (float)xCount < maskSizeMark.rect.width)
			{
				targetZoomScale = maskSizeMark.rect.width / (float)xCount / textureWidth;
			}
			if (textureHeight * targetZoomScale * (float)yCount < maskSizeMark.rect.height)
			{
				targetZoomScale = maskSizeMark.rect.height / (float)yCount / textureHeight;
			}
			if (canvasGroup.alpha != 0f)
			{
				return;
			}
			if (m_DoZoomInOutAnimSequence != null)
			{
				m_DoZoomInOutAnimSequence.Kill();
				m_DoZoomInOutAnimSequence = null;
			}
			if (m_DoZoomInOutAnimSequence == null)
			{
				m_DoZoomInOutAnimSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
				{
					canvasGroup.alpha = v;
				}, 1f, 0.5f))
					.AppendInterval(1f)
					.AppendCallback(delegate
					{
						m_DoZoomInOutAnimSequence = null;
					});
			}
		}
		else if (m_DoZoomInOutAnimSequence == null)
		{
			m_DoZoomInOutAnimSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 0f, 0.5f))
				.AppendCallback(delegate
				{
					m_DoZoomInOutAnimSequence = null;
				});
		}
	}

	public static double LinerMap(double value, double inputMin, double inputMax, double outputMin, double outputMax)
	{
		double num = Math.Max(Math.Min(value, inputMax), inputMin);
		double num2 = inputMax - inputMin;
		double num3 = (num - inputMin) / num2;
		double num4 = outputMax - outputMin;
		return num3 * num4 + outputMin;
	}

	private Vector2 GetUnitMapPosition(UnitController unit)
	{
		Vector3 position = unit.Position;
		return WorldPositionToMapPosition(position);
	}

	private Vector2 GetUnitMapPosition(NpcEntity unit)
	{
		if (unit == null)
		{
			return Vector2.zero;
		}
		Vector3 savePos = unit.savePos;
		return WorldPositionToMapPosition(savePos);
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
		float x2 = num * (m_BigMapResolution.x * zoomScale);
		float y = num2 * (m_BigMapResolution.y * zoomScale);
		return new Vector2(x2, y);
	}

	private Vector3 MapPositionToWorldPosition(Vector2 mapPos)
	{
		float x = mapPos.x;
		float y = mapPos.y;
		float num = x / (m_BigMapResolution.x * zoomScale);
		float num2 = y / (m_BigMapResolution.y * zoomScale);
		Vector3 vector = Vector2.zero;
		vector.x = (1f - num) * 3072f + -512f;
		vector.z = num2 * 2560f + -256f;
		Vector3 result = Vector2.zero;
		result.z = vector.x - m_MapWorldOffset.y;
		result.y = 0f;
		result.x = vector.z - m_MapWorldOffset.x;
		return result;
	}

	private RectTransform CreateOneTaskCursor(QuestLog questLog, QuestPrototype quest, ConditionPrototype conditionPrototype, Vector3 pos)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(quest.Id).Append("_").Append(conditionPrototype.id);
		string key = stringBuilder.ToString();
		if (!m_MapQuestCursorTrans.ContainsKey(key))
		{
			if (quest.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
			{
				m_MapQuestCursorTrans[key] = UnityEngine.Object.Instantiate(UIMapMainTaskCursor, mask.transform);
			}
			if (quest.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
			{
				m_MapQuestCursorTrans[key] = UnityEngine.Object.Instantiate(UIMapSubTaskCursor, mask.transform);
			}
			Vector2 rectOriginSizeData = m_MapQuestCursorTrans[key].localScale;
			if (AppGame.Instance.m_MobileTest)
			{
				AddCursorPointerInOutClickEvent(m_MapQuestCursorTrans[key], delegate
				{
					OnQuestMouseIn(quest, conditionPrototype, m_MapQuestCursorTrans[key], rectOriginSizeData, questLog);
					OnQuestCorsurClick(questLog);
				}, null, null, pos);
			}
			else
			{
				AddCursorPointerInOutClickEvent(m_MapQuestCursorTrans[key], delegate
				{
					OnQuestCorsurClick(questLog);
				}, delegate
				{
					OnQuestMouseIn(quest, conditionPrototype, m_MapQuestCursorTrans[key], rectOriginSizeData, questLog);
				}, delegate
				{
					OnQuestMouseOut(quest, conditionPrototype, m_MapQuestCursorTrans[key], rectOriginSizeData);
				}, pos);
			}
		}
		return m_MapQuestCursorTrans[key];
	}

	private void SetCustomCursor()
	{
	}

	private void OnBeginDragMap(PointerEventData eventData)
	{
		if (Input.touchCount >= 2)
		{
			isDraging = false;
			return;
		}
		if (m_CurMouseCursorType == MouseCursorType.None && eventData.button == PointerEventData.InputButton.Right)
		{
			isArmySelectDraging = true;
			HideShiLiPanel();
			AppGame.ScreenPointToLocalPointInRectangle(mask, dragStartPosition, out var localPoint);
			UIArmySelectFrame.anchoredPosition = localPoint;
		}
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			lastMousePosition = eventData.position;
			isDraging = true;
			if (m_SetShowWorldPosCoroutine != null)
			{
				StopCoroutine(m_SetShowWorldPosCoroutine);
			}
		}
	}

	private void OnEndDragMap(PointerEventData eventData)
	{
		if (Input.touchCount >= 2)
		{
			isDraging = false;
			return;
		}
		if (isArmySelectDraging)
		{
			isArmySelectDraging = false;
			UIArmySelectFrame.SetActivate(active: false);
			OnArmySelectFrameDragEnd();
		}
		isDraging = false;
	}

	private void OnDragMap(PointerEventData eventData)
	{
		if (Input.touchCount >= 2)
		{
			isDraging = false;
			bMobileDrag = false;
			return;
		}
		if (!bMobileDrag)
		{
			bMobileDrag = true;
			if (Input.touchCount > 0)
			{
				lastMousePosition = eventData.position;
			}
		}
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			Vector2 position = eventData.position;
			Vector2 vector = position - lastMousePosition;
			lastMousePosition = position;
			float num = canvasScaler.referenceResolution.x / (float)Screen.width;
			float num2 = canvasScaler.referenceResolution.y / (float)Screen.height;
			dragMapOffset += vector * ((num > num2) ? num : num2) / zoomScale;
		}
	}

	private void OnMouseClick(PointerEventData eventData)
	{
		if (isDraging || isArmySelectDraging || Input.touchCount >= 2)
		{
			return;
		}
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				CancelArmyMoveSelect();
				return;
			}
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				if (m_CurMouseCursorType == MouseCursorType.MHT_Move)
				{
					SetArmyMovePosition();
				}
				else
				{
					CancelArmyMoveSelect();
				}
				return;
			}
		}
		Vector2 position = eventData.position;
		AppGame.ScreenPointToLocalPointInRectangle(mask, position, out var localPoint);
		Vector2 unitMapPosition = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
		Vector2 vector = dragMapOffset * zoomScale;
		Vector2 mapPos = localPoint - vector + unitMapPosition;
		Vector3 vector2 = MapPositionToWorldPosition(mapPos);
		if (isMark && mapMark != null)
		{
			if (MapMark.Instance.OnMark(vector2) && AppGame.Instance.m_MobileTest)
			{
				PushMapTipView();
				mapTipView.Init($"{(int)vector2.x},{(int)vector2.z}");
				m_CancelCursorSelectAction = delegate
				{
					mapTipView.Hide();
				};
			}
			return;
		}
		if (m_AnyPointTeleport && eventData.button == PointerEventData.InputButton.Left && !m_ShiLiActive && !m_Teleport)
		{
			GameObject hitGo = eventData.pointerPressRaycast.gameObject;
			// 点到地图图标时事件会冒泡到 mask，交给图标自己的点击回调，避免重复扣费/传送
			if (hitGo == null || (hitGo != mask.gameObject && hitGo.GetComponent<Button>() == null))
			{
				TeleportToAnyPoint(vector2);
			}
			return;
		}
		if (!m_ShiLiActive)
		{
			if (eventData.button == PointerEventData.InputButton.Left && !m_Teleport)
			{
				if (bSetTarget)
				{
					if (AppGame.Instance.m_MobileTest)
					{
						m_TempTargetPos = vector2;
						PushMapTipView();
						mapTipView.Init($"{(int)m_TempTargetPos.x},{(int)m_TempTargetPos.z}");
						m_CancelCursorSelectAction = delegate
						{
							mapTipView.Hide();
							m_TempTargetPos = -Vector3.zero;
						};
						txt_TempTargetGuide.SetActivate(active: true);
					}
					else
					{
						WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = vector2;
					}
				}
				else
				{
					bSetTarget = true;
				}
			}
			if (eventData.button != PointerEventData.InputButton.Left && eventData.button == PointerEventData.InputButton.Right && !m_Teleport)
			{
				selectedVec = position;
				if (mapMark != null)
				{
					if (!mapMark.SafeClose())
					{
						mapMark.Close();
					}
					mapMark = null;
				}
				else
				{
					mapMark = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MapMark, "mapMark") as MapMark;
					mapMark.SetClearButtonCallback(vector2, delegate(bool isHideAll)
					{
						HideTarget(isHideAll);
					});
				}
			}
		}
		if (m_MapViewNewQuestNpcPanel.isActiveAndEnabled)
		{
			if (isMobileLeftScrollSelected)
			{
				ExitLeftScrollSelectState();
			}
			else
			{
				m_MapViewNewQuestNpcPanel.Close();
				UnSelectAllMapViewNewLeftScrollViewItem();
			}
		}
		if (m_SetShowWorldPosCoroutine != null)
		{
			StopCoroutine(m_SetShowWorldPosCoroutine);
		}
		if (m_ShiLiActive)
		{
			HideShiLiPanel();
		}
	}

	// 任意点传送：地图坐标只有 x/z，先投影到 NavMesh，再走官方传送与收尾流程
	private void TeleportToAnyPoint(Vector3 worldPos)
	{
		Vector3 probe = worldPos;
		probe.y += 2f;
		if (!MoveComponent.GetPositionOnNavMesh(probe, out var hitPos, 10f))
		{
			Tools.ShowItemUsedPop("该位置无法到达");
			return;
		}
		if (AnyPointTeleportCost > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
		{
			Tools.ShowItemUsedPop(Stringlang.GetStr(308700355L));
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -AnyPointTeleportCost);
		InteractOther.TeleportTargetGuid = 0;
		WorldManager.Instance.TeleportToPos(hitPos);
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		RoleInteract.Instance?.DisableInteract();
		m_AnyPointTeleport = false;
		OnClickClose();
	}

	private void OnPointerMouseDown(PointerEventData eventData)
	{
		if (m_CurMouseCursorType == MouseCursorType.None && eventData.button == PointerEventData.InputButton.Right)
		{
			dragStartPosition = eventData.position;
			UIArmySelectFrame.sizeDelta = Vector2.zero;
		}
	}

	private void OnPointerMouseUp(PointerEventData eventData)
	{
	}

	private void OnMouseMove(PointerEventData eventData)
	{
		if (Input.touchCount < 2)
		{
			if (isDraging)
			{
				OnMouseOut(eventData);
			}
			else
			{
				OnMouseIn(eventData);
			}
		}
	}

	private void OnMouseOut(PointerEventData eventData)
	{
		if (!AppGame.Instance.m_MobileTest && mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnMouseIn(PointerEventData eventData)
	{
		if (Input.touchCount >= 2)
		{
			OnMouseOut(eventData);
			InvokeMapTipAction();
			ExitLeftScrollSelectState();
			ExitMarkState();
			return;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(eventData, list);
			if (list.Count > 1 && list[1].gameObject.transform != mask)
			{
				return;
			}
		}
		if (Input.touchCount > 0)
		{
			InvokeMapTipAction();
			ExitLeftScrollSelectState();
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			Vector2 position = eventData.position;
			AppGame.ScreenPointToLocalPointInRectangle(mask, position, out var localPoint);
			Vector2 unitMapPosition = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
			Vector2 vector = dragMapOffset * zoomScale;
			Vector2 mapPos = localPoint - vector + unitMapPosition;
			Vector3 vector2 = MapPositionToWorldPosition(mapPos);
			PushMapTipView();
			mapTipView.Init($"{(int)vector2.x},{(int)vector2.z}");
		}
	}

	private void OnCustomMuBiaoRectMouseIn(RectTransform rect)
	{
		InvokeMapTipAction();
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			customMoBiaoRectTransform.sizeDelta = Vector2.Lerp(customMoBiaoRectTransform.sizeDelta, customMoBiaoRectTransformOriginSizeDelta * 1.2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		Vector3 customMapMuBiaoPos = WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos;
		PushMapTipView();
		mapTipView.Init($"{(int)customMapMuBiaoPos.x},{(int)customMapMuBiaoPos.z}");
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnCustomMuBiaoRectMouseOut(rect);
			};
		}
	}

	private void OnCustomMuBiaoRectMouseOut(RectTransform rect, bool isHide = false)
	{
		if (isHide)
		{
			customMoBiaoRectTransform.sizeDelta = customMoBiaoRectTransformOriginSizeDelta;
			customMoBiaoRectTransform.SetActivate(active: false);
		}
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(customMoBiaoRectTransform.DOSizeDelta(customMoBiaoRectTransformOriginSizeDelta, 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		selectedGo = null;
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnCustomMuBiaoRectMouseClick(RectTransform rect)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			mapTipView.ShowAndBindButton(rect, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = Vector3.zero;
				OnCustomMuBiaoRectMouseOut(rect, isHide: true);
				m_CancelCursorSelectAction = null;
			}, onlyCancel: true, LocalString.remove, LocalString.zhuizong);
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos != Vector3.negativeInfinity)
		{
			MessageBox.Instance.Show(LocalString.cancelmark, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = Vector3.zero;
			});
		}
	}

	private void OnCustomTargetRectMouseIn(PointerEventData obj, RectTransform rect)
	{
		InvokeMapTipAction();
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rect.sizeDelta = Vector2.Lerp(rect.sizeDelta, sizeDelta * 1.2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		Vector3 vector = targetsInfo[rect];
		selectedVec = obj.position;
		selectedGo = rect.gameObject;
		PushMapTipView();
		mapTipView.Init($"{(int)vector.x},{(int)vector.z}");
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnCustomTargetRectMouseOut(rect);
			};
		}
	}

	private void OnCustomTargetRectMouseOut(RectTransform rect)
	{
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(rect.DOSizeDelta(sizeDelta, 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnCustomTargetRectMouseOutRight(RectTransform rect)
	{
		selectedTarget = rect;
		Vector3 vector = targetsInfo[rect];
		mapMark = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MapMark, "mapMark") as MapMark;
		mapMark.SetClearButtonCallback(vector, delegate(bool isHideAll)
		{
			HideTarget(isHideAll);
		});
		if (AppGame.Instance.m_MobileTest)
		{
			mapTipView.ShowAndBindButton(rect, delegate
			{
				InvokeMapTipAction();
				mapMark.Clear(isClearAll: true);
			}, onlyCancel: false, LocalString.deleteallmarks, LocalString.deletemark, delegate
			{
				InvokeMapTipAction();
				mapMark.Clear(isClearAll: false);
			});
		}
	}

	private void OnTempTargetRectMouseIn()
	{
		Vector3 tempTargetPos = m_TempTargetPos;
		InvokeMapTipAction();
		m_TempTargetPos = tempTargetPos;
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			UITempTargetCursor.sizeDelta = Vector2.Lerp(UITempTargetCursor.sizeDelta, m_TempTargetRectSize * 1.2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		PushMapTipView();
		mapTipView.Init($"{(int)m_TempTargetPos.x},{(int)m_TempTargetPos.z}");
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnTempTargetRectMouseOut();
			};
		}
	}

	private void OnTempTargetRectMouseOut()
	{
		UITempTargetCursor.sizeDelta = m_TempTargetRectSize;
		UITempTargetCursor.SetActivate(active: false);
		m_TempTargetPos = -Vector3.one;
		selectedGo = null;
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnTempTargetRectMouseClick()
	{
		ExitMarkState();
		txt_TempTargetGuide.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			mapTipView.ShowAndBindButton(UITempTargetCursor, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = m_TempTargetPos;
				OnTempTargetRectMouseOut();
				mapTipView.SetActivate(active: true);
				mapTipView.HideButton();
				m_CancelCursorSelectAction = delegate
				{
					mapTipView.Hide();
				};
			}, onlyCancel: true, LocalString.zhuizong, LocalString.zhuizong);
		}
		else
		{
			MessageBox.Instance.Show(LocalString.zhuizongmark, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = m_TempTargetPos;
				OnTempTargetRectMouseOut();
			}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
			{
				OnTempTargetRectMouseOut();
			});
		}
	}

	private void HideTarget(bool isHideAll)
	{
		if (isHideAll)
		{
			foreach (KeyValuePair<RectTransform, Vector3> item in targetsInfo)
			{
				item.Key.SetActivate(active: false);
			}
		}
		else
		{
			selectedTarget.SetActivate(active: false);
		}
		selectedTarget = null;
		selectedVec = Vector2.zero;
		selectedGo = null;
	}

	private RectTransform FindHideTarget()
	{
		if (targetsInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<RectTransform, Vector3> item in targetsInfo)
		{
			if (!item.Key.gameObject.activeSelf)
			{
				return item.Key;
			}
		}
		return null;
	}

	private void AddCursorPointerInOutClickEvent(RectTransform rectTransform, Action onButtonClick, Action<PointerEventData> onMouseIn, Action<PointerEventData> onMouseOut, Vector3 pos, bool isTeleport = false)
	{
		PointerInOutClickComponnet pointerInOutClickComponnet = rectTransform.GetComponent<PointerInOutClickComponnet>();
		if (pointerInOutClickComponnet == null)
		{
			pointerInOutClickComponnet = rectTransform.gameObject.AddComponent<PointerInOutClickComponnet>();
		}
		pointerInOutClickComponnet.On_MouseIn = onMouseIn;
		pointerInOutClickComponnet.On_MouseOut = onMouseOut;
		Button button = rectTransform.GetComponent<Button>();
		if (button == null)
		{
			button = rectTransform.gameObject.AddComponent<Button>();
		}
		button.onClick.AddListener(delegate
		{
			onButtonClick();
			if (!isTeleport)
			{
				SetShowWorldPos2(pos, smooth: true, setTargetZoomScale: false);
			}
		});
		Navigation defaultNavigation = Navigation.defaultNavigation;
		defaultNavigation.mode = Navigation.Mode.None;
		button.navigation = defaultNavigation;
	}

	private void AddCursorAllEvent(RectTransform rectTrans, Action<PointerEventData> onButtonClick, Action<PointerEventData> onMouseIn, Action<PointerEventData> onMouseOut)
	{
		PointerInOutClickComponnet orAddComponent = rectTrans.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = onButtonClick;
		orAddComponent.On_MouseIn = onMouseIn;
		orAddComponent.On_MouseOut = onMouseOut;
	}

	private void OnSpawnPointCorsurMouseIn(SpawnPointPrototype prototype, RectTransform rectTransform, Vector2 rectOriginSizeData, bool showTipView = true)
	{
		InvokeMapTipAction();
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, rectOriginSizeData * 2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (showTipView)
		{
			PushMapTipView();
			mapTipView.Init("spawnPoint:" + prototype.id);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnSpawnPointCorsurMouseOut(prototype, rectTransform, rectOriginSizeData);
			};
		}
	}

	private void OnSpawnPointCorsurMouseOut(SpawnPointPrototype prototype, RectTransform rectTransform, Vector2 rectOriginSizeData)
	{
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, rectOriginSizeData, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnWayPointCorsurMouseIn(WayPoint prototype, RectTransform rectTransform, Vector2 rectOriginSizeData, bool showTipView = true)
	{
		InvokeMapTipAction();
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, rectOriginSizeData * 2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (showTipView)
		{
			PushMapTipView();
			mapTipView.Init("waypoint:" + prototype.id);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnWayPointCorsurMouseOut(prototype, rectTransform, rectOriginSizeData);
			};
		}
	}

	private void OnWayPointCorsurMouseOut(WayPoint prototype, RectTransform rectTransform, Vector2 rectOriginSizeData)
	{
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, rectOriginSizeData, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
	}

	private void OnNpcCorsurMouseIn(NpcEntity npcEntity, RectTransform rectTransform, Vector2 rectOriginSizeData, bool showTipView = true)
	{
		InvokeMapTipAction();
		float num = 1.2f;
		if (npcEntity.guid == lastSelectGuid)
		{
			num = 2.5f;
		}
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(rectTransform.DOScale(new Vector3(rectOriginSizeData.x, rectOriginSizeData.y, 1f) * num, 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (showTipView)
		{
			PushMapTipView();
			mapTipView.Init(npcEntity, m_Teleport);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnNpcCorsurMouseOut(npcEntity, rectTransform, rectOriginSizeData);
			};
		}
	}

	private void OnNpcCorsurMouseOut(NpcEntity npcEntity, RectTransform rectTransform, Vector2 rectOriginSizeData)
	{
		float num = 1f;
		if (npcEntity.guid == lastSelectGuid)
		{
			num = 2f;
		}
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(rectTransform.DOScale(new Vector3(rectOriginSizeData.x, rectOriginSizeData.y, 1f) * num, 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
		if (mapTipView != null && mapTipView.m_NpcEntity != null && mapTipView.m_NpcEntity == npcEntity)
		{
			mapTipView.Hide();
		}
	}

	private void OnTeleportClick(NpcEntity npcEntity)
	{
		RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
		if (roleInteract != null && roleInteract.otherInteract != null)
		{
			long stationGuid = ((m_TelePortGuid == 0L) ? PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID : m_TelePortGuid);
			roleInteract.otherInteract.TeleportToTarget(stationGuid, npcEntity.guid);
		}
		ExitMarkState();
		ExitLeftScrollSelectState();
	}

	private void OnNpcCorsurClick(NpcEntity npcEntity)
	{
		if (npcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
		{
			return;
		}
		// 地图点驿站直接传送：不再要求传送道具、不再经过驿站面板二次确认
		if (npcEntity.guid == 2100L)
		{
			return;
		}
		RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
		if (roleInteract != null && roleInteract.otherInteract != null && roleInteract.otherInteract.TeleportToTarget(2100L, npcEntity.guid))
		{
			ExitMarkState();
			ExitLeftScrollSelectState();
		}
	}

	private void OnQuestMouseIn(QuestPrototype questPrototype, ConditionPrototype conditionPrototype, RectTransform rectTransform, Vector2 rectOriginScale, QuestLog questLog)
	{
		InvokeMapTipAction();
		DoQuestMouseInAnim(rectTransform, rectOriginScale);
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
		m_MapViewNewMapQuestTip.Show();
		m_MapViewNewMapQuestTip.SetData(questLog);
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnQuestMouseOut(questPrototype, conditionPrototype, rectTransform, rectOriginScale);
			};
		}
	}

	private void OnQuestMouseOut(QuestPrototype questPrototype, ConditionPrototype conditionPrototype, RectTransform rectTransform, Vector2 rectOriginSizeData)
	{
		DoQuestMouseOutAnim(rectTransform, rectOriginSizeData);
		m_MapViewNewMapQuestTip.Hide();
	}

	private void OnQuestCorsurClick(QuestLog questLog)
	{
		ExitMarkState();
		ExitLeftScrollSelectState();
	}

	private void OnWeiTuoMouseIn(RectTransform rectTransform, Vector2 rectOriginScale, EntrustManager entrustManager)
	{
		InvokeMapTipAction();
		DoQuestMouseInAnim(rectTransform, rectOriginScale);
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
		m_MapViewNewMapQuestTip.Show();
		m_MapViewNewMapQuestTip.SetData(entrustManager);
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnWeiTuoMouseOut(rectTransform, rectOriginScale, entrustManager);
			};
		}
	}

	private void OnWeiTuoMouseOut(RectTransform rectTransform, Vector2 rectOriginScale, EntrustManager entrustManager)
	{
		DoQuestMouseOutAnim(rectTransform, rectOriginScale);
		m_MapViewNewMapQuestTip.Hide();
	}

	private void OnWeiTuoMouseClick(EntrustManager entrustManager)
	{
		ExitMarkState();
		ExitLeftScrollSelectState();
	}

	private void OnXuanShangMouseIn(RectTransform rectTransform, Vector2 rectOriginScale, XuanShangQuest xuanShangQuest)
	{
		InvokeMapTipAction();
		DoQuestMouseInAnim(rectTransform, rectOriginScale);
		if (mapTipView != null)
		{
			mapTipView.Hide();
		}
		m_MapViewNewMapQuestTip.Show();
		m_MapViewNewMapQuestTip.SetData(xuanShangQuest);
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction = delegate
			{
				OnXuanShangMouseOut(rectTransform, rectOriginScale, xuanShangQuest);
			};
		}
	}

	private void OnXuanShangMouseOut(RectTransform rectTransform, Vector2 rectOriginScale, XuanShangQuest xuanShangQuest)
	{
		DoQuestMouseOutAnim(rectTransform, rectOriginScale);
		m_MapViewNewMapQuestTip.Hide();
	}

	private void OnXuanShangMouseClick(XuanShangQuest xuanShangQuest)
	{
		ExitMarkState();
		ExitLeftScrollSelectState();
	}

	private void OnFuBenMouseIn(RectTransform rectTransform, Vector2 rectOriginScale, FuBenManager.FuBenMapInfo fuBenMapInfo)
	{
		InvokeMapTipAction();
		DoQuestMouseInAnim(rectTransform, rectOriginScale);
		m_MapFuBenDetailPanel.Open();
		m_MapFuBenDetailPanel.SetData(fuBenMapInfo);
		ExitMarkState();
		ExitLeftScrollSelectState();
	}

	private void OnFuBenMouseOut(RectTransform rectTransform, Vector2 rectOriginScale, FuBenManager.FuBenMapInfo fuBenMapInfo)
	{
		DoQuestMouseOutAnim(rectTransform, rectOriginScale);
		m_MapFuBenDetailPanel.Close();
	}

	private void DoQuestMouseInAnim(RectTransform rectTransform, Vector2 rectOriginScale)
	{
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(rectTransform.DOScale(new Vector3(rectOriginScale.x, rectOriginScale.y, 1f) * 1.2f, 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
	}

	private void DoQuestMouseOutAnim(RectTransform rectTransform, Vector2 rectOriginScale)
	{
		cursorSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cursorSequece.Append(rectTransform.DOScale(new Vector3(rectOriginScale.x, rectOriginScale.y, 1f), 0.2f)).AppendCallback(delegate
		{
			cursorSequece = null;
		});
	}

	private void CloseMapTipView(NpcEntity showNpcEntity = null)
	{
		if (mapTipView != null)
		{
			if (!mapTipView.SafeClose())
			{
				mapTipView.Close();
			}
			mapTipView = null;
		}
	}

	private void CloseMapMark()
	{
		if (mapMark != null)
		{
			if (!mapMark.SafeClose())
			{
				mapMark.Close();
			}
			mapMark = null;
		}
	}

	public void SetShowWorldPos2(Vector3 worldPos, bool smooth = false, bool setTargetZoomScale = true)
	{
		SetShowWorldPos(worldPos, smooth: true, setTargetZoomScale: false);
		WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = worldPos;
		ExitMarkState();
		ExitLeftScrollSelectState();
		InvokeMapTipAction();
	}

	public void SetShowWorldPos(Vector3 worldPos, bool smooth = false, bool setTargetZoomScale = true)
	{
		if (setTargetZoomScale)
		{
			targetZoomScale = maxZoomScale;
		}
		if (m_SetShowWorldPosCoroutine != null)
		{
			StopCoroutine(m_SetShowWorldPosCoroutine);
		}
		m_SetShowWorldPosCoroutine = StartCoroutine(SetShowWorldPosTrack(worldPos, smooth));
	}

	private IEnumerator SetShowWorldPosTrack(Vector3 worldPos, bool smooth = false)
	{
		yield return null;
		if (smooth)
		{
			_ = Vector2.zero;
			Vector2 unitMapPosition = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
			Vector2 vector = WorldPositionToMapPosition(worldPos);
			Vector2 temp = (unitMapPosition - vector) / zoomScale;
			Vector2 vector2 = dragMapOffset;
			dragMapOffset = Vector2.Lerp(dragMapOffset, temp, 0.1f);
			while (Vector2.Distance(temp, dragMapOffset) >= 1f && vector2 != dragMapOffset)
			{
				yield return null;
				vector2 = dragMapOffset;
				dragMapOffset = Vector2.Lerp(dragMapOffset, temp, 0.1f);
			}
		}
		else
		{
			Vector2 unitMapPosition2 = GetUnitMapPosition(WorldManager.Instance.m_PlayerEntity.m_UnitController);
			Vector2 vector3 = WorldPositionToMapPosition(worldPos);
			dragMapOffset = (unitMapPosition2 - vector3) / zoomScale;
		}
		m_SetShowWorldPosCoroutine = null;
	}

	private void SetQuestIndex(object questObj, RectTransform rectTransform)
	{
		if (MainView.instance != null && MainView.instance.m_MainViewQuestView != null)
		{
			MainView.instance.m_MainViewQuestView.GetZhuiZhongQuestIndex(questObj);
		}
		Image image = null;
		Image image2 = null;
		Image image3 = null;
		if (!m_QuestCursorIndexImages.TryGetValue(rectTransform, out var value))
		{
			image = rectTransform.FindChildCustom<Image>("IndexOne");
			image.raycastTarget = false;
			image2 = rectTransform.FindChildCustom<Image>("IndexTwo1");
			image2.raycastTarget = false;
			image3 = rectTransform.FindChildCustom<Image>("IndexTwo2");
			image3.raycastTarget = false;
			m_QuestCursorIndexImages[rectTransform] = new List<Image> { image, image2, image3 };
		}
		else
		{
			image = value[0];
			image2 = value[1];
			image3 = value[2];
		}
		image.SetActivate(active: false);
		image2.SetActivate(active: false);
		image3.SetActivate(active: false);
	}

	public void UnSelectAllMapViewNewLeftScrollViewItem()
	{
		foreach (MapViewNewLeftScrollViewItem item in m_CreatedMapViewNewLeftScrollViewItem)
		{
			item.UnSelect();
		}
	}

	public void OnFilterToggleChange(MapViewNewLeftScrollViewItemType type, bool isOn)
	{
		WorldManager.Instance.m_PlayerEntity.m_MapViewNewFilterToggle[(int)type] = isOn;
		if (MainView.instance != null)
		{
			MainView.instance.m_MapPart.m_MarkActiveChangedNpcIdsShow = true;
		}
		ExitMarkState();
		InvokeMapTipAction();
	}

	public double MapRange(double value, double min, double max, double newMin, double newMax)
	{
		return (value - min) / (max - min) * (newMax - newMin) + newMin;
	}

	public void SwitchTips(bool isKey = true)
	{
		for (int i = 0; i < tips.Length; i++)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				tips[i].SetActivate(active: false);
				tip1_imgs[i].SetActivate(active: false);
				tip2_txts[i].SetActivate(active: false);
			}
			else
			{
				tips[i].SetActivate(isKey);
				tip1_imgs[i].SetActivate(!isKey);
				tip2_txts[i].SetActivate(!isKey);
			}
		}
		if (m_ShiLiActive)
		{
			for (int j = 0; j < tips.Length; j++)
			{
				tips[j].SetActivate(active: false);
				tip1_imgs[j].SetActivate(active: false);
				tip2_txts[j].SetActivate(active: false);
			}
			tip_ShiLiMouse.SetActivate(m_CurMouseCursorType == MouseCursorType.None && !AppGame.Instance.m_MobileTest);
			tip_ArmySelectMouse.SetActivate(m_CurMouseCursorType != MouseCursorType.None && !AppGame.Instance.m_MobileTest);
		}
		else
		{
			tip_ShiLiMouse.SetActivate(active: false);
			tip_ArmySelectMouse.SetActivate(active: false);
		}
	}

	public void OnMenPaiNpcCursorMouseIn(RectTransform rect)
	{
	}

	public void OnMenPaiNpcCursorSelect(RectTransform rect, MenPaiEntity menPai, long mainNpcId)
	{
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			if (!(rect == m_CurSelectMenPaiNpcCursor))
			{
				if (WorldManager.Instance.m_PlayerEntity.GetMenPai().MainMenPaiId == menPai.MainMenPaiId)
				{
					_ = m_CurMouseCursorType;
					_ = 1;
					SetArmyMovePosition();
				}
				else
				{
					_ = m_CurMouseCursorType;
					_ = 2;
					SetArmyMovePosition();
				}
			}
		}
		else
		{
			if (m_CurSelectMenPaiNpcCursor != null)
			{
				m_CurSelectMenPaiNpcCursor.Find("Select").SetActivate(active: false);
				m_CurSelectMenPaiNpcCursor.localScale = Vector3.one;
			}
			rect.localScale = Vector3.one * 1.2f;
			m_CurSelectMenPaiNpcCursor = rect;
			m_CurSoldierTeamInfo = menPai.GetSoldierTeamByMainNpc(mainNpcId);
			rect.transform.Find("Select").SetActivate(active: true);
			m_ShiLiInfo.ShowOrHideArmyPanel(show: true, menPai, mainNpcId);
		}
	}

	private void OnMenPaiNpcCursorClick(PointerEventData eventData)
	{
		if (m_CurMouseCursorType != MouseCursorType.None && eventData.button == PointerEventData.InputButton.Right)
		{
			CancelArmyMoveSelect();
		}
	}

	public void OnMenPaiNpcCursorMouseOut(RectTransform rect)
	{
	}

	private void OnMenPaiWarCursorMouseIn(RectTransform rect)
	{
	}

	private void OnMenPaiWarCursorSelect(PointerEventData eventData, RectTransform rect, MenPaiWarInfo warInfo)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			if (m_CurMouseCursorType != MouseCursorType.None)
			{
				SetArmyMovePosition();
				return;
			}
			m_CurSelectMenPaiWarCursor = rect;
			m_ShiLiInfo.ShowOrHideWarInfoPanel(isShow: true, rect, warInfo);
		}
		else if (eventData.button == PointerEventData.InputButton.Right && m_CurMouseCursorType != MouseCursorType.None)
		{
			CancelArmyMoveSelect();
		}
	}

	private void OnMenPaiWarCursorMouseOut(RectTransform rect)
	{
	}

	public void HideShiLiPanel(MapShiLiPanelType showType = MapShiLiPanelType.None)
	{
		switch (showType)
		{
		case MapShiLiPanelType.None:
			HideArmyPanel();
			HideChengChiPanel();
			HideWarInfoPanel();
			HideMultipleArmyPanel();
			break;
		case MapShiLiPanelType.MSP_Army:
			HideChengChiPanel();
			HideWarInfoPanel();
			HideMultipleArmyPanel();
			break;
		case MapShiLiPanelType.MSP_ChengChi:
			HideArmyPanel();
			HideWarInfoPanel();
			HideMultipleArmyPanel();
			break;
		case MapShiLiPanelType.MSP_War:
			HideChengChiPanel();
			HideArmyPanel();
			HideMultipleArmyPanel();
			break;
		case MapShiLiPanelType.MSP_MultipleArmy:
			HideChengChiPanel();
			HideArmyPanel();
			HideWarInfoPanel();
			break;
		}
	}

	public void HideChengChiPanel()
	{
		if (m_CurSelectShiLiItem != null)
		{
			m_CurSelectShiLiItem.GetComponent<MapShiLiItem>().SelectOrUnSelectItem(isSelected: false);
			m_CurSelectShiLiItem = null;
		}
		m_ShiLiInfo.ShowOrHideChengChiPanel(show: false);
	}

	public void HideArmyPanel()
	{
		if (m_CurSelectMenPaiNpcCursor != null)
		{
			m_CurSelectMenPaiNpcCursor.localScale = Vector3.one;
			m_CurSelectMenPaiNpcCursor.transform.Find("Select").SetActivate(active: false);
		}
		m_ShiLiInfo.ShowOrHideArmyPanel(show: false, null, -1L);
		m_CurSelectMenPaiNpcCursor = null;
		m_CurSoldierTeamInfo = null;
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			CancelArmyMoveSelect();
		}
		ClearMoveLineAndIcon();
	}

	public void HideWarInfoPanel()
	{
		if (m_CurSelectMenPaiWarCursor != null)
		{
			m_CurSelectMenPaiWarCursor = null;
		}
		m_ShiLiInfo.ShowOrHideWarInfoPanel(isShow: false);
	}

	public void HideMultipleArmyPanel()
	{
		m_ShiLiInfo.ShowOrHideMultipleArmyPanel(isShow: false);
		ClearSelectedMenPaiNpcCursor();
		if (m_CurMouseCursorType != MouseCursorType.None)
		{
			CancelArmyMoveSelect();
		}
		ClearSelectMoveLine();
	}

	public void ArmyMoveSelected(MouseCursorType cursorType)
	{
		ChangeMouseCursor(cursorType);
		SwitchTips(!WorldManager.Instance.IsShouBing());
	}

	public void CancelArmyMoveSelect()
	{
		ChangeMouseCursor();
		ClearSelectMoveLine();
		SwitchTips(!WorldManager.Instance.IsShouBing());
	}

	public void SetArmyMovePosition(int menPaiId = 0)
	{
		if (m_CurSoldierTeamInfo != null)
		{
			if (m_CurMouseCursorType == MouseCursorType.MHT_Move)
			{
				m_CurSoldierTeamInfo.SetMovePosition(GetArmyMovePosition());
			}
			else if (m_CurMouseCursorType == MouseCursorType.MHT_Join)
			{
				m_CurSoldierTeamInfo.SetZhuShouTarget(menPaiId);
			}
			m_ShiLiInfo.RefreshArmyPanel();
		}
		if (selectedMenPaiSoldier.Count > 0)
		{
			foreach (MenPaiSoldierTeamInfo key in selectedMenPaiSoldier.Keys)
			{
				if (m_CurMouseCursorType == MouseCursorType.MHT_Move)
				{
					key.SetMovePosition(GetArmyMovePosition());
				}
				else if (m_CurMouseCursorType == MouseCursorType.MHT_Join)
				{
					key.SetZhuShouTarget(menPaiId);
				}
			}
		}
		CancelArmyMoveSelect();
	}

	public Vector3 GetArmyMovePosition()
	{
		Vector2 screenPoint = Input.mousePosition;
		AppGame.ScreenPointToLocalPointInRectangle(mask, screenPoint, out var localPoint);
		Vector2 mapPos = localPoint - scaledDragMapOffset + playerMapPos;
		return MapPositionToWorldPosition(mapPos);
	}

	public void SetArmyAttackTarget(int menPaiId)
	{
		if (m_CurSoldierTeamInfo != null)
		{
			m_CurSoldierTeamInfo.SetAttackTarget(menPaiId);
			m_ShiLiInfo.RefreshArmyPanel();
		}
		if (selectedMenPaiSoldier.Count > 0)
		{
			foreach (MenPaiSoldierTeamInfo key in selectedMenPaiSoldier.Keys)
			{
				key.SetAttackTarget(menPaiId);
			}
		}
		CancelArmyMoveSelect();
	}

	public Vector3 GetInpuPos(string inputX, string inputZ)
	{
		int.TryParse(inputX, out var result);
		int.TryParse(inputZ, out var result2);
		result = Mathf.Clamp(result, -500, 2550);
		result2 = Mathf.Clamp(result2, -250, 2300);
		return new Vector3(result, 0f, result2);
	}

	public void OnFindClick()
	{
		string text = input_X.text;
		string text2 = input_Y.text;
		Vector3 inpuPos = GetInpuPos(text, text2);
		input_X.text = inpuPos.x.ToString();
		input_Y.text = inpuPos.z.ToString();
		SetShowWorldPos(inpuPos, smooth: true, setTargetZoomScale: false);
		WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = inpuPos;
		ExitMarkState();
		ExitLeftScrollSelectState();
		InvokeMapTipAction();
	}

	public void SwitchFindState()
	{
		findShow = !findShow;
		RefreshState();
		ExitMarkState();
		ExitLeftScrollSelectState();
		InvokeMapTipAction();
	}

	private void RefreshState()
	{
		go_Find[0].SetActivate(findShow);
		go_Find[1].SetActivate(!findShow);
		btn_Find.SetActivate(findShow);
		input_X.interactable = findShow;
		input_Y.interactable = findShow;
	}

	private void ChangeMouseCursor(MouseCursorType cursorType = MouseCursorType.None)
	{
		switch (cursorType)
		{
		case MouseCursorType.None:
			AppGame.Instance.SetMouseCursor(null);
			break;
		case MouseCursorType.MHT_Move:
			AppGame.Instance.SetMouseCursor(mouseTex[0], inMidCenter: true);
			break;
		case MouseCursorType.MHT_Attack:
			AppGame.Instance.SetMouseCursor(mouseTex[1], inMidCenter: true);
			break;
		case MouseCursorType.MHT_Join:
			AppGame.Instance.SetMouseCursor(mouseTex[0], inMidCenter: true);
			break;
		case MouseCursorType.MHT_CreateTeamJoinMenPai:
			AppGame.Instance.SetMouseCursor(mouseTex[0], inMidCenter: true);
			break;
		}
		m_CurMouseCursorType = cursorType;
	}

	public void ExitMarkState()
	{
		if (AppGame.Instance.m_MobileTest && isMark)
		{
			OnButtonMarkClick();
		}
	}

	private void OnButtonMarkClick()
	{
		ExitLeftScrollSelectState();
		InvokeMapTipAction();
		isMark = !isMark;
		if ((bool)btn_Mark)
		{
			btn_Mark.GetComponent<Image>().sprite = sp_MarkButton[isMark ? 1 : 0];
			ColorUtility.TryParseHtmlString(isMark ? "#141313" : "#DDDDDD", out var color);
			btn_Mark.GetComponentInChildren<TextMeshProUGUI>().color = color;
		}
		if (isMark)
		{
			ShowOrHideMarkPanel(isShow: true, Vector3.one * -1f);
			MapMark.Instance.ChangeClearOneButtonState(isInteractable: false);
		}
		else
		{
			ShowOrHideMarkPanel(isShow: false, Vector3.one * -1f);
		}
	}

	private void ShowOrHideMarkPanel(bool isShow, Vector3 rectWorldPos)
	{
		if (isShow)
		{
			if (mapMark == null)
			{
				mapMark = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MapMark, "mapMark") as MapMark;
			}
			MapMark.Instance.SetClearButtonCallback(rectWorldPos, delegate(bool isHideAll)
			{
				HideTarget(isHideAll);
			});
			if (!AppGame.Instance.m_MobileTest)
			{
				return;
			}
			MapMark.Instance.SetCloseEvent(delegate
			{
				isMark = false;
				if ((bool)btn_Mark)
				{
					btn_Mark.GetComponent<Image>().sprite = sp_MarkButton[0];
					ColorUtility.TryParseHtmlString(isMark ? "#141313" : "#DDDDDD", out var color);
					btn_Mark.GetComponentInChildren<TextMeshProUGUI>().color = color;
				}
				selectedTarget = null;
			});
		}
		else if (mapMark != null)
		{
			if (!mapMark.SafeClose())
			{
				mapMark.Close();
			}
			mapMark = null;
		}
	}

	private void OnMouseDown()
	{
	}

	public void OnMobileLeftScrollSelected()
	{
		if (isMobileLeftScrollSelected)
		{
			return;
		}
		isMobileLeftScrollSelected = true;
		RectTransform rectTransform = m_LeftScrollView.GetComponent<RectTransform>();
		Vector2 sizeData = m_LeftScrollViewOriginSize;
		sizeData.y += 66 * (m_CreatedMapViewNewLeftScrollViewItem.Count - 5);
		if (!(rectTransform.sizeDelta != sizeData))
		{
			return;
		}
		if (m_LeftScrollViewDownSequence != null && m_LeftScrollViewDownSequence.IsPlaying())
		{
			m_LeftScrollViewDownSequence.Kill();
			m_LeftScrollViewDownSequence = null;
		}
		if (m_LeftScrollViewUpSequence == null)
		{
			m_LeftScrollViewUpSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
			{
				rectTransform.sizeDelta = Vector2.Lerp(rectTransform.sizeDelta, sizeData, v);
				m_LeftScrollView.verticalNormalizedPosition = 0f;
			}, 1f, 0.5f))
				.AppendCallback(delegate
				{
					m_LeftScrollViewUpSequence = null;
					rectTransform.sizeDelta = sizeData;
					m_LeftUpJianTou.SetActivate(active: false);
				});
		}
	}

	public void ExitLeftScrollSelectState()
	{
		if (AppGame.Instance.m_MobileTest && isMobileLeftScrollSelected)
		{
			isMobileLeftScrollSelected = false;
			m_MapViewNewQuestNpcPanel.Close();
			UnSelectAllMapViewNewLeftScrollViewItem();
		}
	}

	private void PushMapTipView()
	{
		if (mapTipView == null)
		{
			mapTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_VIEW_TIP, "MapTipView") as MapTipView;
		}
	}

	public void InvokeMapTipAction()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			m_CancelCursorSelectAction?.Invoke();
			m_CancelCursorSelectAction = null;
		}
	}
}
