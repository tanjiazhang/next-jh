using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class AnimationExClip : AnimationPlayableAsset, ITimelineClipAsset
{
	public AnimationBehaviourEx template = new AnimationBehaviourEx();

	public override Playable CreatePlayable(PlayableGraph m_Graph, GameObject owner)
	{
		Playable result = base.CreatePlayable(m_Graph, owner);
		ScriptPlayableOutput output = ScriptPlayableOutput.Create(m_Graph, "myoutput");
		ScriptPlayable<AnimationBehaviourEx> value = ScriptPlayable<AnimationBehaviourEx>.Create(m_Graph, template);
		output.SetSourcePlayable(value);
		return result;
	}
}
