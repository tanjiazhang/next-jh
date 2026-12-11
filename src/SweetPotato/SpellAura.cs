using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class SpellAura : TimerEvent
{
	public delegate void SpellAuraFunc(bool apply, SpellAura spellAura);

	public int m_nDurationRemain;

	public int m_nDurationMax;

	public int m_nAmplitude;

	public long m_nCasterId;

	public long m_nTargetId;

	[MemoryInclude(false)]
	public SpellPrototype m_SpellPrototype;

	[MemoryInclude(false)]
	public SpellEffect m_SpellEffect;

	[MemoryInclude(false)]
	public SpellAura m_Parent;

	public static SpellAuraFunc[] mSpellAuraFunc = new SpellAuraFunc[60];

	public static bool isInit = false;

	private int m_nFlags;

	public int m_nDmgBonus;

	public int m_nDmgBonusCurrent;

	public int m_nStackCount = 1;

	public bool m_isEnable;

	public long m_SfxId;

	[MemoryInclude(false)]
	public UnitController m_Attacker;

	[MemoryInclude(false)]
	public UnitController m_Target;

	private Spell tempSpell = new Spell();

	public List<long> m_ParamList;

	public List<long> m_ParamList2;

	public List<int> m_ParamList3;

	public List<WordEntryItem> m_WordEntry = new List<WordEntryItem>();

	private bool m_Deleted;

	public static Spell m_Spell = new Spell();

	public bool m_worked;

	private new float UpdateTimer;

	public SpellAura(long casterId, long targetId, SpellPrototype spellPrototype, SpellEffect spelleffect, int duration, int amplitude)
	{
		InitSpellAuras();
		m_nCasterId = casterId;
		m_nTargetId = targetId;
		m_SpellPrototype = spellPrototype;
		m_SpellEffect = spelleffect;
		m_nAmplitude = amplitude;
		m_nDurationMax = duration;
		m_nDurationRemain = duration;
		m_Attacker = WorldManager.Instance.GetUnit(m_nCasterId);
		m_Target = WorldManager.Instance.GetUnit(targetId);
		Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.BuffStart, casterId, spelleffect.id);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnListener));
	}

	private bool OnListener(MPEventArgs args)
	{
		if (args.Type != MPETypes.AttriChanged)
		{
			return true;
		}
		if (m_SpellEffect != null && m_SpellEffect.effectSubType == 4 && Convert.ToInt32(args.Params[0]) == m_SpellEffect.miscValue)
		{
			int mod = tempSpell.CalBuffDamage(m_SpellEffect, m_Target, m_Attacker);
			SetMod(mod);
		}
		return true;
	}

	public void InitSpellAuras()
	{
		if (!isInit)
		{
			isInit = true;
			ref SpellAuraFunc reference = ref mSpellAuraFunc[0];
			reference = (SpellAuraFunc)Delegate.Combine(reference, new SpellAuraFunc(SpellAuraNULL));
			ref SpellAuraFunc reference2 = ref mSpellAuraFunc[1];
			reference2 = (SpellAuraFunc)Delegate.Combine(reference2, new SpellAuraFunc(SpellAuraPeriodicDmg));
			ref SpellAuraFunc reference3 = ref mSpellAuraFunc[2];
			reference3 = (SpellAuraFunc)Delegate.Combine(reference3, new SpellAuraFunc(SpellAuraPeriodicHealth));
			ref SpellAuraFunc reference4 = ref mSpellAuraFunc[3];
			reference4 = (SpellAuraFunc)Delegate.Combine(reference4, new SpellAuraFunc(SpellAuraPeriodicMp));
			ref SpellAuraFunc reference5 = ref mSpellAuraFunc[4];
			reference5 = (SpellAuraFunc)Delegate.Combine(reference5, new SpellAuraFunc(SpellAuraModAttr));
			ref SpellAuraFunc reference6 = ref mSpellAuraFunc[5];
			reference6 = (SpellAuraFunc)Delegate.Combine(reference6, new SpellAuraFunc(SpellAuraDamageReflect));
			ref SpellAuraFunc reference7 = ref mSpellAuraFunc[6];
			reference7 = (SpellAuraFunc)Delegate.Combine(reference7, new SpellAuraFunc(SpellAuraDamageAbsorb));
			ref SpellAuraFunc reference8 = ref mSpellAuraFunc[7];
			reference8 = (SpellAuraFunc)Delegate.Combine(reference8, new SpellAuraFunc(SpellAuraDamageHealth));
			ref SpellAuraFunc reference9 = ref mSpellAuraFunc[8];
			reference9 = (SpellAuraFunc)Delegate.Combine(reference9, new SpellAuraFunc(SpellAuraDamageHealthByAttack));
			ref SpellAuraFunc reference10 = ref mSpellAuraFunc[9];
			reference10 = (SpellAuraFunc)Delegate.Combine(reference10, new SpellAuraFunc(SpellAuraHurtMultiple));
			ref SpellAuraFunc reference11 = ref mSpellAuraFunc[10];
			reference11 = (SpellAuraFunc)Delegate.Combine(reference11, new SpellAuraFunc(SpellAuraHurtMitigation));
			ref SpellAuraFunc reference12 = ref mSpellAuraFunc[11];
			reference12 = (SpellAuraFunc)Delegate.Combine(reference12, new SpellAuraFunc(SpellAuraHurtDeep));
			ref SpellAuraFunc reference13 = ref mSpellAuraFunc[15];
			reference13 = (SpellAuraFunc)Delegate.Combine(reference13, new SpellAuraFunc(SpellAuraTriggerSpell));
			ref SpellAuraFunc reference14 = ref mSpellAuraFunc[12];
			reference14 = (SpellAuraFunc)Delegate.Combine(reference14, new SpellAuraFunc(SpellAuraImmune));
			ref SpellAuraFunc reference15 = ref mSpellAuraFunc[13];
			reference15 = (SpellAuraFunc)Delegate.Combine(reference15, new SpellAuraFunc(SpellAuraNULL));
			ref SpellAuraFunc reference16 = ref mSpellAuraFunc[14];
			reference16 = (SpellAuraFunc)Delegate.Combine(reference16, new SpellAuraFunc(SpellAuraInvincible));
			ref SpellAuraFunc reference17 = ref mSpellAuraFunc[16];
			reference17 = (SpellAuraFunc)Delegate.Combine(reference17, new SpellAuraFunc(SpellAuraStun));
			ref SpellAuraFunc reference18 = ref mSpellAuraFunc[17];
			reference18 = (SpellAuraFunc)Delegate.Combine(reference18, new SpellAuraFunc(SpellAuraIrremovable));
			ref SpellAuraFunc reference19 = ref mSpellAuraFunc[18];
			reference19 = (SpellAuraFunc)Delegate.Combine(reference19, new SpellAuraFunc(SpellAuraSealJingMai));
			ref SpellAuraFunc reference20 = ref mSpellAuraFunc[19];
			reference20 = (SpellAuraFunc)Delegate.Combine(reference20, new SpellAuraFunc(SpellAuraChaos));
			ref SpellAuraFunc reference21 = ref mSpellAuraFunc[20];
			reference21 = (SpellAuraFunc)Delegate.Combine(reference21, new SpellAuraFunc(SpellAuraStun2));
			ref SpellAuraFunc reference22 = ref mSpellAuraFunc[21];
			reference22 = (SpellAuraFunc)Delegate.Combine(reference22, new SpellAuraFunc(SpellAuraGameAura));
			ref SpellAuraFunc reference23 = ref mSpellAuraFunc[22];
			reference23 = (SpellAuraFunc)Delegate.Combine(reference23, new SpellAuraFunc(SpellAuraAddFlatModifier));
			ref SpellAuraFunc reference24 = ref mSpellAuraFunc[23];
			reference24 = (SpellAuraFunc)Delegate.Combine(reference24, new SpellAuraFunc(SpellAuraModAttrMulti));
			ref SpellAuraFunc reference25 = ref mSpellAuraFunc[24];
			reference25 = (SpellAuraFunc)Delegate.Combine(reference25, new SpellAuraFunc(SpellAuraModAttrAddtion));
			ref SpellAuraFunc reference26 = ref mSpellAuraFunc[25];
			reference26 = (SpellAuraFunc)Delegate.Combine(reference26, new SpellAuraFunc(SpellAuraFighter));
			ref SpellAuraFunc reference27 = ref mSpellAuraFunc[26];
			reference27 = (SpellAuraFunc)Delegate.Combine(reference27, new SpellAuraFunc(SpellAuraConsumeAttrReduce));
			ref SpellAuraFunc reference28 = ref mSpellAuraFunc[27];
			reference28 = (SpellAuraFunc)Delegate.Combine(reference28, new SpellAuraFunc(SpellAuraProtectBuff));
			ref SpellAuraFunc reference29 = ref mSpellAuraFunc[28];
			reference29 = (SpellAuraFunc)Delegate.Combine(reference29, new SpellAuraFunc(SpellAuraProtectDebuff));
			ref SpellAuraFunc reference30 = ref mSpellAuraFunc[29];
			reference30 = (SpellAuraFunc)Delegate.Combine(reference30, new SpellAuraFunc(SpellAuraTargetDeepPoint));
			ref SpellAuraFunc reference31 = ref mSpellAuraFunc[30];
			reference31 = (SpellAuraFunc)Delegate.Combine(reference31, new SpellAuraFunc(SpellAuraSelfDeepPoint));
			ref SpellAuraFunc reference32 = ref mSpellAuraFunc[31];
			reference32 = (SpellAuraFunc)Delegate.Combine(reference32, new SpellAuraFunc(SpellAuraWordEntry));
			ref SpellAuraFunc reference33 = ref mSpellAuraFunc[32];
			reference33 = (SpellAuraFunc)Delegate.Combine(reference33, new SpellAuraFunc(SpellAuraDefense));
			ref SpellAuraFunc reference34 = ref mSpellAuraFunc[33];
			reference34 = (SpellAuraFunc)Delegate.Combine(reference34, new SpellAuraFunc(SpellAuraAbsorbMp));
			ref SpellAuraFunc reference35 = ref mSpellAuraFunc[34];
			reference35 = (SpellAuraFunc)Delegate.Combine(reference35, new SpellAuraFunc(SpellAuraIgnoreWaiDefence));
			ref SpellAuraFunc reference36 = ref mSpellAuraFunc[35];
			reference36 = (SpellAuraFunc)Delegate.Combine(reference36, new SpellAuraFunc(SpellAuraIgnoreNeiDefence));
			ref SpellAuraFunc reference37 = ref mSpellAuraFunc[36];
			reference37 = (SpellAuraFunc)Delegate.Combine(reference37, new SpellAuraFunc(SpellAuraIgnoreDefence));
			ref SpellAuraFunc reference38 = ref mSpellAuraFunc[37];
			reference38 = (SpellAuraFunc)Delegate.Combine(reference38, new SpellAuraFunc(SpellAuraPeriodicCheck));
			ref SpellAuraFunc reference39 = ref mSpellAuraFunc[38];
			reference39 = (SpellAuraFunc)Delegate.Combine(reference39, new SpellAuraFunc(SpellAuraAddFlatModifier2));
			ref SpellAuraFunc reference40 = ref mSpellAuraFunc[39];
			reference40 = (SpellAuraFunc)Delegate.Combine(reference40, new SpellAuraFunc(SpellAuraImmortal));
			ref SpellAuraFunc reference41 = ref mSpellAuraFunc[40];
			reference41 = (SpellAuraFunc)Delegate.Combine(reference41, new SpellAuraFunc(SpellAuraInevitable));
			ref SpellAuraFunc reference42 = ref mSpellAuraFunc[41];
			reference42 = (SpellAuraFunc)Delegate.Combine(reference42, new SpellAuraFunc(SpellAuraUpdateableWord));
			ref SpellAuraFunc reference43 = ref mSpellAuraFunc[42];
			reference43 = (SpellAuraFunc)Delegate.Combine(reference43, new SpellAuraFunc(SpellAuraSilence));
			ref SpellAuraFunc reference44 = ref mSpellAuraFunc[43];
			reference44 = (SpellAuraFunc)Delegate.Combine(reference44, new SpellAuraFunc(SpellAuraModSfx));
			ref SpellAuraFunc reference45 = ref mSpellAuraFunc[44];
			reference45 = (SpellAuraFunc)Delegate.Combine(reference45, new SpellAuraFunc(SpellAuraModContainer));
			ref SpellAuraFunc reference46 = ref mSpellAuraFunc[45];
			reference46 = (SpellAuraFunc)Delegate.Combine(reference46, new SpellAuraFunc(SpellAuraInevitable2));
			ref SpellAuraFunc reference47 = ref mSpellAuraFunc[46];
			reference47 = (SpellAuraFunc)Delegate.Combine(reference47, new SpellAuraFunc(SpellAuraModFlySword));
			ref SpellAuraFunc reference48 = ref mSpellAuraFunc[47];
			reference48 = (SpellAuraFunc)Delegate.Combine(reference48, new SpellAuraFunc(SpellAuraChongWuJiaoHu));
			ref SpellAuraFunc reference49 = ref mSpellAuraFunc[48];
			reference49 = (SpellAuraFunc)Delegate.Combine(reference49, new SpellAuraFunc(SpellAuraMpShield));
			ref SpellAuraFunc reference50 = ref mSpellAuraFunc[49];
			reference50 = (SpellAuraFunc)Delegate.Combine(reference50, new SpellAuraFunc(SpellHpAddReduce));
			ref SpellAuraFunc reference51 = ref mSpellAuraFunc[50];
			reference51 = (SpellAuraFunc)Delegate.Combine(reference51, new SpellAuraFunc(SPELL_4SPELL));
			ref SpellAuraFunc reference52 = ref mSpellAuraFunc[52];
			reference52 = (SpellAuraFunc)Delegate.Combine(reference52, new SpellAuraFunc(SpellAddHaoganPercent));
			ref SpellAuraFunc reference53 = ref mSpellAuraFunc[53];
			reference53 = (SpellAuraFunc)Delegate.Combine(reference53, new SpellAuraFunc(SpellDamageIncrese));
			ref SpellAuraFunc reference54 = ref mSpellAuraFunc[54];
			reference54 = (SpellAuraFunc)Delegate.Combine(reference54, new SpellAuraFunc(SpellDamageIncrease2));
			ref SpellAuraFunc reference55 = ref mSpellAuraFunc[55];
			reference55 = (SpellAuraFunc)Delegate.Combine(reference55, new SpellAuraFunc(SpellAttackIncrease));
			ref SpellAuraFunc reference56 = ref mSpellAuraFunc[56];
			reference56 = (SpellAuraFunc)Delegate.Combine(reference56, new SpellAuraFunc(SpellHorseSpeedIncrease));
			ref SpellAuraFunc reference57 = ref mSpellAuraFunc[57];
			reference57 = (SpellAuraFunc)Delegate.Combine(reference57, new SpellAuraFunc(SpellZhenLiIncrease));
			ref SpellAuraFunc reference58 = ref mSpellAuraFunc[58];
			reference58 = (SpellAuraFunc)Delegate.Combine(reference58, new SpellAuraFunc(SpellHaoGanSpeedIncrease));
			ref SpellAuraFunc reference59 = ref mSpellAuraFunc[59];
			reference59 = (SpellAuraFunc)Delegate.Combine(reference59, new SpellAuraFunc(SpellYinCangShuXingDouble));
		}
	}

	private static void SpellDamageIncrese(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellDamageIncrease2(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(9);
				unit.AddAuraTriggerSpell(spellAura.m_SpellEffect.id, spellAura.m_SpellPrototype, spellAura.m_nCasterId, unit, spellAura);
			}
			else
			{
				spellAura.RemoveAuraFlag(9);
				unit.RemoveAuraTriggerSpell(spellAura.m_SpellEffect.id, spellAura.m_nCasterId, spellAura);
			}
		}
	}

	private static void SpellAttackIncrease(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null) && unit.m_Entity != null && unit.m_Entity.m_AttriManager != null)
		{
			if (apply)
			{
				spellAura.m_ParamList = Tools.String2IntList64(spellAura.m_SpellEffect.miscValue2);
				spellAura.SetAuraFlag(16);
			}
			else
			{
				spellAura.RemoveAuraFlag(16);
			}
			unit.m_Entity.m_AttriManager.SetDirty();
			unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		}
	}

	private static void SpellHorseSpeedIncrease(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellZhenLiIncrease(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellHaoGanSpeedIncrease(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellYinCangShuXingDouble(bool apply, SpellAura spellAura)
	{
	}

	public void HideSfx()
	{
		if (m_SfxId > 0)
		{
			EffectManager.Instance.RemoveEffect(m_SfxId);
		}
	}

	public float GetDuration()
	{
		int value = m_nDurationMax;
		if (m_nDurationMax >= 0)
		{
			m_Attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_DURATION_TIME, m_SpellPrototype, ref value, m_SpellEffect);
			if (m_Target?.m_Entity?.m_AttriManager != null)
			{
				int attriResult = m_Target.m_Entity.m_AttriManager.GetAttriResult(AttriType.JianRen);
				float num = 0f;
				num = Mathf.InverseLerp(0f, 200f, attriResult) * 0.05f;
				value = (int)Mathf.Max(0f, (float)value * (1f - num));
			}
		}
		return value;
	}

	public float GetDurationRemain()
	{
		if (EventGetTimeLeft(TimeEventTypes.EVENT_AURA_REMOVE, out var time))
		{
			return time * 1000f;
		}
		return m_nDurationMax;
	}

	public void SetMod(int dmgBonus)
	{
		m_nDmgBonus = dmgBonus;
		m_nDmgBonusCurrent = dmgBonus;
	}

	public void AddMod(int dmgBonus)
	{
		m_nDmgBonus += dmgBonus;
		m_nDmgBonusCurrent += dmgBonus;
	}

	public void ResetStackCount()
	{
		m_nStackCount = 1;
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
	}

	public bool SubStackCount()
	{
		m_nStackCount--;
		if (m_nStackCount <= 0)
		{
			m_nStackCount = 0;
		}
		m_Target.m_Entity.m_AttriManager.SetDirty();
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		return true;
	}

	public bool AddStackCount()
	{
		int value = m_SpellEffect.maxCount;
		if (m_SpellPrototype != null)
		{
			long value2 = value;
			m_Target.GetModifiedValue(m_SpellPrototype, 2, ref value2);
			value = (int)value2;
			m_Target.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_AURA_STACK, m_SpellPrototype, ref value, m_SpellEffect);
			m_Attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_AURA_STACK_FROM_ATTACKER, m_SpellPrototype, ref value, m_SpellEffect);
		}
		m_nStackCount++;
		if (value != 0 && m_nStackCount >= value)
		{
			m_nStackCount = value;
			return false;
		}
		m_Target.m_Entity.m_AttriManager.SetDirty();
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		return true;
	}

	public void RefreshTime()
	{
		if (GetDuration() >= 0f)
		{
			RemoveTimerListener(TimeEventTypes.EVENT_AURA_REMOVE);
			AddTimerListener(GetDuration() / 1000f, delegate
			{
				RemoveSelf();
			}, repeat: true, TimeEventTypes.EVENT_AURA_REMOVE);
		}
	}

	public void PlayerAuraSfx()
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
		if (unit != null)
		{
			string[] array = m_SpellEffect.sfxbuff.Split('|');
			if (array.Length == 1)
			{
				m_SfxId = EffectManager.Instance.PlayEffect(unit, array[0], unit.gameObject, follow: true);
			}
			else if (array.Length == 2)
			{
				GameObject gameObject = unit.gameObject;
				gameObject = Tools.FindChildRecursive(unit.gameObject.transform, array[1])?.gameObject;
				m_SfxId = EffectManager.Instance.PlayEffect(unit, array[0], gameObject, follow: true);
			}
		}
	}

	public void ApplyModifiers(bool enable)
	{
		if (m_isEnable != enable)
		{
			m_isEnable = enable;
			mSpellAuraFunc[m_SpellEffect.effectSubType](enable, this);
			if (m_SpellEffect.hasAttribute(2u))
			{
				SpellAuraTriggerSpell(enable, this);
			}
		}
		if (enable)
		{
			PlayerAuraSfx();
			RemoveTimerListener(TimeEventTypes.EVENT_AURA_REMOVE);
			if (m_SpellEffect.duration > 0)
			{
				AddTimerListener(GetDuration() / 1000f, delegate
				{
					RemoveSelf();
				}, repeat: true, TimeEventTypes.EVENT_AURA_REMOVE);
			}
		}
		else
		{
			EffectManager.Instance.RemoveEffect(m_SfxId);
		}
	}

	public int AbsorbDamage(int damage, SpellPrototype spellPrototype)
	{
		int num = 0;
		if (HasFlag(5))
		{
			num = Math.Abs(damage);
			num = ((num > m_nDmgBonusCurrent) ? m_nDmgBonusCurrent : num);
			m_nDmgBonusCurrent -= num;
			if (m_nDmgBonusCurrent <= 0)
			{
				m_nDmgBonusCurrent = 0;
			}
			UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
			if (unit != null)
			{
				float num2 = (float)m_nDmgBonusCurrent / (float)m_nDmgBonus;
				unit.m_UnitHead?.RefreshQiDun(mbShow: true, num2);
				if (WorldManager.Instance.IsPlayer(unit.guid))
				{
					MonoSingleton<PlayerStatusUI>.Instance.SetPlayerQiDun(visible: true, num2);
				}
				else if (unit is NpcController { m_NpcEntity: not null } npcController && npcController.m_NpcEntity.m_NpcPrototype != null && (npcController.m_NpcEntity.m_NpcPrototype.npcAttribute & 0x10) != 0)
				{
					MonoSingleton<UpdateBossHP>.Instance.SetBossQiDunUI(visible: true, num2);
				}
			}
			if (m_nDmgBonusCurrent == 0)
			{
				RemoveSelf();
			}
		}
		return num;
	}

	public int GetAttackerHurtDeepPoint(UnitController attacker, UnitController target)
	{
		int result = 0;
		if (m_SpellEffect.effectSubType == 30 && m_SpellEffect.calType3 == 0)
		{
			if (m_SpellEffect.miscValue3 != 0 && !attacker.HasSpellAuraById(m_SpellEffect.miscValue3))
			{
				return 0;
			}
			if (m_SpellEffect.calType2 == 1 && !target.HasDebuffAura())
			{
				return 0;
			}
			result = m_nDmgBonus * m_nStackCount;
		}
		else if (m_SpellEffect.effectSubType == 30 && m_SpellEffect.calType3 == 1)
		{
			if (m_SpellEffect.baseValue3 == 1 && !target.IsFacingDir(attacker, -target.transform.forward, 35f))
			{
				return 0;
			}
			bool flag = false;
			if (m_SpellEffect.sfxMissile.Length > 1)
			{
				string[] array = m_SpellEffect.sfxMissile.Split('&');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('|');
					int result5;
					if (array2[0].Equals("0"))
					{
						if (int.TryParse(array2[1], out var result2) && !attacker.HasSpellAuraById(result2))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("1"))
					{
						if (int.TryParse(array2[1], out var result3) && !attacker.HasSpellAuraByEffectType(result3))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("2"))
					{
						if (int.TryParse(array2[1], out var result4) && !target.HasSpellAuraById(result4))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("3") && int.TryParse(array2[1], out result5) && !target.HasSpellAuraByEffectType(result5))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				result = m_nDmgBonus * m_nStackCount;
			}
		}
		return result;
	}

	public int GetAttackerHurtDeepPointPCT(UnitController attacker, UnitController target)
	{
		int result = 0;
		if (m_SpellEffect.effectSubType == 30 && m_SpellEffect.calType3 == 2)
		{
			if (m_SpellEffect.baseValue3 == 1 && !target.IsFacingDir(attacker, -target.transform.forward, 35f))
			{
				return 0;
			}
			bool flag = false;
			if (m_SpellEffect.sfxMissile.Length > 1)
			{
				string[] array = m_SpellEffect.sfxMissile.Split('&');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('|');
					int result5;
					if (array2[0].Equals("0"))
					{
						if (int.TryParse(array2[1], out var result2) && !attacker.HasSpellAuraById(result2))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("1"))
					{
						if (int.TryParse(array2[1], out var result3) && !attacker.HasSpellAuraByEffectType(result3))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("2"))
					{
						if (int.TryParse(array2[1], out var result4) && !target.HasSpellAuraById(result4))
						{
							flag = true;
							break;
						}
					}
					else if (array2[0].Equals("3") && int.TryParse(array2[1], out result5) && !target.HasSpellAuraByEffectType(result5))
					{
						flag = true;
						break;
					}
				}
			}
			if (m_SpellEffect.sfxMissile.Length == 1 && Tools.IsStrAvailable(m_SpellEffect.sfxMissile) && m_Target != null && m_Target != target)
			{
				return 0;
			}
			if (m_SpellEffect.calType2 == 1 && !target.HasDebuffAura())
			{
				flag = true;
			}
			if (!flag)
			{
				result = m_nDmgBonus * m_nStackCount;
			}
		}
		return result;
	}

	public int GetTargetHurtDeepPointPCT(UnitController attacker, UnitController target)
	{
		int result = 0;
		if (m_SpellEffect.effectSubType == 29 && m_SpellEffect.baseValue2 == 1)
		{
			if (m_SpellEffect.calType3 == 0 && m_SpellEffect.miscValue3 != 0 && !target.HasSpellAuraById(m_SpellEffect.miscValue3))
			{
				return 0;
			}
			if (m_SpellEffect.calType3 == 1 && m_SpellEffect.miscValue3 != 0 && !target.HasSpellAuraByEffectType(m_SpellEffect.miscValue3))
			{
				return 0;
			}
			result = m_nDmgBonus * m_nStackCount;
		}
		return result;
	}

	public int GetTargetHurtDeepPoint(UnitController attacker, UnitController target)
	{
		int result = 0;
		if (m_SpellEffect.effectSubType == 29)
		{
			result = m_nDmgBonus * m_nStackCount;
		}
		return result;
	}

	public int OnDamage(ref int damage, SpellPrototype spellPrototype, UnitController attacker, bool canReflect = false)
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
		if (unit == null)
		{
			return 0;
		}
		int num = AbsorbDamage(damage, spellPrototype);
		damage += num;
		if (HasFlag(6))
		{
			int change = Math.Abs(m_SpellEffect.miscValue * m_nStackCount * damage / 100);
			unit.OnHPChanged(change, attacker);
		}
		if (canReflect && HasFlag(4))
		{
			bool flag = true;
			if (m_SpellEffect.baseValue != 0)
			{
				flag = UnityEngine.Random.Range(0, 100) <= m_SpellEffect.baseValue;
			}
			if (flag)
			{
				int change2 = m_SpellEffect.miscValue * damage / 100;
				attacker.OnHPChanged(change2, attacker, null, FlagAttackResult.FLAG_RESULT_REFLECT_DAMAGE, canReflect: false, null, playHurtAnim: false);
				if (m_SpellEffect.baseValue2 > 0)
				{
					damage = Mathf.RoundToInt((float)damage * (1f - (float)m_SpellEffect.baseValue2 / 100f));
				}
			}
		}
		if (HasFlag(27))
		{
			int num2 = Mathf.RoundToInt((float)(damage * m_SpellEffect.miscValue) / 100f);
			int change3 = Mathf.RoundToInt((float)(num2 * m_SpellEffect.miscValue3) / 100f);
			if (unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp) > 0)
			{
				unit.m_Entity.m_AttriManager.ModAttriField(AttriType.FieldMp, change3);
				damage -= num2;
			}
		}
		return num;
	}

	public void OnDamage2(ref int damage, SpellPrototype spellPrototype, UnitController attacker, UnitController target, bool canReflect = false)
	{
		if (HasFlag(12))
		{
			int num = damage * m_SpellEffect.miscValue / 100;
			if (num > target.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp))
			{
				num = target.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
			}
			target.m_Entity.m_AttriManager.ModAttriField(AttriType.FieldMp, num, mbShowMsg: false, 0, attacker.m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax));
			attacker.m_Entity.m_AttriManager.ModAttriField(AttriType.FieldMp, -num, mbShowMsg: false, 0, attacker.m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax));
			if (m_SpellEffect.baseValue != 1)
			{
				target.OnHPChanged(num, attacker, null, FlagAttackResult.FLAG_RESULT_NORMAL, canReflect: false, null, playHurtAnim: true, canOnDamage: false);
			}
		}
		if (HasFlag(8))
		{
			int change = Math.Abs(m_SpellEffect.miscValue * m_nStackCount * damage / 100);
			attacker.OnHPChanged(change, attacker);
		}
	}

	public void OnAddHp(ref int addValue, SpellPrototype spellPrototype)
	{
		if (HasFlag(28) && addValue > 0)
		{
			int b = Mathf.RoundToInt((1f - (float)m_SpellEffect.miscValue / 100f) * (float)m_nStackCount * (float)addValue);
			addValue = Mathf.Max(0, b);
		}
	}

	private float GetDelayTime()
	{
		int value = m_nAmplitude;
		m_Attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_FREQUENCY_TIME, m_SpellPrototype, ref value, m_SpellEffect);
		return (float)value / 1000f;
	}

	private static void SpellAuraNULL(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellAuraPeriodicDmg(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			if (spellAura.m_nAmplitude == 0)
			{
				return;
			}
			UnitController target = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
			if (target == null)
			{
				return;
			}
			UnitController attacker = WorldManager.Instance.GetUnit(spellAura.m_nCasterId);
			if (!(attacker == null) && target != null)
			{
				float delayTime = spellAura.GetDelayTime();
				float damage = -spellAura.m_nDmgBonus * spellAura.m_nStackCount;
				damage *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) + 1f;
				damage *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, Spell.MAX_HURT_MITIGATION);
				target.OnHPChanged((int)damage, attacker, spellAura.m_SpellPrototype, FlagAttackResult.FLAG_RESULT_NORMAL, canReflect: false, spellAura.m_SpellEffect, playHurtAnim: false, canOnDamage: true, m_Spell.m_NotEnterBattle);
				spellAura.AddTimerListener(delayTime, delegate
				{
					target.OnHPChanged((int)damage, attacker, spellAura.m_SpellPrototype, FlagAttackResult.FLAG_RESULT_NORMAL, canReflect: false, spellAura.m_SpellEffect, playHurtAnim: false, canOnDamage: true, m_Spell.m_NotEnterBattle);
				}, repeat: true, TimeEventTypes.EVENT_AURA_PERIODIC_DAMAGE);
			}
		}
		else
		{
			spellAura.RemoveTimerListener(TimeEventTypes.EVENT_AURA_PERIODIC_DAMAGE);
		}
	}

	public void SpellAuraPeriodicDmgRefresh()
	{
		if (m_nAmplitude == 0)
		{
			return;
		}
		UnitController target = WorldManager.Instance.GetUnit(m_nTargetId);
		if (target == null)
		{
			return;
		}
		UnitController attacker = WorldManager.Instance.GetUnit(m_nCasterId);
		if (!(attacker == null) && target != null)
		{
			float damage = (float)(-m_nDmgBonus) * (Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f) * (float)m_nStackCount;
			ModTimerListener(delegate
			{
				target.OnHPChanged((int)damage, attacker, m_SpellPrototype, FlagAttackResult.FLAG_RESULT_NORMAL, canReflect: false, m_SpellEffect, playHurtAnim: false, canOnDamage: true, m_Spell.m_NotEnterBattle);
			}, TimeEventTypes.EVENT_AURA_PERIODIC_DAMAGE);
		}
	}

	private static void SpellAuraPeriodicCheck(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			if (spellAura.m_nAmplitude == 0)
			{
				return;
			}
			UnitController target = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
			if (target == null)
			{
				return;
			}
			UnitController attacker = WorldManager.Instance.GetUnit(spellAura.m_nCasterId);
			if (!(attacker == null))
			{
				float delayTime = spellAura.GetDelayTime();
				spellAura.AddTimerListener(delayTime, delegate
				{
					target.OnHPChanged(spellAura.m_nDmgBonus, attacker);
				}, repeat: true, TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
			}
		}
		else
		{
			spellAura.RemoveTimerListener(TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
		}
	}

	private static void SpellAuraPeriodicHealth(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			if (spellAura.m_nAmplitude == 0)
			{
				return;
			}
			UnitController target = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
			if (target == null)
			{
				return;
			}
			UnitController attacker = WorldManager.Instance.GetUnit(spellAura.m_nCasterId);
			if (!(attacker == null))
			{
				target.OnHPChanged(spellAura.m_nDmgBonus, attacker);
				float delayTime = spellAura.GetDelayTime();
				spellAura.AddTimerListener(delayTime, delegate
				{
					target.OnHPChanged(spellAura.m_nDmgBonus, attacker);
				}, repeat: true, TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
			}
		}
		else
		{
			spellAura.RemoveTimerListener(TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
		}
	}

	private static void SpellAuraPeriodicMp(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			if (spellAura.m_nAmplitude == 0)
			{
				return;
			}
			UnitController target = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
			if (target == null)
			{
				return;
			}
			UnitController attacker = WorldManager.Instance.GetUnit(spellAura.m_nCasterId);
			if (!(attacker == null))
			{
				target.OnMPChanged(spellAura.m_nDmgBonus, attacker);
				float delayTime = spellAura.GetDelayTime();
				spellAura.AddTimerListener(delayTime, delegate
				{
					target.OnMPChanged(spellAura.m_nDmgBonus, attacker);
				}, repeat: true, TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
			}
		}
		else
		{
			spellAura.RemoveTimerListener(TimeEventTypes.EVENT_AURA_PERIODIC_HEAL);
		}
	}

	private static void SpellAuraDamageHealthByAttack(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(8);
		}
		else
		{
			spellAura.RemoveAuraFlag(8);
		}
	}

	public void SetAuraFlag(int flag)
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
		if (!(unit == null))
		{
			SetFlag(flag);
			unit.AddAuraState(flag);
		}
	}

	public void RemoveAuraFlag(int flag)
	{
		UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
		if (!(unit == null))
		{
			RemoveFlag(flag);
			unit.RemoveAuraState(flag);
		}
	}

	private static void SpellAuraHurtMultiple(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				unit.m_nHurtMultiple += spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
			else
			{
				unit.m_nHurtMultiple -= spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
		}
	}

	private static void SpellAuraHurtMitigation(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				unit.m_nHurtMitigation += spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
			else
			{
				unit.m_nHurtMitigation -= spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
		}
	}

	private static void SpellAuraTargetDeepPoint(bool apply, SpellAura spellAura)
	{
		_ = WorldManager.Instance.GetUnit(spellAura.m_nTargetId) == null;
	}

	private static void SpellAuraWordEntry(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.m_worked = true;
				spellAura.m_WordEntry = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, spellAura.m_SpellEffect.baseValue, spellAura.m_SpellEffect.baseValue2, WordEntryLooter.CreateHighWordEntryType.None, -1L);
				unit.m_Entity.m_WordEntryManager.AddWordEntryFromSpellEffect(spellAura);
			}
			else
			{
				spellAura.m_worked = false;
				spellAura.m_WordEntry.Clear();
				unit.m_Entity.m_WordEntryManager.RemoveWordEntryFromSpellEffect(spellAura);
			}
		}
	}

	private static void SpellAuraSelfDeepPoint(bool apply, SpellAura spellAura)
	{
		_ = WorldManager.Instance.GetUnit(spellAura.m_nTargetId) == null;
	}

	private static void SpellAuraHurtDeep(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				unit.m_nHurtDeep += spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
			else
			{
				unit.m_nHurtDeep -= spellAura.m_SpellEffect.baseValue * spellAura.m_nStackCount;
			}
		}
	}

	private static void SpellAuraDefense(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(20);
				unit.Defense(spellAura.m_SpellEffect);
			}
			else
			{
				spellAura.RemoveAuraFlag(20);
				unit.StopDefense();
			}
		}
	}

	private static void SpellAuraStun(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(1);
				unit.Stun(spellAura.m_SpellEffect.miscValue2);
				unit.HandleAuraTriggerSpell(spellAura.m_SpellPrototype, null, 16L, -1L);
			}
			else
			{
				spellAura.RemoveAuraFlag(1);
				unit.StopStun();
			}
		}
	}

	private static void SpellAuraAddFlatModifier2(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellAuraAddFlatModifier(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (spellAura.m_SpellEffect.calType3 == 0)
		{
			string[] array = spellAura.m_SpellEffect.miscValue2.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					if (apply)
					{
						unit.SetModifyValueAdd(spellAura.m_SpellEffect.affectedGroup, result, result2);
					}
					else
					{
						unit.SetModifyValueRemove(spellAura.m_SpellEffect.affectedGroup, result, result2);
					}
				}
			}
		}
		else if (spellAura.m_SpellEffect.calType3 == 1)
		{
			string[] array3 = spellAura.m_SpellEffect.miscValue2.Split('|');
			for (int j = 0; j < array3.Length; j++)
			{
				if (int.TryParse(array3[j], out var result3))
				{
					if (apply)
					{
						unit.SetModifyValueAdd2(spellAura.m_SpellEffect.affectedGroup, result3);
					}
					else
					{
						unit.SetModifyValueRemove2(spellAura.m_SpellEffect.affectedGroup, result3);
					}
				}
			}
		}
		else if (spellAura.m_SpellEffect.calType3 == 2)
		{
			int value = (apply ? spellAura.m_nDmgBonus : (-spellAura.m_nDmgBonus));
			SpellModifierType miscValue = (SpellModifierType)spellAura.m_SpellEffect.miscValue;
			if ((uint)(miscValue - 1) <= 12u)
			{
				unit.SetModifyValue(spellAura.m_SpellEffect.affectedGroup, spellAura.m_SpellEffect.miscValue, value);
			}
		}
	}

	private static void SpellAuraGameAura(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.m_ParamList = new List<long>();
			spellAura.m_ParamList2 = new List<long>();
			spellAura.m_ParamList3 = Tools.String2IntList(spellAura.m_SpellEffect.miscValue2);
			return;
		}
		for (int i = 0; i < spellAura.m_ParamList.Count; i++)
		{
			UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_ParamList[i]);
			if (unit != null)
			{
				for (int j = 0; j < spellAura.m_ParamList3.Count; j++)
				{
					unit.RemoveSpellAuraBySpellEffectId(spellAura.m_ParamList3[j]);
				}
			}
		}
	}

	private static void SpellAuraStun2(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			spellAura.SetAuraFlag(1);
			unit.HandleAuraTriggerSpell(spellAura.m_SpellPrototype, null, 16L, -1L);
			unit.Stun2();
			if (BattleTipView.m_Instance != null)
			{
				BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_DIANXUE, unit);
			}
		}
		else
		{
			spellAura.RemoveAuraFlag(1);
			unit.StopStun();
		}
	}

	private static void SpellAuraIrremovable(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			spellAura.SetAuraFlag(13);
			unit.m_MoveComponent.StopFindWay();
			unit.HandleAuraTriggerSpell(spellAura.m_SpellPrototype, null, 16L, -1L);
			if (BattleTipView.m_Instance != null)
			{
				BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_ZHIXING, unit);
			}
		}
		else
		{
			spellAura.RemoveAuraFlag(13);
		}
	}

	private static void SpellAuraSealJingMai(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			spellAura.m_ParamList = unit.m_Entity.m_JingMaiGraphMgr.ForbidNode(spellAura.m_SpellEffect.baseValue);
			spellAura.SetAuraFlag(14);
			if (BattleTipView.m_Instance != null)
			{
				BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_FENGMAI, unit);
			}
		}
		else
		{
			unit.m_Entity.m_JingMaiGraphMgr.PermitNode(spellAura.m_ParamList);
			spellAura.RemoveAuraFlag(14);
		}
	}

	private static void SpellAuraChaos(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			spellAura.SetAuraFlag(15);
			unit.m_MoveComponent.StopFindWay();
			unit.HandleAuraTriggerSpell(spellAura.m_SpellPrototype, null, 16L, -1L);
			if (BattleTipView.m_Instance != null)
			{
				BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_HUNLUAN, unit);
			}
		}
		else
		{
			spellAura.RemoveAuraFlag(15);
		}
	}

	private static void SpellAuraProtectBuff(bool apply, SpellAura spellAura)
	{
		if (!(WorldManager.Instance.GetUnit(spellAura.m_nTargetId) == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(18);
			}
			else
			{
				spellAura.RemoveAuraFlag(18);
			}
		}
	}

	private static void SpellAuraProtectDebuff(bool apply, SpellAura spellAura)
	{
		if (!(WorldManager.Instance.GetUnit(spellAura.m_nTargetId) == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(19);
			}
			else
			{
				spellAura.RemoveAuraFlag(19);
			}
		}
	}

	private void SpellAuraSpeedDown(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellAuraTriggerSpell(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(9);
				unit.AddAuraTriggerSpell(spellAura.m_SpellEffect.id, spellAura.m_SpellPrototype, spellAura.m_nCasterId, unit, spellAura);
			}
			else
			{
				spellAura.RemoveAuraFlag(9);
				unit.RemoveAuraTriggerSpell(spellAura.m_SpellEffect.id, spellAura.m_nCasterId, spellAura);
			}
		}
	}

	private static void SpellAuraDamageHealth(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(6);
		}
		else
		{
			spellAura.RemoveAuraFlag(6);
		}
	}

	private static void SpellAuraDamageAbsorb(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null || !(WorldManager.Instance.GetEntity(spellAura.m_nTargetId) is NpcEntity npcEntity))
		{
			return;
		}
		int num = 0;
		if (npcEntity.m_NpcPrototype != null)
		{
			num = npcEntity.m_NpcPrototype.npcAttribute;
		}
		if (apply)
		{
			float num2 = (float)spellAura.m_nDmgBonusCurrent / (float)spellAura.m_nDmgBonus;
			unit.m_UnitHead.SetHideQiDunBar(hideQiDunbar: false);
			unit.m_UnitHead.RefreshQiDun(mbShow: true, num2);
			if (WorldManager.Instance.IsPlayer(unit.guid))
			{
				MonoSingleton<PlayerStatusUI>.Instance.SetPlayerQiDun(visible: false);
				MonoSingleton<PlayerStatusUI>.Instance.SetPlayerQiDun(visible: true, num2);
			}
			else if (NpcPrototype.GetInfoById(npcEntity.protoGuid) != null && (num & 0x10) != 0)
			{
				MonoSingleton<UpdateBossHP>.Instance.SetBossQiDunUI(visible: false);
				MonoSingleton<UpdateBossHP>.Instance.SetBossQiDunUI(visible: true, num2);
			}
			spellAura.SetAuraFlag(5);
		}
		else
		{
			if (WorldManager.Instance.IsPlayer(unit.guid))
			{
				MonoSingleton<PlayerStatusUI>.Instance.SetPlayerQiDun(visible: false);
			}
			else if (NpcPrototype.GetInfoById(npcEntity.protoGuid) != null && (num & 0x10) != 0)
			{
				MonoSingleton<UpdateBossHP>.Instance.SetBossQiDunUI(visible: false);
			}
			MonoSingleton<UpdateBossHP>.Instance.SetBossQiDunUI(visible: false);
			unit.m_UnitHead.SetHideQiDunBar(hideQiDunbar: true);
			spellAura.RemoveAuraFlag(5);
		}
	}

	private static void SpellAuraImmune(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.m_ParamList = Tools.String2IntList64(spellAura.m_SpellEffect.miscValue2);
			spellAura.SetAuraFlag(10);
		}
		else
		{
			spellAura.RemoveAuraFlag(10);
		}
	}

	private static void SpellAuraIgnoreWaiDefence(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(21);
		}
		else
		{
			spellAura.RemoveAuraFlag(21);
		}
	}

	private static void SpellAuraIgnoreNeiDefence(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(22);
		}
		else
		{
			spellAura.RemoveAuraFlag(22);
		}
	}

	private static void SpellAuraIgnoreDefence(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(23);
		}
		else
		{
			spellAura.RemoveAuraFlag(23);
		}
	}

	private static void SpellAuraModContainer(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellAuraModFlySword(bool apply, SpellAura spellAura)
	{
		spellAura.m_ParamList3 = Tools.String2IntList(spellAura.m_SpellEffect.miscValue2);
	}

	private static void SpellAuraChongWuJiaoHu(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null) && unit is PlayerController)
		{
			if (apply)
			{
				WorldManager.Instance.m_PlayerEntity.SetCanJiaoHuChongWuType(spellAura.m_SpellEffect.miscValue);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.RemoveCanJiaoHuChongWuGuid(spellAura.m_SpellEffect.miscValue);
			}
		}
	}

	private static void SpellAuraMpShield(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(27);
		}
		else
		{
			spellAura.RemoveAuraFlag(27);
		}
	}

	private static void SpellAddHaoganPercent(bool apply, SpellAura spellAura)
	{
	}

	private static void SpellHpAddReduce(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(28);
		}
		else
		{
			spellAura.RemoveAuraFlag(28);
		}
	}

	private static void SPELL_4SPELL(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(29);
		}
		else
		{
			spellAura.RemoveAuraFlag(29);
		}
	}

	private static void SpellAuraModSfx(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			string[] array = spellAura.m_SpellEffect.miscValue2.Split('^');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('~');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result))
				{
					if (unit.m_ModSpellCastSfx.ContainsKey(result))
					{
						unit.m_ModSpellCastSfx[result] = array2[1];
					}
					else
					{
						unit.m_ModSpellCastSfx.Add(result, array2[1]);
					}
				}
			}
			return;
		}
		string[] array3 = spellAura.m_SpellEffect.miscValue2.Split('|');
		for (int j = 0; j < array3.Length; j++)
		{
			string[] array4 = array3[j].Split('&');
			if (array4.Length == 2 && int.TryParse(array4[0], out var result2))
			{
				unit.m_ModSpellCastSfx.Remove(result2);
			}
		}
	}

	private static void SpellAuraSilence(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (unit == null)
		{
			return;
		}
		if (apply)
		{
			spellAura.m_ParamList = new List<long>();
			List<long> list = Tools.RandomSortList(unit.m_Entity.m_SpellManager.GetAllUseSpell());
			for (int i = 0; i < spellAura.m_SpellEffect.miscValue; i++)
			{
				if (i < list.Count)
				{
					spellAura.m_ParamList.Add(list[i]);
					unit.m_SilencedSpellList.Add(list[i]);
				}
			}
			if (BattleTipView.m_Instance != null)
			{
				BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_CHENMO, unit);
			}
		}
		else
		{
			for (int j = 0; j < spellAura.m_ParamList.Count; j++)
			{
				unit.m_SilencedSpellList.Remove((int)spellAura.m_ParamList[j]);
			}
		}
		MainView.instance?.RefreshPlayerStatusUI();
	}

	private static void SpellAuraInevitable2(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(26);
		}
		else
		{
			spellAura.RemoveAuraFlag(26);
		}
	}

	private static void SpellAuraInevitable(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(25);
		}
		else
		{
			spellAura.RemoveAuraFlag(25);
		}
	}

	private static void SpellAuraUpdateableWord(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.m_worked = false;
			spellAura.m_WordEntry = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, spellAura.m_SpellEffect.baseValue, spellAura.m_SpellEffect.baseValue2, WordEntryLooter.CreateHighWordEntryType.None, -1L);
		}
		else
		{
			spellAura.m_worked = false;
			spellAura.m_WordEntry.Clear();
		}
	}

	private static void SpellAuraImmortal(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(24);
		}
		else
		{
			spellAura.RemoveAuraFlag(24);
		}
	}

	private static void SpellAuraInvincible(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(11);
		}
		else
		{
			spellAura.RemoveAuraFlag(11);
		}
	}

	private static void SpellAuraAbsorbMp(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(12);
		}
		else
		{
			spellAura.RemoveAuraFlag(12);
		}
	}

	private static void SpellAuraDamageReflect(bool apply, SpellAura spellAura)
	{
		if (apply)
		{
			spellAura.SetAuraFlag(4);
		}
		else
		{
			spellAura.RemoveAuraFlag(4);
		}
	}

	private static void SpellAuraModAttrMulti(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.m_ParamList = Tools.String2IntList64(spellAura.m_SpellEffect.miscValue2);
				spellAura.SetAuraFlag(16);
			}
			else
			{
				spellAura.RemoveAuraFlag(16);
			}
			unit.m_Entity.m_AttriManager.SetDirty();
		}
	}

	private static void SpellAuraFighter(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				spellAura.SetAuraFlag(17);
				return;
			}
			spellAura.RemoveAuraFlag(17);
			unit.m_ComboCount = 0;
		}
	}

	private static void SpellAuraModAttrAddtion(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				unit.SetAttriGainAdditionRand(spellAura.m_SpellEffect.baseValue2, spellAura.m_nDmgBonus, spellAura.m_SpellEffect.baseValue3);
			}
			else
			{
				unit.SetAttriGainAdditionRand(spellAura.m_SpellEffect.baseValue2, -spellAura.m_nDmgBonus, spellAura.m_SpellEffect.baseValue3);
			}
		}
	}

	private static void SpellAuraConsumeAttrReduce(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null))
		{
			if (apply)
			{
				unit.SetAttriConsumeReduceRand(spellAura.m_SpellEffect.baseValue2, spellAura.m_nDmgBonus, spellAura.m_SpellEffect.baseValue3);
			}
			else
			{
				unit.SetAttriConsumeReduceRand(spellAura.m_SpellEffect.baseValue2, -spellAura.m_nDmgBonus, spellAura.m_SpellEffect.baseValue3);
			}
		}
	}

	private static void SpellAuraModAttr(bool apply, SpellAura spellAura)
	{
		UnitController unit = WorldManager.Instance.GetUnit(spellAura.m_nTargetId);
		if (!(unit == null) && unit.m_Entity != null && unit.m_Entity.m_AttriManager != null)
		{
			if (apply)
			{
				spellAura.SetAuraFlag(0);
			}
			else
			{
				spellAura.RemoveAuraFlag(0);
			}
			unit.m_Entity.m_AttriManager.SetDirty();
			unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		}
	}

	public void RemoveSelf()
	{
		ApplyModifiers(enable: false);
		UnitController unit = WorldManager.Instance.GetUnit(m_nTargetId);
		unit?.HandleAuraTriggerSpell(m_SpellPrototype, unit, 32L, m_SpellEffect.effectSubType);
		EffectManager.Instance.RemoveEffect(m_SfxId);
		m_Deleted = true;
		Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.BuffEnd, m_nCasterId, m_SpellEffect.id);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnListener));
	}

	public bool ManagedUpdate()
	{
		UpdateTimer();
		UpdateAura();
		UpdateUpdateableWord();
		return m_Deleted;
	}

	public void UpdateUpdateableWord()
	{
		if (m_SpellEffect.effectSubType != 41 || m_Attacker == null)
		{
			return;
		}
		if (m_worked)
		{
			if ((m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) >= m_SpellEffect.miscValue3 && m_SpellEffect.calType == 1) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) <= m_SpellEffect.miscValue3 && m_SpellEffect.calType == 2) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) >= m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.calType2) * m_SpellEffect.miscValue3 / 100 && m_SpellEffect.calType == 4) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) <= m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.calType2) * m_SpellEffect.miscValue3 / 100 && m_SpellEffect.calType == 5))
			{
				m_worked = false;
				m_Target.m_Entity.m_WordEntryManager.RemoveWordEntryFromSpellEffect(this);
			}
		}
		else if ((m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) < m_SpellEffect.miscValue3 && m_SpellEffect.calType == 1) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) > m_SpellEffect.miscValue3 && m_SpellEffect.calType == 2) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) < m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.calType2) * m_SpellEffect.miscValue3 / 100 && m_SpellEffect.calType == 4) || (m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.miscValue) > m_Target.m_Entity.m_AttriManager.GetAttriResult((AttriType)m_SpellEffect.calType2) * m_SpellEffect.miscValue3 / 100 && m_SpellEffect.calType == 5))
		{
			m_worked = true;
			m_Target.m_Entity.m_WordEntryManager.AddWordEntryFromSpellEffect(this);
		}
	}

	public void UpdateAura()
	{
		if (m_SpellEffect != null && m_Target != null && m_Attacker != null && Time.time - UpdateTimer >= 1f)
		{
			UpdateTimer = Time.time;
			if (m_SpellEffect.effectSubType == 30)
			{
				int mod = tempSpell.CalBuffDamage(m_SpellEffect, m_Target, m_Attacker);
				SetMod(mod);
			}
		}
		if (m_SpellEffect.effectSubType != 21 || m_Attacker == null)
		{
			return;
		}
		m_ParamList2.Clear();
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController == null)
			{
				continue;
			}
			if (m_SpellEffect.calType == 0)
			{
				if (!(m_Attacker == unitController) && m_Attacker.CanAttack(unitController) && (m_Attacker.transform.position - unitController.transform.position).magnitude < m_SpellEffect.effectRange)
				{
					m_ParamList2.Add(unitController.m_Entity.guid);
				}
			}
			else if (m_SpellEffect.calType == 1 && m_Attacker == unitController)
			{
				m_ParamList2.Add(unitController.m_Entity.guid);
			}
		}
		for (int i = 0; i < m_ParamList.Count; i++)
		{
			if (!m_ParamList2.Contains(m_ParamList[i]))
			{
				UnitController unit = WorldManager.Instance.GetUnit(m_ParamList[i]);
				m_ParamList.RemoveAt(i);
				i--;
				for (int j = 0; j < m_ParamList3.Count; j++)
				{
					unit?.RemoveSpellAuraBySpellEffectId(m_ParamList3[j]);
				}
			}
		}
		for (int k = 0; k < m_ParamList2.Count; k++)
		{
			if (m_ParamList.Contains(m_ParamList2[k]))
			{
				continue;
			}
			UnitController unit2 = WorldManager.Instance.GetUnit(m_ParamList2[k]);
			m_ParamList.Add(m_ParamList2[k]);
			for (int l = 0; l < m_ParamList3.Count; l++)
			{
				SpellEffect.mTemplateList.TryGetValue(m_ParamList3[l], out var value);
				if (value != null)
				{
					m_Spell.EffectAddAura(value, 0, unit2, m_Attacker);
				}
			}
		}
	}

	public void Save(JsonData data)
	{
		data["spellid"] = m_SpellPrototype.id;
		data["effectid"] = m_SpellEffect.id;
		data["m_nCasterId"] = m_nCasterId;
		data["m_nTargetId"] = m_nTargetId;
		data["m_nDurationMax"] = m_nDurationMax;
		data["m_nDurationRemain"] = m_nDurationRemain;
		data["m_nAmplitude"] = m_nAmplitude;
	}

	public void Load(JsonData data)
	{
		int num = (int)data["spellid"];
		_ = (int)data["effectid"];
		m_SpellPrototype = SpellPrototype.GetSpellProtype(num);
		if (m_SpellPrototype != null && SpellEffect.mTemplateList.TryGetValue(num, out m_SpellEffect))
		{
			m_nCasterId = (int)data["m_nCasterId"];
			m_nTargetId = (int)data["m_nTargetId"];
			m_nDurationMax = (int)data["m_nDurationMax"];
			m_nDurationRemain = (int)data["m_nDurationRemain"];
			m_nAmplitude = (int)data["m_nAmplitude"];
		}
	}

	public int GetFlag()
	{
		return m_nFlags;
	}

	public void SetFlag(int flag)
	{
		m_nFlags |= 1 << flag;
	}

	public void RemoveFlag(int flag)
	{
		m_nFlags &= ~(1 << flag);
	}

	public bool HasFlag(int flag)
	{
		return (m_nFlags & (1 << flag)) == 1 << flag;
	}
}
