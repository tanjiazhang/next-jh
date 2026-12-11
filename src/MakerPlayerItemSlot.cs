using SweetPotato;
using UnityEngine.UI;

public class MakerPlayerItemSlot : UIItemSlot
{
	public MakerPlayerItemData itemData;

	public Text nameText;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MakerPlayerItemData>();
		if (itemData != null && nameText != null)
		{
			nameText.text = itemData.playerName;
		}
	}
}
