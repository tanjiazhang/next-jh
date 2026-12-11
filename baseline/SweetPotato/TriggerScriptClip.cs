using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SweetPotato;

public class TriggerScriptClip : PlayableAsset, ITimelineClipAsset
{
	private TriggerScriptBehavior template = new TriggerScriptBehavior();

	public int m_ScriptId;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		template.m_ScriptId = m_ScriptId;
		return ScriptPlayable<TriggerScriptBehavior>.Create(graph, template);
	}
}
