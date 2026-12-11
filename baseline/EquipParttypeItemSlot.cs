using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EquipParttypeItemSlot : UIItemSlot
{
	public UpEquipView upEquipView;

	public EquipParttypeItemData itemData;

	public new Transform name;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<EquipParttypeItemData>();
		if (itemData != null)
		{
			name.GetComponent<Text>().text = itemData.name;
		}
	}

	protected override void OnSelected()
	{
		upEquipView.SelectEquip = this;
		base.OnSelected();
		if (upEquipView.transform.Find("xiangqianDetail").gameObject.activeSelf)
		{
			ClickXiangQianEquip();
		}
		else if (upEquipView.transform.Find("chongzhuDetail").gameObject.activeSelf)
		{
			ClickChongzhuEquip();
		}
		else if (upEquipView.transform.Find("xilianDetail").gameObject.activeSelf)
		{
			ClickXilian();
		}
		else
		{
			if (upEquipView == null || itemData == null)
			{
				return;
			}
			if (upEquipView.isShowCombine)
			{
				if (itemData.equipParttypeId == upEquipView.curCombineEquipParttypeId)
				{
					if (!itemData.mbexpand)
					{
						if (itemData.subTypeIdList.Count > 0)
						{
							upEquipView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
							upEquipView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
						}
						return;
					}
					SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
					if (spellTip != null && !spellTip.IsClosed())
					{
						SpellTip.Instance.OnClickClose();
					}
					upEquipView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: false);
				}
				else
				{
					upEquipView.ShowEquipCombineSubtype(upEquipView.curCombineEquipParttypeId, mbShow: false);
					if (itemData.subTypeIdList.Count > 0)
					{
						upEquipView.ShowEquipCombineSubtype(itemData.equipParttypeId, mbShow: true);
						upEquipView.ClickEquipSubtype(itemData.equipParttypeId, itemData.subTypeIdList[0]);
					}
				}
			}
			else
			{
				upEquipView.SetCurClickWeapon(itemData.weaponItem);
				upEquipView.OnUpdateJinglian();
			}
		}
	}

	public void ClickXilian()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (Item allItem in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true))
		{
			if (allItem.GetItemPro().type != 1)
			{
				continue;
			}
			if (itemData.name == LocalString.title_wuqi)
			{
				if (allItem.GetItemPro().subType == 0)
				{
					list.Add(allItem);
				}
			}
			else if (itemData.name == LocalString.title_fangju && allItem.GetItemPro().subType == 1)
			{
				list.Add(allItem);
			}
		}
		EnhanceItemSlot[] componentsInChildren = upEquipView.transform.Find("xilianDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren[i].gameObject, allowDestroyingAssets: true);
		}
		upEquipView.transform.Find("xilianDetail/EnhanceScrollView/viewMask/Content").GetComponent<UIItemGrid>().DataProvider = list;
		if (list.Count > 0)
		{
			componentsInChildren = upEquipView.transform.Find("xilianDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>();
			StartCoroutine(upEquipView.transform.Find("xilianDetail/EnhanceScrollView").GetComponent<EnhanceScrollView>().Init(componentsInChildren));
		}
	}

	public void ClickChongzhuEquip()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (Item allItem in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true))
		{
			if (allItem.GetItemPro().type != 1)
			{
				continue;
			}
			if (itemData.name == LocalString.title_wuqi)
			{
				if (allItem.GetItemPro().subType == 0)
				{
					list.Add(allItem);
				}
			}
			else if (itemData.name == LocalString.otherequip && allItem.GetItemPro().subType != 0)
			{
				list.Add(allItem);
			}
		}
		EnhanceItemSlot[] componentsInChildren = upEquipView.transform.Find("chongzhuDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren[i].gameObject, allowDestroyingAssets: true);
		}
		upEquipView.transform.Find("chongzhuDetail/EnhanceScrollView/viewMask/Content").GetComponent<UIItemGrid>().DataProvider = list;
		if (list.Count > 0)
		{
			componentsInChildren = upEquipView.transform.Find("chongzhuDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>();
			StartCoroutine(upEquipView.transform.Find("chongzhuDetail/EnhanceScrollView").GetComponent<EnhanceScrollView>().Init(componentsInChildren));
		}
	}

	public void ClickXiangQianEquip()
	{
		upEquipView.transform.Find("xiangqianDetail/materialDetail/line1").gameObject.SetActive(value: false);
		upEquipView.transform.Find("xiangqianDetail/materialDetail/line2").gameObject.SetActive(value: false);
		upEquipView.transform.Find("xiangqianDetail/materialDetail/line3").gameObject.SetActive(value: false);
		upEquipView.transform.Find("xiangqianDetail/materialDetail/line4").gameObject.SetActive(value: false);
		List<UIItemData> dataProvider = new List<UIItemData>();
		upEquipView.transform.Find("xiangqianDetail/materialDetail/materialgrid").GetComponent<UIItemGrid>().DataProvider = dataProvider;
		if (itemData.weaponItem.GetItemPro().quality > 1 && itemData.weaponItem.GetEquip().baoshicount > 0)
		{
			upEquipView.transform.Find("xiangqianDetail/materialDetail/line" + itemData.weaponItem.GetEquip().baoshicount).gameObject.SetActive(value: true);
		}
		List<UIItemData> list = new List<UIItemData>();
		foreach (Item allItem in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true))
		{
			if (allItem.GetItemPro().type == 3 && allItem.GetItemPro().subType == 11)
			{
				list.Add(allItem);
			}
		}
		EnhanceItemSlot[] componentsInChildren = upEquipView.transform.Find("xiangqianDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren[i].gameObject, allowDestroyingAssets: true);
		}
		upEquipView.transform.Find("xiangqianDetail/EnhanceScrollView/viewMask/Content").GetComponent<UIItemGrid>().DataProvider = list;
		if (list.Count > 0)
		{
			componentsInChildren = upEquipView.transform.Find("xiangqianDetail/EnhanceScrollView/viewMask/Content").GetComponentsInChildren<EnhanceItemSlot>();
			StartCoroutine(upEquipView.transform.Find("xiangqianDetail/EnhanceScrollView").GetComponent<EnhanceScrollView>().Init(componentsInChildren));
		}
	}
}
