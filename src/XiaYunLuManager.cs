using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class XiaYunLuManager : Singleton<XiaYunLuManager>
{
	public List<long> m_XiaYunLuBang = new List<long>();

	public int m_ForcePlayerRank = -1;

	public List<int> m_GetedJiangLiRanks = new List<int>();

	public Dictionary<long, long> m_NpcZhanLi = new Dictionary<long, long>();

	public List<DaTingInfo> m_DaTingInfos = new List<DaTingInfo>();

	public List<List<ItemShenBing>> m_ShenBingIdBang = new List<List<ItemShenBing>>
	{
		new List<ItemShenBing>(),
		new List<ItemShenBing>()
	};

	public Dictionary<int, long> shenBingOwnerDir = new Dictionary<int, long>();

	public Dictionary<int, long> buWeiNpcDir = new Dictionary<int, long>();

	public int shoubangId;

	private bool IsLoadComplete;

	public void EnterNewHour(int year, int month, int day, int hour)
	{
		CheckDaTing();
	}

	public void RefreshShenBingBang()
	{
		m_ShenBingIdBang.Clear();
		m_ShenBingIdBang.Add(new List<ItemShenBing>());
		m_ShenBingIdBang.Add(new List<ItemShenBing>());
		new Dictionary<int, Dictionary<int, Dictionary<int, List<ItemShenBing>>>>();
		foreach (KeyValuePair<int, Dictionary<int, ItemShenBing>> item in ItemShenBing.m_ShenBinDir)
		{
			if (item.Key == 0)
			{
				foreach (KeyValuePair<int, ItemShenBing> item2 in item.Value)
				{
					m_ShenBingIdBang[0].Add(item2.Value);
				}
				continue;
			}
			foreach (KeyValuePair<int, ItemShenBing> item3 in item.Value)
			{
				m_ShenBingIdBang[1].Add(item3.Value);
			}
		}
	}

	public long GetShenBingOwnerGuid(int shenBingId)
	{
		long result = 0L;
		if (ItemShenBing.GetInfo(shenBingId) != null && shenBingOwnerDir.ContainsKey(shenBingId))
		{
			result = shenBingOwnerDir[shenBingId];
		}
		return result;
	}

	public void ChangeShengBingOwner(long itemId, long newOwnerGuid)
	{
		if (!AppGame.IsMainThread)
		{
			return;
		}
		ItemShenBing infoByEquipId = ItemShenBing.GetInfoByEquipId(itemId);
		if (infoByEquipId != null)
		{
			if (shenBingOwnerDir.ContainsKey(infoByEquipId.equipId))
			{
				shenBingOwnerDir[infoByEquipId.equipId] = newOwnerGuid;
			}
			else
			{
				shenBingOwnerDir.Add(infoByEquipId.equipId, newOwnerGuid);
			}
		}
	}

	private void InsertDeadNpc(NpcEntity deadEntity)
	{
		float zhanLi = deadEntity.GetZhanLi();
		int key = 0;
		if (m_XiaYunLuBang.Contains(deadEntity.guid))
		{
			key = m_XiaYunLuBang.IndexOf(deadEntity.guid);
			m_XiaYunLuBang.Remove(deadEntity.guid);
		}
		foreach (KeyValuePair<long, UnitEntity> item in WorldManager.Instance.GetEntityDir())
		{
			if (item.Value != null && item.Value.isActive && item.Value is NpcEntity && !(item.Value is MineEntity) && !(item.Value is TreasureEntity))
			{
				NpcEntity npcEntity = item.Value as NpcEntity;
				if (npcEntity.IsHumanOrAnimal() && !npcEntity.IsAnimal() && Tools.IsStrAvailable(npcEntity.GetNpcName()) && (Tools.HasAttribute(npcEntity.NpcGender(), 16) || npcEntity.IsRandomNpc()) && npcEntity.GetZhanLi() <= zhanLi)
				{
					buWeiNpcDir[key] = npcEntity.guid;
					break;
				}
			}
		}
	}

	public NpcEntity GetShouBangRen(int index)
	{
		NpcRankProptype.mTemplateList.TryGetValue((index == 1) ? 10000 : 10001, out var value);
		return WorldManager.Instance.GetEntity(value.npcId) as NpcEntity;
	}

	public void RefreshXiaYunBang()
	{
		List<NpcEntity> list = (from e in WorldManager.Instance.GetEntityDir().Values.Where(delegate(UnitEntity e)
			{
				if (e == null)
				{
					return false;
				}
				if (!e.isActive)
				{
					return false;
				}
				if (!(e is NpcEntity) || e is MineEntity || e is TreasureEntity)
				{
					return false;
				}
				NpcEntity npcEntity3 = e as NpcEntity;
				if (!npcEntity3.IsHumanOrAnimal())
				{
					return false;
				}
				if (npcEntity3.IsAnimal())
				{
					return false;
				}
				if (!Tools.IsStrAvailable(npcEntity3.GetNpcName()))
				{
					return false;
				}
				if (!Tools.HasAttribute(npcEntity3.NpcGender(), 16) && !npcEntity3.IsRandomNpc())
				{
					return false;
				}
				if (!m_NpcZhanLi.ContainsKey(e.guid) && e is NpcEntity)
				{
					m_NpcZhanLi[e.guid] = (int)(e as NpcEntity).GetZhanLi();
				}
				return true;
			})
			select e as NpcEntity into e
			where e != null
			select e).ToList();
		list.Sort(delegate(NpcEntity v1, NpcEntity v2)
		{
			float num2 = 0f;
			if (v1 != null)
			{
				num2 = ((!m_NpcZhanLi.TryGetValue(v1.guid, out var value2)) ? v1.GetZhanLi() : ((float)value2));
			}
			float num3 = 0f;
			if (v2 != null)
			{
				num3 = ((!m_NpcZhanLi.TryGetValue(v2.guid, out var value3)) ? v2.GetZhanLi() : ((float)value3));
			}
			if (num2 < num3)
			{
				return 1;
			}
			return (num2 != num3) ? (-1) : 0;
		});
		List<NpcRankProptype> source = (from e in NpcRankProptype.mTemplateList
			where (e.Value.npcId != 0L && e.Value.rank == 0) ? true : false
			select e.Value).ToList();
		List<long> noNpcRankIds = source.Select((NpcRankProptype e) => e.npcId).ToList();
		list = list.Where((NpcEntity e) => !noNpcRankIds.Contains(e.m_NpcPrototype.id)).ToList();
		List<NpcEntity> range = list.GetRange(0, (list.Count >= 60) ? 60 : list.Count);
		m_XiaYunLuBang = range.Select((NpcEntity e) => e.guid).ToList();
		List<NpcRankProptype> list2 = (from e in NpcRankProptype.mTemplateList
			where e.Value.npcId != 0L && e.Value.rank != 0
			select e.Value).ToList();
		list2.Sort(delegate(NpcRankProptype a, NpcRankProptype b)
		{
			if (a.rank > b.rank)
			{
				return 1;
			}
			return (a.rank < b.rank) ? (-1) : 0;
		});
		foreach (KeyValuePair<int, long> item in buWeiNpcDir)
		{
			_ = item.Key;
			long value = item.Value;
			int index = Mathf.Max(0, item.Key - 1);
			while (m_XiaYunLuBang.Contains(value))
			{
				m_XiaYunLuBang.Remove(value);
			}
			if (!(WorldManager.Instance.GetEntity(value) is NpcEntity npcEntity) || !npcEntity.IsDead() || !npcEntity.IsRandomNpc())
			{
				m_XiaYunLuBang.Insert(index, value);
			}
		}
		foreach (NpcRankProptype item2 in list2)
		{
			_ = item2.rank;
			long npcId = item2.npcId;
			int index2 = Mathf.Max(0, item2.rank - 1);
			while (m_XiaYunLuBang.Contains(npcId))
			{
				m_XiaYunLuBang.Remove(npcId);
			}
			if (!(WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity2) || !npcEntity2.IsDead())
			{
				m_XiaYunLuBang.Insert(index2, npcId);
			}
		}
		if (m_ForcePlayerRank != -1 && m_ForcePlayerRank < m_XiaYunLuBang.Count)
		{
			while (m_XiaYunLuBang.Contains(WorldManager.Instance.m_PlayerEntity.guid))
			{
				m_XiaYunLuBang.Remove(WorldManager.Instance.m_PlayerEntity.guid);
			}
			int index3 = Mathf.Max(0, m_ForcePlayerRank - 1);
			m_XiaYunLuBang.Insert(index3, WorldManager.Instance.m_PlayerEntity.guid);
		}
		if (m_XiaYunLuBang.Count > 60)
		{
			m_XiaYunLuBang = m_XiaYunLuBang.GetRange(0, 60);
		}
		if (m_XiaYunLuBang.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			int num = m_XiaYunLuBang.IndexOf(WorldManager.Instance.m_PlayerEntity.guid);
			string text = "";
			int i;
			for (i = m_XiaYunLuBang.Count - 1; i >= 0; i--)
			{
				if (m_GetedJiangLiRanks.Contains(i) || num > i)
				{
					continue;
				}
				m_GetedJiangLiRanks.Add(i);
				foreach (NpcRankProptype item3 in (from e in NpcRankProptype.mTemplateList
					select e.Value into e
					where e.rank == i + 1
					select e).ToList())
				{
					if (!string.IsNullOrEmpty(item3.addItem))
					{
						text = text + "&" + item3.addItem;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				string mailContentStr = string.Format(LocalString.bangRank, GetBangName(WorldManager.Instance.m_PlayerEntity.guid), GetNpcBangIndexNew(WorldManager.Instance.m_PlayerEntity.guid).ToString(), text);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(34866L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_XIAYUNBANG_PAIMING, 190010, mailContentStr, 0, 0f, null, new List<long> { GetBangIndex(WorldManager.Instance.m_PlayerEntity.guid) });
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_CheckPlayerRank);
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("刷新云侠录");
		}
		if (m_XiaYunLuBang.Contains(WorldManager.Instance.m_PlayerEntity.guid) && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("主角排名：{0}", m_XiaYunLuBang.IndexOf(WorldManager.Instance.m_PlayerEntity.guid) + 1);
		}
	}

	public List<long> RefreshShenWangBang(bool isGongzi)
	{
		List<NpcEntity> list = new List<NpcEntity>();
		Dictionary<long, Npc_Mingwangbang> dic = Npc_Mingwangbang.GetDataByGender(isGongzi);
		list = (from e in WorldManager.Instance.GetEntityDir().Values.Where(delegate(UnitEntity e)
			{
				if (e == null)
				{
					return false;
				}
				if (!e.isActive)
				{
					return false;
				}
				if (!(e is NpcEntity) || e is MineEntity || e is TreasureEntity)
				{
					return false;
				}
				NpcEntity npcEntity = e as NpcEntity;
				if (!npcEntity.IsHumanOrAnimal())
				{
					return false;
				}
				if (npcEntity.IsAnimal())
				{
					return false;
				}
				if (!Tools.IsStrAvailable(npcEntity.GetNpcName()))
				{
					return false;
				}
				return (Tools.HasAttribute(npcEntity.NpcGender(), 16) || npcEntity.IsRandomNpc()) ? true : false;
			})
			select e as NpcEntity into e
			where e != null && dic.ContainsKey(e.guid)
			select e).ToList();
		if (!list.Contains(WorldManager.Instance.m_PlayerEntity) && WorldManager.Instance.m_PlayerEntity.IsMale() == isGongzi)
		{
			list.Add(WorldManager.Instance.m_PlayerEntity);
		}
		list.Sort(delegate(NpcEntity v1, NpcEntity v2)
		{
			int num = 0;
			if (v1 != null)
			{
				num = ((v1 != WorldManager.Instance.m_PlayerEntity) ? dic[v1.guid].mingwang : v1.m_AttriManager.GetAttriResult(AttriType.WeiWang));
			}
			int num2 = 0;
			if (v2 != null)
			{
				num = ((v2 != WorldManager.Instance.m_PlayerEntity) ? dic[v2.guid].mingwang : v2.m_AttriManager.GetAttriResult(AttriType.WeiWang));
			}
			if (num < num2)
			{
				return 1;
			}
			return (num != num2) ? (-1) : 0;
		});
		return list.Select((NpcEntity e) => e.guid).ToList();
	}

	public void FeiGeTongZhiPlayerFengLu()
	{
		if (m_ForcePlayerRank <= 100 && m_ForcePlayerRank > 0)
		{
			NpcRankProptype infoById = NpcRankProptype.GetInfoById(m_ForcePlayerRank);
			if (infoById != null && !string.IsNullOrEmpty(infoById.rankItem))
			{
				string rankItem = infoById.rankItem;
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(34866L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_XIAYUNBANG_FENGLU, 190015, rankItem);
			}
		}
	}

	public void FeiGeTongZhiPlayerCanJia()
	{
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(31712L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_INVATE_XIAYUNLU, 160000);
	}

	public bool IsCanTiaoZhan(NpcEntity npcEntity)
	{
		if (m_XiaYunLuBang.Count <= 0 || npcEntity == null)
		{
			return false;
		}
		if (m_XiaYunLuBang.Contains(npcEntity.guid))
		{
			int num = m_XiaYunLuBang.IndexOf(npcEntity.guid);
			int num2 = m_XiaYunLuBang.IndexOf(WorldManager.Instance.m_PlayerEntity.guid);
			if (num < 10)
			{
				if (shoubangId < 2)
				{
					if (num2 < 0)
					{
						return false;
					}
					if (m_ForcePlayerRank <= 10)
					{
						shoubangId = 2;
						return true;
					}
					if (WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(93006L))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			if (num < 30)
			{
				if (shoubangId < 1)
				{
					if (m_ForcePlayerRank <= 30)
					{
						shoubangId = 1;
						return true;
					}
					if (WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(93005L))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	public void OnNpcDead(NpcEntity attacker, NpcEntity npcEntity)
	{
		if (attacker == null && npcEntity != null && !WorldManager.Instance.IsPlayer(npcEntity.guid))
		{
			attacker = WorldManager.Instance.m_PlayerEntity;
		}
		if (npcEntity.guid != PlayerController.Instance.m_PlayerEntity.m_curXiaYunLuID)
		{
			return;
		}
		if (attacker != null && !m_NpcZhanLi.ContainsKey(attacker.guid))
		{
			m_NpcZhanLi[attacker.guid] = (int)attacker.GetZhanLi();
		}
		if (npcEntity != null && !m_NpcZhanLi.ContainsKey(npcEntity.guid))
		{
			m_NpcZhanLi[npcEntity.guid] = (int)npcEntity.GetZhanLi();
		}
		if (attacker != null && npcEntity != null && m_NpcZhanLi[attacker.guid] <= m_NpcZhanLi[npcEntity.guid])
		{
			m_NpcZhanLi[attacker.guid] = m_NpcZhanLi[npcEntity.guid] + 1;
		}
		if (attacker == null || npcEntity == null || !WorldManager.Instance.IsPlayer(attacker.guid))
		{
			return;
		}
		NpcRankProptype npcRankProptype = (from e in NpcRankProptype.mTemplateList
			select e.Value into e
			where e.npcId == npcEntity.m_NpcPrototype.id
			select e).FirstOrDefault();
		if (npcRankProptype != null && m_ForcePlayerRank >= npcRankProptype.rank)
		{
			m_ForcePlayerRank = npcRankProptype.rank;
			if (npcEntity != null && m_XiaYunLuBang.Contains(npcEntity.guid))
			{
				InsertDeadNpc(npcEntity);
				m_NpcZhanLi.Remove(npcEntity.guid);
				RefreshXiaYunBang();
			}
		}
	}

	public void OnNpcDefeatNpc(NpcEntity attacker, NpcEntity npcEntity)
	{
		if (attacker == null && npcEntity != null && !WorldManager.Instance.IsPlayer(npcEntity.guid))
		{
			attacker = WorldManager.Instance.m_PlayerEntity;
		}
		if (npcEntity.guid != PlayerController.Instance.m_PlayerEntity.m_curXiaYunLuID)
		{
			return;
		}
		if (attacker != null && !m_NpcZhanLi.ContainsKey(attacker.guid))
		{
			m_NpcZhanLi[attacker.guid] = (int)attacker.GetZhanLi();
		}
		if (npcEntity != null && !m_NpcZhanLi.ContainsKey(npcEntity.guid))
		{
			m_NpcZhanLi[npcEntity.guid] = (int)npcEntity.GetZhanLi();
		}
		if (attacker != null && npcEntity != null && m_NpcZhanLi[attacker.guid] <= m_NpcZhanLi[npcEntity.guid])
		{
			m_NpcZhanLi[attacker.guid] = m_NpcZhanLi[npcEntity.guid] + 1;
		}
		if (attacker == null || npcEntity == null || !WorldManager.Instance.IsPlayer(attacker.guid))
		{
			return;
		}
		NpcRankProptype npcRankProptype = (from e in NpcRankProptype.mTemplateList
			select e.Value into e
			where e.npcId == npcEntity.m_NpcPrototype.id
			select e).FirstOrDefault();
		if (npcRankProptype != null && (m_ForcePlayerRank < 0 || m_ForcePlayerRank > npcRankProptype.rank))
		{
			if (shoubangId >= 1 && npcRankProptype.rank > 10)
			{
				m_ForcePlayerRank = npcRankProptype.rank;
			}
			else if (shoubangId >= 2)
			{
				m_ForcePlayerRank = npcRankProptype.rank;
			}
			else if (shoubangId >= 0 && npcRankProptype.rank > 30)
			{
				m_ForcePlayerRank = npcRankProptype.rank;
			}
			if (npcEntity != null && m_XiaYunLuBang.Contains(npcEntity.guid))
			{
				InsertDeadNpc(npcEntity);
				RefreshXiaYunBang();
			}
		}
	}

	public bool CanNpcBeTiaoZhanInXiaYunBang(long guid)
	{
		if (m_XiaYunLuBang.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			if (m_XiaYunLuBang.Contains(guid))
			{
				return m_XiaYunLuBang.IndexOf(WorldManager.Instance.m_PlayerEntity.guid) > m_XiaYunLuBang.IndexOf(guid);
			}
			return false;
		}
		return m_XiaYunLuBang.Contains(guid);
	}

	public int GetNpcBangIndex(long guid)
	{
		return m_XiaYunLuBang.IndexOf(guid);
	}

	public int GetNpcBangIndexNew(long guid)
	{
		int num = m_XiaYunLuBang.IndexOf(guid);
		if (num >= 30)
		{
			num -= 30;
		}
		else if (num >= 10)
		{
			num -= 10;
		}
		return num + 1;
	}

	public int GetNpcBangIndexByIndex(int index)
	{
		if (index >= 30)
		{
			index -= 30;
		}
		else if (index >= 10)
		{
			index -= 10;
		}
		return index + 1;
	}

	public string GetBangName(long guid)
	{
		int bangIndex = GetBangIndex(guid);
		return GetNameByIndex(bangIndex);
	}

	public int GetBangIndex(long guid)
	{
		return m_XiaYunLuBang.IndexOf(guid);
	}

	public string GetNameByIndex(int index)
	{
		string text = "";
		if (index >= 30)
		{
			return LocalString.renbang;
		}
		if (index >= 10)
		{
			return LocalString.dibang;
		}
		return LocalString.tianbang;
	}

	public void AddDaTing(DaTingInfo datinginfo)
	{
		datinginfo.m_StartTime = PlayerQuest.mainQuestTimeSecond;
		datinginfo.m_NeedTime = Random.Range(0f, 10f);
		if (datinginfo.m_TargetNpcId > 0)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(datinginfo.m_TargetNpcId) as NpcEntity;
			if (!Tools.IsStrAvailable(npcEntity.GetNpcName()) && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("guid:{0}获得的角色名字是空", datinginfo.m_TargetNpcId);
			}
			datinginfo.m_TargetNpcName = npcEntity.GetNpcName();
		}
		m_DaTingInfos.Add(datinginfo);
	}

	private void CheckDaTing()
	{
		List<DaTingInfo> list = null;
		foreach (DaTingInfo daTingInfo in m_DaTingInfos)
		{
			if (daTingInfo.m_StartTime + (double)daTingInfo.m_NeedTime <= PlayerQuest.mainQuestTimeSecond)
			{
				if (list == null)
				{
					list = new List<DaTingInfo>();
				}
				list.Add(daTingInfo);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (DaTingInfo item in list)
		{
			OnDaTingFeiGeSend(item);
			m_DaTingInfos.Remove(item);
		}
	}

	public void OnDaTingFeiGeSend(DaTingInfo daTingInfo)
	{
		if (!(WorldManager.Instance.GetEntity(daTingInfo.m_TargetNpcId) is NpcEntity npcEntity))
		{
			if (daTingInfo.m_TargetItemId <= 0)
			{
				return;
			}
			HashSet<int> serchBaseId = new HashSet<int>();
			if (daTingInfo.m_TargetItemId >= 5001 && daTingInfo.m_TargetItemId < 7000)
			{
				serchBaseId.Add(3052);
			}
			else if (daTingInfo.m_TargetItemId >= 9001 && daTingInfo.m_TargetItemId < 11000)
			{
				serchBaseId.Add(3051);
				serchBaseId.Add(3053);
				serchBaseId.Add(3054);
				serchBaseId.Add(3055);
				serchBaseId.Add(3056);
			}
			List<long> list = (from e in NpcPrototype.mTemplateList
				where serchBaseId.Contains(e.Value.baseId)
				select e.Value.id).ToList();
			HashSet<SpawnPointPrototype> hashSet = new HashSet<SpawnPointPrototype>();
			foreach (long item in list)
			{
				foreach (KeyValuePair<long, SpawnPointPrototype> mTemplate in SpawnPointPrototype.mTemplateList)
				{
					for (int num = 0; num < mTemplate.Value.parseTemplete.Count; num++)
					{
						if (mTemplate.Value.parseTemplete[num][0] == item)
						{
							hashSet.Add(mTemplate.Value);
							break;
						}
					}
				}
			}
			if (hashSet.Count > 0)
			{
				SpawnPointPrototype spawnPointPrototype = hashSet.ToList()[Random.Range(0, hashSet.Count)];
				long realPointId = RandomNpcManager.Instance.SingleRefresh(spawnPointPrototype.id, needUpdateOnce: true);
				List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(realPointId);
				if (npcGuidListRef != null && npcGuidListRef.Count > 0)
				{
					foreach (SpawnPointChild item2 in npcGuidListRef)
					{
						MineEntity obj = WorldManager.Instance.GetEntity(item2.guid) as MineEntity;
						obj.m_NeedSave = true;
						obj.m_bNeedSave = true;
						obj.m_MineGetItemId = daTingInfo.m_TargetItemId;
					}
					WorldManager.Instance.GetEntity(npcGuidListRef.First().guid);
					string nameStr = ItemPrototype.GetNameStr(daTingInfo.m_TargetItemId);
					string text = string.Format(LocalString.datingsongda, nameStr);
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(daTingInfo.m_TargetItemId, 1);
					new List<long> { 1L, daTingInfo.m_TargetItemId };
					WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(31713L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_QINGBAO, 0, text);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat(text);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("打听物品没有刷出材料npc");
				}
			}
			else
			{
				string nameStr2 = ItemPrototype.GetNameStr(daTingInfo.m_TargetItemId);
				string mailContentStr = string.Format(LocalString.datingsongda, nameStr2);
				new List<long> { 1L, daTingInfo.m_TargetItemId };
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(31713L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_QINGBAO, 0, mailContentStr);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(daTingInfo.m_TargetItemId, 1);
			}
		}
		else
		{
			Singleton<ShopStoreSystem>.Instance.AddCommoditiesExtral(npcEntity.guid, npcEntity.m_NpcPrototype.shopID, daTingInfo.m_TargetItemId);
			string nameStr3 = ItemPrototype.GetNameStr(daTingInfo.m_TargetItemId);
			string mailContentStr2 = string.Format(LocalString.datingsongda, nameStr3);
			new List<long> { 1L, daTingInfo.m_TargetItemId };
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(31713L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_QINGBAO, 0, mailContentStr2);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(daTingInfo.m_TargetItemId, 1);
		}
	}

	public void Clear()
	{
		m_XiaYunLuBang.Clear();
		m_ForcePlayerRank = -1;
		m_GetedJiangLiRanks.Clear();
		m_NpcZhanLi.Clear();
		m_DaTingInfos.Clear();
		m_ShenBingIdBang.Clear();
		shenBingOwnerDir.Clear();
		ReGenerateInstance();
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("m_XiaYunLuBang", m_XiaYunLuBang);
		data.WritePropertyJson("m_NpcZhanLi", m_NpcZhanLi);
		data.WritePropertyJson("m_DaTingInfos", m_DaTingInfos);
		data.WritePropertyJson("shenBingOwnerDir", shenBingOwnerDir);
		data.WritePropertyJson("m_GetedJiangLiRanks", m_GetedJiangLiRanks);
		data.WriteProperty("m_ForcePlayerRank", m_ForcePlayerRank);
		data.WritePropertyJson("buWeiNpcDir", buWeiNpcDir);
		data.WriteProperty("shoubangId", shoubangId);
	}

	public void Load(JsonData data)
	{
		IsLoadComplete = false;
		if (data.ContainsKey("m_XiaYunLuBang"))
		{
			m_XiaYunLuBang = JsonMapper.ToObject<List<long>>(data["m_XiaYunLuBang"].ToString());
		}
		if (data.ContainsKey("m_NpcZhanLi"))
		{
			m_NpcZhanLi = JsonMapper.ToObject<Dictionary<long, long>>(data["m_NpcZhanLi"].ToString());
		}
		if (data.ContainsKey("m_DaTingInfos"))
		{
			m_DaTingInfos = JsonMapper.ToObject<List<DaTingInfo>>(data["m_DaTingInfos"].ToString());
		}
		if (data.ContainsKey("shenBingOwnerDir"))
		{
			shenBingOwnerDir = JsonMapper.ToObject<Dictionary<int, long>>(data["shenBingOwnerDir"].ToString());
		}
		if (data.ContainsKey("m_GetedJiangLiRanks"))
		{
			m_GetedJiangLiRanks = JsonMapper.ToObject<List<int>>(data["m_GetedJiangLiRanks"].ToString());
		}
		if (data.ContainsKey("m_ForcePlayerRank"))
		{
			m_ForcePlayerRank = (int)data["m_ForcePlayerRank"];
		}
		if (data.ContainsKey("shoubangId"))
		{
			shoubangId = (int)data["shoubangId"];
		}
		if (data.ContainsKey("buWeiNpcDir"))
		{
			buWeiNpcDir = JsonMapper.ToObject<Dictionary<int, long>>(data["buWeiNpcDir"].ToString());
		}
	}

	public void LoadComplete()
	{
		if (!IsLoadComplete)
		{
			IsLoadComplete = true;
		}
	}
}
