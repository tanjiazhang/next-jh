using SweetPotato;
using TMPro;

public class MifaBuffItem : UIItemSlot
{
	private TextMeshProUGUI buffName;

	private TextMeshProUGUI buffDescription;

	public WordEntryItem itemData;

	protected override void Awake()
	{
		base.Awake();
		buffName = base.transform.FindChildCustom("BuffName").GetComponent<TextMeshProUGUI>();
		buffDescription = base.transform.FindChildCustom("BuffDescription").GetComponent<TextMeshProUGUI>();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<WordEntryItem>();
		if (itemData != null)
		{
			SetXinFaBuff();
		}
	}

	private void SetXinFaBuff()
	{
		buffName.SetLocalText(Tools.GetQualityDes(itemData.Quality_NOS(), itemData.Name_NOS()) + ":");
		buffDescription.SetLocalText(Tools.GetQualityDes(itemData.Quality_NOS(), itemData.Description_NOS(mbHideValue: true)));
	}
}
