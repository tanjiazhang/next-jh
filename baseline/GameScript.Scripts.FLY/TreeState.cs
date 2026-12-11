using UnityEngine;

namespace GameScript.Scripts.FLY;

internal abstract class TreeState : IPlayerState
{
	protected static GameObject theTree;

	protected static Animator treeAnimator;

	protected static Transform treeTransform;

	protected static Animator nextTreeAnimator;

	protected static Transform nextTreeTransform;

	protected static Animator[] allTree;

	protected static Vector3 initSpeed;

	protected static Vector3 ySpeed;

	protected static float dTime;

	protected TreeState(PlayerStateComponent playerState, PlayerStateManager stateManager)
		: base(playerState, stateManager)
	{
	}

	public override void DoBeforeEnterState()
	{
	}

	public override void DoBeforeExitState()
	{
	}

	public override void UpdateState()
	{
	}
}
