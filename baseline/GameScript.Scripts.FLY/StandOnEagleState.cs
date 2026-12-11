using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class StandOnEagleState : IPlayerState
{
	private float m_LaoYingTime;

	public StandOnEagleState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		stateComponent.isFlying = false;
		m_LaoYingTime = 0f;
		PlayerController.Instance.DoingAction = true;
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("idle_to_crouch", "crouch", 0.1f, 0.15f);
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		PlayerController.Instance.DoingAction = true;
		if (!PlayerController.Instance.m_bBanMoveByScript && PlayerController.Instance.m_AllowPlayerAction && WorldManager.Instance.IsClickJump())
		{
			PlayerController.Instance.DoingAction = false;
			Vector3 eulerAngles = PlayerController.Instance.transform.rotation.eulerAngles;
			eulerAngles.Set(0f, eulerAngles.y, 0f);
			PlayerController.Instance.transform.rotation = Quaternion.Euler(eulerAngles);
			Vector3 eulerAngles2 = CameraControllerNew.Instance.transform.rotation.eulerAngles;
			eulerAngles2.z = 0f;
			CameraControllerNew.Instance.transform.rotation = Quaternion.Euler(eulerAngles2);
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY1);
			if (PlayerController.Instance != null && AutomatScriptManager.Instance.IsExeScript(3804L, PlayerController.Instance.m_Entity))
			{
				AutomatScriptManager.Instance.RemoveScript(3804u, PlayerController.Instance.m_Entity);
			}
		}
		else if (stateComponent.m_LaoYingObj != null)
		{
			m_LaoYingTime += Time.deltaTime;
			Vector3 vector = stateComponent.m_LaoYingObj.position + stateComponent.m_LaoYingObj.up * 0.1f;
			if (m_LaoYingTime <= 0.5f)
			{
				PlayerController.Instance.transform.position = Vector3.Lerp(PlayerController.Instance.transform.position, vector, m_LaoYingTime * 2f);
				Quaternion quaternion = Quaternion.AngleAxis(90f, stateComponent.m_LaoYingObj.up);
				PlayerController.Instance.transform.rotation = Quaternion.Lerp(PlayerController.Instance.transform.rotation, quaternion * stateComponent.m_LaoYingObj.rotation, m_LaoYingTime * 2f);
			}
			else
			{
				PlayerController.Instance.transform.position = vector;
				Quaternion quaternion2 = Quaternion.AngleAxis(90f, stateComponent.m_LaoYingObj.up);
				PlayerController.Instance.transform.rotation = quaternion2 * stateComponent.m_LaoYingObj.rotation;
			}
		}
		Vector3 eulerAngles3 = CameraControllerNew.Instance.transform.rotation.eulerAngles;
		eulerAngles3.z = 0f;
		CameraControllerNew.Instance.transform.rotation = Quaternion.Euler(eulerAngles3);
	}
}
