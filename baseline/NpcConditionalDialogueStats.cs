using System;

[Serializable]
public class NpcConditionalDialogueStats
{
	public int id;

	public int showTimes;

	public int showDuration;

	public int curShowTimes;

	public float startShowTimeStamp;

	public NpcConditionalDialogueStats()
	{
	}

	public NpcConditionalDialogueStats(int id, int showTimes, int showDuration, float timeStamp)
	{
		this.id = id;
		this.showTimes = showTimes;
		this.showDuration = showDuration;
		curShowTimes = 1;
		startShowTimeStamp = timeStamp;
	}

	public bool IsExpired(float timeStamp)
	{
		if (showTimes > 0 && curShowTimes >= showTimes)
		{
			return true;
		}
		if (showDuration > 0 && timeStamp - startShowTimeStamp >= (float)showDuration)
		{
			return true;
		}
		return false;
	}

	public void AddTimes()
	{
		curShowTimes++;
	}
}
