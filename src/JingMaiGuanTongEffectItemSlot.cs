using SweetPotato;
using TMPro;

public class JingMaiGuanTongEffectItemSlot : UIItemSlot
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI descText;

	public JingMaiGuanTongEffectItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiGuanTongEffectItemData>();
		if (itemData != null)
		{
			nameText.SetLocalText(SpellEffect.GetNameStr(itemData.effectId));
			descText.SetLocalText(SpellEffect.GetDescStr(itemData.effectId));
		}
	}
}
