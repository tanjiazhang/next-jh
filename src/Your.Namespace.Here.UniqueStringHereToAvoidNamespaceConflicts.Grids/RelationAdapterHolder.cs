using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class RelationAdapterHolder : UIItemSlotHolder
{
	public RelationAdapterModle m_Model;

	public RelationRoleNew prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<RelationRoleNew>();
		selectImage = prefab.selectGO.gameObject;
		prefab.introduceBtn.onClick.RemoveAllListeners();
		prefab.introduceBtn.onClick.AddListener(OnClickItem);
	}

	protected override void OnSelected()
	{
		Adapter.SetAllUnSelect();
		base.OnSelected();
		Select();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public void Select()
	{
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		prefab.Refresh();
		prefab.Select();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as RelationAdapterModle;
		prefab.OnInitNew(m_Model.npcid, m_Model.type, m_Model.compareGuid);
	}
}
