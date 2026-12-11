using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopStoreViewItemHolder : UIItemSlotHolder
{
	public ContentSizeFitter _ContentSizeFitter;

	public GameObject selectGO;

	public GameObject equipGO;

	public Image qualityImg;

	public Image iconImg;

	public Image typeImg;

	public RectTransform namebg;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI levelText;

	public TextMeshProUGUI amountText;

	public TextMeshProUGUI price;

	public Image jiaoyidaoju;

	public Image gouxuan;

	public TextMeshProUGUI yixuexi;

	public Transform m_YiXueXiBg;

	public TextMeshProUGUI selfCount;

	public Image soldout;

	public PointerInOutClickComponnet PointerInOutClickComponnet;

	public ShopStoreViewItemModel Model;

	public new ShopStoreViewItemListAdapter Adapter;

	private Sprite m_YuanBao;

	public override void CollectViews()
	{
		base.CollectViews();
		selectGO = root.FindChildGameObjectRecursively("select");
		qualityImg = root.GetChildComponentRecursively<Image>("quality");
		iconImg = root.GetChildComponentRecursively<Image>("icon");
		namebg = root.GetChildComponentRecursively<RectTransform>("nameBg");
		nameText = root.GetChildComponentRecursively<TextMeshProUGUI>("name");
		levelText = root.GetChildComponentRecursively<TextMeshProUGUI>("level");
		typeImg = root.GetChildComponentRecursively<Image>("type");
		amountText = root.GetChildComponentRecursively<TextMeshProUGUI>("amount");
		equipGO = root.FindChildGameObjectRecursively("equip");
		price = root.GetChildComponentRecursively<TextMeshProUGUI>("price");
		jiaoyidaoju = root.GetChildComponentRecursively<Image>("jiaoyidaoju");
		gouxuan = root.GetChildComponentRecursively<Image>("gouxuan");
		yixuexi = root.GetChildComponentRecursively<TextMeshProUGUI>("yixuexi");
		m_YiXueXiBg = root.GetChildComponentRecursively<Transform>("YiXueXiBg");
		selfCount = root.GetChildComponentRecursively<TextMeshProUGUI>("selfCount");
		soldout = root.GetChildComponentRecursively<Image>("soldout");
		m_YuanBao = jiaoyidaoju.sprite;
		PointerInOutClickComponnet = root.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet.On_MouseClick = delegate(PointerEventData e)
			{
				OnMouseClick(e);
				OnMouseIn(e);
			};
		}
		else
		{
			PointerInOutClickComponnet.On_MouseIn = OnMouseIn;
			PointerInOutClickComponnet.On_MouseOut = OnMouseOut;
			PointerInOutClickComponnet.On_MouseClick = OnMouseClick;
		}
		Adapter = root.GetComponentInParent<ShopStoreViewItemListAdapter>();
	}

	private void OnMouseOut(PointerEventData obj)
	{
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowItemDetail(null, new Vector2(-210f, 40f));
	}

	private void OnMouseIn(PointerEventData obj)
	{
		CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
		commonTipView.ShowItemDetail(null, new Vector2(-210f, 40f));
		if (RepairView.Instance != null)
		{
			commonTipView.ShowItemDetail(Model.m_TempItem, new Vector2(-650f, 0f), mbFromDaTing: false, showButton: false);
			commonTipView.ShowGbScreen(isShow: false);
		}
		else if (Adapter == ShopStoreViewNew.Instance.m_PlayerBagItemsAdapter)
		{
			commonTipView.ShowItemDetail(Model.m_TempItem, new Vector2(245f, 40f));
		}
		else
		{
			commonTipView.ShowItemDetail(Model.m_TempItem, new Vector2(-210f, 40f));
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		Model = model as ShopStoreViewItemModel;
		if (Model.m_SetCanvasSort)
		{
			Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT);
			if (form != null)
			{
				Canvas component = form.GetComponent<Canvas>();
				if (component != null)
				{
					Canvas orAddComponent = root.GetOrAddComponent<Canvas>();
					orAddComponent.overrideSorting = true;
					orAddComponent.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
					orAddComponent.sortingOrder = component.sortingOrder + 1;
				}
			}
		}
		Item tempItem = Model.m_TempItem;
		levelText.SetLocalText(tempItem.LevelDes_NOSNew);
		selectGO.SetActive(Model.Selected);
		gouxuan.SetActivate(Model.m_PiLiang);
		if (RepairView.Instance != null)
		{
			gouxuan.sprite = RepairView.Instance.m_GouXuanSprite[Model.Selected ? 1 : 0];
		}
		else
		{
			gouxuan.sprite = ShopStoreViewNew.Instance.m_GouXuanSprite[Model.Selected ? 1 : 0];
		}
		qualityImg.sprite = GetIconByQua(tempItem.m_Quality);
		iconImg.sprite = tempItem.Icon_NOS();
		typeImg.SetActivate(active: true);
		if (tempItem.IsEquip_NOS)
		{
			typeImg.sprite = tempItem.WeaponTypeIcon_NOS();
		}
		else
		{
			typeImg.sprite = tempItem.ItemTypeIcon_NOS();
		}
		ShopProto infoByShopAndItem = ShopProto.GetInfoByShopAndItem(Model.shopId, Model.m_TempItem.m_pProtoId);
		soldout.SetActivate(Model.m_TempItem.Amount_NOS <= 0 && infoByShopAndItem != null && infoByShopAndItem.isQuota == 1);
		if (soldout != null && soldout.IsActive())
		{
			PointerInOutClickComponnet.On_MouseClick = null;
		}
		string text = tempItem.Name_NOSNew;
		if (text.Length >= 6)
		{
			nameText.fontSize = 24f;
			text = text.Substring(0, 5) + "\n" + text.Substring(5);
		}
		else
		{
			nameText.fontSize = 27f;
		}
		nameText.SetLocalText(text);
		LayoutRebuilder.ForceRebuildLayoutImmediate(namebg);
		if (Model.isPlayer)
		{
			amountText.SetLocalText(tempItem.Amount_NOS.ToString());
		}
		else
		{
			bool flag = false;
			if (infoByShopAndItem != null && infoByShopAndItem.isQuota == 1)
			{
				flag = true;
			}
			if (!Model.m_PiLiang)
			{
				if (flag)
				{
					amountText.SetLocalText(LocalString.limitbuy, tempItem.Amount_NOS.ToString());
				}
				else
				{
					amountText.SetLocalText(tempItem.Amount_NOS.ToString());
				}
			}
			else if (flag)
			{
				amountText.SetLocalText(LocalString.limitbuy2, Model.selectedNum, tempItem.Amount_NOS.ToString());
			}
			else
			{
				amountText.SetLocalText(Model.selectedNum + "/" + tempItem.Amount_NOS);
			}
		}
		if (Model.isPlayer)
		{
			if (Model.m_Item != null)
			{
				if (RepairView.Instance != null)
				{
					price.SetLocalText(Model.m_Item.RepairPrice().ToString());
				}
				else
				{
					int sellPrice = Model.m_Item.GetSellPrice();
					int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
					sellPrice += Mathf.CeilToInt((float)sellPrice * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpShangDianShouJia, attriResult));
					price.SetLocalText(sellPrice.ToString());
					jiaoyidaoju.sprite = m_YuanBao;
					if (ShopStoreViewNew.Instance.m_JiaoYiItemId != 0)
					{
						jiaoyidaoju.sprite = ItemPrototype.GetIcon(ShopStoreViewNew.Instance.m_JiaoYiItemId);
						int m_IsCostAll = 0;
						int m_CostAllCount = 0;
						Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(Model.m_Item.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
						int value;
						if (m_IsCostAll == 1)
						{
							price.SetLocalText(m_CostAllCount.ToString());
						}
						else if (costItemDic.TryGetValue(ShopStoreViewNew.Instance.m_JiaoYiItemId, out value))
						{
							price.SetLocalText(value.ToString());
						}
					}
				}
			}
		}
		else if (Model.m_ShopStoreItemData != null)
		{
			price.SetLocalText(Model.m_ShopStoreItemData.Price.ToString());
			jiaoyidaoju.sprite = m_YuanBao;
			if (Model.m_ShopStoreItemData.costItemId > 0)
			{
				price.SetLocalText(Model.m_ShopStoreItemData.costItemCount.ToString());
				jiaoyidaoju.sprite = ItemPrototype.GetIcon(Model.m_ShopStoreItemData.costItemId);
			}
		}
		else if (Model.m_Item != null)
		{
			price.SetLocalText(Model.m_ShopStoreItemData.Price.ToString());
			jiaoyidaoju.sprite = m_YuanBao;
		}
		TMP_CharacterInfo[] characterInfo = price.GetTextInfo(price.text).characterInfo;
		jiaoyidaoju.rectTransform.anchoredPosition = characterInfo[0].topLeft + new Vector3(-3f, 8f, 0f);
		jiaoyidaoju.rectTransform.localPosition = characterInfo[0].topLeft + new Vector3(-78f, 28f, 0f);
		jiaoyidaoju.SetLayoutDirty();
		equipGO.SetActivate(active: false);
		if (yixuexi != null)
		{
			yixuexi.SetLocalText("");
			m_YiXueXiBg.SetActivate(active: false);
			if (((tempItem.Proto_NOS().type == 4 && tempItem.Proto_NOS().subType == 7) || (tempItem.Proto_NOS().type == 4 && tempItem.Proto_NOS().subType == 8) || (tempItem.Proto_NOS().type == 4 && tempItem.Proto_NOS().subType == 17)) && WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(tempItem.m_pProtoId))
			{
				yixuexi.SetLocalText(LocalString.learnt5);
				m_YiXueXiBg.SetActivate(active: true);
			}
		}
		if (selfCount != null)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(tempItem.m_pProtoId) > 0)
			{
				selfCount.SetLocalText(LocalString.have, WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(tempItem.m_pProtoId));
			}
			else
			{
				selfCount.SetLocalText("");
			}
		}
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG/道具框-";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void OnMouseClick(PointerEventData obj)
	{
		if (Model.m_TempItem.Amount_NOS > 0)
		{
			if (Model.m_PiLiang)
			{
				Model.Selected = !Model.Selected;
				Model.selectedNum = (Model.Selected ? Model.m_TempItem.Amount_NOS : 0);
			}
			else
			{
				bool selected = Model.Selected;
				Adapter.SetAllUnSelect();
				Model.Selected = !selected;
			}
			UpdateFromModel(Model);
			if (ShopStoreViewNew.Instance != null)
			{
				ShopStoreViewNew.Instance.CheckPiLiang(Adapter, Model);
			}
			if (RepairView.Instance != null)
			{
				RepairView.Instance.CheckPiLiang(Adapter);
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
