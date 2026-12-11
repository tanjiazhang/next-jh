using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiQuestPeiFangAdapterHolder : UIItemSlotHolder
{
	public MenPaiQuestPeiFangAdapterModle m_Model;

	public MenPaiQuestPeiFangPrefab prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<MenPaiQuestPeiFangPrefab>();
		prefab.btn.onClick.AddListener(OnClickItem);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		prefab.OnClick();
		prefab.OnRefresh();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		prefab.OnRefresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiQuestPeiFangAdapterModle;
		prefab.Init(m_Model.data);
	}
}
