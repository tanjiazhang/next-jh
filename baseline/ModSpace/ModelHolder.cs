using SweetPotato;
using UnityEngine.EventSystems;

namespace ModSpace;

public class ModelHolder : UIItemSlotHolder
{
	private ModelSlot m_Slot;

	private PointerInOutClickComponnet pointer;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = root.FindChildGameObjectRecursively("Image_Select");
		m_Slot = views.GetComponent<ModelSlot>();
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
		ModelAdapter modelAdapter = Adapter as ModelAdapter;
		if (m_Slot.isLocal)
		{
			modelAdapter.view.localModelPanel.RefreshDetails(m_Slot);
		}
		else
		{
			modelAdapter.view.shopModelPanel.RefreshDetails(m_Slot);
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Slot.SetData(model as ModelData);
	}
}
