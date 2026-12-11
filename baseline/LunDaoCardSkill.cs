using System.Collections.Generic;

public class LunDaoCardSkill
{
	public static Dictionary<int, CardSkillInfo> cardSkillInfo = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardSkillInfo_zhudong = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardSkillInfo_beidong = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardBuffInfo = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardNomalBuffInfo = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardConduceBuffInfo = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, CardSkillInfo> cardDeBuffInfo = new Dictionary<int, CardSkillInfo>();

	public static Dictionary<int, Dictionary<int, List<CardSkillInfo>>> cardGroupInfo = new Dictionary<int, Dictionary<int, List<CardSkillInfo>>>();

	public static void Clear()
	{
		cardSkillInfo.Clear();
		cardSkillInfo_zhudong.Clear();
		cardSkillInfo_beidong.Clear();
		cardBuffInfo.Clear();
	}
}
