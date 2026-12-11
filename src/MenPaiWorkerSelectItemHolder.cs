using SweetPotato;

public class MenPaiWorkerSelectItemHolder : UIItemSlotHolder
{
	private MenPaiWorkerSelectItemModel m_Model;

	private MenPaiWorkerSelectItem m_Item;

	public override void CollectViews()
	{
		base.CollectViews();
		m_Item = views.GetComponentInChildren<MenPaiWorkerSelectItem>();
		m_Item.InitItem();
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		m_Model = model as MenPaiWorkerSelectItemModel;
		m_Item.RefreshItem(m_Model.npcId);
	}
}
