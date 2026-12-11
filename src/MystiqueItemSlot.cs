using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MystiqueItemSlot : UIItemSlot
{
	public Image icon;

	public TextMeshProUGUI nameText;

	public MystiqueSelectPanel panel;

	public Sprite[] sp_MishuOrMifa;

	public FabricationView.FabricateMaterialData itemData;

	private Mystique info;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<FabricationView.FabricateMaterialData>();
		if (itemData != null)
		{
			info = Mystique.GetInfo(itemData.itemid);
			icon.sprite = sp_MishuOrMifa[(info.type != 1) ? 1u : 0u];
			nameText.SetLocalText(Stringlang.GetStr(info.name));
			base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				OnClickItem();
			};
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		panel.RefreshDetails(info);
		panel.OnChooseItem(this);
	}
}
