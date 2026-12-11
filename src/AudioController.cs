using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

[AddComponentMenu("ClockStone/Audio/AudioController")]
public class AudioController : SingletonMonoBehaviour<AudioController>
{
	public const string AUDIO_TOOLKIT_VERSION = "5.1";

	[HideInInspector]
	public static bool m_IsInGameMode = false;

	public GameObject AudioObjectPrefab;

	public bool Persistent;

	public bool UsePooledAudioObjects = true;

	public bool PlayWithZeroVolume;

	public float musicCrossFadeTime;

	public bool specifyCrossFadeInAndOutSeperately;

	[SerializeField]
	private float _musicCrossFadeTime_In;

	[SerializeField]
	private float _musicCrossFadeTime_Out;

	public AudioCategory[] AudioCategories;

	public string[] musicPlaylist;

	public bool loopPlaylist;

	public bool shufflePlaylist;

	public bool crossfadePlaylist;

	public float delayBetweenPlaylistTracks = 1f;

	private AudioObject m_CheckAudioObj;

	public static List<string> PlayMusics = new List<string>();

	protected static PoolableReference<AudioObject> _currentMusicReference = new PoolableReference<AudioObject>();

	protected AudioListener _currentAudioListener;

	private bool _musicEnabled = true;

	private bool _categoriesValidated;

	[SerializeField]
	private bool _audioDisabled;

	private Dictionary<string, AudioItem> _audioItems;

	private static List<int> _playlistPlayed;

	private static bool _isPlaylistPlaying = false;

	[SerializeField]
	private float _volume = 1f;

	private static double _systemTime;

	public string m_curMusicStr = "";

	private RemovableDic<string, AssetObjectRef> m_CommonAssetCache = new RemovableDic<string, AssetObjectRef>();

	public AudioController_CurrentInspectorSelection _currentInspectorSelection = new AudioController_CurrentInspectorSelection();

	public bool DisableAudio
	{
		get
		{
			return _audioDisabled;
		}
		set
		{
			if (value != _audioDisabled)
			{
				_audioDisabled = value;
			}
		}
	}

	public float Volume
	{
		get
		{
			return _volume;
		}
		set
		{
			if (value != _volume)
			{
				_volume = value;
				_ApplyVolumeChange();
			}
		}
	}

	public bool musicEnabled
	{
		get
		{
			return _musicEnabled;
		}
		set
		{
			if (_musicEnabled == value)
			{
				return;
			}
			_musicEnabled = value;
			if (!_currentMusic)
			{
				return;
			}
			if (value)
			{
				if (_currentMusic.IsPaused())
				{
					_currentMusic.Play();
				}
			}
			else
			{
				_currentMusic.Pause();
			}
		}
	}

	public float musicCrossFadeTime_In
	{
		get
		{
			if (specifyCrossFadeInAndOutSeperately)
			{
				return _musicCrossFadeTime_In;
			}
			return musicCrossFadeTime;
		}
		set
		{
			_musicCrossFadeTime_In = value;
		}
	}

	public float musicCrossFadeTime_Out
	{
		get
		{
			if (specifyCrossFadeInAndOutSeperately)
			{
				return _musicCrossFadeTime_Out;
			}
			return musicCrossFadeTime;
		}
		set
		{
			_musicCrossFadeTime_Out = value;
		}
	}

	public static double systemTime => _systemTime;

	private static AudioObject _currentMusic
	{
		get
		{
			return _currentMusicReference.Get();
		}
		set
		{
			_currentMusicReference.Set(value, allowNonePoolable: true);
		}
	}

	public static AudioObject PlayMusic(string audioID, float volume, float delay, float startTime)
	{
		_isPlaylistPlaying = false;
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusic(audioID, volume * AppGame.Instance.bgVolumePct, delay, startTime);
	}

	public static AudioObject PlayMusic(string audioID)
	{
		if (SingletonMonoBehaviour<AudioController>.Instance == null)
		{
			PlayMusics.Add(audioID);
			return null;
		}
		return PlayMusic(audioID, 1f, 0f, 0f);
	}

	public static AudioObject PlayMusic(string audioID, float volume)
	{
		return PlayMusic(audioID, volume, 0f, 0f);
	}

	public static AudioObject PlayMusic(string audioID, float volume, float delay)
	{
		return PlayMusic(audioID, volume, delay, 0f);
	}

	public static AudioObject PlayMusic(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay, float startTime)
	{
		_isPlaylistPlaying = false;
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusic(audioID, worldPosition, parentObj, volume * AppGame.Instance.bgVolumePct, delay, startTime);
	}

	public static bool StopMusic()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._StopMusic(-1f);
	}

	public static bool StopMusic(float fadeOut)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._StopMusic(fadeOut);
	}

	public static bool PauseMusic()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._PauseMusic();
	}

	public static bool ResumeMusic()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._ResumeMusic();
	}

	public static bool IsMusicPaused()
	{
		if (_currentMusic != null)
		{
			return _currentMusic.IsPaused();
		}
		return false;
	}

	public static bool UnpauseMusic()
	{
		if (SingletonMonoBehaviour<AudioController>.Instance == null || !SingletonMonoBehaviour<AudioController>.Instance._musicEnabled)
		{
			return false;
		}
		if (_currentMusic != null && _currentMusic.IsPaused())
		{
			_currentMusic.Play();
			return true;
		}
		return false;
	}

	public static int EnqueueMusic(string audioID)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._EnqueueMusic(audioID);
	}

	public static string[] GetMusicPlaylist()
	{
		string[] array = new string[(SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist != null) ? SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist.Length : 0];
		if (array.Length != 0)
		{
			Array.Copy(SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist, array, array.Length);
		}
		return array;
	}

	public static void SetMusicPlaylist(string[] playlist)
	{
		string[] array = new string[(playlist != null) ? playlist.Length : 0];
		if (array.Length != 0)
		{
			Array.Copy(playlist, array, array.Length);
		}
		SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist = array;
	}

	public static AudioObject PlayMusicPlaylist()
	{
		return SingletonMonoBehaviour<AudioController>.Instance._PlayMusicPlaylist();
	}

	public static AudioObject PlayNextMusicOnPlaylist()
	{
		if (IsPlaylistPlaying())
		{
			return SingletonMonoBehaviour<AudioController>.Instance._PlayNextMusicOnPlaylist(0f);
		}
		return null;
	}

	public static AudioObject PlayPreviousMusicOnPlaylist()
	{
		if (IsPlaylistPlaying())
		{
			return SingletonMonoBehaviour<AudioController>.Instance._PlayPreviousMusicOnPlaylist(0f);
		}
		return null;
	}

	public static bool IsPlaylistPlaying()
	{
		return _isPlaylistPlaying;
	}

	public static void ClearPlaylist()
	{
		SingletonMonoBehaviour<AudioController>.Instance.musicPlaylist = null;
	}

	public static AudioObject Play(string audioID, float volume, float delay, float startTime)
	{
		AudioListener currentAudioListener = GetCurrentAudioListener();
		if (currentAudioListener == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("No AudioListener found in the scene");
			}
			return null;
		}
		return Play(audioID, currentAudioListener.transform.position + currentAudioListener.transform.forward, null, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID, AudioCategoryEnum categoryEnum = AudioCategoryEnum.Music)
	{
		if (audioID == null)
		{
			return null;
		}
		if (!SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			return null;
		}
		float volume = 1f;
		if (categoryEnum.Equals(AudioCategoryEnum.Yuying))
		{
			volume = GetCategoryVolume(SingletonMonoBehaviour<AudioController>.Instance.ConvertAudioCategoryEnumToString(categoryEnum));
		}
		return Play(audioID, volume, 0f, 0f);
	}

	public static AudioObject PlayBtn(string audioID, bool mbOverlap = false)
	{
		if (audioID == null)
		{
			return null;
		}
		if (!SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			return null;
		}
		if (!mbOverlap)
		{
			if (GetPlayingAudioObjects(audioID).Length != 0)
			{
				return null;
			}
			StopAll(mbIncludeMusic: false);
		}
		return Play(audioID, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, float volume)
	{
		if (audioID == null)
		{
			return null;
		}
		return Play(audioID, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, float volume, float delay)
	{
		return Play(audioID, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume, float delay, float startTime)
	{
		return Play(audioID, parentObj.position, parentObj, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID, Transform parentObj)
	{
		return Play(audioID, parentObj, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume)
	{
		return Play(audioID, parentObj, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Transform parentObj, float volume, float delay)
	{
		return Play(audioID, parentObj, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume, float delay, float startTime)
	{
		return Play(audioID, position, null, volume, delay, startTime);
	}

	public static AudioObject Play(string audioID, Vector3 position)
	{
		return Play(audioID, position, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume)
	{
		return Play(audioID, position, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 position, float volume, float delay)
	{
		return Play(audioID, position, volume, delay, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay, float startTime)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._Play(audioID, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject: false);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj)
	{
		return Play(audioID, worldPosition, parentObj, 1f, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume)
	{
		return Play(audioID, worldPosition, parentObj, volume, 0f, 0f);
	}

	public static AudioObject Play(string audioID, Vector3 worldPosition, Transform parentObj, float volume, float delay)
	{
		return Play(audioID, worldPosition, parentObj, volume, delay, 0f);
	}

	public static bool Stop(string audioID, float fadeOutLength)
	{
		if (SingletonMonoBehaviour<AudioController>.Instance == null)
		{
			return false;
		}
		AudioItem audioItem = SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID);
		if (audioItem == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("Audio item with name '" + audioID + "' does not exist");
			}
			return false;
		}
		AudioSubItem[] subItems = audioItem.subItems;
		foreach (AudioSubItem audioSubItem in subItems)
		{
			if (audioSubItem.coroutine != null)
			{
				SingletonMonoBehaviour<AudioController>.Instance?.StopCoroutine(audioSubItem.coroutine);
				audioSubItem.coroutine = null;
			}
		}
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
		AudioObject[] array = playingAudioObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Stop(fadeOutLength);
		}
		return playingAudioObjects.Length != 0;
	}

	public static bool Stop(string audioID)
	{
		if (SingletonMonoBehaviour<AudioController>.Instance == null)
		{
			PlayMusics.Remove(audioID);
			return false;
		}
		return Stop(audioID, 0f);
	}

	public static void StopAll(float fadeOutLength, bool mbIncludeMusic = true)
	{
		if (mbIncludeMusic)
		{
			SingletonMonoBehaviour<AudioController>.Instance._StopMusic(fadeOutLength);
		}
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects(mbIncludeMusic);
		for (int i = 0; i < playingAudioObjects.Length; i++)
		{
			playingAudioObjects[i].Stop(fadeOutLength);
		}
	}

	public static void StopAll(bool mbIncludeMusic = true)
	{
		StopAll(0f, mbIncludeMusic);
	}

	public static bool ChangeAudio(string audioID, bool isPlay)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
		foreach (AudioObject audioObject in playingAudioObjects)
		{
			if (audioObject.IsPlaying())
			{
				if (isPlay)
				{
					audioObject.volume = 1f;
				}
				else
				{
					audioObject.volume = 0f;
				}
				return true;
			}
		}
		return false;
	}

	public static void PauseAll()
	{
		SingletonMonoBehaviour<AudioController>.Instance._PauseMusic();
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		for (int i = 0; i < playingAudioObjects.Length; i++)
		{
			playingAudioObjects[i].Pause();
		}
	}

	public static void UnpauseAll()
	{
		UnpauseMusic();
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		AudioController instance = SingletonMonoBehaviour<AudioController>.Instance;
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.IsPaused() && (instance.musicEnabled || !(_currentMusic == audioObject)))
			{
				audioObject.Play();
			}
		}
	}

	public static void PauseCategory(string categoryName)
	{
		if (_currentMusic != null && _currentMusic.category.Name == categoryName)
		{
			PauseMusic();
		}
		AudioObject[] playingAudioObjectsInCategory = GetPlayingAudioObjectsInCategory(categoryName);
		for (int i = 0; i < playingAudioObjectsInCategory.Length; i++)
		{
			playingAudioObjectsInCategory[i].Pause();
		}
	}

	public static void UnpauseCategory(string categoryName)
	{
		if (_currentMusic != null && _currentMusic.category.Name == categoryName)
		{
			UnpauseMusic();
		}
		AudioObject[] playingAudioObjectsInCategory = GetPlayingAudioObjectsInCategory(categoryName);
		foreach (AudioObject audioObject in playingAudioObjectsInCategory)
		{
			if (audioObject.IsPaused())
			{
				audioObject.Play();
			}
		}
	}

	public static bool IsPlaying(string audioID)
	{
		return GetPlayingAudioObjects(audioID).Length != 0;
	}

	public static AudioObject[] GetPlayingAudioObjects(string audioID)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		List<AudioObject> list = new List<AudioObject>();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.audioID == audioID && audioObject.IsPlaying())
			{
				list.Add(audioObject);
			}
		}
		return list.ToArray();
	}

	public static AudioObject[] GetPlayingAudioObjectsInCategory(string categoryName)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		List<AudioObject> list = new List<AudioObject>();
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.DoesBelongToCategory(categoryName) && audioObject.IsPlaying())
			{
				list.Add(audioObject);
			}
		}
		return list.ToArray();
	}

	public static AudioObject[] GetPlayingAudioObjects(bool mbIncludeMusic = true)
	{
		List<AudioObject> list = new List<AudioObject>();
		object[] allOfType = RegisteredComponentController.GetAllOfType(typeof(AudioObject));
		for (int i = 0; i < allOfType.Length; i++)
		{
			AudioObject audioObject = (AudioObject)allOfType[i];
			if ((mbIncludeMusic || !(audioObject.category.Name == "Music")) && audioObject.IsPlaying())
			{
				list.Add(audioObject);
			}
		}
		return list.ToArray();
	}

	public static int GetPlayingAudioObjectsCount(string audioID)
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		int num = 0;
		AudioObject[] array = playingAudioObjects;
		foreach (AudioObject audioObject in array)
		{
			if (audioObject.audioID == audioID && audioObject.IsPlaying())
			{
				num++;
			}
		}
		return num;
	}

	public static void EnableMusic(bool b)
	{
		SingletonMonoBehaviour<AudioController>.Instance.musicEnabled = b;
	}

	public static bool IsMusicEnabled()
	{
		return SingletonMonoBehaviour<AudioController>.Instance.musicEnabled;
	}

	public static AudioListener GetCurrentAudioListener()
	{
		AudioController instance = SingletonMonoBehaviour<AudioController>.Instance;
		if (instance._currentAudioListener != null && instance._currentAudioListener.gameObject == null)
		{
			instance._currentAudioListener = null;
		}
		if (instance._currentAudioListener != null && !instance._currentAudioListener.gameObject.activeInHierarchy)
		{
			instance._currentAudioListener = null;
		}
		if (instance._currentAudioListener == null)
		{
			instance._currentAudioListener = (AudioListener)UnityEngine.Object.FindObjectOfType(typeof(AudioListener));
		}
		return instance._currentAudioListener;
	}

	public static AudioObject GetCurrentMusic()
	{
		return _currentMusic;
	}

	public static AudioCategory GetCategory(string name)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._GetCategory(name);
	}

	public void SetCategoryVolume(AudioCategoryEnum categoryEnum, float volume)
	{
		SetCategoryVolume(ConvertAudioCategoryEnumToString(categoryEnum), volume);
	}

	public static void SetCategoryVolume(string name, float volume)
	{
		AudioCategory category = GetCategory(name);
		if (category != null)
		{
			if (name == "Music")
			{
				category.Volume = volume * 1f;
			}
			else
			{
				category.Volume = volume;
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogWarning("No audio category with name " + name);
		}
	}

	public static float GetCategoryVolume(string name)
	{
		AudioCategory category = GetCategory(name);
		if (category != null)
		{
			return category.Volume;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogWarning("No audio category with name " + name);
		}
		return 0f;
	}

	public static void SetGlobalVolume(float volume)
	{
		SingletonMonoBehaviour<AudioController>.Instance.Volume = volume;
	}

	public static float GetGlobalVolume()
	{
		return SingletonMonoBehaviour<AudioController>.Instance.Volume;
	}

	public static AudioCategory NewCategory(string categoryName)
	{
		int num = ((SingletonMonoBehaviour<AudioController>.Instance.AudioCategories != null) ? SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length : 0);
		AudioCategory[] audioCategories = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories;
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories = new AudioCategory[num + 1];
		if (num > 0)
		{
			audioCategories.CopyTo(SingletonMonoBehaviour<AudioController>.Instance.AudioCategories, 0);
		}
		AudioCategory audioCategory = new AudioCategory(SingletonMonoBehaviour<AudioController>.Instance);
		audioCategory.Name = categoryName;
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[num] = audioCategory;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
		return audioCategory;
	}

	public static void RemoveCategory(string categoryName)
	{
		int num = -1;
		int num2 = ((SingletonMonoBehaviour<AudioController>.Instance.AudioCategories != null) ? SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length : 0);
		for (int i = 0; i < num2; i++)
		{
			if (SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i].Name == categoryName)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			DebugManager.ExDebugLogError("AudioCategory does not exist: " + categoryName);
			return;
		}
		AudioCategory[] array = new AudioCategory[SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length - 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i];
		}
		for (int i = num + 1; i < SingletonMonoBehaviour<AudioController>.Instance.AudioCategories.Length; i++)
		{
			array[i - 1] = SingletonMonoBehaviour<AudioController>.Instance.AudioCategories[i];
		}
		SingletonMonoBehaviour<AudioController>.Instance.AudioCategories = array;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
	}

	public static void AddToCategory(AudioCategory category, AudioItem audioItem)
	{
		int num = ((category.AudioItems != null) ? category.AudioItems.Length : 0);
		AudioItem[] audioItems = category.AudioItems;
		category.AudioItems = new AudioItem[num + 1];
		if (num > 0)
		{
			audioItems.CopyTo(category.AudioItems, 0);
		}
		category.AudioItems[num] = audioItem;
		SingletonMonoBehaviour<AudioController>.Instance._InvalidateCategories();
	}

	public static AudioItem AddToCategory(AudioCategory category, AudioClip audioClip, string audioID)
	{
		AudioItem audioItem = new AudioItem();
		audioItem.Name = audioID;
		audioItem.subItems = new AudioSubItem[1];
		AudioSubItem audioSubItem = new AudioSubItem();
		audioSubItem.Clip = audioClip;
		audioItem.subItems[0] = audioSubItem;
		AddToCategory(category, audioItem);
		return audioItem;
	}

	public static bool RemoveAudioItem(string audioID)
	{
		AudioItem audioItem = SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID);
		if (audioItem != null)
		{
			int num = audioItem.category._GetIndexOf(audioItem);
			if (num < 0)
			{
				return false;
			}
			AudioItem[] audioItems = audioItem.category.AudioItems;
			AudioItem[] array = new AudioItem[audioItems.Length - 1];
			for (int i = 0; i < num; i++)
			{
				array[i] = audioItems[i];
			}
			for (int i = num + 1; i < audioItems.Length; i++)
			{
				array[i - 1] = audioItems[i];
			}
			audioItem.category.AudioItems = array;
			if (SingletonMonoBehaviour<AudioController>.Instance._categoriesValidated)
			{
				SingletonMonoBehaviour<AudioController>.Instance._audioItems.Remove(audioID);
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("Instance._audioItems.Remove( audioID :{0})", audioID);
				}
			}
			return true;
		}
		return false;
	}

	public static bool IsValidAudioID(string audioID)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID) != null;
	}

	public static AudioItem GetAudioItem(string audioID)
	{
		return SingletonMonoBehaviour<AudioController>.Instance._GetAudioItem(audioID);
	}

	public void _ApplyVolumeChange()
	{
		AudioObject[] playingAudioObjects = GetPlayingAudioObjects();
		for (int i = 0; i < playingAudioObjects.Length; i++)
		{
			playingAudioObjects[i]._ApplyVolume();
		}
	}

	internal AudioItem _GetAudioItem(string audioID)
	{
		_ValidateCategories();
		if (_audioItems.TryGetValue(audioID, out var value))
		{
			return value;
		}
		return null;
	}

	protected AudioObject _PlayMusic(string audioID, float volume, float delay, float startTime)
	{
		AudioListener currentAudioListener = GetCurrentAudioListener();
		if (currentAudioListener == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("No AudioListener found in the scene");
			}
			return null;
		}
		return _PlayMusic(audioID, currentAudioListener.transform.position + currentAudioListener.transform.forward, null, volume, delay, startTime);
	}

	protected bool _StopMusic(float fadeOutLength)
	{
		if (_currentMusic != null)
		{
			if (fadeOutLength < 0f)
			{
				fadeOutLength = ((_currentMusic.subItem == null) ? 0f : _currentMusic.subItem.FadeOut);
			}
			_currentMusic.Stop(fadeOutLength);
			_currentMusic = null;
			return true;
		}
		return false;
	}

	protected bool _ResumeMusic()
	{
		if (_currentMusic != null)
		{
			_currentMusic.Play();
			return true;
		}
		return false;
	}

	protected bool _PauseMusic()
	{
		if (_currentMusic != null)
		{
			_currentMusic.Pause();
			return true;
		}
		return false;
	}

	protected AudioObject _PlayMusic(string audioID, Vector3 position, Transform parentObj, float volume, float delay, float startTime)
	{
		if (!IsMusicEnabled())
		{
			return null;
		}
		if (_currentMusic != null && _currentMusic.audioID == audioID)
		{
			return _currentMusic;
		}
		if (_currentMusic != null)
		{
			_currentMusic.Stop();
		}
		m_curMusicStr = audioID;
		if (m_IsInGameMode)
		{
			AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
			AudioObject audioObject = null;
			if (playingAudioObjects.Length != 0)
			{
				audioObject = playingAudioObjects[0];
				audioObject.StopFadeOut();
			}
			else
			{
				audioObject = _Play(audioID, volume, position, parentObj, delay, startTime, playWithoutAudioObject: false, isMusic: true);
			}
			if (_currentMusic != null && _currentMusic.name.Contains("AudioObject:" + audioID))
			{
				return _currentMusic;
			}
			_currentMusic = audioObject;
		}
		else
		{
			_currentMusic = _Play(audioID, volume, position, parentObj, delay, startTime, playWithoutAudioObject: false, isMusic: true);
		}
		if ((bool)_currentMusic && _currentMusic.subItem != null && _currentMusic.subItem.FadeIn > 0f)
		{
			_currentMusic.FadeIn(_currentMusic.subItem.FadeIn);
		}
		return _currentMusic;
	}

	protected int _EnqueueMusic(string audioID)
	{
		int num = ((musicPlaylist == null) ? 1 : (musicPlaylist.Length + 1));
		string[] array = new string[num];
		if (musicPlaylist != null)
		{
			musicPlaylist.CopyTo(array, 0);
		}
		array[num - 1] = audioID;
		musicPlaylist = array;
		return num;
	}

	protected AudioObject _PlayMusicPlaylist()
	{
		_ResetLastPlayedList();
		return _PlayNextMusicOnPlaylist(0f);
	}

	private AudioObject _PlayMusicTrackWithID(int nextTrack, float delay, bool addToPlayedList)
	{
		if (nextTrack < 0)
		{
			return null;
		}
		_playlistPlayed.Add(nextTrack);
		_isPlaylistPlaying = true;
		AudioObject audioObject = _PlayMusic(musicPlaylist[nextTrack], 1f, delay, 0f);
		if (audioObject != null)
		{
			audioObject._isCurrentPlaylistTrack = true;
			audioObject.GetComponent<AudioSource>().loop = false;
		}
		return audioObject;
	}

	internal AudioObject _PlayNextMusicOnPlaylist(float delay)
	{
		int nextTrack = _GetNextMusicTrack();
		return _PlayMusicTrackWithID(nextTrack, delay, addToPlayedList: true);
	}

	internal AudioObject _PlayPreviousMusicOnPlaylist(float delay)
	{
		int nextTrack = _GetPreviousMusicTrack();
		return _PlayMusicTrackWithID(nextTrack, delay, addToPlayedList: false);
	}

	private void _ResetLastPlayedList()
	{
		_playlistPlayed.Clear();
	}

	protected int _GetNextMusicTrack()
	{
		if (musicPlaylist == null || musicPlaylist.Length == 0)
		{
			return -1;
		}
		if (musicPlaylist.Length == 1)
		{
			return 0;
		}
		if (shufflePlaylist)
		{
			return _GetNextMusicTrackShuffled();
		}
		return _GetNextMusicTrackInOrder();
	}

	protected int _GetPreviousMusicTrack()
	{
		if (musicPlaylist == null || musicPlaylist.Length == 0)
		{
			return -1;
		}
		if (musicPlaylist.Length == 1)
		{
			return 0;
		}
		if (shufflePlaylist)
		{
			return _GetPreviousMusicTrackShuffled();
		}
		return _GetPreviousMusicTrackInOrder();
	}

	private int _GetPreviousMusicTrackShuffled()
	{
		if (_playlistPlayed.Count >= 2)
		{
			int result = _playlistPlayed[_playlistPlayed.Count - 2];
			_RemoveLastPlayedOnList();
			_RemoveLastPlayedOnList();
			return result;
		}
		return -1;
	}

	private void _RemoveLastPlayedOnList()
	{
		_playlistPlayed.RemoveAt(_playlistPlayed.Count - 1);
	}

	private int _GetNextMusicTrackShuffled()
	{
		HashSet_Flash<int> hashSet_Flash = new HashSet_Flash<int>();
		int num = _playlistPlayed.Count;
		if (loopPlaylist)
		{
			int num2 = Mathf.Clamp(musicPlaylist.Length / 4, 2, 10);
			if (num > musicPlaylist.Length - num2)
			{
				num = musicPlaylist.Length - num2;
				if (num < 1)
				{
					num = 1;
				}
			}
		}
		else if (num >= musicPlaylist.Length)
		{
			return -1;
		}
		for (int i = 0; i < num; i++)
		{
			hashSet_Flash.Add(_playlistPlayed[_playlistPlayed.Count - 1 - i]);
		}
		List<int> list = new List<int>();
		for (int j = 0; j < musicPlaylist.Length; j++)
		{
			if (!hashSet_Flash.Contains(j))
			{
				list.Add(j);
			}
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	private int _GetNextMusicTrackInOrder()
	{
		if (_playlistPlayed.Count == 0)
		{
			return 0;
		}
		int num = _playlistPlayed[_playlistPlayed.Count - 1] + 1;
		if (num >= musicPlaylist.Length)
		{
			if (!loopPlaylist)
			{
				return -1;
			}
			num = 0;
		}
		return num;
	}

	private int _GetPreviousMusicTrackInOrder()
	{
		if (_playlistPlayed.Count < 2)
		{
			if (loopPlaylist)
			{
				return musicPlaylist.Length - 1;
			}
			return -1;
		}
		int num = _playlistPlayed[_playlistPlayed.Count - 1] - 1;
		_RemoveLastPlayedOnList();
		_RemoveLastPlayedOnList();
		if (num < 0)
		{
			if (!loopPlaylist)
			{
				return -1;
			}
			num = musicPlaylist.Length - 1;
		}
		return num;
	}

	protected AudioObject _Play(string audioID, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject, bool isMusic = false)
	{
		if (_audioDisabled)
		{
			return null;
		}
		AudioItem audioItem = _GetAudioItem(audioID);
		if (audioItem == null)
		{
			if (NpcChatView.m_LastAudio.Equals(audioID))
			{
				NpcChatView.m_LastAudio = "";
			}
			return null;
		}
		if (audioItem._lastPlayedTime > 0.0 && !(parentObj != null) && systemTime < audioItem._lastPlayedTime + (double)audioItem.MinTimeBetweenPlayCalls)
		{
			return null;
		}
		if (audioItem.MaxInstanceCount > 0)
		{
			AudioObject[] playingAudioObjects = GetPlayingAudioObjects(audioID);
			if (playingAudioObjects.Length >= audioItem.MaxInstanceCount)
			{
				AudioObject audioObject = null;
				for (int i = 0; i < playingAudioObjects.Length; i++)
				{
					if (!playingAudioObjects[i].isFadingOut && (audioObject == null || playingAudioObjects[i].startedPlayingAtTime < audioObject.startedPlayingAtTime))
					{
						audioObject = playingAudioObjects[i];
					}
				}
				if (audioObject != null)
				{
					audioObject.Stop(0.2f);
				}
			}
		}
		return PlayAudioItem(audioItem, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject, null, isMusic);
	}

	public AudioObject PlayAudioItem(AudioItem sndItem, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject, AudioObject useExistingAudioObj, bool isMusic = false)
	{
		AudioObject audioObject = null;
		sndItem._lastPlayedTime = systemTime;
		AudioSubItem[] array = _ChooseSubItems(sndItem, useExistingAudioObj);
		if (array == null || array.Length == 0)
		{
			return null;
		}
		if (string.IsNullOrEmpty(array[0].ClipAudioName))
		{
			array[0].ClipAudioName = sndItem.Name;
		}
		AudioSubItem[] array2 = array;
		foreach (AudioSubItem audioSubItem in array2)
		{
			if (audioSubItem == null)
			{
				continue;
			}
			if (m_IsInGameMode)
			{
				audioSubItem.coroutine = StartCoroutine(PlayAudioSubItemAsync(audioSubItem, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject, useExistingAudioObj, isMusic));
				continue;
			}
			AudioObject audioObject2 = PlayAudioSubItem(audioSubItem, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject, useExistingAudioObj);
			if ((bool)audioObject2)
			{
				audioObject = audioObject2;
				audioObject.audioID = sndItem.Name;
				if (sndItem.overrideAudioSourceSettings)
				{
					audioObject2._audioSource_MinDistance_Saved = audioObject2.GetComponent<AudioSource>().minDistance;
					audioObject2._audioSource_MaxDistance_Saved = audioObject2.GetComponent<AudioSource>().maxDistance;
					audioObject2._audioSource_RollOffMode_Saved = audioObject2.GetComponent<AudioSource>().rolloffMode;
					audioObject2.GetComponent<AudioSource>().minDistance = sndItem.audioSource_MinDistance;
					audioObject2.GetComponent<AudioSource>().maxDistance = sndItem.audioSource_MaxDistance;
				}
			}
		}
		return audioObject;
	}

	public AudioCategory GetCategory(AudioCategoryEnum categoryEnum)
	{
		return _GetCategory(ConvertAudioCategoryEnumToString(categoryEnum));
	}

	internal AudioCategory _GetCategory(string name)
	{
		AudioCategory[] audioCategories = AudioCategories;
		foreach (AudioCategory audioCategory in audioCategories)
		{
			if (audioCategory.Name == name)
			{
				return audioCategory;
			}
		}
		return null;
	}

	private void Update()
	{
		_UpdateSystemTime();
		m_CommonAssetCache.IsLock = true;
		foreach (KeyValuePair<string, AssetObjectRef> item in m_CommonAssetCache)
		{
			if (item.Value.TryRelease())
			{
				m_CommonAssetCache.RemoveKey(item.Key);
			}
		}
		m_CommonAssetCache.IsLock = false;
	}

	private static void _UpdateSystemTime()
	{
		_systemTime = SystemTime.timeSinceLaunch;
	}

	protected override void Awake()
	{
		base.Awake();
	}

	private void AwakeSingleton()
	{
		_UpdateSystemTime();
		if (Persistent)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		if (AudioObjectPrefab == null)
		{
			DebugManager.ExDebugLogError("No AudioObject prefab specified in AudioController.");
		}
		else
		{
			_ValidateAudioObjectPrefab(AudioObjectPrefab);
		}
		_ValidateCategories();
		if (_playlistPlayed == null)
		{
			_playlistPlayed = new List<int>();
			_isPlaylistPlaying = false;
		}
	}

	protected void _ValidateCategories()
	{
		if (!_categoriesValidated)
		{
			InitializeAudioItems();
			_categoriesValidated = true;
		}
	}

	protected void _ValidateCategoriesAsync()
	{
		if (!_categoriesValidated)
		{
			InitializeAudioItems();
			_categoriesValidated = true;
		}
	}

	protected void _InvalidateCategories()
	{
		_categoriesValidated = false;
	}

	public void InitializeAudioItems()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		_audioItems = new Dictionary<string, AudioItem>();
		AudioCategory[] audioCategories = AudioCategories;
		foreach (AudioCategory audioCategory in audioCategories)
		{
			audioCategory.audioController = this;
			audioCategory._AnalyseAudioItems(_audioItems);
			if ((bool)audioCategory.AudioObjectPrefab)
			{
				_ValidateAudioObjectPrefab(audioCategory.AudioObjectPrefab);
			}
		}
		float num = Time.realtimeSinceStartup - realtimeSinceStartup;
		if (Debuger.EnableLog)
		{
			Debuger.Log("init audio time:" + num);
		}
	}

	protected static AudioSubItem[] _ChooseSubItems(AudioItem audioItem, AudioObject useExistingAudioObj)
	{
		return _ChooseSubItems(audioItem, audioItem.SubItemPickMode, useExistingAudioObj);
	}

	internal static AudioSubItem _ChooseSingleSubItem(AudioItem audioItem, AudioPickSubItemMode pickMode, AudioObject useExistingAudioObj)
	{
		return _ChooseSubItems(audioItem, pickMode, useExistingAudioObj)[0];
	}

	protected static AudioSubItem[] _ChooseSubItems(AudioItem audioItem, AudioPickSubItemMode pickMode, AudioObject useExistingAudioObj)
	{
		if (audioItem.subItems == null)
		{
			return null;
		}
		int num = audioItem.subItems.Length;
		if (num == 0)
		{
			return null;
		}
		int num2 = 0;
		int num3 = useExistingAudioObj?._lastChosenSubItemIndex ?? audioItem._lastChosen;
		if (num > 1)
		{
			switch (pickMode)
			{
			case AudioPickSubItemMode.Disabled:
				return null;
			case AudioPickSubItemMode.Sequence:
				num2 = (num3 + 1) % num;
				break;
			case AudioPickSubItemMode.SequenceWithRandomStart:
				num2 = ((num3 != -1) ? ((num3 + 1) % num) : UnityEngine.Random.Range(0, num));
				break;
			case AudioPickSubItemMode.Random:
				num2 = _ChooseRandomSubitem(audioItem, allowSameElementTwiceInRow: true, num3);
				break;
			case AudioPickSubItemMode.RandomNotSameTwice:
				num2 = _ChooseRandomSubitem(audioItem, allowSameElementTwiceInRow: false, num3);
				break;
			case AudioPickSubItemMode.AllSimultaneously:
			{
				AudioSubItem[] array = new AudioSubItem[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = audioItem.subItems[i];
				}
				return array;
			}
			case AudioPickSubItemMode.TwoSimultaneously:
				return new AudioSubItem[2]
				{
					_ChooseSingleSubItem(audioItem, AudioPickSubItemMode.RandomNotSameTwice, useExistingAudioObj),
					_ChooseSingleSubItem(audioItem, AudioPickSubItemMode.RandomNotSameTwice, useExistingAudioObj)
				};
			}
		}
		if ((object)useExistingAudioObj != null)
		{
			useExistingAudioObj._lastChosenSubItemIndex = num2;
		}
		else
		{
			audioItem._lastChosen = num2;
		}
		return new AudioSubItem[1] { audioItem.subItems[num2] };
	}

	private static int _ChooseRandomSubitem(AudioItem audioItem, bool allowSameElementTwiceInRow, int lastChosen)
	{
		int num = audioItem.subItems.Length;
		int result = 0;
		float num2 = 0f;
		float maxInclusive;
		if (!allowSameElementTwiceInRow)
		{
			if (lastChosen >= 0)
			{
				num2 = audioItem.subItems[lastChosen]._SummedProbability;
				if (lastChosen >= 1)
				{
					num2 -= audioItem.subItems[lastChosen - 1]._SummedProbability;
				}
			}
			else
			{
				num2 = 0f;
			}
			maxInclusive = 1f - num2;
		}
		else
		{
			maxInclusive = 1f;
		}
		float num3 = UnityEngine.Random.Range(0f, maxInclusive);
		int i;
		for (i = 0; i < num - 1; i++)
		{
			float num4 = audioItem.subItems[i]._SummedProbability;
			if (!allowSameElementTwiceInRow)
			{
				if (i == lastChosen)
				{
					continue;
				}
				if (i > lastChosen)
				{
					num4 -= num2;
				}
			}
			if (num4 > num3)
			{
				result = i;
				break;
			}
		}
		if (i == num - 1)
		{
			result = num - 1;
		}
		return result;
	}

	public AudioObject PlayAudioSubItem(AudioSubItem subItem, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject, AudioObject useExistingAudioObj)
	{
		if (subItem.item.category.Name == "Music")
		{
			subItem.item.Loop = AudioItem.LoopMode.LoopSubitem;
		}
		AudioItem item = subItem.item;
		AudioSubItemType subItemType = subItem.SubItemType;
		if (subItemType != AudioSubItemType.Clip && subItemType == AudioSubItemType.Item)
		{
			if (subItem.ItemModeAudioID.Length == 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarning("No item specified in audio sub-item with ITEM mode (audio item: '" + item.Name + "')");
				}
				return null;
			}
			return _Play(subItem.ItemModeAudioID, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject);
		}
		if (subItem.Clip == null)
		{
			return null;
		}
		AudioCategory category = item.category;
		float num = subItem.Volume * item.Volume * volume;
		if (subItem.RandomVolume != 0f)
		{
			num += UnityEngine.Random.Range(0f - subItem.RandomVolume, subItem.RandomVolume);
			num = Mathf.Clamp01(num);
		}
		float num2 = num * category.VolumeTotal;
		if (!PlayWithZeroVolume && (num2 <= 0f || Volume <= 0f))
		{
			return null;
		}
		GameObject gameObject = ((!(category.AudioObjectPrefab != null)) ? AudioObjectPrefab : category.AudioObjectPrefab);
		if (playWithoutAudioObject)
		{
			gameObject.GetComponent<AudioSource>().PlayOneShot(subItem.Clip, AudioObject.TransformVolume(num2));
			return null;
		}
		GameObject gameObject2;
		AudioObject audioObject;
		if (useExistingAudioObj == null)
		{
			if (item.DestroyOnLoad)
			{
				gameObject2 = ((!UsePooledAudioObjects) ? ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity) : ObjectPoolController.Instantiate(gameObject, worldPosition, Quaternion.identity));
			}
			else
			{
				gameObject2 = ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity);
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
			}
			if ((bool)parentObj)
			{
				gameObject2.transform.parent = parentObj;
			}
			audioObject = gameObject2.gameObject.GetComponent<AudioObject>();
		}
		else
		{
			gameObject2 = useExistingAudioObj.gameObject;
			audioObject = useExistingAudioObj;
		}
		audioObject.subItem = subItem;
		audioObject._stopClipAtTime = subItem.ClipStopTime;
		audioObject._startClipAtTime = subItem.ClipStartTime;
		if ((object)useExistingAudioObj == null)
		{
			audioObject._lastChosenSubItemIndex = item._lastChosen;
		}
		if (item.Loop == AudioItem.LoopMode.LoopSequenceGapless)
		{
			audioObject._CreateGaplessAudioClipTransition(subItem);
		}
		else
		{
			audioObject.GetComponent<AudioSource>().clip = subItem.Clip;
			gameObject2.name = "AudioObject:" + audioObject.GetComponent<AudioSource>().clip.name;
		}
		audioObject.GetComponent<AudioSource>().pitch = AudioObject.TransformPitch(subItem.PitchShift);
		audioObject.GetComponent<AudioSource>().panStereo = subItem.Pan2D;
		audioObject.GetComponent<AudioSource>().dopplerLevel = subItem.DopplerLevel;
		audioObject.GetComponent<AudioSource>().spatialBlend = subItem.SpatialBlend;
		if (subItem.RandomStartPosition)
		{
			startTime = UnityEngine.Random.Range(0f, audioObject.clipLength);
		}
		audioObject.GetComponent<AudioSource>().time = startTime + subItem.ClipStartTime;
		audioObject.GetComponent<AudioSource>().loop = item.Loop == AudioItem.LoopMode.LoopSubitem || item.Loop == AudioItem.LoopMode.LoopSequenceGapless;
		audioObject._volumeExcludingCategory = num;
		audioObject._volumeFromScriptCall = volume;
		audioObject.category = category;
		audioObject._ApplyVolume();
		if (subItem.RandomPitch != 0f)
		{
			audioObject.GetComponent<AudioSource>().pitch *= AudioObject.TransformPitch(UnityEngine.Random.Range(0f - subItem.RandomPitch, subItem.RandomPitch));
		}
		if (subItem.RandomDelay > 0f)
		{
			delay += UnityEngine.Random.Range(0f, subItem.RandomDelay);
		}
		audioObject.Play(delay + subItem.Delay + item.Delay);
		if (subItem.FadeIn > 0f)
		{
			audioObject.FadeIn(subItem.FadeIn);
		}
		return audioObject;
	}

	public void RemoveAssetCache(string prefabPath)
	{
		if (m_CommonAssetCache.ContainsKey(prefabPath))
		{
			m_CommonAssetCache[prefabPath].Del();
		}
	}

	internal IEnumerator LoadAudioSubItem(string categoryName, string audioPath)
	{
		if (string.IsNullOrEmpty(audioPath))
		{
			yield break;
		}
		AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Audio/audio");
		AudioClip audioClip;
		if (loadedBundle == null)
		{
			ResourceRequest request = Resources.LoadAsync("Prefab/Audio/" + categoryName + "/" + audioPath);
			while (!request.isDone)
			{
				yield return null;
			}
			audioClip = request.asset as AudioClip;
		}
		else
		{
			AssetBundleRequest request2 = loadedBundle.LoadAssetAsync<AudioClip>(audioPath);
			while (!request2.isDone)
			{
				yield return null;
			}
			audioClip = request2.asset as AudioClip;
		}
		if (audioClip == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("音乐：{0}不存在", "Prefab/Audio/" + categoryName + "/" + audioPath);
			}
			yield break;
		}
		if (audioPath != audioClip.name)
		{
			audioClip.name = audioPath;
		}
		AssetObjectRef value = null;
		if (!m_CommonAssetCache.TryGetValue(audioPath, out value))
		{
			m_CommonAssetCache[audioPath] = AssetObjectRef.CreateObj(audioClip);
		}
	}

	public static void PreLoadSound(string categoryName, string soundName)
	{
		SingletonMonoBehaviour<AudioController>.Instance.LoadAudioSubItem(categoryName, soundName);
	}

	internal IEnumerator PlayAudioSubItemAsync(AudioSubItem subItem, float volume, Vector3 worldPosition, Transform parentObj, float delay, float startTime, bool playWithoutAudioObject, AudioObject useExistingAudioObj, bool isMusic = false)
	{
		if (subItem.item.category.Name == "Music")
		{
			subItem.item.Loop = AudioItem.LoopMode.LoopSubitem;
		}
		AudioItem audioItem = subItem.item;
		AudioSubItemType subItemType = subItem.SubItemType;
		if (subItemType != AudioSubItemType.Clip && subItemType == AudioSubItemType.Item)
		{
			if (subItem.ItemModeAudioID.Length == 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarning("No item specified in audio sub-item with ITEM mode (audio item: '" + audioItem.Name + "')");
				}
			}
			else
			{
				_Play(subItem.ItemModeAudioID, volume, worldPosition, parentObj, delay, startTime, playWithoutAudioObject);
			}
			yield break;
		}
		subItem.IsInUse = true;
		if (subItem.Clip == null)
		{
			AssetObjectRef value = null;
			if (!m_CommonAssetCache.TryGetValue(subItem.ClipAudioName, out value))
			{
				yield return LoadAudioSubItem(subItem.item.category.Name, subItem.ClipAudioName);
				m_CommonAssetCache.TryGetValue(subItem.ClipAudioName, out value);
			}
			subItem.Clip = ((value != null) ? ((AudioClip)value.Ref()) : null);
			if (WorldManager.Instance != null && WorldManager.Instance.mbPlayMusicByJuQing)
			{
				subItem.FadeIn = 0f;
			}
		}
		subItem.coroutine = null;
		if (subItem.Clip == null || (isMusic && (subItem.ClipAudioName != m_curMusicStr || (_currentMusic != null && _currentMusic.GetComponent<AudioSource>().clip.name == m_curMusicStr))))
		{
			yield break;
		}
		AudioCategory category = audioItem.category;
		float num = subItem.Volume * audioItem.Volume * volume;
		if (subItem.RandomVolume != 0f)
		{
			num += UnityEngine.Random.Range(0f - subItem.RandomVolume, subItem.RandomVolume);
			num = Mathf.Clamp01(num);
		}
		float num2 = num * category.VolumeTotal;
		if (!PlayWithZeroVolume && (num2 < 0f || Volume <= 0f))
		{
			subItem.IsInUse = false;
			yield break;
		}
		GameObject gameObject = ((!(category.AudioObjectPrefab != null)) ? AudioObjectPrefab : category.AudioObjectPrefab);
		if (playWithoutAudioObject)
		{
			gameObject.GetComponent<AudioSource>().PlayOneShot(subItem.Clip, AudioObject.TransformVolume(num2));
			subItem.IsInUse = false;
			yield break;
		}
		GameObject gameObject2;
		AudioObject audioObject;
		if (useExistingAudioObj == null)
		{
			if (audioItem.DestroyOnLoad)
			{
				gameObject2 = ((!UsePooledAudioObjects) ? ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity) : ObjectPoolController.Instantiate(gameObject, worldPosition, Quaternion.identity));
			}
			else
			{
				gameObject2 = ObjectPoolController.InstantiateWithoutPool(gameObject, worldPosition, Quaternion.identity);
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
			}
			if ((bool)parentObj)
			{
				gameObject2.transform.parent = parentObj;
			}
			audioObject = gameObject2.gameObject.GetComponent<AudioObject>();
		}
		else
		{
			gameObject2 = useExistingAudioObj.gameObject;
			audioObject = useExistingAudioObj;
		}
		audioObject.subItem = subItem;
		audioObject._stopClipAtTime = subItem.ClipStopTime;
		audioObject._startClipAtTime = subItem.ClipStartTime;
		if ((object)useExistingAudioObj == null)
		{
			audioObject._lastChosenSubItemIndex = audioItem._lastChosen;
		}
		if (audioItem.Loop == AudioItem.LoopMode.LoopSequenceGapless)
		{
			audioObject._CreateGaplessAudioClipTransition(subItem);
		}
		else
		{
			audioObject.GetComponent<AudioSource>().clip = subItem.Clip;
			gameObject2.name = "AudioObject:" + audioObject.GetComponent<AudioSource>().clip.name;
		}
		audioObject.GetComponent<AudioSource>().pitch = AudioObject.TransformPitch(subItem.PitchShift);
		audioObject.GetComponent<AudioSource>().panStereo = subItem.Pan2D;
		audioObject.GetComponent<AudioSource>().dopplerLevel = subItem.DopplerLevel;
		audioObject.GetComponent<AudioSource>().spatialBlend = subItem.SpatialBlend;
		if (subItem.RandomStartPosition)
		{
			startTime = UnityEngine.Random.Range(0f, audioObject.clipLength);
		}
		audioObject.GetComponent<AudioSource>().time = startTime + subItem.ClipStartTime;
		audioObject.GetComponent<AudioSource>().loop = audioItem.Loop == AudioItem.LoopMode.LoopSubitem || audioItem.Loop == AudioItem.LoopMode.LoopSequenceGapless;
		audioObject._volumeExcludingCategory = num;
		audioObject._volumeFromScriptCall = volume;
		audioObject.category = category;
		audioObject._ApplyVolume();
		if (subItem.RandomPitch != 0f)
		{
			audioObject.GetComponent<AudioSource>().pitch *= AudioObject.TransformPitch(UnityEngine.Random.Range(0f - subItem.RandomPitch, subItem.RandomPitch));
		}
		if (subItem.RandomDelay > 0f)
		{
			delay += UnityEngine.Random.Range(0f, subItem.RandomDelay);
		}
		if (isMusic)
		{
			if (_currentMusic != null)
			{
				_currentMusic.Stop();
			}
			_currentMusic = audioObject;
		}
		audioObject.Play(delay + subItem.Delay + audioItem.Delay);
		if (subItem.FadeIn > 0f)
		{
			audioObject.FadeIn(subItem.FadeIn);
		}
		audioObject.audioID = audioItem.Name;
		if (audioItem.overrideAudioSourceSettings)
		{
			audioObject._audioSource_MinDistance_Saved = audioObject.GetComponent<AudioSource>().minDistance;
			audioObject._audioSource_MaxDistance_Saved = audioObject.GetComponent<AudioSource>().maxDistance;
			audioObject.GetComponent<AudioSource>().minDistance = audioItem.audioSource_MinDistance;
			audioObject.GetComponent<AudioSource>().maxDistance = audioItem.audioSource_MaxDistance;
		}
		_ = parentObj != null;
		subItem.IsInUse = false;
	}

	internal void _NotifyPlaylistTrackCompleteleyPlayed(AudioObject audioObject)
	{
		audioObject._isCurrentPlaylistTrack = false;
		if (IsPlaylistPlaying() && _currentMusic == audioObject && _PlayNextMusicOnPlaylist(delayBetweenPlaylistTracks) == null)
		{
			_isPlaylistPlaying = false;
		}
	}

	private void _ValidateAudioObjectPrefab(GameObject audioPrefab)
	{
		if (UsePooledAudioObjects && audioPrefab.GetComponent<PoolableObject>() == null && Debuger.EnableLog)
		{
			Debuger.LogWarning("AudioObject prefab does not have the PoolableObject component. Pooling will not work.");
		}
		if (audioPrefab.GetComponent<AudioObject>() == null)
		{
			DebugManager.ExDebugLogError("AudioObject prefab must have the AudioObject script component!");
		}
	}

	public AudioController()
	{
		SingletonMonoBehaviour<AudioController>.SetSingletonType(typeof(AudioController));
	}

	public static float CalcSoundVolumeByPosition(Vector3 vpos)
	{
		float num = Mathf.Sqrt(vpos.x * vpos.x + vpos.y * vpos.y + vpos.z * vpos.z);
		if (num > 10f)
		{
			return 0f;
		}
		if (num == 0f)
		{
			return 1f;
		}
		return 1f / num * num;
	}

	private string ConvertAudioCategoryEnumToString(AudioCategoryEnum categoryEnum)
	{
		return categoryEnum switch
		{
			AudioCategoryEnum.Music => "Music", 
			AudioCategoryEnum.Sfx => "Sfx", 
			AudioCategoryEnum.Yuying => "Yuying", 
			_ => "", 
		};
	}

	public void SetCheckAudioObj(AudioObject audioObj)
	{
		m_CheckAudioObj = audioObj;
	}

	public bool CheckAudioIsEnd(string audioID)
	{
		if (m_CheckAudioObj == null || !m_CheckAudioObj.audioID.Equals(audioID))
		{
			return true;
		}
		return !m_CheckAudioObj.IsPlaying();
	}
}
