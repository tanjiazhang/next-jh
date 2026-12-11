using System.Collections;
using System.Collections.Generic;
using Excalibur;
using GameScript.Scripts.FLY;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerStateComponent : MonoBehaviour
{
	public enum MoveState
	{
		MS_IDLE = 0,
		MS_RUN = 1,
		MS_RUN2 = 2,
		MS_RUN_WATER = 3,
		MS_FLY1 = 4,
		MS_FLY2 = 5,
		MS_CHONGCI = 6,
		MS_AIR_TREE_IDLE = 7,
		MS_AIR_TREE_FLY = 8,
		MS_FALL = 9,
		MS_FLY_PAQIANG1 = 10,
		MS_FLY_PAQIANG2 = 11,
		MS_FLY_PAQIANG3 = 12,
		MS_FLY_PAQIANG4 = 13,
		MS_FLY_PASHU1 = 14,
		MS_FLY_PASHU2 = 15,
		MS_FLY_PASHU3 = 16,
		MS_FLY_WATER1 = 17,
		MS_FLY_WATER2 = 18,
		MS_FLY_WATER3 = 19,
		MS_WAll_WALK = 20,
		MS_SWIM = 21,
		MS_SWIMIDLE = 22,
		MS_RUN_WATER_END = 23,
		MS_ONGROUND = 24,
		MS_STAND_IN_LAOYING = 25,
		MS_IDLE1 = 26,
		MS_MA_IDLE = 27,
		MS_MA_RUN = 28,
		MS_DASH_FRONT = 29,
		MS_FLY3 = 30,
		MS_FLY_PAQIANG5 = 31,
		MS_DASH_RIGHT = 32,
		MS_DASH_LEFT = 33,
		MS_DASH_BACK = 34,
		MS_MOVE_LOCK_LEFT = 35,
		MS_MOVE_LOCK_RIGHT = 36,
		MS_MOVE_LOCK_BACK = 37,
		MS_MOVE_LOCK = 38,
		MS_CALL_MA = 39,
		MS_CALL_SHANG_MA = 40,
		MS_CALL_XIA_MA = 41,
		MS_MA_FALL = 42,
		MS_MA_JUMP = 43,
		MS_MA_ONGROUND = 44,
		MS_qianjingzhui = 45,
		MS_shangan = 46,
		MS_FLY4 = 47,
		MS_FLY4_HOLD = 48,
		MS_RUN_WATER2 = 49,
		MS_RUN_TAXUE = 50,
		MS_TURNING = 51,
		MS_QIANXING = 300
	}

	public PlayerController m_PlayerController;

	public CharacterController m_CharacterController;

	public PlayerStateData m_PlayerStateData;

	public MoveState m_MoveState;

	public MoveState m_LastMoveState;

	public MoveState m_LastLastMoveState;

	public MoveState _StateTimeOfDurationLastState;

	public float _StateTimeOfDuration;

	public float m_LastMoveStateEnterTime;

	public float m_LastRun2Time;

	public Vector3 m_LastMoveDirection = Vector3.zero;

	public Vector2 m_MoveInput;

	private bool m_IsMoveing;

	public bool m_isQiju;

	public bool isFlying;

	public bool m_IsDashing;

	public bool m_ComsumeQingGong = true;

	public float qiangCheckLength = 0.3f;

	public long fxID = -1L;

	private long m_sfx_trail_lhand = -1L;

	private long m_sfx_trail_rhand = -1L;

	private long sfx_main_hero_caoshangfei_1 = -1L;

	private float m_Timedelta = 1f;

	private ControllerColliderHit colliderHit;

	private bool m_bRightMouseDown;

	public Vector3 slopeVelocity;

	[Space]
	public float gravity;

	public float flyUpSpeed;

	[SerializeField]
	private float _RunSpeed;

	[SerializeField]
	private float m_RunSpeed2;

	[Space]
	[SerializeField]
	private float m_RunSpeed3;

	public float taxueVerticalSpeed = 2.5f;

	public Vector2 taxueMoveHeightLimit = new Vector2(0.5f, 0.6f);

	public float taxueExitHeight = 5f;

	public float taxueMaxMoveHeight = 1f;

	public float taxueForwardRayTime = 0.25f;

	public CollisionFlags taxueFlag;

	public int taxueDir;

	[Space]
	[SerializeField]
	private float m_JumpInitSpeed1;

	[SerializeField]
	private float m_JumpInitSpeed2;

	[SerializeField]
	private float m_JumpInitSpeed3;

	public float glideYSpeed = 1f;

	public float m_JumpGravity1 = 7f;

	public float m_JumpGravity2 = 7f;

	public float m_JumpGravity3 = 7f;

	[Space]
	public float swimToLandTimer;

	public float swimToLandTime = 0.4f;

	public float swimToLandJumpHeight = 1f;

	public float swimToLandJumpMaxHeight = 5f;

	public float swimToLandHorizontal = 2f;

	[Space]
	[SerializeField]
	private float m_SwimSpeed;

	public float waterGravity = 6f;

	public float waterFlyTolerence = 1f;

	[SerializeField]
	private float m_WaterJumpSpeed;

	[SerializeField]
	private float m_WaterJumpMoveSpeed1;

	[SerializeField]
	private float m_WaterJumpMoveSpeed2;

	[SerializeField]
	private float m_WaterJumpMoveSpeed3;

	public Vector3 yunLongFxOffset = new Vector3(0f, -0.026f, 0.774f);

	[Space]
	public float m_MaJumpGravity = 11.35f;

	public float m_MaJumpInitSpeed = 6f;

	[Space]
	public Transform m_LaoYingObj;

	[Space]
	private const float s_MaxFallSpeed = -16f;

	private const float s_MaxZuiSpeed = -32f;

	[Space]
	public float m_QianXingMoveSpeed = 1.5f;

	public bool beFound;

	private float m_QianXingTimer;

	private float m_LastDirKey2Time;

	private int dirKeyCount;

	private KeyCode m_LastDirKey;

	private List<KeyCode> m_DirKeyList = new List<KeyCode>
	{
		Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveForward),
		Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveForward),
		Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveBehind),
		Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveBehind),
		Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveLeft),
		Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveLeft),
		Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveRight),
		Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveRight)
	};

	private Vector3 temppos;

	private static readonly ProfilerMarker PlayerState1 = new ProfilerMarker("PlayerState1");

	private static readonly ProfilerMarker PlayerState2 = new ProfilerMarker("PlayerState2");

	private static readonly ProfilerMarker PlayerState3 = new ProfilerMarker("PlayerState3");

	private static readonly ProfilerMarker PlayerState4 = new ProfilerMarker("PlayerState4");

	private static readonly ProfilerMarker PlayerState5 = new ProfilerMarker("PlayerState5");

	private static readonly ProfilerMarker PlayerState6 = new ProfilerMarker("PlayerState6");

	private static readonly ProfilerMarker PlayerState7 = new ProfilerMarker("PlayerState7");

	private PlayerStateManager m_StateManager;

	private int m_MovedFrameNum;

	private const float m_TurnAnimTime = 1f;

	private float m_TurnAnimTimer;

	private Vector2 m_LocalMoveInput;

	private Coroutine m_TurnAnimCoroutine;

	private bool m_bTurnAnim;

	private float m_TurnRatio;

	private Vector3 m_TurnMoveVector;

	private Vector3 m_TurnMoveDirection;

	private Vector3 m_TurnCurrentDirection;

	private Vector3 m_TurnStartDirection;

	private Vector3 m_TurnHalfDirection;

	private Quaternion m_TurnStartQuat;

	private Quaternion m_TurnHalfQuat;

	private Quaternion m_TurnTargetQuat;

	private float m_TurnSpeed;

	private RaycastHit uphitInfo;

	private bool m_bEnable = true;

	private float _StateTime
	{
		get
		{
			return m_StateManager.stateTime;
		}
		set
		{
			m_StateManager.stateTime = value;
		}
	}

	private long m_sfx_trail_bip001
	{
		get
		{
			return m_StateManager.sfx_trail_bip001;
		}
		set
		{
			m_StateManager.sfx_trail_bip001 = value;
		}
	}

	private bool isGrounded
	{
		get
		{
			return m_StateManager.isGrounded;
		}
		set
		{
			m_StateManager.isGrounded = value;
		}
	}

	private bool m_HasMoveVector
	{
		get
		{
			return m_StateManager.hasMoveVector;
		}
		set
		{
			m_StateManager.hasMoveVector = value;
		}
	}

	private Vector3 m_SlopeSlideVelocity
	{
		get
		{
			return m_StateManager.slopeSlideVelocity;
		}
		set
		{
			slopeVelocity = value;
			m_StateManager.slopeSlideVelocity = value;
		}
	}

	public float m_RunSpeed
	{
		get
		{
			float runSpeed = _RunSpeed;
			runSpeed *= m_PlayerController.GetSpeedMultiExt();
			if (m_PlayerController.m_Entity.m_AttriManager != null)
			{
				runSpeed += (float)m_PlayerController.m_Entity.m_AttriManager.GetAttriResult(AttriType.SpeedInc) / 100f;
				runSpeed *= 1f + (float)m_PlayerController.m_Entity.m_AttriManager.GetAttriResult((AttriType)1090) / 100f;
			}
			return runSpeed;
		}
		set
		{
			_RunSpeed = value;
		}
	}

	public float RunSpeed2
	{
		get
		{
			return m_RunSpeed2 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_RunSpeed2 = value;
		}
	}

	public float RunSpeed3
	{
		get
		{
			return m_RunSpeed3 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_RunSpeed3 = value;
		}
	}

	public float JumpInitSpeed1
	{
		get
		{
			return m_JumpInitSpeed1 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_JumpInitSpeed1 = value;
		}
	}

	public float JumpInitSpeed2
	{
		get
		{
			return m_JumpInitSpeed2 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_JumpInitSpeed2 = value;
		}
	}

	public float JumpInitSpeed3
	{
		get
		{
			return m_JumpInitSpeed3 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_JumpInitSpeed3 = value;
		}
	}

	public float SwimSpeed
	{
		get
		{
			return m_SwimSpeed * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_SwimSpeed = value;
		}
	}

	public float WaterJumpSpeed
	{
		get
		{
			return m_WaterJumpSpeed * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_WaterJumpSpeed = value;
		}
	}

	public float WaterJumpMoveSpeed1
	{
		get
		{
			return m_WaterJumpMoveSpeed1 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_WaterJumpMoveSpeed1 = value;
		}
	}

	public float WaterJumpMoveSpeed2
	{
		get
		{
			return m_WaterJumpMoveSpeed2 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_WaterJumpMoveSpeed2 = value;
		}
	}

	public float WaterJumpMoveSpeed3
	{
		get
		{
			return m_WaterJumpMoveSpeed3 * m_PlayerController.GetSpeedMultiExt();
		}
		set
		{
			m_WaterJumpMoveSpeed3 = value;
		}
	}

	public bool IsMoving
	{
		get
		{
			return m_IsMoveing;
		}
		set
		{
			m_IsMoveing = value;
		}
	}

	public void Init()
	{
	}

	public void Awake()
	{
		m_bEnable = true;
		m_PlayerController = PlayerController.Instance;
		m_CharacterController = m_PlayerController.m_CharacterController;
		m_StateManager = new PlayerStateManager(this);
		m_RunSpeed = 3.3f;
		m_RunSpeed2 = 4f;
		m_RunSpeed3 = 5f;
		SwimSpeed = 1.1f;
		waterGravity = 5.5f;
		m_WaterJumpSpeed = 4.5f;
		m_WaterJumpMoveSpeed1 = 4.4f;
		m_WaterJumpMoveSpeed2 = 4.9f;
		m_WaterJumpMoveSpeed3 = 5.4f;
		waterFlyTolerence = 1.5f;
		m_JumpInitSpeed1 = 4f;
		m_JumpInitSpeed2 = 5f;
		m_JumpInitSpeed3 = 6f;
		m_JumpGravity1 = 8f;
		m_JumpGravity2 = 8f;
		m_JumpGravity3 = 8f;
		m_ComsumeQingGong = true;
		m_MaJumpGravity = 9.81f;
		glideYSpeed = 2.5f;
		if (m_PlayerStateData == null)
		{
			m_PlayerStateData = ResourceManager.Instance.GetPrefabMix<PlayerStateData>("Prefab/PlayerStateData.asset");
		}
		m_MovedFrameNum = 0;
	}

	public MoveState GetMoveState()
	{
		return m_MoveState;
	}

	public void StartMove(Vector3 direction)
	{
		if (Tools.HasOtherViewOpen() || !PlayerController.Instance.m_AllowPlayerAction)
		{
			return;
		}
		IsMoving = true;
		m_MoveInput = direction;
		if (m_IsDashing || m_MoveState == MoveState.MS_CALL_MA)
		{
			return;
		}
		bool flag = m_MoveState != MoveState.MS_AIR_TREE_IDLE && m_MoveState != MoveState.MS_AIR_TREE_FLY && m_MoveState != MoveState.MS_FLY_PAQIANG1 && m_MoveState != MoveState.MS_FLY_PAQIANG2 && m_MoveState != MoveState.MS_FLY_PAQIANG3 && m_MoveState != MoveState.MS_FLY_PAQIANG4 && m_MoveState != MoveState.MS_FLY_PAQIANG5 && m_MoveState != MoveState.MS_WAll_WALK && m_MoveState != MoveState.MS_CALL_SHANG_MA && m_MoveState != MoveState.MS_CALL_XIA_MA;
		m_bTurnAnim = false;
		new Vector3(direction.x, 0f, direction.y);
		if (Camera.main != null)
		{
			Vector3 forward = Camera.main.transform.forward;
			Vector3 right = Camera.main.transform.right;
			forward.y = 0f;
			right.y = 0f;
			Vector3 forward2 = forward.normalized * direction.y + right.normalized * direction.x;
			if (flag)
			{
				m_PlayerController.transform.rotation = Quaternion.LookRotation(forward2);
			}
			m_LastMoveDirection = m_PlayerController.transform.rotation.eulerAngles;
		}
		if (PlayerController.Instance.CanMove() || PlayerController.Instance.IsCastingMovableSpell())
		{
			switch (m_MoveState)
			{
			case MoveState.MS_IDLE:
			case MoveState.MS_ONGROUND:
			case MoveState.MS_TURNING:
				EnterState(MoveState.MS_RUN);
				break;
			case MoveState.MS_MA_IDLE:
				EnterState(MoveState.MS_MA_RUN);
				break;
			}
		}
		Singleton<MapAreaEventManager>.Instance?.OnStartOrEndMove();
		m_LocalMoveInput = direction;
	}

	private IEnumerator CoroutineForTurnAnim(Vector2 moveInput)
	{
		m_MoveState = MoveState.MS_TURNING;
		Vector3 forward = Camera.main.transform.forward;
		Vector3 right = Camera.main.transform.right;
		forward.y = 0f;
		right.y = 0f;
		Vector3 moveDirection = forward.normalized * moveInput.y + right.normalized * moveInput.x;
		Vector3 currentDirection = m_PlayerController.transform.forward;
		if (!(Vector3.Angle(currentDirection, moveDirection) < 45f))
		{
			if (Vector3.Cross(moveDirection, currentDirection).y > 0f)
			{
				m_PlayerController.m_AnimationComponent.PlayAnim("TurnLeft");
			}
			else
			{
				m_PlayerController.m_AnimationComponent.PlayAnim("TurnRight");
			}
			m_TurnAnimTimer = 1f;
			_ = moveDirection * Time.deltaTime;
			yield return null;
			Vector3 motion;
			while (m_TurnAnimTimer > 0f)
			{
				m_TurnAnimTimer -= Time.deltaTime;
				float num = (1f - m_TurnAnimTimer) / 1f;
				currentDirection = Vector3.Lerp(currentDirection, moveDirection, num / 2f);
				m_PlayerController.transform.rotation = Quaternion.LookRotation(currentDirection);
				m_LastMoveDirection = m_PlayerController.transform.rotation.eulerAngles;
				motion = moveDirection * num * m_RunSpeed * Time.deltaTime;
				PlayerController.Instance.m_CharacterController.Move(motion);
				yield return null;
			}
			motion = moveDirection * m_RunSpeed * Time.deltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
			m_TurnAnimCoroutine = null;
		}
	}

	private void UpdateTurnAnim()
	{
		if (!m_bTurnAnim)
		{
			return;
		}
		if (m_TurnAnimTimer > 0f)
		{
			m_TurnAnimTimer -= Time.deltaTime;
			return;
		}
		EnterState(MoveState.MS_IDLE);
		m_bTurnAnim = false;
		for (int i = 0; i < m_PlayerController.m_AnimationComponent.m_animators.Length; i++)
		{
			m_PlayerController.m_AnimationComponent.m_animators[i].applyRootMotion = false;
		}
	}

	public void EndMove()
	{
		CheckSpotTurn();
		Time.timeScale = 1f;
		m_IsMoveing = false;
		MoveState moveState = m_MoveState;
		if ((uint)(moveState - 1) <= 1u || (uint)(moveState - 35) <= 3u)
		{
			EnterState(MoveState.MS_IDLE);
		}
		Singleton<MapAreaEventManager>.Instance?.OnStartOrEndMove();
		m_LocalMoveInput = Vector2.zero;
		m_MovedFrameNum = 0;
	}

	private void CheckSpotTurn()
	{
		if (m_MovedFrameNum <= 0 || m_MovedFrameNum > 5 || m_MoveState == MoveState.MS_FLY_WATER1 || m_MoveState == MoveState.MS_FLY_WATER2 || m_MoveState == MoveState.MS_AIR_TREE_IDLE || m_MoveState == MoveState.MS_AIR_TREE_FLY || m_MoveState == MoveState.MS_WAll_WALK || m_MoveState == MoveState.MS_CALL_SHANG_MA || m_MoveState == MoveState.MS_CALL_XIA_MA || (m_MoveState != MoveState.MS_IDLE && m_MoveState != MoveState.MS_ONGROUND))
		{
			return;
		}
		Vector3 forward = Camera.main.transform.forward;
		Vector3 right = Camera.main.transform.right;
		forward.y = 0f;
		right.y = 0f;
		m_TurnMoveDirection = forward.normalized * m_LocalMoveInput.y + right.normalized * m_LocalMoveInput.x;
		m_TurnStartDirection = m_PlayerController.transform.forward;
		if (Vector3.Angle(m_TurnStartDirection, m_TurnMoveDirection) < 45f)
		{
			m_bTurnAnim = false;
			return;
		}
		m_bTurnAnim = true;
		m_MoveState = MoveState.MS_TURNING;
		m_TurnAnimTimer = 1f;
		for (int i = 0; i < m_PlayerController.m_AnimationComponent.m_animators.Length; i++)
		{
			m_PlayerController.m_AnimationComponent.m_animators[i].applyRootMotion = true;
		}
		if (Vector3.Cross(m_TurnStartDirection, m_TurnMoveDirection).y <= -0.15f)
		{
			m_PlayerController.m_AnimationComponent.PlayAnim("TurnLeft");
		}
		else
		{
			m_PlayerController.m_AnimationComponent.PlayAnim("TurnRight");
		}
	}

	public float GetJumpInitSpeed()
	{
		return 9.8f;
	}

	public bool EnterCheckQingGongState(MoveState state, int checkLevel = -1)
	{
		QingGongGraphMgr qingGongGraphMgr = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr;
		QingGong_node activeNodeByType = qingGongGraphMgr.GetActiveNodeByType((int)state);
		QingGong_node nodeByType = qingGongGraphMgr.GetNodeByType((int)state);
		if (activeNodeByType != null)
		{
			if (PlayerController.Instance.m_IsInCombat && state != MoveState.MS_DASH_BACK && state != MoveState.MS_DASH_LEFT && state != MoveState.MS_DASH_FRONT && state != MoveState.MS_DASH_RIGHT && state != MoveState.MS_FLY1 && state != MoveState.MS_FLY2)
			{
				return false;
			}
			if (checkLevel != -1 && activeNodeByType.level < checkLevel)
			{
				return false;
			}
			if (nodeByType != null && activeNodeByType.level < nodeByType.level)
			{
				return false;
			}
			if (activeNodeByType.useCostPerCount == 0)
			{
				return true;
			}
			if (!m_ComsumeQingGong)
			{
				return true;
			}
			if (qingGongGraphMgr.IsInCoolDown(activeNodeByType.id))
			{
				Tools.PopMsgCenter(string.Format(LocalString.incd, Stringlang.GetStr(activeNodeByType.nameId)));
				return false;
			}
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) > activeNodeByType.useCostPerCount)
			{
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
				int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
				int attriResult3 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoXue);
				int num = Mathf.RoundToInt((float)activeNodeByType.useCostPerCount * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QingGongXiaoHaoReduce, attriResult3));
				int num2 = activeNodeByType.useCostPerCount - num;
				if (num2 <= 0)
				{
					num2 = 0;
				}
				int value = attriResult - num2;
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, value, 0, attriResult2);
				MonoSingleton<PlayerActionStateUI>.Instance.UpdateQinggong(activeNodeByType.nameId, activeNodeByType.id);
				qingGongGraphMgr.OnUseQingGong(activeNodeByType.id);
				return true;
			}
			Tools.PopMsgCenter(LocalString.noqinggong);
		}
		return false;
	}

	public void EnterState(MoveState state, bool playAnim = true)
	{
		if (!m_bEnable)
		{
			return;
		}
		if (m_PlayerStateData == null)
		{
			m_PlayerStateData = ResourceManager.Instance.GetPrefabMix<PlayerStateData>("Prefab/PlayerStateData.asset");
		}
		if (state == MoveState.MS_RUN_WATER && WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(3) == null)
		{
			state = MoveState.MS_SWIM;
		}
		ExitState(m_MoveState, state);
		m_LastLastMoveState = m_LastMoveState;
		m_LastMoveState = m_MoveState;
		m_MoveState = state;
		m_LastMoveStateEnterTime = Time.time;
		m_IsDashing = false;
		if (m_PlayerController != null)
		{
			m_PlayerController.m_CanCombo = false;
			if (m_PlayerController.m_AfterImageEffectsComponent != null)
			{
				m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
			}
			m_PlayerController.m_EnableRootMove = false;
		}
		if (fxID != -1 && m_MoveState != MoveState.MS_RUN_WATER2)
		{
			EffectManager.Instance.RemoveEffect(fxID);
			fxID = -1L;
		}
		m_StateManager.EnterState(state, playAnim);
		PlayerStateSound(state);
	}

	private void ExitState(MoveState state, MoveState newState)
	{
		m_StateManager.ExitState(state, newState);
	}

	public void UpdateState()
	{
		CheckFootFrontSlopeSlideVelocity();
		m_StateManager.UpdateState();
	}

	public Vector3 GetMoveVector()
	{
		Vector3 result = Vector3.zero;
		if (m_HasMoveVector)
		{
			result = PlayerController.Instance.transform.forward * m_RunSpeed * Time.smoothDeltaTime;
		}
		return result;
	}

	public void PlayTrail()
	{
		if (m_sfx_trail_bip001 != -1)
		{
			return;
		}
		Transform transform = Tools.FindChildRecursive(PlayerController.Instance.gameObject.transform, "Bip001 Spine2");
		Transform transform2 = Tools.FindChildRecursive(PlayerController.Instance.gameObject.transform, "Bip001 L Hand");
		Transform transform3 = Tools.FindChildRecursive(PlayerController.Instance.gameObject.transform, "Bip001 R Hand");
		if (transform != null && transform2 != null && transform3 != null)
		{
			if (m_MoveState == MoveState.MS_RUN2)
			{
				sfx_main_hero_caoshangfei_1 = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_caoshangfei_1", transform.gameObject, follow: true);
			}
			m_sfx_trail_bip001 = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_trail_bip001", transform.gameObject, follow: true);
			m_sfx_trail_lhand = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_trail_bip001lhand", transform2.gameObject, follow: true);
			m_sfx_trail_rhand = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_trail_bip001rhand", transform3.gameObject, follow: true);
		}
	}

	public void RemoveTrail()
	{
		EffectManager.Instance.RemoveEffect(m_sfx_trail_bip001);
		EffectManager.Instance.RemoveEffect(m_sfx_trail_lhand);
		EffectManager.Instance.RemoveEffect(m_sfx_trail_rhand);
		EffectManager.Instance.RemoveEffect(sfx_main_hero_caoshangfei_1);
		m_sfx_trail_bip001 = -1L;
		m_sfx_trail_lhand = -1L;
		m_sfx_trail_rhand = -1L;
		sfx_main_hero_caoshangfei_1 = -1L;
	}

	public bool IsInCanAttackState()
	{
		if (m_MoveState == MoveState.MS_IDLE || m_MoveState == MoveState.MS_RUN)
		{
			return true;
		}
		return false;
	}

	public int GetQingGongValue()
	{
		return WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
	}

	public bool IsPlayerOnWater()
	{
		if (m_MoveState == MoveState.MS_SWIM || m_MoveState == MoveState.MS_SWIMIDLE || m_MoveState == MoveState.MS_RUN_WATER || m_MoveState == MoveState.MS_FLY_WATER1 || m_MoveState == MoveState.MS_FLY_WATER2 || m_MoveState == MoveState.MS_FLY_WATER3)
		{
			return true;
		}
		return false;
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		colliderHit = hit;
		isGrounded = Vector3.Angle(Vector3.up, hit.normal) <= 50f;
		if (hit.gameObject.layer == LayerManager.layerWall)
		{
			if (hit.transform.parent.name.Equals("qianjinxian_wall"))
			{
				Tools.ShowItemUsedPop(LocalString.cantswim);
			}
		}
		else if (hit.gameObject.layer == LayerManager.layerWallSmall)
		{
			Tools.ShowItemUsedPop(LocalString.cantwalkaround);
		}
	}

	public void CheckFootFrontSlopeSlideVelocity()
	{
		m_StateManager.isFrontQiang = false;
		m_SlopeSlideVelocity = Vector3.zero;
		bool flag = false;
		int layerMask = 134913;
		if (Physics.Raycast(base.transform.position + Vector3.up * 0.2f, Vector3.down, out var hitInfo, 0.3f, layerMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius, Vector3.down, out var hitInfo2, 0.3f, layerMask, QueryTriggerInteraction.Ignore))
		{
			Debug.DrawLine(base.transform.position + Vector3.up * 0.2f, base.transform.position + Vector3.up * 0.2f + Vector3.down * 1f, Color.red);
			Debug.DrawLine(base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius, base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius + Vector3.down * 1f, Color.red);
			Vector3 vector = hitInfo2.point - hitInfo.point;
			if (vector.y <= m_CharacterController.stepOffset || m_MoveState == MoveState.MS_FALL)
			{
				return;
			}
			Vector3 normalized = vector.normalized;
			Vector3 to = normalized;
			to.y = 0f;
			to.Normalize();
			if (Vector3.Angle(normalized, to) >= m_CharacterController.slopeLimit && vector.y > m_CharacterController.stepOffset)
			{
				Vector3 normalized2 = Vector3.Cross(base.transform.right, normalized).normalized;
				m_SlopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0f, -4f, 0f), normalized2);
				flag = true;
			}
		}
		else
		{
			Debug.DrawLine(base.transform.position + Vector3.up * 0.2f, base.transform.position + Vector3.up * 0.2f + Vector3.down * 1f, Color.white);
			Debug.DrawLine(base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius, base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius + Vector3.down * 1f, Color.white);
			Debug.DrawLine(base.transform.position + Vector3.up * 0.2f + -base.transform.forward * m_CharacterController.radius, base.transform.position + Vector3.up * 0.2f + -base.transform.forward * m_CharacterController.radius + Vector3.down * 1f, Color.white);
			RaycastHit[] array = Physics.SphereCastAll(base.transform.position + Vector3.up * 0.5f, m_CharacterController.radius + 0.01f, Vector3.down, 1f, layerMask, QueryTriggerInteraction.Ignore);
			if (array != null && array.Length != 0)
			{
				hitInfo = array[0];
				float num = Vector3.Angle(hitInfo.normal, Vector3.up);
				Vector3 vector2 = hitInfo.point - base.transform.position;
				if (num >= m_CharacterController.slopeLimit && (vector2.y > m_CharacterController.stepOffset || m_MoveState == MoveState.MS_FALL))
				{
					m_SlopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0f, -4f, 0f), hitInfo.normal);
					flag = true;
				}
			}
			if (!flag)
			{
				if (Physics.Raycast(base.transform.position + Vector3.up * 0.2f, Vector3.down, out hitInfo, 10f, layerMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius, Vector3.down, out hitInfo2, 1f, layerMask, QueryTriggerInteraction.Ignore))
				{
					Debug.DrawLine(base.transform.position + Vector3.up * 0.2f, base.transform.position + Vector3.up * 0.2f + Vector3.down * 1f, Color.red);
					Debug.DrawLine(base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius, base.transform.position + Vector3.up * 0.2f + base.transform.forward * m_CharacterController.radius + Vector3.down * 1f, Color.red);
					Vector3 vector3 = hitInfo2.point - hitInfo.point;
					if (vector3.y <= m_CharacterController.stepOffset || m_MoveState == MoveState.MS_FALL)
					{
						return;
					}
					Vector3 normalized3 = vector3.normalized;
					Vector3 to2 = normalized3;
					to2.y = 0f;
					to2.Normalize();
					if (Vector3.Angle(normalized3, to2) >= m_CharacterController.slopeLimit && vector3.y > m_CharacterController.stepOffset)
					{
						Vector3 normalized4 = Vector3.Cross(base.transform.right, normalized3).normalized;
						m_SlopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0f, -4f, 0f), normalized4);
						flag = true;
					}
				}
				else if (Physics.Raycast(base.transform.position + Vector3.up * 0.2f, Vector3.down, out hitInfo, 10f, layerMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(base.transform.position + Vector3.up * 0.2f + -base.transform.forward * m_CharacterController.radius, Vector3.down, out hitInfo2, 1f, layerMask, QueryTriggerInteraction.Ignore))
				{
					Debug.DrawLine(base.transform.position + Vector3.up * 0.2f, base.transform.position + Vector3.up * 0.2f + Vector3.down * 1f, Color.red);
					Debug.DrawLine(base.transform.position + Vector3.up * 0.2f + -base.transform.forward * m_CharacterController.radius, base.transform.position + Vector3.up * 0.2f + -base.transform.forward * m_CharacterController.radius + Vector3.down * 1f, Color.red);
					Vector3 vector4 = hitInfo2.point - hitInfo.point;
					if (vector4.y <= m_CharacterController.stepOffset || m_MoveState == MoveState.MS_FALL)
					{
						return;
					}
					Vector3 normalized5 = vector4.normalized;
					Vector3 to3 = normalized5;
					to3.y = 0f;
					to3.Normalize();
					if (Vector3.Angle(normalized5, to3) >= m_CharacterController.slopeLimit && vector4.y > m_CharacterController.stepOffset)
					{
						Vector3 normalized6 = Vector3.Cross(base.transform.right, normalized5).normalized;
						m_SlopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0f, -4f, 0f), normalized6);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			Debug.DrawLine(base.transform.position, base.transform.position + m_SlopeSlideVelocity, Color.blue);
		}
		if (Physics.Raycast(base.transform.position + Vector3.up * 0.2f, base.transform.forward, out hitInfo, 0.3f, layerMask) && Physics.Raycast(base.transform.position, base.transform.forward, out hitInfo2, 0.3f, layerMask))
		{
			Vector3 normalized7;
			Vector3 vector5 = (normalized7 = (hitInfo2.point - hitInfo.point).normalized);
			normalized7.y = 0f;
			normalized7.Normalize();
			if (Vector3.Angle(vector5, normalized7) >= m_CharacterController.slopeLimit)
			{
				m_StateManager.isFrontQiang = true;
			}
		}
	}

	private void UpdateSlopeVelocity()
	{
		if (m_SlopeSlideVelocity != Vector3.zero)
		{
			m_SlopeSlideVelocity -= m_SlopeSlideVelocity * Time.deltaTime;
			if (m_SlopeSlideVelocity.magnitude <= 0.01f)
			{
				m_SlopeSlideVelocity = Vector3.zero;
			}
		}
	}

	public bool IsOnGround(Vector3 pos, float tolerance = 0.2f)
	{
		temppos = pos;
		if (isGrounded && colliderHit != null)
		{
			return true;
		}
		if (Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out var hitInfo, 1f, 134913, QueryTriggerInteraction.Ignore) && pos.y - hitInfo.point.y < tolerance && pos.y - hitInfo.point.y > -1f)
		{
			return true;
		}
		RaycastHit[] array = Physics.SphereCastAll(pos, m_CharacterController.radius, Vector3.down, 0.15f, 134913, QueryTriggerInteraction.Ignore);
		if (array != null && array.Length != 0)
		{
			return true;
		}
		Vector3 point = base.transform.position + new Vector3(0f, m_CharacterController.center.y, 0f);
		Vector3 point2 = base.transform.position + new Vector3(0f, m_CharacterController.center.y - m_CharacterController.height / 2f, 0f);
		RaycastHit[] array2 = Physics.CapsuleCastAll(point, point2, m_CharacterController.radius, Vector3.down, 0.2f, 134913, QueryTriggerInteraction.Ignore);
		if (array2 != null && array2.Length != 0)
		{
			return true;
		}
		return false;
	}

	private void UpdateSpellMove()
	{
		if (m_IsMoveing)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * m_RunSpeed * Time.smoothDeltaTime;
			motion -= new Vector3(0f, 4f, 0f) * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
		}
		else
		{
			Vector3 zero = Vector3.zero;
			zero -= new Vector3(0f, 4f, 0f) * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(zero);
		}
		PlayerController.Instance.RefreshPosition();
	}

	public void ManagedUpdate()
	{
		using (PlayerState1.Auto())
		{
			if (WorldManager.Instance.m_bLoadingScene || !PlayerController.Instance.enabled || PlayerController.Instance.m_MoveComponent.ispathfinding || PlayerController.Instance.m_PauseStateUpdate || (MySceneManager.Instance != null && MySceneManager.Instance.IsLoading() && m_MoveState == MoveState.MS_IDLE && LoadingView.Instance != null))
			{
				return;
			}
			if (_StateTimeOfDurationLastState != m_MoveState)
			{
				_StateTimeOfDuration = 0f;
			}
			_StateTimeOfDurationLastState = m_MoveState;
			_StateTimeOfDuration += Time.deltaTime;
			m_Timedelta -= Time.deltaTime;
			if (m_Timedelta < 0f)
			{
				m_Timedelta = 1f;
				QingGongGraphMgr qingGongGraphMgr = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr;
				QingGong_node activeNodeByType = qingGongGraphMgr.GetActiveNodeByType((int)m_MoveState);
				if (activeNodeByType != null && activeNodeByType.useCostPerSecond != 0 && m_ComsumeQingGong)
				{
					int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
					int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
					int attriResult3 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoXue);
					int num = Mathf.RoundToInt((float)activeNodeByType.useCostPerSecond * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QingGongXiaoHaoReduce, attriResult3));
					int num2 = activeNodeByType.useCostPerSecond - num;
					if (num2 <= 0)
					{
						num2 = 0;
					}
					num2 = Mathf.FloorToInt((float)(num2 * Mathf.FloorToInt(_StateTimeOfDuration / 5f)) * 1.2f);
					int value = attriResult - num2;
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, value, 0, attriResult2);
					MonoSingleton<PlayerActionStateUI>.Instance.UpdateQinggong(activeNodeByType.nameId, activeNodeByType.nameId);
					qingGongGraphMgr.OnUseQingGong(activeNodeByType.id);
				}
			}
		}
		using (PlayerState2.Auto())
		{
			if (!Tools.HasOtherViewOpen())
			{
				if (Input.GetMouseButtonDown(1))
				{
					m_bRightMouseDown = true;
				}
				if (Input.GetMouseButtonUp(1))
				{
					m_bRightMouseDown = false;
				}
				if (PlayerController.Instance.m_ChargingSpell != null && m_bRightMouseDown)
				{
					Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
					eulerAngles.x = 0f;
					eulerAngles.z = 0f;
					m_PlayerController.transform.rotation = Quaternion.Euler(eulerAngles);
				}
			}
		}
		using (PlayerState3.Auto())
		{
			if (PlayerController.Instance.IsCastingSpellAnim() && !m_IsDashing)
			{
				if (m_MoveState != MoveState.MS_IDLE)
				{
					m_MoveState = MoveState.MS_IDLE;
				}
				if (WorldManager.IsOnWater(PlayerController.Instance.transform.position, 0.9f))
				{
					EnterState(MoveState.MS_SWIMIDLE);
				}
				if (PlayerController.Instance.IsCastingMoveSpell())
				{
					UpdateSpellMove();
				}
				UpdateDashKeyInput();
				return;
			}
			if (!Physics.SphereCast(PlayerController.Instance.transform.position + Vector3.up * 10f, 0.5f, -Vector3.up, out uphitInfo))
			{
				return;
			}
		}
		using (PlayerState4.Auto())
		{
			UpdateFlying();
		}
		using (PlayerState5.Auto())
		{
			UpdateSlopeVelocity();
			UpdateState();
		}
		using (PlayerState6.Auto())
		{
			UpdateKey();
		}
		UpdateTurnAnim();
		UpdateQianXing();
	}

	public void UpdateFlying()
	{
		if (!isFlying)
		{
			flyUpSpeed = 0f;
			return;
		}
		flyUpSpeed += (0f - gravity) * Time.deltaTime;
		if (m_MoveState == MoveState.MS_qianjingzhui)
		{
			if (flyUpSpeed <= -32f)
			{
				flyUpSpeed = -32f;
			}
		}
		else if (flyUpSpeed <= -16f)
		{
			flyUpSpeed = -16f;
		}
		if (!(flyUpSpeed <= 0f))
		{
			return;
		}
		if (m_MoveState == MoveState.MS_FLY3)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_03", 0.99f) && !PlayerController.Instance.m_AnimationComponent.IsInTransition())
			{
				m_StateManager.canPaQianginFall = true;
				EnterState(MoveState.MS_FALL);
			}
		}
		else if (m_MoveState == MoveState.MS_FLY4)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly04_start", 0.99f) && !PlayerController.Instance.m_AnimationComponent.IsInTransition())
			{
				m_StateManager.canPaQianginFall = true;
				if (!WorldManager.Instance.IsJumpHold())
				{
					EnterState(MoveState.MS_FALL);
				}
			}
		}
		else if (m_MoveState != MoveState.MS_FALL && m_MoveState != MoveState.MS_FLY_WATER1 && m_MoveState != MoveState.MS_FLY_WATER2 && m_MoveState != MoveState.MS_FLY_WATER3 && m_MoveState != MoveState.MS_MA_IDLE && m_MoveState != MoveState.MS_MA_RUN && m_MoveState != MoveState.MS_MA_FALL && m_MoveState != MoveState.MS_MA_JUMP && m_MoveState != MoveState.MS_CALL_SHANG_MA && m_MoveState != MoveState.MS_CALL_XIA_MA && m_MoveState != MoveState.MS_qianjingzhui && m_MoveState != MoveState.MS_FLY4_HOLD && m_MoveState != MoveState.MS_RUN_TAXUE)
		{
			m_StateManager.canPaQianginFall = true;
			EnterState(MoveState.MS_FALL);
		}
	}

	public float GetYSpeed()
	{
		if (!isFlying)
		{
			return 0f;
		}
		if (m_MoveState == MoveState.MS_FLY4_HOLD)
		{
			flyUpSpeed = 0f - glideYSpeed;
		}
		return flyUpSpeed;
	}

	public void UpdateKey()
	{
		if (!m_bEnable || !PlayerController.Instance.m_AllowPlayerAction || !NpcChatView.isDialogueClosed || !AnswerViewNew.isDialogueClosed || PlayerController.Instance.m_bBanMoveByScript || PlayerController.Instance.DoingAction || m_PlayerController.IsInControlBuff() || MainViewSettings.Instance.ActiveSelf)
		{
			return;
		}
		if (WorldManager.Instance.IsClickJump() && !Tools.HasOtherViewOpen())
		{
			OnJumpClick();
		}
		if ((Input.GetMouseButtonDown(1) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.Main.QingShenGong.WasPerformedThisFrame())) && AppGame.Instance.m_LockCameraView)
		{
			OnLeftCtrlClick();
		}
		if (Input.GetMouseButtonDown(1) && AppGame.Instance.m_LockCameraView)
		{
			OnLeftCtrlClick();
		}
		if (Input.GetKeyDown(KeyCode.LeftShift) && !AppGame.Instance.m_LockCameraView)
		{
			OnLeftCtrlClick();
		}
		if (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.QingGong.WasPerformedThisFrame())
		{
			OnRun2Click();
		}
		if (AppGame.Instance.m_MobileTest && MonoSingleton<PlayerStatusUI>.Instance.IsDashLongPress)
		{
			OnRun2ClickOnMobile();
		}
		if (Input.GetKeyDown(KeyCode.LeftControl) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.QianXing.WasPerformedThisFrame()))
		{
			OnQianXingClick();
		}
		KeyCode keyCode = KeyCode.None;
		if (m_DirKeyList == null)
		{
			RefreshDirKeyList();
		}
		if (UpdateDashKeyInput())
		{
			return;
		}
		bool flag = false;
		foreach (KeyCode dirKey in m_DirKeyList)
		{
			flag = Input.GetKeyDown(dirKey);
			if (flag)
			{
				keyCode = dirKey;
				break;
			}
		}
		if (dirKeyCount == 0)
		{
			if (flag)
			{
				m_LastDirKey2Time = Time.realtimeSinceStartup;
				dirKeyCount = 1;
				m_LastDirKey = keyCode;
			}
		}
		else if (dirKeyCount == 1)
		{
			if (Time.realtimeSinceStartup - m_LastDirKey2Time <= 0.3f)
			{
				if (flag && m_LastDirKey == keyCode)
				{
					m_LastDirKey2Time = Time.realtimeSinceStartup;
					dirKeyCount = 2;
				}
			}
			else
			{
				dirKeyCount = 0;
			}
		}
		else if (dirKeyCount == 2)
		{
			if (Singleton<ExInputSystem>.Instance.GetKey(KeyValue.MoveForward))
			{
				OnRun2Click();
			}
			dirKeyCount = 0;
		}
	}

	public void RefreshDirKeyList()
	{
		m_DirKeyList = new List<KeyCode>
		{
			Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveForward),
			Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveForward),
			Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveBehind),
			Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveBehind),
			Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveLeft),
			Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveLeft),
			Singleton<ExInputSystem>.Instance.GetInputF(KeyValue.MoveRight),
			Singleton<ExInputSystem>.Instance.GetInputS(KeyValue.MoveRight)
		};
	}

	private bool UpdateDashKeyInput()
	{
		if (m_isQiju)
		{
			return true;
		}
		KeyCode key = KeyCode.None;
		if (m_DirKeyList == null)
		{
			RefreshDirKeyList();
		}
		foreach (KeyCode dirKey in m_DirKeyList)
		{
			if (Input.GetKey(dirKey))
			{
				key = dirKey;
			}
		}
		if (AppGame.Instance.m_LockCameraView)
		{
			if ((Singleton<ExInputSystem>.Instance.GetKey(KeyValue.DashRightClick) || (WorldManager.Instance.IsEnabledMainShouBing() && !WorldManager.Instance.m_PlayerInputAction.Main.JiNeng3.WasPerformedThisFrame() && WorldManager.Instance.m_PlayerInputAction.Main.QingShenGong.WasPerformedThisFrame())) && m_PlayerController != null && m_PlayerController.m_AllowPlayerAction)
			{
				OnDashClick(key);
				dirKeyCount = 0;
				return true;
			}
		}
		else if ((Singleton<ExInputSystem>.Instance.GetKey(KeyValue.DashShift) || (WorldManager.Instance.IsEnabledMainShouBing() && !WorldManager.Instance.m_PlayerInputAction.Main.JiNeng3.WasPerformedThisFrame() && WorldManager.Instance.m_PlayerInputAction.Main.QingShenGong.WasPerformedThisFrame())) && m_PlayerController != null && m_PlayerController.m_AllowPlayerAction)
		{
			OnDashClick(key);
			dirKeyCount = 0;
			return true;
		}
		return false;
	}

	public bool OnDashClick2(KeyCode currentDirKeyHold)
	{
		if (m_PlayerController != null && m_PlayerController.m_AllowPlayerAction)
		{
			OnDashClick(currentDirKeyHold);
			dirKeyCount = 0;
			return true;
		}
		return false;
	}

	public void SetEnable(bool enable)
	{
		m_bEnable = enable;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(temppos, 0.15f);
	}

	public void OnDashClick(KeyCode key)
	{
		if (m_PlayerStateData == null)
		{
			m_PlayerStateData = ResourceManager.Instance.GetPrefabMix<PlayerStateData>("Prefab/PlayerStateData.asset");
		}
		if (m_MoveState != MoveState.MS_IDLE && m_MoveState != MoveState.MS_RUN && m_MoveState != MoveState.MS_RUN2 && m_MoveState != MoveState.MS_MOVE_LOCK_BACK && m_MoveState != MoveState.MS_MOVE_LOCK_RIGHT && m_MoveState != MoveState.MS_MOVE_LOCK_LEFT && m_MoveState != MoveState.MS_MOVE_LOCK)
		{
			return;
		}
		bool flag = key == KeyCode.None && Input.GetAxis("Horizontal") == 0f && Input.GetAxis("Vertical") == 0f;
		bool flag2 = WorldManager.Instance.m_PlayerInputAction != null && !WorldManager.Instance.m_PlayerInputAction.Main.Move.IsPressed();
		if (!WorldManager.Instance.IsShouBing())
		{
			if (flag)
			{
				return;
			}
		}
		else if (flag && flag2)
		{
			return;
		}
		if (m_MoveState == MoveState.MS_RUN2)
		{
			if (EnterCheckQingGongState(MoveState.MS_RUN_TAXUE))
			{
				EnterState(MoveState.MS_RUN_TAXUE);
			}
		}
		else if (EnterCheckQingGongState(MoveState.MS_DASH_BACK))
		{
			EnterState(MoveState.MS_DASH_BACK);
		}
		else if (EnterCheckQingGongState(MoveState.MS_DASH_RIGHT))
		{
			EnterState(MoveState.MS_DASH_RIGHT);
		}
		else if (EnterCheckQingGongState(MoveState.MS_DASH_LEFT))
		{
			EnterState(MoveState.MS_DASH_LEFT);
		}
		else if (EnterCheckQingGongState(MoveState.MS_DASH_FRONT))
		{
			EnterState(MoveState.MS_DASH_FRONT);
		}
	}

	private void OnRun2ClickOnMobile()
	{
		if (m_MoveState == MoveState.MS_RUN)
		{
			if (EnterCheckQingGongState(MoveState.MS_RUN2))
			{
				EnterState(MoveState.MS_RUN2);
			}
		}
		else if (m_MoveState == MoveState.MS_SWIM && EnterCheckQingGongState(MoveState.MS_RUN_WATER))
		{
			EnterState(MoveState.MS_RUN_WATER);
		}
	}

	public void OnRun2Click()
	{
		if (m_MoveState == MoveState.MS_IDLE || m_MoveState == MoveState.MS_RUN)
		{
			if (EnterCheckQingGongState(MoveState.MS_RUN2))
			{
				EnterState(MoveState.MS_RUN2);
			}
		}
		else if ((m_MoveState == MoveState.MS_SWIM || m_MoveState == MoveState.MS_SWIMIDLE) && EnterCheckQingGongState(MoveState.MS_RUN_WATER))
		{
			EnterState(MoveState.MS_RUN_WATER);
		}
	}

	private void OnQianXingClick()
	{
		if (!m_PlayerController.CanQianXing)
		{
			return;
		}
		if (m_PlayerController.IsInSightCombat())
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantqianxing);
			return;
		}
		if (beFound)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.befound);
			return;
		}
		if (m_MoveState == MoveState.MS_QIANXING)
		{
			EnterState(MoveState.MS_IDLE);
		}
		if (m_MoveState == MoveState.MS_IDLE || m_MoveState == MoveState.MS_RUN)
		{
			EnterState(MoveState.MS_QIANXING);
		}
	}

	public bool CanTranslateToState(MoveState state)
	{
		if (state == MoveState.MS_FLY_PAQIANG1 && (m_MoveState == MoveState.MS_IDLE || m_MoveState == MoveState.MS_RUN || m_MoveState == MoveState.MS_RUN2 || m_MoveState == MoveState.MS_ONGROUND))
		{
			return true;
		}
		return false;
	}

	public void OnJumpClick()
	{
		if (m_isQiju)
		{
			return;
		}
		if (CanTranslateToState(MoveState.MS_FLY_PAQIANG1))
		{
			Ray ray = new Ray(PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * 0.6f + new Vector3(0f, 1.4f, 0f), PlayerController.Instance.transform.forward);
			int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerTree);
			RaycastHit[] array = Physics.SphereCastAll(ray, 0.39f, 1f, layerMask);
			bool flag = false;
			RaycastHit[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit jumpHit = array2[i];
				if (jumpHit.collider != null && !jumpHit.collider.gameObject.name.Contains("terrain") && !(jumpHit.collider.gameObject.GetComponent<Volume>() != null))
				{
					m_StateManager.jumpHit = jumpHit;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Vector3 normalized = m_StateManager.jumpHit.normal.normalized;
				if ((double)normalized.y < 0.4 && (double)normalized.y > -0.4)
				{
					if (m_StateManager.jumpHit.collider.gameObject.layer == LayerManager.layerTree && m_StateManager.jumpHit.point != Vector3.zero)
					{
						if (EnterCheckQingGongState(MoveState.MS_FLY_PASHU1))
						{
							EnterState(MoveState.MS_FLY_PASHU1);
							return;
						}
					}
					else if (EnterCheckQingGongState(MoveState.MS_FLY_PAQIANG1))
					{
						EnterState(MoveState.MS_FLY_PAQIANG1);
						return;
					}
				}
				else if (Debuger.EnableLog)
				{
					Vector3 vector = normalized;
					Debuger.Log("normal failed:" + vector.ToString());
				}
			}
		}
		switch (m_MoveState)
		{
		case MoveState.MS_IDLE:
		case MoveState.MS_RUN:
		case MoveState.MS_RUN2:
		case MoveState.MS_WAll_WALK:
		case MoveState.MS_ONGROUND:
		case MoveState.MS_RUN_TAXUE:
			EnterState(MoveState.MS_FLY1);
			break;
		case MoveState.MS_FLY1:
			if (EnterCheckQingGongState(MoveState.MS_FLY2))
			{
				EnterState(MoveState.MS_FLY2);
			}
			break;
		case MoveState.MS_MA_IDLE:
		case MoveState.MS_MA_RUN:
			EnterState(MoveState.MS_MA_JUMP);
			break;
		case MoveState.MS_QIANXING:
			EnterState(MoveState.MS_IDLE);
			break;
		}
	}

	public bool OnLeftCtrlClick()
	{
		if (isFlying && PlayerController.Instance != null)
		{
			if (m_MoveState == MoveState.MS_MA_JUMP || m_MoveState == MoveState.MS_MA_RUN || m_MoveState == MoveState.MS_MA_FALL || m_MoveState == MoveState.MS_MA_IDLE)
			{
				return false;
			}
			bool flag = false;
			if (m_MoveState == MoveState.MS_FLY3 && _StateTime >= 1f)
			{
				flag = true;
			}
			else if (m_MoveState == MoveState.MS_FALL)
			{
				flag = true;
			}
			if (flag)
			{
				Vector3 position = PlayerController.Instance.Position;
				if (Physics.Raycast(position + Vector3.up * 0.5f, Vector3.down, out var hitInfo, 5000f, 134913, QueryTriggerInteraction.Ignore) && position.y - hitInfo.point.y > 3f && EnterCheckQingGongState(MoveState.MS_qianjingzhui))
				{
					EnterState(MoveState.MS_qianjingzhui);
					return true;
				}
			}
		}
		return false;
	}

	private void PlayerStateSound(MoveState moveState)
	{
		QingGongGraphMgr qingGongGraphMgr = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr;
		QingGong_node activeNodeByType = qingGongGraphMgr.GetActiveNodeByType((int)moveState);
		QingGong_node nodeByType = qingGongGraphMgr.GetNodeByType((int)moveState);
		if (activeNodeByType != null && nodeByType != null && !string.IsNullOrEmpty(nodeByType.sound))
		{
			AudioController.PlayBtn(nodeByType.sound);
		}
	}

	public void ForceExitQianXingState()
	{
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.qianxingjiechu);
		EnterState(MoveState.MS_IDLE);
		beFound = true;
		m_QianXingTimer = 0f;
	}

	private void UpdateQianXing()
	{
		if (beFound)
		{
			m_QianXingTimer += Time.deltaTime;
			if (m_QianXingTimer > 2.5f)
			{
				beFound = false;
				m_QianXingTimer = 0f;
			}
		}
	}

	public float ModifyLoadDistance()
	{
		switch (m_MoveState)
		{
		case MoveState.MS_FLY2:
		case MoveState.MS_FLY3:
			return -2100f;
		case MoveState.MS_FLY4:
		case MoveState.MS_FLY4_HOLD:
			return -2400f;
		default:
			return 0f;
		}
	}
}
