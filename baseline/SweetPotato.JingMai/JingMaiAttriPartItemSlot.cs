using TMPro;
using UnityEngine;

namespace SweetPotato.JingMai;

public class JingMaiAttriPartItemSlot : UIItemSlot
{
	public TextMeshProUGUI txt_Name;

	public TMP_InputField input_Count;

	public RectTransform btn_Reduce;

	public RectTransform btn_Add;

	public TextMeshProUGUI txt_Des;

	private JingMaiAttriData m_Data;

	private JingMaiPanel m_BasePanel;

	private bool m_IsPointDown;

	private int m_ChangeValue;

	private bool m_IsLongPress;

	private float m_Timer;

	protected override void Awake()
	{
		base.Awake();
		btn_Reduce.Find("Select").SetActivate(active: false);
		btn_Add.Find("Select").SetActivate(active: false);
		PointerInOutClickComponnet orAddComponent = btn_Reduce.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			btn_Reduce.Find("Select").SetActivate(active: true);
		};
		orAddComponent.On_MouseOut = delegate
		{
			btn_Reduce.Find("Select").SetActivate(active: false);
		};
		orAddComponent.On_MouseDown = delegate
		{
			OnBtnDown(isAdd: false);
		};
		orAddComponent.On_MouseUp = delegate
		{
			OnBtnUp();
		};
		PointerInOutClickComponnet orAddComponent2 = btn_Add.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseIn = delegate
		{
			btn_Add.Find("Select").SetActivate(active: true);
		};
		orAddComponent2.On_MouseOut = delegate
		{
			btn_Add.Find("Select").SetActivate(active: false);
		};
		orAddComponent2.On_MouseDown = delegate
		{
			OnBtnDown(isAdd: true);
		};
		orAddComponent2.On_MouseUp = delegate
		{
			OnBtnUp();
		};
		input_Count.onEndEdit.AddListener(OnInputValue);
	}

	private void OnInputValue(string str)
	{
		int.TryParse(str, out var result);
		result = Mathf.Clamp(result, 0, m_BasePanel.RemainAttriPoint + m_Data.point);
		m_BasePanel.UseAttriPoint(m_Data.type, result - m_Data.point);
		m_Data.point = result;
		input_Count.SetTextWithoutNotify(m_Data.point.ToString());
	}

	protected override void Update()
	{
		base.Update();
		if (m_IsPointDown)
		{
			m_Timer += Time.unscaledDeltaTime;
			if (!m_IsLongPress && m_Timer > 0.5f)
			{
				m_Timer = 0f;
				m_IsLongPress = true;
			}
			if (m_IsLongPress && m_Timer > 0.05f)
			{
				UseAttriPoint();
				m_Timer = 0f;
			}
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (m_BasePanel == null)
		{
			m_BasePanel = GetComponentInParent<JingMaiPanel>();
		}
		m_Data = GetItemData<JingMaiAttriData>();
		if (m_Data != null)
		{
			txt_Name.SetLocalText(LocalStringArray.m_AttrName[m_Data.type]);
			input_Count.SetTextWithoutNotify(m_Data.point.ToString());
			if (txt_Des != null)
			{
				txt_Des.SetLocalText(GetAttriTip((AttriType)m_Data.type));
			}
		}
	}

	private string GetAttriTip(AttriType attriType)
	{
		string value = "";
		if (AppGame.Instance.IsZhenShiJiangHu)
		{
			int num = 0;
			switch (attriType)
			{
			case AttriType.GenGu:
				num = 31;
				break;
			case AttriType.TiPo:
				num = 34;
				break;
			case AttriType.ShenFa:
				num = 35;
				break;
			case AttriType.JinGu:
				num = 32;
				break;
			case AttriType.NeiXi:
				num = 33;
				break;
			}
			value = Stringlang.GetStr(num);
		}
		else
		{
			LocalStringArray.AttriTipDic.TryGetValue(attriType, out value);
		}
		return value;
	}

	private void OnBtnDown(bool isAdd)
	{
		if (isAdd || m_Data.point != 0)
		{
			m_IsPointDown = true;
			m_ChangeValue = (isAdd ? 1 : (-1));
			m_Timer = 0f;
			m_IsLongPress = false;
			UseAttriPoint();
		}
	}

	private void UseAttriPoint()
	{
		if (m_ChangeValue > 0 && m_BasePanel.RemainAttriPoint == 0)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.nopoint2);
			OnBtnUp();
		}
		else if (m_ChangeValue < 0 && m_Data.point == 0)
		{
			OnBtnUp();
		}
		else
		{
			m_BasePanel.UseAttriPoint(m_Data.type, m_ChangeValue);
			m_Data.point += m_ChangeValue;
			input_Count.SetTextWithoutNotify(m_Data.point.ToString());
		}
	}

	private void OnBtnUp()
	{
		m_IsPointDown = false;
		m_ChangeValue = 0;
		m_Timer = 0f;
		m_IsLongPress = false;
	}
}
