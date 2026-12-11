using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class SwimState : IPlayerState
{
	private Vector3 landedSpeed;

	private Vector3 landedYSpeed;

	private float dTime;

	private bool isJumpToLand;

	public SwimState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.isFlying = false;
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIM)
		{
			stateComponent.swimToLandTimer = 0f;
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_swim_run", PlayerController.Instance.gameObject, follow: true);
			PlayerController.Instance.m_AnimationComponent.PlayAnim("swim_run", 0.2f);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIMIDLE)
		{
			int layerMask = 1 << LayerManager.layerWater;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 5f, -Vector3.up, out var hitInfo, 10f, layerMask))
			{
				PlayerController.Instance.transform.position = hitInfo.point - Vector3.up * 0.9f;
			}
			PlayerController.Instance.m_AnimationComponent.PlayAnim("swim_idle", 0.2f);
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_main_hero_swim_idle", PlayerController.Instance.gameObject, follow: true);
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_shangan)
		{
			float num = 1f;
			float x = (stateManager.targetPos.x - stateManager.startPos.x) / num;
			float y = (stateManager.targetPos.y - stateManager.startPos.y) / num - -5.5f * num;
			float z = (stateManager.targetPos.z - stateManager.startPos.z) / num;
			landedSpeed = new Vector3(x, y, z);
			landedYSpeed = Vector3.zero;
			dTime = 0f;
			if (!isJumpToLand)
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_paqiang1_san3", "fall", 0.1f, 0.1f);
			}
			else
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("lingbo_2", "fall", 0.1f, 0.1f);
			}
			stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_shuishangpiao_1", PlayerController.Instance.gameObject, follow: false, WorldManager.GetWaterPos(PlayerController.Instance.transform.position), PlayerController.Instance.transform.rotation, Vector3.one);
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIM)
		{
			if (stateComponent.IsMoving)
			{
				Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.SwimSpeed * Time.smoothDeltaTime;
				if ((PlayerController.Instance.m_CharacterController.Move(motion) & CollisionFlags.Sides) > CollisionFlags.None && IsFrontQiangCheck())
				{
					stateComponent.swimToLandTimer += Time.smoothDeltaTime;
					if (stateComponent.swimToLandTimer > stateComponent.swimToLandTime)
					{
						AutoLand();
					}
				}
				else
				{
					stateComponent.swimToLandTimer = 0f;
				}
			}
			else
			{
				stateComponent.swimToLandTimer = 0f;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIMIDLE);
			}
			int layerMask = 1 << LayerManager.layerWater;
			int layerMask2 = 1 << LayerManager.layerDefault;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 1.7f, -Vector3.up, out var hitInfo, 10f, layerMask))
			{
				Vector3 position = hitInfo.point - Vector3.up * 0.9f;
				if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 1.7f, -Vector3.up, out var hitInfo2, 10f, layerMask2) && position.y < hitInfo2.point.y)
				{
					position.y = hitInfo2.point.y;
				}
				PlayerController.Instance.transform.position = position;
			}
			layerMask = 1 << LayerManager.layerDefault;
			if ((Physics.Raycast(PlayerController.Instance.transform.position, PlayerController.Instance.transform.forward, out hitInfo, 0.3f, layerMask) || Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 0.3f, PlayerController.Instance.transform.forward, out hitInfo, 0.3f, layerMask)) && Physics.Raycast(PlayerController.Instance.transform.position, Vector3.down, out hitInfo, 0.1f, layerMask) && stateManager.slopeSlideVelocity == Vector3.zero && !stateManager.isFrontQiang)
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
			else if (!WorldManager.IsOnWater(PlayerController.Instance.transform.position, 0.8f) && stateManager.slopeSlideVelocity == Vector3.zero && !stateManager.isFrontQiang)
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
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_SWIMIDLE)
		{
			if (stateComponent.IsMoving)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
				return;
			}
			int layerMask3 = 1 << LayerManager.layerWater;
			if (Physics.Raycast(PlayerController.Instance.transform.position + Vector3.up * 5f, -Vector3.up, out var hitInfo3, 10f, layerMask3))
			{
				PlayerController.Instance.transform.position = hitInfo3.point - Vector3.up * 0.9f;
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_shangan)
		{
			dTime += Time.smoothDeltaTime;
			landedYSpeed.y = -10f * dTime;
			if (dTime >= 1.1f)
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			PlayerController.Instance.transform.position += landedSpeed * Time.smoothDeltaTime;
			PlayerController.Instance.transform.position += landedYSpeed * Time.smoothDeltaTime;
		}
	}

	private void AutoLand()
	{
		Transform transform = PlayerController.Instance.transform;
		Vector3 waterPos = WorldManager.GetWaterPos(transform.position);
		int num = 1 << LayerManager.layerDefault;
		float num2 = stateComponent.m_CharacterController.radius * 2f;
		if (Physics.SphereCast(waterPos, stateComponent.m_CharacterController.radius, Vector3.up * (stateComponent.swimToLandJumpHeight + 0.5f), out var hitInfo, num))
		{
			return;
		}
		RaycastHit hitInfo2;
		if (Physics.Raycast(waterPos + Vector3.up * (stateComponent.swimToLandJumpHeight + 0.1f) + transform.forward * num2, Vector3.down, out hitInfo, stateComponent.swimToLandJumpHeight + 0.5f, num))
		{
			if (!Physics.SphereCast(hitInfo.point + Vector3.up * 1.2f, stateComponent.m_CharacterController.radius, Vector3.down, out hitInfo2, 1.5f, num))
			{
				return;
			}
			Vector3 vector = hitInfo2.point - hitInfo.point;
			if (vector == Vector3.zero)
			{
				vector = transform.forward;
			}
			if (Vector3.Angle(Vector3.up, vector) > stateComponent.m_CharacterController.slopeLimit && (hitInfo.point - waterPos).y < stateComponent.swimToLandJumpHeight)
			{
				isJumpToLand = false;
				stateManager.startPos = transform.position;
				stateManager.targetPos = hitInfo.point;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_shangan);
				return;
			}
		}
		Vector3 vector2 = waterPos + Vector3.up * stateComponent.swimToLandJumpMaxHeight;
		for (int i = 1; (float)i < stateComponent.swimToLandHorizontal / num2 + 1f; i++)
		{
			if (!Physics.Raycast(vector2 + transform.forward * i * num2, Vector3.down, out hitInfo, stateComponent.swimToLandJumpMaxHeight + 1f, num) || !Physics.SphereCast(hitInfo.point + Vector3.up * 1.2f, stateComponent.m_CharacterController.radius, Vector3.down, out hitInfo2, 1.5f, num))
			{
				continue;
			}
			Vector3 vector3 = hitInfo2.point - hitInfo.point;
			if (vector3 == Vector3.zero)
			{
				vector3 = transform.forward;
			}
			if (!(Vector3.Angle(Vector3.up, vector3) > stateComponent.m_CharacterController.slopeLimit))
			{
				continue;
			}
			if (!Physics.SphereCast(hitInfo.point, stateComponent.m_CharacterController.radius, Vector3.up * 1.5f, out hitInfo2, num) && !Physics.SphereCast(transform.position, stateComponent.m_CharacterController.radius, Vector3.up * (hitInfo.point - transform.position).y, out hitInfo2, num))
			{
				if ((hitInfo.point - waterPos).y < stateComponent.swimToLandJumpHeight)
				{
					isJumpToLand = false;
				}
				else
				{
					isJumpToLand = true;
				}
				stateManager.startPos = transform.position;
				stateManager.targetPos = hitInfo.point;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_shangan);
			}
			break;
		}
	}

	private bool IsFrontQiangCheck()
	{
		Transform transform = PlayerController.Instance.transform;
		int layerMask = 134913;
		if (Physics.Raycast(transform.position + Vector3.up * 0.2f, transform.forward, out var hitInfo, 0.3f, layerMask) && Physics.Raycast(transform.position, transform.forward, out var hitInfo2, 0.3f, layerMask) && Vector3.Angle((hitInfo2.point - hitInfo.point).normalized, transform.forward) >= stateComponent.m_CharacterController.slopeLimit)
		{
			return true;
		}
		if (Physics.SphereCast(transform.position + Vector3.up * 0.5f, 0.05f, transform.forward, out var _, 0.25f, layerMask) || Physics.SphereCast(transform.position + Vector3.up * 1f, 0.05f, transform.forward, out var _, 0.25f, layerMask))
		{
			return true;
		}
		return false;
	}
}
