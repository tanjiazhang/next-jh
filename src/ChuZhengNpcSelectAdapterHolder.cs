using SweetPotato;

public class ChuZhengNpcSelectAdapterHolder : UIItemSlotHolder
{
	private ChuZhengNpcSelectAdapterModle m_Model;

	private ChuZhengNpcSelectItem m_Item;

	public override void CollectViews()
	{
		base.CollectViews();
		m_Item = views.GetComponent<ChuZhengNpcSelectItem>();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as ChuZhengNpcSelectAdapterModle;
		if (m_Item.NpcId == m_Model.npcId)
		{
			m_Item.RefreshSelectState();
		}
		else
		{
			m_Item.InitItem(m_Model.npcId);
		}
	}
}
