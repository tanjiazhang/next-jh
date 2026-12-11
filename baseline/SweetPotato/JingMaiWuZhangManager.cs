using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class JingMaiWuZhangManager
{
	[MemoryInclude(false)]
	public NpcEntity m_NpcEntity;

	[MemoryInclude(false)]
	public PlayerEntity m_PlayerEntity;

	[MemoryInclude(false)]
	public List<Item> m_WuZhangItem = new List<Item>();

	public JingMaiWuZhangManager(UnitEntity unitEntity)
	{
		m_NpcEntity = unitEntity as NpcEntity;
		m_PlayerEntity = unitEntity as PlayerEntity;
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int nodeId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		new List<WordEntryItem>();
		JingMai_node infoById = JingMai_node.GetInfoById(nodeId);
		int count = Random.Range(infoById.wordentrycountMin, infoById.wordentrycountMax);
		List<WordEntryItem> list2 = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, infoById.wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.JingMai, -1L);
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao, reCal: false);
		int num = Mathf.RoundToInt(10000f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiFuLingShuXinJiaCheng, attriResult));
		foreach (WordEntryItem item in list2)
		{
			WordEntryItem wordEntryItem = new WordEntryItem();
			wordEntryItem.id = item.id;
			wordEntryItem.wvalue = (int)((float)item.wvalue * (1f + (float)num / 10000f));
			list.Add(wordEntryItem);
		}
		return list;
	}
}
