using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcChatView : Form
{
	private enum LstIndex
	{
		left,
		center,
		right,
		choose,
		leftCinematic,
		rightCinematic,
		top
	}

	public static float timeFlyChange = 2f;

	public Graphic m_Screen;

	public bool isstartanswer;

	public TextMeshProUGUI[] txtName;

	public TextMeshProUGUI[] txtContent;

	public Button showdetailpanel;

	public RawImage[] iconNpc;

	public Image[] portrait;

	public GameObject gbChoose;

	public GameObject gbLeft;

	public GameObject gbRight;

	public GameObject gbCenter;

	public GameObject gbFly_left;

	public GameObject gbFly_right;

	public GameObject gbTop;

	public Image m_YaPing;

	public Image m_LeftIcon;

	public Image m_LeftIcon1;

	public Image m_RightIcon;

	public Image m_RightIcon1;

	public List<RectTransform> m_BanShuHidePart;

	public List<RectTransform> m_ShowHeadIconPart;

	private Vector2 m_LeftIcon1OriginPos;

	private Vector2 m_RightIcon1OriginPos;

	private Vector2 m_LeftIconOriginPos;

	private Vector2 m_RightIconOriginPos;

	private Sprite m_LastTalkLeftIcon;

	private Sprite m_LastTalkRightIcon;

	private bool m_LeftShow;

	private bool m_RightShow;

	private Sequence seq1;

	private Sequence seq2;

	public Button m_ImageClickNext;

	private bool mbTalkCinematicActive;

	private float timerTalkCinematic;

	public TextMeshProUGUI[] txtQuest;

	public long npcid;

	public List<long> unshowdialogs = new List<long>();

	public List<Dialoguelist> unshowdialoglists = new List<Dialoguelist>();

	public Dialoguelist m_lstDlg;

	public Action OnDialogClose;

	private RawImage m_ShowIcon;

	private int m_index;

	public List<Texture2D> manIcon;

	public List<Texture2D> womanIcon;

	public List<Texture2D> BSIcon;

	private NpcController npc;

	[HideInInspector]
	public static bool m_bClickYes;

	public static string m_LastAudio = "";

	private static float timeTop = 3f;

	private bool topFinished;

	private float curTimerTop;

	public static int answerSelectedID = -1;

	public UIItemGrid answerGrid;

	private List<UIItemData> answerItemData = new List<UIItemData>();

	[Header("Npc Interacts")]
	public InteractOnChat npcInteract;

	[HideInInspector]
	public bool useNpcName;

	[HideInInspector]
	public long targetNpcId;

	[HideInInspector]
	public long targetItemPropId;

	[HideInInspector]
	public int targetItemCount;

	[HideInInspector]
	public bool nextDialogNotSetNpcId;

	[HideInInspector]
	public bool FiniseNotClose;

	[HideInInspector]
	public bool NotShowLeft;

	[HideInInspector]
	public bool NotHideAnim;

	[HideInInspector]
	public Action FiniseNotCloseAction;

	[HideInInspector]
	public bool notCloseHideBg = true;

	private Dictionary<string, string> m_CustomReplaceParam = new Dictionary<string, string>();

	private bool m_NpcEnterChated;

	public bool m_IsJuQing;

	public bool m_IsLeaveChat = true;

	public int m_FromScriptNpc;

	public RectTransform blackMask;

	public TextMeshProUGUI txt_EmojiLeft;

	public TextMeshProUGUI txt_EmojiRight;

	public GameObject go_EmojiLeft;

	public GameObject go_EmojiRight;

	private bool m_pressed;

	private float timer;

	private UnitHead lastUnitHead;

	private bool stopAllLastAudioWhenQuckChat;

	public static float npcChatViewCloseTime = 0f;

	public static bool isDialogueClosed = true;

	private Coroutine isDialogueClosed_coroutine;

	private Action npcTalkAction;

	public static void ClearStaticData()
	{
		timeFlyChange = 2f;
		m_bClickYes = false;
		m_LastAudio = "";
		timeTop = 3f;
		answerSelectedID = -1;
		isDialogueClosed = true;
	}

	public void OnDestroy()
	{
		Debug.Log("NpcChatView OnDestroy");
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Chat);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void Awake()
	{
		base.Awake();
		GetComponent<Canvas>().sortingOrder = 500;
		m_LastTalkLeftIcon = null;
		m_LastTalkRightIcon = null;
		m_LeftIcon1.sprite = null;
		m_RightIcon1.sprite = null;
		m_LeftIcon1OriginPos = m_LeftIcon1.rectTransform.anchoredPosition;
		m_RightIcon1OriginPos = m_RightIcon1.rectTransform.anchoredPosition;
		m_LeftIconOriginPos = m_LeftIcon.rectTransform.anchoredPosition;
		m_RightIconOriginPos = m_RightIcon.rectTransform.anchoredPosition;
		if (AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet orAddComponent = m_ImageClickNext.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseDown = delegate
			{
				m_pressed = true;
			};
			orAddComponent.On_MouseUp = delegate
			{
				m_pressed = false;
			};
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPC_CHAT;
	}

	protected override void OnOpen()
	{
		m_bClickYes = false;
		m_index = 0;
		m_lstDlg = null;
		mbTalkCinematicActive = false;
		timerTalkCinematic = 0f;
		curTimerTop = 0f;
		ResetAnswerData();
		FiniseNotClose = false;
		base.OnOpen();
		MPEventManager.Instance.AddNewEvent(MPETypes.ON_NPCCHATVIEW_OPEN);
		isDialogueClosed = false;
		blackMask.SetActivate(active: false);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.NpcChatShowEmoji)
		{
			string str = args.Params[0].ToString();
			RefreshEmoji(str);
		}
		return true;
	}

	private void RefreshEmoji(string str)
	{
		if (m_lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
		{
			go_EmojiLeft.SetActivate(active: true);
			txt_EmojiLeft.SetLocalText(str);
		}
		else if (m_lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkRight)
		{
			go_EmojiRight.SetActivate(active: true);
			txt_EmojiRight.SetLocalText(str);
		}
	}

	public void ShowOrHideBlackMask(bool res)
	{
		blackMask.SetActivate(res);
	}

	private int GetNameAndModuleId(Dialoguelist dlg, ref string _nameStr, ref int _moduleId)
	{
		int result = 0;
		switch (dlg.nameid)
		{
		case -1L:
		{
			NpcController npcController = WorldManager.Instance.GetNpc(dlg.npcId);
			if (npcController != null)
			{
				_nameStr = npcController.m_Entity.GetNpcName();
			}
			break;
		}
		case 0L:
		case 1L:
			_nameStr = WorldManager.Instance.m_PlayerEntity.m_name;
			_moduleId = 0;
			break;
		}
		return result;
	}

	protected override void OnReset()
	{
		if (!AppGame.Instance.showHeadIcon)
		{
			foreach (RectTransform item in m_ShowHeadIconPart)
			{
				item.GetOrAddComponent<CanvasGroup>().alpha = 0f;
			}
		}
		if (lastUnitHead != null)
		{
			lastUnitHead.ShowTask(show: false);
			lastUnitHead = null;
		}
		if (m_lstDlg == null)
		{
			return;
		}
		go_EmojiLeft.SetActivate(active: false);
		go_EmojiRight.SetActivate(active: false);
		gbChoose.SetActive(value: false);
		gbLeft.SetActive(value: false);
		gbRight.SetActive(value: false);
		gbCenter.SetActive(value: false);
		gbFly_left.SetActive(value: false);
		gbFly_right.SetActive(value: false);
		gbTop.SetActive(value: false);
		m_YaPing.SetActivate(active: false);
		if (!m_LeftShow)
		{
			m_LeftIcon.SetActivate(active: false);
		}
		if (!m_RightShow)
		{
			m_RightIcon.SetActivate(active: false);
		}
		Dialoguelist lstDlg = m_lstDlg;
		byte chattype = lstDlg.chattype;
		if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
		{
			lastUnitHead = WorldManager.Instance.m_PlayerEntity.m_UnitController.m_UnitHead;
		}
		else if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkRight && npcid > 0)
		{
			NpcController npcController = WorldManager.Instance.GetNpc(npcid);
			if (npcController != null)
			{
				lastUnitHead = npcController.m_UnitHead;
			}
		}
		switch (chattype)
		{
		case 1:
		{
			gbCenter.SetActive(value: true);
			string _nameStr4 = DataManager.GetStringLangById(lstDlg.nameid);
			int _moduleId4 = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].modelid;
			int nameAndModuleId3 = GetNameAndModuleId(lstDlg, ref _nameStr4, ref _moduleId4);
			txtName[1].SetLocalText(DataManager.EmojiSet(_nameStr4));
			txtContent[1].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
			Tools.ExtAddComp<TypeWriterEffect>(txtContent[1].gameObject).StartEffect(_fromChat: true);
			StartAudio(nameAndModuleId3);
			RTTManager.Instance.DrawImage(this, iconNpc[1], _moduleId4);
			break;
		}
		case 6:
		{
			gbRight.SetActive(value: true);
			iconNpc[2].gameObject.SetActive(value: false);
			txtName[2].gameObject.transform.parent.gameObject.SetActive(value: false);
			string _nameStr7 = DataManager.GetStringLangById(lstDlg.nameid);
			int _moduleId7 = lstDlg.moduleId;
			int nameAndModuleId6 = GetNameAndModuleId(lstDlg, ref _nameStr7, ref _moduleId7);
			txtName[2].SetLocalText(DataManager.EmojiSet(_nameStr7));
			txtContent[2].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
			Tools.ExtAddComp<TypeWriterEffect>(txtContent[2].gameObject).StartEffect(_fromChat: true);
			StartAudio(nameAndModuleId6);
			break;
		}
		case 3:
			if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
			{
				gbFly_left.SetActive(value: true);
				string _nameStr5 = DataManager.GetStringLangById(lstDlg.nameid);
				int _moduleId5 = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].modelid;
				int nameAndModuleId4 = GetNameAndModuleId(lstDlg, ref _nameStr5, ref _moduleId5);
				txtName[4].SetLocalText(DataManager.EmojiSet(_nameStr5));
				txtContent[4].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
				Tools.ExtAddComp<TypeWriterEffect>(txtContent[4].gameObject).StartEffect(_fromChat: true);
				StartAudio(nameAndModuleId4);
				RTTManager.Instance.DrawImage(this, iconNpc[4], _moduleId5);
				TypeWriterEffect component = txtContent[4].gameObject.GetComponent<TypeWriterEffect>();
				component._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Combine(component._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(StartTalkCinematic));
			}
			else if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkRight)
			{
				gbFly_right.SetActive(value: true);
				string _nameStr6 = DataManager.GetStringLangById(lstDlg.nameid);
				int _moduleId6 = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].modelid;
				int nameAndModuleId5 = GetNameAndModuleId(lstDlg, ref _nameStr6, ref _moduleId6);
				txtName[5].SetLocalText(DataManager.EmojiSet(_nameStr6));
				txtContent[5].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
				Tools.ExtAddComp<TypeWriterEffect>(txtContent[5].gameObject).StartEffect(_fromChat: true);
				StartAudio(nameAndModuleId5);
				RTTManager.Instance.DrawImage(this, iconNpc[5], _moduleId6);
				TypeWriterEffect component2 = txtContent[5].gameObject.GetComponent<TypeWriterEffect>();
				component2._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Combine(component2._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(StartTalkCinematic));
			}
			else
			{
				DebugManager.ExDebugLog("This is not the right config.");
			}
			break;
		case 0:
			m_YaPing.SetActivate(active: true);
			if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
			{
				gbLeft.SetActive(value: true);
				npcInteract.gameObject.SetActive(value: false);
				m_LeftIcon1.SetActivate(active: false);
				lastUnitHead?.ShowTask(show: true);
				int chatlangid = lstDlg.chatlangid1;
				if (lstDlg.chatlangid == 0L && chatlangid != 0)
				{
					txtName[0].transform.parent.gameObject.SetActive(value: true);
					txtName[0].SetActivate(active: false);
					txtName[0].transform.parent.FindChildCustom<Image>("namebk").SetActivate(active: false);
					string stringLangById = DataManager.GetStringLangById(lstDlg.nameid);
					txtName[0].SetLocalText(DataManager.EmojiSet(stringLangById));
					txtContent[0].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, chatlangid)));
					Tools.ExtAddComp<TypeWriterEffect>(txtContent[0].gameObject).StartEffect(_fromChat: true);
					StartAudio();
					if (m_LeftShow)
					{
						m_LeftShow = false;
						m_LeftIcon.GetOrAddComponent<CanvasGroup>().alpha = 1f;
						m_LeftIcon.rectTransform.anchoredPosition = m_LeftIconOriginPos;
						m_LeftIcon.SetActivate(active: false);
						seq1 = null;
					}
					if (m_RightShow)
					{
						m_RightShow = false;
						m_LeftIcon1.GetOrAddComponent<CanvasGroup>().alpha = 1f;
						m_LeftIcon1.rectTransform.anchoredPosition = m_LeftIcon1OriginPos;
						m_LeftIcon1.SetActivate(active: false);
						seq2 = null;
					}
				}
				else
				{
					txtName[0].transform.parent.gameObject.SetActive(value: true);
					txtName[0].transform.parent.FindChildCustom<Image>("namebk").SetActivate(active: true);
					txtName[0].SetActivate(active: true);
					iconNpc[0].SetActivate(active: true);
					string _nameStr2 = DataManager.ParseString(null, lstDlg.nameid);
					if (npcid > 0 && useNpcName)
					{
						NpcPrototype infoById = NpcPrototype.GetInfoById(npcid, mbShowLog: false);
						if (infoById != null)
						{
							NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
							_nameStr2 = DataManager.ParseString(null, infoById.nameId);
							if (npcPrototypeBase != null)
							{
								portrait[1].sprite = GetIconSpriteNew(lstDlg, npcPrototypeBase.headicon.ToString());
								m_LeftIcon1.sprite = portrait[1].sprite;
								m_LeftIcon1.SetActivate(active: true);
							}
						}
						else if (WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity)
						{
							_nameStr2 = npcEntity.GetNpcName();
							if (npcEntity.m_NpcPrototypeBase != null)
							{
								portrait[1].sprite = GetIconSpriteNew(lstDlg, npcEntity.GetHeadIcon().ToString());
								m_LeftIcon1.sprite = portrait[1].sprite;
								m_LeftIcon1.SetActivate(active: true);
							}
						}
					}
					NpcPrototypeBase npcPrototypeBase2 = NpcPrototypeBase.GetNpcPrototypeBase(lstDlg.moduleId);
					if (npcPrototypeBase2 != null)
					{
						int _moduleId2 = npcPrototypeBase2.modelid;
						int nameAndModuleId = GetNameAndModuleId(lstDlg, ref _nameStr2, ref _moduleId2);
						StartAudio(nameAndModuleId);
					}
					else if (npcid > 0)
					{
						NpcPrototype infoById2 = NpcPrototype.GetInfoById(npcid, mbShowLog: false);
						if (infoById2 != null)
						{
							NpcPrototypeBase npcPrototypeBase3 = NpcPrototypeBase.GetNpcPrototypeBase(infoById2.baseId);
							_nameStr2 = DataManager.ParseString(null, infoById2.nameId);
							if (npcPrototypeBase3 != null)
							{
								portrait[1].sprite = GetIconSpriteNew(lstDlg, npcPrototypeBase3.headicon.ToString());
								m_LeftIcon1.sprite = portrait[1].sprite;
								m_LeftIcon1.SetActivate(active: true);
							}
						}
						else if (WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity2)
						{
							_nameStr2 = npcEntity2.GetNpcName();
							if (npcEntity2.m_NpcPrototypeBase != null)
							{
								portrait[1].sprite = GetIconSpriteNew(lstDlg, npcEntity2.GetHeadIcon().ToString());
								m_LeftIcon1.sprite = portrait[1].sprite;
								m_LeftIcon1.SetActivate(active: true);
							}
						}
					}
					txtName[0].SetLocalText(DataManager.EmojiSet(WorldManager.Instance.m_PlayerEntity.m_name));
					string text = DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid));
					string chatString = lstDlg.chatString;
					if (Tools.IsStrAvailable(chatString))
					{
						text = DataManager.EmojiSet(DataManager.ParseString(null, DataManager.GetOrigStringLangByStr(chatString)));
					}
					if (m_lstDlg.m_OwnedPlayerItem != null && m_lstDlg.m_OwnedPlayerItem.TryGetTarget(out var target))
					{
						NpcPrototype infoById3 = NpcPrototype.GetInfoById(target.m_ChuShiRandomNpcId, mbShowLog: false);
						if (infoById3 != null)
						{
							string newValue = Stringlang.GetStr(infoById3.nameId) + "(" + (int)infoById3.x + "," + (int)infoById3.z + ")";
							text = text.Replace("{X}", newValue);
						}
					}
					txtContent[0].SetLocalText(text);
					if (!Tools.IsStrAvailable(txtContent[2].text))
					{
						DebugManager.ExDebugLogErrorFormat("{dlg.chatlangid}对应的stringlang未空字符串", lstDlg.chatlangid);
					}
					Tools.ExtAddComp<TypeWriterEffect>(txtContent[0].gameObject).StartEffect(_fromChat: true);
					m_LeftIcon1.SetActivate(m_RightShow);
					if (m_LastTalkRightIcon != null && m_RightShow)
					{
						m_LeftIcon1.SetActivate(active: true);
						m_LeftIcon1.sprite = m_LastTalkRightIcon;
					}
					m_LeftIcon.SetActivate(active: true);
					portrait[0].sprite = GetIconSpriteNew(lstDlg, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
					if ((m_LastTalkLeftIcon != null && m_LastTalkLeftIcon != portrait[0].sprite) || !m_LeftShow)
					{
						m_LeftShow = true;
						CanvasGroup orAddComponent = m_LeftIcon.GetOrAddComponent<CanvasGroup>();
						orAddComponent.alpha = 0f;
						m_LeftIcon.rectTransform.anchoredPosition = m_LeftIconOriginPos + new Vector2(-100f, 0f);
						seq1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(orAddComponent.DOFade(1f, 0.5f))
							.Join(m_LeftIcon.rectTransform.DOAnchorPosX(m_LeftIconOriginPos.x, 0.5f))
							.OnComplete(delegate
							{
								seq1 = null;
							});
					}
					m_LastTalkLeftIcon = portrait[0].sprite;
				}
				if (NotShowLeft)
				{
					m_LeftIcon.SetActivate(active: false);
				}
				MPEventArgs e = new MPEventArgs(MPETypes.ON_DO_NEXT_CHAT);
				e.Params.Add(this);
				e.Params.Add(lstDlg);
				MPEventManager.Instance.AddNewEvent(e);
			}
			else if (lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkRight)
			{
				gbRight.SetActive(value: true);
				iconNpc[2].gameObject.SetActive(value: true);
				txtName[2].gameObject.transform.parent.gameObject.SetActive(value: true);
				m_RightIcon1.SetActivate(active: false);
				lastUnitHead?.ShowTask(show: true);
				string _nameStr3;
				if (npcid > 0)
				{
					_nameStr3 = ((lstDlg.nameid == 0L) ? (WorldManager.Instance.GetEntity(npcid, mbFromUI: true) as NpcEntity).GetNpcName() : DataManager.GetStringLangById(lstDlg.nameid));
				}
				else
				{
					_nameStr3 = DataManager.ParseString(null, lstDlg.nameid);
					if (lstDlg.npcId != 0L && WorldManager.Instance.GetEntity(lstDlg.npcId) is NpcEntity npcEntity3)
					{
						_nameStr3 = npcEntity3.GetNpcName();
					}
				}
				portrait[1].sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, "default");
				if (portrait[1].sprite == null && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("chatportrait get icon default null");
				}
				if (lstDlg.moduleId != 0 && NpcPrototypeBase.mTemplateList.ContainsKey(lstDlg.moduleId))
				{
					_ = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].modelid;
					int _moduleId3 = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].id;
					int nameAndModuleId2 = GetNameAndModuleId(lstDlg, ref _nameStr3, ref _moduleId3);
					portrait[1].sprite = GetIconSpriteNew(lstDlg, NpcPrototypeBase.mTemplateList[lstDlg.moduleId].headicon.ToString());
					StartAudio(nameAndModuleId2);
				}
				else if (npcid > 0)
				{
					NpcPrototype infoById4 = NpcPrototype.GetInfoById(npcid, mbShowLog: false);
					if (infoById4 != null)
					{
						NpcPrototypeBase npcPrototypeBase4 = NpcPrototypeBase.GetNpcPrototypeBase(infoById4.baseId);
						_nameStr3 = DataManager.ParseString(null, infoById4.nameId);
						if (npcPrototypeBase4 != null)
						{
							portrait[1].sprite = GetIconSpriteNew(lstDlg, npcPrototypeBase4.headicon.ToString());
						}
					}
					else if (WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity4)
					{
						_nameStr3 = npcEntity4.GetNpcName();
						if (npcEntity4.m_NpcPrototypeBase != null)
						{
							portrait[1].sprite = GetIconSpriteNew(lstDlg, npcEntity4.GetHeadIcon().ToString());
						}
					}
				}
				if (npcid > 0 && useNpcName)
				{
					NpcPrototype infoById5 = NpcPrototype.GetInfoById(npcid, mbShowLog: false);
					if (infoById5 != null)
					{
						NpcPrototypeBase npcPrototypeBase5 = NpcPrototypeBase.GetNpcPrototypeBase(infoById5.baseId);
						_nameStr3 = DataManager.ParseString(null, infoById5.nameId);
						if (npcPrototypeBase5 != null)
						{
							portrait[1].sprite = GetIconSpriteNew(lstDlg, npcPrototypeBase5.headicon.ToString());
						}
					}
					else if (WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity5)
					{
						_nameStr3 = npcEntity5.GetNpcName();
						if (npcEntity5.m_NpcPrototypeBase != null)
						{
							portrait[1].sprite = GetIconSpriteNew(lstDlg, npcEntity5.GetHeadIcon().ToString());
						}
					}
				}
				txtName[2].SetLocalText(DataManager.EmojiSet(_nameStr3));
				txtContent[2].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
				string chatString2 = lstDlg.chatString;
				if (Tools.IsStrAvailable(chatString2))
				{
					txtContent[2].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, DataManager.GetOrigStringLangByStr(chatString2))));
				}
				if (!Tools.IsStrAvailable(txtContent[2].text))
				{
					DebugManager.ExDebugLogErrorFormat("dlg.chatlangid:{0}对应的stringlang未空字符串", lstDlg.chatlangid);
				}
				Tools.ExtAddComp<TypeWriterEffect>(txtContent[2].gameObject).StartEffect(_fromChat: true);
				if (npcid > 0 && (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Revenge)
				{
					string renvengeStr = Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.GetRenvengeStr(npcid);
					if (Tools.IsStrAvailable(renvengeStr))
					{
						ModifyRightTextDirectly(renvengeStr);
					}
				}
				m_RightIcon1.SetActivate(m_LeftShow && m_RightIcon1.sprite != null);
				portrait[0].sprite = GetIconSpriteNew(lstDlg, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
				if (m_LastTalkLeftIcon != null && m_LeftShow)
				{
					m_RightIcon1.sprite = m_LastTalkLeftIcon;
					m_RightIcon1.SetActivate(active: true);
				}
				if (FiniseNotClose)
				{
					m_LeftShow = true;
					if (m_LastTalkLeftIcon != null)
					{
						m_RightIcon1.sprite = m_LastTalkLeftIcon;
					}
					else if (NpcPrototypeBase.mTemplateList.ContainsKey(0))
					{
						m_RightIcon1.sprite = GetIconSpriteNew(lstDlg, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
					}
					portrait[0].sprite = GetIconSpriteNew(lstDlg, PlayerController.Instance.m_PlayerEntity.modelClothesId.ToString());
					m_RightIcon1.SetActivate(m_RightIcon1.sprite != null);
					CanvasGroup orAddComponent2 = m_RightIcon1.GetOrAddComponent<CanvasGroup>();
					orAddComponent2.alpha = 0f;
					m_RightIcon1.rectTransform.anchoredPosition = m_RightIcon1OriginPos + new Vector2(-100f, 0f);
					seq1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(orAddComponent2.DOFade(1f, 0.5f))
						.Join(m_RightIcon1.rectTransform.DOAnchorPosX(m_RightIcon1OriginPos.x, 0.5f))
						.OnComplete(delegate
						{
							seq1 = null;
						});
				}
				m_RightIcon.SetActivate(active: true);
				if ((m_LastTalkRightIcon != null && m_LastTalkRightIcon != portrait[1].sprite) || !m_RightShow)
				{
					m_RightShow = true;
					CanvasGroup orAddComponent3 = m_RightIcon.GetOrAddComponent<CanvasGroup>();
					orAddComponent3.alpha = 0f;
					m_RightIcon.rectTransform.anchoredPosition = m_RightIconOriginPos + new Vector2(100f, 0f);
					seq1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(orAddComponent3.DOFade(1f, 0.5f))
						.Join(m_RightIcon.rectTransform.DOAnchorPosX(m_RightIconOriginPos.x, 0.5f))
						.OnComplete(delegate
						{
							seq1 = null;
						});
				}
				m_LastTalkRightIcon = portrait[1].sprite;
				if (NotShowLeft)
				{
					m_RightIcon1.SetActivate(active: false);
				}
				MPEventArgs e2 = new MPEventArgs(MPETypes.ON_DO_NEXT_CHAT);
				e2.Params.Add(this);
				e2.Params.Add(lstDlg);
				MPEventManager.Instance.AddNewEvent(e2);
			}
			if (m_lstDlg != null && m_lstDlg.id > 0 && !WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(m_lstDlg.id))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(m_lstDlg.id);
			}
			break;
		case 2:
		{
			gbChoose.SetActive(value: true);
			string _nameStr = DataManager.GetStringLangById(lstDlg.nameid);
			int _moduleId = NpcPrototypeBase.mTemplateList[lstDlg.moduleId].id;
			GetNameAndModuleId(lstDlg, ref _nameStr, ref _moduleId);
			txtName[3].SetLocalText(DataManager.EmojiSet(_nameStr));
			txtContent[3].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
			RTTManager.Instance.DrawImage(this, iconNpc[3], _moduleId);
			break;
		}
		case 7:
		{
			gbTop.SetActive(value: true);
			npcInteract.gameObject.SetActive(value: false);
			txtContent[6].SetLocalText(DataManager.EmojiSet(DataManager.ParseString(null, lstDlg.chatlangid)));
			topFinished = false;
			TypeWriterEffect typeWriterEffect = Tools.ExtAddComp<TypeWriterEffect>(txtContent[6].gameObject);
			typeWriterEffect.StartEffect(_fromChat: true);
			typeWriterEffect._OnFinishEvent = delegate
			{
				topFinished = true;
			};
			break;
		}
		}
		if (lstDlg != null)
		{
			if (lstDlg.chatlangid > 0 && !WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Contains(lstDlg.chatlangid))
			{
				WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Add(lstDlg.chatlangid);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_HasXianLiaoGuoStringLangId);
			}
			int chatlangid2 = lstDlg.chatlangid1;
			if (chatlangid2 > 0 && !WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Contains(chatlangid2))
			{
				WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Add(chatlangid2);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_HasXianLiaoGuoStringLangId);
			}
			if (chatlangid2 > 0 || lstDlg.chatlangid > 0)
			{
				if (lstDlg.npcId != 0L)
				{
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat2, lstDlg.npcId);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat2, lstDlg.npcId, NewConditionType.AutoChat2);
				}
				if (npcid != 0L)
				{
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat2, npcid);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat2, npcid, NewConditionType.AutoChat2);
				}
				if (lstDlg.chatlangid > 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat, lstDlg.chatlangid);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat, lstDlg.chatlangid, NewConditionType.AutoChat);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat2, lstDlg.chatlangid, NewConditionType.AutoChat2);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat2, lstDlg.chatlangid);
				}
				if (chatlangid2 > 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat, chatlangid2);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat, chatlangid2, NewConditionType.AutoChat);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.AutoChat2, chatlangid2, NewConditionType.AutoChat2);
					WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.AutoChat2, chatlangid2);
				}
				YingDaoPrototype.CheckYingDaoView();
			}
		}
		m_LeftIcon1.SetNativeSize();
		if (m_LeftIcon1.sprite == null && m_LeftIcon1.gameObject.activeInHierarchy)
		{
			m_LeftIcon1.SetActivate(active: false);
		}
		m_LeftIcon.SetNativeSize();
		m_RightIcon.SetNativeSize();
		m_RightIcon1.SetNativeSize();
	}

	public override bool ProcessEscKey()
	{
		if (AppGame.Instance.DisableEscOnChat)
		{
			return true;
		}
		OnClickNext();
		return true;
	}

	protected override void Update()
	{
		base.Update();
		if (mbTalkCinematicActive)
		{
			timerTalkCinematic += Time.deltaTime;
			if (timerTalkCinematic >= timeFlyChange)
			{
				mbTalkCinematicActive = false;
				timerTalkCinematic = 0f;
				if (m_lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
				{
					TypeWriterEffect component = txtContent[4].gameObject.GetComponent<TypeWriterEffect>();
					component._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Remove(component._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(StartTalkCinematic));
				}
				else if (m_lstDlg.chatsubtype == Dialoguelist.ChatSubType.talkRight)
				{
					TypeWriterEffect component2 = txtContent[5].gameObject.GetComponent<TypeWriterEffect>();
					component2._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Remove(component2._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(StartTalkCinematic));
				}
				OnClickNext();
			}
		}
		if (m_lstDlg != null && m_lstDlg.chattype == 7 && topFinished)
		{
			curTimerTop += Time.deltaTime;
			if (curTimerTop >= timeTop)
			{
				curTimerTop = 0f;
				OnClickClose();
			}
		}
		if (!GameSaving.Instance.pressToSkipChat)
		{
			return;
		}
		if (m_pressed)
		{
			timer += Time.deltaTime;
			if (timer >= 0.3f)
			{
				try
				{
					stopAllLastAudioWhenQuckChat = true;
					OnClickNext();
				}
				catch (Exception)
				{
				}
				finally
				{
					stopAllLastAudioWhenQuckChat = false;
				}
			}
		}
		else
		{
			timer = 0f;
		}
		if (!Input.GetKey(KeyCode.Space) || !AppGame.Instance.m_QuickChat)
		{
			return;
		}
		try
		{
			stopAllLastAudioWhenQuckChat = true;
			OnClickNext();
		}
		catch (Exception)
		{
		}
		finally
		{
			stopAllLastAudioWhenQuckChat = false;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		MPEventManager.Instance.AddNewEvent(MPETypes.ON_NPCCHATVIEW_CLOSE);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		m_IsJuQing = false;
		PlayerController.Instance.RemoveScriptFlag(PlayerController.PlayerActionFlag.NPC_CHAT);
		PlayerController.Instance.CheckFlag();
		Image[] array = portrait;
		foreach (Image image in array)
		{
			if (image.sprite != null)
			{
				Resources.UnloadAsset(image.sprite);
				image.sprite = null;
			}
		}
	}

	public void OnClickClose(bool isFinishNotClose = false)
	{
		if (FiniseNotClose && !isFinishNotClose)
		{
			return;
		}
		if (npcTalkAction != null)
		{
			npcTalkAction();
			npcTalkAction = null;
		}
		lastUnitHead?.ShowTask(show: false);
		SetContentHide(hide: false);
		npcChatViewCloseTime = Time.time;
		WorldManager.Instance.ShowMapAndTouch(mbShow: true);
		StopAudio();
		m_bClickYes = false;
		if (!Form.SafeClose(FormType.FORM_TYPE_NPC_CHAT))
		{
			Close();
		}
		if (m_lstDlg != null && m_lstDlg.chattype == 2 && Dialoguelist.GetQuestTrigerByIndex(m_lstDlg, 1) != 0)
		{
			AutomatScriptManager.Instance.ExeScript(Dialoguelist.GetQuestTrigerByIndex(m_lstDlg, 1), null, AutomatScript.ScriptType.ST_DIALOG);
		}
		if (m_FromScriptNpc != 0)
		{
			NpcController npcController = WorldManager.Instance.GetNpc(m_FromScriptNpc);
			m_FromScriptNpc = 0;
			if (npcController != null)
			{
				npcController.LeaveChat();
			}
		}
		try
		{
			if (Singleton<NpcInteractionSystem>.Instance != null && Singleton<NpcInteractionSystem>.Instance.InteractNPC != null && InteractOther.Instance != null && InteractOther.Instance.iNTERACTTYPE != NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO)
			{
				Singleton<NpcInteractionSystem>.Instance?.InteractNPC?.LeaveChat();
			}
			if (Singleton<NpcInteractionSystem>.Instance != null && Singleton<NpcInteractionSystem>.Instance.InteractNPC != null && InteractOther.Instance == null)
			{
				Singleton<NpcInteractionSystem>.Instance?.InteractNPC?.LeaveChat();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		if (m_NpcEnterChated && m_IsLeaveChat)
		{
			m_NpcEnterChated = false;
			if (npcid > 0)
			{
				NpcController npcController2 = WorldManager.Instance.GetNpc(npcid);
				if (npcController2 != null)
				{
					npcController2.LeaveChat();
				}
			}
			if (npc != null)
			{
				npc.LeaveChat();
			}
		}
		ShowAnswer(show: false);
		if (isDialogueClosed_coroutine != null)
		{
			AppGame.Instance.StopCoroutine(isDialogueClosed_coroutine);
			isDialogueClosed_coroutine = null;
		}
		if (m_lstDlg != null)
		{
			Dialoguelist.IsVirtualDialogue(m_lstDlg.id);
		}
		isDialogueClosed = true;
		if (OnDialogClose != null)
		{
			OnDialogClose();
			OnDialogClose = null;
		}
		WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnAutoChatFinished();
	}

	private IEnumerator WaitSetDialogueFinishAction()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return null;
		}
		isDialogueClosed = true;
		isDialogueClosed_coroutine = null;
	}

	public void ShowTargetNpcTalk(long dialogId, NpcEntity npcEntity)
	{
		npcid = npcEntity.m_NpcPrototype.id;
		ShowTargetNpcTalk(dialogId, npcEntity.m_NpcPrototype.nameId, npcEntity.m_NpcPrototypeBase.modelid);
	}

	public void ShowTargetNpcTalk(long dialogId, long nameId, int moudleid)
	{
		Dialoguelist.ClearDynamicItem();
		int num = 1;
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.id = num;
		dialoguelist.chatlangid = dialogId;
		dialoguelist.nameid = nameId;
		dialoguelist.moduleId = moudleid;
		dialoguelist.nextid = 0L;
		Dialoguelist.mTemplateList.Add(num, dialoguelist);
		ShowNpcTalk(1L, 0L);
	}

	public void ShowRandomDialogue(List<Dialoguelist> dialogues, long npcid = 0L, bool showInteract = false)
	{
		PreLoadRandomTalk(dialogues);
		ShowNpcTalk(dialogues[0].id, npcid, showInteract);
	}

	public void ShowNpcTalk(long dialogId, long npcid = 0L, bool showInteract = false, bool useNpcName = false, bool isJuQing = false, bool isLeaveChat = true, Action m_npcTalkAction = null)
	{
		npcTalkAction = m_npcTalkAction;
		m_IsJuQing = isJuQing;
		m_IsLeaveChat = isLeaveChat;
		if (nextDialogNotSetNpcId)
		{
			nextDialogNotSetNpcId = false;
		}
		else
		{
			this.npcid = npcid;
			this.useNpcName = useNpcName;
		}
		PlayerController.Instance.SetScriptFlag(PlayerController.PlayerActionFlag.NPC_CHAT);
		PlayerController.Instance.m_AllowPlayerAction = false;
		PlayerController.Instance.FinishMove();
		if (m_lstDlg != null)
		{
			unshowdialogs.Add(dialogId);
			return;
		}
		if (dialogId < 100 && Dialoguelist.mTemplateList.ContainsKey(dialogId))
		{
			long chatlangid = Dialoguelist.mTemplateList[dialogId].chatlangid;
			if (chatlangid > 0 && !WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(chatlangid))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(chatlangid);
			}
		}
		else if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(dialogId))
		{
			WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(dialogId);
		}
		if (DragButton.Instance != null)
		{
			DragButton.Instance.Reset();
		}
		npcInteract.gameObject.SetActive(showInteract);
		if (showInteract)
		{
			NpcController npcController = WorldManager.Instance.GetUnit(this.npcid) as NpcController;
			NpcPrototype npcPrototype = npcController.m_Entity.m_NpcPrototype;
			NpcPrototype.NPC_SUB_TYPE npcSubType = npcPrototype.NpcSubType;
			if (npcPrototype != null && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_NPC && !npcController.m_Entity.IsRandomNpc() && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
			{
				_ = 300;
			}
		}
		Dialoguelist infoById = Dialoguelist.GetInfoById(dialogId);
		if (infoById != null)
		{
			ShowNpcTalk(infoById);
		}
		else
		{
			DebugManager.ExDebugLogError("Dialoguelist Not exist " + dialogId);
		}
		if (npcid != 0L)
		{
			showdetailpanel.gameObject.SetActive(value: false);
		}
		else
		{
			showdetailpanel.gameObject.SetActive(value: false);
		}
		if (this.npcid > 0)
		{
			NpcController npcController2 = WorldManager.Instance.GetNpc(this.npcid);
			if (npcController2 != null)
			{
				m_NpcEnterChated = true;
				npcController2.EnterChat();
			}
		}
		if (npc != null)
		{
			m_NpcEnterChated = true;
			npc.EnterChat();
		}
	}

	public void ShowNpcTalk(Dialoguelist _lstDlg)
	{
		if (_lstDlg != null)
		{
			if (npcid == 0L)
			{
				npcid = _lstDlg.npcId;
			}
			WorldManager.Instance.ShowMapAndTouch(mbShow: false);
			m_lstDlg = _lstDlg;
			m_index = 0;
			Dirty(isRightNow: true);
		}
	}

	public void ShowNpcTalkDialoguelists(List<Dialoguelist> list, long npcId = 0L, bool useNpcName = false)
	{
		if (list == null || list.Count <= 0)
		{
			OnClickClose();
			return;
		}
		List<Dialoguelist> list2 = new List<Dialoguelist>();
		list2.AddRange(list);
		npcid = npcId;
		this.useNpcName = useNpcName;
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		m_lstDlg = list2.First();
		list2.RemoveAt(0);
		unshowdialoglists = list2;
		m_index = 0;
		Dirty(isRightNow: true);
	}

	public void OnClickNext()
	{
		if (seq1 != null || seq2 != null)
		{
			return;
		}
		if (m_lstDlg == null)
		{
			if (unshowdialogs.Count < 1)
			{
				OnClickClose();
				return;
			}
			m_lstDlg = Dialoguelist.GetInfoById(unshowdialogs[0]);
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(unshowdialogs[0]))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(unshowdialogs[0]);
			}
			ShowNpcTalk(m_lstDlg);
			unshowdialogs.RemoveAt(0);
		}
		int chattype = m_lstDlg.chattype;
		if (chattype == 7 || chattype == 2)
		{
			return;
		}
		TypeWriterEffect componentInChildren = GetComponentInChildren<TypeWriterEffect>();
		if (componentInChildren != null && componentInChildren.IsWriting())
		{
			componentInChildren.OnFinish();
		}
		else
		{
			if (answerGrid.gameObject.activeSelf || FormManager.Instance.Find("AnswerViewNew") != null)
			{
				return;
			}
			if (m_lstDlg.scriptId != 0)
			{
				AutomatScriptManager.Instance.StartCoroutine(AutomatScriptManager.Instance.WaitExeScript((uint)m_lstDlg.scriptId, null, AutomatScript.ScriptType.ST_DIALOG));
			}
			int conditionscriptId = m_lstDlg.conditionscriptId;
			if (conditionscriptId != 0)
			{
				AutomatScriptManager.Instance.StartCoroutine(AutomatScriptManager.Instance.WaitExeDlgLstConditionScript((uint)conditionscriptId, null, AutomatScript.ScriptType.ST_DIALOG, m_lstDlg));
			}
			if (m_lstDlg.nextid == 0L)
			{
				if (unshowdialoglists.Count > 0)
				{
					if (m_lstDlg != null)
					{
						Dialoguelist.IsVirtualDialogue(m_lstDlg.id);
					}
					m_lstDlg = unshowdialoglists[0];
					if (m_lstDlg.id != 0L && !Dialoguelist.IsVirtualDialogue(m_lstDlg.id) && !WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(unshowdialogs[0]))
					{
						WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(unshowdialogs[0]);
					}
					unshowdialoglists.RemoveAt(0);
					ShowNpcTalk(m_lstDlg);
				}
				else if (unshowdialogs.Count < 1)
				{
					if (FiniseNotClose)
					{
						SetContentHide(hide: true);
						try
						{
							FiniseNotCloseAction?.Invoke();
						}
						catch (Exception exception)
						{
							Debug.LogException(exception);
						}
						FiniseNotCloseAction = null;
					}
					else
					{
						SetContentHide(hide: false);
						OnClickClose();
					}
					RandomEventsStorage.DispatchOnShowDialogComplete();
				}
				else
				{
					if (m_lstDlg != null)
					{
						Dialoguelist.IsVirtualDialogue(m_lstDlg.id);
					}
					m_lstDlg = Dialoguelist.GetInfoById(unshowdialogs[0]);
					if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(unshowdialogs[0]))
					{
						WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(unshowdialogs[0]);
					}
					unshowdialogs.RemoveAt(0);
					ShowNpcTalk(m_lstDlg);
				}
			}
			else
			{
				if (m_lstDlg != null)
				{
					Dialoguelist.IsVirtualDialogue(m_lstDlg.id);
				}
				m_lstDlg = Dialoguelist.mTemplateList[m_lstDlg.nextid];
				Dirty(isRightNow: true);
			}
		}
	}

	public void SetContentHide(bool hide)
	{
		if (hide && !NotHideAnim)
		{
			if (gbLeft.gameObject.activeSelf)
			{
				gbLeft.transform.FindChildCustom<Transform>("content").SetActivate(!hide);
				gbLeft.transform.FindChildCustom<Transform>("namebk").SetActivate(!hide);
				gbLeft.transform.FindChildCustom<Transform>("name").SetActivate(!hide);
				gbLeft.transform.FindChildCustom<Image>("Icon").color = Color.white;
				gbLeft.transform.FindChildCustom<Image>("Icon1").color = (hide ? Color.white : new Color(40f / 51f, 40f / 51f, 40f / 51f));
				gbLeft.transform.FindChildCustom<Image>("Icon");
				gbLeft.transform.FindChildCustom<Image>("Icon1");
				seq1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(m_LeftIcon.rectTransform.DOAnchorPosX(m_LeftIconOriginPos.x - 200f, 0.5f))
					.Join(m_LeftIcon1.rectTransform.DOAnchorPosX(m_LeftIcon1OriginPos.x + 200f, 0.5f))
					.OnComplete(delegate
					{
						seq1 = null;
					});
			}
			else if (gbRight.gameObject.activeSelf)
			{
				gbRight.transform.FindChildCustom<Transform>("content").SetActivate(!hide);
				gbRight.transform.FindChildCustom<Transform>("namebk").SetActivate(!hide);
				gbRight.transform.FindChildCustom<Transform>("name").SetActivate(!hide);
				gbRight.transform.FindChildCustom<Image>("Icon").color = Color.white;
				gbRight.transform.FindChildCustom<Image>("Icon1").color = (hide ? Color.white : new Color(40f / 51f, 40f / 51f, 40f / 51f));
				seq1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(m_RightIcon.rectTransform.DOAnchorPosX(m_RightIconOriginPos.x + 200f, 0.5f))
					.Join(m_RightIcon1.rectTransform.DOAnchorPosX(m_RightIcon1OriginPos.x - 200f, 0.5f))
					.OnComplete(delegate
					{
						seq1 = null;
					});
			}
		}
		if (notCloseHideBg)
		{
			m_YaPing.SetActivate(!hide && !NotHideAnim);
		}
		else
		{
			m_YaPing.SetActivate(active: true);
		}
		m_ImageClickNext.SetActivate(!hide);
		m_Screen.raycastTarget = !hide;
	}

	public void SetFiniseNotClose(bool notClose = true, Action action = null, bool notShowLeft = false, bool notHideAnim = false, bool notCloseHideBg = true)
	{
		FiniseNotClose = notClose;
		FiniseNotCloseAction = action;
		NotShowLeft = notShowLeft;
		NotHideAnim = notHideAnim;
		this.notCloseHideBg = notCloseHideBg;
		m_LeftIcon.rectTransform.anchoredPosition = new Vector2(m_LeftIconOriginPos.x - 200f, m_LeftIconOriginPos.y);
		m_LeftIcon1.rectTransform.anchoredPosition = new Vector2(m_LeftIcon1OriginPos.x + 100f, m_LeftIcon1OriginPos.y);
		m_RightIcon.rectTransform.anchoredPosition = new Vector2(m_RightIconOriginPos.x + 100f, m_RightIconOriginPos.y);
		m_RightIcon1.rectTransform.anchoredPosition = new Vector2(m_RightIcon1OriginPos.x - 200f, m_RightIcon1OriginPos.y);
	}

	public void OnClickYes()
	{
		m_bClickYes = true;
		if (Dialoguelist.GetQuestTrigerByIndex(m_lstDlg, 0) != 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)Dialoguelist.GetQuestTrigerByIndex(m_lstDlg, 0), null, AutomatScript.ScriptType.ST_DIALOG);
		}
	}

	public override void DrawLoadNpcFinished(GameObject obj)
	{
		if (m_lstDlg != null)
		{
			NpcPrototype infoByModelId = NpcPrototype.GetInfoByModelId(NpcPrototypeBase.mTemplateList[m_lstDlg.moduleId].modelid);
			if (infoByModelId != null)
			{
				obj.transform.localScale = new Vector3(infoByModelId.scale, infoByModelId.scale, infoByModelId.scale);
			}
		}
	}

	private void StartTalkCinematic()
	{
		mbTalkCinematicActive = true;
		timerTalkCinematic = 0f;
	}

	private void StartAudio(int heroineId = 0)
	{
		if (m_LastAudio.Length > 0)
		{
			StopAudio();
		}
		if (stopAllLastAudioWhenQuckChat)
		{
			AudioController.StopAll(mbIncludeMusic: false);
		}
		if (m_lstDlg == null)
		{
			return;
		}
		string audio = Stringlang.GetAudio(m_lstDlg.id);
		if (Tools.IsStrAvailable(audio))
		{
			string[] array = audio.Split('|');
			if (heroineId == 0 || array.Length == 1)
			{
				m_LastAudio = audio;
				AudioController.Play(audio, AudioCategoryEnum.Yuying);
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (heroineId == int.Parse(array2[0]))
				{
					m_LastAudio = array2[1];
					AudioController.Play(array2[1], AudioCategoryEnum.Yuying);
					break;
				}
			}
		}
		else
		{
			m_LastAudio = "";
		}
	}

	private void StopAudio()
	{
		AudioController.Stop(m_LastAudio);
		m_LastAudio = "";
	}

	private IEnumerator CheckBattleErrorRoutine()
	{
		yield return new WaitForSeconds(0.2f);
		OnClickNext();
	}

	public void InitAnswer(int index, int chatStrId, int guid, int type, string strConditions = null)
	{
		if (!WorldManager.Instance.IsPlayer(guid))
		{
			return;
		}
		bool flag = false;
		switch (type)
		{
		case 0:
			flag = true;
			break;
		case 1:
			if (strConditions == null)
			{
				DebugManager.ExDebugLogError("config is wrong");
			}
			else if (AnswerViewNew.IsMatchAnswerExtraConditions(strConditions, 0))
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			answerGrid.gameObject.SetActive(value: true);
			WorldManager.Instance.ShowMapAndTouch(mbShow: false);
			NpcAnswerItemData npcAnswerItemData = new NpcAnswerItemData();
			npcAnswerItemData.configIndex = index;
			npcAnswerItemData.strChat = DataManager.ParseString(null, chatStrId);
			npcAnswerItemData.subId = -1;
			npcAnswerItemData.mbInteractable = true;
			answerItemData.Add(npcAnswerItemData);
			answerGrid.DataProvider = answerItemData;
		}
	}

	public void StartAnswer()
	{
		answerItemData = new List<UIItemData>();
		answerSelectedID = -1;
		ShowAnswer(show: true);
	}

	public void ResetAnswerData()
	{
		answerItemData = new List<UIItemData>();
		answerSelectedID = -1;
	}

	private void OnClickAnswer(int configIndex)
	{
		answerSelectedID = configIndex;
		ShowAnswer(show: false);
	}

	public void ShowAnswer(bool show)
	{
		if (answerGrid != null && answerGrid.gameObject != null)
		{
			answerGrid.gameObject.SetActive(show);
		}
	}

	public void SetDialogueState()
	{
		if (m_lstDlg != null)
		{
			Dialoguelist.IsVirtualDialogue(m_lstDlg.id);
		}
		m_lstDlg = null;
	}

	public void PreLoadRandomTalk(List<Dialoguelist> list)
	{
		Dialoguelist.ClearDynamicItem();
		for (int i = 0; i < list.Count; i++)
		{
			if (!Dialoguelist.mTemplateList.ContainsKey(list[i].id))
			{
				Dialoguelist.mTemplateList.Add(list[i].id, list[i]);
			}
		}
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.NPCCHAT_ANSWER)
			{
				OnClickAnswer((int)args.Params[0]);
			}
			return true;
		}
		return false;
	}

	public void SetReplaceParams(long targetNpcId, long targetItemPropId, int targetItemCount = -1)
	{
		this.targetNpcId = targetNpcId;
		this.targetItemPropId = targetItemPropId;
		this.targetItemCount = targetItemCount;
	}

	public void SetReplaceParamsE(long targetNpcId = 0L)
	{
		this.targetNpcId = targetNpcId;
	}

	public void SetReplaceParamsI(long targetItemPropId = 0L)
	{
		this.targetItemPropId = targetItemPropId;
	}

	public void SetReplaceParamsO(long targetItemPropId = 0L)
	{
		this.targetItemPropId = targetItemPropId;
	}

	public void ClearCustomReplaceParam()
	{
		m_CustomReplaceParam.Clear();
	}

	public void SetCustomReplaceParam(string key, string value)
	{
		m_CustomReplaceParam[key] = value;
	}

	public void SetCustomReplaceParams(Dictionary<string, string> replaceDict)
	{
		if (replaceDict == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in replaceDict)
		{
			m_CustomReplaceParam[item.Key] = item.Value;
		}
	}

	public string GetCustomReplaceParam(string key)
	{
		if (m_CustomReplaceParam.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetNpcIdUseName(long npcId = 0L, bool useNpcName = false)
	{
		npcid = npcId;
		this.useNpcName = useNpcName;
		nextDialogNotSetNpcId = true;
	}

	public string ModifyRightTextDirectly(string str)
	{
		string text = txtContent[2].text;
		txtContent[2].SetLocalText(DataManager.EmojiSet(str));
		if (Tools.IsStrAvailable(str))
		{
			txtContent[2].transform.AddComponentSelf<TypeWriterEffect>().StartEffect(_fromChat: true);
		}
		return text;
	}

	public void SetRightTextTypeWriterInActic()
	{
		txtContent[2].GetComponent<TypeWriterEffect>()?.OnFinish();
	}

	private Sprite GetIconSpriteNew(Dialoguelist dlg, string iconname)
	{
		if (!AppGame.Instance.showHeadIcon)
		{
			return null;
		}
		string text = iconname + ((dlg.emojiId > 0) ? $"_{dlg.emojiId}" : string.Empty);
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, text);
		if (iconSprite == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat($"chatprotait get iconnew by iconstr is null : {text}    dlgid : {dlg.id}");
			}
			return null;
		}
		if (iconSprite.name.Contains("default"))
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, iconname);
			if (iconSprite == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat($"chatprotait get iconnew by iconname is null : {iconname}    dlgid : {dlg.id}");
				}
				return null;
			}
		}
		return iconSprite;
	}
}
