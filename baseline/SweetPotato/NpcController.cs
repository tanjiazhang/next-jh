using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class NpcController : UnitController
{
	public NpcEntity m_NpcEntity;

	public NpcXiuXianAnimComponent m_NpcXiuXianAnimComponent;

	public NpcEnvironmentComponent m_NpcEnvironmentComponent;

	public NpcFollowComponent m_NpcFollowComponent;

	public NpcPatrolComponent m_NpcPatrolComponent;

	public long realGuid;

	public Vector3 eulerBeforeLookAtHero = Vector3.zero;

	public List<long> m_questIds = new List<long>();

	private GameObject m_QuestStateGameObject;

	public AutomatScript m_AutomatAIScript;

	public AutomatScript m_AutomatChatScript;

	public Action m_OnAutomatChatScriptExit;

	public bool m_bCanClick;

	public long m_nSfxEffect = -1L;

	private static Dictionary<string, GameObject> m_LoadedWoDianObj = new Dictionary<string, GameObject>();

	public GameObject m_WoDianObj;

	public bool isRandomEvents;

	public GameObject demolishObj;

	public bool isPoppingBubble;

	private float popBubbleCooldown;

	public bool isPlaybubbleAnim;

	public string oldAnimBeforePlayBubbleAnim = "";

	private List<SkinnedMeshRenderer> skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

	public bool canPatrol = true;

	private Coroutine m_AlertCo;

	private Coroutine waitingForHostileColorChangeCoroutine;

	public static int nameremovedis = 7;

	private static readonly ProfilerMarker npcMarker = new ProfilerMarker("npcMarker");

	private static readonly ProfilerMarker npcMarker1 = new ProfilerMarker("npcMarker1");

	private static readonly ProfilerMarker npchead = new ProfilerMarker("npchead");

	private static readonly ProfilerMarker npc = new ProfilerMarker("npc");

	public float m_FollowTime;

	public Vector3 randBackDir = Vector3.zero;

	private bool m_IsAlert;

	private bool isChatHide;

	private bool isHide;

	public static int m_nUpdateCounter = 0;

	private static readonly ProfilerMarker s_ConfigComponentAsync = new ProfilerMarker("MyFuConfigComponentAsyncnction");

	private static readonly ProfilerMarker s_OnDead = new ProfilerMarker("NpcOnDead");

	private static readonly ProfilerMarker s_OnDead_Cleanup = new ProfilerMarker("OnDead.Cleanup");

	private static readonly ProfilerMarker s_OnDead_TeamHandling = new ProfilerMarker("OnDead.TeamHandling");

	private static readonly ProfilerMarker s_OnDead_Loot = new ProfilerMarker("OnDead.Loot");

	private static readonly ProfilerMarker s_OnDead_DeadOrWin = new ProfilerMarker("OnDead.DeadOrWin");

	private static readonly ProfilerMarker s_OnDead_AttackerPlayer = new ProfilerMarker("OnDead.AttackerPlayer");

	private static readonly ProfilerMarker s_OnDead_PostActions = new ProfilerMarker("OnDead.PostActions");

	public bool m_ExitFightNotResetPos;

	private static readonly ProfilerMarker s_LoadBodyComplete = new ProfilerMarker("LoadBodyComplete");

	public bool m_LoadBodyComplete;

	public STATE_ID m_old_chat_state;

	public Quaternion m_old_chat_quaternion;

	private bool m_old_find_path;

	public string m_LastScriptName;

	public Vector3 m_comparerob_origin_pos;

	private Quaternion m_comparerob_origin_qua;

	private Vector3 m_EnterCompareDest = Vector3.zero;

	private static readonly ProfilerMarker sLeaveRobbed = new ProfilerMarker("LeaveRobbed");

	public bool m_bIsClimingTree;

	private bool m_ResetedNpcBubble;

	private float m_UpdateBubbleTimer;

	public float AlertValue { get; private set; }

	public bool m_InTeamFight { get; private set; }

	protected override void Awake()
	{
		needshowbtn = true;
		m_bCanClick = true;
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
	}

	public override void ManagedUpdate()
	{
		using (npc.Auto())
		{
			using (npcMarker.Auto())
			{
				base.ManagedUpdate();
			}
			if (base.m_Entity.m_Revenge && !WorldManager.Instance.m_PlayerEntity.Revenging && (PlayerController.Instance.transform.position - base.transform.position).magnitude > base.m_Entity.m_NpcFight.TrackRange)
			{
				LeaveRevenge(kill: false);
			}
			if (m_UpdateInternalCount == 0 || m_IsInCombat)
			{
				UpdateUnitHeadState();
			}
			using (npcMarker1.Auto())
			{
				if (m_UpdateInternalCount == 0 || m_IsInCombat)
				{
					if (m_MeshComponent.IsLoadComplete() && (!(CinematicManager.Instance != null) || !CinematicManager.Instance.IsPlayingCinematic()) && !m_NpcEntity.IsDead())
					{
						if (m_AutomatFightScript != null && m_MeshComponent.m_isShowMesh)
						{
							m_AutomatFightScript.Update();
						}
						else
						{
							if (m_AutomatAIScript != null)
							{
								m_AutomatAIScript.Update();
							}
							if (m_AutomatChatScript != null && m_AutomatChatScript.m_Loaded)
							{
								m_AutomatChatScript.Update();
								if (m_AutomatChatScript.Exit)
								{
									m_AutomatChatScript.UnloadAutomat();
									m_OnAutomatChatScriptExit?.Invoke();
									m_OnAutomatChatScriptExit = null;
								}
							}
						}
						if (m_AutomatPatroScript != null && m_AutomatPatroScript.m_Loaded)
						{
							m_AutomatPatroScript.Update();
						}
					}
					if (m_MeshComponent.IsLoadComplete())
					{
						if (m_NpcEntity.m_Following && m_NpcEntity.m_FollowNpcId > 0 && !m_InTeamFight && Time.time - m_FollowTime >= 0.5f)
						{
							UpdateFollow();
						}
						UpdateCheckFollowCombat();
					}
					UpdateBubble();
					if (m_NpcEntity.m_EntrustManager != null)
					{
						m_NpcEntity.m_EntrustManager.ManagerUpdate();
					}
					if (m_NpcXiuXianAnimComponent != null)
					{
						m_NpcXiuXianAnimComponent.ManagedUpdate();
					}
					if (m_NpcEnvironmentComponent != null)
					{
						m_NpcEnvironmentComponent.ManagedUpdate();
					}
					if (PlayerController.Instance != null && m_NpcEntity.m_NpcPrototype != null)
					{
						if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
						{
							if (m_DistanceSqr2Player <= 36f && demolishObj != null && demolishObj.layer != LayerManager.layerOutline)
							{
								Tools.SetLayer(demolishObj, LayerManager.layerOutline);
								WorldManager.Instance.SetCustomPassVolumeMatCheckDepth(checkDepth: true);
							}
							else if (m_DistanceSqr2Player > 36f && demolishObj != null && demolishObj.layer != LayerManager.layerDemolish)
							{
								Tools.SetLayer(demolishObj, LayerManager.layerDemolish);
								WorldManager.Instance.SetCustomPassVolumeMatCheckDepth(checkDepth: false);
							}
						}
						else if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Build && (Singleton<BuildManager>.Instance.isModel || (m_DistanceSqr2Player <= 36f && m_MeshComponent != null)) && m_MeshComponent.m_MeshObject.layer != LayerManager.layoutBuild)
						{
							Tools.SetLayer(m_MeshComponent.m_MeshObject.GetComponentInChildren<BuildInfo>().gameObject, LayerManager.layoutBuild);
						}
					}
				}
			}
			if (WorldManager.Instance.m_PlayerEntity.m_EnterChat)
			{
				if (!isChatHide)
				{
					isChatHide = WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID != m_entity.guid;
					SetMeshActive(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID == m_entity.guid);
				}
			}
			else if (isChatHide)
			{
				isChatHide = false;
				SetMeshActive(show: true);
			}
			if (WorldManager.Instance.m_HideNpc)
			{
				if (!isHide)
				{
					isHide = true;
					SetMeshActive(show: false);
				}
			}
			else if (isHide)
			{
				isHide = false;
				SetMeshActive(show: true);
			}
			if (m_NpcEntity.biaoGroupId == 0L && m_NpcEntity.m_TeamId >= MenPaiWarManager.MENPAI_TEAM_INDEX)
			{
				MenPaiEntity menPai = m_NpcEntity.GetMenPai();
				if (menPai != null && menPai.m_MenPaiId > 0 && !menPai.SoldierManager.IsJoinWarNpc(m_NpcEntity.guid))
				{
					m_NpcEntity.m_TeamId = 0L;
				}
			}
			if (popBubbleCooldown > 0f)
			{
				popBubbleCooldown -= Time.deltaTime;
				if (popBubbleCooldown < 0f)
				{
					isPoppingBubble = false;
				}
			}
			if (m_NpcEntity.waitingForHostileColorChange != WaitingForRedColor.None && waitingForHostileColorChangeCoroutine == null)
			{
				m_NpcEntity.m_CanDead = m_NpcEntity.waitingForHostileColorChange == WaitingForRedColor.CanDead;
				m_NpcEntity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_RED;
				m_NpcEntity.waitingForHostileColorChange = WaitingForRedColor.None;
			}
		}
	}

	private void UpdateCheckFollowCombat()
	{
		if (!(PlayerController.Instance == null) && !WorldManager.Instance.IsPlayerTeamMember(base.guid) && base.m_Entity.m_Following)
		{
			if (PlayerController.Instance.IsInSightCombat() && PlayerController.Instance.m_IsInCombat && !m_InTeamFight)
			{
				EnterTeamFight();
			}
			else if (!PlayerController.Instance.m_IsInCombat && m_InTeamFight)
			{
				ExitTeamFight();
			}
		}
	}

	private void UpdateFollow()
	{
		if (!IsDead())
		{
			m_FollowTime = Time.time;
			UnitController unit = WorldManager.Instance.GetUnit(m_NpcEntity.m_FollowNpcId);
			if (unit != null && Vector3.Distance(unit.Position, base.Position) > 25f)
			{
				randBackDir = (Quaternion.AngleAxis(UnityEngine.Random.Range(-70f, 70f), unit.transform.up) * -unit.transform.forward).normalized;
				Vector3 pos = unit.Position + randBackDir;
				m_MoveComponent.StopFindWay();
				SetPosition(pos);
			}
			else if (unit != null && Vector3.Distance(unit.Position, base.Position) > 3f && !WorldManager.IsOnWater(base.Position, 0f))
			{
				randBackDir = (Quaternion.AngleAxis(UnityEngine.Random.Range(-70f, 70f), unit.transform.up) * -unit.transform.forward).normalized;
				Vector3 dest = unit.Position + randBackDir;
				m_MoveComponent.AutoFindWay(dest, UnityEngine.Random.Range(0f, 0.5f), 2.5f, null, STATE_ID.ACTION_STATE_RUN, playAnim: true, frontFace: true, "", speedIsZero: false, 128);
			}
			if (unit != null)
			{
				m_NpcEntity.savePos = unit.Position;
			}
			Sync();
		}
	}

	private void SetMeshActive(bool show)
	{
		if (m_NpcEntity == null || m_NpcEntity.m_NpcPrototype == null || m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH || Singleton<JailManager>.Instance.IsJailNpc(base.guid))
		{
			return;
		}
		if (skinnedMeshRenderers.Count == 0)
		{
			skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>().ToList();
		}
		if (skinnedMeshRenderers.Count == 0 && isHide)
		{
			isHide = false;
		}
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in skinnedMeshRenderers)
		{
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.enabled = show;
			}
		}
		if (meshRenderers.Count == 0)
		{
			meshRenderers = GetComponentsInChildren<MeshRenderer>().ToList();
		}
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			if (meshRenderer != null)
			{
				meshRenderer.enabled = show;
			}
		}
		foreach (ParticleSystemRenderer item in GetComponentsInChildren<ParticleSystemRenderer>().ToList())
		{
			if (item != null)
			{
				item.enabled = show;
			}
		}
		if (m_UnitHead != null)
		{
			m_UnitHead.SetMeshActive(show);
		}
	}

	public override bool UpdateMeshShow()
	{
		bool flag = base.UpdateMeshShow();
		if (m_NpcEntity.m_NpcPrototype == null)
		{
			return flag;
		}
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
		{
			return true;
		}
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Build)
		{
			m_MeshComponent.m_MeshObject.gameObject.SetActive(value: true);
			m_UnitHead?.parent.gameObject.SetActive(value: true);
			return true;
		}
		if (flag)
		{
			UpdateUnitHeadState(force: true);
		}
		return flag;
	}

	public void UpdateUnitHeadState(bool force = false)
	{
		if (!force && m_DistanceSqr2Player < 100f && m_Index % 10 != m_nUpdateCounter)
		{
			return;
		}
		using (npchead.Auto())
		{
			if (m_UnitHead == null)
			{
				return;
			}
			if (m_NpcEntity.isPlayerTemplate)
			{
				m_UnitHead.ShowName(mbShow: true, forceShowName: false);
				m_UnitHead.SetHideHpBar(hideHpbar: true);
				return;
			}
			int npcAttribute = m_NpcEntity.m_NpcPrototype.npcAttribute;
			if (!m_NpcEntity.IsAnimal() && (npcAttribute & 0x20) != 0)
			{
				return;
			}
			if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH || (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX && m_NpcEntity.m_NpcPrototype.miscValue2 != 60007))
			{
				m_UnitHead.ShowName(mbShow: false, forceShowName: false);
				m_UnitHead.SetHideHpBar(hideHpbar: true);
				return;
			}
			float a = 10f;
			if (m_NpcEntity != null && m_NpcEntity.m_NpcFight != null)
			{
				a = m_NpcEntity.m_NpcFight.WarnRangeFront + 5f;
			}
			a = Mathf.Max(a, nameremovedis);
			if (m_DistanceSqr2Player > a * a)
			{
				m_UnitHead.ShowName(mbShow: false, forceShowName: false);
				m_UnitHead.SetHideHpBar(hideHpbar: true);
				if (MonoSingleton<UpdateBossHP>.Instance.guid == base.guid)
				{
					MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
				}
			}
			else if (PlayerController.Instance.CanAttack(this))
			{
				if (m_DistanceSqr2Player <= a * a && Mathf.Abs(PlayerController.Instance.Position.y - base.Position.y) <= 4f)
				{
					if ((npcAttribute & 0x10) != 0)
					{
						MonoSingleton<UpdateBossHP>.Instance.SetBoss(base.guid);
						m_UnitHead.ShowName(mbShow: true, forceShowName: false);
						m_UnitHead.SetHideHpBar(hideHpbar: false);
						return;
					}
					m_UnitHead.ShowName(mbShow: true, forceShowName: false);
					m_UnitHead.SetHideHpBar(hideHpbar: false);
					if (MonoSingleton<UpdateBossHP>.Instance.guid == base.guid)
					{
						MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
					}
				}
				else
				{
					m_UnitHead.ShowName(mbShow: false, forceShowName: false);
					m_UnitHead.SetHideHpBar(hideHpbar: true);
					if (MonoSingleton<UpdateBossHP>.Instance.guid == base.guid)
					{
						MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
					}
				}
			}
			else if (!base.m_Entity.m_bDead)
			{
				bool mbShow = m_DistanceSqr2Player < (float)(nameremovedis * nameremovedis);
				m_UnitHead.SetHideHpBar(hideHpbar: true);
				m_UnitHead.ShowName(mbShow, forceShowName: false);
				if (MonoSingleton<UpdateBossHP>.Instance.guid == base.guid)
				{
					MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
				}
			}
		}
	}

	public void OptimizeHide()
	{
	}

	public override float GetSpeed()
	{
		float speed = m_NpcEntity.m_NpcPrototypeBase.speed;
		speed *= GetSpeedMultiExt();
		if (base.m_Entity.m_AttriManager != null)
		{
			speed += (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.SpeedInc) / 100f;
			speed *= 1f + (float)base.m_Entity.m_AttriManager.GetAttriResult((AttriType)1090) / 100f;
		}
		return speed;
	}

	public void FlyToPoint(string anim, Vector3 targetPos)
	{
		StartCoroutine(WaitFlyToPoint(anim, targetPos));
	}

	public IEnumerator WaitFlyToPoint(string anim, Vector3 targetPos)
	{
		float num = 1f;
		float x = (targetPos.x - base.transform.position.x) / num;
		float y = (targetPos.y - base.transform.position.y) / num - -5f * num;
		float z = (targetPos.z - base.transform.position.z) / num;
		Vector3 m_InitSpeed = new Vector3(x, y, z);
		Vector3 m_YSpeed = Vector3.zero;
		float m_DTime = 0f;
		Vector3 forward = targetPos - base.transform.position;
		forward.y = 0f;
		base.transform.forward = forward;
		m_AnimationComponent.PlayAnim(anim);
		while (m_DTime < 1f)
		{
			m_DTime += Time.smoothDeltaTime;
			m_YSpeed.y = -10f * m_DTime;
			base.transform.position += (m_InitSpeed + m_YSpeed) * Time.smoothDeltaTime;
			yield return null;
		}
		m_AnimationComponent.PlayAnim("idle");
	}

	protected override void OnDestroy()
	{
		if (AutomatScriptManager.Instance != null)
		{
			AutomatScriptManager.Instance.RemoveScript(m_NpcEntity);
		}
		MiniMapTable.Instance.ShowLocatable(base.m_Entity.guid, isShow: false);
		m_AutomatAIScript = null;
		if (base.m_Entity.m_Revenge)
		{
			WorldManager.Instance.m_PlayerEntity.Revenging = false;
			if (PlayerController.Instance != null)
			{
				PlayerController.Instance.revengerEntity = null;
			}
		}
		base.m_Entity.m_Revenge = false;
		if (base.m_Entity.m_NpcPrototype == null)
		{
			return;
		}
		NpcPrototype.NPC_SUB_TYPE npcSubType = base.m_Entity.m_NpcPrototype.NpcSubType;
		if (base.m_Entity.m_NpcPrototype != null && (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN_N))
		{
			long xiulianDianSfxId = base.m_Entity.m_XiulianDianSfxId;
			if (xiulianDianSfxId != -1 && EffectManager.Instance.GetEffectProxy(xiulianDianSfxId) != null && EffectManager.Instance.GetEffectProxy(xiulianDianSfxId).name.Equals("sfx_maps_wu"))
			{
				EffectManager.Instance.RemoveEffect(xiulianDianSfxId);
			}
		}
		if (base.m_Entity.m_NpcPrototype != null && m_WoDianObj != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TUFEIWODIAN)
		{
			UnityEngine.Object.Destroy(m_WoDianObj);
		}
		if (m_AutomatAIScript != null)
		{
			m_AutomatAIScript.OnDestroy();
			m_AutomatAIScript = null;
		}
		if (m_AutomatChatScript != null)
		{
			m_AutomatChatScript.OnDestroy();
			m_AutomatChatScript = null;
		}
		base.OnDestroy();
	}

	public override void Init(UnitEntity entity)
	{
		base.Init(entity);
		m_NpcEntity = entity as NpcEntity;
		if (m_NpcEntity.IsJailNpc() && m_NpcEntity.m_JailNpcId > 0)
		{
			Singleton<JailManager>.Instance.JoinJailState(base.guid, m_NpcEntity.m_JailNpcId);
		}
	}

	private IEnumerator ConfigComponentAsync()
	{
		using (s_ConfigComponentAsync.Auto())
		{
			if (!m_NpcEntity.m_InitComponent)
			{
				m_NpcEntity.InitNpcStorage();
				yield return null;
				m_NpcEntity.InitNpcBag();
				yield return null;
				m_NpcEntity.InitNpcEquip();
				yield return null;
				m_NpcEntity.InitNpcSpell();
				yield return null;
				m_NpcEntity.InitNpcFight();
				yield return null;
				m_NpcEntity.InitChongWuFightSpell();
				yield return null;
				m_NpcEntity.InitNpcAtt();
				yield return null;
				m_NpcEntity.InitNpcSpawnPointShenBing();
				yield return null;
				m_NpcEntity.InitNpcStunt();
				yield return null;
				m_NpcEntity.InitNpcEntrust();
				yield return null;
				m_NpcEntity.InitNpcTalents();
				yield return null;
				m_NpcEntity.InitNpcMystique();
				yield return null;
				if (m_NpcEntity.m_AttriManager != null)
				{
					m_NpcEntity.m_AttriManager.ResetFieldFull();
				}
				if (m_NpcEntity.IsRandomNpc())
				{
					m_NpcEntity.needRandomRefresh = false;
				}
			}
			m_NpcEntity.m_InitComponent = true;
			ConfigComponentFinished();
		}
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_SCENE || m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Jail)
		{
			layerBaseLayer = LayerManager.layerDefault;
		}
		InitFromEntity();
		if (m_NpcEntity.IsRandomNpc() && m_NpcEntity.m_InitComponent)
		{
			AttriManager attriManager = m_NpcEntity.m_AttriManager;
			if (attriManager != null && attriManager.GetAttriResult(AttriType.FieldJingLi, reCal: false) == 0)
			{
				m_NpcEntity.m_InitComponent = false;
			}
		}
		m_NpcEntity.InitComponent();
		if (m_NpcEntity.IsRandomNpc())
		{
			AttriManager attriManager2 = m_NpcEntity.m_AttriManager;
			if (attriManager2 != null && attriManager2.GetAttriResult(AttriType.FieldJingLi) == 0)
			{
				m_NpcEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, 1);
			}
		}
		ConfigComponentFinished();
	}

	private void ConfigComponentFinished()
	{
		m_NpcEntity.InitLoad();
		if (m_NpcEntity.m_NpcPrototypeBase != null)
		{
			string defaultAnim = m_NpcEntity.m_NpcPrototype.defaultAnim;
			if (!Tools.IsStrAvailable(defaultAnim) || defaultAnim == "idle")
			{
				if (NpcXiuXianAnim.GetInfoById(m_NpcEntity.m_NpcPrototypeBase.id) != null && Tools.IsStrAvailable(base.m_Entity.m_NpcPrototype.bubblegroupid))
				{
					m_NpcXiuXianAnimComponent = new NpcXiuXianAnimComponent(this);
				}
				else if (m_AnimationComponent != null)
				{
					m_AnimationComponent.PlayAnim("idle");
				}
			}
			NpcEnvironmentSound infoById = NpcEnvironmentSound.GetInfoById(m_NpcEntity.m_NpcPrototypeBase.id);
			if (infoById != null && Tools.IsStrAvailable(infoById.sound))
			{
				m_NpcEnvironmentComponent = new NpcEnvironmentComponent(this);
			}
		}
		if (m_NpcEntity.IsPatrolNpc())
		{
			m_NpcPatrolComponent = new NpcPatrolComponent(this);
		}
		m_AutomatAIScript = new AutomatScript(m_NpcEntity);
		m_AutomatChatScript = new AutomatScript(m_NpcEntity);
		m_AutomatChatScript.m_ScriptType = AutomatScript.ScriptType.ST_NPC_CHAT;
		m_AutomatPatroScript = new AutomatScript(m_NpcEntity);
		if (base.m_Entity.m_NpcPrototype != null && base.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
		{
			InitCharacterController();
		}
		int aiScript = m_NpcEntity.m_NpcPrototype.aiScript;
		switch (aiScript)
		{
		case 2157:
		case 2493:
			m_AutomatPatroScript.LoadAutomat((uint)aiScript);
			if (base.m_Entity.m_NeedSaveScript.ContainsKey(aiScript) && !string.IsNullOrEmpty(base.m_Entity.m_NeedSaveScript[aiScript]))
			{
				m_AutomatPatroScript.JumpState(base.m_Entity.m_NeedSaveScript[aiScript]);
				base.m_Entity.m_NeedSaveScript[aiScript] = "";
			}
			break;
		default:
			if (TeamManager.Instance.IsPlayerTeamID(base.m_Entity.m_TeamId))
			{
				m_AutomatAIScript.LoadAutomat(9999999L);
			}
			else
			{
				m_AutomatAIScript.LoadAutomat((uint)aiScript);
			}
			if (base.m_Entity.m_NeedSaveScript.ContainsKey(aiScript) && !string.IsNullOrEmpty(base.m_Entity.m_NeedSaveScript[aiScript]))
			{
				m_AutomatAIScript.JumpState(base.m_Entity.m_NeedSaveScript[aiScript]);
				base.m_Entity.m_NeedSaveScript[aiScript] = "";
			}
			break;
		case 0:
			break;
		}
		int chatScript = m_NpcEntity.m_NpcPrototype.chatScript;
		if (base.m_Entity.m_NeedSaveScript.ContainsKey(chatScript) && !string.IsNullOrEmpty(base.m_Entity.m_NeedSaveScript[chatScript]))
		{
			m_AutomatChatScript.LoadAutomat((uint)chatScript);
			m_AutomatChatScript.JumpState(base.m_Entity.m_NeedSaveScript[chatScript]);
			base.m_Entity.m_NeedSaveScript[chatScript] = "";
		}
		ConfigShow();
		if (base.m_Entity.m_AttriManager != null)
		{
			base.m_Entity.m_AttriManager.ResetFieldFull();
		}
		m_NpcEntity.ApplyTalents();
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Build)
		{
			(m_NpcEntity as BuildEntity)?.InitBuildInfo();
		}
	}

	private void CheckControllerPos(ref Vector3 pos)
	{
		bool flag = false;
		if (m_NpcEntity.IsRandomNpc() && WorldManager.IsOnWater(pos, 0.9f))
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		long closestPointIndex = WayPoint.GetClosestPointIndex(pos);
		if (closestPointIndex == -1)
		{
			closestPointIndex = WayPoint.GetClosestPointIndex(pos, 3);
		}
		if (WayPoint.mTemplateList.TryGetValue(closestPointIndex, out var value))
		{
			pos = value.position;
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"npc {base.guid} reset pos success : {pos}");
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError($"npc {base.guid} reset pos failed : {pos}");
		}
	}

	public void ConfigShow()
	{
		Vector3 zero = Vector3.zero;
		zero = ((m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX) ? new Vector3(m_NpcEntity.m_NpcPrototype.x, m_NpcEntity.m_NpcPrototype.y, m_NpcEntity.m_NpcPrototype.z) : ((m_NpcEntity.spawnPointChild == null) ? new Vector3(m_NpcEntity.m_NpcPrototype.x, m_NpcEntity.m_NpcPrototype.y, m_NpcEntity.m_NpcPrototype.z) : new Vector3(m_NpcEntity.spawnPointChild.x, m_NpcEntity.spawnPointChild.y, m_NpcEntity.spawnPointChild.z)));
		float y = m_NpcEntity.m_NpcPrototype.o;
		m_entity = WorldManager.Instance.GetEntity(base.m_Entity.guid) as NpcEntity;
		if (base.m_Entity != null)
		{
			SetObjectActive(base.m_Entity.isActive);
			if (base.m_Entity.mbSaveMapPos)
			{
				zero = base.m_Entity.savePos;
				y = base.m_Entity.saveAngleY;
			}
		}
		CheckControllerPos(ref zero);
		base.Rotation = Quaternion.Euler(base.Rotation.eulerAngles.x, y, base.Rotation.eulerAngles.z);
		SetPosition(zero, findFhy: false);
		m_comparerob_origin_pos = zero;
		if (mbNeedLoadMesh() && m_NpcEntity.m_NpcPrototypeBase != null)
		{
			NpcPrototypeBase npcPrototypeBase = null;
			if (m_NpcEntity.modelClothesId > 0)
			{
				npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcEntity.modelClothesId);
			}
			if (npcPrototypeBase == null)
			{
				npcPrototypeBase = m_NpcEntity.m_NpcPrototypeBase;
			}
			m_MeshComponent.LoadMesh((uint)npcPrototypeBase.modelid);
			m_MeshComponent.LoadHead((uint)NpcPrototypeBase.GetHead(npcPrototypeBase.id));
			m_MeshComponent.LoadHair((uint)NpcPrototypeBase.GetHair(npcPrototypeBase.id));
			if (m_NpcEntity.m_itemStorage != null)
			{
				ItemEquip itemEquip = null;
				uint weaponId = m_NpcEntity.m_itemStorage.GetWeaponId(ref itemEquip);
				if (weaponId != 0)
				{
					if (itemEquip.subTypeId == 3)
					{
						m_NpcEntity.m_UnitController.m_FashionComponent.ShowWeapon(show: false);
						m_NpcEntity.m_UnitController.m_FashionComponent.SetWeaponAttach(0u);
					}
					else
					{
						m_MeshComponent.LoadWeapon(weaponId, itemEquip.dummyPoint);
					}
				}
				else
				{
					m_MeshComponent.LoadWeapon((uint)NpcPrototypeBase.GetWeapon(npcPrototypeBase.id));
				}
			}
		}
		if (realGuid != m_NpcEntity.m_NpcPrototype.id)
		{
			base.gameObject.name = "creature" + realGuid + "_" + m_NpcEntity.m_NpcPrototype.id;
		}
		else
		{
			base.gameObject.name = "NpcController" + m_NpcEntity.m_NpcPrototype.id;
		}
	}

	private bool mbNeedLoadMesh()
	{
		return true;
	}

	public void EnterTeamFight()
	{
		TeamManager.Instance.SetAllDeployPos();
		m_InTeamFight = true;
		if (m_AutomatFightScript == null)
		{
			m_AutomatFightScript = new AutomatScript(base.m_Entity);
			m_AutomatFightScript.LoadAutomat(10020L);
		}
		if (m_UnitHead != null)
		{
			m_UnitHead.ShowName(mbShow: true);
			m_UnitHead.RefreshHp(mbShow: true, (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp) * 1f / (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax), mbEnterFight: true);
			m_UnitHead.SetHideHpBar(hideHpbar: false);
		}
	}

	public void ExitTeamFight()
	{
		m_InTeamFight = false;
		if (!m_NpcEntity.m_bDead)
		{
			RecoverHp();
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
		}
		ExitFightScript();
		SetInSightCombat(set: false);
		if (m_UnitHead != null && !IsDead())
		{
			m_UnitHead.ShowName(mbShow: true);
			m_UnitHead.RefreshHp(mbShow: true, (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp) * 1f / (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax));
			m_UnitHead.SetHideHpBar(hideHpbar: false);
		}
		UpdateFollow();
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
	}

	public void RecoverHp()
	{
		float num = 1f;
		int attriResult = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		int attriResult2 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
		int attriResult3 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
		int attriResult4 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
		attriResult3 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult3 + (float)attriResult * num), 1, attriResult);
		attriResult4 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult4 + (float)attriResult2 * num), 1, attriResult2);
		base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult3);
		base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldMp, attriResult4);
	}

	public void EnterFight()
	{
		bool flag = base.m_Entity.isPlayerTemplate || base.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_ARCHITECTURE;
		if (m_AutomatFightScript == null && flag)
		{
			base.m_Entity.m_EnterFighgPos = base.transform.position;
			m_AutomatFightScript = new AutomatScript(base.m_Entity);
			if (base.m_Entity.isPlayerTemplate || base.m_Entity.IsRandomNpc())
			{
				m_AutomatFightScript.LoadAutomat(10010L);
			}
			else if (base.m_Entity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				m_AutomatFightScript.LoadAutomat(10010L);
			}
			else
			{
				m_AutomatFightScript.LoadAutomat(NpcFight.GetFightScript(m_NpcEntity.m_NpcFight));
			}
			if (m_UnitHead != null)
			{
				m_UnitHead.ShowName(mbShow: true);
				m_UnitHead.RefreshHp(mbShow: true, 1f, mbEnterFight: true);
				m_UnitHead.SetHideHpBar(hideHpbar: true);
			}
		}
	}

	public override void OnDead(UnitController attacker, bool pkResult = false)
	{
		using (s_OnDead.Auto())
		{
			using (s_OnDead_Cleanup.Auto())
			{
				RemoveFlySword();
				m_MoveComponent.StopFindWay(playAnim: false);
				m_MoveComponent.StopMoveRotate(playAnim: false);
				ExitFightScript();
			}
			if (base.m_Entity.isHSLJNpc)
			{
				Singleton<HuaShanLunJianManager>.Instance.OnDead(base.m_Entity);
				base.m_Entity.SetDead(isDead: true);
				Dead(attacker);
				return;
			}
			if ((base.m_Entity.m_NpcPrototype.npcAttribute & 0x10) != 0 && MonoSingleton<UpdateBossHP>.Instance.guid == base.m_Entity.guid)
			{
				MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
			}
			Singleton<MenPaiWarManager>.Instance?.OnNpcDead(base.m_Entity);
			using (s_OnDead_TeamHandling.Auto())
			{
				if (TeamManager.Instance.IsInPlayerTeam(base.m_Entity.guid))
				{
					base.m_Entity.SetDead(isDead: true);
					StopAllMove();
					StopMove();
					ExitTeamFight();
					if (TeamManager.Instance.IsPlayerMailTempTeam(base.m_Entity.guid))
					{
						TeamManager.Instance.RemovePlayerMailTempTeam(base.m_Entity.guid);
					}
					else if (TeamManager.Instance.IsInPlayerTempTeam(base.m_Entity.guid))
					{
						TeamManager.Instance.RemoveTeamMember(base.m_Entity.m_TeamId, base.m_Entity.guid);
					}
					else
					{
						TeamManager.Instance.OnPlayerMemberDead(this);
					}
					return;
				}
			}
			MenPaiEntity menPai = base.m_Entity.GetMenPai();
			if (menPai != null && menPai.CheckNpcJoinWork(base.m_Entity.guid, checkTiaoZhan: false) && menPai.SoldierManager.IsJoinWarNpc(base.m_Entity.guid))
			{
				base.m_Entity.savePos = menPai.ShiLiInfo.battlePos;
				base.m_Entity.m_TeamId = 0L;
				base.m_Entity.isActive = false;
				base.m_Entity.m_CanDead = false;
			}
			if (attacker != null && PlayerController.Instance != null)
			{
				NpcController npcController = attacker as NpcController;
				if (npcController != null && TeamManager.Instance.IsPlayerTeamID(npcController.m_Entity.m_TeamId))
				{
					attacker = PlayerController.Instance;
				}
			}
			using (s_OnDead_Loot.Auto())
			{
				if (!base.m_Entity.m_CompareWithPlayer || (base.m_Entity.m_TiaoZhanByPlayer && !pkResult))
				{
					try
					{
						if (Singleton<BuYeJingManager>.Instance.IsAuctionRobQuestNpc(m_entity.guid))
						{
							List<long> auctionRobQuestItems = Singleton<BuYeJingManager>.Instance.GetAuctionRobQuestItems(m_entity.guid);
							foreach (UIItemData allItem in m_NpcEntity.m_itemStorage.GetAllItems(IncEqu: false))
							{
								if (allItem is Item item && auctionRobQuestItems.Contains(item.m_pProtoId))
								{
									WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1).CreateData(item);
									m_NpcEntity.m_itemStorage.RemoveItem(item, 1);
								}
							}
						}
						LootMgr.Instance.NpcLootItemsByGroupId(base.m_Entity.guid, attacker.guid);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
				else if (WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(base.m_Entity.guid) && attacker != null && !pkResult)
				{
					Item randomOneItem = base.m_Entity.m_itemStorage.GetRandomOneItem(IncEqu: true);
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(randomOneItem.GetItemPro().itemId, 1);
				}
			}
			using (s_OnDead_DeadOrWin.Auto())
			{
				if (WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(base.m_Entity.guid))
				{
					if (attacker != null && !pkResult && base.m_Entity.m_CanDead && !base.m_Entity.m_bDead)
					{
						WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.DanShi, 1);
						base.m_Entity.SetDead(isDead: true);
						Dead(attacker);
					}
					else
					{
						int attriResult = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
						base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult);
						base.m_Entity.m_CanInteract = true;
						Win(attacker, pkResult);
					}
				}
				else if (base.m_Entity.m_CanDead && !base.m_Entity.m_bDead)
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.DanShi, 1);
					base.m_Entity.SetDead(isDead: true);
					Dead(attacker);
				}
				else
				{
					int attriResult2 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
					base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult2);
					base.m_Entity.m_CanInteract = true;
					Win(attacker, pkResult);
				}
			}
			using (s_OnDead_AttackerPlayer.Auto())
			{
				if (attacker == PlayerController.Instance)
				{
					TriggerTipManager.CheckTriggerID(TipItemTriggerType.KillUnit, base.m_Entity.protoGuid);
					PlayerController.Instance.m_bOutOfCombatCheckTime = 0f;
					if (WorldManager.Instance.m_PlayerEntity.m_IsInBuKuaiZhuiSha && WorldManager.Instance.m_PlayerEntity.m_BuKuaiNpcIds.Contains(base.guid))
					{
						WorldManager.Instance.m_PlayerEntity.m_BuKuaiNpcIds.Remove(base.guid);
					}
				}
			}
			using (s_OnDead_PostActions.Auto())
			{
				base.m_Entity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
				long npcGuid = base.m_Entity.guid;
				AppGame.Instance.WaitTimeDo(2.5f, delegate
				{
					if (WorldManager.Instance.m_Dir.TryGetValue(npcGuid, out var value))
					{
						(value as NpcController).ExitFight();
					}
				});
				base.m_Entity.m_CanDead = true;
				RemoveDebuff();
				WorldManager.Instance.m_PlayerEntity.m_Quest.SaveBattleQuest(base.m_Entity.guid, WorldManager.Instance.m_PlayerEntity.guid);
			}
		}
	}

	public override void SetInSightCombat(bool set, bool enterCombat = true)
	{
		base.SetInSightCombat(set);
		if (!m_NpcEntity.isPlayerTemplate)
		{
			if (m_NpcEntity.m_NpcPrototype.miscValue3 == 2 && !IsInSightCombat())
			{
				m_FashionComponent.ShowWeapon(show: false);
			}
			else
			{
				m_FashionComponent.ShowWeapon(show: true);
			}
			if (!set)
			{
				PlayerController.Instance.CheckAndOutOfCombat();
			}
		}
	}

	public void ExitFightScript()
	{
		AutomatScriptManager.Instance.RemoveScriptByParent(m_AutomatFightScript);
		m_AutomatFightScript = null;
	}

	public void ExitFight()
	{
		m_AnimationComponent.BreakPrimAnm();
		m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		ExitFightScript();
		base.m_Entity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
		SetInSightCombat(set: false);
		if (base.m_Entity.m_CompareWithPlayer)
		{
			LeaveCompare();
		}
		else if (base.m_Entity.m_Revenge && WorldManager.Instance.m_PlayerEntity.Revenging)
		{
			EnterLeaveRevengeState();
		}
		else if (m_ExitFightNotResetPos)
		{
			m_ExitFightNotResetPos = false;
		}
		else if (base.m_Entity.m_EnterFighgPos != Vector3.zero)
		{
			base.transform.position = base.m_Entity.m_EnterFighgPos;
		}
		PlayerController.Instance.ResetAttackTargetFromUnitController(this);
		if (m_UnitHead != null && !IsDead())
		{
			m_UnitHead.ShowName(mbShow: true);
			m_UnitHead.RefreshHp();
			m_UnitHead.RefreshHp(mbShow: false);
		}
		MPEventManager.Instance.AddNewEventSingle(MPETypes.UPDATE_HEADBUFF);
	}

	public bool CanClick()
	{
		if (CinematicManager.Instance != null)
		{
			if (CinematicManager.Instance.isPlay)
			{
				return false;
			}
			if (CinematicManager.Instance.IsPlayingCinematic())
			{
				return false;
			}
		}
		if (PlayerController.Instance == null)
		{
			return false;
		}
		if ((double)base.DisToPlayer > 6.5)
		{
			return false;
		}
		if (m_AutomatAIScript != null && !m_AutomatAIScript.m_bUpdateable)
		{
			return true;
		}
		if (isRandomEvents)
		{
			RandomEventsStorage.DispatchOnCheckRandomEventState(this);
			return false;
		}
		return m_bCanClick;
	}

	public override void SetObjectActive(bool active)
	{
		m_MeshComponent.SetObjectActive(active);
		if (m_entity.isActive != active)
		{
			m_entity.isActive = active;
		}
	}

	public void InitFromEntity()
	{
		if (WorldManager.Instance.HasEntity(realGuid))
		{
			m_entity = WorldManager.Instance.FindEntityInDir(realGuid) as NpcEntity;
			base.m_Entity.m_Controller = this;
			if (base.m_Entity.m_itemStorage != null)
			{
				base.m_Entity.m_itemStorage.InitCurSavedEquipItem();
			}
			base.transform.position = base.m_Entity.savePos;
			if (base.m_Entity.mbSaveMapPos)
			{
				base.transform.eulerAngles = new Vector3(0f, base.m_Entity.saveAngleY, 0f);
			}
		}
		if (m_NpcEntity == null || m_NpcEntity.m_NpcPrototype == null)
		{
			return;
		}
		NpcPrototype infoById = NpcPrototype.GetInfoById(m_NpcEntity.m_NpcPrototype.id);
		if (infoById != null)
		{
			if (base.m_Entity == null)
			{
				NpcEntity entity = EntityFactory.CreateEntity(realGuid, m_NpcEntity.m_NpcPrototype.id) as NpcEntity;
				m_entity = entity;
				base.m_Entity.m_Controller = this;
				base.transform.position = base.m_Entity.savePos;
			}
			else if (infoById.checkPos && !TeamManager.Instance.IsInPlayerTeam(base.guid) && !base.m_Entity.isHSLJNpc)
			{
				base.m_Entity.savePos = new Vector3(infoById.x, infoById.y, infoById.z);
				base.transform.position = base.m_Entity.savePos;
			}
		}
	}

	public override bool CanHideLayer()
	{
		NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcEntity.m_NpcPrototype.NpcSubType;
		if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION)
		{
			return false;
		}
		if (base.m_Entity.m_NpcPrototype != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
		{
			return false;
		}
		if (base.m_Entity.m_NpcPrototype != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FuBen)
		{
			return false;
		}
		if (m_NpcEntity is BuildEntity)
		{
			return false;
		}
		return true;
	}

	public override void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		using (s_LoadBodyComplete.Auto())
		{
			if (obj == null)
			{
				return;
			}
			base.LoadBodyComplete(obj, _customParams);
			CapsuleCollider componentInChildren = base.gameObject.GetComponentInChildren<CapsuleCollider>();
			if (m_NpcEntity.isPlayerTemplate)
			{
				m_LoadBodyComplete = true;
				string curAnim = m_AnimationComponent.GetCurAnim();
				m_AnimationComponent.ReInit(STATE_ID.STATE_ID_NONE);
				m_AnimationComponent.PlayAnim(curAnim);
				SetAnimatorInfo();
				if (base.m_Entity.m_SpellManager != null)
				{
					base.m_Entity.m_SpellManager.OnLoadCompleteSpellAvaiable();
				}
				return;
			}
			base.gameObject.transform.localScale = new Vector3(m_NpcEntity.m_NpcPrototype.scale, m_NpcEntity.m_NpcPrototype.scale, m_NpcEntity.m_NpcPrototype.scale);
			if ((m_NpcEntity.m_NpcPrototype.scale > 1.0001f || m_NpcEntity.m_NpcPrototype.scale < 0.999f) && componentInChildren != null)
			{
				componentInChildren.height *= m_NpcEntity.m_NpcPrototype.scale;
				componentInChildren.radius *= m_NpcEntity.m_NpcPrototype.scale;
			}
			if (m_NpcEntity.m_NpcPrototype.miscValue3 == 2 && !IsInSightCombat())
			{
				m_FashionComponent.ShowWeapon(show: false);
			}
			else
			{
				m_FashionComponent.ShowWeapon(show: true);
			}
			string defaultAnim = m_NpcEntity.m_NpcPrototype.defaultAnim;
			if (Tools.IsStrAvailable(defaultAnim))
			{
				if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Team.IsInTrail(base.m_Entity.guid))
				{
					m_AnimationComponent.ReInit();
				}
				else
				{
					m_AnimationComponent.ReInit(STATE_ID.ACTION_STATE_IDLE1);
				}
				m_AnimationComponent.PlayAnim(defaultAnim, 0f, 0.99f);
			}
			else
			{
				m_AnimationComponent.ReInit();
				m_AnimationComponent.EnterState(m_AnimationComponent.GetCurState(), forceSetState: true);
			}
			SetAnimatorInfo();
			if (m_MeshComponent.m_LoadBodyMeshCount <= 0)
			{
				NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcEntity.m_NpcPrototype.NpcSubType;
				switch (npcSubType)
				{
				case NpcPrototype.NPC_SUB_TYPE.NST_NPC:
				case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START:
					if (Tools.IsStrAvailable(base.m_Entity.saveAnim) && !defaultAnim.Equals(base.m_Entity.saveAnim) && !defaultAnim.Equals("dead"))
					{
						m_AnimationComponent.ClearPrimAnm();
						m_AnimationComponent.ClearSecondAnm();
						m_AnimationComponent.PlayAnim(base.m_Entity.saveAnim, 0f, 0.99f, base.m_Entity.saveAnimSpeed);
					}
					break;
				case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
					m_nSfxEffect = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_caijiwu", m_MeshComponent.m_MeshObject, follow: true);
					break;
				case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
					m_nSfxEffect = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_lizi", m_MeshComponent.m_MeshObject, follow: true);
					Tools.SetLayer(m_MeshComponent.m_MeshObject, LayerManager.layerDefault);
					break;
				case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
					if (!(base.m_Entity is TreasureEntity treasureEntity))
					{
						break;
					}
					if (treasureEntity.m_nOpenedTimes == 0)
					{
						m_nSfxEffect = EffectManager.Instance.PlayEffect(this, "sfx_3501_tongyong_xiangzi", m_MeshComponent.m_MeshObject, follow: true);
						Transform effectTransform = EffectManager.Instance.GetEffectTransform(m_nSfxEffect);
						if (effectTransform != null)
						{
							effectTransform.localScale = Vector3.one * 0.55f;
						}
					}
					else
					{
						m_AnimationComponent.PlayAnim("open", 0f, 0.99f);
					}
					break;
				case NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat:
					if ((m_NpcEntity.m_NpcPrototype.npcAttribute & 0x200) == 0)
					{
						m_nSfxEffect = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_lizi", m_MeshComponent.m_MeshObject, follow: true);
					}
					break;
				case NpcPrototype.NPC_SUB_TYPE.NST_DaZuo:
					if ((m_NpcEntity.m_NpcPrototype.npcAttribute & 0x200) == 0)
					{
						m_nSfxEffect = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_lizi", m_MeshComponent.m_MeshObject, follow: true);
					}
					break;
				default:
					if (base.m_Entity.m_NpcPrototype != null && (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN_N))
					{
						long xiulianDianSfxId = base.m_Entity.m_XiulianDianSfxId;
						if (xiulianDianSfxId == -1 || EffectManager.Instance.GetEffectProxy(xiulianDianSfxId) == null || !EffectManager.Instance.GetEffectProxy(xiulianDianSfxId).name.Equals("sfx_maps_wu"))
						{
							base.m_Entity.m_XiulianDianSfxId = EffectManager.Instance.PlayEffect2(this, "sfx_maps_wu", m_MeshComponent.m_MeshObject, follow: true);
						}
					}
					else if (base.m_Entity.m_NpcPrototype != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TUFEIWODIAN)
					{
						if (m_WoDianObj == null)
						{
							if (string.IsNullOrEmpty(base.m_Entity.m_WoDianObjName))
							{
								base.m_Entity.m_WoDianObjName = Tools.WODIAN_NAMES[UnityEngine.Random.Range(0, Tools.WODIAN_NAMES.Length)];
							}
							GameObject value = null;
							if (!m_LoadedWoDianObj.TryGetValue(base.m_Entity.m_WoDianObjName, out value))
							{
								value = Resources.Load<GameObject>(base.m_Entity.m_WoDianObjName);
								m_LoadedWoDianObj[base.m_Entity.m_WoDianObjName] = value;
							}
							if (value != null)
							{
								m_WoDianObj = UnityEngine.Object.Instantiate(value, base.transform);
								m_WoDianObj.transform.position = base.transform.position;
							}
						}
					}
					else if (base.m_Entity.m_NpcPrototype != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
					{
						Tools.SetLayer(base.gameObject.transform.GetChild(0).GetChild(0).gameObject, LayerManager.layerDefault);
						GameObject gameObject = null;
						MeshFilter meshFilter = base.gameObject.transform.FindFirstComponentInChildren<MeshFilter>();
						MeshRenderer meshRenderer = base.gameObject.transform.FindFirstComponentInChildren<MeshRenderer>();
						if (meshRenderer != null && gameObject == null)
						{
							gameObject = meshRenderer.gameObject;
						}
						if (meshFilter != null && gameObject == null)
						{
							gameObject = meshFilter.gameObject;
						}
						if (gameObject == null)
						{
							gameObject = base.gameObject.transform.GetChild(0).GetChild(0).GetChild(0)
								.gameObject;
						}
						if (gameObject != null)
						{
							Tools.SetLayer(gameObject, LayerManager.layerDemolish);
							gameObject.GetOrAddComponent<Demolish>();
							demolishObj = gameObject;
							base.gameObject.transform.localScale = Vector3.one;
						}
					}
					else if (base.m_Entity.m_NpcPrototype != null && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FuBen)
					{
						GameObject obj2 = new GameObject("FuBenGo");
						obj2.transform.SetParent(base.transform);
						obj2.transform.localPosition = Vector3.zero;
						Tools.SetLayer(obj2, LayerManager.layerCharactor);
						BoxCollider orAddComponent = obj2.GetOrAddComponent<BoxCollider>();
						orAddComponent.isTrigger = true;
						orAddComponent.size = new Vector3(30f, 4f, 30f);
						ColliderTriggerHook orAddComponent2 = obj2.GetOrAddComponent<ColliderTriggerHook>();
						orAddComponent2.mOnTriggerEnter = OnFuBenEnterTrigger;
						orAddComponent2.mOnTriggerExit = OnFuBenExitTrigger;
					}
					break;
				}
				if (!base.m_Entity.saveMoving && (base.m_Entity.saveAnim.Equals("run") || base.m_Entity.saveAnim.Equals("walk")))
				{
					m_AnimationComponent.BreakPrimAnm();
					m_AnimationComponent.PlayAnim("idle");
				}
				else if (base.m_Entity.saveMoving)
				{
					AutoFindWay(base.m_Entity.saveMovingPos, 0.1f, base.m_Entity.saveMovingSpeed, null, base.m_Entity.saveMovingState, frontFace: true, "", playAnim: true, skipLoadingSceneCheck: true);
				}
				if (!base.m_Entity.m_InitCantBeAttack)
				{
					if ((m_NpcEntity.m_NpcPrototype.npcAttribute & 2) != 0)
					{
						EnterFight();
					}
					if (base.m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
					{
						EnterFight();
					}
				}
				else
				{
					base.m_Entity.m_InitCantBeAttack = false;
					base.m_Entity.m_NeedUpdateUnitheadMatk = true;
				}
				LoadSavedScript();
				if (m_NpcEntity.m_FollowNpcId > 0)
				{
					FollowNpc(m_NpcEntity.m_FollowNpcId);
				}
				m_LoadBodyComplete = true;
				if (m_NpcEntity.m_SpellManager != null && base.m_Entity.m_SpellManager != null)
				{
					base.m_Entity.m_SpellManager.OnLoadCompleteSpellAvaiable();
				}
				SetMagicaCloth(GameSaving.Instance.m_OpenMagicCloth == 1);
			}
			else
			{
				m_LoadBodyComplete = false;
			}
			if (m_NpcPatrolComponent != null)
			{
				m_NpcPatrolComponent.EnterPatrol();
			}
		}
	}

	private void LoadSavedScript()
	{
		if (base.m_Entity.m_NeedSaveScript.Count <= 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, string> item in base.m_Entity.m_NeedSaveScript.Where((KeyValuePair<int, string> e) => !string.IsNullOrEmpty(e.Value)))
		{
			if (item.Key != m_NpcEntity.m_NpcPrototype.aiScript && item.Key != m_NpcEntity.m_NpcPrototype.chatScript)
			{
				AutomatScriptManager.Instance.ExeScript((uint)item.Key, base.m_Entity, AutomatScript.ScriptType.ST_NONE)?.JumpState(item.Value);
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			if (base.m_Entity.m_NeedSaveScript.ContainsKey(item2))
			{
				base.m_Entity.m_NeedSaveScript[item2] = "";
			}
		}
	}

	public override void OnMouseClick()
	{
		if (DragButton.Instance != null)
		{
			DragButton.Instance.Reset();
		}
		if (AutomatScriptManager.Instance.IsExePostFuctionScript() || !WorldManager.Instance.postScriptExecuted || !CanClick())
		{
			return;
		}
		switch (m_NpcEntity.m_NpcPrototype.NpcSubType)
		{
		case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
			OnClickMine();
			return;
		case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
			OnClickTreasure();
			return;
		}
		if (m_NpcEntity.m_NpcPrototype.npcAttribute == 2)
		{
			PlayerController.Instance.ShowChoosedEffect(m_NpcEntity.guid, display: true, force: true);
			FaceToHero();
		}
		else
		{
			OnClickNpc();
		}
	}

	public void OpenBox(float percentage = 10000f)
	{
		if (!(base.m_Entity is TreasureEntity treasureEntity))
		{
			return;
		}
		if (treasureEntity.m_nOpenedTimes == 0)
		{
			List<long> list = NpcPrototype.GetlootGroupIds(base.m_Entity.m_NpcPrototype.id);
			LootMgr.Instance.LootItemsByGroupId(list[0], percentage);
			foreach (KeyValuePair<int, CaijiTalk> mTemplate in CaijiTalk.mTemplateList)
			{
				if (mTemplate.Value.groupid == list[0] && mTemplate.Value.chatlangid != 0 && LootMgr.Instance.m_LastLootItemList.Contains(mTemplate.Value.itemid) && WorldManager.Instance.m_PlayerEntity.m_Team.HavePlayer(mTemplate.Value.npcid))
				{
					(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowTargetNpcTalk(mTemplate.Value.chatlangid, mTemplate.Value.nameid, mTemplate.Value.moduleId);
					break;
				}
			}
			treasureEntity.AddOpenedTimes();
			treasureEntity.bWaitForOpen = false;
			EffectManager.Instance.RemoveEffect(m_nSfxEffect);
			m_AnimationComponent.PlayAnim("open");
			MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(treasureEntity.guid);
		}
		else if (treasureEntity.m_nOpenedTimes == 1 && m_NpcEntity.m_NpcPrototype.miscValue != 0)
		{
			treasureEntity.AddOpenedTimes();
			AutomatScriptManager.Instance.ExeScript((uint)m_NpcEntity.m_NpcPrototype.miscValue, m_NpcEntity, AutomatScript.ScriptType.ST_NONE);
		}
	}

	public void OnClickTreasure()
	{
		if (m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX)
		{
			OpenBox();
			AudioController.PlayBtn("system_kaibaoxiang");
		}
	}

	public void OnClickMine()
	{
		if (m_NpcEntity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MINE)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFreeBagSlotCount() == 0)
		{
			HintUILayer.Instance.PopMsgBox(Stringlang.GetStr(1000L));
			return;
		}
		int num = 1;
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NongXue);
		float stuntEffectValue = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.CaiJiGetCountAdd1, attriResult);
		if ((float)UnityEngine.Random.Range(0, 10000) < stuntEffectValue * 10000f)
		{
			num++;
		}
		stuntEffectValue = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.CaiJiGetCountAdd2, attriResult);
		if ((float)UnityEngine.Random.Range(0, 10000) < stuntEffectValue * 10000f)
		{
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			if (m_NpcEntity.m_MineGetItemId > 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_NpcEntity.m_MineGetItemId, 1);
				continue;
			}
			List<long> list = NpcPrototype.GetlootGroupIds(m_NpcEntity.m_NpcPrototype.id);
			LootMgr.Instance.LootItemsByGroupId(list[0]);
		}
		int num2 = 1 - Mathf.RoundToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Jinglixiaohao_Caiji, attriResult) * (float)attriResult);
		if (num2 <= 0)
		{
			num2 = 0;
		}
		if (num2 != 0)
		{
			PlayerController.Instance.OnVigorChanged(-num2);
		}
		EffectManager.Instance.RemoveEffect(m_nSfxEffect);
		WorldManager.Instance.RemoveEntity(m_NpcEntity.guid);
		if (WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Count > 0)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Peek());
			if (itemPrototype.type == 3 && itemPrototype.subType == 2)
			{
				WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(success: true, AttriType.NongXue);
			}
			else if (itemPrototype.type == 3 && itemPrototype.subType == 3)
			{
				WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(success: true, AttriType.NongXue);
			}
		}
		if (m_NpcEntity != null && m_NpcEntity.spawnPointChild != null && !PlayerController.Instance.m_PlayerEntity.m_MinedOrCaiJiSpawnPointId.Contains(m_NpcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.id))
		{
			PlayerController.Instance.m_PlayerEntity.m_MinedOrCaiJiSpawnPointId.Add(m_NpcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.id);
		}
	}

	public void OnClickNpc()
	{
		if (Singleton<YunBiaoManager>.Instance != null && YunBiaoManager.templateDict.ContainsKey(base.guid))
		{
			Singleton<YunBiaoManager>.Instance.OnInteractWithBiaoTeam(base.guid);
			return;
		}
		RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
		if (!roleInteract || !roleInteract.isWaitClose)
		{
			Singleton<NpcInteractionSystem>.Instance.InteractNPC = this;
			EnterChat();
			Chat();
		}
	}

	public void EnterChat(bool skipLook = false)
	{
		m_old_chat_state = m_AnimationComponent.GetCurState();
		if (m_AutomatAIScript != null)
		{
			if (m_AutomatAIScript.m_nScriptID > 0)
			{
				m_LastScriptName = m_AutomatAIScript.GetCurrentStateName();
				m_old_find_path = !m_MoveComponent.IsNavStop();
				if (m_old_find_path)
				{
					m_MoveComponent.Pause();
				}
				StopMoveAlongWayPoint();
			}
			m_AutomatAIScript.m_bUpdateable = false;
		}
		m_old_chat_quaternion = base.Rotation;
		NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcEntity.m_NpcPrototype.NpcSubType;
		if (!skipLook && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_MINE && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH && m_AnimationComponent != null && !m_AnimationComponent.GetCurAnim().Contains("dead"))
		{
			Vector3 position = PlayerController.Instance.Position;
			position.y = base.Position.y;
			base.transform.LookAt(position);
		}
		if (base.m_Entity.saveAnim == "" && m_AnimationComponent.GetCurAnim() != "dead" && (m_AnimationComponent.GetCurAnim() == "walk" || m_AnimationComponent.GetCurAnim() == "idle" || m_AnimationComponent.GetCurAnim() == "run") && !m_NpcEntity.m_Revenge)
		{
			m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
		if (NpcBubbleChatView.Instance != null)
		{
			NpcBubbleChatView.Instance.showBubble = false;
		}
		base.m_Entity.m_CanInteract = false;
		if (m_NpcPatrolComponent != null)
		{
			m_NpcPatrolComponent.ExitPatrol();
		}
	}

	public void LeaveChat()
	{
		if (this == null)
		{
			return;
		}
		base.m_Entity.m_CanInteract = true;
		if (m_NpcPatrolComponent != null)
		{
			m_NpcPatrolComponent.EnterPatrol();
		}
		if (!WayPointEventManager.Instance.wayPointEventGuidList.Contains(base.guid) && !base.m_Entity.m_Revenge && m_AutomatAIScript != null && canPatrol)
		{
			m_AutomatAIScript.m_bUpdateable = true;
		}
		if (m_AutomatAIScript != null && m_AutomatAIScript.m_nScriptID > 0)
		{
			m_AutomatAIScript.JumpState(m_LastScriptName);
			if (m_old_find_path)
			{
				m_MoveComponent.Resume();
			}
		}
		if (base.m_Entity.saveAnim != "dead")
		{
			if (m_AnimationComponent != null)
			{
				m_AnimationComponent.EnterState(m_old_chat_state);
			}
			if (m_old_chat_quaternion != Quaternion.identity)
			{
				base.Rotation = m_old_chat_quaternion;
				m_old_chat_quaternion = Quaternion.identity;
			}
		}
		if (NpcBubbleChatView.Instance != null)
		{
			NpcBubbleChatView.Instance.showBubble = true;
		}
	}

	public void EnterCompare(bool isTiaoZhan = false)
	{
		base.m_Entity.m_CompareWithPlayer = true;
		base.m_Entity.m_TiaoZhanByPlayer = isTiaoZhan;
		m_AnimationComponent.PlayAnim("spell_100_go");
		if (m_AutomatAIScript.m_nScriptID > 0)
		{
			m_LastScriptName = m_AutomatAIScript.GetCurrentStateName();
			if (!m_MoveComponent.IsNavStop())
			{
				if (m_MoveComponent.navPath != null)
				{
					m_EnterCompareDest = m_MoveComponent.navPath.EndPosition;
				}
				m_MoveComponent.StopFindWay();
			}
		}
		m_AutomatAIScript.m_bUpdateable = false;
		m_old_chat_state = m_AnimationComponent.GetCurState();
		LookAtTarget(PlayerController.Instance);
		m_comparerob_origin_pos = base.Position;
		if (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView != null)
		{
			Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.AddToRemoveList(base.guid);
		}
	}

	public void LeaveCompare(bool pkResult = false)
	{
		if (!base.m_Entity.m_CompareWithPlayer)
		{
			return;
		}
		PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID = 0L;
		base.m_Entity.m_CompareWithPlayer = false;
		m_MoveComponent.StopFindWay();
		m_AnimationComponent.EnterState(m_old_chat_state);
		if (m_AutomatAIScript.m_nScriptID > 0)
		{
			m_AutomatAIScript.JumpState(m_LastScriptName);
			if (m_EnterCompareDest != Vector3.zero)
			{
				m_MoveComponent.AutoFindWay(m_EnterCompareDest, 0.1f);
				m_EnterCompareDest = Vector3.zero;
			}
		}
		if (pkResult && !WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(base.m_Entity.guid) && !base.m_Entity.m_TiaoZhanByPlayer)
		{
			Singleton<XuanShangManager>.Instance.OnQieCuoFinished(base.guid, PlayerController.Instance.m_Entity.guid);
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if (npcChatView == null || npcChatView.IsClosed())
		{
			m_AutomatAIScript.m_bUpdateable = true;
		}
		PlayerController.Instance.compareTarget = null;
		if (!base.m_Entity.IsRandomNpc())
		{
			m_MoveComponent.AutoFindWay(m_comparerob_origin_pos, 0f, 0f, delegate
			{
				base.Rotation = m_old_chat_quaternion;
			});
		}
		base.m_Entity.m_TiaoZhanByPlayer = false;
		PlayerController.Instance.SetInSightCombat(set: false);
	}

	public void MoveToComparerOriginPos()
	{
		m_MoveComponent.AutoFindWay(m_comparerob_origin_pos, 0f, 0f, delegate
		{
			base.Rotation = m_old_chat_quaternion;
		});
	}

	public bool IsCompareWithPlayer()
	{
		return base.m_Entity.m_CompareWithPlayer;
	}

	public void EnterRobbed()
	{
		base.m_Entity.m_RobbedByPlayer = true;
		m_AnimationComponent.PlayAnim("spell_100_go");
		if (m_AutomatAIScript.m_nScriptID > 0)
		{
			m_LastScriptName = m_AutomatAIScript.GetCurrentStateName();
			m_MoveComponent.StopFindWay();
		}
		m_AutomatAIScript.m_bUpdateable = false;
	}

	public void LeaveRobbed()
	{
		using (sLeaveRobbed.Auto())
		{
			WorldManager.Instance.m_PlayerEntity.AddRobAndFoe(base.m_Entity);
			base.m_Entity.m_RobbedByPlayer = false;
			base.m_Entity.m_itemStorage.NpcBobbedSucByPlayer();
			int entitySectID = Singleton<SectSystem>.Instance.GetEntitySectID(base.guid);
			bool flag = Tools.IsStrAvailable(Singleton<MenPaiManager>.Instance.GetMenPaiEntity(entitySectID).m_MenPaiProptype.attri);
			if (entitySectID > 0 && entitySectID != 999 && flag)
			{
				Singleton<SectSystem>.Instance.ModifySetctHaoganToPlayer(entitySectID, -5);
			}
			RelationShipManager.Instance.OnRobNpcCompleted(base.guid);
			if (!base.m_Entity.m_MastCanJueDou)
			{
				bool flag2 = false;
				if (base.m_Entity.spawnPointChild != null && base.m_Entity.spawnPointChild.m_SpawnPointEntity_NOS != null && base.m_Entity.spawnPointChild.m_SpawnPointEntity_NOS.m_FromSingleRefresh)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -5);
				}
				if (PlayerController.Instance != null)
				{
					PlayerController.Instance.m_LastDaoDeTime = Time.time;
				}
			}
			if (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView != null)
			{
				Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.AddToRemoveList(base.guid);
			}
		}
	}

	public void EnterRevenge(bool hideBubble = false, bool revengeChangeHaoGan = true, bool playerForceRevenge = false)
	{
		base.m_Entity.m_Revenge = true;
		base.m_Entity.m_RevengeChangeHaogan = revengeChangeHaoGan;
		if (m_AutomatAIScript.m_nScriptID > 0)
		{
			m_LastScriptName = m_AutomatAIScript.GetCurrentStateName();
			m_old_find_path = !m_MoveComponent.IsNavStop();
			if (m_old_find_path)
			{
				m_MoveComponent.Pause();
			}
			StopMoveAlongWayPoint();
		}
		m_AutomatAIScript.m_bUpdateable = false;
		if (playerForceRevenge)
		{
			WorldManager.Instance.m_PlayerEntity.Revenging = playerForceRevenge;
		}
		LookAtTarget(PlayerController.Instance);
		if (!hideBubble)
		{
			Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(base.guid, 0, RandomTalk.RANDOMTALKTYPE.RT_RANDOMNPC_REVENGE, base.m_Entity.SetCanBeWin);
		}
		else
		{
			base.m_Entity.SetCanBeWin();
		}
	}

	public void LeaveRevenge(bool kill)
	{
		base.m_Entity.m_Revenge = false;
		if (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView != null)
		{
			Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.AddToRemoveList(base.guid);
		}
		if (kill)
		{
			WorldManager.Instance.m_PlayerEntity.AddRobAndFoe(base.m_Entity);
			m_AutomatAIScript = null;
			m_AnimationComponent.PlayAnim("dead");
			OnDead(PlayerController.Instance);
		}
		else
		{
			if (base.m_Entity.m_RevengeChangeHaogan)
			{
				RelationShipManager.Instance.SetHaoGanValue(PlayerController.Instance.guid, base.guid, 0);
			}
			if (m_AutomatAIScript.m_nScriptID > 0)
			{
				m_AutomatAIScript.JumpState(m_LastScriptName);
				if (m_old_find_path)
				{
					m_MoveComponent.Resume();
				}
			}
			m_AutomatAIScript.m_bUpdateable = true;
			if (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView != null)
			{
				Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.AddToRemoveList(base.guid);
			}
		}
		base.m_Entity.m_RevengeChangeHaogan = true;
	}

	public void EnterLeaveRevengeState()
	{
		WorldManager.Instance.m_PlayerEntity.Revenging = false;
		WorldManager.Instance.m_PlayerEntity.RefreshRevengeTime();
		if (PlayerController.Instance.revengerEntity != null)
		{
			PlayerController.Instance.revengerEntity = null;
		}
		m_AnimationComponent.PlayAnim("cuanqi");
		Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(base.guid, 0, RandomTalk.RANDOMTALKTYPE.RT_RANDOMNPC_QIURAO, null, repeat: true);
	}

	private bool ChatByScript()
	{
		int chatScript = m_NpcEntity.m_NpcPrototype.chatScript;
		if (chatScript != 0)
		{
			m_AutomatChatScript.LoadAutomat((uint)chatScript);
			m_AutomatChatScript.m_ScriptType = AutomatScript.ScriptType.ST_NPC_CHAT;
			m_AutomatChatScript.m_RunNextSuc = false;
			m_AutomatChatScript.Update();
			if (m_AutomatChatScript.m_RunNextSuc)
			{
				m_OnAutomatChatScriptExit = delegate
				{
					m_NpcEntity.m_CanInteract = true;
				};
				return true;
			}
		}
		return false;
	}

	public void Chat()
	{
		if (!ChatByScript())
		{
			CheckQuest();
		}
	}

	public void CheckQuest()
	{
		long questid = 0L;
		if (ChatByConditon())
		{
			Script_LookAtHero();
			LeaveChat();
			return;
		}
		if (Script_CanAcceptQuest(out questid))
		{
			Script_LookAtHero();
			Script_AcceptQuest(questid);
			return;
		}
		RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
		roleInteract.isWaitForDo = true;
		roleInteract.SetInteractNpc(this);
		StartCoroutine(PlayerController.WaitForDo(delegate
		{
			roleInteract.OnInit(this);
		}, 3));
	}

	public bool Script_IsCloseDialog()
	{
		if (MainUILayer.Instance.IsTopmostFormByName("NpcChatView"))
		{
			return false;
		}
		return true;
	}

	public void Script_AcceptQuest(long id)
	{
		WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(id);
	}

	public bool Script_CanAcceptQuest(out long questid)
	{
		questid = 0L;
		foreach (long questId in m_questIds)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.CanAcceptQuest(questId))
			{
				questid = questId;
				return true;
			}
		}
		return false;
	}

	public bool Script_LookAtHero()
	{
		AnimationComponent component = base.gameObject.GetComponent<AnimationComponent>();
		if (component != null && component.m_animators.Length != 0 && (component.GetCurAnim().IndexOf("extra") > -1 || component.GetCurAnim().IndexOf("hejiu_loop") > -1 || component.GetCurAnim().IndexOf("sit") > -1 || component.GetCurAnim().IndexOf("sitnew") > -1))
		{
			return true;
		}
		if (base.m_Entity != null && base.m_Entity.saveAnim != "dead" && base.m_Entity.saveAnim != "sit" && base.m_Entity.saveAnim != "sitnew" && PlayerController.Instance != null)
		{
			Vector3 position = PlayerController.Instance.transform.position;
			position.y = base.transform.position.y;
			eulerBeforeLookAtHero = base.transform.rotation.eulerAngles;
			base.transform.LookAt(position);
		}
		return true;
	}

	public bool Script_LookAtInitDirction()
	{
		if (base.m_Entity != null && base.m_Entity.saveAnim != "dead" && base.m_Entity.saveAnim != "sit" && base.m_Entity.saveAnim != "sitnew")
		{
			LookAtOrginDirction();
		}
		return true;
	}

	private bool ChatByConditon()
	{
		return WorldManager.Instance.m_PlayerEntity.m_Quest.GetFinishConditonTarget(m_NpcEntity.m_NpcPrototype.id);
	}

	public void LookAtOrginDirction()
	{
		Vector3 euler = eulerBeforeLookAtHero;
		base.gameObject.transform.rotation = Quaternion.Euler(euler);
	}

	public override void Sync()
	{
		if ((!(m_NpcFollowComponent != null) || !m_NpcFollowComponent.m_bFollowing) && (WorldManager.Instance.m_PlayerEntity == null || WorldManager.Instance.m_PlayerEntity.m_Team == null || !WorldManager.Instance.m_PlayerEntity.m_Team.HavePlayer(base.m_Entity.guid)) && WorldManager.Instance.m_MapInitInfo.mapInitType != MAP_INIT_TYPE.MIT_CINEMATIC)
		{
			base.Sync();
		}
	}

	public void EnterAutomatScript(bool mbEnter)
	{
		if (m_AutomatAIScript != null)
		{
			m_AutomatAIScript.m_bUpdateable = mbEnter;
		}
	}

	public void SetQuestStateVisible(bool isVisible)
	{
		if (m_QuestStateGameObject != null)
		{
			m_QuestStateGameObject.SetActive(isVisible);
		}
	}

	public void UpdateQuestStateGameObjectDir()
	{
		if (m_QuestStateGameObject != null)
		{
			Vector3 eulerAngles = Camera.main.transform.eulerAngles;
			m_QuestStateGameObject.gameObject.transform.rotation = Quaternion.AngleAxis(180f + eulerAngles.y, Vector3.up);
		}
	}

	public void FaceToHero()
	{
		Vector3 dir = PlayerController.Instance.gameObject.transform.position - base.transform.position;
		SetDirection(dir, isImmi: false);
	}

	public void FaceToHero(bool isImmil)
	{
		Vector3 dir = PlayerController.Instance.gameObject.transform.position - base.transform.position;
		SetDirection(dir, isImmil);
	}

	public override void SetPosition(Vector3 pos, bool findFhy = true, bool savePos = false, bool filterHigher = true)
	{
		base.SetPosition(pos, findFhy, savePos, filterHigher);
		if (savePos && base.m_Entity != null && base.m_Entity.mbSaveMapPos)
		{
			base.m_Entity.savePos = base.transform.position;
		}
	}

	public void ReloadAiScript()
	{
		int aiScript = m_NpcEntity.m_NpcPrototype.aiScript;
		if (aiScript != 0)
		{
			m_AutomatAIScript.LoadAutomat((uint)aiScript);
		}
	}

	public void ClimeTree(GameObject tree, Vector3 startPos, float height, float o)
	{
		StartCoroutine(WaitClimeTree(tree, startPos, height, o));
	}

	public IEnumerator WaitClimeTree(GameObject tree, Vector3 startPos, float height, float o)
	{
		base.transform.position = startPos;
		m_bIsClimingTree = true;
		Animator treeAnimator = tree.GetComponent<Animator>();
		Transform treeTransform = Tools.FindChildRecursive(tree.transform, "Bone006");
		m_EnableRootMove = false;
		m_AnimationComponent.BreakPrimAnm();
		m_AnimationComponent.PlayAnim("fly_pashu2");
		float climeSpeed = 4f;
		float sumHeight = 0f;
		while (true)
		{
			float num = climeSpeed * Time.smoothDeltaTime;
			sumHeight += num;
			Vector3 vector = Vector3.up * num;
			base.transform.position += vector;
			base.transform.eulerAngles = new Vector3(0f, o, 0f);
			if (sumHeight > height)
			{
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		m_AnimationComponent.PlayQueueAnim("fly_pashu3", "fall", 0.1f, 0.1f);
		Vector3 position = base.transform.position;
		Vector3 position2 = treeTransform.position;
		float num2 = 1f;
		float x = (position2.x - position.x) / num2;
		float y = (position2.y - position.y) / num2 - -5f * num2;
		float z = (position2.z - position.z) / num2;
		Vector3 m_InitSpeed = new Vector3(x, y, z);
		Vector3 m_YSpeed = Vector3.zero;
		float m_DTime = 0f;
		while (true)
		{
			m_DTime += Time.smoothDeltaTime;
			m_YSpeed.y = -10f * m_DTime;
			base.transform.position += m_InitSpeed * Time.smoothDeltaTime;
			base.transform.position += m_YSpeed * Time.smoothDeltaTime;
			if ((double)m_DTime >= 1.0)
			{
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		treeAnimator.enabled = true;
		treeAnimator.Play("wan");
		m_AnimationComponent.PlayQueueAnim("fly_jump_on_tree", "airidle", 0.2f, 0.2f);
		while (true)
		{
			base.transform.position = treeTransform.position;
			AnimatorStateInfo currentAnimatorStateInfo = treeAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("wan") && (double)currentAnimatorStateInfo.normalizedTime > 0.99)
			{
				break;
			}
			yield return new WaitForEndOfFrame();
		}
		treeAnimator.Play("wan_idle");
		m_bIsClimingTree = false;
	}

	public void FollowNpc(long npcId, bool follow = true)
	{
		m_NpcEntity.FollowNpc(npcId, follow);
	}

	public void UpdateBubble()
	{
		if (Time.time - m_UpdateBubbleTimer < 1f)
		{
			return;
		}
		m_UpdateBubbleTimer = Time.time;
		if (Singleton<NpcBubbleChatRegulator>.Instance.NpcHasBubbleChat(base.guid) && !WayPointEventManager.Instance.wayPointEventGuidList.Contains(base.guid))
		{
			bool num = MainView.instance.CheckWorldPointInScreen(base.Position);
			bool flag = PlayerController.Instance.m_BubbleNotCheckDis.Contains(base.guid);
			if (num && flag)
			{
				Singleton<NpcBubbleChatRegulator>.Instance.NpcBubbleChat(this);
				m_ResetedNpcBubble = false;
			}
			else if (m_DistanceSqr2Player < 36f && MainView.instance.CheckWorldPointInScreen(base.Position))
			{
				Singleton<NpcBubbleChatRegulator>.Instance.NpcBubbleChat(this);
				m_ResetedNpcBubble = false;
			}
			else if (!m_ResetedNpcBubble)
			{
				m_ResetedNpcBubble = true;
				Singleton<NpcBubbleChatRegulator>.Instance.ResetNpcBubble(base.guid);
			}
		}
	}

	public void EnterPopBubble()
	{
		isPoppingBubble = true;
		popBubbleCooldown = UnityEngine.Random.Range(15, 30);
	}

	private void OnFuBenEnterTrigger(Collider other)
	{
		if (other.transform == PlayerController.Instance.transform)
		{
			Singleton<FuBenManager>.Instance.OnNpcEnterFuBen(m_NpcEntity);
		}
	}

	private void OnFuBenExitTrigger(Collider other)
	{
		if (other.transform == PlayerController.Instance.transform)
		{
			Singleton<FuBenManager>.Instance.OnNpcExitFuBen(m_NpcEntity);
		}
	}

	public void ShowOrHideAlertUnitHead(bool isShow)
	{
		m_UnitHead.ShowOrHideQianXingIcon(isShow);
	}

	public void UpdateAlertValue(float value)
	{
		if ((AlertValue == 0f && value < 0f) || (AlertValue == 1f && value > 0f))
		{
			return;
		}
		AlertValue = Mathf.Clamp(AlertValue + value, 0f, 1f);
		if (AlertValue == 1f || AlertValue == 0f)
		{
			if (AlertValue == 1f)
			{
				PlayerController.Instance.ExitQianXingState();
			}
			ClearAlertState();
		}
		else if (AlertValue > 0f && !m_IsAlert)
		{
			m_IsAlert = true;
			m_AlertCo = StartCoroutine(AlertMove());
		}
	}

	private IEnumerator AlertMove()
	{
		StopAllMove();
		if (m_AutomatAIScript != null)
		{
			m_AutomatAIScript.m_bUpdateable = false;
		}
		Vector3 targetPos = Vector3.zero;
		while (m_IsAlert)
		{
			if (!PlayerController.Instance.IsQianXing)
			{
				if (m_AutomatAIScript != null)
				{
					m_AutomatAIScript.Update();
					m_AutomatAIScript.m_bUpdateable = true;
				}
				break;
			}
			if (Singleton<QianXingManager>.Instance.IsPlayerInAlertArea(this) && !Singleton<QianXingManager>.Instance.HasObstacle(this))
			{
				AutoFindWay(PlayerController.Instance.Position, 0.1f, 0.8f, null, STATE_ID.ACTION_STATE_WALK);
				targetPos = PlayerController.Instance.Position;
			}
			else
			{
				AutoFindWay(targetPos, 0.1f, 0.8f, null, STATE_ID.ACTION_STATE_WALK);
			}
			yield return new WaitForSeconds(0.05f);
		}
	}

	private void ClearAlertState()
	{
		if (m_AlertCo != null)
		{
			StopCoroutine(m_AlertCo);
		}
		if (m_AutomatAIScript != null)
		{
			m_AutomatAIScript.Update();
			m_AutomatAIScript.m_bUpdateable = true;
		}
		m_AlertCo = null;
		m_IsAlert = false;
		AlertValue = 0f;
	}

	public bool IsPlayerInSight()
	{
		return false;
	}

	public void LockOrUnlockNpc(bool isLock)
	{
	}

	public void EnterHostileRed(Action callback, bool canDead)
	{
		WorldManager.Instance.m_PlayerEntity.m_Quest.m_CantAutoSave = true;
		m_NpcEntity.waitingForHostileColorChange = ((!canDead) ? WaitingForRedColor.CantDead : WaitingForRedColor.CanDead);
		waitingForHostileColorChangeCoroutine = StartCoroutine(PlayCombatIdleAnim(callback));
	}

	private IEnumerator PlayCombatIdleAnim(Action callback)
	{
		string idleToCombatIdleAnim = GetIdleToCombatIdleAnim();
		if (m_AnimationComponent.PlayAnim(idleToCombatIdleAnim))
		{
			yield return new WaitForSeconds(m_AnimationComponent.GetClipLength(idleToCombatIdleAnim));
		}
		callback?.Invoke();
		m_NpcEntity.waitingForHostileColorChange = WaitingForRedColor.None;
		waitingForHostileColorChangeCoroutine = null;
	}

	public void RemoveFlySword()
	{
		foreach (FlySword flySword in m_FlySwords)
		{
			flySword.Remove();
		}
	}
}
