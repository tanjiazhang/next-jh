using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateViewNew : Form, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public static InstantiateViewNew Instance;

	public static bool m_IsNewLoginTMLFinished;

	public RectTransform bgMask;

	public Button m_ShangYiBuBtn;

	public Button m_XiaYiBuBtn;

	public List<Sprite> m_TalentQualitySp;

	public Sprite m_TalentNoneSp;

	public Image m_ShengFenJianYing;

	public Button m_ShenFenBtn;

	public Image m_ShenFenBtnLockedImg;

	public RectTransform m_ShenFenScrollView;

	public RectTransform m_ShenFenPrefab;

	public RectTransform m_ShenFenContent;

	private List<RectTransform> m_CreatedShenFenPrefabs = new List<RectTransform>();

	public TextMeshProUGUI m_shengfennametext;

	public TextMeshProUGUI m_Dess;

	public TextMeshProUGUI m_DessJingQingQiDai;

	public Button m_jianbtn;

	public Button m_daobtn;

	public Button m_qiangbtn;

	public Button m_quanbtn;

	public Button m_anqi;

	public List<Sprite> m_TaoluSpNormal;

	public List<Sprite> m_TaoluSpSelect;

	public Button m_ShenFenLeftBtn;

	public Button m_ShenFenRightBtn;

	public List<InstantiateShengFenPanel> m_ShengFenPanels = new List<InstantiateShengFenPanel>();

	public List<Toggle> m_ZhuanJiToggles = new List<Toggle>();

	public List<Sprite> m_HouTianTianFuSlotSp = new List<Sprite>();

	public RectTransform m_TianFuPanel;

	public Button m_shuaxintianfubut;

	public Button m_chongzhitianfubtn;

	public TMP_InputField m_mingziinput;

	public List<RectTransform> m_TianFuSlot = new List<RectTransform>();

	public RectTransform m_tianfudesbg;

	public List<RectTransform> m_TianFuListItems = new List<RectTransform>();

	public List<Sprite> m_HaveNoTianFuBgSp = new List<Sprite>();

	private List<int> m_ShowTanlenListIds = new List<int>();

	public RectTransform m_ShuXingPanel;

	public Button m_shuaxingshuxingbtn;

	public RectTransform qixuetext;

	public RectTransform zhenqitext;

	public RectTransform wuxingtext;

	public List<RectTransform> ShuxingRectTransforms = new List<RectTransform>();

	public List<Sprite> m_RandomBtnSprites = new List<Sprite>();

	public bool m_IsLoadShenFenModel;

	private List<List<int>> datas1 = new List<List<int>>
	{
		new List<int> { 4, 5, 6, 7, 8, 9, 10, 11 },
		new List<int> { 50, 51, 52, 53, 54, 55 },
		new List<int> { 58, 59, 60, 61, 62, 63 },
		new List<int> { 12, 13, 14, 15, 16, 17, 18, 19 },
		new List<int> { 34, 35, 36, 37, 45, 47 },
		new List<int> { 42, 43, 44, 46, 48, 49 }
	};

	private Dictionary<int, int[]> dic_MinMaxAttriValues = new Dictionary<int, int[]>();

	private Dictionary<int, int[]> dic_3dashuxingMinMax = new Dictionary<int, int[]>();

	private Dictionary<int, int[]> dic_Random = new Dictionary<int, int[]>();

	private Dictionary<int, int> dic_OldValue = new Dictionary<int, int>();

	public int currentSelectShenFenId;

	private int currentSelectShenFenZhuanJiIndex;

	private bool m_IsInShengFenPanelAnim;

	private int bushu;

	private int lastSelectTianFuSlotIndex;

	private ItemEquip.EQUIP_SUBTYPE currentSelectWeapon;

	private AttriManager attri_Player = new AttriManager(null);

	private AttriType[] valueTypes = new AttriType[3]
	{
		AttriType.HpMax,
		AttriType.MpMax,
		AttriType.WuXing
	};

	private Dictionary<int, Coroutine> fillCoroutine = new Dictionary<int, Coroutine>();

	private Dictionary<int, Sequence> fillSequence = new Dictionary<int, Sequence>();

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private Coroutine m_ShowLoginMoveTMLCoroutine;

	private float m_Xiuxiantime = 20f;

	[SerializeField]
	private GameObject facesetGO;

	[SerializeField]
	private Button btn_face;

	public RectTransform m_NanDuPanel;

	public GameObject m_DiffJiangHuXiaoZu;

	public GameObject m_DiffWuLinXinXiu;

	public GameObject m_DiffWuDaoZongShi;

	public GameObject m_DiffGaiShiBaZhu;

	public GameObject m_DiffDuBuTianXia;

	private GameSaving.GAME_DIFF tmpDiff;

	private GameObject dragObject;

	private RectTransform dragObjectRT;

	private Vector3 startPosition;

	private FaceSetView faceSetView;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_Xiuxiantime = 20f;
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		foreach (InstantiateShengFenPanel shengFenPanel in m_ShengFenPanels)
		{
			shengFenPanel.m_CurrentPosIndex = m_ShengFenPanels.IndexOf(shengFenPanel);
		}
		m_ShenFenLeftBtn.onClick.AddListener(delegate
		{
			OnShenFenLeftBtnClick();
		});
		m_ShenFenRightBtn.onClick.AddListener(delegate
		{
			OnShenFenRightBtnClick();
		});
		for (int num = 0; num < m_ZhuanJiToggles.Count; num++)
		{
			Toggle toggle = m_ZhuanJiToggles[num];
			int index = num;
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnZhuanJiToggleClick(index, isOn);
			});
			toggle.SetIsOnWithoutNotify(num == 0);
		}
		m_mingziinput.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				m_XiaYiBuBtn.interactable = false;
				Tools.MsgBox(LocalString.illegelname, null, confirmBtnOnly: true);
				m_mingziinput.text = LocalString.playerNames_1;
				m_XiaYiBuBtn.Select();
			}
			else if (newStr.Length > 7)
			{
				m_XiaYiBuBtn.interactable = false;
				Tools.MsgBox(LocalString.nametoolong, null, confirmBtnOnly: true);
				m_mingziinput.text = newStr.Substring(0, 7);
				m_XiaYiBuBtn.Select();
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				m_XiaYiBuBtn.interactable = true;
			}
			else
			{
				m_XiaYiBuBtn.interactable = false;
			}
		});
		m_mingziinput.onEndEdit.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				m_XiaYiBuBtn.interactable = false;
				Tools.MsgBox(LocalString.illegelname, null, confirmBtnOnly: true);
				m_mingziinput.text = LocalString.playerNames_1;
				m_XiaYiBuBtn.Select();
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				m_XiaYiBuBtn.interactable = true;
			}
			else
			{
				m_XiaYiBuBtn.interactable = false;
			}
		});
		currentSelectShenFenId = 1;
		currentSelectWeapon = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START;
		OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(1));
		m_ShenFenPrefab.SetActivate(active: false);
		m_ShenFenBtn.onClick.AddListener(delegate
		{
			m_ShenFenScrollView.SetActivate(!m_ShenFenScrollView.gameObject.activeSelf);
		});
		m_jianbtn.onClick.AddListener(delegate
		{
			OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START);
		});
		m_daobtn.onClick.AddListener(delegate
		{
			OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_DAO);
		});
		m_qiangbtn.onClick.AddListener(delegate
		{
			OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN);
		});
		m_quanbtn.onClick.AddListener(delegate
		{
			OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_BO_JI);
		});
		m_anqi.onClick.AddListener(delegate
		{
			OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
		});
		RefreshWeaponUI();
		m_shuaxintianfubut.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_suijishuxing");
			StartCoroutine(RandomBtnSprites(m_shuaxintianfubut));
			OnShuaXinTianFuBtnClick();
		});
		m_ShangYiBuBtn.onClick.AddListener(OnBackClick);
		m_XiaYiBuBtn.onClick.AddListener(OnNextClick);
		m_shuaxingshuxingbtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_suijishuxing");
			StartCoroutine(RandomBtnSprites(m_shuaxingshuxingbtn));
			RandomAttri();
		});
		m_chongzhitianfubtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			ResetTianFuSlots();
		});
		m_tianfudesbg.SetActivate(active: false);
		bushu = 0;
		foreach (RectTransform tianFuListItem in m_TianFuListItems)
		{
			tianFuListItem.GetOrAddComponent<InstantiateTianFuListItem>();
		}
		foreach (RectTransform item in m_TianFuSlot)
		{
			InstantiateTianFuSlot orAddComponent = item.GetOrAddComponent<InstantiateTianFuSlot>();
			orAddComponent.SetIndex(m_TianFuSlot.IndexOf(item));
			orAddComponent.SetData(null);
		}
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId(PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId).attrId);
		Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
		for (int num2 = 0; num2 < infoListByGroupId.Count; num2++)
		{
			FormulaBaseAttri formulaBaseAttri = infoListByGroupId[num2];
			srcAttriDic[formulaBaseAttri.attriType] = formulaBaseAttri.minRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic);
		Dictionary<short, int> srcAttriDic2 = new Dictionary<short, int>();
		for (int num3 = 0; num3 < infoListByGroupId.Count; num3++)
		{
			FormulaBaseAttri formulaBaseAttri2 = infoListByGroupId[num3];
			srcAttriDic2[formulaBaseAttri2.attriType] = formulaBaseAttri2.maxRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic2);
		for (int i = 0; i < datas1.Count; i++)
		{
			int j;
			for (j = 0; j < datas1[i].Count; j++)
			{
				FormulaBaseAttri formulaBaseAttri3 = infoListByGroupId.Where((FormulaBaseAttri e) => e.attriType == datas1[i][j]).FirstOrDefault();
				if (formulaBaseAttri3 != null)
				{
					dic_Random[formulaBaseAttri3.attriType] = new int[2] { formulaBaseAttri3.minRandom, formulaBaseAttri3.maxRandom };
				}
			}
		}
		for (int num4 = 0; num4 < valueTypes.Length; num4++)
		{
			if (srcAttriDic.ContainsKey((short)valueTypes[num4]) && srcAttriDic2.ContainsKey((short)valueTypes[num4]))
			{
				dic_3dashuxingMinMax[(int)valueTypes[num4]] = new int[2]
				{
					srcAttriDic[(short)valueTypes[num4]],
					srcAttriDic2[(short)valueTypes[num4]]
				};
			}
		}
		RandomAttri(showAnim: false);
		RandomTianFuList();
		RefreshTianFuListItem();
		RefreshShenFenListItem();
		OnBuShuChange();
		m_Xiuxiantime = 5f;
	}

	protected override void Update()
	{
		base.Update();
		if ((!(faceSetView != null) || !faceSetView.gameObject.activeSelf) && (bool)PlayerController.Instance && PlayerController.Instance.gameObject.activeSelf)
		{
			m_Xiuxiantime -= Time.deltaTime;
			if (m_Xiuxiantime <= 0f)
			{
				m_Xiuxiantime = 20f;
				PlayerController.Instance?.m_AnimationComponent?.PlayQueueAnim("idle_1", "idle", 0.1f);
			}
			PlayerController.Instance?.m_AnimationComponent?.ManagedUpdate();
		}
	}

	private void OnShenFenLeftBtnClick()
	{
		if (m_IsInShengFenPanelAnim)
		{
			return;
		}
		m_IsInShengFenPanelAnim = true;
		for (int i = 0; i < m_ShengFenPanels.Count; i++)
		{
			m_ShengFenPanels[i].MoveToLastPos(delegate
			{
				currentSelectShenFenId = GetLastShenFen().groupId;
				m_IsInShengFenPanelAnim = false;
				PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
				OnShenFenListItemSelect(playerInfoByGroupId);
			});
		}
	}

	private void OnShenFenRightBtnClick()
	{
		if (m_IsInShengFenPanelAnim)
		{
			return;
		}
		m_IsInShengFenPanelAnim = true;
		for (int i = 0; i < m_ShengFenPanels.Count; i++)
		{
			m_ShengFenPanels[i].MoveToNextPos(delegate
			{
				currentSelectShenFenId = GetNextShenFen().groupId;
				m_IsInShengFenPanelAnim = false;
				PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
				OnShenFenListItemSelect(playerInfoByGroupId);
			});
		}
	}

	public void GetShengFenPanelOriginScaleAndPos(int index, out Vector2 originArcPos, out Vector3 originScale)
	{
		InstantiateShengFenPanel instantiateShengFenPanel = m_ShengFenPanels[index];
		originArcPos = instantiateShengFenPanel.m_OriginArcPos;
		originScale = instantiateShengFenPanel.m_OriginScale;
	}

	private void RefreshShenFenPanels()
	{
		PlayerPrototype lastShenFen = GetLastShenFen();
		PlayerPrototype nextShenFen = GetNextShenFen();
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		foreach (InstantiateShengFenPanel shengFenPanel in m_ShengFenPanels)
		{
			if (shengFenPanel.m_CurrentPosIndex == 0)
			{
				shengFenPanel.SetShenFen(lastShenFen);
			}
			else if (shengFenPanel.m_CurrentPosIndex == 1)
			{
				shengFenPanel.SetShenFen(playerInfoByGroupId);
			}
			else if (shengFenPanel.m_CurrentPosIndex == 2)
			{
				shengFenPanel.SetShenFen(nextShenFen);
			}
		}
	}

	private PlayerPrototype GetLastShenFen()
	{
		List<PlayerPrototype> all = PlayerPrototype.GetAll();
		PlayerPrototype result = all.FirstOrDefault();
		for (int i = 0; i < all.Count; i++)
		{
			if (all[i].groupId == currentSelectShenFenId)
			{
				result = ((i - 1 >= 0) ? all[i - 1] : all[all.Count - 1]);
				break;
			}
		}
		return result;
	}

	private PlayerPrototype GetNextShenFen()
	{
		List<PlayerPrototype> all = PlayerPrototype.GetAll();
		PlayerPrototype result = all.FirstOrDefault();
		for (int i = 0; i < all.Count; i++)
		{
			if (all[i].groupId == currentSelectShenFenId)
			{
				result = ((i + 1 >= all.Count) ? all[0] : all[i + 1]);
				break;
			}
		}
		return result;
	}

	private void OnZhuanJiToggleClick(int index, bool isOn)
	{
		if (isOn)
		{
			currentSelectShenFenZhuanJiIndex = index;
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			if (currentSelectShenFenZhuanJiIndex == 0)
			{
				m_Dess.SetLocalText(Stringlang.GetStr(playerInfoByGroupId.des));
			}
			else if (currentSelectShenFenZhuanJiIndex == 1)
			{
				m_Dess.SetLocalText(Stringlang.GetStr(playerInfoByGroupId.DesId2));
			}
			else if (currentSelectShenFenZhuanJiIndex == 2)
			{
				m_Dess.SetLocalText(Stringlang.GetStr(playerInfoByGroupId.DesId3));
			}
			if (string.IsNullOrEmpty(m_Dess.text))
			{
				m_DessJingQingQiDai.SetActivate(active: true);
			}
			else
			{
				m_DessJingQingQiDai.SetActivate(active: false);
			}
		}
	}

	private void RefreshShenFenListItem()
	{
		m_CreatedShenFenPrefabs.ClearListGameObject();
		foreach (PlayerPrototype playerPrototype in PlayerPrototype.GetAll())
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_ShenFenPrefab, m_ShenFenContent);
			rectTransform.SetActivate(active: true);
			m_CreatedShenFenPrefabs.Add(rectTransform);
			Button component = rectTransform.GetComponent<Button>();
			Image component2 = rectTransform.FindChildCustom<Image>("unlock");
			rectTransform.FindChildCustom<TextMeshProUGUI>("shengfennametext").SetLocalText(Stringlang.GetStr(playerPrototype.nameId));
			component2.SetActivate(playerPrototype.needLock == 1);
			if (playerPrototype.needLock == 1)
			{
				component.onClick.AddListener(delegate
				{
					OnShenFenListItemSelect(playerPrototype);
				});
			}
			else
			{
				component.onClick.AddListener(delegate
				{
					OnShenFenListItemSelect(playerPrototype);
				});
			}
		}
	}

	private void OnShenFenListItemSelect(PlayerPrototype playerPrototype)
	{
		currentSelectShenFenId = playerPrototype.groupId;
		m_shengfennametext.SetLocalText(LocalString.identity + Stringlang.GetStr(playerPrototype.nameId));
		m_ShenFenScrollView.SetActivate(active: false);
		m_ZhuanJiToggles[0].isOn = true;
		if (currentSelectShenFenZhuanJiIndex == 0)
		{
			m_Dess.SetLocalText(Stringlang.GetStr(playerPrototype.des));
		}
		else if (currentSelectShenFenZhuanJiIndex == 1)
		{
			m_Dess.SetLocalText(Stringlang.GetStr(playerPrototype.DesId2));
		}
		else if (currentSelectShenFenZhuanJiIndex == 2)
		{
			m_Dess.SetLocalText(Stringlang.GetStr(playerPrototype.DesId3));
		}
		if (string.IsNullOrEmpty(m_Dess.text))
		{
			m_DessJingQingQiDai.SetActivate(active: true);
		}
		else
		{
			m_DessJingQingQiDai.SetActivate(active: false);
		}
		if (playerPrototype.playerNameId != 0)
		{
			m_mingziinput.text = Stringlang.GetStr(playerPrototype.playerNameId);
		}
		m_jianbtn.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillJian));
		m_daobtn.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillDao));
		m_qiangbtn.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillQiang));
		m_quanbtn.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillQuan));
		m_anqi.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillAnQi));
		new List<Button> { m_jianbtn, m_daobtn, m_qiangbtn, m_quanbtn, m_anqi };
		bool flag = playerPrototype.needLock == 1;
		m_XiaYiBuBtn.interactable = !flag;
		m_XiaYiBuBtn.SetActivate(!flag);
		m_ShenFenBtnLockedImg.SetActivate(flag);
		m_IsLoadShenFenModel = true;
		if (Tools.HasAttribute(playerPrototype.sex, 8))
		{
			PlayerController.Instance.m_MeshComponent.SetObjectActive(state: false);
			m_ShengFenJianYing.SetActivate(active: true);
		}
		else
		{
			m_ShengFenJianYing.SetActivate(active: false);
			PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
			PlayerController.Instance.m_MeshComponent.LoadMesh((uint)playerPrototype.clothesId, delegate
			{
				if (m_jianbtn.gameObject.activeSelf)
				{
					OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START);
				}
				else if (m_daobtn.gameObject.activeSelf)
				{
					OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_DAO);
				}
				else if (m_qiangbtn.gameObject.activeSelf)
				{
					OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN);
				}
				else if (m_quanbtn.gameObject.activeSelf)
				{
					OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_BO_JI);
				}
				else if (m_anqi.gameObject.activeSelf)
				{
					OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
				}
				m_IsLoadShenFenModel = false;
			}, justLoad: true);
		}
		RefreshShenFenPanels();
	}

	private void OnSelectWeapon(ItemEquip.EQUIP_SUBTYPE equipSubtype)
	{
		currentSelectWeapon = equipSubtype;
		RefreshWeaponUI();
	}

	private void RefreshWeaponUI()
	{
		m_jianbtn.image.sprite = ((currentSelectWeapon == ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START) ? m_TaoluSpSelect[0] : m_TaoluSpNormal[0]);
		m_daobtn.image.sprite = ((currentSelectWeapon == ItemEquip.EQUIP_SUBTYPE.ES_DAO) ? m_TaoluSpSelect[1] : m_TaoluSpNormal[1]);
		m_qiangbtn.image.sprite = ((currentSelectWeapon == ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN) ? m_TaoluSpSelect[2] : m_TaoluSpNormal[2]);
		m_quanbtn.image.sprite = ((currentSelectWeapon == ItemEquip.EQUIP_SUBTYPE.ES_BO_JI) ? m_TaoluSpSelect[3] : m_TaoluSpNormal[3]);
		m_anqi.image.sprite = ((currentSelectWeapon == ItemEquip.EQUIP_SUBTYPE.ES_AN_QI) ? m_TaoluSpSelect[4] : m_TaoluSpNormal[4]);
	}

	private void RefreshWeaponModle()
	{
		PlayerController.Instance.m_MeshComponent.LoadWeapon(0u);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(GetTaoLuWeaponItemId(currentSelectWeapon));
		if (itemPrototype == null)
		{
			PlayerController.Instance.m_MeshComponent.LoadWeapon(0u);
			return;
		}
		Item item = new Item();
		item.Create(itemPrototype);
		item.CreateData();
		ItemEquip equip = item.GetEquip();
		if (equip == null)
		{
			PlayerController.Instance.m_MeshComponent.LoadWeapon(0u);
		}
		else if (equip.partTypeId == 1)
		{
			if (item.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine) != 0)
			{
				PlayerController.Instance.m_MeshComponent.LoadWeapon(item.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine), item.GetEquip().dummyPoint);
			}
			else
			{
				PlayerController.Instance.m_MeshComponent.LoadWeapon(0u);
			}
		}
	}

	private void OnNextClick()
	{
		AudioController.PlayBtn("system_xiayibu");
		bushu++;
		OnBuShuChange();
		tmpDiff = AppGame.Instance.m_GAME_DIFF;
	}

	private void OnBackClick()
	{
		AudioController.PlayBtn("system_xiayibu");
		bushu--;
		OnBuShuChange();
	}

	public void OnBuShuChangeEditor()
	{
		bushu = 2;
		OnBuShuChange();
	}

	private void OnBuShuChange()
	{
		if (bushu >= 2)
		{
			GameSaving.Instance.m_GameDiff = tmpDiff;
			if (faceSetView != null && faceSetView.gameObject != null)
			{
				faceSetView.Close();
				faceSetView = null;
			}
			if (m_ShowLoginMoveTMLCoroutine != null)
			{
				return;
			}
			CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 0f, 0.25f))
				.AppendCallback(delegate
				{
					if (AppGame.Instance.m_UseNewNewLoginTML)
					{
						m_ShowLoginMoveTMLCoroutine = StartCoroutine(ShowLoginMoveTMLNEW_NEW());
					}
					else if (AppGame.Instance.m_UseNewLoginTML)
					{
						m_ShowLoginMoveTMLCoroutine = StartCoroutine(ShowLoginMoveTMLNEW());
					}
					else
					{
						m_ShowLoginMoveTMLCoroutine = StartCoroutine(ShowLoginMoveTML());
					}
				});
		}
		else if (bushu == 1)
		{
			if (string.IsNullOrEmpty(m_mingziinput.text))
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.inputname, null, confirmBtnOnly: true);
				bushu--;
				return;
			}
			bool flag = false;
			foreach (InstantiateShengFenPanel shengFenPanel in m_ShengFenPanels)
			{
				if (shengFenPanel.m_SelectedTalentprotype != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.selecttalent2, null, confirmBtnOnly: true);
				bushu--;
			}
			else
			{
				m_ShuXingPanel.SetActivate(active: true);
				m_TianFuPanel.SetActivate(active: false);
			}
		}
		else if (bushu == 0)
		{
			m_ShuXingPanel.SetActivate(active: false);
			m_TianFuPanel.SetActivate(active: true);
		}
		else if (bushu < 0)
		{
			OnClickClose();
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LOGIN_NEW, "LoginViewNew");
			LoginViewNew.SetLoadVirtualCameraEnabled(enable: false);
		}
	}

	private void RandomAttri(bool showAnim = true)
	{
		for (int i = 0; i < datas1.Count; i++)
		{
			for (int j = 0; j < datas1[i].Count; j++)
			{
				int num = datas1[i][j];
				AttriType attritype = (AttriType)num;
				if (dic_Random.ContainsKey(num))
				{
					int minInclusive = dic_Random[num][0];
					int maxExclusive = dic_Random[num][1] + 1;
					int value = UnityEngine.Random.Range(minInclusive, maxExclusive);
					dic_OldValue[num] = attri_Player.GetAttriResult(attritype);
					attri_Player.SetAttriField(attritype, value);
				}
			}
		}
		ShowAttriTexts(showAnim);
		RandomValues();
	}

	private void RandomValues(bool btnClick = true)
	{
		int i = 0;
		while (i < valueTypes.Length)
		{
			AttriType attriType = valueTypes[i];
			if (fillCoroutine.ContainsKey((int)attriType) && fillCoroutine[(int)attriType] != null)
			{
				StopCoroutine(fillCoroutine[(int)attriType]);
				fillCoroutine[(int)attriType] = null;
			}
			int oldValue = attri_Player.GetAttriResult(attriType);
			if (dic_OldValue.ContainsKey((int)attriType))
			{
				oldValue = dic_OldValue[(int)attriType];
			}
			FormulaBaseAttri formulaBaseAttri = (from e in FormulaBaseAttri.GetInfoListByGroupId(PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId).attrId)
				where (AttriType)e.attriType == valueTypes[i]
				select e).FirstOrDefault();
			if (formulaBaseAttri != null)
			{
				int minRandom = formulaBaseAttri.minRandom;
				int maxRandom = formulaBaseAttri.maxRandom;
				int value = UnityEngine.Random.Range(minRandom, maxRandom);
				attri_Player.SetAttriField(attriType, value, -1, -1, setDirty: true);
				Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
				foreach (object value2 in Enum.GetValues(typeof(AttriType)))
				{
					srcAttriDic[(short)(int)value2] = attri_Player.GetAttriResult((AttriType)value2);
				}
				Tools.TransfromAttriDic(ref srcAttriDic);
				int num = 0;
				num = srcAttriDic[(short)attriType];
				int maxValue = dic_3dashuxingMinMax[(int)attriType][1];
				fillCoroutine[(int)valueTypes[i]] = StartCoroutine(Fill(oldValue, num, (int)attriType, maxValue));
				dic_OldValue[(int)attriType] = num;
			}
			int num2 = i + 1;
			i = num2;
		}
	}

	private IEnumerator Fill(int oldValue, int newCur, int type, int maxValue)
	{
		float time = 0.5f;
		float timer = 0f;
		TextMeshProUGUI textMeshProUGUI = null;
		Image fill = null;
		switch (type)
		{
		case 0:
			textMeshProUGUI = qixuetext.FindChildCustom<TextMeshProUGUI>("valuetext");
			fill = qixuetext.FindChildCustom<Image>("fill");
			break;
		case 1:
			textMeshProUGUI = zhenqitext.FindChildCustom<TextMeshProUGUI>("valuetext");
			fill = zhenqitext.FindChildCustom<Image>("fill");
			break;
		case 73:
			textMeshProUGUI = wuxingtext.FindChildCustom<TextMeshProUGUI>("valuetext");
			fill = wuxingtext.FindChildCustom<Image>("fill");
			break;
		}
		while (timer <= time)
		{
			float t = timer / time;
			float num = Mathf.Lerp(oldValue, newCur, t);
			textMeshProUGUI.SetLocalText($"{(int)num}");
			fill.fillAmount = num / (float)maxValue;
			timer += Time.deltaTime;
			yield return null;
		}
		if (fillCoroutine.ContainsKey(type))
		{
			fillCoroutine[type] = null;
		}
	}

	private void ShowAttriTexts(bool showAnim = true)
	{
		for (int i = 0; i < datas1.Count; i++)
		{
			List<TextMeshProUGUI> list = ShuxingRectTransforms[i].GetComponentsInChildren<TextMeshProUGUI>().ToList();
			foreach (TextMeshProUGUI item in list)
			{
				item.SetLocalText("");
			}
			for (int j = 0; j < datas1[i].Count; j++)
			{
				int type = datas1[i][j];
				if (fillSequence.ContainsKey(type))
				{
					fillSequence[type].Kill();
					fillSequence.Remove(type);
				}
				int value = 0;
				int oldValue = 0;
				dic_OldValue.TryGetValue(type, out oldValue);
				if (attri_Player.m_value.ContainsKey(0))
				{
					attri_Player.m_value[0].TryGetValue((short)type, out value);
				}
				TextMeshProUGUI uitext = list[j];
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				uitext.color = color;
				if (j >= list.Count)
				{
					continue;
				}
				uitext.SetLocalText($"{LocalStringArray.m_AttrName[type]} {value}");
				if (!dic_Random.ContainsKey(type))
				{
					continue;
				}
				int minValue = dic_Random[type][0];
				int maxValue = dic_Random[type][1];
				float num = 1f * (float)Mathf.Abs(value - minValue) / (float)Mathf.Abs(maxValue - minValue);
				if (num <= 0.2f)
				{
					ColorUtility.TryParseHtmlString("#9c9c9c", out color);
				}
				else if (num >= 0.8f)
				{
					ColorUtility.TryParseHtmlString("#ffdd68", out color);
				}
				else
				{
					ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				}
				if (showAnim)
				{
					Sequence value2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => oldValue, delegate
					{
						uitext.SetLocalText($"{LocalStringArray.m_AttrName[type]} {UnityEngine.Random.Range(minValue, maxValue)}");
					}, value, 0.5f).SetEase(Ease.InBounce).SetLoops(-1, LoopType.Yoyo))
						.AppendCallback(delegate
						{
							uitext.SetLocalText($"{LocalStringArray.m_AttrName[type]} {value}");
							uitext.color = color;
						});
					fillSequence[type] = value2;
				}
				else
				{
					uitext.SetLocalText($"{LocalStringArray.m_AttrName[type]} {value}");
					uitext.color = color;
				}
			}
		}
	}

	private IEnumerator ShowLoginMoveTML()
	{
		PlayerController.Instance.m_MeshComponent.LoadWeapon(0u);
		GameObject LoginDollyCM = UnityEngine.Object.Instantiate(Resources.Load("Timeline/Login/LoginDollyCM")) as GameObject;
		CinemachineVirtualCamera cinemachineVirtualCamera = LoginDollyCM.transform.FindChildCustom<CinemachineVirtualCamera>();
		cinemachineVirtualCamera.LookAt = PlayerController.Instance.transform;
		cinemachineVirtualCamera.Priority = 12;
		PlayableDirector playableDirector = PlayerController.Instance.GetOrAddComponent<PlayableDirector>();
		playableDirector.playableAsset = Resources.Load<PlayableAsset>("Timeline/Login/LoginMoveTML");
		Animator meshAnimator = null;
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (output.streamName.Equals("PlayerControllerAnimator") && output.sourceObject is AnimationTrack)
			{
				Animator value = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).FirstOrDefault();
				playableDirector.SetGenericBinding(output.sourceObject, value);
			}
			for (int num = 1; num <= 3; num++)
			{
				if (output.streamName.Equals("PlayerControllerAnimator" + num) && output.sourceObject is AnimationTrack)
				{
					List<Animator> list = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).ToList();
					if (list.Count > num)
					{
						playableDirector.SetGenericBinding(output.sourceObject, list[num]);
					}
				}
			}
			if (output.streamName.Equals("PlayerController") && output.sourceObject is AnimationTrack)
			{
				meshAnimator = PlayerController.Instance.GetOrAddComponent<Animator>();
				playableDirector.SetGenericBinding(output.sourceObject, PlayerController.Instance.gameObject);
			}
			if (output.streamName.Equals("LoginMoveCamera") && output.sourceObject is AnimationTrack)
			{
				playableDirector.SetGenericBinding(output.sourceObject, cinemachineVirtualCamera.gameObject);
			}
			if (output.streamName.Equals("CustomSignalReciver") && output.sourceObject is SignalTrack)
			{
				playableDirector.SetGenericBinding(output.sourceObject, LoginDollyCM);
			}
		}
		yield return new WaitForSeconds(2f);
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = true;
		playableDirector.Play();
		playableDirector.stopped += delegate
		{
			if (LoginDollyCM != null)
			{
				UnityEngine.Object.Destroy(LoginDollyCM);
			}
			if (playableDirector != null)
			{
				UnityEngine.Object.Destroy(playableDirector);
			}
			if (meshAnimator != null)
			{
				UnityEngine.Object.Destroy(meshAnimator);
			}
			LoginViewNew.HideNewGameVirtualCamera();
			MySceneManager.Instance.m_LoginCanUpdate = false;
			PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			OnConfirm();
			m_ShowLoginMoveTMLCoroutine = null;
			if (MainViewSettings.X_Instance != null)
			{
				MainViewSettings.X_Instance.isAnim = false;
			}
		};
	}

	private IEnumerator ShowLoginMoveTMLNEW()
	{
		MyTimeline Login_LaoYingTimeLine = null;
		bool inited = false;
		int initedFrame = 0;
		if (!AppGame.Instance.m_SkipLoginTML)
		{
			PrologueView prologueView = MainUILayer.Instance.FindOrElsePushForm("PrologueView") as PrologueView;
			while (true)
			{
				if (prologueView.m_init && !inited)
				{
					yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Animation/Login/Login_LaoYing", blackScreen: false, delegate(MyTimeline timeline)
					{
						Login_LaoYingTimeLine = timeline;
					});
					inited = true;
				}
				if (Login_LaoYingTimeLine != null && inited && initedFrame++ == 1)
				{
					Login_LaoYingTimeLine.playableDirector.Pause();
				}
				if (Login_LaoYingTimeLine != null && prologueView.isEnd)
				{
					break;
				}
				yield return null;
			}
			Login_LaoYingTimeLine.playableDirector.Resume();
		}
		else
		{
			yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Animation/Login/Login_LaoYing", blackScreen: false, delegate(MyTimeline timeline)
			{
				Login_LaoYingTimeLine = timeline;
			});
		}
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = true;
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = false;
		}
		m_IsNewLoginTMLFinished = false;
		yield return null;
		LoginViewNew.HideNewGameVirtualCamera();
		while (!m_IsNewLoginTMLFinished)
		{
			yield return null;
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = false;
		PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		OnConfirm();
		m_ShowLoginMoveTMLCoroutine = null;
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = false;
		}
		yield return null;
		yield return new WaitForSeconds(3f);
	}

	private IEnumerator ShowLoginMoveTMLNEW_NEW()
	{
		MyTimeline Login_LaoYingTimeLine = null;
		bool inited = false;
		int initedFrame = 0;
		if (!AppGame.Instance.m_SkipLoginTML)
		{
			PrologueView prologueView = MainUILayer.Instance.FindOrElsePushForm("PrologueView") as PrologueView;
			while (true)
			{
				if (prologueView.m_init && !inited)
				{
					yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Login2/Login22", blackScreen: false, delegate(MyTimeline timeline)
					{
						Login_LaoYingTimeLine = timeline;
					});
					inited = true;
				}
				if (inited && initedFrame++ == 1)
				{
					Login_LaoYingTimeLine.playableDirector.Pause();
				}
				if (prologueView.isEnd)
				{
					break;
				}
				yield return null;
			}
			Login_LaoYingTimeLine.playableDirector.Resume();
		}
		else
		{
			yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Login2/Login22", blackScreen: false, delegate(MyTimeline timeline)
			{
				Login_LaoYingTimeLine = timeline;
			});
		}
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = true;
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = false;
		}
		m_IsNewLoginTMLFinished = false;
		yield return null;
		LoginViewNew.HideNewGameVirtualCamera();
		while (!m_IsNewLoginTMLFinished)
		{
			yield return null;
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = false;
		PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		OnConfirm();
		m_ShowLoginMoveTMLCoroutine = null;
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = false;
		}
		yield return null;
		yield return new WaitForSeconds(3f);
	}

	public void OnConfirm()
	{
		OnClickClose();
		MainView.instance.hideLeftItemTip = true;
		if (faceSetView != null && faceSetView.gameObject != null)
		{
			faceSetView.Close();
			faceSetView = null;
		}
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			WorldManager.Instance.m_PlayerEntity.playerPrototypeGroupId = currentSelectShenFenId;
			WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype = playerInfoByGroupId;
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.BornRandomAttri(playerInfoByGroupId);
			for (int i = 0; i < 95; i++)
			{
				int value = 0;
				if (attri_Player.m_value.ContainsKey(0) && attri_Player.m_value[0].TryGetValue((short)i, out value))
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField((AttriType)i, value);
				}
			}
			WorldManager.Instance.m_PlayerEntity.GetNpcTalents()?.Clear();
			if (playerInfoByGroupId.talentIdXianTian > 0)
			{
				WorldManager.Instance.m_PlayerEntity.InitTalentlist();
				WorldManager.Instance.m_PlayerEntity.GetNpcTalents().Add(playerInfoByGroupId.talentIdXianTian);
			}
			List<int> list = (from e in m_ShengFenPanels
				where e.m_SelectedTalentprotype != null
				select e.m_SelectedTalentprotype.id).ToList();
			if (list.Count > 0)
			{
				WorldManager.Instance.m_PlayerEntity.InitTalentlist();
				WorldManager.Instance.m_PlayerEntity.GetNpcTalents().AddRange(list);
			}
			WorldManager.Instance.m_PlayerEntity.ApplyTalents();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
			WorldManager.Instance.m_PlayerEntity.m_name = m_mingziinput.text;
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 0, 1001);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 1, 1002);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 2, 1003);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 3, 1004);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 4, 1005);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 0, 1101);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 1, 1102);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 2, 1103);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 3, 1104);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 4, 1105);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 0, 1201);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 1, 1202);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 2, 1203);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 3, 1204);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 4, 1205);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 0, 1301);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 1, 1302);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 2, 1303);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 3, 1304);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 4, 1305);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 0, 1401);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 1, 1402);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 2, 1403);
			int taoLuWeaponItemId = GetTaoLuWeaponItemId(currentSelectWeapon);
			string[] array = null;
			switch (currentSelectWeapon)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
				array = playerInfoByGroupId.initSkillJian.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_JIAN;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
				array = playerInfoByGroupId.initSkillDao.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_DAO;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
				array = playerInfoByGroupId.initSkillQiang.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QIANG;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
				array = playerInfoByGroupId.initSkillQuan.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QUAN;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
				array = playerInfoByGroupId.initSkillAnQi.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_ANQI;
				break;
			}
			if (array != null && array.Length != 0 && int.TryParse(array[0], out var result))
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(result, 1, mbPopMsgBox: false);
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.UseItem(item))
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, 1);
				}
				for (int num = 1; num < array.Length; num++)
				{
					int num2 = int.Parse(array[num].Split("|")[0]);
					int slotIndex = int.Parse(array[num].Split("|")[1]);
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num2);
					if (spellProtype != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num2);
						MiJi_graph.OnLearnSpell(WorldManager.Instance.m_PlayerEntity.guid, num2);
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, slotIndex, num2);
					}
				}
			}
			if (taoLuWeaponItemId != 0)
			{
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(taoLuWeaponItemId, 1, mbPopMsgBox: false);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item2, bOn: true, (int)ItemStorage.GetEquipSlotByPart(item2.GetEquip().partTypeId, (int)item2.GetEquip().subTypeId), mbRemove: false, 0L);
			}
			LearnQingGong();
		}
		PlayerController.Instance?.SetInSightCombat(set: false);
		WorldManager.Instance.m_PlayerEntity.m_LastGetXiuWeiTime = PlayerQuest.mainQuestTimeSecond;
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ResetFieldFull();
		AutomatScriptManager.Instance.ExeScript(Tools.INIT_SRIPT, null, AutomatScript.ScriptType.ST_TRIGGER);
		Singleton<SectSystem>.Instance.ModifySectMember(0, WorldManager.Instance.m_PlayerEntity, showMsg: false);
		RelationShipManager.Instance.InitNpcDefalutHaoGanToPlayer();
		Singleton<SectSystem>.Instance.AddSectMemberToSectSystemWhenFirstGame();
		Singleton<NpcBubbleChatRegulator>.Instance.ClearBubble();
		AppGame.Instance.m_bNewGameLoad = false;
		PlayerController.Instance.SetCameraFollow();
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).ShowMainView();
		WorldManager.Instance.SetCurMapInfo(1);
		LoginViewNew.HideNewGameVirtualCamera();
		MainView.instance.hideLeftItemTip = false;
	}

	private int GetTaoLuWeaponItemId(ItemEquip.EQUIP_SUBTYPE selectWeapon)
	{
		int result = 0;
		switch (selectWeapon)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
			result = 45050;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			result = 45053;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			result = 45052;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			result = 45051;
			break;
		}
		return result;
	}

	private void LearnQingGong()
	{
		List<int> dashStateList = new List<int> { 34, 34, 33, 32 };
		QingGong_node qingGong_node = (from e in QingGong_node.mTemplateList
			select e.Value into e
			where dashStateList.Contains(e.type)
			select e).FirstOrDefault();
		if (qingGong_node != null && !WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeGroupActive(qingGong_node.groupId))
		{
			WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(qingGong_node.groupId, bCheck: false, bForceUpdate: true, bForceFromScript: true, showTip: false);
		}
	}

	private void AddLianZhao(TAOLU_TYPE taoluType, int weizhi, int nodeId)
	{
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		if (infoById != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: true, bCost: false);
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipLianZhao(taoluType, weizhi, nodeId);
		}
	}

	private void OnShuaXinTianFuBtnClick()
	{
		foreach (RectTransform item in m_TianFuSlot)
		{
			InstantiateTianFuSlot component = item.GetComponent<InstantiateTianFuSlot>();
			if (component != null)
			{
				component.SetData(null);
			}
		}
		RandomTianFuList();
		RefreshTianFuListItem();
	}

	private void RandomTianFuList()
	{
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		List<Talentprotype> list = (from e in PlayerPrototype.GetPlayerTalentIds(playerInfoByGroupId.id)
			select Talentprotype.GetInfoById(e) into e
			where e != null && e.type == 0
			select e).ToList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int randCount = Mathf.Min(9, list.Count);
		foreach (Talentprotype item in list)
		{
			int value = 10000;
			if (item.chance > 0)
			{
				value = item.chance;
			}
			if (item.chanceStrDic.Count > 0 && item.chanceStrDic.TryGetValue(playerInfoByGroupId.groupId, out var value2) && value2 > 0)
			{
				value = value2;
			}
			dictionary[item.id] = value;
		}
		m_ShowTanlenListIds.Clear();
		m_ShowTanlenListIds.AddRange(Tools.RandomMuti(dictionary, randCount));
	}

	private void RefreshTianFuListItem()
	{
		for (int i = 0; i < m_TianFuListItems.Count; i++)
		{
			if (i < m_ShowTanlenListIds.Count)
			{
				Talentprotype infoById = Talentprotype.GetInfoById(m_ShowTanlenListIds[i]);
				InstantiateTianFuListItem orAddComponent = m_TianFuListItems[i].GetOrAddComponent<InstantiateTianFuListItem>();
				orAddComponent.Show();
				orAddComponent.SetData(infoById);
			}
			else
			{
				InstantiateTianFuListItem orAddComponent2 = m_TianFuListItems[i].GetOrAddComponent<InstantiateTianFuListItem>();
				orAddComponent2.Hide();
				orAddComponent2.SetData(null);
			}
		}
		lastSelectTianFuSlotIndex = 0;
	}

	public void OnClickClose()
	{
		if (faceSetView != null && faceSetView.gameObject != null)
		{
			faceSetView.Close();
			faceSetView = null;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		if (bgMaskCanvasGroup.alpha != 0f)
		{
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 0f, 0.25f))
				.AppendCallback(delegate
				{
					if (!SafeClose())
					{
						Close();
					}
				});
		}
		else if (!SafeClose())
		{
			Close();
		}
	}

	public void ShowTianFuDetail(Talentprotype data)
	{
		if (data == null)
		{
			m_tianfudesbg.SetActivate(active: false);
			return;
		}
		m_tianfudesbg.SetActivate(active: true);
		TextMeshProUGUI text = m_tianfudesbg.FindChildCustom<TextMeshProUGUI>("tianfudesname");
		TextMeshProUGUI text2 = m_tianfudesbg.FindChildCustom<TextMeshProUGUI>("tainfudesdestext");
		text.SetLocalText(LocalString.talent2 + Stringlang.GetStr(data.name));
		text2.SetLocalText(Stringlang.GetStr(data.desc));
	}

	private IEnumerator RandomBtnSprites(Button btn)
	{
		float time = 0f;
		while (time < 1.2f)
		{
			time += Time.deltaTime;
			btn.image.sprite = m_RandomBtnSprites[UnityEngine.Random.Range(0, m_RandomBtnSprites.Count)];
			yield return null;
		}
	}

	public void OnTianFuItemClick(InstantiateTianFuListItem instantiateTianFuListItem)
	{
		bool flag = false;
		foreach (RectTransform item in m_TianFuSlot)
		{
			if (item.GetComponent<InstantiateTianFuSlot>().data == instantiateTianFuListItem.data)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		bool flag2 = false;
		foreach (RectTransform item2 in m_TianFuSlot)
		{
			InstantiateTianFuSlot component = item2.GetComponent<InstantiateTianFuSlot>();
			if (component.data == null)
			{
				component.SetData(instantiateTianFuListItem.data);
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			InstantiateTianFuSlot component2 = m_TianFuSlot[lastSelectTianFuSlotIndex].GetComponent<InstantiateTianFuSlot>();
			if (component2.data != instantiateTianFuListItem.data)
			{
				component2.SetData(instantiateTianFuListItem.data);
				lastSelectTianFuSlotIndex++;
				if (lastSelectTianFuSlotIndex >= m_TianFuSlot.Count)
				{
					lastSelectTianFuSlotIndex = 0;
				}
			}
		}
		foreach (RectTransform tianFuListItem in m_TianFuListItems)
		{
			tianFuListItem.GetComponent<InstantiateTianFuListItem>().Refresh();
		}
	}

	private void ResetTianFuSlots()
	{
		foreach (RectTransform item in m_TianFuSlot)
		{
			item.GetComponent<InstantiateTianFuSlot>().SetData(null);
		}
		lastSelectTianFuSlotIndex = 0;
		foreach (RectTransform tianFuListItem in m_TianFuListItems)
		{
			tianFuListItem.GetComponent<InstantiateTianFuListItem>().Refresh();
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		InstantiateTianFuListItem component = null;
		using (List<RaycastResult>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext() && (!enumerator.Current.gameObject.TryGetComponent<InstantiateTianFuListItem>(out component) || component.data == null))
			{
			}
		}
		if (component != null)
		{
			dragObject = UnityEngine.Object.Instantiate(component.gameObject, base.transform);
			dragObjectRT = dragObject.GetComponent<RectTransform>();
			dragObjectRT.anchorMin = Vector2.one * 0.5f;
			dragObjectRT.anchorMax = Vector2.one * 0.5f;
			startPosition = dragObjectRT.position;
			dragObject.GetOrAddComponent<CanvasGroup>().blocksRaycasts = false;
			dragObject.GetComponent<InstantiateTianFuListItem>().SetData(component.data);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!(dragObjectRT != null))
		{
			return;
		}
		if (AppGame.ScreenPointToLocalPointInRectangle(base.transform.GetComponent<CanvasScaler>().GetComponent<RectTransform>(), Input.mousePosition, out var localPoint))
		{
			dragObjectRT.anchoredPosition = localPoint;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		InstantiateTianFuSlot component = null;
		using (List<RaycastResult>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.gameObject.TryGetComponent<InstantiateTianFuSlot>(out component))
			{
			}
		}
		if (component != null && dragObject != null)
		{
			component.SetHilight(b: true);
		}
		foreach (RectTransform item in m_TianFuSlot)
		{
			InstantiateTianFuSlot component2 = item.GetComponent<InstantiateTianFuSlot>();
			if (component2 != null && component2 != component)
			{
				component2.SetHilight(b: false);
			}
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		InstantiateTianFuSlot component = null;
		using (List<RaycastResult>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.gameObject.TryGetComponent<InstantiateTianFuSlot>(out component))
			{
			}
		}
		if (component != null && dragObject != null)
		{
			InstantiateTianFuListItem component2 = dragObject.GetComponent<InstantiateTianFuListItem>();
			component.SetData(component2.data);
			foreach (RectTransform item in m_TianFuSlot)
			{
				InstantiateTianFuSlot component3 = item.GetComponent<InstantiateTianFuSlot>();
				if (component3 != null && component3 != component && component3.data == component.data)
				{
					component3.SetData(null);
					component3.SetHilight(b: false);
				}
			}
		}
		foreach (RectTransform tianFuListItem in m_TianFuListItems)
		{
			tianFuListItem.GetComponent<InstantiateTianFuListItem>().Refresh();
		}
		if (dragObject != null)
		{
			UnityEngine.Object.Destroy(dragObject);
		}
	}

	public void EnterFaceSet()
	{
		if (faceSetView == null)
		{
			faceSetView = MainUILayer.Instance.PushForm("FaceSetView") as FaceSetView;
		}
		else
		{
			faceSetView.Show();
		}
		bgMask.SetActivate(active: false);
	}

	public void FaceReturn()
	{
		PlayerController.Instance.faceNodes.Clear();
		PlayerController.Instance.SetFaceInfo();
	}

	public void OnClickDiffJiangHuXiaoZu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU);
	}

	public void OnClickDiffWuLinXinXiu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_WULINXINXIU);
	}

	public void OnClickDiffWuDaoZongShi()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_WUDAOZONGSHI);
	}

	public void OnClickDiffGaiShiBaZhu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_GAISHIBAZHU);
	}

	public void OnClickDiffDuBuTianXia()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_DUBUTIANXIA);
	}

	public void SetTempDiff(GameSaving.GAME_DIFF diff)
	{
		tmpDiff = diff;
		m_DiffJiangHuXiaoZu.SetActive(value: false);
		m_DiffWuLinXinXiu.SetActive(value: false);
		m_DiffWuDaoZongShi.SetActive(value: false);
		m_DiffGaiShiBaZhu.SetActive(value: false);
		m_DiffDuBuTianXia.SetActive(value: false);
		switch (tmpDiff)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
			m_DiffJiangHuXiaoZu.SetActive(value: true);
			break;
		case GameSaving.GAME_DIFF.GD_WULINXINXIU:
			m_DiffWuLinXinXiu.SetActive(value: true);
			break;
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			m_DiffWuDaoZongShi.SetActive(value: true);
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			m_DiffGaiShiBaZhu.SetActive(value: true);
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			m_DiffDuBuTianXia.SetActive(value: true);
			break;
		}
	}
}
