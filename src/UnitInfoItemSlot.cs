using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class UnitInfoItemSlot : UIItemSlot
{
	public UnitListView unitListView;

	private static float changeToReverseTime = 0.8f;

	private NpcEntity m_Entity;

	public UnitInfoItemData itemData;

	public Text roleName;

	public Text hpText;

	public Text mpText;

	public RawImage rttImage;

	public Transform hirePart;

	public Transform hiredIcon;

	public Transform btnHire;

	public Transform moneyPart;

	public Text moneyText;

	public Transform btnManual;

	public Transform gbbtnTeam;

	public Button btnTiChu;

	public Button btnFollow;

	public Button btnCancelFollow;

	public Button btnPre;

	public Button btnNext;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<UnitInfoItemData>();
		m_Entity = WorldManager.Instance.GetEntity(itemData.guid) as NpcEntity;
		if (m_Entity == null)
		{
			DebugManager.ExDebugLogError("m_Entity is null！！！");
		}
		if (hirePart != null)
		{
			hirePart.gameObject.SetActive(itemData.unitListType == UnitListType.HireList);
			btnHire.gameObject.SetActive(!itemData.mbHired && itemData.unitListType == UnitListType.HireList);
			if (btnHire.gameObject.activeInHierarchy)
			{
				btnHire.transform.Find("Text").GetComponent<Text>().SetLocalText(LocalString.hire, itemData.hireCost.ToString());
				NpcPrototype.GetInfoById(itemData.guid);
			}
			if (moneyPart != null)
			{
				moneyPart.gameObject.SetActive(value: false);
			}
			if (moneyText != null)
			{
				moneyText.gameObject.SetActive(!itemData.mbHired && itemData.unitListType == UnitListType.HireList);
				moneyText.SetLocalText(LocalString.hireCost, itemData.hireCost);
			}
			if (hiredIcon != null)
			{
				hiredIcon.gameObject.SetActive(itemData.mbHired && itemData.unitListType == UnitListType.HireList);
			}
		}
		if (btnManual != null)
		{
			bool active = itemData.unitListType == UnitListType.TeamList && itemData.guid != WorldManager.Instance.m_PlayerEntity.m_Team.m_questFollowNpc && itemData.guid != WorldManager.Instance.m_PlayerEntity.guid;
			btnManual.gameObject.SetActive(active);
		}
		if (roleName != null)
		{
			roleName.gameObject.SetActive(value: true);
			roleName.text = itemData.roleName;
		}
		int attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		int attriResult2 = m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
		if (hpText != null)
		{
			hpText.gameObject.SetActive(value: true);
			hpText.text = LocalStringArray.m_AttrName[0] + " " + $"<color=#ffffff>{attriResult.ToString()}</color>";
		}
		if (mpText != null)
		{
			mpText.gameObject.SetActive(value: true);
			mpText.text = LocalStringArray.m_AttrName[1] + " " + $"<color=#ffffff>{attriResult2.ToString()}</color>";
		}
		if (gbbtnTeam != null)
		{
			gbbtnTeam.gameObject.SetActive(value: false);
		}
		if (rttImage != null)
		{
			int modelId = ((itemData.guid != WorldManager.Instance.m_PlayerEntity.guid) ? m_Entity.m_NpcPrototypeBase.modelid : 0);
			if (unitListView != null)
			{
				RTTManager.Instance.DrawImage(unitListView, rttImage, modelId, nIndex);
			}
		}
	}

	public void OnClickBtnDetail()
	{
		if (itemData == null || itemData.guid == 0L)
		{
			return;
		}
		switch (itemData.unitListType)
		{
		case UnitListType.HireList:
			if (itemData.shopId != 0)
			{
				if (unitListView != null)
				{
					unitListView.OnClickClose();
				}
				(MainUILayer.Instance.PushForm("UnitInfoListView") as UnitInfoListView).ShowHireDetail(itemData.shopId, itemData.guid, nIndex);
			}
			break;
		case UnitListType.TeamList:
			if (unitListView != null)
			{
				unitListView.OnClickClose();
			}
			(MainUILayer.Instance.PushForm("UnitInfoListView") as UnitInfoListView).ShowTeamDetail(itemData.guid, nIndex);
			break;
		}
	}

	public void OnClickManual()
	{
		if (itemData == null || itemData.guid == 0L || itemData.unitListType != UnitListType.TeamList)
		{
			return;
		}
		List<UIItemSlot> itemSlots = mItemGrid.GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			UnitInfoItemSlot unitInfoItemSlot = itemSlots[i] as UnitInfoItemSlot;
			if (!(unitInfoItemSlot == null) && unitInfoItemSlot.itemData != null)
			{
				unitInfoItemSlot.OnClickCancel();
			}
		}
		OnClickItemWithoutSound();
		btnManual.gameObject.SetActive(value: false);
		gbbtnTeam.gameObject.SetActive(value: true);
		if (!WorldManager.Instance.IsPlayer(itemData.guid))
		{
			if (btnTiChu != null)
			{
				Tools.SetChildrenButtonInteractable(btnTiChu.transform, !WorldManager.Instance.m_PlayerEntity.m_Team.allHeroinIdList.Contains(itemData.guid));
			}
			Tools.SetChildrenButtonInteractable(btnFollow.transform, WorldManager.Instance.m_PlayerEntity.m_Team.GetFollowNpc() != itemData.guid);
			Tools.SetChildrenButtonInteractable(btnCancelFollow.transform, WorldManager.Instance.m_PlayerEntity.m_Team.GetFollowNpc() == itemData.guid);
			btnPre.interactable = WorldManager.Instance.m_PlayerEntity.m_Team.CanBeExchangePre(itemData.guid);
			btnNext.interactable = WorldManager.Instance.m_PlayerEntity.m_Team.CanBeExchangeNext(itemData.guid);
		}
		else
		{
			if (btnTiChu != null)
			{
				Tools.SetChildrenButtonInteractable(btnTiChu.transform, mbInteractable: false);
			}
			Tools.SetChildrenButtonInteractable(btnFollow.transform, mbInteractable: false);
			Tools.SetChildrenButtonInteractable(btnCancelFollow.transform, mbInteractable: false);
			btnPre.interactable = WorldManager.Instance.m_PlayerEntity.m_Team.CanBeExchangePre(itemData.guid);
			btnNext.interactable = WorldManager.Instance.m_PlayerEntity.m_Team.CanBeExchangeNext(itemData.guid);
		}
	}

	public void OnClickCancel()
	{
		if (itemData != null && itemData.guid != 0L)
		{
			gbbtnTeam.gameObject.SetActive(value: false);
			btnManual.gameObject.SetActive(itemData.guid != WorldManager.Instance.m_PlayerEntity.guid && itemData.unitListType == UnitListType.TeamList);
		}
	}

	public void OnClickRemove()
	{
		if (itemData != null && itemData.guid != 0L && unitListView != null)
		{
			unitListView.ShowRemoveGuidTip(itemData.guid);
		}
	}

	public void OnClickFollow()
	{
		if (itemData != null && itemData.guid != 0L)
		{
			WorldManager.Instance.m_PlayerEntity.m_Team.Follow(itemData.guid);
			if (unitListView != null)
			{
				unitListView.ShowTeamDetail();
			}
		}
	}

	public void OnClickCancelFollow()
	{
		if (itemData != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_Team.CancelNpcFollow();
			if (unitListView != null)
			{
				unitListView.ShowTeamDetail();
			}
		}
	}

	public void OnClickPre()
	{
		if (itemData.unitListType == UnitListType.TeamList && unitListView != null)
		{
			unitListView.OnClickPre(this);
		}
	}

	public void OnClickNext()
	{
		if (itemData.unitListType == UnitListType.TeamList && unitListView != null)
		{
			unitListView.OnClickNext(this);
		}
	}

	public void OnClickHire()
	{
	}
}
