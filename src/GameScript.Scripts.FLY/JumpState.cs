using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class JumpState : IPlayerState
{
	public JumpState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateManager.jumpClicked = false;
		stateComponent.gravity = stateComponent.m_JumpGravity1;
		PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
		if (stateComponent.m_LastMoveState == PlayerStateComponent.MoveState.MS_RUN2)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_01", "fall", 0.03f, 0.03f);
		}
		else
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_01", "fall", 0.1f, 0.1f);
		}
		stateComponent.flyUpSpeed = stateComponent.JumpInitSpeed1;
		stateComponent.isFlying = true;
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
		stateManager.CollisionBelowOnMove(moveVector);
		stateManager.EnterSwimCheck();
		stateManager.EnterYouQiangShuStateCheck();
		if (stateManager.isFrontQiang)
		{
			stateManager.EnterFeiYanZouBiStateCheck();
		}
	}
}
