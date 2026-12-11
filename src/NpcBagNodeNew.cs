using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcBagNodeNew : NpcBaseNode
{
	[SerializeField]
	private GameObject[] gos_Show;

	[SerializeField]
	private GameObject go_No;

	[SerializeField]
	private GameObject go_Detail;

	[SerializeField]
	private List<Toggle> toggles;

	[SerializeField]
	private UIItemGrid grid_Item;

	private ItemStorage _npcStorage;

	private int bigType;

	private int smallTypeStart;

	private int smallTypeEnd;

	private void Start()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			toggles[i].onValueChanged.AddListener(OnBagToggleValueChanged);
		}
	}

	protected override void Show()
	{
		base.Show();
		if (_npcStorage == null)
		{
			_npcStorage = base._NpcEntity.m_itemStorage;
		}
		toggles[0].isOn = true;
		OnBagToggleValueChanged(isOn: true);
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		_npcStorage = null;
	}

	private void OnBagToggleValueChanged(bool isOn)
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].isOn)
			{
				switch (i)
				{
				case 0:
					bigType = -1;
					break;
				case 1:
					bigType = 1;
					smallTypeStart = 1;
					smallTypeEnd = 11;
					break;
				case 2:
					bigType = 4;
					smallTypeStart = 1;
					smallTypeEnd = 6;
					break;
				case 3:
					bigType = 3;
					smallTypeStart = 1;
					smallTypeEnd = 24;
					break;
				case 4:
					bigType = 4;
					smallTypeStart = 7;
					smallTypeEnd = 30;
					break;
				case 5:
					bigType = 2;
					smallTypeStart = 1;
					smallTypeEnd = 8;
					break;
				}
				break;
			}
		}
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> allItems = _npcStorage.GetAllItems(IncEqu: true);
		if (bigType == -1)
		{
			list = allItems;
		}
		else
		{
			for (int j = 0; j < allItems.Count; j++)
			{
				Item item = allItems[j] as Item;
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro.type == bigType && itemPro.subType >= smallTypeStart && itemPro.subType <= smallTypeEnd)
				{
					list.Add(item);
				}
			}
		}
		for (int k = 0; k < gos_Show.Length; k++)
		{
			gos_Show[k].SetActive(list.Count > 0);
		}
		gos_Show[gos_Show.Length - 1].SetActive(value: false);
		grid_Item.AutoSelect = true;
		grid_Item.DataProvider = list;
		go_No.SetActive(list.Count <= 0);
		go_Detail.SetActive(list.Count > 0);
	}
}
