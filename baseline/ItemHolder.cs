using SweetPotato;
using UnityEngine.EventSystems;

public class ItemHolder : UIItemSlotHolder
{
	private ItemDataSlot m_Slot;

	private PointerInOutClickComponnet pointer;

	private Item item;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = root.FindChildGameObjectRecursively("Select");
		m_Slot = views.GetOrAddComponent<ItemDataSlot>();
		m_Slot.Init(root);
		pointer = root.GetOrAddComponent<PointerInOutClickComponnet>();
		pointer.On_MouseClick = OnPointerClick;
	}

	private void OnPointerClick(PointerEventData data)
	{
		OnClickItem();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		(Adapter as ItemAdapter).handbookView.RefreshDetails(item);
	}

	public override void UpdateFromModel(UIItemData model)
	{
		item = model as Item;
		m_Slot.UpdateFromModel(item);
	}
}
