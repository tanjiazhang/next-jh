public class TimerData
{
	public long nowtime;

	public long intervaltime;

	public long loopcount;

	public bool isActive;

	public TimerData()
	{
		Reset();
	}

	public void Reset()
	{
		isActive = false;
		loopcount = (intervaltime = 0L);
	}
}
