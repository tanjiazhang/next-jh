using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopHolder : UIItemSlotHolder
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
		PointerInOutClickComponnet.On_MouseClick = OnMouseClick;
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
		gouxuan.sprite = (Adapter as ShopAdapter).shopViewNew.m_GouXuanSprite[Model.Selected ? 1 : 0];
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
		bool active = !Model.isPlayer && Model.m_TempItem.Amount_NOS <= 0 && infoByShopAndItem != null && infoByShopAndItem.isQuota == 1;
		soldout.SetActivate(active);
		if (soldout != null && soldout.IsActive())
		{
			PointerInOutClickComponnet.On_MouseClick = null;
		}
		else
		{
			PointerInOutClickComponnet.On_MouseClick = OnMouseClick;
		}
		string name_NOSNew = tempItem.Name_NOSNew;
		nameText.SetLocalText(name_NOSNew);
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
				amountText.SetLocalText(LocalString.limitbuy, Model.selectedNum, tempItem.Amount_NOS.ToString());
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
				int sellPrice = Model.m_Item.GetSellPrice();
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
				sellPrice += Mathf.CeilToInt((float)sellPrice * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.UpShangDianShouJia, attriResult));
				price.SetLocalText(sellPrice.ToString());
				jiaoyidaoju.sprite = m_YuanBao;
				if ((Adapter as ShopAdapter).shopViewNew.m_JiaoYiItemId != 0)
				{
					jiaoyidaoju.sprite = ItemPrototype.GetIcon((Adapter as ShopAdapter).shopViewNew.m_JiaoYiItemId);
					int m_IsCostAll = 0;
					int m_CostAllCount = 0;
					Dictionary<int, int> costItemDic = ItemPrototype.GetCostItemDic(Model.m_Item.Proto_NOS().itemId, ref m_IsCostAll, ref m_CostAllCount);
					int value;
					if (m_IsCostAll == 1)
					{
						price.SetLocalText(m_CostAllCount.ToString());
					}
					else if (costItemDic.TryGetValue((Adapter as ShopAdapter).shopViewNew.m_JiaoYiItemId, out value))
					{
						price.SetLocalText(value.ToString());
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
			selfCount.SetActivate(!Model.isPlayer);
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
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void OnMouseClick(PointerEventData obj)
	{
		OnClickItem();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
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
				(Adapter as ShopAdapter).SetAllUnSelect();
				Model.Selected = !selected;
			}
			UpdateFromModel(Model);
			ShopViewNew obj = FormManager.Instance.FindStack("ShopViewNew") as ShopViewNew;
			obj.CheckPiLiang(Model);
			obj.RefreshDetails(Model.m_TempItem);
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
