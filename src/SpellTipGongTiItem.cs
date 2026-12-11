using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpellTipGongTiItem : UIItemSlot
{
	public Image img_biaoji;

	public TextMeshProUGUI txt_title;

	public TextMeshProUGUI txt_des;

	public SimpleItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SimpleItemData>();
		if (itemData != null)
		{
			if (txt_title != null)
			{
				bool active = Tools.IsStrAvailable(itemData.title);
				img_biaoji.SetActivate(active);
				txt_title.SetLocalText(itemData.title);
			}
			if (txt_des != null)
			{
				txt_des.SetLocalText(itemData.textStr + itemData.valueStr);
				txt_des.color = new Color(txt_des.color.r, txt_des.color.g, txt_des.color.b, (float)itemData.alpha / 255f);
			}
		}
	}
}
