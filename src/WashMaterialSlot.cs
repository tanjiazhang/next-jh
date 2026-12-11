using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class WashMaterialSlot : UIItemSlot
{
	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Text txt_Des;

	private WashMaterailData data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<WashMaterailData>();
		_ = data;
	}
}
