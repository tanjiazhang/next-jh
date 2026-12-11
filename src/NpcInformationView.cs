using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcInformationView : Form
{
	[NonSerialized]
	public NpcEntity entity;

	private RectTransform effectRect;

	private Button[] selectBtns;

	private List<GameObject> infoObjects;

	private Button closeBtn;

	private TextMeshProUGUI[] selectTexts;

	private Vector3 posInRenwu;

	private Vector3 posInBeibao;

	private int select;

	private Transform nodeR;

	public RectTransform bg;

	public Image portrait;

	public Image jingjie;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI chenghaoText;

	public List<Sprite> jingjiesp;

	private Dictionary<AttriType, TextMeshProUGUI> attriTextDic;

	private ControllerEquipPart equipPart;

	private RectTransform renwuRect;

	private RoleInformation roleInformation;

	private GameObject spellPrefab;

	private Sprite oldSpellImageSprite;

	private List<RectTransform> spellRects;

	private List<RectTransform> spellRectsNegative;

	private Dictionary<SpellType, List<long>> npc_Spells;

	private Transform positiveContent;

	private Transform negativeContent;

	private RectTransform attriChooseEffect;

	private Button[] attriChooseBtns;

	private TextMeshProUGUI[] attriChooseTexts;

	private int attriSelect;

	public List<RectTransform> attris;

	[SerializeField]
	private TextMeshProUGUI[] attriZhanshuTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriZhanshuValTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriXueshiTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriXueshiValTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriRengeTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriRengeValTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriShenghuoTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriShenghuoValTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriJiyiTexts;

	[SerializeField]
	private TextMeshProUGUI[] attriJiyiValTexts;

	private List<TextMeshProUGUI[]> attriTextList = new List<TextMeshProUGUI[]>();

	private List<TextMeshProUGUI[]> attriValTextList = new List<TextMeshProUGUI[]>();

	private GameObject[] nospellGOs;

	private Transform positive;

	private Transform negative;

	public UIItemGrid gridGongTi;

	public GameObject gbTiaoXi;

	public UIItemGrid gridTiaoXi;

	public GameObject gbYunDong;

	public TextMeshProUGUI descYunDong;

	public GameObject gbTeJi;

	public UIItemGrid gridEffectTeJi;

	public int zhaoshicurIndex = 1;

	public int zhaoshiMaxIndex = 1;

	public Sprite[] zhaoshiIndexImg;

	public Transform zhaoshiTF;

	public GameObject zhaoshiItem;

	public Button arrowLeft;

	public Button arrowRight;

	public ScrollRect m_zhaoshiScroll;

	public Image haoganTF;

	public GameObject[] chongwuGO;

	private Transform bagpos;

	[SerializeField]
	private GameObject bagTip;

	private RelationMapNew relationMap;

	private ExperienceMapNew experienceMap;

	private int curindexer = -1;

	private int zhaoshiCount;

	private int haoganRefresh;

	private bool haogaoB;

	private bool canShowItemDetail = true;

	private int xianshiCount = 6;

	private RectTransform positiveViewPort;

	private RectTransform negativeViewPort;

	public RectTransform gongtiViewPort;

	private long lastGuid;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.NpcInfo);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.NpcInfo);
		MPEventArgs args = new MPEventArgs(MPETypes.PointerEnterToShowItemDetail);
		MPEventManager.Instance.AddNewEvent(args);
		if (portrait != null && portrait.sprite != null)
		{
			Resources.UnloadAsset(portrait.sprite);
			portrait.sprite = null;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		effectRect = base.transform.GetChildComponentRecursively<RectTransform>("SelectEffect");
		closeBtn = base.transform.GetChildComponentRecursively<Button>("Close");
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(OnClickClose);
		Transform childComponentRecursively = base.transform.GetChildComponentRecursively<Transform>("Select");
		selectBtns = childComponentRecursively.GetComponentsInChildren<Button>();
		selectTexts = childComponentRecursively.GetComponentsInChildren<TextMeshProUGUI>();
		roleInformation = base.transform.FindChildCustom<RoleInformation>();
		infoObjects = new List<GameObject>();
		nodeR = base.transform.FindChildGameObjectRecursively("UINodeR").transform;
		posInRenwu = base.transform.GetChildComponentRecursively<RectTransform>("posrenwu").localPosition;
		posInBeibao = base.transform.GetChildComponentRecursively<RectTransform>("posbeibao").localPosition;
		infoObjects.Add(nodeR.FindChildGameObjectRecursively("RenWu"));
		renwuRect = infoObjects[0].transform as RectTransform;
		equipPart = infoObjects[0].GetComponentInChildren<ControllerEquipPart>();
		infoObjects.Add(nodeR.FindChildGameObjectRecursively("ShuXing"));
		infoObjects.Add(nodeR.FindChildGameObjectRecursively("BeiBao"));
		infoObjects.Add(nodeR.FindChildGameObjectRecursively("GuanXi"));
		infoObjects.Add(nodeR.FindChildGameObjectRecursively("JingLi"));
		attriTextList.Add(attriZhanshuTexts);
		attriTextList.Add(attriXueshiTexts);
		attriTextList.Add(attriRengeTexts);
		attriTextList.Add(attriShenghuoTexts);
		attriTextList.Add(attriJiyiTexts);
		attriValTextList.Add(attriZhanshuValTexts);
		attriValTextList.Add(attriXueshiValTexts);
		attriValTextList.Add(attriRengeValTexts);
		attriValTextList.Add(attriShenghuoValTexts);
		attriValTextList.Add(attriJiyiValTexts);
		for (int i = 0; i < selectBtns.Length; i++)
		{
			selectBtns[i].onClick.RemoveAllListeners();
			int index = i;
			selectBtns[i].onClick.AddListener(delegate
			{
				OnSelectComplete(index);
			});
		}
		if (bagpos == null)
		{
			bagpos = infoObjects[2].transform.FindChildGameObjectRecursively("bagpos").transform;
		}
		curindexer = -1;
		arrowLeft.onClick.AddListener(OnClickLeftSkill);
		arrowRight.onClick.AddListener(OnClickRightSkill);
		bagTip.SetActivate(active: false);
	}

	public override bool ProcessMenuKey(MenuKeyPairMode isBig, int dir)
	{
		SelectablePanel selectablePanel = Selectable.Top();
		if (selectablePanel != null && selectablePanel.ProcessMenuKey(isBig, dir))
		{
			return true;
		}
		if (m_SelectablePanel != null && m_SelectablePanel.ProcessMenuKey(isBig, dir))
		{
			return true;
		}
		return false;
	}

	protected override void Update()
	{
		base.Update();
		if (RectTransformUtility.RectangleContainsScreenPoint(haoganTF.rectTransform, Input.mousePosition, AppGame.Instance.uiCamera))
		{
			roleInformation.haoganText.SetLocalText(LocalString.haogan, RelationShipManager.Instance.GetHaoGanDescription(entity.guid), RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, entity.guid));
			haoganRefresh = 0;
			haogaoB = true;
		}
		else
		{
			haoganRefresh++;
		}
		if (haogaoB && haoganRefresh > 0)
		{
			haogaoB = false;
			roleInformation.haoganText.SetLocalText(LocalString.haogan2, RelationShipManager.Instance.GetHaoGanDescription(entity.guid));
		}
	}

	private void OnClickLeftSkill()
	{
		if (zhaoshiMaxIndex == 1)
		{
			arrowLeft.SetActivate(active: false);
			arrowRight.SetActivate(active: false);
		}
		else if (npc_Spells[SpellType.ST_ZHAOSHI].Count > xianshiCount)
		{
			_ = 1f / (float)(npc_Spells[SpellType.ST_ZHAOSHI].Count - 1);
			if (zhaoshicurIndex > 1)
			{
				m_zhaoshiScroll.horizontalNormalizedPosition = 0f;
			}
			zhaoshicurIndex = ((zhaoshicurIndex - 1 < 1) ? 1 : (zhaoshicurIndex - 1));
			if (zhaoshicurIndex <= 1)
			{
				arrowLeft.SetActivate(active: false);
				arrowRight.SetActivate(active: true);
			}
		}
	}

	private void OnClickRightSkill()
	{
		if (zhaoshiMaxIndex <= 1)
		{
			arrowLeft.SetActivate(active: false);
			arrowRight.SetActivate(active: false);
		}
		else if (npc_Spells[SpellType.ST_ZHAOSHI].Count > xianshiCount)
		{
			_ = 1f / (float)(npc_Spells[SpellType.ST_ZHAOSHI].Count - 1);
			if (zhaoshicurIndex < zhaoshiMaxIndex)
			{
				m_zhaoshiScroll.horizontalNormalizedPosition = 1f;
			}
			zhaoshicurIndex = ((zhaoshicurIndex + 1 > zhaoshiMaxIndex) ? zhaoshiMaxIndex : (zhaoshicurIndex + 1));
			if (zhaoshicurIndex >= zhaoshiMaxIndex)
			{
				arrowRight.SetActivate(active: false);
				arrowLeft.SetActivate(active: true);
			}
		}
	}

	private bool OnNpcInfoMPEvent(MPEventArgs args)
	{
		if (canShowItemDetail && args.Type == MPETypes.PointerEnterToShowItemDetail && infoObjects[0].activeInHierarchy)
		{
			if (args.Params.Count > 0)
			{
				AudioController.PlayBtn("system_renwudian", mbOverlap: true);
				Item item = args.Params[0] as Item;
				CommonTipView.Instance.ShowItemDetail(item, Input.mousePosition);
			}
			else
			{
				CommonTipView.Instance.ShowItemDetail(null, Vector2.zero);
			}
		}
		return true;
	}

	private void OnSelectComplete(int index)
	{
		BagTipView bagTipView = FormManager.Instance.FindStack("BagTipView") as BagTipView;
		if (bagTipView != null)
		{
			bagTipView.OnCloseFormCallBack = null;
			bagTipView.CloseBag();
		}
		CommonTipView.Instance.ShowItemDetail(null, Vector2.zero);
		select = index;
		AudioController.PlayBtn("system_renwudian");
		bagTip.SetActivate(active: false);
		if (!AppGame.Instance.m_MobileTest)
		{
			if (!entity.IsChongWu() || select == 0 || select == 1)
			{
				for (int i = 0; i < selectTexts.Length; i++)
				{
					selectTexts[i].color = new Color(0.9411765f, 0.9411765f, 0.9411765f);
				}
				selectTexts[select].color = new Color(4f / 51f, 0.07450981f, 0.07450981f);
				for (int j = 0; j < infoObjects.Count; j++)
				{
					infoObjects[j].SetActivate(active: false);
				}
				effectRect.DOLocalMoveX(selectBtns[select].transform.localPosition.x, 0.075f).SetUpdate(isIndependentUpdate: true);
				infoObjects[select].SetActivate(active: true);
				roleInformation.ShowInformation(entity.guid);
				switch (select)
				{
				case 0:
					RenWu();
					break;
				case 1:
					ShuXing();
					break;
				case 2:
					BeiBao();
					break;
				case 3:
					GuanXi();
					break;
				case 4:
					JingLi();
					break;
				}
			}
		}
		else if (!entity.IsChongWu() || select == 0 || select == 1 || select == 2 || select == 4)
		{
			for (int k = 0; k < selectTexts.Length; k++)
			{
				selectTexts[k].color = new Color(0.9411765f, 0.9411765f, 0.9411765f);
			}
			selectTexts[select].color = new Color(4f / 51f, 0.07450981f, 0.07450981f);
			for (int l = 0; l < infoObjects.Count; l++)
			{
				infoObjects[l].SetActivate(active: false);
			}
			effectRect.SetParent(selectBtns[select].transform);
			effectRect.localPosition = Vector3.zero;
			effectRect.SetAsFirstSibling();
			roleInformation.SetActivate(active: false);
			bg.SetActivate(select != 6);
			closeBtn.SetActivate(select != 3);
			switch (select)
			{
			case 0:
				Info();
				break;
			case 1:
				infoObjects[0].SetActivate(active: true);
				RenWu();
				break;
			case 2:
				infoObjects[1].SetActivate(active: true);
				Skill();
				break;
			case 3:
				infoObjects[2].SetActivate(active: true);
				BeiBao();
				break;
			case 4:
				infoObjects[1].SetActivate(active: true);
				Growth();
				break;
			case 5:
				infoObjects[3].SetActivate(active: true);
				GuanXi();
				break;
			case 6:
				infoObjects[4].SetActivate(active: true);
				JingLi();
				break;
			}
		}
	}

	public void OnInit(NpcEntity _npcEntity)
	{
		curindexer = -1;
		entity = _npcEntity;
		NpcController npcController = entity.m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.EnterChat();
		}
		selectBtns[0].onClick.Invoke();
		CheckChongWu();
		if (AppGame.Instance.m_MobileTest)
		{
			nameText.SetLocalText(entity.GetNpcName());
			bool num = WorldManager.Instance.IsPlayer(entity.guid);
			string iconName = (num ? entity.guid.ToString() : entity.GetHeadIcon().ToString());
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			if (iconSprite != null)
			{
				portrait.sprite = iconSprite;
			}
			ExUtils.SetUIGray(portrait.gameObject, entity.IsDead());
			if (WorldManager.Instance.m_DeadEntityInfoDir.ContainsKey(entity.guid))
			{
				jingjie.sprite = jingjiesp[0];
			}
			else
			{
				jingjie.sprite = jingjiesp[entity.jingjieGangLevel];
			}
			string empty = string.Empty;
			if (num)
			{
				empty = Stringlang.GetStr(entity.titleId);
			}
			else
			{
				long titleId = entity.m_NpcPrototype.titleId;
				empty = ((titleId <= 0) ? "" : Stringlang.GetStr(titleId));
			}
			chenghaoText.SetLocalText(empty);
		}
	}

	private void Info()
	{
		roleInformation.SetActivate(active: true);
		roleInformation.ShowInformation(entity.guid);
	}

	private void RenWu()
	{
		if (attriTextDic == null)
		{
			attriTextDic = new Dictionary<AttriType, TextMeshProUGUI>();
			for (int i = 0; i < 95; i++)
			{
				TextMeshProUGUI childComponentRecursively = infoObjects[0].transform.GetChildComponentRecursively<TextMeshProUGUI>(i.ToString());
				if (childComponentRecursively != null)
				{
					attriTextDic.Add((AttriType)i, childComponentRecursively);
				}
			}
		}
		foreach (AttriType item in AppGame.Instance.zhenShiJiangHuHideAttriType)
		{
			if (attriTextDic.TryGetValue(item, out var value))
			{
				value.SetActivate(!AppGame.Instance.IsZhenShiJiangHu);
			}
		}
		foreach (KeyValuePair<AttriType, TextMeshProUGUI> item2 in attriTextDic)
		{
			AttriType key = item2.Key;
			switch (key)
			{
			case AttriType.FieldHp:
				attriTextDic[key].SetLocalText($"{LocalStringArray.m_AttrName[(int)key]}  <color=#f0f0f0>{entity.m_AttriManager.GetAttriResult(key)}/{entity.m_AttriManager.GetAttriResult(AttriType.HpMax)}</color>");
				break;
			case AttriType.FieldMp:
				attriTextDic[key].SetLocalText($"{LocalStringArray.m_AttrName[(int)key]}  <color=#f0f0f0>{entity.m_AttriManager.GetAttriResult(key)}/{entity.m_AttriManager.GetAttriResult(AttriType.MpMax)}</color>");
				break;
			default:
				attriTextDic[key].SetLocalText($"{LocalStringArray.m_AttrName[(int)key]}  <color=#f0f0f0>{((entity.m_AttriManager.GetAttriResult(key) >= 0) ? entity.m_AttriManager.GetAttriResult(key) : 0)}</color>");
				break;
			}
		}
		if (entity.IsChongWu())
		{
			equipPart.SetActivate(active: false);
		}
		else
		{
			equipPart.SetActivate(active: true);
			equipPart.OnInit(entity.guid);
		}
		roleInformation.ShowInformation(entity.guid);
	}

	private void Skill()
	{
		Transform component = infoObjects[1].transform.FindChildCustom("skill");
		Transform component2 = infoObjects[1].transform.FindChildCustom("growth");
		component.SetActivate(active: true);
		component2.SetActivate(active: false);
		if (spellRects == null)
		{
			positive = component.GetChildComponentRecursively<Transform>("Positive");
			negative = component.GetChildComponentRecursively<Transform>("Negative");
			npc_Spells = new Dictionary<SpellType, List<long>>();
			positiveContent = positive.GetChildComponentRecursively<Transform>("Content");
			positiveViewPort = positiveContent.parent as RectTransform;
			spellPrefab = positiveContent.GetChild(0).gameObject;
			spellPrefab.SetActivate(active: false);
			oldSpellImageSprite = spellPrefab.transform.GetChild(0).GetComponent<Image>().sprite;
			negativeContent = negative.GetChildComponentRecursively<Transform>("Content");
			negativeViewPort = negativeContent.parent as RectTransform;
			spellRects = new List<RectTransform>();
			spellRectsNegative = new List<RectTransform>();
			nospellGOs = new GameObject[3];
			nospellGOs[0] = component.FindChildGameObjectRecursively("NoZhaoShi");
			nospellGOs[1] = component.FindChildGameObjectRecursively("NoAoYi");
			nospellGOs[2] = component.FindChildGameObjectRecursively("NoGongTi");
		}
		ShowNpcSpell();
	}

	private void Growth()
	{
		Transform component = infoObjects[1].transform.FindChildCustom("skill");
		Transform component2 = infoObjects[1].transform.FindChildCustom("growth");
		component.SetActivate(active: false);
		component2.SetActivate(active: true);
		if (attriChooseBtns == null)
		{
			Transform childComponentRecursively = component2.GetChildComponentRecursively<Transform>("SelectAttri");
			component2.GetChildComponentRecursively<Transform>("Attri");
			attriChooseEffect = childComponentRecursively.GetChildComponentRecursively<RectTransform>("Effect");
			attriChooseBtns = childComponentRecursively.GetComponentsInChildren<Button>();
			attriChooseTexts = new TextMeshProUGUI[attriChooseBtns.Length];
			for (int i = 0; i < attriChooseBtns.Length; i++)
			{
				attriChooseBtns[i].onClick.RemoveAllListeners();
				int index = i;
				attriChooseBtns[i].onClick.AddListener(delegate
				{
					AudioController.PlayBtn("system_renwudian");
					OnShuXingAttriSelect(index);
				});
				attriChooseTexts[i] = attriChooseBtns[i].GetComponentInChildren<TextMeshProUGUI>();
			}
		}
		attriChooseBtns[0].onClick.Invoke();
	}

	private void ShuXing()
	{
		if (spellRects == null)
		{
			positive = infoObjects[1].transform.GetChildComponentRecursively<Transform>("Positive");
			negative = infoObjects[1].transform.GetChildComponentRecursively<Transform>("Negative");
			Transform childComponentRecursively = infoObjects[1].transform.GetChildComponentRecursively<Transform>("SelectAttri");
			infoObjects[1].transform.GetChildComponentRecursively<Transform>("Attri");
			npc_Spells = new Dictionary<SpellType, List<long>>();
			positiveContent = positive.GetChildComponentRecursively<Transform>("Content");
			positiveViewPort = positiveContent.parent as RectTransform;
			spellPrefab = positiveContent.GetChild(0).gameObject;
			spellPrefab.SetActivate(active: false);
			oldSpellImageSprite = spellPrefab.transform.GetChild(0).GetComponent<Image>().sprite;
			negativeContent = negative.GetChildComponentRecursively<Transform>("Content");
			negativeViewPort = negativeContent.parent as RectTransform;
			spellRects = new List<RectTransform>();
			spellRectsNegative = new List<RectTransform>();
			attriChooseEffect = childComponentRecursively.GetChildComponentRecursively<RectTransform>("Effect");
			attriChooseBtns = childComponentRecursively.GetComponentsInChildren<Button>();
			attriChooseTexts = new TextMeshProUGUI[attriChooseBtns.Length];
			for (int i = 0; i < attriChooseBtns.Length; i++)
			{
				attriChooseBtns[i].onClick.RemoveAllListeners();
				attriChooseTexts[i] = attriChooseBtns[i].GetComponentInChildren<TextMeshProUGUI>();
			}
			for (int j = 0; j < attriChooseBtns.Length; j++)
			{
				int index = j;
				attriChooseBtns[4].onClick.AddListener(delegate
				{
					AudioController.PlayBtn("system_renwudian");
					OnShuXingAttriSelect(index);
				});
			}
			attriChooseBtns[0].onClick.Invoke();
			nospellGOs = new GameObject[3];
			nospellGOs[0] = infoObjects[1].transform.FindChildGameObjectRecursively("NoZhaoShi");
			nospellGOs[1] = infoObjects[1].transform.FindChildGameObjectRecursively("NoAoYi");
			nospellGOs[2] = infoObjects[1].transform.FindChildGameObjectRecursively("NoGongTi");
		}
		for (int num = 0; num < 5; num++)
		{
			OnShuXingAttriSelect(num);
		}
		ShowNpcSpell();
	}

	private void OnShuXingAttriSelect(int index)
	{
		attriSelect = index;
		if (AppGame.Instance.m_MobileTest)
		{
			for (int i = 0; i < attris.Count; i++)
			{
				attris[i].SetActivate(i == attriSelect);
			}
		}
		attriChooseEffect.DOLocalMoveX(attriChooseBtns[attriSelect].transform.localPosition.x, 0.075f).SetUpdate(isIndependentUpdate: true);
		for (int j = 0; j < attriChooseTexts.Length; j++)
		{
			attriChooseTexts[j].color = new Color(0.72156864f, 0.72156864f, 0.72156864f);
			if (!AppGame.Instance.m_MobileTest)
			{
				attriChooseTexts[j].fontSize = 22f;
			}
		}
		attriChooseTexts[attriSelect].color = new Color(0.96862745f, 81f / 85f, 14f / 15f);
		if (!AppGame.Instance.m_MobileTest)
		{
			attriChooseTexts[attriSelect].fontSize = 24f;
		}
		int[] array = null;
		switch (attriSelect)
		{
		case 0:
		{
			array = InstantiateView.GetAttris(0, 2);
			List<int> list = (from e in array.ToList()
				where e != 39 && e != 40 && e != 41
				select e).ToList();
			if (!list.Contains(45))
			{
				list.Add(45);
			}
			if (!list.Contains(47))
			{
				list.Add(47);
			}
			array = list.ToArray();
			break;
		}
		case 1:
			array = InstantiateView.GetAttris(1, 0);
			array = (from e in array.ToList()
				where e != 45 && e != 47
				select e).ToList().ToArray();
			break;
		case 2:
			array = InstantiateView.GetAttris(0, 1);
			break;
		case 3:
			array = InstantiateView.GetAttris(1, 1);
			array = (from e in array.ToList()
				where e != 56 && e != 57
				select e).ToList().ToArray();
			break;
		case 4:
			array = InstantiateView.GetAttris(1, 2);
			array = (from e in array.ToList()
				where e != 64 && e != 65
				select e).ToList().ToArray();
			break;
		}
		for (int num = 0; num < attriTextList[attriSelect].Length; num++)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				attriTextList[attriSelect][num].transform.parent.SetActivate(num < array.Length);
				if (num < array.Length)
				{
					attriTextList[attriSelect][num].SetLocalText(LocalStringArray.m_AttrName[array[num]]);
					attriValTextList[attriSelect][num].SetLocalText($"{((entity.m_AttriManager.GetAttriResult((AttriType)array[num]) >= 0) ? entity.m_AttriManager.GetAttriResult((AttriType)array[num]) : 0)}");
				}
			}
			else
			{
				attriTextList[attriSelect][num].SetActivate(num < array.Length);
				if (num < array.Length)
				{
					attriTextList[attriSelect][num].SetLocalText($"{LocalStringArray.m_AttrName[array[num]]}  {((entity.m_AttriManager.GetAttriResult((AttriType)array[num]) >= 0) ? entity.m_AttriManager.GetAttriResult((AttriType)array[num]) : 0)}");
				}
			}
		}
	}

	private void BeiBao()
	{
		float zhanLi = entity.GetZhanLi();
		float zhanLi2 = WorldManager.Instance.m_PlayerEntity.GetZhanLi();
		float num = zhanLi / zhanLi2;
		bool flag = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, entity.guid) < 25 && (double)num > 1.1;
		bagTip.SetActivate(flag);
		if (!flag)
		{
			canShowItemDetail = true;
			BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
			bagTipView.SetItemDetailLeft(left: true);
			bagTipView.ShowBag(entity.guid, bagpos.transform);
			bagTipView.ShowOrHideMask(isShow: false);
			if (AppGame.Instance.m_MobileTest)
			{
				bagTipView.SetContentCast(flag: false);
				bagTipView.ShowFilterBtn(isShow: false);
				bagTipView.SetBgAlpha(0.5f);
				bagTipView.OnCloseFormCallBack = OnClickClose;
			}
		}
	}

	private void GuanXi()
	{
		if (relationMap == null)
		{
			relationMap = infoObjects[3].GetComponentInChildren<RelationMapNew>();
		}
		relationMap.OnInit(entity.guid);
	}

	private void JingLi()
	{
		if (experienceMap == null)
		{
			experienceMap = infoObjects[4].GetComponentInChildren<ExperienceMapNew>();
		}
		experienceMap.InitExperienceMap(entity.guid);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPCINFO;
	}

	public void OnClickClose()
	{
		AudioController.PlayBtn("system_tongyongguan");
		MPEventManager.Instance.AddNewEventImmediately(MPETypes.ON_FORCE_CLOSE_BAG);
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public override bool SafeClose()
	{
		if (CommonTipView.Instance.IsPopInfoOpening())
		{
			return true;
		}
		MPEventManager.Instance.AddNewEventImmediately(MPETypes.ON_FORCE_CLOSE_BAG);
		return base.SafeClose();
	}

	protected override void OnClose()
	{
		curindexer = -1;
		base.OnClose();
		NpcController npcController = entity.m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.LeaveChat();
		}
		CommonTipView.Instance.ShowSpellHoverTipMainByNpc(-1L, 0L);
		CommonTipView.Instance.ShowItemDetail(null, Vector2.zero);
		if (relationMap != null)
		{
			relationMap.OnViewClose();
		}
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnNpcInfoMPEvent));
		}
	}

	private void ShowNpcSpell()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			OnShuXingAttriSelect(attriSelect);
		}
		NpcFight npcFight = entity.m_NpcFight;
		if (!entity.IsRandomNpc() && npcFight == null)
		{
			return;
		}
		for (int i = 0; i < spellRects.Count; i++)
		{
			spellRects[i].SetActivate(active: false);
		}
		for (int j = 0; j < spellRectsNegative.Count; j++)
		{
			spellRectsNegative[j].SetActivate(active: false);
		}
		lastGuid = entity.guid;
		npc_Spells.Clear();
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		List<long> list3 = new List<long>();
		if (entity.IsRandomNpc() || entity.IsChongWu() || entity.IsNotRandomNpcRandomSpellAndNoNpcFight())
		{
			List<long> equipSpell = entity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, entity.m_SpellManager.curTaoluType);
			list.AddRange(equipSpell);
			List<long> equipSpell2 = entity.m_SpellManager.GetEquipSpell(SpellType.ST_ZHAOSHI, entity.m_SpellManager.curTaoluType);
			list2.AddRange(equipSpell2);
			List<long> equipSpell3 = entity.m_SpellManager.GetEquipSpell(SpellType.ST_AOYI, entity.m_SpellManager.curTaoluType);
			list3.AddRange(equipSpell3);
		}
		else
		{
			List<long> npcSpell = NpcFight.GetNpcSpell(npcFight, SpellType.ST_GONGTI);
			list.AddRange(npcSpell);
			List<long> npcSpell2 = NpcFight.GetNpcSpell(npcFight, SpellType.ST_ZHAOSHI);
			list2.AddRange(npcSpell2);
			List<long> npcSpell3 = NpcFight.GetNpcSpell(npcFight, SpellType.ST_AOYI);
			list3.AddRange(npcSpell3);
		}
		npc_Spells.Add(SpellType.ST_GONGTI, list);
		npc_Spells.Add(SpellType.ST_ZHAOSHI, list2);
		npc_Spells.Add(SpellType.ST_AOYI, list3);
		int num = npc_Spells[SpellType.ST_ZHAOSHI].Count + npc_Spells[SpellType.ST_AOYI].Count;
		for (int k = 0; k < spellRects.Count; k++)
		{
			spellRects[k].SetParent(positiveContent);
		}
		spellRects.Sort(delegate(RectTransform v1, RectTransform v2)
		{
			if (v1.localPosition.x < v2.localPosition.x)
			{
				return -1;
			}
			return (v1.localPosition.x > v2.localPosition.x) ? 1 : 0;
		});
		int num2 = 0;
		for (int num3 = 0; num3 < num; num3++)
		{
			bool num4 = num3 < npc_Spells[SpellType.ST_ZHAOSHI].Count;
			long spellId = -1L;
			RectTransform rectTransform;
			if (num4)
			{
				if (num3 >= spellRects.Count)
				{
					spellRects.Add(UnityEngine.Object.Instantiate(spellPrefab).transform as RectTransform);
				}
				rectTransform = spellRects[num3];
				rectTransform.SetActivate(active: true);
				rectTransform.SetParent(positiveContent);
				if (npc_Spells[SpellType.ST_ZHAOSHI][num3] != 0L)
				{
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(npc_Spells[SpellType.ST_ZHAOSHI][num3]);
					if (spellProtype != null)
					{
						spellId = spellProtype.id;
						rectTransform.GetChild(0).GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
						rectTransform.FindChildCustom<TextMeshProUGUI>("SpellNameText").SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
					}
					else
					{
						rectTransform.GetChild(0).GetComponent<Image>().sprite = oldSpellImageSprite;
						rectTransform.FindChildCustom<TextMeshProUGUI>("SpellNameText").SetLocalText("");
					}
				}
			}
			else
			{
				if (num2 >= spellRectsNegative.Count)
				{
					spellRectsNegative.Add(UnityEngine.Object.Instantiate(spellPrefab).transform as RectTransform);
				}
				rectTransform = spellRectsNegative[num2];
				num2++;
				rectTransform.SetActivate(active: true);
				rectTransform.SetParent(negativeContent);
				SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(npc_Spells[SpellType.ST_AOYI][num3 - npc_Spells[SpellType.ST_ZHAOSHI].Count]);
				spellId = spellProtype2.id;
				rectTransform.GetChild(0).GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype2.icon);
				rectTransform.FindChildCustom<TextMeshProUGUI>("SpellNameText").SetLocalText(SpellPrototype.GetNameStr(spellProtype2.id));
			}
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			PointerInOutClickComponnet orAddComponent = rectTransform.GetOrAddComponent<PointerInOutClickComponnet>();
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = delegate
				{
					CommonTipView.Instance?.ShowSpellHoverTipMainByNpc(spellId, entity.guid);
				};
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				CommonTipView.Instance?.ShowSpellHoverTipMainByNpc(spellId, entity.guid);
			};
			orAddComponent.On_MouseOut = delegate
			{
				CommonTipView.Instance?.ShowSpellHoverTipMainByNpc(-1L, entity.guid);
			};
		}
		zhaoshicurIndex = 1;
		m_zhaoshiScroll.horizontalNormalizedPosition = 0f;
		zhaoshiMaxIndex = (int)MathF.Ceiling((float)npc_Spells[SpellType.ST_ZHAOSHI].Count / (float)xianshiCount);
		zhaoshiTF.GetChild(0).GetComponent<Image>().sprite = zhaoshiIndexImg[1];
		arrowLeft.SetActivate(active: false);
		arrowRight.SetActivate(npc_Spells[SpellType.ST_ZHAOSHI].Count > 6);
		LayoutRebuilder.ForceRebuildLayoutImmediate(positiveContent as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(negativeContent as RectTransform);
		nospellGOs[0].SetActivate(npc_Spells[SpellType.ST_ZHAOSHI].Count == 0);
		nospellGOs[1].SetActivate(npc_Spells[SpellType.ST_AOYI].Count == 0);
		long num5 = ((npc_Spells[SpellType.ST_GONGTI].Count > 0) ? npc_Spells[SpellType.ST_GONGTI][0] : 0);
		SpellPrototype spellProtype3 = SpellPrototype.GetSpellProtype(num5);
		nospellGOs[2].SetActivate(spellProtype3 == null);
		gbTiaoXi.SetActive(spellProtype3 != null);
		gbYunDong.SetActive(spellProtype3 != null);
		gbTeJi.SetActive(spellProtype3 != null);
		gridGongTi.SetActivate(spellProtype3 != null);
		if (spellProtype3 == null)
		{
			return;
		}
		List<long> obj = new List<long> { num5 };
		List<UIItemData> list4 = new List<UIItemData>();
		foreach (long item in obj)
		{
			SpellItemDataNew spellItemDataNew = new SpellItemDataNew();
			spellItemDataNew.taoluType = (TAOLU_TYPE)spellProtype3.taoluType;
			spellItemDataNew.spellType = (SpellType)spellProtype3.spellType;
			spellItemDataNew.spellId = item;
			spellItemDataNew.guid = entity.guid;
			list4.Add(spellItemDataNew);
		}
		gridGongTi.AutoSelect = true;
		gridGongTi.DataProvider = list4;
		List<UIItemData> list5 = new List<UIItemData>();
		for (int num6 = 0; num6 < SpellPrototype.xinfaEffectTiaoXiCount; num6++)
		{
			SpellEffect infoById = SpellEffect.GetInfoById(spellProtype3.effectValue[num6]);
			if (infoById != null)
			{
				SimpleItemData simpleItemData = new SimpleItemData();
				simpleItemData.textStr = Tools.NumberToChinese(list5.Count + 1) + LocalString.seg;
				simpleItemData.valueStr = SpellEffect.GetDescStr(infoById.id);
				list5.Add(simpleItemData);
			}
		}
		gridTiaoXi.DataProvider = list5;
		List<UIItemData> list6 = new List<UIItemData>();
		for (int num7 = 0; num7 < SpellPrototype.xinfaEffectTeJiCount; num7++)
		{
			SpellEffect infoById2 = SpellEffect.GetInfoById(spellProtype3.effectValue[SpellPrototype.xinfaEffectTiaoXiCount + num7]);
			if (infoById2 != null)
			{
				TeJiItemData teJiItemData = new TeJiItemData();
				teJiItemData.effectId = infoById2.id;
				list6.Add(teJiItemData);
			}
		}
		gridEffectTeJi.DataProvider = list6;
		SpellPrototype spellProtype4 = SpellPrototype.GetSpellProtype(spellProtype3.xinfaSpell);
		if (spellProtype4 != null)
		{
			gbYunDong.SetActive(value: true);
			descYunDong.SetLocalText(SpellPrototype.GetDescStr(spellProtype4.id));
		}
		else
		{
			gbYunDong.SetActive(value: false);
		}
	}

	private void CheckChongWu()
	{
		for (int i = 0; i < chongwuGO.Length; i++)
		{
			chongwuGO[i].SetActivate(!entity.IsChongWu());
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		canShowItemDetail = true;
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnNpcInfoMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnNpcInfoMPEvent));
	}
}
