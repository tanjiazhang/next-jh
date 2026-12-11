using SweetPotato;
using UnityEngine.UI;

public class FillPicView : TableForm
{
	public RawImage bkImg;

	public RawImage[] icons;

	private uint m_questid;

	private RawImage m_firstCheck;

	private RawImage m_secondCheck;

	protected override void Awake()
	{
		base.Awake();
	}

	public void OnDestroy()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_FillPICTURE;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_firstCheck = null;
		m_secondCheck = null;
	}

	public void Show(uint id, uint questid)
	{
	}

	protected override void OnClose()
	{
		base.OnClose();
		for (int i = 0; i < icons.Length; i++)
		{
			icons[i].texture = null;
		}
		bkImg.texture = null;
	}

	private void DoSwap(int id)
	{
	}

	public void OnClick1()
	{
		DoSwap(0);
	}

	public void OnClick2()
	{
		DoSwap(1);
	}

	public void OnClick3()
	{
		DoSwap(2);
	}

	public void OnClick4()
	{
		DoSwap(3);
	}

	public void OnClick5()
	{
		DoSwap(4);
	}

	public void OnClick6()
	{
		DoSwap(5);
	}

	public void OnClick7()
	{
		DoSwap(6);
	}

	public void OnClick8()
	{
		DoSwap(7);
	}

	public void OnClick9()
	{
		DoSwap(8);
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_FillPICTURE);
	}
}
