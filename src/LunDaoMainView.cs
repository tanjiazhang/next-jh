using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LunDaoMainView : Form
{
	private static LunDaoMainView instance;

	public CardViewInfo ViewInfo;

	public Image img_GameBG;

	public XOtherTool uiLineMatching;

	public Button btn_OK;

	public Button btn_Cancel;

	public TextMeshProUGUI txt_TipDes;

	public TextMeshProUGUI txt_OKDes;

	public TextMeshProUGUI txt_CancelDes;

	public CardBtnTip m_btnTip;

	public LunDaoCard m_NpcCard;

	public LunDaoCard m_PlayerCard;

	public List<LunDaoCard> m_AllPlayerCard = new List<LunDaoCard>();

	public List<LunDaoCard> m_AllNpcCard = new List<LunDaoCard>();

	public LunDaoCard m_SelectCard;

	public LunDaoCard m_SelectTargetCard;

	public LunDaoCard m_ChooseCard;

	public Transform m_root;

	public Transform m_NpcCardRoot;

	public Transform m_PlayerCardRoot;

	[SerializeField]
	public LunDaoSetView m_lundaosetview;

	[SerializeField]
	public LunDaoBattle m_battleControl;

	[SerializeField]
	public GameObject waitView;

	[SerializeField]
	public GameObject configView;

	[SerializeField]
	public GameObject battleView;

	[SerializeField]
	public GameObject battle_infoView;

	[SerializeField]
	public GameObject m_gameInfoView;

	[SerializeField]
	public RectTransform m_cardRoot;

	[SerializeField]
	public GameObject go_SkillEntity;

	[SerializeField]
	public GameObject go_SkillDesGO;

	[SerializeField]
	public TextMeshProUGUI txt_SkillName;

	[SerializeField]
	public TextMeshProUGUI txt_SkillDes;

	[SerializeField]
	public Image m_head;

	[SerializeField]
	public ShowResultView m_ShowResView;

	public TextMeshProUGUI txt_gameInfoView;

	[SerializeField]
	public GameObject go_roundInfo;

	[SerializeField]
	public TextMeshProUGUI txt_roundInfo;

	[SerializeField]
	public Image img_roundInfo;

	public Sprite[] sp_roundSP;

	public GameObject go_skillTitleGO;

	public TextMeshProUGUI txt_skillTitleName;

	public TextMeshProUGUI txt_skillTitleDes;

	public Image img_skillTitleIcon;

	public GameObject go_imgTitleGO;

	public Image[] img_titleImg;

	public Image img_des;

	public TextMeshProUGUI txt_des;

	public TextMeshProUGUI txt_buffIndex;

	public Button btn_Fight;

	public Button btn_RoundEnd;

	public Button btn_Close;

	public Button btn_Set;

	public Button btn_Return;

	public Button btn_SetSkill;

	public long npcid;

	private NpcEntity npcEntity;

	public List<Item> npcItem = new List<Item>();

	public List<Item> playerItem = new List<Item>();

	public AttriType[] attriTypes;

	public Transform go_Skill1BG;

	public Transform go_Skill2BG;

	public Button btn_Skill;

	public Sprite[] sp_SklllQuality;

	public List<Button> btn_List = new List<Button>();

	public Color[] maskColor;

	public bool m_SelectShow;

	public CardSkillInfo m_LineSkill;

	public Transform m_CardRoot;

	public Transform m_SkillRoot;

	public GameObject go_tips;

	public Button btn_tips;

	private int waitTitleCount;

	private int wiatTitleSkillCount;

	public CanvasScaler m_CanvasScaler;

	public Button btn_CampSelect;

	public Image img_CampSelect;

	public Transform tf_CampToggles;

	public XOtherTool[] btns_Camp;

	public TextMeshProUGUI txt_Camp;

	public LunDaoBuffView m_buffView;

	public Transform tf_buffcontent;

	public TextMeshProUGUI txt_SelectDes;

	public List<CardSkillInfo> m_AwardSkill = new List<CardSkillInfo>();

	public Image img_YinDao;

	private int lundaoVigor = 15;

	public XYindao yindao;

	public Sprite sp_playerHead;

	public Sprite sp_playerIcon;

	private List<int> romSkill = new List<int>();

	public static LunDaoMainView Instance => instance;

	public void SetSkill1(int id1)
	{
		if (Tools.IsStrAvailable(m_PlayerCard.prop_Item.m_cardSkill1))
		{
			m_PlayerCard.prop_Item.m_cardSkill1 += $"|{id1}";
		}
		else
		{
			m_PlayerCard.prop_Item.m_cardSkill1 = $"{id1}";
		}
		m_PlayerCard.OnInit(m_PlayerCard.prop_Item);
	}

	public void SetSkill2(int id1)
	{
		if (Tools.IsStrAvailable(m_PlayerCard.prop_Item.m_cardSkill2))
		{
			m_PlayerCard.prop_Item.m_cardSkill2 += $"|{id1}";
		}
		else
		{
			m_PlayerCard.prop_Item.m_cardSkill2 = $"{id1}";
		}
		m_PlayerCard.OnInit(m_PlayerCard.prop_Item);
	}

	public void ClearSkill()
	{
		m_PlayerCard.prop_Item.m_cardSkill1 = "1";
		m_PlayerCard.prop_Item.m_cardSkill2 = "4999";
		m_PlayerCard.OnInit(m_PlayerCard.prop_Item);
	}

	private new void OnEnable()
	{
		PlayerController.Instance.m_AllowPlayerAction = false;
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.LunDao);
	}

	private new void OnDisable()
	{
		PlayerController.Instance.m_AllowPlayerAction = true;
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.LunDao);
	}

	protected override void Awake()
	{
		if (m_CanvasScaler == null)
		{
			m_CanvasScaler = base.transform.GetComponent<CanvasScaler>();
		}
		instance = this;
		m_root = base.transform.Find("root").transform;
		sp_playerHead = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
		sp_playerIcon = Tools.GetIconSprite(IconType.IT_HEAD, PlayerController.Instance.guid.ToString());
		if (waitView == null)
		{
			waitView = m_root.Find("waitView").gameObject;
		}
		if (configView == null)
		{
			configView = m_root.Find("configView").gameObject;
		}
		if (battleView == null)
		{
			battleView = base.transform.Find("battleView").gameObject;
		}
		if (m_gameInfoView == null)
		{
			m_gameInfoView = base.transform.Find("gameInfoView").gameObject;
		}
		txt_gameInfoView = m_gameInfoView.transform.Find("text").GetComponent<TextMeshProUGUI>();
		m_battleControl = battleView.transform.GetComponent<LunDaoBattle>();
		if (txt_roundInfo == null)
		{
			txt_roundInfo = battleView.transform.Find("root").Find("RoundInfo").Find("Text")
				.GetComponent<TextMeshProUGUI>();
		}
		if (go_Skill1BG == null)
		{
			go_Skill1BG = battleView.transform.Find("root").Find("skill1bg");
		}
		if (go_Skill2BG == null)
		{
			go_Skill2BG = battleView.transform.Find("root").Find("skill2bg");
		}
		btn_Close = m_root.Find("btn_Close").GetComponent<Button>();
		btn_Close.onClick.RemoveAllListeners();
		btn_Close.onClick.AddListener(OpenCheckCloseTip);
		btn_Set = waitView.transform.Find("btn_Set").GetComponent<Button>();
		btn_Set.onClick.RemoveAllListeners();
		btn_Set.onClick.AddListener(OnOpenConfigView);
		if (btn_Return == null)
		{
			btn_Return = configView.transform.Find("cardRoot").Find("btn_Return").GetComponent<Button>();
		}
		btn_Return.onClick.RemoveAllListeners();
		btn_Return.onClick.AddListener(OnCloseSetView);
		btn_Fight = waitView.transform.Find("btn_Fight").GetComponent<Button>();
		btn_Fight.onClick.RemoveAllListeners();
		btn_Fight.onClick.AddListener(OpenCheckSetTip);
		btn_RoundEnd = battleView.transform.Find("root").transform.Find("btn_RoundEnd").GetComponent<Button>();
		btn_RoundEnd.onClick.RemoveAllListeners();
		btn_RoundEnd.gameObject.SetActivate(active: false);
		btn_RoundEnd.onClick.AddListener(OnClickRoundEnd);
		btn_SetSkill.onClick.AddListener(OnOpenSetSkillView);
		battle_infoView = battleView.transform.Find("root").transform.Find("infoView").gameObject;
		battle_infoView.SetActive(value: false);
		attriTypes = new AttriType[6]
		{
			AttriType.DaoXue,
			AttriType.NongXue,
			AttriType.FoXue,
			AttriType.RuXue,
			AttriType.MoFaXue,
			AttriType.MoXue
		};
		uiLineMatching.SetActivate(active: false);
		go_tips.SetActivate(active: false);
		btn_tips.onClick.AddListener(OpenTips);
		btn_CampSelect.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			img_CampSelect.SetActivate(!img_CampSelect.gameObject.activeInHierarchy);
			tf_CampToggles.SetActivate(!tf_CampToggles.gameObject.activeInHierarchy);
		});
		img_des.SetActivate(active: false);
		txt_SelectDes.SetActivate(active: false);
		img_YinDao.SetActivate(active: false);
		m_btnTip = new CardBtnTip(btn_OK, btn_Cancel, txt_TipDes, txt_OKDes, txt_CancelDes);
		m_btnTip.SetClose();
		yindao.OnNextYindao();
	}

	private void OpenCheckCloseTip()
	{
		AudioController.PlayBtn("system_tongyongdj");
		m_btnTip.SetOpen(LocalString.sureend, LocalString.shaohoukaolv, LocalString.sureend2);
		m_btnTip.btn_OK.onClick.RemoveAllListeners();
		m_btnTip.btn_OK.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongguan");
			OnCloseBtnClick();
			m_btnTip.SetClose();
		});
		m_btnTip.btn_Cancel.onClick.RemoveAllListeners();
		m_btnTip.btn_Cancel.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			m_btnTip.SetClose();
			m_isOpen = false;
			MainUILayer.Instance.PushForm(this);
		});
	}

	private void OpenCheckSetTip()
	{
		AudioController.PlayBtn("system_tongyongdj");
		m_btnTip.SetOpen(LocalString.surestart, LocalString.enterconfig, LocalString.sureenter);
		m_btnTip.btn_OK.onClick.RemoveAllListeners();
		m_btnTip.btn_OK.onClick.AddListener(delegate
		{
			OnFight();
			m_btnTip.SetClose();
		});
		m_btnTip.btn_Cancel.onClick.RemoveAllListeners();
		m_btnTip.btn_Cancel.onClick.AddListener(delegate
		{
			OnOpenConfigView();
			m_btnTip.SetClose();
		});
	}

	private void OpenTips()
	{
		AudioController.PlayBtn("system_tongyongdj");
		if (ViewInfo == CardViewInfo.Battle)
		{
			go_tips.SetActivate(!go_tips.activeInHierarchy);
			img_YinDao.SetActivate(active: false);
		}
		else
		{
			go_tips.SetActivate(active: false);
			img_YinDao.SetActivate(!img_YinDao.gameObject.activeInHierarchy);
		}
	}

	private void PlayerCardSetCamp(XOtherTool tool)
	{
		txt_Camp.SetLocalText(string.Format(LocalString.xueshuo, tool.des));
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(68006L, IncEqu: false);
		WorldManager.Instance.m_PlayerEntity.m_CardCamp = tool.index;
		m_PlayerCard.campId = tool.index;
		m_PlayerCard.OnRefresh();
	}

	protected override void Start()
	{
		battleView.SetActivate(active: true);
		configView.SetActivate(active: false);
		waitView.SetActivate(active: true);
		go_Skill1BG.SetActivate(active: false);
		m_head.SetActivate(active: false);
		go_skillTitleGO.SetActive(value: false);
		btn_Skill.SetActivate(active: false);
		go_SkillDesGO.SetActivate(active: false);
		go_SkillEntity.SetActivate(active: false);
		btn_CampSelect.SetActivate(active: false);
		XOtherTool[] array = btns_Camp;
		foreach (XOtherTool item in array)
		{
			item._button.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				PlayerCardSetCamp(item);
				yindao.OnNextYindao();
			});
		}
	}

	public void OnOpenView(long id)
	{
		WorldManager.Instance.FreezeTime();
		npcid = id;
		npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemByType(5, 0).Count == 0)
		{
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(68006L, 1);
			item.m_cardInfo = "1";
			item.m_cardSkill1 = "1|2|3";
			item.m_cardSkill2 = "4";
			if (!WorldManager.Instance.m_PlayerEntity.m_Friend.Contains(2015L))
			{
				WorldManager.Instance.m_PlayerEntity.m_Friend.Add(2015L);
			}
		}
		SetNpcState(chat: true);
		this.SetActivate(active: true);
		NpcCardJudge();
		Refresh();
	}

	public void OnFight()
	{
		AudioController.PlayBtn("system_tongyongdj");
		npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
		if (!Tools.IsPlayerVigorEng(lundaoVigor) || attriResult < lundaoVigor)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nojingli4, lundaoVigor);
			return;
		}
		Singleton<LivingSystem>.Instance.ModifyVigor(-lundaoVigor, npcid);
		ViewInfo = CardViewInfo.Battle;
		go_roundInfo.SetActivate(active: true);
		Refresh();
		m_battleControl.OnBattleInfoInit(m_NpcCard, m_AllPlayerCard, m_AllNpcCard);
	}

	public IEnumerator GameOver(bool res = false)
	{
		btn_RoundEnd.SetActivate(active: false);
		StartCoroutine(ShowGameInfo(res ? CardTitleView.Win : CardTitleView.Lose, 1.5f));
		ViewInfo = CardViewInfo.Default;
		yield return new WaitForSecondsRealtime(2f);
		m_battleControl.m_root.SetActivate(active: false);
		m_root.SetActivate(active: false);
		List<int> list = new List<int> { 5000131, 5000132 };
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[(!res) ? 1 : 0], npcid, showInteract: false, useNpcName: true, isJuQing: false, isLeaveChat: false);
		int num = Random.Range(3, 5);
		for (int i = 0; i < num; i++)
		{
			AttriType attritype = attriTypes[Random.Range(0, 6)];
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(attritype, 1);
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GuiXue, (!res) ? 1 : 2);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.BinXue, (!res) ? 1 : 2);
		for (int j = 0; j < m_AwardSkill.Count; j++)
		{
			if (m_AwardSkill[j].m_roundTime == 10000)
			{
				num = m_AwardSkill[j].m_curInfo.m_effectValue[0];
				for (int k = 0; k < num; k++)
				{
					AttriType attritype2 = attriTypes[Random.Range(0, 6)];
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(attritype2, 1);
				}
			}
			else if (m_AwardSkill[j].m_roundTime == 10001)
			{
				RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, npcid, m_AwardSkill[j].m_curInfo.m_effectValue[0]);
			}
			else if (m_AwardSkill[j].m_roundTime == 10002)
			{
				RelationShipManager.Instance.ModifyQingFenValue(npcid, m_AwardSkill[j].m_curInfo.m_effectValue[0]);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)m_AwardSkill[j].m_roundTime, m_AwardSkill[j].m_curInfo.m_effectValue[0]);
			}
		}
		RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, npcid, (!res) ? 1 : 5);
		if (!res)
		{
			OnCloseBtnClick();
			yield break;
		}
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, npcid);
		if (haoganValue < 0)
		{
			OnCloseBtnClick();
			yield break;
		}
		if (Random.Range(0, 100) <= haoganValue + 25)
		{
			for (int l = 0; l < m_NpcCard.m_info.m_skill1.Count; l++)
			{
				romSkill.Add(m_NpcCard.m_info.m_skill1[l].m_id);
			}
			for (int m = 0; m < m_NpcCard.m_info.m_skill2.Count; m++)
			{
				if (m_NpcCard.m_info.m_skill2[m].m_id >= 4990 && m_NpcCard.m_info.m_skill2[m].m_id <= 4995)
				{
					romSkill.Add(m_NpcCard.m_info.m_skill2[m].m_id);
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(70000 + romSkill[Random.Range(0, romSkill.Count)], 1);
		}
		Random.Range(0, 100);
		_ = haoganValue + 25;
		OnCloseBtnClick();
	}

	public void OnOpenSetCardView(bool fromSet = false)
	{
		ViewInfo = CardViewInfo.Default;
		btn_SetSkill.SetActivate(fromSet);
		m_CardRoot.SetActivate(active: true);
		m_SkillRoot.SetActivate(active: false);
		m_lundaosetview.RefreshSetCardView();
		btn_CampSelect.gameObject.SetActive(value: false);
		m_ChooseCard = m_PlayerCard;
		OnEntityShow(m_PlayerCard);
		go_SkillEntity.transform.DOLocalMoveX(500f, 0.5f).SetUpdate(isIndependentUpdate: true);
	}

	public void OnOpenSetSkillView()
	{
		AudioController.PlayBtn("system_tongyongdj");
		ViewInfo = CardViewInfo.SetSkill;
		btn_CampSelect.gameObject.SetActive(value: true);
		m_CardRoot.SetActivate(active: false);
		m_SkillRoot.SetActivate(active: true);
		m_lundaosetview.RefreshSetSkillView();
		go_SkillEntity.transform.DOLocalMoveX(-250f, 0.5f).SetUpdate(isIndependentUpdate: true);
		yindao.OnNextYindao();
	}

	public void OnOpenConfigView()
	{
		AudioController.PlayBtn("system_tongyongdj");
		if (!configView.activeInHierarchy)
		{
			battleView.SetActivate(active: false);
			configView.SetActivate(active: true);
			btn_Fight.SetActivate(active: false);
			OnOpenSetCardView();
			ShowHead(PlayerController.Instance.m_Entity, battle: false);
		}
		yindao.OnNextYindao();
	}

	public void OnCloseSetView()
	{
		AudioController.PlayBtn("system_tongyongguan");
		if (m_SkillRoot.gameObject.activeInHierarchy)
		{
			OnOpenSetCardView(fromSet: true);
		}
		else
		{
			btn_Fight.SetActivate(active: true);
			ViewInfo = CardViewInfo.Default;
			OnEntityShow(null, active: false);
			battleView.SetActivate(active: true);
			configView.SetActivate(active: false);
		}
		Refresh();
	}

	public void OnClickRoundEnd()
	{
		AudioController.PlayBtn("system_tongyongdj");
		m_battleControl.RoundEnd(isPlayer: true);
	}

	public void RefreshRoundInfo(string str, int index)
	{
		txt_roundInfo.SetLocalText(str);
		img_roundInfo.sprite = sp_roundSP[index];
	}

	public Item GetNpcCardItem()
	{
		return npcItem[0];
	}

	public void ShowHead(NpcEntity npcinfo, bool battle = true)
	{
		m_head.SetActivate(active: true);
		if (npcinfo.guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			m_head.sprite = Instance.sp_playerHead;
		}
		else
		{
			m_head.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcinfo.GetHeadIcon().ToString());
		}
		if (battle)
		{
			m_head.transform.localPosition += Vector3.right * 680f;
			m_head.transform.DOLocalMoveX(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
		}
	}

	public IEnumerator ShowGameInfo(CardTitleView type, float time = 1f, bool res = false, CardSkillInfo skill = null)
	{
		if (!res && ViewInfo == CardViewInfo.Default)
		{
			yield break;
		}
		while (type != CardTitleView.Skill && waitTitleCount > 0)
		{
			yield return new WaitForSecondsRealtime(0.5f);
		}
		if (type != CardTitleView.Skill)
		{
			ShowImgTitle(img_titleImg[(int)type].gameObject);
			OnEntityShow(null, active: false);
			waitTitleCount++;
			yield return new WaitForSecondsRealtime(time);
			waitTitleCount--;
			img_titleImg[(int)type].gameObject.SetActivate(active: false);
			if (res)
			{
				OnCloseBtnClick();
			}
			yield break;
		}
		wiatTitleSkillCount++;
		OnEntityShow(skill.m_curInfo.m_Owner);
		ShowHead(skill.m_curInfo.m_Owner.m_entityInfo);
		OnRefreshSkillItem(skill);
		img_skillTitleIcon.sprite = skill.m_curInfo.m_Owner.m_info.m_icon;
		txt_skillTitleName.SetLocalText(skill.m_curInfo.m_Owner.m_info.m_name);
		txt_skillTitleDes.SetLocalText(string.Format(LocalString.useskill, Stringlang.GetStr(skill.m_name)));
		go_skillTitleGO.SetActivate(active: true);
		go_skillTitleGO.transform.localPosition = new Vector3(-600f, 0f, 0f);
		go_skillTitleGO.transform.localPosition += Vector3.left * 1200f;
		go_skillTitleGO.transform.DOLocalMoveX(-600f, 0.3f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(2f);
		wiatTitleSkillCount--;
		if (wiatTitleSkillCount == 0)
		{
			go_skillTitleGO.transform.DOLocalMoveX(-1800f, 1f).SetUpdate(isIndependentUpdate: true);
		}
	}

	private void ShowImgTitle(GameObject go)
	{
		go.SetActive(value: true);
		go.transform.localScale = Vector3.one * 2f;
		go.transform.DOScale(Vector3.one, 0.3f).SetUpdate(isIndependentUpdate: true);
	}

	public List<Item> GetPlayerCards()
	{
		List<Item> list = new List<Item>(3);
		list.Add(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(68006L, IncEqu: false));
		for (int i = 9; i < 11; i++)
		{
			list.Add(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i));
		}
		return list;
	}

	public void Refresh()
	{
		waitView.SetActivate(ViewInfo != CardViewInfo.Battle);
		btn_RoundEnd.gameObject.SetActivate(ViewInfo == CardViewInfo.Battle);
		battle_infoView.SetActivate(ViewInfo == CardViewInfo.Battle);
		PlayerCardJudge();
		for (int i = 0; i < npcItem.Count; i++)
		{
			m_AllNpcCard[i].OnInit(npcItem[i], CardTeam.Npc);
		}
		for (int j = 0; j < playerItem.Count; j++)
		{
			m_AllPlayerCard[j].OnInit(playerItem[j]);
		}
	}

	private void GetNpcFriendCard()
	{
		int num = 0;
		List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(npcid, RELATION_TYPE.RT_FRIEND);
		for (int i = 0; i < relationShipByNpcId.Count; i++)
		{
			if (num >= 2)
			{
				break;
			}
			if (relationShipByNpcId[i] == WorldManager.Instance.m_PlayerEntity.guid || relationShipByNpcId[i] == 0)
			{
				continue;
			}
			NpcEntity npcEntity = WorldManager.Instance.GetEntity((int)relationShipByNpcId[i], mbFromUI: true) as NpcEntity;
			if (npcEntity.IsDead())
			{
				continue;
			}
			List<UIItemData> itemByType = npcEntity.m_itemStorage.GetItemByType(5, 0);
			if (itemByType.Count == 0)
			{
				CreateCardItem((int)relationShipByNpcId[i]);
			}
			else
			{
				for (int j = 0; j < itemByType.Count; j++)
				{
					Item item = itemByType[j] as Item;
					CreateNpcCardEntity(item);
				}
			}
			num++;
		}
	}

	private void PlayerCardJudge()
	{
		for (int i = 1; i < m_PlayerCardRoot.childCount; i++)
		{
			m_PlayerCardRoot.GetChild(i).SetActivate(active: false);
			m_PlayerCardRoot.GetChild(i).name = "RemoveItem";
		}
		m_AllPlayerCard.Clear();
		m_AllPlayerCard.Add(m_PlayerCard);
		playerItem.Clear();
		playerItem.Add(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(68006L, IncEqu: false));
		List<int> cardSlots = WorldManager.Instance.m_PlayerEntity.m_CardSlots;
		for (int j = 0; j < cardSlots.Count; j++)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(cardSlots[j], mbFromUI: true) as NpcEntity;
			if (npcEntity.IsDead())
			{
				continue;
			}
			List<UIItemData> itemByType = npcEntity.m_itemStorage.GetItemByType(5, 0);
			if (itemByType.Count == 0)
			{
				CreatePlayerCardEntity(CreateCardItem(cardSlots[j], isInit: false));
				continue;
			}
			for (int k = 0; k < itemByType.Count; k++)
			{
				Item item = itemByType[k] as Item;
				CreatePlayerCardEntity(item);
			}
		}
	}

	private void NpcCardJudge()
	{
		List<UIItemData> itemByType = npcEntity.m_itemStorage.GetItemByType(5, 0);
		if (itemByType.Count == 0)
		{
			CreateCardItem(npcid);
		}
		else
		{
			for (int i = 0; i < itemByType.Count; i++)
			{
				Item item = itemByType[i] as Item;
				CreateNpcCardEntity(item);
			}
		}
		GetNpcFriendCard();
	}

	private int GetRandomSkill(NpcEntity entity, CardCreateType type)
	{
		int result = 0;
		int[] array = new int[6];
		for (int i = 0; i < attriTypes.Length; i++)
		{
			int skillLevel = Tools.GetSkillLevel(entity.m_AttriManager.GetAttriResult(attriTypes[i]));
			array[i] = skillLevel;
		}
		int num = Random.Range(0, 6);
		int num2 = array[num];
		bool flag = false;
		do
		{
			switch (type)
			{
			case CardCreateType.ZhuDong:
			{
				CardSkillInfo value2 = Tools.GetRandomKeyPairDictionary(LunDaoCardSkill.cardSkillInfo_zhudong).Value;
				if (value2.m_quality == (CardQuality)num2)
				{
					result = value2.m_id;
					break;
				}
				continue;
			}
			case CardCreateType.BeiDong:
			{
				CardSkillInfo value = Tools.GetRandomKeyPairDictionary(LunDaoCardSkill.cardSkillInfo_beidong).Value;
				if (value.m_quality == (CardQuality)num2)
				{
					result = value.m_id;
					break;
				}
				continue;
			}
			default:
				continue;
			}
			break;
		}
		while (!flag);
		return result;
	}

	private void AddSkill(Item item, NpcEntity entity)
	{
		int entityCardLevel = GetEntityCardLevel(entity);
		List<int> list = new List<int>();
		for (int i = 0; i < 3; i++)
		{
			list.Add(GetRandomSkill(entity, CardCreateType.ZhuDong));
		}
		item.m_cardSkill1 = $"{list[0]}|{list[1]}|{list[2]}";
		list.Clear();
		for (int j = 0; j < entityCardLevel + 1; j++)
		{
			list.Add(GetRandomSkill(entity, CardCreateType.BeiDong));
		}
		item.m_cardSkill2 = string.Join("|", list);
	}

	public int GetEntityCardLevel(NpcEntity entity)
	{
		int num = 0;
		for (int i = 0; i < attriTypes.Length; i++)
		{
			int attriResult = entity.m_AttriManager.GetAttriResult(attriTypes[i]);
			num += Tools.GetSkillLevel(attriResult);
		}
		return (int)Mathf.Ceil(num / attriTypes.Length);
	}

	public int GetEntityCardCamp(NpcEntity entity)
	{
		int result = 0;
		int num = 0;
		for (int i = 0; i < attriTypes.Length; i++)
		{
			AttriManager attriManager = entity.m_AttriManager;
			if (num < attriManager.GetAttriResult(attriTypes[i]))
			{
				num = attriManager.GetAttriResult(attriTypes[i]);
				result = i;
			}
		}
		return result;
	}

	private void CreateNpcCardEntity(Item item)
	{
		LunDaoCard item2 = Object.Instantiate(m_NpcCard, m_NpcCardRoot);
		m_AllNpcCard.Add(item2);
		npcItem.Add(item);
	}

	private void CreatePlayerCardEntity(Item item)
	{
		LunDaoCard item2;
		if (m_PlayerCardRoot.Find("RemoveItem") != null)
		{
			GameObject obj = m_PlayerCardRoot.Find($"RemoveItem").gameObject;
			obj.name = "Item";
			item2 = obj.GetComponent<LunDaoCard>();
		}
		else
		{
			item2 = Object.Instantiate(m_NpcCard, m_PlayerCardRoot);
		}
		m_AllPlayerCard.Add(item2);
		playerItem.Add(item);
	}

	public Item CreateCardItem(long id, bool isInit = true)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(id, mbFromUI: true) as NpcEntity;
		int entityCardLevel = GetEntityCardLevel(npcEntity);
		int[] array = new int[5] { 68001, 68002, 68003, 68004, 68005 };
		Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(array[entityCardLevel], 1, mbPopMsgBox: false, 0, entityCardLevel);
		item.m_cardInfo = id.ToString();
		if (npcEntity.m_AttriManager != null && npcEntity.m_UnitController == null)
		{
			if (npcEntity.IsNormalNpc())
			{
				npcEntity.InitNpcAtt();
			}
			else
			{
				npcEntity.m_AttriManager.InitLoad(mbClear: false);
			}
			npcEntity.m_AttriManager.SetDirty();
		}
		AddGroupSkill(item, npcEntity, entityCardLevel / 100 + 1);
		if (isInit)
		{
			CreateNpcCardEntity(item);
		}
		return item;
	}

	public void AddGroupSkill(Item item, NpcEntity entity, int groupID)
	{
		int entityCardLevel = GetEntityCardLevel(entity);
		List<CardSkillInfo> value = Tools.GetRandomKeyPairDictionary(LunDaoCardSkill.cardGroupInfo[entityCardLevel / 100 + 1]).Value;
		int num = value.Count;
		if (entityCardLevel + 4 < num)
		{
			num = entityCardLevel + 4;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < num; i++)
		{
			if (value[i].m_createType == CardCreateType.ZhuDong)
			{
				list.Add(value[i].m_id);
			}
			else
			{
				list2.Add(value[i].m_id);
			}
		}
		item.m_cardSkill1 = string.Join("|", list);
		item.m_cardSkill2 = string.Join("|", list2);
	}

	public int GetAllAttri(AttriManager attri)
	{
		int num = 0;
		for (int i = 0; i < attriTypes.Length; i++)
		{
			num += attri.GetAttriResult(attriTypes[i]);
		}
		return num;
	}

	public int GetMaxAttri(AttriManager attri)
	{
		int num = 0;
		for (int i = 0; i < attriTypes.Length; i++)
		{
			num = ((num >= attri.GetAttriResult(attriTypes[i])) ? num : attri.GetAttriResult(attriTypes[i]));
		}
		return num;
	}

	public void OnRefreshSkillButtonItem(int index, CardSkillInfo skill)
	{
		btn_List[index].transform.Find("name").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(skill.m_name));
		btn_List[index].image.sprite = sp_SklllQuality[(int)skill.m_quality];
		btn_List[index].SetActivate(active: true);
	}

	public void OnEntityShow(LunDaoCard card = null, bool active = true)
	{
		if (m_ChooseCard != null && m_ChooseCard.m_info == null)
		{
			return;
		}
		m_head.SetActivate(active: true);
		go_SkillEntity.SetActivate(active);
		go_Skill1BG.SetActivate(active);
		go_SkillDesGO.SetActivate(active: false);
		if (!active)
		{
			return;
		}
		m_ChooseCard = ((card == null) ? m_SelectCard : card);
		if (m_ChooseCard == null)
		{
			return;
		}
		for (int i = 0; i < btn_List.Count; i++)
		{
			btn_List[i].name = "Item(Clone)";
			btn_List[i].SetActivate(active: false);
		}
		btn_List.Clear();
		m_lundaosetview.m_selectSkill = null;
		for (int j = 0; j < m_ChooseCard.m_info.m_skill1.Count; j++)
		{
			GameObject gameObject = (go_Skill1BG.Find("Item(Clone)") ? go_Skill1BG.Find("Item(Clone)").gameObject : Object.Instantiate(btn_Skill.gameObject, go_Skill1BG));
			gameObject.SetActivate(active: true);
			gameObject.name = "Item(Used)";
			Button btn = gameObject.GetComponent<Button>();
			Transform root = btn.transform.Find("root");
			root.SetActivate(active: false);
			Button btn_use = root.Find("btn_use").GetComponent<Button>();
			LunDaoSkillButton orAddComponent = btn.GetOrAddComponent<LunDaoSkillButton>();
			orAddComponent.index = j;
			orAddComponent.skillIndex = j;
			orAddComponent.skill = m_ChooseCard.m_info.m_skill1[orAddComponent.skillIndex];
			Button btn_cancel = root.Find("btn_cancel").GetComponent<Button>();
			Button btn_set = root.Find("btn_set").GetComponent<Button>();
			btn.transform.Find("select").GetComponent<Image>().enabled = false;
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (instance.ViewInfo != CardViewInfo.SetSkill || !(m_lundaosetview.m_selectSkill != null))
				{
					go_SkillDesGO.SetActivate(active: true);
					LunDaoSkillButton orAddComponent3 = btn.GetOrAddComponent<LunDaoSkillButton>();
					OnRefreshSkillItem(orAddComponent3.skill);
					for (int k = 0; k < btn_List.Count; k++)
					{
						btn_List[k].transform.Find("root").SetActivate(active: false);
						btn_List[k].transform.Find("select").GetComponent<Image>().enabled = false;
					}
					btn.transform.Find("select").GetComponent<Image>().enabled = true;
					if (instance.ViewInfo == CardViewInfo.SetSkill)
					{
						root.SetActivate(!root.gameObject.activeInHierarchy);
						btn_set.SetActivate(active: true);
						btn_use.SetActivate(active: false);
						m_lundaosetview.CloseSelect();
						yindao.OnNextYindao();
					}
					else if (instance.m_battleControl.isSkillState <= 0 && instance.m_battleControl.actionStack.Count <= 0 && instance.ViewInfo == CardViewInfo.Battle && (instance.ViewInfo != CardViewInfo.Battle || (m_ChooseCard.m_team == m_battleControl.cur && !m_ChooseCard.m_static)))
					{
						root.SetActivate(!root.gameObject.activeInHierarchy);
						btn_set.SetActivate(active: false);
						btn_use.SetActivate(active: true);
					}
				}
			});
			btn_set.onClick.RemoveAllListeners();
			btn_set.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				btn.transform.Find("select").GetComponent<Image>().enabled = true;
				m_lundaosetview.m_Skill2BagContent.SetActivate(active: false);
				m_lundaosetview.m_title2.SetActivate(active: true);
				m_lundaosetview.m_selectSkill = btn;
				yindao.OnNextYindao();
			});
			btn_use.onClick.RemoveAllListeners();
			btn_use.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				LunDaoSkillButton orAddComponent3 = btn.GetOrAddComponent<LunDaoSkillButton>();
				btn_use.transform.parent.SetActivate(active: false);
				if (m_SelectCard == null)
				{
					m_SelectCard = m_ChooseCard;
				}
				if (!m_SelectCard.m_static)
				{
					m_ChooseCard.OnSkillItemClick(orAddComponent3.index);
				}
			});
			btn_cancel.onClick.RemoveAllListeners();
			btn_cancel.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (instance.ViewInfo == CardViewInfo.SetSkill)
				{
					m_lundaosetview.m_Skill2BagContent.SetActivate(active: true);
					m_lundaosetview.m_title2.SetActivate(active: false);
					m_lundaosetview.m_selectSkill = null;
				}
				btn_cancel.transform.parent.SetActivate(active: false);
			});
			btn_List.Add(btn);
			OnRefreshSkillButtonItem(j, m_ChooseCard.m_info.m_skill1[j]);
			if (yindao.yindao && j == 0)
			{
				yindao.yindaoItems[5] = gameObject;
				yindao.yindaoItems[6] = btn_set.gameObject;
			}
		}
		int count = btn_List.Count;
		for (int num = 0; num < m_ChooseCard.m_info.m_skill2.Count; num++)
		{
			GameObject gameObject2 = (go_Skill2BG.Find("Item(Clone)") ? go_Skill2BG.Find("Item(Clone)").gameObject : Object.Instantiate(btn_Skill.gameObject, go_Skill2BG));
			gameObject2.SetActivate(active: true);
			gameObject2.name = "Item(Used)";
			Button btn2 = gameObject2.GetComponent<Button>();
			Transform root2 = btn2.transform.Find("root");
			root2.SetActivate(active: false);
			LunDaoSkillButton orAddComponent2 = btn2.GetOrAddComponent<LunDaoSkillButton>();
			orAddComponent2.index = count + num;
			orAddComponent2.skillIndex = num;
			orAddComponent2.skill = m_ChooseCard.m_info.m_skill2[orAddComponent2.skillIndex];
			btn2.transform.Find("select").GetComponent<Image>().enabled = false;
			Button btn_set2 = root2.Find("btn_set").GetComponent<Button>();
			Button btn_use2 = root2.Find("btn_use").GetComponent<Button>();
			btn2.onClick.RemoveAllListeners();
			btn2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (instance.ViewInfo != CardViewInfo.SetSkill || !(m_lundaosetview.m_selectSkill != null))
				{
					go_SkillDesGO.SetActivate(active: true);
					LunDaoSkillButton orAddComponent3 = btn2.GetOrAddComponent<LunDaoSkillButton>();
					OnRefreshSkillItem(orAddComponent3.skill);
					for (int k = 0; k < btn_List.Count; k++)
					{
						btn_List[k].transform.Find("root").SetActivate(active: false);
						btn_List[k].transform.Find("select").GetComponent<Image>().enabled = false;
					}
					btn2.transform.Find("select").GetComponent<Image>().enabled = true;
					if (instance.ViewInfo == CardViewInfo.SetSkill && orAddComponent3.index != 1)
					{
						root2.SetActivate(!root2.gameObject.activeInHierarchy);
						btn_set2.SetActivate(active: true);
						btn_use2.SetActivate(active: false);
						m_lundaosetview.CloseSelect();
					}
				}
			});
			btn_set2.onClick.RemoveAllListeners();
			btn_set2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				btn2.transform.Find("select").GetComponent<Image>().enabled = true;
				m_lundaosetview.m_Skill1BagContent.SetActivate(active: false);
				m_lundaosetview.m_title2.SetActivate(active: true);
				m_lundaosetview.m_selectSkill = btn2;
			});
			Button btn_cancel2 = root2.Find("btn_cancel").GetComponent<Button>();
			btn_cancel2.onClick.RemoveAllListeners();
			btn_cancel2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (instance.ViewInfo == CardViewInfo.SetSkill)
				{
					m_lundaosetview.m_Skill1BagContent.SetActivate(active: true);
					m_lundaosetview.m_title2.SetActivate(active: false);
					m_lundaosetview.m_selectSkill = null;
				}
				btn_cancel2.transform.parent.SetActivate(active: false);
			});
			btn_List.Add(gameObject2.GetComponent<Button>());
			OnRefreshSkillButtonItem(count + num, m_ChooseCard.m_info.m_skill2[num]);
		}
	}

	public string GetStrDes(string des, CardSkillInfo skill)
	{
		if (des.Contains("{"))
		{
			int startIndex = des.IndexOf("{");
			string text = des.Substring(startIndex, 5);
			string[] array = text.Split("&");
			string replacement = "";
			if (array[0].Replace("{", "") == "0")
			{
				replacement = ((float)Mathf.Abs(skill.m_curInfo.m_triggerChance[int.Parse(array[1].Replace("}", ""))])).ToString();
			}
			else if (array[0].Replace("{", "") == "1")
			{
				replacement = Mathf.Abs((float)skill.m_curInfo.m_effectValue[int.Parse(array[1].Replace("}", ""))] / 100f).ToString("0.0");
			}
			else if (array[0].Replace("{", "") == "2")
			{
				replacement = ((float)Mathf.Abs(skill.m_curInfo.m_effectValue[int.Parse(array[1].Replace("}", ""))])).ToString();
			}
			des = new Regex(text).Replace(des, replacement, 1);
			des = GetStrDes(des, skill);
			return des;
		}
		return des;
	}

	public void OnRefreshSkillItem(CardSkillInfo info)
	{
		go_SkillDesGO.SetActivate(active: true);
		txt_SkillName.SetLocalText(Stringlang.GetStr(info.m_name));
		string strDes = GetStrDes(Stringlang.GetStr(info.m_des), info);
		txt_SkillDes.SetLocalText(string.Format(LocalString.skillitem, info.m_desCondition.ToString(), strDes, info.m_useValue));
		for (int i = 0; i < tf_buffcontent.childCount; i++)
		{
			tf_buffcontent.GetChild(i).name = "RemoveItem";
			tf_buffcontent.GetChild(i).SetActivate(active: false);
		}
		if (info.m_AddBuffList.Count == 0)
		{
			return;
		}
		for (int j = 0; j < info.m_AddBuffList.Count; j++)
		{
			LunDaoCardSkill.cardBuffInfo.TryGetValue(info.m_AddBuffList[j], out var value);
			if (value == null)
			{
				continue;
			}
			GameObject gameObject = null;
			for (int k = 0; k < tf_buffcontent.childCount; k++)
			{
				if (tf_buffcontent.Find(string.Format("RemoveItem", k)) != null)
				{
					gameObject = tf_buffcontent.Find(string.Format("RemoveItem", k)).gameObject;
				}
			}
			if (gameObject == null)
			{
				gameObject = Object.Instantiate(m_buffView.gameObject);
				gameObject.transform.SetParent(tf_buffcontent, worldPositionStays: false);
			}
			gameObject.SetActivate(active: true);
			gameObject.name = "Item(Clone)";
			gameObject.GetComponent<LunDaoBuffView>().OnInit(value);
		}
	}

	public IEnumerator SelectUnitShow(CardSkillInfo skill, List<LunDaoCard> cards)
	{
		switch (skill.m_unitType)
		{
		case CardUnitType.EnemyAll:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num13 = 0; num13 < m_AllNpcCard.Count; num13++)
				{
					if (m_AllNpcCard[num13].SkillValidTarget(skill))
					{
						cards.Add(m_AllNpcCard[num13]);
					}
				}
				break;
			}
			for (int num14 = 0; num14 < m_AllPlayerCard.Count; num14++)
			{
				if (m_AllPlayerCard[num14].SkillValidTarget(skill))
				{
					cards.Add(m_AllPlayerCard[num14]);
				}
			}
			break;
		}
		case CardUnitType.TeamAll:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num10 = 0; num10 < m_AllPlayerCard.Count; num10++)
				{
					if (m_AllPlayerCard[num10].SkillValidTarget(skill))
					{
						cards.Add(m_AllPlayerCard[num10]);
					}
				}
				break;
			}
			for (int num11 = 0; num11 < m_AllNpcCard.Count; num11++)
			{
				if (m_AllNpcCard[num11].SkillValidTarget(skill))
				{
					cards.Add(m_AllNpcCard[num11]);
				}
			}
			break;
		}
		case CardUnitType.EnemySingle:
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Npc)
			{
				List<LunDaoCard> list6 = new List<LunDaoCard>();
				for (int num12 = 0; num12 < m_AllPlayerCard.Count; num12++)
				{
					if (m_AllPlayerCard[num12].SkillValidTarget(skill))
					{
						list6.Add(m_AllPlayerCard[num12]);
					}
				}
				if (list6.Count != 0)
				{
					int index6 = Random.Range(0, list6.Count);
					cards.Add(list6[index6]);
				}
			}
			else
			{
				OnLineShow(skill);
				while (m_SelectShow)
				{
					UpdateLine();
					yield return null;
				}
				if (m_SelectTargetCard != null)
				{
					cards.Add(m_SelectTargetCard);
				}
			}
			break;
		case CardUnitType.TeamSingle:
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Npc)
			{
				List<LunDaoCard> list3 = new List<LunDaoCard>();
				for (int m = 0; m < m_AllNpcCard.Count; m++)
				{
					if (m_AllNpcCard[m].SkillValidTarget(skill))
					{
						list3.Add(m_AllNpcCard[m]);
					}
				}
				if (list3.Count != 0)
				{
					int index3 = Random.Range(0, list3.Count);
					cards.Add(list3[index3]);
				}
			}
			else
			{
				OnLineShow(skill);
				while (m_SelectShow)
				{
					UpdateLine();
					yield return null;
				}
				if (m_SelectTargetCard != null)
				{
					cards.Add(m_SelectTargetCard);
				}
			}
			break;
		case CardUnitType.Self:
			if (skill.m_curInfo.m_Owner.SkillValidTarget(skill))
			{
				cards.Add(skill.m_curInfo.m_Owner);
			}
			break;
		case CardUnitType.EnemyLeft:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int n = 0; n < m_AllNpcCard.Count; n++)
				{
					if (m_AllNpcCard[n].SkillValidTarget(skill))
					{
						cards.Add(m_AllNpcCard[n]);
					}
				}
				break;
			}
			for (int num = 0; num < m_AllPlayerCard.Count; num++)
			{
				if (m_AllPlayerCard[num].SkillValidTarget(skill))
				{
					cards.Add(m_AllPlayerCard[num]);
				}
			}
			break;
		}
		case CardUnitType.EnemyMid:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num8 = 0; num8 < m_AllNpcCard.Count; num8++)
				{
					if (m_AllNpcCard[num8].SkillValidTarget(skill))
					{
						cards.Add(m_AllNpcCard[num8]);
					}
				}
				break;
			}
			for (int num9 = 0; num9 < m_AllPlayerCard.Count; num9++)
			{
				if (m_AllPlayerCard[num9].SkillValidTarget(skill))
				{
					cards.Add(m_AllPlayerCard[num9]);
				}
			}
			break;
		}
		case CardUnitType.EnemyRight:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int k = 0; k < m_AllNpcCard.Count; k++)
				{
					if (m_AllNpcCard[k].SkillValidTarget(skill))
					{
						cards.Add(m_AllNpcCard[k]);
					}
				}
				break;
			}
			for (int l = 0; l < m_AllPlayerCard.Count; l++)
			{
				if (m_AllPlayerCard[l].SkillValidTarget(skill))
				{
					cards.Add(m_AllPlayerCard[l]);
				}
			}
			break;
		}
		case CardUnitType.TeamLeft:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num2 = 0; num2 < m_AllPlayerCard.Count; num2++)
				{
					if (m_AllPlayerCard[num2].SkillValidTarget(skill))
					{
						cards.Add(m_AllPlayerCard[num2]);
					}
				}
				break;
			}
			for (int num3 = 0; num3 < m_AllNpcCard.Count; num3++)
			{
				if (m_AllNpcCard[num3].SkillValidTarget(skill))
				{
					cards.Add(m_AllNpcCard[num3]);
				}
			}
			break;
		}
		case CardUnitType.TeamMid:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num15 = 0; num15 < m_AllPlayerCard.Count; num15++)
				{
					if (m_AllPlayerCard[num15].SkillValidTarget(skill))
					{
						cards.Add(m_AllPlayerCard[num15]);
					}
				}
				break;
			}
			for (int num16 = 0; num16 < m_AllNpcCard.Count; num16++)
			{
				if (m_AllNpcCard[num16].SkillValidTarget(skill))
				{
					cards.Add(m_AllNpcCard[num16]);
				}
			}
			break;
		}
		case CardUnitType.TeamRight:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				for (int num6 = 0; num6 < m_AllPlayerCard.Count; num6++)
				{
					if (m_AllPlayerCard[num6].SkillValidTarget(skill))
					{
						cards.Add(m_AllPlayerCard[num6]);
					}
				}
				break;
			}
			for (int num7 = 0; num7 < m_AllNpcCard.Count; num7++)
			{
				if (m_AllNpcCard[num7].SkillValidTarget(skill))
				{
					cards.Add(m_AllNpcCard[num7]);
				}
			}
			break;
		}
		case CardUnitType.TriggerTarget:
		{
			LunDaoCard baseTriggerTarget = m_battleControl.GetBaseTriggerTarget(skill);
			if (baseTriggerTarget.SkillValidTarget(skill))
			{
				cards.Add(baseTriggerTarget);
			}
			break;
		}
		case CardUnitType.TriggerCaster:
		{
			LunDaoCard baseTriggerCast = m_battleControl.GetBaseTriggerCast(skill);
			if (baseTriggerCast.SkillValidTarget(skill))
			{
				cards.Add(baseTriggerCast);
			}
			break;
		}
		case CardUnitType.BuffCaster:
			if (skill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster.SkillValidTarget(skill))
			{
				cards.Add(skill.m_curInfo.m_BaseSkill.m_curInfo.m_BuffCaster);
			}
			break;
		case CardUnitType.RomEnemy:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				List<LunDaoCard> list4 = new List<LunDaoCard>();
				for (int num4 = 0; num4 < m_AllNpcCard.Count; num4++)
				{
					if (m_AllNpcCard[num4].SkillValidTarget(skill))
					{
						list4.Add(m_AllNpcCard[num4]);
					}
				}
				if (list4.Count != 0)
				{
					int index4 = Random.Range(0, list4.Count);
					cards.Add(list4[index4]);
				}
				break;
			}
			List<LunDaoCard> list5 = new List<LunDaoCard>();
			for (int num5 = 0; num5 < m_AllPlayerCard.Count; num5++)
			{
				if (m_AllPlayerCard[num5].SkillValidTarget(skill))
				{
					list5.Add(m_AllPlayerCard[num5]);
				}
			}
			if (list5.Count != 0)
			{
				int index5 = Random.Range(0, list5.Count);
				cards.Add(list5[index5]);
			}
			break;
		}
		case CardUnitType.RomTeam:
		{
			if (skill.m_curInfo.m_Owner.m_team == CardTeam.Player)
			{
				List<LunDaoCard> list = new List<LunDaoCard>();
				for (int i = 0; i < m_AllPlayerCard.Count; i++)
				{
					if (m_AllPlayerCard[i].SkillValidTarget(skill))
					{
						list.Add(m_AllPlayerCard[i]);
					}
				}
				if (list.Count != 0)
				{
					int index = Random.Range(0, list.Count);
					cards.Add(list[index]);
				}
				break;
			}
			List<LunDaoCard> list2 = new List<LunDaoCard>();
			for (int j = 0; j < m_AllNpcCard.Count; j++)
			{
				if (m_AllNpcCard[j].SkillValidTarget(skill))
				{
					list2.Add(m_AllNpcCard[j]);
				}
			}
			if (list2.Count != 0)
			{
				int index2 = Random.Range(0, list2.Count);
				cards.Add(list2[index2]);
			}
			break;
		}
		}
	}

	public void OnSelected()
	{
		StartCoroutine(m_battleControl.OnCastSkill(m_battleControl.m_selectSkill, null, m_SelectCard));
	}

	public void RefreshValidTarget()
	{
		if (!m_SelectShow)
		{
			for (int i = 0; i < m_AllPlayerCard.Count; i++)
			{
				m_AllPlayerCard[i].SetMaskState(active: false, close: true);
				m_AllPlayerCard[i].img_mask.color = maskColor[0];
			}
			for (int j = 0; j < m_AllNpcCard.Count; j++)
			{
				m_AllNpcCard[j].SetMaskState(active: false, close: true);
				m_AllNpcCard[j].img_mask.color = maskColor[0];
			}
			return;
		}
		int num = 0;
		for (int k = 0; k < m_AllPlayerCard.Count; k++)
		{
			if (m_AllPlayerCard[k].SkillValidTarget(m_LineSkill, mask: true))
			{
				num++;
			}
		}
		for (int l = 0; l < m_AllNpcCard.Count; l++)
		{
			if (m_AllNpcCard[l].SkillValidTarget(m_LineSkill, mask: true))
			{
				num++;
			}
		}
		if (num == 0)
		{
			OnLineClose();
			for (int m = 0; m < m_AllPlayerCard.Count; m++)
			{
				m_AllPlayerCard[m].SetMaskState(active: false, close: true);
				m_AllPlayerCard[m].img_mask.color = maskColor[0];
			}
			for (int n = 0; n < m_AllNpcCard.Count; n++)
			{
				m_AllNpcCard[n].SetMaskState(active: false, close: true);
				m_AllNpcCard[n].img_mask.color = maskColor[0];
			}
		}
	}

	private void OnLineShow(CardSkillInfo skill)
	{
		m_LineSkill = skill;
		m_SelectShow = true;
		uiLineMatching.SetActivate(active: true);
		RefreshValidTarget();
		if (Tools.IsStrAvailable(skill.m_desCondition))
		{
			txt_SelectDes.SetActivate(active: true);
			txt_SelectDes.SetLocalText(skill.m_desCondition);
		}
	}

	public void OnLineClose(LunDaoCard card = null)
	{
		m_SelectTargetCard = card;
		m_SelectShow = false;
		RefreshValidTarget();
		uiLineMatching.SetActivate(active: false);
		txt_SelectDes.SetActivate(active: false);
	}

	public void UpdateLine()
	{
		AppGame.ScreenPointToLocalPointInRectangle(img_GameBG.rectTransform, Input.mousePosition, out var localPoint);
		uiLineMatching.SetEndPoint(localPoint);
		uiLineMatching.LineReset();
	}

	private void SetNpcState(bool chat)
	{
		NpcController npcController = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController;
		if (chat)
		{
			npcController.EnterChat();
		}
		else
		{
			npcController.LeaveChat();
		}
	}

	public override void Close()
	{
		OpenCheckCloseTip();
	}

	public void OnCloseBtnClick()
	{
		SetNpcState(chat: false);
		base.Close();
		WorldManager.Instance.UnFreezeTime();
	}
}
