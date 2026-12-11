using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

public class QianXingState : IPlayerState
{
	public QianXingState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		base.playerCon.m_AnimationComponent.BreakPrimAnm();
		base.playerCon.m_AnimationComponent.PlayQueueAnim("idle_to_crouch", "crouch", 0.1f, 0.1f);
		MainView.instance.EnterQianXingState();
		SingletonMonoBehaviour<QianXingUI>.Instance.ShowUI();
	}

	public override void DoBeforeExitState()
	{
		base.playerCon.m_AnimationComponent.PlayAnim("crouch_to_idle", 0.1f);
		MainView.instance.ExitQianXingState();
		SingletonMonoBehaviour<QianXingUI>.Instance.CloseUI();
	}

	public override void UpdateState()
	{
		if (stateComponent.IsMoving)
		{
			if (!base.playerCon.m_AnimationComponent.GetCurAnim().Equals("crouch_walk"))
			{
				base.playerCon.m_AnimationComponent.PlayAnim("crouch_walk", 0.1f);
			}
		}
		else if (base.playerCon.m_AnimationComponent.GetCurAnim().Equals("crouch_walk"))
		{
			base.playerCon.m_AnimationComponent.PlayAnim("crouch", 0.1f);
		}
		if (stateManager.slopeSlideVelocity != Vector3.zero)
		{
			PlayerController.Instance.m_CharacterController.Move(stateManager.slopeSlideVelocity * Time.smoothDeltaTime);
		}
		else if (stateComponent.IsMoving)
		{
			Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.m_QianXingMoveSpeed * Time.deltaTime;
			if (stateComponent.m_isQiju)
			{
				motion = PlayerController.Instance.transform.forward * Time.deltaTime;
			}
			motion += new Vector3(0f, -10f, 0f) * Time.deltaTime;
			PlayerController.Instance.m_CharacterController.Move(motion);
		}
		else
		{
			Vector3 zero = Vector3.zero;
			zero += new Vector3(0f, -10f, 0f) * Time.deltaTime;
			PlayerController.Instance.m_CharacterController.Move(zero);
		}
		PlayerController.Instance.RefreshPosition();
	}
}
