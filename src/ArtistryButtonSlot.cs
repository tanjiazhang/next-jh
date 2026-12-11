using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ArtistryButtonSlot : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private enum ArtistryButtonState
	{
		ClickOnce,
		ClickTwice,
		Darg,
		End
	}

	public RectTransform rtf_Poses;

	public RectTransform rtf_End;

	public ArtistryView artistryView;

	public Image img_ArrowFill;

	public RectTransform rtf_ArrowFill;

	public RectTransform rtf_Arrow;

	public TextMeshProUGUI txt_CompareCounter;

	[Range(0.75f, 3f)]
	public float fillTime = 1.25f;

	private float fillTimer;

	private float fillWidth;

	private float maxfill;

	private bool playAnim;

	private RectTransform rtf_This;

	private Button btn_This;

	public Image img_This;

	private int currentState = -1;

	private Vector2 v2_OriginalPos = Vector2.zero;

	private Vector2[] localCorners = new Vector2[4];

	private bool flying;

	private Vector2 beginDragPos;

	private float formWidth;

	private float formHeight;

	private const float clickTime = 0.3f;

	private float clickTimer;

	private int clickCount;

	private float showTimer;

	[HideInInspector]
	public float intervalTimer;

	[HideInInspector]
	public bool enterNextState;

	[HideInInspector]
	public bool isGameUnderway;

	public int completeCtn;

	[Range(0.75f, 1.5f)]
	public float minShowTime = 1.5f;

	[Range(1.5f, 10f)]
	public float maxShowTime = 3f;

	[Range(0.5f, 1f)]
	public float minIntervaTime = 1f;

	[Range(1f, 2f)]
	public float maxIntervaTime = 1.5f;

	private const int executeCtn = 5;

	private int currentExecuteCtn;

	private void Awake()
	{
		rtf_This = GetComponent<RectTransform>();
		btn_This = GetComponent<Button>();
		rtf_Poses.pivot = Vector2.zero;
		formWidth = rtf_Poses.rect.width;
		formHeight = rtf_Poses.rect.height;
		fillWidth = img_ArrowFill.GetComponent<RectTransform>().rect.width;
	}

	private void Update()
	{
		if (artistryView.pause)
		{
			return;
		}
		if (isGameUnderway && intervalTimer <= 0f)
		{
			if (showTimer >= 0f)
			{
				showTimer -= Time.deltaTime;
				txt_CompareCounter.transform.parent.gameObject.SetActive(value: true);
				txt_CompareCounter.SetLocalText(showTimer.ToString("#0.0"));
			}
			else
			{
				ResetIntervalTimer();
			}
		}
		if (playAnim)
		{
			fillTimer += Time.deltaTime;
			fillTimer = ((fillTimer > fillTime) ? 0f : fillTimer);
			UpdateArrowFill();
		}
		if (flying)
		{
			FlyToOrigin();
		}
		if (currentState == 1)
		{
			ClickTwiceHandler();
		}
	}

	public void GoToNextState()
	{
		currentState = Random.Range(0, 3);
		if (currentExecuteCtn >= 5)
		{
			currentState = 3;
		}
		if (currentState < 3)
		{
			string iconName = "compare_state" + currentState;
			img_This.sprite = Tools.GetIconSprite(IconType.IT_ARTISTRY, iconName);
			img_This.SetNativeSize();
		}
		playAnim = false;
		switch ((ArtistryButtonState)currentState)
		{
		case ArtistryButtonState.ClickOnce:
			SetPosition(rtf_This);
			rtf_End.gameObject.SetActive(value: false);
			img_ArrowFill.gameObject.SetActive(value: false);
			btn_This.onClick.RemoveAllListeners();
			btn_This.onClick.AddListener(OnStateClickOnce);
			ResetShowTimer();
			break;
		case ArtistryButtonState.ClickTwice:
			SetPosition(rtf_This);
			rtf_End.gameObject.SetActive(value: false);
			img_ArrowFill.gameObject.SetActive(value: false);
			btn_This.onClick.RemoveAllListeners();
			btn_This.onClick.AddListener(OnStateClickTwice);
			ResetShowTimer();
			break;
		case ArtistryButtonState.Darg:
		{
			SetPosition(rtf_End);
			float num = rtf_End.rect.width * 0.5f;
			float num2 = rtf_End.rect.height * 0.5f;
			Vector2 anchoredPosition = rtf_End.anchoredPosition;
			localCorners[0] = new Vector2(anchoredPosition.x - num, anchoredPosition.y - num2);
			localCorners[1] = new Vector2(anchoredPosition.x - num, anchoredPosition.y + num2);
			localCorners[2] = new Vector2(anchoredPosition.x + num, anchoredPosition.y + num2);
			localCorners[3] = new Vector2(anchoredPosition.x + num, anchoredPosition.y - num2);
			rtf_End.gameObject.SetActive(value: true);
			SetPosition(rtf_This);
			while (Vector2.Distance(rtf_End.anchoredPosition, rtf_This.anchoredPosition) < fillWidth * 1.5f)
			{
				SetPosition(rtf_This);
			}
			v2_OriginalPos = rtf_This.anchoredPosition;
			SetArrowStatus();
			btn_This.onClick.RemoveAllListeners();
			fillTimer = 0f;
			UpdateArrowFill();
			ResetShowTimer();
			showTimer *= 2f;
			break;
		}
		case ArtistryButtonState.End:
			isGameUnderway = false;
			HideQTE();
			artistryView.CompareComplete();
			break;
		}
		currentExecuteCtn++;
		enterNextState = false;
	}

	public void HideQTE()
	{
		base.gameObject.SetActive(value: false);
		rtf_End.gameObject.SetActive(value: false);
		rtf_ArrowFill.gameObject.SetActive(value: false);
		txt_CompareCounter.transform.parent.gameObject.SetActive(value: false);
	}

	private void OnStateClickOnce()
	{
		if (currentState == 0 && !artistryView.pause)
		{
			completeCtn++;
			ResetIntervalTimer();
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!artistryView.pause)
		{
			if (currentState != 2 || flying)
			{
				rtf_This.anchoredPosition = v2_OriginalPos;
			}
			else
			{
				beginDragPos = eventData.position;
			}
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!artistryView.pause)
		{
			Vector2 vector = eventData.position - beginDragPos;
			rtf_This.anchoredPosition += new Vector2(vector.x * (float)Screen.width / 2560f, vector.y * (float)Screen.height / 1440f);
			beginDragPos = eventData.position;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (currentState == 2 && !artistryView.pause)
		{
			if (ReachTarget())
			{
				completeCtn++;
				GoToNextState();
			}
			else
			{
				flying = true;
			}
		}
	}

	private void FlyToOrigin()
	{
		Vector2 vector = v2_OriginalPos - rtf_This.anchoredPosition;
		rtf_This.anchoredPosition += vector * Time.deltaTime * 10f;
		if (Vector2.Distance(v2_OriginalPos, rtf_This.anchoredPosition) <= 5f)
		{
			flying = false;
			rtf_This.anchoredPosition = v2_OriginalPos;
		}
	}

	public void ReStart()
	{
		currentState = -1;
		completeCtn = 0;
		GoToNextState();
		isGameUnderway = true;
	}

	public void OnStateClickTwice()
	{
		if (currentState == 1 && !artistryView.pause)
		{
			clickCount++;
			if (clickCount % 2 == 0)
			{
				completeCtn++;
				ResetIntervalTimer();
			}
			clickTimer = 0.3f;
		}
	}

	private void ClickTwiceHandler()
	{
		clickTimer = Mathf.Clamp(clickTimer - Time.deltaTime, -1f, 0.3f);
		if (clickTimer < 0f)
		{
			clickCount = 0;
		}
	}

	private bool ReachTarget()
	{
		Vector2 anchoredPosition = rtf_This.anchoredPosition;
		if (anchoredPosition.x >= localCorners[0].x && anchoredPosition.x <= localCorners[3].x && anchoredPosition.y >= localCorners[0].y && anchoredPosition.y <= localCorners[1].y)
		{
			return true;
		}
		return false;
	}

	private void SetPosition(RectTransform target)
	{
		float width = target.rect.width;
		float height = target.rect.height;
		int num = Mathf.FloorToInt(formWidth / width) - 1;
		int num2 = Mathf.FloorToInt(formHeight / height) - 1;
		int num3 = Random.Range(0, num);
		int num4 = Random.Range(0, num2);
		float x = formWidth * ((float)num3 / (float)num) + width * 0.5f;
		float y = formHeight * ((float)num4 / (float)num2) + height * 0.5f;
		target.anchoredPosition = rtf_Poses.anchoredPosition + new Vector2(x, y);
	}

	private void SetArrowStatus()
	{
		rtf_ArrowFill.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		float num = Vector2.Distance(rtf_End.anchoredPosition, rtf_This.anchoredPosition);
		maxfill = Mathf.Clamp(num / fillWidth, 0f, 1f);
		Vector2 to = rtf_End.anchoredPosition - rtf_This.anchoredPosition;
		float num2 = Vector2.Angle(rtf_ArrowFill.right, to);
		num2 = ((to.y >= 0f) ? num2 : (0f - num2));
		rtf_ArrowFill.localRotation = Quaternion.Euler(new Vector3(0f, 0f, num2));
		float num3 = rtf_End.anchoredPosition.x + rtf_This.anchoredPosition.x;
		float num4 = rtf_End.anchoredPosition.y + rtf_This.anchoredPosition.y;
		rtf_ArrowFill.anchoredPosition = new Vector2(num3 * 0.5f, num4 * 0.5f);
		img_ArrowFill.gameObject.SetActive(value: true);
		fillTimer = 0f;
		playAnim = true;
	}

	private void UpdateArrowFill()
	{
		img_ArrowFill.fillAmount = Mathf.Clamp(fillTimer / fillTime, 0f, maxfill);
		rtf_Arrow.anchoredPosition = new Vector2(fillWidth * img_ArrowFill.fillAmount, rtf_Arrow.anchoredPosition.y);
	}

	private void ResetShowTimer()
	{
		showTimer = Random.Range(minShowTime, maxShowTime);
	}

	private void ResetIntervalTimer()
	{
		intervalTimer = Random.Range(minIntervaTime, maxIntervaTime);
		txt_CompareCounter.transform.parent.gameObject.SetActive(value: false);
	}
}
