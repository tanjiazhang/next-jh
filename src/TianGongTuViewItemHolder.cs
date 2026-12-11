using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TianGongTuViewItemHolder : UIItemSlotHolder
{
	public ContentSizeFitter _ContentSizeFitter;

	public GameObject selectGO;

	public GameObject equipGO;

	public Image qualityImg;

	public Image iconImg;

	public Image typeImg;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI amountText;

	public TextMeshProUGUI price;

	public Image jiaoyidaoju;

	public Image gouxuan;

	public float scrollHeight = 520f;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public TianGongTuViewItemModel Model;

	public new TianGongTuViewItemListAdapter Adapter;

	private Sprite m_YuanBao;

	public override void CollectViews()
	{
		base.CollectViews();
		selectGO = root.FindChildGameObjectRecursively("select");
		qualityImg = root.GetChildComponentRecursively<Image>("quality");
		iconImg = root.GetChildComponentRecursively<Image>("icon");
		nameText = root.GetChildComponentRecursively<TextMeshProUGUI>("name");
		typeImg = root.GetChildComponentRecursively<Image>("type");
		amountText = root.GetChildComponentRecursively<TextMeshProUGUI>("amount");
		equipGO = root.FindChildGameObjectRecursively("equip");
		price = root.GetChildComponentRecursively<TextMeshProUGUI>("price");
		jiaoyidaoju = root.GetChildComponentRecursively<Image>("jiaoyidaoju");
		gouxuan = root.GetChildComponentRecursively<Image>("gouxuan");
		m_YuanBao = jiaoyidaoju.sprite;
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		PointerInOutClickComponnet.On_MouseIn = OnMouseIn;
		PointerInOutClickComponnet.On_MouseOut = OnMouseOut;
		PointerInOutClickComponnet.On_MouseClick = OnMouseClick;
		Adapter = root.GetComponentInParent<TianGongTuViewItemListAdapter>();
		selectImage = root.FindChildGameObjectRecursively("select");
		if (selectImage != null)
		{
			selectImage.SetActive(value: false);
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			TianGongTuView.Instance.ShowOrHideDetailPanel();
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			TianGongTuView.Instance.m_ItemDetailView.ShowItem(Model.m_Item);
			TianGongTuView.Instance.m_ItemDetailView.HidePriceAndButtons();
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		Model = model as TianGongTuViewItemModel;
		Item item = Model.m_Item;
		qualityImg.sprite = item.IconBGNotEquip_NOS();
		iconImg.sprite = item.Icon_NOS();
		typeImg.SetActivate(active: true);
		if (item.IsEquip_NOS)
		{
			typeImg.sprite = item.WeaponTypeIcon_NOS();
		}
		else
		{
			typeImg.sprite = item.ItemTypeIcon_NOS();
		}
		nameText.SetLocalText(item.Name_NOS);
		amountText.SetLocalText("x" + item.Amount_NOS);
		equipGO.SetActivate(item.IsEquiped_NOS);
	}

	private void OnMouseClick(PointerEventData obj)
	{
		OnClickItem();
	}

	public override void OnClickItem()
	{
		if (AppGame.Instance.m_MobileTest && TianGongTuView.Instance.CanShowDetail)
		{
			TianGongTuView.Instance.m_ItemDetailView.MobileScrollLimit = scrollHeight;
			TianGongTuView.Instance.ShowOrHideDetailPanel(Model.m_Item);
			TianGongTuView.Instance.m_ItemDetailView.HidePriceAndButtons();
		}
		if (!base.IsSelected)
		{
			base.OnClickItem();
			TianGongTuView.Instance.OnItemSelect(Model.m_Item);
		}
		else
		{
			Adapter.SelectHolder(-1);
			TianGongTuView.Instance.OnItemSelect(null);
		}
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = true;
		}
	}

	public override void UnmarkForRebuild()
	{
		if (_ContentSizeFitter != null)
		{
			_ContentSizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}
}
