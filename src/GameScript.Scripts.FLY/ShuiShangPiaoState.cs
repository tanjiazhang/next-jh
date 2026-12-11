using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class ShuiShangPiaoState : IPlayerState
{
	public ShuiShangPiaoState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateManager.jumpClicked = false;
		PlayerController.Instance.m_EnableRootMove = false;
		stateComponent.flyUpSpeed = stateComponent.WaterJumpSpeed;
		stateComponent.isFlying = true;
		PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
		PlayerController.Instance.transform.rotation = Quaternion.Euler(stateComponent.m_LastMoveDirection);
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER1)
		{
			stateComponent.gravity = stateComponent.waterGravity;
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_shuishangpiao1", "fall", 0.2f, 0.2f);
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_shuishangpiao_1", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER2)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_shuishangpiao2", "fall", 0.2f, 0.2f);
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_shuishangpiao_2", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER3)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_shuishangpiao3", "fall", 0.2f, 0.2f);
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_shuishangpiao_3", PlayerController.Instance.gameObject, follow: true);
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (WorldManager.Instance.IsClickJump() && stateComponent.GetYSpeed() < 0f)
		{
			int layerMask = 1 << LayerManager.layerWater;
			if (Physics.Raycast(stateComponent.m_PlayerController.transform.position + Vector3.up * 2f, -Vector3.up, out var hitInfo, 10f, layerMask))
			{
				float num = stateComponent.m_PlayerController.transform.position.y - hitInfo.point.y;
				if (num < stateComponent.waterFlyTolerence && num > 0f)
				{
					stateManager.jumpClicked = true;
				}
			}
		}
		float num2 = stateComponent.WaterJumpMoveSpeed1;
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER2)
		{
			num2 = stateComponent.WaterJumpMoveSpeed2;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER3)
		{
			num2 = stateComponent.WaterJumpMoveSpeed3;
		}
		Vector3 motion = PlayerController.Instance.transform.forward * num2 * Time.smoothDeltaTime;
		PlayerController.Instance.m_CharacterController.Move(motion);
		float y = stateComponent.GetYSpeed() * Time.smoothDeltaTime;
		Vector3 motion2 = new Vector3(0f, y, 0f);
		CollisionFlags collisionFlags = PlayerController.Instance.m_CharacterController.Move(motion2);
		PlayerController.Instance.RefreshPosition();
		if (stateManager.jumpClicked)
		{
			int layerMask2 = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
			if (Physics.Raycast(stateComponent.m_PlayerController.transform.position + Vector3.up * 2f, -Vector3.up, out var hitInfo2, 10f, layerMask2) && hitInfo2.collider.gameObject.layer == LayerManager.layerWater && stateComponent.m_PlayerController.transform.position.y - hitInfo2.point.y <= 0.1f)
			{
				if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER1)
				{
					if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER2))
					{
						stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER2);
						return;
					}
				}
				else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER2)
				{
					if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER3))
					{
						stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER3);
						return;
					}
				}
				else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_WATER3 && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER1))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER1);
					return;
				}
			}
		}
		stateManager.EnterSwimCheck();
		if (collisionFlags == CollisionFlags.Below)
		{
			if (WorldManager.IsOnWater(stateComponent.m_PlayerController.transform.position, 0.9f))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
			}
			else
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_ONGROUND);
			}
		}
	}
}
