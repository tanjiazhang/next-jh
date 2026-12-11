namespace ModSpace;

public class DataListAdapterHolder : UIItemSlotHolder
{
	public DataListAdapterModle m_Model;

	public ReflectListGridInnerSlot prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<ReflectListGridInnerSlot>();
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
	}

	public void Select()
	{
		prefab.Refresh();
		prefab.OnSelect();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as DataListAdapterModle;
		prefab.Init(m_Model._Data);
	}
}
