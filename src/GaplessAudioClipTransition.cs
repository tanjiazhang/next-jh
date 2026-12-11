using System;
using SweetPotato;
using UnityEngine;

public class GaplessAudioClipTransition
{
	public Action onTransitionCallback;

	private AudioClip _currentClip;

	private AudioClip _nextClip;

	private AudioClip _outputClip;

	private float[] _currentClipData;

	private float[] _nextClipData;

	private int _positionInOutputClip;

	private int _positionInCurrentClip;

	private int _outputChannels;

	private int _outputFrequency;

	private int _outputSamples;

	private bool _outputClipCreated;

	private bool _resetCurrentClipPos;

	public AudioClip currentClip
	{
		get
		{
			return _currentClip;
		}
		set
		{
			if ((object)_currentClip != value)
			{
				_currentClip = value;
				_GetClipData(out _currentClipData, _currentClip);
			}
			_positionInCurrentClip = 0;
		}
	}

	public AudioClip nextClip
	{
		get
		{
			return _currentClip;
		}
		set
		{
			if ((object)_nextClip != value)
			{
				_nextClip = value;
				if ((object)_currentClip == _nextClip && (object)_nextClip != null)
				{
					_nextClipData = _currentClipData;
				}
				else
				{
					_GetClipData(out _nextClipData, _nextClip);
				}
			}
		}
	}

	public AudioClip outputClip => _outputClip;

	private float timeInOutputClip => (float)_positionInOutputClip / ((float)_outputChannels * (float)_outputFrequency);

	public GaplessAudioClipTransition(AudioClip startClip, AudioClip nextClip)
	{
		currentClip = startClip;
		this.nextClip = nextClip;
	}

	public AudioClip CreateOutputClip(int channels, int frequency, bool use3d)
	{
		if (currentClip == null)
		{
			DebugManager.ExDebugLogError("currentClip must be specified before calling CreateOutputClip()");
		}
		_outputChannels = channels;
		_outputFrequency = frequency;
		_outputSamples = Mathf.RoundToInt(15f * (float)frequency);
		_outputClipCreated = false;
		_resetCurrentClipPos = true;
		_outputClip = AudioClip.Create("GaplessTransistionClip", _outputSamples, _outputChannels, _outputFrequency, use3d, stream: true, _OnAudioRead, _OnAudioSetPosition);
		_outputClipCreated = true;
		return _outputClip;
	}

	private void _MyCopyArray(float[] source, int sourceIndex, float[] dest, int destinationIndex, int length)
	{
		for (int i = 0; i < length; i++)
		{
			dest[destinationIndex + i] = source[sourceIndex + i];
		}
	}

	private void _OnAudioRead(float[] data)
	{
		if (!_outputClipCreated)
		{
			return;
		}
		int num = _positionInCurrentClip + data.Length - _currentClipData.Length;
		if (num <= 0)
		{
			_MyCopyArray(_currentClipData, _positionInCurrentClip, data, 0, data.Length);
			_positionInCurrentClip += data.Length;
		}
		else
		{
			int num2 = data.Length - num;
			int num3 = Mathf.Min(num, _nextClipData.Length);
			_MyCopyArray(_currentClipData, _positionInCurrentClip, data, 0, num2);
			_MyCopyArray(_nextClipData, 0, data, num2, num3);
			_SwapCurrentAndNextClip();
			_positionInCurrentClip = num3;
			if (onTransitionCallback != null)
			{
				onTransitionCallback();
			}
		}
		_positionInOutputClip += data.Length;
		if (_positionInOutputClip >= _outputSamples * _outputChannels)
		{
			_resetCurrentClipPos = false;
		}
	}

	private void _SwapCurrentAndNextClip()
	{
		AudioClip audioClip = _currentClip;
		_currentClip = _nextClip;
		_nextClip = audioClip;
		float[] currentClipData = _currentClipData;
		_currentClipData = _nextClipData;
		_nextClipData = currentClipData;
	}

	private void _OnAudioSetPosition(int newPosition)
	{
		if (newPosition != 0 && Debuger.EnableLog)
		{
			Debuger.LogWarning("AudioSetPosition not supported: " + newPosition);
		}
		if (_resetCurrentClipPos)
		{
			_positionInCurrentClip = 0;
		}
		_positionInOutputClip = newPosition;
	}

	private void _GetClipData(out float[] clipData, AudioClip clip)
	{
		clipData = new float[clip.samples * clip.channels];
		clip.GetData(clipData, 0);
	}
}
