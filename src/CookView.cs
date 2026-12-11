using SweetPotato;
using UnityEngine.UI;

public class CookView : TableForm
{
	public Cup[] m_cup = new Cup[3];

	public Text m_info;

	public float m_diff = 5f;

	private Cup m_first;

	private Cup m_secend;

	protected override void Awake()
	{
		base.Awake();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_COOKVIEW;
	}

	protected override void OnOpen()
	{
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_COOKVIEW);
	}

	public void OnClickGiveUp()
	{
		OnClickClose();
	}

	public void OnClickCup0()
	{
		OnClick(0);
	}

	public void OnClickCup1()
	{
		OnClick(1);
	}

	public void OnClickCup2()
	{
		OnClick(2);
	}

	private void OnClick(int id)
	{
		if (m_first == null)
		{
			m_first = m_cup[id];
		}
		else if (!(m_first == m_cup[id]))
		{
			m_secend = m_cup[id];
			DoSwap();
		}
	}

	private void DoSwap()
	{
		int num = m_secend.maxNum - m_secend.CurrentNum;
		if (num > m_first.CurrentNum)
		{
			int currentNum = m_first.CurrentNum;
			m_first.Reduce(currentNum);
			m_secend.Add(currentNum);
		}
		else
		{
			m_first.Reduce(num);
			m_secend.Add(num);
		}
		m_first = null;
		m_secend = null;
		if (m_cup[0].IsRight() && m_cup[0].IsRight() && m_cup[0].IsRight())
		{
			HintUILayer.Instance.PopMsgBox(LocalString.success);
			Invoke("OnClickClose", 2f);
		}
	}
}
