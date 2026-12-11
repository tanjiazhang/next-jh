using System.Collections;
using SweetPotato;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("ClockStone/Audio/AudioObject")]
public class AudioObject : RegisteredComponent
{
	public delegate void AudioEventDelegate(AudioObject audioObject);

	private AudioEventDelegate _completelyPlayedDelegate;

	internal float _volumeExcludingCategory = 1f;

	private float _volumeFromFade = 1f;

	internal float _volumeFromScriptCall = 1f;

	private bool _paused;

	private bool _applicationPaused;

	private float _fadeOutTotalTime = -1f;

	private double _fadeOutStartTime = -1.0;

	private float _fadeInTotalTime = -1f;

	private double _fadeInStartTime = -1.0;

	private float _playInitialTime = -1f;

	private bool _destroyIfNotPlaying;

	private AudioController _audioController;

	internal float _stopClipAtTime;

	internal float _startClipAtTime;

	internal bool _isCurrentPlaylistTrack;

	internal float _audioSource_MinDistance_Saved = 1f;

	internal float _audioSource_MaxDistance_Saved = 500f;

	internal AudioRolloffMode _audioSource_RollOffMode_Saved = AudioRolloffMode.Linear;

	internal GaplessAudioClipTransition _audioTransition;

	private bool _setNextGaplessLoopingClipNextFrame;

	internal int _lastChosenSubItemIndex = -1;

	public string audioID { get; internal set; }

	public AudioCategory category { get; internal set; }

	public AudioSubItem subItem { get; internal set; }

	public AudioItem audioItem
	{
		get
		{
			if (subItem != null)
			{
				return subItem.item;
			}
			return null;
		}
	}

	public AudioEventDelegate completelyPlayedDelegate
	{
		get
		{
			return _completelyPlayedDelegate;
		}
		set
		{
			_completelyPlayedDelegate = value;
		}
	}

	public float volume
	{
		get
		{
			return _volumeWithCategory;
		}
		set
		{
			float volumeFromCategory = _volumeFromCategory;
			if (volumeFromCategory > 0f)
			{
				_volumeExcludingCategory = value / volumeFromCategory;
			}
			else
			{
				_volumeExcludingCategory = value;
			}
			_ApplyVolume();
		}
	}

	public float volumeTotal => _volumeWithCategory * _volumeFromFade;

	public float startedPlayingAtTime => _playInitialTime;

	public float clipLength
	{
		get
		{
			if (_stopClipAtTime > 0f)
			{
				return _stopClipAtTime - _startClipAtTime;
			}
			if (GetComponent<AudioSource>().clip != null)
			{
				return GetComponent<AudioSource>().clip.length - _startClipAtTime;
			}
			return 0f;
		}
	}

	public float audioTime
	{
		get
		{
			return GetComponent<AudioSource>().time - _startClipAtTime;
		}
		set
		{
			GetComponent<AudioSource>().time = value + _startClipAtTime;
		}
	}

	public bool isFadingOut
	{
		get
		{
			if (_fadeOutTotalTime >= 0f)
			{
				return AudioController.systemTime > _fadeOutStartTime;
			}
			return false;
		}
	}

	public bool isFadingIn => _fadeInTotalTime > 0f;

	internal float _volumeFromCategory
	{
		get
		{
			if (category != null)
			{
				return category.VolumeTotal;
			}
			return 1f;
		}
	}

	internal float _volumeWithCategory => _volumeFromCategory * _volumeExcludingCategory;

	public void FadeIn(float fadeInTime)
	{
		_fadeInTotalTime = fadeInTime;
		_fadeInStartTime = AudioController.systemTime;
		_UpdateFadeVolume();
	}

	public void Play(float delay)
	{
		_PlayInitial(delay);
	}

	public void Play()
	{
		if (_destroyIfNotPlaying)
		{
			GetComponent<AudioSource>().Play();
			_paused = false;
		}
		else
		{
			_PlayInitial(0f);
		}
	}

	public void Stop()
	{
		Stop(subItem.FadeOut);
	}

	public void Stop(float fadeOutLength)
	{
		Stop(fadeOutLength, 0f);
	}

	public void Stop(float fadeOutLength, float startToFadeTime)
	{
		if (fadeOutLength > 0f || startToFadeTime > 0f)
		{
			_fadeOutTotalTime = fadeOutLength;
			_fadeOutStartTime = AudioController.systemTime + (double)startToFadeTime;
		}
		else
		{
			_Stop();
		}
	}

	private void OnTriggerEnter(Collider collider)
	{
		AudioController.Play("mySound", base.gameObject.transform);
	}

	public void Pause()
	{
		GetComponent<AudioSource>().Pause();
		_paused = true;
	}

	public bool IsPaused()
	{
		return _paused;
	}

	public bool IsPlaying()
	{
		return GetComponent<AudioSource>().isPlaying;
	}

	protected override void Awake()
	{
		base.Awake();
		_audioController = SingletonMonoBehaviour<AudioController>.Instance;
		GetComponent<AudioSource>().playOnAwake = false;
		GetComponent<AudioSource>().clip = null;
		category = null;
		_completelyPlayedDelegate = null;
		_lastChosenSubItemIndex = -1;
		_fadeOutTotalTime = -1f;
		_fadeOutStartTime = -1.0;
		_fadeInTotalTime = -1f;
		_fadeInStartTime = -1.0;
		_playInitialTime = -1f;
		_volumeFromFade = 1f;
		_volumeFromScriptCall = 1f;
		_destroyIfNotPlaying = false;
		_volumeExcludingCategory = 1f;
		_paused = false;
		_applicationPaused = false;
		_isCurrentPlaylistTrack = false;
		_stopClipAtTime = 0f;
		_startClipAtTime = 0f;
		_setNextGaplessLoopingClipNextFrame = false;
	}

	private IEnumerator _PlayInternal(ulong d)
	{
		while (GetComponent<AudioSource>().clip.isReadyToPlay)
		{
			yield return new WaitForSeconds(0f);
		}
		GetComponent<AudioSource>().Play(d);
		_playInitialTime = Time.time;
		_destroyIfNotPlaying = true;
		_paused = false;
	}

	private void _PlayInitial(float delay)
	{
		if (!GetComponent<AudioSource>().clip)
		{
			DebugManager.ExDebugLogError("audio.clip == null in " + base.gameObject.name);
			return;
		}
		ulong delay2 = (ulong)(44100f / (float)GetComponent<AudioSource>().clip.frequency * delay * (float)GetComponent<AudioSource>().clip.frequency);
		GetComponent<AudioSource>().Play(delay2);
		_playInitialTime = Time.time;
		_destroyIfNotPlaying = true;
		_paused = false;
	}

	public void StopFadeOut()
	{
		_fadeOutTotalTime = -1f;
		_fadeOutStartTime = -1.0;
	}

	public void _Stop()
	{
		_fadeOutTotalTime = -1f;
		_fadeOutStartTime = -1.0;
		GetComponent<AudioSource>().Stop();
		SingletonMonoBehaviour<AudioController>.Instance.RemoveAssetCache(base.name.Replace("AudioObject:", ""));
		if (base.name.Replace("AudioObject:", "").Equals(NpcChatView.m_LastAudio))
		{
			NpcChatView.m_LastAudio = "";
		}
		subItem.Clip = null;
		if (AudioController.m_IsInGameMode)
		{
			GetComponent<AudioSource>().clip = null;
		}
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (!_destroyIfNotPlaying)
		{
			return;
		}
		if (!_paused && !_applicationPaused)
		{
			if (!GetComponent<AudioSource>().isPlaying)
			{
				bool flag2;
				if (completelyPlayedDelegate != null)
				{
					AudioItem audioItem = this.audioItem;
					bool flag = true;
					if (audioItem != null)
					{
						switch (audioItem.Loop)
						{
						case AudioItem.LoopMode.LoopSequence:
							_PlayNextInLoopSequence();
							flag = false;
							break;
						case AudioItem.LoopMode.LoopSequenceGapless:
							flag = false;
							break;
						}
					}
					if (flag)
					{
						completelyPlayedDelegate(this);
					}
					flag2 = !GetComponent<AudioSource>().isPlaying;
				}
				else
				{
					flag2 = true;
				}
				if (_isCurrentPlaylistTrack && (bool)_audioController)
				{
					_audioController._NotifyPlaylistTrackCompleteleyPlayed(this);
				}
				if (flag2)
				{
					_Stop();
					return;
				}
			}
			else if (!GetComponent<AudioSource>().loop)
			{
				if (_isCurrentPlaylistTrack && (bool)_audioController && _audioController.crossfadePlaylist && audioTime > clipLength - _audioController.musicCrossFadeTime_Out)
				{
					_audioController._NotifyPlaylistTrackCompleteleyPlayed(this);
				}
				else if (!isFadingOut && audioTime >= clipLength - subItem.FadeOut)
				{
					Stop(subItem.FadeOut);
					return;
				}
			}
		}
		_UpdateFadeVolume();
		if (_setNextGaplessLoopingClipNextFrame)
		{
			_setNextGaplessLoopingClipNextFrame = false;
			_SetNextClipForGaplessLoop();
		}
	}

	private void _PlayNextInLoopSequence()
	{
		_audioController.PlayAudioItem(audioItem, _volumeFromScriptCall, Vector3.zero, null, 0f, 0f, playWithoutAudioObject: false, this);
	}

	private void _UpdateFadeVolume()
	{
		float num = 1f;
		if (isFadingOut)
		{
			num *= 1f - _GetFadeValue((float)(AudioController.systemTime - _fadeOutStartTime), _fadeOutTotalTime);
			if (num == 0f)
			{
				_Stop();
				return;
			}
		}
		if (isFadingIn)
		{
			num *= _GetFadeValue((float)(AudioController.systemTime - _fadeInStartTime), _fadeInTotalTime);
		}
		if (num != _volumeFromFade)
		{
			_volumeFromFade = num;
			_ApplyVolume();
		}
	}

	private float _GetFadeValue(float t, float dt)
	{
		if (dt <= 0f)
		{
			if (!(t > 0f))
			{
				return 0f;
			}
			return 1f;
		}
		return Mathf.Clamp(t / dt, 0f, 1f);
	}

	private void OnApplicationPause(bool b)
	{
		_applicationPaused = b;
	}

	public void DestroyAudioObject()
	{
		if (GetComponent<AudioSource>().isPlaying)
		{
			_Stop();
		}
		ObjectPoolController.Destroy(base.gameObject);
		_destroyIfNotPlaying = false;
	}

	public static float TransformVolume(float volume)
	{
		return Mathf.Pow(volume, 1.6f);
	}

	public static float TransformPitch(float pitchSemiTones)
	{
		return Mathf.Pow(2f, pitchSemiTones / 12f);
	}

	public static float InverseTransformPitch(float pitch)
	{
		return Mathf.Log(pitch) / Mathf.Log(2f) * 12f;
	}

	internal void _ApplyVolume()
	{
		float num = TransformVolume(volumeTotal);
		GetComponent<AudioSource>().volume = num;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AudioItem audioItem = this.audioItem;
		if (audioItem != null && audioItem.overrideAudioSourceSettings)
		{
			_RestoreAudioSourceSettings();
		}
	}

	private void _RestoreAudioSourceSettings()
	{
		GetComponent<AudioSource>().minDistance = _audioSource_MinDistance_Saved;
		GetComponent<AudioSource>().maxDistance = _audioSource_MaxDistance_Saved;
		GetComponent<AudioSource>().rolloffMode = _audioSource_RollOffMode_Saved;
	}

	internal void _SetNextClipForGaplessLoop()
	{
		AudioSubItem audioSubItem = AudioController._ChooseSingleSubItem(subItem.item, subItem.item.SubItemPickMode, this);
		_audioTransition.nextClip = audioSubItem.Clip;
		base.name = "AudioObject:" + _audioTransition.currentClip.name;
	}

	private void _OnGaplessAudioTransition()
	{
		_setNextGaplessLoopingClipNextFrame = true;
	}

	internal void _CreateGaplessAudioClipTransition(AudioSubItem subItem)
	{
		if (_audioTransition == null)
		{
			_audioTransition = new GaplessAudioClipTransition(subItem.Clip, null);
			_audioTransition.onTransitionCallback = _OnGaplessAudioTransition;
		}
		else
		{
			_audioTransition.currentClip = subItem.Clip;
		}
		_SetNextClipForGaplessLoop();
		GetComponent<AudioSource>().clip = _audioTransition.CreateOutputClip(subItem.Clip.channels, subItem.Clip.frequency, use3d: true);
	}

	public bool DoesBelongToCategory(string categoryName)
	{
		for (AudioCategory parentCategory = category; parentCategory != null; parentCategory = parentCategory.parentCategory)
		{
			if (parentCategory.Name == categoryName)
			{
				return true;
			}
		}
		return false;
	}
}
