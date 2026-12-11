using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class FishLootItemShow : MonoBehaviour
{
	public ScrollRect scrollView;

	public FishLootItem prefabItem;

	public Transform content;

	private void Awake()
	{
		prefabItem.SetActivate(active: false);
	}

	private void OnClear()
	{
		for (int i = 0; i < content.childCount; i++)
		{
			content.GetChild(i).gameObject.SetActivate(active: false);
			content.GetChild(i).gameObject.name = "Item(Clone)";
		}
	}

	public void OnInit(List<Loot_items> lootList)
	{
		OnClear();
		for (int i = 0; i < lootList.Count; i++)
		{
			GameObject obj = (content.Find("Item(Clone)") ? content.Find("Item(Clone)").gameObject : Object.Instantiate(prefabItem.gameObject, content));
			obj.SetActivate(active: true);
			obj.name = "Item(Used)";
			FishLootItem component = obj.GetComponent<FishLootItem>();
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(lootList[i].lootItemid);
			component.OnInit(itemPrototype, lootList[i].chance);
		}
	}
}
