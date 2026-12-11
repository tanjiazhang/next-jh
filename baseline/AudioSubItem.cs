using System;
using UnityEngine;

[Serializable]
public class AudioSubItem
{
	public AudioSubItemType SubItemType;

	public float Probability = 1f;

	public string ItemModeAudioID;

	public AudioClip Clip;

	public string ClipAudioName;

	public float Volume = 1f;

	public float PitchShift;

	public float Pan2D;

	public float Delay;

	public float RandomPitch;

	public float RandomVolume;

	public float RandomDelay;

	public float ClipStopTime;

	public float ClipStartTime;

	public float FadeIn;

	public float FadeOut;

	public bool RandomStartPosition;

	public float DopplerLevel = 0.1f;

	public float SpatialBlend;

	private float _summedProbability = -1f;

	internal int _subItemID;

	[NonSerialized]
	private bool _bInUse;

	[NonSerialized]
	private AudioItem _audioitem;

	[NonSerialized]
	public Coroutine coroutine;

	public bool IsInUse
	{
		get
		{
			return _bInUse;
		}
		set
		{
			_bInUse = value;
		}
	}

	internal float _SummedProbability
	{
		get
		{
			return _summedProbability;
		}
		set
		{
			_summedProbability = value;
		}
	}

	public AudioItem item
	{
		get
		{
			return _audioitem;
		}
		internal set
		{
			_audioitem = value;
		}
	}

	public override string ToString()
	{
		if (SubItemType == AudioSubItemType.Clip)
		{
			return "CLIP: " + Clip.name;
		}
		return "ITEM: " + ItemModeAudioID;
	}
}
