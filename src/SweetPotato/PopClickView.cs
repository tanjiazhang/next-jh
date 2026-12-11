using System;
using System.Collections.Generic;
using DG.Tweening;

namespace SweetPotato;

public class PopClickView : Form
{
	public DOTweenAnimation m_tweenfileViewTween;

	public DOTweenAnimation m_scrollViewTween;

	public UIItemGrid fileManualGrid;

	private List<UIItemData> lstdata = new List<UIItemData>();

	protected override void Awake()
	{
		base.Awake();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_POP_CLICK_VIEW;
	}

	protected override void OnOpen()
	{
		fileManualGrid._OnSelect = null;
		UIItemGrid uIItemGrid = fileManualGrid;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(ChangeSelect));
		ReadData();
		base.OnOpen();
	}

	protected override void OnReset()
	{
		base.OnReset();
		fileManualGrid.DataProvider = lstdata;
	}

	private void ReadData()
	{
		for (int i = 0; i < DragButton.m_PopList.Count; i++)
		{
			PopClickViewItemSlotData popClickViewItemSlotData = new PopClickViewItemSlotData();
			popClickViewItemSlotData.id = DragButton.m_PopList[i];
			lstdata.Add(popClickViewItemSlotData);
		}
	}

	private void ChangeSelect(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		PopClickViewItemSlotData itemData = selected.GetItemData<PopClickViewItemSlotData>();
		if (itemData != null)
		{
			NpcController npc = WorldManager.Instance.GetNpc(itemData.id);
			if (npc != null)
			{
				OnClickClose();
				npc.OnMouseClick();
			}
		}
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_POP_CLICK_VIEW);
	}
}
