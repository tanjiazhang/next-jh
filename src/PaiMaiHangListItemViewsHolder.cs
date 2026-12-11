using SweetPotato;

public class PaiMaiHangListItemViewsHolder : UIItemSlotHolder
{
	public PaiMaiHangListItem m_PaiMaiHangListItem;

	public override void CollectViews()
	{
		base.CollectViews();
		m_PaiMaiHangListItem = root.GetComponent<PaiMaiHangListItem>();
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_PaiMaiHangListItem.m_ItemIndex = ItemIndex;
		m_PaiMaiHangListItem.m_Model = model as PaiMaiHangListItemModel;
		m_PaiMaiHangListItem.Reset();
	}
}
