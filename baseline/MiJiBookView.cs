using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MiJiBookView : Form
{
	public RectTransform BookPanel;

	public Sprite background;

	public bool interactable = true;

	public bool enableShadowEffect = true;

	private int currentPage;

	private int totalPageCount;

	public Image ClippingPlane;

	public Image NextPageClip;

	public Image Shadow;

	public Image ShadowLTR;

	public MiJiPageItemSlot Left;

	public MiJiPageItemSlot LeftNext;

	public MiJiPageItemSlot Right;

	public MiJiPageItemSlot RightNext;

	public UnityEvent OnFlip;

	public Button btnPre;

	public Button btnNext;

	private float radius1;

	private float radius2;

	private Vector3 sb;

	private Vector3 st;

	private Vector3 c;

	private Vector3 ebr;

	private Vector3 ebl;

	private Vector3 f;

	private bool pageDragging;

	private FlipMode mode;

	public GameObject gbLeftHotSpot;

	public GameObject gbRightHotSpot;

	public Vector2 centerOffset;

	public GameObject yindaoMask;

	private Coroutine currentCoroutine;

	public List<MiJiPage> curPageProList = new List<MiJiPage>();

	public List<int> spellIds = new List<int>();

	public Text descText;

	public GameObject gbResultBg;

	public GameObject gbProgress;

	public Image progressImage;

	public bool mbProgress;

	public Animator animator;

	private float progressCurTime;

	private float progressMaxTime = 5f;

	public Text descResultText;

	public bool mbShowResult;

	private float resultCurTime;

	private float resultMaxTime = 3f;

	public GameObject gbSuccess;

	public GameObject successSpell;

	public GameObject successXinfa;

	public Text successNodeText;

	public Text successText;

	public GameObject gbFail;

	public GameObject failSpell;

	public GameObject failXinfa;

	public Text failNodeText;

	public Text failText;

	public GameObject gbUpNodePart;

	public GameObject gbAssisantChooseMask;

	public int CurrentPage
	{
		get
		{
			return currentPage;
		}
		set
		{
			currentPage = value;
		}
	}

	public int TotalPageCount
	{
		get
		{
			return totalPageCount;
		}
		set
		{
			totalPageCount = value;
		}
	}

	public Vector3 EndBottomLeft => ebl;

	public Vector3 EndBottomRight => ebr;

	public float Height => BookPanel.rect.height;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MIJIBOOK;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		interactable = true;
		float num = BookPanel.rect.width / 2f;
		float height = BookPanel.rect.height;
		Left.gameObject.SetActive(value: false);
		Right.gameObject.SetActive(value: false);
		sb = new Vector3(0f, (0f - height) / 2f);
		ebr = new Vector3(num, (0f - height) / 2f);
		ebl = new Vector3(0f - num, (0f - height) / 2f);
		st = new Vector3(0f, height / 2f);
		radius1 = Vector2.Distance(sb, ebr);
		radius2 = Mathf.Sqrt(num * num + height * height);
		ClippingPlane.rectTransform.sizeDelta = new Vector2(num * 2f, height + num * 2f);
		Shadow.rectTransform.sizeDelta = new Vector2(num, height + num * 0.45f);
		ShadowLTR.rectTransform.sizeDelta = new Vector2(num, height + num * 0.45f);
		NextPageClip.rectTransform.sizeDelta = new Vector2(num, height + num * 0.45f);
		centerOffset = BookPanel.GetComponent<RectTransform>().anchoredPosition;
		yindaoMask.SetActive(value: false);
	}

	public override bool SafeClose()
	{
		if (gbUpNodePart.activeSelf)
		{
			return false;
		}
		return base.SafeClose();
	}

	public override void Close()
	{
		gbUpNodePart.SetActive(value: false);
		MPEventArgs args = new MPEventArgs(MPETypes.SpellEditView_RightPart_Show);
		MPEventManager.Instance.AddNewEvent(args);
		if (!Form.SafeClose(FormType.FORM_TYPE_MIJIBOOK))
		{
			base.Close();
		}
	}

	public void OnClickClose()
	{
		Close();
	}

	protected override void Update()
	{
		if (pageDragging && interactable)
		{
			UpdateBook();
		}
		UpdateChongJiProgress();
	}

	private void UpdateBook()
	{
		f = Vector3.Lerp(f, transformPoint(Input.mousePosition), Time.unscaledDeltaTime * 10f);
		if (mode == FlipMode.RightToLeft)
		{
			UpdateBookRTLToPoint(f);
		}
		else
		{
			UpdateBookLTRToPoint(f);
		}
	}

	public void UpdateBookLTRToPoint(Vector3 followLocation)
	{
		mode = FlipMode.LeftToRight;
		f = followLocation;
		ShadowLTR.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		ShadowLTR.transform.localPosition = new Vector3(0f, 0f, 0f);
		ShadowLTR.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Left.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		Right.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		LeftNext.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		c = Calc_C_Position(followLocation);
		Vector3 t;
		float num = Calc_T0_T1_Angle(c, ebl, out t);
		if (num < 0f)
		{
			num += 180f;
		}
		ClippingPlane.transform.eulerAngles = new Vector3(0f, 0f, num - 90f);
		ClippingPlane.transform.position = BookPanel.TransformPoint(t);
		Left.transform.position = BookPanel.TransformPoint(c);
		float y = t.y - c.y;
		float x = t.x - c.x;
		float num2 = Mathf.Atan2(y, x) * 57.29578f;
		Left.transform.eulerAngles = new Vector3(0f, 0f, num2 - 180f);
		NextPageClip.transform.eulerAngles = new Vector3(0f, 0f, num - 90f);
		NextPageClip.transform.position = BookPanel.TransformPoint(t);
		LeftNext.transform.SetParent(NextPageClip.transform, worldPositionStays: true);
		Right.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		Right.transform.SetAsFirstSibling();
		ShadowLTR.rectTransform.SetParent(Left.GetComponent<RectTransform>(), worldPositionStays: true);
	}

	public void UpdateBookRTLToPoint(Vector3 followLocation)
	{
		mode = FlipMode.RightToLeft;
		f = followLocation;
		Shadow.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		Shadow.transform.localPosition = new Vector3(0f, 0f, 0f);
		Shadow.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Right.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		Left.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		RightNext.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		c = Calc_C_Position(followLocation);
		Vector3 t;
		float num = Calc_T0_T1_Angle(c, ebr, out t);
		if (num >= -90f)
		{
			num -= 180f;
		}
		ClippingPlane.rectTransform.pivot = new Vector2(1f, 0.35f);
		ClippingPlane.transform.eulerAngles = new Vector3(0f, 0f, num + 90f);
		ClippingPlane.transform.position = BookPanel.TransformPoint(t);
		Right.transform.position = BookPanel.TransformPoint(c);
		float y = t.y - c.y;
		float x = t.x - c.x;
		float z = Mathf.Atan2(y, x) * 57.29578f;
		Right.transform.eulerAngles = new Vector3(0f, 0f, z);
		NextPageClip.transform.eulerAngles = new Vector3(0f, 0f, num + 90f);
		NextPageClip.transform.position = BookPanel.TransformPoint(t);
		RightNext.transform.SetParent(NextPageClip.transform, worldPositionStays: true);
		Left.transform.SetParent(ClippingPlane.transform, worldPositionStays: true);
		Left.transform.SetAsFirstSibling();
		Shadow.rectTransform.SetParent(Right.GetComponent<RectTransform>(), worldPositionStays: true);
	}

	private float Calc_T0_T1_Angle(Vector3 c, Vector3 bookCorner, out Vector3 t1)
	{
		Vector3 vector = (c + bookCorner) / 2f;
		float num = bookCorner.y - vector.y;
		float x = bookCorner.x - vector.x;
		float num2 = Mathf.Atan2(num, x);
		float t2 = vector.x - num * Mathf.Tan(num2);
		t2 = normalizeT1X(t2, bookCorner, sb);
		t1 = new Vector3(t2, sb.y, 0f);
		float y = t1.y - vector.y;
		float x2 = t1.x - vector.x;
		return Mathf.Atan2(y, x2) * 57.29578f;
	}

	private float normalizeT1X(float t1, Vector3 corner, Vector3 sb)
	{
		if (t1 > sb.x && sb.x > corner.x)
		{
			return sb.x;
		}
		if (t1 < sb.x && sb.x < corner.x)
		{
			return sb.x;
		}
		return t1;
	}

	private Vector3 Calc_C_Position(Vector3 followLocation)
	{
		f = followLocation;
		float y = f.y - sb.y;
		float x = f.x - sb.x;
		float num = Mathf.Atan2(y, x);
		Vector3 vector = new Vector3(radius1 * Mathf.Cos(num), radius1 * Mathf.Sin(num), 0f) + sb;
		Vector3 vector2 = ((!(Vector2.Distance(f, sb) < radius1)) ? vector : f);
		float y2 = vector2.y - st.y;
		float x2 = vector2.x - st.x;
		float num2 = Mathf.Atan2(y2, x2);
		Vector3 vector3 = new Vector3(radius2 * Mathf.Cos(num2), radius2 * Mathf.Sin(num2), 0f) + st;
		if (Vector2.Distance(vector2, st) > radius2)
		{
			vector2 = vector3;
		}
		return vector2;
	}

	public void DragRightPageToPoint(Vector3 point)
	{
		if (CurrentPage < TotalPageCount)
		{
			pageDragging = true;
			mode = FlipMode.RightToLeft;
			f = point;
			NextPageClip.rectTransform.pivot = new Vector2(0f, 0.12f);
			ClippingPlane.rectTransform.pivot = new Vector2(1f, 0.35f);
			Left.gameObject.SetActive(value: true);
			Left.GetComponent<RectTransform>().pivot = new Vector2(0f, 0f);
			Left.transform.position = RightNext.transform.position;
			Left.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			Left.RefreshByPageNum(CurrentPage, PageNameType.Left, PageNameType.LeftNext);
			Left.transform.SetAsFirstSibling();
			Right.gameObject.SetActive(value: true);
			Right.transform.position = RightNext.transform.position;
			Right.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			Right.RefreshByPageNum(CurrentPage + 1);
			RightNext.RefreshByPageNum(CurrentPage + 2, PageNameType.RightNext, PageNameType.Right);
			LeftNext.transform.SetAsFirstSibling();
			if (enableShadowEffect)
			{
				Shadow.gameObject.SetActive(value: true);
			}
			UpdateBookRTLToPoint(f);
		}
	}

	public void OnMouseDragRightPage()
	{
		if (interactable)
		{
			DragRightPageToPoint(transformPoint(Input.mousePosition));
		}
	}

	public void DragLeftPageToPoint(Vector3 point)
	{
		if (CurrentPage > 2)
		{
			pageDragging = true;
			mode = FlipMode.LeftToRight;
			f = point;
			NextPageClip.rectTransform.pivot = new Vector2(1f, 0.12f);
			ClippingPlane.rectTransform.pivot = new Vector2(0f, 0.35f);
			Right.gameObject.SetActive(value: true);
			Right.transform.position = LeftNext.transform.position;
			Right.RefreshByPageNum(CurrentPage - 1);
			Right.transform.eulerAngles = new Vector3(0f, 0f, 0f);
			Right.transform.SetAsFirstSibling();
			Left.gameObject.SetActive(value: true);
			Left.GetComponent<RectTransform>().pivot = new Vector2(1f, 0f);
			Left.transform.position = LeftNext.transform.position;
			Left.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			Left.RefreshByPageNum(CurrentPage - 2, PageNameType.Left, PageNameType.LeftNext);
			LeftNext.RefreshByPageNum(CurrentPage - 3);
			RightNext.transform.SetAsFirstSibling();
			if (enableShadowEffect)
			{
				ShadowLTR.gameObject.SetActive(value: true);
			}
			UpdateBookLTRToPoint(f);
		}
	}

	public void OnMouseDragLeftPage()
	{
		if (interactable)
		{
			DragLeftPageToPoint(transformPoint(Input.mousePosition));
		}
	}

	public void OnMouseRelease()
	{
		if (interactable)
		{
			ReleasePage();
		}
	}

	public void ReleasePage()
	{
		if (pageDragging)
		{
			pageDragging = false;
			interactable = true;
			float num = Vector2.Distance(c, ebl);
			float num2 = Vector2.Distance(c, ebr);
			if (num2 < num && mode == FlipMode.RightToLeft)
			{
				TweenBack();
			}
			else if (num2 > num && mode == FlipMode.LeftToRight)
			{
				TweenBack();
			}
			else
			{
				TweenForward();
			}
		}
	}

	private void UpdateSprites(bool isFromNpc = false)
	{
		LeftNext.RefreshByPageNum(CurrentPage - 1, PageNameType.None, PageNameType.None, isFromNpc);
		RightNext.RefreshByPageNum(CurrentPage, PageNameType.RightNext, PageNameType.LeftNext, isFromNpc);
	}

	public void TweenForward()
	{
		if (mode == FlipMode.RightToLeft)
		{
			currentCoroutine = StartCoroutine(TweenTo(ebl, 0.15f, delegate
			{
				Flip();
			}));
		}
		else
		{
			currentCoroutine = StartCoroutine(TweenTo(ebr, 0.15f, delegate
			{
				Flip();
			}));
		}
	}

	private void Flip()
	{
		if (mode == FlipMode.RightToLeft)
		{
			CurrentPage += 2;
		}
		else
		{
			CurrentPage -= 2;
		}
		LeftNext.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		Left.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		LeftNext.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		Left.gameObject.SetActive(value: false);
		Right.gameObject.SetActive(value: false);
		Right.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		RightNext.transform.SetParent(BookPanel.transform, worldPositionStays: true);
		UpdateSprites();
		Shadow.gameObject.SetActive(value: false);
		ShadowLTR.gameObject.SetActive(value: false);
		if (OnFlip != null)
		{
			OnFlip.Invoke();
		}
		gbLeftHotSpot.transform.SetAsLastSibling();
		gbRightHotSpot.transform.SetAsLastSibling();
		SpellEditView spellEditView = LearnViewNew.Instance.m_spellEditView;
		if (spellEditView.yindao)
		{
			spellEditView.yindaoView.OnNext(6);
		}
	}

	public void TweenBack()
	{
		if (mode == FlipMode.RightToLeft)
		{
			currentCoroutine = StartCoroutine(TweenTo(ebr, 0.15f, delegate
			{
				UpdateSprites();
				RightNext.transform.SetParent(BookPanel.transform);
				Right.transform.SetParent(BookPanel.transform);
				Left.gameObject.SetActive(value: false);
				Right.gameObject.SetActive(value: false);
				pageDragging = false;
				gbLeftHotSpot.transform.SetAsLastSibling();
				gbRightHotSpot.transform.SetAsLastSibling();
			}));
		}
		else
		{
			currentCoroutine = StartCoroutine(TweenTo(ebl, 0.15f, delegate
			{
				UpdateSprites();
				LeftNext.transform.SetParent(BookPanel.transform);
				Left.transform.SetParent(BookPanel.transform);
				Left.gameObject.SetActive(value: false);
				Right.gameObject.SetActive(value: false);
				pageDragging = false;
				gbLeftHotSpot.transform.SetAsLastSibling();
				gbRightHotSpot.transform.SetAsLastSibling();
			}));
		}
	}

	public IEnumerator TweenTo(Vector3 to, float duration, Action onFinish)
	{
		int steps = (int)(duration / 0.025f);
		Vector3 displacement = (to - f) / steps;
		for (int i = 0; i < steps - 1; i++)
		{
			if (mode == FlipMode.RightToLeft)
			{
				UpdateBookRTLToPoint(f + displacement);
			}
			else
			{
				UpdateBookLTRToPoint(f + displacement);
			}
			yield return new WaitForSecondsRealtime(0.025f);
		}
		onFinish?.Invoke();
	}

	private Vector3 transformPoint(Vector3 screenPos)
	{
		screenPos -= new Vector3(centerOffset.x * base.ScaleUIWithResolution, centerOffset.y * base.ScaleUIWithResolution, 0f);
		return new Vector2(screenPos.x - (float)Screen.width / 2f, screenPos.y - (float)Screen.height / 2f);
	}

	public void ShowBook(long groupId, int currentPage = 2)
	{
		curPageProList = MiJiPage.GetPageListByGroupId(groupId);
		TotalPageCount = curPageProList.Count;
		CurrentPage = currentPage;
		UpdateSprites();
		Init();
	}

	public void ShowStealBook(List<MiJiPage> pageProList, int currentPage = 2, bool isFromNpc = false)
	{
		curPageProList.Clear();
		curPageProList.AddRange(pageProList);
		TotalPageCount = curPageProList.Count;
		CurrentPage = currentPage;
		UpdateSprites(isFromNpc);
		Init();
	}

	public void ShowBookNew(int spellId, int currentPage = 2)
	{
		spellIds.Clear();
		spellIds.Add(spellId);
		TotalPageCount = 2;
		CurrentPage = currentPage;
		UpdateSprites();
		Init();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			switch (args.Type)
			{
			case MPETypes.MJ_REFRESH_RIGHTNEXT:
				RightNext.RefreshByPageNum(CurrentPage, (PageNameType)args.Params[0], (PageNameType)args.Params[1]);
				break;
			case MPETypes.MJ_REFRESH_LEFTNEXT:
				LeftNext.RefreshByPageNum(CurrentPage - 1, (PageNameType)args.Params[0], (PageNameType)args.Params[1]);
				break;
			case MPETypes.ON_STORAGE_ITEM_CLICKED:
			{
				Item item = args.Params[0] as Item;
				if (RightNext.m_graphNodeView != null)
				{
					CloseAllSmallUI();
					RightNext.m_graphNodeView.ChangeAndRefreshAssistantItem(item);
				}
				break;
			}
			}
			return true;
		}
		return false;
	}

	private void Init()
	{
		gbUpNodePart.SetActive(value: false);
		gbResultBg.SetActive(value: false);
		gbProgress.SetActive(value: false);
		progressImage.fillAmount = 0f;
		mbProgress = false;
		progressCurTime = 0f;
		mbShowResult = false;
		gbSuccess.SetActive(value: false);
		gbFail.SetActive(value: false);
		ShowAssisantChooseMask(mbShow: false);
		MPEventArgs args = new MPEventArgs(MPETypes.SpellEditView_RightPart_Hide);
		MPEventManager.Instance.AddNewEvent(args);
	}

	private void UpdateChongJiProgress()
	{
		if (mbProgress)
		{
			if (progressCurTime < progressMaxTime)
			{
				progressCurTime += Time.unscaledDeltaTime;
				progressImage.fillAmount = progressCurTime / progressMaxTime;
			}
			else
			{
				gbProgress.SetActive(value: false);
				progressImage.fillAmount = 0f;
				mbProgress = false;
				progressCurTime = 0f;
			}
		}
		if (mbShowResult)
		{
			if (resultCurTime < resultMaxTime)
			{
				resultCurTime += Time.unscaledDeltaTime;
				return;
			}
			gbResultBg.SetActive(value: false);
			gbSuccess.SetActive(value: false);
			gbFail.SetActive(value: false);
			mbShowResult = false;
			resultCurTime = 0f;
		}
	}

	public void ShowProgres(MiJiPageType miJiPageType)
	{
		descResultText.GetComponent<VerticalText>();
		TypeWriterEffect typeWriterEffect = Tools.ExtAddComp<TypeWriterEffect>(descResultText.gameObject);
		typeWriterEffect.StartEffect();
		typeWriterEffect.charsPerSecond = 0.3f;
		gbResultBg.SetActivate(active: true);
		gbProgress.SetActive(value: true);
		mbProgress = true;
		animator.Play("mail", 0, 5f);
		progressCurTime = 0f;
	}

	public void ShowResult(MiJiPageType miJiPageType, bool mbSuccess)
	{
		mbShowResult = true;
		gbSuccess.SetActive(mbSuccess);
		gbFail.SetActive(!mbSuccess);
		if (mbSuccess)
		{
			successText.text = "";
			switch (miJiPageType)
			{
			case MiJiPageType.PT_GraphNodeSpell:
				successSpell.SetActive(value: true);
				successXinfa.SetActive(value: false);
				break;
			case MiJiPageType.PT_GraphNodeSpellXinfa:
				successSpell.SetActive(value: false);
				successXinfa.SetActive(value: true);
				break;
			}
		}
		else
		{
			failText.text = "";
		}
	}

	private void ShowAssisantChooseMask(bool mbShow)
	{
		gbAssisantChooseMask.SetActive(mbShow);
	}

	public void CloseAllSmallUI()
	{
		ShowAssisantChooseMask(mbShow: false);
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null && commonTipView.gbXinfaPart.activeInHierarchy)
		{
			commonTipView.CloseXinfaSelect();
			commonTipView.Close();
		}
	}
}
