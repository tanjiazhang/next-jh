using SweetPotato;
using UnityEngine.UI;

public class MedicineUpEnhanceItemSlot : EnhanceItemSlot
{
	public UpMedicineView upMedicineView;

	public MedicineUpEnhanceItemData itemData;

	public Text nameText;

	public Image imageShadow;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MedicineUpEnhanceItemData>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = itemData.name;
			}
			if (image != null)
			{
				image.sprite = itemData.icon;
			}
			if (imageShadow != null)
			{
				imageShadow.gameObject.SetActive(itemData.mbShadow);
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (upMedicineView != null)
		{
			upMedicineView.UpdateCombineTuzhi(itemData.tuzhiId, itemData.mbShadow);
		}
		if (enhanceScrollView != null)
		{
			enhanceScrollView.SetHorizontalTargetItemIndex(this);
		}
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}
}
