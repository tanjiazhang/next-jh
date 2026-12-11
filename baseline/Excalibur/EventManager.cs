using System;

namespace Excalibur;

public class EventManager : Singleton<EventManager>
{
	private EventHandler uiHandler;

	private EventHandler gwHandler;

	protected override void Init()
	{
		uiHandler = new EventHandler();
		gwHandler = new EventHandler();
	}

	public void AddUIListener(EventName eventName, Action<object[]> action)
	{
		uiHandler.AddListener(eventName, action);
	}

	public void RemoveUIListener(EventName eventName, Action<object[]> action)
	{
		uiHandler.RemoveListener(eventName, action);
	}

	public void RemoveAllUIEvents()
	{
		uiHandler.RemoveAllListeners();
	}

	public void AddGameWorldListener(EventName eventName, Action<object[]> action)
	{
		gwHandler.AddListener(eventName, action);
	}

	public void RemoveGameWorldListeners(EventName eventName, Action<object[]> action)
	{
		gwHandler.RemoveAllListeners();
	}

	public void DispatchEvent(EventName eventName, params object[] args)
	{
		uiHandler.Execute(eventName, args);
		gwHandler.Execute(eventName, args);
	}
}
