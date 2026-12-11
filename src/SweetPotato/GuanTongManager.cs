using System.Collections.Generic;
using System.Linq;
using LitJson;
using Unity.Profiling;

namespace SweetPotato;

public class GuanTongManager
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	private Dictionary<int, long[]> equipedGuantongXinfaDir = new Dictionary<int, long[]>();

	private Dictionary<int, int> zhenlizhiDir = new Dictionary<int, int>();

	public int curEquipedPlanId;

	public int curEditPlanId;

	public List<long> newEffectIdList = new List<long>();

	private static readonly ProfilerMarker sInitLoad = new ProfilerMarker("GuanTongManager.InitLoad");

	public GuanTongManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		SetCurEditPlanId(0);
	}

	public void SetCurEditPlanId(int planeId)
	{
		if (!equipedGuantongXinfaDir.ContainsKey(planeId))
		{
			equipedGuantongXinfaDir.Add(planeId, new long[4]);
			zhenlizhiDir.Add(planeId, 0);
		}
		curEditPlanId = planeId;
	}

	public void ChangeEquipedPlanId(int newPlanId)
	{
		_ = curEquipedPlanId;
		curEquipedPlanId = newPlanId;
	}

	public int GetEquipedZhenLiValue()
	{
		int key = curEditPlanId;
		return zhenlizhiDir[key];
	}

	public int GetEditZhenLiValue()
	{
		int key = curEditPlanId;
		return zhenlizhiDir[key];
	}

	public string GetEditZhenLiValueShowString()
	{
		return "<color=#5FD1FD>" + GetEditZhenLiValue() + "</color>/" + GetTotalZhenLiValue();
	}

	public int GetCostTotalZhenLiValue()
	{
		return GetTotalZhenLiValue() - GetEditZhenLiValue();
	}

	public int GetTotalZhenLiValue()
	{
		List<long> equipSpell = GetEquipSpell(curEditPlanId);
		int num = 0;
		for (int i = 0; i < equipSpell.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(equipSpell[i]);
			if (spellProtype != null)
			{
				int num2 = ((i == 0) ? spellProtype.equipaddzhenli : ((int)((float)spellProtype.equipaddzhenli * 0.3f)));
				num += num2;
			}
		}
		float num3 = 0f;
		if (PlayerController.Instance != null)
		{
			foreach (SpellAura applyedAura in PlayerController.Instance.m_ApplyedAuras)
			{
				if (applyedAura.m_SpellEffect.effectSubType == 57)
				{
					num3 += (float)applyedAura.m_SpellEffect.baseValue2;
				}
			}
		}
		return (int)((float)num * (1f + num3 / 100f));
	}

	public void SetZhenLiValue(int setValue)
	{
		int key = curEditPlanId;
		zhenlizhiDir[key] = setValue;
	}

	public void ChangeZhenLiValue(int changeValue)
	{
		int key = curEditPlanId;
		zhenlizhiDir[key] += changeValue;
	}

	public void UnEquipSpell(long _spellId, int _taoluType)
	{
		if (SpellPrototype.GetSpellProtype(_spellId) == null)
		{
			return;
		}
		int equipSpellIndex = GetEquipSpellIndex((TAOLU_TYPE)_taoluType, _spellId);
		if (equipSpellIndex != -1)
		{
			List<long> list = new List<long>();
			List<long> list2 = new List<long>();
			list.AddRange(equipedGuantongXinfaDir[_taoluType]);
			equipedGuantongXinfaDir[_taoluType][equipSpellIndex] = 0L;
			list2.AddRange(equipedGuantongXinfaDir[_taoluType]);
			if (_taoluType == 0)
			{
				OnCurSpellChange(list, list2);
			}
			EventNotifyEquipGuanTongSpell((TAOLU_TYPE)_taoluType);
		}
	}

	public bool EquipSpell(int _slotIndex, long _spellId, int _taoluType)
	{
		if (_slotIndex == -1)
		{
			return false;
		}
		if (SpellPrototype.GetSpellProtype(_spellId) == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("要装备的技能id:{0}不存在", _spellId);
			}
			return false;
		}
		if (!equipedGuantongXinfaDir.ContainsKey(_taoluType))
		{
			equipedGuantongXinfaDir.Add(_taoluType, new long[4]);
		}
		int equipSpellIndex = GetEquipSpellIndex((TAOLU_TYPE)_taoluType, _spellId);
		if (equipSpellIndex == _slotIndex)
		{
			return false;
		}
		if (equipSpellIndex != -1)
		{
			equipedGuantongXinfaDir[_taoluType][equipSpellIndex] = 0L;
		}
		GetEquipSpell((TAOLU_TYPE)_taoluType, _slotIndex);
		_ = -1;
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		list.AddRange(equipedGuantongXinfaDir[_taoluType]);
		equipedGuantongXinfaDir[_taoluType][_slotIndex] = _spellId;
		list2.AddRange(equipedGuantongXinfaDir[_taoluType]);
		if (_taoluType == 0)
		{
			OnCurSpellChange(list, list2);
		}
		EventNotifyEquipGuanTongSpell((TAOLU_TYPE)_taoluType);
		return true;
	}

	public long GetEquipSpell(TAOLU_TYPE _taoluType, int _slotIndex)
	{
		long result = 0L;
		if (_slotIndex >= 0 && equipedGuantongXinfaDir.ContainsKey((int)_taoluType) && equipedGuantongXinfaDir[(int)_taoluType].Length > _slotIndex)
		{
			result = equipedGuantongXinfaDir[(int)_taoluType][_slotIndex];
		}
		return result;
	}

	public int GetEquipSpellIndex(TAOLU_TYPE taoluType, long spellId)
	{
		int result = -1;
		if (SpellPrototype.GetSpellProtype(spellId) == null)
		{
			return result;
		}
		if (equipedGuantongXinfaDir.ContainsKey((int)taoluType) && equipedGuantongXinfaDir[(int)taoluType].Contains(spellId))
		{
			result = equipedGuantongXinfaDir[(int)taoluType].ToList().IndexOf(spellId);
		}
		return result;
	}

	public List<long> GetEquipSpell(int _planId, bool mbIncludeZero = true)
	{
		List<long> list = new List<long>();
		if (equipedGuantongXinfaDir.ContainsKey(_planId))
		{
			long[] array = equipedGuantongXinfaDir[_planId];
			foreach (long num in array)
			{
				if (mbIncludeZero)
				{
					list.Add(num);
				}
				else if (num != 0L)
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public void EventNotifyEquipGuanTongSpell(TAOLU_TYPE taoluType)
	{
		if (JingMaiRenDuView.Instance != null && JingMaiRenDuView.Instance.gameObject.activeInHierarchy && JingMaiRenDuView.Instance.targetNpcEntity == m_UnitEntity)
		{
			JingMaiRenDuView.Instance.RefreshGuanTongPart();
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
		if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && PlayerController.Instance != null && !PlayerController.Instance.IsInSightCombat())
		{
			m_UnitEntity.m_AttriManager.ResetFieldFull(canRecoveryJingli: false);
		}
	}

	public void OnCurSpellChange(List<long> oldXinfaIdList, List<long> newXinfaIdList)
	{
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			return;
		}
		NpcEntity unitEntity = m_UnitEntity;
		if (unitEntity == null || !(unitEntity.m_UnitController != null))
		{
			return;
		}
		List<long> effectIdList = Guantongprotype.GetEffectIdList(oldXinfaIdList);
		newEffectIdList = Guantongprotype.GetEffectIdList(newXinfaIdList);
		foreach (long item in effectIdList)
		{
			unitEntity.m_UnitController.RemoveSpellAuraBySpellEffectId(item, unitEntity.m_UnitController, forceRemove: true);
		}
		foreach (long newEffectId in newEffectIdList)
		{
			unitEntity.m_UnitController.CastEffect(newEffectId, null, 0L);
		}
		m_UnitEntity.m_AttriManager.SetDirty();
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("equipedGuantongXinfaDir"))
		{
			equipedGuantongXinfaDir.Clear();
			foreach (KeyValuePair<int, List<long>> item in JsonMapper.ToObject<Dictionary<int, List<long>>>(data["equipedGuantongXinfaDir"].ToString()))
			{
				equipedGuantongXinfaDir.Add(item.Key, item.Value.ToArray());
			}
		}
		if (data.ContainsKey("curEquipedPlanId"))
		{
			curEquipedPlanId = (int)data["curEquipedPlanId"];
		}
		if (data.ContainsKey("zhenlizhiDir"))
		{
			zhenlizhiDir = JsonMapper.ToObject<Dictionary<int, int>>(data["zhenlizhiDir"].ToString());
		}
	}

	public void CheckYunGongXinFa()
	{
		if (!AppGame.Instance.UseNewJingMaiSystem)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<int, long[]> item in equipedGuantongXinfaDir)
		{
			for (int i = 0; i < item.Value.Length; i++)
			{
				if (item.Value[i] != 0L && !JingMai_ZhouTianEffect.templateDict.ContainsKey(item.Value[i]))
				{
					item.Value[i] = 0L;
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_UnitEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
			m_UnitEntity.m_JingMaiGraphMgr.UnEquipWuZangNodeAll();
			SetZhenLiValue(GetTotalZhenLiValue());
			m_UnitEntity.m_AttriManager.SetDirty();
		}
	}

	public void InitLoad()
	{
		using (sInitLoad.Auto())
		{
			if (!AppGame.Instance.UseNewJingMaiSystem)
			{
				List<long> oldXinfaIdList = new List<long>();
				List<long> list = new List<long>();
				list.AddRange(equipedGuantongXinfaDir[0]);
				OnCurSpellChange(oldXinfaIdList, list);
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (equipedGuantongXinfaDir.Count > 0)
		{
			Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
			foreach (KeyValuePair<int, long[]> item in equipedGuantongXinfaDir)
			{
				List<long> value = item.Value.ToList();
				dictionary.Add(item.Key, value);
			}
			data.WritePropertyJson("equipedGuantongXinfaDir", dictionary);
		}
		if (curEquipedPlanId != 0)
		{
			data.WriteProperty("curEquipedPlanId", curEquipedPlanId);
		}
		if (zhenlizhiDir.Count > 0)
		{
			data.WritePropertyJson("zhenlizhiDir", zhenlizhiDir);
		}
	}
}
