namespace ModSpace;

public class TitleListAdapterHolder : UIItemSlotHolder
{
	public TitleListAdapterModle m_Model;

	public DataGroupItemSlot prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<DataGroupItemSlot>();
	}

	protected override void OnSelected()
	{
		Adapter.SetAllUnSelect();
		base.OnSelected();
		Select();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public void Select()
	{
		prefab?.Refresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as TitleListAdapterModle;
		prefab?.Init(m_Model._Data);
	}
}
