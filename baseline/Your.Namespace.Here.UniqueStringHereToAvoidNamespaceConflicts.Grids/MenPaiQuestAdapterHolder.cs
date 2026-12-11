using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiQuestAdapterHolder : UIItemSlotHolder
{
	public MenPaiQuestAdapterModle m_Model;

	public MenPaiQuestPrefab item;

	public override void CollectViews()
	{
		base.CollectViews();
		item = views.GetComponentInChildren<MenPaiQuestPrefab>();
		item.InitItem();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MenPaiQuestAdapterModle;
		item.RefreshItem(m_Model.data);
	}
}
