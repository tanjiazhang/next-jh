using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class FaceSetAdapterHolder : UIItemSlotHolder
{
	public FaceSetAdapterModle m_Model;

	public FaceModelItem prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<FaceModelItem>();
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
		m_Model = modle as FaceSetAdapterModle;
		prefab.OnInit(m_Model.m_Item);
	}
}
