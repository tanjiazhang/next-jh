using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class FlySwordXJDemo
{
	public static Spell m_Spell = new Spell();

	public UnitController m_TargetController;

	public float m_Speed = 1f;

	public SpellEffect m_SpellEffect;

	public long m_Sfx = -1L;

	public long m_SfxZiBao = -1L;

	public UnitController m_pCaster;

	public Vector3 m_CurrentPos = Vector3.zero;

	public Vector3 m_Destination = Vector3.zero;

	public float m_Duration;

	public int m_Slot;

	public SWORD_TYPE m_Type;

	public bool m_FirstFind = true;

	public List<Vector3> m_PointsFlyPlay = new List<Vector3>();

	public List<Vector3> m_PointsFly = new List<Vector3>();

	public List<Vector3> m_PointsFlyTotal = new List<Vector3>();

	public Vector3 m_SlotOffset = Vector3.zero;

	private float m_SpeedFactorFlyPlay;

	private float m_SpeedFactorFly;

	private float m_TargetStepSize;

	private float m_BezierT;

	private float m_BezierTMiddle;

	private bool mbZhuiZong;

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
		m_pCaster.UpdateFlySwordArchor();
		m_CurrentPos = GetOffset() + m_pCaster.m_FlySwordArchor + Vector3.up * 0.5f;
		m_Speed = speed;
		m_SpellEffect = spelleffect;
		m_Duration = (float)spelleffect.duration / 1000f;
		m_Sfx = EffectManager.Instance.PlayEffect(m_pCaster, sfx, parent.gameObject, follow: false, m_CurrentPos, initRotation, Vector3.one);
		m_Type = SWORD_TYPE.ST_FIND_TARGET;
		m_Slot = slot;
		m_SlotOffset = Vector3.left * 0.5f;
		Quaternion quaternion = Quaternion.AngleAxis(14.4f * (float)m_Slot, Vector3.up);
		m_SlotOffset = quaternion * m_SlotOffset;
		m_fRotateAngle = Random.Range(0, 360);
	}

	public Vector3 GetOffset()
	{
		return m_SlotOffset;
	}

	public bool ManagedUpdate()
	{
		if (m_Type == SWORD_TYPE.ST_NONE)
		{
			return true;
		}
		m_Duration -= Time.deltaTime;
		if (m_Duration < 0f || m_pCaster == null || m_pCaster.IsDead() || !m_pCaster.IsInSightCombat())
		{
			Remove();
			m_Type = SWORD_TYPE.ST_NONE;
		}
		switch (m_Type)
		{
		case SWORD_TYPE.ST_FIND_TARGET:
			UpdateFindTarget();
			break;
		case SWORD_TYPE.ST_FLY_PLAY:
			UpdateFly();
			break;
		case SWORD_TYPE.ST_FLY:
			if (m_BezierT >= 1f || m_TargetController.IsDead() || m_TargetController == null)
			{
				m_Type = SWORD_TYPE.ST_END;
			}
			else
			{
				UpdateFly();
			}
			break;
		case SWORD_TYPE.ST_END:
			Remove();
			m_Type = SWORD_TYPE.ST_NONE;
			break;
		}
		return m_Type == SWORD_TYPE.ST_NONE;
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
			m_Type = SWORD_TYPE.ST_FLY_PLAY;
			GeneratePoint();
			return;
		}
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (!(effectProxy == null))
		{
			m_pCaster.UpdateFlySwordArchor();
			effectProxy.transform.position = GetOffset() + m_pCaster.m_FlySwordArchor + Vector3.up * 0.5f;
			effectProxy.transform.rotation = Quaternion.Euler(-90f, m_fRotateAngle, 0f);
			m_fRotateAngle += Time.deltaTime * 600f;
		}
	}

	private void GeneratePoint()
	{
		m_BezierT = 0f;
		m_BezierTMiddle = 0f;
		m_PointsFlyPlay.Clear();
		m_PointsFly.Clear();
		m_PointsFlyTotal.Clear();
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (effectProxy == null)
		{
			return;
		}
		Vector3 position = effectProxy.transform.position;
		m_PointsFlyPlay.Add(position);
		m_PointsFlyTotal.Add(position);
		Vector3 vector = GetTargetPosition() - effectProxy.transform.position;
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 vector2 = effectProxy.transform.position - Quaternion.AngleAxis(Random.Range(-90, 90), Vector3.up) * vector * Random.Range(3f, 6f);
		int num = 3;
		int num2 = 0;
		while (num2 < num)
		{
			float x = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float z = Random.Range(0f - m_SpellEffect.effectRange, m_SpellEffect.effectRange);
			float y = Random.Range(-0.8f, 3f);
			Vector3 vector3 = new Vector3(x, y, z) + vector2;
			if (!((vector3 - m_PointsFlyPlay[num2]).magnitude < m_SpellEffect.effectRange))
			{
				num2++;
				m_PointsFlyPlay.Add(vector3);
				m_PointsFlyTotal.Add(vector3);
			}
		}
		m_PointsFlyPlay.Add(vector2);
		m_PointsFlyTotal.Add(vector2);
		m_PointsFly.Add(vector2);
		Vector3 normalized = (GetTargetPosition() - vector2).normalized;
		Vector3 targetPosition = GetTargetPosition();
		Vector3 item = GetTargetPosition() + normalized * 1.5f;
		m_PointsFly.Add(targetPosition);
		m_PointsFlyTotal.Add(targetPosition);
		m_PointsFly.Add(item);
		m_PointsFlyTotal.Add(item);
		CalSpeedFactorByDis();
	}

	private void CalSpeedFactorByDis()
	{
		List<Vector3> list = new List<Vector3>();
		float num = 0f;
		float num2 = 0f;
		if (m_PointsFlyPlay.Count >= 2)
		{
			list.Clear();
			for (int i = 0; i <= 50; i++)
			{
				Vector3 item = Bezier((float)i / 50f, m_PointsFlyPlay);
				list.Add(item);
				if (i > 0)
				{
					num += Vector3.Distance(list[i - 1], list[i]);
				}
			}
			m_SpeedFactorFlyPlay = num / m_Speed;
		}
		if (m_PointsFly.Count >= 2)
		{
			list.Clear();
			for (int j = 0; j <= 50; j++)
			{
				Vector3 item2 = Bezier((float)j / 50f, m_PointsFly);
				list.Add(item2);
				if (j > 0)
				{
					num2 += Vector3.Distance(list[j - 1], list[j]);
				}
			}
			m_SpeedFactorFly = num2 / (m_Speed * 2f);
		}
		m_BezierTMiddle = num / (num + num2);
	}

	public void UpdateFly()
	{
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(m_Sfx);
		if (effectProxy == null)
		{
			return;
		}
		Vector3 position = effectProxy.transform.position;
		switch (m_Type)
		{
		case SWORD_TYPE.ST_FLY_PLAY:
			m_BezierT += Time.deltaTime / m_SpeedFactorFlyPlay;
			break;
		case SWORD_TYPE.ST_FLY:
			m_BezierT += Time.deltaTime / m_SpeedFactorFly;
			break;
		}
		if (m_BezierT >= 1f)
		{
			m_BezierT = 1f;
		}
		if (mbZhuiZong)
		{
			m_PointsFlyTotal[m_PointsFlyTotal.Count - 1] = GetTargetPosition();
		}
		effectProxy.transform.position = Bezier(m_BezierT, m_PointsFlyTotal);
		Vector3 normalized = (effectProxy.transform.position - position).normalized;
		effectProxy.transform.forward = normalized;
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
			m_Type = SWORD_TYPE.ST_END;
		}
		switch (m_Type)
		{
		case SWORD_TYPE.ST_FLY_PLAY:
			if (m_BezierT >= m_BezierTMiddle)
			{
				if (Vector3.Distance(GetTargetPosition(), effectProxy.transform.position) >= (float)m_SpellEffect.baseValue3 / 100f)
				{
					m_SfxZiBao = EffectManager.Instance.PlayEffect(m_pCaster, m_SpellEffect.sfxbuff, m_pCaster.gameObject, follow: false, effectProxy.transform.position, effectProxy.transform.rotation, Vector3.one);
					do_effect(m_SpellEffect.miscValue, m_pCaster);
					m_Type = SWORD_TYPE.ST_END;
				}
				else
				{
					m_Type = SWORD_TYPE.ST_FLY;
				}
			}
			break;
		case SWORD_TYPE.ST_FLY:
			if (m_BezierT >= 1f)
			{
				m_Type = SWORD_TYPE.ST_END;
			}
			break;
		}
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
		if (m_TargetController == null)
		{
			return m_pCaster.transform.position;
		}
		return m_TargetController.transform.position + new Vector3(0f, 0.5f, 0f);
	}

	public Vector3 GetCasterPosition()
	{
		return m_pCaster.transform.position + new Vector3(0f, 0.5f, 0f);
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
		string[] array = m_SpellEffect.miscValue2.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && SpellEffect.mTemplateList.TryGetValue(result, out var value))
			{
				Spell.mSpellFuncs[value.effectSubType](m_Spell, value, 0, hitUnitController, m_pCaster);
			}
		}
	}
}
