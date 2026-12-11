using System;

namespace SweetPotato;

[Serializable]
public class ChuanWenSlotData
{
	public int chuanwenPropId;

	public int zdResult;

	public int showTime;

	public float x;

	public float y;

	public float z;

	public long zcNpcId;

	public long getZCNpcId;

	public long zcItemId;

	public long mbItemId;

	public long mbNpcId;

	public string mbNpcName;

	public long mbAcNpcId;

	public string mbAcNpcName;

	public long mbBcNpcId;

	public string mbBcNpcName;

	public long mbBdqNpcId;

	public string mbBdqNpcName;

	public int itemQuality;

	public int targetMenPaiId;

	public int createDay;

	public int createMonth;

	public int createYear;

	public bool runBeginScript;
}
