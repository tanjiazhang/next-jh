using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class MaMoveState : IPlayerState
{
	public MaMoveState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ma_idle", 0.2f);
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ma_run", 0.2f);
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_RUN);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_JUMP)
		{
			stateManager.jumpClicked = false;
			stateComponent.gravity = stateComponent.m_MaJumpGravity;
			stateComponent.flyUpSpeed = stateComponent.m_MaJumpInitSpeed;
			stateComponent.isFlying = true;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ma_jump", 0.2f);
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_MA_JUMP);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_FALL)
		{
			stateComponent.gravity = stateComponent.m_MaJumpGravity * 2f;
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ma_fall", 0.2f);
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_MA_FALL);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_ONGROUND)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("ma_jump_ground", 0.2f);
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_MA_ONGROUND);
			PlayerController.Instance.transform.position = PlayerController.Instance.m_HorseComponent.m_HorseController.Position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
	}

	public override void DoBeforeExitState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN && PlayerController.Instance.m_HorseComponent != null && PlayerController.Instance.m_HorseComponent.m_HorseController != null)
		{
			PlayerController.Instance.m_HorseComponent.m_HorseController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE)
		{
			if (stateManager.idleMoveVector != Vector3.zero)
			{
				PlayerController.Instance.m_CharacterController.Move(stateManager.idleMoveVector * Time.smoothDeltaTime);
			}
			PlayerController.Instance.RefreshPosition();
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.position = PlayerController.Instance.transform.position;
			return;
		}
		Vector3 position = PlayerController.Instance.transform.position;
		stateComponent.GetYSpeed();
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN)
		{
			stateComponent.isFlying = !stateComponent.IsOnGround(position, 0.1f);
			if (stateComponent.isFlying)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_FALL);
				return;
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_JUMP)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("ma_jump", 0.99f) || stateManager.stateTime >= 0.627f)
			{
				stateManager.isGrounded = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_FALL);
				return;
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_FALL)
		{
			stateComponent.isFlying = !stateComponent.IsOnGround(position, 0.1f);
			if (!stateComponent.isFlying)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_ONGROUND);
				return;
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_ONGROUND)
		{
			if (stateComponent.IsMoving)
			{
				if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("ma_jump_ground", 0.99f) || stateManager.stateTime >= 0.627f)
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_RUN);
					return;
				}
			}
			else if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("ma_jump_ground", 0.6f) || stateManager.stateTime >= 0.198f)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_IDLE);
				return;
			}
		}
		if (stateComponent.IsMoving)
		{
			Vector3 vector = PlayerController.Instance.transform.position + PlayerController.Instance.transform.forward * 0.25f;
			bool flag = true;
			int layerMask = 1 << LayerManager.layerWater;
			if (Physics.Raycast(new Ray
			{
				direction = Vector3.down,
				origin = vector + Vector3.up * 1f
			}, out var hitInfo, 2f, layerMask, QueryTriggerInteraction.Ignore))
			{
				_ = hitInfo.point;
				if (WorldManager.IsOnWater(position, 0.9f))
				{
					flag = false;
				}
			}
			if (flag)
			{
				float horseSpeed = PlayerController.Instance.m_HorseComponent.m_HorseController.m_HorseSpeed;
				int num = 0;
				foreach (SpellAura applyedAura in PlayerController.Instance.m_ApplyedAuras)
				{
					if (applyedAura.m_SpellEffect.effectSubType == 56)
					{
						num += applyedAura.m_SpellEffect.baseValue2;
					}
				}
				horseSpeed *= 1f + (float)num / 100f;
				Vector3 motion = PlayerController.Instance.transform.forward * horseSpeed * Time.smoothDeltaTime;
				if (!stateComponent.isFlying)
				{
					motion -= new Vector3(0f, 9.81f, 0f) * Time.smoothDeltaTime;
				}
				motion.y += stateComponent.GetYSpeed() * Time.smoothDeltaTime;
				PlayerController.Instance.m_CharacterController.Move(motion);
			}
			else
			{
				Vector3 zero = Vector3.zero;
				if (!stateComponent.isFlying)
				{
					zero -= new Vector3(0f, 9.81f, 0f) * Time.smoothDeltaTime;
				}
				zero.y += stateComponent.GetYSpeed() * Time.smoothDeltaTime;
				PlayerController.Instance.m_CharacterController.Move(zero);
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_IDLE);
			}
		}
		else
		{
			Vector3 zero2 = Vector3.zero;
			if (!stateComponent.isFlying)
			{
				zero2 -= new Vector3(0f, 9.81f, 0f) * Time.smoothDeltaTime;
			}
			zero2.y += stateComponent.GetYSpeed() * Time.smoothDeltaTime;
			PlayerController.Instance.m_CharacterController.Move(zero2);
			if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_MA_IDLE);
			}
		}
		int layerMask2 = 1 << LayerManager.layerWater;
		if (Physics.Raycast(new Ray
		{
			direction = Vector3.down,
			origin = position + Vector3.up * 1f
		}, out var _, 2f, layerMask2, QueryTriggerInteraction.Ignore) && WorldManager.IsOnWater(position, 0.9f))
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
			PlayerController.Instance.m_HorseComponent.HideHorse();
			return;
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.RefreshPosition();
		}
		if (PlayerController.Instance.m_HorseComponent.m_HorseController != null)
		{
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.position = stateComponent.m_PlayerController.transform.position;
			PlayerController.Instance.m_HorseComponent.m_HorseController.transform.rotation = stateComponent.m_PlayerController.transform.rotation;
		}
	}
}
