using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiEntrustAdapterHolder : UIItemSlotHolder
{
	public MenPaiEntrustAdapterModle m_Model;

	public MenPaiEntrustPrefab prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<MenPaiEntrustPrefab>();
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
		prefab.OnRefresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiEntrustAdapterModle;
		prefab.OnInit(m_Model.data);
	}
}
