using SweetPotato;
using UnityEngine.UI;

public class QuestRewardItemSlot : UIItemSlot
{
	public Text nameText;

	public Text countText;

	public Image icon;

	private QuestRewardItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<QuestRewardItemData>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = itemData.nameText;
				nameText.color = itemData.nameColor;
			}
			if (countText != null)
			{
				countText.text = itemData.countText;
			}
			if (icon != null)
			{
				icon.sprite = itemData.iconSprite;
			}
		}
	}
}
