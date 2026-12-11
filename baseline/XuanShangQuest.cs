using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class XuanShangQuest
{
	public string m_UniqueId = "";

	public long m_NpcId;

	public long m_ProtoId;

	public double m_AcceptTime;

	public double m_FinishTime;

	public double m_FailedTime;

	public double m_StartEventTime;

	public string m_ConsignorName;

	public double m_InitTime;

	public int m_MapAreaGroupId;

	public int m_CurrentXuanShangLevel;

	public XuanShangQuestState m_XuanShangQuestState;

	public EntrustEventPrototype Prototype;

	public List<NeedKillNpcItem> m_NeedKillNpcItems = new List<NeedKillNpcItem>();

	public NeedItemInfo m_NeedItemInfo;

	public long m_BeAttackSectNpcId;

	public Dictionary<string, string> m_ReplaceDesDic = new Dictionary<string, string>();

	public long m_NeedJiaoMieSpwanPointId;

	public int m_DhqbTargetSectId;

	public int m_DhqbQingBaoItemSectId;

	public long m_DhqbTargetNpcId;

	public ulong m_DhqbTargetItemUniqueId;

	public int m_CommonTargetCount;

	public List<Item> m_RewardItems = new List<Item>();

	public Dictionary<int, int> m_RewardAttris = new Dictionary<int, int>();

	private bool m_ZhuiZong;

	public bool m_IsZhiYing;

	private Vector3 m_CachedTargetPos = Vector3.zero;

	private float m_CachedTargetPosTime;

	public bool m_LastCanFinish;

	public bool m_NotShowOnXuanShangBangView;

	public int m_PaiBieId;

	public List<long> dynamicRefreshId = new List<long>();

	private double m_MarkTime = -1.0;

	private float passTime;

	private int passDay;

	private List<long> m_ZhuZhanIdList = new List<long>();

	private bool m_IsZhuZhanNpcLeave;

	public bool m_IsCapture;

	public NeedItemInfo m_ExtraItemInfo;

	public bool m_GetQuestItem;

	public bool m_GetExtraReward;

	private static Dictionary<int, List<int>> m_HaoGanLevelsDic = new Dictionary<int, List<int>>
	{
		{
			1,
			new List<int> { 1, 2 }
		},
		{
			2,
			new List<int> { 2, 3 }
		},
		{
			3,
			new List<int> { 3, 4 }
		},
		{
			4,
			new List<int> { 4, 5, 6 }
		},
		{
			5,
			new List<int> { 6, 7 }
		}
	};

	private static List<long> TEMP = new List<long>();

	private const string NPCID_PATTERN = "\\{NPCID:(\\d+)\\}";

	public bool ZhuiZong
	{
		get
		{
			return m_ZhuiZong;
		}
		set
		{
			m_ZhuiZong = value;
			if (!m_ZhuiZong)
			{
				m_IsZhiYing = false;
			}
		}
	}

	public bool IsMarked { get; private set; }

	public bool IsMarkable
	{
		get
		{
			if (m_NeedKillNpcItems.Count > 0)
			{
				return Prototype.eventType != 109;
			}
			return false;
		}
	}

	public bool IsGuanMenQuest => Singleton<JailManager>.Instance.IsGuanMenQuestNpc(m_NpcId);

	public bool IsZhuaBuQuest
	{
		get
		{
			if (IsGuanMenQuest)
			{
				return Prototype.eventType == 102;
			}
			return false;
		}
	}

	public bool IsKaoWenQuest
	{
		get
		{
			if (IsGuanMenQuest)
			{
				return Prototype.eventType == 109;
			}
			return false;
		}
	}

	private bool IsAuctionRobQuest
	{
		get
		{
			if (Prototype != null)
			{
				return Prototype.eventType == 110;
			}
			return false;
		}
	}

	public bool InitByAuctionRob(long protoId, long targetNpcId, long itemId)
	{
		if (!Init(protoId, 1L))
		{
			return false;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(targetNpcId) as NpcEntity;
		NeedKillNpcItem item = new NeedKillNpcItem
		{
			npcId = npcEntity.guid,
			needKillCount = 1,
			npcName = $"1|{targetNpcId}"
		};
		m_NeedKillNpcItems.Add(item);
		m_NeedItemInfo = default(NeedItemInfo);
		m_NeedItemInfo.itemId = itemId;
		m_NeedItemInfo.count = 1;
		return true;
	}

	public string GetConsignorName()
	{
		if (long.TryParse(m_ConsignorName, out var result))
		{
			return Stringlang.GetStr(result);
		}
		return m_ConsignorName;
	}

	public bool Init(long m_ProtoId, long npcid, int PaiBieId = 0)
	{
		m_UniqueId = Guid.NewGuid().ToString("N");
		this.m_ProtoId = m_ProtoId;
		m_NpcId = npcid;
		Prototype = EntrustEventPrototype.mTemplateList[m_ProtoId];
		m_InitTime = PlayerQuest.mainQuestTimeSecond;
		m_XuanShangQuestState = XuanShangQuestState.None;
		if (Tools.IsStrAvailable(Prototype.GetConsignorName()))
		{
			m_ConsignorName = Prototype.GetConsignorName();
		}
		else
		{
			RandomName.RandomNameStr(NpcProBaseType.NPBT_MALE, ref m_ConsignorName);
		}
		m_CurrentXuanShangLevel = GenerateEntrustLevel();
		if (Prototype.star > 0)
		{
			m_CurrentXuanShangLevel = Prototype.star;
		}
		bool result = DoInitPostAction(Prototype);
		m_RewardItems.Clear();
		m_RewardAttris.Clear();
		GenerateRewardItems(Prototype);
		GenerateRewardItems2(Prototype);
		m_PaiBieId = PaiBieId;
		return result;
	}

	private void GenerateRewardItems2(EntrustEventPrototype entrustEventPrototype)
	{
		if (m_CurrentXuanShangLevel <= 0 || string.IsNullOrEmpty(entrustEventPrototype.rewardId2))
		{
			return;
		}
		string[] array = entrustEventPrototype.rewardId2.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length < 2)
			{
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num);
			infoByGroupID = infoByGroupID.Where(delegate(Loot_items e)
			{
				if (e.loottype == 2 && e.lootlevel == m_CurrentXuanShangLevel)
				{
					return true;
				}
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(e.lootItemid);
				return (itemPrototype2 != null && (BaseProbability.IsInValue(itemPrototype2.levelPro, m_CurrentXuanShangLevel) || e.lootlevel == m_CurrentXuanShangLevel)) ? true : false;
			}).ToList();
			if (infoByGroupID.Count <= 0 || num2 <= 0)
			{
				continue;
			}
			for (int num3 = 0; num3 < num2; num3++)
			{
				Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
				sbyte loottype = loot_items.loottype;
				switch (loottype)
				{
				case 0:
				{
					int num5 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					if (num5 > 0)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
						if (itemPrototype != null)
						{
							Item item = new Item();
							item.Create(itemPrototype);
							item.SetOverlap(num5);
							m_RewardItems.Add(item);
						}
					}
					break;
				}
				case 2:
				{
					if (!(WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity))
					{
						break;
					}
					int menpaidaibiItemId = MenPai.GetInfoById(npcEntity.sectid).menpaidaibiItemId;
					if (ItemPrototype.mTemplateList.TryGetValue(menpaidaibiItemId, out var value))
					{
						int num6 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
						if (num6 > 0)
						{
							Item item2 = new Item();
							item2.Create(value);
							item2.SetOverlap(num6);
							m_RewardItems.Add(item2);
						}
					}
					break;
				}
				default:
				{
					if (!m_RewardAttris.ContainsKey(loottype))
					{
						m_RewardAttris[loottype] = 0;
					}
					int num4 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					m_RewardAttris[loottype] += num4;
					break;
				}
				}
			}
		}
	}

	private int GenerateEntrustLevel()
	{
		int num = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
		float num2 = 0.2f + WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.XuanShangGaoJiShiJian, 0.2f);
		if (UnityEngine.Random.Range(0f, 1f) >= num2)
		{
			num++;
		}
		if (num >= 13)
		{
			num = 13;
		}
		int num3 = num / 2 + 1;
		int playerToNpcHaoGanLevel = GetPlayerToNpcHaoGanLevel();
		if (!m_HaoGanLevelsDic[playerToNpcHaoGanLevel].Contains(num3))
		{
			num3--;
			if (num3 <= 1)
			{
				num3 = 1;
			}
		}
		return num3;
	}

	private int GetPlayerToNpcHaoGanLevel()
	{
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, m_NpcId);
		int result = 5;
		if (haoganValue < 100)
		{
			result = 5;
		}
		if (haoganValue < 75)
		{
			result = 4;
		}
		if (haoganValue < 50)
		{
			result = 3;
		}
		if (haoganValue < 25)
		{
			result = 2;
		}
		if (haoganValue == 0)
		{
			result = 1;
		}
		if (haoganValue < 0)
		{
			result = 2;
		}
		if (haoganValue < -25)
		{
			result = 3;
		}
		if (haoganValue < -50)
		{
			result = 4;
		}
		if (haoganValue < -75)
		{
			result = 5;
		}
		return result;
	}

	private bool DoInitPostAction(EntrustEventPrototype prototype)
	{
		switch (prototype.eventType)
		{
		case 1:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array3 = prototype.eventAcceptAction.paramStr.Split(";");
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array8 = array3[i].Split("|");
				switch (int.Parse(array8[0]))
				{
				case 0:
				{
					NeedKillNpcItem item5 = default(NeedKillNpcItem);
					item5.npcPropId = int.Parse(array8[1]);
					item5.needKillCount = int.Parse(array8[2]);
					item5.npcName = $"-1|{item5.npcPropId}";
					m_NeedKillNpcItems.Add(item5);
					break;
				}
				case 1:
				{
					List<NpcEntity> list = (from e in WorldManager.Instance.GetEntityDir()
						where e.Value is NpcEntity && (e.Value as NpcEntity).IsRandomNpc()
						select e.Value as NpcEntity).ToList();
					if (list.Count > 0)
					{
						NpcEntity npcEntity9 = list[UnityEngine.Random.Range(0, list.Count)];
						NeedKillNpcItem item4 = new NeedKillNpcItem
						{
							npcId = npcEntity9.guid,
							needKillCount = 1,
							npcName = $"1|{npcEntity9.guid}"
						};
						m_NeedKillNpcItems.Add(item4);
					}
					break;
				}
				}
			}
			break;
		}
		case 2:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array10 = prototype.eventAcceptAction.paramStr.Split("|");
			string[] array11 = array10[0].Split('&');
			int lootGroupId = int.Parse(array11[UnityEngine.Random.Range(0, array11.Length)]);
			int result3 = 1;
			int.TryParse(array10[1], out result3);
			Loot_items oneItemByGroupId = LootMgr.Instance.GetOneItemByGroupId(lootGroupId);
			if (oneItemByGroupId != null)
			{
				m_NeedItemInfo.itemId = oneItemByGroupId.lootItemid;
				m_NeedItemInfo.count = result3;
			}
			break;
		}
		case 5:
			m_MapAreaGroupId = Tools.GetRandomKeyPairDictionary(MapAreaPrototype.mTemplateListByGroupId).Key;
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("XuanShangQuest Init() XSET_XunBao m_MapAreaGroupId: {0} areaName: {1}", m_MapAreaGroupId, (from e in MapAreaPrototype.mTemplateListByGroupId[m_MapAreaGroupId]
					where e.name != 0
					select e.name).FirstOrDefault());
			}
			break;
		case 101:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array9 = Prototype.eventAcceptAction.paramStr.Split("|");
			if (array9.Length < 1)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			int num18 = int.Parse(array9[0]);
			if (!(WorldManager.Instance.GetEntity(num18) is NpcEntity))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} npc不存在  ", num18);
				}
				return false;
			}
			if (!AppGame.Instance.mbRandomNpc)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 没有开启随机npc 跳过", num18);
				}
				return false;
			}
			int entitySectID = Singleton<SectSystem>.Instance.GetEntitySectID(num18);
			List<long> sectMember = Singleton<SectSystem>.Instance.GetSectMember(entitySectID);
			sectMember = (from e in sectMember
				select WorldManager.Instance.GetEntity(e) as NpcEntity into e
				where e?.IsRandomNpc() ?? false
				select e.guid).ToList();
			if (sectMember.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("NPC:{0} 的势力没有npc 尝试直接刷一个npc出来", num18);
				}
				List<SpawnPointPrototype> list3 = (from e in SpawnPointPrototype.mTemplateList
					where e.Value.id >= 72000 && e.Value.id < 80000 && e.Value.isActive == 1
					where Vector3.Distance(PlayerController.Instance.Position, new Vector3(e.Value.x, e.Value.y, e.Value.z)) > 50f
					select e.Value).ToList();
				if (list3.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("悬赏任务 {0} npc不存在 尝试直接刷一个npc出来 但是么有合适的 SpawnPoint", m_ProtoId);
					}
					return false;
				}
				long realPointId = RandomNpcManager.Instance.SingleRefresh(list3[UnityEngine.Random.Range(0, list3.Count)].id, needUpdateOnce: true);
				dynamicRefreshId.Add(m_NeedJiaoMieSpwanPointId);
				long num19 = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
				NpcEntity entity = WorldManager.Instance.GetEntity(num19) as NpcEntity;
				Singleton<SectSystem>.Instance.ModifySectMember(entitySectID, entity);
				sectMember.Add(num19);
			}
			m_BeAttackSectNpcId = sectMember[UnityEngine.Random.Range(0, sectMember.Count)];
			List<long> list4 = new List<long>();
			if (list4.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("NPC:{0} 没有敌对npc 尝试直接刷一个npc出来", num18);
				}
				List<int> enemySectIds2 = Singleton<SectSystem>.Instance.GetEnemySectIds(num18);
				if (enemySectIds2.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("NPC:{0} 没有敌对npc 尝试直接刷一个npc出来 但是这个npc没有敌对势力 刷出来的npc不知道该设置成那个势力", num18);
					}
					return false;
				}
				short sectid2 = (short)enemySectIds2[UnityEngine.Random.Range(0, enemySectIds2.Count)];
				List<SpawnPointPrototype> list5 = (from e in SpawnPointPrototype.mTemplateList
					where e.Value.id >= 72000 && e.Value.id < 80000 && e.Value.isActive == 1
					where Vector3.Distance(PlayerController.Instance.Position, new Vector3(e.Value.x, e.Value.y, e.Value.z)) > 50f
					select e.Value).ToList();
				if (list5.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("NPC:{0} 没有敌对npc 尝试直接刷一个npc出来 但是没有合适的 SpawnPoint 尝试生成一个SpawnPoint 但是失败了 不知道怎么生成", m_ProtoId);
					}
					return false;
				}
				long num20 = RandomNpcManager.Instance.SingleRefresh(list5[UnityEngine.Random.Range(0, list5.Count)].id, needUpdateOnce: true);
				dynamicRefreshId.Add(num20);
				long num21 = RandomNpcManager.Instance.GetNpcGuidListFirst(num20);
				NpcEntity entity2 = WorldManager.Instance.GetEntity(num21) as NpcEntity;
				Singleton<SectSystem>.Instance.ModifySectMember(sectid2, entity2);
				NpcEntity npcEntity12 = WorldManager.Instance.GetEntity(num21) as NpcEntity;
				if (prototype.star * 2 > 13 && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("EntrustEventPrototype.id:{0}中star配置错误，prototype.star * 2超过13了", prototype.id);
				}
				int jingjieGangLevel3 = npcEntity12.jingjieGangLevel;
				int num22 = Math.Clamp(prototype.star * 2, 0, 13);
				if (num22 > jingjieGangLevel3)
				{
					npcEntity12.InitRandomNpc((sbyte)num22);
					npcEntity12.m_JingJieGraphMgr.ActiveByGangLevel();
				}
				list4.Add(num21);
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("刷了一个npc出来 {0}", num21);
				}
			}
			long guid5 = list4[UnityEngine.Random.Range(0, list4.Count)];
			NpcEntity npcEntity13 = WorldManager.Instance.GetEntity(guid5) as NpcEntity;
			NeedKillNpcItem item7 = new NeedKillNpcItem
			{
				npcId = npcEntity13.guid,
				needKillCount = 1,
				npcName = $"1|{npcEntity13.guid}"
			};
			m_NeedKillNpcItems.Add(item7);
			m_ReplaceDesDic.Clear();
			NpcEntity npcEntity14 = WorldManager.Instance.GetEntity(m_BeAttackSectNpcId) as NpcEntity;
			string value = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity14.GetNpcName(), "f46e34"), npcEntity14.guid.ToString()));
			m_ReplaceDesDic["A"] = value;
			string entitySectName = Singleton<SectSystem>.Instance.GetEntitySectName(npcEntity13.guid);
			m_ReplaceDesDic["B"] = entitySectName;
			m_ReplaceDesDic["C"] = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity13.GetNpcName(), "f46e34"), npcEntity13.guid.ToString()));
			string posAreaName = MapManager.Instance.GetPosAreaName(npcEntity13.savePos);
			m_ReplaceDesDic["D"] = posAreaName;
			m_ReplaceDesDic["E"] = $"{(int)npcEntity13.savePos.x},{(int)npcEntity13.savePos.y},{(int)npcEntity13.savePos.z}";
			break;
		}
		case 102:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array3 = prototype.eventAcceptAction.paramStr.Split(";");
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array7 = array3[i].Split("|");
				int num13 = int.Parse(array7[0]);
				int needKillCount2 = 1;
				long num14 = 0L;
				switch (num13)
				{
				case 0:
					if (WorldManager.Instance.GetEntity(int.Parse(array7[1])) is NpcEntity npcEntity6)
					{
						num14 = npcEntity6.guid;
						npcEntity6.GetNpcName();
					}
					break;
				}
				NpcEntity npcEntity7 = null;
				if (num14 == 0L)
				{
					List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes4 = GetEntrustRandomNpcSpawnPointPrototypes(prototype, bCheckGangId: true);
					if (entrustRandomNpcSpawnPointPrototypes4.Count <= 0)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
						}
						return false;
					}
					long num15 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes4[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes4.Count)].id, needUpdateOnce: true);
					dynamicRefreshId.Add(num15);
					long guid3 = RandomNpcManager.Instance.GetNpcGuidListFirst(num15);
					npcEntity7 = WorldManager.Instance.GetEntity(guid3) as NpcEntity;
					if (npcEntity7 == null)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
						}
						return false;
					}
				}
				else
				{
					npcEntity7 = WorldManager.Instance.GetEntity(num14) as NpcEntity;
				}
				npcEntity7.m_NotChangeHaogan = true;
				npcEntity7.m_NotChangeHaogan = true;
				NeedKillNpcItem item3 = new NeedKillNpcItem
				{
					npcId = npcEntity7.guid,
					needKillCount = needKillCount2,
					npcName = $"1|{npcEntity7.guid}"
				};
				m_NeedKillNpcItems.Add(item3);
			}
			if (WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity8)
			{
				m_ReplaceDesDic["A"] = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity8.GetNpcName(), "f46e34"), npcEntity8.guid.ToString()));
			}
			break;
		}
		case 103:
		{
			List<int> enemySectIds = Singleton<SectSystem>.Instance.GetEnemySectIds(m_NpcId);
			if (enemySectIds.Count <= 0)
			{
				return false;
			}
			short sectid = (short)enemySectIds[UnityEngine.Random.Range(0, enemySectIds.Count)];
			List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes5 = GetEntrustRandomNpcSpawnPointPrototypes(prototype);
			if (entrustRandomNpcSpawnPointPrototypes5.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NPC:{0} 没有敌对npc 尝试直接刷一个npc出来 但是没有合适的 SpawnPoint 尝试生成一个SpawnPoint 但是失败了 不知道怎么生成", m_ProtoId);
				}
				return false;
			}
			long num16 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes5[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes5.Count)].id, needUpdateOnce: true);
			dynamicRefreshId.Add(num16);
			long guid4 = RandomNpcManager.Instance.GetNpcGuidListFirst(num16);
			NpcEntity npcEntity10 = WorldManager.Instance.GetEntity(guid4) as NpcEntity;
			Singleton<SectSystem>.Instance.ModifySectMember(sectid, npcEntity10);
			if (prototype.star * 2 > 13 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("EntrustEventPrototype.id:{0}中star配置错误，prototype.star * 2超过13了", prototype.id);
			}
			int jingjieGangLevel2 = npcEntity10.jingjieGangLevel;
			int num17 = Math.Clamp(prototype.star * 2, 0, 13);
			if (num17 > jingjieGangLevel2)
			{
				npcEntity10.InitRandomNpc((sbyte)num17);
				npcEntity10.m_JingJieGraphMgr.ActiveByGangLevel();
			}
			npcEntity10.m_MastCanJueDou = true;
			NeedKillNpcItem item6 = new NeedKillNpcItem
			{
				npcId = npcEntity10.guid,
				needKillCount = 1,
				npcName = $"1|{npcEntity10.guid}"
			};
			npcEntity10.GetNpcName();
			m_NeedKillNpcItems.Add(item6);
			break;
		}
		case 104:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array3 = prototype.eventAcceptAction.paramStr.Split(";");
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array4 = array3[i].Split("|");
				bool flag = int.Parse(array4[0]) == 1;
				int num6 = int.Parse(array4[1]);
				int needKillCount = 1;
				long num7 = 0L;
				int tempalteNpcId = 0;
				switch (num6)
				{
				case 0:
					if (WorldManager.Instance.GetEntity(int.Parse(array4[2])) is NpcEntity npcEntity4)
					{
						num7 = npcEntity4.guid;
						npcEntity4.GetNpcName();
					}
					break;
				case 2:
					tempalteNpcId = int.Parse(array4[2]);
					break;
				}
				NpcEntity npcEntity5 = null;
				if (num7 == 0L)
				{
					List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes3 = GetEntrustRandomNpcSpawnPointPrototypes(prototype);
					if (entrustRandomNpcSpawnPointPrototypes3.Count <= 0)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
						}
						return false;
					}
					long num8 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes3[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes3.Count)].id, needUpdateOnce: true, tempalteNpcId);
					dynamicRefreshId.Add(num8);
					long guid2 = RandomNpcManager.Instance.GetNpcGuidListFirst(num8);
					npcEntity5 = WorldManager.Instance.GetEntity(guid2) as NpcEntity;
					if (npcEntity5 == null)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
						}
						return false;
					}
					npcEntity5.m_CannotJueDou = true;
					npcEntity5.m_MastCanQieCuo = true;
				}
				else
				{
					npcEntity5 = WorldManager.Instance.GetEntity(num7) as NpcEntity;
				}
				NeedKillNpcItem item2 = new NeedKillNpcItem
				{
					npcId = npcEntity5.guid,
					needKillCount = needKillCount,
					npcName = $"1|{npcEntity5.guid}",
					justWin = flag,
					justQieCuo = !flag
				};
				m_NeedKillNpcItems.Add(item2);
			}
			break;
		}
		case 105:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			if (int.TryParse(prototype.eventAcceptAction.paramStr, out var result))
			{
				SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(result);
				int num11 = (int)infoById.x;
				_ = infoById.y;
				int num12 = (int)infoById.z;
				m_ReplaceDesDic["A"] = $"{num11},{num12}";
			}
			else
			{
				Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
			}
			break;
		}
		case 106:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			List<ushort> entityFeiHaoYouSectIds = Singleton<SectSystem>.Instance.GetEntityFeiHaoYouSectIds(m_NpcId);
			if (entityFeiHaoYouSectIds.Count <= 0)
			{
				return false;
			}
			int num3 = entityFeiHaoYouSectIds[UnityEngine.Random.Range(0, entityFeiHaoYouSectIds.Count)];
			if (num3 == 0)
			{
				return false;
			}
			m_DhqbTargetSectId = num3;
			switch (int.Parse(prototype.eventAcceptAction.paramStr.Split("|")[0]))
			{
			case 0:
				m_DhqbQingBaoItemSectId = Singleton<SectSystem>.Instance.GetEntitySectID(m_NpcId);
				break;
			case 1:
				m_DhqbQingBaoItemSectId = m_DhqbTargetSectId;
				break;
			}
			List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes2 = GetEntrustRandomNpcSpawnPointPrototypes(prototype);
			if (entrustRandomNpcSpawnPointPrototypes2.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
				}
				return false;
			}
			long num4 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes2[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes2.Count)].id, needUpdateOnce: true);
			dynamicRefreshId.Add(num4);
			long guid = RandomNpcManager.Instance.GetNpcGuidListFirst(num4);
			if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity3))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
				}
				return false;
			}
			Singleton<SectSystem>.Instance.ModifySectMember((short)m_DhqbTargetSectId, npcEntity3);
			if (m_CurrentXuanShangLevel * 2 > 13 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("生成委托等级错误，m_CurrentXuanShangLevel.star * 2超过13了", prototype.id);
			}
			int jingjieGangLevel = npcEntity3.jingjieGangLevel;
			int num5 = Math.Clamp(m_CurrentXuanShangLevel * 2, 0, 13);
			if (num5 > jingjieGangLevel)
			{
				npcEntity3.InitRandomNpc((sbyte)num5);
				npcEntity3.m_JingJieGraphMgr.ActiveByGangLevel();
			}
			m_DhqbTargetNpcId = npcEntity3.guid;
			m_ReplaceDesDic["E"] = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity3.GetNpcName(), "f46e34"), npcEntity3.guid.ToString()));
			string sectName = Singleton<SectSystem>.Instance.GetSectName(m_DhqbQingBaoItemSectId);
			m_ReplaceDesDic["I"] = DataManager.Color(string.Format(LocalString.qingbao, sectName), "f46e34");
			break;
		}
		case 107:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			string[] array5 = prototype.eventAcceptAction.paramStr.Split("|");
			if (array5.Length < 2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏：{0} 配置错误", prototype.id);
				}
				return false;
			}
			string[] array6 = array5[0].Split('&');
			int num9 = int.Parse(array6[UnityEngine.Random.Range(0, array6.Length)]);
			int num10 = int.Parse(array5[1]);
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num9);
			infoByGroupID = infoByGroupID.Where(delegate(Loot_items e)
			{
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
				return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, m_CurrentXuanShangLevel) || e.lootlevel == m_CurrentXuanShangLevel)) ? true : false;
			}).ToList();
			if (infoByGroupID.Count <= 0 || num10 <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarningFormat("悬赏：{0} 配置错误 没有找到可用的道具", prototype.id);
				}
				return false;
			}
			Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
			if (loot_items != null)
			{
				m_NeedItemInfo.itemId = loot_items.lootItemid;
				m_NeedItemInfo.count = num10;
				m_CommonTargetCount = num10;
			}
			break;
		}
		case 108:
			if (!string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				List<string> list2 = prototype.eventAcceptAction.paramStr.Split("|").ToList();
				if (list2.Count > 0 && int.TryParse(list2.First(), out var result2) && WorldManager.Instance.GetEntity(result2) is NpcEntity npcEntity11)
				{
					m_ReplaceDesDic["E"] = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity11.GetNpcName(), "f46e34"), npcEntity11.guid.ToString()));
				}
			}
			break;
		case 109:
		{
			if (string.IsNullOrEmpty(prototype.eventAcceptAction.paramStr))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏任务 {0} 配置不对", m_ProtoId);
				}
				return false;
			}
			if (!IsKaoWenQuest)
			{
				return false;
			}
			int jailGroupIdByNpcId = Singleton<JailManager>.Instance.GetJailGroupIdByNpcId(m_NpcId);
			NpcEntity npcEntity = Singleton<JailManager>.Instance.GetZhuaBuNpcEntity(jailGroupIdByNpcId);
			if (npcEntity == null)
			{
				JailInfo infoByGroup = JailInfo.GetInfoByGroup(jailGroupIdByNpcId);
				if (infoByGroup == null)
				{
					return false;
				}
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes = GetEntrustRandomNpcSpawnPointPrototypes(prototype);
				if (entrustRandomNpcSpawnPointPrototypes.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
					}
					return false;
				}
				long num = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes.Count)].id, needUpdateOnce: true);
				dynamicRefreshId.Add(num);
				long num2 = RandomNpcManager.Instance.GetNpcGuidListFirst(num);
				npcEntity = WorldManager.Instance.GetEntity(num2) as NpcEntity;
				if (npcEntity == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("悬赏：{0} 随机生成npc失败", Prototype.id);
					}
					return false;
				}
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(infoByGroup.npcid) as NpcEntity;
				npcEntity.isActive = true;
				npcEntity.m_JailPos = npcEntity2._savePos;
				npcEntity.savePos = npcEntity2.savePos;
				Singleton<JailManager>.Instance.EnterJailByGroup(num2, jailGroupIdByNpcId);
			}
			npcEntity.m_NotChangeHaogan = true;
			NeedKillNpcItem item = new NeedKillNpcItem
			{
				npcId = npcEntity.guid,
				needKillCount = 1,
				npcName = $"1|{npcEntity.guid}"
			};
			m_NeedKillNpcItems.Add(item);
			string[] array = Prototype.eventAcceptAction.paramStr.Split(";");
			string[] array2 = array[0].Split("|");
			m_ExtraItemInfo.itemId = int.Parse(array2[0]);
			if (array2.Length > 1)
			{
				m_ExtraItemInfo.itemId = int.Parse(array2[UnityEngine.Random.Range(0, array2.Length)]);
			}
			m_ExtraItemInfo.count = 1;
			m_NeedItemInfo.itemId = int.Parse(array[1]);
			m_NeedItemInfo.count = 1;
			break;
		}
		}
		return true;
	}

	private void GenerateRewardItems(EntrustEventPrototype entrustEventPrototype)
	{
		m_RewardItems.Clear();
		m_RewardAttris.Clear();
		string[] array;
		if (!string.IsNullOrEmpty(entrustEventPrototype.finishAddItems))
		{
			array = entrustEventPrototype.finishAddItems.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("|");
				if (array2.Length != 2)
				{
					continue;
				}
				int num = int.Parse(array2[0]);
				int num2 = int.Parse(array2[1]);
				if (num2 > 0)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						item.SetOverlap(num2);
						m_RewardItems.Add(item);
					}
				}
				else
				{
					_ = 0;
				}
			}
		}
		if (entrustEventPrototype.rewardId > 0)
		{
			foreach (Loot_items item3 in LootMgr.Instance.GetLootItemListByGroupId(entrustEventPrototype.rewardId))
			{
				sbyte loottype = item3.loottype;
				if (loottype == 0)
				{
					int num3 = UnityEngine.Random.Range(item3.countMin, item3.countMax + 1);
					if (num3 > 0)
					{
						ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(item3.lootItemid);
						if (itemPrototype2 != null)
						{
							Item item2 = new Item();
							item2.Create(itemPrototype2);
							item2.SetOverlap(num3);
							m_RewardItems.Add(item2);
						}
					}
				}
				else
				{
					if (!m_RewardAttris.ContainsKey(loottype))
					{
						m_RewardAttris[loottype] = 0;
					}
					int num4 = UnityEngine.Random.Range(item3.countMin, item3.countMax + 1);
					m_RewardAttris[loottype] += num4;
				}
			}
		}
		if (!Tools.IsStrAvailable(entrustEventPrototype.finishAddAttri))
		{
			return;
		}
		array = entrustEventPrototype.finishAddAttri.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split("|");
			if (array3.Length >= 2 && int.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2))
			{
				if (!m_RewardAttris.ContainsKey(result))
				{
					m_RewardAttris[result] = 0;
				}
				m_RewardAttris[result] += result2;
			}
		}
	}

	public void ManagerUpdate()
	{
		if (!IsMarked || m_IsZhuZhanNpcLeave)
		{
			return;
		}
		if (CanFinish(isAutoCheck: false) && !IsZhuZhanNpcInCombat())
		{
			IsMarked = false;
			RemoveZhuZhanNpc(isTimeOver: false);
			return;
		}
		passTime = (float)(PlayerQuest.mainQuestTimeSecond - m_MarkTime);
		passDay = Tools.GetRemainDayCount(passTime);
		if (passDay >= 1 && !IsZhuZhanNpcInCombat())
		{
			RemoveZhuZhanNpc(isTimeOver: true);
		}
	}

	public void DoAccept()
	{
		EntrustEventPrototype prototype = Prototype;
		m_AcceptTime = PlayerQuest.mainQuestTimeSecond;
		if (DoXuanShangAcceptPreAction(prototype))
		{
			StartEvent();
		}
	}

	private void StartEvent()
	{
		if (Prototype == null)
		{
			return;
		}
		EntrustEventPrototype xuanShangPrototype = Prototype;
		m_StartEventTime = PlayerQuest.mainQuestTimeSecond;
		m_XuanShangQuestState = XuanShangQuestState.Runing;
		if (xuanShangPrototype.eventAcceptDialog > 0)
		{
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			obj.ShowNpcTalk(xuanShangPrototype.eventAcceptDialog, 0L);
			obj.OnDialogClose = delegate
			{
				DoAcceptXuanShangAction(xuanShangPrototype);
			};
		}
		else
		{
			DoAcceptXuanShangAction(xuanShangPrototype);
		}
	}

	private bool DoXuanShangAcceptPreAction(EntrustEventPrototype prototype)
	{
		switch (prototype.eventType)
		{
		case 5:
			m_XuanShangQuestState = XuanShangQuestState.WaitAcceptCheck;
			return false;
		case 101:
		{
			for (int i = 0; i < m_NeedKillNpcItems.Count; i++)
			{
				NeedKillNpcItem needKillNpcItem = m_NeedKillNpcItems[i];
				if (!(WorldManager.Instance.GetEntity(needKillNpcItem.npcId) is NpcEntity))
				{
					needKillNpcItem.killedCount++;
				}
			}
			break;
		}
		case 106:
		{
			if (!(WorldManager.Instance.GetEntity(m_DhqbTargetNpcId) is NpcEntity npcEntity))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("悬赏:{0} 找不到npc:{1}", Prototype.id, m_DhqbTargetNpcId);
				}
				return false;
			}
			Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(37191L, 1);
			string sectName = Singleton<SectSystem>.Instance.GetSectName(m_DhqbQingBaoItemSectId);
			item.m_CustomItemName = string.Format(LocalString.qingbao, sectName);
			item.m_CustomItemDes = string.Format(LocalString.qingbao2, sectName, sectName);
			item.m_MastBeDuoQu = true;
			m_DhqbTargetItemUniqueId = item.SetUniqueId();
			break;
		}
		}
		return true;
	}

	private void DoAcceptXuanShangAction(EntrustEventPrototype xuanShangPrototype)
	{
		ZhuiZong = true;
		if (Tools.IsStrAvailable(xuanShangPrototype.acceptAddItems))
		{
			AddItems(xuanShangPrototype.acceptAddItems);
		}
		if (xuanShangPrototype.acceptScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)xuanShangPrototype.acceptScript, null, AutomatScript.ScriptType.ST_DIALOG);
		}
		DoAcceptPostAction(xuanShangPrototype);
	}

	private void DoAcceptPostAction(EntrustEventPrototype prototype)
	{
		switch (prototype.eventType)
		{
		case 105:
		{
			string[] array = prototype.eventAcceptAction.paramStr.Split("|");
			int num = int.Parse(array[UnityEngine.Random.Range(0, array.Length)]);
			m_NeedJiaoMieSpwanPointId = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true);
			dynamicRefreshId.Add(m_NeedJiaoMieSpwanPointId);
			if (m_NeedJiaoMieSpwanPointId == -1 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("悬赏接取失败:{0} 没有返回realPointId ", Prototype.id);
			}
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_NeedJiaoMieSpwanPointId);
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item2 in npcGuidListRef)
				{
					if (WorldManager.Instance.GetEntity(item2.guid) is NpcEntity npcEntity2)
					{
						NeedKillNpcItem item = new NeedKillNpcItem
						{
							npcPropId = npcEntity2.guid,
							needKillCount = 1,
							npcName = $"1|{npcEntity2.guid}"
						};
						m_NeedKillNpcItems.Add(item);
					}
				}
			}
			m_CommonTargetCount = m_NeedKillNpcItems.Count;
			break;
		}
		case 108:
		{
			foreach (string item3 in prototype.eventAcceptAction.paramStr.Split("|").ToList())
			{
				if (int.TryParse(item3, out var result) && WorldManager.Instance.GetEntity(result) is NpcEntity npcEntity)
				{
					npcEntity.isActive = true;
					npcEntity.m_UnitController?.SetObjectActive(active: true);
				}
			}
			break;
		}
		}
	}

	public void DestroyRefreshNpc()
	{
		foreach (long item in dynamicRefreshId)
		{
			TEMP.Clear();
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(item);
			for (int i = 0; i < npcGuidListRef?.Count; i++)
			{
				TEMP.Add(npcGuidListRef[i].guid);
			}
			foreach (long item2 in TEMP)
			{
				foreach (NeedKillNpcItem needKillNpcItem in m_NeedKillNpcItems)
				{
					if (item2 != needKillNpcItem.npcId)
					{
						continue;
					}
					if (!RandomNpcManager.Instance.CheckIsPlayerTeamOrMenPaiNpc(item2) && (!IsZhuaBuQuest || !CanFinish(isAutoCheck: false)))
					{
						if (IsKaoWenQuest)
						{
							Singleton<JailManager>.Instance.KaoWenNpcLeaveJail(Singleton<JailManager>.Instance.GetJailGroupIdByNpcId(m_NpcId), m_NeedKillNpcItems[0].npcId);
						}
						WorldManager.Instance.RemoveEntity(needKillNpcItem.npcId);
					}
					break;
				}
			}
			RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(item);
		}
		dynamicRefreshId.Clear();
		CheckSect(Prototype);
	}

	public void DoFinish()
	{
		if (IsKaoWenQuest && dynamicRefreshId.Count == 0)
		{
			Singleton<JailManager>.Instance.KaoWenNpcLeaveJail(Singleton<JailManager>.Instance.GetJailGroupIdByNpcId(m_NpcId), m_NeedKillNpcItems[0].npcId);
			WorldManager.Instance.RemoveEntity(m_NeedKillNpcItems[0].npcId);
		}
		DestroyRefreshNpc();
		if (Prototype.eventFinishDialog > 0)
		{
			DoFinisedDialog(Prototype);
		}
		else
		{
			DoFinisedAction(Prototype);
		}
		CommonTipView.Instance.ShowQuestTip(0, string.Format(LocalString.xuanshang3, GetXuanShangName()));
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("悬赏{0} 完成", Prototype.id);
		}
		m_FinishTime = PlayerQuest.mainQuestTimeSecond;
		Singleton<XuanShangManager>.Instance.FinishedXuanShangQuest(this);
		WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_MenPaiWeiTuoShuLiangCheck);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, 5);
		if (IsAuctionRobQuest)
		{
			Singleton<BuYeJingManager>.Instance.OnAuctionRobQuestFinish(m_NeedKillNpcItems[0].npcId);
		}
	}

	private bool AreAllKillTargetsCompleted()
	{
		List<NeedKillNpcItem> needKillNpcItems = m_NeedKillNpcItems;
		if (needKillNpcItems == null || needKillNpcItems.Count == 0)
		{
			return false;
		}
		int i = 0;
		for (int count = needKillNpcItems.Count; i < count; i++)
		{
			NeedKillNpcItem needKillNpcItem = needKillNpcItems[i];
			if (needKillNpcItem.killedCount < needKillNpcItem.needKillCount)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanFinish(bool isAutoCheck = true)
	{
		if (m_FinishTime > 0.0)
		{
			m_LastCanFinish = false;
			return false;
		}
		bool flag = true;
		EntrustEventPrototype prototype = Prototype;
		if (prototype == null)
		{
			return false;
		}
		if (prototype.finishCondition != null && !AnswerViewNew.IsMatchMultCondition(prototype.finishCondition, null))
		{
			m_LastCanFinish = false;
			return false;
		}
		if (isAutoCheck && !prototype.autoFinish)
		{
			m_LastCanFinish = false;
			return false;
		}
		switch (prototype.eventType)
		{
		case 1:
		case 102:
		case 103:
			flag = ((!IsZhuaBuQuest) ? AreAllKillTargetsCompleted() : m_IsCapture);
			break;
		case 2:
		case 107:
			if (isAutoCheck)
			{
				return false;
			}
			flag = m_NeedItemInfo.itemId > 0 && ((WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_NeedItemInfo.itemId) >= m_NeedItemInfo.count) ? true : false);
			break;
		case 5:
			if (m_XuanShangQuestState != XuanShangQuestState.None)
			{
				flag = false;
			}
			break;
		case 101:
			flag = AreAllKillTargetsCompleted();
			break;
		case 104:
			flag = AreAllKillTargetsCompleted();
			break;
		case 105:
		{
			flag = AreAllKillTargetsCompleted();
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_NeedJiaoMieSpwanPointId);
			bool flag2 = true;
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item in npcGuidListRef)
				{
					UnitEntity entity = WorldManager.Instance.GetEntity(item.guid);
					if (entity != null && entity is NpcEntity && !(entity as NpcEntity).IsDead())
					{
						flag2 = false;
						break;
					}
				}
			}
			flag = flag2;
			break;
		}
		case 106:
			flag = false;
			if (m_DhqbTargetItemUniqueId != 0 && WorldManager.Instance.m_PlayerEntity.m_itemStorage.IsHaveItemByUniqueId(m_DhqbTargetItemUniqueId))
			{
				flag = true;
			}
			break;
		case 109:
			flag = false;
			if (isAutoCheck)
			{
				return false;
			}
			return m_GetQuestItem;
		case 110:
			if (!(WorldManager.Instance.GetEntity(m_NeedKillNpcItems[0].npcId) is NpcEntity npcEntity) || npcEntity.IsDead())
			{
				if (WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(m_NeedKillNpcItems[0].npcId))
				{
					DoFinish();
					return true;
				}
				DoFail();
				return false;
			}
			if (Singleton<BuYeJingManager>.Instance.IsAuctionRobQuestItem(m_NeedKillNpcItems[0].npcId, m_NeedItemInfo.itemId))
			{
				return false;
			}
			DoFinish();
			return true;
		}
		if (m_LastCanFinish != flag)
		{
			MainView.instance?.RefreshQuest();
		}
		m_LastCanFinish = flag;
		MainView.instance?.m_MapPart?.SetQuestCanFinish(this, flag);
		return flag;
	}

	private void DoFinisedDialog(EntrustEventPrototype xuanShangPrototype)
	{
		int eventFinishDialog = xuanShangPrototype.eventFinishDialog;
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		obj.ShowNpcTalk(eventFinishDialog, 0L);
		obj.OnDialogClose = delegate
		{
			DoFinisedAction(Prototype);
		};
	}

	private void CheckSect(EntrustEventPrototype xuanShangPrototype)
	{
		if (xuanShangPrototype == null || xuanShangPrototype.eventType != 101 || string.IsNullOrEmpty(xuanShangPrototype.eventAcceptAction.paramStr))
		{
			return;
		}
		string[] array = Prototype.eventAcceptAction.paramStr.Split("|");
		if (array.Length >= 1)
		{
			int num = int.Parse(array[0]);
			if (WorldManager.Instance.GetEntity(num) is NpcEntity && AppGame.Instance.mbRandomNpc)
			{
				int entitySectID = Singleton<SectSystem>.Instance.GetEntitySectID(num);
				Singleton<SectSystem>.Instance.CheckNpcExist(entitySectID);
			}
		}
	}

	private void DoFinisedAction(EntrustEventPrototype xuanShangPrototype)
	{
		if (Tools.IsStrAvailable(xuanShangPrototype.finishAddItems))
		{
			AddItems(xuanShangPrototype.finishAddItems, isfinished: true);
		}
		if (xuanShangPrototype.rewardId > 0 || !string.IsNullOrEmpty(xuanShangPrototype.rewardId2) || !string.IsNullOrEmpty(xuanShangPrototype.finishAddItems) || m_RewardAttris.Count > 0 || m_RewardItems.Count > 0)
		{
			DoReward(xuanShangPrototype);
		}
		if (xuanShangPrototype.finishScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)xuanShangPrototype.finishScript, null, AutomatScript.ScriptType.ST_DIALOG);
		}
		try
		{
			Singleton<MenPaiManager>.Instance.OnFinishXuanShangQuest(this);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		DoFinisedPostAction(xuanShangPrototype);
	}

	private void DoFinisedPostAction(EntrustEventPrototype xuanShangPrototype)
	{
		switch (xuanShangPrototype.eventType)
		{
		case 107:
			if (m_NeedItemInfo.itemId > 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_NeedItemInfo.itemId, m_NeedItemInfo.count);
			}
			m_CommonTargetCount = 0;
			break;
		case 101:
		case 102:
		case 103:
			if ((IsZhuaBuQuest && CanFinish(isAutoCheck: false)) || m_NeedKillNpcItems.Count <= 0)
			{
				break;
			}
			{
				foreach (NeedKillNpcItem item in m_NeedKillNpcItems.ToList())
				{
					WorldManager.Instance.RemoveEntity(item.npcId);
				}
				break;
			}
		case 105:
			m_NeedKillNpcItems.Clear();
			m_CommonTargetCount = 0;
			break;
		case 106:
			if (m_DhqbQingBaoItemSectId == 0)
			{
				break;
			}
			{
				foreach (Item item2 in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false))
				{
					if (item2.m_UniqueId == m_DhqbTargetItemUniqueId)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2, item2.GetOverlap());
					}
				}
				break;
			}
		case 109:
		{
			List<Item> allItemsAsItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
			allItemsAsItem.Select((Item e) => e.GetItemPro().type == 2 && e.GetItemPro().subType == 2 && e.GetItemPro().itemId == m_NeedItemInfo.itemId);
			{
				foreach (Item item3 in allItemsAsItem)
				{
					if (item3.m_UniqueId == (ulong)m_NeedKillNpcItems[0].npcId)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item3, m_NeedItemInfo.count);
					}
				}
				break;
			}
		}
		}
	}

	public void DoFail()
	{
		if (Singleton<XuanShangManager>.Instance.IsAccepted(this))
		{
			m_FailedTime = PlayerQuest.mainQuestTimeSecond;
			Singleton<XuanShangManager>.Instance.FailedXuanShangQuest(this);
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.xuanshangfail, Stringlang.GetStr(Prototype.name)));
			HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.xuanshangfail, Stringlang.GetStr(Prototype.name)));
			if (IsMarked)
			{
				IsMarked = false;
				RemoveZhuZhanNpc(isTimeOver: false);
			}
			if (Prototype != null && Prototype.eventType == 110)
			{
				Singleton<BuYeJingManager>.Instance.OnAuctionRobQuestFinish(m_NeedKillNpcItems[0].npcId);
			}
		}
	}

	private void DoReward(EntrustEventPrototype xuanShangPrototype)
	{
		_ = xuanShangPrototype.eventType;
		if (1 == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> rewardAttri in m_RewardAttris)
		{
			int key = rewardAttri.Key;
			int value = rewardAttri.Value;
			if (value != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)key, value);
			}
		}
		if (!(WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity entity))
		{
			return;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(entity);
		MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
		foreach (Item rewardItem in m_RewardItems)
		{
			if (npcMenPai != null && rewardItem.m_pProtoId == npcMenPai.m_MenPaiProptype.menpaidaibiItemId)
			{
				rewardItem.SetOverlap((int)((float)rewardItem.GetOverlap() * MenPaiManager.m_身份好感令牌加成系数[(int)npcMenPaiMenType]));
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(rewardItem.m_pProtoId, rewardItem.GetOverlap(), mbPopMsgBox: true, rewardItem.weaponWeiLi, rewardItem.m_Quality);
		}
	}

	private void AddItems(string addExpression, bool isfinished = false)
	{
		string[] array = addExpression.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length != 2)
			{
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			if (num2 > 0)
			{
				if (!isfinished)
				{
					PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(num, Mathf.Abs(num2));
				}
			}
			else if (num2 < 0)
			{
				PlayerController.Instance.m_Entity.m_itemStorage.RemoveItem(num, Mathf.Abs(num2));
			}
		}
	}

	public bool IsTimeOver()
	{
		if (Prototype == null || Prototype.timeLimit <= 0)
		{
			return false;
		}
		if (PlayerQuest.mainQuestTimeSecond - m_AcceptTime >= (double)Prototype.timeLimit)
		{
			return true;
		}
		return false;
	}

	public string GetDes()
	{
		return DataManager.ParseString(null, Prototype.GetDes(), null, this);
	}

	public string GetMuBiaoDes()
	{
		string result = "";
		if (Prototype == null)
		{
			return result;
		}
		DataManager.m_ReplaceNStr = m_CommonTargetCount.ToString();
		result = ((!CanFinish(isAutoCheck: false)) ? Stringlang.GetStr(Prototype.mubiaoDes) : Stringlang.GetStr(Prototype.mubiaoDesCanfinish));
		if (result.Contains("｛"))
		{
			result = result.Replace("｛", "{");
		}
		if (result.Contains("｝"))
		{
			result = result.Replace("｝", "}");
		}
		result = DataManager.ParseString(null, result, null, this);
		DataManager.m_ReplaceNStr = "";
		if (result.Contains("｛"))
		{
			result = result.Replace("｛", "{");
		}
		if (result.Contains("｝"))
		{
			result = result.Replace("｝", "}");
		}
		if (result.Contains("{A}") && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity)
		{
			string newValue = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity.GetNpcName(), "f46e34"), npcEntity.guid.ToString()));
			result = result.Replace("{A}", newValue);
		}
		if (result.Contains("{AA}") && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity2)
		{
			string newValue2 = DataManager.UnderLine(DataManager.LinkNpc(DataManager.Color(npcEntity2.GetNpcName(), "f46e34"), npcEntity2.guid.ToString()));
			result = result.Replace("{AA}", newValue2);
		}
		if (result.Contains("{IsCanFinish:0:1}"))
		{
			result = result.Replace("{IsCanFinish:0:1}", (CanFinish(isAutoCheck: false) ? 1 : 0).ToString());
		}
		if (result.Contains("{NeedKillNpcItemsCount}"))
		{
			int num = 0;
			foreach (NeedKillNpcItem needKillNpcItem in m_NeedKillNpcItems)
			{
				if (needKillNpcItem.killedCount >= needKillNpcItem.needKillCount)
				{
					num++;
				}
			}
			result = result.Replace("{NeedKillNpcItemsCount}", num.ToString());
		}
		if (result.Contains("{NeedItemInfoCount}"))
		{
			int num2 = 0;
			if (m_NeedItemInfo.itemId > 0)
			{
				num2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_NeedItemInfo.itemId);
			}
			result = result.Replace("{NeedItemInfoCount}", num2.ToString());
		}
		if (result.Contains("{GetZhiYingTargetPos}"))
		{
			string newValue3 = "";
			if (GetZhiYingTargetPos(out var targetPos))
			{
				newValue3 = $"{(int)targetPos.x},{(int)targetPos.z}";
			}
			result = result.Replace("{GetZhiYingTargetPos}", newValue3);
		}
		Match match = Regex.Match(result, "\\{NPCID:(\\d+)\\}");
		if (match.Success && match.Groups.Count >= 2 && int.TryParse(match.Groups[1].Value, out var result2) && WorldManager.Instance.GetEntity(result2) is NpcEntity npcEntity3)
		{
			string newValue4 = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity3.GetNpcName(), npcEntity3.guid.ToString()), "f46e34"));
			result = result.Replace(match.Groups[0].Value, newValue4);
		}
		return result;
	}

	public bool GetZhiYingTargetPos(out Vector3 targetPos, bool fromCache = false, CheckNpcIsTargetPo checkNpcIsTargetPo = null)
	{
		if (m_CachedTargetPos != Vector3.zero && fromCache && Time.time - m_CachedTargetPosTime <= 1f && checkNpcIsTargetPo == null)
		{
			targetPos = m_CachedTargetPos;
			return true;
		}
		targetPos = Vector3.zero;
		if (Prototype != null)
		{
			switch (Prototype.eventType)
			{
			case 101:
				if (m_NeedKillNpcItems.Count > 0)
				{
					foreach (NeedKillNpcItem needKillNpcItem in m_NeedKillNpcItems)
					{
						if (WorldManager.Instance.GetEntity(needKillNpcItem.npcId) is NpcEntity npcEntity13)
						{
							targetPos = npcEntity13.savePos;
							if (npcEntity13.m_UnitController != null)
							{
								targetPos = npcEntity13.m_UnitController.Position;
							}
							if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity13)
							{
								checkNpcIsTargetPo.isTarget = true;
							}
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity14)
				{
					targetPos = npcEntity14.savePos;
					if (npcEntity14.m_UnitController != null)
					{
						targetPos = npcEntity14.m_UnitController.Position;
					}
				}
				break;
			case 102:
				if (IsZhuaBuQuest && CanFinish(isAutoCheck: false))
				{
					if (WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity2)
					{
						targetPos = npcEntity2.savePos;
						if (npcEntity2.m_UnitController != null)
						{
							targetPos = npcEntity2.m_UnitController.Position;
						}
					}
					break;
				}
				if (m_NeedKillNpcItems.Count > 0)
				{
					foreach (NeedKillNpcItem needKillNpcItem2 in m_NeedKillNpcItems)
					{
						if (WorldManager.Instance.GetEntity(needKillNpcItem2.npcId) is NpcEntity npcEntity3)
						{
							targetPos = npcEntity3.savePos;
							if (npcEntity3.m_UnitController != null)
							{
								targetPos = npcEntity3.m_UnitController.Position;
							}
							if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity3)
							{
								checkNpcIsTargetPo.isTarget = true;
							}
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity4)
				{
					targetPos = npcEntity4.savePos;
					if (npcEntity4.m_UnitController != null)
					{
						targetPos = npcEntity4.m_UnitController.Position;
					}
				}
				break;
			case 103:
				if (m_NeedKillNpcItems.Count > 0)
				{
					foreach (NeedKillNpcItem needKillNpcItem3 in m_NeedKillNpcItems)
					{
						if (WorldManager.Instance.GetEntity(needKillNpcItem3.npcId) is NpcEntity npcEntity5)
						{
							targetPos = npcEntity5.savePos;
							if (npcEntity5.m_UnitController != null)
							{
								targetPos = npcEntity5.m_UnitController.Position;
							}
							if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity5)
							{
								checkNpcIsTargetPo.isTarget = true;
							}
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity6)
				{
					targetPos = npcEntity6.savePos;
					if (npcEntity6.m_UnitController != null)
					{
						targetPos = npcEntity6.m_UnitController.Position;
					}
				}
				break;
			case 104:
				if (m_NeedKillNpcItems.Count > 0)
				{
					foreach (NeedKillNpcItem needKillNpcItem4 in m_NeedKillNpcItems)
					{
						if (WorldManager.Instance.GetEntity(needKillNpcItem4.npcId) is NpcEntity npcEntity9)
						{
							targetPos = npcEntity9.savePos;
							if (npcEntity9.m_UnitController != null)
							{
								targetPos = npcEntity9.m_UnitController.Position;
							}
							if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity9)
							{
								checkNpcIsTargetPo.isTarget = true;
							}
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity10)
				{
					targetPos = npcEntity10.savePos;
					if (npcEntity10.m_UnitController != null)
					{
						targetPos = npcEntity10.m_UnitController.Position;
					}
				}
				break;
			case 105:
				if (m_NeedJiaoMieSpwanPointId != 0L)
				{
					List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_NeedJiaoMieSpwanPointId);
					if (npcGuidListRef != null)
					{
						foreach (SpawnPointChild item in npcGuidListRef)
						{
							if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity15 && !npcEntity15.IsDead())
							{
								targetPos = npcEntity15.savePos;
								if (npcEntity15.m_UnitController != null)
								{
									targetPos = npcEntity15.m_UnitController.Position;
								}
								if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity15)
								{
									checkNpcIsTargetPo.isTarget = true;
								}
							}
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity16)
				{
					targetPos = npcEntity16.savePos;
					if (npcEntity16.m_UnitController != null)
					{
						targetPos = npcEntity16.m_UnitController.Position;
					}
				}
				break;
			case 106:
				if (m_DhqbTargetNpcId != 0L && WorldManager.Instance.GetEntity(m_DhqbTargetNpcId) is NpcEntity npcEntity17)
				{
					targetPos = npcEntity17.savePos;
					if (npcEntity17.m_UnitController != null)
					{
						targetPos = npcEntity17.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity17)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity18)
				{
					targetPos = npcEntity18.savePos;
					if (npcEntity18.m_UnitController != null)
					{
						targetPos = npcEntity18.m_UnitController.Position;
					}
				}
				break;
			case 108:
				foreach (string item2 in Prototype.eventAcceptAction.paramStr.Split("|").ToList())
				{
					if (int.TryParse(item2, out var result) && WorldManager.Instance.GetEntity(result) is NpcEntity npcEntity7)
					{
						targetPos = npcEntity7.savePos;
						if (npcEntity7.m_UnitController != null)
						{
							targetPos = npcEntity7.m_UnitController.Position;
						}
						if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity7)
						{
							checkNpcIsTargetPo.isTarget = true;
						}
					}
				}
				if (CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity8)
				{
					targetPos = npcEntity8.savePos;
					if (npcEntity8.m_UnitController != null)
					{
						targetPos = npcEntity8.m_UnitController.Position;
					}
				}
				break;
			case 109:
				if (CanFinish(isAutoCheck: false))
				{
					if (WorldManager.Instance.GetEntity(m_NpcId) is NpcEntity npcEntity11)
					{
						targetPos = npcEntity11.savePos;
						if (npcEntity11.m_UnitController != null)
						{
							targetPos = npcEntity11.m_UnitController.Position;
						}
					}
				}
				else
				{
					if (m_NeedKillNpcItems.Count <= 0)
					{
						break;
					}
					foreach (NeedKillNpcItem needKillNpcItem5 in m_NeedKillNpcItems)
					{
						if (WorldManager.Instance.GetEntity(needKillNpcItem5.npcId) is NpcEntity npcEntity12)
						{
							targetPos = npcEntity12.savePos;
							if (npcEntity12.m_UnitController != null)
							{
								targetPos = npcEntity12.m_UnitController.Position;
							}
							if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity12)
							{
								checkNpcIsTargetPo.isTarget = true;
							}
						}
					}
				}
				break;
			case 110:
				if (!CanFinish(isAutoCheck: false) && WorldManager.Instance.GetEntity(m_NeedKillNpcItems[0].npcId) is NpcEntity npcEntity)
				{
					if (npcEntity.m_UnitController != null)
					{
						targetPos = npcEntity.m_UnitController.Position;
					}
					else
					{
						targetPos = npcEntity.savePos;
					}
				}
				break;
			}
		}
		if (targetPos != Vector3.zero)
		{
			m_CachedTargetPos = targetPos;
			m_CachedTargetPosTime = Time.time;
			return true;
		}
		return false;
	}

	public string GetXuanShangName()
	{
		string text = "";
		text = Singleton<SectSystem>.Instance.GetEntitySectName(m_NpcId);
		string arg = "";
		if (m_CurrentXuanShangLevel >= 0 && m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
		{
			arg = LocalStringArray.m_StarStr[m_CurrentXuanShangLevel];
		}
		string result = string.Format(LocalString.level3, text, arg, LocalString.xuanshang);
		if (!string.IsNullOrEmpty(Prototype.GetCustomShowName()))
		{
			result = Prototype.GetCustomShowName();
		}
		return result;
	}

	private List<SpawnPointPrototype> GetEntrustRandomNpcSpawnPointPrototypes(EntrustEventPrototype entrustEventPrototype, bool bCheckGangId = false)
	{
		UnitEntity entity = WorldManager.Instance.GetEntity(m_NpcId);
		int maxDistance = 2000;
		if (entrustEventPrototype.createRandomNpcRange > 0)
		{
			maxDistance = entrustEventPrototype.createRandomNpcRange;
		}
		Func<SpawnPointPrototype, bool> filter = null;
		if (bCheckGangId)
		{
			int npcMenPai = 0;
			if (entity != null && entity is NpcEntity)
			{
				npcMenPai = ((NpcEntity)entity).sectid;
			}
			if (npcMenPai != 0)
			{
				filter = (SpawnPointPrototype spawnPointPrototype) => spawnPointPrototype != null && !spawnPointPrototype.HasMenPai(npcMenPai);
			}
		}
		return WorldManager.Instance.RandomMinDistanceSpawnPointList(entity.savePos, 100, maxDistance, filter);
	}

	public void MarkQuest()
	{
		IsMarked = true;
		CreateZhuZhanNpc();
	}

	private void CreateZhuZhanNpc()
	{
		int num = UnityEngine.Random.Range(1, 4);
		string[] array = CustomDataInfo.GetValue(num + 1).Split("|");
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(int.Parse(array[i]));
		}
		List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes = GetEntrustRandomNpcSpawnPointPrototypes(Prototype);
		if (entrustRandomNpcSpawnPointPrototypes.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("悬赏：{0} 生成助战npc失败", Prototype.id);
			}
			return;
		}
		long num2 = 0L;
		long num3 = 0L;
		for (int j = 0; j < 4 - num; j++)
		{
			num2 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes.Count)].id, needUpdateOnce: true, list[UnityEngine.Random.Range(0, list.Count)]);
			num3 = RandomNpcManager.Instance.GetNpcGuidListFirst(num2);
			m_ZhuZhanIdList.Add(num3);
			TeamManager.Instance.AddTeamMember(TeamManager.PLAYER_TEMP_TEAM_ID, num3);
			RandomNpcManager.Instance.RemoveSpawnPointEntity(num2);
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_ZhuZhanIdList[0]) as NpcEntity;
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_XuanHongAccept);
		RandomChat(randomTalkIDByType, npcEntity);
		m_MarkTime = PlayerQuest.mainQuestTimeSecond;
	}

	private void RemoveZhuZhanNpc(bool isTimeOver)
	{
		m_IsZhuZhanNpcLeave = true;
		if (!IsZhuZhanNpcAlive())
		{
			ZhuZhanNpcLeave();
			return;
		}
		List<int> list = null;
		list = ((!isTimeOver) ? RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_XuanHongFinish) : RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_XuanHongTimeOver));
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_ZhuZhanIdList[0]) as NpcEntity;
		RandomChat(list, npcEntity).OnDialogClose = delegate
		{
			ZhuZhanNpcLeave();
		};
	}

	private NpcChatView RandomChat(List<int> rdmTalks, NpcEntity npcEntity)
	{
		List<Dialoguelist> list = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
		if (list != null)
		{
			NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatView != null)
			{
				npcChatView.SetDialogueState();
			}
			else
			{
				npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			}
			npcChatView.ShowRandomDialogue(list, npcEntity.guid);
			return npcChatView;
		}
		return null;
	}

	private void ZhuZhanNpcLeave()
	{
		if (m_ZhuZhanIdList.Count > 0)
		{
			for (int i = 0; i < m_ZhuZhanIdList.Count; i++)
			{
				TeamManager.Instance.RemoveTeamMember(TeamManager.PLAYER_TEMP_TEAM_ID, m_ZhuZhanIdList[i]);
			}
			m_ZhuZhanIdList.Clear();
		}
	}

	private bool IsZhuZhanNpcInCombat()
	{
		if (IsZhuZhanNpcAlive() && m_ZhuZhanIdList.Count > 0)
		{
			for (int i = 0; i < m_ZhuZhanIdList.Count; i++)
			{
				if (WorldManager.Instance.GetNpc(m_ZhuZhanIdList[i]).m_InTeamFight)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsZhuZhanNpcAlive()
	{
		bool result = false;
		if (m_ZhuZhanIdList.Count > 0)
		{
			for (int num = m_ZhuZhanIdList.Count - 1; num >= 0; num--)
			{
				if (WorldManager.Instance.GetEntity(m_ZhuZhanIdList[num]) != null)
				{
					result = true;
				}
				else
				{
					m_ZhuZhanIdList.Remove(m_ZhuZhanIdList[num]);
				}
			}
		}
		return result;
	}

	public bool OnEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.WINED_NPC:
			if (args.Params.Count > 0 && args.Params[0] is NpcController)
			{
				OnNpcWined(args.Params[0] as NpcController);
				return true;
			}
			break;
		case MPETypes.KILLED_NPC:
			if (args.Params.Count > 0 && args.Params[0] is NpcController)
			{
				OnNpcKilled(args.Params[0] as NpcController);
				return true;
			}
			break;
		case MPETypes.ENTER_MAP_AREA:
			if (args.Params.Count > 0 && args.Params[0] is MapAreaPrototype)
			{
				OnEnterMapArea(args.Params[0] as MapAreaPrototype);
				return true;
			}
			break;
		case MPETypes.ON_DO_NEXT_CHAT:
			if (args.Params.Count >= 2 && args.Params[1] is Dialoguelist)
			{
				OnNpcChatOneDlg(args.Params[1] as Dialoguelist);
				return true;
			}
			break;
		}
		return false;
	}

	private void OnNpcKilled(NpcController npcController)
	{
		if (m_NeedKillNpcItems.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_NeedKillNpcItems.Count; i++)
		{
			NeedKillNpcItem value = m_NeedKillNpcItems[i];
			if (((value.npcId > 0 && value.npcId == npcController.m_NpcEntity.guid) || (value.npcId == 0L && value.npcPropId > 0 && value.npcPropId == npcController.m_NpcEntity.protoGuid)) && value.killedCount < value.needKillCount)
			{
				value.killedCount++;
			}
			m_NeedKillNpcItems[i] = value;
		}
		Singleton<XuanShangManager>.Instance?.NotifyUI();
	}

	private void OnNpcWined(NpcController npcController)
	{
		if (m_NeedKillNpcItems.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_NeedKillNpcItems.Count; i++)
		{
			NeedKillNpcItem value = m_NeedKillNpcItems[i];
			if (value.justWin)
			{
				if (((value.npcId > 0 && value.npcId == npcController.m_NpcEntity.guid) || (value.npcId == 0L && value.npcPropId > 0 && value.npcPropId == npcController.m_NpcEntity.protoGuid)) && value.killedCount < value.needKillCount)
				{
					value.killedCount++;
				}
				m_NeedKillNpcItems[i] = value;
			}
		}
		Singleton<XuanShangManager>.Instance?.NotifyUI();
	}

	public void OnQieCuo(NpcEntity winer, NpcEntity loser)
	{
		if (m_NeedKillNpcItems.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_NeedKillNpcItems.Count; i++)
		{
			NeedKillNpcItem value = m_NeedKillNpcItems[i];
			if (value.justQieCuo && ((value.npcId > 0 && value.npcId == winer.guid) || (value.npcId > 0 && value.npcId == loser.guid) || (value.npcId == 0L && value.npcPropId > 0 && value.npcPropId == winer.protoGuid) || (value.npcId == 0L && value.npcPropId > 0 && value.npcPropId == loser.protoGuid)))
			{
				value.killedCount++;
			}
			m_NeedKillNpcItems[i] = value;
		}
		Singleton<XuanShangManager>.Instance?.NotifyUI();
	}

	private void OnEnterMapArea(MapAreaPrototype mapAreaPrototype)
	{
		if (Prototype.eventType == 5 && m_XuanShangQuestState == XuanShangQuestState.WaitAcceptCheck)
		{
			if (m_MapAreaGroupId == mapAreaPrototype.groupId)
			{
				StartEvent();
			}
			Singleton<XuanShangManager>.Instance?.NotifyUI();
		}
	}

	private void OnNpcChatOneDlg(Dialoguelist dialoguelist)
	{
		if (Prototype.eventType == 108)
		{
			_ = m_XuanShangQuestState;
			_ = 1;
		}
	}

	public bool OnNpcDead(UnitController attacker, UnitController unitController)
	{
		if (Prototype.eventType == 106 && unitController != null && unitController.guid == m_DhqbTargetNpcId)
		{
			if (!CanFinish(isAutoCheck: false) && Singleton<XuanShangManager>.Instance.IsAccepted(this))
			{
				DoFail();
				return true;
			}
			return false;
		}
		return false;
	}

	public bool OnEntityRemoved(NpcEntity npcEntity)
	{
		if (npcEntity != null && m_NeedKillNpcItems.Count > 0)
		{
			bool flag = false;
			for (int i = 0; i < m_NeedKillNpcItems.Count; i++)
			{
				NeedKillNpcItem value = m_NeedKillNpcItems[i];
				if (((value.npcId > 0 && value.npcId == npcEntity.guid) || (value.npcId == 0L && value.npcPropId > 0 && value.npcPropId == npcEntity.protoGuid)) && value.killedCount < value.needKillCount)
				{
					value.killedCount++;
					flag = true;
				}
				m_NeedKillNpcItems[i] = value;
			}
			if (flag)
			{
				Singleton<XuanShangManager>.Instance?.NotifyUI();
			}
		}
		if (Prototype == null)
		{
			return true;
		}
		if (Prototype.eventType == 106 && npcEntity != null && npcEntity.guid == m_DhqbTargetNpcId)
		{
			if (!CanFinish(isAutoCheck: false) && Singleton<XuanShangManager>.Instance.IsAccepted(this))
			{
				DoFail();
				return true;
			}
			return false;
		}
		return false;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("m_UniqueId", m_UniqueId);
		data.WriteProperty("m_NpcId", m_NpcId);
		data.WriteProperty("m_ProtoId", m_ProtoId);
		data.WriteProperty("m_AcceptTime", m_AcceptTime);
		data.WriteProperty("m_FinishTime", m_FinishTime);
		data.WriteProperty("m_FailedTime", m_FailedTime);
		data.WriteProperty("m_ConsignorName", m_ConsignorName);
		data.WritePropertyJson("m_NeedKillNpcItems", m_NeedKillNpcItems);
		data.WritePropertyJson("m_NeedItemInfo", m_NeedItemInfo);
		data.WriteProperty("m_InitTime", m_InitTime);
		data.WriteProperty("m_MapAreaGroupId", m_MapAreaGroupId);
		data.WriteProperty("m_XuanShangQuestState", (int)m_XuanShangQuestState);
		data.WriteProperty("m_StartEventTime", m_StartEventTime);
		data.WriteProperty("m_BeAttackSectNpcId", m_BeAttackSectNpcId);
		data.WritePropertyJson("m_ReplaceDesDic", m_ReplaceDesDic);
		data.WriteProperty("m_RewardItems_Count", m_RewardItems.Count);
		for (int i = 0; i < m_RewardItems.Count; i++)
		{
			JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_RewardItems_" + i);
			jsonWriterWrap.WriteObjectStart();
			m_RewardItems[i].Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		data.WritePropertyJson("m_RewardAttris", m_RewardAttris);
		data.WriteProperty("m_NeedJiaoMieSpwanPointId", m_NeedJiaoMieSpwanPointId);
		data.WriteProperty("m_DhqbTargetSectId", m_DhqbTargetSectId);
		data.WriteProperty("m_DhqbTargetNpcId", m_DhqbTargetNpcId);
		data.WriteProperty("m_DhqbQingBaoItemSectId", m_DhqbQingBaoItemSectId);
		data.WriteProperty("m_DhqbTargetItemUniqueId", m_DhqbTargetItemUniqueId.ToString());
		if (m_CommonTargetCount != 0)
		{
			data.WriteProperty("m_CommonTargetCount", m_CommonTargetCount);
		}
		data.WriteProperty("m_ZuiZhong", ZhuiZong);
		data.WriteProperty("m_NotShowOnXuanShangBangView", m_NotShowOnXuanShangBangView);
		if (dynamicRefreshId.Count > 0)
		{
			data.WritePropertyJson("dynamicRefreshId", dynamicRefreshId);
		}
		data.WriteProperty("m_IsCapture", m_IsCapture);
		data.WritePropertyJson("m_ExtraItemInfo", m_ExtraItemInfo);
		data.WriteProperty("m_GetQuestItem", m_GetQuestItem);
		data.WriteProperty("m_GetExtraReward", m_GetExtraReward);
		data.WriteProperty("m_IsMarked", IsMarked);
		data.WritePropertyJson("m_ZhuZhanIdList", m_ZhuZhanIdList);
		data.WriteProperty("m_IsZhuZhanNpcLeave", m_IsZhuZhanNpcLeave);
		if (m_IsZhiYing)
		{
			data.WriteProperty("m_IsZhiYing", m_IsZhiYing);
		}
	}

	public NeedItemInfo LoadNeedItemInfo(string json)
	{
		JsonReader reader = new JsonReader(json);
		return (NeedItemInfo)JsonMapper.ReadValue(typeof(NeedItemInfo), reader);
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_UniqueId") && data["m_UniqueId"] != null)
		{
			m_UniqueId = data["m_UniqueId"].ToString();
		}
		if (data.ContainsKey("m_NpcId"))
		{
			m_NpcId = (int)data["m_NpcId"];
		}
		if (data.ContainsKey("m_ProtoId"))
		{
			m_ProtoId = (int)data["m_ProtoId"];
			if (!EntrustEventPrototype.mTemplateList.TryGetValue(m_ProtoId, out Prototype) && Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("没有找到ID为{0}XuanShangPrototype", m_ProtoId);
			}
		}
		if (data.ContainsKey("m_AcceptTime") && !double.TryParse(data["m_AcceptTime"].ToString(), out m_AcceptTime) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("float.TryParse(data[\"m_AcceptTime\"].ToString(), out this.m_AcceptTime)");
		}
		if (data.ContainsKey("m_FinishTime") && !double.TryParse(data["m_FinishTime"].ToString(), out m_FinishTime) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("float.TryParse(data[\"m_FinishTime\"].ToString(), out this.m_AcceptTime)");
		}
		if (data.ContainsKey("m_FailedTime") && !double.TryParse(data["m_FailedTime"].ToString(), out m_FailedTime) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("float.TryParse(data[\"m_FailedTime\"].ToString(), out this.m_AcceptTime)");
		}
		if (data.ContainsKey("m_ConsignorName"))
		{
			m_ConsignorName = data["m_ConsignorName"].ToString();
		}
		if (data.ContainsKey("m_NeedKillNpcItems"))
		{
			m_NeedKillNpcItems = JsonMapper.ToObject<List<NeedKillNpcItem>>(data["m_NeedKillNpcItems"].ToString());
		}
		if (data.ContainsKey("m_NeedItemInfo"))
		{
			m_NeedItemInfo = LoadNeedItemInfo(data["m_NeedItemInfo"].ToString());
		}
		if (data.ContainsKey("m_InitTime"))
		{
			m_InitTime = double.Parse(data["m_InitTime"].ToString());
		}
		if (data.ContainsKey("m_MapAreaGroupId"))
		{
			m_MapAreaGroupId = (int)data["m_MapAreaGroupId"];
		}
		if (data.ContainsKey("m_XuanShangQuestState"))
		{
			m_XuanShangQuestState = (XuanShangQuestState)(int)data["m_XuanShangQuestState"];
		}
		if (data.ContainsKey("m_StartEventTime"))
		{
			m_StartEventTime = double.Parse(data["m_StartEventTime"].ToString());
		}
		if (data.ContainsKey("m_BeAttackSectNpcId"))
		{
			m_BeAttackSectNpcId = (int)data["m_BeAttackSectNpcId"];
		}
		if (data.ContainsKey("m_ReplaceDesDic"))
		{
			m_ReplaceDesDic = JsonMapper.ToObject<Dictionary<string, string>>(data["m_ReplaceDesDic"].ToString());
		}
		m_RewardItems.Clear();
		if (data.ContainsKey("m_RewardItems_Count"))
		{
			int num = (int)data["m_RewardItems_Count"];
			for (int i = 0; i < num; i++)
			{
				if (data.ContainsKey("m_RewardItems_" + i))
				{
					Item item = new Item();
					item.Load(data["m_RewardItems_" + i]);
					if (item.GetItemPro() != null)
					{
						m_RewardItems.Add(item);
					}
				}
			}
		}
		m_RewardAttris.Clear();
		if (data.ContainsKey("m_RewardAttris"))
		{
			m_RewardAttris = JsonMapper.ToObject<Dictionary<int, int>>(data["m_RewardAttris"].ToString());
		}
		if (data.ContainsKey("m_NeedJiaoMieSpwanPointId"))
		{
			m_NeedJiaoMieSpwanPointId = (int)data["m_NeedJiaoMieSpwanPointId"];
		}
		if (data.ContainsKey("m_DhqbTargetSectId"))
		{
			m_DhqbTargetSectId = (int)data["m_DhqbTargetSectId"];
		}
		if (data.ContainsKey("m_DhqbTargetNpcId"))
		{
			m_DhqbTargetNpcId = (int)data["m_DhqbTargetNpcId"];
		}
		if (data.ContainsKey("m_DhqbQingBaoItemSectId"))
		{
			m_DhqbQingBaoItemSectId = (int)data["m_DhqbQingBaoItemSectId"];
		}
		if (data.ContainsKey("m_DhqbTargetItemUniqueId"))
		{
			m_DhqbTargetItemUniqueId = ulong.Parse(data["m_DhqbTargetItemUniqueId"].ToString());
		}
		if (data.ContainsKey("m_CommonTargetCount"))
		{
			m_CommonTargetCount = (int)data["m_CommonTargetCount"];
		}
		if (data.ContainsKey("m_ZuiZhong"))
		{
			ZhuiZong = (bool)data["m_ZuiZhong"];
		}
		if (data.ContainsKey("m_NotShowOnXuanShangBangView"))
		{
			m_NotShowOnXuanShangBangView = (bool)data["m_NotShowOnXuanShangBangView"];
		}
		if (data.ContainsKey("dynamicRefreshId"))
		{
			dynamicRefreshId = JsonMapper.ToObject<List<long>>(data["dynamicRefreshId"].ToString());
		}
		if (data.ContainsKey("m_IsCapture"))
		{
			m_IsCapture = (bool)data["m_IsCapture"];
		}
		if (data.ContainsKey("m_ExtraItemInfo"))
		{
			m_ExtraItemInfo = LoadNeedItemInfo(data["m_ExtraItemInfo"].ToString());
		}
		if (data.ContainsKey("m_GetQuestItem"))
		{
			m_GetQuestItem = (bool)data["m_GetQuestItem"];
		}
		if (data.ContainsKey("m_GetExtraReward"))
		{
			m_GetExtraReward = (bool)data["m_GetExtraReward"];
		}
		if (data.ContainsKey("m_IsMarked"))
		{
			IsMarked = (bool)data["m_IsMarked"];
		}
		if (data.ContainsKey("m_ZhuZhanIdList"))
		{
			m_ZhuZhanIdList = JsonMapper.ToObject<List<long>>(data["m_ZhuZhanIdList"].ToString());
		}
		if (data.ContainsKey("m_IsZhuZhanNpcLeave"))
		{
			m_IsZhuZhanNpcLeave = (bool)data["m_IsZhuZhanNpcLeave"];
		}
		if (m_IsZhuZhanNpcLeave && m_ZhuZhanIdList.Count > 0)
		{
			ZhuZhanNpcLeave();
		}
		if (data.ContainsKey("m_IsZhiYing"))
		{
			m_IsZhiYing = (bool)data["m_IsZhiYing"];
		}
	}
}
