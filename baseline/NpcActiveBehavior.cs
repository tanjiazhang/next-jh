using System;
using SweetPotato;
using UnityEngine.Playables;

[Serializable]
public class NpcActiveBehavior : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public UnitController UnitController;

	public int npcid;

	public bool isActive;

	private bool originActive;

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		UnitController = WorldManager.Instance.GetUnit(npcid);
		if (!(UnitController == null))
		{
			originActive = UnitController.gameObject.activeSelf;
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!(UnitController == null))
		{
			UnitController.gameObject.SetActive(isActive);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(UnitController == null))
		{
			UnitController.gameObject.SetActive(isActive);
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (!(UnitController == null))
		{
			UnitController.gameObject.SetActive(originActive);
		}
	}
}
