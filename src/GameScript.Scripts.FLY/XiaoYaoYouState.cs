using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class XiaoYaoYouState : IPlayerState
{
	public XiaoYaoYouState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4)
		{
			stateManager.jumpClicked = false;
			stateComponent.gravity = stateComponent.JumpInitSpeed3 / 3f;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly04_start", "fall", 0.1f, 0.1f);
			stateComponent.flyUpSpeed = stateComponent.JumpInitSpeed3;
			stateComponent.isFlying = true;
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_3150_fly04_ying_star", PlayerController.Instance.gameObject, follow: true);
			if (WorldManager.Instance.m_PlayerVMFreeCamera.isActiveAndEnabled)
			{
				WorldManager.Instance.m_PlayerVMFreeCamera.EnableForceTargetScrrolScale(8f);
			}
			stateComponent.PlayTrail();
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4_HOLD)
		{
			stateManager.jumpClicked = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly04_loop", 0.1f);
			stateComponent.isFlying = true;
			if (WorldManager.Instance.m_PlayerVMFreeCamera.isActiveAndEnabled)
			{
				WorldManager.Instance.m_PlayerVMFreeCamera.EnableForceTargetScrrolScale(8f);
			}
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_3150_fly04_ying_loop", PlayerController.Instance.gameObject, follow: true);
			stateComponent.PlayTrail();
		}
	}

	public override void DoBeforeExitState()
	{
		WorldManager.Instance.m_PlayerVMFreeCamera.DisableForceTargetScrrolScale();
	}

	public override void UpdateState()
	{
		float y = stateComponent.GetYSpeed() * Time.smoothDeltaTime;
		Vector3 moveVector = new Vector3(0f, y, 0f);
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4 && PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly04_start", 0.99f) && WorldManager.Instance.IsJumpHold())
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY4_HOLD);
			return;
		}
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4_HOLD && ((!AppGame.Instance.m_MobileTest && !WorldManager.Instance.IsJumpHold()) || (AppGame.Instance.m_MobileTest && JoystickView.Instance != null && !JoystickView.Instance.IsOperate) || stateComponent.GetQingGongValue() <= 0))
		{
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			return;
		}
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4_HOLD)
		{
			moveVector += PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * 1.5f * Time.smoothDeltaTime;
		}
		else
		{
			moveVector += PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * 2.5f * Time.smoothDeltaTime;
		}
		stateManager.CollisionBelowOnMove(moveVector);
		stateManager.EnterSwimCheck();
		stateManager.EnterYouQiangShuStateCheck();
		if (stateManager.isFrontQiang)
		{
			stateManager.EnterFeiYanZouBiStateCheck();
			if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY4_HOLD)
			{
				PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly04_fall", "fall", 0.1f, 0.1f);
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
		}
	}
}
