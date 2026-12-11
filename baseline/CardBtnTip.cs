using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class CardBtnTip
{
	public Button btn_OK;

	public Button btn_Cancel;

	public TextMeshProUGUI txt_TipDes;

	public TextMeshProUGUI txt_OKDes;

	public TextMeshProUGUI txt_CancelDes;

	public CardBtnTip(Button btn_ok, Button btn_cancel, TextMeshProUGUI txt_tipDes, TextMeshProUGUI txt_okDes, TextMeshProUGUI txt_canceDes)
	{
		btn_OK = btn_ok;
		btn_Cancel = btn_cancel;
		txt_TipDes = txt_tipDes;
		txt_OKDes = txt_okDes;
		txt_CancelDes = txt_canceDes;
	}

	public void SetClose()
	{
		btn_OK.transform.parent.SetActivate(active: false);
		btn_OK.SetActivate(active: false);
		btn_Cancel.SetActivate(active: false);
		txt_TipDes.SetActivate(active: false);
	}

	public void SetOpen(string desOK, string desCancel, string des)
	{
		btn_OK.transform.parent.SetActivate(active: true);
		btn_OK.SetActivate(active: true);
		btn_Cancel.SetActivate(active: true);
		txt_TipDes.SetActivate(active: true);
		txt_OKDes.SetLocalText(desOK);
		txt_CancelDes.SetLocalText(desCancel);
		txt_TipDes.SetLocalText(des);
	}
}
