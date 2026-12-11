using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class LockedMoveState : IPlayerState
{
	public LockedMoveState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.RemoveTrail();
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_LEFT)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("combatrun_left", "idle", 0.2f, 0.2f);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_RIGHT)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("combatrun_right", "idle", 0.2f, 0.2f);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_BACK)
		{
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("combatrun_back", "idle", 0.2f, 0.2f);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK)
		{
			PlayerController.Instance.m_AnimationComponent.EnterBlendTree(BlendTreeType.LockMove_Jian, 0.1f);
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_LEFT || stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_RIGHT || stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MOVE_LOCK_BACK)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * Time.smoothDeltaTime;
			if (AppGame.Instance.m_LockCameraView && WorldManager.Instance.m_PlayerVMFreeCamera.m_PlayerVMFreeCameraType == PlayerVMFreeCameraType.LockLook)
			{
				float x = stateComponent.m_MoveInput.x;
				float y = stateComponent.m_MoveInput.y;
				Vector3 forward = PlayerController.Instance.transform.forward;
				Vector3 right = PlayerController.Instance.transform.right;
				forward.y = 0f;
				right.y = 0f;
				motion = (forward.normalized * y + right.normalized * x) * stateComponent.m_RunSpeed * 0.5f * Time.smoothDeltaTime;
			}
			motion -= new Vector3(0f, 10f, 0f) * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
			PlayerController.Instance.RefreshPosition();
			if (WorldManager.IsOnWater(stateComponent.m_PlayerController.transform.position, 0.9f))
			{
				int layerMask = 1 << LayerManager.layerDefault;
				if (!Physics.Raycast(PlayerController.Instance.transform.position, PlayerController.Instance.transform.forward, out var hitInfo, 0.3f, layerMask) && !Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 0.3f, PlayerController.Instance.transform.forward, out hitInfo, 0.3f, layerMask))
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
			if (stateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_MOVE_LOCK)
			{
				return;
			}
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			PlayerController.Instance.m_AnimationComponent.SetAnimatorsBlendTreeFloatValue(BlendTreeType.LockMove_Jian, "X", axis);
			PlayerController.Instance.m_AnimationComponent.SetAnimatorsBlendTreeFloatValue(BlendTreeType.LockMove_Jian, "Y", axis2);
			Vector3 forward2 = Camera.main.transform.forward;
			Vector3 right2 = Camera.main.transform.right;
			forward2.y = 0f;
			right2.y = 0f;
			if (!PlayerController.Instance.m_EnableRootMove)
			{
				Vector3 zero = Vector3.zero;
				Vector3 vector = forward2.normalized * axis2 + right2.normalized * axis;
				zero = ((!(axis2 >= 0f)) ? (vector * stateComponent.m_RunSpeed * Time.deltaTime * stateComponent.m_PlayerStateData.m_LockMoveSpeedBackMut) : (vector * stateComponent.m_RunSpeed * Time.deltaTime * stateComponent.m_PlayerStateData.m_LockMoveSpeedFrontMut));
				zero -= new Vector3(0f, 9.81f, 0f) * Time.deltaTime;
				PlayerController.Instance.m_CharacterController.Move(zero);
			}
			PlayerController.Instance.RefreshPosition();
			if (WorldManager.IsOnWater(stateComponent.m_PlayerController.transform.position, 0.9f))
			{
				int layerMask2 = 1 << LayerManager.layerDefault;
				if (!Physics.Raycast(PlayerController.Instance.transform.position, PlayerController.Instance.transform.forward, out var hitInfo2, 0.3f, layerMask2) && !Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 0.3f, PlayerController.Instance.transform.forward, out hitInfo2, 0.3f, layerMask2))
				{
					WorldManager.Instance.m_PlayerVMFreeCamera.ChangeToFreeTargetView();
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
				}
			}
			else if (!stateComponent.IsOnGround(stateComponent.m_PlayerController.transform.position, 2f))
			{
				stateManager.canPaQianginFall = false;
				WorldManager.Instance.m_PlayerVMFreeCamera.ChangeToFreeTargetView();
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
		}
	}
}
