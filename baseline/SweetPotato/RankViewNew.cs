using UnityEngine;

namespace SweetPotato;

public class RankViewNew : Form
{
	public UIItemGrid rankTypeGrid;

	public EnhanceScrollView enhanceScrollView;

	public Transform itemJuexue;

	public Transform itemGaoshou;

	public Transform itemMingqi;

	protected override void OnOpen()
	{
		base.OnOpen();
		ReadData();
	}

	private void ReadData()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_RANK_NEW;
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_RANK_NEW);
	}
}
