using TMPro;
using UnityEngine;

namespace ModSpace;

public class GridTitleSlot : UIModItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_ID;

	public ItemDataObject _Data;

	private new void Awake()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
		txt_ID.SetLocalText(GetItemData<ItemTextShow>().text);
	}
}
