using System;
using SweetPotato;
using UnityEngine.Playables;

[Serializable]
public class NpcActiveRootMotionBehavior : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public UnitController UnitController;

	public int npcid;

	public bool isActive;

	public bool removeRootMotionRedirector;

	private bool originEnableRootMove;

	private bool originEnableRootMoveGravity;

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		UnitController = WorldManager.Instance.GetUnit(npcid);
		if (!(UnitController == null))
		{
			originEnableRootMove = UnitController.m_EnableRootMove;
			originEnableRootMoveGravity = UnitController.m_EnableRootMoveGravity;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!(UnitController == null))
		{
			UnitController.m_EnableRootMove = isActive;
			UnitController.m_EnableRootMoveGravity = false;
			if (removeRootMotionRedirector)
			{
				UnitController.UnSetAnimatorInfo();
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(UnitController == null))
		{
			UnitController.m_EnableRootMove = isActive;
			UnitController.m_EnableRootMoveGravity = false;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (!(UnitController == null))
		{
			UnitController.m_EnableRootMove = originEnableRootMove;
			UnitController.m_EnableRootMoveGravity = originEnableRootMoveGravity;
			if (removeRootMotionRedirector)
			{
				UnitController.SetAnimatorInfo();
				UnitController.ResetAnimatorGoPosAndRotation();
			}
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		if (!(UnitController == null))
		{
			UnitController.m_EnableRootMove = originEnableRootMove;
			UnitController.m_EnableRootMoveGravity = originEnableRootMoveGravity;
			if (removeRootMotionRedirector)
			{
				UnitController.SetAnimatorInfo();
				UnitController.ResetAnimatorGoPosAndRotation();
			}
		}
	}
}
