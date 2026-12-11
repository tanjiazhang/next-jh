using SweetPotato;
using UnityEngine;

public class EquipPart : MonoBehaviour
{
	private EquipItemSlotUI[] equipItemSlotUIs;

	[SerializeField]
	private ItemDetailView itemDetail;

	private ItemStorage storage;

	private const int EquipPartStart = 0;

	private const int EquippartEnd = 7;

	private void Awake()
	{
		equipItemSlotUIs = base.transform.GetComponentsInChildren<EquipItemSlotUI>();
	}

	public void InitStorage(ItemStorage storage = null)
	{
		if (this.storage == null)
		{
			this.storage = ((storage != null) ? storage : WorldManager.Instance.m_PlayerEntity.m_itemStorage);
		}
		Refresh();
	}

	public void Refresh()
	{
		if (storage == null)
		{
			storage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		}
		for (int i = 0; i <= 7; i++)
		{
			Item eItem = storage.m_ItemLocker[i];
			equipItemSlotUIs[i].Refresh(eItem, i);
			equipItemSlotUIs[i].itemDetail = itemDetail;
		}
		SetDetailInactive();
	}

	public void SetDetailInactive()
	{
		itemDetail.ShowItem(null);
	}
}
