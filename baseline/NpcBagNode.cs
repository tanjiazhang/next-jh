using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcBagNode : NpcBaseNode
{
	public List<Toggle> toggles;

	public UIItemGrid grid;

	public ItemDetailView detailView;

	public GameObject bar;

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
		List<UIItemData> allItems = _npcStorage.GetAllItems(IncEqu: false);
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
		grid.DataProvider = list;
		bar.SetActive(list.Count > 0);
		detailView.gameObject.SetActive(value: false);
	}
}
