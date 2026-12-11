using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class UnitListView : Form
{
	public Transform _UnitListDetail;

	public UIItemGrid gridUnitList;

	public int CurClickRoleId;

	public Transform removeTip;

	private long pendingRemoveGuid;

	protected override void Awake()
	{
		base.Awake();
		_UnitListDetail.gameObject.SetActive(value: false);
		removeTip.gameObject.SetActive(value: false);
		pendingRemoveGuid = 0L;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		removeTip.gameObject.SetActive(value: false);
		pendingRemoveGuid = 0L;
		ShowScrollViewRaycast(mbShowRaycast: true);
	}

	public void ShowHireDetail(long shopId)
	{
	}

	public void ShowTeamDetail()
	{
		ShowObj(_UnitListDetail, isShow: true);
		List<long> players = WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers();
		SetRTTParamCount(players.Count);
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < players.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(players[i]) is NpcEntity npcEntity)
			{
				UnitInfoItemData unitInfoItemData = new UnitInfoItemData();
				unitInfoItemData.guid = npcEntity.guid;
				if (WorldManager.Instance.IsPlayer(npcEntity.guid))
				{
					unitInfoItemData.roleName = WorldManager.Instance.m_PlayerEntity.m_name;
				}
				else
				{
					unitInfoItemData.roleName = NpcPrototype.GetNameStr(unitInfoItemData.guid);
				}
				unitInfoItemData.unitListType = UnitListType.TeamList;
				unitInfoItemData.mbHired = true;
				list.Add(unitInfoItemData);
			}
		}
		gridUnitList.DataProvider = list;
	}

	public void OnClickScreen()
	{
		ShowScrollViewRaycast(mbShowRaycast: true);
		Form.SafeClose(FormType.FORM_TYPE_SPELL_TIP);
	}

	public void ShowRemoveGuidTip(long guid)
	{
		removeTip.gameObject.SetActive(value: true);
		pendingRemoveGuid = guid;
	}

	public void CancelRemoveGuid()
	{
		removeTip.gameObject.SetActive(value: false);
		pendingRemoveGuid = 0L;
	}

	public void SureRemoveGuid()
	{
		WorldManager.Instance.m_PlayerEntity.m_Team.RemovePlayer(pendingRemoveGuid);
		ShowTeamDetail();
		removeTip.gameObject.SetActive(value: false);
		pendingRemoveGuid = 0L;
	}

	public void OnClickPre(UnitInfoItemSlot slot)
	{
		if (!(slot == null) && slot.itemData != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Team != null && WorldManager.Instance.m_PlayerEntity.m_Team.ExchangePre(slot.itemData.guid))
		{
			ShowTeamDetail();
		}
	}

	public void OnClickNext(UnitInfoItemSlot slot)
	{
		if (!(slot == null) && slot.itemData != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Team != null && WorldManager.Instance.m_PlayerEntity.m_Team.ExchangeNext(slot.itemData.guid))
		{
			ShowTeamDetail();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UNIT_LIST;
	}

	public void OnClickClose()
	{
		OnClickScreen();
		Form.SafeClose(FormType.FORM_TYPE_UNIT_LIST);
	}

	public void ShowScrollViewRaycast(bool mbShowRaycast)
	{
		if (!(gridUnitList != null) || !(gridUnitList.m_scrollView != null))
		{
			return;
		}
		RectTransform viewport = gridUnitList.m_scrollView.viewport;
		if (viewport != null)
		{
			Image component = viewport.GetComponent<Image>();
			if (component != null)
			{
				component.raycastTarget = mbShowRaycast;
			}
		}
	}
}
