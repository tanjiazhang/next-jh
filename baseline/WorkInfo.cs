using System;
using UnityEngine;

[Serializable]
public class WorkInfo
{
	public long npcId;

	public int job;

	public double workedTime;

	public WorkInfo()
	{
	}

	public WorkInfo(long npcId, int job)
	{
		this.npcId = npcId;
		this.job = job;
		Reset();
	}

	public void Reset()
	{
		workedTime = 0.0;
	}

	public void UpdateTime()
	{
		workedTime += Time.unscaledDeltaTime;
	}
}
