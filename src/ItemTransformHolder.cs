using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class ItemTransformHolder : UIItemSlotHolder
{
	public Image itemIcon;

	public Image itemQua;

	public TextMeshProUGUI itemName;

	public Image equiped;

	public Image nohave;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public ItemTransformModel Model;

	public new ItemTransformAdapter Adapter;

	public override void CollectViews()
	{
		base.CollectViews();
		Adapter = root.GetComponentInParent<ItemTransformAdapter>();
		itemIcon = root.FindChildCustom<Image>("icon");
		itemQua = root.FindChildCustom<Image>("quality");
		itemName = root.FindChildCustom<TextMeshProUGUI>("name");
		equiped = root.FindChildCustom<Image>("equip");
		nohave = root.FindChildCustom<Image>("nohave");
		selectImage = root.FindChildGameObjectRecursively("select");
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet.On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		Model = model as ItemTransformModel;
		itemIcon.sprite = Model.m_Item.Icon_NOS();
		string path = $"Prefab/UISprite/UI_ItemBG_mobile/背包品质{Model.m_Item.m_Quality}";
		itemQua.sprite = ResourceManager.Instance.GetSprite(path);
		itemName.SetLocalText(Stringlang.GetStr(Model.m_Item.GetItemPro().nameId));
		equiped.SetActivate(Model.isTransform);
		nohave.SetActivate(!Model.isPlayer);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		Adapter.view.RefreshInfo(Model);
	}
}
