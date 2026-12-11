using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class JinYanHengKongState : TreeState
{
	public JinYanHengKongState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		Vector3 vector = TreeState.nextTreeAnimator.gameObject.transform.position - TreeState.treeAnimator.gameObject.transform.position;
		vector.y = 0f;
		PlayerController.Instance.m_EnableRootMove = false;
		TreeState.treeAnimator = TreeState.nextTreeAnimator;
		TreeState.theTree = TreeState.treeAnimator.gameObject;
		TreeState.treeTransform = TreeState.nextTreeTransform;
		if (TreeState.treeAnimator != null && TreeState.treeTransform != null)
		{
			TreeState.allTree = Object.FindObjectsOfType<Animator>();
			stateManager.startPos = PlayerController.Instance.transform.position;
			stateManager.targetPos = TreeState.treeTransform.position;
			stateComponent.isFlying = false;
			float num = 1.15f;
			float x = (stateManager.targetPos.x - stateManager.startPos.x) / num;
			float y = (stateManager.targetPos.y - stateManager.startPos.y) / num - -5f * num;
			float z = (stateManager.targetPos.z - stateManager.startPos.z) / num;
			TreeState.initSpeed = new Vector3(x, y, z);
			TreeState.ySpeed = Vector3.zero;
			TreeState.dTime = 0f;
			Vector3 forward = stateManager.targetPos - stateManager.startPos;
			forward.y = 0f;
			PlayerController.Instance.transform.forward = forward;
			if (vector.magnitude < 10f)
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_close", "fall", 0.1f, 0.15f);
			}
			else
			{
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_far", "fall", 0.1f, 0.15f);
			}
		}
	}

	public override void UpdateState()
	{
		TreeState.dTime += Time.smoothDeltaTime;
		TreeState.ySpeed.y = -10f * TreeState.dTime;
		if (TreeState.dTime >= 1.1f)
		{
			stateComponent.EnterState(PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE);
			return;
		}
		PlayerController.Instance.transform.position += TreeState.initSpeed * Time.smoothDeltaTime;
		PlayerController.Instance.transform.position += TreeState.ySpeed * Time.smoothDeltaTime;
	}
}
