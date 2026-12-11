using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MailTalkAdapterHolder : UIItemSlotHolder
{
	public MailTalkAdapterModle m_Model;

	public MailChatItemSlot prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<MailChatItemSlot>();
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
		prefab.OnSelected();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MailTalkAdapterModle;
		prefab.OnReset(m_Model.info);
	}
}
