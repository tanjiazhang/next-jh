using System;
using System.Collections.Generic;

namespace Excalibur;

public class EventHandler
{
	private Dictionary<EventName, List<Action<object[]>>> eventActions;

	public EventHandler()
	{
		eventActions = new Dictionary<EventName, List<Action<object[]>>>();
	}

	public void AddListener(EventName eventName, Action<object[]> action)
	{
		List<Action<object[]>> value = null;
		if (eventActions.TryGetValue(eventName, out value))
		{
			if (value.Find((Action<object[]> action2) => action2 == action) == null)
			{
				value.Add(action);
			}
		}
		else
		{
			value = new List<Action<object[]>>();
			value.Add(action);
			eventActions.Add(eventName, value);
		}
	}

	public void RemoveListener(EventName eventName, Action<object[]> action)
	{
		List<Action<object[]>> value = null;
		if (eventActions.TryGetValue(eventName, out value))
		{
			int num = value.FindIndex((Action<object[]> action2) => action2 == action);
			if (num > -1)
			{
				value[num] = null;
			}
		}
	}

	public void RemoveAllListeners()
	{
		eventActions.Clear();
	}

	public void Execute(EventName eventName, params object[] args)
	{
		List<Action<object[]>> value = null;
		if (!eventActions.TryGetValue(eventName, out value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i] != null)
			{
				value[i](args);
				continue;
			}
			value.RemoveAt(i);
			i--;
			if (value.Count == 0)
			{
				eventActions.Remove(eventName);
			}
		}
	}
}
