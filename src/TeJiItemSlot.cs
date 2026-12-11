using SweetPotato;
using TMPro;
using UnityEngine.EventSystems;

public class TeJiItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public TextMeshProUGUI nameText;

	public TeJiItemData itemData;

	public TextMeshProUGUI descText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<TeJiItemData>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.SetLocalText(SpellEffect.GetNameStr(itemData.effectId));
			}
			if (descText != null)
			{
				descText.SetLocalText(SpellEffect.GetDescStr(itemData.effectId));
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}
}
