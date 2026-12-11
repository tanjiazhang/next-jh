using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class PlayerAfterImageClip : PlayableAsset, ITimelineClipAsset
{
	public PlayerAfterImageBehavior template = new PlayerAfterImageBehavior();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<PlayerAfterImageBehavior>.Create(graph, template);
	}
}
