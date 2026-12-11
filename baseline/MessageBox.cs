using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class MessageBox : Form, ICancelHandler, IEventSystemHandler, ISubmitHandler
{
	public TextMeshProUGUI txtContent;

	public Button btton;

	public Button btn_Cancel;

	public GameObject go_Cancel;

	public RectTransform rtf_Button;

	public RectTransform rtf_Pos1;

	public RectTransform rtf_Pos2;

	public RectTransform box1;

	public RectTransform box2;

	public RectTransform box2_Pos1;

	public RectTransform box2_Pos2;

	public RectTransform box2_Cancel;

	public RectTransform box2_Confirm;

	public TextMeshProUGUI box2_text;

	public static MessageBox Instance => MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "messageBox") as MessageBox;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		btton.onClick.RemoveAllListeners();
		btton.onClick.AddListener(delegate
		{
			OnClickClose();
		});
	}

	public override bool ProcessEscKey()
	{
		if (box2.gameObject.activeInHierarchy)
		{
			return true;
		}
		OnClickClose();
		return true;
	}

	public void OnCancel(BaseEventData eventData)
	{
	}

	public void OnSubmit(BaseEventData eventData)
	{
		btton.onClick.Invoke();
	}

	public void SetAnchoredPos(Vector2 pos)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			box1.GetComponent<RectTransform>().anchoredPosition = pos;
		}
	}

	public void Show(string txt, UnityAction call, bool confirmBtnOnly = false, string confirmBtxTex = "", string cancleBtnTxt = "", UnityAction cancelAtion = null)
	{
		if (string.IsNullOrEmpty(confirmBtxTex))
		{
			confirmBtxTex = LocalString.ok;
		}
		if (string.IsNullOrEmpty(cancleBtnTxt))
		{
			cancleBtnTxt = LocalString.cancel;
		}
		m_DisableEscClose = true;
		box1.SetActivate(active: true);
		SetAnchoredPos(new Vector2(0f, 59f));
		box2.SetActivate(active: false);
		txtContent.SetLocalText(txt);
		rtf_Button.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(confirmBtxTex);
		go_Cancel.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(cancleBtnTxt);
		if (call != null)
		{
			btton.onClick.AddListener(call);
		}
		if (cancelAtion != null)
		{
			btn_Cancel.onClick.RemoveAllListeners();
			btn_Cancel.onClick.AddListener(cancelAtion);
			btn_Cancel.onClick.AddListener(OnClickClose);
		}
		else
		{
			btn_Cancel.onClick.RemoveAllListeners();
			btn_Cancel.onClick.AddListener(OnClickClose);
		}
		m_SelectablePanel.FirstSelectable = btton;
		m_SelectablePanel.CurrentSelection(null);
		m_SelectablePanel.OnFocus();
		rtf_Button.anchoredPosition = rtf_Pos1.anchoredPosition;
		if (confirmBtnOnly)
		{
			rtf_Button.anchoredPosition = rtf_Pos2.anchoredPosition;
			go_Cancel.SetActive(value: false);
		}
	}

	public void ShowWeiXian(string txt, UnityAction confirmAction, bool confirmBtnOnly = false, string confirmBtxTex = "", string cancleBtnTxt = "", UnityAction cancelAtion = null)
	{
		if (string.IsNullOrEmpty(confirmBtxTex))
		{
			confirmBtxTex = LocalString.ok;
		}
		if (string.IsNullOrEmpty(cancleBtnTxt))
		{
			cancleBtnTxt = LocalString.cancel;
		}
		m_DisableEscClose = true;
		box1.SetActivate(active: false);
		box2.SetActivate(active: true);
		if (!string.IsNullOrEmpty(txt))
		{
			box2_text.SetLocalText(txt);
		}
		box2_Confirm.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(confirmBtxTex);
		box2_Cancel.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(cancleBtnTxt);
		if (confirmAction != null)
		{
			box2_Confirm.GetComponent<Button>().onClick.RemoveAllListeners();
			box2_Confirm.GetComponent<Button>().onClick.AddListener(confirmAction);
			box2_Confirm.GetComponent<Button>().onClick.AddListener(OnClickClose);
		}
		if (cancelAtion != null)
		{
			box2_Cancel.GetComponent<Button>().onClick.RemoveAllListeners();
			box2_Cancel.GetComponent<Button>().onClick.AddListener(cancelAtion);
			box2_Cancel.GetComponent<Button>().onClick.AddListener(OnClickClose);
		}
		else
		{
			box2_Cancel.GetComponent<Button>().onClick.RemoveAllListeners();
			box2_Cancel.GetComponent<Button>().onClick.AddListener(OnClickClose);
		}
		box2_Confirm.anchoredPosition = box2_Pos1.anchoredPosition;
		if (confirmBtnOnly)
		{
			box2_Confirm.anchoredPosition = box2_Pos2.anchoredPosition;
			box2_Cancel.SetActivate(active: false);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MEESAGEBOX;
	}

	public void OnClickClose()
	{
		m_DisableEscClose = false;
		if (!Form.SafeClose(FormType.FORM_TYPE_MEESAGEBOX))
		{
			Close();
		}
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Message);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}
}
