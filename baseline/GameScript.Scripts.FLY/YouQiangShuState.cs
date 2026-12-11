using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class YouQiangShuState : IPlayerState
{
	private List<Vector3> paqiang4points = new List<Vector3>();

	public YouQiangShuState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG1)
		{
			PlayerController.Instance.m_EnableRootMoveGravity = false;
			PlayerController.Instance.m_EnableRootMove = true;
			stateComponent.isFlying = false;
			stateManager.jumpClicked = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			Vector3 forward = -stateManager.jumpHit.normal;
			forward.y = 0f;
			PlayerController.Instance.transform.forward = forward;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_paqiang1_san1");
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_paqiang_1", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG2)
		{
			PlayerController.Instance.m_EnableRootMoveGravity = false;
			PlayerController.Instance.m_EnableRootMove = true;
			stateManager.jumpClicked = false;
			stateComponent.isFlying = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			Vector3 forward2 = -stateManager.jumpHit.normal;
			forward2.y = 0f;
			PlayerController.Instance.transform.forward = forward2;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_paqiang1_san2");
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_paqiang_2", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG3)
		{
			PlayerController.Instance.m_EnableRootMoveGravity = false;
			PlayerController.Instance.m_EnableRootMove = true;
			stateManager.jumpClicked = false;
			stateComponent.isFlying = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			Vector3 forward3 = -stateManager.jumpHit.normal;
			forward3.y = 0f;
			PlayerController.Instance.transform.forward = forward3;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_paqiang1_san3");
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_paqiang_3", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG4)
		{
			PlayerController.Instance.m_EnableRootMove = false;
			stateManager.hasMoveVector = false;
			stateManager.jumpClicked = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			Vector3 forward4 = -stateManager.jumpHit.normal;
			forward4.y = 0f;
			PlayerController.Instance.transform.forward = forward4;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_paqiang1_san4");
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_paqiang_4", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG5)
		{
			PlayerController.Instance.m_EnableRootMoveGravity = false;
			PlayerController.Instance.m_EnableRootMove = true;
			stateManager.jumpClicked = false;
			stateComponent.isFlying = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			Vector3 forward5 = -stateManager.jumpHit.normal;
			forward5.y = 0f;
			PlayerController.Instance.transform.forward = forward5;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_paqiang1_san5");
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_fly_paqiang_3", PlayerController.Instance.gameObject, follow: true);
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (!stateManager.jumpClicked && WorldManager.Instance.IsClickJump())
		{
			stateManager.jumpClicked = true;
		}
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG1)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_paqiang1_san1", 0.99f))
			{
				if (stateManager.jumpClicked && IsNormalSuitable() && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG2))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG2);
				}
				else if (!stateManager.CheckFeiYanZhouBiInput())
				{
					stateManager.canPaQianginFall = false;
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				}
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG2)
		{
			if (!CanEnterPaQiang4() && PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_paqiang1_san2", 0.99f))
			{
				if (stateManager.jumpClicked && IsNormalSuitable() && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG3))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG3);
				}
				else if (!stateManager.CheckFeiYanZhouBiInput())
				{
					stateManager.canPaQianginFall = false;
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				}
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG3)
		{
			if (!CanEnterPaQiang4() && PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_paqiang1_san3", 0.99f))
			{
				if (stateManager.jumpClicked && IsNormalSuitable() && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG5))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG5);
				}
				else if (!stateManager.CheckFeiYanZhouBiInput())
				{
					stateManager.canPaQianginFall = false;
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				}
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG4)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_paqiang1_san4", 0.99f))
			{
				stateManager.hasMoveVector = false;
				stateManager.canPaQianginFall = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
			else
			{
				float curNormalizedTime = PlayerController.Instance.m_AnimationComponent.GetCurNormalizedTime();
				Vector3 bezierPoint = Tools.GetBezierPoint(paqiang4points, curNormalizedTime);
				PlayerController.Instance.m_CharacterController.Move(bezierPoint - PlayerController.Instance.transform.position);
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PAQIANG5 && !CanEnterPaQiang4() && PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_paqiang1_san5", 0.99f) && !stateManager.CheckFeiYanZhouBiInput())
		{
			stateManager.hasMoveVector = false;
			stateManager.canPaQianginFall = false;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
	}

	private bool IsNormalSuitable()
	{
		if (Physics.SphereCast(new Ray(PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * 0.6f, PlayerController.Instance.transform.forward), layerMask: 1 << LayerManager.layerDefault, radius: 0.5f, hitInfo: out stateManager.jumpHit, maxDistance: 0.8f))
		{
			Vector3 normalized = stateManager.jumpHit.normal.normalized;
			if ((double)normalized.y < 0.6 && (double)normalized.y > -0.6)
			{
				return true;
			}
			if (Debuger.EnableLog)
			{
				Vector3 vector = normalized;
				Debuger.Log("normal failed:" + vector.ToString());
			}
		}
		return false;
	}

	private bool CanEnterPaQiang4()
	{
		if ((PlayerController.Instance.m_LastCollisionFlags & CollisionFlags.Above) > CollisionFlags.None)
		{
			int layerMask = 1 << LayerManager.layerDefault;
			Vector3 position = PlayerController.Instance.transform.position;
			Vector3 vector = position - PlayerController.Instance.transform.forward * 0.5f;
			Vector3 vector2 = vector + Vector3.up * 2f;
			Vector3 vector3 = position + PlayerController.Instance.transform.forward * 0.5f + Vector3.up * 3f;
			Ray ray = new Ray(vector, Vector3.up);
			Ray ray2 = new Ray(vector2, PlayerController.Instance.transform.forward);
			if (!Physics.SphereCast(ray, 0.2f, out stateManager.jumpHit, 2f, layerMask) && !Physics.SphereCast(ray2, 0.2f, out stateManager.jumpHit, 0.5f, layerMask) && Physics.Raycast(new Ray(vector3, -Vector3.up), out stateManager.jumpHit, 6f, layerMask) && stateManager.jumpHit.point.y - PlayerController.Instance.transform.position.y > 0f)
			{
				stateManager.startPos = position;
				stateManager.targetPos = stateManager.jumpHit.point;
				if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG4))
				{
					if (paqiang4points == null)
					{
						paqiang4points = new List<Vector3>();
					}
					paqiang4points.Clear();
					paqiang4points.Add(stateManager.startPos);
					paqiang4points.Add(vector);
					paqiang4points.Add(vector2);
					paqiang4points.Add(vector3 + Vector3.up);
					paqiang4points.Add(stateManager.targetPos);
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PAQIANG4);
					return true;
				}
			}
		}
		return false;
	}
}
