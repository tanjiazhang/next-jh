using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class FeiYanZouBiState : IPlayerState
{
	private bool m_RotateToRotation;

	private Quaternion m_TargetRotation;

	public FeiYanZouBiState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.isFlying = false;
		stateManager.jumpClicked = false;
		stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = true;
		CapsuleCollider component = stateComponent.m_PlayerController.GetComponent<CapsuleCollider>();
		if ((bool)component)
		{
			component.enabled = false;
		}
		PlayerController.Instance.m_EnableRootMove = false;
		PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
		if (stateManager.walkWallClicked == 1)
		{
			if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_fyzb_left")
			{
				PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_fyzb_left", 0.2f);
			}
		}
		else if (stateManager.walkWallClicked == 2)
		{
			if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_fyzb_right")
			{
				PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_fyzb_right", 0.2f);
			}
		}
		else if (stateManager.walkWallClicked == 3 && PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "fly_shenxing_up")
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_shenxing_up", 0.2f);
		}
		stateComponent.fxID = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_feiyanzoubi_1", PlayerController.Instance.gameObject, follow: true);
	}

	public override void DoBeforeExitState()
	{
		Vector3 forward = stateComponent.transform.forward;
		forward.y = 0f;
		forward.Normalize();
		stateComponent.transform.rotation = Quaternion.LookRotation(forward);
		CapsuleCollider component = stateComponent.m_PlayerController.GetComponent<CapsuleCollider>();
		if ((bool)component)
		{
			component.enabled = true;
		}
	}

	public override void UpdateState()
	{
		Vector3 motion = Vector3.zero;
		if (stateManager.walkWallClicked == 1)
		{
			motion = -stateComponent.transform.right * stateComponent.m_RunSpeed * Time.deltaTime;
		}
		else if (stateManager.walkWallClicked == 2)
		{
			motion = stateComponent.transform.right * stateComponent.m_RunSpeed * Time.deltaTime;
		}
		else if (stateManager.walkWallClicked == 3)
		{
			motion = stateComponent.transform.up * stateComponent.m_RunSpeed * Time.deltaTime;
		}
		int layerMask = 1 << LayerManager.layerDefault;
		bool flag = false;
		for (int i = 0; i < 9; i++)
		{
			Vector3 vector = Vector3.zero;
			if (stateManager.walkWallClicked == 1)
			{
				vector = -stateComponent.transform.right;
				vector = Quaternion.AngleAxis(0f - (45f - (float)i * 15f), Vector3.up) * vector.normalized;
			}
			else if (stateManager.walkWallClicked == 2)
			{
				vector = stateComponent.transform.right;
				vector = Quaternion.AngleAxis(45f - (float)i * 15f, Vector3.up) * vector.normalized;
			}
			else if (stateManager.walkWallClicked == 3)
			{
				vector = stateComponent.transform.up;
				vector = Quaternion.AngleAxis(0f - (45f - (float)i * 15f), stateComponent.transform.right) * vector.normalized;
			}
			Debug.DrawLine(color: new Color((float)(255 / (i + 1)) / 255f, 0f, 0f), start: stateComponent.transform.position + Vector3.up * 0.5f, end: stateComponent.transform.position + Vector3.up * 0.5f + vector.normalized * 0.5f);
			if (!flag && Physics.Raycast(stateComponent.transform.position + Vector3.up * 0.5f, vector.normalized, out var hitInfo, 0.5f, layerMask))
			{
				flag = true;
				Vector3 normal = hitInfo.normal;
				normal.y = 0f;
				normal.Normalize();
				m_RotateToRotation = true;
				m_TargetRotation = Quaternion.LookRotation(-normal);
				Debug.DrawLine(hitInfo.point, hitInfo.point + hitInfo.normal, Color.white);
			}
		}
		if (Physics.SphereCast(new Ray(stateComponent.transform.position + Vector3.up * 0.5f, stateComponent.transform.forward), 0.2f, out var hitInfo2, 1f, layerMask))
		{
			Debug.DrawLine(hitInfo2.point, hitInfo2.point + hitInfo2.normal, Color.blue);
			if (stateManager.walkWallClicked == 1 || stateManager.walkWallClicked == 2)
			{
				if (Vector3.Distance(hitInfo2.point, stateComponent.transform.position) < 0.31f)
				{
					motion -= stateComponent.transform.forward * stateComponent.m_RunSpeed * Time.deltaTime;
				}
				else if (Vector3.Distance(hitInfo2.point, stateComponent.transform.position) > 0.32f)
				{
					motion += stateComponent.transform.forward * stateComponent.m_RunSpeed * Time.deltaTime;
				}
			}
			else if (stateManager.walkWallClicked == 3)
			{
				float num = Vector3.Distance(hitInfo2.point, stateComponent.transform.position);
				if (num < 0.6f)
				{
					motion -= stateComponent.transform.forward * stateComponent.m_RunSpeed * Time.deltaTime;
				}
				else if (num > 0.7f)
				{
					motion += stateComponent.transform.forward * stateComponent.m_RunSpeed * Time.deltaTime;
				}
			}
			if ((stateManager.walkWallClicked == 1 || stateManager.walkWallClicked == 2) && Vector3.Angle(hitInfo2.normal, Vector3.up) <= 40f)
			{
				stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			if (!flag)
			{
				Vector3 normal2 = hitInfo2.normal;
				if (stateManager.walkWallClicked == 1 || stateManager.walkWallClicked == 2)
				{
					normal2.y = 0f;
				}
				normal2.Normalize();
				if (Quaternion.Angle(stateComponent.transform.rotation, Quaternion.LookRotation(-normal2)) >= 15f)
				{
					m_RotateToRotation = true;
					m_TargetRotation = Quaternion.LookRotation(-normal2);
				}
			}
		}
		else if (!flag)
		{
			stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			return;
		}
		if (m_RotateToRotation && Quaternion.Angle(stateComponent.transform.rotation, m_TargetRotation) <= 1f)
		{
			m_RotateToRotation = false;
		}
		Debug.DrawLine(stateComponent.transform.position + Vector3.up * 0.5f, stateComponent.transform.position + Vector3.up * 0.5f + motion.normalized * 2f, Color.yellow);
		Vector3 position = stateComponent.m_CharacterController.transform.position;
		stateComponent.m_CharacterController.Move(motion);
		if (!m_RotateToRotation && Vector3.Distance(position, stateComponent.m_CharacterController.transform.position) <= 0.001f)
		{
			stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			return;
		}
		stateManager.CheckFeiYanZhouBiInput();
		if (stateComponent.GetQingGongValue() <= 0)
		{
			stateComponent.m_PlayerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
		}
	}
}
