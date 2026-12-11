using UnityEngine;
using UnityEngine.Timeline;

[TrackBindingType(typeof(GameObject))]
[TrackColor(1f, 1f, 1f)]
[TrackClipType(typeof(DialogueClip))]
public class AnimationTrackEx : AnimationTrack
{
	[SerializeField]
	public string CustomParams;

	[SerializeField]
	public string CreateNpcId;

	[SerializeField]
	public AnimationTrackExBodyType BodyType;

	[SerializeField]
	public int CustomNpcWeaponId;

	[SerializeField]
	public int BindAnimatorNpcId;
}
