using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class SpellManager
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	public const int LIANZHAO_COUNT = 4;

	private Dictionary<int, List<long>> m_learntSpellIdDic = new Dictionary<int, List<long>>();

	private Dictionary<int, Dictionary<int, List<long>>> equipedSpellIdList = new Dictionary<int, Dictionary<int, List<long>>>();

	private Dictionary<int, List<List<long>>> lianZhaoInfo = new Dictionary<int, List<List<long>>>();

	private bool m_IsNoFightNpcFirstEnterPlayerTeam = true;

	private Dictionary<int, List<long>> noFightNpcInitSpellIdList = new Dictionary<int, List<long>>();

	public TAOLU_TYPE curTaoluType = TAOLU_TYPE.TAOLU_QUAN;

	private List<SpellInfo> savedSpellInfo = new List<SpellInfo>();

	public List<VirtualSpell> virtualSpells = new List<VirtualSpell>();

	public List<VirtualSpellPlayerSteal> virtualSpellsPlayerSteal = new List<VirtualSpellPlayerSteal>();

	public float m_ChangeSpellCDTimer;

	public Dictionary<long, float> m_SpellCDLeftDir = new Dictionary<long, float>();

	public Dictionary<int, TAOLU_TYPE> m_ChangeTaoLuTypeDir = new Dictionary<int, TAOLU_TYPE>();

	public Dictionary<int, int> m_CurTaoLuZu = new Dictionary<int, int>();

	public List<long> m_SynthesisSpellId = new List<long>();

	private static readonly ProfilerMarker sSpellManagerMark = new ProfilerMarker("SpellManagerMark");

	private static readonly ProfilerMarker sInitLoad = new ProfilerMarker("SpellManager.InitLoad");

	public bool IsNoFightNpcFirstEnterPlayerTeam => m_IsNoFightNpcFirstEnterPlayerTeam;

	public SpellManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		m_learntSpellIdDic = null;
		ClearEquipSpell();
		if (WorldManager.Instance.IsPlayer(unitEntity.guid))
		{
			m_ChangeTaoLuTypeDir.Clear();
			for (int i = 0; i <= 5; i++)
			{
				if (i != 4)
				{
					m_ChangeTaoLuTypeDir.Add(i, (TAOLU_TYPE)i);
				}
			}
		}
		lianZhaoInfo.Clear();
	}

	private List<long> GetLianZhao(TAOLU_TYPE taoluType, int lianZhaoIndx, bool bCreate)
	{
		List<List<long>> taoLu = GetTaoLu(taoluType, bCreate);
		if (taoLu == null)
		{
			return null;
		}
		if (lianZhaoIndx < 0 || lianZhaoIndx >= taoLu.Count)
		{
			return null;
		}
		return taoLu[lianZhaoIndx];
	}

	private bool HasLearntSpell(int spellType, long spellId)
	{
		if (m_learntSpellIdDic == null)
		{
			return false;
		}
		if (!m_learntSpellIdDic.ContainsKey(spellType))
		{
			return false;
		}
		return m_learntSpellIdDic[spellType].Contains(spellId);
	}

	private void AddLearntSpell(int spellType, long spellId)
	{
		if (m_learntSpellIdDic == null)
		{
			m_learntSpellIdDic = new Dictionary<int, List<long>>();
		}
		if (!m_learntSpellIdDic.ContainsKey(spellType))
		{
			m_learntSpellIdDic.Add(spellType, new List<long>());
		}
		if (!m_learntSpellIdDic[spellType].Contains(spellId))
		{
			m_learntSpellIdDic[spellType].Add(spellId);
		}
	}

	private void RemoveLearntSpell(int spellType, long spellId)
	{
		if (m_learntSpellIdDic != null && m_learntSpellIdDic.ContainsKey(spellType) && m_learntSpellIdDic[spellType].Contains(spellId))
		{
			m_learntSpellIdDic[spellType].Remove(spellId);
		}
	}

	private List<List<long>> GetTaoLu(TAOLU_TYPE taoluType, bool bCreate)
	{
		if (!lianZhaoInfo.ContainsKey((int)taoluType))
		{
			if (!bCreate)
			{
				return null;
			}
			lianZhaoInfo.Add((int)taoluType, new List<List<long>>());
			for (int i = 0; i < 4; i++)
			{
				lianZhaoInfo[(int)taoluType].Add(new List<long>());
			}
		}
		return lianZhaoInfo[(int)taoluType];
	}

	public void SetSpellCDLeft(long spellId, float spellCDLeft)
	{
		if (!m_SpellCDLeftDir.ContainsKey(spellId))
		{
			m_SpellCDLeftDir.Add(spellId, spellCDLeft);
		}
		else
		{
			m_SpellCDLeftDir[spellId] = spellCDLeft;
		}
		if (spellCDLeft <= 0f)
		{
			m_SpellCDLeftDir.Remove(spellId);
		}
	}

	public float GetSpellCDLeft(long spellId)
	{
		if (!m_SpellCDLeftDir.ContainsKey(spellId))
		{
			return 0f;
		}
		return m_SpellCDLeftDir[spellId];
	}

	public void ManagerUpdate()
	{
		if (m_ChangeSpellCDTimer > 0f)
		{
			m_ChangeSpellCDTimer = Mathf.Max(0f, m_ChangeSpellCDTimer - Time.deltaTime);
		}
	}

	public void OnLoadCompleteSpellAvaiable()
	{
		if (m_UnitEntity == null || m_UnitEntity.m_UnitController == null)
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			List<long> equipSpell = GetEquipSpell(SpellType.ST_AOYI, curTaoluType);
			OnPassiveSpellOrNpcXinfaChange(null, equipSpell);
			List<long> equipSpell2 = GetEquipSpell(SpellType.ST_GONGTI, curTaoluType);
			OnCurUseXinfaChange(null, equipSpell2);
		}
		else
		{
			List<long> newSpellIdList = new List<long>();
			if (m_UnitEntity.IsRandomNpc() || m_UnitEntity.IsChongWu() || m_UnitEntity.IsNotRandomNpcRandomSpellAndNoNpcFight() || (TeamManager.Instance != null && TeamManager.Instance.IsInPlayerTeam(m_UnitEntity.guid)))
			{
				newSpellIdList = GetEquipSpell(SpellType.ST_AOYI, curTaoluType);
			}
			else
			{
				NpcFight npcFight = NpcFight.GetNpcFight(m_UnitEntity.protoGuid);
				if (npcFight != null)
				{
					newSpellIdList = NpcFight.GetNpcSpell(npcFight, SpellType.ST_AOYI);
				}
			}
			OnPassiveSpellOrNpcXinfaChange(null, newSpellIdList);
			List<long> newXinfaIdList = new List<long>();
			if (m_UnitEntity.IsRandomNpc() || m_UnitEntity.IsNotRandomNpcRandomSpellAndNoNpcFight() || (TeamManager.Instance != null && TeamManager.Instance.IsInPlayerTeam(m_UnitEntity.guid)))
			{
				newXinfaIdList = GetEquipSpell(SpellType.ST_GONGTI, curTaoluType);
			}
			else
			{
				NpcFight npcFight2 = NpcFight.GetNpcFight(m_UnitEntity.protoGuid);
				if (npcFight2 != null)
				{
					newXinfaIdList = NpcFight.GetNpcSpell(npcFight2, SpellType.ST_GONGTI);
				}
			}
			OnCurUseXinfaChange(null, newXinfaIdList);
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
		}
		OnSpellChanged();
	}

	public void OnNpcXinfaAvaiable()
	{
		if (m_UnitEntity != null && !(m_UnitEntity.m_UnitController == null))
		{
			WorldManager.Instance.IsPlayer(m_UnitEntity.guid);
		}
	}

	public void SynthesisSpell(long spellId)
	{
		if (!IsSynthesisSpell(spellId))
		{
			m_SynthesisSpellId.Add(spellId);
		}
	}

	public bool IsSynthesisSpell(long spellId)
	{
		return m_SynthesisSpellId.Contains(spellId);
	}

	public void LearnSpell(long spellId)
	{
		if (IsLearntSpell(spellId))
		{
			return;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null)
		{
			AddLearntSpell(spellProtype.spellType, spellId);
			ModifyListenerSpell(spellId, bAdd: true);
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy && LearnViewNew.Instance.isShowNpc)
			{
				MPEventArgs args = new MPEventArgs(MPETypes.LEARN_SPELL);
				MPEventManager.Instance.AddNewEventImmediately(args);
			}
			else if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				MPEventArgs args2 = new MPEventArgs(MPETypes.LEARN_SPELL, (ulong)m_UnitEntity.guid);
				MPEventManager.Instance.AddNewEvent(args2);
				HintUILayer.Instance.PopGetItemMsg(SpellPrototype.GetNameStr(spellProtype.id, mbUseQualityColor: true, mbShowSpellJingJie: true) ?? "", LocalString.learnt4);
			}
		}
	}

	public void RemoveSpell(long spellId)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null && HasLearntSpell(spellProtype.spellType, spellId))
		{
			RemoveLearntSpell(spellProtype.spellType, spellId);
			ModifyListenerSpell(spellId, bAdd: false);
		}
	}

	public void RemoveSpellByMiJi(long itemId)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return;
		}
		List<MiJiPage> pageListByGroupId = MiJiPage.GetPageListByGroupId(int.Parse(itemPrototype.miscvalue1));
		SpellPrototype spellPrototype = null;
		List<List<long>> list = new List<List<long>>();
		foreach (MiJiPage item in pageListByGroupId)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(item.misvalue);
			if (spellPrototype == null || !HasLearntSpell(spellPrototype.spellType, spellPrototype.id))
			{
				continue;
			}
			list = GetLianZhaoInfo(spellPrototype.spellType);
			bool flag = false;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					for (int j = 0; j < list[i].Count; j++)
					{
						if (flag)
						{
							list[i][j] = 0L;
						}
						else if (spellPrototype.id == list[i][j])
						{
							flag = true;
							if (j == 0)
							{
								list[i].Clear();
								list[i].Add(-1L);
								break;
							}
						}
					}
					if (flag)
					{
						SetLianZhaoInfo(spellPrototype.spellType, i, list[i]);
						break;
					}
				}
			}
			if (!flag && IsEquipSpell((TAOLU_TYPE)spellPrototype.taoluType, spellPrototype))
			{
				UnEquipSpell(spellPrototype.id);
			}
			RemoveLearntSpell(spellPrototype.spellType, spellPrototype.id);
			ModifyListenerSpell(spellPrototype.id, bAdd: false);
		}
	}

	public bool IsLearntSpell(long spellId)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return false;
		}
		if (HasLearntSpell(spellProtype.spellType, spellId))
		{
			return spellProtype.CanManuallyEquip();
		}
		return false;
	}

	public List<UIItemData> GetLearntSkill()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (VirtualSpellPlayerSteal item in virtualSpellsPlayerSteal)
		{
			MiJiSpellItemData miJiSpellItemData = new MiJiSpellItemData();
			miJiSpellItemData.spellId = item.spellId;
			miJiSpellItemData.item = null;
			list.Add(miJiSpellItemData);
		}
		return list;
	}

	public List<UIItemData> GetNpcFightSpellByType(SpellType spellType)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return list;
		}
		List<long> npcSpell = NpcFight.GetNpcSpell(m_UnitEntity.m_NpcFight, spellType);
		for (int i = 0; i < npcSpell.Count; i++)
		{
			LearnSpell(npcSpell[i]);
			MiJiSpellItemData miJiSpellItemData = new MiJiSpellItemData();
			miJiSpellItemData.spellId = npcSpell[i];
			miJiSpellItemData.item = null;
			list.Add(miJiSpellItemData);
		}
		return list;
	}

	public List<UIItemData> GetNoFightNpcSpellByType(SpellType spellType)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return list;
		}
		List<long> list2 = new List<long>();
		foreach (KeyValuePair<int, List<long>> noFightNpcInitSpellId in noFightNpcInitSpellIdList)
		{
			if (noFightNpcInitSpellId.Key == (int)spellType)
			{
				list2 = noFightNpcInitSpellId.Value;
			}
		}
		if (list2.Count > 0)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				LearnSpell(list2[i]);
				MiJiSpellItemData miJiSpellItemData = new MiJiSpellItemData();
				miJiSpellItemData.spellId = list2[i];
				miJiSpellItemData.item = null;
				list.Add(miJiSpellItemData);
			}
			return list;
		}
		return list;
	}

	public VirtualSpellPlayerSteal GetVirtualSpellPlayerStealBySpellId(long spellId)
	{
		foreach (VirtualSpellPlayerSteal item in virtualSpellsPlayerSteal)
		{
			if (item.spellId == spellId)
			{
				return item;
			}
		}
		return null;
	}

	public bool IsEquipSpell(TAOLU_TYPE taoluType, SpellPrototype spellProto)
	{
		return GetEquipSpellIndex(taoluType, spellProto) != -1;
	}

	public List<long> GetLearntSpellByType(SpellType _spellType)
	{
		List<long> list = new List<long>();
		if (m_learntSpellIdDic != null)
		{
			m_learntSpellIdDic.TryGetValue((int)_spellType, out var value);
			if (value != null)
			{
				foreach (long item in value)
				{
					if (SpellPrototype.GetSpellProtype(item) != null)
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	public List<long> GetLearntSpellByType(SpellType _spellType, TAOLU_TYPE _taoluType)
	{
		List<long> list = new List<long>();
		if (m_learntSpellIdDic != null)
		{
			m_learntSpellIdDic.TryGetValue((int)_spellType, out var value);
			if (value != null)
			{
				foreach (long item in value)
				{
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item);
					if (spellProtype != null)
					{
						if (_taoluType == TAOLU_TYPE.TAOLU_NULL)
						{
							list.Add(item);
						}
						else if (spellProtype.taoluType == (int)_taoluType)
						{
							list.Add(item);
						}
					}
				}
			}
		}
		return list;
	}

	public void UnEquipSpell(long spellId)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return;
		}
		if (HasLearntSpell(spellProtype.spellType, spellId))
		{
			RemoveLearntSpell(spellProtype.spellType, spellId);
			ModifyListenerSpell(spellId, bAdd: false);
		}
		new List<long>();
		MiJiPage miJiPage = null;
		foreach (MiJiPage item in MiJiPage.GetPageListByGroupId(999L))
		{
			if (spellId == item.misvalue)
			{
				miJiPage = item;
			}
		}
		if (miJiPage != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.RemoveStealMiJi(miJiPage.id);
			MiJiPage.mTemplateList.Remove(miJiPage.id);
		}
		Dictionary<int, Dictionary<int, List<long>>> equipSpellIdList = getEquipSpellIdList(bCanCreate: true);
		for (int i = 0; i <= 5; i++)
		{
			if (i == 4)
			{
				continue;
			}
			int equipSpellIndex = GetEquipSpellIndex((TAOLU_TYPE)i, spellProtype);
			if (equipSpellIndex == -1)
			{
				continue;
			}
			equipSpellIdList[spellProtype.spellType][i][equipSpellIndex] = 0L;
			if (i == (int)curTaoluType)
			{
				switch ((SpellType)spellProtype.spellType)
				{
				case SpellType.ST_GONGTI:
					OnCurUseXinfaChange(new List<long> { spellId }, new List<long> { 0L });
					break;
				case SpellType.ST_AOYI:
					OnPassiveSpellOrNpcXinfaChange(new List<long> { spellId }, new List<long> { 0L });
					break;
				}
				EventNotifyEquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)i);
			}
		}
	}

	public SpellPrototype HasSameSpellProto(SpellType _spellType, TAOLU_TYPE _taoluType, SpellPrototype spellProto)
	{
		if (spellProto == null)
		{
			return null;
		}
		long num = spellProto.id;
		if (SpellPrototype.IsVirtualSpell(num))
		{
			num = spellProto.parentSpellProtoId;
		}
		if (num == 0L)
		{
			return null;
		}
		getEquipSpellIdList(bCanCreate: false).TryGetValue((int)_spellType, out var value);
		if (value.TryGetValue((int)_taoluType, out var value2))
		{
			foreach (long item in value2)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item);
				if (spellProtype == spellProto)
				{
					continue;
				}
				if (SpellPrototype.IsVirtualSpell(item))
				{
					if (spellProtype.parentSpellProtoId == num)
					{
						return spellProtype;
					}
				}
				else if (item == num)
				{
					return spellProtype;
				}
			}
		}
		return null;
	}

	private void CheckEquipSpellCondition(SpellType spellType, TAOLU_TYPE taoluType, long unEquipSpellId)
	{
		List<long> list = getEquipSpellIdList(bCanCreate: true)[(int)spellType][(int)taoluType];
		for (int num = list.Count - 1; num >= 0; num--)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(list[num]);
			if (spellProtype != null && spellProtype.equipcondtion != null)
			{
				bool flag = false;
				int[] equipcondtion = spellProtype.equipcondtion;
				for (int i = 0; i < equipcondtion.Length; i++)
				{
					if (equipcondtion[i] == unEquipSpellId)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list.RemoveAt(num);
				}
			}
		}
	}

	public List<List<long>> GetLianZhaoInfo(int taoluType, bool bCanCreate = false)
	{
		List<List<long>> taoLu = GetTaoLu((TAOLU_TYPE)taoluType, bCanCreate);
		if (taoLu != null)
		{
			List<List<long>> list = new List<List<long>>();
			for (int i = 0; i < taoLu.Count; i++)
			{
				long equipSpell = GetEquipSpell(SpellType.ST_ZHAOSHI, (TAOLU_TYPE)taoluType, i);
				List<long> list2 = new List<long> { equipSpell };
				list2.AddRange(taoLu[i]);
				list.Add(list2);
			}
			return list;
		}
		return null;
	}

	public bool SetLianZhaoInfo(int taoluType, int index, List<long> lianZhaoSpellIds)
	{
		if (lianZhaoSpellIds[0] == -1)
		{
			EquipSpell(SpellType.ST_ZHAOSHI, (TAOLU_TYPE)taoluType, index, -1L, isUiOperate: true);
			GetTaoLu((TAOLU_TYPE)taoluType, bCreate: false)?[index].Clear();
			return true;
		}
		if (index >= 4 || index < 0)
		{
			return false;
		}
		if (lianZhaoSpellIds == null || lianZhaoSpellIds.Count > 5 || lianZhaoSpellIds.Count == 0)
		{
			return false;
		}
		if ((from id in lianZhaoSpellIds
			where id != 0
			group id by id).Any((IGrouping<long, long> g) => g.Count() > 1))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("要配置的连招技能存在重复");
			}
			return false;
		}
		foreach (long lianZhaoSpellId in lianZhaoSpellIds)
		{
			if (lianZhaoSpellId <= 0)
			{
				continue;
			}
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(lianZhaoSpellId);
			if (spellProtype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("技能id不存在:" + lianZhaoSpellId);
				}
				return false;
			}
			if (spellProtype.spellType != 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("只能配置招式");
				}
				return false;
			}
			if (spellProtype.postCastDelay < 0f)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("配置的技能没有后摇");
				}
				return false;
			}
		}
		List<List<long>> taoLu = GetTaoLu((TAOLU_TYPE)taoluType, bCreate: true);
		for (int num = 0; num < taoLu.Count; num++)
		{
			if (num == index)
			{
				continue;
			}
			long num2 = 0L;
			for (int num3 = 0; num3 < lianZhaoSpellIds.Count; num3++)
			{
				num2 = lianZhaoSpellIds[num3];
				if (num2 > 0 && ((num3 > 0 && num2 == GetEquipSpell(SpellType.ST_ZHAOSHI, (TAOLU_TYPE)taoluType, num)) || taoLu[num].Contains(num2)))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("要配置的连招技能与其他连招id:{0}存在重复", num2);
					}
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillrepeat);
					return false;
				}
			}
		}
		long spellId = lianZhaoSpellIds[0];
		lianZhaoSpellIds.RemoveAt(0);
		taoLu[index] = lianZhaoSpellIds;
		EquipSpell(SpellType.ST_ZHAOSHI, (TAOLU_TYPE)taoluType, index, spellId);
		return true;
	}

	public bool IsSpellInLianZhao(int taoLuType, long spellId)
	{
		List<List<long>> taoLu = GetTaoLu((TAOLU_TYPE)taoLuType, bCreate: false);
		if (taoLu == null)
		{
			return false;
		}
		foreach (List<long> item in taoLu)
		{
			if (item == null || item.Count <= 0)
			{
				continue;
			}
			foreach (long item2 in item)
			{
				if (item2 == spellId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool EquipSpell(SpellType spellType, TAOLU_TYPE taoluType, int slotIndex, long spellId, bool isUiOperate = false)
	{
		Dictionary<int, Dictionary<int, List<long>>> equipSpellIdList = getEquipSpellIdList(bCanCreate: true);
		if (spellId == -1)
		{
			if (taoluType == curTaoluType)
			{
				switch (spellType)
				{
				case SpellType.ST_GONGTI:
					OnCurUseXinfaChange(new List<long> { equipSpellIdList[(int)spellType][(int)taoluType][slotIndex] }, new List<long> { 0L });
					break;
				case SpellType.ST_AOYI:
					OnPassiveSpellOrNpcXinfaChange(new List<long> { equipSpellIdList[(int)spellType][(int)taoluType][slotIndex] }, new List<long> { 0L });
					break;
				}
			}
			equipSpellIdList[(int)spellType][(int)taoluType][slotIndex] = 0L;
			EventNotifyEquipSpell(spellType, taoluType, isUiOperate);
			OnSpellChanged();
			return true;
		}
		if (slotIndex == -1)
		{
			return false;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("要装备的技能id:{0}不存在", spellId);
			}
			return false;
		}
		if (spellProtype.spellType != (int)spellType)
		{
			return false;
		}
		if (spellProtype.taoluType != (int)taoluType && taoluType != TAOLU_TYPE.TAOLU_TONGYONG && spellProtype.taoluType != 4)
		{
			return false;
		}
		LearnSpell(spellId);
		if (!equipSpellIdList[(int)spellType].ContainsKey((int)taoluType))
		{
			equipSpellIdList[(int)spellType].Add((int)taoluType, new List<long>());
		}
		int equipSpellIndex = GetEquipSpellIndex(taoluType, spellProtype);
		if (equipSpellIndex == slotIndex)
		{
			return false;
		}
		bool flag = false;
		if (equipSpellIndex != -1)
		{
			equipSpellIdList[(int)spellType][(int)taoluType][equipSpellIndex] = 0L;
			if (spellType == SpellType.ST_ZHAOSHI)
			{
				GetTaoLu(taoluType, bCreate: false)?[equipSpellIndex].Clear();
			}
			flag = true;
		}
		long equipSpell = GetEquipSpell(spellType, taoluType, slotIndex);
		if (equipSpell > 0 && !flag)
		{
			equipSpellIdList[(int)spellType][(int)taoluType][slotIndex] = 0L;
			CheckEquipSpellCondition(spellType, taoluType, equipSpell);
		}
		if (taoluType == curTaoluType)
		{
			switch (spellType)
			{
			case SpellType.ST_GONGTI:
				OnCurUseXinfaChange(new List<long> { equipSpell }, new List<long> { spellId });
				break;
			case SpellType.ST_AOYI:
				OnPassiveSpellOrNpcXinfaChange(new List<long> { equipSpell }, new List<long> { spellId });
				break;
			}
		}
		if (equipSpellIdList[(int)spellType][(int)taoluType].Count > slotIndex)
		{
			equipSpellIdList[(int)spellType][(int)taoluType][slotIndex] = spellId;
		}
		else
		{
			equipSpellIdList[(int)spellType][(int)taoluType].Add(spellId);
		}
		OnSpellChanged();
		EventNotifyEquipSpell(spellType, taoluType, isUiOperate);
		return true;
	}

	private void OnSpellChanged()
	{
		if (m_UnitEntity != null && m_UnitEntity.m_UnitController != null)
		{
			m_UnitEntity.m_UnitController.HandleAuraTriggerSpell(null, m_UnitEntity.m_UnitController, 2147483648L, (long)curTaoluType);
		}
	}

	public int GetFullLvSpellCount()
	{
		if (!equipedSpellIdList.ContainsKey(0))
		{
			return 0;
		}
		if (!equipedSpellIdList[0].ContainsKey((int)curTaoluType))
		{
			return 0;
		}
		int num = 0;
		foreach (long item in equipedSpellIdList[0][(int)curTaoluType])
		{
			if (!MiJi_graph.allNodeInfoDic.ContainsKey(item))
			{
				continue;
			}
			bool flag = true;
			foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[item])
			{
				if (m_UnitEntity.m_MiJiMgr.m_graphMgr.IsNodeCanShow(item2.nodeId) && !m_UnitEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.nodeId))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return num;
	}

	private Dictionary<int, Dictionary<int, List<long>>> getEquipSpellIdList(bool bCanCreate)
	{
		if (equipedSpellIdList.Count == 0 && bCanCreate)
		{
			initEquipSpell();
		}
		return equipedSpellIdList;
	}

	private void initEquipSpell()
	{
		equipedSpellIdList = new Dictionary<int, Dictionary<int, List<long>>>();
		for (int i = 0; i < 3; i++)
		{
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				switch ((SpellType)i)
				{
				case SpellType.ST_ZHAOSHI:
				{
					Dictionary<int, List<long>> dictionary3 = new Dictionary<int, List<long>>();
					for (int l = 0; l <= 5; l++)
					{
						if (l != 4)
						{
							dictionary3.Add(l, new List<long>());
						}
					}
					equipedSpellIdList.Add(i, dictionary3);
					break;
				}
				case SpellType.ST_AOYI:
				{
					Dictionary<int, List<long>> dictionary2 = new Dictionary<int, List<long>>();
					for (int k = 0; k <= 5; k++)
					{
						if (k != 4)
						{
							dictionary2.Add(k, new List<long>());
						}
					}
					equipedSpellIdList.Add(i, dictionary2);
					break;
				}
				case SpellType.ST_GONGTI:
				{
					Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
					for (int j = 0; j <= 5; j++)
					{
						if (j != 4)
						{
							dictionary.Add(j, new List<long>());
						}
					}
					equipedSpellIdList.Add(i, dictionary);
					break;
				}
				}
			}
			else
			{
				equipedSpellIdList.Add(i, new Dictionary<int, List<long>>());
			}
		}
	}

	public void ClearEquipSpell()
	{
		equipedSpellIdList = new Dictionary<int, Dictionary<int, List<long>>>();
	}

	public List<long> GetAllDesignTypeSpell(int designType)
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<int, List<long>> item in getEquipSpellIdList(bCanCreate: true)[0])
		{
			foreach (long item2 in item.Value)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item2);
				if (spellProtype != null && spellProtype.designType == designType && (m_UnitEntity == null || !(m_UnitEntity.m_UnitController != null) || !m_UnitEntity.m_UnitController.IsInCoolDown(spellProtype.id)))
				{
					list.Add(spellProtype.id);
				}
			}
		}
		if (m_UnitEntity.IsRandomNpc())
		{
			MenPaiRdm infoById = MenPaiRdm.GetInfoById(m_UnitEntity.genreid);
			if (infoById != null && infoById.spellContainerRdm != 0)
			{
				NpcSpellContainer infoById2 = NpcSpellContainer.GetInfoById(infoById.spellContainerRdm);
				if (infoById2 != null && infoById2.spellIdList != null)
				{
					for (int i = 0; i < infoById2.spellIdList.Length; i++)
					{
						SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(infoById2.spellIdList[i]);
						if (spellProtype2 != null && spellProtype2.designType == designType && (m_UnitEntity == null || !(m_UnitEntity.m_UnitController != null) || !m_UnitEntity.m_UnitController.IsInCoolDown(spellProtype2.id)))
						{
							list.Add(spellProtype2.id);
						}
					}
				}
			}
		}
		return list;
	}

	public SpellPrototype GetCurXinFa()
	{
		List<long> equipSpell = GetEquipSpell(SpellType.ST_GONGTI, curTaoluType, mbIncludeZero: false);
		if (equipSpell.Count == 0)
		{
			return null;
		}
		return SpellPrototype.GetSpellProtype(equipSpell[0]);
	}

	public List<long> GetAllUseSpell()
	{
		List<long> list = new List<long>();
		for (int i = 0; i <= 5; i++)
		{
			if (i != 4)
			{
				list.AddRange(GetEquipSpell(SpellType.ST_ZHAOSHI, (TAOLU_TYPE)i, mbIncludeZero: false));
			}
		}
		return list;
	}

	public List<long> GetEquipSpell(SpellType _spellType, TAOLU_TYPE _taoluType, bool mbIncludeZero = true)
	{
		List<long> list = new List<long>();
		Dictionary<int, Dictionary<int, List<long>>> equipSpellIdList = getEquipSpellIdList(bCanCreate: true);
		if (equipSpellIdList.ContainsKey((int)_spellType) && equipSpellIdList[(int)_spellType].ContainsKey((int)_taoluType))
		{
			foreach (long item in equipSpellIdList[(int)_spellType][(int)_taoluType])
			{
				if (mbIncludeZero || item != 0L)
				{
					list.Add(item);
				}
			}
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				switch (_spellType)
				{
				case SpellType.ST_ZHAOSHI:
					if (list.Count > 4 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("主角的招式超过了4个上限");
					}
					if (mbIncludeZero)
					{
						for (int k = list.Count; k < 4; k++)
						{
							list.Add(0L);
						}
					}
					break;
				case SpellType.ST_AOYI:
					if (list.Count > 3 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("主角的奥义超过了3个上限");
					}
					if (mbIncludeZero)
					{
						for (int j = list.Count; j < 3; j++)
						{
							list.Add(0L);
						}
					}
					break;
				case SpellType.ST_GONGTI:
					if (list.Count > 1 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("主角的功体超过了1个上限");
					}
					if (mbIncludeZero)
					{
						for (int i = list.Count; i < 1; i++)
						{
							list.Add(0L);
						}
					}
					break;
				}
			}
		}
		return list;
	}

	public int GetTypeCount(SpellType _spellType, TAOLU_TYPE _taoluType)
	{
		List<long> value = new List<long>();
		if (getEquipSpellIdList(bCanCreate: true).TryGetValue((int)_spellType, out var value2) && value2 != null && value2.TryGetValue((int)_taoluType, out value) && value != null)
		{
			return value.Count;
		}
		return 0;
	}

	public long GetEquipSpell(SpellType _spellType, TAOLU_TYPE _taoluType, int _slotIndex)
	{
		long result = 0L;
		List<long> value = new List<long>();
		Dictionary<int, Dictionary<int, List<long>>> equipSpellIdList = getEquipSpellIdList(bCanCreate: false);
		if (_slotIndex >= 0 && equipSpellIdList.TryGetValue((int)_spellType, out var value2) && value2 != null && value2.TryGetValue((int)_taoluType, out value) && value != null && _slotIndex < value.Count)
		{
			result = value[_slotIndex];
		}
		return result;
	}

	public int GetEquipSpellIndex(TAOLU_TYPE taoluType, SpellPrototype spellPrototype)
	{
		int result = -1;
		if (spellPrototype == null)
		{
			return result;
		}
		Dictionary<int, Dictionary<int, List<long>>> equipSpellIdList = getEquipSpellIdList(bCanCreate: false);
		if (equipSpellIdList[spellPrototype.spellType].ContainsKey((int)taoluType) && equipSpellIdList[spellPrototype.spellType][(int)taoluType].Contains(spellPrototype.id))
		{
			result = equipSpellIdList[spellPrototype.spellType][(int)taoluType].IndexOf(spellPrototype.id);
		}
		return result;
	}

	public bool IsSpellActive(SpellPrototype spellProto)
	{
		if (spellProto.listenerSpellId == 0 && !IsEquipSpell(curTaoluType, spellProto))
		{
			return false;
		}
		return GetSavedSpellInfo(spellProto.id)?.IsActive() ?? true;
	}

	public bool IsSpellEnoughMp(long spellId)
	{
		return GetSavedSpellInfo(spellId)?.IsEnoughMp() ?? true;
	}

	public SpellInfo GetSavedSpellInfo(long spellId)
	{
		SpellInfo result = null;
		foreach (SpellInfo item in savedSpellInfo)
		{
			if (item.spellId == spellId)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public void Cast(SpellPrototype spellProto, bool isLianZhao)
	{
		if (IsEquipSpell(curTaoluType, spellProto) || isLianZhao)
		{
			SpellInfo spellInfo = GetSavedSpellInfo(spellProto.id);
			if (spellInfo == null)
			{
				spellInfo = new SpellInfo();
				spellInfo.spellId = spellProto.id;
				savedSpellInfo.Add(spellInfo);
			}
			spellInfo.Cost(m_UnitEntity.m_UnitController);
		}
	}

	private void OnPassiveSpellOrNpcXinfaChange(List<long> oldSpellIdList, List<long> newSpellIdList)
	{
		NpcEntity unitEntity = m_UnitEntity;
		if (unitEntity == null || !(unitEntity.m_UnitController != null))
		{
			return;
		}
		if (oldSpellIdList != null)
		{
			foreach (long oldSpellId in oldSpellIdList)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(oldSpellId);
				if (spellProtype == null)
				{
					continue;
				}
				for (int i = 0; i < spellProtype.effectValue.Length; i++)
				{
					if (spellProtype.effectValue[i] != 0L)
					{
						unitEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(spellProtype.effectValue[i], unitEntity.m_UnitController, forceRemove: true);
					}
				}
			}
		}
		foreach (long newSpellId in newSpellIdList)
		{
			SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(newSpellId);
			if (spellProtype2 == null)
			{
				continue;
			}
			for (int j = 0; j < spellProtype2.effectValue.Length; j++)
			{
				if (spellProtype2.effectValue[j] != 0L)
				{
					unitEntity.m_UnitController.CastEffect(spellProtype2.effectValue[j], null, 0L);
				}
			}
		}
		if (unitEntity.m_AttriManager != null)
		{
			unitEntity.m_AttriManager.SetDirty();
		}
	}

	public void OnCurUseXinfaChange(List<long> oldXinfaIdList, List<long> newXinfaIdList)
	{
		NpcEntity unitEntity = m_UnitEntity;
		if (unitEntity == null || !(unitEntity.m_UnitController != null))
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			if (oldXinfaIdList != null)
			{
				foreach (long oldXinfaId in oldXinfaIdList)
				{
					if (SpellPrototype.GetSpellProtype(oldXinfaId) == null || !unitEntity.m_MiJiMgr.m_graphMgr.m_DirSpellEffect.TryGetValue(oldXinfaId, out var value))
					{
						continue;
					}
					foreach (KeyValuePair<int, List<int>> item in value)
					{
						unitEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(item.Key, unitEntity.m_UnitController, forceRemove: true);
					}
				}
			}
			foreach (long newXinfaId in newXinfaIdList)
			{
				if (SpellPrototype.GetSpellProtype(newXinfaId) == null || !unitEntity.m_MiJiMgr.m_graphMgr.m_DirSpellEffect.TryGetValue(newXinfaId, out var value2))
				{
					continue;
				}
				foreach (KeyValuePair<int, List<int>> item2 in value2)
				{
					unitEntity.m_UnitController.CastEffect(item2.Key, null, 0L);
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
		}
		else
		{
			OnPassiveSpellOrNpcXinfaChange(oldXinfaIdList, newXinfaIdList);
		}
	}

	public bool WillLockTaoLuTeJi()
	{
		if (WorldManager.Instance.m_PlayerEntity.GetNpcTalents() != null && WorldManager.Instance.m_PlayerEntity.GetNpcTalents().Contains(502))
		{
			return false;
		}
		return true;
	}

	public void ChangeSpellTaoLu(TAOLU_TYPE taoluType, bool autoUseBestWeapon = true, bool showPop = true, bool forceChange = false)
	{
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) || curTaoluType == taoluType)
		{
			return;
		}
		CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
		if (IsChangeSpellTaoLuInCD() && !forceChange)
		{
			commonTipView.ItemUseResultPop.ShowPop(LocalString.switchincd);
			return;
		}
		if (autoUseBestWeapon)
		{
			List<Item> presetWeaponItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetWeaponItems();
			Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
			foreach (Item item3 in presetWeaponItems)
			{
				dictionary[(int)item3.GetEquip().subTypeId] = item3;
			}
			Item item = null;
			if (taoluType == TAOLU_TYPE.TAOLU_JIAN)
			{
				item = m_UnitEntity.m_itemStorage.GetBestWeapon(ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START);
				if (dictionary.ContainsKey(0))
				{
					item = dictionary[0];
				}
			}
			if (taoluType == TAOLU_TYPE.TAOLU_DAO)
			{
				item = m_UnitEntity.m_itemStorage.GetBestWeapon(ItemEquip.EQUIP_SUBTYPE.ES_DAO);
				if (dictionary.ContainsKey(1))
				{
					item = dictionary[1];
				}
			}
			if (taoluType == TAOLU_TYPE.TAOLU_QIANG)
			{
				item = m_UnitEntity.m_itemStorage.GetBestWeapon(ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN);
				if (dictionary.ContainsKey(2))
				{
					item = dictionary[2];
				}
			}
			if (taoluType == TAOLU_TYPE.TAOLU_QUAN)
			{
				item = m_UnitEntity.m_itemStorage.GetBestWeapon(ItemEquip.EQUIP_SUBTYPE.ES_BO_JI);
				if (dictionary.ContainsKey(3))
				{
					item = dictionary[3];
				}
			}
			if (taoluType == TAOLU_TYPE.TAOLU_ANQI)
			{
				item = m_UnitEntity.m_itemStorage.GetBestWeapon(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
				if (dictionary.ContainsKey(5))
				{
					item = dictionary[5];
				}
			}
			if (taoluType != TAOLU_TYPE.TAOLU_QUAN && item == null)
			{
				commonTipView.ItemUseResultPop.ShowPop(LocalString.noweapon);
				return;
			}
			List<long> equipSpell = GetEquipSpell(SpellType.ST_GONGTI, curTaoluType, mbIncludeZero: false);
			List<long> equipSpell2 = GetEquipSpell(SpellType.ST_GONGTI, taoluType, mbIncludeZero: false);
			OnCurUseXinfaChange(equipSpell, equipSpell2);
			List<long> equipSpell3 = GetEquipSpell(SpellType.ST_AOYI, curTaoluType, mbIncludeZero: false);
			List<long> equipSpell4 = GetEquipSpell(SpellType.ST_AOYI, taoluType, mbIncludeZero: false);
			OnPassiveSpellOrNpcXinfaChange(equipSpell3, equipSpell4);
			curTaoluType = taoluType;
			Item item2 = m_UnitEntity.m_itemStorage.m_ItemLocker[0];
			if (taoluType == TAOLU_TYPE.TAOLU_QUAN && item == null)
			{
				if (item2 != null && item2.GetEquip().subTypeId != 3)
				{
					m_UnitEntity.m_itemStorage.EquipItem(item2, bOn: false, -1, mbRemove: false, 0L);
				}
			}
			else if (item != null && item != item2)
			{
				m_UnitEntity.m_itemStorage.EquipItem(item, bOn: true, 0, mbRemove: false, 0L);
			}
		}
		else
		{
			List<long> equipSpell5 = GetEquipSpell(SpellType.ST_GONGTI, curTaoluType, mbIncludeZero: false);
			List<long> equipSpell6 = GetEquipSpell(SpellType.ST_GONGTI, taoluType, mbIncludeZero: false);
			OnCurUseXinfaChange(equipSpell5, equipSpell6);
			List<long> equipSpell7 = GetEquipSpell(SpellType.ST_AOYI, curTaoluType, mbIncludeZero: false);
			List<long> equipSpell8 = GetEquipSpell(SpellType.ST_AOYI, taoluType, mbIncludeZero: false);
			OnPassiveSpellOrNpcXinfaChange(equipSpell7, equipSpell8);
			curTaoluType = taoluType;
		}
		RefreshBaoWu(taoluType);
		m_ChangeSpellCDTimer = GetSwitchTaoLuCD();
		EventNotifyEquipSpell(SpellType.ST_ZHAOSHI, taoluType);
		EventNotifyEquipSpell(SpellType.ST_AOYI, taoluType);
		EventNotifyEquipSpell(SpellType.ST_GONGTI, taoluType);
		EventNotifyEquipLianZhao(taoluType);
		if (showPop)
		{
			string arg = LocalString.fist;
			switch (curTaoluType)
			{
			case TAOLU_TYPE.TAOLU_JIAN:
				arg = LocalString.sword;
				break;
			case TAOLU_TYPE.TAOLU_DAO:
				arg = LocalString.knife;
				break;
			case TAOLU_TYPE.TAOLU_QIANG:
				arg = LocalString.attriName_qianggun;
				break;
			case TAOLU_TYPE.TAOLU_ANQI:
				arg = LocalString.attriName_anqi;
				break;
			}
			commonTipView.ItemUseResultPop.ShowPop(string.Format(LocalString.switchsuccess, arg));
		}
		MPEventManager.Instance.AddNewEventImmediately(MPETypes.SWITCH_TAOLU_SUCCESS);
		MonoSingleton<PlayerStatusUI>.Instance.RefreshWeaponIcon();
		MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_ZHAOSHI, curTaoluType);
		MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_AOYI, curTaoluType);
		MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_GONGTI, curTaoluType);
		WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiYuConditionCheck(NewConditionType.PlayerWeaponType);
		WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
		m_UnitEntity.m_AttriManager.SetDirty();
		try
		{
			if (!WillLockTaoLuTeJi() && PlayerController.Instance != null)
			{
				PlayerController.Instance.HandleAuraTriggerSpell(null, PlayerController.Instance, 8L, (long)curTaoluType);
			}
			OnSpellChanged();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void RefreshBaoWu(TAOLU_TYPE taoluType)
	{
		Item item = m_UnitEntity.m_itemStorage.m_ItemLocker[7];
		Item item2 = null;
		List<Item> presetBaoWuItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetBaoWuItems();
		Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
		foreach (Item item3 in presetBaoWuItems)
		{
			int useConditionWeaponType = item3.Proto_NOS().GetUseConditionWeaponType();
			dictionary[useConditionWeaponType] = item3;
		}
		item2 = ((!dictionary.ContainsKey((int)taoluType)) ? m_UnitEntity.m_itemStorage.GetBestBaoWu((ItemEquip.EQUIP_SUBTYPE)taoluType) : dictionary[(int)taoluType]);
		if (item2 == null)
		{
			if (item != null)
			{
				m_UnitEntity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
			}
		}
		else if (item2 != item)
		{
			m_UnitEntity.m_itemStorage.EquipItem(item2, bOn: true, 7, mbRemove: false, 0L);
		}
	}

	public float GetSwitchTaoLuCD()
	{
		return 6f;
	}

	public bool IsChangeSpellTaoLuInCD()
	{
		if (m_ChangeSpellCDTimer > 0f)
		{
			return true;
		}
		return false;
	}

	public void EventNotifyEquipSpell(SpellType spellType, TAOLU_TYPE taoluType, bool isUiOperate = false)
	{
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) || (isUiOperate && LearnViewNew.Instance.isShowNpc))
		{
			MPEventArgs e = new MPEventArgs(MPETypes.EQUIP_SPELL, (ulong)m_UnitEntity.guid);
			e.Params.Add(spellType);
			e.Params.Add(taoluType);
			MPEventManager.Instance.AddNewEvent(e);
			int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			int attriResult2 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			int attriResult3 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
			int attriResult4 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
			int attriResult5 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
			int attriResult6 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax);
			int attriResult7 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
			int attriResult8 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				LearnViewNew.Instance.npcEntity.m_WordEntryManager.ReCalWordEntry();
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.ReCalWordEntry();
			}
			m_UnitEntity.m_AttriManager.SetDirty();
			if (LearnViewNew.Instance != null && ((!LearnViewNew.Instance.isShowNpc && WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && PlayerController.Instance != null) || (LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null)))
			{
				int attriResult9 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				int attriResult10 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
				int attriResult11 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax);
				int attriResult12 = m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
				int value = Mathf.Clamp(1, (attriResult > attriResult9) ? attriResult9 : ((attriResult2 > attriResult9) ? attriResult : (attriResult9 - (attriResult2 - attriResult))), attriResult9);
				int value2 = Mathf.Clamp(1, (attriResult3 > attriResult10) ? attriResult10 : ((attriResult4 > attriResult10) ? attriResult3 : (attriResult10 - (attriResult4 - attriResult3))), attriResult10);
				int value3 = Mathf.Clamp(1, (attriResult5 > attriResult11) ? attriResult11 : ((attriResult6 > attriResult11) ? attriResult5 : (attriResult11 - (attriResult6 - attriResult5))), attriResult11);
				int value4 = Mathf.Clamp(1, (attriResult7 > attriResult12) ? attriResult12 : ((attriResult8 > attriResult12) ? attriResult7 : (attriResult12 - (attriResult8 - attriResult7))), attriResult12);
				m_UnitEntity.m_AttriManager.SetAttriField(AttriType.FieldHp, value);
				m_UnitEntity.m_AttriManager.SetAttriField(AttriType.FieldMp, value2);
				m_UnitEntity.m_AttriManager.SetAttriField(AttriType.FieldJingLi, value3);
				m_UnitEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, value4);
			}
		}
	}

	private void EventNotifyEquipLianZhao(TAOLU_TYPE taoluType)
	{
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			MPEventArgs e = new MPEventArgs(MPETypes.EQUIP_LIANZHAO, (ulong)m_UnitEntity.guid);
			e.Params.Add(taoluType);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	public bool EditMailRoleTaoLu(Dictionary<int, TAOLU_TYPE> newTaoluTypeDir)
	{
		m_ChangeTaoLuTypeDir.Clear();
		foreach (KeyValuePair<int, TAOLU_TYPE> item in newTaoluTypeDir)
		{
			m_ChangeTaoLuTypeDir.Add(item.Key, item.Value);
		}
		return true;
	}

	public void SwitchMainRoleTaoLu()
	{
		TAOLU_TYPE tAOLU_TYPE = curTaoluType;
		Item item = null;
		List<TAOLU_TYPE> list = new List<TAOLU_TYPE>();
		foreach (KeyValuePair<int, TAOLU_TYPE> item2 in m_ChangeTaoLuTypeDir)
		{
			if (item2.Value != TAOLU_TYPE.TAOLU_NULL)
			{
				list.Add(item2.Value);
			}
		}
		int num = 0;
		if (list.Count > 0)
		{
			while (true)
			{
				num++;
				if (num >= 10)
				{
					break;
				}
				if (num >= 5 && !list.Contains(TAOLU_TYPE.TAOLU_QUAN))
				{
					list.Add(TAOLU_TYPE.TAOLU_QUAN);
				}
				int num2 = -1;
				if (list.Contains(tAOLU_TYPE))
				{
					num2 = list.IndexOf(tAOLU_TYPE);
				}
				num2++;
				if (num2 >= list.Count)
				{
					num2 = 0;
				}
				tAOLU_TYPE = list[num2];
				item = GetTaoLuBestWeapon(tAOLU_TYPE);
				if (item != null)
				{
					ChangeSpellTaoLu(tAOLU_TYPE);
					break;
				}
				if (item == null)
				{
					if (tAOLU_TYPE == TAOLU_TYPE.TAOLU_QUAN)
					{
						ChangeSpellTaoLu(tAOLU_TYPE);
						break;
					}
					continue;
				}
				break;
			}
			return;
		}
		bool flag = false;
		do
		{
			tAOLU_TYPE = ((++tAOLU_TYPE < TAOLU_TYPE.TAOLU_ANQI) ? tAOLU_TYPE : TAOLU_TYPE.TAOLU_JIAN);
			item = GetTaoLuBestWeapon(tAOLU_TYPE);
			if (!flag && tAOLU_TYPE < TAOLU_TYPE.TAOLU_QUAN && item == null)
			{
				flag = true;
				Tools.ShowItemUsedPop(LocalString.noweapon2);
			}
			if (item != null && tAOLU_TYPE != TAOLU_TYPE.TAOLU_QUAN)
			{
				ChangeSpellTaoLu(tAOLU_TYPE);
				return;
			}
		}
		while (tAOLU_TYPE != TAOLU_TYPE.TAOLU_QUAN);
		ChangeSpellTaoLu(tAOLU_TYPE);
	}

	public int GetNextTaoLuIndex()
	{
		int num = 0;
		TAOLU_TYPE tAOLU_TYPE = curTaoluType;
		List<TAOLU_TYPE> list = new List<TAOLU_TYPE>();
		foreach (KeyValuePair<int, TAOLU_TYPE> item in m_ChangeTaoLuTypeDir)
		{
			if (item.Value != TAOLU_TYPE.TAOLU_NULL)
			{
				list.Add(item.Value);
			}
		}
		int num2 = 0;
		if (list.Count > 0)
		{
			Item taoLuBestWeapon;
			do
			{
				num2++;
				if (num2 >= 10)
				{
					return 0;
				}
				if (num2 >= 5 && !list.Contains(TAOLU_TYPE.TAOLU_QUAN))
				{
					list.Add(TAOLU_TYPE.TAOLU_QUAN);
				}
				num = -1;
				if (list.Contains(tAOLU_TYPE))
				{
					num = list.IndexOf(tAOLU_TYPE);
				}
				num++;
				if (num >= list.Count)
				{
					num = 0;
				}
				tAOLU_TYPE = list[num];
				taoLuBestWeapon = GetTaoLuBestWeapon(tAOLU_TYPE);
				if (taoLuBestWeapon != null)
				{
					return num;
				}
			}
			while (taoLuBestWeapon == null && tAOLU_TYPE != TAOLU_TYPE.TAOLU_QUAN);
		}
		else
		{
			while (true)
			{
				tAOLU_TYPE = ((++tAOLU_TYPE < TAOLU_TYPE.TAOLU_ANQI) ? tAOLU_TYPE : TAOLU_TYPE.TAOLU_JIAN);
				if (GetTaoLuBestWeapon(tAOLU_TYPE) != null && tAOLU_TYPE != TAOLU_TYPE.TAOLU_QUAN)
				{
					num = (int)tAOLU_TYPE;
					break;
				}
				if (tAOLU_TYPE == TAOLU_TYPE.TAOLU_QUAN)
				{
					num = (int)tAOLU_TYPE;
					break;
				}
			}
		}
		return num;
	}

	private Item GetTaoLuBestWeapon(TAOLU_TYPE taoLuType)
	{
		Item result = null;
		List<Item> presetWeaponItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetWeaponItems();
		Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
		foreach (Item item in presetWeaponItems)
		{
			dictionary[(int)item.GetEquip().subTypeId] = item;
		}
		if ((uint)taoLuType <= 2u || taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			result = m_UnitEntity.m_itemStorage.GetBestWeapon((ItemEquip.EQUIP_SUBTYPE)taoLuType);
		}
		if (dictionary.ContainsKey((int)taoLuType))
		{
			result = dictionary[(int)taoLuType];
		}
		return result;
	}

	public UpSpellType UpSpellAndBuff(SpellType spellType, ref long refSpellId)
	{
		UpSpellType result = UpSpellType.None;
		if (!m_UnitEntity.IsRandomNpc())
		{
			return result;
		}
		bool flag = false;
		for (int i = 0; i < virtualSpells.Count; i++)
		{
			VirtualSpell virtualSpell = virtualSpells[i];
			if (virtualSpell == null)
			{
				continue;
			}
			NpcSpellDynamic info = NpcSpellDynamic.GetInfo(virtualSpell.npcSpellDynamicId);
			if (info == null || info.spelltype != (int)spellType)
			{
				continue;
			}
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(info.protoSpellId);
			if (spellProtype == null)
			{
				continue;
			}
			List<long> list = new List<long>();
			List<int> list2 = new List<int>();
			switch (spellType)
			{
			case SpellType.ST_ZHAOSHI:
			case SpellType.ST_AOYI:
			{
				for (int l = 0; l < virtualSpell.effectList?.Count; l++)
				{
					if (virtualSpell.effectList[l].effectId != 0)
					{
						list.Add(virtualSpell.effectList[l].effectProtoId);
					}
				}
				if (list.Count >= info.effectCountMaxTiaoXi)
				{
					break;
				}
				foreach (int item3 in info.effectIdListTiaoXi)
				{
					if (!list.Contains(item3))
					{
						VirtualEffect item2 = NpcSpellDynamic.CreateOneVirtualEffect(item3, info);
						if (virtualSpell.effectList == null)
						{
							virtualSpell.effectList = new List<VirtualEffect>();
						}
						virtualSpell.effectList.Add(item2);
						flag = true;
						NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpell);
						break;
					}
				}
				break;
			}
			case SpellType.ST_GONGTI:
			{
				List<int> list3 = new List<int>();
				List<int> list4 = new List<int>();
				for (int j = 0; j < virtualSpell.effectList?.Count; j++)
				{
					if (virtualSpell.effectList[j].effectId != 0)
					{
						if (j < 3)
						{
							list.Add(virtualSpell.effectList[j].effectProtoId);
						}
						else
						{
							list2.Add(virtualSpell.effectList[j].effectProtoId);
						}
					}
					else if (j < 3)
					{
						list3.Add(j);
					}
					else
					{
						list4.Add(j);
					}
				}
				if (list3.Count > 0)
				{
					List<int> list5 = new List<int>();
					List<int> list6 = new List<int>();
					List<int> list7 = new List<int>();
					foreach (int item4 in info.effectIdListTiaoXi)
					{
						if (list.Contains(item4))
						{
							continue;
						}
						SpellEffect infoById = SpellEffect.GetInfoById(item4);
						if (infoById != null)
						{
							switch (infoById.quality)
							{
							case 1:
								list5.Add(item4);
								break;
							case 2:
								list6.Add(item4);
								break;
							case 3:
								list7.Add(item4);
								break;
							}
						}
					}
					int num = list3[0];
					switch (num)
					{
					case 0:
						if (list5.Count > 0)
						{
							int index3 = UnityEngine.Random.Range(0, list5.Count);
							VirtualEffect virtualEffect3 = NpcSpellDynamic.CreateOneVirtualEffect(list5[index3], info);
							virtualSpell.SetVirtualEffect(virtualEffect3, num);
							flag = true;
							NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpell);
						}
						break;
					case 1:
						if (list6.Count > 0)
						{
							int index = UnityEngine.Random.Range(0, list6.Count);
							VirtualEffect virtualEffect = NpcSpellDynamic.CreateOneVirtualEffect(list6[index], info);
							virtualSpell.SetVirtualEffect(virtualEffect, num);
							flag = true;
							NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpell);
						}
						break;
					case 2:
						if (list7.Count > 0)
						{
							int index2 = UnityEngine.Random.Range(0, list7.Count);
							VirtualEffect virtualEffect2 = NpcSpellDynamic.CreateOneVirtualEffect(list7[index2], info);
							virtualSpell.SetVirtualEffect(virtualEffect2, num);
							flag = true;
							NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpell);
						}
						break;
					default:
						if (Debuger.EnableLog)
						{
							Debuger.LogError("技能升级有错误");
						}
						break;
					}
				}
				if (!flag)
				{
					foreach (int item5 in info.effectIdListTeJi)
					{
						if (!list2.Contains(item5))
						{
							VirtualEffect item = NpcSpellDynamic.CreateOneVirtualEffect(item5, info);
							if (virtualSpell.effectList == null)
							{
								virtualSpell.effectList = new List<VirtualEffect>();
							}
							virtualSpell.effectList.Add(item);
							flag = true;
							NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpell);
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
				SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(virtualSpell.xinfaSpellId);
				if (spellProtype2 == null)
				{
					break;
				}
				for (int k = 0; k < spellProtype2.effectValue.Length; k++)
				{
					if (spellProtype2.effectValue[k] != 0L)
					{
						list.Add(spellProtype2.effectValue[k]);
					}
				}
				if (!NpcSpellDynamic.mTemplateXinfaYunGong.ContainsKey(spellProtype.xinfaSpell))
				{
					break;
				}
				NpcSpellDynamic npcSpellDynamic = NpcSpellDynamic.mTemplateXinfaYunGong[spellProtype.xinfaSpell];
				SpellPrototype spellProtype3 = SpellPrototype.GetSpellProtype(npcSpellDynamic.protoSpellId);
				if (list.Count - (spellProtype3.effectValue0StartIndex + 1) >= npcSpellDynamic.effectIdListXinfaSpell.Count)
				{
					break;
				}
				foreach (int item6 in npcSpellDynamic.effectIdListXinfaSpell)
				{
					if (!list.Contains(item6))
					{
						VirtualEffect virtualEffect4 = NpcSpellDynamic.CreateOneVirtualEffect(item6, npcSpellDynamic);
						SpellEffect infoById2 = SpellEffect.GetInfoById(virtualEffect4.effectProtoId);
						SpellEffect spellEffect = infoById2.ShallowCopy();
						spellEffect.id = virtualEffect4.effectId;
						spellEffect.effectAngle = virtualEffect4.angle;
						spellEffect.effectRange = virtualEffect4.range;
						spellEffect.virtualProEffectId = infoById2.id;
						SpellEffect.mTemplateList[spellEffect.id] = spellEffect;
						spellProtype2.effectValue[list.Count] = spellEffect.id;
						flag = true;
						break;
					}
				}
				break;
			}
			}
			if (flag)
			{
				result = UpSpellType.UpSpellBuff;
				refSpellId = virtualSpell.spellId;
				return result;
			}
		}
		int num2 = 0;
		List<int> list8 = new List<int>();
		for (int m = 0; m < virtualSpells.Count; m++)
		{
			VirtualSpell virtualSpell2 = virtualSpells[m];
			if (virtualSpell2 == null)
			{
				continue;
			}
			NpcSpellDynamic info2 = NpcSpellDynamic.GetInfo(virtualSpell2.npcSpellDynamicId);
			if (info2 != null && info2.spelltype == (int)spellType)
			{
				num2++;
				list8.Add(info2.id);
				if (spellType == SpellType.ST_GONGTI)
				{
					_ = virtualSpells[m];
				}
			}
		}
		if (!flag)
		{
			int num3 = 0;
			switch (spellType)
			{
			case SpellType.ST_ZHAOSHI:
				num3 = 9;
				break;
			case SpellType.ST_AOYI:
				num3 = 3;
				break;
			case SpellType.ST_GONGTI:
				num3 = 1;
				break;
			}
			if (num2 < num3)
			{
				flag = NpcSpellDynamic.GetOneNewSpellDynamic(m_UnitEntity, spellType, num2, mbUseHigherNpcJingJieLevel: false, list8);
			}
		}
		if (!flag)
		{
			List<int> list9 = new List<int>();
			List<int> list10 = new List<int>();
			int num4 = -1;
			bool mbUseHigherNpcJingJieLevel = false;
			for (int n = 0; n < list8.Count; n++)
			{
				NpcSpellDynamic info3 = NpcSpellDynamic.GetInfo(list8[n]);
				if (info3 != null)
				{
					int num5 = NpcSpellDynamic.GetJingjieList(info3).Max();
					if (num5 < m_UnitEntity.jingjieGangLevel)
					{
						list9.Add(n);
					}
					if (num5 == m_UnitEntity.jingjieGangLevel)
					{
						list10.Add(n);
					}
				}
			}
			if (list9.Count > 0)
			{
				num4 = list9[0];
				mbUseHigherNpcJingJieLevel = false;
			}
			else if (list10.Count > 0)
			{
				num4 = list10[0];
				mbUseHigherNpcJingJieLevel = true;
			}
			if (num4 != -1)
			{
				flag = NpcSpellDynamic.GetOneNewSpellDynamic(m_UnitEntity, spellType, num4, mbUseHigherNpcJingJieLevel, list8);
			}
		}
		if (flag)
		{
			result = UpSpellType.GetNewSpell;
			refSpellId = SpellPrototype.virtualSpellId;
		}
		return result;
	}

	public VirtualSpell GetVirtualSpellById(long virtualSpellId)
	{
		foreach (VirtualSpell virtualSpell in virtualSpells)
		{
			if (virtualSpell.spellId == virtualSpellId)
			{
				return virtualSpell;
			}
		}
		return null;
	}

	public void AddVirtualSpellPlayerSteal(VirtualSpell virtualSpell)
	{
		if (virtualSpell != null)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(virtualSpell.spellId);
			if (spellProtype != null)
			{
				VirtualSpellPlayerSteal virtualSpellPlayerSteal = new VirtualSpellPlayerSteal();
				virtualSpellPlayerSteal.spellId = virtualSpell.spellId;
				virtualSpellPlayerSteal.npcSpellDynamicId = virtualSpell.npcSpellDynamicId;
				virtualSpellPlayerSteal.effectList = virtualSpell.effectList;
				virtualSpellPlayerSteal.xinfaSpellId = virtualSpell.xinfaSpellId;
				virtualSpellPlayerSteal.slotIndex = virtualSpell.slotIndex;
				virtualSpellPlayerSteal.spellJingJie = virtualSpell.spellJingJie_NOS;
				virtualSpellPlayerSteal.m_WordEntryList = virtualSpell.m_WordEntryList_NOS;
				virtualSpellPlayerSteal.spellName = virtualSpell.spellName;
				virtualSpellPlayerSteal.taoluType = spellProtype.taoluType;
				virtualSpellPlayerSteal.pianxiang = spellProtype.pianxiang;
				virtualSpellsPlayerSteal.Add(virtualSpellPlayerSteal);
			}
		}
	}

	public void NoFightNpcFirstEnterPlayerTeam()
	{
		m_IsNoFightNpcFirstEnterPlayerTeam = false;
		Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
		foreach (KeyValuePair<int, Dictionary<int, List<long>>> equipSpellId in getEquipSpellIdList(bCanCreate: true))
		{
			if (equipSpellId.Value.ContainsKey((int)curTaoluType))
			{
				dictionary.Add(equipSpellId.Key, equipSpellId.Value[(int)curTaoluType]);
			}
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		noFightNpcInitSpellIdList.Clear();
		foreach (KeyValuePair<int, List<long>> item in dictionary)
		{
			noFightNpcInitSpellIdList.Add(item.Key, new List<long>());
			for (int i = 0; i < item.Value.Count; i++)
			{
				noFightNpcInitSpellIdList[item.Key].Add(item.Value[i]);
			}
		}
	}

	public List<long> GetNoFightNpcSpellId(SpellType spellType)
	{
		List<long> result = new List<long>();
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return result;
		}
		foreach (KeyValuePair<int, List<long>> noFightNpcInitSpellId in noFightNpcInitSpellIdList)
		{
			if (noFightNpcInitSpellId.Key == (int)spellType)
			{
				result = noFightNpcInitSpellId.Value;
			}
		}
		return result;
	}

	public void InitAddListenerSpell()
	{
		if (m_UnitEntity == null || m_learntSpellIdDic == null)
		{
			return;
		}
		m_learntSpellIdDic.TryGetValue(0, out var value);
		if (value != null)
		{
			Singleton<ListenerSpellManager>.Instance.ClearListener(m_UnitEntity.guid);
			for (int i = 0; i < value.Count; i++)
			{
				ModifyListenerSpell(value[i], bAdd: true);
			}
		}
	}

	private void ModifyListenerSpell(long spellId, bool bAdd)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null || spellProtype.listenerSpellId <= 0)
		{
			return;
		}
		ListenerSpellData listenerSpellData = ListenerSpellData.GetListenerSpellData(spellProtype.listenerSpellId);
		if (listenerSpellData != null)
		{
			if (bAdd)
			{
				Singleton<ListenerSpellManager>.Instance.AddSpellListener(m_UnitEntity.guid, spellProtype.id, listenerSpellData.id);
			}
			else
			{
				Singleton<ListenerSpellManager>.Instance.RemoveSpellListener(m_UnitEntity.guid, spellProtype.id, listenerSpellData.id);
			}
		}
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("m_learntSpell"))
		{
			m_learntSpellIdDic = JsonMapper.ToObject<Dictionary<int, List<long>>>(data["m_learntSpell"].ToString());
			bool flag = false;
			if (m_learntSpellIdDic != null)
			{
				foreach (KeyValuePair<int, List<long>> item in m_learntSpellIdDic)
				{
					if (item.Value != null && item.Value.Count > 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					m_learntSpellIdDic.Clear();
				}
			}
		}
		if (data.Keys.Contains("curTaolu"))
		{
			curTaoluType = (TAOLU_TYPE)(int)data["curTaolu"];
		}
		if (data.Keys.Contains("m_CurTaoLuZu"))
		{
			m_CurTaoLuZu = JsonMapper.ToObject<Dictionary<int, int>>(data["m_CurTaoLuZu"].ToString());
		}
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			if (data.Keys.Contains("equipedSpellIdList"))
			{
				equipedSpellIdList = JsonMapper.ToObject<Dictionary<int, Dictionary<int, List<long>>>>(data["equipedSpellIdList"].ToString());
			}
			if (data.Keys.Contains("m_ChangeTaoLuTypeDir"))
			{
				foreach (KeyValuePair<int, TAOLU_TYPE> item2 in JsonMapper.ToObject<Dictionary<int, TAOLU_TYPE>>(data["m_ChangeTaoLuTypeDir"].ToString()))
				{
					if (!m_ChangeTaoLuTypeDir.TryAdd(item2.Key, item2.Value))
					{
						m_ChangeTaoLuTypeDir[item2.Key] = item2.Value;
					}
				}
			}
			if (data.Keys.Contains("virtualSpellsPlayerSteal"))
			{
				virtualSpellsPlayerSteal = JsonMapper.ToObject<List<VirtualSpellPlayerSteal>>(data["virtualSpellsPlayerSteal"].ToString());
			}
			if (data.Keys.Contains("m_SpellCDLeftDir"))
			{
				m_SpellCDLeftDir = JsonMapper.ToObject<Dictionary<long, float>>(data["m_SpellCDLeftDir"].ToString());
			}
		}
		else
		{
			Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
			if (data.Keys.Contains("saveNpcEquipedSpellIdList"))
			{
				dictionary = JsonMapper.ToObject<Dictionary<int, List<long>>>(data["saveNpcEquipedSpellIdList"].ToString());
				bool flag2 = false;
				if (dictionary != null)
				{
					foreach (KeyValuePair<int, List<long>> item3 in dictionary)
					{
						if (item3.Value != null && item3.Value.Count > 0)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						dictionary.Clear();
					}
				}
				if (dictionary.Count > 0)
				{
					getEquipSpellIdList(bCanCreate: true);
					foreach (KeyValuePair<int, List<long>> item4 in dictionary)
					{
						if (!equipedSpellIdList.ContainsKey(item4.Key))
						{
							equipedSpellIdList.Add(item4.Key, new Dictionary<int, List<long>>());
						}
						if (!equipedSpellIdList[item4.Key].ContainsKey((int)curTaoluType))
						{
							equipedSpellIdList[item4.Key].Add((int)curTaoluType, new List<long>());
						}
						equipedSpellIdList[item4.Key][(int)curTaoluType] = item4.Value;
					}
				}
			}
			if (data.Keys.Contains("virtualSpells"))
			{
				virtualSpells = JsonMapper.ToObject<List<VirtualSpell>>(data["virtualSpells"].ToString());
			}
			if ((m_UnitEntity.IsRandomNpc() || m_UnitEntity.IsNotRandomNpcRandomSpellAndNoNpcFight()) && data.Keys.Contains("IsNoFightNpcFirstEnterPlayerTeam"))
			{
				m_IsNoFightNpcFirstEnterPlayerTeam = (bool)data["IsNoFightNpcFirstEnterPlayerTeam"];
				if (!m_IsNoFightNpcFirstEnterPlayerTeam && data.Keys.Contains("NoFightNpcSkills"))
				{
					noFightNpcInitSpellIdList = JsonMapper.ToObject<Dictionary<int, List<long>>>(data["NoFightNpcSkills"].ToString());
				}
			}
		}
		if (data.Keys.Contains("m_SynthesisSpellId"))
		{
			m_SynthesisSpellId = JsonMapper.ToObject<List<long>>(data["m_SynthesisSpellId"].ToString());
		}
		if (data.Keys.Contains("lianZhaoInfo"))
		{
			foreach (KeyValuePair<int, List<List<long>>> item5 in JsonMapper.ToObject<Dictionary<int, List<List<long>>>>(data["lianZhaoInfo"].ToString()))
			{
				bool flag3 = false;
				foreach (List<long> item6 in item5.Value)
				{
					if (item6.Count > 0)
					{
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					lianZhaoInfo[item5.Key] = item5.Value;
				}
			}
		}
		if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			return;
		}
		List<long> list = new List<long>();
		List<List<long>> list2 = new List<List<long>>();
		for (int i = 0; i < 5; i++)
		{
			list2 = GetLianZhaoInfo(i);
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			foreach (List<long> item7 in list2)
			{
				list.AddRange(item7);
			}
		}
		if (list.Count == 0)
		{
			m_SpellCDLeftDir.Clear();
			return;
		}
		List<long> list3 = new List<long>();
		foreach (KeyValuePair<long, float> item8 in m_SpellCDLeftDir)
		{
			if (!list.Contains(item8.Key))
			{
				list3.Add(item8.Key);
			}
		}
		foreach (long item9 in list3)
		{
			m_SpellCDLeftDir.Remove(item9);
		}
	}

	public bool IsHaveVirturlSpell(long id)
	{
		bool result = false;
		for (int i = 0; i < virtualSpellsPlayerSteal.Count; i++)
		{
			if (virtualSpellsPlayerSteal[i].spellId == id)
			{
				return true;
			}
		}
		return result;
	}

	public void InitLoad()
	{
		using (sInitLoad.Auto())
		{
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				for (int i = 0; i < virtualSpellsPlayerSteal.Count; i++)
				{
					SpellPrototype.AddVirturlSpellPrototypePlayerSteal(m_UnitEntity, virtualSpellsPlayerSteal[i]);
				}
			}
			else
			{
				for (int j = 0; j < virtualSpells.Count; j++)
				{
					NpcSpellDynamic.RefreshSpellCiTiao(m_UnitEntity, virtualSpells[j]);
					SpellPrototype.AddVirturlSpellPrototype(m_UnitEntity, virtualSpells[j]);
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(virtualSpells[j].spellId);
					if (spellProtype != null && virtualSpells[j].slotIndex == -1)
					{
						EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, virtualSpells[j].slotIndex, virtualSpells[j].spellId);
					}
				}
			}
			InitAddListenerSpell();
			if (m_UnitEntity is PlayerEntity)
			{
				MonoSingleton<PlayerStatusUI>.Instance?.RefreshAllSkill();
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (!m_UnitEntity.m_InitComponent)
		{
			return;
		}
		if (m_learntSpellIdDic != null && m_learntSpellIdDic.Count > 0)
		{
			data.WritePropertyJson("m_learntSpell", m_learntSpellIdDic);
		}
		data.WriteProperty("curTaolu", (int)curTaoluType);
		data.WritePropertyJson("m_CurTaoLuZu", m_CurTaoLuZu);
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
		{
			data.WritePropertyJson("equipedSpellIdList", equipedSpellIdList);
			data.WritePropertyJson("m_ChangeTaoLuTypeDir", m_ChangeTaoLuTypeDir);
			if (virtualSpellsPlayerSteal.Count > 0)
			{
				data.WritePropertyJson("virtualSpellsPlayerSteal", virtualSpellsPlayerSteal);
			}
			data.WritePropertyJson("m_SpellCDLeftDir", m_SpellCDLeftDir);
		}
		else
		{
			Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
			foreach (KeyValuePair<int, Dictionary<int, List<long>>> equipedSpellId in equipedSpellIdList)
			{
				if (equipedSpellId.Value.ContainsKey((int)curTaoluType))
				{
					dictionary.Add(equipedSpellId.Key, equipedSpellId.Value[(int)curTaoluType]);
				}
			}
			if (dictionary.Count > 0)
			{
				data.WritePropertyJson("saveNpcEquipedSpellIdList", dictionary);
			}
			if (virtualSpells.Count > 0)
			{
				data.WritePropertyJson("virtualSpells", virtualSpells);
			}
			if (m_UnitEntity.IsRandomNpc() || m_UnitEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				data.WriteProperty("IsNoFightNpcFirstEnterPlayerTeam", m_IsNoFightNpcFirstEnterPlayerTeam);
				if (!m_IsNoFightNpcFirstEnterPlayerTeam && noFightNpcInitSpellIdList.Count > 0)
				{
					data.WritePropertyJson("NoFightNpcSkills", noFightNpcInitSpellIdList);
				}
			}
		}
		if (m_SynthesisSpellId.Count > 0)
		{
			data.WritePropertyJson("m_SynthesisSpellId", m_SynthesisSpellId);
		}
		if (lianZhaoInfo.Count > 0)
		{
			data.WritePropertyJson("lianZhaoInfo", lianZhaoInfo);
		}
	}

	public void RefreshVirtualSpellPianXiang()
	{
		for (int i = 0; i < virtualSpells.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(virtualSpells[i].spellId);
			if (spellProtype != null)
			{
				spellProtype.pianxiang = (int)m_UnitEntity.GetMaxPianXiangState();
			}
		}
	}
}
