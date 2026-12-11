using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.FLY;

internal class YanXingJueState : TreeState
{
	private bool newTree;

	private int newTreeChildIndex = -1;

	private bool m_StandTree;

	private GameObject m_HintObject;

	private string treeWanAnimName = string.Empty;

	private string treeIdleAnimName = string.Empty;

	public YanXingJueState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU1)
		{
			stateComponent.isFlying = false;
			stateManager.jumpClicked = false;
			stateManager.walkWallClicked = 0;
			Vector3 vector = -stateManager.jumpHit.normal;
			string name = stateManager.jumpHit.collider.gameObject.name;
			if (name.Contains("_col_anim"))
			{
				TreeState.theTree = stateManager.jumpHit.collider.gameObject.transform.parent.gameObject;
				newTree = true;
				string[] array = name.Split("_col_anim0");
				if (array.Length >= 2)
				{
					int.TryParse(array[1], out newTreeChildIndex);
				}
			}
			else
			{
				TreeState.theTree = stateManager.jumpHit.collider.gameObject.transform.parent.parent.gameObject;
				newTree = false;
			}
			vector.y = 0f;
			PlayerController.Instance.transform.forward = vector;
			stateManager.targetPos = stateManager.jumpHit.point - vector * 0.2f + new Vector3(0f, 1f, 0f);
			stateManager.startPos = PlayerController.Instance.transform.position;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_pashu1");
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU2)
		{
			stateComponent.isFlying = false;
			stateManager.jumpClicked = false;
			stateManager.walkWallClicked = 0;
			PlayerController.Instance.m_EnableRootMove = false;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_pashu2");
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU3)
		{
			PlayerController.Instance.m_EnableRootMove = false;
			if (TreeState.theTree != null)
			{
				TreeState.treeAnimator = TreeState.theTree.GetComponent<Animator>();
				if (newTree)
				{
					TreeState.treeTransform = Tools.FindChildRecursive(TreeState.theTree.transform, "guadian0" + newTreeChildIndex);
				}
				else
				{
					TreeState.treeTransform = Tools.FindChildRecursive(TreeState.theTree.transform, "Bone006");
				}
				if (TreeState.treeAnimator != null && TreeState.treeTransform != null)
				{
					TreeState.allTree = Object.FindObjectsOfType<Animator>();
					stateManager.startPos = PlayerController.Instance.transform.position;
					stateManager.targetPos = TreeState.treeTransform.position;
					stateComponent.isFlying = false;
					float num = 1f;
					float x = (stateManager.targetPos.x - stateManager.startPos.x) / num;
					float y = (stateManager.targetPos.y - stateManager.startPos.y) / num - -5f * num;
					float z = (stateManager.targetPos.z - stateManager.startPos.z) / num;
					TreeState.initSpeed = new Vector3(x, y, z);
					TreeState.ySpeed = Vector3.zero;
					TreeState.dTime = 0f;
					m_StandTree = true;
					PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_pashu3", "fall", 0.1f, 0.1f);
					return;
				}
			}
			m_StandTree = false;
			stateComponent.gravity = 7f;
			stateComponent.flyUpSpeed = 4.9f;
			stateComponent.isFlying = true;
			stateManager.jumpClicked = false;
			stateManager.walkWallClicked = 0;
			PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
			PlayerController.Instance.m_AnimationComponent.PlayAnim("fly_pashu3");
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE)
		{
			TreeState.treeAnimator.enabled = true;
			if (newTree)
			{
				treeWanAnimName = "anim0" + newTreeChildIndex + "_wan";
				treeIdleAnimName = "anim0" + newTreeChildIndex + "_wan_idle";
			}
			else
			{
				treeWanAnimName = "wan";
				treeIdleAnimName = "wan_idle";
			}
			TreeState.treeAnimator.Play(treeWanAnimName);
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("fly_jump_on_tree", "airidle", 0.2f, 0.2f);
		}
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
		if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU1)
		{
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_pashu1", 0.99f))
			{
				if (Physics.SphereCast(new Ray(PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * 0.6f, PlayerController.Instance.transform.forward), layerMask: 1 << LayerManager.layerTree, radius: 0.5f, hitInfo: out stateManager.jumpHit, maxDistance: 0.8f))
				{
					Vector3 normalized = stateManager.jumpHit.normal.normalized;
					if ((double)normalized.y < 0.6 && (double)normalized.y > -0.6)
					{
						stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PASHU2);
						return;
					}
				}
				stateManager.canPaQianginFall = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
			else
			{
				PlayerController.Instance.transform.position = stateManager.startPos + (stateManager.targetPos - stateManager.startPos) * PlayerController.Instance.m_AnimationComponent.GetCurNormalizedTime();
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU2)
		{
			if (!Physics.SphereCast(new Ray(PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * 0.6f, PlayerController.Instance.transform.forward), layerMask: 1 << LayerManager.layerTree, radius: 0.5f, hitInfo: out stateManager.jumpHit, maxDistance: 0.8f))
			{
				if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_FLY_PASHU3))
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY_PASHU3);
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				}
				return;
			}
			Vector3 vector = Vector3.up * stateComponent.m_RunSpeed * Time.smoothDeltaTime;
			PlayerController.Instance.transform.position += vector;
			if (WorldManager.Instance.IsClickJump())
			{
				stateManager.jumpClicked = true;
			}
		}
		else if (stateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_FLY_PASHU3)
		{
			if (m_StandTree)
			{
				TreeState.dTime += Time.smoothDeltaTime;
				TreeState.ySpeed.y = -10f * TreeState.dTime;
				PlayerController.Instance.transform.position += TreeState.initSpeed * Time.smoothDeltaTime;
				PlayerController.Instance.transform.position += TreeState.ySpeed * Time.smoothDeltaTime;
				if ((double)TreeState.dTime >= 1.0)
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE);
				}
				return;
			}
			if (PlayerController.Instance.m_AnimationComponent.IsAnimPlayProgress("fly_pashu3", 0.99f))
			{
				stateManager.hasMoveVector = false;
				stateManager.canPaQianginFall = false;
				PlayerController.Instance.m_bMatchTarget = false;
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
			if (stateComponent.IsMoving)
			{
				Vector3 motion = PlayerController.Instance.transform.forward * stateComponent.m_RunSpeed * Time.smoothDeltaTime;
				PlayerController.Instance.m_CharacterController.Move(motion);
			}
			float y = stateComponent.GetYSpeed() * Time.smoothDeltaTime;
			Vector3 motion2 = new Vector3(0f, y, 0f);
			CollisionFlags num = PlayerController.Instance.m_CharacterController.Move(motion2);
			PlayerController.Instance.RefreshPosition();
			if (num == CollisionFlags.Below)
			{
				int layerMask = (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater);
				if (Physics.Raycast(stateComponent.m_PlayerController.transform.position + Vector3.up * 2f, -Vector3.up, out var hitInfo, 10f, layerMask) && hitInfo.collider.gameObject.layer == LayerManager.layerWater)
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_SWIM);
				}
				else
				{
					stateComponent.EnterState(PlayerStateComponent.MoveState.MS_ONGROUND);
				}
			}
		}
		else
		{
			if (stateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE)
			{
				return;
			}
			PlayerController.Instance.transform.position = TreeState.treeTransform.position;
			AnimatorStateInfo currentAnimatorStateInfo = TreeState.treeAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName(treeWanAnimName) && (double)currentAnimatorStateInfo.normalizedTime > 0.99)
			{
				TreeState.treeAnimator.Play(treeIdleAnimName);
			}
			if (stateComponent.IsMoving || stateComponent.GetQingGongValue() <= 0)
			{
				StandOutTree();
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
				return;
			}
			TreeState.nextTreeAnimator = null;
			if (WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetActiveNodeByType(8) == null)
			{
				return;
			}
			Transform parent = null;
			Animator animator = null;
			float num2 = 0.25f;
			Animator[] array = TreeState.allTree;
			foreach (Animator animator2 in array)
			{
				if (animator2 == null || animator2.gameObject.layer != LayerMask.NameToLayer("layerTree") || TreeState.treeAnimator == animator2)
				{
					continue;
				}
				Vector3 vector2 = animator2.gameObject.transform.position - PlayerController.Instance.transform.position;
				vector2.y = 0f;
				if (!(vector2.magnitude < 40f))
				{
					continue;
				}
				Transform transform = Tools.FindChildRecursive(animator2.gameObject.transform, "Bone006");
				if (transform != null)
				{
					Vector3 vector3 = Camera.main.WorldToViewportPoint(transform.position);
					if (vector3.x > 0f && vector3.x < 1f && (double)vector3.y > 0.2 && vector3.y < 1f)
					{
						float num3 = Mathf.Abs(vector3.x - 0.5f);
						if (num3 < num2)
						{
							parent = transform;
							animator = animator2;
							num2 = num3;
						}
					}
				}
				for (int j = 0; j < 6; j++)
				{
					Transform transform2 = Tools.FindChildRecursive(animator2.gameObject.transform, "guadian0" + newTreeChildIndex);
					if (!(transform2 != null))
					{
						continue;
					}
					Vector3 vector4 = Camera.main.WorldToViewportPoint(transform2.position);
					if (vector4.x > 0f && vector4.x < 1f && (double)vector4.y > 0.2 && vector4.y < 1f)
					{
						float num4 = Mathf.Abs(vector4.x - 0.5f);
						if (num4 < num2)
						{
							parent = transform2;
							animator = animator2;
							num2 = num4;
						}
					}
				}
			}
			if (animator != null && animator != TreeState.nextTreeAnimator)
			{
				TreeState.nextTreeAnimator = animator;
				TreeState.nextTreeTransform = parent;
				Object.Destroy(m_HintObject);
				m_HintObject = WorldManager.Instance.AddBillBoard("Texture/UI/ClimbTree", parent, 0.07f);
			}
			if (!WorldManager.Instance.IsClickJump())
			{
				return;
			}
			if (TreeState.nextTreeAnimator == null)
			{
				StandOutTree();
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY1);
				return;
			}
			StandOutTree();
			if (stateComponent.EnterCheckQingGongState(PlayerStateComponent.MoveState.MS_AIR_TREE_FLY))
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_AIR_TREE_FLY);
			}
			else
			{
				stateComponent.EnterState(PlayerStateComponent.MoveState.MS_FLY1);
			}
		}
	}

	private void StandOutTree()
	{
		if (newTree)
		{
			string stateName = "anim0" + newTreeChildIndex + "_wan_back";
			TreeState.treeAnimator.Play(stateName);
		}
		else
		{
			TreeState.treeAnimator.Play("wan_back");
		}
		if (m_HintObject != null)
		{
			Object.Destroy(m_HintObject);
		}
	}
}
