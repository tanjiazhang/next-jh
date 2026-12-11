using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class VirtualEvent
{
	[MemoryInclude(false)]
	[GameSaveKey("5")]
	public UnitEntity m_ScriptEntity;

	[MemoryInclude(false)]
	public EntrustEventPrototype Prototype;

	[GameSaveKey("1")]
	public long m_ProtoId;

	[GameSaveKey("2")]
	public double m_AcceptTime;

	[GameSaveKey("3")]
	public float m_OrderFinishTime;

	[GameSaveKey("4")]
	public long m_RandomNpcId;

	public int m_CurrentEntrustLevel;

	public List<Item> m_RewardItems = new List<Item>();

	public Dictionary<int, int> m_RewardAttris = new Dictionary<int, int>();

	public List<Item> m_RewardItem_FuYuan = new List<Item>();

	private static readonly ProfilerMarker sGenerateEntrustLevel = new ProfilerMarker("VirtualEvent.GenerateEntrustLevel");

	private static readonly ProfilerMarker sGenerateRewardItems = new ProfilerMarker("VirtualEvent.GenerateRewardItems");

	private static readonly ProfilerMarker sGenerateRewardItems2 = new ProfilerMarker("VirtualEvent.GenerateRewardItems2");

	private static readonly ProfilerMarker sGenerateReward = new ProfilerMarker("VirtualEvent.GenerateReward");

	private static readonly ProfilerMarker sDoReward = new ProfilerMarker("VirtualEvent.DoReward");

	private static readonly ProfilerMarker sGenerateRewardItemsFuYuan = new ProfilerMarker("VirtualEvent.GenerateRewardItemsFuYuan");

	public void Init(long m_ProtoId, long randomNpcId = 0L, float finishTime = 0f)
	{
		this.m_ProtoId = m_ProtoId;
		m_RandomNpcId = randomNpcId;
		m_OrderFinishTime = finishTime;
		m_AcceptTime = AppGame.Instance.GetMainQuestTime();
		Prototype = EntrustEventPrototype.mTemplateList[m_ProtoId];
		m_ScriptEntity = new UnitEntity();
	}

	public void ManagerUpdate()
	{
		if (Prototype != null && AppGame.Instance.GetMainQuestTime() - m_AcceptTime > (double)((m_OrderFinishTime > 0f) ? m_OrderFinishTime : ((float)Prototype.autoFinishTime)))
		{
			Singleton<VirtualEventManager>.Instance.FinishVirtualEvent(this);
		}
	}

	public void DoAccept()
	{
		DoEventAcceptPreAction();
		DoEventAcceptAction();
	}

	private void DoEventAcceptPreAction()
	{
		_ = Prototype.eventType;
	}

	private void DoEventAcceptAction()
	{
		_ = Prototype.eventType;
	}

	public void DoFinish(bool mbFinishByTime = true)
	{
		if (m_RandomNpcId > 0)
		{
			GrowManager.Instance.OnEntrustFinish(this, mbFinishByTime);
		}
	}

	private int GenerateEntrustLevel()
	{
		using (sGenerateEntrustLevel.Auto())
		{
			int result = 0;
			if (WorldManager.Instance.GetEntity(m_RandomNpcId) is NpcEntity npcEntity)
			{
				int num = npcEntity.jingjieGangLevel;
				if (Random.Range(0f, 1f) >= 0.2f)
				{
					num++;
				}
				if (num >= 13)
				{
					num = 13;
				}
				result = num / 2 + 1;
			}
			return result;
		}
	}

	private void GenerateRewardItems(EntrustEventPrototype entrustEventPrototype)
	{
		using (sGenerateRewardItems.Auto())
		{
			if (!string.IsNullOrEmpty(entrustEventPrototype.finishAddItems))
			{
				string[] array = entrustEventPrototype.finishAddItems.Split("&");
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
			if (entrustEventPrototype.rewardId <= 0)
			{
				return;
			}
			foreach (Loot_items item3 in LootMgr.Instance.GetLootItemListByGroupId(entrustEventPrototype.rewardId))
			{
				if (item3.lootlevel != m_CurrentEntrustLevel)
				{
					continue;
				}
				sbyte loottype = item3.loottype;
				if (loottype == 0)
				{
					int num3 = Random.Range(item3.countMin, item3.countMax + 1);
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
					int num4 = Random.Range(item3.countMin, item3.countMax + 1);
					m_RewardAttris[loottype] += num4;
				}
			}
		}
	}

	private void GenerateRewardItems2(EntrustEventPrototype entrustEventPrototype)
	{
		using (sGenerateRewardItems2.Auto())
		{
			if (m_CurrentEntrustLevel <= 0 || string.IsNullOrEmpty(entrustEventPrototype.rewardId2))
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
				int currentEntrustLevel = m_CurrentEntrustLevel;
				float num3 = 0.2f;
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
				float stuntEffectValue = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WeiTuoXuanShangGaoJiItem, attriResult);
				if (Random.Range(0f, 1f) < num3 + stuntEffectValue)
				{
					_ = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
					currentEntrustLevel++;
					if (currentEntrustLevel > 7)
					{
						currentEntrustLevel = m_CurrentEntrustLevel;
					}
				}
				infoByGroupID = GetEntrustLevelLootItems(infoByGroupID, m_CurrentEntrustLevel);
				if (infoByGroupID.Count <= 0 || num2 <= 0)
				{
					continue;
				}
				for (int j = 0; j < num2; j++)
				{
					Loot_items loot_items = infoByGroupID[Random.Range(0, infoByGroupID.Count)];
					sbyte loottype = loot_items.loottype;
					if (loottype == 0)
					{
						int num4 = Random.Range(loot_items.countMin, loot_items.countMax + 1);
						if (num4 > 0)
						{
							ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
							if (itemPrototype != null)
							{
								Item item = new Item();
								item.Create(itemPrototype);
								item.SetOverlap(num4);
								m_RewardItems.Add(item);
							}
						}
					}
					else
					{
						if (!m_RewardAttris.ContainsKey(loottype))
						{
							m_RewardAttris[loottype] = 0;
						}
						int num5 = Random.Range(loot_items.countMin, loot_items.countMax + 1);
						m_RewardAttris[loottype] += num5;
					}
				}
			}
		}
	}

	private List<Loot_items> GetEntrustLevelLootItems(List<Loot_items> lootItemsList, int entrustLevel)
	{
		List<Loot_items> list = new List<Loot_items>();
		list = lootItemsList.Where(delegate(Loot_items e)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
			return ((itemPrototype != null && BaseProbability.IsInValue(itemPrototype.levelPro, entrustLevel)) || e.lootlevel == entrustLevel) ? true : false;
		}).ToList();
		if (list.Count <= 0)
		{
			for (int num = entrustLevel; num >= 0; num--)
			{
				int level = num;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return ((itemPrototype != null && BaseProbability.IsInValue(itemPrototype.levelPro, level)) || e.lootlevel == level) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
			for (int num2 = entrustLevel; num2 <= 10; num2++)
			{
				int level2 = num2;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return ((itemPrototype != null && BaseProbability.IsInValue(itemPrototype.levelPro, level2)) || e.lootlevel == level2) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
		}
		return list;
	}

	public void GenerateReward()
	{
		using (sGenerateReward.Auto())
		{
			if (WorldManager.Instance.GetEntity(m_RandomNpcId) is NpcEntity { m_itemStorage: not null })
			{
				m_CurrentEntrustLevel = GenerateEntrustLevel();
				GenerateRewardItems(Prototype);
				GenerateRewardItems2(Prototype);
				GenerateRewardItemsFuYuan(Prototype);
			}
		}
	}

	public void DoReward()
	{
		using (sDoReward.Auto())
		{
			if (!(WorldManager.Instance.GetEntity(m_RandomNpcId) is NpcEntity npcEntity))
			{
				return;
			}
			foreach (KeyValuePair<int, int> rewardAttri in m_RewardAttris)
			{
				m_RewardAttris = ChangeAttri(npcEntity, rewardAttri.Key, rewardAttri.Value);
			}
			foreach (Item rewardItem in m_RewardItems)
			{
				npcEntity.m_itemStorage.CreateAndAddByItemId(rewardItem.m_pProtoId, 1, mbPopMsgBox: true, rewardItem.weaponWeiLi, rewardItem.m_Quality);
			}
			foreach (Item item in m_RewardItem_FuYuan)
			{
				npcEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1, mbPopMsgBox: true, item.weaponWeiLi, item.m_Quality);
			}
		}
	}

	private Dictionary<int, int> ChangeAttri(NpcEntity npcEntity, int attritype, int value)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (value != 0)
		{
			if (attritype == 69)
			{
				int jingjieGangLevel = npcEntity.jingjieGangLevel;
				if (jingjieGangLevel < 13)
				{
					int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei);
					if (attriResult + value >= AttriManager.rdmNpcJingjieXiuWeiLimit[jingjieGangLevel + 1])
					{
						if (!Tools.JINGJIE_GRADE.Contains(jingjieGangLevel + 1))
						{
							npcEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, value);
							npcEntity.m_AttriManager.SetDirty();
							npcEntity.jingjieGangLevel++;
							if (npcEntity.m_JingJieGraphMgr != null)
							{
								npcEntity.m_JingJieGraphMgr.ActiveByGangLevel();
							}
							if (Singleton<MenPaiManager>.Instance.CanNpcShenFenLevelUp(npcEntity.guid))
							{
								Singleton<MenPaiManager>.Instance.NpcMenPaiShenFenLevelUp(npcEntity.guid);
							}
						}
						else
						{
							npcEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, AttriManager.rdmNpcJingjieXiuWeiLimit[jingjieGangLevel + 1] - attriResult);
							npcEntity.m_AttriManager.SetDirty();
						}
					}
				}
			}
			else
			{
				if (!dictionary.ContainsKey(attritype))
				{
					dictionary.Add(attritype, value);
				}
				int num = npcEntity.m_AttriManager.CheckPingJingRealModValue((AttriType)attritype, value);
				if (num != 0)
				{
					npcEntity.m_AttriManager.ModAttriField((AttriType)attritype, num);
					dictionary[attritype] = num;
				}
			}
		}
		return dictionary;
	}

	private void GenerateRewardItemsFuYuan(EntrustEventPrototype entrustEventPrototype)
	{
		using (sGenerateRewardItemsFuYuan.Auto())
		{
			EntrustEventPrototype.RandomNpcEventType eventType = (EntrustEventPrototype.RandomNpcEventType)entrustEventPrototype.eventType;
			if ((uint)(eventType - 109) > 3u || !(WorldManager.Instance.GetEntity(m_RandomNpcId) is NpcEntity { m_NpcPrototype: { } npcPrototype } npcEntity))
			{
				return;
			}
			List<long> list = NpcPrototype.GetlootGroupIds(npcPrototype.id);
			if (list.Count < 2)
			{
				return;
			}
			long num = list[1];
			if (num <= 0 || !CheckFuYuanCanLoot())
			{
				return;
			}
			List<Loot_items> infosByGroupIdAndLevel = Loot_items.GetInfosByGroupIdAndLevel(num, npcEntity.jingjieGangLevel);
			if (infosByGroupIdAndLevel.Count <= 0)
			{
				return;
			}
			int num2 = 1;
			for (int i = 0; i < num2; i++)
			{
				Loot_items loot_items = infosByGroupIdAndLevel[Random.Range(0, infosByGroupIdAndLevel.Count)];
				if (loot_items.conditionProtoId != 0L)
				{
					if (ConditionPrototype.mTemplateList.TryGetValue(loot_items.conditionProtoId, out var value))
					{
						if (!value.CheckAchievedState())
						{
							continue;
						}
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("condition not found:" + loot_items.conditionProtoId);
					}
				}
				bool flag = false;
				if (Random.Range(0, 10000) < loot_items.chance)
				{
					flag = true;
				}
				else if (Tools.HasAttribute(loot_items.flag, 1))
				{
					flag = true;
				}
				if (!flag)
				{
					continue;
				}
				if (loot_items.loottype == 0)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						item.SetOverlap(1);
						m_RewardItem_FuYuan.Add(item);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("福源掉落不会掉落属性，配置错误。npcPrototype.id:{0},Loot_items.id:{1}", npcPrototype.id, loot_items.id);
				}
			}
		}
	}

	private bool CheckFuYuanCanLoot()
	{
		if (WorldManager.Instance.GetEntity(m_RandomNpcId) is NpcEntity { m_AttriManager: not null } npcEntity)
		{
			float num = (float)Mathf.FloorToInt((float)npcEntity.m_AttriManager.GetAttriResult(AttriType.FuQi) / 10f) * 0.02f;
			if (Random.Range(0f, 1f) < num)
			{
				return true;
			}
		}
		return false;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty(Tools.GetGameSaveKey(this, "m_ProtoId"), m_ProtoId);
		data.WriteProperty(Tools.GetGameSaveKey(this, "m_AcceptTime"), m_AcceptTime);
		data.WriteProperty(Tools.GetGameSaveKey(this, "m_OrderFinishTime"), m_OrderFinishTime);
		data.WriteProperty(Tools.GetGameSaveKey(this, "m_RandomNpcId"), m_RandomNpcId);
		if (m_ScriptEntity == null || m_ScriptEntity.m_NeedSaveScript == null || m_ScriptEntity.m_NeedSaveScript.Count() <= 0)
		{
			return;
		}
		foreach (int item in m_ScriptEntity.m_NeedSaveScript.Keys.ToList())
		{
			int id = item;
			AutomatScript script = AutomatScriptManager.Instance.GetScript((uint)id, m_ScriptEntity);
			if (script == null)
			{
				m_ScriptEntity.m_NeedSaveScript[item] = "";
			}
			else
			{
				m_ScriptEntity.m_NeedSaveScript[item] = script.GetCurrentStateName();
			}
		}
		data.WritePropertyJson(Tools.GetGameSaveKey(this, "m_ScriptEntity"), m_ScriptEntity.m_NeedSaveScript);
	}

	public void Load(JsonData data)
	{
		m_ScriptEntity = new UnitEntity();
		if (data.ContainsKey(Tools.GetGameSaveKey(this, "m_ScriptEntity")))
		{
			m_ScriptEntity.m_NeedSaveScript = JsonMapper.ToObject<Dictionary<int, string>>(data[Tools.GetGameSaveKey(this, "m_ScriptEntity")].ToString());
		}
		if (data.ContainsKey(Tools.GetGameSaveKey(this, "m_ProtoId")))
		{
			m_ProtoId = (int)data[Tools.GetGameSaveKey(this, "m_ProtoId")];
			if (!EntrustEventPrototype.mTemplateList.TryGetValue(m_ProtoId, out Prototype) && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("没有找到ID为{0}的FieldEventPrototype", m_ProtoId);
			}
		}
		if (data.ContainsKey(Tools.GetGameSaveKey(this, "m_AcceptTime")) && !double.TryParse(data[Tools.GetGameSaveKey(this, "m_AcceptTime")].ToString(), out m_AcceptTime) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("float.TryParse(data[\"m_AcceptTime\"].ToString(), out this.m_AcceptTime)");
		}
		if (data.ContainsKey(Tools.GetGameSaveKey(this, "m_RandomNpcId")))
		{
			m_RandomNpcId = (int)data[Tools.GetGameSaveKey(this, "m_RandomNpcId")];
		}
		if (data.ContainsKey(Tools.GetGameSaveKey(this, "m_OrderFinishTime")))
		{
			m_OrderFinishTime = float.Parse(data[Tools.GetGameSaveKey(this, "m_OrderFinishTime")].ToString());
		}
	}
}
