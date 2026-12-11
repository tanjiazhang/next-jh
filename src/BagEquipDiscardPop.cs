using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagEquipDiscardPop : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI content;

	[SerializeField]
	private Button btnMask;

	[SerializeField]
	private Button btnComfirm;

	[SerializeField]
	private Button btnCancel;

	[SerializeField]
	private BagPartViewNew bagView;

	[SerializeField]
	private EquipPart equipPart;

	[SerializeField]
	private ItemDetailView detailView;

	[SerializeField]
	private ControllerEquipPart equiPartNew;

	private Item curItem;

	private bool isEquiped;

	private void Awake()
	{
		btnComfirm.onClick.AddListener(OnBtnComfirmClicked);
		btnCancel.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
		});
		btnMask.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
		});
	}

	public void OnBtnComfirmClicked()
	{
		if (curItem.equipedNpcId != -1 && TeamManager.Instance.IsInPlayerTeam(curItem.equipedNpcId))
		{
			if (WorldManager.Instance.GetEntity(curItem.equipedNpcId) is NpcEntity npcEntity)
			{
				Item equipItemWithEquipedId = npcEntity.m_itemStorage.GetEquipItemWithEquipedId(curItem);
				if (equipItemWithEquipedId != null)
				{
					npcEntity.m_itemStorage.EquipItem(equipItemWithEquipedId, bOn: false, -1, mbRemove: false, 0L);
					npcEntity.m_itemStorage.RemoveItem(equipItemWithEquipedId, 1);
				}
			}
			curItem.equipedNpcId = -1L;
		}
		if (isEquiped)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(curItem, bOn: false, -1, mbRemove: false, 0L);
		}
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(curItem, 1);
		if (bagView != null)
		{
			bagView.ResetShow();
		}
		base.gameObject.SetActive(value: false);
		if (equipPart != null)
		{
			equipPart.Refresh();
		}
		if (equiPartNew != null)
		{
			equiPartNew.OnRefresh();
		}
		detailView.ShowItem(null);
		if (detailView.bagAttr != null)
		{
			detailView.bagAttr.Refresh();
		}
	}

	public void OnShow(Item item)
	{
		base.gameObject.SetActive(value: true);
		curItem = item;
		string text = LocalString.DiuQiWeiZhuang;
		isEquiped = curItem.GetSlot() < 12;
		if (isEquiped || curItem.equipedNpcId != -1)
		{
			text = LocalString.DiuQiYiZhuang;
		}
		content.SetLocalText(text);
		CommonTipView.Instance.ItemDiscardTip.ShowTip(text, delegate
		{
			OnBtnComfirmClicked();
		});
	}
}
