using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class NpcbagContorller : MonoBehaviour
{
	public UIItemGrid m_SuoYouBag;

	public ItemPrototype itemPrototype;

	public int ShowingType;

	public void ShowItems(int type)
	{
		ShowingType = type;
		List<UIItemData> allItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: false);
		List<UIItemData> list = new List<UIItemData>();
		switch (type)
		{
		case 0:
			list = allItems;
			break;
		case 1:
			foreach (Item item7 in allItems)
			{
				if (ItemPrototype.mTemplateList[item7.m_pProtoId].type == 1 && ItemPrototype.mTemplateList[item7.m_pProtoId].subType == 0)
				{
					list.Add(item7);
				}
			}
			break;
		case 2:
			foreach (Item item8 in allItems)
			{
				if (ItemPrototype.mTemplateList[item8.m_pProtoId].type == 1 && ItemPrototype.mTemplateList[item8.m_pProtoId].subType == 1)
				{
					list.Add(item8);
				}
			}
			break;
		case 3:
			foreach (Item item9 in allItems)
			{
				if (ItemPrototype.mTemplateList[item9.m_pProtoId].type == 1 && ItemPrototype.mTemplateList[item9.m_pProtoId].subType > 1)
				{
					list.Add(item9);
				}
			}
			break;
		case 4:
			foreach (Item item10 in allItems)
			{
				if (ItemPrototype.mTemplateList[item10.m_pProtoId].type == 4)
				{
					list.Add(item10);
				}
			}
			break;
		case 5:
			foreach (Item item11 in allItems)
			{
				if (ItemPrototype.mTemplateList[item11.m_pProtoId].type == 3)
				{
					list.Add(item11);
				}
			}
			break;
		case 6:
			foreach (Item item12 in allItems)
			{
				if (ItemPrototype.mTemplateList[item12.m_pProtoId].type == 2)
				{
					list.Add(item12);
				}
			}
			break;
		case 7:
			foreach (Item item13 in allItems)
			{
				if (ItemPrototype.mTemplateList[item13.m_pProtoId].type > 4)
				{
					list.Add(item13);
				}
			}
			break;
		}
		m_SuoYouBag.AutoSelect = true;
		m_SuoYouBag.DataProvider = list;
	}
}
