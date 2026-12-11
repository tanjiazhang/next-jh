using SweetPotato;
using UnityEngine.UI;

public class AttriDescItemSlot : UIItemSlot
{
	public AttriDescItemData itemData;

	public Text nameText;

	public Text detailText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<AttriDescItemData>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = itemData.nameText;
			}
			if (detailText != null)
			{
				detailText.text = itemData.detailText;
			}
		}
	}
}
