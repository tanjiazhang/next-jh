using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SweetPotato;

public class NpcActiveClip : PlayableAsset, ITimelineClipAsset
{
	private NpcActiveBehavior template = new NpcActiveBehavior();

	public bool isActive;

	public int npcid;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		template.isActive = isActive;
		template.npcid = npcid;
		return ScriptPlayable<NpcActiveBehavior>.Create(graph, template);
	}
}
