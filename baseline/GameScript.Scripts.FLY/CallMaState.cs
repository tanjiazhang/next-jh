using SweetPotato;

namespace GameScript.Scripts.FLY;

internal class CallMaState : IPlayerState
{
	public CallMaState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_MA)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("ma_born", "idle");
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_SHANG_MA)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("ma_up", "ma_idle");
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_XIA_MA)
		{
			PlayerController.Instance.m_EnableRootMoveGravity = false;
			PlayerController.Instance.m_EnableRootMove = true;
			PlayerController.Instance.m_RootMoveSpeed = 1f;
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("ma_down", "idle");
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_MA)
		{
			if (!PlayerController.Instance.m_AnimationComponent.IsAnimName("ma_born"))
			{
				if (stateComponent.IsMoving)
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
				}
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_SHANG_MA)
		{
			if (!PlayerController.Instance.m_AnimationComponent.IsAnimName("ma_up"))
			{
				if (stateComponent.IsMoving)
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_RUN);
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_IDLE);
				}
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_CALL_XIA_MA && !PlayerController.Instance.m_AnimationComponent.IsAnimName("ma_down"))
		{
			stateComponent.isFlying = false;
			if (stateComponent.IsMoving)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
			}
			else
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			}
			PlayerController.Instance.m_EnableRootMove = false;
			PlayerController.Instance.m_EnableRootMoveGravity = true;
			PlayerController.Instance.m_RootMoveSpeed = 0f;
			PlayerController.Instance.m_HorseComponent.HideHorse();
		}
	}
}
