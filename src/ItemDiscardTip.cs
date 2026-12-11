using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDiscardTip : MonoBehaviour
{
	public TextMeshProUGUI tiptext;

	public Button m_ConfirmBtn;

	public Button m_CancleBtn;

	public Vector2 originpos;

	public RectTransform m_diuqi;

	public Button m_Addbtn;

	public Button m_SubBtn;

	private int num;

	private int maxNum;

	public TMP_InputField m_InputField;

	[SerializeField]
	private XOtherTool btn_Down;

	[SerializeField]
	private XOtherTool btn_Up;

	private void Awake()
	{
		originpos = GetComponent<RectTransform>().anchoredPosition;
		m_Addbtn.onClick.AddListener(delegate
		{
			num++;
			if (num >= maxNum)
			{
				num = maxNum;
			}
			m_InputField.text = num.ToString();
		});
		m_SubBtn.onClick.AddListener(delegate
		{
			num--;
			if (num <= 1)
			{
				num = 1;
			}
			m_InputField.text = num.ToString();
		});
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onEndEdit.AddListener(InputOnEndEdit);
		btn_Down.interval = 0.2f;
		btn_Down.keepDownEvent += delegate
		{
			num -= ((btn_Down.runTimer >= 3f) ? 10 : 2);
			if (num <= 1)
			{
				num = 1;
			}
			m_InputField.text = num.ToString();
		};
		btn_Up.interval = 0.2f;
		btn_Up.keepDownEvent += delegate
		{
			num += ((btn_Up.runTimer >= 3f) ? 10 : 2);
			if (num >= maxNum)
			{
				num = maxNum;
			}
			m_InputField.text = num.ToString();
		};
	}

	private void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
	}

	private void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	private void InputOnEndEdit(string value)
	{
		if (!int.TryParse(value, out num))
		{
			m_InputField.text = num.ToString();
		}
	}

	private void InpuFeildChance(string value)
	{
		int.TryParse(value, out num);
		if (num >= maxNum)
		{
			num = maxNum;
		}
		else if (num <= 1)
		{
			num = 1;
		}
		m_InputField.text = num.ToString();
	}

	public void ShowTip(string msg, Action confirm = null, Action cancle = null)
	{
		base.gameObject.SetActivate(active: true);
		tiptext.SetActivate(active: true);
		m_diuqi.SetActivate(active: false);
		tiptext.SetLocalText(msg);
		m_ConfirmBtn.onClick.RemoveAllListeners();
		m_ConfirmBtn.onClick.AddListener(delegate
		{
			confirm?.Invoke();
			Close();
		});
		m_CancleBtn.onClick.RemoveAllListeners();
		m_CancleBtn.onClick.AddListener(delegate
		{
			cancle?.Invoke();
			Close();
		});
	}

	public void ShowDiuqi(Action<int> confirm = null, Action cancle = null, int maxnum = 0)
	{
		base.gameObject.SetActivate(active: true);
		tiptext.SetActivate(active: false);
		m_diuqi.SetActivate(active: true);
		m_ConfirmBtn.onClick.RemoveAllListeners();
		m_ConfirmBtn.onClick.AddListener(delegate
		{
			confirm?.Invoke(num);
			Close();
		});
		m_CancleBtn.onClick.RemoveAllListeners();
		m_CancleBtn.onClick.AddListener(delegate
		{
			cancle?.Invoke();
			Close();
		});
		maxNum = maxnum;
		num = 1;
		m_InputField.text = num.ToString();
		m_InputField.ActivateInputField();
	}

	public void SetAnchoredPos(Vector2 pos)
	{
		GetComponent<RectTransform>().anchoredPosition = pos;
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
		GetComponent<RectTransform>().anchoredPosition = originpos;
	}
}
