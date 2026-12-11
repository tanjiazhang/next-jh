using SweetPotato;
using UnityEngine.UI;

public class XuanShangRewardItemSlot : UIItemSlot
{
	public XuanShangRewardItemData itemData;

	public Image icon;

	protected override void OnReset()
	{
		base.OnReset();
		XuanShangRewardItemData xuanShangRewardItemData = GetItemData<XuanShangRewardItemData>();
		if (xuanShangRewardItemData != null)
		{
			icon.sprite = xuanShangRewardItemData.icon;
		}
	}
}
