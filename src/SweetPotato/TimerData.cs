using System;

namespace SweetPotato;

public class TimerData
{
	public float curtime { get; set; }

	public float delay { get; set; }

	public Action callback { get; set; }

	public bool repeat { get; private set; }

	public TimeEventTypes eventType { get; private set; }

	public TimerData(float delay, Action callback, bool repeat = false, TimeEventTypes etype = TimeEventTypes.EVENT_NULL)
	{
		this.delay = delay;
		this.callback = callback;
		this.repeat = repeat;
		eventType = etype;
		curtime = 0f;
	}
}
