using Excalibur;
using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class CaoShangFeiState : IPlayerState
{
	public CaoShangFeiState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("taxue_san", "swim_run", 0.05f, 0.05f);
		stateComponent.PlayTrail();
		stateComponent.isFlying = false;
		if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_TAXUE))
		{
			MonoSingleton<PlayerStatusUI>.Instance.SwitchDashIcon(bDaQingGong: true);
		}
	}

	public override void DoBeforeExitState()
	{
		MonoSingleton<PlayerStatusUI>.Instance.SwitchDashIcon(bDaQingGong: false);
	}

	public override void UpdateState()
	{
		if (stateComponent.IsMoving)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.RunSpeed2 * Time.deltaTime;
			if (stateManager.slopeSlideVelocity != Vector3.zero)
			{
				motion = stateManager.slopeSlideVelocity * Time.smoothDeltaTime;
			}
			else
			{
				motion += new Vector3(0f, -10f, 0f) * Time.deltaTime;
			}
			PlayerController.Instance.m_CharacterController.Move(motion);
			PlayerController.Instance.RefreshPosition();
		}
		if (WorldManager.IsOnWater(stateManager.lastPosition))
		{
			if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_WATER))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_WATER);
			}
			else
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
			}
		}
		else if (!stateComponent.IsOnGround(stateComponent.m_PlayerController.transform.position, 2f))
		{
			stateManager.canPaQianginFall = false;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) <= 0)
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
		}
	}
}
