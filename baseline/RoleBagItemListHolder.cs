using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RoleBagItemListHolder : UIItemSlotHolder
{
	public ContentSizeFitter _ContentSizeFitter;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public RoleBagItemListModel Model;

	public new RoleBagItemListAdapter Adapter;

	public RoleBagItemSlot m_RoleBagItemSlot;

	public override void CollectViews()
	{
		base.CollectViews();
		m_RoleBagItemSlot = root.GetOrAddComponent<RoleBagItemSlot>();
		m_RoleBagItemSlot.Init(root);
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet.On_MouseIn = OnMouseIn;
			PointerInOutClickComponnet.On_MouseOut = OnMouseOut;
			PointerInOutClickComponnet.On_MouseClickLeft = OnMouseClickLeft;
			PointerInOutClickComponnet.On_MouseClickRight = OnMouseClickRight;
		}
		else
		{
			PointerInOutClickComponnet.On_MouseClick = OnMouseClickLeft;
		}
		Adapter = root.GetComponentInParent<RoleBagItemListAdapter>();
		if (Adapter != null)
		{
			m_RoleBagItemSlot.m_GouXuanSprite = Adapter.m_GouXuanSprite;
		}
		selectImage = root.FindChildGameObjectRecursively("select");
		if (selectImage != null)
		{
			selectImage.SetActive(value: false);
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		Model = model as RoleBagItemListModel;
		m_RoleBagItemSlot.UpdateFromModel(Model);
		if (BagView_mobile.Instance != null && BagView_mobile.Instance.m_SelectItem != null && BagView_mobile.Instance.m_SelectItem == Model.m_Item && BagView_mobile.Instance.fromHideTog)
		{
			base.IsSelected = true;
		}
	}

	public static Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (Model != null && Model.m_Item != null && Adapter != null && Adapter.m_RoleBag != null)
		{
			Adapter.m_RoleBag.OnItemHover(null);
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (Model != null && Model.m_Item != null)
		{
			if (Adapter != null && Adapter.m_RoleBag != null)
			{
				Adapter.m_RoleBag.isSeen = true;
			}
			AudioController.PlayBtn("system_renwudian", mbOverlap: true);
			if (Adapter != null && Adapter.m_RoleBag != null)
			{
				Adapter.m_RoleBag.OnItemHover(Model.m_Item);
			}
			UpdateFromModel(Model);
		}
	}

	public void OnMouseClickRight(PointerEventData obj)
	{
		if (Model != null && Model.m_Item != null && !Model.m_Item.isIllustratedHandbook)
		{
			if (Adapter != null && Adapter.m_RoleBag != null && Adapter.m_RoleBag.m_ItemDetailView0.showingitem == null)
			{
				Adapter?.m_RoleBag.m_ItemDetailView0.ShowItem(null);
				Adapter?.m_RoleBag.m_ItemDetailView0.ShowItem(Model.m_Item);
			}
			if (Adapter != null && Adapter.m_RoleBag != null)
			{
				Adapter.m_RoleBag.m_ItemDetailView0.btn_Use.onClick.Invoke();
			}
		}
	}

	public void OnMouseClick(PointerEventData obj)
	{
		if (Model != null && Model.m_Item != null)
		{
			OnClickItem();
		}
	}

	public void OnMouseClickLeft(PointerEventData obj)
	{
		if (Model.m_Item != null)
		{
			OnClickItem();
			if (BagView_mobile.Instance != null)
			{
				BagView_mobile.Instance.isSeen = true;
			}
		}
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = true;
		}
		rootLayoutElement.preferredWidth = views.rect.width;
		rootLayoutElement.preferredHeight = views.rect.height;
	}

	public override void UnmarkForRebuild()
	{
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}

	private bool CanDiscard(ItemPrototype prototype)
	{
		return prototype.type != 2;
	}

	public override void OnClickItem()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.ItemSelected);
		if (Model.m_Item == null)
		{
			return;
		}
		Model.m_Item.isNewAdd = false;
		if (Model.m_PiLiang)
		{
			if (CanDiscard(Model.m_Item.GetItemPro()))
			{
				Model.Selected = !Model.Selected;
			}
			else
			{
				Model.Selected = false;
			}
		}
		if (!base.IsSelected)
		{
			base.OnClickItem();
			if (Adapter != null)
			{
				if (Adapter.m_RoleBag != null)
				{
					Adapter.m_RoleBag.OnItemSelect(Model.m_Item);
				}
				else if (BagView_mobile.Instance != null)
				{
					BagView_mobile.Instance.OnItemSelect(Model.m_Item);
				}
			}
			e.Params.Add(this);
		}
		else
		{
			Adapter.SelectHolder(-1);
			if (Adapter != null)
			{
				if (Adapter.m_RoleBag != null)
				{
					Adapter.m_RoleBag.OnItemSelect(null);
				}
				else if (BagView_mobile.Instance != null)
				{
					BagView_mobile.Instance.OnItemSelect(null);
				}
			}
			e.Params.Add(null);
		}
		m_RoleBagItemSlot.UpdateFromModel(Model);
		MPEventManager.Instance.AddNewEvent(e);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		m_RoleBagItemSlot.UpdateFromModel(Model);
	}
}
