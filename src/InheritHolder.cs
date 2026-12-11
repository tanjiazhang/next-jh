using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class InheritHolder : UIItemSlotHolder
{
	public Image itemQua;

	public Image itemIcon;

	public TextMeshProUGUI itemName;

	public TextMeshProUGUI itemCount;

	public Image gou;

	public Button reduceBtn;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public InheritModel Model;

	public new InheritAdapter Adapter;

	public override void CollectViews()
	{
		base.CollectViews();
		itemIcon = root.FindChildCustom<Image>("icon");
		itemName = root.FindChildCustom<TextMeshProUGUI>("name");
		selectImage = root.FindChildGameObjectRecursively("select");
		itemCount = root.FindChildCustom<TextMeshProUGUI>("count");
		gou = root.FindChildCustom<Image>("gou");
		itemQua = root.FindChildCustom<Image>("quality");
		reduceBtn = root.FindChildCustom<Button>("reduce");
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet.On_MouseClick = delegate
		{
			OnClickItem();
		};
		reduceBtn.onClick.RemoveAllListeners();
		reduceBtn.onClick.AddListener(OnClickReduce);
	}

	private void OnClickReduce()
	{
		if (Model != null)
		{
			Adapter.view.ReduceItem(Model);
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		Model = model as InheritModel;
		itemIcon.sprite = Model.m_Item.Icon_NOS();
		itemName.SetLocalText(Model.m_Item.Name_NOS);
		itemCount.SetActivate(Model.count != 0);
		itemCount.SetLocalText(Model.count.ToString());
		reduceBtn.SetActivate(!Model.fromDB);
		string path = $"Prefab/UISprite/UI_ItemBG_mobile/背包品质{Model.m_Item.m_Quality}";
		itemQua.sprite = ResourceManager.Instance.GetSprite(path);
		if (Model.fromDB)
		{
			gou.SetActivate(Model.count > 0);
			itemCount.SetActivate(active: false);
		}
		else
		{
			gou.SetActivate(active: false);
		}
		Adapter = root.GetComponentInParent<InheritAdapter>(includeInactive: true);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		Adapter.view.RefreshInfo(this);
	}
}
