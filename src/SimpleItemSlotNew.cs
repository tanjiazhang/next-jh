using SweetPotato;
using TMPro;

public class SimpleItemSlotNew : UIItemSlot
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI valueText;

	public SimpleItemDataNew itemData;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SimpleItemDataNew>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.SetLocalText(itemData.textStr);
			}
			if (valueText != null)
			{
				valueText.SetLocalText(itemData.valueStr);
			}
		}
	}
}
