using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class WashItemSlot : UIItemSlot
{
	[SerializeField]
	private Text txt_Name;

	[SerializeField]
	private Text txt_Qua;

	[SerializeField]
	private Text txt_Lvl;

	private Item data;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<Item>();
		if (data != null)
		{
			ItemPrototype itemPro = data.GetItemPro();
			txt_Name.text = Stringlang.GetStr(itemPro.nameId);
			txt_Qua.text = Tools.GetQualityDes(data.m_Quality);
			txt_Lvl.text = Tools.GetLevelDes(data.m_Level, equip: false);
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
	}
}
