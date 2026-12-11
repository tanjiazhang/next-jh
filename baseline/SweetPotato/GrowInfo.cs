using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class GrowInfo
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	public double refreshTime = -1.0;

	private int perCount;

	private int totalCount;

	private int curCount;

	private int gmModValue;

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("refreshTime", refreshTime);
		data.WriteProperty("perCount", perCount);
		data.WriteProperty("totalCount", totalCount);
		data.WriteProperty("curCount", curCount);
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("refreshTime"))
		{
			refreshTime = double.Parse(data["refreshTime"].ToString());
		}
		if (data.Keys.Contains("perCount"))
		{
			perCount = int.Parse(data["perCount"].ToString());
		}
		if (data.Keys.Contains("totalCount"))
		{
			totalCount = int.Parse(data["totalCount"].ToString());
		}
		if (data.Keys.Contains("curCount"))
		{
			curCount = int.Parse(data["curCount"].ToString());
		}
	}

	public void Init()
	{
		int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.WuXing);
		int attriResult2 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.FuQi);
		if (attriResult <= 5)
		{
			if (attriResult2 < 35)
			{
				totalCount = 100;
				perCount = 6;
			}
			else
			{
				totalCount = 80;
				perCount = 6;
			}
		}
		else if (attriResult <= 20)
		{
			if (attriResult2 < 35)
			{
				totalCount = 150;
				perCount = 6;
			}
			else
			{
				totalCount = 120;
				perCount = 6;
			}
		}
		else if (attriResult2 < 35)
		{
			totalCount = 200;
			perCount = 6;
		}
		else
		{
			totalCount = 160;
			perCount = 6;
		}
	}

	public void Update()
	{
		if (refreshTime >= 0.0 && AppGame.Instance.GetMainQuestTime() > refreshTime)
		{
			Refresh();
		}
	}

	public void GMForceAcceptLimitAttriEvent(AttriType attriType, int setAttrivalue)
	{
		int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult(attriType);
		gmModValue = setAttrivalue - attriResult;
		Refresh(gmModValue);
	}

	public void GMForceAcceptJingJieAttriEvent(int setjingjielevel)
	{
		if (Tools.JINGJIE_GRADE.Contains(setjingjielevel))
		{
			m_UnitEntity.jingjieGangLevel = (sbyte)(setjingjielevel - 1);
			int num = AttriManager.rdmNpcJingjieXiuWeiLimit[setjingjielevel];
			int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei);
			gmModValue = num - attriResult;
			Refresh(gmModValue);
		}
	}

	public void OnGrowEnd()
	{
		GrowManager.Instance.Remove(m_UnitEntity.guid);
		RelationShipManager.Instance.AddJingLiMax(m_UnitEntity.guid);
	}

	public void Refresh(int gmModValue = 0)
	{
		if (curCount >= totalCount)
		{
			if (!GrowManager.Instance.removeList.Contains(m_UnitEntity.guid))
			{
				GrowManager.Instance.removeList.Add(m_UnitEntity.guid);
			}
			return;
		}
		refreshTime = AppGame.Instance.GetMainQuestTime() + (double)(1f * Tools.mDay / 60f);
		List<long> randomEventIdListByGroupId = EntrustPrototype.GetRandomEventIdListByGroupId(m_UnitEntity, perCount, gmModValue);
		if (randomEventIdListByGroupId == null)
		{
			return;
		}
		System.Random random = new System.Random();
		foreach (long item in randomEventIdListByGroupId)
		{
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(item);
			if (infoById == null || infoById.type != 3)
			{
				continue;
			}
			VirtualEvent virtualEvent = null;
			virtualEvent = ((AppGame.Instance.growEventFinishTime <= 0) ? Singleton<VirtualEventManager>.Instance.AcceptVirtualEvent(infoById.id, m_UnitEntity.guid, 1f * Tools.mDay / 60f * ((float)random.Next(0, 10000) / 10000f)) : Singleton<VirtualEventManager>.Instance.AcceptVirtualEvent(infoById.id, m_UnitEntity.guid, AppGame.Instance.growEventFinishTime));
			if (virtualEvent != null)
			{
				switch ((EntrustEventPrototype.RandomNpcEventType)infoById.eventType)
				{
				case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit:
					Singleton<EntrustGlobalManager>.Instance.ForceSetNpcWaitingAcceptEntrustId(m_UnitEntity.guid, virtualEvent);
					break;
				case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie:
					Singleton<EntrustGlobalManager>.Instance.ForceSetNpcWaitingAcceptEntrustId(m_UnitEntity.guid, virtualEvent);
					break;
				}
			}
		}
		curCount += randomEventIdListByGroupId.Count;
	}

	public void OnEntrustFinish(VirtualEvent virtualEvent, bool mbFinishByTime = true)
	{
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(virtualEvent.m_ProtoId);
		if (infoById == null)
		{
			return;
		}
		virtualEvent.GenerateReward();
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		foreach (Item rewardItem in virtualEvent.m_RewardItems)
		{
			if (rewardItem != null && rewardItem.GetItemPro() != null)
			{
				list.Add(rewardItem.GetItemPro().itemId);
			}
		}
		foreach (Item item3 in virtualEvent.m_RewardItem_FuYuan)
		{
			if (item3 != null && item3.GetItemPro() != null)
			{
				list2.Add(item3.GetItemPro().itemId);
			}
		}
		switch ((EntrustEventPrototype.RandomNpcEventType)infoById.eventType)
		{
		case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit:
		{
			bool flag = false;
			flag = !mbFinishByTime || AppGame.Instance.growEventFinishTime > 0 || UnityEngine.Random.Range(0, 10000) < 5000;
			if (flag && m_UnitEntity != null && m_UnitEntity.m_AttriManager != null)
			{
				int pingJingValue = infoById.pingJingValue;
				int firstPingJingAttri = m_UnitEntity.m_AttriManager.GetFirstPingJingAttri(pingJingValue, gmModValue);
				if (firstPingJingAttri != -1)
				{
					m_UnitEntity.m_AttriManager.ModAttriField((AttriType)firstPingJingAttri, 1, mbShowMsg: false, -1, -1, checkTeJi: false, calGainConsume: false, mbIgnorePingJing: true);
					RelationShipManager.Instance.AddPingJingTuPo(m_UnitEntity.guid, (AttriType)firstPingJingAttri, mbFinishByTime);
					virtualEvent.DoReward();
				}
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddSkill_zhudong:
			if (m_UnitEntity.m_SpellManager != null)
			{
				long refSpellId3 = -1L;
				UpSpellType upSpellType3 = m_UnitEntity.m_SpellManager.UpSpellAndBuff(SpellType.ST_ZHAOSHI, ref refSpellId3);
				if (upSpellType3 != UpSpellType.None)
				{
					RelationShipManager.Instance.AddUpSpell(m_UnitEntity.guid, (int)upSpellType3, refSpellId3);
					_ = 2;
					virtualEvent.DoReward();
				}
			}
			break;
		case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddSkill_beidong:
			if (m_UnitEntity.m_SpellManager != null)
			{
				long refSpellId2 = -1L;
				UpSpellType upSpellType2 = m_UnitEntity.m_SpellManager.UpSpellAndBuff(SpellType.ST_AOYI, ref refSpellId2);
				if (upSpellType2 != UpSpellType.None)
				{
					RelationShipManager.Instance.AddUpSpell(m_UnitEntity.guid, (int)upSpellType2, refSpellId2);
					_ = 2;
					virtualEvent.DoReward();
				}
			}
			break;
		case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddSkill_xingfa:
			if (m_UnitEntity.m_SpellManager != null)
			{
				long refSpellId = -1L;
				UpSpellType upSpellType = m_UnitEntity.m_SpellManager.UpSpellAndBuff(SpellType.ST_GONGTI, ref refSpellId);
				if (upSpellType != UpSpellType.None)
				{
					RelationShipManager.Instance.AddUpSpell(m_UnitEntity.guid, (int)upSpellType, refSpellId);
					_ = 2;
					virtualEvent.DoReward();
				}
			}
			break;
		case EntrustEventPrototype.RandomNpcEventType.EET_Attri:
			if (virtualEvent.m_RewardAttris.Count <= 3)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (KeyValuePair<int, int> rewardAttri in virtualEvent.m_RewardAttris)
				{
					int num2 = m_UnitEntity.m_AttriManager.CheckPingJingRealModValue((AttriType)rewardAttri.Key, rewardAttri.Value);
					if (num2 > 0)
					{
						dictionary.Add(rewardAttri.Key, num2);
					}
				}
				if (dictionary.Count <= 0)
				{
					break;
				}
				foreach (KeyValuePair<int, int> item4 in dictionary)
				{
					m_UnitEntity.m_AttriManager.ModAttriField((AttriType)item4.Key, item4.Value);
				}
				RelationShipManager.Instance.AddGrowAttri(m_UnitEntity.guid, dictionary);
				virtualEvent.DoReward();
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("随机Npc成长生活技能事件EntrustEventPrototype.id:{0}奖励属性个数超过3个配置错误", infoById.id);
			}
			break;
		case EntrustEventPrototype.RandomNpcEventType.EET_YueDuShuJi:
			if (virtualEvent.m_RewardItems.Count == 1)
			{
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(virtualEvent.m_RewardItems[0].m_pProtoId);
				if (itemPrototype2 != null)
				{
					if (4 == itemPrototype2.type)
					{
						ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)itemPrototype2.subType;
						if (subType == ItemPrototype._SUB_CLASS.SC_TRESURE || subType == ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE)
						{
							string[] array = itemPrototype2.miscvalue2.Split('&');
							int result = -1;
							int result2 = 0;
							if (array.Length >= 2 && int.TryParse(array[0], out result) && int.TryParse(array[1], out result2))
							{
								int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult((AttriType)result);
								int skillLevel = Tools.GetSkillLevel(attriResult);
								int skillLevel2 = Tools.GetSkillLevel(attriResult + result2);
								if (skillLevel < skillLevel2)
								{
									result2 = Tools.LVL_GRADE[skillLevel] - attriResult;
								}
							}
							if (result != -1 && result2 > 0)
							{
								m_UnitEntity.m_AttriManager.ModAttriField((AttriType)result, result2);
								RelationShipManager.Instance.AddYueDuShuJi(m_UnitEntity.guid, itemPrototype2.itemId, (AttriType)result, result2);
							}
						}
						else
						{
							DebugManager.ExDebugLogErrorFormat("随机Npc成长阅读书籍事件EntrustEventPrototype.id:{0}掉落书籍，ItemPrototype中subtype配置错误，m_pProtoId：{1}", infoById.id, virtualEvent.m_RewardItems[0].m_pProtoId);
						}
					}
					else
					{
						DebugManager.ExDebugLogErrorFormat("随机Npc成长阅读书籍事件EntrustEventPrototype.id:{0}掉落书籍，ItemPrototype中type配置错误，m_pProtoId：{1}", infoById.id, virtualEvent.m_RewardItems[0].m_pProtoId);
					}
				}
				else
				{
					DebugManager.ExDebugLogErrorFormat("随机Npc成长阅读书籍事件EntrustEventPrototype.id:{0}掉落书籍，ItemPrototype中没数据，m_pProtoId：{1}", infoById.id, virtualEvent.m_RewardItems[0].m_pProtoId);
				}
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("随机Npc成长阅读书籍事件EntrustEventPrototype.id:{0}掉落书籍个数配置错误", infoById.id);
			}
			break;
		case EntrustEventPrototype.RandomNpcEventType.EET_CaiJiMine:
		{
			if (SpawnPointPrototype.mRandomMineIdList.Count <= 0)
			{
				break;
			}
			int index7 = UnityEngine.Random.Range(0, SpawnPointPrototype.mRandomMineIdList.Count);
			SpawnPointPrototype infoById3 = SpawnPointPrototype.GetInfoById(SpawnPointPrototype.mRandomMineIdList[index7]);
			if (infoById3 == null)
			{
				break;
			}
			List<int[]> parseTemplete = infoById3.parseTemplete;
			if (parseTemplete == null)
			{
				break;
			}
			List<int> list6 = new List<int>();
			for (int k = 0; k < parseTemplete.Count; k++)
			{
				if (parseTemplete[k].Length != 0)
				{
					list6.Add(parseTemplete[k][0]);
				}
			}
			if (list6.Count <= 0)
			{
				break;
			}
			int index8 = UnityEngine.Random.Range(0, list6.Count);
			NpcPrototype infoById4 = NpcPrototype.GetInfoById(list6[index8]);
			if (infoById4 == null)
			{
				break;
			}
			Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
			new Dictionary<int, int>();
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(NpcPrototype.GetlootGroupIds(infoById4.id)[0]);
			if (infoByGroupID.Count > 0)
			{
				if (infoByGroupID.First().type != 1)
				{
					break;
				}
				if (infoByGroupID.First().grouplootcount <= 0)
				{
					return;
				}
				Dictionary<long, int> dictionary3 = ((IEnumerable<Loot_items>)infoByGroupID).ToDictionary((Func<Loot_items, long>)((Loot_items c) => c.id), (Func<Loot_items, int>)((Loot_items c) => c.chance));
				for (int num4 = 0; num4 < infoByGroupID.First().grouplootcount; num4++)
				{
					long key = Tools.RandomOne(dictionary3);
					Loot_items loot_items = Loot_items.mTemplateList[key];
					if (loot_items.conditionProtoId != 0L && !ConditionPrototype.mTemplateList[loot_items.conditionProtoId].CheckAchievedState())
					{
						num4--;
						continue;
					}
					if (Tools.HasAttribute(loot_items.flag, 2))
					{
						num4--;
						continue;
					}
					ItemPrototype itemPrototype3 = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
					if (itemPrototype3 == null || BaseProbability.GetMinimumValue(itemPrototype3.levelPro) <= 4)
					{
						continue;
					}
					float num5 = 10000f;
					if (loot_items.loottype == 0)
					{
						int num6 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
						if (num6 > 0)
						{
							m_UnitEntity.m_itemStorage.CreateAndAddByItemId(loot_items.lootItemid, Mathf.CeilToInt((float)num6 * num5 / 10000f));
							dictionary2.Add(loot_items.lootItemid, Mathf.CeilToInt((float)num6 * num5 / 10000f));
							string text2 = MapManager.Instance.GetPosAreaName(new Vector3(infoById3.x, infoById3.y, infoById3.z));
							if (!Tools.IsStrAvailable(text2))
							{
								text2 = LocalString.remotearea;
							}
							RelationShipManager.Instance.AddCaiJi(m_UnitEntity.guid, loot_items.lootItemid, text2);
						}
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("采集物掉落配置错误，npcPrototype.id:{0}", infoById4.id);
					}
					dictionary3.Remove(key);
				}
				virtualEvent.DoReward();
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("采集物掉落配置错误，npcPrototype.id:{0}", infoById4.id);
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_NpcQieCuo:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid))
			{
				break;
			}
			NpcEntity sameJingJieRandonNpcEntity2 = GetSameJingJieRandonNpcEntity(m_UnitEntity.guid);
			if (sameJingJieRandonNpcEntity2 != null)
			{
				if (UnityEngine.Random.Range(0, 10000) < 5000)
				{
					RelationShipManager.Instance.AddGrowQieCuo(m_UnitEntity.guid, sameJingJieRandonNpcEntity2.guid, list, list2);
					virtualEvent.DoReward();
				}
				else
				{
					RelationShipManager.Instance.AddGrowQieCuo(sameJingJieRandonNpcEntity2.guid, m_UnitEntity.guid, list, list2);
				}
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_NpcJueDou:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid))
			{
				break;
			}
			NpcEntity sameJingJieRandonNpcEntity3 = GetSameJingJieRandonNpcEntity(m_UnitEntity.guid);
			if (sameJingJieRandonNpcEntity3 == null)
			{
				break;
			}
			if (UnityEngine.Random.Range(0, 10000) < 5000)
			{
				RelationShipManager.Instance.AddGrowJueDou(m_UnitEntity.guid, sameJingJieRandonNpcEntity3.GetNpcName(), list, list2);
				virtualEvent.DoReward();
				foreach (Item rewardItem2 in virtualEvent.m_RewardItems)
				{
					MPEventArgs e = new MPEventArgs(MPETypes.NPC_DUOQU_NPC);
					e.Params.Add(m_UnitEntity.guid);
					e.Params.Add(sameJingJieRandonNpcEntity3.guid);
					e.Params.Add(rewardItem2);
					MPEventManager.Instance.AddNewEvent(e);
				}
				foreach (Item item5 in virtualEvent.m_RewardItem_FuYuan)
				{
					MPEventArgs e2 = new MPEventArgs(MPETypes.NPC_DUOQU_NPC);
					e2.Params.Add(m_UnitEntity.guid);
					e2.Params.Add(sameJingJieRandonNpcEntity3.guid);
					e2.Params.Add(item5);
					MPEventManager.Instance.AddNewEvent(e2);
				}
				WorldManager.Instance.RemoveEntity(sameJingJieRandonNpcEntity3.guid);
			}
			else
			{
				RelationShipManager.Instance.AddGrowJueDou(sameJingJieRandonNpcEntity3.guid, m_UnitEntity.GetNpcName(), list, list2);
				WorldManager.Instance.RemoveEntity(m_UnitEntity.guid);
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_KillShuaGuaiDian:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid) || SpawnPointPrototype.mRandomRednpcIdList.Count <= 0)
			{
				break;
			}
			int index5 = UnityEngine.Random.Range(0, SpawnPointPrototype.mRandomRednpcIdList.Count);
			SpawnPointPrototype infoById2 = SpawnPointPrototype.GetInfoById(SpawnPointPrototype.mRandomRednpcIdList[index5]);
			if (infoById2 == null)
			{
				break;
			}
			if (UnityEngine.Random.Range(0, 10000) < 5000)
			{
				string text = MapManager.Instance.GetPosAreaName(new Vector3(infoById2.x, infoById2.y, infoById2.z));
				if (!Tools.IsStrAvailable(text))
				{
					text = LocalString.remotearea;
				}
				RelationShipManager.Instance.AddKillRedNpc(m_UnitEntity.guid, text, list, list2);
				virtualEvent.DoReward();
			}
			else
			{
				WorldManager.Instance.RemoveEntity(m_UnitEntity.guid);
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_HelpNpcFindItem:
		{
			int key2 = RandomName.RandomFirstNameInfoId();
			int key3 = RandomName.RandomSecondNameInfoId();
			string npcname = Stringlang.GetStr(RandomName.mTemplateList[key2].name) + Stringlang.GetStr(RandomName.mTemplateList[key3].name);
			RelationShipManager.Instance.AddHelpNpcFindItem(m_UnitEntity.guid, npcname, list, list2);
			virtualEvent.DoReward();
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie:
		{
			bool flag2 = false;
			if (m_UnitEntity.jingjieGangLevel < 13 && (!mbFinishByTime || AppGame.Instance.growEventFinishTime > 0 || UnityEngine.Random.Range(0, 10000) < 5000))
			{
				m_UnitEntity.jingjieGangLevel++;
				if (m_UnitEntity.m_JingJieGraphMgr != null)
				{
					m_UnitEntity.m_JingJieGraphMgr.ActiveByGangLevel();
				}
				if (Singleton<MenPaiManager>.Instance.CanNpcShenFenLevelUp(m_UnitEntity.guid))
				{
					Singleton<MenPaiManager>.Instance.NpcMenPaiShenFenLevelUp(m_UnitEntity.guid);
				}
				RelationShipManager.Instance.AddJingJiePingJingTuPo(m_UnitEntity.guid, mbFinishByTime);
				virtualEvent.DoReward();
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_BuyItem:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid))
			{
				break;
			}
			if (m_UnitEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG)
			{
				return;
			}
			List<long> list3 = new List<long>();
			NpcEntity npcEntity = null;
			list3.AddRange(NpcInteract.mTemplateListMerchant.Keys);
			int num = Mathf.Min(100, list3.Count);
			for (int i = 0; i < num; i++)
			{
				int index2 = UnityEngine.Random.Range(0, list3.Count);
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(list3[index2]) as NpcEntity;
				list3.RemoveAt(index2);
				if (npcEntity2 != null && !npcEntity2.IsRandomNpc())
				{
					npcEntity = npcEntity2;
					break;
				}
			}
			if (npcEntity == null)
			{
				break;
			}
			long shopID = npcEntity.m_NpcPrototype.shopID;
			if (shopID != 0L)
			{
				List<ShopStoreItemData> list4 = Singleton<ShopStoreSystem>.Instance.OnEnterShopMode(npcEntity.guid, shopID);
				if (list4.Count > 0)
				{
					int index3 = UnityEngine.Random.Range(0, list4.Count);
					ItemPrototype itemPrototype = list4[index3].itemPrototype;
					if (itemPrototype != null)
					{
						RelationShipManager.Instance.AddGrowBuyItem(m_UnitEntity.guid, npcEntity.guid, itemPrototype.itemId);
						m_UnitEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, 1);
					}
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("NpcInteract中配置的数据，id:{0},里面商人proGuid:{1},的shopId为0，配置错误", npcEntity.guid, npcEntity.m_NpcPrototype.id);
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_Fish:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid))
			{
				break;
			}
			List<UnitEntity> list5 = new List<UnitEntity>();
			NpcEntity npcEntity3 = null;
			list5.AddRange(WorldManager.Instance.GetEntityDir().Values.ToList());
			int num3 = Mathf.Min(100, list5.Count);
			for (int j = 0; j < num3; j++)
			{
				int index6 = UnityEngine.Random.Range(0, list5.Count);
				NpcEntity npcEntity4 = list5[index6] as NpcEntity;
				list5.RemoveAt(index6);
				if (npcEntity4 != null && npcEntity4.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT)
				{
					npcEntity3 = npcEntity4;
					break;
				}
			}
			if (npcEntity3 != null)
			{
				long randomIDFromLootGroup = Tools.GetRandomIDFromLootGroup(Loot_items.GetInfoByGroupID(NpcPrototype.GetlootGroupIds(npcEntity3.m_NpcPrototype.id)[0]));
				if (randomIDFromLootGroup > 0)
				{
					RelationShipManager.Instance.AddGrowFish(m_UnitEntity.guid, npcEntity3.guid, randomIDFromLootGroup);
					m_UnitEntity.m_itemStorage.CreateAndAddByItemId(randomIDFromLootGroup, 1);
				}
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_BianLun:
		{
			if (!CanNpcJionGrowEvent(m_UnitEntity.guid))
			{
				break;
			}
			NpcEntity sameJingJieRandonNpcEntity = GetSameJingJieRandonNpcEntity(m_UnitEntity.guid);
			if (sameJingJieRandonNpcEntity != null)
			{
				if (UnityEngine.Random.Range(0, 10000) < 5000)
				{
					RelationShipManager.Instance.AddGrowBianLun(m_UnitEntity.guid, sameJingJieRandonNpcEntity.guid, list, list2);
					virtualEvent.DoReward();
				}
				else
				{
					RelationShipManager.Instance.AddGrowBianLun(sameJingJieRandonNpcEntity.guid, m_UnitEntity.guid, list, list2);
				}
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_WuPinJiaoHuan_HuoDe:
		{
			NpcEntity rdmRelationNpcEntity2 = GetRdmRelationNpcEntity(m_UnitEntity.guid);
			if (rdmRelationNpcEntity2 != null)
			{
				List<Item> allItemsAsItem2 = rdmRelationNpcEntity2.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
				if (allItemsAsItem2.Count > 0)
				{
					int index4 = UnityEngine.Random.Range(0, allItemsAsItem2.Count);
					Item item2 = allItemsAsItem2[index4];
					rdmRelationNpcEntity2.m_itemStorage.RemoveItem(item2.GetItemPro().itemId, 1);
					m_UnitEntity.m_itemStorage.CreateAndAddByItemId(item2.GetItemPro().itemId, 1);
					RelationShipManager.Instance.AddGrowItemHuoDe(m_UnitEntity.guid, rdmRelationNpcEntity2.guid, item2.GetItemPro().itemId);
					RelationShipManager.Instance.AddGrowItemShiQu(rdmRelationNpcEntity2.guid, item2.GetItemPro().itemId);
				}
			}
			break;
		}
		case EntrustEventPrototype.RandomNpcEventType.EET_WuPinJiaoHuan_ShiQu:
		{
			NpcEntity rdmRelationNpcEntity = GetRdmRelationNpcEntity(m_UnitEntity.guid);
			if (rdmRelationNpcEntity != null)
			{
				List<Item> allItemsAsItem = rdmRelationNpcEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
				if (allItemsAsItem.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, allItemsAsItem.Count);
					Item item = allItemsAsItem[index];
					rdmRelationNpcEntity.m_itemStorage.CreateAndAddByItemId(item.GetItemPro().itemId, 1);
					m_UnitEntity.m_itemStorage.RemoveItem(item.GetItemPro().itemId, 1);
					RelationShipManager.Instance.AddGrowItemShiQu(m_UnitEntity.guid, item.GetItemPro().itemId);
					RelationShipManager.Instance.AddGrowItemHuoDe(rdmRelationNpcEntity.guid, m_UnitEntity.guid, item.GetItemPro().itemId);
				}
			}
			break;
		}
		default:
			DebugManager.ExDebugLogErrorFormat("随机Npc成长事件EntrustEventPrototype.id:{0}类型配置错误", infoById.id);
			break;
		}
		virtualEvent = null;
	}

	private bool CanNpcJionGrowEvent(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return false;
		}
		if (!npcEntity.IsRandomNpc())
		{
			return false;
		}
		if (npcEntity.m_UnitController != null && npcEntity.m_UnitController.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (Vector3.SqrMagnitude(npcEntity.savePos - PlayerController.Instance.Position) < (float)WorldManager.Instance.removedis)
		{
			return false;
		}
		if (npcEntity.m_CompareWithPlayer)
		{
			return false;
		}
		if (npcEntity.m_RobbedByPlayer)
		{
			return false;
		}
		if (npcEntity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
		{
			return false;
		}
		MenPaiEntity menPai = npcEntity.GetMenPai();
		if (menPai != null && menPai.CheckNpcJoinWork(guid))
		{
			return false;
		}
		if (npcEntity.IsJailNpc() || Singleton<JailManager>.Instance.IsJailNpc(guid))
		{
			return false;
		}
		foreach (KeyValuePair<long, MenPaiEntity> item in Singleton<MenPaiManager>.Instance.MenPaiDic)
		{
			if (item.Value.IsTiaoZhanNpc(guid))
			{
				return false;
			}
		}
		if (PlayerController.Instance.m_PlayerEntity.GetMenPai().CheckNpcJoinWork(guid))
		{
			return false;
		}
		if (npcEntity.IsDead() || !npcEntity.m_CanInteract || WorldManager.Instance.m_WillRemoveId.Contains(npcEntity.guid) || !npcEntity.IsJiaoHuNpc())
		{
			return false;
		}
		if (!npcEntity.IsHumanOrAnimal() || npcEntity.IsAnimal())
		{
			return false;
		}
		if (TeamManager.Instance.IsPlayerTeamID(npcEntity.m_TeamId))
		{
			return false;
		}
		NpcPrototype.NPC_SUB_TYPE npcSubType = npcEntity.m_NpcPrototype.NpcSubType;
		if ((uint)(npcSubType - 2) <= 1u || (uint)(npcSubType - 5) <= 7u)
		{
			return false;
		}
		return true;
	}

	private NpcEntity GetSameJingJieRandonNpcEntity(long sourceNpcGuid)
	{
		NpcEntity result = null;
		if (WorldManager.Instance.GetEntity(sourceNpcGuid) is NpcEntity)
		{
			new List<NpcEntity>();
			int jingjieGangLevel = m_UnitEntity.jingjieGangLevel;
			List<UnitEntity> list = new List<UnitEntity>();
			list.AddRange(WorldManager.Instance.GetEntityDir().Values.ToList());
			int num = Mathf.Min(100, list.Count);
			for (int i = 0; i < num; i++)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				NpcEntity npcEntity = list[index] as NpcEntity;
				list.RemoveAt(index);
				if (npcEntity != null && npcEntity.guid != sourceNpcGuid && npcEntity.m_SpellManager != null && npcEntity.jingjieGangLevel == jingjieGangLevel && CanNpcJionGrowEvent(npcEntity.guid))
				{
					result = npcEntity;
					break;
				}
			}
		}
		return result;
	}

	private NpcEntity GetRdmRelationNpcEntity(long guid)
	{
		NpcEntity result = null;
		if (CanNpcJionGrowEvent(guid))
		{
			List<NpcEntity> list = new List<NpcEntity>();
			for (int i = 0; i < 13; i++)
			{
				foreach (uint item in RelationShipManager.Instance.GetRelationShipByNpcId(m_UnitEntity.guid, (RELATION_TYPE)i))
				{
					if (CanNpcJionGrowEvent((int)item) && WorldManager.Instance.GetEntity((int)item) is NpcEntity { m_itemStorage: not null } npcEntity)
					{
						list.Add(npcEntity);
					}
				}
			}
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				result = list[index];
			}
		}
		return result;
	}
}
