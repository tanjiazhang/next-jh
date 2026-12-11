using System;
using SweetPotato;
using UnityEngine.Playables;

[Serializable]
public class TriggerScriptBehavior : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public int m_ScriptId;

	private AutomatScript _automatScript;

	private double directorTime;

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (_automatScript == null)
		{
			_automatScript = AutomatScriptManager.Instance.ExeScript(m_ScriptId, null, AutomatScript.ScriptType.ST_NONE);
			directorTime = playableDirector.time;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (_automatScript == null)
		{
			_automatScript = AutomatScriptManager.Instance.ExeScript((uint)m_ScriptId, null, AutomatScript.ScriptType.ST_NONE);
			directorTime = playableDirector.time;
		}
		if (_automatScript != null && !_automatScript.Exit)
		{
			playableDirector.Pause();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (_automatScript != null && !_automatScript.Exit)
		{
			playableDirector.Pause();
		}
	}
}
