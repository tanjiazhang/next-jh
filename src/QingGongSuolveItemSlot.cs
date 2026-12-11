using SweetPotato;

public class QingGongSuolveItemSlot : UIItemSlot
{
	public QingGongView qingGongView;

	public QingGongSuolveItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<QingGongSuolveItemData>();
		_ = itemData;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		qingGongView.SelectSlotNode(nIndex);
	}
}
