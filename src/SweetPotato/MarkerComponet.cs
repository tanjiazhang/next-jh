using System.Collections;
using UnityEngine;

namespace SweetPotato;

public class MarkerComponet : MonoBehaviour
{
	public SpellEffect spellEffect;

	public long sfxHandle;

	public UnitController parent;

	public SphereCollider m_SphereCollider;

	private bool m_triggered;

	private void Start()
	{
		if (spellEffect.baseValue == 1)
		{
			StartCoroutine(EWaitCast((float)spellEffect.baseValue2 / 1000f, spellEffect.baseValue3));
		}
		StartCoroutine(EWaitEndMarker((float)spellEffect.duration / 1000f));
	}

	private void EndMarker()
	{
		parent.RemoveMarker(this);
	}

	public IEnumerator EWaitCast(float waitTime, int count)
	{
		while (count > 0)
		{
			yield return new WaitForSeconds(waitTime);
			count--;
			Spell spell = parent.CastSpellDirect(spellEffect.miscValue, 0L, doEffect: true, base.transform);
			if (spell != null && (bool)m_SphereCollider)
			{
				spell.m_OverriedEffectRange = m_SphereCollider.radius;
			}
		}
		EndMarker();
	}

	public IEnumerator EWaitEndMarker(float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		EndMarker();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_triggered || spellEffect.baseValue != 0)
		{
			return;
		}
		UnitController unitController = other.transform.parent?.parent?.GetComponent<UnitController>();
		if (unitController == null)
		{
			unitController = other.GetComponent<UnitController>();
		}
		if (unitController != null && parent.CanAttack(unitController))
		{
			m_triggered = false;
			Spell spell = parent.CastSpellDirect(spellEffect.miscValue, unitController.m_Entity.guid, doEffect: true, base.transform);
			if ((bool)m_SphereCollider)
			{
				spell.m_OverriedEffectRange = m_SphereCollider.radius;
			}
			StartCoroutine(EWaitEndMarker(0.1f));
		}
	}
}
