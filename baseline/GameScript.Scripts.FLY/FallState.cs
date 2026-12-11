using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class FallState : IPlayerState
{
	public FallState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.gravity = 6.86f;
		if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_01" && PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_02" && PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly04_fall")
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fall", 0.2f);
			if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_FLY4 || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_FLY4_HOLD)
			{
				stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_3150_fly04_ying_end", PlayerController.Instance.gameObject, follow: true);
			}
			else
			{
				stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_fall", PlayerController.Instance.gameObject, follow: true);
			}
		}
		stateComponent.isFlying = true;
		stateManager.fallStartPos = PlayerController.Instance.Position;
		stateComponent.PlayTrail();
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		float y = stateComponent.GetYSpeed() * Time.smoothDeltaTime;
		Vector3 moveVector = new Vector3(0f, y, 0f);
		if (stateComponent.IsMoving)
		{
			if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN2 || stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN_TAXUE)
			{
				moveVector += PlayerController.Instance.transform.forward * stateComponent.RunSpeed2 * Time.smoothDeltaTime;
			}
			else
			{
				moveVector += PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * Time.smoothDeltaTime;
			}
		}
		if (stateManager.slopeSlideVelocity != Vector3.zero)
		{
			moveVector = stateManager.slopeSlideVelocity * Time.deltaTime;
			moveVector.y = y;
		}
		stateManager.CollisionBelowOnMove(moveVector);
		stateManager.EnterSwimCheck();
		stateManager.EnterYouQiangShuStateCheck();
		if (WorldManager.Instance.IsClickJump())
		{
			stateManager.jumpClicked = true;
		}
		if (stateManager.isFrontQiang)
		{
			stateManager.EnterFeiYanZouBiStateCheck();
		}
		if (stateManager.jumpClicked && stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_FLY1 && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY2))
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY2);
		}
		else if (stateManager.jumpClicked && !stateManager.fallJumped && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY2))
		{
			stateManager.fallJumped = true;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY2);
		}
		else if (stateManager.jumpClicked && stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_FLY2 && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY3))
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY3);
		}
		else if (stateManager.jumpClicked && stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_FLY3 && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY4))
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY4);
		}
		else
		{
			if (!stateManager.jumpClicked)
			{
				return;
			}
			int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
			if (Physics.Raycast(stateComponent.m_PlayerController.transform.position + Vector3.up * 0.5f, Vector3.down, out var hitInfo, 1f, layerMask) && hitInfo.collider.gameObject.layer == LayerManager.layerWater)
			{
				float num = stateComponent.m_PlayerController.transform.position.y - hitInfo.point.y;
				if (num < 0.1f && num > 0f && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER1))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER1);
				}
			}
		}
	}
}
