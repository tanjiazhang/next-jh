using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class Arrow
{
	public static Spell m_Spell = new Spell();

	public ARROW_TYPE m_ArrowType;

	public UnitController m_TargetController;

	public float m_Speed = 1f;

	public SpellEffect m_SpellEffect;

	public long m_Sfx = -1L;

	public UnitController m_ParentUnitController;

	public float m_MaxDuration = -1f;

	public float m_MaxDistance = -1f;

	public Vector3 m_InitPos = Vector3.zero;

	public Vector3 m_CurrentPos = Vector3.zero;

	public Vector3 m_Direction = Vector3.zero;

	public float m_FlyTime;

	public float m_RotatoTime;

	public int m_CastSpellId = -1;

	public float m_CastSpellInterval = -1f;

	public float m_LastCastSpellTime = -1f;

	public List<EffectAdditionalParam> m_EffectAdditionalParams;

	private int m_ArrowHitCount;

	public void InitMissile(string sfx, Vector3 dir, UnitController target, float speed, SpellEffect spelleffect, UnitController parent, float duration)
	{
		m_ParentUnitController = parent;
		m_ArrowType = ARROW_TYPE.AT_MISSILE;
		m_TargetController = target;
		m_Direction = dir;
		m_InitPos = m_ParentUnitController.transform.position + Vector3.up * 0.5f;
		m_CurrentPos = m_InitPos;
		m_Speed = speed;
		m_SpellEffect = spelleffect;
		m_MaxDuration = duration;
		m_Sfx = EffectManager.Instance.PlayEffect(m_ParentUnitController, sfx, parent.gameObject, follow: false, m_InitPos, Quaternion.identity, Vector3.one);
		m_RotatoTime = 0f;
	}

	public void InitArrow(string sfx, Vector3 dir, float speed, SpellEffect spelleffect, UnitController parent, float duration)
	{
		m_ParentUnitController = parent;
		m_ArrowType = ARROW_TYPE.AT_ARROW;
		m_Direction = dir;
		m_Direction.Normalize();
		m_InitPos = m_ParentUnitController.transform.position + Vector3.up * 0.5f;
		m_CurrentPos = m_InitPos;
		m_Speed = speed;
		m_SpellEffect = spelleffect;
		m_MaxDuration = duration;
		m_Sfx = EffectManager.Instance.PlayEffect(m_ParentUnitController, sfx, parent.gameObject, follow: false, m_InitPos, Quaternion.identity, Vector3.one);
	}

	public void InitArrow2(string sfx, Vector3 dir, float speed, SpellEffect spelleffect, UnitController parent, float duration)
	{
		m_ParentUnitController = parent;
		m_ArrowType = ARROW_TYPE.AT_ARROW2;
		m_Direction = dir;
		m_Direction.Normalize();
		m_InitPos = m_ParentUnitController.transform.position + Vector3.up * 0.5f;
		m_CurrentPos = m_InitPos;
		m_Speed = speed;
		m_SpellEffect = spelleffect;
		m_MaxDuration = duration;
		m_Sfx = EffectManager.Instance.PlayEffect(m_ParentUnitController, sfx, parent.gameObject, follow: false, m_InitPos, Quaternion.identity, Vector3.one);
		m_ArrowHitCount = 0;
	}

	public void InitArrowLine(SpellEffect spelleffect, Vector3 dir, float speed, float maxDistance, UnitController parent)
	{
		m_ParentUnitController = parent;
		m_ArrowType = ARROW_TYPE.AT_ARROW_LINE;
		m_Speed = speed;
		m_Direction = dir;
		m_Direction.Normalize();
		m_InitPos = m_ParentUnitController.transform.position + Vector3.up * 0.5f;
		if (!string.IsNullOrWhiteSpace(spelleffect.socketInfo) && parent != null && parent.m_FashionComponent != null && parent.m_FashionComponent.TryFindSocketTransform(spelleffect.socketInfo, out var socketTransform))
		{
			m_InitPos = socketTransform.position;
		}
		m_CurrentPos = m_InitPos;
		m_SpellEffect = spelleffect;
		m_Sfx = EffectManager.Instance.PlayEffect(m_ParentUnitController, spelleffect.sfxMissile, parent.gameObject, follow: false, m_InitPos, Quaternion.identity, Vector3.one);
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		m_MaxDistance = maxDistance;
	}

	public void InitArrowLineCastSpell(SpellEffect spelleffect, Vector3 dir, float speed, float maxDistance, UnitController parent, int castSpellId, float castInterval)
	{
		m_ParentUnitController = parent;
		m_ArrowType = ARROW_TYPE.AT_ARROW_LINE_CAST_SPELL;
		m_Speed = speed;
		m_Direction = dir;
		m_Direction.Normalize();
		m_InitPos = m_ParentUnitController.transform.position + Vector3.up * 0.5f;
		if (!string.IsNullOrWhiteSpace(spelleffect.socketInfo) && parent != null && parent.m_FashionComponent != null && parent.m_FashionComponent.TryFindSocketTransform(spelleffect.socketInfo, out var socketTransform))
		{
			m_InitPos = socketTransform.position;
		}
		m_CurrentPos = m_InitPos;
		m_SpellEffect = spelleffect;
		m_Sfx = EffectManager.Instance.PlayEffect(m_ParentUnitController, spelleffect.sfxMissile, parent.gameObject, follow: false, m_InitPos, Quaternion.identity, Vector3.one);
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		m_MaxDistance = maxDistance;
		m_CastSpellId = castSpellId;
		m_CastSpellInterval = castInterval;
		m_LastCastSpellTime = -1f;
	}

	public bool ManagedUpdate()
	{
		if (m_ArrowType == ARROW_TYPE.AT_MISSILE)
		{
			return UpdateMissile();
		}
		if (m_ArrowType == ARROW_TYPE.AT_ARROW)
		{
			return UpdateArrow();
		}
		if (m_ArrowType == ARROW_TYPE.AT_ARROW2)
		{
			return UpdateArrow2();
		}
		if (m_ArrowType == ARROW_TYPE.AT_ARROW_LINE)
		{
			return UpdateArrowLine();
		}
		if (m_ArrowType == ARROW_TYPE.AT_ARROW_LINE_CAST_SPELL)
		{
			return UpdateArrowLineCastSpell();
		}
		return false;
	}

	public bool UpdateMissile()
	{
		float deltaTime = Time.deltaTime;
		m_FlyTime += deltaTime;
		m_RotatoTime += deltaTime;
		Vector3 vector = m_TargetController.transform.position + Vector3.up * 0.5f - m_CurrentPos;
		m_Direction = Vector3.Slerp(m_Direction.normalized, vector.normalized, m_RotatoTime / 5f);
		m_Direction.Normalize();
		float num = deltaTime * m_Speed;
		Vector3 vector2 = m_Direction * num;
		m_CurrentPos += vector2;
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		if (num > vector.magnitude)
		{
			Remove();
			Hit(m_TargetController);
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			return true;
		}
		if (m_FlyTime > m_MaxDuration)
		{
			Remove();
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			return true;
		}
		return false;
	}

	public bool UpdateArrow()
	{
		float deltaTime = Time.deltaTime;
		m_FlyTime += deltaTime;
		m_Direction.Normalize();
		float num = deltaTime * m_Speed;
		Vector3 vector = m_Direction * num;
		Vector3 currentPos = m_CurrentPos;
		m_CurrentPos += vector;
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		int layerMask = -1;
		if (Physics.Raycast(currentPos, m_Direction, out var hitInfo, num, layerMask))
		{
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			if (hitInfo.collider.transform.parent.parent != null)
			{
				UnitController component = hitInfo.collider.transform.parent.parent.GetComponent<UnitController>();
				if (component == null)
				{
					component = hitInfo.collider.GetComponent<UnitController>();
				}
				if (component != null && component != m_ParentUnitController && !component.m_Entity.IsDead() && m_ParentUnitController.CanAttack(component))
				{
					Remove();
					Hit(component);
					return true;
				}
			}
		}
		if (m_FlyTime > m_MaxDuration)
		{
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			Remove();
			return true;
		}
		return false;
	}

	public bool UpdateArrow2()
	{
		float deltaTime = Time.deltaTime;
		m_FlyTime += deltaTime;
		m_Direction.Normalize();
		float num = deltaTime * m_Speed;
		Vector3 vector = m_Direction * num;
		_ = m_CurrentPos;
		m_CurrentPos += vector;
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		if (m_FlyTime >= (float)m_SpellEffect.amplitude / 1000f * (float)(m_ArrowHitCount + 1))
		{
			m_ArrowHitCount++;
			HitBomb();
		}
		if (m_FlyTime > m_MaxDuration)
		{
			Remove();
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			return true;
		}
		return false;
	}

	public bool UpdateArrowLine()
	{
		float deltaTime = Time.deltaTime;
		m_FlyTime += deltaTime;
		float num = deltaTime * m_Speed;
		Vector3 vector = m_Direction * num;
		Vector3 currentPos = m_CurrentPos;
		m_CurrentPos += vector;
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		EffectManager.Instance.SetRotation(m_Sfx, Quaternion.LookRotation(m_Direction));
		int layerMask = -1;
		if (Physics.Raycast(currentPos, m_Direction, out var hitInfo, num, layerMask))
		{
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			if (hitInfo.collider?.transform?.parent?.parent != null)
			{
				UnitController component = hitInfo.collider.transform.parent.parent.GetComponent<UnitController>();
				if (component == null)
				{
					component = hitInfo.collider.GetComponent<UnitController>();
				}
				if (component != null && component != m_ParentUnitController && !component.m_Entity.IsDead() && m_ParentUnitController.CanAttack(component))
				{
					Hit(component);
				}
			}
			Remove();
			return true;
		}
		if (Vector3.Distance(m_CurrentPos, m_InitPos) >= m_MaxDistance)
		{
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			Remove();
			return true;
		}
		return false;
	}

	public bool UpdateArrowLineCastSpell()
	{
		float deltaTime = Time.deltaTime;
		m_FlyTime += deltaTime;
		float num = deltaTime * m_Speed;
		Vector3 vector = m_Direction * num;
		_ = m_CurrentPos;
		m_CurrentPos += vector;
		EffectManager.Instance.SetPosition(m_Sfx, m_CurrentPos);
		EffectManager.Instance.SetRotation(m_Sfx, Quaternion.LookRotation(m_Direction));
		if (m_ParentUnitController != null && m_CastSpellInterval > 0f && m_CastSpellId > 0 && Time.time - m_LastCastSpellTime >= m_CastSpellInterval)
		{
			Transform effectTransform = EffectManager.Instance.GetEffectTransform(m_Sfx);
			List<EffectAdditionalParam> list = null;
			if (m_EffectAdditionalParams != null)
			{
				list = new List<EffectAdditionalParam>();
				foreach (EffectAdditionalParam effectAdditionalParam in m_EffectAdditionalParams)
				{
					list.Add(new EffectAdditionalParam
					{
						damageAddPct = effectAdditionalParam.consumeBuffAddDamageMult * (float)effectAdditionalParam.consumeBuffCount
					});
				}
			}
			m_ParentUnitController.CastSpellDirect(m_CastSpellId, 0L, doEffect: true, effectTransform, changePianXiang: false, notEnterCombat: false, m_CurrentPos, list);
			m_LastCastSpellTime = Time.time;
		}
		if (Vector3.Distance(m_CurrentPos, m_InitPos) >= m_MaxDistance)
		{
			EffectManager.Instance.PlayEffect(m_ParentUnitController, m_SpellEffect.sfxMissileHit, m_ParentUnitController.gameObject, follow: false, m_CurrentPos, Quaternion.identity, Vector3.one);
			Remove();
			return true;
		}
		return false;
	}

	public void Remove()
	{
		EffectManager.Instance.RemoveEffect(m_Sfx);
	}

	public void HitBomb()
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && m_ParentUnitController.CanAttack(unitController) && (m_CurrentPos - unitController.transform.position).magnitude < (float)m_SpellEffect.baseValue3)
			{
				Hit(unitController);
			}
		}
	}

	public void Hit(UnitController hitUnitController)
	{
		string[] array = m_SpellEffect.miscValue2.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && SpellEffect.mTemplateList.TryGetValue(result, out var value))
			{
				Spell.mSpellFuncs[value.effectSubType](m_Spell, value, 0, hitUnitController, m_ParentUnitController);
			}
		}
	}
}
