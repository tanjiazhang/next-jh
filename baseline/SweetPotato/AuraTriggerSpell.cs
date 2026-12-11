using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class AuraTriggerSpell
{
	public float m_lastTriggerTime;

	public bool m_bDeleted;

	public SpellPrototype m_pAuraSpellProto;

	public SpellEffect m_pAuraSpellEffect;

	public UnitController m_pOwner;

	public long m_casterGUID;

	public SpellAura m_pAura;

	public List<long> m_Params = new List<long>();

	private float m_TirggerCoolDown;

	public float m_LastTime = -1f;

	public AuraTriggerSpell()
	{
		m_lastTriggerTime = -100000f;
		m_bDeleted = false;
		m_pAuraSpellProto = null;
		m_pAuraSpellEffect = null;
		m_pOwner = null;
		m_casterGUID = 0L;
	}

	public void Init()
	{
		m_Params.Clear();
		string[] array = m_pAuraSpellEffect.miscValue2.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (int.TryParse(array[i], out result))
			{
				m_Params.Add(result);
			}
		}
		m_TirggerCoolDown = m_pAuraSpellEffect.auraTriggerCoolDown;
	}

	private float GetTriggerCollDown()
	{
		if (m_pAuraSpellEffect == null)
		{
			return 0f;
		}
		float value = m_TirggerCoolDown;
		m_pOwner.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_TRIGGER_TIME, m_pAuraSpellProto, ref value, m_pAuraSpellEffect);
		return Mathf.Clamp(value, 0f, value);
	}

	public bool DoTriggerSpellForce()
	{
		float triggerCollDown = GetTriggerCollDown();
		if (Time.time - m_lastTriggerTime < triggerCollDown / 1000f)
		{
			return false;
		}
		m_lastTriggerTime = Time.time;
		if (m_pAuraSpellEffect.calType3 == 0)
		{
			TriggerSpell();
		}
		return true;
	}

	public bool DoTriggerSpell(UnitController pEnemy, SpellPrototype pCastingSpell, long typeFlag, long param0 = -2L)
	{
		if (m_pAuraSpellEffect == null)
		{
			return false;
		}
		if ((typeFlag & m_pAuraSpellEffect.auraTriggerOccasion) == 0L)
		{
			return false;
		}
		if ((typeFlag & 0x800000) > 0)
		{
			string[] array = m_pAuraSpellEffect.miscValue2.Split('|');
			if (array.Length != 0)
			{
				string[] array2 = array;
				foreach (string s in array2)
				{
					if (!m_pOwner.m_Entity.m_SpellManager.IsLearntSpell(int.Parse(s)))
					{
						return false;
					}
				}
			}
		}
		float num = m_pAuraSpellEffect.odds;
		if (Random.Range(0f, 100f) >= num)
		{
			return false;
		}
		float triggerCollDown = GetTriggerCollDown();
		if (Time.time - m_lastTriggerTime < triggerCollDown / 1000f)
		{
			return false;
		}
		if (typeFlag == 2097152 && BattleTipView.m_Instance != null)
		{
			BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_ZOUHUORUMO, pEnemy);
		}
		if (typeFlag == 1 && pCastingSpell != null)
		{
			_ = pCastingSpell.spellRealType;
			_ = 6;
		}
		if (m_pAuraSpellEffect.sfxMissile.Length > 0)
		{
			bool flag = false;
			string[] array2 = m_pAuraSpellEffect.sfxMissile.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 0)
				{
					continue;
				}
				if (array3[0].Equals("0"))
				{
					if (array3.Length >= 4 && int.TryParse(array3[1], out var result) && int.TryParse(array3[2], out var result2) && int.TryParse(array3[3], out var result3) && (result3 != 0 || m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result) <= result2) && (result3 != 1 || m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result) >= result2))
					{
						flag = true;
						break;
					}
				}
				else if (array3[0].Equals("1"))
				{
					if (array3.Length >= 5 && int.TryParse(array3[1], out var result4) && int.TryParse(array3[2], out var result5) && int.TryParse(array3[3], out var result6) && int.TryParse(array3[4], out var result7) && (result7 != 0 || m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result4) <= m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result5) * result6 / 100) && (result7 != 1 || m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result4) >= m_pOwner.m_Entity.m_AttriManager.GetAttriResult((AttriType)result5) * result6 / 100))
					{
						flag = true;
						break;
					}
				}
				else if (array3[0].Equals("2"))
				{
					if (array3.Length >= 2 && int.TryParse(array3[1], out var result8) && !m_pOwner.HasSpellAuraById(result8))
					{
						flag = true;
						break;
					}
				}
				else if (array3[0].Equals("3"))
				{
					if (array3.Length >= 2 && int.TryParse(array3[1], out var result9) && !m_pOwner.HasSpellAuraByEffectType(result9))
					{
						flag = true;
						break;
					}
				}
				else if (array3[0].Equals("4"))
				{
					if (!m_pOwner.m_IsInCombat)
					{
						flag = true;
					}
				}
				else if (array3[0].Equals("5"))
				{
					flag = ((m_pOwner != null && m_pOwner.m_Entity != null && m_pOwner.m_Entity.m_haveMale && m_pOwner.m_Entity.IsMale()) ? true : false);
				}
				else if (array3[0].Equals("6"))
				{
					if (array3.Length >= 3 && int.TryParse(array3[1], out var result10) && int.TryParse(array3[2], out var result11) && m_pOwner.GetSpellAuraStackCountBySpellEffectId(result10) < result11)
					{
						flag = true;
						break;
					}
				}
				else
				{
					array3[0].Equals("7");
				}
			}
			if (flag)
			{
				return false;
			}
		}
		if (m_pAuraSpellEffect.calType3 == 5)
		{
			TriggerAttri();
			return true;
		}
		if (m_Params.Count > 0 && !m_Params.Contains(param0))
		{
			return false;
		}
		m_lastTriggerTime = Time.time;
		if (m_pAuraSpellEffect.calType3 == 0)
		{
			TriggerSpell();
		}
		else if (m_pAuraSpellEffect.calType3 == 1)
		{
			TriggerStack();
		}
		else if (m_pAuraSpellEffect.calType3 == 2)
		{
			UnitController unit = WorldManager.Instance.GetUnit(m_casterGUID);
			TriggerAddTargetBuff(unit, pEnemy, m_pAuraSpellEffect.miscValue);
		}
		else if (m_pAuraSpellEffect.calType3 == 3)
		{
			m_pOwner.CastSpellDirect(param0, 0L, doEffect: true);
		}
		else if (m_pAuraSpellEffect.calType3 == 4)
		{
			TriggerStack(doeffect: false);
		}
		else if (m_pAuraSpellEffect.calType3 == 6)
		{
			UnitController unit2 = WorldManager.Instance.GetUnit(m_casterGUID);
			TriggerAddTargetBuff(pEnemy, unit2, m_pAuraSpellEffect.miscValue);
		}
		return true;
	}

	private void TriggerAttri()
	{
		if (!(m_pOwner == null) && m_pOwner.m_Entity != null && m_pOwner.m_Entity.m_SpellManager != null)
		{
			if (m_pOwner.m_Entity.m_SpellManager.GetFullLvSpellCount() == m_pAuraSpellEffect.miscValue)
			{
				m_pAura.m_ParamList = Tools.String2IntList64(m_pAura.m_SpellEffect.miscValue2);
				m_pAura.SetMod(m_pAura.m_SpellEffect.baseValue);
				m_pAura.SetAuraFlag(16);
			}
			else
			{
				m_pAura.RemoveAuraFlag(16);
			}
			m_pOwner.m_Entity.m_AttriManager.SetDirty();
			m_pOwner.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		}
	}

	private void TriggerAddTargetBuff(UnitController caster, UnitController target, int effectId)
	{
		if (caster != null)
		{
			caster.CastEffect(effectId, null, target.m_Entity.guid);
		}
	}

	private void TriggerStack(bool doeffect = true)
	{
		if (m_pAura != null)
		{
			SpellAura.mSpellAuraFunc[m_pAura.m_SpellEffect.effectSubType](apply: false, m_pAura);
			bool num = m_pAura.AddStackCount();
			SpellAura.mSpellAuraFunc[m_pAura.m_SpellEffect.effectSubType](apply: true, m_pAura);
			if (!num && m_pAuraSpellEffect.miscValue3 != 0)
			{
				SpellAura.mSpellAuraFunc[m_pAura.m_SpellEffect.effectSubType](apply: false, m_pAura);
				m_pAura.ResetStackCount();
				SpellAura.mSpellAuraFunc[m_pAura.m_SpellEffect.effectSubType](apply: true, m_pAura);
				long num2 = 0L;
				num2 = (((m_pAuraSpellEffect.auraTriggerOccasion & 0x40000000) <= 0) ? m_pOwner.GetAttackTarget() : m_pOwner.m_Entity.guid);
				m_pOwner.CastSpellDirect(m_pAuraSpellEffect.miscValue3, num2, doeffect);
			}
		}
	}

	private void TriggerSpell(bool doeffect = true)
	{
		long num = 0L;
		num = (((m_pAuraSpellEffect.auraTriggerOccasion & 0x40000000) <= 0) ? m_pOwner.GetAttackTarget() : m_pOwner.m_Entity.guid);
		m_pOwner.CastSpellDirect(m_pAuraSpellEffect.miscValue, num, doeffect);
		if ((m_pAuraSpellEffect.auraTriggerOccasion & 0x20000000) > 0)
		{
			m_pOwner.RemoveSpellAuraBySpellId(m_pAuraSpellProto.id);
		}
	}

	public void ManagedUpdate()
	{
		if ((0x100000 & m_pAuraSpellEffect.auraTriggerOccasion) > 0)
		{
			if (Time.time - m_LastTime < 0.3f)
			{
				return;
			}
			m_LastTime = Time.time;
			DoTriggerSpell(null, null, m_pAuraSpellEffect.auraTriggerOccasion, -2L);
		}
		if ((0x800000 & m_pAuraSpellEffect.auraTriggerOccasion) > 0 && !(Time.time - m_LastTime < (float)m_pAuraSpellEffect.auraTriggerCoolDown / 1000f))
		{
			m_LastTime = Time.time;
			string[] array = m_pAuraSpellEffect.miscValue2.Split('|');
			int result = 0;
			if (array.Length == 0 || !int.TryParse(array[0], out result))
			{
				result = -2;
			}
			DoTriggerSpell(null, null, m_pAuraSpellEffect.auraTriggerOccasion, result);
		}
	}
}
