using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class RelationShipManager : MonoBehaviour
{
	public Dictionary<long, RelationRandom> m_RandomRelationShip = new Dictionary<long, RelationRandom>();

	public Dictionary<long, List<ShiTu>> m_ShiTu = new Dictionary<long, List<ShiTu>>();

	public Dictionary<long, List<JieYuan>> m_JieYuan = new Dictionary<long, List<JieYuan>>();

	public Dictionary<long, List<JieYi>> m_JieYi = new Dictionary<long, List<JieYi>>();

	public Dictionary<long, List<Songli>> m_Songli = new Dictionary<long, List<Songli>>();

	public Dictionary<long, List<JueDou>> m_JueDou = new Dictionary<long, List<JueDou>>();

	public Dictionary<int, List<XuanShang>> m_XuanShang = new Dictionary<int, List<XuanShang>>();

	public Dictionary<int, List<WeiTuo>> m_WeiTuo = new Dictionary<int, List<WeiTuo>>();

	public Dictionary<long, List<JieChou>> m_JieChou = new Dictionary<long, List<JieChou>>();

	public Dictionary<long, List<CancelChouRen>> m_CancelChouRen = new Dictionary<long, List<CancelChouRen>>();

	public Dictionary<long, List<QieCuo>> m_QieCuo = new Dictionary<long, List<QieCuo>>();

	public Dictionary<long, List<Friend>> m_Friend = new Dictionary<long, List<Friend>>();

	public Dictionary<long, List<CancelShiFu>> m_CancelShiFu = new Dictionary<long, List<CancelShiFu>>();

	public Dictionary<long, List<CancelJieYuan>> m_CancelJieYuan = new Dictionary<long, List<CancelJieYuan>>();

	public Dictionary<long, List<CaiJi>> m_CaiJi = new Dictionary<long, List<CaiJi>>();

	public Dictionary<long, List<KillRedNpc>> m_KillRedNpc = new Dictionary<long, List<KillRedNpc>>();

	public Dictionary<long, List<JingLiMax>> m_JingLiMax = new Dictionary<long, List<JingLiMax>>();

	public Dictionary<long, List<YueDuShuJi>> m_YueDuShuJi = new Dictionary<long, List<YueDuShuJi>>();

	public Dictionary<long, List<HelpNpcFindItem>> m_HelpNpcFindItem = new Dictionary<long, List<HelpNpcFindItem>>();

	public Dictionary<long, List<PingJingTuPo>> m_PingJingTuPo = new Dictionary<long, List<PingJingTuPo>>();

	public Dictionary<long, List<JingJiePingJingTuPo>> m_JingJiePingJingTuPo = new Dictionary<long, List<JingJiePingJingTuPo>>();

	public Dictionary<long, List<GrowJueDou>> m_GrowJueDou = new Dictionary<long, List<GrowJueDou>>();

	public Dictionary<long, List<GrowQieCuo>> m_GrowQieCuo = new Dictionary<long, List<GrowQieCuo>>();

	public Dictionary<long, List<UpSpell>> m_UpSpell = new Dictionary<long, List<UpSpell>>();

	public Dictionary<long, List<GrowBuyItem>> m_GrowBuyItem = new Dictionary<long, List<GrowBuyItem>>();

	public Dictionary<long, List<GrowItemShiQu>> m_GrowItemShiQu = new Dictionary<long, List<GrowItemShiQu>>();

	public Dictionary<long, List<GrowItemHuoDe>> m_GrowItemHuoDe = new Dictionary<long, List<GrowItemHuoDe>>();

	public Dictionary<long, List<GrowBianLun>> m_GrowBianLun = new Dictionary<long, List<GrowBianLun>>();

	public Dictionary<long, List<GrowFish>> m_GrowFish = new Dictionary<long, List<GrowFish>>();

	public Dictionary<long, List<long>> m_AiMeiDir = new Dictionary<long, List<long>>();

	public Dictionary<long, List<long>> m_MateNewDir = new Dictionary<long, List<long>>();

	public static readonly int FRIEND_HAOGAN_VALUE = 40;

	public static readonly int ENEMY_HAOGAN_VALUE = -FRIEND_HAOGAN_VALUE;

	public static readonly int MAX_HAOGAN_VALUE = 100;

	public static readonly int MIN_HAOGAN_VALUE = -MAX_HAOGAN_VALUE;

	public static readonly int PARTERNER_VALUE = 70;

	public static readonly int FOR_VALUE = -PARTERNER_VALUE;

	public Dictionary<long, Dictionary<long, int>> m_Haogan = new Dictionary<long, Dictionary<long, int>>();

	public Dictionary<long, int> m_QingFen = new Dictionary<long, int>();

	public Dictionary<long, int> m_QingFenRecord = new Dictionary<long, int>();

	public List<Experience> m_PlayerRelation = new List<Experience>();

	public List<long> m_XianLiao = new List<long>();

	public Dictionary<long, Dictionary<long, int>> m_NpcLiWu = new Dictionary<long, Dictionary<long, int>>();

	public static int m_randomRealRelationFriendCountMax = 3;

	public static int m_randomRealRelationEnemyCountMax = 3;

	private static RelationShipManager mInstance;

	private float lastInitRandomRealRelationShipTime = float.MinValue;

	private List<long> npcMataIdListMaleTemp = new List<long>();

	private List<long> npcMataIdListFemaleTemp = new List<long>();

	private Dictionary<int, List<long>> npcJingJieDic = new Dictionary<int, List<long>>();

	private List<long> npcFriendIdListTemp = new List<long>();

	private List<long> npcEnemyIdListTemp = new List<long>();

	private static List<long> npcShiFuIdList = new List<long>();

	private static List<long> npcTuDiIdList = new List<long>();

	private static List<long> npcFriendIdList = new List<long>();

	private static List<long> npcEnemyIdList = new List<long>();

	private Dictionary<long, bool> m_InitRandomRealRelationShipCheckBoolDic = new Dictionary<long, bool>();

	private static readonly ProfilerMarker xxx23 = new ProfilerMarker("X2");

	private static readonly ProfilerMarker xxx22 = new ProfilerMarker("X1");

	public static RelationShipManager Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	public string GetTypeDes(RELATION_TYPE type)
	{
		string result = string.Empty;
		switch (type)
		{
		case RELATION_TYPE.RT_FATHER:
			result = LocalString.relationName_1;
			break;
		case RELATION_TYPE.RT_MOTHER:
			result = LocalString.relationName_2;
			break;
		case RELATION_TYPE.RT_SON:
			result = LocalString.relationName_3;
			break;
		case RELATION_TYPE.RT_DAUGHTER:
			result = LocalString.relationName_4;
			break;
		case RELATION_TYPE.RT_SHIFU:
			result = LocalString.relationName_5;
			break;
		case RELATION_TYPE.RT_TUDI:
			result = LocalString.relationName_6;
			break;
		case RELATION_TYPE.RT_BROTHER:
			result = LocalString.relationName_7;
			break;
		case RELATION_TYPE.RT_SISTER:
			result = LocalString.sister;
			break;
		case RELATION_TYPE.RT_ENEMY:
			result = LocalString.relationName_9;
			break;
		case RELATION_TYPE.RT_FRIEND:
			result = LocalString.friend;
			break;
		case RELATION_TYPE.RT_MATE:
			result = LocalString.mate;
			break;
		case RELATION_TYPE.RT_AiMei:
			result = LocalString.aimei;
			break;
		case RELATION_TYPE.RT_MATENEW:
			result = LocalString.mate;
			break;
		case RELATION_TYPE.RT_COUNT:
			result = LocalString.WU;
			break;
		}
		return result;
	}

	public RELATION_TYPE GetNpcRelationByGuid(long npcId, long relationNpcId)
	{
		List<long> list = new List<long>();
		Dictionary<long, int> value = new Dictionary<long, int>();
		bool flag = false;
		for (int i = 0; i < 13; i++)
		{
			RELATION_TYPE rELATION_TYPE = (RELATION_TYPE)i;
			int keyByNpcid = RelationShip.GetKeyByNpcid(npcId);
			if (RelationShip.mTemplateList.TryGetValue(keyByNpcid, out var value2))
			{
				string[] array = value2.rela[(int)rELATION_TYPE].Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					string[] array2 = array[j].Split('&');
					if (!array2[0].Equals("0") && !array2[0].Equals("Null") && int.TryParse(array2[0], out var result))
					{
						if (result == relationNpcId && rELATION_TYPE != RELATION_TYPE.RT_FRIEND)
						{
							return rELATION_TYPE;
						}
						flag = true;
					}
				}
			}
			switch (rELATION_TYPE)
			{
			case RELATION_TYPE.RT_FRIEND:
				if (m_Haogan.TryGetValue(npcId, out value))
				{
					foreach (KeyValuePair<long, int> item in value)
					{
						if (item.Value >= FRIEND_HAOGAN_VALUE)
						{
							list.Add(item.Key);
						}
					}
				}
				if (list.Contains(relationNpcId))
				{
					flag = true;
					list.Clear();
				}
				break;
			case RELATION_TYPE.RT_ENEMY:
				if (m_Haogan.TryGetValue(npcId, out value))
				{
					foreach (KeyValuePair<long, int> item2 in value)
					{
						int num = 0;
						if (item2.Key == WorldManager.Instance.m_PlayerEntity.guid && WorldManager.Instance.m_PlayerEntity.m_Enemy.Contains(npcId))
						{
							num = 40;
						}
						if (item2.Value <= ENEMY_HAOGAN_VALUE + num)
						{
							list.Add(item2.Key);
						}
					}
				}
				if (list.Contains(relationNpcId))
				{
					return rELATION_TYPE;
				}
				break;
			case RELATION_TYPE.RT_SHIFU:
				if (m_ShiTu.ContainsKey(npcId))
				{
					foreach (ShiTu item3 in m_ShiTu[npcId])
					{
						if (item3.Tudi == npcId && item3.now)
						{
							list.Add(item3.Shifu);
						}
					}
				}
				if (list.Contains(relationNpcId))
				{
					return RELATION_TYPE.RT_TUDI;
				}
				break;
			case RELATION_TYPE.RT_TUDI:
				if (m_ShiTu.ContainsKey(npcId))
				{
					foreach (ShiTu item4 in m_ShiTu[npcId])
					{
						if (item4.Shifu == npcId && item4.now)
						{
							list.Add(item4.Tudi);
						}
					}
				}
				if (list.Contains(relationNpcId))
				{
					return RELATION_TYPE.RT_SHIFU;
				}
				break;
			case RELATION_TYPE.RT_MATE:
				if (m_JieYuan.ContainsKey(npcId) && m_JieYuan[npcId][m_JieYuan[npcId].Count - 1].now)
				{
					JieYuan jieYuan = m_JieYuan[npcId][m_JieYuan[npcId].Count - 1];
					if (jieYuan.id1 == npcId && jieYuan.now)
					{
						list.Add(jieYuan.id2);
					}
					else if (jieYuan.id2 == npcId && jieYuan.now)
					{
						list.Add(jieYuan.id1);
					}
				}
				if (list.Contains(relationNpcId))
				{
					return rELATION_TYPE;
				}
				break;
			case RELATION_TYPE.RT_BROTHER:
				if (m_JieYi.ContainsKey(npcId))
				{
					foreach (JieYi item5 in m_JieYi[npcId])
					{
						if (item5.id1 == npcId)
						{
							list.Add(item5.id2);
						}
						else if (item5.id2 == npcId)
						{
							list.Add(item5.id1);
						}
					}
				}
				if (list.Contains(relationNpcId))
				{
					return rELATION_TYPE;
				}
				break;
			case RELATION_TYPE.RT_AiMei:
				if (m_AiMeiDir.ContainsKey(npcId))
				{
					foreach (long item6 in m_AiMeiDir[npcId])
					{
						list.Add(item6);
					}
				}
				if (list.Contains(relationNpcId))
				{
					return rELATION_TYPE;
				}
				break;
			case RELATION_TYPE.RT_MATENEW:
				if (m_MateNewDir.ContainsKey(npcId))
				{
					foreach (long item7 in m_MateNewDir[npcId])
					{
						list.Add(item7);
					}
				}
				if (list.Contains(relationNpcId))
				{
					return rELATION_TYPE;
				}
				break;
			}
		}
		if (flag)
		{
			return RELATION_TYPE.RT_FRIEND;
		}
		return RELATION_TYPE.RT_COUNT;
	}

	public RELATION_TYPE_GROUP GetGroupByType(RELATION_TYPE _type)
	{
		switch (_type)
		{
		case RELATION_TYPE.RT_FATHER:
		case RELATION_TYPE.RT_MOTHER:
		case RELATION_TYPE.RT_SON:
		case RELATION_TYPE.RT_DAUGHTER:
		case RELATION_TYPE.RT_BROTHER:
		case RELATION_TYPE.RT_SISTER:
		case RELATION_TYPE.RT_MATE:
		case RELATION_TYPE.RT_AiMei:
		case RELATION_TYPE.RT_MATENEW:
			return RELATION_TYPE_GROUP.RTG_FAMILY;
		case RELATION_TYPE.RT_ENEMY:
			return RELATION_TYPE_GROUP.RTG_ENEMY;
		case RELATION_TYPE.RT_FRIEND:
			return RELATION_TYPE_GROUP.RTG_FRIEND;
		case RELATION_TYPE.RT_SHIFU:
		case RELATION_TYPE.RT_TUDI:
			return RELATION_TYPE_GROUP.RTG_SHIMEN;
		default:
			return RELATION_TYPE_GROUP.RTG_FRIEND;
		}
	}

	public List<RELATION_TYPE> GetListByGroup(RELATION_TYPE_GROUP _group)
	{
		List<RELATION_TYPE> result = new List<RELATION_TYPE>();
		switch (_group)
		{
		case RELATION_TYPE_GROUP.RTG_ENEMY:
			result = new List<RELATION_TYPE> { RELATION_TYPE.RT_ENEMY };
			break;
		case RELATION_TYPE_GROUP.RTG_FAMILY:
			result = new List<RELATION_TYPE>
			{
				RELATION_TYPE.RT_FATHER,
				RELATION_TYPE.RT_MOTHER,
				RELATION_TYPE.RT_DAUGHTER,
				RELATION_TYPE.RT_SON,
				RELATION_TYPE.RT_MATE,
				RELATION_TYPE.RT_SISTER,
				RELATION_TYPE.RT_BROTHER,
				RELATION_TYPE.RT_AiMei,
				RELATION_TYPE.RT_MATENEW
			};
			break;
		case RELATION_TYPE_GROUP.RTG_FRIEND:
			result = new List<RELATION_TYPE> { RELATION_TYPE.RT_FRIEND };
			break;
		case RELATION_TYPE_GROUP.RTG_SHIMEN:
			result = new List<RELATION_TYPE>
			{
				RELATION_TYPE.RT_SHIFU,
				RELATION_TYPE.RT_TUDI
			};
			break;
		}
		return result;
	}

	public void ClearShiTu()
	{
		List<long> list = m_ShiTu.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_ShiTu.Remove(list[i]);
			}
		}
	}

	public void ClearFriend()
	{
		List<long> list = m_Friend.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_Friend.Remove(list[i]);
			}
		}
	}

	public void ClearJieChou()
	{
		List<long> list = m_JieChou.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_JieChou.Remove(list[i]);
			}
		}
	}

	public void ClearJieYuan()
	{
		List<long> list = m_JieYuan.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_JieYuan.Remove(list[i]);
			}
		}
	}

	public void ClearHaoGan()
	{
		List<long> list = m_Haogan.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_Haogan.Remove(list[i]);
			}
		}
	}

	public void ClearRandom()
	{
		List<long> list = m_RandomRelationShip.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] >= RandomNpcManager.removeIndex)
			{
				m_RandomRelationShip.Remove(list[i]);
			}
		}
	}

	public void OnRemoveData()
	{
		ClearHaoGan();
		ClearShiTu();
		ClearFriend();
		ClearJieChou();
		ClearJieYuan();
		ClearRandom();
	}

	public void ClearData()
	{
		m_ShiTu.Clear();
		m_JieYuan.Clear();
		m_JieYi.Clear();
		m_Songli.Clear();
		m_JueDou.Clear();
		m_XuanShang.Clear();
		m_WeiTuo.Clear();
		m_JieChou.Clear();
		m_CancelChouRen.Clear();
		m_QieCuo.Clear();
		m_Friend.Clear();
		m_CancelShiFu.Clear();
		m_CancelJieYuan.Clear();
		m_Haogan.Clear();
		m_QingFen.Clear();
		m_QingFenRecord.Clear();
		m_PlayerRelation.Clear();
		m_XianLiao.Clear();
		m_NpcLiWu.Clear();
		m_CaiJi.Clear();
		m_KillRedNpc.Clear();
		m_JingLiMax.Clear();
		m_YueDuShuJi.Clear();
		m_PingJingTuPo.Clear();
		m_JingJiePingJingTuPo.Clear();
		m_HelpNpcFindItem.Clear();
		m_RandomRelationShip.Clear();
		m_GrowJueDou.Clear();
		m_GrowQieCuo.Clear();
		m_UpSpell.Clear();
		m_GrowBuyItem.Clear();
		m_GrowItemShiQu.Clear();
		m_GrowItemHuoDe.Clear();
		m_GrowBianLun.Clear();
		m_GrowFish.Clear();
		lastInitRandomRealRelationShipTime = float.MinValue;
		npcMataIdListMaleTemp.Clear();
		npcMataIdListFemaleTemp.Clear();
		npcJingJieDic.Clear();
		npcFriendIdListTemp.Clear();
		npcEnemyIdListTemp.Clear();
		m_InitRandomRealRelationShipCheckBoolDic.Clear();
	}

	public List<Experience> GetExperience(long id)
	{
		List<Experience> list = new List<Experience>();
		_ = string.Empty;
		if (m_CaiJi.ContainsKey(id))
		{
			FindCaiJi(id, list);
		}
		if (m_KillRedNpc.ContainsKey(id))
		{
			FindKillRedNpc(id, list);
		}
		if (m_JingLiMax.ContainsKey(id))
		{
			FindJingLiMax(id, list);
		}
		if (m_YueDuShuJi.ContainsKey(id))
		{
			FindYueDuShuJi(id, list);
		}
		if (m_HelpNpcFindItem.ContainsKey(id))
		{
			FindHelpNpcFindItem(id, list);
		}
		if (m_PingJingTuPo.ContainsKey(id))
		{
			FindPingJingTuPo(id, list);
		}
		if (m_GrowQieCuo.ContainsKey(id))
		{
			FindGrowQieCuo(id, list);
		}
		if (m_GrowJueDou.ContainsKey(id))
		{
			FindGrowJueDou(id, list);
		}
		if (m_JingJiePingJingTuPo.ContainsKey(id))
		{
			FindJingJiePingJingTuPo(id, list);
		}
		if (m_UpSpell.ContainsKey(id))
		{
			FindUpSkill(id, list);
		}
		if (m_CancelJieYuan.ContainsKey(id))
		{
			FindCancelJieYuan(id, list);
		}
		if (m_CancelShiFu.ContainsKey(id))
		{
			FindCancelShiTu(id, list);
		}
		if (m_CancelChouRen.ContainsKey(id))
		{
			FindCancelJieChou(id, list);
		}
		if (m_JieChou.ContainsKey(id))
		{
			FindJieChou(id, list);
		}
		if (m_Friend.ContainsKey(id))
		{
			FindFriend(id, list);
		}
		if (m_QieCuo.ContainsKey(id))
		{
			FindQieCuo(id, list);
		}
		if (m_ShiTu.ContainsKey(id))
		{
			FindShiTu(id, list);
		}
		if (m_JieYuan.ContainsKey(id))
		{
			FindJieYuan(id, list);
		}
		if (m_JieYi.ContainsKey(id))
		{
			FindJieYi(id, list);
		}
		if (m_Songli.ContainsKey(id))
		{
			FindSongLi(id, list);
		}
		if (m_JueDou.ContainsKey(id))
		{
			FindJueDou(id, list);
		}
		if (m_GrowFish.ContainsKey(id))
		{
			FindGrowFish(id, list);
		}
		if (m_GrowBianLun.ContainsKey(id))
		{
			FindGrowBianLun(id, list);
		}
		if (m_GrowItemHuoDe.ContainsKey(id))
		{
			FindGrowItemHuoDe(id, list);
		}
		if (m_GrowItemShiQu.ContainsKey(id))
		{
			FindGrowItemShiQu(id, list);
		}
		if (m_GrowBuyItem.ContainsKey(id))
		{
			FindGrowBuyItem(id, list);
		}
		return list;
	}

	private void FindCaiJi(long id, List<Experience> npcExperienceList)
	{
		foreach (CaiJi item in m_CaiJi[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_CAIJI;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string mapName = item.mapName;
					string nameStr = ItemPrototype.GetNameStr(item.itemid);
					experience.paramStr = string.Format(str, mapName, nameStr);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindKillRedNpc(long id, List<Experience> npcExperienceList)
	{
		foreach (KillRedNpc item in m_KillRedNpc[id])
		{
			if (item.npcid != id)
			{
				continue;
			}
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_KILLREDNPC;
			string str = Stringlang.GetStr(item.expstrid);
			if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
			{
				string mapName = item.mapName;
				string[] array = new string[item.rewardItems.Count];
				for (int i = 0; i < item.rewardItems.Count; i++)
				{
					array[i] = ItemPrototype.GetNameStr(item.rewardItems[i]);
				}
				experience.paramStr = string.Format(str, mapName, string.Join(",", array));
				if (item.rewardItemsFuYuan.Count > 0)
				{
					string[] array2 = new string[item.rewardItemsFuYuan.Count];
					for (int j = 0; j < item.rewardItemsFuYuan.Count; j++)
					{
						array2[j] = ItemPrototype.GetNameStr(item.rewardItemsFuYuan[j]);
					}
					experience.paramStr += string.Join(",", array2);
				}
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindJingLiMax(long id, List<Experience> npcExperienceList)
	{
		foreach (JingLiMax item in m_JingLiMax[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_JINGLIMAX;
				experience.paramStr = LocalString.limitexperience;
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindShengHuoJiNeng(long id, List<Experience> npcExperienceList)
	{
	}

	private void FindYueDuShuJi(long id, List<Experience> npcExperienceList)
	{
		foreach (YueDuShuJi item in m_YueDuShuJi[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_YUEDUSHUJI;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string nameStr = ItemPrototype.GetNameStr(item.itemid);
					string arg = LocalStringArray.m_AttrName[(int)item.type];
					string arg2 = item.value.ToString();
					experience.paramStr = string.Format(str, nameStr, arg, arg2);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindHelpNpcFindItem(long id, List<Experience> npcExperienceList)
	{
		foreach (HelpNpcFindItem item in m_HelpNpcFindItem[id])
		{
			if (item.npcid != id)
			{
				continue;
			}
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_HELPNPCFINDITEM;
			string str = Stringlang.GetStr(item.expstrid);
			if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
			{
				string npcName = item.npcName;
				string[] array = new string[item.rewardItems.Count];
				for (int i = 0; i < item.rewardItems.Count; i++)
				{
					array[i] = ItemPrototype.GetNameStr(item.rewardItems[i]);
				}
				experience.paramStr = string.Format(str, npcName, string.Join(",", array));
				if (item.rewardItemsFuYuan.Count > 0)
				{
					string[] array2 = new string[item.rewardItemsFuYuan.Count];
					for (int j = 0; j < item.rewardItemsFuYuan.Count; j++)
					{
						array2[j] = ItemPrototype.GetNameStr(item.rewardItemsFuYuan[j]);
					}
					experience.paramStr += string.Join(",", array2);
				}
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindPingJingTuPo(long id, List<Experience> npcExperienceList)
	{
		foreach (PingJingTuPo item in m_PingJingTuPo[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_PINGJINGTUPO;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string text = "";
					text = ((!item.isSelf) ? WorldManager.Instance.m_PlayerEntity.GetNpcName() : LocalString.self);
					string arg = LocalStringArray.m_AttrName[(int)item.type];
					experience.paramStr = string.Format(str, text, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindGrowQieCuo(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowQieCuo item in m_GrowQieCuo[id])
		{
			if (item.loser != id && item.winner != id)
			{
				continue;
			}
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GROWQIECUO;
			string str = Stringlang.GetStr(item.expstrid);
			if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
			{
				string arg = ((item.winner == id) ? (WorldManager.Instance.GetEntity(item.loser, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.winner, mbFromUI: true) as NpcEntity).GetNpcName());
				string arg2 = ((item.winner == id) ? LocalString.overcome : LocalString.beat);
				string[] array = new string[item.rewardItems.Count];
				for (int i = 0; i < item.rewardItems.Count; i++)
				{
					array[i] = ItemPrototype.GetNameStr(item.rewardItems[i]);
				}
				experience.paramStr = string.Format(str, arg, arg2, string.Join(",", array));
				if (item.rewardItemsFuYuan.Count > 0)
				{
					string[] array2 = new string[item.rewardItemsFuYuan.Count];
					for (int j = 0; j < item.rewardItemsFuYuan.Count; j++)
					{
						array2[j] = ItemPrototype.GetNameStr(item.rewardItemsFuYuan[j]);
					}
					experience.paramStr += string.Join(",", array2);
				}
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowJueDou(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowJueDou item in m_GrowJueDou[id])
		{
			if (item.winner != id)
			{
				continue;
			}
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_ZHANDOU;
			experience.relationType = RELATION_TYPE.RT_ENEMY;
			string str = Stringlang.GetStr(item.expstrid);
			if (Tools.IsStrAvailable(str))
			{
				string arg = ((item.winner == id) ? item.loser : (WorldManager.Instance.GetEntity(item.winner, mbFromUI: true) as NpcEntity).GetNpcName());
				string arg2 = ((item.winner == id) ? LocalString.overcome : LocalString.beat);
				string[] array = new string[item.rewardItems.Count];
				for (int i = 0; i < item.rewardItems.Count; i++)
				{
					array[i] = ItemPrototype.GetNameStr(item.rewardItems[i]);
				}
				experience.paramStr = string.Format(str, arg, arg2, string.Join(",", array));
				if (item.rewardItemsFuYuan.Count > 0)
				{
					string[] array2 = new string[item.rewardItemsFuYuan.Count];
					for (int j = 0; j < item.rewardItemsFuYuan.Count; j++)
					{
						array2[j] = ItemPrototype.GetNameStr(item.rewardItemsFuYuan[j]);
					}
					experience.paramStr += string.Join(",", array2);
				}
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindJingJiePingJingTuPo(long id, List<Experience> npcExperienceList)
	{
		foreach (JingJiePingJingTuPo item in m_JingJiePingJingTuPo[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_JINGJIEPINGJINGTUPO;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string text = "";
					text = ((!item.isSelf) ? WorldManager.Instance.m_PlayerEntity.GetNpcName() : LocalString.self);
					experience.paramStr = string.Format(str, text);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindUpSkill(long id, List<Experience> npcExperienceList)
	{
		foreach (UpSpell item in m_UpSpell[id])
		{
			if (item.npcid == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				switch (item.type)
				{
				case 1:
					experience.experienceType = EXPERIENCE_TYPE.ET_UPSPELL;
					break;
				case 2:
					experience.experienceType = EXPERIENCE_TYPE.ET_GETSPELL;
					break;
				}
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string text = "";
					text = SpellPrototype.GetNameStr(item.spellid);
					experience.paramStr = string.Format(str, text);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindCancelJieYuan(long id, List<Experience> npcExperienceList)
	{
		foreach (CancelJieYuan item in m_CancelJieYuan[id])
		{
			if (item.id1 == id || item.id2 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_CANCELJIEYUAN;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id1 == id) ? (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindCancelShiTu(long id, List<Experience> npcExperienceList)
	{
		foreach (CancelShiFu item in m_CancelShiFu[id])
		{
			if (item.id1 == id || item.id2 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_CANCELSHIFU;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id1 == id) ? (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindCancelJieChou(long id, List<Experience> npcExperienceList)
	{
		foreach (CancelChouRen item in m_CancelChouRen[id])
		{
			if (item.id1 == id || item.id2 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_CANCELCHOUREN;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id1 == id) ? (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindJieChou(long id, List<Experience> npcExperienceList)
	{
		foreach (JieChou item in m_JieChou[id])
		{
			if (item.id1 == id || item.id2 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_JIECHOU;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id1 == id) ? (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindFriend(long id, List<Experience> npcExperienceList)
	{
		foreach (Friend item in m_Friend[id])
		{
			if (item.id1 == id || item.id2 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_FRIEND;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id1 == id) ? (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindQieCuo(long id, List<Experience> npcExperienceList)
	{
		foreach (QieCuo item in m_QieCuo[id])
		{
			if (item.loser == id || item.winner == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_QIECUO;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.winner == id) ? (WorldManager.Instance.GetEntity(item.loser, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.winner, mbFromUI: true) as NpcEntity).GetNpcName());
					string arg2 = ((item.winner == id) ? LocalString.overcome : LocalString.beat);
					experience.paramStr = string.Format(str, arg, arg2);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
		}
	}

	private void FindShiTu(long id, List<Experience> npcExperienceList)
	{
		foreach (ShiTu item in m_ShiTu[id])
		{
			if (item.Shifu == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_SHOUTU;
				experience.relationType = RELATION_TYPE.RT_SHIFU;
				experience.param0 = item.Tudi;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.Tudi == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.Tudi, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
			else if (item.Tudi == id)
			{
				Experience experience2 = new Experience();
				experience2.time = item.time;
				experience2.experienceType = EXPERIENCE_TYPE.ET_BAISHI;
				experience2.relationType = RELATION_TYPE.RT_TUDI;
				experience2.param0 = item.Shifu;
				string str2 = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str2) && !str2.Equals("0"))
				{
					string arg = ((item.Shifu == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.Shifu, mbFromUI: true) as NpcEntity).GetNpcName());
					experience2.paramStr = string.Format(str2, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience2);
			}
		}
	}

	private void FindJieYuan(long id, List<Experience> npcExperienceList)
	{
		foreach (JieYuan item in m_JieYuan[id])
		{
			if (item.id1 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.RT_JIEYUAN;
				experience.relationType = RELATION_TYPE.RT_MATE;
				experience.param0 = item.id2;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id2 == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
			else if (item.id2 == id)
			{
				Experience experience2 = new Experience();
				experience2.time = item.time;
				experience2.experienceType = EXPERIENCE_TYPE.RT_JIEYUAN;
				experience2.relationType = RELATION_TYPE.RT_MATE;
				experience2.param0 = item.id1;
				string str2 = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str2) && !str2.Equals("0"))
				{
					string arg = ((item.id1 == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience2.paramStr = string.Format(str2, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience2);
			}
		}
	}

	private void FindJieYi(long id, List<Experience> npcExperienceList)
	{
		foreach (JieYi item in m_JieYi[id])
		{
			if (item.id1 == id)
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.RT_JIEYI;
				experience.relationType = RELATION_TYPE.RT_BROTHER;
				experience.param0 = item.id2;
				string str = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
				{
					string arg = ((item.id2 == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.id2, mbFromUI: true) as NpcEntity).GetNpcName());
					experience.paramStr = string.Format(str, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
			else if (item.id2 == id)
			{
				Experience experience2 = new Experience();
				experience2.time = item.time;
				experience2.experienceType = EXPERIENCE_TYPE.RT_JIEYI;
				experience2.relationType = RELATION_TYPE.RT_BROTHER;
				experience2.param0 = item.id1;
				string str2 = Stringlang.GetStr(item.expstrid);
				if (!string.IsNullOrEmpty(str2) && !str2.Equals("0"))
				{
					string arg = ((item.id1 == WorldManager.Instance.m_PlayerEntity.guid) ? WorldManager.Instance.m_PlayerEntity.m_name : (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName());
					experience2.paramStr = string.Format(str2, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience2);
			}
		}
	}

	private void FindSongLi(long id, List<Experience> npcExperienceList)
	{
		foreach (Songli item in m_Songli[id])
		{
			if (WorldManager.Instance.IsPlayer(id))
			{
				Experience experience = new Experience();
				experience.time = item.time;
				experience.experienceType = EXPERIENCE_TYPE.ET_ZENGLI;
				experience.relationType = RELATION_TYPE.RT_FRIEND;
				experience.param0 = item.id1;
				item.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_ZENGLI);
				string str = Stringlang.GetStr(item.expstrid);
				if (Tools.IsStrAvailable(str))
				{
					string npcName = (WorldManager.Instance.GetEntity(item.id1, mbFromUI: true) as NpcEntity).GetNpcName();
					string nameStr = ItemPrototype.GetNameStr(item.id2);
					experience.paramStr = string.Format(str, nameStr, npcName);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience);
			}
			else if (item.id1 == id)
			{
				Experience experience2 = new Experience();
				experience2.time = item.time;
				experience2.experienceType = EXPERIENCE_TYPE.ET_HUODEWUPIN;
				experience2.relationType = RELATION_TYPE.RT_FRIEND;
				experience2.param0 = item.id1;
				item.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_HUODEWUPIN);
				string str2 = Stringlang.GetStr(item.expstrid);
				if (Tools.IsStrAvailable(str2))
				{
					string arg = WorldManager.Instance.m_PlayerEntity.m_name;
					string nameStr2 = ItemPrototype.GetNameStr(item.id2);
					experience2.paramStr = string.Format(str2, nameStr2, arg);
				}
				else
				{
					DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
				}
				npcExperienceList.Add(experience2);
			}
		}
	}

	private void FindJueDou(long id, List<Experience> npcExperienceList)
	{
		foreach (JueDou item in m_JueDou[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_ZHANDOU;
			experience.relationType = RELATION_TYPE.RT_ENEMY;
			string str = Stringlang.GetStr(item.expstrid);
			if (Tools.IsStrAvailable(str))
			{
				string arg = ((item.winner == id) ? (WorldManager.Instance.GetEntity(item.loser, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.winner, mbFromUI: true) as NpcEntity).GetNpcName());
				string arg2 = ((item.winner == id) ? LocalString.overcome : LocalString.beat);
				experience.paramStr = string.Format(str, arg, arg2);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowFish(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowFish item in m_GrowFish[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GrowFish;
			string str = Stringlang.GetStr(item.expstrid);
			string arg = "<color=#2EDFA3>" + (WorldManager.Instance.GetEntity(item.fishPointguid, mbFromUI: true) as NpcEntity).GetNpcName() + "</color>";
			string nameStr = ItemPrototype.GetNameStr(item.fishid);
			if (Tools.IsStrAvailable(str))
			{
				experience.paramStr = string.Format(str, arg, nameStr);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowBianLun(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowBianLun item in m_GrowBianLun[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GrowBianLun;
			string str = Stringlang.GetStr(item.expstrid);
			string text = ((item.winner == id) ? (WorldManager.Instance.GetEntity(item.loser, mbFromUI: true) as NpcEntity).GetNpcName() : (WorldManager.Instance.GetEntity(item.winner, mbFromUI: true) as NpcEntity).GetNpcName());
			text = "<color=#2EDFA3>" + text + "</color>";
			string arg = ((item.winner == id) ? LocalString.better : LocalString.worse);
			if (Tools.IsStrAvailable(str))
			{
				experience.paramStr = string.Format(str, text, arg);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowItemHuoDe(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowItemHuoDe item in m_GrowItemHuoDe[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GrowItemHuoDE;
			string str = Stringlang.GetStr(item.expstrid);
			string arg = "<color=#2EDFA3>" + (WorldManager.Instance.GetEntity(item.npcid2, mbFromUI: true) as NpcEntity).GetNpcName() + "</color>";
			string nameStr = ItemPrototype.GetNameStr(item.itemid);
			if (Tools.IsStrAvailable(str))
			{
				experience.paramStr = string.Format(str, arg, nameStr);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowItemShiQu(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowItemShiQu item in m_GrowItemShiQu[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GrowItemShiQu;
			string str = Stringlang.GetStr(item.expstrid);
			string nameStr = ItemPrototype.GetNameStr(item.itemid);
			if (Tools.IsStrAvailable(str))
			{
				experience.paramStr = string.Format(str, nameStr);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	private void FindGrowBuyItem(long id, List<Experience> npcExperienceList)
	{
		foreach (GrowBuyItem item in m_GrowBuyItem[id])
		{
			Experience experience = new Experience();
			experience.time = item.time;
			experience.experienceType = EXPERIENCE_TYPE.ET_GrowBuyItem;
			string str = Stringlang.GetStr(item.expstrid);
			string arg = "<color=#2EDFA3>" + (WorldManager.Instance.GetEntity(item.shopid, mbFromUI: true) as NpcEntity).GetNpcName() + "</color>";
			string nameStr = ItemPrototype.GetNameStr(item.itemid);
			if (Tools.IsStrAvailable(str))
			{
				experience.paramStr = string.Format(str, arg, nameStr);
			}
			else
			{
				DebugManager.ExDebugLogError($"Stringlang不存在id为{item.expstrid}的数据");
			}
			npcExperienceList.Add(experience);
		}
	}

	public List<uint> GetRelationShipByNpcId(long npcId, RELATION_TYPE rtype, int checkhaogan = 0)
	{
		List<uint> list = new List<uint>();
		int keyByNpcid = RelationShip.GetKeyByNpcid(npcId);
		if (RelationShip.mTemplateList.TryGetValue(keyByNpcid, out var value))
		{
			string[] array = value.rela[(int)rtype].Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (!array2[0].Equals("0") && !array2[0].Equals("Null") && uint.TryParse(array2[0], out var result))
				{
					list.Add(result);
				}
			}
			if (rtype == RELATION_TYPE.RT_ENEMY)
			{
				for (int j = 0; j < list.Count; j++)
				{
					AddJieChou(npcId, (int)list[j]);
				}
			}
		}
		bool flag = false;
		bool flag2 = false;
		Dictionary<long, int> value2;
		switch (rtype)
		{
		case RELATION_TYPE.RT_FRIEND:
			if (!m_Haogan.TryGetValue(npcId, out value2))
			{
				break;
			}
			foreach (KeyValuePair<long, int> item in value2)
			{
				if (item.Value >= FRIEND_HAOGAN_VALUE)
				{
					list.Add((uint)item.Key);
				}
			}
			break;
		case RELATION_TYPE.RT_ENEMY:
			if (!m_Haogan.TryGetValue(npcId, out value2))
			{
				break;
			}
			foreach (KeyValuePair<long, int> item2 in value2)
			{
				int num = 0;
				if (item2.Key == WorldManager.Instance.m_PlayerEntity.guid && WorldManager.Instance.m_PlayerEntity.m_Enemy.Contains(npcId))
				{
					num = 40;
				}
				if (item2.Value <= ENEMY_HAOGAN_VALUE + num)
				{
					list.Add((uint)item2.Key);
				}
			}
			break;
		case RELATION_TYPE.RT_SHIFU:
			if (!m_ShiTu.ContainsKey(npcId))
			{
				break;
			}
			foreach (ShiTu item3 in m_ShiTu[npcId])
			{
				if (item3.Tudi == npcId && item3.now)
				{
					list.Add((uint)item3.Shifu);
					flag = true;
				}
			}
			break;
		case RELATION_TYPE.RT_TUDI:
			if (!m_ShiTu.ContainsKey(npcId))
			{
				break;
			}
			foreach (ShiTu item4 in m_ShiTu[npcId])
			{
				if (item4.Shifu == npcId && item4.now)
				{
					list.Add((uint)item4.Tudi);
				}
			}
			break;
		case RELATION_TYPE.RT_MATE:
			if (m_JieYuan.ContainsKey(npcId) && m_JieYuan[npcId][m_JieYuan[npcId].Count - 1].now)
			{
				JieYuan jieYuan = m_JieYuan[npcId][m_JieYuan[npcId].Count - 1];
				if (jieYuan.id1 == npcId && jieYuan.now)
				{
					list.Add((uint)jieYuan.id2);
					flag2 = true;
				}
				else if (jieYuan.id2 == npcId && jieYuan.now)
				{
					list.Add((uint)jieYuan.id1);
					flag2 = true;
				}
			}
			break;
		case RELATION_TYPE.RT_BROTHER:
			if (!m_JieYi.ContainsKey(npcId))
			{
				break;
			}
			foreach (JieYi item5 in m_JieYi[npcId])
			{
				if (item5.id1 == npcId)
				{
					list.Add((uint)item5.id2);
				}
				else if (item5.id2 == npcId)
				{
					list.Add((uint)item5.id1);
				}
			}
			break;
		case RELATION_TYPE.RT_AiMei:
			if (!m_AiMeiDir.ContainsKey(npcId))
			{
				break;
			}
			foreach (long item6 in m_AiMeiDir[npcId])
			{
				list.Add((uint)item6);
			}
			break;
		case RELATION_TYPE.RT_MATENEW:
			if (!m_MateNewDir.ContainsKey(npcId))
			{
				break;
			}
			foreach (long item7 in m_MateNewDir[npcId])
			{
				list.Add((uint)item7);
			}
			break;
		}
		if (WorldManager.Instance.GetEntity(npcId, mbFromUI: true) is NpcEntity npcEntity && npcEntity.IsRandomNpc() && m_RandomRelationShip.ContainsKey(npcId) && m_RandomRelationShip[npcId].m_Rela.ContainsKey((int)rtype))
		{
			switch (rtype)
			{
			case RELATION_TYPE.RT_SHIFU:
				if (!flag)
				{
					list.Add(0u);
				}
				break;
			case RELATION_TYPE.RT_MATE:
				if (!flag2)
				{
					list.Add(0u);
				}
				break;
			default:
				list.Add(0u);
				break;
			}
		}
		return list;
	}

	public List<long> GetPositiveOrNegativeRealRelation(long guid, bool positive, bool dead = false, bool mbForRevenge = false)
	{
		List<long> list = new List<long>();
		for (RELATION_TYPE rELATION_TYPE = RELATION_TYPE.RT_FATHER; rELATION_TYPE < RELATION_TYPE.RT_COUNT; rELATION_TYPE++)
		{
			if ((positive && rELATION_TYPE == RELATION_TYPE.RT_ENEMY) || (!positive && rELATION_TYPE != RELATION_TYPE.RT_ENEMY))
			{
				continue;
			}
			List<uint> relationShipByNpcId = GetRelationShipByNpcId(guid, rELATION_TYPE);
			for (int i = 0; i < relationShipByNpcId.Count; i++)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity((int)relationShipByNpcId[i]) as NpcEntity;
				if (npcEntity != null && mbForRevenge && Instance.GetHaoganValue(npcEntity.guid, WorldManager.Instance.m_PlayerEntity.guid) >= 0)
				{
					continue;
				}
				if (dead)
				{
					if (npcEntity != null && npcEntity.IsDead())
					{
						list.Add((int)relationShipByNpcId[i]);
					}
				}
				else if (npcEntity != null && !npcEntity.IsDead())
				{
					list.Add((int)relationShipByNpcId[i]);
				}
			}
		}
		return list;
	}

	public List<long> GetJailNpcRelation(long guid)
	{
		List<long> list = new List<long>();
		for (RELATION_TYPE rELATION_TYPE = RELATION_TYPE.RT_FATHER; rELATION_TYPE < RELATION_TYPE.RT_COUNT; rELATION_TYPE++)
		{
			if (rELATION_TYPE == RELATION_TYPE.RT_ENEMY)
			{
				continue;
			}
			List<uint> relationShipByNpcId = GetRelationShipByNpcId(guid, rELATION_TYPE);
			for (int i = 0; i < relationShipByNpcId.Count; i++)
			{
				if (WorldManager.Instance.GetEntity((int)relationShipByNpcId[i]) is NpcEntity npcEntity && !npcEntity.IsDead())
				{
					list.Add((int)relationShipByNpcId[i]);
				}
			}
		}
		return list;
	}

	public void AddShiTu(long shifuId, long tudiId, bool isBefore = false)
	{
		ShiTu shiTu = null;
		RemoveShiTu(shifuId, tudiId);
		shiTu = new ShiTu();
		shiTu.time = AppGame.Instance.GetMainQuestTime() + (double)(isBefore ? UnityEngine.Random.Range(720, 21600) : 0);
		shiTu.Shifu = shifuId;
		shiTu.Tudi = tudiId;
		shiTu.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_BAISHI);
		shiTu.now = true;
		if (!m_ShiTu.ContainsKey(shifuId))
		{
			m_ShiTu.Add(shifuId, new List<ShiTu>());
		}
		m_ShiTu[shifuId].Add(shiTu);
		if (!m_ShiTu.ContainsKey(tudiId))
		{
			m_ShiTu.Add(tudiId, new List<ShiTu>());
		}
		m_ShiTu[tudiId].Add(shiTu);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(shifuId) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(tudiId) as NpcEntity;
		if (npcEntity != null && npcEntity.IsRandomNpc() && npcEntity2 != null && npcEntity2.IsRandomNpc())
		{
			npcEntity.m_haveShiTu = true;
			npcEntity2.m_haveShiTu = true;
		}
		CheckShowTip(shifuId, tudiId, EXPERIENCE_TYPE.ET_BAISHI, shiTu.expstrid);
	}

	public void RemoveShiTu(long shifuId, long tudiId)
	{
		if (m_ShiTu.ContainsKey(shifuId))
		{
			for (int i = 0; i < m_ShiTu[shifuId].Count; i++)
			{
				m_ShiTu[shifuId][i].now = false;
			}
		}
		if (m_ShiTu.ContainsKey(tudiId))
		{
			for (int j = 0; j < m_ShiTu[tudiId].Count; j++)
			{
				m_ShiTu[tudiId][j].now = false;
			}
		}
		if (!m_ShiTu.ContainsKey(shifuId))
		{
			return;
		}
		ShiTu shiTu = m_ShiTu[shifuId].Find((ShiTu value) => value.Tudi == tudiId && value.now);
		if (shiTu != null && shiTu.Shifu != shifuId)
		{
			shiTu.now = false;
			if (WorldManager.Instance.GetEntity(shiTu.Tudi) != null && WorldManager.Instance.GetEntity(shiTu.Shifu) != null)
			{
				AddCancelShiFu(shiTu.Tudi, shiTu.Shifu);
			}
		}
	}

	public void AddAiMei(long _guid, long _npcid)
	{
		if (!m_AiMeiDir.ContainsKey(_guid))
		{
			m_AiMeiDir.Add(_guid, new List<long>());
		}
		m_AiMeiDir[_guid].Add(_npcid);
	}

	public void LeaveAiMei(int _guid, int _npcid)
	{
		if (m_AiMeiDir.TryGetValue(_guid, out var value))
		{
			value.Remove(_npcid);
		}
	}

	public void AddMate(long _guid, long _npcid)
	{
		if (!m_MateNewDir.ContainsKey(_guid))
		{
			m_MateNewDir.Add(_guid, new List<long>());
		}
		if (!m_MateNewDir[_guid].Contains(_npcid))
		{
			m_MateNewDir[_guid].Add(_npcid);
		}
		if (!m_MateNewDir.ContainsKey(_npcid))
		{
			m_MateNewDir.Add(_npcid, new List<long>());
		}
		if (!m_MateNewDir[_npcid].Contains(_guid))
		{
			m_MateNewDir[_npcid].Add(_guid);
		}
	}

	public void LeaveMate(int _guid, int _npcid)
	{
		if (m_MateNewDir.TryGetValue(_guid, out var value))
		{
			value.Remove(_npcid);
		}
	}

	public void AddJieYuan(long id1, long id2, bool isBefore = false, bool cancel = true)
	{
		float num = (isBefore ? UnityEngine.Random.Range(720, 21600) : 0);
		JieYuan jieYuan;
		if (m_JieYuan.ContainsKey(id2))
		{
			jieYuan = m_JieYuan[id2].Find((JieYuan value) => value.now);
			if (jieYuan != null && cancel)
			{
				jieYuan.now = false;
				if (WorldManager.Instance.GetEntity(jieYuan.id1) != null && WorldManager.Instance.GetEntity(jieYuan.id2) != null)
				{
					CancelJieYuan cancelJieYuan = AddCancelJieYuan(jieYuan.id1, jieYuan.id2);
					if (isBefore)
					{
						cancelJieYuan.time += num - 1f;
					}
				}
			}
		}
		jieYuan = new JieYuan();
		jieYuan.time = AppGame.Instance.GetMainQuestTime() + (double)num;
		jieYuan.id1 = id1;
		jieYuan.id2 = id2;
		jieYuan.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.RT_JIEYUAN);
		jieYuan.now = true;
		if (!m_JieYuan.ContainsKey(id1))
		{
			m_JieYuan.Add(id1, new List<JieYuan>());
		}
		m_JieYuan[id1].Add(jieYuan);
		if (!m_JieYuan.ContainsKey(id2))
		{
			m_JieYuan.Add(id2, new List<JieYuan>());
		}
		m_JieYuan[id2].Add(jieYuan);
		(WorldManager.Instance.GetEntity(id1) as NpcEntity).m_haveMale = true;
		if (WorldManager.Instance.GetEntity(id2) is NpcEntity npcEntity)
		{
			npcEntity.m_haveMale = true;
		}
		CheckShowTip(id1, id2, EXPERIENCE_TYPE.RT_JIEYUAN, jieYuan.expstrid);
	}

	public void AddJieYi(long id1, long id2)
	{
		JieYi jieYi;
		if (m_JieYi.ContainsKey(id1))
		{
			jieYi = m_JieYi[id1].Find((JieYi value) => value.id2 == id2);
			if (jieYi != null)
			{
				return;
			}
		}
		jieYi = new JieYi();
		jieYi.time = AppGame.Instance.GetMainQuestTime();
		jieYi.id1 = id1;
		jieYi.id2 = id2;
		jieYi.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.RT_JIEYI);
		if (!m_JieYi.ContainsKey(id1))
		{
			m_JieYi.Add(id1, new List<JieYi>());
		}
		m_JieYi[id1].Add(jieYi);
		if (!m_JieYi.ContainsKey(id2))
		{
			m_JieYi.Add(id2, new List<JieYi>());
		}
		m_JieYi[id2].Add(jieYi);
		CheckShowTip(id1, id2, EXPERIENCE_TYPE.RT_JIEYI, jieYi.expstrid);
	}

	public void AddSongli(long id1, long id2)
	{
		Songli songli = new Songli();
		songli.time = AppGame.Instance.GetMainQuestTime();
		songli.id1 = id1;
		songli.id2 = id2;
		if (!m_Songli.ContainsKey(id1))
		{
			m_Songli.Add(id1, new List<Songli>());
		}
		m_Songli[id1].Add(songli);
		if (!m_Songli.ContainsKey(id2))
		{
			m_Songli.Add(id2, new List<Songli>());
		}
		m_Songli[id2].Add(songli);
	}

	public void AddJueDou(long winner, long loser)
	{
		JueDou jueDou = new JueDou();
		jueDou.time = AppGame.Instance.GetMainQuestTime();
		jueDou.winner = winner;
		jueDou.loser = loser;
		jueDou.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_ZHANDOU);
		if (!m_JueDou.ContainsKey(winner))
		{
			m_JueDou.Add(winner, new List<JueDou>());
		}
		m_JueDou[winner].Add(jueDou);
		if (!m_JueDou.ContainsKey(loser))
		{
			m_JueDou.Add(loser, new List<JueDou>());
		}
		m_JueDou[loser].Add(jueDou);
	}

	public void AddQieCuo(long winner, long loser)
	{
		QieCuo qieCuo = new QieCuo();
		qieCuo.time = AppGame.Instance.GetMainQuestTime();
		qieCuo.winner = winner;
		qieCuo.loser = loser;
		qieCuo.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_QIECUO);
		List<QieCuo> value = null;
		if (!m_QieCuo.TryGetValue(winner, out value))
		{
			value = new List<QieCuo>();
			m_QieCuo.Add(winner, value);
		}
		value.Add(qieCuo);
		List<QieCuo> value2 = null;
		if (!m_QieCuo.TryGetValue(loser, out value2))
		{
			value2 = new List<QieCuo>();
			m_QieCuo.Add(loser, value2);
		}
		value2.Add(qieCuo);
		if (value.Count > 60)
		{
			value.RemoveRange(0, value.Count - 60);
		}
		if (value2.Count > 60)
		{
			value2.RemoveRange(0, value2.Count - 60);
		}
	}

	public void AddGrowJueDou(long winner, string loser, List<long> rewardItems, List<long> rewardItemsFuYuan)
	{
		GrowJueDou growJueDou = new GrowJueDou();
		growJueDou.time = AppGame.Instance.GetMainQuestTime();
		growJueDou.winner = winner;
		growJueDou.loser = loser;
		growJueDou.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GROWJUEDOU);
		growJueDou.rewardItems = rewardItems;
		growJueDou.rewardItemsFuYuan = rewardItemsFuYuan;
		if (!m_GrowJueDou.ContainsKey(winner))
		{
			m_GrowJueDou.Add(winner, new List<GrowJueDou>());
		}
		m_GrowJueDou[winner].Add(growJueDou);
	}

	public void AddGrowQieCuo(long winner, long loser, List<long> rewardItems, List<long> rewardItemsFuYuan)
	{
		GrowQieCuo growQieCuo = new GrowQieCuo();
		growQieCuo.time = AppGame.Instance.GetMainQuestTime();
		growQieCuo.winner = winner;
		growQieCuo.loser = loser;
		growQieCuo.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GROWQIECUO);
		growQieCuo.rewardItems = rewardItems;
		growQieCuo.rewardItemsFuYuan = rewardItemsFuYuan;
		if (!m_GrowQieCuo.ContainsKey(winner))
		{
			m_GrowQieCuo.Add(winner, new List<GrowQieCuo>());
		}
		m_GrowQieCuo[winner].Add(growQieCuo);
		if (!m_GrowQieCuo.ContainsKey(loser))
		{
			m_GrowQieCuo.Add(loser, new List<GrowQieCuo>());
		}
		m_GrowQieCuo[loser].Add(growQieCuo);
	}

	public void AddGrowFish(long guid, long fishPointguid, long fishID)
	{
		GrowFish growFish = new GrowFish();
		growFish.time = AppGame.Instance.GetMainQuestTime();
		growFish.npcid = guid;
		growFish.fishPointguid = fishPointguid;
		growFish.fishid = fishID;
		growFish.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GrowFish);
		if (!m_GrowFish.ContainsKey(guid))
		{
			m_GrowFish.Add(guid, new List<GrowFish>());
		}
		m_GrowFish[guid].Add(growFish);
	}

	public void AddGrowItemShiQu(long guid, long itemid)
	{
		GrowItemShiQu growItemShiQu = new GrowItemShiQu();
		growItemShiQu.time = AppGame.Instance.GetMainQuestTime();
		growItemShiQu.npcid = guid;
		growItemShiQu.itemid = itemid;
		growItemShiQu.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GrowItemShiQu);
		if (!m_GrowItemShiQu.ContainsKey(guid))
		{
			m_GrowItemShiQu.Add(guid, new List<GrowItemShiQu>());
		}
		m_GrowItemShiQu[guid].Add(growItemShiQu);
	}

	public void AddGrowBianLun(long guid, long guid2, List<long> rewardItems, List<long> rewardItemsFuYuan)
	{
		GrowBianLun growBianLun = new GrowBianLun();
		growBianLun.time = AppGame.Instance.GetMainQuestTime();
		growBianLun.winner = guid;
		growBianLun.loser = guid2;
		growBianLun.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GrowBianLun);
		growBianLun.rewardItems = rewardItems;
		growBianLun.rewardItemsFuYuan = rewardItemsFuYuan;
		if (!m_GrowBianLun.ContainsKey(guid))
		{
			m_GrowBianLun.Add(guid, new List<GrowBianLun>());
		}
		m_GrowBianLun[guid].Add(growBianLun);
		if (!m_GrowBianLun.ContainsKey(guid2))
		{
			m_GrowBianLun.Add(guid2, new List<GrowBianLun>());
		}
		m_GrowBianLun[guid2].Add(growBianLun);
	}

	public void AddGrowBuyItem(long guid, long shopguid, long itemid)
	{
		GrowBuyItem growBuyItem = new GrowBuyItem();
		growBuyItem.time = AppGame.Instance.GetMainQuestTime();
		growBuyItem.npcid = guid;
		growBuyItem.itemid = itemid;
		growBuyItem.shopid = shopguid;
		growBuyItem.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GrowBuyItem);
		if (!m_GrowBuyItem.ContainsKey(guid))
		{
			m_GrowBuyItem.Add(guid, new List<GrowBuyItem>());
		}
		m_GrowBuyItem[guid].Add(growBuyItem);
	}

	public void AddGrowItemHuoDe(long guid, long guid2, long itemid)
	{
		GrowItemHuoDe growItemHuoDe = new GrowItemHuoDe();
		growItemHuoDe.time = AppGame.Instance.GetMainQuestTime();
		growItemHuoDe.npcid = guid;
		growItemHuoDe.npcid2 = guid2;
		growItemHuoDe.itemid = itemid;
		growItemHuoDe.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GrowItemHuoDE);
		if (!m_GrowItemHuoDe.ContainsKey(guid))
		{
			m_GrowItemHuoDe.Add(guid, new List<GrowItemHuoDe>());
		}
		m_GrowItemHuoDe[guid].Add(growItemHuoDe);
	}

	public void AddJieChou(long id1, long id2, bool isBefore = false)
	{
		if (m_JieChou.ContainsKey(id1))
		{
			foreach (JieChou item in m_JieChou[id1])
			{
				if (item.now && item.id2 == id2)
				{
					return;
				}
			}
		}
		JieChou jieChou = new JieChou();
		jieChou.time = AppGame.Instance.GetMainQuestTime() + (double)(isBefore ? UnityEngine.Random.Range(720, 21600) : 0);
		jieChou.id1 = id1;
		jieChou.id2 = id2;
		jieChou.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_JIECHOU);
		jieChou.now = true;
		if (!m_JieChou.ContainsKey(id1))
		{
			m_JieChou.Add(id1, new List<JieChou>());
		}
		m_JieChou[id1].Add(jieChou);
		if (!m_JieChou.ContainsKey(id2))
		{
			m_JieChou.Add(id2, new List<JieChou>());
		}
		m_JieChou[id2].Add(jieChou);
		if (id1 == WorldManager.Instance.m_PlayerEntity.guid)
		{
			WorldManager.Instance.m_PlayerEntity.m_Enemy.Add(id2);
		}
		else if (id2 == WorldManager.Instance.m_PlayerEntity.guid)
		{
			WorldManager.Instance.m_PlayerEntity.m_Enemy.Add(id1);
		}
		CheckShowTip(id1, id2, EXPERIENCE_TYPE.ET_JIECHOU, jieChou.expstrid);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(id1) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(id2) as NpcEntity;
		if (npcEntity != null && npcEntity.IsRandomNpc() && npcEntity2 != null && npcEntity2.IsRandomNpc())
		{
			npcEntity.m_rdmEnemyCount++;
			npcEntity2.m_rdmEnemyCount++;
		}
	}

	private void CheckShowTip(long id1, long id2, EXPERIENCE_TYPE type, int expstrid)
	{
		if (WorldManager.Instance.m_bLoadingScene)
		{
			return;
		}
		long guid;
		if (id1 == WorldManager.Instance.m_PlayerEntity.guid)
		{
			guid = id2;
		}
		else
		{
			if (id2 != WorldManager.Instance.m_PlayerEntity.guid)
			{
				return;
			}
			guid = id1;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		switch (type)
		{
		case EXPERIENCE_TYPE.ET_JIECHOU:
		{
			string str5 = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str5) && !str5.Equals("0"))
			{
				str5 = string.Format(str5, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str5, npcEntity);
			}
			break;
		}
		case EXPERIENCE_TYPE.ET_FRIEND:
		{
			string str3 = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str3) && !str3.Equals("0"))
			{
				str3 = string.Format(str3, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str3, npcEntity);
			}
			break;
		}
		case EXPERIENCE_TYPE.ET_BAISHI:
		{
			string str6 = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str6) && !str6.Equals("0"))
			{
				str6 = string.Format(str6, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str6, npcEntity);
			}
			break;
		}
		case EXPERIENCE_TYPE.ET_SHOUTU:
		{
			string str2 = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str2) && !str2.Equals("0"))
			{
				str2 = string.Format(str2, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str2, npcEntity);
			}
			break;
		}
		case EXPERIENCE_TYPE.RT_JIEYUAN:
		{
			string str4 = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str4) && !str4.Equals("0"))
			{
				str4 = string.Format(str4, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str4, npcEntity);
			}
			break;
		}
		case EXPERIENCE_TYPE.RT_JIEYI:
		{
			string str = Stringlang.GetStr(expstrid);
			if (!string.IsNullOrEmpty(str) && !str.Equals("0"))
			{
				str = string.Format(str, npcEntity.GetNpcName());
				CommonTipView.Instance.ItemUseResultPop_X.ShowPopX(str, npcEntity);
			}
			break;
		}
		}
	}

	public void AddCancelShiFu(long id1, long id2)
	{
		CancelShiFu cancelShiFu = new CancelShiFu();
		cancelShiFu.time = AppGame.Instance.GetMainQuestTime();
		cancelShiFu.id1 = id1;
		cancelShiFu.id2 = id2;
		cancelShiFu.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_CANCELSHIFU);
		if (!m_CancelShiFu.ContainsKey(id1))
		{
			m_CancelShiFu.Add(id1, new List<CancelShiFu>());
		}
		m_CancelShiFu[id1].Add(cancelShiFu);
		if (!m_CancelShiFu.ContainsKey(id2))
		{
			m_CancelShiFu.Add(id2, new List<CancelShiFu>());
		}
		m_CancelShiFu[id2].Add(cancelShiFu);
	}

	public CancelJieYuan AddCancelJieYuan(long id1, long id2)
	{
		CancelJieYuan cancelJieYuan = new CancelJieYuan();
		cancelJieYuan.time = AppGame.Instance.GetMainQuestTime();
		cancelJieYuan.id1 = id1;
		cancelJieYuan.id2 = id2;
		cancelJieYuan.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_CANCELJIEYUAN);
		if (!m_CancelJieYuan.ContainsKey(id1))
		{
			m_CancelJieYuan.Add(id1, new List<CancelJieYuan>());
		}
		m_CancelJieYuan[id1].Add(cancelJieYuan);
		if (!m_CancelJieYuan.ContainsKey(id2))
		{
			m_CancelJieYuan.Add(id2, new List<CancelJieYuan>());
		}
		m_CancelJieYuan[id2].Add(cancelJieYuan);
		if (WorldManager.Instance.GetEntity(id1) is NpcEntity npcEntity)
		{
			npcEntity.m_haveMale = false;
		}
		if (WorldManager.Instance.GetEntity(id2) is NpcEntity npcEntity2)
		{
			npcEntity2.m_haveMale = false;
		}
		return cancelJieYuan;
	}

	public void AddCancelChouRen(long id1, long id2)
	{
		if (m_JieChou.ContainsKey(id1))
		{
			JieChou jieChou = m_JieChou[id1].Find((JieChou value) => value.now && (value.id1 == id2 || value.id2 == id2));
			if (jieChou != null)
			{
				jieChou.now = false;
			}
		}
		CancelChouRen cancelChouRen = new CancelChouRen();
		cancelChouRen.time = AppGame.Instance.GetMainQuestTime();
		cancelChouRen.id1 = id1;
		cancelChouRen.id2 = id2;
		cancelChouRen.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_CANCELCHOUREN);
		if (!m_CancelChouRen.ContainsKey(id1))
		{
			m_CancelChouRen.Add(id1, new List<CancelChouRen>());
		}
		m_CancelChouRen[id1].Add(cancelChouRen);
		if (!m_CancelChouRen.ContainsKey(id2))
		{
			m_CancelChouRen.Add(id2, new List<CancelChouRen>());
		}
		m_CancelChouRen[id2].Add(cancelChouRen);
		if (id1 == WorldManager.Instance.m_PlayerEntity.guid)
		{
			WorldManager.Instance.m_PlayerEntity.m_Enemy.Remove(id2);
		}
		else if (id2 == WorldManager.Instance.m_PlayerEntity.guid)
		{
			WorldManager.Instance.m_PlayerEntity.m_Enemy.Remove(id1);
		}
	}

	public void AddFriend(long id1, long id2, bool isBefore = false)
	{
		Friend friend = new Friend();
		friend.time = AppGame.Instance.GetMainQuestTime() + (double)(isBefore ? UnityEngine.Random.Range(720, 21600) : 0);
		friend.id1 = id1;
		friend.id2 = id2;
		friend.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_FRIEND);
		if (!m_Friend.ContainsKey(id1))
		{
			m_Friend.Add(id1, new List<Friend>());
		}
		m_Friend[id1].Add(friend);
		if (!m_Friend.ContainsKey(id2))
		{
			m_Friend.Add(id2, new List<Friend>());
		}
		m_Friend[id2].Add(friend);
		CheckShowTip(id1, id2, EXPERIENCE_TYPE.ET_FRIEND, friend.expstrid);
		if (id1 == WorldManager.Instance.m_PlayerEntity.guid && !WorldManager.Instance.m_PlayerEntity.m_Friend.Contains(id2))
		{
			WorldManager.Instance.m_PlayerEntity.m_Friend.Add(id2);
		}
		else if (id2 == WorldManager.Instance.m_PlayerEntity.guid && !WorldManager.Instance.m_PlayerEntity.m_Friend.Contains(id1))
		{
			WorldManager.Instance.m_PlayerEntity.m_Friend.Add(id1);
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(id1) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(id2) as NpcEntity;
		if (npcEntity != null && npcEntity.IsRandomNpc() && npcEntity2 != null && npcEntity2.IsRandomNpc())
		{
			npcEntity.m_rdmFriendCount++;
			npcEntity2.m_rdmFriendCount++;
		}
	}

	public void AddCaiJi(long npcId, long itemId, string areaName)
	{
		CaiJi caiJi = new CaiJi();
		caiJi.time = AppGame.Instance.GetMainQuestTime();
		caiJi.npcid = npcId;
		caiJi.itemid = itemId;
		caiJi.mapName = areaName;
		caiJi.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_CAIJI);
		if (!m_CaiJi.ContainsKey(npcId))
		{
			m_CaiJi.Add(npcId, new List<CaiJi>());
		}
		m_CaiJi[npcId].Add(caiJi);
	}

	public void AddKillRedNpc(long npcId, string areaName, List<long> rewardItems, List<long> rewardItemsFuYuan)
	{
		KillRedNpc killRedNpc = new KillRedNpc();
		killRedNpc.time = AppGame.Instance.GetMainQuestTime();
		killRedNpc.npcid = npcId;
		killRedNpc.mapName = areaName;
		killRedNpc.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_KILLREDNPC);
		killRedNpc.rewardItems = rewardItems;
		killRedNpc.rewardItemsFuYuan = rewardItemsFuYuan;
		if (!m_KillRedNpc.ContainsKey(npcId))
		{
			m_KillRedNpc.Add(npcId, new List<KillRedNpc>());
		}
		m_KillRedNpc[npcId].Add(killRedNpc);
	}

	public void AddJingLiMax(long npcid)
	{
		JingLiMax jingLiMax = new JingLiMax();
		jingLiMax.time = AppGame.Instance.GetMainQuestTime();
		jingLiMax.npcid = npcid;
		jingLiMax.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_JINGLIMAX);
		if (!m_JingLiMax.ContainsKey(npcid))
		{
			m_JingLiMax.Add(npcid, new List<JingLiMax>());
		}
		m_JingLiMax[npcid].Add(jingLiMax);
	}

	public void AddGrowAttri(long npcid, Dictionary<int, int> dir)
	{
	}

	public void AddYueDuShuJi(long npcid, long itemId, AttriType attriType, int value)
	{
		YueDuShuJi yueDuShuJi = new YueDuShuJi();
		yueDuShuJi.time = AppGame.Instance.GetMainQuestTime();
		yueDuShuJi.npcid = npcid;
		yueDuShuJi.itemid = itemId;
		yueDuShuJi.type = attriType;
		yueDuShuJi.value = value;
		yueDuShuJi.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_YUEDUSHUJI);
		if (!m_YueDuShuJi.ContainsKey(npcid))
		{
			m_YueDuShuJi.Add(npcid, new List<YueDuShuJi>());
		}
		m_YueDuShuJi[npcid].Add(yueDuShuJi);
	}

	public void AddHelpNpcFindItem(long npcid, string npcname, List<long> rewardItems, List<long> rewardItemsFuYuan)
	{
		HelpNpcFindItem helpNpcFindItem = new HelpNpcFindItem();
		helpNpcFindItem.time = AppGame.Instance.GetMainQuestTime();
		helpNpcFindItem.npcid = npcid;
		helpNpcFindItem.npcName = npcname;
		helpNpcFindItem.rewardItems = rewardItems;
		helpNpcFindItem.rewardItemsFuYuan = rewardItemsFuYuan;
		helpNpcFindItem.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_HELPNPCFINDITEM);
		if (!m_HelpNpcFindItem.ContainsKey(npcid))
		{
			m_HelpNpcFindItem.Add(npcid, new List<HelpNpcFindItem>());
		}
		m_HelpNpcFindItem[npcid].Add(helpNpcFindItem);
	}

	public void AddPingJingTuPo(long npcid, AttriType attriType, bool value)
	{
		PingJingTuPo pingJingTuPo = new PingJingTuPo();
		pingJingTuPo.time = AppGame.Instance.GetMainQuestTime();
		pingJingTuPo.npcid = npcid;
		pingJingTuPo.type = attriType;
		pingJingTuPo.isSelf = value;
		pingJingTuPo.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_PINGJINGTUPO);
		if (!m_PingJingTuPo.ContainsKey(npcid))
		{
			m_PingJingTuPo.Add(npcid, new List<PingJingTuPo>());
		}
		m_PingJingTuPo[npcid].Add(pingJingTuPo);
	}

	public void AddJingJiePingJingTuPo(long npcid, bool isSelf)
	{
		JingJiePingJingTuPo jingJiePingJingTuPo = new JingJiePingJingTuPo();
		jingJiePingJingTuPo.time = AppGame.Instance.GetMainQuestTime();
		jingJiePingJingTuPo.npcid = npcid;
		jingJiePingJingTuPo.isSelf = isSelf;
		jingJiePingJingTuPo.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_JINGJIEPINGJINGTUPO);
		if (!m_JingJiePingJingTuPo.ContainsKey(npcid))
		{
			m_JingJiePingJingTuPo.Add(npcid, new List<JingJiePingJingTuPo>());
		}
		m_JingJiePingJingTuPo[npcid].Add(jingJiePingJingTuPo);
	}

	public void RemoveUpSpellByNpcId(long npcid)
	{
		m_UpSpell.Remove(npcid);
	}

	public void RemoveShengHuoJiNengByNpcId(long npcId)
	{
	}

	public void RemoveNpcData(long npcId)
	{
		RemoveNotExistNpcData(npcId);
	}

	public void RemoveYueDuShuJiByNpcId(int npcid)
	{
		m_YueDuShuJi.Remove(npcid);
	}

	public void AddUpSpell(long npcid, int type, long spellId)
	{
		UpSpell upSpell = new UpSpell();
		upSpell.time = AppGame.Instance.GetMainQuestTime();
		upSpell.npcid = npcid;
		upSpell.type = type;
		upSpell.spellid = spellId;
		switch (type)
		{
		case 1:
			upSpell.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_UPSPELL);
			break;
		case 2:
			upSpell.expstrid = RandomTalk.DrawExpDesID(EXPERIENCE_TYPE.ET_GETSPELL);
			break;
		}
		if (!m_UpSpell.ContainsKey(npcid))
		{
			m_UpSpell.Add(npcid, new List<UpSpell>());
		}
		m_UpSpell[npcid].Add(upSpell);
	}

	public void AddXuanShang(int npcId, int itemId)
	{
	}

	public void InitRandomRealRelationShip(NpcEntity curEntity)
	{
		using (xxx23.Auto())
		{
			if (curEntity == null || !curEntity.IsHumanOrAnimal() || curEntity.IsAnimal() || curEntity.IsHongMingGuai() || curEntity.IsRandomWuGuanNpc())
			{
				return;
			}
			bool flag = curEntity.IsChild();
			bool flag2 = curEntity.IsFemale();
			bool flag3 = curEntity.IsMale();
			if (UnityEngine.Random.Range(0, 10000) > 10000)
			{
				return;
			}
			if (Time.unscaledTime - lastInitRandomRealRelationShipTime > 5f)
			{
				npcMataIdListMaleTemp.Clear();
				npcMataIdListFemaleTemp.Clear();
				npcJingJieDic.Clear();
				npcFriendIdListTemp.Clear();
				npcEnemyIdListTemp.Clear();
				lastInitRandomRealRelationShipTime = Time.unscaledTime;
				foreach (KeyValuePair<long, UnitEntity> item in WorldManager.Instance.GetEntityDir())
				{
					UnitEntity value = item.Value;
					if (value == null || !(value is NpcEntity npcEntity) || (m_InitRandomRealRelationShipCheckBoolDic.TryGetValue(npcEntity.guid, out var value2) && !value2) || npcEntity.IsHongMingGuai() || npcEntity.IsRandomWuGuanNpc())
					{
						continue;
					}
					if ((npcEntity.guid >= 10000000 && npcEntity.guid < 20000000) || npcEntity.guid == curEntity.guid || !npcEntity.IsJiaoHuNpc() || !npcEntity.IsRandomNpc() || npcEntity.IsAnimal())
					{
						m_InitRandomRealRelationShipCheckBoolDic[npcEntity.guid] = false;
						continue;
					}
					m_InitRandomRealRelationShipCheckBoolDic[npcEntity.guid] = true;
					if (!npcEntity.IsChild() && !npcEntity.m_haveMale)
					{
						if (npcEntity.IsMale())
						{
							npcMataIdListMaleTemp.Add(npcEntity.guid);
						}
						else if (npcEntity.IsFemale())
						{
							npcMataIdListFemaleTemp.Add(npcEntity.guid);
						}
					}
					if (!npcEntity.m_haveShiTu)
					{
						if (!npcJingJieDic.ContainsKey(npcEntity.jingjieGangLevel))
						{
							npcJingJieDic[npcEntity.jingjieGangLevel] = new List<long>();
						}
						npcJingJieDic[npcEntity.jingjieGangLevel].Add(npcEntity.guid);
					}
					if (npcEntity.m_rdmFriendCount < m_randomRealRelationFriendCountMax)
					{
						npcFriendIdListTemp.Add(npcEntity.guid);
					}
					if (npcEntity.m_rdmEnemyCount < m_randomRealRelationEnemyCountMax)
					{
						npcEnemyIdListTemp.Add(npcEntity.guid);
					}
				}
			}
			List<long> list = null;
			npcShiFuIdList.Clear();
			npcTuDiIdList.Clear();
			npcFriendIdList.Clear();
			npcEnemyIdList.Clear();
			if (!flag)
			{
				if (flag3)
				{
					list = npcMataIdListFemaleTemp;
				}
				else if (flag2)
				{
					list = npcMataIdListMaleTemp;
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (KeyValuePair<int, List<long>> item2 in npcJingJieDic)
			{
				int key = item2.Key;
				if (curEntity.jingjieGangLevel > key)
				{
					npcTuDiIdList.AddRange(item2.Value);
				}
				else if (curEntity.jingjieGangLevel < key)
				{
					npcShiFuIdList.AddRange(item2.Value);
				}
			}
			npcFriendIdList.AddRange(npcFriendIdListTemp);
			npcEnemyIdList.AddRange(npcEnemyIdListTemp);
			int num = 0;
			long num2 = 0L;
			if (list.Count > 5)
			{
				num = UnityEngine.Random.Range(0, list.Count);
				num2 = list[num];
				AddJieYuan(num2, curEntity.guid, isBefore: true);
				npcShiFuIdList.Remove(num2);
				npcTuDiIdList.Remove(num2);
				npcFriendIdList.Remove(num2);
				npcEnemyIdList.Remove(num2);
			}
			if (npcShiFuIdList.Count > 0)
			{
				num = UnityEngine.Random.Range(0, npcShiFuIdList.Count);
				num2 = npcShiFuIdList[num];
				AddShiTu(num2, curEntity.guid, isBefore: true);
				npcTuDiIdList.Remove(num2);
				npcFriendIdList.Remove(num2);
				npcEnemyIdList.Remove(num2);
			}
			else if (npcTuDiIdList.Count > 0)
			{
				num = UnityEngine.Random.Range(0, npcTuDiIdList.Count);
				num2 = npcTuDiIdList[num];
				AddShiTu(curEntity.guid, num2, isBefore: true);
				npcFriendIdList.Remove(num2);
				npcEnemyIdList.Remove(num2);
			}
			if (npcFriendIdList.Count > 0)
			{
				num = UnityEngine.Random.Range(0, npcFriendIdList.Count);
				num2 = npcFriendIdList[num];
				ModifyHaoganValue(curEntity.guid, num2, FRIEND_HAOGAN_VALUE, modifyDirectly: false, showmsg: true, limitFloor: false, mbCheckTargetEntityDead: false, fromrongmao: false, fromInitRelationShip: true);
				npcEnemyIdList.Remove(num2);
			}
			if (npcEnemyIdList.Count > 0)
			{
				num = UnityEngine.Random.Range(0, npcEnemyIdList.Count);
				num2 = npcEnemyIdList[num];
				ModifyHaoganValue(curEntity.guid, num2, -FRIEND_HAOGAN_VALUE, modifyDirectly: false, showmsg: true, limitFloor: false, mbCheckTargetEntityDead: false, fromrongmao: false, fromInitRelationShip: true);
				npcFriendIdList.Remove(num2);
			}
		}
	}

	public void InitRandomVirtualRelationShip(NpcEntity npcEntity, int firstNameId)
	{
		using (xxx22.Auto())
		{
			if (npcEntity == null || !npcEntity.IsHumanOrAnimal() || npcEntity.IsAnimal() || npcEntity.IsHongMingGuai() || npcEntity.IsRandomWuGuanNpc())
			{
				return;
			}
			RelationRandom relationRandom = new RelationRandom();
			relationRandom.id = npcEntity.guid;
			int num = -1;
			for (int i = 0; i < 13; i++)
			{
				switch ((RELATION_TYPE)i)
				{
				case RELATION_TYPE.RT_SHIFU:
				case RELATION_TYPE.RT_TUDI:
					if (npcEntity.m_haveShiTu)
					{
						continue;
					}
					break;
				case RELATION_TYPE.RT_MATE:
					if (npcEntity.m_haveMale)
					{
						continue;
					}
					break;
				default:
					if (UnityEngine.Random.Range(0, 10000) < 5000)
					{
						continue;
					}
					break;
				case RELATION_TYPE.RT_FATHER:
				case RELATION_TYPE.RT_MOTHER:
					break;
				}
				switch ((RELATION_TYPE)i)
				{
				case RELATION_TYPE.RT_FATHER:
				case RELATION_TYPE.RT_SON:
				case RELATION_TYPE.RT_BROTHER:
					num = RandomName.RandomSecondNameInfoId(NpcProBaseType.NPBT_MALE);
					relationRandom.m_Rela[i] = (uint)((firstNameId << 14) | num | 0xC0000000u);
					break;
				case RELATION_TYPE.RT_DAUGHTER:
				case RELATION_TYPE.RT_SISTER:
					num = RandomName.RandomSecondNameInfoId(NpcProBaseType.NPBT_FEMAL);
					relationRandom.m_Rela[i] = (uint)((firstNameId << 14) | num | 0xC0000000u);
					break;
				default:
					relationRandom.m_Rela[i] = (uint)((UnityEngine.Random.Range(RandomName.xingStart, RandomName.xingEnd + 1) << 14) | UnityEngine.Random.Range(RandomName.mingStart, RandomName.mingEnd + 1) | 0xC0000000u);
					break;
				}
				if (i == 10)
				{
					if (npcEntity.IsMale())
					{
						relationRandom.m_HeadIconId[i] = RandomHeadIcon.GetRandomHeadIconIdByType(11);
					}
					else if (npcEntity.IsFemale())
					{
						relationRandom.m_HeadIconId[i] = RandomHeadIcon.GetRandomHeadIconIdByType(10);
					}
				}
				else
				{
					relationRandom.m_HeadIconId[i] = RandomHeadIcon.GetRandomHeadIconIdByType(i);
				}
				if (relationRandom.m_HeadIconId.ContainsKey(i))
				{
					RandomHeadIcon infoById = RandomHeadIcon.GetInfoById(relationRandom.m_HeadIconId[i]);
					if (infoById != null && infoById.strDesc != null)
					{
						int num2 = UnityEngine.Random.Range(0, infoById.strDesc.Length);
						relationRandom.m_DescId[i] = infoById.strDesc[num2];
					}
				}
				relationRandom.m_dead[i] = UnityEngine.Random.Range(0, 2) > 0;
			}
			if (!m_RandomRelationShip.ContainsKey(npcEntity.guid))
			{
				m_RandomRelationShip.Add(npcEntity.guid, relationRandom);
			}
			else
			{
				m_RandomRelationShip[npcEntity.guid] = relationRandom;
			}
		}
	}

	public string GetRandomRelationShipName(long guid, RELATION_TYPE relationType)
	{
		string result = "";
		if (m_RandomRelationShip.ContainsKey(guid) && m_RandomRelationShip[guid].m_Rela.ContainsKey((int)relationType))
		{
			uint num = m_RandomRelationShip[guid].m_Rela[(int)relationType];
			if (num >> 28 == 12)
			{
				int key = (int)(num & 0x3FFF);
				int key2 = (int)((num >> 14) & 0x3FFF);
				if (RandomName.mTemplateList.ContainsKey(key2) && RandomName.mTemplateList.ContainsKey(key))
				{
					result = Stringlang.GetStr(RandomName.mTemplateList[key2].name) + Stringlang.GetStr(RandomName.mTemplateList[key].name);
				}
			}
		}
		return result;
	}

	public string GetRandomRelationShipHeadIcon(long guid, RELATION_TYPE relationType)
	{
		string result = "";
		if (m_RandomRelationShip.ContainsKey(guid) && m_RandomRelationShip[guid].m_HeadIconId.ContainsKey((int)relationType))
		{
			RandomHeadIcon infoById = RandomHeadIcon.GetInfoById(m_RandomRelationShip[guid].m_HeadIconId[(int)relationType]);
			if (infoById != null)
			{
				result = infoById.headicon;
			}
		}
		return result;
	}

	public bool IsRandomRelationShipNpcDead(long guid, RELATION_TYPE relationType)
	{
		bool result = false;
		if (m_RandomRelationShip.ContainsKey(guid) && m_RandomRelationShip[guid].m_dead.ContainsKey((int)relationType))
		{
			result = m_RandomRelationShip[guid].m_dead[(int)relationType];
		}
		return result;
	}

	public string GetRandomRelationShipNpcDesc(long guid, RELATION_TYPE relationType)
	{
		string result = "";
		if (m_RandomRelationShip.ContainsKey(guid) && m_RandomRelationShip[guid].m_DescId.ContainsKey((int)relationType))
		{
			result = DataManager.GetStringLangById(m_RandomRelationShip[guid].m_DescId[(int)relationType]);
		}
		return result;
	}

	public long CheckPlayerExpWithNpc(EXPERIENCE_TYPE expType, long guid)
	{
		long result = -1L;
		long playerid = WorldManager.Instance.m_PlayerEntity.guid;
		switch (expType)
		{
		case EXPERIENCE_TYPE.ET_BAISHI:
		{
			ShiTu shiTu = null;
			if (m_ShiTu.ContainsKey(playerid))
			{
				shiTu = m_ShiTu[playerid].Find((ShiTu value) => value.Tudi == playerid && value.now);
			}
			if (shiTu != null)
			{
				result = shiTu.Shifu;
			}
			break;
		}
		case EXPERIENCE_TYPE.RT_JIEYUAN:
		{
			JieYuan jieYuan = null;
			if (m_JieYuan.ContainsKey(playerid))
			{
				jieYuan = m_JieYuan[playerid].Find((JieYuan value) => (value.id1 == playerid || value.id2 == playerid) && value.now);
			}
			if (jieYuan != null)
			{
				result = ((jieYuan.id1 == playerid) ? jieYuan.id2 : jieYuan.id1);
			}
			break;
		}
		case EXPERIENCE_TYPE.RT_JIEYI:
		{
			JieYi jieYi = null;
			if (m_JieYi.ContainsKey(playerid))
			{
				jieYi = m_JieYi[playerid].Find((JieYi value) => value.id1 == guid || value.id2 == guid);
			}
			if (jieYi != null)
			{
				result = ((jieYi.id1 == playerid) ? jieYi.id2 : jieYi.id1);
			}
			break;
		}
		}
		return result;
	}

	public void AddXianLiao(long npcid)
	{
		if (!m_XianLiao.Contains(npcid))
		{
			m_XianLiao.Add(npcid);
		}
	}

	public bool HasNpcXianLiaoGuo(long npcid)
	{
		return m_XianLiao.Contains(npcid);
	}

	public bool CanPresentNpc(long npcid)
	{
		return GetHaoganValue(PlayerController.Instance.guid, npcid) > -40;
	}

	public int GetHaoganValue(long originalguid, long targetguid)
	{
		int num = 0;
		if (originalguid != targetguid && WorldManager.Instance.IsPlayer(targetguid))
		{
			long num2 = originalguid;
			originalguid = targetguid;
			targetguid = num2;
		}
		if (m_Haogan.TryGetValue(originalguid, out var value) && value.TryGetValue(targetguid, out var value2))
		{
			num = value2;
		}
		if (WorldManager.Instance.IsPlayer(originalguid))
		{
			num = CheckMenPaiHaoGanChange(originalguid, targetguid, num);
		}
		else if (WorldManager.Instance.IsPlayer(targetguid))
		{
			num = CheckMenPaiHaoGanChange(targetguid, originalguid, num);
		}
		return Mathf.Clamp(num, -100, 100);
	}

	private int CheckMenPaiHaoGanChange(long playerID, long npcID, int haoganValue)
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcID);
		if (npcMenPai != null)
		{
			int npcMenPaiHaoGan = Singleton<MenPaiManager>.Instance.GetNpcMenPaiHaoGan(PlayerController.Instance.guid, npcMenPai.m_MenPaiProptype.sectid);
			haoganValue += Mathf.CeilToInt((float)npcMenPaiHaoGan / 20f) * 5;
		}
		return haoganValue;
	}

	private int CheckRongmaoAddHaogan(long npcid)
	{
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.RongMao);
		int result = 0;
		if (attriResult <= 10)
		{
			result = 0;
		}
		else if (attriResult <= 35)
		{
			result = 1;
		}
		else if (attriResult <= 100)
		{
			result = 2;
		}
		else if (attriResult <= 180)
		{
			result = 3;
		}
		else if (attriResult <= 250)
		{
			result = 4;
		}
		else if (attriResult <= 290)
		{
			result = 5;
		}
		else if (attriResult >= 290)
		{
			result = 6;
		}
		return result;
	}

	public void SetHaoGanValue(long owner, long target, int value)
	{
		if (owner == target || owner <= 0 || target <= 0)
		{
			return;
		}
		int num = 0;
		if (m_Haogan.TryGetValue(owner, out var value2))
		{
			if (!value2.ContainsKey(target))
			{
				value2.Add(target, 0);
			}
			num = value2[target];
			value2[target] = value;
		}
		else
		{
			m_Haogan.Add(owner, new Dictionary<long, int>());
			m_Haogan[owner].Add(target, value);
		}
		if (m_Haogan.TryGetValue(target, out var value3))
		{
			if (!value3.ContainsKey(owner))
			{
				value3.Add(owner, 0);
			}
			value3[owner] = value;
		}
		else
		{
			m_Haogan.Add(target, new Dictionary<long, int>());
			m_Haogan[target].Add(owner, value);
		}
		uint num2 = GetRelationShipByNpcId(owner, RELATION_TYPE.RT_ENEMY).Find((uint num4) => num4 == target);
		uint num3 = GetRelationShipByNpcId(owner, RELATION_TYPE.RT_FRIEND).Find((uint num4) => num4 == target);
		WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_GoodWill);
		if (value <= ENEMY_HAOGAN_VALUE && num2 == 0 && num > -40)
		{
			AddJieChou(owner, target);
		}
		if (value >= 0 && num2 != 0)
		{
			AddCancelChouRen(owner, target);
		}
		if (value >= FRIEND_HAOGAN_VALUE && num3 == 0 && num < FRIEND_HAOGAN_VALUE)
		{
			AddFriend(owner, target);
		}
		if (WorldManager.Instance.IsPlayer(owner) && PlayerController.Instance != null && WorldManager.Instance.GetEntity(target) != null)
		{
			string text = ((value > 0) ? LocalString.upto : LocalString.downto);
			string text2 = ((value > 0) ? "<color=#2EDFA3>" : "<color=#3399FF>");
			string msg = string.Format(LocalString.haogan6, (WorldManager.Instance.GetEntity(target) as NpcEntity).GetNpcName(), text2, text, Mathf.Abs(value));
			HintUILayer.Instance.PopGetItemMsg(msg);
		}
	}

	public void ModifyHaoganValue(long originalguid, long targetguid, int variableValue, bool modifyDirectly = false, bool showmsg = true, bool limitFloor = false, bool mbCheckTargetEntityDead = true, bool fromrongmao = false, bool fromInitRelationShip = false)
	{
		if (originalguid <= 0 || targetguid <= 0 || originalguid == targetguid)
		{
			return;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(targetguid) as NpcEntity;
		if (mbCheckTargetEntityDead && (npcEntity == null || npcEntity.m_bDead))
		{
			return;
		}
		int num = 0;
		if (WorldManager.Instance.IsPlayer(originalguid) && !fromrongmao && variableValue > 0)
		{
			num = CheckRongmaoAddHaogan(targetguid);
			if (num > 0)
			{
				fromrongmao = true;
			}
			variableValue += num;
		}
		if (!modifyDirectly && WorldManager.Instance.IsPlayer(originalguid) && variableValue > 0)
		{
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QinYi);
			variableValue += Mathf.RoundToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.HaoGanGetUp, attriResult) * (float)variableValue);
		}
		uint num2 = GetRelationShipByNpcId(originalguid, RELATION_TYPE.RT_ENEMY).Find((uint num5) => num5 == targetguid);
		uint num3 = GetRelationShipByNpcId(originalguid, RELATION_TYPE.RT_FRIEND).Find((uint num5) => num5 == targetguid);
		int num4;
		int value3;
		if (m_Haogan.TryGetValue(originalguid, out var value))
		{
			if (!value.ContainsKey(targetguid))
			{
				value.Add(targetguid, 0);
			}
			num4 = value[targetguid];
			if (variableValue > 0 && Npc_HaoGan.mTemplateList.TryGetValue(targetguid, out var value2) && num4 + variableValue > value2.haogan && !AnswerViewNew.IsMatchAnswerExtraConditions(value2.condition, 0))
			{
				variableValue = Mathf.Max(0, value2.haogan - num4);
			}
			value3 = (modifyDirectly ? variableValue : (num4 + variableValue));
			int min = (limitFloor ? (-39) : MIN_HAOGAN_VALUE);
			value3 = Mathf.Clamp(value3, min, MAX_HAOGAN_VALUE);
			value[targetguid] = value3;
			if (!fromInitRelationShip)
			{
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_GoodWill);
			}
		}
		else
		{
			if (variableValue > 0 && Npc_HaoGan.mTemplateList.TryGetValue(targetguid, out var value4) && variableValue > value4.haogan && !AnswerViewNew.IsMatchAnswerExtraConditions(value4.condition, 0))
			{
				variableValue = value4.haogan;
			}
			m_Haogan.Add(originalguid, new Dictionary<long, int>());
			m_Haogan[originalguid].Add(targetguid, variableValue);
			num4 = 0;
			value3 = variableValue;
			if (!fromInitRelationShip)
			{
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_GoodWill);
			}
		}
		if (!modifyDirectly && value3 <= ENEMY_HAOGAN_VALUE && num2 == 0 && num4 > -40)
		{
			AddJieChou(originalguid, targetguid);
		}
		if (modifyDirectly && value3 >= 0 && num2 != 0)
		{
			AddCancelChouRen(originalguid, targetguid);
		}
		if (!modifyDirectly && value3 >= FRIEND_HAOGAN_VALUE && num3 == 0 && num4 < FRIEND_HAOGAN_VALUE)
		{
			AddFriend(originalguid, targetguid);
		}
		if (WorldManager.Instance.IsPlayer(originalguid) && variableValue != 0 && showmsg && PlayerController.Instance != null && WorldManager.Instance.GetEntity(targetguid) != null)
		{
			string text = ((variableValue > 0) ? LocalString.improve : LocalString.downto2);
			string text2 = ((variableValue > 0) ? "<color=#2EDFA3>" : "<color=#3399FF>");
			string text3 = ((fromrongmao && variableValue > 0) ? string.Format(LocalString.rongmao, num) : "");
			string text4 = string.Format(LocalString.haogan6, (WorldManager.Instance.GetEntity(targetguid) as NpcEntity).GetNpcName(), text2, text, Mathf.Abs(variableValue));
			HintUILayer.Instance.PopGetItemMsg(text4 + text3);
		}
		if (!modifyDirectly)
		{
			ModifyHaoganValue(targetguid, originalguid, value3, modifyDirectly: true, showmsg, limitFloor, mbCheckTargetEntityDead);
		}
	}

	public void ModifyHaoganValue(long originalguid, long targetguid, Item present, int addpercent = 0)
	{
		int num = Gift.NpcFeelPresent(targetguid, present.m_pProtoId);
		bool flag = num < 0;
		int giftPointToHaogan = Gift.GetGiftPointToHaogan(targetguid, present.m_pProtoId, isHaogan: true);
		giftPointToHaogan += Mathf.RoundToInt(giftPointToHaogan / 2) * present.m_Level;
		if (num > 0 && WorldManager.Instance.IsPlayer(originalguid))
		{
			AddNpcLiwu(targetguid, present.m_pProtoId);
			AddSongli(targetguid, present.m_pProtoId);
		}
		if (addpercent > 0)
		{
			giftPointToHaogan = giftPointToHaogan * (100 + addpercent) / 100;
		}
		int haoganValue = GetHaoganValue(originalguid, targetguid);
		if (haoganValue + giftPointToHaogan > 100)
		{
			giftPointToHaogan = Mathf.Max(0, 100 - haoganValue);
		}
		if (giftPointToHaogan != 0)
		{
			ModifyHaoganValue(originalguid, targetguid, giftPointToHaogan, modifyDirectly: false, showmsg: true, flag);
		}
		if (!flag)
		{
			giftPointToHaogan = Gift.GetGiftPointToHaogan(targetguid, present.m_pProtoId, isHaogan: false);
			giftPointToHaogan += (int)((float)giftPointToHaogan * ((float)present.m_Quality * ShopStoreSystem.EquipItem_QualityGradeRate + (float)present.m_Level * ShopStoreSystem.EquipItem_LevelGradeRate + (float)present.m_Intensify * 0.01f));
			ModifyQingFenValue(targetguid, giftPointToHaogan);
		}
	}

	public bool IsReachNpcHaoGan(int npcid, NpcInteract interact)
	{
		int haoganValue = GetHaoganValue(PlayerController.Instance.guid, npcid);
		int num = 0;
		int.TryParse(interact.paramString, out var result);
		switch (interact.type)
		{
		case NpcInteract.INTERACT_TYPE.IT_INTERACT:
		case NpcInteract.INTERACT_TYPE.IT_PRESENT:
			return true;
		case NpcInteract.INTERACT_TYPE.IT_BAISHI:
			num = ((result == 0) ? 40 : result);
			break;
		case NpcInteract.INTERACT_TYPE.IT_JIEYUAN:
		case NpcInteract.INTERACT_TYPE.IT_JIEYI:
			num = ((result == 0) ? 70 : result);
			break;
		}
		return haoganValue >= num;
	}

	public long GetBestWorstNpcOfDestinatedGUID(long guid, bool best)
	{
		long result = 0L;
		if (m_Haogan.TryGetValue(guid, out var value))
		{
			int num = 0;
			foreach (KeyValuePair<long, int> item in value)
			{
				if (best)
				{
					if (item.Value > num)
					{
						result = item.Key;
						num = item.Value;
					}
				}
				else if (item.Value < num)
				{
					result = item.Key;
					num = item.Value;
				}
			}
		}
		return result;
	}

	public List<long> GetAllNpcWithPositivaOrNegative(long destinationguid, bool positive)
	{
		List<long> list = new List<long>();
		m_Haogan.TryGetValue(destinationguid, out var value);
		if (value != null)
		{
			if (positive)
			{
				foreach (KeyValuePair<long, int> item in value)
				{
					if (item.Value > 0)
					{
						list.Add(item.Key);
					}
				}
			}
			else
			{
				foreach (KeyValuePair<long, int> item2 in value)
				{
					if (item2.Value < 0)
					{
						list.Add(item2.Key);
					}
				}
			}
		}
		return list;
	}

	public void TransferNpcHaoganByRandom(int guid, int value)
	{
		if (WorldManager.Instance.IsPlayer(guid))
		{
			DebugManager.ExDebugLogError("生成随机npc好感不要传入主角！");
			return;
		}
		List<long> list = (from e in WorldManager.Instance.GetEntityDir()
			where e.Value is NpcEntity && (e.Value as NpcEntity).IsRandomNpc()
			select e.Value.guid).ToList();
		if (list.Count != 0)
		{
			long targetguid = list[UnityEngine.Random.Range(0, list.Count)];
			ModifyHaoganValue(guid, targetguid, value);
		}
	}

	public void InitNpcTendency()
	{
		Gift.InitTendency();
	}

	public void InitNpcDefalutHaoGanToPlayer()
	{
		Gift.InitNpcDefaultHaogan();
	}

	public void AddNpcLiwu(long npcId, long itemId)
	{
		if (!m_NpcLiWu.ContainsKey(npcId))
		{
			m_NpcLiWu[npcId] = new Dictionary<long, int>();
		}
		if (!m_NpcLiWu[npcId].ContainsKey(itemId))
		{
			m_NpcLiWu[npcId][itemId] = 0;
		}
		m_NpcLiWu[npcId][itemId]++;
	}

	public void OnRobNpcCompleted(long robbedGuid)
	{
		AddJueDou(WorldManager.Instance.m_PlayerEntity.guid, robbedGuid);
		List<long> positiveOrNegativeRealRelation = GetPositiveOrNegativeRealRelation(robbedGuid, positive: true);
		for (int i = 0; i < positiveOrNegativeRealRelation.Count; i++)
		{
			SetHaoGanValue(PlayerController.Instance.guid, positiveOrNegativeRealRelation[i], -50);
		}
		List<long> positiveOrNegativeRealRelation2 = GetPositiveOrNegativeRealRelation(robbedGuid, positive: false);
		for (int j = 0; j < positiveOrNegativeRealRelation2.Count; j++)
		{
			ModifyHaoganValue(PlayerController.Instance.guid, positiveOrNegativeRealRelation2[j], 5);
		}
	}

	public void ModifyQingFenValue(long targetNpcGuid, int variableValue)
	{
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.JiuLiang);
		variableValue += Mathf.RoundToInt((float)variableValue * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.NpcQingFenTiShen, attriResult));
		int value = 0;
		m_QingFen.TryGetValue(targetNpcGuid, out value);
		value += variableValue;
		m_QingFen[targetNpcGuid] = value;
		if (PlayerController.Instance != null && variableValue != 0)
		{
			string format = ((variableValue > 0) ? LocalString.qingfenup : LocalString.qingfendown);
			HintUILayer.Instance.PopGetItemMsg(string.Format(format, (WorldManager.Instance.GetEntity(targetNpcGuid) as NpcEntity).GetNpcName(), Mathf.Abs(variableValue)));
		}
		if (variableValue <= 0)
		{
			return;
		}
		Gift infoByAttriType = Gift.GetInfoByAttriType(Gift.GetNpcTendencyAttri(targetNpcGuid), Gift.GIFT_TYPE.GT_QINGFEN_ADDHAOGAN);
		if (infoByAttriType == null)
		{
			return;
		}
		int value2 = infoByAttriType.value;
		m_QingFenRecord.TryGetValue(targetNpcGuid, out var value3);
		int num = value3 / value2;
		int num2 = (value3 + variableValue) / value2 - num;
		if (num2 > 0)
		{
			int num3 = 75 - GetHaoganValue(PlayerController.Instance.guid, targetNpcGuid);
			num2 = ((num3 > 0) ? Mathf.Min(num3, num2) : 0);
			if (num2 > 0)
			{
				ModifyHaoganValue(PlayerController.Instance.guid, targetNpcGuid, num2);
			}
		}
		m_QingFenRecord[targetNpcGuid] = value3 + variableValue;
	}

	public int GetQingFenValue(long targetNpcGuid)
	{
		if (m_QingFen.TryGetValue(targetNpcGuid, out var value))
		{
			return value;
		}
		return 0;
	}

	public int GetQingFenRecordValue(long targetNpcGuid)
	{
		if (m_QingFenRecord.TryGetValue(targetNpcGuid, out var value))
		{
			return value;
		}
		return 0;
	}

	public List<long> GetQingFenBestNpc()
	{
		List<long> list = new List<long>();
		int num = 0;
		foreach (int value in m_QingFen.Values)
		{
			if (value > num)
			{
				num = value;
			}
		}
		foreach (KeyValuePair<long, int> item in m_QingFen)
		{
			if (item.Value == num)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public long GetQingFenBestNpcSingle()
	{
		List<long> qingFenBestNpc = GetQingFenBestNpc();
		if (qingFenBestNpc.Count <= 0)
		{
			return 0L;
		}
		return qingFenBestNpc[UnityEngine.Random.Range(0, qingFenBestNpc.Count)];
	}

	public string GetHaoGanDescription(long targetGuid)
	{
		int haoganValue = GetHaoganValue(PlayerController.Instance.guid, targetGuid);
		return GetHaoGanDescriptionByValue(haoganValue);
	}

	public string GetHaoGanDescriptionByValue(int haogan_value)
	{
		if (haogan_value >= -5 && haogan_value <= 5)
		{
			return LocalStringArray.m_HaoGanDes[1, 0];
		}
		int num = ((haogan_value >= 0) ? 1 : 0);
		int num2 = Mathf.CeilToInt((float)Mathf.Abs(haogan_value) / 25f);
		return LocalStringArray.m_HaoGanDes[num, num2];
	}

	public bool IsArchiveHaoGanLevel(int level, long targetGuid)
	{
		int haoganValue = GetHaoganValue(PlayerController.Instance.guid, targetGuid);
		if (haoganValue >= -5 && haoganValue <= 5)
		{
			return level == 0;
		}
		bool num = haoganValue >= 0;
		int num2 = Mathf.CeilToInt((float)Mathf.Abs(haoganValue) / 25f);
		if (num)
		{
			return num2 >= level;
		}
		return -num2 >= level;
	}

	public string GetHaoGanDescriptionByHaoGanLevel(int level)
	{
		if (level >= 0)
		{
			return LocalStringArray.m_HaoGanDes[1, level];
		}
		return LocalStringArray.m_HaoGanDes[0, level + 4];
	}

	public void CreateMarryRelation(long npcid)
	{
		long num = Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYUAN, npcid);
		MessageBox box;
		RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE;
		if (num == npcid)
		{
			string str = Stringlang.GetStr(5000017L);
			box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
			box.Show(str, delegate
			{
				box.OnClickClose();
			});
		}
		else if (num > 0)
		{
			string str = Stringlang.GetStr(5000018L);
			string npcName = (WorldManager.Instance.GetEntity(num, mbFromUI: true) as NpcEntity).GetNpcName();
			str = string.Format(str, npcName, npcName);
			box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
			box.Show(str, delegate
			{
				rANDOMTALKTYPE = RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_FAIL;
				InteractSlot.NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
				AddJieYuan(npcid, PlayerController.Instance.guid);
			});
		}
		else
		{
			rANDOMTALKTYPE = RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_SUC;
			InteractSlot.NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
			AddJieYuan(npcid, PlayerController.Instance.guid);
		}
	}

	public bool CreateJieYiRelation(long npcid)
	{
		if (CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYI, npcid) == npcid)
		{
			MessageBox.Instance.Show(LocalString.yijieyi, delegate
			{
			}, confirmBtnOnly: true);
			return false;
		}
		RandomTalk.RANDOMTALKTYPE randomtalktype = RandomTalk.RANDOMTALKTYPE.RT_JIEYI_FAIL;
		InteractSlot.NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYI, randomtalktype);
		AddJieYi(npcid, PlayerController.Instance.guid);
		return true;
	}

	public void SendMailHandle()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		long guid = playerEntity.guid;
		List<MailInfoValue> list = new List<MailInfoValue>();
		for (int i = 0; i < 13; i++)
		{
			RELATION_TYPE rELATION_TYPE = (RELATION_TYPE)i;
			if (rELATION_TYPE == RELATION_TYPE.RT_ENEMY)
			{
				continue;
			}
			List<uint> relationShipByNpcId = GetRelationShipByNpcId(guid, rELATION_TYPE);
			for (int j = 0; j < relationShipByNpcId.Count; j++)
			{
				int num = (int)relationShipByNpcId[j];
				if (num == playerEntity.guid || !(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity) || npcEntity.IsDead() || !npcEntity.CheckSendMail())
				{
					continue;
				}
				if (!WorldManager.Instance.m_PlayerEntity.m_MailManager.IsFeiGeHaoYou(num))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat($"此NPC不是飞鸽好友，检测跳过：{npcEntity.GetNpcName()}({npcEntity.guid})");
					}
					continue;
				}
				MailRelation infoByGroup = MailRelation.GetInfoByGroup(i);
				if (infoByGroup == null)
				{
					continue;
				}
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(num) as NpcEntity;
				switch ((MailSubType)infoByGroup.type)
				{
				case MailSubType.INCOME_JieBai:
				{
					if (WorldManager.Instance.m_PlayerEntity.IsFemale() != npcEntity2.IsFemale())
					{
						continue;
					}
					NpcInteract infoById = NpcInteract.GetInfoById(62L);
					if (infoById == null || (infoById.condition3 != null && !AnswerViewNew.IsMatchAnswerExtraConditions(infoById.condition3)))
					{
						continue;
					}
					break;
				}
				case MailSubType.INCOME_Marry:
				{
					if (WorldManager.Instance.m_PlayerEntity.IsFemale() == npcEntity2.IsFemale())
					{
						continue;
					}
					NpcInteract infoById = NpcInteract.GetInfoById(61L);
					if (infoById == null || (infoById.condition3 != null && !AnswerViewNew.IsMatchAnswerExtraConditions(infoById.condition3)))
					{
						continue;
					}
					break;
				}
				case MailSubType.INCOME_Exchange:
				case MailSubType.INCOME_NpcPresent:
				{
					string[] array = infoByGroup.param.Split("|");
					if (array.Length < 2)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("飞鸽：{0} 配置错误", infoByGroup.id);
						}
						continue;
					}
					int num2 = int.Parse(array[0]);
					int num3 = int.Parse(array[1]);
					int entrustLevel = ((infoByGroup.type == 18) ? (playerEntity.jingjieGangLevel / 2 + 1) : (playerEntity.jingjieGangLevel / 3 + 1));
					if (EntrustManager.GetEntrustLevelLootItems(Loot_items.GetInfoByGroupID(num2), entrustLevel).Count <= 0 || num3 <= 0)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("邮件：{0} 配置错误 没有找到可用的道具", infoByGroup.id);
						}
						continue;
					}
					break;
				}
				}
				MailInfoValue item = new MailInfoValue(num, infoByGroup.id);
				list.Add(item);
			}
		}
		int num4 = 6;
		for (int num5 = list.Count - 1; num5 >= 0 && num4 > 0; num5--)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			int id = list[index].id;
			int npcid = list[index].npcid;
			MailRelation infoById2 = MailRelation.GetInfoById(id);
			NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
			List<Item> list2 = new List<Item>();
			MailSubType type = (MailSubType)infoById2.type;
			if ((uint)(type - 17) <= 1u)
			{
				string[] array2 = infoById2.param.Split("|");
				if (array2.Length < 2)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("飞鸽：{0} 配置错误", infoById2.id);
					}
					continue;
				}
				int num6 = int.Parse(array2[0]);
				int num7 = int.Parse(array2[1]);
				int entrustLevel2 = ((infoById2.type == 18) ? (playerEntity.jingjieGangLevel / 2 + 1) : (playerEntity.jingjieGangLevel / 3 + 1));
				List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num6);
				infoByGroupID = EntrustManager.GetEntrustLevelLootItems(infoByGroupID, entrustLevel2);
				if (infoByGroupID.Count <= 0 || num7 <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("邮件：{0} 配置错误 没有找到可用的道具", infoById2.id);
					}
					continue;
				}
				for (int k = 0; k < num7; k++)
				{
					Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
					Item item2 = new Item();
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
					item2.Create(itemPrototype);
					item2.SetOverlap(UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1));
					list2.Add(item2);
				}
			}
			playerEntity.m_MailManager.AddMail(npcEntity3.guid, MailType.MT_INCOMEMAIL, (MailSubType)infoById2.type, infoById2.GetPopStrID(), "", 0, UnityEngine.Random.Range(60, 700), list2).relationId = infoById2.id;
			npcEntity3.OnSendMail(infoById2.intervalTime);
			list.RemoveAt(index);
			num4--;
		}
	}

	private void RemoveNotExistNpcDataFromDict<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey NpcId) where TKey : IConvertible
	{
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		if (NpcId.ToInt64(null) != 0L)
		{
			dictionary.Remove(NpcId);
			return;
		}
		List<TKey> list = new List<TKey>();
		foreach (KeyValuePair<TKey, TValue> item in dictionary)
		{
			long guid = item.Key.ToInt64(null);
			if (WorldManager.Instance.FindEntity(guid) == null)
			{
				list.Add(item.Key);
			}
		}
		foreach (TKey item2 in list)
		{
			dictionary.Remove(item2);
		}
	}

	public void RemoveNotExistNpcData(long npcId = 0L)
	{
		RemoveNotExistNpcDataFromDict(m_UpSpell, npcId);
		RemoveNotExistNpcDataFromDict(m_YueDuShuJi, npcId);
		RemoveNotExistNpcDataFromDict(m_QieCuo, npcId);
		RemoveNotExistNpcDataFromDict(m_RandomRelationShip, npcId);
		RemoveNotExistNpcDataFromDict(m_PingJingTuPo, npcId);
		RemoveNotExistNpcDataFromDict(m_JingJiePingJingTuPo, npcId);
		RemoveNotExistNpcDataFromDict(m_Haogan, npcId);
		RemoveNotExistNpcDataFromDict(m_ShiTu, npcId);
		RemoveNotExistNpcDataFromDict(m_JieYuan, npcId);
		RemoveNotExistNpcDataFromDict(m_JieYi, npcId);
		RemoveNotExistNpcDataFromDict(m_Songli, npcId);
		RemoveNotExistNpcDataFromDict(m_JueDou, npcId);
		RemoveNotExistNpcDataFromDict(m_JieChou, npcId);
		RemoveNotExistNpcDataFromDict(m_CancelChouRen, npcId);
		RemoveNotExistNpcDataFromDict(m_Friend, npcId);
		RemoveNotExistNpcDataFromDict(m_CancelShiFu, npcId);
		RemoveNotExistNpcDataFromDict(m_CancelJieYuan, npcId);
		RemoveNotExistNpcDataFromDict(m_CaiJi, npcId);
		RemoveNotExistNpcDataFromDict(m_KillRedNpc, npcId);
		RemoveNotExistNpcDataFromDict(m_HelpNpcFindItem, npcId);
		RemoveNotExistNpcDataFromDict(m_NpcLiWu, npcId);
		RemoveNotExistNpcDataFromDict(m_QingFen, npcId);
		RemoveNotExistNpcDataFromDict(m_QingFenRecord, npcId);
		RemoveNotExistNpcDataFromDict(m_AiMeiDir, npcId);
		RemoveNotExistNpcDataFromDict(m_MateNewDir, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowJueDou, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowQieCuo, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowBuyItem, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowItemShiQu, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowItemHuoDe, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowBianLun, npcId);
		RemoveNotExistNpcDataFromDict(m_GrowFish, npcId);
	}

	public void Save(JsonWriterWrap data)
	{
		RemoveNotExistNpcData(0L);
		data.WritePropertyJson("m_Haogan", m_Haogan);
		data.WritePropertyJson("m_ShiTu", m_ShiTu);
		data.WritePropertyJson("m_JieYuan", m_JieYuan);
		data.WritePropertyJson("m_JieYi", m_JieYi);
		data.WritePropertyJson("m_Songli", m_Songli);
		data.WritePropertyJson("m_JueDou", m_JueDou);
		data.WritePropertyJson("m_XuanShang", m_XuanShang);
		data.WritePropertyJson("m_WeiTuo", m_WeiTuo);
		data.WritePropertyJson("m_JieChou", m_JieChou);
		data.WritePropertyJson("m_CancelChouRen", m_CancelChouRen);
		data.WritePropertyJson("m_QieCuo", m_QieCuo);
		data.WritePropertyJson("m_Friend", m_Friend);
		data.WritePropertyJson("m_CancelShiFu", m_CancelShiFu);
		data.WritePropertyJson("m_CancelJieYuan", m_CancelJieYuan);
		data.WritePropertyJson("m_CaiJi", m_CaiJi);
		data.WritePropertyJson("m_KillRedNpc", m_KillRedNpc);
		data.WritePropertyJson("m_JingLiMax", m_JingLiMax);
		data.WritePropertyJson("m_YueDuShuJi", m_YueDuShuJi);
		data.WritePropertyJson("m_PingJingTuPo", m_PingJingTuPo);
		data.WritePropertyJson("m_JingJiePingJingTuPo", m_JingJiePingJingTuPo);
		data.WritePropertyJson("m_HelpNpcFindItem", m_HelpNpcFindItem);
		data.WritePropertyJson("m_GrowJueDou", m_GrowJueDou);
		data.WritePropertyJson("m_GrowQieCuo", m_GrowQieCuo);
		data.WritePropertyJson("m_UpSpell", m_UpSpell);
		data.WritePropertyJson("m_GrowBuyItem", m_GrowBuyItem);
		data.WritePropertyJson("m_GrowItemShiQu", m_GrowItemShiQu);
		data.WritePropertyJson("m_GrowItemHuoDe", m_GrowItemHuoDe);
		data.WritePropertyJson("m_GrowBianLun", m_GrowBianLun);
		data.WritePropertyJson("m_GrowFish", m_GrowFish);
		List<RelationRandom> v = m_RandomRelationShip.Values.ToList();
		data.WritePropertyJson("m_RelaRand", v);
		data.WritePropertyJson("m_XianLiao", m_XianLiao);
		data.WritePropertyJson("m_NpcLiWu", m_NpcLiWu);
		data.WritePropertyJson("m_QingFen", m_QingFen);
		data.WritePropertyJson("m_QingFenRecord", m_QingFenRecord);
		data.WritePropertyJson("m_AiMeiDir", m_AiMeiDir);
		data.WritePropertyJson("m_MateNewDir", m_MateNewDir);
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("m_Haogan"))
		{
			m_Haogan = JsonMapper.ToObject<Dictionary<long, Dictionary<long, int>>>(data["m_Haogan"].ToString());
		}
		if (data.ContainsKey("m_ShiTu"))
		{
			m_ShiTu = JsonMapper.ToObject<Dictionary<long, List<ShiTu>>>(data["m_ShiTu"].ToString());
		}
		if (data.ContainsKey("m_JieYuan"))
		{
			m_JieYuan = JsonMapper.ToObject<Dictionary<long, List<JieYuan>>>(data["m_JieYuan"].ToString());
		}
		if (data.ContainsKey("m_JieYi"))
		{
			m_JieYi = JsonMapper.ToObject<Dictionary<long, List<JieYi>>>(data["m_JieYi"].ToString());
		}
		if (data.ContainsKey("m_Songli"))
		{
			m_Songli = JsonMapper.ToObject<Dictionary<long, List<Songli>>>(data["m_Songli"].ToString());
		}
		if (data.ContainsKey("m_JueDou"))
		{
			m_JueDou = JsonMapper.ToObject<Dictionary<long, List<JueDou>>>(data["m_JueDou"].ToString());
		}
		if (data.ContainsKey("m_XuanShang"))
		{
			m_XuanShang = JsonMapper.ToObject<Dictionary<int, List<XuanShang>>>(data["m_XuanShang"].ToString());
		}
		if (data.ContainsKey("m_WeiTuo"))
		{
			m_WeiTuo = JsonMapper.ToObject<Dictionary<int, List<WeiTuo>>>(data["m_WeiTuo"].ToString());
		}
		if (data.ContainsKey("m_JieChou"))
		{
			m_JieChou = JsonMapper.ToObject<Dictionary<long, List<JieChou>>>(data["m_JieChou"].ToString());
		}
		if (data.ContainsKey("m_CaiJi"))
		{
			m_CaiJi = JsonMapper.ToObject<Dictionary<long, List<CaiJi>>>(data["m_CaiJi"].ToString());
		}
		if (data.ContainsKey("m_KillRedNpc"))
		{
			m_KillRedNpc = JsonMapper.ToObject<Dictionary<long, List<KillRedNpc>>>(data["m_KillRedNpc"].ToString());
		}
		if (data.ContainsKey("m_JingLiMax"))
		{
			m_JingLiMax = JsonMapper.ToObject<Dictionary<long, List<JingLiMax>>>(data["m_JingLiMax"].ToString());
		}
		if (data.ContainsKey("m_JingJiePingJingTuPo"))
		{
			m_JingJiePingJingTuPo = JsonMapper.ToObject<Dictionary<long, List<JingJiePingJingTuPo>>>(data["m_JingJiePingJingTuPo"].ToString());
		}
		if (data.ContainsKey("m_YueDuShuJi"))
		{
			m_YueDuShuJi = JsonMapper.ToObject<Dictionary<long, List<YueDuShuJi>>>(data["m_YueDuShuJi"].ToString());
		}
		if (data.ContainsKey("m_PingJingTuPo"))
		{
			m_PingJingTuPo = JsonMapper.ToObject<Dictionary<long, List<PingJingTuPo>>>(data["m_PingJingTuPo"].ToString());
		}
		if (data.ContainsKey("m_GrowFish"))
		{
			m_GrowFish = JsonMapper.ToObject<Dictionary<long, List<GrowFish>>>(data["m_GrowFish"].ToString());
		}
		if (data.ContainsKey("m_GrowBianLun"))
		{
			m_GrowBianLun = JsonMapper.ToObject<Dictionary<long, List<GrowBianLun>>>(data["m_GrowBianLun"].ToString());
		}
		if (data.ContainsKey("m_GrowItemHuoDe"))
		{
			m_GrowItemHuoDe = JsonMapper.ToObject<Dictionary<long, List<GrowItemHuoDe>>>(data["m_GrowItemHuoDe"].ToString());
		}
		if (data.ContainsKey("m_GrowItemShiQu"))
		{
			m_GrowItemShiQu = JsonMapper.ToObject<Dictionary<long, List<GrowItemShiQu>>>(data["m_GrowItemShiQu"].ToString());
		}
		if (data.ContainsKey("m_GrowBuyItem"))
		{
			m_GrowBuyItem = JsonMapper.ToObject<Dictionary<long, List<GrowBuyItem>>>(data["m_GrowBuyItem"].ToString());
		}
		if (data.ContainsKey("m_GrowJueDou"))
		{
			m_GrowJueDou = JsonMapper.ToObject<Dictionary<long, List<GrowJueDou>>>(data["m_GrowJueDou"].ToString());
		}
		if (data.ContainsKey("m_GrowQieCuo"))
		{
			m_GrowQieCuo = JsonMapper.ToObject<Dictionary<long, List<GrowQieCuo>>>(data["m_GrowQieCuo"].ToString());
		}
		if (data.ContainsKey("m_UpSpell"))
		{
			m_UpSpell = JsonMapper.ToObject<Dictionary<long, List<UpSpell>>>(data["m_UpSpell"].ToString());
		}
		if (data.ContainsKey("m_HelpNpcFindItem"))
		{
			m_HelpNpcFindItem = JsonMapper.ToObject<Dictionary<long, List<HelpNpcFindItem>>>(data["m_HelpNpcFindItem"].ToString());
		}
		if (data.ContainsKey("m_CancelChouRen"))
		{
			m_CancelChouRen = JsonMapper.ToObject<Dictionary<long, List<CancelChouRen>>>(data["m_CancelChouRen"].ToString());
		}
		if (data.ContainsKey("m_CancelShiFu"))
		{
			m_CancelShiFu = JsonMapper.ToObject<Dictionary<long, List<CancelShiFu>>>(data["m_CancelShiFu"].ToString());
		}
		if (data.ContainsKey("m_CancelJieYuan"))
		{
			m_CancelJieYuan = JsonMapper.ToObject<Dictionary<long, List<CancelJieYuan>>>(data["m_CancelJieYuan"].ToString());
		}
		if (data.ContainsKey("m_Friend"))
		{
			m_Friend = JsonMapper.ToObject<Dictionary<long, List<Friend>>>(data["m_Friend"].ToString());
		}
		if (data.ContainsKey("m_QieCuo"))
		{
			m_QieCuo = JsonMapper.ToObject<Dictionary<long, List<QieCuo>>>(data["m_QieCuo"].ToString());
			foreach (KeyValuePair<long, List<QieCuo>> item in m_QieCuo)
			{
				if (item.Value.Count > 60)
				{
					item.Value.RemoveRange(0, item.Value.Count - 60);
				}
			}
		}
		if (data.ContainsKey("m_RelaRand"))
		{
			List<RelationRandom> list = JsonMapper.ToObject<List<RelationRandom>>(data["m_RelaRand"].ToString());
			m_RandomRelationShip.Clear();
			foreach (RelationRandom item2 in list)
			{
				m_RandomRelationShip.Add(item2.id, item2);
			}
		}
		if (data.ContainsKey("m_XianLiao"))
		{
			m_XianLiao = JsonMapper.ToObject<List<long>>(data["m_XianLiao"].ToString());
		}
		if (data.ContainsKey("m_NpcLiWu"))
		{
			m_NpcLiWu = JsonMapper.ToObject<Dictionary<long, Dictionary<long, int>>>(data["m_NpcLiWu"].ToString());
		}
		if (data.ContainsKey("m_QingFen"))
		{
			m_QingFen = JsonMapper.ToObject<Dictionary<long, int>>(data["m_QingFen"].ToString());
		}
		if (data.ContainsKey("m_QingFenRecord"))
		{
			m_QingFenRecord = JsonMapper.ToObject<Dictionary<long, int>>(data["m_QingFenRecord"].ToString());
		}
		if (data.ContainsKey("m_AiMeiDir"))
		{
			m_AiMeiDir = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_AiMeiDir"].ToString());
		}
		if (data.ContainsKey("m_MateNewDir"))
		{
			m_MateNewDir = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_MateNewDir"].ToString());
		}
	}

	public void LoadComplete()
	{
		if (m_Haogan.Count <= 0)
		{
			InitNpcDefalutHaoGanToPlayer();
		}
	}
}
