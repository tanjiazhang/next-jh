using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MailAdapterHolder : UIItemSlotHolder
{
	public MailAdapterModle m_Model;

	public MailRoleItemSlot prefab;

	public override void CollectViews()
	{
		base.CollectViews();
		prefab = views.transform.GetChild(0).GetComponent<MailRoleItemSlot>();
		prefab.btn.onClick.AddListener(OnClickItem);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		Select();
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		AppGame.Instance.WaitFrameDo(1, delegate
		{
			if (prefab != null)
			{
				prefab.Refresh();
			}
		});
	}

	public void Select()
	{
		prefab.OnSelected();
		prefab.Refresh();
	}

	public override void UpdateFromModel(UIItemData modle)
	{
		m_Model = modle as MailAdapterModle;
		prefab.OnInit(m_Model.data);
	}
}
