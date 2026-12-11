public class ExperienceElementData
{
	public double time;

	public EXPERIENCE_TYPE experienceType;

	public long param0;

	public int param1;

	public int day;

	public string paraStr;

	public int count;

	public ExperienceElementData()
	{
	}

	public ExperienceElementData(double t, EXPERIENCE_TYPE eType, long p0, int p1, int d, string str)
	{
		time = t;
		experienceType = eType;
		day = d;
		param0 = p0;
		param1 = p1;
		paraStr = str;
	}
}
