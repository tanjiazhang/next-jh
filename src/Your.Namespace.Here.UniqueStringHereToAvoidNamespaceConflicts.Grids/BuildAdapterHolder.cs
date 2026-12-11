using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class BuildAdapterHolder : UIItemSlotHolder
{
	public BuildAdapterModle m_Model;

	public BuildPrefab prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<BuildPrefab>();
		selectImage = prefab.select.gameObject;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		Select();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public void Select()
	{
		prefab.Refresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as BuildAdapterModle;
		prefab.OnInit(m_Model.data);
	}
}
