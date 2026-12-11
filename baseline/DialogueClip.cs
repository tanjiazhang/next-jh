using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class DialogueClip : PlayableAsset, ITimelineClipAsset
{
	public DialogueBehavior template = new DialogueBehavior();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		template._DialogueClip = this;
		return ScriptPlayable<DialogueBehavior>.Create(graph, template);
	}
}
