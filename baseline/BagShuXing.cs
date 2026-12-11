using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagShuXing : MonoBehaviour
{
	public Text count;

	public Text itemname;

	public Text quality;

	public Text value;

	public Text Des1Name;

	public Text Des1Value;

	public Text Des2Name;

	public Text Des2Value;

	public Text[] shuxingname;

	public Text[] shuxingdata;

	public Image icon;

	public Image weaponicon;

	public GameObject empty;

	private Item showingitem;

	public NpcbagContorller BagPartView;

	public Dictionary<AttriType, int> dic = new Dictionary<AttriType, int>();

	public void UseItem()
	{
		if (showingitem.GetItemPro().type == 1)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(showingitem, bOn: true, (int)WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipSlotByPart((ItemEquip.EQUIP_PART)showingitem.GetEquip().partTypeId), mbRemove: false, 0L);
		}
		BagPartView.ShowItems(BagPartView.ShowingType);
	}

	public void UnEquip()
	{
		if (showingitem.GetItemPro().type == 1)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(showingitem, bOn: false, -1, mbRemove: false, 0L);
		}
		BagPartView.ShowItems(BagPartView.ShowingType);
	}

	public void ShowItem(Item item, bool isshow = false)
	{
		showingitem = item;
		if (isshow)
		{
			empty.SetActive(value: true);
			weaponicon.gameObject.SetActive(value: false);
			icon.gameObject.SetActive(value: false);
			dic = FormulaBaseAttri.GetAttriDicByGroupId((int)item.GetItemPro().attributeId);
			itemname.text = ItemPrototype.GetNameStr(item.m_pProtoId);
			value.text = ItemPrototype.GetCost(item.m_pProtoId).ToString();
			quality.text = item.GetItemPro().quality.ToString();
			Des1Value.text = item.GetItemPro().baseDescId.ToString();
			Des1Name.text = item.GetItemPro().useDesc.ToString();
			if (item.GetItemPro().type == 1 && item.GetItemPro().subType == 0)
			{
				weaponicon.gameObject.SetActive(value: true);
				weaponicon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
			}
			else
			{
				icon.gameObject.SetActive(value: true);
				icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
			}
			count.text = item.GetOverlap() + "/" + item.GetItemPro().overlapMax;
			foreach (AttriType key in dic.Keys)
			{
				for (int i = 0; i < dic.Count; i++)
				{
					shuxingname[i].text = key.ToString();
				}
			}
			{
				foreach (int value in dic.Values)
				{
					for (int j = 0; j < dic.Count; j++)
					{
						shuxingdata[j].text = value.ToString();
					}
				}
				return;
			}
		}
		empty.SetActive(value: false);
	}
}
