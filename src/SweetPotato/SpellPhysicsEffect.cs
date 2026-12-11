using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class SpellPhysicsEffect
{
	public SpellPrototype m_SpellPrototype;

	public Spell m_ParentSpell;

	public float m_PhysicsPassedTime;

	public Vector3 m_LastPosition = Vector3.zero;

	public bool m_FirstFrame = true;

	private RaycastHit m_Hit;

	public List<long> m_TargetList = new List<long>();

	public SpellPhysicsEffect(SpellPrototype spellPrototype, Spell parentSpell)
	{
		m_SpellPrototype = spellPrototype;
		m_ParentSpell = parentSpell;
	}

	public void ManagedUpdate()
	{
		if (m_FirstFrame)
		{
			m_FirstFrame = false;
			m_LastPosition = m_ParentSpell.m_pCaster.transform.position;
			return;
		}
		m_PhysicsPassedTime += Time.deltaTime;
		if (!(m_PhysicsPassedTime >= (float)m_SpellPrototype.attackFrameStart / 1000f) || !(m_PhysicsPassedTime <= (float)m_SpellPrototype.attackFrameEnd / 1000f))
		{
			return;
		}
		float num = 0.53f;
		Vector3 lastPosition = m_LastPosition;
		Vector3 vector = m_ParentSpell.m_pCaster.transform.position - lastPosition;
		float maxDistance = vector.magnitude + num * 2f;
		vector.Normalize();
		if (!Physics.SphereCast(new Ray(lastPosition - vector * num, vector), layerMask: (1 << LayerManager.layerCharactor) | (1 << LayerManager.layerOutline) | (1 << LayerManager.layerPlayer), radius: num, hitInfo: out m_Hit, maxDistance: maxDistance))
		{
			return;
		}
		UnitController component = m_Hit.collider.transform.parent.parent.GetComponent<UnitController>();
		if (!(component != null) || !(component != m_ParentSpell.m_pCaster) || !m_ParentSpell.m_pCaster.CanAttack(component) || m_TargetList.Contains(component.m_Entity.guid))
		{
			return;
		}
		string[] array = m_SpellPrototype.physicsEffect.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (int.TryParse(array[i], out result))
			{
				do_effect(result, component);
			}
		}
		m_TargetList.Add(component.m_Entity.guid);
	}

	public void do_effect(int effectid, UnitController target)
	{
		SpellEffect.mTemplateList.TryGetValue(effectid, out var value);
		if (value == null)
		{
			return;
		}
		string text = value.containerEffect;
		if (text.Length > 0 && m_ParentSpell != null && m_ParentSpell.m_pCaster != null)
		{
			foreach (SpellAura applyedAura in m_ParentSpell.m_pCaster.m_ApplyedAuras)
			{
				if (applyedAura.m_SpellEffect.effectSubType == 44 && applyedAura.m_SpellEffect.miscValue == 0 && applyedAura.m_SpellEffect.baseValue == value.id)
				{
					text = text + "|" + applyedAura.m_SpellEffect.miscValue2;
				}
				else if (applyedAura.m_SpellEffect.effectSubType == 44 && applyedAura.m_SpellEffect.miscValue == 1 && applyedAura.m_SpellEffect.baseValue == value.id)
				{
					text = applyedAura.m_SpellEffect.miscValue2;
				}
			}
		}
		if (value.effectType == 0)
		{
			Spell.mSpellFuncs[value.effectSubType](m_ParentSpell, value, 0, target, m_ParentSpell.m_pCaster);
		}
		else if (value.effectType == 1)
		{
			m_ParentSpell.EffectAddAura(value, 0, target, m_ParentSpell.m_pCaster);
		}
		if (text.Length <= 0 || m_ParentSpell == null || !(m_ParentSpell.m_pCaster != null))
		{
			return;
		}
		List<int> list = Tools.String2IntList(text);
		for (int i = 0; i < list.Count; i++)
		{
			if (SpellEffect.mTemplateList.TryGetValue(list[i], out var value2))
			{
				if (value2.effectType == 0)
				{
					Spell.mSpellFuncs[value2.effectSubType](m_ParentSpell, value2, 0, target, m_ParentSpell.m_pCaster);
				}
				else if (value2.effectType == 1)
				{
					m_ParentSpell.EffectAddAura(value2, 0, target, m_ParentSpell.m_pCaster);
				}
			}
			else if (list[i] > 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("effectId:{0} not exist", list[i]);
			}
		}
	}
}
