using SweetPotato;

public class TianGongTuViewItemModel : UIItemData
{
	public Item m_Item;

	public bool Selected;

	public bool HasPendingSizeChange { get; set; }

	public TianGongTuViewItemModel()
	{
		HasPendingSizeChange = true;
	}
}
