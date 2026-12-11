namespace ModSpace;

public class DataShowAdapterHolder : UIItemSlotHolder
{
	public DataShowAdapterModle m_Model;

	public DBDataSlot prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<DBDataSlot>();
		prefab.btn_Select.onClick.RemoveAllListeners();
		prefab.btn_Select.onClick.AddListener(OnClickItem);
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
		prefab.OnDeselect();
		prefab.Refresh();
	}

	public void Select()
	{
		prefab.Refresh();
		prefab.OnSelect();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as DataShowAdapterModle;
		prefab.Init(m_Model._Data);
	}
}
