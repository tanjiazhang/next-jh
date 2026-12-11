using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class ShenXingBaiBianState : IPlayerState
{
	public ShenXingBaiBianState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_qianjinzhui_1", "fly_qianjinzhui_2", 0.2f, 0.1f);
		stateManager.fallStartPos = PlayerController.Instance.Position;
		stateComponent.PlayTrail();
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		Vector3 moveVector = Vector3.zero;
		if (stateManager.stateTime < 0.5f)
		{
			stateComponent.m_PlayerController.m_EnableRootMove = true;
			stateComponent.m_PlayerController.m_EnableRootMoveGravity = false;
		}
		else
		{
			stateComponent.m_PlayerController.m_EnableRootMove = false;
			stateComponent.m_PlayerController.m_EnableRootMoveGravity = true;
			float y = 0f - Mathf.Lerp(0f, 20f * Time.smoothDeltaTime, (stateManager.stateTime - 0.5f) / 0.5f);
			moveVector = new Vector3(0f, y, 0f);
		}
		stateManager.CollisionBelowOnMove(moveVector);
		stateManager.EnterSwimCheck();
	}
}
