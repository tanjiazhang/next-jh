using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SweetPotato.NpcActiveRootMotionTrack;

public class NpcActiveRootMotionClip : PlayableAsset, ITimelineClipAsset
{
	private NpcActiveRootMotionBehavior template = new NpcActiveRootMotionBehavior();

	public bool isActive;

	public int npcid;

	public bool removeRootMotionRedirector;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		template.isActive = isActive;
		template.npcid = npcid;
		template.removeRootMotionRedirector = removeRootMotionRedirector;
		return ScriptPlayable<NpcActiveRootMotionBehavior>.Create(graph, template);
	}
}
