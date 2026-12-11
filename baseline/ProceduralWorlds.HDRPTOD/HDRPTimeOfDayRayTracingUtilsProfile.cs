using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayRayTracingUtilsProfile : ScriptableObject
{
	public RayTracingOptimizationData m_optimizationData = new RayTracingOptimizationData(defaults: true);

	public List<GameObject> m_selectedGameObjects = new List<GameObject>();

	public bool Process(GameObject prefabObject, RayTracingOptimizationData rtxData)
	{
		if (prefabObject != null)
		{
			MeshRenderer[] componentsInChildren = prefabObject.GetComponentsInChildren<MeshRenderer>();
			if (componentsInChildren.Length != 0)
			{
				HDRPTimeOfDayRayTracingUtils.OptimizeMeshesForRayTracing(rtxData, componentsInChildren);
				return true;
			}
		}
		return false;
	}

	public void AddGameObject(GameObject prefabObject)
	{
		if (!m_selectedGameObjects.Contains(prefabObject))
		{
			m_selectedGameObjects.Add(prefabObject);
		}
	}

	public void RemoveGameObject(GameObject prefabObject)
	{
		if (m_selectedGameObjects.Contains(prefabObject))
		{
			m_selectedGameObjects.Remove(prefabObject);
		}
	}

	public void Clear()
	{
		m_selectedGameObjects.Clear();
	}
}
