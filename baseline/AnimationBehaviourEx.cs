using System;
using SweetPotato;
using UnityEngine.Playables;

[Serializable]
public class AnimationBehaviourEx : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public int npcId;

	public bool stopRootGravity = true;

	private UnitController npc;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
	}

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		if (npcId > 0 && stopRootGravity)
		{
			npc = WorldManager.Instance.GetUnit(npcId);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (stopRootGravity && npc != null)
		{
			npc.m_EnableRootMoveGravity = false;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (stopRootGravity && npc != null)
		{
			npc.m_EnableRootMoveGravity = false;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}
}
