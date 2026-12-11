using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class SpellTipBuffItemSlot : UIItemSlot
{
	public SpellTipBuffItemData itemData;

	public Image icontargetSelf;

	public Image icontargetNoSelf;

	public TextMeshProUGUI textName;

	public TextMeshProUGUI textDes;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SpellTipBuffItemData>();
		if (itemData == null)
		{
			return;
		}
		SpellEffect infoById = SpellEffect.GetInfoById(itemData.buffId);
		if (infoById != null)
		{
			if (icontargetSelf != null)
			{
				icontargetSelf.gameObject.SetActive(infoById.effectTargetType == 0);
			}
			if ((bool)icontargetNoSelf)
			{
				icontargetNoSelf.gameObject.SetActive(infoById.effectTargetType != 0);
			}
			if (textName != null)
			{
				textName.SetLocalText(SpellEffect.GetNameStr(infoById.id));
			}
			if (textDes != null)
			{
				textDes.SetLocalText(SpellEffect.GetDescStr(infoById.id));
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
		}
	}
}
