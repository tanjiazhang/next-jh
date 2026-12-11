using SweetPotato;

public class ChuZhengMenPaiSelectAdapterHolder : UIItemSlotHolder
{
	private ChuZhengMenPaiSelectAdapterModle m_Model;

	private ChuZhengMenPaiSelectItem m_Item;

	public override void CollectViews()
	{
		base.CollectViews();
		m_Item = views.GetComponent<ChuZhengMenPaiSelectItem>();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as ChuZhengMenPaiSelectAdapterModle;
		if (m_Model.menPaiId == m_Item.MenPaiId)
		{
			m_Item.RefreshSelectState();
		}
		else
		{
			m_Item.InitItem(m_Model.menPaiId);
		}
	}
}
