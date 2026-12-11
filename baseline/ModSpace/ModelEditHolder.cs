using SweetPotato;
using TMPro;
using UnityEngine.EventSystems;

namespace ModSpace;

public class ModelEditHolder : UIItemSlotHolder
{
	private PointerInOutClickComponnet pointer;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI descriptionText;

	public ModelEditData data;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = root.FindChildGameObjectRecursively("Image_Select");
		nameText = root.FindChildCustom<TextMeshProUGUI>("name");
		descriptionText = root.FindChildCustom<TextMeshProUGUI>("desc");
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
		(Adapter as ModelEditAdapter).view.RefreshDetails(data);
	}

	public override void UpdateFromModel(UIItemData model)
	{
		data = (ModelEditData)model;
		nameText.SetLocalText(data.name);
		descriptionText.SetLocalText(data.description);
	}
}
