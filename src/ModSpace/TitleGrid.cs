using System.Collections.Generic;
using Excalibur;

namespace ModSpace;

public class TitleGrid : UIModItemGrid
{
	public void OnInit()
	{
	}

	public void Refresh(UIItemData editorData)
	{
		List<UIItemData> list = new List<UIItemData>();
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
		{
			list.Add(editorData);
			QuestPrototype questPrototype = editorData as QuestPrototype;
			while (questPrototype.next_quest_id != 0L)
			{
				questPrototype = QuestPrototype.GetInfoById(questPrototype.next_quest_id);
				if (questPrototype == null)
				{
					break;
				}
				list.Add(questPrototype);
			}
			break;
		}
		case ModelSetType.Dialogue:
		{
			Dialoguelist dialoguelist = editorData as Dialoguelist;
			Dialoguelist.mTemplateGroupList.TryGetValue(dialoguelist.groupId, out var value4);
			foreach (Dialoguelist item in value4)
			{
				list.Add(item);
			}
			break;
		}
		case ModelSetType.Npc:
		case ModelSetType.Item:
		case ModelSetType.YedScript:
		case ModelSetType.AreaTrigger:
			list.Add(editorData);
			break;
		case ModelSetType.Shop:
		{
			ShopProto shopProto = editorData as ShopProto;
			ShopProto.mTemplateGroupList.TryGetValue(shopProto.groupId, out var value3);
			foreach (ShopProto item2 in value3.list)
			{
				list.Add(item2);
			}
			break;
		}
		case ModelSetType.LootItem:
		{
			LootItem lootItem = editorData as LootItem;
			LootItem.mTemplateGroupList.TryGetValue(lootItem.groupId, out var value2);
			foreach (LootItem item3 in value2.list)
			{
				list.Add(item3);
			}
			break;
		}
		case ModelSetType.WordEntryItem:
		{
			WordEntry wordEntry = editorData as WordEntry;
			WordEntry.mTemplateGroupList.TryGetValue(wordEntry.groupId, out var value);
			foreach (WordEntry item4 in value.list)
			{
				list.Add(item4);
			}
			break;
		}
		}
		foreach (UIModItemSlot itemSlot in GetItemSlots())
		{
			(itemSlot as TitleSlot).OnInit();
		}
		base.AutoSelect = true;
		MonoSingleton<ModelView>.Instance._SetView.RefreshRightData((UIItemData)null);
		base.DataProvider = list;
	}
}
