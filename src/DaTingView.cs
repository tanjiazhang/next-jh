using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Lists;

public class DaTingView : Form
{
	public static DaTingView Instance;

	public List<Toggle> m_Toggles;

	public TMP_Dropdown m_DropDown;

	public TMP_Dropdown levelDropdown;

	public TMP_Dropdown sortDropdown;

	public TMP_InputField findInput;

	public RectTransform BagSelectNew;

	public RectTransform BagSelectPrefabNew;

	public DaTingViewListItemAdapter m_DaTingViewListItemAdapter;

	public Button btn_daTing;

	public NpcEntity m_FromNpc;

	public GameObject gbLevelShaiXuan;

	public UIItemGrid qualityGrid;

	[HideInInspector]
	public int curLevel;

	private List<Item> allItems = new List<Item>();

	public bool isFullMatch = true;

	public int subtype;

	private Item item;

	private int costMoney;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		curLevel = 0;
		foreach (Toggle toggle in m_Toggles)
		{
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(OnToggle);
		}
		levelDropdown.AddLocalOptions(LocalStringArray.bagtiplevels);
		sortDropdown.AddLocalOptions(LocalStringArray.bagtipsorts);
		levelDropdown.value = 0;
		levelDropdown.onValueChanged.AddListener(delegate
		{
			Refresh();
		});
		sortDropdown.onValueChanged.AddListener(delegate
		{
			Refresh();
		});
		findInput.onValueChanged.AddListener(InpuFeildChance);
		findInput.onSelect.AddListener(InpuFeildOnSelect);
		findInput.onDeselect.AddListener(InpuFeildOnDeselect);
		findInput.onEndEdit.AddListener(InpuFeildOnEndEdit);
		btn_daTing.onClick.AddListener(OnClickDaTing);
	}

	private void OnClickDaTing()
	{
		if (item == null || item.GetItemPro() == null)
		{
			return;
		}
		ItemPrototype itemPro = item.GetItemPro();
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		if (costMoney <= attriResult)
		{
			DaTingInfo daTingInfo = new DaTingInfo();
			daTingInfo.m_FromNpcId = m_FromNpc.guid;
			daTingInfo.m_TargetItemId = item.m_pProtoId;
			NpcEntity npcEntity = null;
			switch ((ItemPrototype._CLASS)itemPro.type)
			{
			case ItemPrototype._CLASS.C_EQUIP:
				if (itemPro.subType == 1)
				{
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.TieJiang);
				}
				else if ((itemPro.subType >= 2) & (itemPro.subType <= 4))
				{
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.FuZhuangShang);
				}
				else if ((itemPro.subType >= 5) & (itemPro.subType <= 8))
				{
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.ShouShiShang);
				}
				break;
			case ItemPrototype._CLASS.C_USEABLE:
				switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
				{
				case ItemPrototype._SUB_CLASS.SC_BELT:
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.ShiFangXiaoEr);
					break;
				case ItemPrototype._SUB_CLASS.SC_PENDANT:
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.YouFangLangZhong);
					break;
				case ItemPrototype._SUB_CLASS.SC_NECKLACE:
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.JiuShang);
					break;
				case ItemPrototype._SUB_CLASS.SC_RING:
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.YiGuanDaiFu);
					break;
				case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.ShuShang);
					break;
				}
				break;
			case ItemPrototype._CLASS.C_MATERIAL:
				if (itemPro.subType == 1)
				{
					npcEntity = WorldManager.Instance.GetShopNpcEntityRandomByType(ShopType.ZaHuoShang);
				}
				break;
			}
			if (npcEntity != null)
			{
				daTingInfo.m_TargetNpcId = npcEntity.guid;
			}
			Singleton<XiaYunLuManager>.Instance.AddDaTing(daTingInfo);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -costMoney);
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.datingsuccess);
		}
		else
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.moneyunsatisfied);
		}
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			findInput.text = "";
		}
		else
		{
			Refresh();
		}
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			findInput.text = "";
		}
	}

	private void InpuFeildOnSelect(string str)
	{
		findInput.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildOnDeselect(string str)
	{
		findInput.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
	}

	private void OnToggle(bool isOn)
	{
		if (isOn)
		{
			SetSelectData();
		}
	}

	public void RefreshByNpc(NpcEntity npcEntity)
	{
		m_FromNpc = npcEntity;
		foreach (ItemPrototype item2 in (from e in DaTingItems.mTemplateList
			where e.Value.id < 50000
			where e.Value.npcId == 0 || e.Value.npcId == m_FromNpc.protoGuid
			select ItemPrototype.GetItemPrototype(e.Value.itemId) into e
			where e != null
			select e).ToList())
		{
			if (item2 != null)
			{
				int num = 10000;
				switch (BaseProbability.GetMinimumValue(item2.levelPro))
				{
				case 0:
					num = 8000;
					break;
				case 1:
					num = 6500;
					break;
				case 2:
					num = 5000;
					break;
				case 3:
					num = 3000;
					break;
				case 4:
					num = 2000;
					break;
				case 5:
					num = 1000;
					break;
				case 6:
					num = 500;
					break;
				}
				if (Random.Range(0, 10000) <= num)
				{
					Item item = new Item();
					item.Create(item2);
					allItems.Add(item);
				}
			}
		}
		SetSelectData();
	}

	public void Refresh()
	{
		List<Item> datas = new List<Item>();
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].gameObject.activeSelf && m_Toggles[i].isOn)
			{
				datas = GetShowItems(i, allItems);
				break;
			}
		}
		datas = CheckFind(datas);
		datas = GetItemsForSort(datas);
		List<DaTingViewListItemModel> list = new List<DaTingViewListItemModel>();
		foreach (Item item in datas)
		{
			list.Add(new DaTingViewListItemModel
			{
				m_ItemProp = item
			});
		}
		m_DaTingViewListItemAdapter.SetItems(list);
		if (list.Count > 0)
		{
			m_DaTingViewListItemAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
		SelectablePanel componentInParent = m_DaTingViewListItemAdapter.GetComponentInParent<SelectablePanel>();
		if (componentInParent != null && componentInParent.CurrentSelection() != m_DaTingViewListItemAdapter)
		{
			componentInParent.CurrentSelection(null);
			componentInParent.FirstSelectable = m_DaTingViewListItemAdapter;
			componentInParent.OnFocus();
		}
	}

	private List<Item> GetItemsForSort(List<Item> items)
	{
		int value = sortDropdown.value;
		bool isAscending = value == 1;
		items.Sort(delegate(Item item1, Item item2)
		{
			if (item1 == null)
			{
				if (item2 != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (item2 == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			int num = BaseProbability.GetMinimumValue(item1.Proto_NOS().levelPro).CompareTo(BaseProbability.GetMinimumValue(item2.Proto_NOS().levelPro));
			if (num != 0)
			{
				if (!isAscending)
				{
					return -num;
				}
				return num;
			}
			int num2 = item1.Proto_NOS().quality.CompareTo(item2.Proto_NOS().quality);
			return (num2 != 0) ? ((!isAscending) ? (-num2) : num2) : 0;
		});
		return items;
	}

	public List<Item> CheckFind(List<Item> datas)
	{
		if (!string.IsNullOrEmpty(findInput.text))
		{
			for (int num = datas.Count - 1; num >= 0; num--)
			{
				if (isFullMatch)
				{
					if (!datas[num].Name_NOS.Equals(findInput.text))
					{
						datas.Remove(datas[num]);
					}
				}
				else if (!datas[num].Name_NOS.Contains(findInput.text))
				{
					datas.Remove(datas[num]);
				}
			}
		}
		return datas;
	}

	private void SetToggleHide(List<Item> allitems)
	{
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			bool active = false;
			switch (i)
			{
			case 0:
				active = true;
				break;
			case 1:
				foreach (Item allitem in allitems)
				{
					ItemPrototype itemPrototype7 = allitem.Proto_NOS();
					if (itemPrototype7.type == 1 && itemPrototype7.subType == 1)
					{
						active = true;
						break;
					}
				}
				break;
			case 2:
				foreach (Item allitem2 in allitems)
				{
					ItemPrototype itemPrototype6 = allitem2.Proto_NOS();
					if (itemPrototype6.type == 1 && ((itemPrototype6.subType >= 2) & (itemPrototype6.subType <= 4)))
					{
						active = true;
						break;
					}
				}
				break;
			case 3:
				foreach (Item allitem3 in allitems)
				{
					ItemPrototype itemPrototype5 = allitem3.Proto_NOS();
					if (itemPrototype5.type == 1 && ((itemPrototype5.subType >= 5) & (itemPrototype5.subType <= 8)))
					{
						active = true;
						break;
					}
				}
				break;
			case 4:
				foreach (Item allitem4 in allitems)
				{
					ItemPrototype itemPrototype4 = allitem4.Proto_NOS();
					if (itemPrototype4.type == 4 && itemPrototype4.subType <= 6)
					{
						active = true;
						break;
					}
				}
				break;
			case 5:
				foreach (Item allitem5 in allitems)
				{
					if (allitem5.Proto_NOS().type == 3)
					{
						active = true;
						break;
					}
				}
				break;
			case 6:
				foreach (Item allitem6 in allitems)
				{
					ItemPrototype itemPrototype3 = allitem6.Proto_NOS();
					if (itemPrototype3.type == 4 && itemPrototype3.subType > 6 && itemPrototype3.subType != 15 && itemPrototype3.subType != 8 && itemPrototype3.subType != 16)
					{
						active = true;
						break;
					}
				}
				break;
			case 7:
				foreach (Item allitem7 in allitems)
				{
					ItemPrototype itemPrototype2 = allitem7.Proto_NOS();
					if (itemPrototype2.type == 4 && (itemPrototype2.subType == 15 || itemPrototype2.subType == 8 || itemPrototype2.subType == 16))
					{
						active = true;
						break;
					}
				}
				break;
			case 8:
				foreach (Item allitem8 in allitems)
				{
					ItemPrototype itemPrototype = allitem8.Proto_NOS();
					if (itemPrototype.type == 4 && itemPrototype.subType == 3)
					{
						active = true;
						break;
					}
				}
				break;
			case 9:
				foreach (Item allitem9 in allitems)
				{
					if (allitem9.Proto_NOS().type == 2)
					{
						active = true;
						break;
					}
				}
				break;
			}
			m_Toggles[i].SetActivate(active);
		}
	}

	private List<Item> GetShowItems(int type, List<Item> allItems)
	{
		List<Item> list = new List<Item>();
		foreach (Item allItem in allItems)
		{
			if (allItem.Proto_NOS() == null)
			{
				continue;
			}
			int minimumValue = BaseProbability.GetMinimumValue(allItem.Proto_NOS().levelPro);
			if (levelDropdown.value == 0 || levelDropdown.value - 1 == minimumValue)
			{
				allItem.InitFilterType();
				if (type == 0)
				{
					list.Add(allItem);
				}
				else if (allItem.filterType == type && allItem.filterTypesubType == subtype)
				{
					list.Add(allItem);
				}
			}
		}
		return list;
	}

	private void SetSelectData()
	{
		int key = 0;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				key = i;
			}
		}
		List<string> data = new List<string>();
		data.AddRange(LocalStringArray.bagtipFilterTitleTypeOfNameDic[key]);
		if (data.Count > BagSelectNew.childCount)
		{
			int num = data.Count - BagSelectNew.childCount;
			for (int j = 0; j < num; j++)
			{
				Object.Instantiate(BagSelectPrefabNew.gameObject, BagSelectNew);
			}
			for (int k = 0; k < BagSelectNew.childCount; k++)
			{
				int index = k;
				Transform child = BagSelectNew.GetChild(k);
				child.SetActivate(active: true);
				TextMeshProUGUI childComponentRecursively = child.GetChildComponentRecursively<TextMeshProUGUI>("Text");
				child.FindChildRecursively("line").SetActivate(active: true);
				childComponentRecursively.SetLocalText(data[k]);
				child.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					RefreshColor(index, data.Count);
					Refresh();
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < BagSelectNew.childCount; num2++)
			{
				int index2 = num2;
				Transform child2 = BagSelectNew.GetChild(num2);
				if (num2 < data.Count)
				{
					child2.SetActivate(active: true);
					TextMeshProUGUI childComponentRecursively2 = child2.GetChildComponentRecursively<TextMeshProUGUI>("Text");
					child2.FindChildRecursively("line").SetActivate(active: true);
					childComponentRecursively2.SetLocalText(data[num2]);
					child2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
					{
						RefreshColor(index2, data.Count);
						Refresh();
					};
				}
				else
				{
					child2.SetActivate(active: false);
				}
			}
		}
		int index3 = data.Count - 1;
		BagSelectNew.GetChild(index3).FindChildRecursively("line").SetActivate(active: false);
		BagSelectNew.GetChild(0).GetComponent<PointerInOutClickComponnet>().On_MouseClick?.Invoke(null);
	}

	private void RefreshColor(int index, int length)
	{
		subtype = index;
		for (int i = 0; i < length; i++)
		{
			TextMeshProUGUI childComponentRecursively = BagSelectNew.GetChild(i).GetChildComponentRecursively<TextMeshProUGUI>("Text");
			Color color;
			if (index == i)
			{
				ColorUtility.TryParseHtmlString("#c89f6f", out color);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#565656", out color);
			}
			childComponentRecursively.color = color;
		}
	}

	public void OnItemSelect(Item mData, int costMoney)
	{
		item = mData;
		this.costMoney = costMoney;
	}

	public void OnCloseClick()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).OnClickClose(isFinishNotClose: true);
		if (!SafeClose())
		{
			Close();
		}
	}
}
