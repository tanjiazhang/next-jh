using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class YunLongState : IPlayerState
{
	public YunLongState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.isFlying = false;
		PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
		PlayerController.Instance.m_AnimationComponent.PlayAnim("lingbo_4", 0.05f);
		PlayerController.Instance.m_AnimationComponent.m_secAnimQueue.Clear();
		PlayerController.Instance.m_AnimationComponent.QueueSecAnim("lingbo_4_loop", 0.05f);
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.IsMoving)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.RunSpeed2 * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
			if (stateComponent.GetQingGongValue() <= 0)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			int layerMask = 1 << LayerManager.layerWater;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 2f, Vector3.down, out var hitInfo, 10f, layerMask))
			{
				PlayerController.Instance.transform.position = hitInfo.point;
				if (WorldManager.Instance.IsClickJump() && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER1))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER1);
					return;
				}
			}
			if (!WorldManager.IsOnWater(PlayerController.Instance.transform.position))
			{
				if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN2))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN2);
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
				}
			}
		}
		else
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
	}
}
