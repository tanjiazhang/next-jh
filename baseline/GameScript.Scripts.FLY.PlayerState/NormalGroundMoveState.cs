using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY.PlayerState;

internal class NormalGroundMoveState : IPlayerState
{
	private bool m_Idle_Checked;

	private const float m_TurnAnimTime = 0.5f;

	private float m_TurnAnimTimer;

	public NormalGroundMoveState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE1)
		{
			stateComponent.m_MoveState = PlayerStateComponent.MoveState.MS_IDLE;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idle", 0.1f);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE)
		{
			stateComponent.RemoveTrail();
			m_Idle_Checked = false;
			if (!stateManager.playAnim)
			{
				return;
			}
			if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() == "run_to_combatrun")
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("idle_to_combatidle", "combatidle", 0.2f, 0.2f);
				return;
			}
			if (stateComponent.m_isQiju)
			{
				PlayerController.Instance.m_AnimationComponent.PlayAnim("qiyu_qiju_daiji", 0.2f);
				return;
			}
			float fadetime = 0.2f;
			if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN2)
			{
				fadetime = 0.02f;
			}
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idle", fadetime);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN)
		{
			stateComponent.RemoveTrail();
			if (stateComponent.m_isQiju)
			{
				PlayerController.Instance.m_AnimationComponent.PlayAnim("qiyu_qiju_zoulu", 0.2f);
			}
			else if (stateComponent.m_PlayerController.IsInSightCombat() && !PlayerController.Instance.IsCastingMovableSpell())
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("run", "idle", 0.2f, 0.2f);
			}
			else if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_DASH_BACK || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_DASH_LEFT || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_DASH_FRONT || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_DASH_RIGHT || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_TURNING)
			{
				stateComponent.m_PlayerController.m_AnimationComponent.EnterBlendTree(BlendTreeType.FreeMove_Run, 0.2f);
			}
			else if (stateComponent.m_PlayerController.m_AnimationComponent.GetCurAnim().ToLower().Contains("idle_1"))
			{
				stateComponent.m_PlayerController.m_AnimationComponent.EnterBlendTree(BlendTreeType.FreeMove_Run);
			}
			else
			{
				stateComponent.m_PlayerController.m_AnimationComponent.EnterBlendTree(BlendTreeType.FreeMove_Run, 0.1f);
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_ONGROUND)
		{
			if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_qianjingzhui)
			{
				PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_qianjinzhui_3", "idle", 0.1f, 0.1f);
			}
			else
			{
				PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("jump_on_ground", "idle", 0f, 0.1f);
			}
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_ground", PlayerController.Instance.gameObject, follow: true);
			stateComponent.isFlying = false;
			stateComponent.flyUpSpeed = 0f;
			stateComponent.RemoveTrail();
		}
	}

	public override void DoBeforeExitState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN)
		{
			EffectManager.Instance.RemoveEffect(stateManager.sfx_trail_bip001);
			stateManager.sfx_trail_bip001 = -1L;
		}
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE)
		{
			if (!m_Idle_Checked && WorldManager.IsOnWater(stateComponent.m_PlayerController.transform.position, 0.9f))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIMIDLE);
				return;
			}
			if (!m_Idle_Checked && !stateComponent.IsOnGround(stateComponent.m_PlayerController.transform.position, 2f))
			{
				stateManager.canPaQianginFall = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			m_Idle_Checked = true;
			if (AppGame.Instance.DragPos || MySceneManager.Instance.IsLoading())
			{
				return;
			}
			_ = stateComponent.m_PlayerController.transform.position;
			if (stateManager.slopeSlideVelocity != Vector3.zero)
			{
				if (PlayerController.Instance.gameObject.activeSelf)
				{
					PlayerController.Instance.m_CharacterController.Move(stateManager.slopeSlideVelocity * Time.deltaTime);
				}
			}
			else if (stateManager.idleMoveVector != Vector3.zero && PlayerController.Instance.gameObject.activeSelf)
			{
				PlayerController.Instance.m_CharacterController.Move(stateManager.idleMoveVector * Time.deltaTime);
			}
			Vector3 position = stateComponent.m_PlayerController.transform.position;
			int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
			if (Physics.Raycast(position + Vector3.up * 1f, -Vector3.up, out var hitInfo, 2f, layerMask) && hitInfo.collider.gameObject.layer == LayerManager.layerWater && WorldManager.IsOnWater(position) && position.y - WorldManager.GetWaterPos(position).y <= -0.9f)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
				return;
			}
			if (!stateComponent.IsOnGround(stateComponent.m_PlayerController.transform.position, 2f))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			PlayerController.Instance.RefreshPosition();
			if (stateManager.stateTime >= 20f && !stateComponent.m_PlayerController.m_IsInCombat && !WorldManager.Instance.m_IsInJuQing && !stateComponent.m_isQiju && PlayerController.Instance.m_AnimationComponent.IsAnimName("idle"))
			{
				stateManager.stateTime = 0f;
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("idle_1", "idle", 0.1f);
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN)
		{
			float num = 0f;
			num = ((stateComponent.m_LastMoveState != PlayerStateComponent.MoveState.MS_DASH_BACK && stateComponent.m_LastMoveState != PlayerStateComponent.MoveState.MS_DASH_LEFT && stateComponent.m_LastMoveState != PlayerStateComponent.MoveState.MS_DASH_FRONT && stateComponent.m_LastMoveState != PlayerStateComponent.MoveState.MS_DASH_RIGHT) ? stateComponent.m_PlayerStateData.m_RunCurve.Evaluate(Mathf.Clamp(stateManager.stateTime, 0f, 1f)) : 1f);
			PlayerController.Instance.m_AnimationComponent.SetAnimatorsBlendTreeFloatValue(BlendTreeType.FreeMove_Run, "Dir", num);
			if (stateManager.slopeSlideVelocity != Vector3.zero)
			{
				PlayerController.Instance.m_CharacterController.Move(stateManager.slopeSlideVelocity * Time.smoothDeltaTime);
			}
			else if (stateComponent.IsMoving)
			{
				Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * Time.deltaTime;
				if (stateComponent.m_isQiju)
				{
					motion = PlayerController.Instance.transform.forward * Time.deltaTime;
				}
				motion += new Vector3(0f, -10f, 0f) * Time.deltaTime;
				motion *= Mathf.Min(num, 1f);
				PlayerController.Instance.m_CharacterController.Move(motion);
			}
			else
			{
				Vector3 zero = Vector3.zero;
				zero += new Vector3(0f, -10f, 0f) * Time.deltaTime;
				PlayerController.Instance.m_CharacterController.Move(zero);
			}
			PlayerController.Instance.RefreshPosition();
			if (WorldManager.IsOnWater(stateComponent.m_PlayerController.transform.position, 0.9f))
			{
				int layerMask2 = 1 << LayerManager.layerDefault;
				if (!Physics.Raycast(PlayerController.Instance.transform.position, PlayerController.Instance.transform.forward, out var hitInfo2, 0.3f, layerMask2) && !Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 0.3f, PlayerController.Instance.transform.forward, out hitInfo2, 0.3f, layerMask2))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
				}
			}
			else if (!stateComponent.IsOnGround(stateComponent.m_PlayerController.transform.position, 2f))
			{
				stateManager.canPaQianginFall = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
		}
		else
		{
			if (stateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_ONGROUND)
			{
				return;
			}
			if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_qianjingzhui)
			{
				if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_qianjinzhui_3")
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				}
			}
			else if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "jump_on_ground")
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			}
		}
	}
}
