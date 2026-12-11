using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class LifeItemConditionSlot : UIItemSlot
{
	public LifeItemCondition itemData;

	public TextMeshProUGUI textDesc;

	public Image icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<LifeItemCondition>();
		if (itemData == null)
		{
			return;
		}
		if (textDesc != null)
		{
			textDesc.SetLocalText(itemData.desc);
		}
		if (icon != null)
		{
			switch (itemData.questType)
			{
			case QUEST_TYPE.QUEST_TYPE_MAIN:
				icon.sprite = Tools.GetIconSprite(IconType.IT_QUEST, "MIANQUESTMARK");
				break;
			case QUEST_TYPE.QUEST_TYPE_BRANCH:
				icon.sprite = Tools.GetIconSprite(IconType.IT_QUEST, "MARK2");
				break;
			}
			icon.SetNativeSize();
		}
	}
}
