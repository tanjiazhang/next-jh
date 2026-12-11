using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class TaLangXingBoState : IPlayerState
{
	private long preFxId = -1L;

	private bool isPlayYunLongFx;

	public TaLangXingBoState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_RUN_WATER_END)
		{
			stateComponent.isFlying = false;
			isPlayYunLongFx = false;
			preFxId = -1L;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 5f, -Vector3.up, out var hitInfo, 10f, 16))
			{
				PlayerController.Instance.transform.position = hitInfo.point;
			}
			PlayerController.Instance.m_AnimationComponent.PlayAnim("lingbo_1", 0.05f);
			PlayerController.Instance.m_AnimationComponent.m_secAnimQueue.Clear();
			PlayerController.Instance.m_AnimationComponent.QueueSecAnim("lingbo_2", 0.05f);
			PlayerController.Instance.m_AnimationComponent.QueueSecAnim("lingbo_3", 0.05f);
		}
	}

	public override void DoBeforeExitState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN_WATER && preFxId != -1)
		{
			EffectManager.Instance.RemoveEffect(preFxId);
		}
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN_WATER_END)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("lingbo_2", 0.99f) && !PlayerController.Instance.m_AnimationComponent.IsInTransition())
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
		}
		else if (stateComponent.IsMoving)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.RunSpeed2 * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
			if (!isPlayYunLongFx && PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("lingbo_3", 0.8f) && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_WATER2))
			{
				preFxId = stateComponent.fxID;
				stateComponent.fxID = EffectManager.Instance.PlayEffectInLocal(PlayerController.Instance, "sfx_main_hero_shuishangpiao_loop", PlayerController.Instance.gameObject, stateComponent.yunLongFxOffset, Quaternion.identity, Vector3.one);
				isPlayYunLongFx = true;
			}
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("lingbo_3", 0.99f) && !PlayerController.Instance.m_AnimationComponent.IsInTransition())
			{
				if (!stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_RUN_WATER2))
				{
					PlayerController.Instance.m_AnimationComponent.PlayAnim("lingbo_1", 0.1f);
					PlayerController.Instance.m_AnimationComponent.m_secAnimQueue.Clear();
					PlayerController.Instance.m_AnimationComponent.QueueSecAnim("lingbo_2", 0.05f);
					PlayerController.Instance.m_AnimationComponent.QueueSecAnim("lingbo_3", 0.05f);
					EffectManager.Instance.RemoveEffect(stateComponent.fxID);
					stateComponent.fxID = -1L;
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_WATER2);
				}
				return;
			}
			if (stateComponent.fxID == -1 && PlayerController.Instance.m_AnimationComponent.GetCurAnim() == "lingbo_3")
			{
				stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_shuishangpiao_xin", PlayerController.Instance.gameObject, follow: true);
			}
			if (stateComponent.GetQingGongValue() <= 0)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			int layerMask = 1 << LayerManager.layerWater;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 5f, -Vector3.up, out var hitInfo, 10f, layerMask))
			{
				PlayerController.Instance.transform.position = hitInfo.point;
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
			if (WorldManager.Instance.IsClickJump())
			{
				layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
				if (Physics.Raycast(stateComponent.m_PlayerController.transform.position + Vector3.up * 2f, -Vector3.up, out var hitInfo2, 10f, layerMask) && hitInfo2.collider.gameObject.layer == LayerManager.layerWater && stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_WATER1))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_WATER1);
				}
			}
		}
		else if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() == "lingbo_2")
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_WATER_END);
		}
		else
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
	}
}
