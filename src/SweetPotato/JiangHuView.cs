using UnityEngine;

namespace SweetPotato;

public class JiangHuView : Form
{
	public Transform btnClose;

	public TuJianView m_TuJianView;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_TuJianView.OnOpen();
	}

	public override void Close()
	{
		m_TuJianView.OnClose();
		Form.SafeClose(FormType.FORM_TYPE_SPELL_TIP);
		base.Close();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_JiangHuView;
	}
}
