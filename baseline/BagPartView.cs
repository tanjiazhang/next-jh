using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagPartView : MonoBehaviour
{
	public UIItemGrid bagitemgrid;

	public ItemDetailView detailPanel;

	public int ShowingType = -1;

	public Button itemDetailMask;

	public GameObject go_No;

	public List<Toggle> toggles;

	private void Awake()
	{
		ShowingType = -1;
		itemDetailMask.onClick.AddListener(delegate
		{
			detailPanel.gameObject.SetActive(value: false);
			itemDetailMask.gameObject.SetActive(value: false);
		});
		for (int num = 0; num < toggles.Count; num++)
		{
			toggles[num].onValueChanged.RemoveAllListeners();
			toggles[num].onValueChanged.AddListener(OnToggleValueChange);
		}
	}

	private void Start()
	{
	}

	public void Open()
	{
		if (ShowingType < 0)
		{
			toggles[0].transform.GetComponentInParent<ToggleGroup>().allowSwitchOff = true;
			for (int i = 0; i < toggles.Count; i++)
			{
				toggles[i].isOn = false;
			}
			toggles[0].isOn = true;
			toggles[0].transform.GetComponentInParent<ToggleGroup>().allowSwitchOff = false;
		}
		itemDetailMask.gameObject.SetActive(value: false);
	}

	private void OnToggleValueChange(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				ShowItems(i);
				break;
			}
		}
	}

	public void Reselect()
	{
		ShowingType = Mathf.Clamp(ShowingType, 0, toggles.Count - 1);
		toggles[ShowingType].onValueChanged.Invoke(arg0: true);
	}

	public void ShowItems(int type)
	{
		detailPanel.gameObject.SetActive(value: false);
		ShowingType = type;
		List<UIItemData> allItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true);
		List<UIItemData> list = new List<UIItemData>();
		switch (type)
		{
		case 0:
			list = allItems;
			break;
		case 1:
			foreach (Item item8 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item8.m_pProtoId];
				if (itemPrototype.type == 1 && itemPrototype.subType == 1)
				{
					list.Add(item8);
				}
			}
			break;
		case 2:
			foreach (Item item9 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item9.m_pProtoId];
				if (itemPrototype.type == 1 && ((itemPrototype.subType >= 2) & (itemPrototype.subType <= 4)))
				{
					list.Add(item9);
				}
			}
			break;
		case 3:
			foreach (Item item10 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item10.m_pProtoId];
				if (itemPrototype.type == 1 && ((itemPrototype.subType >= 5) & (itemPrototype.subType <= 8)))
				{
					list.Add(item10);
				}
			}
			break;
		case 4:
			foreach (Item item11 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item11.m_pProtoId];
				if (itemPrototype.type == 4 && itemPrototype.subType <= 6)
				{
					list.Add(item11);
				}
			}
			break;
		case 5:
			foreach (Item item12 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item12.m_pProtoId];
				if (itemPrototype.type == 3)
				{
					list.Add(item12);
				}
			}
			break;
		case 6:
			foreach (Item item13 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item13.m_pProtoId];
				if (itemPrototype.type == 4 && itemPrototype.subType > 6 && itemPrototype.subType != 15 && itemPrototype.subType != 8 && itemPrototype.subType != 16)
				{
					list.Add(item13);
				}
			}
			break;
		case 7:
			foreach (Item item14 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item14.m_pProtoId];
				if (itemPrototype.type == 4 && (itemPrototype.subType == 15 || itemPrototype.subType == 8 || itemPrototype.subType == 16))
				{
					list.Add(item14);
				}
			}
			break;
		case 8:
			foreach (Item item15 in allItems)
			{
				ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item15.m_pProtoId];
				if (itemPrototype.type == 2)
				{
					list.Add(item15);
				}
			}
			break;
		}
		bagitemgrid.AutoSelect = true;
		bagitemgrid.DataProvider = list;
		go_No.SetActive(list.Count <= 0);
		detailPanel.ShowItem(null);
	}
}
