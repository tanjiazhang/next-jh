using SweetPotato;
using TMPro;

public class MystiqueCiTiaoSlot : UIItemSlot
{
	public WordEntryItem itemData;

	public TextMeshProUGUI desc;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<WordEntryItem>();
		desc.SetLocalText(Tools.GetQualityDes(itemData.Quality_NOS(), itemData.Name_NOS()) + ":" + itemData.Description_NOS(mbHideValue: true));
	}
}
