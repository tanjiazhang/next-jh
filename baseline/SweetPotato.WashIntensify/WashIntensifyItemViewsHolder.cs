namespace SweetPotato.WashIntensify;

public class WashIntensifyItemViewsHolder : UIItemSlotHolder
{
	private Item m_Item;

	private WashMenuItemSlot itemSlot;

	public override void CollectViews()
	{
		base.CollectViews();
		itemSlot = views.GetComponentInChildren<WashMenuItemSlot>();
		selectImage = itemSlot.img_Select.gameObject;
		views.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		base.IsSelected = Adapter.CurrentSelectedIndex() == ItemIndex;
		m_Item = model as Item;
		if (m_Item != null)
		{
			itemSlot.RefreshSlot(m_Item);
			itemSlot.SetSelect(base.IsSelected);
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		WashIntensifyView.Instance.OnItemSelect(m_Item);
	}
}
