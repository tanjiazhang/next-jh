using System;
using System.Collections.Generic;
using Excalibur;

public class SpellEventManager : Singleton<SpellEventManager>
{
	public delegate void OnListenerSpellEvent(ListenerSpellListenStage stage, params long[] args);

	private Dictionary<SpellEventType, Delegate> eventDic = new Dictionary<SpellEventType, Delegate>();

	public void Initial()
	{
	}

	public bool AddListener(SpellEventType type, OnListenerSpellEvent onSpellEvent)
	{
		if (!eventDic.ContainsKey(type))
		{
			eventDic.Add(type, null);
		}
		Delegate obj = eventDic[type];
		if ((object)obj != null && obj.GetType() != onSpellEvent.GetType())
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"Spell event [{type}] is different delegate, exist type is {obj.GetType()}, add type is {onSpellEvent.GetType()}.");
			}
			return false;
		}
		if ((object)obj == null || Array.IndexOf(obj.GetInvocationList(), onSpellEvent) == -1)
		{
			eventDic[type] = (OnListenerSpellEvent)Delegate.Combine((OnListenerSpellEvent)eventDic[type], onSpellEvent);
		}
		return true;
	}

	public void RemoveListener(SpellEventType type, OnListenerSpellEvent onSpellEvent)
	{
		if (eventDic.ContainsKey(type))
		{
			Delegate obj = eventDic[type];
			if ((object)obj == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"Spell event [{type}] has not listener.");
				}
				return;
			}
			if (obj.GetType() != onSpellEvent.GetType())
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"Error remove spell event, exist type is {obj.GetType()}, remove type is {onSpellEvent.GetType()}.");
				}
				return;
			}
			if (Array.IndexOf(eventDic[type].GetInvocationList(), onSpellEvent) != -1)
			{
				eventDic[type] = (OnListenerSpellEvent)Delegate.Remove((OnListenerSpellEvent)eventDic[type], onSpellEvent);
			}
			if ((object)eventDic[type] == null)
			{
				eventDic.Remove(type);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError($"Spell event [{type}] does not exists.");
		}
	}

	public void BroadcastListenerSpell(ListenerSpellListenStage stage, params long[] args)
	{
		if (eventDic.TryGetValue(SpellEventType.ListenerSpell, out var value))
		{
			if (value is OnListenerSpellEvent onListenerSpellEvent)
			{
				onListenerSpellEvent(stage, args);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"Spell event ListenerSpell has not listener.");
			}
		}
	}
}
