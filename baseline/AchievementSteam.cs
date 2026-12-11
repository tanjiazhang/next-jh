using Steamworks;

public class AchievementSteam
{
	public static void ClearAllAchi()
	{
		if (SteamManager.Initialized)
		{
			uint numAchievements = SteamUserStats.GetNumAchievements();
			for (uint num = 0u; num < numAchievements; num++)
			{
				SteamUserStats.ClearAchievement(SteamUserStats.GetAchievementName(num));
			}
		}
	}

	public static void SetAchiByName(string name)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetAchievement(name, out var pbAchieved);
			if (!pbAchieved)
			{
				SteamUserStats.SetAchievement(name);
				SteamUserStats.StoreStats();
			}
		}
	}
}
