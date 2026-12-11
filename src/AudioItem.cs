using System;

[Serializable]
public class AudioItem
{
	[Serializable]
	public enum LoopMode
	{
		DoNotLoop,
		LoopSubitem,
		LoopSequence,
		LoopSequenceGapless
	}

	public string Name;

	public LoopMode Loop;

	public bool use3DForGaplessLoop = true;

	public bool DestroyOnLoad = true;

	public float Volume = 1f;

	public AudioPickSubItemMode SubItemPickMode = AudioPickSubItemMode.RandomNotSameTwice;

	public float MinTimeBetweenPlayCalls = 0.1f;

	public int MaxInstanceCount;

	public float Delay;

	public bool overrideAudioSourceSettings;

	public float audioSource_MinDistance = 1f;

	public float audioSource_MaxDistance = 500f;

	public AudioSubItem[] subItems;

	internal int _lastChosen = -1;

	internal double _lastPlayedTime = -1.0;

	[NonSerialized]
	private AudioCategory _category;

	public AudioCategory category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
		}
	}

	private void Awake()
	{
		_lastChosen = -1;
	}

	internal void _Initialize(AudioCategory categ)
	{
		category = categ;
		_NormalizeSubItems();
	}

	private void RefreshAllClipsByClipName()
	{
		if (!AudioController.m_IsInGameMode)
		{
			return;
		}
		AudioSubItem[] array = subItems;
		foreach (AudioSubItem audioSubItem in array)
		{
			if (audioSubItem.SubItemType == AudioSubItemType.Clip && audioSubItem.ClipAudioName != null && audioSubItem.ClipAudioName != "")
			{
				audioSubItem.Clip = null;
			}
		}
	}

	private void _NormalizeSubItems()
	{
		float num = 0f;
		int num2 = 0;
		RefreshAllClipsByClipName();
		AudioSubItem[] array = subItems;
		foreach (AudioSubItem audioSubItem in array)
		{
			audioSubItem.item = this;
			if (category.Name == "Music")
			{
				audioSubItem.FadeIn = 1f;
				audioSubItem.FadeOut = 3f;
			}
			if (_IsValidSubItem(audioSubItem))
			{
				num += audioSubItem.Probability;
			}
			audioSubItem._subItemID = num2;
			num2++;
		}
		if (num <= 0f)
		{
			return;
		}
		float num3 = 0f;
		array = subItems;
		foreach (AudioSubItem audioSubItem2 in array)
		{
			if (_IsValidSubItem(audioSubItem2))
			{
				num3 = (audioSubItem2._SummedProbability = num3 + audioSubItem2.Probability / num);
			}
		}
	}

	private static bool _IsValidSubItem(AudioSubItem item)
	{
		switch (item.SubItemType)
		{
		case AudioSubItemType.Clip:
			return true;
		case AudioSubItemType.Item:
			if (item.ItemModeAudioID != null)
			{
				return item.ItemModeAudioID.Length > 0;
			}
			return false;
		default:
			return false;
		}
	}
}
