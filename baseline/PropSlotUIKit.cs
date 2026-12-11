using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class PropSlotUIKit : MonoSingleton<PropSlotUIKit>
{
	[SerializeField]
	private PropSlotUI[] props;

	private int selectedPit;

	[HideInInspector]
	public UIItemData[] addedItems;

	public CommonTipView.OpenType openType;

	public bool showBag;

	public PropSlotUI[] Props => props;

	public int AddCount
	{
		get
		{
			if (addedItems == null)
			{
				return 0;
			}
			return addedItems.Length;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		props = GetComponentsInChildren<PropSlotUI>();
		for (int i = 0; i < props.Length; i++)
		{
			props[i].SetIndex(i);
		}
		addedItems = new UIItemData[props.Length];
		selectedPit = -1;
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnCommonPropMenuItemClick, OnCommonPropMenuItemClick);
	}

	public long GetXinFa()
	{
		for (int i = 0; i < props.Length; i++)
		{
			if (props[i].m_IsXingFa)
			{
				return props[i].m_XinFaId;
			}
		}
		return 0L;
	}

	public List<Item> GetPropsItems()
	{
		return (from e in props
			select e.Item into e
			where e != null && e.Proto_NOS().subType != 10
			select e).ToList();
	}

	public void ClearAllEvent()
	{
		for (int i = 0; i < props.Length; i++)
		{
			props[i].ClearEvent();
		}
	}

	private void OnCommonPropMenuItemClick(params object[] obj)
	{
		UIItemData uIItemData = obj[0] as UIItemData;
		Item item = uIItemData as Item;
		int itemPit = GetItemPit(item);
		bool flag = itemPit < 0 || itemPit != selectedPit;
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] == null)
			{
				continue;
			}
			Item item2 = addedItems[i] as Item;
			switch (openType)
			{
			case CommonTipView.OpenType.FromLiving:
			case CommonTipView.OpenType.FromArtistry:
				if (item == item2 || i == itemPit)
				{
					addedItems[i] = null;
				}
				break;
			case CommonTipView.OpenType.FromWash:
				if (item == item2 || i == itemPit || item2.Proto_NOS().subType == item.Proto_NOS().subType)
				{
					addedItems[i] = null;
				}
				break;
			}
		}
		if (flag)
		{
			addedItems[selectedPit] = uIItemData;
		}
		ResetSlotsUI();
	}

	public void Clear()
	{
		selectedPit = -1;
		for (int i = 0; i < addedItems.Length; i++)
		{
			addedItems[i] = null;
		}
		ResetSlotsUI();
	}

	public void SetPit(int index)
	{
		selectedPit = index;
	}

	public int GetItemPit(Item item)
	{
		int result = -1;
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null)
			{
				Item item2 = addedItems[i] as Item;
				if (item == item2)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	public void DeductItems(int count = 0)
	{
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null)
			{
				Item item = addedItems[i] as Item;
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, (count <= 0) ? 1 : count);
				if (item.GetOverlap() <= 0)
				{
					addedItems[i] = null;
				}
			}
		}
		List<Item> propsItems = GetPropsItems();
		for (int j = 0; j < propsItems.Count; j++)
		{
			if (propsItems[j] != null)
			{
				Item item2 = propsItems[j];
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2, (count <= 0) ? 1 : count);
				if (item2.GetOverlap() <= 0)
				{
					propsItems[j] = null;
				}
			}
		}
		ResetSlotsUI();
	}

	public void ResetSlotsUI()
	{
		for (int i = 0; i < addedItems.Length; i++)
		{
			props[i].RefreshUI(addedItems[i], fish: false);
		}
	}

	public bool IsPropItemSelected(Item item)
	{
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null)
			{
				Item item2 = addedItems[i] as Item;
				if (item == item2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int GetPropItemPit(Item item)
	{
		int result = -1;
		if (item == null)
		{
			return result;
		}
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null && (addedItems[i] as Item).m_pProtoId == item.m_pProtoId)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void OnPropItemUISelected(Item item)
	{
		for (int i = 0; i < props.Length; i++)
		{
			if (props[i].Item != null && props[i].Item.m_pProtoId == item.m_pProtoId)
			{
				props[i].RefreshUI();
			}
		}
		props[selectedPit].RefreshUI(item);
	}

	public List<Item> GetTypeMaterials(ItemPrototype._SUB_CLASS subtype)
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null)
			{
				Item item = addedItems[i] as Item;
				if ((ItemPrototype._SUB_CLASS)item.GetItemPro().subType == subtype)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<Item> GetTypeMaterials2(ItemPrototype._SUB_CLASS subtype)
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < props.Length; i++)
		{
			if (props[i].Item != null && (ItemPrototype._SUB_CLASS)props[i].Item.Proto_NOS().subType == subtype)
			{
				list.Add(props[i].Item);
			}
		}
		return list;
	}

	public bool HasTypeMaterial(ItemPrototype._SUB_CLASS subtype)
	{
		return GetTypeMaterials(subtype).Count > 0;
	}

	public bool HasTypeMaterial2(ItemPrototype._SUB_CLASS subtype)
	{
		for (int i = 0; i < props.Length; i++)
		{
			if (props[i].Item != null && (ItemPrototype._SUB_CLASS)props[i].Item.Proto_NOS().subType == subtype)
			{
				return true;
			}
		}
		return false;
	}

	public string GetMaterialDes()
	{
		string text = string.Empty;
		int num = 0;
		for (int i = 0; i < addedItems.Length; i++)
		{
			if (addedItems[i] != null)
			{
				Item item = addedItems[i] as Item;
				text += $"{++num}.{Stringlang.GetStr(item.GetItemPro().baseDescId)}";
				text += "\n";
			}
		}
		if (num == 0)
		{
			text = LocalString.noselectmaterial;
		}
		return text;
	}

	private void OnDisable()
	{
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnCommonPropMenuItemClick, OnCommonPropMenuItemClick);
	}
}
