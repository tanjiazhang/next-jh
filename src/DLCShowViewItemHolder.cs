using System;
using Com.TheFallenGames.OSA.Core;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DLCShowViewItemHolder : BaseItemViewsHolder
{
	public DLCShowViewItemListAdapter Adapter;

	public DLCShowViewItemModel Data;

	public ContentSizeFitter ContentSizeFitter;

	private Image icon;

	private TextMeshProUGUI name;

	private Button useBtn;

	private Transform selected;

	private Image image_had;

	private Image image_open;

	private Action<DLCShowViewItemHolder> onClickAction;

	public override void CollectViews()
	{
		base.CollectViews();
		icon = root.FindChildRecursively("Image").GetComponent<Image>();
		name = root.FindChildRecursively("name").GetComponent<TextMeshProUGUI>();
		useBtn = root.FindChildRecursively("had").GetComponent<Button>();
		selected = root.FindChildRecursively("select");
		image_had = root.FindChildRecursively("had").GetComponent<Image>();
		image_open = root.FindChildRecursively("gbhave").GetComponent<Image>();
		root.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnPointerClick;
		onClickAction = delegate
		{
			AudioController.PlayBtn("system_renwudian", mbOverlap: true);
			_ = Adapter != null;
		};
	}

	public void OnClick()
	{
		onClickAction?.Invoke(this);
	}

	private void OnPointerClick(PointerEventData data)
	{
		AudioController.PlayBtn("system_renwudian", mbOverlap: true);
		if (!Data.Selected && !Data.isLast)
		{
			Adapter.SetAllUnSelect();
			Data.Selected = true;
			Adapter.ForceUpdateViewsHolderIfVisible(ItemIndex);
			UpdateFromModel(Data);
		}
	}

	public void UpdateFromModel(DLCShowViewItemModel model)
	{
		Data = model;
		if (Data.isLast)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_DLC, "more");
			image_had.SetActivate(active: false);
			image_open.SetActivate(active: false);
			selected.SetActivate(active: false);
			name.SetLocalText("<color=#595959><size=42>" + LocalString.more + "</size></color>");
			return;
		}
		icon.sprite = Tools.GetIconSprite(IconType.IT_DLC, Data.sprite);
		image_had.SetActivate(active: true);
		image_open.SetActivate(active: true);
		image_had.sprite = (model.isHad ? Adapter.sprites_have[0] : Adapter.sprites_have[1]);
		image_open.sprite = (model.isUsed ? Adapter.sprites_open[0] : Adapter.sprites_open[1]);
		selected.SetActivate(model.Selected);
		name.SetLocalText("<color=#f0f0f0><size=46>" + Data.name + "</size></color>");
		if (model.Selected)
		{
			Adapter.showView.SetOpen(this);
			Adapter.showView.ShowDetails(Data);
		}
	}
}
