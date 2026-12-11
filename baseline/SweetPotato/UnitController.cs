using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using MagicaCloth2;
using TheVegetationEngine;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;
using XftWeapon;

namespace SweetPotato;

public class UnitController : LocatableController
{
	public PathMoveComponent m_PathMoveComponent;

	public RenderSFXComponent m_RenderSFXComponent;

	public AnimationComponent m_AnimationComponent;

	public AfterImageEffectsComponent m_AfterImageEffectsComponent;

	public MoveComponent m_MoveComponent;

	public bool m_PauseStateUpdate;

	public CharacterController m_CharacterController;

	public Vector3 m_PosOffsetTop = Vector3.zero;

	public Vector3 m_PosOffsetSelf = Vector3.zero;

	public Vector3 m_PosTopOffBottom = Vector3.zero;

	public MoveType m_eMoveType = MoveType.MT_IN_CONTROL;

	public List<Spell> m_CurSpellList = new List<Spell>();

	public Spell m_ChargingSpell;

	public List<SpellAura> m_ApplyedAuras = new List<SpellAura>();

	public List<AuraTriggerSpell> m_auraTriggerSpells = new List<AuraTriggerSpell>();

	public XWeaponTrail m_XWeaponTrail;

	private Dictionary<int, Dictionary<int, int>> m_AttriGainAdditionRand = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, Dictionary<int, int>> m_AttriConsumeReduceRand = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, Dictionary<int, int>> m_ModValue = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, List<KeyValuePair<int, int>>> m_ModAddValue = new Dictionary<int, List<KeyValuePair<int, int>>>();

	private Dictionary<int, List<int>> m_ModAddValue2 = new Dictionary<int, List<int>>();

	public Dictionary<long, string> m_ModSpellCastSfx = new Dictionary<long, string>();

	public bool m_PrepareAttack;

	public bool m_SlopMove;

	public float m_LastBeAttackTime;

	public int[] m_iCounter = new int[8];

	public Vector3 m_EnterCombatPos;

	public bool m_IsInSightCombat;

	public bool m_IsInCombat;

	public int m_ComboCount;

	public long m_MarkedTarget;

	public List<long> m_SilencedSpellList = new List<long>();

	private int m_nFlags;

	public int m_nHurtMultiple;

	public int m_nHurtMitigation;

	public int m_nHurtDeep;

	public long m_nAttackSfx = -1L;

	public AutomatScript m_AutomatFightScript;

	public AutomatScript m_AutomatPatroScript;

	public TipType m_tipType = TipType.WITH_IMAGE;

	public List<Arrow> m_Arrows = new List<Arrow>();

	public List<FlySword> m_FlySwords = new List<FlySword>();

	public List<FlySwordXJDemo> m_FlySwordXJDemos = new List<FlySwordXJDemo>();

	public Dictionary<string, List<long>> m_playEffects = new Dictionary<string, List<long>>();

	public Stack<HpChangeInfo> m_HpChangeInfoStack = new Stack<HpChangeInfo>(10);

	public List<EnemyDamageLimit> m_EnemyDamageLimits = new List<EnemyDamageLimit>();

	public PianXiang m_PianXiang;

	private int m_PianXiangAccum;

	public int m_LastQidun;

	public float m_DunZhenTimeScale = 1f;

	public SpellPrototype m_LastHurtSpellPrototype;

	public SpellEffect m_LastHurtSpellEffect;

	public long[] m_SlotEnemy = new long[8];

	private Coroutine m_WaitResetNumericBuffStacklayerCoroutine;

	public string m_StunAnim;

	public AnimatorEvent m_AnimatorEvent;

	public RootMotionRedirect m_RootMotionRedirect;

	public bool m_IsInWarnCombat;

	public float m_HideNormalizedTime;

	private static readonly ProfilerMarker unitMarker0 = new ProfilerMarker("unitMarker0");

	private static readonly ProfilerMarker unitMarker = new ProfilerMarker("unitMarker");

	private static readonly ProfilerMarker unitMarker1 = new ProfilerMarker("unitMarker1");

	private static readonly ProfilerMarker unitMarker2 = new ProfilerMarker("unitMarker2");

	private static readonly ProfilerMarker unitMarker3 = new ProfilerMarker("unitMarker3");

	private static readonly ProfilerMarker unitMarker4 = new ProfilerMarker("unitMarker4");

	private static readonly ProfilerMarker unitMarker5 = new ProfilerMarker("unitMarker5");

	private static readonly ProfilerMarker unitMarker6 = new ProfilerMarker("unitMarker6");

	private static readonly ProfilerMarker unitMarker7 = new ProfilerMarker("unitMarker7");

	public List<MarkerComponet> m_MarkerComponets = new List<MarkerComponet>();

	private List<Spell> m_DelSpellList = new List<Spell>();

	private List<SpellAura> m_DelSpellAuraList = new List<SpellAura>();

	private static readonly ProfilerMarker ProfUpdateSpell = new ProfilerMarker("UpdateSpell");

	private List<Arrow> m_DelArrows = new List<Arrow>();

	private List<FlySword> m_DelSwords = new List<FlySword>();

	private List<FlySwordXJDemo> m_DelSwordXJDemos = new List<FlySwordXJDemo>();

	private readonly List<Arrow> m_UpdateArrows = new List<Arrow>();

	private readonly List<FlySword> m_UpdateSwords = new List<FlySword>();

	private readonly List<FlySwordXJDemo> m_UpdateSwordXJDemos = new List<FlySwordXJDemo>();

	private static readonly ProfilerMarker ProfUpdateArrow = new ProfilerMarker("UpdateArrow");

	private static readonly ProfilerMarker s_HandleAuraTriggerSpell = new ProfilerMarker("HandleAuraTriggerSpell");

	private Coroutine m_WaitAddComboCoroutine;

	private static readonly ProfilerMarker sGetAttriGainAdditionRand = new ProfilerMarker("GetAttriGainAdditionRand");

	private static readonly ProfilerMarker sGetAttriConsumeReduceRand = new ProfilerMarker("GetAttriConsumeReduceRand");

	public bool m_bMatchTarget;

	public float m_fMatchTargetY = 1f;

	private string m_MatchTargetAnim = "";

	private Vector3 m_MatchTargetPos;

	private UnitController m_MatchTarget;

	private float m_NormalizeTime;

	private float m_NormalizeTimeStart;

	private AvatarTarget m_AvatarTarget;

	public List<long> m_Victim = new List<long>();

	[SerializeField]
	private long m_LastAttackTarget;

	[SerializeField]
	protected long m_AttackTarget;

	[SerializeField]
	protected long m_AttackTargetHide;

	public HashSet<long> m_BeAttackTargets = new HashSet<long>();

	private Coroutine m_CoroutineCharacterTargetMove;

	public bool m_bEffectMove;

	private Coroutine m_CoroutineCharacterControllerMove;

	private Dictionary<Animator, Vector3> animatorOriginPos = new Dictionary<Animator, Vector3>();

	private Dictionary<Animator, Quaternion> animatorOriginRotation = new Dictionary<Animator, Quaternion>();

	public bool m_EnableRootMoveGravity = true;

	public bool m_EnableRootMove = true;

	public float m_RootMoveSpeed;

	public bool m_IsTryPhysicMove;

	private Coroutine m_WaitTryCharacterControllerMove;

	public bool m_bMoveAlongPoint;

	private Coroutine m_MoveAlongWayPointCoroutine;

	private bool isStopBiaoMove;

	public int m_nPatrolIndex;

	public float lastBeingKilledTime;

	private static readonly ProfilerMarker s_OnHPChanged = new ProfilerMarker("OnHPChanged");

	private static readonly ProfilerMarker s_OnHPChanged_DamageCalc = new ProfilerMarker("OnHPChanged.DamageCalc");

	private static readonly ProfilerMarker s_OnHPChanged_PlayHurtAnim = new ProfilerMarker("OnHPChanged.PlayHurtAnim");

	private static readonly ProfilerMarker s_OnHPChanged_UpdateAttacker = new ProfilerMarker("OnHPChanged.UpdateAttacker");

	private static readonly ProfilerMarker s_OnHPChanged_UpdateUI = new ProfilerMarker("OnHPChanged.UpdateUI");

	private static readonly ProfilerMarker s_OnHPChanged_CheckDead = new ProfilerMarker("OnHPChanged.CheckDead");

	private int m_FightFlag;

	private string outlineanim;

	private string outlinesecondAnim;

	private Material m_LoadBaTiMat;

	private static readonly ProfilerMarker s_Win = new ProfilerMarker("OnDead.Win");

	private static readonly ProfilerMarker s_Dead = new ProfilerMarker("OnDead.Dead");

	private static readonly ProfilerMarker s_Dead_PlayerKill = new ProfilerMarker("OnDead.PlayerKill");

	private static readonly ProfilerMarker s_Dead_SetAnimation = new ProfilerMarker("OnDead.SetAnimation");

	private static readonly ProfilerMarker s_Dead_NotifyManagers = new ProfilerMarker("OnDead.NotifyManagers");

	private static readonly ProfilerMarker s_Dead_Finalize = new ProfilerMarker("OnDead.Finalize");

	private static readonly ProfilerMarker s_Dead_Mail = new ProfilerMarker("OnDead.Mail");

	private int m_nBeingComboCount;

	public WuxingType curWuxingType;

	public int curWuxingLay;

	private static readonly ProfilerMarker s_CastSpellDirect = new ProfilerMarker("CastSpellDirect");

	private string[] g_CombatIdleAnims = new string[6] { "combatidle_jian", "combatidle_dao", "combatidle_gun", "combatidle_boji", "combatidle_anqi", "combatidle_yinlv" };

	private string[] g_CombatRunAnims = new string[6] { "combatrun_jian", "combatrun_dao", "combatrun_gun", "combatrun_boji", "combatrun_anqi", "combatrun_yinlv" };

	private string[] g_CombatWalkAnims = new string[6] { "combatwalk_jian", "combatwalk_dao", "combatwalk_gun", "combatwalk_boji", "combatwalk_anqi", "combatwalk_yinlv" };

	private string[] g_RunToCombatRunAnims = new string[6] { "run_to_combatrun_jian", "run_to_combatrun_dao", "run_to_combatrun_gun", "run_to_combatrun_boji", "run_to_combatrun_anqi", "run_to_combatrun_yinlv" };

	private string[] g_IdleToCombatIdleAnims = new string[6] { "idle_to_combatidle_jian", "idle_to_combatidle_dao", "idle_to_combatidle_gun", "idle_to_combatidle_boji", "idle_to_combatidle_anqi", "idle_to_combatidle_yinlv" };

	private string[] g_CombatIdleToIdleAnims = new string[6] { "combat_to_idle_jian", "combat_to_idle_dao", "combat_to_idle_gun", "combat_to_idle_boji", "combat_to_idle_anqi", "combat_to_idle_yinlv" };

	private string[] g_CombatRunToRunAnims = new string[6] { "combatrun_to_run_jian", "combatrun_to_run_dao", "combatrun_to_run_gun", "combatrun_to_run_boji", "combatrun_to_run_anqi", "combatrun_to_run_yinlv" };

	public Dictionary<long, float> m_CoolDownData = new Dictionary<long, float>();

	private List<long> _selectedTargets = new List<long>();

	private long m_TargetSfxHandle = -1L;

	public double m_LastFindEnemyTime;

	private static List<UnitController> targetList = new List<UnitController>();

	public bool m_bHurtRecover;

	private Coroutine m_CoroutineSetHurtRecover;

	private SpellEffect m_DefenseFightBack;

	public bool m_bInPercentSpell;

	public float m_OutOfTrackingRangeTime;

	private Coroutine m_TrailCoroutine;

	public List<XWeaponTrail> m_WeaponTrailList = new List<XWeaponTrail>();

	private long m_nSfxLoop = -1L;

	public long m_nSpellSfx = -1L;

	public long m_nSpellSfx1 = -1L;

	public Vector3 m_FlySwordArchor = Vector3.zero;

	private int[] m_AuraStateStack = new int[30];

	public NpcEntity m_Entity => m_entity as NpcEntity;

	public float DisToPlayer
	{
		get
		{
			if (PlayerController.Instance == null || base.gameObject == null)
			{
				return float.PositiveInfinity;
			}
			Vector3 position = PlayerController.Instance.Position;
			position.y = 0f;
			Vector3 position2 = base.Position;
			position2.y = 0f;
			if (!(PlayerController.Instance == null))
			{
				return Vector3.Distance(position, position2);
			}
			return 3000f;
		}
	}

	public bool IsInSightCombat()
	{
		return m_IsInSightCombat;
	}

	public virtual void SetInSightCombat(bool set, bool enterCombat = true)
	{
		NpcEntity entity = m_Entity;
		if (entity != null && entity.IsChongWu())
		{
			return;
		}
		if (set && enterCombat && set != m_IsInCombat)
		{
			m_IsInCombat = set;
		}
		if (set && WorldManager.Instance.IsPlayer(base.guid))
		{
			RoleInteract.Instance?.DisableInteract();
		}
		if (set == m_IsInSightCombat)
		{
			return;
		}
		m_IsInSightCombat = set;
		if (m_IsInSightCombat)
		{
			if (enterCombat)
			{
				m_IsInCombat = set;
			}
			m_EnterCombatPos = base.transform.position;
			if (m_WaitResetNumericBuffStacklayerCoroutine != null)
			{
				StopCoroutine(m_WaitResetNumericBuffStacklayerCoroutine);
				m_WaitResetNumericBuffStacklayerCoroutine = null;
			}
		}
		else
		{
			m_IsInCombat = set;
			if (base.gameObject.activeSelf)
			{
				if (m_ApplyedAuras.Count > 0)
				{
					m_WaitResetNumericBuffStacklayerCoroutine = StartCoroutine(WaitResetNumericBuffStacklayer());
				}
			}
			else if (m_ApplyedAuras.Count > 0)
			{
				foreach (SpellAura applyedAura in m_ApplyedAuras)
				{
					if (applyedAura.m_SpellEffect.hasAttribute(2u))
					{
						applyedAura.ResetStackCount();
					}
				}
			}
		}
		UpdateMeshShow();
		if (!WorldManager.Instance.IsPlayer(base.guid) && m_IsInSightCombat && !WorldManager.Instance.mbPlayMusicByJuQing && !WorldManager.Instance.mbPlayFightMusic)
		{
			if (Tools.HasAttribute(m_Entity.NpcGender(), 16) || Tools.HasAttribute(m_Entity.NpcGender(), 64))
			{
				WorldManager.Instance.mbPlayFightMusic = true;
				if (Tools.IsStrAvailable(m_Entity.m_NpcFight.fightMusic))
				{
					AudioController.PlayMusic(m_Entity.m_NpcFight.fightMusic);
				}
				else
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("杀手或者精英怪guid:{0}，没有配置战斗音乐", m_Entity.guid);
					}
					AudioController.PlayMusic("shashou_theme");
				}
			}
			else
			{
				WorldManager.Instance.mbPlayFightMusic = true;
				AudioController.PlayMusic("shashou_theme");
			}
		}
		if (!set && TeamManager.Instance.IsPlayerMailTempTeam(base.guid))
		{
			TeamManager.Instance.RemovePlayerMailTempTeam(base.guid);
		}
	}

	private IEnumerator WaitResetNumericBuffStacklayer()
	{
		yield return new WaitForSeconds(10f);
		if (m_ApplyedAuras.Count <= 0)
		{
			yield break;
		}
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.hasAttribute(2u))
			{
				applyedAura.ResetStackCount();
			}
		}
	}

	public void SetPianXiang(PIANXIANG_STATE pianxiang)
	{
		if (m_PianXiang == null || pianxiang != (PIANXIANG_STATE)m_PianXiang.id)
		{
			m_PianXiang = PianXiang.GetPianXiang((int)pianxiang);
			if (m_PianXiang != null)
			{
				CastEffect(m_PianXiang.infoBuff, null, 0L);
				m_PianXiangAccum = 0;
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("pianxiang error id:", pianxiang);
			}
		}
	}

	public void AddPianXiangAccume(int pvalue)
	{
		if (m_PianXiang == null || m_Entity.m_AttriManager.GetAttriResult((AttriType)m_PianXiang.attriType) <= m_PianXiang.attriThreshold)
		{
			return;
		}
		m_PianXiangAccum += pvalue;
		if (m_PianXiangAccum <= 0)
		{
			m_PianXiangAccum = 0;
		}
		if (m_PianXiang.interval > 0 && m_PianXiangAccum > m_PianXiang.interval)
		{
			m_PianXiangAccum %= m_PianXiang.interval;
			Spell spell = CastSpellDirect(m_PianXiang.spell, 0L, doEffect: true);
			if (spell != null)
			{
				spell.m_InitStackCount = m_PianXiangAccum / m_PianXiang.interval;
			}
		}
	}

	public PIANXIANG_STATE GetCurGongTiPianXiang()
	{
		PIANXIANG_STATE result = PIANXIANG_STATE.PV_NULL;
		List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, m_Entity.m_SpellManager.curTaoluType);
		if (equipSpell.Count > 0)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(equipSpell[0]);
			if (spellProtype != null)
			{
				result = (PIANXIANG_STATE)spellProtype.pianxiang;
			}
		}
		return result;
	}

	public int GetXiangKe(PIANXIANG_STATE pianxiangstate)
	{
		int id = (int)(pianxiangstate + 1) % 5;
		PianXiang pianXiang = PianXiang.GetPianXiang((int)pianxiangstate);
		PianXiang pianXiang2 = PianXiang.GetPianXiang(id);
		return m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang.attriType) - m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang2.attriType);
	}

	public int GetXiangDi(PIANXIANG_STATE pianxiangstate)
	{
		int id = (int)(pianxiangstate + 4) % 5;
		PianXiang pianXiang = PianXiang.GetPianXiang((int)pianxiangstate);
		PianXiang pianXiang2 = PianXiang.GetPianXiang(id);
		return m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang.attriType) - m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang2.attriType);
	}

	public int GetXiangHe(PIANXIANG_STATE pianxiangstate)
	{
		if (pianxiangstate == PIANXIANG_STATE.PV_NULL)
		{
			return 0;
		}
		PIANXIANG_STATE id = (PIANXIANG_STATE)((int)(pianxiangstate + 1) % 5);
		int id2 = (int)(pianxiangstate + 4) % 5;
		PianXiang pianXiang = PianXiang.GetPianXiang((int)pianxiangstate);
		PianXiang pianXiang2 = PianXiang.GetPianXiang((int)id);
		PianXiang pianXiang3 = PianXiang.GetPianXiang(id2);
		return m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang.attriType) - m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang2.attriType) - m_Entity.m_AttriManager.GetAttriResult((AttriType)pianXiang3.attriType);
	}

	public bool IsInWarnCombat()
	{
		return m_IsInWarnCombat;
	}

	public virtual void SetInWarnCombat(bool set)
	{
		if (set != m_IsInWarnCombat)
		{
			m_IsInWarnCombat = set;
		}
	}

	public override void Init(UnitEntity entity)
	{
		base.Init(entity);
		m_MoveComponent = new MoveComponent(this);
		m_PathMoveComponent = new PathMoveComponent(this);
		m_RenderSFXComponent = Tools.ExtAddComp<RenderSFXComponent>(base.gameObject);
		m_AnimationComponent = Tools.ExtAddComp<AnimationComponent>(base.gameObject);
		m_AnimationComponent.m_UnitController = this;
		SetDirectionY(entity.saveAngleY);
		for (int i = 0; i < m_SlotEnemy.Length; i++)
		{
			m_SlotEnemy[i] = 0L;
		}
		if (!(entity is NpcEntity { m_JingJieGraphMgr: not null } npcEntity))
		{
			return;
		}
		foreach (KeyValuePair<int, NodeBuffInfo> item in npcEntity.m_JingJieGraphMgr.GetAllNodeBuff())
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item.Value.spellPrototypeId);
			if (spellProtype != null)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(item.Value.spellEffectId);
				if (infoById != null)
				{
					SpellAura spellAura = new SpellAura(npcEntity.guid, npcEntity.guid, spellProtype, infoById, infoById.duration, infoById.amplitude);
					int mod = new Spell().CalBuffDamage(infoById, this, this);
					spellAura.SetMod(mod);
					AddSpellAura(spellAura);
				}
			}
		}
	}

	public int GetSlot(long npcid)
	{
		for (int i = 0; i < m_SlotEnemy.Length; i++)
		{
			if (m_SlotEnemy[i] == npcid)
			{
				return i;
			}
		}
		for (int j = 0; j < m_SlotEnemy.Length; j++)
		{
			if (m_SlotEnemy[j] == 0L)
			{
				m_SlotEnemy[j] = npcid;
				return j;
			}
		}
		return 0;
	}

	public void ResetSlot()
	{
		Array.Clear(m_SlotEnemy, 0, m_SlotEnemy.Length);
	}

	protected override void Awake()
	{
		base.Awake();
		layerBaseLayer = LayerManager.layerCharactor;
	}

	public virtual void InitCharacterController()
	{
		m_CharacterController = Tools.ExtAddComp<CharacterController>(base.gameObject);
		m_CharacterController.slopeLimit = 60f;
		m_CharacterController.stepOffset = 0.25f;
		m_CharacterController.skinWidth = 0.03f;
		m_CharacterController.minMoveDistance = 0f;
		m_CharacterController.center = new Vector3(0f, 0.53f, 0f);
		m_CharacterController.radius = 0.25f;
		m_CharacterController.height = 1f;
	}

	public override bool UpdateMeshShow()
	{
		bool num = base.UpdateMeshShow();
		if (num)
		{
			m_AnimationComponent.PlayAnim(m_AnimationComponent.m_curAnimString, 0f, 0.99f, m_AnimationComponent.m_curAnimSpeed);
		}
		return num;
	}

	public override void ManagedUpdate()
	{
		using (unitMarker0.Auto())
		{
			UpdateInternalCount();
		}
		if (m_UpdateInternalCount == 0)
		{
			using (unitMarker.Auto())
			{
				base.ManagedUpdate();
				m_PathMoveComponent.Update();
			}
			using (unitMarker6.Auto())
			{
				m_AnimationComponent.ManagedUpdate();
			}
		}
		if ((m_MoveComponent != null && m_UpdateInternalCount == 0) || m_MoveComponent.ispathfinding)
		{
			using (unitMarker1.Auto())
			{
				m_MoveComponent.Update();
			}
		}
		if (m_UpdateInternalCount == 0 || m_IsInCombat)
		{
			using (unitMarker3.Auto())
			{
				UpdateMatchTarget();
			}
			using (unitMarker4.Auto())
			{
				UpdateSpell();
			}
			using (unitMarker5.Auto())
			{
				UpdateArrow();
			}
			using (unitMarker7.Auto())
			{
				m_AfterImageEffectsComponent?.ManagedUpdate();
			}
			if (m_UnitHead != null && m_UnitHead.IsShowOutOfCombatIcon)
			{
				m_UnitHead.UpdateOutOfCombatIcon();
			}
		}
	}

	public void RemoveMarker(MarkerComponet markerComponet)
	{
		EffectManager.Instance.RemoveEffect(markerComponet.sfxHandle);
		m_MarkerComponets.Remove(markerComponet);
		UnityEngine.Object.Destroy(markerComponet.gameObject);
	}

	public void CreatePreMarker(Vector3 position, SpellEffect spellEffect)
	{
		if (spellEffect.miscValue3 == 0)
		{
			CreateMarker(position, spellEffect);
		}
		else
		{
			StartCoroutine(EWaitCreatePreMarker(position, spellEffect));
		}
	}

	public IEnumerator EWaitCreatePreMarker(Vector3 position, SpellEffect spellEffect)
	{
		long sfxWarnHandle = PlayChargeHint(spellEffect.miscValue2);
		yield return new WaitForSeconds((float)spellEffect.miscValue3 / 1000f);
		EffectManager.Instance.RemoveEffect(sfxWarnHandle);
		CreateMarker(position, spellEffect);
	}

	public void CreateMarker(Vector3 position, SpellEffect spellEffect)
	{
		GameObject gameObject = new GameObject("marker");
		gameObject.transform.position = position;
		gameObject.transform.rotation = base.transform.rotation;
		MarkerComponet markerComponet = gameObject.AddComponent<MarkerComponet>();
		markerComponet.parent = this;
		markerComponet.spellEffect = spellEffect;
		markerComponet.sfxHandle = EffectManager.Instance.PlayEffect(markerComponet, spellEffect.sfxbuff, gameObject, follow: false, position, base.transform.rotation, Vector3.one);
		SphereCollider sphereCollider = (markerComponet.m_SphereCollider = gameObject.AddComponent<SphereCollider>());
		if (spellEffect.calType2 == 0)
		{
			sphereCollider.radius = spellEffect.calType3;
		}
		else if (spellEffect.calType2 == 1)
		{
			int attriResult = m_Entity.m_AttriManager.GetAttriResult((AttriType)spellEffect.waiDamage);
			if (attriResult >= 100)
			{
				sphereCollider.radius = Mathf.Max(0f, (0.03f * (float)attriResult - 2f) * (float)spellEffect.calType3);
			}
			else
			{
				sphereCollider.radius = spellEffect.calType3;
			}
		}
		else if (spellEffect.calType2 == 2)
		{
			int attriResult2 = m_Entity.m_AttriManager.GetAttriResult((AttriType)spellEffect.waiDamage);
			if (attriResult2 >= 100)
			{
				sphereCollider.radius = (0.013f * (float)attriResult2 - 0.9f) * (float)spellEffect.calType3 * 2.5f;
			}
			else
			{
				sphereCollider.radius = (float)spellEffect.calType3 * 2.5f;
			}
		}
		sphereCollider.isTrigger = true;
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.useGravity = false;
		rigidbody.isKinematic = true;
		m_MarkerComponets.Add(markerComponet);
		Tools.SetLayer(gameObject, LayerManager.layerSFX);
	}

	public void AddCurSpell(Spell spell)
	{
		m_CurSpellList.Add(spell);
	}

	public virtual void CancelCurSpell()
	{
		CommonTipView.Instance.CloseExhibitionSpellTip();
		EffectManager.Instance.RemoveEffect(m_nAttackSfx);
		if (m_ChargingSpell != null)
		{
			m_ChargingSpell.EndCharge(suc: false);
		}
		foreach (Spell curSpell in m_CurSpellList)
		{
			curSpell.EndCast(suc: false);
		}
		m_CurSpellList.Clear();
	}

	public bool PostCastDelay()
	{
		if (m_CurSpellList.Count == 0)
		{
			return true;
		}
		return m_CurSpellList[0].postCastDelay;
	}

	public void PostCastDelay2NextSpell(bool byLianzhao = false)
	{
		if (m_ChargingSpell != null)
		{
			m_ChargingSpell.PostCastDelay2NextSpell();
		}
		if (byLianzhao)
		{
			return;
		}
		foreach (Spell curSpell in m_CurSpellList)
		{
			curSpell.PostCastDelay2NextSpell();
		}
	}

	private void UpdateSpell()
	{
		using (ProfUpdateSpell.Auto())
		{
			if (WorldManager.Instance.m_IsFreezeTime || m_Entity.m_bDead)
			{
				return;
			}
			if (m_ChargingSpell != null)
			{
				m_ChargingSpell.ManagedUpdate();
			}
			if (m_CurSpellList.Count > 0)
			{
				for (int i = 0; i < m_CurSpellList.Count; i++)
				{
					Spell spell = m_CurSpellList[i];
					if (spell.ManagedUpdate())
					{
						m_DelSpellList.Add(spell);
					}
				}
			}
			if (m_DelSpellList.Count > 0)
			{
				foreach (Spell delSpell in m_DelSpellList)
				{
					m_CurSpellList.Remove(delSpell);
				}
				m_DelSpellList.Clear();
			}
			if (m_ApplyedAuras.Count > 0)
			{
				m_DelSpellAuraList.Clear();
				for (int num = m_ApplyedAuras.Count - 1; num >= 0; num--)
				{
					if (num < m_ApplyedAuras.Count)
					{
						SpellAura spellAura = m_ApplyedAuras[num];
						if (spellAura != null && spellAura.ManagedUpdate())
						{
							m_DelSpellAuraList.Add(spellAura);
						}
					}
				}
				foreach (SpellAura delSpellAura in m_DelSpellAuraList)
				{
					m_ApplyedAuras.Remove(delSpellAura);
				}
				if (m_DelSpellAuraList.Count > 0)
				{
					MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
				}
			}
			if (m_auraTriggerSpells.Count <= 0)
			{
				return;
			}
			for (int num2 = m_auraTriggerSpells.Count; num2 >= 0; num2--)
			{
				if (num2 < m_auraTriggerSpells.Count)
				{
					m_auraTriggerSpells[num2].ManagedUpdate();
				}
			}
		}
	}

	private void UpdateArrow()
	{
		using (ProfUpdateArrow.Auto())
		{
			if (m_Arrows.Count > 0)
			{
				m_DelArrows.Clear();
				m_UpdateArrows.Clear();
				m_UpdateArrows.AddRange(m_Arrows);
				foreach (Arrow updateArrow in m_UpdateArrows)
				{
					if (m_Arrows.Contains(updateArrow) && updateArrow.ManagedUpdate())
					{
						m_DelArrows.Add(updateArrow);
					}
				}
				foreach (Arrow delArrow in m_DelArrows)
				{
					m_Arrows.Remove(delArrow);
				}
			}
			if (m_FlySwords.Count > 0)
			{
				m_DelSwords.Clear();
				m_UpdateSwords.Clear();
				m_UpdateSwords.AddRange(m_FlySwords);
				foreach (FlySword updateSword in m_UpdateSwords)
				{
					if (m_FlySwords.Contains(updateSword) && updateSword.ManagedUpdate())
					{
						m_DelSwords.Add(updateSword);
					}
				}
				foreach (FlySword delSword in m_DelSwords)
				{
					m_FlySwords.Remove(delSword);
				}
			}
			if (m_FlySwordXJDemos.Count <= 0)
			{
				return;
			}
			m_DelSwordXJDemos.Clear();
			m_UpdateSwordXJDemos.Clear();
			m_UpdateSwordXJDemos.AddRange(m_FlySwordXJDemos);
			foreach (FlySwordXJDemo updateSwordXJDemo in m_UpdateSwordXJDemos)
			{
				if (m_FlySwordXJDemos.Contains(updateSwordXJDemo) && updateSwordXJDemo.ManagedUpdate())
				{
					m_DelSwordXJDemos.Add(updateSwordXJDemo);
				}
			}
			foreach (FlySwordXJDemo delSwordXJDemo in m_DelSwordXJDemos)
			{
				m_FlySwordXJDemos.Remove(delSwordXJDemo);
			}
		}
	}

	public void DoTriggerSpellForce(List<int> ids)
	{
		foreach (AuraTriggerSpell auraTriggerSpell in m_auraTriggerSpells)
		{
			if (ids.Contains(auraTriggerSpell.m_pAuraSpellEffect.id))
			{
				auraTriggerSpell.DoTriggerSpellForce();
			}
		}
	}

	public void HandleAuraTriggerSpell(SpellPrototype pCastingSpell, UnitController pEnemy, long triggerAuraTypeFlag, long param0 = -1L)
	{
		using (s_HandleAuraTriggerSpell.Auto())
		{
			for (int num = m_auraTriggerSpells.Count - 1; num >= 0; num--)
			{
				if (m_auraTriggerSpells.Count > num)
				{
					m_auraTriggerSpells[num].DoTriggerSpell(pEnemy, pCastingSpell, triggerAuraTypeFlag, param0);
				}
			}
		}
	}

	public void AddComboCount()
	{
		if (m_WaitAddComboCoroutine != null)
		{
			StopCoroutine(m_WaitAddComboCoroutine);
			m_WaitAddComboCoroutine = null;
		}
		m_WaitAddComboCoroutine = StartCoroutine(WaitAddComboCount());
	}

	private IEnumerator WaitAddComboCount()
	{
		m_ComboCount++;
		yield return new WaitForSeconds(2f);
		m_ComboCount = 0;
	}

	public XWeaponTrail PlayTrail(string prefabstr, string startPoint, string endPoint)
	{
		Transform transform = Tools.FindChildRecursive(base.transform, startPoint);
		Transform transform2 = Tools.FindChildRecursive(base.transform, endPoint);
		if (transform == null || transform2 == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("PlayTrail point not found:" + startPoint + ":" + endPoint);
			}
			return null;
		}
		GameObject obj = UnityEngine.Object.Instantiate((UnityEngine.Object)ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Trail/" + prefabstr + ".prefab")) as GameObject;
		obj.name = "Trail" + m_Entity.guid;
		XWeaponTrail component = obj.GetComponent<XWeaponTrail>();
		component.PointStart = transform;
		component.PointEnd = transform2;
		component.UseWithSRP = true;
		component.gameObject.SetActive(value: true);
		return component;
	}

	public void StopTrail(XWeaponTrail xWeaponTrail)
	{
		if (xWeaponTrail != null && xWeaponTrail.gameObject != null)
		{
			m_WeaponTrailList.Remove(xWeaponTrail);
			UnityEngine.Object.DestroyImmediate(xWeaponTrail.gameObject);
		}
	}

	protected override void OnDestroy()
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			applyedAura.RemoveSelf();
		}
		m_ApplyedAuras.Clear();
		foreach (XWeaponTrail weaponTrail in m_WeaponTrailList)
		{
			if (!(weaponTrail == null) && !(weaponTrail.gameObject == null))
			{
				UnityEngine.Object.DestroyImmediate(weaponTrail.gameObject);
			}
		}
		m_WeaponTrailList.Clear();
		if (m_AutomatFightScript != null)
		{
			m_AutomatFightScript.OnDestroy();
			m_AutomatFightScript = null;
		}
		if (m_AutomatPatroScript != null)
		{
			m_AutomatPatroScript.OnDestroy();
			m_AutomatPatroScript = null;
		}
		if (m_ChargingSpell != null)
		{
			m_ChargingSpell.m_pCaster = null;
			m_ChargingSpell.HideSfx();
		}
		foreach (Spell curSpell in m_CurSpellList)
		{
			curSpell.m_pCaster = null;
			curSpell.HideSfx();
		}
		m_CurSpellList.Clear();
		m_AnimationComponent = null;
		base.OnDestroy();
	}

	public bool GetModifiedValue(SpellPrototype spellPrototype, int type, ref long value)
	{
		if (m_ModValue.ContainsKey(spellPrototype.spellGroupType) && m_ModValue[spellPrototype.spellGroupType].ContainsKey(type))
		{
			value += m_ModValue[spellPrototype.spellGroupType][type];
			return true;
		}
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType == 38 && (applyedAura.m_SpellEffect.affectedGroup == 0 || applyedAura.m_SpellEffect.affectedGroup == spellPrototype.spellGroupType) && (applyedAura.m_SpellEffect.affectedPianXiang == 0 || applyedAura.m_SpellEffect.affectedPianXiang == spellPrototype.pianxiang) && (applyedAura.m_SpellEffect.affectedTaolu == 0 || applyedAura.m_SpellEffect.affectedTaolu == (int)m_Entity.m_SpellManager.curTaoluType))
			{
				value += applyedAura.m_nDmgBonus;
			}
		}
		return false;
	}

	public List<KeyValuePair<int, int>> GetModifiedValueAdd(int group)
	{
		if (m_ModAddValue.ContainsKey(group))
		{
			return m_ModAddValue[group];
		}
		return null;
	}

	public List<int> GetModifiedValueAdd2(int group)
	{
		if (m_ModAddValue2.ContainsKey(group))
		{
			return m_ModAddValue2[group];
		}
		return null;
	}

	public void SetModifyValue(int group, int type, int value)
	{
		if (!m_ModValue.ContainsKey(group))
		{
			m_ModValue[group] = new Dictionary<int, int>();
			m_ModValue[group].Add(type, value);
		}
		else if (m_ModValue[group].ContainsKey(type))
		{
			m_ModValue[group][type] += value;
		}
		else
		{
			m_ModValue[group].Add(type, value);
		}
	}

	public void SetModifyValueAdd(int group, int value, int value1)
	{
		KeyValuePair<int, int> item = new KeyValuePair<int, int>(value, value1);
		if (!m_ModAddValue.ContainsKey(group))
		{
			m_ModAddValue[group] = new List<KeyValuePair<int, int>>();
			m_ModAddValue[group].Add(item);
		}
		else
		{
			m_ModAddValue[group].Add(item);
		}
	}

	public void SetModifyValueRemove(int group, int value, int value1)
	{
		KeyValuePair<int, int> item = new KeyValuePair<int, int>(value, value1);
		if (m_ModAddValue.ContainsKey(group))
		{
			m_ModAddValue[group].Remove(item);
		}
	}

	public void GetAttriGainAdditionRand(int atttype, ref int value)
	{
		using (sGetAttriGainAdditionRand.Auto())
		{
			if (m_AttriGainAdditionRand.TryGetValue(atttype, out var value2))
			{
				foreach (KeyValuePair<int, int> item in value2)
				{
					if (Tools.RandomInt(0, 100) < item.Key)
					{
						value += item.Value;
					}
				}
			}
			if (!m_AttriGainAdditionRand.TryGetValue(atttype + 1000, out var value3))
			{
				return;
			}
			foreach (KeyValuePair<int, int> item2 in value3)
			{
				if (Tools.RandomInt(0, 100) < item2.Key)
				{
					value = value * (100 + Mathf.Max(item2.Value, -100)) / 100;
				}
			}
		}
	}

	public void SetAttriGainAdditionRand(int attid, int attvalue, int rand)
	{
		if (!m_AttriGainAdditionRand.ContainsKey(attid))
		{
			m_AttriGainAdditionRand[attid] = new Dictionary<int, int>();
		}
		if (!m_AttriGainAdditionRand[attid].ContainsKey(rand))
		{
			m_AttriGainAdditionRand[attid].Add(rand, attvalue);
		}
		else
		{
			m_AttriGainAdditionRand[attid][rand] += attvalue;
		}
	}

	public void GetAttriConsumeReduceRand(int atttype, ref int value)
	{
		using (sGetAttriConsumeReduceRand.Auto())
		{
			if (m_AttriConsumeReduceRand.TryGetValue(atttype, out var value2))
			{
				foreach (KeyValuePair<int, int> item in value2)
				{
					if (Tools.RandomInt(0, 100) < item.Key)
					{
						value += item.Value;
					}
				}
			}
			if (value > 0)
			{
				value = 0;
			}
			if (!m_AttriConsumeReduceRand.TryGetValue(atttype + 1000, out var value3))
			{
				return;
			}
			foreach (KeyValuePair<int, int> item2 in value3)
			{
				if (Tools.RandomInt(0, 100) < item2.Key)
				{
					value = value * (100 - item2.Value) / 100;
					if (item2.Value >= 100)
					{
						value = 0;
					}
				}
			}
		}
	}

	public void SetAttriConsumeReduceRand(int attid, int attvalue, int rand)
	{
		if (!m_AttriConsumeReduceRand.ContainsKey(attid))
		{
			m_AttriConsumeReduceRand[attid] = new Dictionary<int, int>();
		}
		if (!m_AttriConsumeReduceRand[attid].ContainsKey(rand))
		{
			m_AttriConsumeReduceRand[attid].Add(rand, attvalue);
		}
		else
		{
			m_AttriConsumeReduceRand[attid][rand] += attvalue;
		}
	}

	public void SetModifyValueAdd2(int group, int value)
	{
		if (!m_ModAddValue2.ContainsKey(group))
		{
			m_ModAddValue2[group] = new List<int>();
			m_ModAddValue2[group].Add(value);
		}
		else
		{
			m_ModAddValue2[group].Add(value);
		}
	}

	public void SetModifyValueRemove2(int group, int value)
	{
		if (m_ModAddValue2.ContainsKey(group))
		{
			m_ModAddValue2[group].Remove(value);
		}
	}

	public void AddAuraTriggerSpell(int spellEffectId, SpellPrototype pAuraSpell, long casterGuid, UnitController pOwner, SpellAura spellAura)
	{
		SpellEffect infoById = SpellEffect.GetInfoById(spellEffectId);
		if (infoById != null)
		{
			AuraTriggerSpell auraTriggerSpell = new AuraTriggerSpell();
			auraTriggerSpell.m_pAuraSpellProto = pAuraSpell;
			auraTriggerSpell.m_pAuraSpellEffect = infoById;
			auraTriggerSpell.m_pOwner = pOwner;
			auraTriggerSpell.m_casterGUID = casterGuid;
			auraTriggerSpell.m_pAura = spellAura;
			auraTriggerSpell.Init();
			m_auraTriggerSpells.Add(auraTriggerSpell);
		}
	}

	public void RemoveAuraTriggerSpell(int spellEffectId, long guid, SpellAura spellAura)
	{
		List<AuraTriggerSpell> list = new List<AuraTriggerSpell>();
		foreach (AuraTriggerSpell auraTriggerSpell in m_auraTriggerSpells)
		{
			if (auraTriggerSpell.m_pAuraSpellEffect.id == spellEffectId && (auraTriggerSpell.m_casterGUID == guid || auraTriggerSpell.m_casterGUID == 0L) && auraTriggerSpell.m_pAura == spellAura)
			{
				list.Add(auraTriggerSpell);
			}
		}
		foreach (AuraTriggerSpell item in list)
		{
			m_auraTriggerSpells.Remove(item);
		}
	}

	public bool IsImmuneEffect(SpellEffect pEffect)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType != 12)
			{
				continue;
			}
			if (applyedAura.m_SpellEffect.baseValue == 4)
			{
				if (UnityEngine.Random.Range(0, 10000) < applyedAura.m_SpellEffect.miscValue)
				{
					return true;
				}
				return false;
			}
			if (applyedAura.m_SpellEffect.baseValue != 5)
			{
				continue;
			}
			if (applyedAura.m_SpellEffect.baseValue2 == 0)
			{
				applyedAura.SubStackCount();
				if (applyedAura.m_nStackCount == 0)
				{
					RemoveSpellAura(applyedAura);
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue2 == 1)
			{
				if (pEffect.effectType == 0 && pEffect.effectSubType == applyedAura.m_SpellEffect.miscValue)
				{
					applyedAura.SubStackCount();
					if (applyedAura.m_nStackCount == 0)
					{
						RemoveSpellAura(applyedAura);
					}
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue2 == 2)
			{
				if (pEffect.effectType == 1 && pEffect.effectSubType == applyedAura.m_SpellEffect.miscValue)
				{
					applyedAura.SubStackCount();
					if (applyedAura.m_nStackCount == 0)
					{
						RemoveSpellAura(applyedAura);
					}
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue2 == 3 && pEffect.id == applyedAura.m_SpellEffect.miscValue)
			{
				applyedAura.SubStackCount();
				if (applyedAura.m_nStackCount == 0)
				{
					RemoveSpellAura(applyedAura);
				}
			}
			return true;
		}
		return false;
	}

	public bool IsImmuneAura(SpellEffect spelleffect)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType != 12)
			{
				continue;
			}
			if (applyedAura.m_SpellEffect.baseValue == 0)
			{
				if (applyedAura.m_SpellEffect.miscValue == spelleffect.effectSubType)
				{
					return true;
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue == 1)
			{
				if (applyedAura.m_SpellEffect.miscValue == spelleffect.id)
				{
					return true;
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue == 2)
			{
				if (applyedAura.m_ParamList.Contains(spelleffect.effectSubType))
				{
					return true;
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue == 3)
			{
				if (applyedAura.m_ParamList.Contains(spelleffect.id))
				{
					return true;
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue == 6)
			{
				if (spelleffect.buffType == 1)
				{
					return true;
				}
			}
			else if (applyedAura.m_SpellEffect.baseValue == 7 && spelleffect.buffType == 2)
			{
				return true;
			}
		}
		return false;
	}

	public bool AddSpellAura(SpellAura spellAura)
	{
		if (spellAura.m_SpellEffect.overlapType == 2)
		{
			m_ApplyedAuras.Add(spellAura);
			spellAura.ApplyModifiers(enable: true);
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
		else if (spellAura.m_SpellEffect.overlapType == 1)
		{
			bool flag = false;
			foreach (SpellAura applyedAura in m_ApplyedAuras)
			{
				if (applyedAura.m_SpellEffect.overlapType != 1 || applyedAura.m_SpellEffect.overlapTypeGroup != spellAura.m_SpellEffect.overlapTypeGroup)
				{
					continue;
				}
				if (applyedAura.m_SpellEffect.effectSubType == 1)
				{
					applyedAura.AddStackCount();
					applyedAura.RefreshTime();
					if (spellAura.m_nDmgBonus > applyedAura.m_nDmgBonus)
					{
						applyedAura.SetMod(spellAura.m_nDmgBonus);
					}
					applyedAura.SpellAuraPeriodicDmgRefresh();
					flag = true;
					break;
				}
				SpellAura.mSpellAuraFunc[applyedAura.m_SpellEffect.effectSubType](apply: false, applyedAura);
				applyedAura.AddStackCount();
				applyedAura.RefreshTime();
				if (spellAura.m_nDmgBonus > applyedAura.m_nDmgBonus)
				{
					applyedAura.SetMod(spellAura.m_nDmgBonus);
				}
				SpellAura.mSpellAuraFunc[applyedAura.m_SpellEffect.effectSubType](apply: true, applyedAura);
				flag = true;
				break;
			}
			if (!flag)
			{
				m_ApplyedAuras.Add(spellAura);
				spellAura.ApplyModifiers(enable: true);
				MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
			}
		}
		else if (spellAura.m_SpellEffect.overlapType == 5)
		{
			bool flag2 = false;
			foreach (SpellAura applyedAura2 in m_ApplyedAuras)
			{
				if (applyedAura2.m_SpellEffect.overlapType == 5 && applyedAura2.m_SpellEffect.overlapTypeGroup == spellAura.m_SpellEffect.overlapTypeGroup)
				{
					bool flag3 = applyedAura2.AddStackCount();
					applyedAura2.RefreshTime();
					if (!flag3)
					{
						applyedAura2.ResetStackCount();
					}
					if (!flag3)
					{
						CastSpellDirect(spellAura.m_SpellEffect.miscValue3, base.guid, doEffect: true);
					}
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				m_ApplyedAuras.Add(spellAura);
				spellAura.ApplyModifiers(enable: true);
				MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
			}
		}
		else if (spellAura.m_SpellEffect.overlapType == 3)
		{
			bool flag4 = false;
			foreach (SpellAura applyedAura3 in m_ApplyedAuras)
			{
				if (applyedAura3.m_SpellEffect.overlapType == 3 && applyedAura3.m_SpellEffect.overlapTypeGroup == spellAura.m_SpellEffect.overlapTypeGroup)
				{
					SpellAura.mSpellAuraFunc[applyedAura3.m_SpellEffect.effectSubType](apply: false, applyedAura3);
					applyedAura3.RefreshTime();
					if (applyedAura3.AddStackCount())
					{
						applyedAura3.AddMod(spellAura.m_nDmgBonus);
					}
					SpellAura.mSpellAuraFunc[applyedAura3.m_SpellEffect.effectSubType](apply: true, applyedAura3);
					flag4 = true;
					break;
				}
			}
			if (!flag4)
			{
				m_ApplyedAuras.Add(spellAura);
				spellAura.ApplyModifiers(enable: true);
				MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
			}
		}
		else if (spellAura.m_SpellEffect.overlapType == 4)
		{
			List<SpellAura> list = new List<SpellAura>();
			foreach (SpellAura applyedAura4 in m_ApplyedAuras)
			{
				if (applyedAura4.m_SpellEffect.overlapType == 4 && applyedAura4.m_SpellEffect.overlapTypeGroup == spellAura.m_SpellEffect.overlapTypeGroup)
				{
					list.Add(applyedAura4);
				}
			}
			if (list.Count < spellAura.m_SpellEffect.calType3)
			{
				m_ApplyedAuras.Add(spellAura);
				spellAura.ApplyModifiers(enable: true);
				MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
			}
			else
			{
				foreach (SpellAura item in list)
				{
					item.RemoveSelf();
					m_ApplyedAuras.Remove(item);
				}
				CastSpellDirect(spellAura.m_SpellEffect.miscValue3, base.guid, doEffect: true);
			}
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
		else if (spellAura.m_SpellEffect.overlapType == 0)
		{
			foreach (SpellAura applyedAura5 in m_ApplyedAuras)
			{
				if (applyedAura5.m_SpellEffect.overlapType == 0 && applyedAura5.m_SpellEffect.overlapTypeGroup == spellAura.m_SpellEffect.overlapTypeGroup)
				{
					applyedAura5.RemoveSelf();
					m_ApplyedAuras.Remove(applyedAura5);
					break;
				}
			}
			m_ApplyedAuras.Add(spellAura);
			spellAura.ApplyModifiers(enable: true);
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
		else
		{
			_ = spellAura.m_SpellEffect.overlapType;
			_ = 6;
		}
		return true;
	}

	public void RemoveSpellAura(SpellAura spellAura)
	{
		if (!spellAura.m_SpellEffect.hasAttribute(4u))
		{
			spellAura.RemoveSelf();
			m_ApplyedAuras.Remove(spellAura);
		}
	}

	public bool HasSpellAuraById(int Id)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.id == Id)
			{
				return true;
			}
		}
		return false;
	}

	public SpellAura GetSpellAuraById(int Id)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.id == Id)
			{
				return applyedAura;
			}
		}
		return null;
	}

	public bool HasSpellAuraByEffectType(int effectType)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType == effectType)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasDebuffAura()
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.buffType == 2)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveSpellAuraByFlag(int flag)
	{
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (!applyedAura.m_SpellEffect.hasAttribute(4u) && applyedAura.HasFlag(flag))
			{
				list.Add(applyedAura);
			}
		}
		foreach (SpellAura item in list)
		{
			item.RemoveSelf();
			m_ApplyedAuras.Remove(item);
		}
		if (list.Count > 0)
		{
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public void RemoveSpellAuraBySpellId(long spellId)
	{
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellPrototype.id == spellId && !applyedAura.m_SpellEffect.hasAttribute(4u) && (!HasFlag(18) || applyedAura.m_SpellEffect.buffType != 1) && (!HasFlag(19) || applyedAura.m_SpellEffect.buffType != 2))
			{
				list.Add(applyedAura);
			}
		}
		foreach (SpellAura item in list)
		{
			item.RemoveSelf();
			m_ApplyedAuras.Remove(item);
		}
		if (list.Count > 0)
		{
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public void RemoveDebuff()
	{
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.buffType != 2)
			{
				continue;
			}
			list.Add(applyedAura);
			if (!applyedAura.m_SpellEffect.hasAttribute(1u))
			{
				continue;
			}
			foreach (SpellAura applyedAura2 in m_ApplyedAuras)
			{
				if (applyedAura2.m_Parent == applyedAura)
				{
					list.Add(applyedAura2);
				}
			}
		}
		foreach (SpellAura item in list)
		{
			item.RemoveSelf();
			m_ApplyedAuras.Remove(item);
		}
		if (list.Count > 0)
		{
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public void RemoveSpellAuraBySpellEffectId(long spellEffectId, UnitController caster = null, bool forceRemove = false)
	{
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.id != spellEffectId || (!forceRemove && (applyedAura.m_SpellEffect.hasAttribute(4u) || (HasFlag(18) && applyedAura.m_SpellEffect.buffType == 1) || (HasFlag(19) && applyedAura.m_SpellEffect.buffType == 2))))
			{
				continue;
			}
			if (caster != null && caster != this && applyedAura.m_SpellEffect.buffType == 1)
			{
				HandleAuraTriggerSpell(null, null, 2048L, -1L);
			}
			else if (caster != null && caster == this && applyedAura.m_SpellEffect.buffType == 2)
			{
				HandleAuraTriggerSpell(null, null, 4096L, -1L);
			}
			list.Add(applyedAura);
			if (!applyedAura.m_SpellEffect.hasAttribute(1u))
			{
				continue;
			}
			foreach (SpellAura applyedAura2 in m_ApplyedAuras)
			{
				if (applyedAura2.m_Parent == applyedAura)
				{
					list.Add(applyedAura2);
				}
			}
		}
		foreach (SpellAura item in list)
		{
			item.RemoveSelf();
			m_ApplyedAuras.Remove(item);
		}
		if (list.Count > 0)
		{
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public void RemoveSpellAuraByBuffType(int buffType, UnitController caster = null)
	{
		List<SpellAura> list = new List<SpellAura>();
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType != buffType || applyedAura.m_SpellEffect.hasAttribute(4u) || (HasFlag(18) && applyedAura.m_SpellEffect.buffType == 1) || (HasFlag(19) && applyedAura.m_SpellEffect.buffType == 1))
			{
				continue;
			}
			if (caster != null && caster != this && applyedAura.m_SpellEffect.buffType == 1)
			{
				HandleAuraTriggerSpell(null, null, 2048L, -1L);
			}
			else if (caster != null && caster == this && applyedAura.m_SpellEffect.buffType == 2)
			{
				HandleAuraTriggerSpell(null, null, 4096L, -1L);
			}
			list.Add(applyedAura);
			if (!applyedAura.m_SpellEffect.hasAttribute(1u))
			{
				continue;
			}
			foreach (SpellAura applyedAura2 in m_ApplyedAuras)
			{
				if (applyedAura2.m_Parent == applyedAura)
				{
					list.Add(applyedAura2);
				}
			}
		}
		foreach (SpellAura item in list)
		{
			item.RemoveSelf();
			m_ApplyedAuras.Remove(item);
		}
		if (list.Count > 0)
		{
			MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
		}
	}

	public int GetSpellAuraStackCountBySpellEffectId(int spellEffectId)
	{
		int num = 0;
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect != null && applyedAura.m_SpellEffect.id == spellEffectId)
			{
				num += applyedAura.m_nStackCount;
			}
		}
		return num;
	}

	public void ReduceSpellAuraStackCountBySpellEffectId(int spellEffectId, int reduceCount)
	{
		int num = 0;
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect == null || applyedAura.m_SpellEffect.id != spellEffectId)
			{
				continue;
			}
			for (int i = 0; i < reduceCount; i++)
			{
				if (num != reduceCount && applyedAura.m_nStackCount > 0)
				{
					applyedAura.SubStackCount();
				}
			}
		}
	}

	public void ModSpellAuraDurationTime(int effectId, int effectSubType, bool ispct, float value)
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.id == effectId || applyedAura.m_SpellEffect.effectSubType == effectSubType)
			{
				float num = applyedAura.GetDurationRemain() / 1000f;
				float addTime = value;
				if (ispct)
				{
					addTime = num * (1f + value);
				}
				applyedAura.AddDuration(addTime);
			}
		}
	}

	public void AddVictim(long guid)
	{
		m_Victim.Add(guid);
	}

	public void ClearVictim()
	{
		m_Victim.Clear();
	}

	public long JustGetAttackTarget()
	{
		if (m_AttackTarget != 0L)
		{
			return m_AttackTarget;
		}
		return 0L;
	}

	public long GetAttackTarget()
	{
		if (m_AttackTarget != 0L)
		{
			return m_AttackTarget;
		}
		if (m_AttackTargetHide != 0L)
		{
			return m_AttackTargetHide;
		}
		return 0L;
	}

	public void ResetAttackTarget(long attackTarget)
	{
		if (m_AttackTarget == attackTarget)
		{
			SetAttackTarget(0L);
		}
	}

	public UnitController GetAttackTargetController()
	{
		if (m_AttackTarget != 0L)
		{
			UnitEntity entity = WorldManager.Instance.GetEntity(m_AttackTarget);
			if (entity == null)
			{
				return null;
			}
			return entity.m_Controller as UnitController;
		}
		if (m_AttackTargetHide != 0L)
		{
			UnitEntity entity2 = WorldManager.Instance.GetEntity(m_AttackTargetHide);
			if (entity2 == null)
			{
				return null;
			}
			return entity2.m_Controller as UnitController;
		}
		return null;
	}

	public long GetLastAttackTarget()
	{
		return m_LastAttackTarget;
	}

	public virtual void SetAttackTarget(long attackTarget)
	{
		_selectedTargets.Clear();
		UnitController unit = WorldManager.Instance.GetUnit(m_AttackTarget);
		if (unit != null)
		{
			unit.RemoveTargetSfx();
			unit.m_BeAttackTargets.Remove(base.guid);
		}
		m_LastAttackTarget = m_AttackTarget;
		m_AttackTarget = attackTarget;
		unit = WorldManager.Instance.GetUnit(m_AttackTarget);
		if (unit != null)
		{
			unit.m_BeAttackTargets.Add(base.guid);
		}
	}

	public virtual void SetAttackTargetHide(long attackTarget)
	{
		if (m_AttackTarget == 0L)
		{
			UnitController unit = WorldManager.Instance.GetUnit(m_AttackTargetHide);
			if (unit != null)
			{
				unit.RemoveTargetSfx();
				unit.m_BeAttackTargets.Remove(base.guid);
			}
			m_AttackTargetHide = attackTarget;
			unit = WorldManager.Instance.GetUnit(m_AttackTargetHide);
			if (unit != null)
			{
				unit.m_BeAttackTargets.Add(base.guid);
			}
		}
	}

	public void SetLastAttackTarget(int lastAttackTarget)
	{
		m_LastAttackTarget = lastAttackTarget;
	}

	public void CrossAnim(string anim)
	{
		if (anim.Length >= 1)
		{
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.PlayQueueAnim(anim, "combatidle");
		}
	}

	public void StopCharacterTargetMove()
	{
		if (m_CoroutineCharacterTargetMove != null)
		{
			StopCoroutine(m_CoroutineCharacterTargetMove);
			m_CoroutineCharacterTargetMove = null;
		}
	}

	public void CharacterTargetMove(Vector3 target, float time)
	{
		m_CoroutineCharacterTargetMove = StartCoroutine(WaitCharacterTargetMove(target, time));
	}

	private IEnumerator WaitCharacterTargetMove(Vector3 target, float time)
	{
		Vector3 dir = target - base.transform.position;
		float dis = dir.magnitude;
		dir.Normalize();
		float passedTime = 0f;
		while (passedTime < time)
		{
			float deltaTime = Time.deltaTime;
			passedTime += deltaTime;
			if (WorldManager.Instance.IsPlayer(base.guid) || !Physics.Raycast(base.Position + Vector3.up * 0.5f, dir, dis, 1 << LayerManager.layerZhanDouWall))
			{
				Vector3 motion = dir * (deltaTime / time) * dis + Vector3.down * (deltaTime / time) * 10f;
				m_CharacterController.Move(motion);
				yield return null;
			}
		}
	}

	public virtual void CharacterControllerMove(Vector3 dir, float dis, float time)
	{
		m_CoroutineCharacterControllerMove = StartCoroutine(WaitCharacterControllerMove(dir, dis, time));
	}

	public IEnumerator WaitCharacterControllerMove(Vector3 dir, float dis, float time)
	{
		m_bEffectMove = true;
		float passedTime = 0f;
		if (m_CharacterController != null)
		{
			while (passedTime < time)
			{
				float deltaTime = Time.deltaTime;
				passedTime += deltaTime;
				if (!WorldManager.Instance.IsPlayer(base.guid) && Physics.Raycast(base.Position + Vector3.up * 0.5f, dir, dis, 1 << LayerManager.layerZhanDouWall))
				{
					continue;
				}
				Vector3 motion = dir * (deltaTime / time) * dis + Vector3.down * (deltaTime / time) * 10f;
				Vector3 position = base.transform.position;
				CollisionFlags collisionFlags = m_CharacterController.Move(motion);
				if (this is NpcController)
				{
					bool flag = false;
					if ((collisionFlags & CollisionFlags.Sides) != CollisionFlags.None)
					{
						flag = true;
					}
					if (!flag && !NavMesh.SamplePosition(base.transform.position, out var _, m_CharacterController.radius, -1))
					{
						flag = true;
					}
					if (!flag)
					{
						RaycastHit hitInfo;
						if (WorldManager.IsOnWater(base.transform.position, 0.3f))
						{
							flag = true;
						}
						else if (Physics.SphereCast(base.transform.position + Vector3.up * 0.8f, 0.2f, Vector3.down, out hitInfo, 1.8f, (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater), QueryTriggerInteraction.Ignore))
						{
							if (hitInfo.collider.gameObject.layer == LayerManager.layerWater && base.transform.position.y - hitInfo.point.y > 0.3f)
							{
								flag = true;
							}
						}
						else
						{
							flag = true;
						}
					}
					if (flag)
					{
						base.transform.position = position;
						SetSpherePosition();
						break;
					}
				}
				yield return null;
			}
		}
		m_bEffectMove = false;
	}

	public void SetSpherePosition()
	{
		if (m_Index != -1)
		{
			WorldManager.Instance.SetSpherePosition(base.transform.position, m_Index);
		}
	}

	public void StopCharacterControllerMove()
	{
		if (m_CoroutineCharacterControllerMove != null)
		{
			m_bEffectMove = false;
			StopCoroutine(m_CoroutineCharacterControllerMove);
			m_CoroutineCharacterControllerMove = null;
		}
	}

	public void CrossAnim(string[] anim)
	{
		if (anim.Length >= 1)
		{
			List<string> list = new List<string>();
			for (int i = 1; i < anim.Length; i++)
			{
				list.Add(anim[i]);
			}
			list.Add("combatidle");
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.PlayQueueAnim(anim[0], list);
		}
	}

	public void CrossAnim2Target(string[] anim, Vector3 targetPos, float normalizeTimeEnd, float matchTargetY = 1f, float turnAngel = 0f, float normalizeTimeStart = 0f, UnitController matchTarget = null)
	{
		if (anim.Length >= 1)
		{
			List<string> list = new List<string>();
			for (int i = 1; i < anim.Length; i++)
			{
				list.Add(anim[i]);
			}
			list.Add("combatidle");
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.PlayQueueAnim(anim[0], list, 0.15f, 0.15f, turnAngel);
			m_bMatchTarget = true;
			m_MatchTargetPos = targetPos;
			m_MatchTarget = matchTarget;
			m_MatchTargetAnim = anim[0];
			m_NormalizeTime = normalizeTimeEnd;
			m_NormalizeTimeStart = normalizeTimeStart;
			m_fMatchTargetY = matchTargetY;
		}
	}

	public void CrossAnim2Target(string anim, Vector3 targetPos, float normalizeTime, float speed = 1f)
	{
		if (anim.Length >= 1)
		{
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.PlayAnim(anim, 0f, 0f, speed);
			m_bMatchTarget = true;
			m_MatchTargetPos = targetPos;
			m_MatchTargetAnim = anim;
			m_NormalizeTime = normalizeTime;
		}
	}

	public void UpdateMatchTarget()
	{
		if (!m_bMatchTarget || m_AnimationComponent.IsInTransition())
		{
			return;
		}
		if (m_AnimationComponent.m_animators[0].GetCurrentAnimatorStateInfo(0).IsName(m_MatchTargetAnim))
		{
			if (m_MatchTarget != null)
			{
				Vector3 matchPosition = m_MatchTarget.transform.position + (base.transform.position - m_MatchTarget.transform.position).normalized * 0.5f;
				m_AnimationComponent.m_animators[0].MatchTarget(matchPosition, Quaternion.identity, AvatarTarget.Root, new MatchTargetWeightMask(new Vector3(1f, m_fMatchTargetY, 1f), 0f), m_NormalizeTimeStart, m_NormalizeTime);
			}
			else
			{
				m_AnimationComponent.m_animators[0].MatchTarget(m_MatchTargetPos, Quaternion.identity, AvatarTarget.Root, new MatchTargetWeightMask(new Vector3(1f, m_fMatchTargetY, 1f), 0f), m_NormalizeTimeStart, m_NormalizeTime);
			}
		}
		else
		{
			m_bMatchTarget = false;
		}
	}

	public void InterruptMatchTarget()
	{
		Animator[] animators = m_AnimationComponent.m_animators;
		foreach (Animator animator in animators)
		{
			if (animator != null)
			{
				animator?.InterruptMatchTarget(completeMatch: false);
			}
		}
		m_bMatchTarget = false;
	}

	public void StopAllMove()
	{
		StopCharacterTargetMove();
		StopCharacterControllerMove();
		StopMoveAlongWayPoint();
		StopTryCharacterControllerMove();
	}

	public void BreakAnimatorMove()
	{
		m_AnimationComponent.BreakPrimAnm();
		m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
		m_bMatchTarget = false;
	}

	public void LookAtTarget(UnitController target)
	{
		if (target != null)
		{
			Vector3 position = target.transform.position;
			position.y = base.transform.position.y;
			base.transform.LookAt(position);
		}
	}

	public float GetDistance(UnitController target)
	{
		return (base.transform.position - target.transform.position).magnitude;
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
	}

	public override void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		base.LoadBodyComplete(obj, _customParams);
		UnityHelper.SetGameObjectLayer(base.gameObject, GetBaseLayer());
		GetComponent<RenderSFXComponent>()?.InitMaterials();
		GetComponent<RenderSFXComponent>()?.SetRenderQueue(base.gameObject, 20);
		GameObject gameobjectByName = Tools.GetGameobjectByName(base.transform, "Top_n");
		if (gameobjectByName != null)
		{
			m_PosOffsetTop = gameobjectByName.transform.position - base.transform.position;
		}
		gameobjectByName = Tools.GetGameobjectByName(base.transform, "Self_n");
		if (gameobjectByName != null)
		{
			m_PosOffsetSelf = gameobjectByName.transform.position - base.transform.position;
		}
		gameobjectByName = Tools.GetGameobjectByName(base.transform, "Bottom_n");
		if (gameobjectByName != null)
		{
			m_PosTopOffBottom = gameobjectByName.transform.position - base.transform.position;
		}
		if (m_UnitHead == null)
		{
			m_UnitHead = new UnitHead();
			m_UnitHead.Init(this);
		}
		else
		{
			m_UnitHead.SetPos();
		}
		if (AppGame.Instance.optimizeNpcCull && m_Index != -1 && WorldManager.Instance.m_CullingGroup != null && m_entity.m_Controller != null)
		{
			CullMeshShow(WorldManager.Instance.m_CullingGroup.IsVisible(m_Index));
		}
	}

	public void UnSetAnimatorInfo()
	{
		if (!(m_AnimationComponent != null) || m_AnimationComponent.m_animators == null || m_AnimationComponent.m_animators.Length == 0)
		{
			return;
		}
		Animator[] animators = m_AnimationComponent.m_animators;
		for (int i = 0; i < animators.Length; i++)
		{
			if (!(animators[i] == null) && animators[i].transform.TryGetComponent<RootMotionRedirect>(out var component))
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	public void SetAnimatorInfo()
	{
		if (m_AnimationComponent.m_animators.Length == 0)
		{
			return;
		}
		Animator[] animators = m_AnimationComponent.m_animators;
		for (int i = 0; i < animators.Length; i++)
		{
			if (animators[i] == null)
			{
				continue;
			}
			Animator animator = animators[i];
			RootMotionRedirect rootMotionRedirect = Tools.ExtAddComp<RootMotionRedirect>(animators[i].gameObject);
			rootMotionRedirect.m_animator = animators[i];
			rootMotionRedirect.m_UnitController = this;
			m_RootMotionRedirect = rootMotionRedirect;
			if (!animatorOriginPos.ContainsKey(animator))
			{
				animatorOriginPos[animator] = animator.transform.localPosition;
			}
			if (!animatorOriginRotation.ContainsKey(animator))
			{
				animatorOriginRotation[animator] = animator.transform.localRotation;
			}
			string text = animators[i].gameObject.name;
			if (text.Contains("_toufa") || text.Contains("_tou") || text.Contains("_boji") || text.Contains("_biji") || text.Contains("_hair") || text.Contains("_head"))
			{
				rootMotionRedirect.m_bIsBody = false;
			}
			if (animators[i].transform.parent != null)
			{
				string text2 = animators[i].transform.parent.gameObject.name;
				if (text2.Contains("_toufa") || text2.Contains("_tou") || text2.Contains("_boji") || text2.Contains("_biji") || text2.Contains("_hair") || text2.Contains("_head"))
				{
					rootMotionRedirect.m_bIsBody = false;
				}
			}
			if (WorldManager.Instance.IsPlayer(m_Entity.guid))
			{
				rootMotionRedirect.m_bIsPlayer = true;
			}
		}
	}

	public void ResetAnimatorGoPosAndRotation()
	{
		Animator[] animators = m_AnimationComponent.m_animators;
		for (int i = 0; i < animators.Length; i++)
		{
			if (!(animators[i] == null))
			{
				Animator animator = animators[i];
				if (animatorOriginPos.ContainsKey(animator))
				{
					animator.transform.localPosition = animatorOriginPos[animator];
				}
				if (animatorOriginRotation.ContainsKey(animator))
				{
					animator.transform.localRotation = animatorOriginRotation[animator];
				}
			}
		}
	}

	public virtual void OnAnimatorMoveing(RootMotionRedirect rootMotionRedirect)
	{
		if ((double)rootMotionRedirect.m_animator.deltaPosition.sqrMagnitude < 0.0001)
		{
			return;
		}
		Vector3 deltaPosition = rootMotionRedirect.m_animator.deltaPosition;
		deltaPosition += deltaPosition * m_RootMoveSpeed;
		Vector3 position = base.transform.position;
		if (m_EnableRootMoveGravity)
		{
			deltaPosition -= new Vector3(0f, 9.81f * Time.deltaTime, 0f);
		}
		if (!(m_CharacterController != null))
		{
			return;
		}
		CollisionFlags collisionFlags = m_CharacterController.Move(deltaPosition);
		if (!(this is NpcController))
		{
			return;
		}
		bool flag = false;
		if ((collisionFlags & CollisionFlags.Sides) != CollisionFlags.None)
		{
			flag = true;
		}
		if (!flag && !NavMesh.SamplePosition(base.transform.position, out var _, m_CharacterController.radius, -1))
		{
			flag = true;
		}
		if (!flag)
		{
			RaycastHit hitInfo;
			if (WorldManager.IsOnWater(base.transform.position, 0.3f))
			{
				flag = true;
			}
			else if (Physics.SphereCast(base.transform.position + Vector3.up * 0.8f, 0.2f, Vector3.down, out hitInfo, 1.8f, (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater), QueryTriggerInteraction.Ignore))
			{
				if (hitInfo.collider.gameObject.layer == LayerManager.layerWater && base.transform.position.y - hitInfo.point.y > 0.3f)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			base.transform.position = position;
			SetSpherePosition();
		}
	}

	public override void Sync()
	{
		base.Sync();
		if (m_AnimationComponent != null)
		{
			m_Entity.saveAnim = m_AnimationComponent.GetSaveCurAnim();
			m_Entity.saveAnimSpeed = m_AnimationComponent.m_curAnimSpeed;
		}
		if (!m_MoveComponent.IsNavStop())
		{
			m_Entity.saveMoving = true;
			m_MoveComponent.GetDestination(ref m_Entity.saveMovingPos);
			m_Entity.saveMovingSpeed = m_MoveComponent.speed;
			m_Entity.saveMovingState = m_AnimationComponent.GetCurState();
		}
		else
		{
			m_Entity.saveMoving = false;
		}
	}

	public void TurnImmediately(Quaternion quaternion)
	{
		base.Rotation = quaternion;
	}

	public void TurnImmediately(Vector3 target)
	{
		if (!(base.Position == target))
		{
			Quaternion vector3ToQuaternion = PositionHelper.GetVector3ToQuaternion(base.Position, target);
			base.Rotation = vector3ToQuaternion;
		}
	}

	public void TurnImmediately(float angle)
	{
		Quaternion angleToQuaternion = PositionHelper.GetAngleToQuaternion(angle);
		base.Rotation = angleToQuaternion;
	}

	public void SetDirectionY(float y)
	{
		Vector3 eulerAngles = base.gameObject.transform.eulerAngles;
		eulerAngles.y = y;
		TurnImmediately(Quaternion.Euler(eulerAngles));
	}

	public void SetDirection(Vector3 dir, bool isImmi)
	{
		dir = dir.normalized;
		dir.y = 0f;
		if (dir.magnitude >= 0.01f && isImmi)
		{
			TurnImmediately(Quaternion.LookRotation(dir));
		}
	}

	public virtual void OnMouseClick()
	{
	}

	private void OnFinishedMove(bool isFinished)
	{
		if (m_eMoveType == MoveType.MT_IN_CONTROL && m_AnimationComponent != null)
		{
			m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
		m_eMoveType = MoveType.MT_IN_CONTROL;
	}

	public void AutoFindWay(Vector3 des, float stoppingdis = 0.1f, float speed = 0f, Action onfinish = null, STATE_ID state = STATE_ID.ACTION_STATE_RUN, bool frontFace = true, string customAnim = "", bool playAnim = true, bool skipLoadingSceneCheck = false)
	{
		if (!WorldManager.Instance.m_bLoadingScene || skipLoadingSceneCheck)
		{
			StopTryCharacterControllerMove();
			m_Entity.ispathfinding = true;
			m_Entity.mbSaveMapPos = true;
			m_MoveComponent.AutoFindWay(des, stoppingdis, speed, delegate
			{
				onfinish?.Invoke();
			}, state, playAnim, frontFace, customAnim);
		}
	}

	public void TryMoveToPos(Vector3 dest, float stoppingdis = 0.1f, float speed = 0f, STATE_ID state = STATE_ID.ACTION_STATE_RUN, bool forceMove = false, bool speedIsZero = false)
	{
		if (!WorldManager.Instance.m_bLoadingScene && !m_Entity.m_bDead && !m_MoveComponent.IsMovingToTarget(dest, stoppingdis))
		{
			StopTryCharacterControllerMove();
			m_Entity.ispathfinding = true;
			m_IsTryPhysicMove = true;
			m_WaitTryCharacterControllerMove = StartCoroutine(WaitTryCharacterControllerMove(dest, stoppingdis, speed, state, forceMove, speedIsZero));
		}
	}

	public void StopTryCharacterControllerMove()
	{
		if (m_WaitTryCharacterControllerMove != null)
		{
			StopCoroutine(m_WaitTryCharacterControllerMove);
			m_WaitTryCharacterControllerMove = null;
		}
		m_IsTryPhysicMove = false;
	}

	private IEnumerator WaitTryCharacterControllerMove(Vector3 dest, float stoppingdis = 0.1f, float speed = 0f, STATE_ID state = STATE_ID.ACTION_STATE_RUN, bool forceMove = false, bool speedIsZero = false)
	{
		if (m_MoveComponent.AutoFindWay(dest, stoppingdis, speed, null, state, playAnim: true, frontFace: true, null, speedIsZero))
		{
			while (m_MoveComponent.IsFinding)
			{
				yield return null;
			}
			while (!m_MoveComponent.IsNavStop())
			{
				yield return null;
			}
		}
		if (!IsDead())
		{
			m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
		m_IsTryPhysicMove = false;
	}

	public void MoveAlongWayPoint(long wayPoint, int count)
	{
		NpcController npcController = m_entity.m_Controller as NpcController;
		if (!(npcController != null) || npcController.canPatrol)
		{
			bool flag = true;
			if (Singleton<JailManager>.Instance.IsJailNpc(m_Entity.guid))
			{
				flag = false;
			}
			if (!base.gameObject.activeSelf)
			{
				flag = false;
			}
			if (flag)
			{
				m_MoveAlongWayPointCoroutine = StartCoroutine(WaitMoveAlongWayPoint(wayPoint, count));
			}
		}
	}

	public void MoveAlongBiaoPoint(long wayPoint, float speed)
	{
		NpcController npcController = m_entity.m_Controller as NpcController;
		if (npcController != null && !npcController.canPatrol)
		{
			return;
		}
		bool flag = true;
		if (!base.gameObject.activeSelf)
		{
			flag = false;
		}
		if (flag)
		{
			if (m_MoveAlongWayPointCoroutine != null)
			{
				StopCoroutine(m_MoveAlongWayPointCoroutine);
			}
			m_MoveAlongWayPointCoroutine = StartCoroutine(MoveAlongPointByBiao(wayPoint, speed));
		}
	}

	public void StopMoveAlongWayPoint()
	{
		if (m_MoveAlongWayPointCoroutine != null)
		{
			StopCoroutine(m_MoveAlongWayPointCoroutine);
		}
		m_bMoveAlongPoint = false;
		m_MoveComponent.StopFindWay(playAnim: false);
		m_MoveComponent.StopMoveRotate(playAnim: false);
		m_nPatrolIndex = ((m_nPatrolIndex > 0) ? (m_nPatrolIndex - 1) : 0);
	}

	public void PauseOrContinueMoveBiaoPoint(bool isPause)
	{
		isStopBiaoMove = isPause;
		if (isPause)
		{
			m_MoveComponent.StopFindWay(playAnim: false);
			m_MoveComponent.StopMoveRotate(playAnim: false);
		}
	}

	private IEnumerator MoveAlongPointByBiao(long waypointId, float speed)
	{
		WayPoint point = WayPoint.GetInfoById(waypointId);
		WayPoint lastPoint = point;
		if (m_MoveComponent.agent != null)
		{
			Vector3 position = point.position;
			AutoFindWay(position, 0.1f, speed);
			m_bMoveAlongPoint = true;
			Vector3.Distance(point.position, base.Position);
			while (m_bMoveAlongPoint)
			{
				if (isStopBiaoMove)
				{
					yield return new WaitForEndOfFrame();
				}
				else if (Vector3.Distance(point.position, base.Position) < 1f)
				{
					List<long> list = new List<long>();
					for (int i = 0; i < 4; i++)
					{
						if (point.joint[i] != 0L && point.joint[i] != lastPoint.id)
						{
							list.Add(point.joint[i]);
						}
					}
					if (list.Count == 0)
					{
						lastPoint = point;
						for (int j = 0; j < 4; j++)
						{
							if (point.joint[j] != 0L && point.joint[j] != lastPoint.id)
							{
								list.Add(point.joint[j]);
							}
						}
					}
					if (list.Count == 0)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError($"{base.guid}被放在了一个没有相邻WayPoint点的点位{point.id}");
						}
						break;
					}
					WayPoint infoById = WayPoint.GetInfoById(list[UnityEngine.Random.Range(0, list.Count)]);
					lastPoint = point;
					point = infoById;
					if (m_MoveComponent.agent != null)
					{
						Vector3 position2 = point.position;
						AutoFindWay(position2, 0.1f, speed);
					}
				}
				else
				{
					if (!m_MoveComponent.agent.enabled)
					{
						AutoFindWay(point.position, 0.1f, speed);
					}
					yield return new WaitForEndOfFrame();
				}
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError($"{base.guid}没有NavMeshAgent组件，无法寻路");
		}
	}

	private IEnumerator WaitMoveAlongWayPoint(long wayPointId, int count)
	{
		WayPoint wayPoint = null;
		if (!WayPoint.mTemplateList.TryGetValue(wayPointId, out wayPoint))
		{
			yield break;
		}
		WayPoint m_LastWayPoint = wayPoint;
		bool wait = false;
		STATE_ID state = STATE_ID.ACTION_STATE_WALK;
		float speed = GetSpeed() / 4f;
		if (UnityEngine.Random.Range(0, 10000) < 300)
		{
			speed = GetSpeed() / 1.5f;
			state = STATE_ID.ACTION_STATE_RUN;
		}
		m_bMoveAlongPoint = true;
		bool noNext = false;
		while (m_bMoveAlongPoint)
		{
			if (m_MoveComponent.IsNavStop())
			{
				if (noNext || (count != -1 && count == 0))
				{
					break;
				}
				if (wait)
				{
					m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
					float seconds = UnityEngine.Random.Range(1f, 5f);
					yield return new WaitForSeconds(seconds);
				}
				if ((m_MoveComponent.agent != null && m_MoveComponent.agent.pathPending) || m_MoveComponent.navPath == null)
				{
					m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
					float seconds2 = UnityEngine.Random.Range(1f, 5f);
					yield return new WaitForSeconds(seconds2);
				}
				if (wayPoint.id != wayPointId)
				{
					Vector3 des = wayPoint.position + new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
					AutoFindWay(des, 0.1f, speed, null, state);
				}
				List<long> list = new List<long>();
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] != 0L && wayPoint.joint[i] != m_LastWayPoint.id)
					{
						list.Add(wayPoint.joint[i]);
					}
				}
				if (list.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, list.Count);
					WayPoint value = null;
					if (WayPoint.mTemplateList.TryGetValue(list[index], out value))
					{
						wait = true;
						m_LastWayPoint = wayPoint;
						wayPoint = value;
					}
					else
					{
						noNext = true;
					}
				}
				else
				{
					noNext = true;
				}
				if (count != -1)
				{
					count--;
				}
			}
			else
			{
				yield return new WaitForEndOfFrame();
			}
		}
		m_bMoveAlongPoint = false;
		WayPointEventManager.Instance.OnFinishWayPiont(base.guid);
	}

	public void MoveAlongPoint(List<Vector3> points, Action onfinish = null)
	{
		m_MoveAlongWayPointCoroutine = StartCoroutine(WaitMoveAlongPoint(points, onfinish));
	}

	private IEnumerator WaitMoveAlongPoint(List<Vector3> points, Action onfinish = null)
	{
		m_bMoveAlongPoint = true;
		while (m_bMoveAlongPoint && points.Count > 0)
		{
			if ((m_MoveComponent.agent != null && m_MoveComponent.agent.pathPending) || m_MoveComponent.navPath == null)
			{
				if (m_MoveComponent.agent != null && m_MoveComponent.agent.pathPending)
				{
					yield return new WaitForSeconds(0.1f);
				}
				Vector3 des = points[0];
				if (points.Count > 1)
				{
					des += new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
				}
				AutoFindWay(des, 0.1f, GetSpeed() / 4f, onfinish, STATE_ID.ACTION_STATE_WALK);
				points.RemoveAt(0);
			}
			else
			{
				yield return new WaitForEndOfFrame();
			}
		}
		m_bMoveAlongPoint = false;
	}

	public void MoveAlongPointPatrol(List<Vector3> points, Action onfinish = null)
	{
		if ((this as NpcController).m_NpcPatrolComponent != null)
		{
			m_MoveAlongWayPointCoroutine = StartCoroutine(WaitMoveAlongPointPatrol(points, onfinish));
		}
	}

	private IEnumerator WaitMoveAlongPointPatrol(List<Vector3> points, Action onfinish = null)
	{
		if ((this as NpcController).m_NpcPatrolComponent == null)
		{
			yield break;
		}
		bool wait = true;
		STATE_ID state = STATE_ID.ACTION_STATE_WALK;
		float speed = GetSpeed() / 4f;
		m_bMoveAlongPoint = true;
		int direction = 1;
		while (m_bMoveAlongPoint)
		{
			if (m_MoveComponent.IsNavStop())
			{
				if (wait)
				{
					m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
					float seconds = UnityEngine.Random.Range(1f, 5f);
					yield return new WaitForSeconds(seconds);
				}
				if ((m_MoveComponent.agent != null && m_MoveComponent.agent.pathPending) || m_MoveComponent.navPath == null)
				{
					m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
					float seconds2 = UnityEngine.Random.Range(1f, 5f);
					yield return new WaitForSeconds(seconds2);
				}
				Vector3 des = points[m_nPatrolIndex] + new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
				AutoFindWay(des, 0.1f, speed, null, state);
				if (m_nPatrolIndex == points.Count - 1)
				{
					direction = -1;
				}
				else if (m_nPatrolIndex == 0)
				{
					direction = 1;
				}
				m_nPatrolIndex = (m_nPatrolIndex + direction) % points.Count;
			}
			else
			{
				yield return new WaitForEndOfFrame();
			}
		}
		m_bMoveAlongPoint = false;
	}

	private int SpellAura_OnDamage(ref int damage, SpellPrototype spellPrototype, UnitController attacker, bool canReflect = false)
	{
		int num = 0;
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			num += applyedAura.OnDamage(ref damage, spellPrototype, attacker, canReflect);
		}
		foreach (SpellAura applyedAura2 in attacker.m_ApplyedAuras)
		{
			applyedAura2.OnDamage2(ref damage, spellPrototype, attacker, this, canReflect);
		}
		return num;
	}

	public void OnHPChanged(int _change, UnitController attacker, SpellPrototype spellPrototype = null, FlagAttackResult flagAttackResult = FlagAttackResult.FLAG_RESULT_NORMAL, bool canReflect = false, SpellEffect spelleffect = null, bool playHurtAnim = true, bool canOnDamage = true, bool notEnterCombat = false)
	{
		using (s_OnHPChanged.Auto())
		{
			if (_change == 0 || (_change < 0 && HasFlag(11)) || (_change < 0 && attacker != null && !attacker.CanAttack(this) && attacker != this))
			{
				return;
			}
			if (m_Entity.guid == 1)
			{
				if (!PlayerController.Instance.m_AllowPlayerAction || !PlayerController.Instance.m_CanCastSpell)
				{
					return;
				}
				NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
				if (npcChatView != null && !npcChatView.IsClosed())
				{
					return;
				}
			}
			if (Time.realtimeSinceStartup - lastBeingKilledTime < 2f)
			{
				return;
			}
			m_HpChangeInfoStack.Push(new HpChangeInfo
			{
				_change = _change,
				attcker = attacker,
				spellPrototype = spellPrototype,
				flagAttackResult = flagAttackResult,
				canReflect = canReflect
			});
			int attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			int attriResult2 = m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			MPEventArgs e = new MPEventArgs(MPETypes.UPDATE_DAMAGE_HP);
			e.UID = (ulong)m_Entity.guid;
			e.Params.Add(_change);
			MPEventManager.Instance.AddNewEvent(e);
			if (_change < 0)
			{
				if (!notEnterCombat)
				{
					SetInSightCombat(set: true);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("角色没有进入战斗，却在扣血，可能buff效果配置错误spelleffect:{0}，effect虚拟模板id:{1}", spelleffect.id, spelleffect.virtualProEffectId);
				}
				m_LastBeAttackTime = Time.realtimeSinceStartup;
				using (s_OnHPChanged_DamageCalc.Auto())
				{
					if (canOnDamage && attacker != null)
					{
						SpellAura_OnDamage(ref _change, spellPrototype, attacker, canReflect);
					}
				}
				attriResult += _change;
				if (attriResult < 0)
				{
					attriResult = 0;
				}
				m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult);
				using (s_OnHPChanged_PlayHurtAnim.Auto())
				{
					if (spelleffect != null && (spelleffect.effectType != 0 || !string.IsNullOrWhiteSpace(spelleffect.hurtAnim) || (spelleffect.effectSubType != 1 && spelleffect.effectSubType != 12 && spelleffect.effectSubType != 23)))
					{
						PlayHurtAnim(playHurtAnim, spellPrototype, attacker, spelleffect);
					}
				}
				using (s_OnHPChanged_UpdateAttacker.Auto())
				{
					if (attacker == PlayerController.Instance)
					{
						if (attacker.HasFlag(17))
						{
							attacker.AddComboCount();
						}
						PlayerController.Instance.OnAttackSuc();
						PlayerController.Instance.AttackTarget(m_Entity.guid);
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.ConsumeItemDurability();
					}
				}
				if (m_Entity.guid == WorldManager.Instance.m_PlayerEntity.guid)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.ConsumeItemDurability(weapon: false);
				}
				if (playHurtAnim && spellPrototype != null && spellPrototype.spellRealType == 6)
				{
					AddBeingComboCount();
				}
			}
			else
			{
				using (s_OnHPChanged_DamageCalc.Auto())
				{
					foreach (SpellAura applyedAura in m_ApplyedAuras)
					{
						applyedAura.OnAddHp(ref _change, spellPrototype);
					}
				}
				if (attriResult + _change >= attriResult2)
				{
					_change = attriResult2 - attriResult;
				}
				m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult + _change);
			}
			attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			if (m_EnemyDamageLimits.Count > 0)
			{
				EnemyDamageLimit enemyDamageLimit = null;
				if (attacker != null && attacker.m_Entity != null)
				{
					enemyDamageLimit = m_EnemyDamageLimits.Where((EnemyDamageLimit enemyDamageLimit2) => enemyDamageLimit2 != null && enemyDamageLimit2.enemyUnitId == attacker.m_Entity.guid).FirstOrDefault();
				}
				if (enemyDamageLimit != null && attriResult < enemyDamageLimit.minHp)
				{
					attriResult = enemyDamageLimit.minHp;
					m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult);
					attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
				}
			}
			if (m_Entity.m_lockHp && attriResult <= 0)
			{
				attriResult = 1;
				m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult);
				attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			}
			if (HasFlag(24) && attriResult <= 0)
			{
				m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, 1);
				attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			}
			using (s_OnHPChanged_UpdateUI.Auto())
			{
				attriResult2 = m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				if (m_UnitHead != null && attriResult2 > 0)
				{
					m_UnitHead.RefreshHp(mbShow: true, (float)attriResult / (float)attriResult2);
				}
				if (!GameSaving.Instance.hideAttriTip)
				{
					MPEventArgs e2 = new MPEventArgs(MPETypes.SHOW_HP_CHANGE, (ulong)m_Entity.guid);
					e2.Params.Add(_change);
					if (attacker != null)
					{
						e2.Params.Add(attacker.guid);
					}
					else
					{
						e2.Params.Add(0);
					}
					e2.Params.Add((uint)flagAttackResult);
					e2.Params.Add((int)m_tipType);
					MPEventManager.Instance.AddNewEvent(e2);
				}
			}
			m_LastHurtSpellPrototype = spellPrototype;
			m_LastHurtSpellEffect = spelleffect;
			using (s_OnHPChanged_CheckDead.Auto())
			{
				if (attriResult <= 0 && !IsDead())
				{
					PlaySfxDead();
					OnDead(attacker);
				}
			}
		}
	}

	public void OnMPChanged(int _change, UnitController attcker, SpellPrototype spellPrototype = null)
	{
		int attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
		m_Entity.m_AttriManager.ModAttriField(AttriType.FieldMp, _change, mbShowMsg: false, 0, attriResult);
	}

	public void OnVigorChanged(int _change, bool isNpc = false)
	{
		if (_change == 0)
		{
			return;
		}
		m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
		if (_change > 0)
		{
			if (!isNpc)
			{
				string msg = $"{LocalStringArray.m_AttrName[83]} x {_change}";
				HintUILayer.Instance.PopGetItemMsg(msg, LocalString.revery2);
			}
		}
		else
		{
			int attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.MoXue);
			float? num = m_Entity.m_StuntManager?.GetStuntEffectValue(StuntCustomType.JingLiBuXiaoHao, attriResult);
			if (num.HasValue && num * 10000f > (float)UnityEngine.Random.Range(0, 10000))
			{
				return;
			}
			if (!isNpc)
			{
				string msg2 = $"{LocalStringArray.m_AttrName[83]} x {-_change}";
				HintUILayer.Instance.PopGetItemMsg(msg2, LocalString.kouchu2);
			}
		}
		int attriResult2 = m_Entity.m_AttriManager.GetAttriResult(AttriType.JingliMax);
		int attriResult3 = m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
		_change = Mathf.Clamp(_change, -attriResult3, attriResult2 - attriResult3);
		m_Entity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, _change);
	}

	private void PlayHurtAnim(bool playAnim = true, SpellPrototype spellPrototype = null, UnitController attacker = null, SpellEffect spelleffect = null)
	{
		if (m_CurSpellList.Count > 0 && m_CurSpellList[0].m_SpellPrototype.hasAttribute(64u, this))
		{
			return;
		}
		if (!IsCastAvatalSpell() || (spellPrototype != null && spellPrototype.hasAttribute(1u, attacker)))
		{
			StopMove(playAnim);
			string text = "";
			if (spelleffect != null)
			{
				text = spelleffect.hurtAnim;
				if (Tools.IsStrAvailable(spelleffect.hurtAnim))
				{
					string[] array = spelleffect.hurtAnim.Split("&");
					if (array.Length != 0)
					{
						List<string> list = new List<string>();
						List<string> list2 = new List<string>();
						if (array.Length >= 1)
						{
							list = array[0].Split("|").ToList();
						}
						if (array.Length >= 2)
						{
							list2 = array[1].Split("|").ToList();
						}
						if (list.Count > 0)
						{
							if (list2.Count == list.Count)
							{
								Dictionary<int, int> dictionary = new Dictionary<int, int>();
								for (int i = 0; i < list2.Count; i++)
								{
									dictionary[i] = int.Parse(list2[i]);
								}
								int index = Tools.RandomOne(dictionary);
								text = list[index];
							}
							else
							{
								text = list[UnityEngine.Random.Range(0, list.Count)];
							}
							if (!m_AnimationComponent.HaveAnim(text))
							{
								text = "";
							}
						}
					}
				}
			}
			if (text.Length <= 1)
			{
				text = "hurt";
			}
			if (playAnim && !HasFlag(5))
			{
				if (attacker != null)
				{
					Vector3 forward = attacker.transform.position - base.transform.position;
					forward.y = 0f;
					base.Rotation = Quaternion.LookRotation(forward);
				}
				m_AnimationComponent.BreakPrimAnm();
				if (HasFlag(1))
				{
					if (Tools.IsStrAvailable(m_StunAnim))
					{
						m_AnimationComponent.PlayQueueAnim(text, m_StunAnim, 0f, 0.2f);
					}
					else
					{
						m_AnimationComponent.PlayQueueAnim(text, "stun", 0f, 0.2f);
					}
				}
				else if (HasFlag(20))
				{
					m_AnimationComponent.PlayQueueAnim(text, "defense", 0f, 0.2f);
				}
				else
				{
					m_AnimationComponent.PlayQueueAnim(text, "idle", 0f, 0.2f);
				}
				CancelCurSpell();
				if (spellPrototype != null && spellPrototype.hasAttribute(1u, attacker))
				{
					SetHurtRecover(text, 1f);
					HandleAuraTriggerSpell(spellPrototype, null, 8192L, -1L);
				}
				else
				{
					SetHurtRecover(text, 0.5f);
				}
			}
			if (attacker != null && attacker.guid != base.guid && attacker.m_Entity.m_SpellManager != null)
			{
				if (attacker != null && attacker.IsInSightCombat() && spelleffect != null && Tools.IsStrAvailable(spelleffect.sfxSound))
				{
					AudioController.Play(spelleffect.sfxSound);
				}
				PlaySfxHurt();
			}
		}
		if (spelleffect != null)
		{
			GameObject gameObject = UnityHelper.FindContain(base.gameObject, "Self_n");
			if (gameObject == null)
			{
				gameObject = base.gameObject;
			}
			EffectManager.Instance.PlayEffect(this, spelleffect.sfxHit, base.gameObject, follow: false, gameObject.transform.position, base.gameObject.transform.rotation, Vector3.one);
		}
	}

	public virtual void StopMove(bool playAnim = true)
	{
		m_MoveComponent.StopFindWay(playAnim);
	}

	public void ChangeMP(int c, NpcEntity _attackerEntity, TipType _tipType)
	{
		_ = _attackerEntity?.guid;
	}

	public bool IsDead()
	{
		if (m_Entity == null)
		{
			return false;
		}
		return m_Entity.m_bDead;
	}

	public virtual void OnDead(UnitController attacker, bool pkResult = false)
	{
	}

	public void OutlineByAnim(string anim, string secondAnim = "")
	{
		outlineanim = anim;
		outlinesecondAnim = secondAnim;
		StopCoroutine("WaitOutlineByAnim");
		StartCoroutine("WaitOutlineByAnim");
	}

	public IEnumerator WaitOutlineByAnim()
	{
		if (m_LoadBaTiMat == null)
		{
			m_LoadBaTiMat = Resources.Load<Material>("Materials/MotionTrail/Fresnel_test7_bati");
		}
		while (m_bInPercentSpell)
		{
			yield return new WaitForEndOfFrame();
		}
		List<Material> fadeBatiMat = new List<Material>();
		if (m_MeshComponent != null)
		{
			Tools.SetLayerOutline(m_MeshComponent.m_MeshObject, LayerManager.layerOutline);
			List<Renderer> list = new List<Renderer>();
			list.AddRange(m_MeshComponent.m_MeshObject.transform.FindAllComponentsInChildren<SkinnedMeshRenderer>());
			list.AddRange(m_MeshComponent.m_MeshObject.transform.FindAllComponentsInChildren<MeshRenderer>());
			foreach (Renderer item in list)
			{
				bool flag = true;
				for (int i = 0; i < item.materials.Length; i++)
				{
					if (item.materials[i].shader == m_LoadBaTiMat.shader)
					{
						flag = false;
					}
				}
				if (flag)
				{
					List<Material> list2 = item.materials.ToList();
					list2.Add(new Material(m_LoadBaTiMat));
					item.materials = list2.ToArray();
				}
				Material material = null;
				for (int j = 0; j < item.materials.Length; j++)
				{
					Material material2 = item.materials[j];
					if (material2.shader == m_LoadBaTiMat.shader)
					{
						material = material2;
					}
				}
				if (material != null)
				{
					fadeBatiMat.Add(material);
				}
			}
		}
		float timer = 0f;
		if (fadeBatiMat.Count > 0)
		{
			while (timer < 0.1f)
			{
				timer += Time.deltaTime;
				foreach (Material item2 in fadeBatiMat)
				{
					if (item2.HasProperty("_Color"))
					{
						float a = Mathf.Clamp(timer / 0.1f, 0f, 1f);
						Color color = item2.GetColor("_Color");
						color.a = a;
						item2.SetColor("_Color", color);
					}
				}
				yield return new WaitForEndOfFrame();
			}
		}
		while (m_AnimationComponent.GetCurAnim() == outlineanim || m_AnimationComponent.GetCurAnim() == outlinesecondAnim)
		{
			yield return new WaitForEndOfFrame();
		}
		if (m_MeshComponent != null)
		{
			Tools.SetLayerOutlineBack(m_MeshComponent.m_MeshObject, LayerManager.layerCharactor);
		}
		timer = 0f;
		if (fadeBatiMat.Count <= 0)
		{
			yield break;
		}
		while (timer < 0.1f)
		{
			timer += Time.deltaTime;
			foreach (Material item3 in fadeBatiMat)
			{
				if (item3.HasProperty("_Color"))
				{
					float a2 = Mathf.Clamp(1f - timer / 0.1f, 0f, 1f);
					Color color2 = item3.GetColor("_Color");
					color2.a = a2;
					item3.SetColor("_Color", color2);
				}
			}
			yield return new WaitForEndOfFrame();
		}
	}

	public void Win(UnitController attcker, bool pkResult = false)
	{
		using (s_Win.Auto())
		{
			if (attcker != null && PlayerController.Instance != null)
			{
				NpcController npcController = attcker as NpcController;
				if (npcController != null && TeamManager.Instance.IsPlayerTeamID(npcController.m_Entity.m_TeamId))
				{
					attcker = PlayerController.Instance;
				}
			}
			if (attcker != null && WorldManager.Instance.IsPlayer(attcker.m_Entity.guid))
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(m_Entity.guid))
				{
					WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Add(m_Entity.guid);
				}
				if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(m_Entity.m_NpcPrototype.id))
				{
					WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Add(m_Entity.m_NpcPrototype.id);
				}
				if (!EntrustManager.m_EntrustWinedNpc.Contains(m_Entity.guid))
				{
					EntrustManager.m_EntrustWinedNpc.Add(m_Entity.guid);
				}
				MPEventArgs e = new MPEventArgs(MPETypes.WINED_NPC);
				e.Params.Add(this);
				MPEventManager.Instance.AddNewEvent(e);
				if (m_Entity.m_CompareWithPlayer && !WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(m_Entity.guid))
				{
					WorldManager.Instance.m_PlayerEntity.AddCompareRecord(victory: true, base.guid);
					if (pkResult)
					{
						Singleton<XuanShangManager>.Instance.OnQieCuoFinished(base.guid, attcker.m_Entity.guid);
					}
					else
					{
						Singleton<XuanShangManager>.Instance.OnQieCuoFinished(attcker.m_Entity.guid, base.guid);
					}
				}
				Singleton<XuanShangManager>.Instance?.NotifyEvent(e);
				PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
				quest.DispatchQiyuByTrigger(conditiontype.win, m_Entity.m_NpcPrototype.id);
				quest.DispatchJieMiByTrigger(conditiontype.win, m_Entity.m_NpcPrototype.id, NewConditionType.IsBeatSomeNPC);
				Singleton<EntrustGlobalManager>.Instance.OnNpcWin(attcker, this);
				WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnBeatSomeNPC();
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_ISBEATSOMENPC);
				Singleton<MenPaiZhongMenDaBiManager>.Instance?.OnNpcWin(attcker, this);
				Singleton<GuanQiaManager>.Instance?.CheckKillNpc(attcker.guid, m_entity.guid);
				Singleton<MenPaiManager>.Instance?.OnNpcWin(attcker, this);
				if (!pkResult)
				{
					Singleton<XiaYunLuManager>.Instance.OnNpcDefeatNpc(attcker?.m_Entity, m_Entity);
				}
				lastBeingKilledTime = Time.realtimeSinceStartup;
				try
				{
					RemoveDebuff();
					Recover10PercentHpMp();
					return;
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					return;
				}
			}
			Debuger.LogError($"npcid={m_Entity.guid} is killed by accidence");
			if (Singleton<GuanQiaManager>.Instance != null && Singleton<GuanQiaManager>.Instance.IsRunning)
			{
				long win = ((attcker != null) ? attcker.m_Entity.guid : PlayerController.Instance.guid);
				Singleton<GuanQiaManager>.Instance.CheckKillNpc(win, m_entity.guid);
			}
		}
	}

	public void Dead(UnitController attacker)
	{
		using (s_Dead.Auto())
		{
			if (!m_Entity.isHSLJNpc)
			{
				if (attacker != null && PlayerController.Instance != null)
				{
					NpcController npcController = attacker as NpcController;
					if (npcController != null && TeamManager.Instance.IsPlayerTeamID(npcController.m_Entity.m_TeamId))
					{
						attacker = PlayerController.Instance;
					}
				}
				using (s_Dead_PlayerKill.Auto())
				{
					if (attacker != null && WorldManager.Instance.IsPlayer(attacker.m_Entity.guid))
					{
						if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(m_Entity.guid))
						{
							WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Add(m_Entity.guid);
						}
						if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(m_Entity.m_NpcPrototype.id))
						{
							WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Add(m_Entity.m_NpcPrototype.id);
						}
						Item equipedWeapon = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedWeapon();
						long key = 0L;
						if (equipedWeapon != null)
						{
							key = equipedWeapon.m_pProtoId;
						}
						if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir.TryGetValue(key, out var _))
						{
							WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir.Add(key, new List<long>());
						}
						if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir[key].Contains(m_Entity.m_NpcPrototype.id))
						{
							WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir[key].Add(m_Entity.m_NpcPrototype.id);
						}
						WorldManager.Instance.m_PlayerEntity.m_KilledNpcCount++;
						if (m_Entity.m_RobbedByPlayer)
						{
							(this as NpcController).LeaveRobbed();
						}
						if (!EntrustManager.m_EntrustKilledNpc.Contains(m_Entity.guid))
						{
							EntrustManager.m_EntrustKilledNpc.Add(m_Entity.guid);
						}
						MPEventArgs e = new MPEventArgs(MPETypes.KILLED_NPC);
						e.Params.Add(this);
						MPEventManager.Instance.AddNewEvent(e);
						Singleton<XuanShangManager>.Instance?.NotifyEvent(e);
						PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
						quest.DispatchQiyuByTrigger(conditiontype.kill, m_Entity.m_NpcPrototype.id);
						quest.DispatchJieMiByTrigger(conditiontype.kill, m_Entity.m_NpcPrototype.id, NewConditionType.IsBeatSomeNPC);
						quest.DispatchJieMiByTrigger(conditiontype.kill, m_Entity.m_NpcPrototype.id, NewConditionType.KillNpcCount);
						using (s_Dead_Mail.Auto())
						{
							WorldManager.Instance.m_PlayerEntity.AddJiShaGanWu(this);
							WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnBeatSomeNPC();
							WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_ISBEATSOMENPC);
							AppGame.Instance.WaitFrameDo(2, delegate
							{
								Singleton<NpcBubbleChatRegulator>.Instance?.CheckRandomEventBubble();
							});
						}
					}
					else
					{
						Debuger.LogError($"npcid={m_Entity.guid} is killed by accidence");
					}
				}
				MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(base.guid);
				Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(base.guid, npcMenPai.m_MenPaiId);
			}
			using (s_Dead_SetAnimation.Auto())
			{
				m_AnimationComponent.BreakPrimAnm();
				m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_DEAD);
				if (this != PlayerController.Instance && m_LastHurtSpellPrototype != null && m_LastHurtSpellEffect != null && m_LastHurtSpellEffect != null && Tools.IsStrAvailable(m_LastHurtSpellEffect.hurtAnim))
				{
					string[] array = m_LastHurtSpellEffect.hurtAnim.Split("&");
					if (array.Length != 0)
					{
						string text = "";
						List<string> list = new List<string>();
						List<string> list2 = new List<string>();
						if (array.Length >= 3)
						{
							list = array[2].Split("|").ToList();
						}
						if (array.Length >= 4)
						{
							list2 = array[3].Split("|").ToList();
						}
						if (list.Count > 0)
						{
							if (list2.Count == list.Count)
							{
								Dictionary<int, int> dictionary = new Dictionary<int, int>();
								for (int num = 0; num < list2.Count; num++)
								{
									dictionary[num] = int.Parse(list2[num]);
								}
								int index = Tools.RandomOne(dictionary);
								text = list[index];
							}
							else
							{
								text = list[UnityEngine.Random.Range(0, list.Count)];
							}
							if (!m_AnimationComponent.HaveAnim(text))
							{
								text = "";
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							m_AnimationComponent.BreakPrimAnm();
							m_AnimationComponent.PlayAnim(text, 0.2f);
						}
					}
				}
			}
			using (s_Dead_NotifyManagers.Auto())
			{
				Singleton<XiaYunLuManager>.Instance?.OnNpcDead(attacker?.m_Entity, m_Entity);
				Singleton<EntrustGlobalManager>.Instance?.OnNpcDead(attacker, this);
				Singleton<XuanShangManager>.Instance?.OnNpcDead(attacker, this);
				Singleton<FuBenManager>.Instance?.OnNpcDead(m_Entity);
				Singleton<MenPaiManager>.Instance?.OnNpcDead(attacker, this);
				Singleton<MenPaiWarManager>.Instance?.OnNpcDead(m_Entity);
				Singleton<QingLouManager>.Instance?.OnNpcDead(m_Entity);
			}
			using (s_Dead_Finalize.Auto())
			{
				StartCoroutine(DeadCreature());
				m_Entity.SetDead(isDead: true);
				attacker.HandleAuraTriggerSpell(null, null, 512L, -1L);
				if (m_UnitHead != null)
				{
					m_UnitHead.ShowName(mbShow: false, forceShowName: false);
					m_UnitHead.SetHideHpBar(hideHpbar: true);
				}
				if (m_Entity.biaoGroupId > 0)
				{
					Singleton<YunBiaoManager>.Instance?.OnNpcDead(m_Entity.biaoGroupId, m_Entity.m_TeamId, m_Entity.guid);
				}
			}
		}
	}

	private void Recover10PercentHpMp()
	{
		try
		{
			NpcEntity entity = m_Entity;
			if (entity != null)
			{
				int attriResult = entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				int attriResult2 = entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
				int attriResult3 = entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
				int attriResult4 = entity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
				attriResult3 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult3 + (float)attriResult * 0.1f), 0, attriResult);
				attriResult4 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult4 + (float)attriResult2 * 0.1f), 0, attriResult2);
				entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult3);
				entity.m_AttriManager.SetAttriField(AttriType.FieldMp, attriResult4);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void AddBeingComboCount()
	{
		m_nBeingComboCount++;
	}

	public void ResetBeingComboCount()
	{
		m_nBeingComboCount = 0;
	}

	public int GetBeingComboCount()
	{
		return m_nBeingComboCount;
	}

	public int PointToAngle(Vector3 p1, Vector3 p2)
	{
		float num = p1.y + p2.y;
		if (num > 360f)
		{
			num -= 360f;
		}
		else if (num < 0f)
		{
			num += 360f;
		}
		if (num > 315f || num <= 45f)
		{
			return 1;
		}
		if (num > 45f && num <= 135f)
		{
			return 2;
		}
		if (num > 135f && num <= 225f)
		{
			return 3;
		}
		if (num > 225f && num <= 315f)
		{
			return 4;
		}
		return 0;
	}

	public IEnumerator WaitExitFight()
	{
		yield return new WaitForSeconds(2.5f);
		NpcController npcController = this as NpcController;
		if (npcController != null)
		{
			npcController.ExitFight();
		}
	}

	public IEnumerator DeadCreature()
	{
		yield return new WaitForSeconds(2.5f);
		m_entity.Remove();
	}

	public void SetWuxingType(WuxingType _wuxingType)
	{
		curWuxingType = _wuxingType;
	}

	public void AddWuxingLay()
	{
		curWuxingLay++;
	}

	public void ClearWuxingLay()
	{
		curWuxingLay = 0;
	}

	public int Rangdom()
	{
		return 0;
	}

	public bool IsSpellActive(SpellPrototype spellProto)
	{
		if (IsInCoolDown(spellProto.id))
		{
			return false;
		}
		if (spellProto.listenerSpellId > 0)
		{
			return true;
		}
		return m_Entity.m_SpellManager.IsSpellActive(spellProto);
	}

	public virtual Spell CastSpell(long spellId, long targetguid = 0L, bool doEffect = false, bool checkIsActive = true, bool changePianXiang = false, bool isLianZhao = false)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (!isLianZhao && !m_Entity.m_SpellManager.IsSpellActive(spellProtype) && checkIsActive)
		{
			return null;
		}
		Spell result = CastSpellDirect(spellId, targetguid, doEffect, null, changePianXiang);
		m_Entity.m_SpellManager.Cast(spellProtype, isLianZhao);
		return result;
	}

	public Spell CastVirtualSpell(int spellId, List<VirtualEffect> effectList)
	{
		return null;
	}

	public virtual Spell CastSpellDirect(long spellId, long targetguid = 0L, bool doEffect = false, Transform anchor = null, bool changePianXiang = false, bool notEnterCombat = false, Vector3? anchorPos = null, List<EffectAdditionalParam> effectAdditionalParams = null)
	{
		using (s_CastSpellDirect.Auto())
		{
			if (m_Entity == null || m_Entity.m_bDead)
			{
				return null;
			}
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
			if (spellProtype == null)
			{
				return null;
			}
			if (spellProtype.targetType == 5)
			{
				UnitController unitController = WorldManager.Instance.GetUnit(targetguid);
				if (unitController == null)
				{
					unitController = TargetManager.FindNearestTargetWithinRange(this, TargetManager.TabSearchRange);
				}
				if (unitController == null)
				{
					CommonTipView.Instance.PopTiShiMsg(LocalString.nousabletarget);
					return null;
				}
			}
			if (spellProtype.hasAttribute(2u, this))
			{
				StopCharacterControllerMove();
				StopHurtRecover();
				CancelCurSpell();
			}
			else if (spellProtype.spellRealType == 8 && targetguid > 0)
			{
				UnitController unit = WorldManager.Instance.GetUnit(targetguid);
				if (unit != null)
				{
					Vector3 vector = unit.transform.position - base.transform.position;
					Vector3 forward = MTransform.forward;
					float t = Vector2.Angle(new Vector2(forward.x, forward.z), new Vector2(vector.x, vector.z));
					t = Mathf.Repeat(t, 360f);
					if (t > 90f && t < 270f)
					{
						return null;
					}
				}
			}
			if (!doEffect)
			{
				if ((this != PlayerController.Instance && IsCastingSpell()) || (this == PlayerController.Instance && !PostCastDelay()))
				{
					return null;
				}
				PlaySfxCastSpell();
				StopMove(playAnim: false);
				SetInSightCombat(set: true, enterCombat: false);
				m_MoveComponent.StopFindWay();
				ClearVictim();
			}
			if (!WorldManager.Instance.m_bLoadingSceneMain)
			{
				if (CommonTipView.NoCreateInstance == null)
				{
					HintUILayer.Instance.PushForm("CommonTipView");
				}
				CommonTipView.NoCreateInstance?.ExhibitionSpellTip(this, SpellPrototype.GetSpellProtype(spellId));
			}
			if (Tools.IsStrAvailable(spellProtype.spellshake))
			{
				CameraControllerNew.Instance.LoadShake(spellProtype);
			}
			AddCoolDown(spellId);
			Spell spell = new Spell();
			spell.m_OnlyDoEffect = doEffect;
			spell.m_Anchor = anchor;
			spell.m_AnchorPos = anchorPos;
			spell.m_NotEnterBattle = notEnterCombat;
			spell.m_EffectAdditionalParams = effectAdditionalParams;
			spell.Start(this, spellId, targetguid, changePianXiang);
			return spell;
		}
	}

	public virtual Spell CastEffect(long effectId, List<EffectAdditionalParam> effectAdditionalParams = null, long targetGuid = 0L)
	{
		if (SpellEffect.GetInfoById(effectId) == null)
		{
			return null;
		}
		if (m_Entity.m_bDead)
		{
			return null;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(1L);
		if (spellProtype != null)
		{
			spellProtype.effectValue[0] = effectId;
			CastSpellDirect(1L, targetGuid, doEffect: true, null, changePianXiang: false, notEnterCombat: true, null, effectAdditionalParams);
		}
		(WorldManager.Instance.m_PlayerEntity?.m_Quest).DispatchQiYuConditionCheck(NewConditionType.UnitAddBuff);
		return null;
	}

	public void GetNpcFightSpellContainer(int designType, ref List<long> spellList)
	{
		if (m_Entity.m_NpcFight.spellContainer == null)
		{
			return;
		}
		int[] spellContainer = m_Entity.m_NpcFight.spellContainer;
		NpcSpellContainer infoById = NpcSpellContainer.GetInfoById(spellContainer[UnityEngine.Random.Range(0, spellContainer.Length)]);
		if (infoById == null || infoById.spellIdList == null)
		{
			return;
		}
		for (int i = 0; i < infoById.spellIdList.Length; i++)
		{
			int num = infoById.spellIdList[i];
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
			if (spellProtype != null && spellProtype.designType == designType && !IsInCoolDown(num))
			{
				spellList.Add(num);
			}
		}
	}

	public List<long> GetAllDesignTypeSpell(int designType)
	{
		if (m_Entity.IsRandomNpc() || m_Entity.IsChongWu() || m_Entity.IsNotRandomNpcRandomSpellAndNoNpcFight() || m_Entity.m_TeamId != 0L || m_Entity.m_Following)
		{
			List<long> spellList = m_Entity.m_SpellManager.GetAllDesignTypeSpell(designType);
			if (m_Entity.IsNotRandomNpcRandomSpellAndNoNpcFight() || m_Entity.m_TeamId != 0L || m_Entity.m_Following)
			{
				GetNpcFightSpellContainer(designType, ref spellList);
			}
			return spellList;
		}
		List<long> spellList2 = new List<long>();
		long[] spellList3 = NpcFight.GetSpellList(m_Entity.m_NpcFight);
		if (spellList3 != null)
		{
			foreach (long num in spellList3)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
				if (spellProtype != null && spellProtype.designType == designType && !IsInCoolDown(num))
				{
					spellList2.Add(num);
				}
			}
		}
		GetNpcFightSpellContainer(designType, ref spellList2);
		return spellList2;
	}

	public bool IsInCoolDown(long spellId)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null)
		{
			return false;
		}
		if (m_CoolDownData.ContainsKey(spellId))
		{
			if (Time.time - m_CoolDownData[spellId] < (float)spellProtype.GetCoolDown(this) / 1000f)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void AddCoolDown(long spellId)
	{
		if (SpellPrototype.GetSpellProtype(spellId) == null)
		{
			return;
		}
		if (m_CoolDownData.ContainsKey(spellId))
		{
			m_CoolDownData[spellId] = Time.time;
			if (spellId == 9999 && Debuger.EnableLog)
			{
				Debuger.Log(m_CoolDownData[spellId]);
			}
		}
		else
		{
			m_CoolDownData.Add(spellId, Time.time);
		}
	}

	public float GetCoolDownData(int spellId)
	{
		if (m_CoolDownData.ContainsKey(spellId))
		{
			return m_CoolDownData[spellId];
		}
		return 0f;
	}

	public string GetCombatIdleAnim()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_CombatIdleAnims[num];
				}
			}
		}
		return g_CombatIdleAnims[3];
	}

	public string GetCombatRunAnim()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_CombatRunAnims[num];
				}
			}
		}
		return g_CombatRunAnims[3];
	}

	public string GetCombatWalkAnim()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_CombatWalkAnims[num];
				}
			}
		}
		return g_CombatWalkAnims[3];
	}

	public string GetRunToCombatRunAnim()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_RunToCombatRunAnims[num];
				}
			}
		}
		return g_RunToCombatRunAnims[3];
	}

	public string GetIdleToCombatIdleAnim()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_IdleToCombatIdleAnims[num];
				}
			}
		}
		return g_IdleToCombatIdleAnims[3];
	}

	public string GetCombatIdleToIdleAnims()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_CombatIdleToIdleAnims[num];
				}
			}
		}
		return g_CombatIdleToIdleAnims[3];
	}

	public string GetCombatRunToRunAnims()
	{
		if (m_Entity != null && m_Entity.m_itemStorage != null)
		{
			Item item = m_Entity.m_itemStorage.GetItem((int)m_Entity.m_itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null && item.GetEquip() != null)
			{
				uint num = item.GetEquip().subTypeId;
				if (num == 5)
				{
					num = 3u;
				}
				if (num < 6)
				{
					return g_CombatRunToRunAnims[num];
				}
			}
		}
		return g_CombatRunToRunAnims[3];
	}

	public bool FindAttackTarget(float dis)
	{
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController != null && (attackTargetController.m_Entity.m_bDead || (!CanAttack(attackTargetController) && !attackTargetController.HasFlag(26))))
		{
			attackTargetController.RemoveTargetSfx();
			SetAttackTarget(0L);
			SetAttackTargetHide(0L);
		}
		if (m_AttackTarget != 0L)
		{
			return true;
		}
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			UnitController unitController = dir as UnitController;
			if (unitController == null || !CanAttack(unitController))
			{
				continue;
			}
			float magnitude = (base.transform.position - unitController.transform.position).magnitude;
			if (this is PlayerController playerController && playerController.m_NextFindTargetDir != Vector3.zero && magnitude < 7f)
			{
				Vector3 to = unitController.transform.position - base.transform.position;
				to.y = 0f;
				to.Normalize();
				if (Vector3.Angle(playerController.m_NextFindTargetDir.normalized, to) < 60f)
				{
					SetAttackTargetHide(unitController.m_Entity.guid);
					return true;
				}
			}
			else if (magnitude < dis)
			{
				SetAttackTargetHide(unitController.m_Entity.guid);
				return true;
			}
		}
		return false;
	}

	public bool SelectTargetBasedOnDistance(float range, bool withRule, out UnitController unitController)
	{
		float num = range;
		unitController = null;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (!(unitController2 == null) && CanAttack(unitController2) && (!withRule || !_selectedTargets.Contains(unitController2.m_Entity.guid)))
			{
				float magnitude = (base.transform.position - unitController2.transform.position).magnitude;
				if (magnitude < num)
				{
					num = magnitude;
					unitController = unitController2;
				}
			}
		}
		return unitController != null;
	}

	public bool SwitchFirstAttackTarget(float dis)
	{
		Vector3 forward = Camera.main.transform.forward;
		forward.y = 0f;
		forward.Normalize();
		float num = 720f;
		UnitController unitController = null;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (!(unitController2 == null) && CanAttack(unitController2) && (base.transform.position - unitController2.transform.position).magnitude < dis)
			{
				Vector3 to = unitController2.transform.position - base.transform.position;
				to.y = 0f;
				to.Normalize();
				float num2 = Vector3.Angle(forward, to);
				if (num2 < num)
				{
					num = num2;
					unitController = unitController2;
				}
			}
		}
		if (unitController != null)
		{
			unitController.PlayTargetSfx();
			SetAttackTarget(unitController.m_Entity.guid);
			return true;
		}
		return false;
	}

	public bool SwitchAttackTarget(float dis)
	{
		float axis = Input.GetAxis("Horizontal");
		if (m_AttackTarget == 0L)
		{
			return SwitchFirstAttackTarget(dis);
		}
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController == null)
		{
			return SwitchFirstAttackTarget(dis);
		}
		List<UnitController> list = new List<UnitController>();
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (!(unitController == null) && !(unitController == this) && CanAttack(unitController) && (base.transform.position - unitController.transform.position).magnitude < dis)
			{
				list.Add(unitController);
			}
		}
		if (list.Count <= 2)
		{
			foreach (UnitController item2 in list)
			{
				if (item2 != attackTargetController)
				{
					item2.PlayTargetSfx();
					SetAttackTarget(item2.m_Entity.guid);
					return true;
				}
			}
			return false;
		}
		Vector3 vector = attackTargetController.transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		UnitController unitController2 = null;
		float num = float.MaxValue;
		foreach (UnitController item3 in list)
		{
			if (item3 == attackTargetController)
			{
				continue;
			}
			Vector3 vector2 = item3.transform.position - base.transform.position;
			vector2.y = 0f;
			vector2.Normalize();
			float y = Vector3.Cross(vector, vector2).y;
			if ((axis > 0f && y > 0f) || (axis < 0f && y < 0f))
			{
				float num2 = Vector3.Angle(vector, vector2);
				if (num2 < num)
				{
					num = num2;
					unitController2 = item3;
				}
			}
		}
		if (unitController2 == null)
		{
			num = float.MaxValue;
			foreach (UnitController item4 in list)
			{
				if (!(item4 == attackTargetController))
				{
					float magnitude = (base.transform.position - item4.transform.position).magnitude;
					if (magnitude < num)
					{
						num = magnitude;
						unitController2 = item4;
					}
				}
			}
		}
		if (unitController2 != null)
		{
			unitController2.PlayTargetSfx();
			SetAttackTarget(unitController2.m_Entity.guid);
			return true;
		}
		return false;
	}

	public void SwitchTarget(UnitController controller)
	{
		if (controller != null)
		{
			UnitController attackTargetController = GetAttackTargetController();
			if (attackTargetController == null)
			{
				SetAttackTarget(0L);
			}
			else
			{
				attackTargetController.RemoveTargetSfx();
			}
			controller.PlayTargetSfx();
			SetAttackTarget(controller.m_Entity.guid);
		}
	}

	public void SwtichTargetHide(UnitController controller)
	{
		if (controller != null)
		{
			if (GetAttackTargetController() == null)
			{
				SetAttackTargetHide(0L);
			}
			SetAttackTargetHide(controller.m_Entity.guid);
		}
	}

	public bool SelectAttackTargetWithRule(float dis)
	{
		if (m_AttackTarget != 0L)
		{
			dis = 15f;
		}
		UnitController unitController;
		bool num = SelectTargetBasedOnDistance(dis, withRule: true, out unitController);
		if (num)
		{
			_selectedTargets.Add(unitController.m_Entity.guid);
			unitController.PlayTargetSfx();
			SetAttackTarget(unitController.m_Entity.guid);
			return num;
		}
		_selectedTargets.Clear();
		return num;
	}

	public void PlayTargetSfx()
	{
		Transform transform = base.transform.FindChildRecursively("Self_n");
		if (transform != null)
		{
			m_TargetSfxHandle = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_suoding", transform.gameObject, follow: true);
		}
	}

	public void RemoveTargetSfx()
	{
		if (m_TargetSfxHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_TargetSfxHandle);
		}
	}

	public bool HasEnemyInSightNew()
	{
		if (GetAttackTarget() != 0L && (double)Time.time < m_LastFindEnemyTime + 5.0)
		{
			return true;
		}
		targetList.Clear();
		float num = float.MaxValue;
		UnitController unitController = null;
		float num2 = 0f;
		if (m_Entity.m_NpcFight == null)
		{
			num2 = 5.5f;
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("npcfight没有配置id={0}的npc，默认5.5f", m_Entity.guid);
			}
		}
		else
		{
			num2 = m_Entity.m_NpcFight.SightRangeFront;
		}
		if (m_Entity.isHSLJNpc)
		{
			num2 = 20f;
		}
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			UnitController unitController2 = dir as UnitController;
			if (unitController2 == null || (m_Entity.m_IsZMDBNpc && !WorldManager.Instance.IsPlayer(unitController2.guid)) || !CanAttack(unitController2))
			{
				continue;
			}
			float magnitude = (base.transform.position - unitController2.transform.position).magnitude;
			if (magnitude < num2 && (IsFacingDir(unitController2, base.transform.forward, 180f) || !(magnitude > m_Entity.m_NpcFight.SightRangeBack)) && !(Mathf.Abs(unitController2.transform.position.y - base.transform.position.y) > 4f))
			{
				targetList.Add(unitController2);
				if (!(magnitude > num))
				{
					num = magnitude;
					unitController = unitController2;
				}
			}
		}
		if (unitController == null)
		{
			return false;
		}
		if (unitController == PlayerController.Instance && targetList.Count > 1 && UnityEngine.Random.Range(0, 100) < 50)
		{
			int index = UnityEngine.Random.Range(0, targetList.Count);
			unitController = targetList[index];
		}
		targetList.Clear();
		if (unitController != null)
		{
			m_LastFindEnemyTime = Time.time;
			SetAttackTarget(unitController.m_Entity.guid);
			SetInSightCombat(set: true);
			unitController.SetInSightCombat(set: true);
			return true;
		}
		return false;
	}

	public bool HasEnemyInSight()
	{
		return HasEnemyInSightNew();
	}

	public bool IsUnitInSight(UnitController unitController)
	{
		float magnitude = (base.transform.position - unitController.transform.position).magnitude;
		if (magnitude < m_Entity.m_NpcFight.SightRangeFront)
		{
			if (!IsFacingDir(unitController, base.transform.forward, 180f) && magnitude > m_Entity.m_NpcFight.SightRangeBack)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public bool IsFriend(UnitController target)
	{
		if (m_Entity.m_TeamId != 0L && target.m_Entity.m_TeamId != 0L)
		{
			return TeamManager.Instance.IsFriend(m_Entity.m_TeamId, target.m_Entity.m_TeamId);
		}
		return false;
	}

	public bool CanAttack(UnitController target)
	{
		if (target.HasFlag(26))
		{
			return false;
		}
		if (target.m_Entity.m_bDead)
		{
			return false;
		}
		if (IsHostile(target))
		{
			return true;
		}
		return false;
	}

	public bool IsHostileInTeam(UnitController target)
	{
		return TeamManager.Instance.IsHostility(m_Entity.m_TeamId, target.m_Entity.m_TeamId);
	}

	public bool IsHostile(UnitController target)
	{
		if (m_Entity.guid == target.m_Entity.guid)
		{
			return false;
		}
		if (m_Entity.m_TeamId != 0L && target.m_Entity.m_TeamId != 0L)
		{
			return IsHostileInTeam(target);
		}
		long num = m_Entity.m_TeamId;
		if (num == 0L && m_Entity.m_Following)
		{
			num = 1L;
		}
		long num2 = target.m_Entity.m_TeamId;
		if (num2 == 0L && target.m_Entity.m_Following)
		{
			num2 = 1L;
		}
		if (num == num2)
		{
			return false;
		}
		if (WorldManager.Instance.IsPlayer(m_Entity.guid) || TeamManager.Instance.IsPlayerTeamID(num))
		{
			if ((target.m_Entity.m_NpcPrototype.npcAttribute & 2) != 0)
			{
				return true;
			}
			if (target.m_Entity.m_nHostileColor != HOSTILE_COLOR.HOS_COLOR_NO)
			{
				return true;
			}
		}
		else
		{
			if (m_Entity.m_NpcPrototype != null && (m_Entity.m_NpcPrototype.npcAttribute & 2) != 0 && (WorldManager.Instance.IsPlayer(target.m_Entity.guid) || TeamManager.Instance.IsPlayerTeamID(target.m_Entity.m_TeamId)))
			{
				return true;
			}
			if (m_Entity.m_nHostileColor != HOSTILE_COLOR.HOS_COLOR_NO && (WorldManager.Instance.IsPlayer(target.m_Entity.guid) || TeamManager.Instance.IsPlayerTeamID(target.m_Entity.m_TeamId)))
			{
				return true;
			}
			if ((m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_BLUE && target.m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED) || (m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED && target.m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_BLUE))
			{
				return true;
			}
		}
		return false;
	}

	public bool BeingAttacked()
	{
		if (IsInSightCombat())
		{
			return true;
		}
		if (GetAttackTarget() != 0L && WorldManager.Instance.GetUnit(GetAttackTarget()) != null)
		{
			SetInSightCombat(set: true);
			return true;
		}
		return false;
	}

	public void SetHurtRecover(string hurtAnim, float percent)
	{
		float clipLength = m_AnimationComponent.GetClipLength(hurtAnim);
		clipLength *= percent;
		m_bHurtRecover = true;
		m_CoroutineSetHurtRecover = StartCoroutine(WaitSetHurtRecover(clipLength));
	}

	private IEnumerator WaitSetHurtRecover(float time)
	{
		yield return new WaitForSeconds(time);
		m_bHurtRecover = false;
	}

	public void StopHurtRecover()
	{
		if (m_CoroutineSetHurtRecover != null)
		{
			StopCoroutine(m_CoroutineSetHurtRecover);
			m_CoroutineSetHurtRecover = null;
			m_bHurtRecover = false;
		}
	}

	public void Defense(SpellEffect spellEffect)
	{
		m_DefenseFightBack = spellEffect;
	}

	public void FightBack(UnitController attacker)
	{
		if (UnityEngine.Random.Range(0, 10000) < m_DefenseFightBack.odds)
		{
			CastSpellDirect(m_DefenseFightBack.miscValue, attacker.m_Entity.guid);
			for (int i = 0; i < m_ApplyedAuras.Count; i++)
			{
				SpellAura spellAura = m_ApplyedAuras[i];
				if (spellAura.HasFlag(20))
				{
					spellAura.RemoveSelf();
					m_ApplyedAuras.Remove(spellAura);
					i--;
				}
			}
		}
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
	}

	public void StopDefense()
	{
	}

	public virtual void StopStun()
	{
		m_StunAnim = null;
		if (m_AutomatFightScript != null)
		{
			m_AutomatFightScript.m_bUpdateable = true;
		}
		m_AnimationComponent.PlayAnim("idle", 0.2f);
		m_AnimationComponent.SetSpeed(1f);
	}

	public void Stun(string stunAnim = null)
	{
		m_StunAnim = "stun";
		if (Tools.IsStrAvailable(stunAnim))
		{
			m_StunAnim = stunAnim;
		}
		m_AnimationComponent.BreakPrimAnm();
		m_AnimationComponent.PlayAnim(m_StunAnim);
		m_MoveComponent.StopFindWay(playAnim: false);
		if (m_AutomatFightScript != null)
		{
			m_AutomatFightScript.m_bUpdateable = false;
		}
	}

	public void Stun2()
	{
		m_AnimationComponent.SetSpeed(0f);
		m_MoveComponent.StopFindWay(playAnim: false);
		if (m_AutomatFightScript != null)
		{
			m_AutomatFightScript.m_bUpdateable = false;
		}
	}

	public bool IsInControlBuff()
	{
		if (HasFlag(13) || HasFlag(1))
		{
			return true;
		}
		return false;
	}

	public bool IsOutOfControl()
	{
		if (HasFlag(13) || HasFlag(1))
		{
			return true;
		}
		if (!m_bHurtRecover)
		{
			return IsCastingSpell();
		}
		return true;
	}

	public bool IsCastingSpell()
	{
		return m_CurSpellList.Count > 0;
	}

	public virtual void SetPercentSpell(float time)
	{
		StartCoroutine(WaitSetPercentSpell(time));
	}

	private IEnumerator WaitSetPercentSpell(float time)
	{
		m_bInPercentSpell = true;
		yield return new WaitForSeconds(time);
		m_bInPercentSpell = false;
	}

	public bool IsCastAvatalSpell()
	{
		if (m_bInPercentSpell)
		{
			return false;
		}
		if (m_ChargingSpell != null && m_ChargingSpell.m_SpellPrototype.designType != 9 && m_ChargingSpell.m_SpellPrototype.designType != 0)
		{
			return true;
		}
		if (m_CurSpellList.Count > 0 && m_CurSpellList[0].m_SpellPrototype.designType != 9 && m_CurSpellList[0].m_SpellPrototype.designType != 0)
		{
			return true;
		}
		return false;
	}

	public bool IsCastingSpellAnim()
	{
		bool num = m_AnimationComponent.IsAnimName(m_AnimationComponent.GetCurAnim());
		bool flag = m_AnimationComponent.GetCurAnim().Contains("spell");
		return num && flag;
	}

	public bool IsInIdleOrRun()
	{
		if (!m_AnimationComponent.GetCurAnim().ToLower().Contains("run"))
		{
			return m_AnimationComponent.GetCurAnim().ToLower().Contains("idle");
		}
		return true;
	}

	public bool IsCastingMoveSpell()
	{
		if (m_CurSpellList.Count > 0 && (m_CurSpellList[0].m_SpellPrototype.spellRealType == 4 || m_CurSpellList[0].m_SpellPrototype.spellRealType == 8))
		{
			return true;
		}
		return false;
	}

	public bool IsCastingMovableSpell()
	{
		if (m_CurSpellList.Count > 0 && m_CurSpellList[0].m_SpellPrototype.spellRealType == 8)
		{
			return true;
		}
		return false;
	}

	public virtual bool CanMove()
	{
		if (!IsOutOfControl())
		{
			return !Tools.HasOtherViewOpen();
		}
		return false;
	}

	public bool IsAttackInRange()
	{
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController == null)
		{
			return false;
		}
		Vector3 vector = base.transform.position - attackTargetController.transform.position;
		vector.y = 0f;
		if (vector.magnitude < m_Entity.m_NpcFight.CombatRange)
		{
			return true;
		}
		return false;
	}

	public Vector3 GetEnterCombatPos()
	{
		return m_EnterCombatPos;
	}

	public bool OutOfYRange(float dis)
	{
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController != null && Mathf.Abs(attackTargetController.transform.position.y - base.transform.position.y) < dis)
		{
			return false;
		}
		return true;
	}

	public bool OutOfTrackingRange()
	{
		bool flag = false;
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController != null)
		{
			flag = (GetEnterCombatPos() - base.transform.position).magnitude > m_Entity.m_NpcFight.DefenceRange && !((attackTargetController.transform.position - GetEnterCombatPos()).magnitude < m_Entity.m_NpcFight.DefenceRange);
			if ((attackTargetController.transform.position - base.transform.position).magnitude > m_Entity.m_NpcFight.TrackRange)
			{
				flag = true;
			}
			else if (Mathf.Abs(attackTargetController.transform.position.y - base.transform.position.y) > 4f)
			{
				flag = true;
			}
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	public void PlaySpellTrail(string prefab, string start, string end, float delay, float time)
	{
		if (m_TrailCoroutine != null)
		{
			StopCoroutine(m_TrailCoroutine);
			foreach (XWeaponTrail weaponTrail in m_WeaponTrailList)
			{
				if (weaponTrail != null && weaponTrail.gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(weaponTrail.gameObject);
				}
			}
			m_WeaponTrailList.Clear();
		}
		m_TrailCoroutine = StartCoroutine(EWaitPlaySpellTrail(prefab, start, end, delay, time));
	}

	public IEnumerator EWaitPlaySpellTrail(string prefab, string start, string end, float delay, float time)
	{
		yield return new WaitForSeconds(delay);
		float totalTime = 0f;
		XWeaponTrail xWeaponTrail = PlayTrail(prefab, start, end);
		m_WeaponTrailList.Add(xWeaponTrail);
		while (totalTime < time)
		{
			totalTime += Time.deltaTime;
			if (m_bHurtRecover || m_AnimationComponent.m_curAnimString.Contains("hurt"))
			{
				break;
			}
			yield return null;
		}
		StopTrail(xWeaponTrail);
	}

	public void StopAllSpellTrail()
	{
		if (m_TrailCoroutine != null)
		{
			StopCoroutine(m_TrailCoroutine);
		}
		foreach (XWeaponTrail weaponTrail in m_WeaponTrailList)
		{
			if (weaponTrail != null && weaponTrail.gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(weaponTrail.gameObject);
			}
		}
		m_WeaponTrailList.Clear();
	}

	public List<long> PlaySfxQueue(string sfxQueue, float speed = 1f, Spell spell = null)
	{
		List<long> list = new List<long>();
		if (sfxQueue == null)
		{
			return list;
		}
		string[] array = sfxQueue.Split('|');
		if (array.Length >= 1)
		{
			if (array[0].Length > 2)
			{
				string[] array2 = array[0].Split('&');
				bool follow = true;
				if (array2.Length >= 3)
				{
					follow = array2[2] == "true";
				}
				GameObject target = base.gameObject;
				if (array2.Length >= 5)
				{
					target = Tools.FindChildRecursive(base.gameObject.transform, array2[4])?.gameObject;
				}
				m_nSpellSfx = EffectManager.Instance.PlayEffect(this, array2[0], target, follow, isFlush: false, null, speed);
				m_nSpellSfx1 = m_nSpellSfx;
				list.Add(m_nSpellSfx);
				if (array2.Length >= 4 && array2[3] == "true")
				{
					m_nSpellSfx = -1L;
				}
			}
			if (array.Length >= 2)
			{
				StartCoroutine(WaitPlaySfxQueue(array[1], spell));
			}
		}
		return list;
	}

	public IEnumerator WaitResetSpeed(float time)
	{
		yield return new WaitForSeconds(time);
		EffectManager.Instance.SetPlaySpeed(m_nSpellSfx, 1f);
	}

	public IEnumerator WaitPlaySfx(string sfx, Vector3 pos, float newRadius, float time)
	{
		GameObject sfxGas = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(sfx));
		sfxGas.transform.position = pos;
		sfxGas.name = sfx;
		Transform[] componentsInChildren = sfxGas.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name.StartsWith("Shape_"))
			{
				ParticleSystem component = transform.GetComponent<ParticleSystem>();
				if (component != null)
				{
					ParticleSystem.ShapeModule shape = component.shape;
					shape.radius *= newRadius / 3f;
				}
			}
			else if (transform.name.StartsWith("Scale_"))
			{
				transform.localScale = new Vector3(transform.localScale.x * newRadius / 3f, transform.localScale.x * newRadius / 3f, transform.localScale.z * newRadius / 3f);
			}
		}
		yield return new WaitForSeconds(time);
		UnityEngine.Object.Destroy(sfxGas);
	}

	public IEnumerator WaitSetGrassEffect(string effectstring)
	{
		string[] array = effectstring.Split('&');
		if (!int.TryParse(array[0], out var result))
		{
			yield break;
		}
		float fadetime;
		float duration;
		switch (result)
		{
		case 0:
		{
			string[] strs = array[1].Split('|');
			if (strs.Length < 6 || !float.TryParse(strs[0], out var result14))
			{
				break;
			}
			yield return new WaitForSeconds(result14);
			if (float.TryParse(strs[1], out var result15) && float.TryParse(strs[2], out var result16) && float.TryParse(strs[3], out var result17) && float.TryParse(strs[4], out var result18) && float.TryParse(strs[5], out var result19))
			{
				Vector3 position2 = base.transform.position + base.transform.forward * result15;
				GameObject element = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("MyElement"));
				element.transform.position = position2;
				WorldManager.Instance.m_TheVegetationEngine.transform.position = position2;
				TVEElement tVEElement = element.GetComponent<TVEElement>();
				element.name = "GrassElement";
				tVEElement.elementRenderer.material.SetColor("_MainColor", new Color(result17 / 255f, result18 / 255f, result19 / 255f));
				tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", 0f);
				element.transform.localScale = Vector3.one * result16;
				fadetime = 0f;
				while (fadetime < 0.5f)
				{
					fadetime += Time.deltaTime;
					tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", fadetime / 0.5f);
					yield return new WaitForEndOfFrame();
				}
				fadetime = 20f;
				while (fadetime > 0f)
				{
					fadetime -= Time.deltaTime;
					tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", fadetime / 20f);
					yield return new WaitForEndOfFrame();
				}
				UnityEngine.Object.Destroy(element);
			}
			break;
		}
		case 1:
		{
			int duValue = m_Entity.m_AttriManager.GetAttriResult(AttriType.Du);
			string[] strs = array[1].Split('|');
			if (strs.Length < 6 || (int.TryParse(strs[5], out var result6) && !WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(result6)) || !float.TryParse(strs[0], out var result7))
			{
				break;
			}
			yield return new WaitForSeconds(result7);
			if (float.TryParse(strs[1], out var result8) && float.TryParse(strs[2], out var result9) && float.TryParse(strs[3], out fadetime) && float.TryParse(strs[4], out duration))
			{
				float num3 = (0.03f * (float)duValue - 2f) * result9;
				if (duValue < 100)
				{
					num3 = result9;
				}
				Vector3 vector2 = base.transform.position + base.transform.forward * result8;
				GameObject element = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("MyElement"));
				element.transform.position = vector2;
				WorldManager.Instance.m_TheVegetationEngine.transform.position = vector2;
				TVEElement tVEElement = element.GetComponent<TVEElement>();
				element.name = "GrassElement";
				tVEElement.elementRenderer.material.SetColor("_MainColor", new Color(26f / 51f, 28f / 85f, 0.20392157f));
				tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", 0f);
				element.transform.localScale = Vector3.one * num3;
				GameObject elementExtalAlpha = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("ExtraAlphaElement"));
				elementExtalAlpha.transform.position = vector2;
				TVEElement tVEElementExtalAlpha = elementExtalAlpha.GetComponent<TVEElement>();
				elementExtalAlpha.name = "ExtalAlphaGrassElement";
				tVEElementExtalAlpha.elementRenderer.material.SetFloat("_ElementIntensity", 0f);
				elementExtalAlpha.transform.localScale = Vector3.one * num3;
				StartCoroutine(WaitPlaySfx("sfx_main_Trap_Gas_jiaohu", vector2, num3, duration));
				float fadetime2 = 0f;
				while (fadetime2 < 0.2f)
				{
					fadetime2 += Time.deltaTime;
					tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", fadetime2 / 0.2f);
					yield return null;
				}
				fadetime2 = 0f;
				while (fadetime2 < fadetime)
				{
					fadetime2 += Time.deltaTime;
					tVEElementExtalAlpha.elementRenderer.material.SetFloat("_ElementIntensity", fadetime2 / fadetime);
					yield return null;
				}
				fadetime2 = 0f;
				while (fadetime2 < duration)
				{
					fadetime2 += Time.deltaTime;
					yield return null;
				}
				UnityEngine.Object.Destroy(element);
				UnityEngine.Object.Destroy(elementExtalAlpha);
			}
			break;
		}
		case 2:
		{
			int duValue = m_Entity.m_AttriManager.GetAttriResult(AttriType.Yang);
			string[] strs = array[1].Split('|');
			if (strs.Length < 6 || (int.TryParse(strs[5], out var result10) && !WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(result10)) || !float.TryParse(strs[0], out var result11))
			{
				break;
			}
			yield return new WaitForSeconds(result11);
			if (float.TryParse(strs[1], out var result12) && float.TryParse(strs[2], out var result13) && float.TryParse(strs[3], out duration) && float.TryParse(strs[4], out fadetime))
			{
				float num4 = (0.03f * (float)duValue - 2f) * result13;
				if (duValue < 100)
				{
					num4 = result13;
				}
				Vector3 vector3 = base.transform.position + base.transform.forward * result12;
				GameObject elementExtalAlpha = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("EmissionElement"));
				elementExtalAlpha.transform.position = vector3;
				WorldManager.Instance.m_TheVegetationEngine.transform.position = vector3;
				TVEElement tVEElementExtalAlpha = elementExtalAlpha.GetComponent<TVEElement>();
				elementExtalAlpha.name = "EmissionElement";
				tVEElementExtalAlpha.elementRenderer.material.SetFloat("_ElementIntensity", 0f);
				elementExtalAlpha.transform.localScale = Vector3.one * num4;
				GameObject element = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("ExtraAlphaElement"));
				element.transform.position = vector3;
				TVEElement tVEElement = element.GetComponent<TVEElement>();
				element.name = "ExtalAlphaGrassElement";
				tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", 0f);
				element.transform.localScale = Vector3.one * num4;
				StartCoroutine(WaitPlaySfx("sfx_main_Trap_Fire_jiaohu", vector3, num4, fadetime));
				float fadetime2 = 0f;
				while (fadetime2 < 0.2f)
				{
					fadetime2 += Time.deltaTime;
					tVEElementExtalAlpha.elementRenderer.material.SetFloat("_ElementIntensity", fadetime2 / 0.2f);
					yield return null;
				}
				fadetime2 = 0f;
				while (fadetime2 < duration)
				{
					fadetime2 += Time.deltaTime;
					tVEElement.elementRenderer.material.SetFloat("_ElementIntensity", fadetime2 / duration);
					yield return null;
				}
				fadetime2 = 0f;
				while (fadetime2 < fadetime)
				{
					fadetime2 += Time.deltaTime;
					yield return null;
				}
				UnityEngine.Object.Destroy(elementExtalAlpha);
				UnityEngine.Object.Destroy(element);
			}
			break;
		}
		case 3:
		{
			int duValue = m_Entity.m_AttriManager.GetAttriResult(AttriType.Yin);
			string[] strs = array[1].Split('|');
			if (strs.Length < 5 || (int.TryParse(strs[4], out var result2) && !WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(result2)) || !float.TryParse(strs[0], out var result3))
			{
				break;
			}
			yield return new WaitForSeconds(result3);
			if (float.TryParse(strs[1], out var result4) && float.TryParse(strs[2], out var result5) && float.TryParse(strs[3], out fadetime))
			{
				float num = (0.013f * (float)duValue - 0.9f) * result5;
				if (duValue < 100)
				{
					num = 0.4f * result5;
				}
				Vector3 position = base.transform.position + base.transform.forward * result4;
				GameObject element = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("sfx_Iceplane_Erosion"));
				element.transform.position = position;
				element.name = "sfxIceElement";
				element.transform.localScale = Vector3.one * num;
				ParticleSystem component = element.GetComponent<ParticleSystem>();
				float num2 = fadetime / 2f;
				component.startLifetime *= num2;
				ParticleSystem.CustomDataModule customData = component.customData;
				ParticleSystem.MinMaxCurve vector = customData.GetVector(ParticleSystemCustomData.Custom1, 2);
				Keyframe[] keys = vector.curve.keys;
				keys[1].time = keys[1].time / num2;
				keys[2].time = 1f - (1f - keys[2].time) / num2;
				vector.curve.keys = keys;
				customData.SetVector(ParticleSystemCustomData.Custom1, 2, vector);
				component.Play(withChildren: true);
				duration = 0f;
				while (duration < fadetime)
				{
					duration += Time.deltaTime;
					yield return null;
				}
				UnityEngine.Object.Destroy(element);
			}
			break;
		}
		}
	}

	public long PlayChargeHint(string hintSfx)
	{
		string[] array = hintSfx.Split('|');
		long num = EffectManager.Instance.PlayEffect(this, array[0], base.gameObject, follow: false);
		if (array.Length >= 2)
		{
			float.TryParse(array[1], out var result);
			float result5;
			float result6;
			float result7;
			if (result == 0f)
			{
				if (array.Length >= 5 && float.TryParse(array[2], out var result2) && float.TryParse(array[3], out var result3) && float.TryParse(array[4], out var result4))
				{
					EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(num);
					if (effectProxy != null)
					{
						Transform transform = Tools.FindChildRecursive(effectProxy.transform, "biankuang01");
						if (transform != null)
						{
							EffectManager.Instance.GetEffectProxy(num).transform.Rotate(Vector3.up, (0f - result2) / 2f);
							EffectManager.Instance.GetEffectProxy(num).transform.localScale = new Vector3(result4, result4, result4);
							transform.gameObject.GetComponent<ParticleSystem>().Simulate(result2 / 360.01f * 5f);
						}
						Animator componentInChildren = EffectManager.Instance.GetEffectProxy(num).GetComponentInChildren<Animator>();
						if (componentInChildren != null)
						{
							componentInChildren.speed = 5f / (result3 / 1000f);
						}
					}
				}
			}
			else if (result == 1f && array.Length >= 5 && float.TryParse(array[2], out result5) && float.TryParse(array[3], out result6) && float.TryParse(array[4], out result7) && EffectManager.Instance.GetEffectProxy(num) != null)
			{
				EffectManager.Instance.GetEffectProxy(num).transform.localScale = new Vector3(result5, 1f, result6);
				Animator componentInChildren2 = EffectManager.Instance.GetEffectProxy(num).GetComponentInChildren<Animator>();
				if (componentInChildren2 != null)
				{
					componentInChildren2.speed = 5f / (result7 / 1000f);
				}
			}
		}
		return num;
	}

	public virtual void SetChargingSpell(Spell chargeSpell)
	{
		m_ChargingSpell = chargeSpell;
	}

	public virtual void StopCharge(bool suc)
	{
		m_ChargingSpell.EndCharge(suc: false);
	}

	public void RemoveSpellSfx()
	{
		if (m_nSfxLoop != -1)
		{
			EffectManager.Instance.RemoveEffect(m_nSfxLoop);
			m_nSfxLoop = -1L;
		}
		if (m_nSpellSfx != -1)
		{
			EffectManager.Instance.RemoveEffect(m_nSpellSfx);
			m_nSpellSfx = -1L;
		}
	}

	private IEnumerator WaitPlaySfxQueue(string sfx, Spell spell = null)
	{
		string[] sfxsParam = sfx.Split('&');
		if (sfxsParam.Length < 3)
		{
			yield break;
		}
		float result = 0f;
		if (float.TryParse(sfxsParam[1], out result))
		{
			result /= 1000f;
			yield return new WaitForSeconds(result);
			bool follow = sfxsParam[2] == "true";
			m_nSfxLoop = EffectManager.Instance.PlayEffect(this, sfxsParam[0], base.gameObject, follow);
			spell?.m_SpellCreatedSfx.Add(m_nSfxLoop);
			if (sfxsParam.Length >= 4 && sfxsParam[3].Equals("true"))
			{
				m_nSfxLoop = -1L;
			}
		}
	}

	public void UpdateFlySwordArchor()
	{
		m_FlySwordArchor.y = base.transform.position.y;
		Vector3 vector = m_FlySwordArchor - base.transform.position;
		if ((double)vector.magnitude > 0.5)
		{
			m_FlySwordArchor = base.transform.position + vector.normalized * 0.5f;
		}
	}

	public int FindFlySwordSlot()
	{
		for (int i = 0; i < 25; i++)
		{
			bool flag = false;
			foreach (FlySword flySword in m_FlySwords)
			{
				if (flySword.m_Slot == i)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return i;
			}
		}
		return -1;
	}

	public int FindFlySwordXJDemoSlot()
	{
		for (int i = 0; i < 25; i++)
		{
			bool flag = false;
			foreach (FlySwordXJDemo flySwordXJDemo in m_FlySwordXJDemos)
			{
				if (flySwordXJDemo.m_Slot == i)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return i;
			}
		}
		return -1;
	}

	public void AddFlySword(SpellEffect pEffect, UnitController target, UnitController attacker)
	{
		Quaternion quaternion = Quaternion.FromToRotation(new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f));
		quaternion = Quaternion.identity;
		float speed = (float)pEffect.baseValue / 100f;
		int slot = FindFlySwordSlot();
		FlySword flySword = new FlySword();
		flySword.Init(pEffect.sfxMissile, attacker.transform.position, quaternion, speed, pEffect, attacker, slot);
		m_FlySwords.Add(flySword);
	}

	public void AddFlySwordXJDemo(SpellEffect pEffect, UnitController target, UnitController attacker)
	{
		Quaternion identity = Quaternion.identity;
		float speed = (float)pEffect.baseValue / 80f;
		int slot = FindFlySwordXJDemoSlot();
		FlySwordXJDemo flySwordXJDemo = new FlySwordXJDemo();
		flySwordXJDemo.Init(pEffect.sfxMissile, attacker.transform.position, identity, speed, pEffect, attacker, slot);
		m_FlySwordXJDemos.Add(flySwordXJDemo);
	}

	public void CastMissile(string sfx, Vector3 dir, UnitController target, float speed, SpellEffect spelleffect, float duration)
	{
		Arrow arrow = new Arrow();
		arrow.InitMissile(sfx, dir, target, speed, spelleffect, this, duration);
		m_Arrows.Add(arrow);
	}

	public void CastArrow(string sfx, Vector3 dir, float speed, SpellEffect spelleffect, float duration)
	{
		Arrow arrow = new Arrow();
		arrow.InitArrow(sfx, dir, speed, spelleffect, this, duration);
		m_Arrows.Add(arrow);
	}

	public void CastArrow2(string sfx, Vector3 dir, float speed, SpellEffect spelleffect, float duration)
	{
		Arrow arrow = new Arrow();
		arrow.InitArrow2(sfx, dir, speed, spelleffect, this, duration);
		m_Arrows.Add(arrow);
	}

	public void CastArrowLine(SpellEffect spelleffect, Vector3 dir, float speed, float maxDistance)
	{
		Arrow arrow = new Arrow();
		arrow.InitArrowLine(spelleffect, dir, speed, maxDistance, this);
		m_Arrows.Add(arrow);
	}

	public Arrow CastArrowLineCastSpell(SpellEffect spelleffect, Vector3 dir, float speed, float maxDistance, int castSpellId, float castInterval)
	{
		Arrow arrow = new Arrow();
		arrow.InitArrowLineCastSpell(spelleffect, dir, speed, maxDistance, this, castSpellId, castInterval);
		m_Arrows.Add(arrow);
		return arrow;
	}

	public void SetTipType(TipType tipType)
	{
		m_tipType = tipType;
	}

	public virtual float GetSpeed()
	{
		return 3.5f;
	}

	public bool AddAuraState(int auraFlags)
	{
		m_AuraStateStack[auraFlags]++;
		SetFlag(auraFlags);
		return true;
	}

	public bool RemoveAuraState(int auraFlags)
	{
		if (m_AuraStateStack[auraFlags] <= 0)
		{
			return false;
		}
		m_AuraStateStack[auraFlags]--;
		if (m_AuraStateStack[auraFlags] <= 0)
		{
			RemoveFlag(auraFlags);
			return true;
		}
		return false;
	}

	public virtual float GetSpeedMultiExt()
	{
		float num = 1f;
		if (m_Entity.m_AttriManager != null)
		{
			num += (float)m_Entity.m_AttriManager.GetAttriResult(AttriType.QingGongPoint) * 0.0008f;
		}
		return num;
	}

	public void CreateSector(float range, float angle)
	{
		if (m_Entity.guid == 1)
		{
			StartCoroutine(WaitCreateSector(range, angle));
		}
	}

	public IEnumerator WaitCreateSector(float range, float angle)
	{
		if (range <= 0f)
		{
			range = 1f;
		}
		if (angle <= 0f)
		{
			angle = 360f;
		}
		GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		sphere.transform.parent = base.transform;
		sphere.transform.localPosition = new Vector3(0f, 0.5f, 0f);
		sphere.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
		sphere.GetComponent<MeshRenderer>().enabled = false;
		sphere.GetComponent<MeshFilter>().mesh = Tools.CreateMesh(range, 0f, angle, 8);
		MeshCollider meshCollider = sphere.AddComponent<MeshCollider>();
		meshCollider.convex = true;
		meshCollider.isTrigger = true;
		Rigidbody rigidbody = sphere.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
		rigidbody.useGravity = false;
		Tools.SetLayer(sphere, LayerManager.layerDemolish);
		yield return new WaitForEndOfFrame();
		UnityEngine.Object.Destroy(sphere);
	}

	public virtual bool IsQiMa()
	{
		return false;
	}

	public void SetMagicaCloth(bool enable)
	{
		foreach (MagicaCloth item in base.transform.FindAllComponentsInChildren<MagicaCloth>())
		{
			item.enabled = enable;
		}
		foreach (MagicaCapsuleCollider item2 in base.transform.FindAllComponentsInChildren<MagicaCapsuleCollider>())
		{
			item2.enabled = enable;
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

	private void OnDrawGizmos()
	{
		foreach (Arrow arrow in m_Arrows)
		{
			Gizmos.DrawWireSphere(arrow.m_CurrentPos, 0.2f);
		}
	}

	public void HideBuffSfx()
	{
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			applyedAura.HideSfx();
		}
		RemoveSpellSfx();
		if (m_CurSpellList.Count <= 0)
		{
			return;
		}
		foreach (Spell curSpell in m_CurSpellList)
		{
			curSpell.HideSfx();
		}
	}

	public void PlaySfxDead()
	{
		if (WorldManager.Instance.IsPlayer(base.guid) || !IsInSightCombat())
		{
			return;
		}
		int num = new System.Random().Next(1, 4);
		if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 4))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldman_dead" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngman_dead" + num);
			}
		}
		else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 8))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldwoman_dead" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngwoman_dead" + num);
			}
		}
	}

	public void PlaySfxHurt()
	{
		if (WorldManager.Instance.IsPlayer(base.guid) || !IsInSightCombat())
		{
			return;
		}
		System.Random random = new System.Random();
		if (random.Next(0, 10000) > 1000)
		{
			return;
		}
		int num = random.Next(0, 3);
		if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 4))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldman_hurt" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngman_hurt" + num);
			}
		}
		else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 8))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldwoman_hurt" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngwoman_hurt" + num);
			}
		}
	}

	public void PlaySfxCastSpell()
	{
		if (WorldManager.Instance.IsPlayer(base.guid) || !IsInSightCombat())
		{
			return;
		}
		System.Random random = new System.Random();
		if (random.Next(0, 10000) > 1000)
		{
			return;
		}
		int num = random.Next(0, 3);
		if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 4))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldman_attack" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngman_attack" + num);
			}
		}
		else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 8))
		{
			if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 64))
			{
				AudioController.Play("battle_oldwoman_attack" + num);
			}
			else if (Tools.HasAttribute(m_Entity.m_NpcPrototypeBase.type, 32))
			{
				AudioController.Play("battle_youngwoman_attack" + num);
			}
		}
	}

	public void TurnTowardsToTarget(Vector3 target)
	{
		if (!(MTransform == null))
		{
			target.y = MTransform.position.y;
			MTransform.LookAt(target);
		}
	}
}
