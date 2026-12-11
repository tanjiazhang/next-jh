using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class WineParttypeItemSlot : UIItemSlot
{
	public UpWineView upWineView;

	public WineParttypeItemData itemData;

	public new Transform name;

	public Transform icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<WineParttypeItemData>();
		name.GetComponent<Text>().text = itemData.name;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (!(upWineView != null))
		{
			return;
		}
		if (itemData.equipParttypeId == upWineView.curCombineEquipParttypeId)
		{
			if (!itemData.mbexpand)
			{
				if (itemData.subTypeIdList.Count > 0)
				{
					upWineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
					upWineView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
				}
				return;
			}
			SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
			if (spellTip != null && !spellTip.IsClosed())
			{
				SpellTip.Instance.OnClickClose();
			}
			upWineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: false);
		}
		else
		{
			upWineView.ShowEquipCombineSubtype(upWineView.curCombineEquipParttypeId, mbShow: false);
			if (itemData.subTypeIdList.Count > 0)
			{
				upWineView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
				upWineView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
			}
		}
	}
}
