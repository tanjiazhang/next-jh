using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class TaXueState : IPlayerState
{
	private CollisionFlags lastFlag;

	private RaycastHit groundHit;

	public TaXueState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		PlayerController.Instance.m_AnimationComponent.PlayAnim("taxue_san02", 0.05f);
		stateComponent.PlayTrail();
		PlayerController.Instance.m_EnableRootMoveGravity = false;
		PlayerController.Instance.m_EnableRootMove = false;
		stateComponent.isFlying = false;
		stateManager.jumpClicked = false;
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.IsMoving)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.RunSpeed3 * Time.deltaTime;
			if (!Physics.SphereCast(new Ray(PlayerController.Instance.transform.position + Vector3.up * 0.5f, Vector3.down), layerMask: (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater), radius: 0.1f, hitInfo: out groundHit, maxDistance: stateComponent.taxueExitHeight))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			int num = 0;
			if ((PlayerController.Instance.transform.position - groundHit.point).y > stateComponent.taxueMoveHeightLimit.y)
			{
				num = -1;
			}
			else if ((PlayerController.Instance.transform.position - groundHit.point).y < stateComponent.taxueMoveHeightLimit.x)
			{
				num = 1;
			}
			if (FrontCollisonCheck() != -11)
			{
				num = FrontCollisonCheck();
			}
			if ((lastFlag & CollisionFlags.Above) > CollisionFlags.None)
			{
				num = -1;
			}
			else if ((lastFlag & CollisionFlags.Below) > CollisionFlags.None)
			{
				num = 1;
			}
			motion += Vector3.up * num * stateComponent.taxueVerticalSpeed * Time.smoothDeltaTime;
			stateComponent.taxueDir = num;
			lastFlag = PlayerController.Instance.m_CharacterController.Move(motion);
			stateComponent.taxueFlag = lastFlag;
			PlayerController.Instance.RefreshPosition();
			if (stateComponent.GetQingGongValue() <= 0)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
		}
		else
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
	}

	private int FrontCollisonCheck()
	{
		int num = 0;
		Vector3 zero = Vector3.zero;
		float maxDistance = stateComponent.RunSpeed2 * stateComponent.taxueForwardRayTime;
		int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerTree);
		int num2 = 0;
		for (int i = 0; i < 6; i++)
		{
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 0.05f + Vector3.up * 0.2f * i, PlayerController.Instance.transform.forward, out var hitInfo, maxDistance, layerMask))
			{
				zero += hitInfo.point;
				num2++;
			}
		}
		switch (num2)
		{
		case 0:
			return -11;
		case 6:
			num = 0;
			break;
		default:
			zero /= (float)num2;
			if (Mathf.Abs((PlayerController.Instance.transform.position + stateComponent.m_CharacterController.center - zero).y) > 0.09f)
			{
				num = ((!(zero.y > (PlayerController.Instance.transform.position + stateComponent.m_CharacterController.center).y)) ? 1 : (-1));
			}
			break;
		}
		if (num == 1 && (PlayerController.Instance.transform.position - groundHit.point).y >= stateComponent.taxueMaxMoveHeight)
		{
			num = 0;
		}
		return num;
	}
}
