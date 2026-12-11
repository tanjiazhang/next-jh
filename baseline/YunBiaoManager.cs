using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using SweetPotato.YunBiao;

public class YunBiaoManager : Singleton<YunBiaoManager>
{
	public static Dictionary<long, BiaoTeamManager> templateDict = new Dictionary<long, BiaoTeamManager>();

	public long interactNpc;

	private float updateInterval = 0.25f;

	private double nextUpdateTime;

	public void ManagedUpdate()
	{
		if ((double)AppGame.Instance.GetRealGamePassTime() < nextUpdateTime)
		{
			return;
		}
		foreach (KeyValuePair<long, BiaoTeamManager> item in templateDict)
		{
			item.Value.ManagedUpdate();
		}
		nextUpdateTime = AppGame.Instance.GetRealGamePassTime() + updateInterval;
	}

	public void CreateBiaoTeam(long guid, int teamType)
	{
		if (!templateDict.ContainsKey(guid))
		{
			templateDict[guid] = new BiaoTeamManager(guid);
		}
		templateDict[guid].CreateTeam(teamType);
	}

	public void ClearBiaoTeam(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			value.ClearTeam();
		}
	}

	public bool IsBiaoTeamDuiZhi(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.IsDuiZhi;
		}
		return false;
	}

	public int GetPlayerBiaoTeam(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.PlayerTeam;
		}
		return 0;
	}

	public bool IsBiaoTeamBattle(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.IsBattle;
		}
		return false;
	}

	public bool IsBiaoTeamBattleOver(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.IsBattleOver;
		}
		return false;
	}

	public bool IsBiaoTeamAlive(long guid, int teamType)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.IsTeamAlive(teamType);
		}
		return false;
	}

	public void OnInteractWithBiaoTeam(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			interactNpc = guid;
			value.OnPlayerInteract();
		}
	}

	public bool IsPlayerInteractWithBiaoTeam(long guid)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			return value.IsPlayerInteract;
		}
		return false;
	}

	public void PlayerInteract(long guid, int teamType)
	{
		if (templateDict.TryGetValue(guid, out var value))
		{
			value.PlayerInteract(teamType);
		}
	}

	public void OnNpcDead(long groupId, long teamId, long npcId)
	{
		if (templateDict.TryGetValue(groupId, out var value))
		{
			value.OnNpcDead(teamId);
		}
		else if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			npcEntity.biaoGroupId = 0L;
			WorldManager.Instance.RemoveEntity(npcId);
		}
	}

	public void Clear()
	{
		templateDict.Clear();
		nextUpdateTime = 0.0;
		interactNpc = 0L;
	}
}
