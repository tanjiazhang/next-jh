using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class FlySword
{
	public static Spell m_Spell = new Spell();

	public UnitController m_TargetController;

	public float m_Speed = 1f;

	public SpellEffect m_SpellEffect;

	public long m_Sfx = -1L;

	public UnitController m_pCaster;

	public Vector3 m_CurrentPos = Vector3.zero;

	public Vector3 m_Destination = Vector3.zero;

	public float m_Duration;

	public int m_Slot;

	public int m_MaxHitCount;

	public SWORD_TYPE m_Type = SWORD_TYPE.ST_FIND_TARGET;

	public bool m_FirstFind = true;

	public List<Vector3> m_Points = new List<Vector3>();

	public Vector3 m_SlotOffset = Vector3.zero;

	private float m_SpeedFactor;

	private float m_TargetStepSize;

	private float m_BezierT;

	private float m_fRotateAngle;

	private RaycastHit m_Hit;

	public List<long> m_TargetList = new List<long>();

	public Vector3 Bezier(float t, List<Vector3> p)
	{
		if (p.Count < 2)
		{
			return p[0];
		}
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < p.Count - 1; i++)
		{
			Vector3 item = (1f - t) * p[i] + t * p[i + 1];
			list.Add(item);
		}
		return Bezier(t, list);
	}

	public void Init(string sfx, Vector3 initPosition, Quaternion initRotation, float speed, SpellEffect spelleffect, UnitController parent, int slot)
	{
		m_pCaster = parent;
		if (m_pCaster.m_FlySwordArchor != Vector3.zero)
		{
			m_CurrentPos = GetOffset() + m_pCaster.m_FlySwordArchor + Vector3.up * 0.5f;
		}
		else
		{
			m_CurrentPos = initPosition + GetOffset() + m_pCaster.m_FlySwordArchor + Vector3.up * 0.5f;
		}
		m_Speed = speed;
		m_SpellEffect = spelleffect;
		m_MaxHitCount = spelleffect.miscValue;
		m_Duration = (float)spelleffect.duration / 1000f;
		m_Sfx = EffectManager.Instance.PlayEffect(m_pCaster, sfx, parent.gameObject, follow: false, m_CurrentPos, initRotation, Vector3.one);
		m_Type = SWORD_TYPE.ST_FIND_TARGET;
		m_Slot = slot;
		m_SlotOffset = Vector3.left * 0.5f;
		Quaternion quaternion = Quaternion.AngleAxis(14.4f * (float)m_Slot, Vector3.up);
		m_SlotOffset = quaternion * m_SlotOffset;
		m_SpeedFactor = speed / 10f;
		m_TargetStepSize = speed / 60f;
		m_fRotateAngle = Random.Range(0, 360);
	}

	public Vector3 GetOffset()
	{
		return m_SlotOffset;
	}

	public bool ManagedUpdate()
	{
		m_Duration -= Time.deltaTime;
		if (m_Duration < 0f)
		{
			Remove();
			m_Type = SWORD_TYPE.ST_END;
		}
		if (m_Type == SWORD_TYPE.ST_FIND_TARGET)
		{
			UpdateFindTarget();
		}
		else if (m_Type == SWORD_TYPE.ST_FLY)
		{
			if (m_TargetController.IsDead() || m_TargetController == null)
			{
				Remove();
				m_Type = SWORD_TYPE.ST_END;
				return true;
			}
			UpdateFly();
		}
		return m_Type == SWORD_TYPE.ST_END;
	}

	public void UpdateFindTarget()
	{
		List<UnitController> list = new List<UnitController>();
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && m_pCaster.CanAttack(unitController) && m_pCaster.IsInRange(unitController, m_SpellEffect.effectRange))
			{
				list.Add(unitController);
			}
		}
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			m_TargetController = list[index];
			m_Type = SWORD_TYPE.ST_FLY;
			GeneratePoint();
			return;
		}
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (!(effectProxy == null))
		{
			effectProxy.transform.position = GetOffset() + m_pCaster.m_FlySwordArchor + Vector3.up * 0.5f;
			effectProxy.transform.rotation = Quaternion.Euler(-90f, m_fRotateAngle, 0f);
			m_fRotateAngle += Time.deltaTime * 600f;
		}
	}

	public void UpdateFindFly()
	{
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (!(effectProxy == null))
		{
			Vector3 position = effectProxy.transform.position;
			m_TargetStepSize = Time.deltaTime * m_Speed;
			m_BezierT += Time.deltaTime * m_SpeedFactor;
			if (m_BezierT >= 1f)
			{
				m_BezierT = 1f;
			}
			effectProxy.transform.position = Bezier(m_BezierT, m_Points);
			Vector3 normalized = (effectProxy.transform.position - position).normalized;
			effectProxy.transform.forward = normalized;
			if (Vector3.Magnitude(effectProxy.transform.position - position) < m_TargetStepSize)
			{
				m_SpeedFactor *= 1.1f;
			}
			else
			{
				m_SpeedFactor *= 0.9f;
			}
			if (m_BezierT >= 1f)
			{
				m_Points.Clear();
				m_Points.Add(effectProxy.transform.position);
				m_Points.Add(m_CurrentPos);
				Vector3 item = effectProxy.transform.position + effectProxy.transform.forward * 3f;
				m_Points.Add(item);
				float num = 3f;
				Vector3 vector = GetCasterPosition() + new Vector3(0f, 0f, -1f) * num;
				vector = GetCasterPosition() + new Vector3(1f, 0f, 0f) * num;
				m_Points.Add(vector);
				vector = GetCasterPosition() + new Vector3(0f, 0f, 1f) * num;
				m_Points.Add(vector);
				vector = GetCasterPosition() + new Vector3(-1f, 0f, 0f) * num * 0.5f;
				m_Points.Add(vector);
				m_BezierT = 0f;
			}
		}
	}

	private void GeneratePoint()
	{
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (effectProxy == null)
		{
			return;
		}
		int num = Random.Range(1, 6);
		m_Points.Clear();
		m_Points.Add(effectProxy.transform.position);
		int num2 = 0;
		while (num2 < num)
		{
			float x = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float z = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float y = Random.Range(-0.8f, 3f);
			Vector3 vector = new Vector3(x, y, z) + GetTargetPosition();
			if (!((vector - m_Points[num2]).magnitude < m_SpellEffect.effectRange))
			{
				num2++;
				m_Points.Add(vector);
			}
		}
		m_Points.Add(GetTargetPosition());
	}

	public void UpdateFly()
	{
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (effectProxy == null)
		{
			return;
		}
		Vector3 position = effectProxy.transform.position;
		m_TargetStepSize = Time.deltaTime * m_Speed;
		m_BezierT += Time.deltaTime * m_SpeedFactor;
		if (m_BezierT >= 1f)
		{
			m_BezierT = 1f;
		}
		m_Points[m_Points.Count - 1] = GetTargetPosition();
		effectProxy.transform.position = Bezier(m_BezierT, m_Points);
		Vector3 normalized = (effectProxy.transform.position - position).normalized;
		effectProxy.transform.forward = normalized;
		if (Vector3.Magnitude(effectProxy.transform.position - position) < m_TargetStepSize)
		{
			m_SpeedFactor *= 1.1f;
		}
		else
		{
			m_SpeedFactor *= 0.9f;
		}
		float magnitude = (effectProxy.transform.position - position).magnitude;
		Ray ray = new Ray(position, normalized);
		int layerMask = (1 << LayerManager.layerCharactor) | (1 << LayerManager.layerOutline) | (1 << LayerManager.layerPlayer);
		RaycastHit[] array = Physics.RaycastAll(ray, magnitude, layerMask);
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].collider != null))
			{
				continue;
			}
			UnitController component = array[i].collider.transform.parent.parent.GetComponent<UnitController>();
			if (component == null)
			{
				component = array[i].collider.transform.GetComponent<UnitController>();
			}
			if (component == null)
			{
				component = array[i].collider.transform.parent.GetComponent<UnitController>();
			}
			if (!(component != null) || !(component != m_pCaster) || !m_pCaster.CanAttack(component) || m_TargetList.Contains(component.m_Entity.guid))
			{
				continue;
			}
			string text = m_SpellEffect.miscValue2;
			foreach (SpellAura applyedAura in m_pCaster.m_ApplyedAuras)
			{
				if (applyedAura.m_SpellEffect.effectSubType == 46 && applyedAura.m_ParamList3.Contains(m_SpellEffect.id))
				{
					text = text + "|" + applyedAura.m_SpellEffect.containerEffect;
				}
			}
			string[] array2 = text.Split('|');
			for (int j = 0; j < array2.Length; j++)
			{
				int result = 0;
				if (int.TryParse(array2[j], out result))
				{
					do_effect(result, component);
				}
			}
			m_TargetList.Add(component.m_Entity.guid);
		}
		if (!(m_BezierT >= 1f))
		{
			return;
		}
		m_MaxHitCount--;
		if (m_MaxHitCount < 0)
		{
			Remove();
			m_Type = SWORD_TYPE.ST_END;
			return;
		}
		m_Points.Clear();
		m_Points.Add(effectProxy.transform.position);
		Vector3 item = effectProxy.transform.position + effectProxy.transform.forward * 10f;
		m_Points.Add(item);
		int num = Random.Range(1, 6);
		int num2 = 0;
		while (num2 < num)
		{
			float x = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float z = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float y = Random.Range(-0.8f, 3f);
			Vector3 vector = new Vector3(x, y, z) + GetTargetPosition();
			if (!((vector - m_Points[num2]).magnitude < m_SpellEffect.effectRange))
			{
				num2++;
				m_Points.Add(vector);
			}
		}
		m_Points.Add(GetTargetPosition());
		m_TargetList.Clear();
		m_BezierT = 0f;
	}

	public void do_effect(int effectid, UnitController target)
	{
		SpellEffect.mTemplateList.TryGetValue(effectid, out var value);
		if (value != null)
		{
			if (value.effectType == 0)
			{
				Spell.mSpellFuncs[value.effectSubType](m_Spell, value, 0, target, m_pCaster);
			}
			else if (value.effectType == 1)
			{
				m_Spell.m_pCaster = m_pCaster;
				m_Spell.EffectAddAura(value, 0, target, m_pCaster);
			}
		}
	}

	public void Remove()
	{
		EffectManager.Instance.RemoveEffect(m_Sfx);
	}

	public Vector3 GetTargetPosition()
	{
		return m_TargetController.transform.position + new Vector3(0f, 1f, 0f);
	}

	public Vector3 GetCasterPosition()
	{
		return m_pCaster.transform.position + new Vector3(0f, 1f, 0f);
	}

	public void Hit(UnitController hitUnitController)
	{
		string text = m_SpellEffect.miscValue2;
		foreach (SpellAura applyedAura in m_pCaster.m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType == 46 && applyedAura.m_ParamList3.Contains(m_SpellEffect.id))
			{
				text = text + "|" + applyedAura.m_SpellEffect.containerEffect;
			}
		}
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && SpellEffect.mTemplateList.TryGetValue(result, out var value))
			{
				Spell.mSpellFuncs[value.effectSubType](m_Spell, value, 0, hitUnitController, m_pCaster);
			}
		}
	}
}
