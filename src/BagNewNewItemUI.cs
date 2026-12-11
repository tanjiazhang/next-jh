using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BagNewNewItemUI : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private BagNewNew bag;

	private GameObject selectGO;

	private GameObject equipGO;

	private Image qualityImg;

	private Image iconImg;

	private Image typeImg;

	private RectTransform nameBg;

	private TextMeshProUGUI nameText;

	private TextMeshProUGUI levelText;

	private TextMeshProUGUI amountText;

	private TextMeshProUGUI jianrenText;

	public bool IsSelected;

	public Button btn;

	public Item data { get; set; }

	private void Awake()
	{
		selectGO = base.transform.FindChildGameObjectRecursively("select");
		equipGO = base.transform.FindChildGameObjectRecursively("equip");
		qualityImg = base.transform.GetChildComponentRecursively<Image>("quality");
		iconImg = base.transform.GetChildComponentRecursively<Image>("icon");
		typeImg = base.transform.GetChildComponentRecursively<Image>("type");
		nameText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
		levelText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("txt_level");
		nameBg = base.transform.GetChildComponentRecursively<RectTransform>("nameBg");
		amountText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("amount");
		jianrenText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("jianren");
	}

	public void OnClickedHandler()
	{
		MPEventArgs e = new MPEventArgs(MPETypes.ON_STORAGE_ITEM_CLICKED);
		if (FabricationView.Initialized())
		{
			Item value = data;
			e.Params.Add(value);
			e.Params.Add(IsSelected);
		}
		else
		{
			Item value = (IsSelected ? data : null);
			e.Params.Add(value);
		}
		MPEventManager.Instance.AddNewEvent(e);
		BagTipView bagTipView = MainUILayer.Instance.TopForm() as BagTipView;
		if (bagTipView != null)
		{
			bagTipView.OnChooseItem(this);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		BagTipView bagTipView = MainUILayer.Instance.TopForm() as BagTipView;
		if (bagTipView.hoverToSelectItem)
		{
			AudioController.PlayBtn("system_renwudian", mbOverlap: true);
			IsSelected = true;
			if (data.IsEquip_NOS && !data.IsEquiped_NOS)
			{
				if (PlayerAttriAndBagView.Instance != null && PlayerAttriAndBagView.Instance.isShowYuShe)
				{
					if (data.GetEquip().subTypeId <= 3)
					{
						bagTipView.JustSetItemDetailPosLeft();
						Item compareItem = null;
						List<Item> presetWeaponItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetWeaponItems();
						for (int i = 0; i < presetWeaponItems.Count; i++)
						{
							if (presetWeaponItems[i].GetEquip().subTypeId == data.GetEquip().subTypeId)
							{
								compareItem = presetWeaponItems[i];
								bagTipView.detail0.ShowItem(data, notPlayer: false, -1, compareItem);
								return;
							}
						}
						bagTipView.detail0.ShowItem(data, notPlayer: false, -1, compareItem);
					}
					else if (data.GetEquip().subTypeId == 43)
					{
						int useConditionWeaponType = data.Proto_NOS().GetUseConditionWeaponType();
						Item compareItem2 = null;
						List<Item> presetBaoWuItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetBaoWuItems();
						for (int j = 0; j < presetBaoWuItems.Count; j++)
						{
							if (presetBaoWuItems[j].Proto_NOS().GetUseConditionWeaponType() == useConditionWeaponType)
							{
								compareItem2 = presetBaoWuItems[j];
								bagTipView.detail0.ShowItem(data, notPlayer: false, -1, compareItem2);
								return;
							}
						}
						bagTipView.detail0.ShowItem(data, notPlayer: false, -1, compareItem2);
					}
				}
				else
				{
					ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(data.GetEquip().partTypeId, (int)data.GetEquip().subTypeId);
					Item compareItem3 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart];
					bagTipView.JustSetItemDetailPosLeft();
					bagTipView.detail0.ShowItem(data, notPlayer: false, -1, compareItem3);
				}
			}
			else if (LearnViewNew.Instance != null && LearnViewNew.Instance.isActiveAndEnabled)
			{
				bagTipView.JustSetItemDetailPosLeft();
				bagTipView.detail0.ShowItem(data);
			}
			else
			{
				bagTipView.ShowItemDetailOnHover(data, Input.mousePosition);
			}
		}
		else if (!AppGame.Instance.m_MobileTest)
		{
			if (data == null)
			{
				CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition);
			}
			else if (data.IsEquip_NOS && !data.IsEquiped_NOS)
			{
				ItemStorage.ItemSlot equipSlotByPart2 = ItemStorage.GetEquipSlotByPart(data.GetEquip().partTypeId, (int)data.GetEquip().subTypeId);
				Item item = null;
				item = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart2] : LearnViewNew.Instance.npcEntity.m_itemStorage.m_ItemLocker[(int)equipSlotByPart2]);
				if (data.Proto_NOS().type == 1 && data.Proto_NOS().subType == 8)
				{
					if (item != null)
					{
						int useConditionWeaponType2 = item.Proto_NOS().GetUseConditionWeaponType();
						int useConditionWeaponType3 = data.Proto_NOS().GetUseConditionWeaponType();
						if (useConditionWeaponType2 == useConditionWeaponType3)
						{
							CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition, item);
						}
						else
						{
							CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition);
						}
					}
					else
					{
						CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition);
					}
				}
				else
				{
					CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition, item);
				}
			}
			else
			{
				CommonTipView.Instance.ShowItemDetailOnHover(data, Input.mousePosition);
			}
		}
		if (JingYuZhuXuanZeView.Instance != null)
		{
			bagTipView.detail0.HideButtons();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		BagTipView bagTipView = MainUILayer.Instance.TopForm() as BagTipView;
		if (bagTipView.hoverToSelectItem)
		{
			IsSelected = false;
			bagTipView.ShowItemDetail(null);
		}
		else
		{
			CommonTipView.Instance.ShowItemDetailOnHover(null, Input.mousePosition);
		}
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public void Init(Item _data)
	{
		data = _data;
		Awake();
		OnRefresh();
	}

	public void OnRefresh()
	{
		if (equipGO != null && data != null)
		{
			equipGO.SetActivate(data.IsEquiped_NOS || MonoSingleton<ShotcutExecuter>.Instance.CheckIsEquped(data.m_pProtoId));
		}
		if (qualityImg != null && data != null)
		{
			qualityImg.sprite = GetIconByQua(data.m_Quality);
		}
		if (iconImg != null && data != null)
		{
			iconImg.sprite = data.Icon_NOS();
		}
		if (typeImg != null && data != null)
		{
			typeImg.SetActivate(active: true);
			if (data.IsEquip_NOS)
			{
				typeImg.sprite = data.WeaponTypeIcon_NOS();
			}
			else
			{
				typeImg.sprite = data.ItemTypeIcon_NOS();
			}
		}
		if (nameText != null && data != null)
		{
			string name_NOS = data.Name_NOS;
			nameText.SetLocalText(name_NOS);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(nameBg);
		if (levelText != null)
		{
			levelText.SetLocalText(data.LevelDes_NOSNew);
		}
		if (FabricationView.m_Instance != null && data.Proto_NOS().type == 3 && data.Proto_NOS().subType <= 3)
		{
			int.TryParse(data.Proto_NOS().miscvalue2.Split('&')[0], out var result);
			jianrenText.SetActivate(result > 0);
			jianrenText.SetLocalText($"{LocalString.jianren}{result}");
		}
		else
		{
			jianrenText.SetActivate(active: false);
		}
		if (FabricationView.m_Instance != null && FabricationView.m_Instance.m_FixedID == data.Proto_NOS().itemId)
		{
			equipGO.SetActivate(active: true);
		}
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			if (data.equipedNpcId != -1)
			{
				bool flag = false;
				if (WorldManager.Instance.GetEntity(data.equipedNpcId) is NpcEntity { m_itemStorage: not null } npcEntity && npcEntity.m_itemStorage.GetEquipItemWithEquipedId(data) != null)
				{
					flag = true;
				}
				if (!flag)
				{
					data.equipedNpcId = -1L;
				}
			}
			if (data.equipedNpcId != -1 && TeamManager.Instance.IsInPlayerTeam(data.equipedNpcId))
			{
				equipGO.SetActivate(active: true);
			}
		}
		if (amountText != null && data != null)
		{
			amountText.SetLocalText(data.Amount_NOS.ToString());
		}
	}

	public void UnSelect()
	{
		IsSelected = false;
	}

	public void OnSelect()
	{
		IsSelected = true;
	}

	public void SetSelectEffect(bool active)
	{
		selectGO.SetActivate(active);
	}
}
