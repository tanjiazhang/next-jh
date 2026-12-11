using SweetPotato;
using UnityEngine;

public class NpcAttributeNode : NpcBaseNode
{
	[Header("装备UI")]
	public EquipPart equipPart;

	public ItemDetailView itemView;

	public bool showed;

	private ItemStorage _npcStorage;

	private const int equipStart = 0;

	private const int equipEnd = 7;

	protected override void Show()
	{
		base.Show();
		if (!showed)
		{
			if (_npcStorage == null)
			{
				_npcStorage = base._NpcEntity.m_itemStorage;
			}
			CloseDetail();
			equipPart.InitStorage(_npcStorage);
			equipPart.Refresh();
			showed = true;
		}
	}

	private void CloseDetail()
	{
		itemView.gameObject.SetActive(value: false);
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		_npcStorage = null;
		showed = false;
		CloseDetail();
	}
}
