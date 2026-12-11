using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class UnitInfoListView : Form
{
	public Transform _UnitInfoListDetail;

	public UIItemGrid gridUnitInfoList;

	private UnitListType curUnitListType;

	private int curShopId;

	private int curShowIndex;

	protected override void Awake()
	{
		base.Awake();
		_UnitInfoListDetail.gameObject.SetActive(value: false);
		curUnitListType = UnitListType.None;
		curShopId = 0;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		curShowIndex = 0;
		MyScrollRect myScrollRect = gridUnitInfoList.m_scrollView as MyScrollRect;
		if (myScrollRect != null)
		{
			myScrollRect.SetMyScrollRect(this);
		}
		ShowScrollViewRaycast(mbShowRaycast: true);
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.UPDATE_ATTRI)
			{
				UnitInfoDetailItemSlotNew unitInfoDetailItemSlotNew = gridUnitInfoList.GetSlot(curShowIndex) as UnitInfoDetailItemSlotNew;
				if (unitInfoDetailItemSlotNew != null)
				{
					unitInfoDetailItemSlotNew.Dirty(isRightNow: true);
				}
			}
			return true;
		}
		return false;
	}

	public void ShowHireDetail(int shopId, long curClickGuid, int curClickRoleIndex)
	{
	}

	public void ShowTeamDetail(long curClickGuid, int curClickRoleIndex)
	{
		ShowObj(_UnitInfoListDetail, isShow: true);
		curUnitListType = UnitListType.TeamList;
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
				unitInfoItemData.mbHired = true;
				list.Add(unitInfoItemData);
			}
		}
		gridUnitInfoList.AutoSelect = false;
		gridUnitInfoList.DataProvider = list;
		gridUnitInfoList.HoriAnchorAtIndexItem(curClickRoleIndex);
		curShowIndex = curClickRoleIndex;
		ShowOnlyOneItem();
	}

	public void OnClickScreen()
	{
		ShowScrollViewRaycast(mbShowRaycast: true);
		Form.SafeClose(FormType.FORM_TYPE_SPELL_TIP);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UNIT_INFO_LIST;
	}

	public void OnClickClose()
	{
		OnClickScreen();
		Form.SafeClose(FormType.FORM_TYPE_UNIT_INFO_LIST);
		UnitListView unitListView = MainUILayer.Instance.PushForm("UnitListViewNew") as UnitListView;
		switch (curUnitListType)
		{
		case UnitListType.HireList:
			unitListView.ShowHireDetail(curShopId);
			break;
		case UnitListType.TeamList:
			unitListView.ShowTeamDetail();
			break;
		}
	}

	public void ShowScrollViewRaycast(bool mbShowRaycast)
	{
		if (!(gridUnitInfoList != null) || !(gridUnitInfoList.m_scrollView != null))
		{
			return;
		}
		RectTransform viewport = gridUnitInfoList.m_scrollView.viewport;
		if (viewport != null)
		{
			Image component = viewport.GetComponent<Image>();
			if (component != null)
			{
				component.raycastTarget = mbShowRaycast;
			}
		}
	}

	public void OnClickLeft()
	{
		if (curShowIndex > 0)
		{
			curShowIndex--;
		}
		ShowOnlyOneItem();
	}

	public void OnClickRight()
	{
		if (curShowIndex < gridUnitInfoList.DataProvider.Count - 1)
		{
			curShowIndex++;
		}
		ShowOnlyOneItem();
	}

	private void ShowOnlyOneItem()
	{
		UnitInfoDetailItemSlotNew[] componentsInChildren = gridUnitInfoList.GetComponentsInChildren<UnitInfoDetailItemSlotNew>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(i == curShowIndex);
			ShowRTT(i, i == curShowIndex);
		}
		gridUnitInfoList.HoriAnchorAtIndexItem(0);
	}
}
