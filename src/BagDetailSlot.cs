using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagDetailSlot : UIItemSlot
{
	[Header("特殊效果")]
	public Text txtName;

	public Text txtDes;

	public RectTransform rectImg;

	[Header("描述")]
	public Text effectDes;

	private BagDetailData detailData;

	protected override void OnReset()
	{
		base.OnReset();
		detailData = GetItemData<BagDetailData>();
		if (detailData != null)
		{
			if (!detailData.SpecialEffect)
			{
				txtName.GetComponentInParent<RectTransform>().gameObject.SetActive(value: false);
				effectDes.gameObject.SetActive(value: true);
				effectDes.text = detailData.Descrip;
			}
			txtName.GetComponentInParent<RectTransform>().gameObject.SetActive(value: true);
			effectDes.gameObject.SetActive(value: false);
			txtName.text = detailData.DesName;
			txtDes.text = detailData.EffectDes;
		}
	}
}
