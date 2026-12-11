using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

internal class LootMgr
{
	public static LootMgr Instance = new LootMgr();

	private static readonly ProfilerMarker s_NpcLootItemsByGroupId = new ProfilerMarker("NpcLootItemsByGroupId");

	private static readonly ProfilerMarker s_NpcLootItemsByBag = new ProfilerMarker("NpcLootItemsByBag");

	private static readonly ProfilerMarker s_LootFuYuanItems = new ProfilerMarker("LootFuYuanItems");

	private static readonly ProfilerMarker s_LootItemsByModel = new ProfilerMarker("LootItemsByModel");

	private static readonly ProfilerMarker s_LootItemsByModel_FuYuan = new ProfilerMarker("LootItemsByModel.FuYuan");

	private static readonly ProfilerMarker s_LootItemsByModel_Type1 = new ProfilerMarker("LootItemsByModel.Type1");

	private static readonly ProfilerMarker s_LootItemsByModel_Guaranteed = new ProfilerMarker("LootItemsByModel.Guaranteed");

	private static readonly ProfilerMarker s_LootItemsByModel_Guaranteed_CheckCondition = new ProfilerMarker("LootItemsByModel.Guaranteed.CheckCondition");

	private static readonly ProfilerMarker s_LootItemsByModel_Guaranteed_ProcessItem = new ProfilerMarker("LootItemsByModel.Guaranteed.ProcessItem");

	private static readonly ProfilerMarker s_LootItemsByModel_Guaranteed_Loot = new ProfilerMarker("LootItemsByModel.Guaranteed.Loot");

	private static readonly ProfilerMarker s_LootItemsByModel_Type2 = new ProfilerMarker("LootItemsByModel.Type2");

	private static readonly ProfilerMarker s_LootItemsByModel_Independent = new ProfilerMarker("LootItemsByModel.Independent");

	private static readonly ProfilerMarker s_LootItemsByModel_Type2_PrepItems = new ProfilerMarker("LootItemsByModel.Type2.PrepItems");

	private static readonly ProfilerMarker s_LootItemsByModel_Type2_QuanZhongItems = new ProfilerMarker("LootItemsByModel.Type2.QuanZhongItems");

	private static readonly ProfilerMarker s_LootItemsByModel_Type2_LootItems = new ProfilerMarker("LootItemsByModel.Type2.LootItems");

	private static readonly ProfilerMarker s_LootOneItemToWorld = new ProfilerMarker("LootOneItemToWorld");

	public List<long> m_LastLootItemList = new List<long>();

	private static readonly ProfilerMarker s_LootItemsByGroupId = new ProfilerMarker("LootItemsByGroupId");

	private static readonly ProfilerMarker s_LootItemsByGroupIdFromScript = new ProfilerMarker("LootItemsByGroupIdFromScript");

	private static readonly ProfilerMarker sGetLootItemListByGroupId = new ProfilerMarker("LootMgr.GetLootItemListByGroupId");

	private static readonly ProfilerMarker s_GetLootItemListByGroupId_FuYuan = new ProfilerMarker("GetLootItemListByGroupId.FuYuan");

	private static readonly ProfilerMarker s_GetLootItemListByGroupId_Type1 = new ProfilerMarker("GetLootItemListByGroupId.Type1");

	private static readonly ProfilerMarker s_GetLootItemListByGroupId_Independent = new ProfilerMarker("GetLootItemListByGroupId.Independent");

	private NpcPrototype GetNpcProtypeWithMatchLoot(int deadGuid)
	{
		UnitController unit = WorldManager.Instance.GetUnit(deadGuid);
		if (unit == null)
		{
			return null;
		}
		if (unit.m_Entity == null)
		{
			return null;
		}
		if (WorldManager.Instance.IsPlayer(unit.m_Entity.guid))
		{
			return null;
		}
		return NpcPrototype.GetInfoById(unit.m_Entity.guid);
	}

	public void InitLootItem(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		GameObject gameObject = ((GameObject)obj).transform.parent.gameObject;
		Loot_items value = null;
		if (Loot_items.mTemplateList.TryGetValue(_customParams.value2, out value))
		{
			int num = UnityEngine.Random.Range(value.countMin, value.countMax + 1);
			num += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DiaoLuoCaiLiaoShuLiang, num);
			LootItem lootItem = gameObject.AddComponent<LootItem>();
			lootItem.m_DeadGuid = _customParams.deadGuid;
			lootItem.m_AttackGuid = _customParams.attackGuid;
			lootItem.Init(_customParams.value2, num);
			lootItem.assetObjectRef = _customParams.assetObjectRef;
			MPEventArgs e = new MPEventArgs(MPETypes.ITEMLOOT_ONWORLD);
			e.Params.Add(lootItem);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	public void NpcLootItemsByGroupId(long deadGuid, long attackerGuid = 0L)
	{
		using (s_NpcLootItemsByGroupId.Auto())
		{
			UnitController unit = WorldManager.Instance.GetUnit(deadGuid);
			if (unit == null || unit.m_Entity == null)
			{
				return;
			}
			NpcPrototype npcPrototype = unit.m_Entity.m_NpcPrototype;
			if (npcPrototype != null)
			{
				List<long> list = NpcPrototype.GetlootGroupIds(npcPrototype.id);
				if (list.Count >= 2)
				{
					LootItemsByModel(list[0], unit.transform.position, deadGuid, attackerGuid, list[1]);
				}
			}
		}
	}

	public void NpcLootItemsByBag(long npcGuid, long finalItemId = 0L)
	{
		using (s_NpcLootItemsByBag.Auto())
		{
			if (!(WorldManager.Instance.GetEntity(npcGuid) is NpcEntity npcEntity) || npcEntity.m_UnitController == null)
			{
				return;
			}
			if (finalItemId == 0L)
			{
				if (npcEntity.m_itemStorage == null)
				{
					return;
				}
				List<Item> allItemsAsItem = npcEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
				int num = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
				if (UnityEngine.Random.Range(0f, 1f) >= 0.2f)
				{
					num++;
				}
				if (num >= 13)
				{
					num = 13;
				}
				int num2 = num / 2 + 1;
				List<Item> list = new List<Item>();
				foreach (Item item in allItemsAsItem)
				{
					if (item.m_Level <= num2)
					{
						list.Add(item);
					}
				}
				if (list.Count > 0)
				{
					finalItemId = list[UnityEngine.Random.Range(0, list.Count)].GetItemPro().itemId;
				}
				else
				{
					List<int> list2 = new List<int>();
					for (int i = 60001; i <= 60004; i++)
					{
						if (BaseProbability.GetMinimumValue(ItemPrototype.GetItemPrototype(i).levelPro) <= num2)
						{
							list2.Add(i);
						}
					}
					if (list2.Count > 0)
					{
						finalItemId = list2[UnityEngine.Random.Range(0, list2.Count)];
					}
				}
			}
			if (finalItemId != 0L)
			{
				Loot_items loot_items = new Loot_items();
				loot_items.id = Loot_items.virtualLootItemsId++;
				loot_items.lootItemid = finalItemId;
				loot_items.countMin = 1;
				loot_items.countMax = 1;
				Loot_items.mTemplateList.Add(loot_items.id, loot_items);
				LootOneItemToWorld(loot_items, (npcEntity.m_UnitController.Position + PlayerController.Instance.Position) / 2f, 0L, 0L, needTeJi: false, mbRandomPos: false);
			}
		}
	}

	private void LootFuYuanItems(long lootGroupId, Vector3 enterPos, long deadGuid = 0L, long attackerGuid = 0L)
	{
		using (s_LootFuYuanItems.Auto())
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(deadGuid) as NpcEntity;
			NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(attackerGuid) as NpcEntity;
			if (npcEntity == null || npcEntity2 == null)
			{
				return;
			}
			List<Loot_items> infosByGroupIdAndLevel = Loot_items.GetInfosByGroupIdAndLevel(lootGroupId, npcEntity.jingjieGangLevel);
			if (infosByGroupIdAndLevel.Count <= 0)
			{
				return;
			}
			int num = Mathf.RoundToInt((npcEntity2.GetZhanLi() - npcEntity.GetZhanLi()) / -100f);
			int randomKey = Tools.GetRandomKey(new Dictionary<int, int>
			{
				[1] = Mathf.Max(0, 8000 - (4 * num + num)),
				[2] = Mathf.Max(0, 1500 + 4 * num),
				[3] = Mathf.Max(0, 500 + num)
			});
			for (int i = 0; i < randomKey; i++)
			{
				Loot_items loot_items = infosByGroupIdAndLevel[UnityEngine.Random.Range(0, infosByGroupIdAndLevel.Count)];
				if (loot_items.conditionProtoId != 0L)
				{
					AnswerViewNew.SetCurrentMatchEntity(npcEntity);
					if (ConditionPrototype.mTemplateList.TryGetValue(loot_items.conditionProtoId, out var value))
					{
						if (!value.CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
						{
							continue;
						}
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("condition not found:" + loot_items.conditionProtoId);
					}
				}
				if (Tools.HasAttribute(loot_items.flag, 2))
				{
					if (WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(loot_items.id))
					{
						continue;
					}
					WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Add(loot_items.id);
				}
				bool flag = false;
				if (UnityEngine.Random.Range(0, 10000) < loot_items.chance)
				{
					flag = true;
				}
				else if (Tools.HasAttribute(loot_items.flag, 1) && WorldManager.Instance.m_PlayerEntity.ShouldGuaranteeLoot(loot_items))
				{
					flag = true;
				}
				if (flag && WorldManager.Instance.m_PlayerEntity.CanItemLoot((int)loot_items.id))
				{
					sbyte loottype = loot_items.loottype;
					if (loottype == 0)
					{
						LootOneItemToWorld(loot_items, enterPos, deadGuid, attackerGuid);
					}
					else
					{
						int change = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
						WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype, change, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
					}
					WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)loot_items.id);
				}
			}
		}
	}

	public void LootItemsByModel(long lootGroupId, Vector3 enterPos, long deadGuid = 0L, long attackerGuid = 0L, long fuyuanLootGroupId = 0L)
	{
		using (s_LootItemsByModel.Auto())
		{
			using (s_LootItemsByModel_FuYuan.Auto())
			{
				if (deadGuid > 0 && fuyuanLootGroupId > 0 && CheckFuYuanCanLoot(attackerGuid, deadGuid))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("lootGroupId:{0} 满足福源掉落条件", lootGroupId);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("lootGroupId:{0} 开始进行福源掉落", lootGroupId);
					}
					LootFuYuanItems(fuyuanLootGroupId, enterPos, deadGuid, attackerGuid);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("lootGroupId:{0} 福源掉落结束", lootGroupId);
					}
				}
			}
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(lootGroupId);
			if (infoByGroupID.Count <= 0)
			{
				return;
			}
			NpcEntity currentMatchEntity = WorldManager.Instance.GetEntity(deadGuid) as NpcEntity;
			if (infoByGroupID.First().type == 1)
			{
				using (s_LootItemsByModel_Type1.Auto())
				{
					if (infoByGroupID.First().grouplootcount > 0)
					{
						Dictionary<long, int> dictionary = ((IEnumerable<Loot_items>)infoByGroupID).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
						if (WorldManager.Instance.IsPlayer(attackerGuid))
						{
							Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
							foreach (KeyValuePair<long, int> item in dictionary)
							{
								Loot_items infoById = Loot_items.GetInfoById(item.Key);
								if (infoById.lootItemid > 0)
								{
									ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(infoById.lootItemid);
									if (itemPrototype != null && BaseProbability.GetMinimumValue(itemPrototype.levelPro) >= 3)
									{
										int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.DaoXue);
										float num = (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.LootHighLevelItem, attriResult);
										dictionary2[item.Key] = item.Value + Mathf.RoundToInt(num * 10000f);
									}
								}
							}
							foreach (KeyValuePair<long, int> item2 in dictionary2)
							{
								dictionary[item2.Key] = item2.Value;
							}
						}
						for (int num2 = 0; num2 < infoByGroupID.First().grouplootcount; num2++)
						{
							long key = Tools.RandomOne(dictionary);
							Loot_items loot_items = Loot_items.mTemplateList[key];
							if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
							{
								num2--;
							}
							else if (Tools.HasAttribute(loot_items.flag, 2))
							{
								num2--;
							}
							else
							{
								if (WorldManager.Instance.m_PlayerEntity.CanItemLoot((int)loot_items.id))
								{
									sbyte loottype = loot_items.loottype;
									if (loottype == 0)
									{
										LootOneItemToWorld(loot_items, enterPos, deadGuid, attackerGuid);
									}
									else
									{
										int change = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
										WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype, change, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
									}
									WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)loot_items.id);
								}
								dictionary.Remove(key);
							}
						}
					}
					return;
				}
			}
			int grouplootcount = infoByGroupID.First().grouplootcount;
			int num3 = 0;
			if (grouplootcount > 0)
			{
				using (s_LootItemsByModel_Guaranteed.Auto())
				{
					foreach (Loot_items item3 in infoByGroupID.Where((Loot_items e) => e.chance >= 10000).ToList())
					{
						if (grouplootcount > 0 && num3 >= grouplootcount)
						{
							break;
						}
						using (s_LootItemsByModel_Guaranteed_ProcessItem.Auto())
						{
							if (item3.conditionProtoId == 0L)
							{
								goto IL_0470;
							}
							AnswerViewNew.SetCurrentMatchEntity(currentMatchEntity);
							if (ConditionPrototype.mTemplateList.TryGetValue(item3.conditionProtoId, out var value))
							{
								if (value.CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
								{
									goto IL_0470;
								}
								continue;
							}
							if (Debuger.EnableLog)
							{
								Debuger.LogError("condition not found:" + item3.conditionProtoId);
							}
							goto IL_0470;
							IL_0470:
							if (Tools.HasAttribute(item3.flag, 2))
							{
								if (WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item3.id))
								{
									continue;
								}
								WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Add(item3.id);
								goto IL_04cc;
							}
							goto IL_04cc;
						}
						IL_04cc:
						if (WorldManager.Instance.m_PlayerEntity.CanItemLoot((int)item3.id))
						{
							sbyte loottype2 = item3.loottype;
							if (loottype2 == 0)
							{
								num3++;
								LootOneItemToWorld(item3, enterPos, deadGuid, attackerGuid);
							}
							else
							{
								int change2 = UnityEngine.Random.Range(item3.countMin, item3.countMax + 1);
								WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype2, change2, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
							}
							WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)item3.id);
						}
					}
				}
			}
			int val = UnityEngine.Random.Range(num3, grouplootcount + 1);
			val = Math.Max(grouplootcount / 2 + 1, val);
			val = Math.Min(grouplootcount, val);
			if (infoByGroupID.First().type == 2)
			{
				using (s_LootItemsByModel_Type2.Auto())
				{
					if (num3 >= val)
					{
						return;
					}
					List<Loot_items> list = infoByGroupID.Where((Loot_items e) => e.chance != 10000).ToList();
					List<Loot_items> list2 = new List<Loot_items>();
					Dictionary<long, int> dictionary3 = new Dictionary<long, int>();
					foreach (Loot_items item4 in list)
					{
						if (item4.conditionProtoId != 0L)
						{
							AnswerViewNew.SetCurrentMatchEntity(currentMatchEntity);
							if (ConditionPrototype.mTemplateList.TryGetValue(item4.conditionProtoId, out var value2))
							{
								if (!value2.CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
								{
									continue;
								}
							}
							else if (Debuger.EnableLog)
							{
								Debuger.LogError("condition not found:" + item4.conditionProtoId);
							}
						}
						if (Tools.HasAttribute(item4.flag, 2))
						{
							if (WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item4.id))
							{
								continue;
							}
							WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Add(item4.id);
						}
						if (WorldManager.Instance.m_PlayerEntity.CanItemLoot(item4.id))
						{
							list2.Add(item4);
						}
					}
					foreach (Loot_items item5 in list2)
					{
						dictionary3[item5.id] = item5.chance;
					}
					foreach (long item6 in Tools.RandomMuti(dictionary3, Mathf.Min(val, dictionary3.Count)))
					{
						if (num3 >= val)
						{
							break;
						}
						Loot_items infoById2 = Loot_items.GetInfoById(item6);
						if (WorldManager.Instance.m_PlayerEntity.CanItemLoot(item6))
						{
							sbyte loottype3 = infoById2.loottype;
							if (loottype3 == 0)
							{
								num3++;
								LootOneItemToWorld(infoById2, enterPos, deadGuid, attackerGuid);
							}
							else
							{
								int change3 = UnityEngine.Random.Range(infoById2.countMin, infoById2.countMax + 1);
								WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype3, change3, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
							}
							WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)infoById2.id);
						}
					}
					return;
				}
			}
			using (s_LootItemsByModel_Independent.Auto())
			{
				foreach (Loot_items item7 in infoByGroupID)
				{
					if (num3 >= val)
					{
						break;
					}
					if (item7.conditionProtoId != 0L)
					{
						AnswerViewNew.SetCurrentMatchEntity(currentMatchEntity);
						if (ConditionPrototype.mTemplateList.TryGetValue(item7.conditionProtoId, out var value3))
						{
							if (!value3.CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
							{
								continue;
							}
						}
						else if (Debuger.EnableLog)
						{
							Debuger.LogError("condition not found:" + item7.conditionProtoId);
						}
					}
					if (Tools.HasAttribute(item7.flag, 2))
					{
						if (WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item7.id))
						{
							continue;
						}
						WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Add(item7.id);
					}
					bool flag = false;
					int num4 = UnityEngine.Random.Range(0, 10000);
					if (WorldManager.Instance.IsPlayer(attackerGuid))
					{
						ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(item7.lootItemid);
						if (itemPrototype2 == null)
						{
							continue;
						}
						if (BaseProbability.GetMinimumValue(itemPrototype2.levelPro) >= 3)
						{
							int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.DaoXue);
							float num5 = (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.LootHighLevelItem, attriResult2);
							num4 += Mathf.RoundToInt(num5 * 10000f);
						}
					}
					if (num4 < item7.chance)
					{
						flag = true;
					}
					else if (Tools.HasAttribute(item7.flag, 1) && WorldManager.Instance.m_PlayerEntity.ShouldGuaranteeLoot(item7))
					{
						flag = true;
					}
					if (flag && WorldManager.Instance.m_PlayerEntity.CanItemLoot((int)item7.id))
					{
						sbyte loottype4 = item7.loottype;
						if (loottype4 == 0)
						{
							num3++;
							LootOneItemToWorld(item7, enterPos, deadGuid, attackerGuid);
						}
						else
						{
							int change4 = UnityEngine.Random.Range(item7.countMin, item7.countMax + 1);
							WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype4, change4, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
						}
						WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)item7.id);
					}
				}
			}
		}
	}

	private bool CheckFuYuanCanLoot(long attackerGuid, long targetGuid = 0L)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(attackerGuid) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(targetGuid) as NpcEntity;
		if (npcEntity != null && npcEntity.m_AttriManager != null && npcEntity2 != null)
		{
			float num = (float)Mathf.FloorToInt((float)npcEntity.m_AttriManager.GetAttriResult(AttriType.FuQi) / 10f) * 0.02f;
			float zhanLi = npcEntity.GetZhanLi();
			float zhanLi2 = npcEntity2.GetZhanLi();
			float num2 = Mathf.Round((zhanLi - zhanLi2) / 1000f) * 0.05f;
			float num3 = Mathf.Clamp01(num - num2);
			float num4 = 1f;
			int npcAttribute = npcEntity2.m_NpcPrototype.npcAttribute;
			num4 = (((npcAttribute & 0x10) != 0) ? 1f : (((npcAttribute & 0x40) == 0) ? 0.5f : 0.7f));
			num3 *= num4;
			if (UnityEngine.Random.Range(0f, 1f) < num3)
			{
				return true;
			}
		}
		return false;
	}

	public void LootOneItemToWorld(Loot_items temp, Vector3 enterPos, long deadGuid, long attackerGuid, bool needTeJi = true, bool mbRandomPos = true)
	{
		using (s_LootOneItemToWorld.Auto())
		{
			string text = ResoureNode.GetPathById(3600);
			ItemPrototype value = null;
			if (ItemPrototype.mTemplateList.TryGetValue(temp.lootItemid, out value))
			{
				text = ((value.lootappearance == 0) ? ResoureNode.GetPathById(3605) : ResoureNode.GetPathById((int)value.lootappearance));
			}
			else if (Debuger.EnableLog)
			{
				Debuger.Log("lootItemid not found id:" + temp.id + " itemid:" + temp.lootItemid);
			}
			if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
			{
				text += "_sub";
			}
			Vector3 pos = enterPos;
			pos = MoveComponent.GetPositionOnNavMesh(pos, 5f);
			if (mbRandomPos)
			{
				pos.x += UnityEngine.Random.Range(0f, 2f);
				pos.z += UnityEngine.Random.Range(0f, 2f);
			}
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
			gameObject.transform.position = pos;
			if (Physics.Raycast(pos + Vector3.up * 2f, -Vector3.up, out var hitInfo, 10f, 1, QueryTriggerInteraction.Ignore))
			{
				gameObject.transform.position = hitInfo.point + Vector3.up * 0.1f;
			}
			gameObject.name = "lootItem_" + temp.id;
			LoadFinishedCreateObject loadFinishedCreateObject = new LoadFinishedCreateObject();
			loadFinishedCreateObject.value2 = temp.id;
			loadFinishedCreateObject.deadGuid = deadGuid;
			loadFinishedCreateObject.attackGuid = attackerGuid;
			loadFinishedCreateObject.callBack = (LoadFinishedProcessor.LoadFinishedCallback)Delegate.Combine(loadFinishedCreateObject.callBack, new LoadFinishedProcessor.LoadFinishedCallback(InitLootItem));
			loadFinishedCreateObject.parentGameObject = gameObject;
			ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/Creature/" + text, loadFinishedCreateObject);
			if (needTeJi && temp.type != 2)
			{
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FoXue);
				if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.LootCountAddOne, attriResult) * 10000f > (float)UnityEngine.Random.Range(0, 10000))
				{
					LootOneItemToWorld(temp, enterPos, deadGuid, attackerGuid, needTeJi: false);
				}
			}
		}
	}

	public void LootItemsByGroupId(long lootGroupId, float percentage = 10000f, bool isFromCaiJi = false, int fuyuanLootGroupId = 0, int customCount = -1)
	{
		using (s_LootItemsByGroupId.Auto())
		{
			m_LastLootItemList.Clear();
			List<Loot_items> list = Loot_items.GetInfoByGroupID(lootGroupId);
			if (list.Count <= 0)
			{
				return;
			}
			if (list.First().type == 1)
			{
				if (list.First().grouplootcount <= 0)
				{
					return;
				}
				Dictionary<long, int> dictionary = ((IEnumerable<Loot_items>)list).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
				if (isFromCaiJi)
				{
					Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
					foreach (KeyValuePair<long, int> item in dictionary)
					{
						Loot_items infoById = Loot_items.GetInfoById(item.Key);
						if (infoById.lootItemid > 0)
						{
							ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(infoById.lootItemid);
							if (itemPrototype != null && BaseProbability.GetMinimumValue(itemPrototype.levelPro) >= 3)
							{
								int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NongXue);
								float num = (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.CaiJiGetHighLevelItem, attriResult);
								dictionary2[item.Key] = item.Value + Mathf.RoundToInt(num * 10000f);
							}
						}
					}
					foreach (KeyValuePair<long, int> item2 in dictionary2)
					{
						dictionary[item2.Key] = item2.Value;
					}
				}
				for (int num2 = 0; num2 < list.First().grouplootcount; num2++)
				{
					long key = Tools.RandomOne(dictionary);
					Loot_items loot_items = Loot_items.mTemplateList[key];
					if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
					{
						num2--;
						continue;
					}
					if (Tools.HasAttribute(loot_items.flag, 2))
					{
						num2--;
						continue;
					}
					LootOneItem(loot_items, percentage);
					dictionary.Remove(key);
				}
			}
			else
			{
				if (list.Count <= 0)
				{
					return;
				}
				int num3 = list.First().grouplootcount;
				if (customCount != -1)
				{
					num3 = customCount;
				}
				int num4 = 0;
				if (num3 > 0)
				{
					foreach (Loot_items item3 in list.Where((Loot_items e) => e.chance >= 10000).ToList())
					{
						if ((!Tools.HasAttribute(item3.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item3.id)) && (item3.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item3.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
						{
							LootOneItem(item3, percentage);
							num4++;
						}
					}
					list = list.Where((Loot_items e) => e.chance < 10000).ToList();
				}
				{
					foreach (Loot_items item4 in list)
					{
						if (num3 > 0 && num4 >= num3)
						{
							break;
						}
						int num5 = UnityEngine.Random.Range(0, 10000);
						bool flag = false;
						if (!Tools.HasAttribute(item4.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item4.id))
						{
							if (num5 < item4.chance)
							{
								flag = true;
							}
							else if (Tools.HasAttribute(item4.flag, 1) && WorldManager.Instance.m_PlayerEntity.ShouldGuaranteeLoot(item4))
							{
								flag = true;
							}
							if (flag && (item4.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item4.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
							{
								LootOneItem(item4, percentage);
								num4++;
							}
						}
					}
					return;
				}
			}
		}
	}

	public void LootItemsByGroupIdFromScript(int lootGroupId, int count, float percentage = 10000f)
	{
		using (s_LootItemsByGroupIdFromScript.Auto())
		{
			List<Loot_items> list = Loot_items.GetInfoByGroupID(lootGroupId);
			if (list.Count <= 0)
			{
				return;
			}
			if (list.First().type == 1)
			{
				if (list.First().grouplootcount <= 0)
				{
					return;
				}
				Dictionary<long, int> dictionary = ((IEnumerable<Loot_items>)list).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
				_ = list.First().grouplootcount;
				for (int num = 0; num < list.First().grouplootcount; num++)
				{
					long key = Tools.RandomOne(dictionary);
					Loot_items loot_items = Loot_items.mTemplateList[key];
					if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
					{
						num--;
						continue;
					}
					if (Tools.HasAttribute(loot_items.flag, 2))
					{
						num--;
						continue;
					}
					LootOneItem(loot_items, percentage);
					dictionary.Remove(key);
				}
			}
			else
			{
				if (list.Count <= 0)
				{
					return;
				}
				int grouplootcount = list.First().grouplootcount;
				grouplootcount = count;
				int num2 = 0;
				if (grouplootcount > 0)
				{
					foreach (Loot_items item in list.Where((Loot_items e) => e.chance >= 10000).ToList())
					{
						if ((!Tools.HasAttribute(item.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item.id)) && (item.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
						{
							LootOneItem(item, percentage);
							num2++;
						}
					}
					list = list.Where((Loot_items e) => e.chance < 10000).ToList();
				}
				{
					foreach (Loot_items item2 in list)
					{
						if (grouplootcount > 0 && num2 >= grouplootcount)
						{
							break;
						}
						int num3 = UnityEngine.Random.Range(0, 10000);
						bool flag = false;
						if (!Tools.HasAttribute(item2.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item2.id))
						{
							if (num3 < item2.chance)
							{
								flag = true;
							}
							else if (Tools.HasAttribute(item2.flag, 1) && WorldManager.Instance.m_PlayerEntity.ShouldGuaranteeLoot(item2))
							{
								flag = true;
							}
							if (flag && (item2.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item2.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
							{
								LootOneItem(item2, percentage);
								num2++;
							}
						}
					}
					return;
				}
			}
		}
	}

	public List<Loot_items> GetLootItemListByGroupId(int lootGroupId, float percentage = 10000f, int fuyuanLootGroupId = 0)
	{
		using (sGetLootItemListByGroupId.Auto())
		{
			List<Loot_items> list = null;
			using (s_GetLootItemListByGroupId_FuYuan.Auto())
			{
				if (fuyuanLootGroupId > 0 && CheckFuYuanCanLoot(WorldManager.Instance.m_PlayerEntity.guid, 0L))
				{
					list = GetLootItemListByGroupId(fuyuanLootGroupId, percentage);
				}
			}
			List<Loot_items> list2 = new List<Loot_items>();
			if (list != null && list.Count > 0)
			{
				list2.AddRange(list);
			}
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(lootGroupId);
			if (infoByGroupID.Count == 0)
			{
				return list2;
			}
			if (infoByGroupID.First().type == 1)
			{
				using (s_GetLootItemListByGroupId_Type1.Auto())
				{
					if (infoByGroupID.First().grouplootcount <= 0)
					{
						return list2;
					}
					Dictionary<long, int> dictionary = ((IEnumerable<Loot_items>)infoByGroupID).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
					for (int num = 0; num < infoByGroupID.First().grouplootcount; num++)
					{
						long key = Tools.RandomOne(dictionary);
						Loot_items loot_items = Loot_items.mTemplateList[key];
						if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
						{
							num--;
							continue;
						}
						if (Tools.HasAttribute(loot_items.flag, 2))
						{
							num--;
							continue;
						}
						list2.Add(loot_items);
						dictionary.Remove(key);
					}
				}
			}
			else
			{
				using (s_GetLootItemListByGroupId_Independent.Auto())
				{
					if (infoByGroupID.Count > 0)
					{
						int grouplootcount = infoByGroupID.First().grouplootcount;
						int num2 = 0;
						if (grouplootcount > 0)
						{
							foreach (Loot_items item in infoByGroupID.Where((Loot_items e) => e.chance >= 10000).ToList())
							{
								if ((!Tools.HasAttribute(item.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item.id)) && (item.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
								{
									list2.Add(item);
									num2++;
								}
							}
						}
						foreach (Loot_items item2 in infoByGroupID)
						{
							if (grouplootcount > 0 && num2 >= grouplootcount)
							{
								break;
							}
							int num3 = UnityEngine.Random.Range(0, 10000);
							bool flag = false;
							if (!Tools.HasAttribute(item2.flag, 2) || !WorldManager.Instance.m_PlayerEntity.m_FirstKillLoot.Contains(item2.id))
							{
								if (num3 < item2.chance)
								{
									flag = true;
								}
								else if (Tools.HasAttribute(item2.flag, 1) && WorldManager.Instance.m_PlayerEntity.ShouldGuaranteeLoot(item2))
								{
									flag = true;
								}
								if (flag && (item2.conditionProtoId == 0L || ConditionPrototype.mTemplateList[item2.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
								{
									list2.Add(item2);
									num2++;
								}
							}
						}
					}
				}
			}
			return list2;
		}
	}

	public Loot_items GetOneItemByGroupId(int lootGroupId, float percentage = 10000f, int fuyuanLootGroupId = 0)
	{
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(lootGroupId);
		if (infoByGroupID.Count == 0)
		{
			return null;
		}
		if (infoByGroupID.First().type == 1)
		{
			if (infoByGroupID.First().grouplootcount <= 0)
			{
				return null;
			}
			Dictionary<long, int> dictionary = ((IEnumerable<Loot_items>)infoByGroupID).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
			int num = 0;
			while (num < infoByGroupID.First().grouplootcount)
			{
				long key = Tools.RandomOne(dictionary);
				Loot_items loot_items = Loot_items.mTemplateList[key];
				if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true))
				{
					num--;
					num++;
					continue;
				}
				dictionary.Remove(key);
				return loot_items;
			}
			return null;
		}
		foreach (Loot_items item in infoByGroupID)
		{
			if (UnityEngine.Random.Range(0, 10000) < item.chance && (item.conditionProtoId == 0L || !ConditionPrototype.mTemplateList[item.conditionProtoId].CheckAchievedState(skipActiveCheck: true, skipIsAchived: true)))
			{
				return item;
			}
		}
		return null;
	}

	private void LootOneItem(Loot_items lootItem, float percentage = 10000f)
	{
		if (!WorldManager.Instance.m_PlayerEntity.CanItemLoot((int)lootItem.id))
		{
			return;
		}
		sbyte loottype = lootItem.loottype;
		if (loottype == 0)
		{
			int num = UnityEngine.Random.Range(lootItem.countMin, lootItem.countMax + 1);
			if (num > 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(lootItem.lootItemid, Mathf.CeilToInt((float)num * percentage / 10000f));
				m_LastLootItemList.Add(lootItem.lootItemid);
			}
		}
		else
		{
			int num2 = UnityEngine.Random.Range(lootItem.countMin, lootItem.countMax + 1);
			if (num2 > 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype, num2, mbShowMsg: true, -1, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: false);
			}
		}
		WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)lootItem.id);
	}

	public void LootOneItemToNpc(Loot_items lootItem, int npcId, float percentage = 10000f, bool mbSkillLevelLimitMax = false)
	{
		if (!(WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity))
		{
			return;
		}
		sbyte loottype = lootItem.loottype;
		if (loottype == 0)
		{
			int num = UnityEngine.Random.Range(lootItem.countMin, lootItem.countMax + 1);
			if (num > 0)
			{
				npcEntity.m_itemStorage.CreateAndAddByItemId(lootItem.lootItemid, Mathf.CeilToInt((float)num * percentage / 10000f));
			}
			return;
		}
		int num2 = UnityEngine.Random.Range(lootItem.countMin, lootItem.countMax + 1);
		if (mbSkillLevelLimitMax && Tools.HaveSkillLevel(loottype))
		{
			int attriResult = npcEntity.m_AttriManager.GetAttriResult((AttriType)loottype);
			int num3 = attriResult + num2;
			if (Tools.GetSkillLevel(attriResult) != -1)
			{
				int num4 = Tools.LVL_GRADE[Tools.GetSkillLevel(attriResult)];
				if (num3 > num4)
				{
					num2 = num4 - attriResult;
				}
			}
		}
		npcEntity.m_AttriManager.ModAttriField((AttriType)loottype, num2);
	}
}
