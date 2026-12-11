using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class TimerEvent
{
	private List<TimerData> _eventList = new List<TimerData>();

	public void AddTimerListener(float delay, Action callback, bool repeat = false, TimeEventTypes etype = TimeEventTypes.EVENT_NULL)
	{
		TimerData item = new TimerData(delay, callback, repeat, etype);
		if (!_eventList.Contains(item))
		{
			_eventList.Add(item);
		}
	}

	public void ModTimerListener(Action callback, TimeEventTypes etype = TimeEventTypes.EVENT_NULL)
	{
		for (int i = 0; i < _eventList.Count; i++)
		{
			if (_eventList[i].eventType == etype)
			{
				_eventList[i].callback = callback;
				break;
			}
		}
	}

	public bool EventGetTimeLeft(TimeEventTypes eventTypes, out float time)
	{
		time = 0f;
		for (int i = 0; i < _eventList.Count; i++)
		{
			if (_eventList[i].eventType == eventTypes)
			{
				time = _eventList[i].delay - _eventList[i].curtime;
				return true;
			}
		}
		return false;
	}

	public void RemoveTimerListener(TimeEventTypes etype)
	{
		_eventList.RemoveAll((TimerData o) => o.eventType == etype);
	}

	private void RemoveTimerListener(TimerData timerOwner)
	{
		if (_eventList.Contains(timerOwner))
		{
			_eventList.Remove(timerOwner);
		}
	}

	public void AddDuration(float addTime)
	{
		foreach (TimerData @event in _eventList)
		{
			@event.delay = Mathf.Max(0f, @event.delay + addTime);
		}
	}

	public void UpdateTimer()
	{
		for (int num = _eventList.Count - 1; num >= 0; num--)
		{
			TimerData timerData = _eventList[num];
			timerData.curtime += Time.deltaTime;
			if (timerData.curtime >= timerData.delay)
			{
				timerData.callback?.Invoke();
				if (!timerData.repeat)
				{
					RemoveTimerListener(timerData);
				}
				else
				{
					timerData.curtime = 0f;
				}
			}
		}
	}
}
