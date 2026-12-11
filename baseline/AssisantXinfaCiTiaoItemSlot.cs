using SweetPotato;
using TMPro;
using UnityEngine;

public class AssisantXinfaCiTiaoItemSlot : UIItemSlot
{
	public WordEntryItem itemData;

	public TextMeshProUGUI valueText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<WordEntryItem>();
		if (itemData != null)
		{
			valueText.SetLocalText(Tools.GetQualityDes(itemData.Quality_NOS(), itemData.Name_NOS()) + "    " + itemData.Description_NOS(mbHideValue: true));
			Vector2 sizeDelta = GetComponent<RectTransform>().sizeDelta;
			sizeDelta.y = valueText.GetPreferredValues(valueText.text, sizeDelta.x, 0f).y + 10f;
			GetComponent<RectTransform>().sizeDelta = sizeDelta;
		}
	}
}
