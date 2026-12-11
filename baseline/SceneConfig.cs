using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SceneConfig<T>
{
	public SCENE_TYPE m_SceneType;

	public int m_BlockSize;

	public float m_fTolerence;

	public string m_Prefix = "";

	public Vector2Int m_nCurrentIndex = new Vector2Int(-10000, -10000);

	public Dictionary<Vector2Int, T> m_SceneInfoList = new Dictionary<Vector2Int, T>();

	public List<T> indexList = new List<T>();

	public SceneConfig(SCENE_TYPE sType, int sSize, string prefix, float tolerence)
	{
		m_SceneType = sType;
		m_BlockSize = sSize;
		m_Prefix = prefix;
		m_fTolerence = tolerence;
	}

	public void ReCalcScene()
	{
		m_nCurrentIndex = new Vector2Int(-10000, -10000);
	}

	public void GetAroundBlock(int x, int z, int level, ref List<T> needLoads, ref List<T> newRemoves, bool centerEmpty = false)
	{
		needLoads = new List<T>();
		Vector2Int key = default(Vector2Int);
		for (int i = -level; i <= level; i++)
		{
			for (int j = -level; j <= level; j++)
			{
				key.x = x + i;
				key.y = z + j;
				if (m_SceneInfoList.TryGetValue(key, out var value))
				{
					needLoads.Add(value);
				}
			}
		}
		List<T> list = needLoads.Except(indexList).ToList();
		newRemoves = indexList.Except(needLoads).ToList();
		indexList = needLoads;
		needLoads = list;
		m_nCurrentIndex.x = x;
		m_nCurrentIndex.y = z;
	}

	public void GetAroundBlockExtend(int x, int z, int level, int extent, ref List<T> needLoads, ref List<T> newRemoves)
	{
		needLoads = new List<T>();
		Vector2Int key = default(Vector2Int);
		int num = level + extent;
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				if (Math.Abs(i) > extent || Math.Abs(j) > extent)
				{
					key.x = x + i;
					key.y = z + j;
					if (m_SceneInfoList.TryGetValue(key, out var value))
					{
						needLoads.Add(value);
					}
				}
			}
		}
		List<T> list = needLoads.Except(indexList).ToList();
		newRemoves = indexList.Except(needLoads).ToList();
		indexList = needLoads;
		needLoads = list;
		m_nCurrentIndex.x = x;
		m_nCurrentIndex.y = z;
	}
}
