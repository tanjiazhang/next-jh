using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class Spell
{
	public delegate void SpellFunc(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker);

	public delegate void SpellTargetsFunc(Spell spell, int index, float effectRange, float effectAngle);

	private SpellState m_spellState;

	private static bool mInit = false;

	public static SpellFunc[] mSpellFuncs = new SpellFunc[32];

	public static SpellTargetsFunc[] mSpellTargets = new SpellTargetsFunc[13];

	private Dictionary<int, List<long>> m_TargetLists = new Dictionary<int, List<long>>();

	private List<int> m_ListTargets = new List<int>();

	private List<float> m_goDelayTimeList = new List<float>();

	private List<long> m_goEffectIdList = new List<long>();

	private float m_soundDelayTime = -1f;

	public Transform m_Anchor;

	public bool m_NotEnterBattle;

	public Vector3? m_AnchorPos;

	public int m_InitStackCount = 1;

	public bool m_OnlyDoEffect;

	private int mEffectValue;

	private int m_targetId;

	private int m_attackId;

	private const int MAX_EFFECT_IN_SPELL = 10;

	private float m_timer;

	private float m_spellTimeSpend;

	public bool m_bInCharge;

	public float m_fChargeTime;

	public UnitController m_pCaster;

	public SpellPrototype m_SpellPrototype;

	public long m_SpellTarget;

	private SpellPhysicsEffect m_SpellPhysicsEffect;

	public int m_RealChargeTime;

	public bool m_ChangePianXiang;

	private long m_ChargeHint = -1L;

	public List<EffectAdditionalParam> m_EffectAdditionalParams;

	private SpellIndicator m_SpellIndicator;

	public List<long> m_SpellCreatedSfx = new List<long>();

	public float m_OverriedEffectRange;

	public static float MAX_HURT_MITIGATION = 0.85f;

	private static readonly ProfilerMarker s_StartMarker = new ProfilerMarker("Spell.Start");

	private static readonly ProfilerMarker s_CastMarker = new ProfilerMarker("Spell.Cast");

	private static readonly ProfilerMarker s_UpdateChargeMarker = new ProfilerMarker("Spell.UpdateCharge");

	private static readonly ProfilerMarker s_UpdateCastMarker = new ProfilerMarker("Spell.UpdateCast");

	private static readonly ProfilerMarker s_DoEffectMarker = new ProfilerMarker("Spell.do_effect");

	private static readonly ProfilerMarker s_ApplyEffectMarker = new ProfilerMarker("Spell.ApplyEffect");

	private static readonly ProfilerMarker s_CalculateDamageMarker = new ProfilerMarker("Spell.CalculateDamage");

	private static readonly ProfilerMarker s_CalculateFormulaDamageMarker = new ProfilerMarker("Spell.CalculateFormulaDamage");

	private static readonly ProfilerMarker s_TargetAreaEnemyMarker = new ProfilerMarker("Spell.TargetAreaEnemy");

	private float m_PostCastDelayTimer;

	public bool postCastDelay;

	private static readonly ProfilerMarker ProfManagedUpdate = new ProfilerMarker("ProfManagedUpdate");

	private static readonly ProfilerMarker sEffectAddAura = new ProfilerMarker("EffectAddAura");

	private int AddFlySwordXJDemoCount;

	public SpellState GetSpellState => m_spellState;

	public Spell()
	{
		if (!mInit)
		{
			mInit = true;
			InitSpellFunc();
			InitSpellTargets();
		}
	}

	public void InitSpellFunc()
	{
		ref SpellFunc reference = ref mSpellFuncs[0];
		reference = (SpellFunc)Delegate.Combine(reference, new SpellFunc(EffectDoNothing));
		ref SpellFunc reference2 = ref mSpellFuncs[1];
		reference2 = (SpellFunc)Delegate.Combine(reference2, new SpellFunc(EffectDamage));
		ref SpellFunc reference3 = ref mSpellFuncs[3];
		reference3 = (SpellFunc)Delegate.Combine(reference3, new SpellFunc(EffectHealth));
		ref SpellFunc reference4 = ref mSpellFuncs[19];
		reference4 = (SpellFunc)Delegate.Combine(reference4, new SpellFunc(EffectMp));
		ref SpellFunc reference5 = ref mSpellFuncs[4];
		reference5 = (SpellFunc)Delegate.Combine(reference5, new SpellFunc(EffectMove));
		ref SpellFunc reference6 = ref mSpellFuncs[5];
		reference6 = (SpellFunc)Delegate.Combine(reference6, new SpellFunc(EffectFightBack));
		ref SpellFunc reference7 = ref mSpellFuncs[6];
		reference7 = (SpellFunc)Delegate.Combine(reference7, new SpellFunc(EffectCastArrow));
		ref SpellFunc reference8 = ref mSpellFuncs[7];
		reference8 = (SpellFunc)Delegate.Combine(reference8, new SpellFunc(EffectCastArrow2));
		ref SpellFunc reference9 = ref mSpellFuncs[9];
		reference9 = (SpellFunc)Delegate.Combine(reference9, new SpellFunc(EffectCastFlySword));
		ref SpellFunc reference10 = ref mSpellFuncs[20];
		reference10 = (SpellFunc)Delegate.Combine(reference10, new SpellFunc(EffectCastFlySwordXJDemo));
		ref SpellFunc reference11 = ref mSpellFuncs[10];
		reference11 = (SpellFunc)Delegate.Combine(reference11, new SpellFunc(EffectDisperse));
		ref SpellFunc reference12 = ref mSpellFuncs[11];
		reference12 = (SpellFunc)Delegate.Combine(reference12, new SpellFunc(EffectInstantKill));
		ref SpellFunc reference13 = ref mSpellFuncs[12];
		reference13 = (SpellFunc)Delegate.Combine(reference13, new SpellFunc(EffectExplodeBuff));
		ref SpellFunc reference14 = ref mSpellFuncs[13];
		reference14 = (SpellFunc)Delegate.Combine(reference14, new SpellFunc(EffectMarker));
		ref SpellFunc reference15 = ref mSpellFuncs[14];
		reference15 = (SpellFunc)Delegate.Combine(reference15, new SpellFunc(EffectTargetMove));
		ref SpellFunc reference16 = ref mSpellFuncs[15];
		reference16 = (SpellFunc)Delegate.Combine(reference16, new SpellFunc(EffectTargetMove2));
		ref SpellFunc reference17 = ref mSpellFuncs[16];
		reference17 = (SpellFunc)Delegate.Combine(reference17, new SpellFunc(EffectExplodeMarker));
		ref SpellFunc reference18 = ref mSpellFuncs[17];
		reference18 = (SpellFunc)Delegate.Combine(reference18, new SpellFunc(EffectExplodeQidun));
		ref SpellFunc reference19 = ref mSpellFuncs[21];
		reference19 = (SpellFunc)Delegate.Combine(reference19, new SpellFunc(EffectAddAttri));
		ref SpellFunc reference20 = ref mSpellFuncs[22];
		reference20 = (SpellFunc)Delegate.Combine(reference20, new SpellFunc(EffectModCD));
		ref SpellFunc reference21 = ref mSpellFuncs[23];
		reference21 = (SpellFunc)Delegate.Combine(reference21, new SpellFunc(EffectDamageAbsore));
		ref SpellFunc reference22 = ref mSpellFuncs[24];
		reference22 = (SpellFunc)Delegate.Combine(reference22, new SpellFunc(EffectAfterImage));
		ref SpellFunc reference23 = ref mSpellFuncs[25];
		reference23 = (SpellFunc)Delegate.Combine(reference23, new SpellFunc(EffectCastArrowLine));
		ref SpellFunc reference24 = ref mSpellFuncs[26];
		reference24 = (SpellFunc)Delegate.Combine(reference24, new SpellFunc(EffectCastArrowLineCastSpell));
		ref SpellFunc reference25 = ref mSpellFuncs[27];
		reference25 = (SpellFunc)Delegate.Combine(reference25, new SpellFunc(EffectForceDoTrigger));
		ref SpellFunc reference26 = ref mSpellFuncs[28];
		reference26 = (SpellFunc)Delegate.Combine(reference26, new SpellFunc(EffectConsumeBuffCastEffect));
		ref SpellFunc reference27 = ref mSpellFuncs[29];
		reference27 = (SpellFunc)Delegate.Combine(reference27, new SpellFunc(EffectModBuffDurationTime));
		ref SpellFunc reference28 = ref mSpellFuncs[30];
		reference28 = (SpellFunc)Delegate.Combine(reference28, new SpellFunc(EffectModCDIMD));
		ref SpellFunc reference29 = ref mSpellFuncs[31];
		reference29 = (SpellFunc)Delegate.Combine(reference29, new SpellFunc(EffectCastToTarget));
	}

	public bool Start(UnitController caster, long spellId, long targetguid, bool changePianXiang = false)
	{
		using (s_StartMarker.Auto())
		{
			m_pCaster = caster;
			m_SpellTarget = targetguid;
			m_ChangePianXiang = changePianXiang;
			m_SpellPrototype = SpellPrototype.GetSpellProtype(spellId);
			m_soundDelayTime = m_SpellPrototype.soundDelay;
			if (m_SpellPrototype == null)
			{
				return false;
			}
			Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.SpellStart, caster.guid, spellId);
			if (m_pCaster != null && m_SpellPrototype.spellRealType != 8)
			{
				UnitController unit = WorldManager.Instance.GetUnit(m_SpellTarget);
				if (unit != null)
				{
					m_pCaster.TurnTowardsToTarget(unit.transform.position);
				}
			}
			if (m_pCaster != null && m_pCaster == PlayerController.Instance && m_pCaster.m_AnimationComponent != null && m_pCaster.m_AnimationComponent.m_animators.Length != 0 && m_pCaster.m_AnimationComponent.m_animators[0] != null)
			{
				if (CinematicManager.Instance != null && GameSaving.Instance.m_LockCameraView)
				{
					CinematicManager.Instance.ApplyAnimationCurve(m_pCaster.m_AnimationComponent.animatorPlayables[0], lockX: true, lockY: false, lockZ: true);
				}
				if (CameraControllerNew.Instance != null && !GameSaving.Instance.m_LockCameraView)
				{
					CameraControllerNew.Instance.ApplyAnimationCurve(m_pCaster.m_AnimationComponent.animatorPlayables[0], lockX: true, lockY: false, lockZ: true);
				}
			}
			if (m_ChangePianXiang)
			{
				m_pCaster.SetPianXiang((PIANXIANG_STATE)m_SpellPrototype.pianxiang);
			}
			if (m_SpellPrototype.chargeTime > 0)
			{
				StartCharge();
			}
			else
			{
				Cast();
			}
			if (m_SpellPrototype.pianxiang != -1)
			{
				if (m_pCaster.GetCurGongTiPianXiang() == (PIANXIANG_STATE)(m_SpellPrototype.pianxiang + 1) || m_pCaster.GetCurGongTiPianXiang() == (PIANXIANG_STATE)(m_SpellPrototype.pianxiang + 4))
				{
					int xiangHe = m_pCaster.GetXiangHe((PIANXIANG_STATE)m_SpellPrototype.pianxiang);
					m_pCaster.OnHPChanged(-xiangHe, m_pCaster, m_SpellPrototype, FlagAttackResult.FLAG_RESULT_NORMAL, canReflect: false, null, playHurtAnim: false);
					m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 2097152L, -1L);
				}
				if (WorldManager.Instance.IsPlayer(m_pCaster.guid))
				{
					m_pCaster.m_Entity.m_LastSpellPianXiang = m_SpellPrototype.pianxiang;
				}
			}
			return true;
		}
	}

	public void StartCharge()
	{
		m_bInCharge = true;
		m_fChargeTime = 0f;
		m_RealChargeTime = m_SpellPrototype.chargeTime;
		m_pCaster.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_CHARGE_TIME, m_SpellPrototype, ref m_RealChargeTime);
		PlayChargeAnim();
		if (!CreateChargeHint())
		{
			m_ChargeHint = m_pCaster.PlayChargeHint(m_SpellPrototype.hintSfx);
		}
		m_pCaster.SetChargingSpell(this);
	}

	private bool CreateChargeHint()
	{
		if (Tools.IsStrAvailable(m_SpellPrototype.hintSfx))
		{
			return false;
		}
		float effectAngle = m_SpellPrototype.effectAngle;
		float effectRange = m_SpellPrototype.effectRange;
		float num = m_SpellPrototype.targetType;
		float num2 = m_SpellPrototype.chargeTime;
		if (num <= 3f)
		{
			if (num == 2f)
			{
				long id = (m_ChargeHint = EffectManager.Instance.PlayEffect(m_pCaster, "sfx_xuli_yujing_jx", m_pCaster.gameObject, follow: false));
				if (EffectManager.Instance.GetEffectProxy(id) != null)
				{
					EffectManager.Instance.GetEffectProxy(id).transform.localScale = new Vector3(effectRange, 1f, effectAngle);
					Animator componentInChildren = EffectManager.Instance.GetEffectProxy(id).GetComponentInChildren<Animator>();
					if (componentInChildren != null)
					{
						componentInChildren.speed = 5f / (num2 / 1000f);
					}
				}
				return true;
			}
			if (num == 3f)
			{
				long id2 = (m_ChargeHint = EffectManager.Instance.PlayEffect(m_pCaster, "sfx_xuli_yujing", m_pCaster.gameObject, follow: false));
				EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(id2);
				if (effectProxy != null)
				{
					Transform transform = Tools.FindChildRecursive(effectProxy.transform, "biankuang01");
					Transform component = Tools.FindChildRecursive(effectProxy.transform, "PlaneLineNoise1");
					Transform component2 = Tools.FindChildRecursive(effectProxy.transform, "PlaneLineNoise2");
					if (transform != null)
					{
						if (effectAngle >= 360f)
						{
							component.SetActivate(active: false);
							component2.SetActivate(active: false);
						}
						EffectManager.Instance.GetEffectProxy(id2).transform.Rotate(Vector3.up, (0f - effectAngle) / 2f);
						EffectManager.Instance.GetEffectProxy(id2).transform.localScale = new Vector3(effectRange, effectRange, effectRange);
						transform.gameObject.GetComponent<ParticleSystem>().Simulate(effectAngle / 360.01f * 5f, withChildren: true, restart: false);
					}
					Animator componentInChildren2 = EffectManager.Instance.GetEffectProxy(id2).GetComponentInChildren<Animator>();
					if (componentInChildren2 != null)
					{
						componentInChildren2.speed = 5f / (num2 / 1000f);
					}
				}
				return true;
			}
		}
		else
		{
			if (num == 5f)
			{
				UnitController unit = WorldManager.Instance.GetUnit(m_SpellTarget);
				if (unit == null)
				{
					return false;
				}
				long id3 = (m_ChargeHint = EffectManager.Instance.PlayEffect(m_pCaster, "sfx_xuli_yujing", m_pCaster.gameObject, follow: false));
				EffectProxy effectProxy2 = EffectManager.Instance.GetEffectProxy(id3);
				if (effectProxy2 != null)
				{
					effectProxy2.transform.position = unit.transform.position;
					Transform transform2 = Tools.FindChildRecursive(effectProxy2.transform, "biankuang01");
					Transform component3 = Tools.FindChildRecursive(effectProxy2.transform, "PlaneLineNoise1");
					Transform component4 = Tools.FindChildRecursive(effectProxy2.transform, "PlaneLineNoise2");
					if (transform2 != null)
					{
						component3.SetActivate(active: false);
						component4.SetActivate(active: false);
						EffectManager.Instance.GetEffectProxy(id3).transform.Rotate(Vector3.up, (0f - effectAngle) / 2f);
						EffectManager.Instance.GetEffectProxy(id3).transform.localScale = new Vector3(effectRange, effectRange, effectRange);
						transform2.gameObject.GetComponent<ParticleSystem>().Simulate(4.9998612f, withChildren: true, restart: false);
					}
					Animator componentInChildren3 = EffectManager.Instance.GetEffectProxy(id3).GetComponentInChildren<Animator>();
					if (componentInChildren3 != null)
					{
						componentInChildren3.speed = 5f / (num2 / 1000f);
					}
				}
				return true;
			}
			if (num == 6f)
			{
				long id4 = (m_ChargeHint = EffectManager.Instance.PlayEffect(m_pCaster, "sfx_xuli_yujing", m_pCaster.gameObject, follow: false));
				EffectProxy effectProxy3 = EffectManager.Instance.GetEffectProxy(id4);
				if (effectProxy3 != null)
				{
					if (num == 6f)
					{
						effectProxy3.transform.position = m_pCaster.transform.position + m_pCaster.transform.forward * effectAngle;
					}
					Transform transform3 = Tools.FindChildRecursive(effectProxy3.transform, "biankuang01");
					Transform component5 = Tools.FindChildRecursive(effectProxy3.transform, "PlaneLineNoise1");
					Transform component6 = Tools.FindChildRecursive(effectProxy3.transform, "PlaneLineNoise2");
					if (transform3 != null)
					{
						component5.SetActivate(active: false);
						component6.SetActivate(active: false);
						EffectManager.Instance.GetEffectProxy(id4).transform.localScale = new Vector3(effectRange, effectRange, effectRange);
						transform3.gameObject.GetComponent<ParticleSystem>().Simulate(4.9998612f, withChildren: true, restart: false);
					}
					Animator componentInChildren4 = EffectManager.Instance.GetEffectProxy(id4).GetComponentInChildren<Animator>();
					if (componentInChildren4 != null)
					{
						componentInChildren4.speed = 5f / (num2 / 1000f);
					}
				}
				return true;
			}
			if (num == 7f)
			{
				long id5 = (m_ChargeHint = EffectManager.Instance.PlayEffect(m_pCaster, "sfx_xuli_yujing", m_pCaster.gameObject, follow: false));
				EffectProxy effectProxy4 = EffectManager.Instance.GetEffectProxy(id5);
				if (effectProxy4 != null)
				{
					Transform transform4 = Tools.FindChildRecursive(effectProxy4.transform, "biankuang01");
					Transform component7 = Tools.FindChildRecursive(effectProxy4.transform, "PlaneLineNoise1");
					Transform component8 = Tools.FindChildRecursive(effectProxy4.transform, "PlaneLineNoise2");
					if (transform4 != null)
					{
						if (effectAngle >= 360f)
						{
							component7.SetActivate(active: false);
							component8.SetActivate(active: false);
						}
						EffectManager.Instance.GetEffectProxy(id5).transform.Rotate(Vector3.up, (0f - effectAngle) / 2f + 180f);
						EffectManager.Instance.GetEffectProxy(id5).transform.localScale = new Vector3(effectRange, effectRange, effectRange);
						transform4.gameObject.GetComponent<ParticleSystem>().Simulate(effectAngle / 360.01f * 5f, withChildren: true, restart: false);
					}
					Animator componentInChildren5 = EffectManager.Instance.GetEffectProxy(id5).GetComponentInChildren<Animator>();
					if (componentInChildren5 != null)
					{
						componentInChildren5.speed = 5f / (num2 / 1000f);
					}
				}
				return true;
			}
		}
		return false;
	}

	public void EndCharge(bool suc)
	{
		m_bInCharge = false;
		EffectManager.Instance.RemoveEffect(m_ChargeHint);
		RemoveSpellIndicator();
		if (suc)
		{
			Cast();
		}
		m_pCaster.SetChargingSpell(null);
		Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.ChargeEnd, m_pCaster.guid, m_SpellPrototype.id);
	}

	public void Cast()
	{
		using (s_CastMarker.Auto())
		{
			m_spellTimeSpend = 0f;
			if (m_SpellPrototype.spellType != 2)
			{
				for (int i = 0; i < 10; i++)
				{
					m_goDelayTimeList.Add((float)m_SpellPrototype.delayTime[i] / 1000f);
					long value = 0L;
					if (!m_pCaster.GetModifiedValue(m_SpellPrototype, 3 + i, ref value))
					{
						value = m_SpellPrototype.effectValue[i];
					}
					m_goEffectIdList.Add(value);
				}
			}
			else
			{
				for (int j = 0; j < 10; j++)
				{
					long item = 0L;
					float item2 = 0f;
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(m_SpellPrototype.xinfaSpell);
					if (spellProtype != null)
					{
						item2 = (float)spellProtype.delayTime[j] / 1000f;
						item = spellProtype.effectValue[j];
					}
					m_goDelayTimeList.Add(item2);
					m_goEffectIdList.Add(item);
				}
			}
			List<KeyValuePair<int, int>> modifiedValueAdd = m_pCaster.GetModifiedValueAdd(m_SpellPrototype.spellGroupType);
			if (modifiedValueAdd != null)
			{
				for (int k = 0; k < modifiedValueAdd.Count && k < 5; k++)
				{
					m_goDelayTimeList.Add((float)modifiedValueAdd[k].Value / 1000f);
					m_goEffectIdList.Add(modifiedValueAdd[k].Key);
				}
			}
			if (m_pCaster.m_Entity.m_MiJiMgr != null)
			{
				Dictionary<int, List<int>> value2 = new Dictionary<int, List<int>>();
				if (m_pCaster.m_Entity.m_MiJiMgr.m_graphMgr.m_DirSpellEffect.TryGetValue(m_SpellPrototype.id, out value2))
				{
					foreach (KeyValuePair<int, List<int>> item3 in value2)
					{
						foreach (int item4 in item3.Value)
						{
							m_goEffectIdList.Add(item3.Key);
							m_goDelayTimeList.Add((float)item4 / 1000f);
						}
					}
				}
			}
			for (int l = 0; l < m_goEffectIdList.Count; l++)
			{
				m_TargetLists[l] = new List<long>();
			}
			List<int> modifiedValueAdd2 = m_pCaster.GetModifiedValueAdd2(m_SpellPrototype.spellGroupType);
			if (modifiedValueAdd2 != null)
			{
				for (int m = 0; m < m_goEffectIdList.Count; m++)
				{
					if (modifiedValueAdd2.Contains((int)m_goEffectIdList[m]))
					{
						m_goEffectIdList[m] = 0L;
					}
				}
			}
			if (m_SpellPrototype.spellRealType == 1)
			{
				for (int n = 0; n < m_goEffectIdList.Count; n++)
				{
					do_effect(n);
				}
			}
			else if (m_SpellPrototype.spellRealType == 7)
			{
				PlayCastAnim();
				for (int num = 0; num < m_goEffectIdList.Count; num++)
				{
					do_effect(num);
				}
			}
			else
			{
				PlayCastAnim();
				m_pCaster.AddCurSpell(this);
			}
			if (m_SpellPrototype.spellRealType == 5)
			{
				m_SpellPhysicsEffect = new SpellPhysicsEffect(m_SpellPrototype, this);
			}
			m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 64L, m_SpellPrototype.spellRealType);
			m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 1024L, m_SpellPrototype.id);
			if (m_ChangePianXiang)
			{
				m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 16384L, m_SpellPrototype.pianxiang);
			}
			m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 32768L, (long)m_pCaster.m_Entity.m_SpellManager.curTaoluType);
		}
	}

	public void PlayChargeAnim()
	{
		string[] array = m_SpellPrototype.spellChargeAnim.Split('|');
		if (array.Length == 2)
		{
			m_pCaster.m_AnimationComponent.PlayQueueAnim(array[0], array[1]);
			m_pCaster.OutlineByAnim(array[0], array[1]);
		}
		m_SpellCreatedSfx.AddRange(m_pCaster.PlaySfxQueue(m_SpellPrototype.spellChargeSfx, 1f, this));
	}

	public void PlayCastAnim()
	{
		string[] array = m_SpellPrototype.spellcastAnim.Split('|');
		float num = 2f;
		if (m_SpellPrototype.spellcastAnim.Contains("&"))
		{
			string[] array2 = m_SpellPrototype.spellcastAnim.Split("&");
			array = array2[0].Split('|');
			num = float.Parse(array2[1]);
		}
		else
		{
			array = m_SpellPrototype.spellcastAnim.Split('|');
		}
		bool flag = false;
		if (m_SpellPrototype.spellRealType == 6)
		{
			UnitController unitController = m_pCaster.GetAttackTargetController();
			if (PlayerController.Instance == m_pCaster && PlayerController.Instance.m_NextSpellRotation != Quaternion.identity)
			{
				PlayerController.Instance.m_NextSpellRotation = Quaternion.identity;
				unitController = null;
			}
			if (unitController != null && m_SpellPrototype.miscType == 1)
			{
				Vector3 zero = Vector3.zero;
				float num2 = (float)m_SpellPrototype.miscValue / 100f;
				Vector3 vector = m_pCaster.transform.position - unitController.transform.position;
				if (vector.magnitude < num)
				{
					if (vector.magnitude < num2 && Vector3.Dot(m_pCaster.transform.forward, unitController.transform.forward) < 0f)
					{
						zero = m_pCaster.transform.position;
					}
					else
					{
						vector.Normalize();
						zero = unitController.transform.position + num2 * vector;
					}
					float normalizeTimeStart = (float)m_SpellPrototype.miscValue2 / 100f;
					float normalizeTimeEnd = (float)m_SpellPrototype.miscValue3 / 100f;
					if (num2 == 0f)
					{
						m_pCaster.CrossAnim2Target(array, zero, normalizeTimeEnd, 0f, 0f, normalizeTimeStart, unitController);
					}
					else
					{
						m_pCaster.CrossAnim2Target(array, zero, normalizeTimeEnd, 0f, 0f, normalizeTimeStart);
					}
					flag = true;
				}
			}
		}
		float speed = 1f;
		float num3 = -1f;
		if (!flag)
		{
			string[] array3 = array[0].Split('&');
			float result = 1f;
			float result2 = -1f;
			if (array3.Length == 3)
			{
				float.TryParse(array3[1], out result);
				float.TryParse(array3[2], out result2);
				speed = result;
				if ((result2 <= 0f || result2 >= 1f) && Debuger.EnableLog)
				{
					Debuger.Log("配置错误，id:" + m_SpellPrototype.id);
				}
				float clipLength = m_pCaster.m_AnimationComponent.GetClipLength(array3[0]);
				if (clipLength <= 0f && Debuger.EnableLog)
				{
					Debuger.Log("配置错误动画未找到，id:" + m_SpellPrototype.id);
				}
				float num4 = clipLength * result2;
				float num5 = num4 - num4 / result;
				for (int i = 0; i < m_goDelayTimeList.Count; i++)
				{
					m_goDelayTimeList[i] -= num5;
				}
				num3 = num4 / result;
			}
			if (m_SpellPrototype.spellRealType == 8 && WorldManager.Instance.IsPlayer(m_pCaster.guid))
			{
				PlayerController playerController = m_pCaster as PlayerController;
				if (playerController != null)
				{
					bool isMoving = playerController.m_PlayerStateComponent.IsMoving;
					m_pCaster.m_AnimationComponent.PlayAnim(array3[0], 0f, 0f, result, 0f, result2, AnimatorLayer.UpperBodyLayer, isMoving ? 1 : 0);
					m_pCaster.m_AnimationComponent.PlayAnim(array3[0], 0f, 0f, result, 0f, result2, AnimatorLayer.FullBodyLayer, (!isMoving) ? 1 : 0);
				}
			}
			else
			{
				m_pCaster.m_AnimationComponent.PlayAnim(array3[0], 0f, 0f, result, 0f, result2);
			}
			if (array.Length > 1)
			{
				m_pCaster.m_AnimationComponent.ClearSecondAnm();
				for (int j = 1; j < array.Length; j++)
				{
					m_pCaster.m_AnimationComponent.QueueSecAnim(array[j], 0f);
				}
			}
			m_pCaster.m_AnimationComponent.QueueSecAnim("idle");
		}
		if (m_SpellPrototype.designType != 9 && m_SpellPrototype.designType != 0)
		{
			if (!m_SpellPrototype.hasAttribute(32u, m_pCaster))
			{
				m_pCaster.SetPercentSpell((float)m_SpellPrototype.totalTime / 1000f * 0.1f);
			}
			NpcController npcController = m_pCaster as NpcController;
			if (npcController != null)
			{
				string secondAnim = "";
				if (array.Length > 1)
				{
					secondAnim = array[1];
				}
				npcController.OutlineByAnim(array[0], secondAnim);
			}
		}
		string value = "";
		if (!m_pCaster.m_ModSpellCastSfx.TryGetValue(m_SpellPrototype.id, out value))
		{
			value = m_SpellPrototype.spellcastSfx;
		}
		ItemPrototype itemBySpellId = ItemPrototype.GetItemBySpellId(m_SpellPrototype.id);
		if (itemBySpellId != null && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemBySpellId.itemId) > 0 && WorldManager.Instance.m_CustomSpellSfx.ContainsKey(m_SpellPrototype.id))
		{
			value = WorldManager.Instance.m_CustomSpellSfx[m_SpellPrototype.id];
		}
		m_SpellCreatedSfx.AddRange(m_pCaster.PlaySfxQueue(value, speed, this));
		if (m_SpellPrototype.grassEffect.Length > 3)
		{
			m_pCaster.StartCoroutine(m_pCaster.WaitSetGrassEffect(m_SpellPrototype.grassEffect));
		}
		if (num3 > 0f)
		{
			m_pCaster.StartCoroutine(m_pCaster.WaitResetSpeed(num3));
		}
		if (m_SpellPrototype.trailSfx != null)
		{
			for (int k = 0; k < m_SpellPrototype.trailSfx.Length; k++)
			{
				SpellPrototype.TrailSfx trailSfx = m_SpellPrototype.trailSfx[k];
				m_pCaster.PlaySpellTrail(trailSfx.prefab, trailSfx.start, trailSfx.end, trailSfx.delay, trailSfx.time);
			}
		}
	}

	public bool UpdateCharge()
	{
		using (s_UpdateChargeMarker.Auto())
		{
			m_fChargeTime += Time.deltaTime;
			if (m_fChargeTime > (float)m_RealChargeTime / 1000f)
			{
				EndCharge(suc: true);
			}
			UpdateChargeHint();
			UpdateSpellIndicator();
			return false;
		}
	}

	private void UpdateChargeHint()
	{
		_ = m_ChargeHint;
	}

	private void CheckAndCreateSpellIndicator()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = m_pCaster.transform.position;
		gameObject.transform.forward = m_pCaster.transform.forward;
		gameObject.transform.localScale = Vector3.one;
		m_SpellIndicator = new SpellIndicator();
		float angle = 60f;
		float radius = 3f;
		int precision = Mathf.Max(3, 30);
		m_SpellIndicator.Init(gameObject, precision, radius, angle);
	}

	private void RemoveSpellIndicator()
	{
		m_SpellIndicator?.Remove();
		m_SpellIndicator = null;
	}

	private void UpdateSpellIndicator()
	{
		if (m_SpellIndicator != null)
		{
			m_SpellIndicator.ManageUpdate();
		}
	}

	public bool UpdateCast()
	{
		using (s_UpdateCastMarker.Auto())
		{
			m_spellTimeSpend += Time.deltaTime * m_pCaster.m_DunZhenTimeScale;
			if (m_SpellPrototype.spellRealType == 5)
			{
				m_SpellPhysicsEffect.ManagedUpdate();
			}
			for (int i = 0; i < m_goEffectIdList.Count; i++)
			{
				if (m_goEffectIdList[i] != 0L && m_goDelayTimeList[i] >= 0f && m_spellTimeSpend > m_goDelayTimeList[i])
				{
					m_goDelayTimeList[i] = -1f;
					do_effect(i);
				}
			}
			if (Tools.IsStrAvailable(m_SpellPrototype.sound) && m_spellTimeSpend > (float)m_SpellPrototype.soundDelay && m_soundDelayTime >= 0f)
			{
				m_soundDelayTime = -1f;
				NpcEntity entity = m_pCaster.m_Entity;
				if (entity != null && entity.IsAnimal())
				{
					if (UnityEngine.Random.Range(0, 10000) < 3000)
					{
						AudioController.Play(m_SpellPrototype.sound);
					}
				}
				else
				{
					AudioController.Play(m_SpellPrototype.sound);
				}
			}
			if (m_spellTimeSpend >= (float)m_SpellPrototype.totalTime / 1000f)
			{
				m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 16777216L, m_SpellPrototype.id);
				EndCast();
				return true;
			}
			return false;
		}
	}

	public void EndCast(bool suc = true)
	{
		if (m_pCaster != null && m_pCaster == PlayerController.Instance)
		{
			if (CinematicManager.Instance != null && GameSaving.Instance.m_LockCameraView)
			{
				CinematicManager.Instance.StopBindTransformPosition();
			}
			if (CameraControllerNew.Instance != null && !GameSaving.Instance.m_LockCameraView)
			{
				CameraControllerNew.Instance.StopBindTransformPosition();
			}
		}
		if (suc)
		{
			if (m_SpellPrototype.spellRealType == 3)
			{
				m_pCaster.m_AnimationComponent.BreakPrimAnm();
				m_pCaster.m_AnimationComponent.PlayAnim("idle", 0.2f);
			}
			else if (m_SpellPrototype.spellRealType == 4)
			{
				m_pCaster.m_AnimationComponent.BreakPrimAnm();
				m_pCaster.m_AnimationComponent.PlayAnim("idle", 0.2f);
			}
			else if (m_SpellPrototype.spellRealType == 8)
			{
				m_pCaster.m_AnimationComponent.SetLayerWeight(AnimatorLayer.UpperBodyLayer, 0f);
				m_pCaster.m_AnimationComponent.SetLayerWeight(AnimatorLayer.FullBodyLayer, 0f);
				m_pCaster.m_AnimationComponent.BreakPrimAnm();
				PlayerController playerController = m_pCaster as PlayerController;
				if (playerController == null || (playerController.m_PlayerStateComponent != null && !playerController.m_PlayerStateComponent.IsMoving))
				{
					m_pCaster.m_AnimationComponent.PlayAnim("idle", 0.2f);
				}
			}
		}
		m_pCaster.RemoveSpellSfx();
		if (m_SpellCreatedSfx.Count > 0)
		{
			foreach (long item in m_SpellCreatedSfx)
			{
				EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(item);
				if (effectProxy != null)
				{
					if (effectProxy.follow)
					{
						effectProxy.transform.SetParent(null, worldPositionStays: true);
					}
					EffectInstance componentInChildren = effectProxy.GetComponentInChildren<EffectInstance>();
					if (componentInChildren != null && componentInChildren.m_bLoop)
					{
						EffectManager.Instance.RemoveEffect(item);
					}
				}
			}
			m_SpellCreatedSfx.Clear();
		}
		Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.SpellEnd, m_pCaster.guid, m_SpellPrototype.id);
	}

	public void HideSfx()
	{
		m_pCaster?.RemoveSpellSfx();
		if (m_SpellCreatedSfx.Count <= 0)
		{
			return;
		}
		foreach (long item in m_SpellCreatedSfx)
		{
			EffectManager.Instance.RemoveEffect(item);
		}
		m_SpellCreatedSfx.Clear();
	}

	public bool ManagedUpdate()
	{
		using (ProfManagedUpdate.Auto())
		{
			if (m_SpellPrototype != null && m_SpellPrototype.postCastDelay > 0f && m_PostCastDelayTimer < m_SpellPrototype.postCastDelay)
			{
				m_PostCastDelayTimer += Time.deltaTime;
				if (m_PostCastDelayTimer >= m_SpellPrototype.postCastDelay)
				{
					postCastDelay = true;
					Singleton<SpellEventManager>.Instance.BroadcastListenerSpell(ListenerSpellListenStage.SpellPostCastDelayStart, m_pCaster.guid, m_SpellPrototype.id);
				}
			}
			if (m_bInCharge)
			{
				return UpdateCharge();
			}
			return UpdateCast();
		}
	}

	private void do_effect(int index)
	{
		using (s_DoEffectMarker.Auto())
		{
			ClearTargets();
			long key = m_goEffectIdList[index];
			SpellEffect.mTemplateList.TryGetValue(key, out var value);
			if (value == null)
			{
				return;
			}
			AddFlySwordXJDemoCount = 0;
			EFFECT_TARGET_TYPE eFFECT_TARGET_TYPE = (EFFECT_TARGET_TYPE)((value.matchType == 1) ? value.effectTargetType : m_SpellPrototype.targetType);
			float effectRange = ((value.matchType == 1) ? value.effectRange : m_SpellPrototype.effectRange);
			float effectAngle = ((value.matchType == 1) ? value.effectAngle : m_SpellPrototype.effectAngle);
			if (m_OverriedEffectRange != 0f)
			{
				effectRange = m_OverriedEffectRange;
			}
			mSpellTargets[(int)eFFECT_TARGET_TYPE](this, index, effectRange, effectAngle);
			if (value.effectType == 0)
			{
				if (value.effectSubType == 8)
				{
					if (CheckEffectCond(value, m_TargetLists[index].FirstOrDefault()))
					{
						EffectCastMissle(value, index, m_TargetLists[index], m_pCaster);
					}
					return;
				}
				if (value.effectSubType == 25)
				{
					if (CheckEffectCond(value, m_pCaster.guid))
					{
						EffectCastArrowLine(this, value, index, null, m_pCaster);
					}
					return;
				}
				if (value.effectSubType != 26)
				{
					string text = value.containerEffect;
					if (text.Length > 0)
					{
						foreach (SpellAura applyedAura in m_pCaster.m_ApplyedAuras)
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
					{
						foreach (long item in m_TargetLists[index])
						{
							UnitController unit = WorldManager.Instance.GetUnit(item);
							if (!(unit != null) || !CheckEffectCond(value, item))
							{
								continue;
							}
							if (m_pCaster != unit && unit.IsImmuneEffect(value))
							{
								MPEventArgs e = new MPEventArgs(MPETypes.SHOW_BUFFTIP, (ulong)unit.m_Entity.guid);
								e.Params.Add(LocalString.immune);
								e.Params.Add(0);
								e.Params.Add(0);
								e.Params.Add(m_SpellPrototype.id);
								MPEventManager.Instance.AddNewEvent(e);
								continue;
							}
							ApplyEffect(value, index, unit);
							if (text.Length > 0)
							{
								List<int> list = Tools.String2IntList(text);
								for (int i = 0; i < list.Count; i++)
								{
									if (SpellEffect.mTemplateList.TryGetValue(list[i], out var value2))
									{
										ApplyEffect(value2, index, unit);
									}
									else if (list[i] > 0 && Debuger.EnableLog)
									{
										Debuger.LogErrorFormat("effectId:{0} not exist", list[i]);
									}
								}
							}
							m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 524288L, value.id);
						}
						return;
					}
				}
				if (CheckEffectCond(value, m_pCaster.guid))
				{
					EffectCastArrowLineCastSpell(this, value, index, null, m_pCaster);
				}
			}
			else
			{
				if (value.effectType != 1)
				{
					return;
				}
				{
					foreach (long item2 in m_TargetLists[index])
					{
						UnitController unit2 = WorldManager.Instance.GetUnit(item2);
						if (unit2 != null && CheckEffectCond(value, item2))
						{
							if (m_pCaster != unit2 && unit2.IsImmuneEffect(value))
							{
								MPEventArgs e2 = new MPEventArgs(MPETypes.SHOW_BUFFTIP, (ulong)unit2.m_Entity.guid);
								e2.Params.Add(LocalString.immune);
								e2.Params.Add(0);
								e2.Params.Add(0);
								e2.Params.Add(m_SpellPrototype.id);
								MPEventManager.Instance.AddNewEvent(e2);
							}
							else
							{
								ApplyEffect(value, index, unit2);
							}
						}
					}
					return;
				}
			}
		}
	}

	private void ApplyEffect(SpellEffect pEffect, int index, UnitController targetController)
	{
		using (s_ApplyEffectMarker.Auto())
		{
			if (pEffect.effectType == 0)
			{
				mSpellFuncs[pEffect.effectSubType](this, pEffect, index, targetController, m_pCaster);
			}
			else
			{
				if (pEffect.effectType != 1)
				{
					return;
				}
				SpellAura parent = EffectAddAura(pEffect, index, targetController, m_pCaster);
				if (!pEffect.hasAttribute(1u) || pEffect.containerEffect.Length <= 0)
				{
					return;
				}
				List<int> list = Tools.String2IntList(pEffect.containerEffect);
				for (int i = 0; i < list.Count; i++)
				{
					SpellEffect.mTemplateList.TryGetValue(list[i], out var value);
					if (value != null)
					{
						EffectAddAura(value, index, targetController, m_pCaster, parent);
					}
				}
			}
		}
	}

	private bool CheckEffectCond(SpellEffect pEffect, long checkTargetGuid)
	{
		UnitController unit = WorldManager.Instance.GetUnit(checkTargetGuid);
		bool flag = true;
		if (!string.IsNullOrEmpty(pEffect.effectCond))
		{
			string[] array = pEffect.effectCond.Split("|");
			if (array.Length != 0 && int.TryParse(array[0], out var result) && result == 0 && array.Length >= 3 && unit != null && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3) && unit.GetSpellAuraStackCountBySpellEffectId(result2) < result3)
			{
				flag = false;
			}
			if (flag)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("effectid:{0} 条件:{1} 满足可以释放");
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogFormat("effectid:{0} 条件:{1} 不满足不可以释放");
			}
		}
		return flag;
	}

	private void finish()
	{
		if (m_spellState != SpellState.SPELL_STATE_FINISHED)
		{
			m_spellState = SpellState.SPELL_STATE_FINISHED;
			_ = WorldManager.Instance.GetUnit(m_attackId) != null;
		}
	}

	public void ClearTargets()
	{
		for (int i = 0; i < 10; i++)
		{
			m_TargetLists[i].Clear();
		}
	}

	public void CreateSpellAura()
	{
	}

	private static void EffectDoNothing(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
	}

	public bool IsDodgeSuc(SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (attacker.HasFlag(25))
		{
			return false;
		}
		float num = attacker.m_Entity.m_AttriManager.GetAttriResult(AttriType.Hit);
		float num2 = target.m_Entity.m_AttriManager.GetAttriResult(AttriType.Dodge);
		float num3 = num - num2;
		if (num3 >= 0f)
		{
			return false;
		}
		float b = 1f - (0f - num3) / (num + 30f + (0f - num3) * 1.35f);
		if (UnityEngine.Random.Range(0f, 1f) <= Mathf.Max(0.01f, b))
		{
			return false;
		}
		return true;
	}

	public int CalculateFormulaDamage(SpellEffect pEffect, int index, UnitController target, UnitController attacker, out FlagAttackResult tipType)
	{
		using (s_CalculateFormulaDamageMarker.Auto())
		{
			tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
			float num = attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.baseValue, m_SpellPrototype);
			num += (float)pEffect.miscValue;
			int waiDamage = pEffect.waiDamage;
			waiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.SpellWeiLi, m_SpellPrototype);
			waiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.WaiGongWeiLi, m_SpellPrototype);
			waiDamage += attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_ATTRI_START, m_SpellPrototype);
			waiDamage = waiDamage * (100 + attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1200, m_SpellPrototype)) / 100;
			num *= (float)waiDamage / 100f;
			if (!attacker.HasFlag(21) && !attacker.HasFlag(23))
			{
				float num2 = target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.WaiDefence, m_SpellPrototype);
				num2 -= (float)attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_TARGET_WAI_FANG, m_SpellPrototype);
				num2 = Mathf.Max(num2, 0f);
				num2 = num2 * (float)(100 - attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1213, m_SpellPrototype)) / 100f;
				num2 = Mathf.Max(num2, 0f);
				float num3 = CaculateDefenceRate(num2);
				num *= 1f - num3;
			}
			attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_WAI_GONG_PCT, m_SpellPrototype, ref num, pEffect);
			float num4 = attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.baseValue2, m_SpellPrototype);
			int result = 0;
			int.TryParse(pEffect.miscValue2, out result);
			num4 += (float)result;
			int neiDamage = pEffect.neiDamage;
			neiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.SpellWeiLi, m_SpellPrototype);
			neiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.NeiGongWeiLi, m_SpellPrototype);
			neiDamage += attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_MOD_NEI_GONG_WEILI, m_SpellPrototype);
			neiDamage = neiDamage * (100 + attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1201, m_SpellPrototype)) / 100;
			num4 *= (float)neiDamage / 100f;
			if (!attacker.HasFlag(22) && !attacker.HasFlag(23))
			{
				float num5 = target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.NeiDefence, m_SpellPrototype);
				num5 -= (float)attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_TARGET_NEI_FANG, m_SpellPrototype);
				num5 = Mathf.Max(num5, 0f);
				num5 = num5 * (float)(100 - attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1214, m_SpellPrototype)) / 100f;
				num5 = Mathf.Max(num5, 0f);
				float num6 = CaculateDefenceRate(num5);
				num4 *= 1f - num6;
			}
			attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_NEI_GONG_PCT, m_SpellPrototype, ref num4, pEffect);
			bool flag = false;
			float num7 = 0f;
			if (m_SpellPrototype != null && m_SpellPrototype.pianxiang != -1 && attacker.m_PianXiang != null && attacker.GetCurGongTiPianXiang() == (PIANXIANG_STATE)attacker.m_PianXiang.id)
			{
				num7 = attacker.GetXiangHe((PIANXIANG_STATE)m_SpellPrototype.pianxiang);
				num7 = num7 * (float)pEffect.extraDamage / 100f;
			}
			float num8 = num + num4 + num7;
			bool flag2 = false;
			float num9 = (float)attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.Critical, m_SpellPrototype) / 100f;
			float num10 = (float)target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.HuaJie, m_SpellPrototype) * 1.25f + Mathf.Pow(attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.YaoHai, m_SpellPrototype), 0.877f) * 2.5f;
			num9 += (float)attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.YaoHai, m_SpellPrototype) / num10;
			num9 = Mathf.Max(num9, 0.01f);
			if ((float)UnityEngine.Random.Range(0, 100) < num9 * 100f)
			{
				flag2 = true;
			}
			if (flag2)
			{
				float num11 = Mathf.Pow(attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.ZhuXin, m_SpellPrototype), 1.32f) / (2.5f * (float)attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.ZhuXin, m_SpellPrototype) + (float)target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.YuXin, m_SpellPrototype));
				float a = 0.5f + num11;
				a = Mathf.Max(a, 1f);
				num8 *= a;
				tipType = FlagAttackResult.FLAG_RESULT_CRITICAL;
			}
			num8 *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) + 1f;
			num8 *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
			num8 *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
			foreach (SpellAura applyedAura in attacker.m_ApplyedAuras)
			{
				num8 += (float)applyedAura.GetAttackerHurtDeepPoint(attacker, target);
			}
			foreach (SpellAura applyedAura2 in target.m_ApplyedAuras)
			{
				num8 += (float)applyedAura2.GetTargetHurtDeepPoint(attacker, target);
			}
			int num12 = 0;
			foreach (SpellAura applyedAura3 in attacker.m_ApplyedAuras)
			{
				num12 += applyedAura3.GetAttackerHurtDeepPointPCT(attacker, target);
			}
			num8 *= (float)num12 / 100f + 1f;
			float num13 = 1f + 0.2f * (1f - Mathf.Pow(0.8f, attacker.m_ComboCount));
			num8 *= num13;
			if (m_SpellPrototype != null && target.m_PianXiang != null && m_SpellPrototype.pianxiang != -1 && target.m_PianXiang.id != -1)
			{
				if (target.m_PianXiang.id == (m_SpellPrototype.pianxiang + 1) % 5)
				{
					float value = Mathf.Pow(1.18f, ((float)attacker.GetXiangKe((PIANXIANG_STATE)m_SpellPrototype.pianxiang) + 50f) / 100f);
					value = Mathf.Clamp(value, 1f, 1.5f);
					num8 *= value;
				}
				else if (target.m_PianXiang.id == (m_SpellPrototype.pianxiang + 4) % 5)
				{
					float value2 = Mathf.Pow(1.18f, ((float)attacker.GetXiangKe((PIANXIANG_STATE)m_SpellPrototype.pianxiang) - 100f) / 100f);
					value2 = Mathf.Clamp(value2, 0.75f, 1f);
					num8 *= value2;
				}
			}
			if (flag)
			{
				num8 *= 0.8f;
			}
			if (AppGame.Instance.mbTestBattle)
			{
				num8 = 1f;
				if (target.m_Entity.guid != 1)
				{
					num8 = 1f;
				}
			}
			if (num8 <= 1f)
			{
				num8 = 1f;
			}
			return (int)num8;
		}
	}

	private float CaculateDefenceRate(float defence)
	{
		return defence / (defence + 2000f);
	}

	public int CalculateFormulaQidunDamage(SpellEffect pEffect, int index, UnitController target, UnitController attacker, out FlagAttackResult tipType)
	{
		tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
		float num = attacker.m_LastQidun;
		int result = 0;
		int.TryParse(pEffect.miscValue2, out result);
		num += (float)result;
		int neiDamage = pEffect.neiDamage;
		neiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.SpellWeiLi, m_SpellPrototype);
		neiDamage += attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.NeiGongWeiLi, m_SpellPrototype);
		neiDamage += attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack(AttriType.WORD_MOD_NEI_GONG_WEILI, m_SpellPrototype);
		neiDamage = neiDamage * (100 + attacker.m_Entity.m_WordEntryManager.GetHideAttriInAttack((AttriType)1201, m_SpellPrototype)) / 100;
		num *= (float)neiDamage / 100f;
		float num2 = target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.NeiDefence, m_SpellPrototype);
		float num3 = num2 / (num2 + 2000f);
		num *= 1f - num3;
		attacker.m_Entity.m_WordEntryManager.GetModifiedValueInAttack(AttriType.WORD_MOD_NEI_GONG_PCT, m_SpellPrototype, ref num, pEffect);
		float num4 = num;
		bool flag = false;
		float num5 = (float)attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.Critical, m_SpellPrototype) / 1000f + (float)(attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.YaoHai, m_SpellPrototype) / (target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.HuaJie, m_SpellPrototype) + 2000));
		if ((float)UnityEngine.Random.Range(0, 100) < num5 * 100f)
		{
			flag = true;
		}
		if (flag)
		{
			float num6 = 1.5f + (float)(attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.ZhuXin, m_SpellPrototype) / (target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri(AttriType.YuXin, m_SpellPrototype) + 2000));
			num4 *= num6;
			tipType = FlagAttackResult.FLAG_RESULT_CRITICAL;
		}
		num4 *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
		num4 *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
		num4 *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
		foreach (SpellAura applyedAura in attacker.m_ApplyedAuras)
		{
			num4 += (float)applyedAura.GetAttackerHurtDeepPoint(attacker, target);
		}
		foreach (SpellAura applyedAura2 in target.m_ApplyedAuras)
		{
			num4 += (float)applyedAura2.GetTargetHurtDeepPoint(attacker, target);
		}
		float num7 = 1f + 0.2f * (1f - Mathf.Pow(0.8f, attacker.m_ComboCount));
		num4 *= num7;
		if (target.m_PianXiang != null)
		{
			if (target.m_PianXiang.id == m_SpellPrototype.pianxiang + 1)
			{
				float value = Mathf.Pow(1.18f, ((float)attacker.GetXiangKe((PIANXIANG_STATE)m_SpellPrototype.pianxiang) + 50f) / 100f);
				value = Mathf.Clamp(value, 1f, 1.5f);
				num4 *= value;
			}
			else if (target.m_PianXiang.id == m_SpellPrototype.pianxiang + 4)
			{
				float value2 = Mathf.Pow(1.18f, ((float)attacker.GetXiangKe((PIANXIANG_STATE)m_SpellPrototype.pianxiang) - 100f) / 100f);
				value2 = Mathf.Clamp(value2, 0.75f, 1f);
				num4 *= value2;
			}
		}
		return (int)num4;
	}

	public int CalculateDamage(SpellEffect pEffect, int index, UnitController target, UnitController attacker, out FlagAttackResult tipType)
	{
		using (s_CalculateDamageMarker.Auto())
		{
			float num = 0f;
			tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
			switch (pEffect.calType)
			{
			case 0:
				num = CalculateFormulaDamage(pEffect, index, target, attacker, out tipType);
				break;
			case 1:
				num = pEffect.baseValue;
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			case 2:
				num = (float)pEffect.baseValue / 10000f * (float)attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.miscValue, m_SpellPrototype);
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			case 3:
				num = (float)pEffect.baseValue / 10000f * (float)target.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.miscValue, m_SpellPrototype);
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			case 4:
				num = CalculateFormulaQidunDamage(pEffect, index, target, attacker, out tipType);
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			case 5:
				num = attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.miscValue, m_SpellPrototype) - attacker.m_Entity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.miscValue3, m_SpellPrototype);
				num = num * (float)pEffect.baseValue / 100f;
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			case 6:
				num = (float)pEffect.baseValue / 10000f * (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResultAndWordAttri((AttriType)pEffect.miscValue, m_SpellPrototype);
				if (IsNeedCalHurtMitigation(pEffect))
				{
					num *= Mathf.Max((float)attacker.m_nHurtMultiple / 100f, -1f) / 100f + 1f;
					num *= 1f - Mathf.Clamp((float)target.m_nHurtMitigation / 100f, 0f, MAX_HURT_MITIGATION);
					num *= Mathf.Max((float)target.m_nHurtDeep / 100f, -1f) + 1f;
				}
				break;
			}
			int value = (int)num;
			attacker.m_Entity.m_WordEntryManager?.GetModifiedValueInAttack(AttriType.WORD_MOD_CULATE_DAMAGE, m_SpellPrototype, ref value, pEffect);
			return value;
		}
	}

	private bool IsNeedCalHurtMitigation(SpellEffect pEffect)
	{
		if (pEffect.effectType == 0 && (pEffect.effectSubType == 1 || pEffect.effectSubType == 12 || pEffect.effectSubType == 23))
		{
			return true;
		}
		if (pEffect.effectType == 1 && pEffect.effectSubType == 1)
		{
			return true;
		}
		return false;
	}

	private void DoEffectDamage(SpellEffect pEffect, int index, UnitController target, UnitController attacker, bool reflect = false)
	{
		if (attacker == null || target == null)
		{
			return;
		}
		FlagAttackResult tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
		bool flag = IsDodgeSuc(pEffect, index, target, attacker);
		mEffectValue = CalculateDamage(pEffect, index, target, attacker, out tipType);
		if (m_EffectAdditionalParams != null && m_EffectAdditionalParams.Count > 0)
		{
			float num = 0f;
			foreach (EffectAdditionalParam effectAdditionalParam in m_EffectAdditionalParams)
			{
				num += effectAdditionalParam.damageAddPct;
			}
			if (num > 0f)
			{
				mEffectValue = Mathf.RoundToInt((float)mEffectValue * (1f + num));
			}
		}
		if (m_SpellPrototype != null && m_pCaster != null && !m_SpellPrototype.hasAttribute(16u, m_pCaster))
		{
			List<long> equipSpell = m_pCaster.m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, m_pCaster.m_Entity.m_SpellManager.curTaoluType);
			if (equipSpell != null && equipSpell.Count > 0)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(equipSpell[0]);
				if (spellProtype != null && spellProtype.pianxiang == m_SpellPrototype.pianxiang)
				{
					m_pCaster.AddPianXiangAccume(m_pCaster.GetXiangHe((PIANXIANG_STATE)m_SpellPrototype.pianxiang));
				}
			}
		}
		if (attacker != null)
		{
			attacker.HandleAuraTriggerSpell(m_SpellPrototype, target, 65536L, (m_SpellPrototype == null) ? (-1) : m_SpellPrototype.pianxiang);
			if (attacker.m_Entity != null && attacker.m_Entity.m_SpellManager != null)
			{
				attacker.HandleAuraTriggerSpell(m_SpellPrototype, target, 131072L, (long)attacker.m_Entity.m_SpellManager.curTaoluType);
			}
			attacker.HandleAuraTriggerSpell(m_SpellPrototype, target, 1L, -1L);
		}
		if (target != null)
		{
			target.HandleAuraTriggerSpell(m_SpellPrototype, attacker, 2L, -1L);
			if (target == attacker)
			{
				target.HandleAuraTriggerSpell(m_SpellPrototype, attacker, 2097152L, -1L);
			}
		}
		switch ((DAMAGE_CAL_TYPE)pEffect.calType2)
		{
		case DAMAGE_CAL_TYPE.type2:
		{
			SpellAura spellAuraById2 = attacker.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById2 != null)
			{
				mEffectValue = mEffectValue * (100 + spellAuraById2.m_nStackCount * pEffect.calType3) / 100;
			}
			break;
		}
		case DAMAGE_CAL_TYPE.type3:
		{
			SpellAura spellAuraById5 = target.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById5 != null)
			{
				mEffectValue = mEffectValue * (100 + spellAuraById5.m_nStackCount * pEffect.calType3) / 100;
			}
			break;
		}
		case DAMAGE_CAL_TYPE.type4:
		{
			SpellAura spellAuraById3 = attacker.GetSpellAuraById(pEffect.baseValue3);
			SpellAura spellAuraById4 = target.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById3 != null && spellAuraById4 != null)
			{
				mEffectValue = mEffectValue * (100 + spellAuraById3.m_nStackCount * pEffect.calType3) / 100;
				mEffectValue = mEffectValue * (100 + spellAuraById4.m_nStackCount * pEffect.calType3) / 100;
				attacker.RemoveSpellAura(spellAuraById3);
				target.RemoveSpellAura(spellAuraById4);
			}
			break;
		}
		case DAMAGE_CAL_TYPE.type5:
		{
			SpellAura spellAuraById = attacker.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById != null)
			{
				mEffectValue *= spellAuraById.m_nStackCount;
			}
			break;
		}
		}
		if (flag)
		{
			mEffectValue = (int)((float)mEffectValue * 0.01f);
			if (mEffectValue <= 0)
			{
				mEffectValue = 1;
			}
			tipType = FlagAttackResult.FLAG_RESULT_SHANBI;
		}
		attacker.AddVictim(target.m_Entity.guid);
		target.OnHPChanged(-mEffectValue, attacker, m_SpellPrototype, tipType, canReflect: true, pEffect, playHurtAnim: true, canOnDamage: true, m_NotEnterBattle);
		if (mEffectValue > 0 && tipType == FlagAttackResult.FLAG_RESULT_CRITICAL)
		{
			attacker.HandleAuraTriggerSpell(m_SpellPrototype, target, 4L, -1L);
		}
		if (reflect)
		{
			attacker.OnHPChanged(mEffectValue * pEffect.miscValue3 / 100, attacker, m_SpellPrototype, tipType, canReflect: true, pEffect, playHurtAnim: true, canOnDamage: true, m_NotEnterBattle);
		}
		if (target == PlayerController.Instance)
		{
			if (PlayerController.Instance.hitCount >= 5)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.JianRen, 1);
				PlayerController.Instance.hitCount = 0;
			}
			else
			{
				PlayerController.Instance.hitCount++;
			}
		}
		if (target.HasFlag(20) && target.IsFacing(attacker, 180f))
		{
			target.FightBack(attacker);
		}
		if (pEffect == null || !(target != attacker) || !(attacker is PlayerController playerController))
		{
			return;
		}
		if (pEffect.impulseForce != 0f)
		{
			if (pEffect.impulseForce >= 0.01f)
			{
				playerController.m_CinemachineCollisionImpulseSource?.GenerateImpulseWithForce(pEffect.impulseForce);
			}
		}
		else if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.enabled)
		{
			if (m_SpellPrototype != null)
			{
				m_SpellPrototype.spellshake = "1";
			}
			CameraControllerNew.Instance.LoadShake(m_SpellPrototype);
		}
		if (!pEffect.IsZiDan() && pEffect.dunZhenTime >= 0.01f)
		{
			playerController.EnterDamageDunZhen(target, pEffect.dunZhenTime);
		}
	}

	private static void EffectForceDoTrigger(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		target.DoTriggerSpellForce(Tools.String2IntList(pEffect.miscValue2));
	}

	private static void EffectDamageAbsore(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		spell.DoEffectDamage(pEffect, index, target, attacker, reflect: true);
	}

	private static void EffectAfterImage(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (!(target.m_AfterImageEffectsComponent == null))
		{
			target.m_AfterImageEffectsComponent.OpenAfterImage = true;
			target.m_AfterImageEffectsComponent._CloseTime = Time.time + (float)pEffect.duration / 1000f;
			target.m_AfterImageEffectsComponent._SurvivalTime = (float)pEffect.baseValue / 1000f;
			target.m_AfterImageEffectsComponent._IntervalTime = (float)pEffect.baseValue2 / 1000f;
			if (Tools.IsStrAvailable(pEffect.miscValue2))
			{
				target.m_AfterImageEffectsComponent.SetNpcLoadMat(pEffect.miscValue2);
			}
		}
	}

	private static void EffectDamage(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		spell.DoEffectDamage(pEffect, index, target, attacker);
	}

	public SpellAura EffectAddAura(SpellEffect pEffect, int index, UnitController target, UnitController attacker, SpellAura parent = null)
	{
		using (sEffectAddAura.Auto())
		{
			if (target.IsImmuneAura(pEffect))
			{
				return null;
			}
			if (m_pCaster != null)
			{
				m_pCaster.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 524288L, pEffect.id);
			}
			if (attacker != null)
			{
				attacker.HandleAuraTriggerSpell(m_SpellPrototype, m_pCaster, 524288L, pEffect.id);
			}
			SpellAura spellAura = new SpellAura(attacker.m_Entity.guid, target.m_Entity.guid, m_SpellPrototype, pEffect, pEffect.duration, pEffect.amplitude);
			spellAura.m_nStackCount = m_InitStackCount;
			spellAura.m_Parent = parent;
			int mod = CalBuffDamage(pEffect, target, attacker);
			spellAura.SetMod(mod);
			target.AddSpellAura(spellAura);
			target.HandleAuraTriggerSpell(m_SpellPrototype, target, 128L, pEffect.effectSubType);
			target.HandleAuraTriggerSpell(m_SpellPrototype, target, 262144L, pEffect.id);
			if (attacker != null && target != null && attacker != target)
			{
				attacker.HandleAuraTriggerSpell(m_SpellPrototype, target, 4194304L, pEffect.id);
			}
			return spellAura;
		}
	}

	public int CalBuffDamage(SpellEffect pEffect, UnitController target, UnitController attacker, int index = 0)
	{
		if (pEffect == null || target == null || attacker == null)
		{
			return 0;
		}
		FlagAttackResult tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
		int num = CalculateDamage(pEffect, index, target, attacker, out tipType);
		switch ((DAMAGE_CAL_TYPE)pEffect.calType2)
		{
		case DAMAGE_CAL_TYPE.type2:
		{
			SpellAura spellAuraById2 = attacker.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById2 != null)
			{
				num = num * (100 + spellAuraById2.m_nStackCount * pEffect.calType3) / 100;
			}
			break;
		}
		case DAMAGE_CAL_TYPE.type3:
		{
			SpellAura spellAuraById = target.GetSpellAuraById(pEffect.miscValue3);
			if (spellAuraById != null)
			{
				num = num * (100 + spellAuraById.m_nStackCount * pEffect.calType3) / 100;
			}
			break;
		}
		}
		return num;
	}

	private static void EffectHealth(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		FlagAttackResult tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
		float num = spell.CalculateDamage(pEffect, index, target, attacker, out tipType);
		target.OnHPChanged((int)num, attacker, spell.m_SpellPrototype);
	}

	private static void EffectMp(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		FlagAttackResult tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
		float num = spell.CalculateDamage(pEffect, index, target, attacker, out tipType);
		target.OnMPChanged((int)num, attacker, spell.m_SpellPrototype);
	}

	private static void EffectTargetMove2(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		UnitController attackTargetController = target.GetAttackTargetController();
		Vector3 target2;
		if (attackTargetController != null)
		{
			Vector3 vector = attackTargetController.transform.position - attacker.transform.position;
			target2 = ((!(vector.magnitude > (float)pEffect.baseValue)) ? (attackTargetController.transform.position - vector.normalized * pEffect.miscValue3 / 100f) : (attacker.transform.position + vector.normalized * pEffect.miscValue / 100f));
		}
		else
		{
			target2 = attacker.transform.position + attacker.transform.forward * pEffect.miscValue / 100f;
		}
		target.CharacterTargetMove(target2, (float)pEffect.baseValue3 / 1000f);
	}

	private static void EffectTargetMove(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		Vector3 target2 = Vector3.zero;
		bool flag = false;
		List<MarkerComponet> list = new List<MarkerComponet>();
		foreach (MarkerComponet markerComponet in target.m_MarkerComponets)
		{
			if (markerComponet.spellEffect.baseValue == pEffect.miscValue && (markerComponet.transform.position - target.transform.position).sqrMagnitude < pEffect.effectRange * pEffect.effectRange)
			{
				list.Add(markerComponet);
			}
		}
		if (list.Count > 0)
		{
			flag = true;
			target2 = list[UnityEngine.Random.Range(0, list.Count)].transform.position;
		}
		if (flag)
		{
			target.CharacterTargetMove(target2, (float)pEffect.miscValue3 / 1000f);
		}
	}

	private static void EffectExplodeMarker(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		bool flag = false;
		for (int num = target.m_MarkerComponets.Count - 1; num >= 0; num--)
		{
			MarkerComponet markerComponet = target.m_MarkerComponets[num];
			if (markerComponet.spellEffect.baseValue == pEffect.miscValue && (markerComponet.transform.position - target.transform.position).sqrMagnitude < pEffect.effectRange * pEffect.effectRange)
			{
				attacker.CastSpellDirect(pEffect.miscValue3, 0L, doEffect: true, markerComponet.transform);
				flag = true;
			}
			target.RemoveMarker(markerComponet);
		}
		if (!flag)
		{
			Tools.PopMsgCenter(LocalString.nozhishi);
		}
	}

	private static void EffectMove(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		Vector3 vector = target.transform.forward;
		if (pEffect.miscValue == 1)
		{
			vector = -vector;
		}
		target.CharacterControllerMove(vector, (float)pEffect.baseValue / 100f, (float)pEffect.baseValue2 / 1000f);
	}

	private static void EffectFightBack(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if ((!target.IsCastAvatalSpell() || spell.m_SpellPrototype.hasAttribute(1u, attacker)) && (target.m_Entity == null || target.m_Entity.m_NpcPrototype == null || target.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_ARCHITECTURE))
		{
			Vector3 vector = target.transform.position - attacker.transform.position;
			vector.Normalize();
			if (pEffect.miscValue == 2)
			{
				vector = -vector;
			}
			target.CharacterControllerMove(vector, (float)pEffect.baseValue / 100f, (float)pEffect.baseValue2 / 1000f);
			if (target is NpcController)
			{
				target.SetSpherePosition();
			}
		}
	}

	private static void EffectCastArrow(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("EffectCastArrow");
		}
		float speed = (float)pEffect.baseValue / 100f;
		float duration = (float)pEffect.duration / 1000f;
		float num = pEffect.baseValue2;
		Vector3 vector = attacker.transform.forward;
		UnitController unit = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if ((bool)unit)
		{
			vector = unit.transform.position - attacker.transform.position;
		}
		vector.Normalize();
		Vector3 vector2 = Quaternion.AngleAxis((0f - num) / 2f, Vector3.up) * vector;
		if (pEffect.maxCount == 1)
		{
			attacker.CastArrow(pEffect.sfxMissile, vector, speed, pEffect, duration);
			return;
		}
		for (int i = 0; i < pEffect.maxCount; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(num / (float)(pEffect.maxCount - 1) * (float)i, Vector3.up) * vector2;
			attacker.CastArrow(pEffect.sfxMissile, dir, speed, pEffect, duration);
		}
	}

	private static void EffectInstantKill(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		FlagAttackResult flagAttackResult = FlagAttackResult.FLAG_RESULT_NORMAL;
		int attriResult = target.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
		target.OnHPChanged(-attriResult, attacker, spell.m_SpellPrototype, flagAttackResult, canReflect: true, pEffect);
	}

	private static void EffectMarker(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (pEffect.calType == 0)
		{
			attacker.CreatePreMarker(attacker.transform.position, pEffect);
		}
		else if (pEffect.calType == 1)
		{
			int maxCount = pEffect.maxCount;
			float effectRange = pEffect.effectRange;
			for (int i = 0; i < maxCount; i++)
			{
				Vector3 vector = attacker.transform.position;
				vector.x += UnityEngine.Random.Range(0f - effectRange, effectRange);
				vector.z += UnityEngine.Random.Range(0f - effectRange, effectRange);
				if (MoveComponent.GetPositionOnNavMesh(vector, out var hitPos, 3f))
				{
					vector = hitPos;
				}
				attacker.CreatePreMarker(vector, pEffect);
			}
		}
		else if (pEffect.calType == 2)
		{
			attacker.CreatePreMarker(target.transform.position, pEffect);
		}
		else if (pEffect.calType == 3)
		{
			Vector3 position = attacker.transform.position + attacker.transform.forward * pEffect.effectRange;
			attacker.CreatePreMarker(position, pEffect);
		}
	}

	private static void EffectModCD(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
	}

	private static void EffectAddAttri(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		attacker.m_Entity.m_AttriManager.ModAttriField((AttriType)pEffect.baseValue, pEffect.baseValue2);
	}

	private static void EffectExplodeQidun(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		foreach (SpellAura applyedAura in attacker.m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.id == pEffect.miscValue)
			{
				int nDmgBonusCurrent = applyedAura.m_nDmgBonusCurrent;
				attacker.m_LastQidun = nDmgBonusCurrent;
				attacker.CastSpellDirect(pEffect.miscValue3, 0L, doEffect: true);
				attacker.RemoveSpellAura(applyedAura);
				break;
			}
		}
	}

	private static void EffectExplodeBuff(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		int num = 0;
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in target.m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectGroup == pEffect.miscValue3)
			{
				num += applyedAura.m_nStackCount;
				list.Add(applyedAura);
			}
		}
		foreach (SpellAura item in list)
		{
			target.RemoveSpellAura(item);
		}
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		if (num > 0)
		{
			FlagAttackResult tipType = FlagAttackResult.FLAG_RESULT_NORMAL;
			float num2 = spell.CalculateDamage(pEffect, index, target, attacker, out tipType);
			num2 *= 0.5f * Mathf.Pow(2f, ((float)num - 3f) / 3f);
			target.OnHPChanged((int)(0f - num2), attacker, spell.m_SpellPrototype, tipType, canReflect: true, pEffect, playHurtAnim: true, canOnDamage: true, spell.m_NotEnterBattle);
		}
	}

	private static void EffectDisperse(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (BattleTipView.m_Instance != null)
		{
			BattleTipView.m_Instance.ShowImageOnly(FlagAttackResult.FLAG_RESULT_QUSHAN, target);
		}
		if (pEffect.baseValue == 0)
		{
			target.RemoveSpellAuraByBuffType(pEffect.miscValue, attacker);
			return;
		}
		if (pEffect.baseValue == 1)
		{
			target.RemoveSpellAuraBySpellEffectId(pEffect.miscValue, attacker);
			return;
		}
		if (pEffect.baseValue == 2)
		{
			foreach (int item in Tools.String2IntList(pEffect.miscValue2))
			{
				target.RemoveSpellAuraByBuffType(item, attacker);
			}
			return;
		}
		if (pEffect.baseValue == 3)
		{
			foreach (int item2 in Tools.String2IntList(pEffect.miscValue2))
			{
				target.RemoveSpellAuraBySpellEffectId(item2, attacker);
			}
			return;
		}
		if (pEffect.baseValue != 4)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (SpellAura applyedAura in target.m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.buffType == pEffect.miscValue)
			{
				list.Add(applyedAura.m_SpellEffect.id);
			}
		}
		int num = Mathf.Min(pEffect.miscValue3, list.Count);
		for (int i = 0; i < num; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			int num2 = list[UnityEngine.Random.Range(0, list.Count)];
			list.Remove(num2);
			target.RemoveSpellAuraBySpellEffectId(num2, attacker);
		}
	}

	private static void EffectCastFlySword(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		for (int i = 0; i < pEffect.miscValue3; i++)
		{
			if (spell.AddFlySwordXJDemoCount >= pEffect.miscValue3)
			{
				break;
			}
			attacker.AddFlySword(pEffect, target, attacker);
			spell.AddFlySwordXJDemoCount++;
		}
	}

	private static void EffectCastFlySwordXJDemo(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		for (int i = 0; i < pEffect.miscValue3; i++)
		{
			if (spell.AddFlySwordXJDemoCount >= pEffect.miscValue3)
			{
				break;
			}
			attacker.AddFlySwordXJDemo(pEffect, target, attacker);
			spell.AddFlySwordXJDemoCount++;
		}
	}

	private static void EffectCastArrow2(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		float speed = (float)pEffect.baseValue / 100f;
		float duration = (float)pEffect.duration / 1000f;
		float num = pEffect.baseValue2;
		Vector3 vector = attacker.transform.forward;
		UnitController unit = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if ((bool)unit)
		{
			vector = unit.transform.position - attacker.transform.position;
		}
		vector.Normalize();
		Vector3 vector2 = Quaternion.AngleAxis((0f - num) / 2f, Vector3.up) * vector;
		if (pEffect.maxCount == 1)
		{
			attacker.CastArrow2(pEffect.sfxMissile, vector, speed, pEffect, duration);
			return;
		}
		for (int i = 0; i < pEffect.maxCount; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(num / (float)(pEffect.maxCount - 1) * (float)i, Vector3.up) * vector2;
			attacker.CastArrow2(pEffect.sfxMissile, dir, speed, pEffect, duration);
		}
	}

	public void EffectCastMissle(SpellEffect pEffect, int index, List<long> targetIds, UnitController attacker)
	{
		if (targetIds.Count == 0)
		{
			EffectCastArrow(this, pEffect, index, attacker, attacker);
			return;
		}
		float speed = (float)pEffect.baseValue / 100f;
		float duration = (float)pEffect.duration / 1000f;
		float num = pEffect.baseValue2;
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		for (int i = 0; i < pEffect.maxCount; i++)
		{
			int index2 = UnityEngine.Random.Range(0, targetIds.Count);
			long key = targetIds[index2];
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		foreach (KeyValuePair<long, int> item in dictionary)
		{
			UnitController unit = WorldManager.Instance.GetUnit(item.Key);
			if (!(unit != null))
			{
				continue;
			}
			Vector3 vector = unit.transform.position - attacker.transform.position;
			vector = Quaternion.AngleAxis(60f, -attacker.transform.right) * vector;
			vector.Normalize();
			Vector3 vector2 = Quaternion.AngleAxis((0f - num) / 2f, Vector3.up) * vector;
			if (item.Value == 1)
			{
				attacker.CastMissile(pEffect.sfxMissile, vector, unit, speed, pEffect, duration);
				continue;
			}
			for (int j = 0; j < item.Value; j++)
			{
				Vector3 dir = Quaternion.AngleAxis(num / (float)(item.Value - 1) * (float)j, Vector3.up) * vector2;
				attacker.CastMissile(pEffect.sfxMissile, dir, unit, speed, pEffect, duration);
			}
		}
	}

	private static void EffectCastArrowLine(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		float speed = (float)pEffect.baseValue / 100f;
		float maxDistance = (float)pEffect.baseValue2 / 100f;
		int num = Mathf.Max(1, pEffect.baseValue3);
		Vector3 vector = attacker.transform.forward;
		UnitController unit = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if ((bool)unit)
		{
			vector = unit.transform.position - attacker.transform.position;
		}
		vector.Normalize();
		float num2 = Mathf.Clamp(360f / (float)num, 0f, 15f);
		_ = num2 / 2f;
		float num3 = (float)(-Mathf.Max(num - 1, 0)) * num2 / 2f;
		for (int i = 0; i < num; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(num3 + (float)i * num2, Vector3.up) * vector;
			attacker.CastArrowLine(pEffect, dir, speed, maxDistance);
		}
	}

	private static void EffectCastArrowLineCastSpell(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		float speed = (float)pEffect.baseValue / 100f;
		float maxDistance = (float)pEffect.baseValue2 / 100f;
		int num = Mathf.Max(1, pEffect.baseValue3);
		int miscValue = pEffect.miscValue;
		float castInterval = (float)pEffect.miscValue3 / 1000f;
		Vector3 vector = attacker.transform.forward;
		UnitController unit = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if ((bool)unit)
		{
			vector = unit.transform.position - attacker.transform.position;
		}
		vector.Normalize();
		float num2 = Mathf.Clamp(360f / (float)num, 0f, 15f);
		_ = num2 / 2f;
		float num3 = (float)(-Mathf.Max(num - 1, 0)) * num2 / 2f;
		for (int i = 0; i < num; i++)
		{
			Vector3 dir = Quaternion.AngleAxis(num3 + (float)i * num2, Vector3.up) * vector;
			Arrow arrow = attacker.CastArrowLineCastSpell(pEffect, dir, speed, maxDistance, miscValue, castInterval);
			if (spell.m_EffectAdditionalParams != null)
			{
				arrow.m_EffectAdditionalParams = spell.m_EffectAdditionalParams.Where((EffectAdditionalParam e) => e.targetEffectId == pEffect.id).ToList();
			}
		}
	}

	private static void EffectConsumeBuffCastEffect(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		int baseValue = pEffect.baseValue;
		int baseValue2 = pEffect.baseValue2;
		int baseValue3 = pEffect.baseValue3;
		int miscValue = pEffect.miscValue;
		if (attacker != null)
		{
			int spellAuraStackCountBySpellEffectId = attacker.GetSpellAuraStackCountBySpellEffectId(baseValue);
			if (spellAuraStackCountBySpellEffectId < baseValue2)
			{
				Tools.PopMsgCenter(string.Format(LocalString.nostack, SpellEffect.GetNameStr(baseValue)));
				return;
			}
			attacker.ReduceSpellAuraStackCountBySpellEffectId(baseValue, baseValue2);
			List<EffectAdditionalParam> list = new List<EffectAdditionalParam>();
			list.Add(new EffectAdditionalParam
			{
				consumeBuffId = baseValue,
				consumeBuffCount = spellAuraStackCountBySpellEffectId,
				consumeBuffAddDamageMult = (float)baseValue3 / 1000f,
				targetEffectId = miscValue
			});
			attacker.CastEffect(miscValue, list, 0L);
		}
	}

	private static void EffectModBuffDurationTime(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		int baseValue = pEffect.baseValue;
		int baseValue2 = pEffect.baseValue2;
		int baseValue3 = pEffect.baseValue3;
		float value = (float)pEffect.miscValue / 1000f;
		switch (baseValue)
		{
		case 0:
			target.ModSpellAuraDurationTime(baseValue2, 0, baseValue3 == 1, value);
			break;
		case 1:
			target.ModSpellAuraDurationTime(0, baseValue2, baseValue3 == 1, value);
			break;
		}
	}

	private static void EffectModCDIMD(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		List<int> list = new List<int>();
		if (Tools.IsStrAvailable(pEffect.miscValue2))
		{
			string[] array = pEffect.miscValue2.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					list.Add(result);
				}
			}
		}
		bool flag = pEffect.baseValue2 == 1;
		float num = (float)pEffect.miscValue / 1000f;
		foreach (int item in list)
		{
			if (flag)
			{
				float num2 = SpellPrototype.GetSpellProtype(item).GetCoolDown(target);
				num *= num2;
			}
			if (target != null && target.m_CoolDownData.ContainsKey(item))
			{
				target.m_CoolDownData[item] -= num;
			}
			if (WorldManager.Instance.IsPlayer(target.guid))
			{
				MPEventArgs e = new MPEventArgs(MPETypes.ReduceSkillCd);
				e.Params.Add(item);
				e.Params.Add(num);
				MPEventManager.Instance.AddNewEvent(e);
			}
		}
	}

	private static void EffectCastToTarget(Spell spell, SpellEffect pEffect, int index, UnitController target, UnitController attacker)
	{
		if (pEffect != null && !(target == null) && pEffect.effectTargetType == 5)
		{
			EffectManager.Instance.PlayEffect(target, pEffect.sfxbuff, target.gameObject, follow: false, target.transform.position, Quaternion.identity, Vector3.one, 0, pEffect.duration);
		}
	}

	public void InitSpellTargets()
	{
		ref SpellTargetsFunc reference = ref mSpellTargets[0];
		reference = (SpellTargetsFunc)Delegate.Combine(reference, new SpellTargetsFunc(TargetSelf));
		ref SpellTargetsFunc reference2 = ref mSpellTargets[1];
		reference2 = (SpellTargetsFunc)Delegate.Combine(reference2, new SpellTargetsFunc(TargetSingleEnemy));
		ref SpellTargetsFunc reference3 = ref mSpellTargets[2];
		reference3 = (SpellTargetsFunc)Delegate.Combine(reference3, new SpellTargetsFunc(TargetLineEnemy));
		ref SpellTargetsFunc reference4 = ref mSpellTargets[3];
		reference4 = (SpellTargetsFunc)Delegate.Combine(reference4, new SpellTargetsFunc(TargetAreaEnemy));
		ref SpellTargetsFunc reference5 = ref mSpellTargets[7];
		reference5 = (SpellTargetsFunc)Delegate.Combine(reference5, new SpellTargetsFunc(TargetBackAreaEnemy));
		ref SpellTargetsFunc reference6 = ref mSpellTargets[5];
		reference6 = (SpellTargetsFunc)Delegate.Combine(reference6, new SpellTargetsFunc(TargetTargetRange));
		ref SpellTargetsFunc reference7 = ref mSpellTargets[9];
		reference7 = (SpellTargetsFunc)Delegate.Combine(reference7, new SpellTargetsFunc(TargetBackLineEnemy));
		ref SpellTargetsFunc reference8 = ref mSpellTargets[6];
		reference8 = (SpellTargetsFunc)Delegate.Combine(reference8, new SpellTargetsFunc(TargetForwardRange));
		ref SpellTargetsFunc reference9 = ref mSpellTargets[11];
		reference9 = (SpellTargetsFunc)Delegate.Combine(reference9, new SpellTargetsFunc(TargetPlayerSelf));
		ref SpellTargetsFunc reference10 = ref mSpellTargets[12];
		reference10 = (SpellTargetsFunc)Delegate.Combine(reference10, new SpellTargetsFunc(TargetAreaFriend));
	}

	public Dictionary<int, List<long>> GetTargetLists()
	{
		return m_TargetLists;
	}

	private static void TargetSelf(Spell spell, int index, float effectRange, float effectAngle)
	{
		List<long> mTargets = spell.m_TargetLists[index];
		spell.SafeAddTarget(mTargets, spell.m_pCaster.m_Entity, index);
	}

	private static void TargetPlayerSelf(Spell spell, int index, float effectRange, float effectAngle)
	{
		List<long> mTargets = spell.m_TargetLists[index];
		spell.SafeAddTarget(mTargets, PlayerController.Instance.m_Entity, index);
	}

	private static void TargetSingleEnemy(Spell spell, int index, float effectRange, float effectAngle)
	{
		List<long> mTargets = spell.m_TargetLists[index];
		UnitController unit = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if (unit != null && !unit.m_Entity.IsDead() && spell.m_pCaster.CanAttack(unit))
		{
			spell.SafeAddTarget(mTargets, unit.m_Entity, index);
		}
	}

	private static void TargetAreaFriend(Spell spell, int index, float effectRange, float effectAngle)
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && spell.m_pCaster.IsFriend(unitController) && spell.m_pCaster.IsInRange(unitController, effectRange, spell.m_Anchor, spell.m_AnchorPos))
			{
				List<long> mTargets = spell.m_TargetLists[index];
				Vector3 forward = spell.m_pCaster.transform.forward;
				forward.y = 0f;
				forward.Normalize();
				if (spell.m_pCaster.IsFacingDir(unitController, forward, effectAngle))
				{
					spell.SafeAddTarget(mTargets, unitController.m_Entity, index);
				}
			}
		}
	}

	private static void TargetAreaEnemy(Spell spell, int index, float effectRange, float effectAngle)
	{
		using (s_TargetAreaEnemyMarker.Auto())
		{
			foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
			{
				UnitController unitController = item.Value as UnitController;
				if (unitController != null && unitController.m_Entity != null && !(spell.m_pCaster == null) && !unitController.m_Entity.IsDead() && spell.m_pCaster.CanAttack(unitController) && spell.m_pCaster.IsInRange(unitController, effectRange, spell.m_Anchor, spell.m_AnchorPos))
				{
					List<long> mTargets = spell.m_TargetLists[index];
					Vector3 forward = spell.m_pCaster.transform.forward;
					forward.y = 0f;
					forward.Normalize();
					if (spell.m_pCaster.IsFacingDir(unitController, forward, effectAngle))
					{
						spell.SafeAddTarget(mTargets, unitController.m_Entity, index);
					}
				}
			}
			spell.m_pCaster.CreateSector(effectRange, effectAngle);
		}
	}

	private static void TargetForwardRange(Spell spell, int index, float effectRange, float effectAngle)
	{
		Vector3 vector = spell.m_pCaster.transform.position + spell.m_pCaster.transform.forward * effectAngle;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && spell.m_pCaster.CanAttack(unitController) && !((unitController.transform.position - vector).magnitude > effectRange))
			{
				List<long> mTargets = spell.m_TargetLists[index];
				spell.SafeAddTarget(mTargets, unitController.m_Entity, index);
			}
		}
	}

	private static void TargetBackAreaEnemy(Spell spell, int index, float effectRange, float effectAngle)
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (unitController != null && !unitController.m_Entity.IsDead() && spell.m_pCaster.CanAttack(unitController) && spell.m_pCaster.IsInRange(unitController, effectRange, spell.m_Anchor, spell.m_AnchorPos))
			{
				List<long> mTargets = spell.m_TargetLists[index];
				Vector3 facedir = -spell.m_pCaster.transform.forward;
				facedir.y = 0f;
				facedir.Normalize();
				if (spell.m_pCaster.IsFacingDir(unitController, facedir, effectAngle))
				{
					spell.SafeAddTarget(mTargets, unitController.m_Entity, index);
				}
			}
		}
	}

	private static void TargetTargetRange(Spell spell, int index, float effectRange, float effectAngle)
	{
		UnitController unitController = WorldManager.Instance.GetUnit(spell.m_SpellTarget);
		if (unitController == null && !spell.m_pCaster.SelectTargetBasedOnDistance(TargetManager.TabSearchRange, withRule: false, out unitController))
		{
			return;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (unitController2 != null && !unitController2.m_Entity.IsDead() && spell.m_pCaster.CanAttack(unitController2) && unitController.IsInRange(unitController2, effectRange, spell.m_Anchor, spell.m_AnchorPos))
			{
				List<long> mTargets = spell.m_TargetLists[index];
				Vector3 forward = spell.m_pCaster.transform.forward;
				forward.y = 0f;
				forward.Normalize();
				spell.SafeAddTarget(mTargets, unitController2.m_Entity, index);
			}
		}
	}

	private static void TargetLineEnemy(Spell spell, int index, float effectRange, float effectAngle)
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (!(unitController != null) || unitController.m_Entity.IsDead() || !spell.m_pCaster.CanAttack(unitController) || !spell.m_pCaster.IsInRange(unitController, effectRange, spell.m_Anchor, spell.m_AnchorPos))
			{
				continue;
			}
			List<long> mTargets = spell.m_TargetLists[index];
			Vector3 forward = spell.m_pCaster.transform.forward;
			forward.y = 0f;
			forward.Normalize();
			if (spell.m_pCaster.IsFacingDir(unitController, forward))
			{
				Vector3 p = spell.m_pCaster.transform.position + forward * -100000f;
				Vector3 p2 = spell.m_pCaster.transform.position + forward * 100000f;
				if (Tools.DisPoint2Line(unitController.transform.position, p, p2) <= effectAngle / 2f)
				{
					spell.SafeAddTarget(mTargets, unitController.m_Entity, index);
				}
			}
		}
	}

	private static void TargetBackLineEnemy(Spell spell, int index, float effectRange, float effectAngle)
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (!(npcController != null) || npcController.m_Entity.IsDead() || !spell.m_pCaster.CanAttack(npcController) || spell.m_pCaster.IsInRange(npcController, effectRange, spell.m_Anchor, spell.m_AnchorPos))
			{
				continue;
			}
			List<long> mTargets = spell.m_TargetLists[index];
			Vector3 vector = -spell.m_pCaster.transform.forward;
			vector.y = 0f;
			vector.Normalize();
			if (spell.m_pCaster.IsFacingDir(npcController, vector))
			{
				Vector3 p = spell.m_pCaster.transform.position + vector * -100000f;
				Vector3 p2 = spell.m_pCaster.transform.position + vector * 100000f;
				if (Tools.DisPoint2Line(npcController.transform.position, p, p2) <= effectAngle / 2f)
				{
					spell.SafeAddTarget(mTargets, npcController.m_Entity, index);
				}
			}
		}
	}

	private void SafeAddTarget(List<long> mTargets, NpcEntity entity, int index)
	{
		if (entity != null && (entity.guid == 1 || entity.m_InitComponent) && !m_TargetLists[index].Contains(entity.guid))
		{
			m_TargetLists[index].Add(entity.guid);
		}
	}

	private bool RemoveTarget(List<long> mTargets, int guid, int index)
	{
		foreach (long mTarget in mTargets)
		{
			if (mTarget == guid)
			{
				m_TargetLists[index].Remove(guid);
				return true;
			}
		}
		return false;
	}

	private bool HasTarget(List<long> tgt, int guidID)
	{
		foreach (long item in tgt)
		{
			if (item == guidID)
			{
				return true;
			}
		}
		return false;
	}

	public void PostCastDelay2NextSpell()
	{
		m_pCaster.RemoveSpellSfx();
		if (m_SpellCreatedSfx.Count <= 0)
		{
			return;
		}
		foreach (long item in m_SpellCreatedSfx)
		{
			EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(item);
			if (effectProxy != null)
			{
				if (effectProxy.follow)
				{
					effectProxy.transform.SetParent(null, worldPositionStays: true);
				}
				if (effectProxy.GetComponentInChildren<EffectInstance>() != null)
				{
					EffectManager.Instance.RemoveEffect(item);
				}
			}
		}
		m_SpellCreatedSfx.Clear();
	}
}
