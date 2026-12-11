using System.Collections.Generic;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class SpawnPonitGrid : Singleton<SpawnPonitGrid>
{
	private Dictionary<int, List<SpawnPointChild>> m_EntityDirList = new Dictionary<int, List<SpawnPointChild>>();

	private int m_FramingCount;

	private int m_CalFramingCount;

	private static int[] FrameIndex = new int[9] { 0, 1, -1, 100, 101, 99, -100, -99, -101 };

	public void Clear()
	{
		m_EntityDirList.Clear();
	}

	public int GetBlockIndex(SpawnPointChild spawnPointChild)
	{
		return Tools.GetBlockIndexByPos(new Vector3(spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.x, spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.y, spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.z));
	}

	public void AddSpawnPointChild(SpawnPointChild spawnPointChild)
	{
		int blockIndex = GetBlockIndex(spawnPointChild);
		if (!m_EntityDirList.ContainsKey(blockIndex))
		{
			m_EntityDirList[blockIndex] = new List<SpawnPointChild>();
		}
		m_EntityDirList[blockIndex].Add(spawnPointChild);
	}

	public void RemoveSpawnPointChild(SpawnPointChild spawnPointChild)
	{
		int blockIndex = GetBlockIndex(spawnPointChild);
		if (m_EntityDirList.ContainsKey(blockIndex))
		{
			m_EntityDirList[blockIndex].Remove(spawnPointChild);
		}
	}

	public void ManagedUpdate()
	{
		if (WorldManager.Instance == null || WorldManager.Instance.m_bLoadingScene || GameSaving.Instance.IsLoadingData || PlayerController.Instance == null)
		{
			return;
		}
		m_CalFramingCount = 0;
		m_FramingCount = (m_FramingCount + 1) % 9;
		int key = Tools.GetBlockIndexByPos(WorldManager.Instance.m_PlayerTransform.position) + FrameIndex[m_FramingCount];
		m_EntityDirList.TryGetValue(key, out var value);
		if (value == null)
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value[num].guid == 0 && AppGame.Instance.GetRealGamePassTime() > value[num].refreshTime && !value[num].CreateUnitEntity())
			{
				value[num].m_SpawnPointEntity_NOS.RemoveSpawnPointChild(value[num]);
			}
		}
	}
}
