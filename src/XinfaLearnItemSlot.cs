using SweetPotato;
using UnityEngine.UI;

public class XinfaLearnItemSlot : UIItemSlot
{
	public XinfaLearnItemData itemData;

	public Image icon;

	public Text xinfaName;

	public Text xinfaDesc;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<XinfaLearnItemData>();
		if (itemData == null)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		if (icon != null)
		{
			icon.gameObject.SetActive(!itemData.isOnlyShowBg);
			icon.sprite = itemData.icon;
		}
		if (xinfaName != null)
		{
			xinfaName.gameObject.SetActive(!itemData.isOnlyShowBg);
			xinfaName.text = itemData.xinfaName;
		}
		if (xinfaDesc != null)
		{
			xinfaDesc.gameObject.SetActive(!itemData.isOnlyShowBg);
			xinfaDesc.text = itemData.xinfaDesc;
		}
		_ = itemData.isOnlyShowBg;
	}
}
