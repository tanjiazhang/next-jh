using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class LingKongTaXuState : IPlayerState
{
	public LingKongTaXuState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY2)
		{
			stateManager.jumpClicked = false;
			stateComponent.gravity = stateComponent.m_JumpGravity2;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_02", "fall", 0.1f, 0.1f);
			stateComponent.flyUpSpeed = stateComponent.JumpInitSpeed2;
			stateComponent.isFlying = true;
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_fly02", PlayerController.Instance.gameObject, follow: true);
			stateComponent.PlayTrail();
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY3)
		{
			stateManager.jumpClicked = false;
			stateComponent.gravity = stateComponent.m_JumpGravity3;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_03", 0.1f);
			stateComponent.flyUpSpeed = stateComponent.JumpInitSpeed3;
			stateComponent.isFlying = true;
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_fly02", PlayerController.Instance.gameObject, follow: true);
			stateComponent.PlayTrail();
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		float y = stateComponent.GetYSpeed() * Time.smoothDeltaTime;
		Vector3 moveVector = new Vector3(0f, y, 0f);
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY3)
		{
			moveVector += PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * 1.5f * Time.smoothDeltaTime;
		}
		else
		{
			moveVector += PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * Time.smoothDeltaTime;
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
