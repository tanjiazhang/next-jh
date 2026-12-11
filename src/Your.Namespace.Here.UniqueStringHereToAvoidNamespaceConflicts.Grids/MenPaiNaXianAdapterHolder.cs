using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiNaXianAdapterHolder : UIItemSlotHolder
{
	public MenPaiNaXianAdapterModle m_Model;

	public MenPaiNaXianNpcPrefab prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<MenPaiNaXianNpcPrefab>();
		prefab.btn.onClick.AddListener(OnClickItem);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		prefab.OnClick();
		prefab.OnSelected();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		prefab.UnSelect();
		prefab.OnSelected();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiNaXianAdapterModle;
		prefab.OnInit(m_Model.npcId, (Adapter as MenPaiNaXianAdapter).isTarget);
	}
}
