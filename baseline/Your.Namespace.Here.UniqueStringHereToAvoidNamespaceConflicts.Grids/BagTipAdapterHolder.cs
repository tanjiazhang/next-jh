using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class BagTipAdapterHolder : UIItemSlotHolder
{
	public BagTipAdapterModle m_Model;

	public BagNewNewItemUI prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<BagNewNewItemUI>();
		prefab.btn.onClick.AddListener(OnClickItem);
		selectImage = root.FindChildGameObjectRecursively("selected");
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		prefab.OnSelect();
		prefab.OnClickedHandler();
		prefab.OnRefresh();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		prefab.UnSelect();
		prefab.OnRefresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as BagTipAdapterModle;
		prefab.Init(m_Model.item);
		if (BagTipView.Instance != null && BagTipView.Instance.selectItem != null && BagTipView.Instance.selectItem == m_Model.item)
		{
			base.IsSelected = true;
		}
	}
}
