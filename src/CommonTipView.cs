using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using SweetPotato.QuestViewNew;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CommonTipView : Form
{
	public enum OpenType
	{
		FromLiving,
		FromArtistry,
		FromWash
	}

	public GameObject gbScreen;

	private static CommonTipView instance;

	[HideInInspector]
	public OpenType openType;

	private Vector2 livingPropPos = new Vector2(-38f, 170f);

	[Header("云")]
	public GameObject go_CloudRoot;

	public RectTransform rtf_CloudL;

	public RectTransform rtf_CloudR;

	public ItemUseResultPop ItemUseResultPop;

	public ItemUseResultPop ItemUseResultPop_X;

	public XsySelectItemView XsySelectItemView;

	public CommonButtonGroup CommonButtonGroup;

	public RectTransform Lingguangyishan;

	private Vector2 m_LingguangyishanOriginPos;

	public Sequence m_LingguangyishanSequence;

	public RectTransform Huoquxianshuo;

	private Sequence huoxuanxianshuoSeq;

	public AcceptWTXSTip AcceptWtxsTip;

	public ItemDiscardTip ItemDiscardTip;

	public ItemCreateAndCoverName ItemCreateAndCoverName;

	public MiJiTipView MiJiTipView;

	public PopInfoTip PopInfoTip;

	public YunTip YunTip;

	public Transform topPoint;

	public Transform bottomPoint;

	public Toggle m_MusicToggle;

	public GameObject m_SwtichMusic;

	public MenPaiWarTipView MenPaiWarTip;

	public bool isPause;

	[Header("小的信息显示")]
	[SerializeField]
	private RectTransform rtf_SmallTip;

	[SerializeField]
	private TextMeshProUGUI txt_NameDes;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[Header("道具信息悬浮窗")]
	[SerializeField]
	private ItemDetailView view_ItemDetail;

	[SerializeField]
	private RectTransform rtf_ItemDetail;

	[SerializeField]
	private ItemMsgTip msgTip;

	[Header("主角、boss技能提示")]
	[SerializeField]
	private CharacterSpellTip spellTip;

	[Header("321倒计时")]
	[SerializeField]
	private TextMeshProUGUI txt_Counter;

	[SerializeField]
	private CanvasGroup cg_Counter;

	private bool doingCounter;

	public Image img_QieCuoResult;

	public Sprite[] sp_QieCuo;

	[Header("飞鸽传书 添加好友提示")]
	public RectTransform m_HaoYouTip;

	private Sequence m_ShowAddHaoYouTipSQ;

	private Queue<string> m_ShowAddHaoYouTipQueue = new Queue<string>();

	[Header("技能信息")]
	[SerializeField]
	private SpellHoverTip spellHoverTip;

	[Header("技能信息_主界面")]
	[SerializeField]
	private SpellHoverTipMain spellHoverTipMain;

	[Header("特技信息")]
	[SerializeField]
	private GameObject teJiHoverTip;

	[SerializeField]
	private TextMeshProUGUI teJiDesc;

	[Header("经脉心法筛选信息")]
	public GameObject gbXinfaPart;

	public RectTransform xinfaItemDetail;

	public UIItemGrid grid_xinfa;

	public JingMaiGraphDetailView m_jingMaiGraphDetailView;

	[Header("秘术、秘法选择")]
	public GameObject mystiqueGO;

	[Header("任务奖励道具提示")]
	public QuestRewardItemTip m_QuestRewardItemTip;

	public QuestRewardItemTipByXSY m_QuestRewardItemTipByXSY;

	[Header("文字提示")]
	public TextMeshLinkTip m_TextMeshLinkTip;

	[Header("中间飘字")]
	public GameObject m_CenterPop;

	[Header("系统提示")]
	public UpperLeftTipListAdapter m_UpperLeftTipListAdapter;

	public RectTransform m_QingGongCDFinishIcon;

	private List<Sequence> m_QingGongCDFinishIconSeq = new List<Sequence>();

	public RectTransform m_QuestFinishTip;

	private Sequence m_QuestFinishTipSequence;

	public static CommonTipView Instance
	{
		get
		{
			if (instance == null)
			{
				instance = HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView;
			}
			return instance;
		}
	}

	public static CommonTipView NoCreateInstance => instance;

	public bool MsgTipShowing => msgTip.Showing;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_COMMON_TIP_VIEW;
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		m_LingguangyishanOriginPos = Lingguangyishan.anchoredPosition;
		if (CommonButtonGroup == null)
		{
			CommonButtonGroup = GetComponentInChildren<CommonButtonGroup>();
		}
		if (ItemUseResultPop == null)
		{
			ItemUseResultPop = GetComponentInChildren<ItemUseResultPop>();
		}
		if (Huoquxianshuo == null)
		{
			Huoquxianshuo = base.transform.Find("Huoquxianshuo")?.GetComponent<RectTransform>();
		}
		m_MusicToggle.SetActivate(active: false);
		m_SwtichMusic.SetActivate(active: false);
		m_QingGongCDFinishIcon.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		CloseAllTips();
	}

	public void ShowRoleInformation(MPEventArgs args)
	{
		if (PopInfoTip == null)
		{
			PopInfoTip = CreatePart<PopInfoTip>("PopInfoTip", base.transform);
		}
		if (PopInfoTip != null)
		{
			PopInfoTip.onShowRoleInformation(args);
			PopInfoTip.closeAction = ClosePopInfoCallback;
		}
	}

	public void ShowMenPaiInformation(MenPai menpai)
	{
		if (PopInfoTip == null)
		{
			PopInfoTip = CreatePart<PopInfoTip>("PopInfoTip", base.transform);
		}
		if (PopInfoTip != null)
		{
			PopInfoTip.ShowMenPaiInfo(menpai);
			PopInfoTip.closeAction = ClosePopInfoCallback;
		}
	}

	public bool IsPopInfoOpening()
	{
		return PopInfoTip != null;
	}

	public void ClosePopInfo()
	{
		PopInfoTip.OnClickClose();
	}

	private void ClosePopInfoCallback()
	{
		PopInfoTip = null;
	}

	public void ShowYun(CanvasGroup group = null, UnityAction _action = null, bool keepMask = false)
	{
		if (YunTip == null)
		{
			YunTip = CreatePart<YunTip>("yunRoot", base.transform);
		}
		YunTip.OnShow(group, _action, keepMask);
	}

	public void CloseYun()
	{
		YunTip?.OnClose();
	}

	public void HideYun(CanvasGroup group = null, UnityAction _action = null)
	{
		YunTip?.OnHide(group, _action);
	}

	public void OpenXsySelect(long npcid, XsySelectItemType type)
	{
		if (XsySelectItemView == null)
		{
			XsySelectItemView = CreatePart<XsySelectItemView>("XsySelectItemView", base.transform);
		}
		XsySelectItemView.OnOpenView(npcid, type);
	}

	public void HideXsySelect()
	{
		XsySelectItemView.SetActivate(active: false);
		if (XsySelectItemView != null)
		{
			UnityEngine.Object.Destroy(XsySelectItemView.gameObject);
		}
	}

	public void ShowMenPaiWar(MenPaiWarInfo info)
	{
		if (MenPaiWarTip == null)
		{
			MenPaiWarTip = CreatePart<MenPaiWarTipView>("MenPaiWarTip", base.transform);
		}
		MenPaiWarTip.ShowTipView();
	}

	public void RefreshMenPaiWar()
	{
		if (!(MenPaiWarTip == null) && MenPaiWarTip.gameObject.activeSelf)
		{
			MenPaiWarTip.RefreshTipView();
		}
	}

	public void HideMenPaiWar()
	{
		MenPaiWarTip?.OnHide();
	}

	public void ShowOrHideMusicToggle(bool show)
	{
		if (show && LoginViewNew.Instance != null)
		{
			m_MusicToggle.SetActivate(active: true);
			m_MusicToggle.onValueChanged.RemoveAllListeners();
			m_MusicToggle.onValueChanged.AddListener(CheckBackGroundMusic);
			m_MusicToggle.isOn = isPause;
		}
		else
		{
			m_MusicToggle.SetActivate(active: false);
		}
	}

	public void CheckBackGroundMusic(bool isPause)
	{
		this.isPause = isPause;
		if (isPause)
		{
			AudioController.PauseMusic();
		}
		else
		{
			AudioController.UnpauseMusic();
		}
	}

	public void SwitchMusicToggle(bool isJingjianghu)
	{
		if (isJingjianghu && LoginViewNew.Instance != null)
		{
			m_SwtichMusic.SetActivate(active: true);
		}
		else
		{
			m_SwtichMusic.SetActivate(active: false);
		}
	}

	public void ShowHuoquxianshuo()
	{
		if (huoxuanxianshuoSeq == null && !(Huoquxianshuo == null))
		{
			Huoquxianshuo.gameObject.SetActive(value: true);
			CanvasGroup cg = Huoquxianshuo.GetComponent<CanvasGroup>();
			cg.alpha = 0f;
			huoxuanxianshuoSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => cg.alpha, delegate(float v)
			{
				cg.alpha = v;
			}, 1f, 0.5f))
				.AppendInterval(2f)
				.Append(DOTween.To(() => cg.alpha, delegate(float v)
				{
					cg.alpha = v;
				}, 0f, 0.5f))
				.AppendCallback(delegate
				{
					huoxuanxianshuoSeq = null;
				});
		}
	}

	public void ShowLingguangyishan()
	{
		StartCoroutine(WaitShowLingguangyishan());
	}

	private IEnumerator WaitShowLingguangyishan()
	{
		yield return new WaitForSeconds(0.5f);
		while (Tools.HasOtherViewOpen())
		{
			yield return new WaitForEndOfFrame();
		}
		AudioController.PlayBtn("system_lingguangyishan");
		if (m_LingguangyishanSequence != null)
		{
			m_LingguangyishanSequence.Kill();
			m_LingguangyishanSequence = null;
		}
		Lingguangyishan.gameObject.SetActive(value: true);
		CanvasGroup cg = Lingguangyishan.GetComponent<CanvasGroup>();
		cg.alpha = 0f;
		Lingguangyishan.anchoredPosition = m_LingguangyishanOriginPos;
		m_LingguangyishanSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => cg.alpha, delegate(float v)
		{
			cg.alpha = v;
		}, 1f, 0.5f))
			.Append(DOTween.To(() => Lingguangyishan.anchoredPosition.x, delegate(float v)
			{
				Lingguangyishan.anchoredPosition = new Vector2(v, Lingguangyishan.anchoredPosition.y);
			}, 0f, 2f))
			.Append(DOTween.To(() => cg.alpha, delegate(float v)
			{
				cg.alpha = v;
			}, 0f, 0.5f))
			.AppendCallback(delegate
			{
				Lingguangyishan.anchoredPosition = m_LingguangyishanOriginPos;
				cg.alpha = 0f;
				m_LingguangyishanSequence = null;
			});
	}

	public void OnPropClickToCloseMenu(params object[] datas)
	{
		CloseAllTips();
	}

	public void SuspendSmallTip(RectTransform rect, string name = "", string des = "")
	{
		bool flag = rect != null;
		gbScreen.GetComponent<Image>().raycastTarget = !flag;
		if (flag)
		{
			rtf_SmallTip.gameObject.SetActive(value: true);
			txt_NameDes.SetLocalText(name);
			txt_Des.SetLocalText(des);
			Vector3 mousePosition = Input.mousePosition;
			Vector3[] array = new Vector3[4];
			rect.GetWorldCorners(array);
			float num = array[3].x - array[0].x;
			float num2 = array[1].y - array[0].y;
			rtf_SmallTip.position = mousePosition + Vector3.right * num * 0.6f + Vector3.up * num2 * 0.1f;
		}
		else
		{
			CloseAllTips();
		}
	}

	public void CloseSmallTip()
	{
		rtf_SmallTip.gameObject.SetActive(value: false);
	}

	public void ShowGbScreen(bool isShow, bool canRaycast = true)
	{
		gbScreen.SetActivate(isShow);
		gbScreen.GetComponent<Image>().raycastTarget = canRaycast;
	}

	public void ShowQuestRewardItem(Item item, bool mbFromDaTing = false, bool hideScreen = false)
	{
		if (AppGame.Instance.m_MobileTest && !hideScreen)
		{
			ShowGbScreen(isShow: true);
		}
		m_QuestRewardItemTipByXSY?.ShowItemTip(item, mbFromDaTing);
	}

	public void ShowQuestRewardItem(Item item, Vector2 pos, bool mbFromDaTing = false)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			ShowGbScreen(isShow: true);
		}
		m_QuestRewardItemTipByXSY?.ShowItemTip(item, pos, mbFromDaTing);
	}

	public void HideQuestRewardItem()
	{
		m_QuestRewardItemTipByXSY?.HideItemTip();
	}

	public void ShowItemDetail(Item item, Vector2 pos, bool mbFromDaTing = false, bool showButton = true)
	{
		if (item != null)
		{
			rtf_ItemDetail.anchoredPosition = pos;
			view_ItemDetail.SetActivate(active: true);
			view_ItemDetail.ShowItem(item, notPlayer: false, -1, null, mbFromDaTing);
			if (!showButton)
			{
				view_ItemDetail.HideButtons();
			}
			if (AppGame.Instance.m_MobileTest)
			{
				ShowGbScreen(isShow: true);
			}
		}
		else
		{
			view_ItemDetail.SetActivate(active: false);
		}
	}

	public void ShowItemDetailOnHover(Item item, Vector2 screenPoint, Item compare = null, bool mbFromDaTing = false)
	{
		AppGame.ScreenPointToLocalPointInRectangle(view_ItemDetail.transform.parent as RectTransform, screenPoint, out var localPoint);
		if (item != null)
		{
			view_ItemDetail.SetActivate(active: true);
			float width = (view_ItemDetail.transform as RectTransform).rect.width;
			view_ItemDetail.transform.localPosition = ((screenPoint.x > (float)Screen.width * 0.75f) ? new Vector2(localPoint.x - width * 0.6f, 0f) : new Vector2(localPoint.x + width * 0.6f, 0f));
			view_ItemDetail.ShowItem(item, notPlayer: false, -1, compare, mbFromDaTing);
			view_ItemDetail.HideButtons();
			if (AppGame.Instance.m_MobileTest)
			{
				ShowGbScreen(isShow: true);
			}
		}
		else
		{
			view_ItemDetail.ShowItem(null, notPlayer: false, -1, null, mbFromDaTing);
			view_ItemDetail.SetActivate(active: false);
		}
	}

	public void SuspendItemDetail(UIItemData data, Vector3[] corners)
	{
		bool flag = data != null;
		gbScreen.GetComponent<Image>().raycastTarget = !flag;
		if (flag)
		{
			Vector3 mousePosition = Input.mousePosition;
			float num = 1.9f;
			if (mousePosition.y > (float)Screen.height * 0.6f)
			{
				num = 2f;
			}
			else if (mousePosition.y < (float)Screen.height * 0.4f)
			{
				num = -0.5f;
			}
			rtf_ItemDetail.position = mousePosition + Vector3.right * rtf_ItemDetail.rect.width * 0.56f * Screen.width / 2560f + Vector3.down * 80f * num * Screen.height / 1440f;
			view_ItemDetail.ShowItem(data as Item, notPlayer: true);
		}
		else
		{
			CloseAllTips();
		}
	}

	public void SuspentItemDetail(UIItemData data, Vector3 localPosition)
	{
		bool flag = data != null;
		gbScreen.GetComponent<Image>().raycastTarget = !flag;
		if (flag)
		{
			rtf_ItemDetail.localPosition = localPosition;
			view_ItemDetail.ShowItem(data as Item, notPlayer: true);
		}
		else
		{
			CloseAllTips();
		}
	}

	public void CloseAllTips()
	{
		CloseExhibitionSpellTip();
		CloseCloud();
		CloseSmallTip();
		CloseCounter();
		view_ItemDetail.ShowItem(null);
		m_QuestRewardItemTipByXSY.HideItemTip();
		Lingguangyishan.gameObject.SetActive(value: false);
		ItemUseResultPop.gameObject.SetActive(value: false);
		ItemUseResultPop_X.gameObject.SetActive(value: false);
		HideXsySelect();
		ItemCreateAndCoverName?.gameObject?.SetActivate(active: false);
		CommonButtonGroup.gameObject.SetActive(value: false);
		if (Huoquxianshuo != null)
		{
			Huoquxianshuo.gameObject.SetActive(value: false);
		}
		if (m_HaoYouTip != null)
		{
			m_HaoYouTip.SetActivate(active: false);
		}
		CloseSpellHoverTip();
		CloseSpellHoverTipMain();
		CloseTeJiHoverTip();
		CloseXinfaSelect();
		MystiquePanel.Instance.Close();
		m_TextMeshLinkTip.HideTip();
		AcceptWtxsTip.Close();
		ItemDiscardTip.Close();
		HideQuestTip();
		gbScreen.SetActivate(active: false);
	}

	public void CloseCloud()
	{
		go_CloudRoot.SetActive(value: false);
	}

	public void PlayCloud(bool toScreen, UnityAction call, bool reverse = false, bool flashScreen = false)
	{
		StartCoroutine(Cloud(toScreen, call, reverse, flashScreen));
	}

	private IEnumerator<CommonTipView> Cloud(bool toScreen, UnityAction callback, bool reverse = false, bool flashScrren = false)
	{
		float beginL = (toScreen ? (0f - rtf_CloudL.rect.width) : 0f);
		float beginR = (toScreen ? rtf_CloudR.rect.width : 0f);
		float endL = (toScreen ? 0f : (0f - rtf_CloudL.rect.width));
		float endR = (toScreen ? 0f : rtf_CloudR.rect.width);
		rtf_CloudL.anchoredPosition = new Vector2(beginL, 0f);
		rtf_CloudR.anchoredPosition = new Vector2(beginR, 0f);
		float time = 0.75f;
		float timer = 0f;
		go_CloudRoot.SetActive(value: true);
		float lasttime = Time.realtimeSinceStartup;
		while (timer <= time)
		{
			float t = timer / time;
			float x = Mathf.Lerp(beginL, endL, t);
			float x2 = Mathf.Lerp(beginR, endR, t);
			rtf_CloudL.anchoredPosition = new Vector2(x, 0f);
			rtf_CloudR.anchoredPosition = new Vector2(x2, 0f);
			timer += Time.realtimeSinceStartup - lasttime;
			lasttime = Time.realtimeSinceStartup;
			yield return null;
		}
		rtf_CloudL.anchoredPosition = new Vector2(endL, 0f);
		rtf_CloudR.anchoredPosition = new Vector2(endR, 0f);
		if (reverse)
		{
			if (flashScrren)
			{
				(HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView).InitTransition(-1, transition: true, 0f, new List<UnityAction>
				{
					delegate
					{
						Tools.PlayCloud(toScreen: false, null);
					},
					callback
				});
			}
			else
			{
				callback?.Invoke();
				StartCoroutine(Cloud(!toScreen, null));
			}
		}
		else
		{
			callback?.Invoke();
			CloseCloud();
		}
	}

	public void ShowMsgTipProto(Transform rect, ItemPrototype proto)
	{
		msgTip.ShowTip(rect, proto);
	}

	public void ShowMsgTipString(Transform rect, string content = "")
	{
		msgTip.ShowTipString(rect, new Vector2(64f, -16f), content);
	}

	public void ExhibitionSpellTip(UnitController controller, SpellPrototype spellPrototype)
	{
		if (spellTip == null)
		{
			spellTip = CreatePart<CharacterSpellTip>("SpellTip", base.transform);
		}
		spellTip.SetActivate(active: true);
		spellTip.ExhibitionSpell(controller, spellPrototype);
	}

	public void CloseExhibitionSpellTip()
	{
		if (spellTip != null)
		{
			spellTip.StopExhibitionSpell();
			spellTip.SetActivate(active: false);
			UnityEngine.Object.Destroy(spellTip.gameObject);
			spellTip = null;
		}
	}

	public void CloseCounter()
	{
		if (txt_Counter != null)
		{
			txt_Counter.gameObject.SetActive(value: false);
		}
		if (img_QieCuoResult != null)
		{
			img_QieCuoResult.gameObject.SetActive(value: false);
		}
	}

	public bool IsCounterFinished()
	{
		return !doingCounter;
	}

	public void Counter(Action action)
	{
		StartCoroutine(CounterRoutine(action));
	}

	public void OnQieCuoOver(bool result, Action action)
	{
		StartCoroutine(CounterQieCuoResult(result, action));
	}

	public void OnMenPaiWarOver(bool result, Action action)
	{
		StartCoroutine(CounterMenPaiWarResult(result, action));
	}

	private IEnumerator CounterQieCuoResult(bool result, Action action)
	{
		img_QieCuoResult.SetActivate(active: true);
		img_QieCuoResult.rectTransform.localScale = Vector3.one * 2f;
		img_QieCuoResult.sprite = sp_QieCuo[(!result) ? 1u : 0u];
		if (cg_Counter.alpha < 1f)
		{
			cg_Counter.alpha = 1f;
		}
		img_QieCuoResult.rectTransform.DOScale(Vector3.one, 1f);
		yield return new WaitForSeconds(1.5f);
		action?.Invoke();
		yield return new WaitForSeconds(1.5f);
		CloseCounter();
		yield return null;
	}

	private IEnumerator CounterMenPaiWarResult(bool result, Action action)
	{
		img_QieCuoResult.SetActivate(active: true);
		img_QieCuoResult.rectTransform.localScale = Vector3.one * 2f;
		img_QieCuoResult.sprite = sp_QieCuo[(!result) ? 1u : 0u];
		if (cg_Counter.alpha < 1f)
		{
			cg_Counter.alpha = 1f;
		}
		img_QieCuoResult.rectTransform.DOScale(Vector3.one, 1f);
		yield return new WaitForSecondsRealtime(1.5f);
		action?.Invoke();
		yield return new WaitForSecondsRealtime(1.5f);
		CloseCounter();
		yield return null;
	}

	private IEnumerator CounterRoutine(Action action)
	{
		if (txt_Counter == null)
		{
			yield break;
		}
		img_QieCuoResult.SetActivate(active: true);
		img_QieCuoResult.sprite = sp_QieCuo[sp_QieCuo.Length - 1];
		doingCounter = true;
		float timer = 0f;
		int counter = 4;
		float scale = 5f;
		float lasttime = Time.realtimeSinceStartup;
		while (counter > 0)
		{
			if (timer < 0.3f)
			{
				float t = timer / 0.3f;
				scale = Mathf.Lerp(scale, 1.2f, t);
				img_QieCuoResult.rectTransform.localScale = Vector3.one * 1.5f * scale;
				cg_Counter.alpha = Mathf.Lerp(0f, 1f, t);
			}
			else if (timer >= 0.3f && timer < 0.9f)
			{
				if (img_QieCuoResult.rectTransform.localScale != Vector3.one * 1.5f)
				{
					img_QieCuoResult.rectTransform.localScale = Vector3.one * 1.5f;
				}
				if (cg_Counter.alpha < 1f)
				{
					cg_Counter.alpha = 1f;
				}
			}
			else
			{
				float num = (1.2f - timer) / 0.3f;
				cg_Counter.alpha = Mathf.Lerp(1f, 0f, 1f - num);
			}
			timer += Time.realtimeSinceStartup - lasttime;
			lasttime = Time.realtimeSinceStartup;
			if (timer > 1.2f)
			{
				timer = 0f;
				scale = 5f;
				cg_Counter.alpha = 0f;
				counter--;
				int num2 = counter;
				if (num2 <= 0)
				{
					num2 = 1;
				}
				else
				{
					img_QieCuoResult.rectTransform.localScale = Vector3.one * 3f;
				}
				img_QieCuoResult.sprite = sp_QieCuo[num2 + 1];
			}
			yield return null;
		}
		action?.Invoke();
		CloseCounter();
		doingCounter = false;
	}

	public void ShowAddHaoYouTip(string format)
	{
		if (m_ShowAddHaoYouTipSQ != null && m_ShowAddHaoYouTipSQ.IsPlaying())
		{
			m_ShowAddHaoYouTipQueue.Enqueue(format);
			return;
		}
		m_HaoYouTip.SetActivate(active: true);
		RectTransform tipRect = m_HaoYouTip.GetComponent<RectTransform>();
		CanvasGroup tipCg = m_HaoYouTip.GetOrAddComponent<CanvasGroup>();
		CanvasGroup tishixianCg = m_HaoYouTip.FindChildCustom<CanvasGroup>("TishiXian");
		CanvasGroup tipTextCg = m_HaoYouTip.FindChildCustom<CanvasGroup>("TipText");
		m_HaoYouTip.FindChildCustom<TextMeshProUGUI>("TipText").SetLocalText(format);
		tipCg.alpha = 0f;
		tishixianCg.alpha = 0f;
		tipTextCg.alpha = 0f;
		tipRect.localScale = new Vector3(0f, 1f, 1f);
		m_ShowAddHaoYouTipSQ = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_ShowAddHaoYouTipSQ.Append(DOTween.To(() => 0f, delegate(float v)
		{
			tipCg.alpha = v;
		}, 1f, 0.5f)).Join(DOTween.To(() => 0f, delegate(float v)
		{
			tipRect.localScale = Vector3.Lerp(new Vector3(0f, 1f, 1f), Vector3.one, v);
		}, 1f, 0.8f)).Append(DOTween.To(() => 0f, delegate(float v)
		{
			tipTextCg.alpha = v;
		}, 1f, 0.3f))
			.Join(DOTween.To(() => 0f, delegate(float v)
			{
				tishixianCg.alpha = v;
			}, 1f, 0.3f))
			.AppendInterval(2f)
			.Append(DOTween.To(() => 1f, delegate(float v)
			{
				tipCg.alpha = v;
			}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				m_ShowAddHaoYouTipSQ = null;
				m_HaoYouTip.SetActivate(active: false);
				if (m_ShowAddHaoYouTipQueue.Count > 0)
				{
					ShowAddHaoYouTip(m_ShowAddHaoYouTipQueue.Dequeue());
				}
			});
	}

	public void ShowSpellHoverTip(int spellid, int guid)
	{
		if (spellHoverTip == null)
		{
			spellHoverTip = CreatePart<SpellHoverTip>("SpellHoverTip", base.transform);
		}
		spellHoverTip.SpellOnHover(spellid, guid);
		if (spellid > 0 && AppGame.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, out var localPoint))
		{
			AudioController.PlayBtn("system_tongyongdj", mbOverlap: true);
			spellHoverTip.SetPosition(localPoint + new Vector2(15f, -15f));
		}
	}

	public void CloseSpellHoverTip()
	{
		spellHoverTip?.Close();
		spellHoverTip = null;
	}

	public void ShowSpellHoverTipMainBySelf(long spellid, long guid, int type = 0)
	{
		if (spellHoverTipMain == null && spellid > 0)
		{
			spellHoverTipMain = CreatePart<SpellHoverTipMain>("SpellHoverTipMainView", base.transform);
		}
		if (spellid < 0)
		{
			CloseSpellHoverTipMain();
		}
		if (spellHoverTipMain != null)
		{
			spellHoverTipMain.SpellOnHoverBySelf(spellid, guid);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			gbScreen.SetActivate(spellid != -1);
		}
		else
		{
			if (spellid <= 0 || !AppGame.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, out var localPoint))
			{
				return;
			}
			if (type == 0)
			{
				spellHoverTipMain.SetRightUpPosition(localPoint);
			}
			else if (type == 1)
			{
				spellHoverTipMain.SetLeftDownPosition(localPoint);
			}
			else if (type == 2)
			{
				spellHoverTipMain.SetRightDownPosition(localPoint);
			}
			spellHoverTipMain.canvasGroup.alpha = 0f;
			AppGame.Instance.WaitFrameDo(2, delegate
			{
				if (!(spellHoverTipMain == null))
				{
					if (type == 0)
					{
						spellHoverTipMain.SetRightUpPosition(localPoint);
					}
					else if (type == 1)
					{
						spellHoverTipMain.SetLeftDownPosition(localPoint);
					}
					else if (type == 2)
					{
						spellHoverTipMain.SetRightDownPosition(localPoint);
					}
					spellHoverTipMain.canvasGroup.DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
				}
			});
		}
	}

	public void ShowSpellHoverTipMainByNpc(long spellid, long guid)
	{
		if (spellHoverTipMain == null && spellid != -1)
		{
			spellHoverTipMain = CreatePart<SpellHoverTipMain>("SpellHoverTipMainView", base.transform);
		}
		if (spellid < 0)
		{
			CloseSpellHoverTipMain();
		}
		if (spellHoverTipMain != null)
		{
			spellHoverTipMain.SpellOnHoverByNpc(spellid, guid);
		}
		Vector2 localPoint;
		if (AppGame.Instance.m_MobileTest)
		{
			gbScreen.SetActivate(spellid != -1);
		}
		else if (spellid > 0 && AppGame.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, out localPoint))
		{
			spellHoverTipMain.SetLeftDownPosition(localPoint);
			spellHoverTipMain.canvasGroup.alpha = 1f;
		}
	}

	public void CloseSpellHoverTipMain()
	{
		if (spellHoverTipMain != null)
		{
			spellHoverTipMain?.Close();
		}
		spellHoverTipMain = null;
	}

	public void ShowEquipBtn(bool isEquip)
	{
		spellHoverTipMain.ShowEquipBtn(isEquip);
	}

	public void ShowTeJiHoverTip(int effectId)
	{
		if (SpellEffect.GetInfoById(effectId) == null)
		{
			teJiHoverTip.SetActive(value: false);
			return;
		}
		teJiHoverTip.SetActive(value: true);
		teJiDesc.SetLocalText(SpellEffect.GetDescStr(effectId));
		if (AppGame.ScreenPointToLocalPointInRectangle(base.transform as RectTransform, Input.mousePosition, out var localPoint))
		{
			teJiHoverTip.GetComponent<RectTransform>().anchoredPosition = localPoint + new Vector2(15f, -15f);
		}
	}

	public void CloseTeJiHoverTip()
	{
		teJiHoverTip.SetActive(value: false);
	}

	public void OnShowXinfaSelect(ChooseItemData chooseItemData, Vector3 pos, JingMaiGraphDetailView jingMaiGraphDetailView = null)
	{
		m_jingMaiGraphDetailView = jingMaiGraphDetailView;
		if (!(gbXinfaPart != null))
		{
			return;
		}
		gbXinfaPart.SetActivate(active: true);
		int num = -1;
		List<UIItemData> list = new List<UIItemData>();
		List<long> learntSpellByType = ((m_jingMaiGraphDetailView != null) ? m_jingMaiGraphDetailView.targetNpcEntity : WorldManager.Instance.m_PlayerEntity).m_SpellManager.GetLearntSpellByType(SpellType.ST_GONGTI);
		for (int i = 0; i < learntSpellByType.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(learntSpellByType[i]);
			if (spellProtype != null && spellProtype.wordentrygroup != 0)
			{
				AssisantXinfaItemData assisantXinfaItemData = new AssisantXinfaItemData();
				assisantXinfaItemData.xinfaId = learntSpellByType[i];
				assisantXinfaItemData.chooseItemData = chooseItemData;
				if (!chooseItemData.mbXinfaTiHuanInfoActive && chooseItemData.lastJingmaiDetailSelectXinfaId != 0L && learntSpellByType[i] == chooseItemData.lastJingmaiDetailSelectXinfaId)
				{
					num = i;
				}
				list.Add(assisantXinfaItemData);
			}
		}
		grid_xinfa.AutoSelect = false;
		grid_xinfa.DataProvider = list;
		if (num != -1)
		{
			grid_xinfa.SelectItemSlot(num);
		}
		gbXinfaPart.transform.position = pos;
		if (chooseItemData.chooseItemFromType == ChooseItemFromType.MiJi)
		{
			xinfaItemDetail.anchoredPosition = new Vector2(1112f, 0f);
		}
		else
		{
			xinfaItemDetail.anchoredPosition = Vector2.zero;
		}
	}

	public void CloseXinfaSelect()
	{
		if (gbXinfaPart != null)
		{
			gbXinfaPart.SetActive(value: false);
		}
		if (m_jingMaiGraphDetailView != null)
		{
			m_jingMaiGraphDetailView.CloseTiHuanHighlight();
			m_jingMaiGraphDetailView = null;
		}
	}

	public void PopTiShiMsg(string msg)
	{
		string msg2 = "<color=#f0f0f0>" + LocalString.tip + "</color>" + msg;
		PopMsgUpperLeft(msg2);
	}

	public void PopZhuYiMsg(string msg)
	{
		string msg2 = "<color=#f23b3b>" + LocalString.tip2 + "</color><color=#FFDA5A>" + msg + "</color>";
		PopMsgUpperLeft(msg2);
	}

	public void PopMsgUpperLeft(string msg)
	{
		if (m_UpperLeftTipListAdapter != null && !string.IsNullOrEmpty(msg))
		{
			int itemsCount = m_UpperLeftTipListAdapter.GetItemsCount();
			m_UpperLeftTipListAdapter.AddItemsAt(itemsCount, new List<UpperLeftTipListItemModel>
			{
				new UpperLeftTipListItemModel
				{
					content = msg,
					m_Animated = false
				}
			});
		}
	}

	public void ShowQingGongCDFinished(QingGong_node qingGongNode)
	{
		RectTransform imageRect = UnityEngine.Object.Instantiate(m_QingGongCDFinishIcon, base.transform);
		imageRect.SetActivate(active: true);
		imageRect.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SPELL, qingGongNode.icon);
		imageRect.GetComponent<Image>().SetNativeSize();
		imageRect.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(qingGongNode.nameId) + LocalString.prepared);
		CanvasGroup cg = imageRect.GetOrAddComponent<CanvasGroup>();
		Vector2 anchoredPosition = imageRect.anchoredPosition;
		Vector2 anchoredPosition2 = anchoredPosition + Vector2.left * 200f;
		Vector2 endValue = anchoredPosition + Vector2.right * 200f;
		imageRect.anchoredPosition = anchoredPosition2;
		cg.alpha = 0f;
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Append(imageRect.DOAnchorPos(endValue, 1f)).Join(DOTween.To(() => cg.alpha, delegate(float v)
		{
			cg.alpha = v;
		}, 1f, 0.75f)).AppendInterval(1f)
			.Append(DOTween.To(() => cg.alpha, delegate(float v)
			{
				cg.alpha = v;
			}, 0f, 0.5f))
			.AppendCallback(delegate
			{
				m_QingGongCDFinishIconSeq.Remove(sequence);
				UnityEngine.Object.Destroy(imageRect.gameObject);
			});
		m_QingGongCDFinishIconSeq.Add(sequence);
	}

	public void ShowQuestTip(int type, string content)
	{
		m_QuestFinishTip.SetActivate(active: true);
		CanvasGroup canvasGroup = m_QuestFinishTip.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		TextMeshProUGUI text = m_QuestFinishTip.FindChildCustom<TextMeshProUGUI>("title");
		TextMeshProUGUI text2 = m_QuestFinishTip.FindChildCustom<TextMeshProUGUI>("content");
		if (type == 0)
		{
			text.SetLocalText(LocalString.taskcomplete);
		}
		else
		{
			text.SetLocalText(LocalString.taskupdate);
		}
		text2.SetLocalText(content);
		if (m_QuestFinishTipSequence != null)
		{
			m_QuestFinishTipSequence.Kill();
			m_QuestFinishTipSequence = null;
		}
		m_QuestFinishTipSequence = DOTween.Sequence();
		m_QuestFinishTipSequence.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 1f, 1f)).AppendInterval(2f).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 0f, 1f))
			.AppendCallback(delegate
			{
				m_QuestFinishTipSequence = null;
				HideQuestTip();
			});
		StartCoroutine(CheckHideQuestTip());
	}

	public void HideQuestTip()
	{
		m_QuestFinishTip.SetActivate(active: false);
	}

	private IEnumerator CheckHideQuestTip()
	{
		CanvasGroup canvasGroup = m_QuestFinishTip.GetOrAddComponent<CanvasGroup>();
		float alphalast = 0f;
		while (m_QuestFinishTipSequence != null)
		{
			if (Tools.HasOtherViewOpen() || LoadingView.Instance != null)
			{
				if (m_QuestFinishTipSequence.IsPlaying())
				{
					m_QuestFinishTipSequence.Pause();
					alphalast = canvasGroup.alpha;
					canvasGroup.alpha = 0f;
				}
			}
			else if (!m_QuestFinishTipSequence.IsPlaying())
			{
				m_QuestFinishTipSequence.Play();
				canvasGroup.alpha = alphalast;
			}
			yield return null;
		}
	}

	public void RefreshRectTransform(RectTransform _content)
	{
		StartCoroutine(RefreshContent(_content));
	}

	public IEnumerator RefreshContent(RectTransform _content)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
	}

	private T CreatePart<T>(string partName, Transform parent)
	{
		string text = (AppGame.Instance.m_MobileTest ? "_mobile" : "");
		UnityEngine.Object subGui = ResourceManager.Instance.GetSubGui("Prefab/Prefab_Ex/CommonTipView" + text + "/" + partName);
		if (subGui != null)
		{
			GameObject obj = UnityEngine.Object.Instantiate(subGui, parent) as GameObject;
			obj.transform.localPosition = Vector2.zero;
			return obj.GetComponent<T>();
		}
		return default(T);
	}
}
