using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class TileAStar
{
	public enum _AStarListState
	{
		Unassigned,
		Open,
		Close
	}

	public Tile tile;

	public List<Tile> neighbourList = new List<Tile>();

	public _AStarListState listState;

	public Tile parent;

	public float scoreG;

	public float scoreH;

	public float scoreF;

	public float tempScoreG;

	public int rangeRequired;

	private static List<Tile> newList = new List<Tile>();

	public TileAStar(Tile t)
	{
		tile = t;
	}

	public List<Tile> GetNeighbourList(bool walkableOnly = true)
	{
		newList.Clear();
		if (walkableOnly)
		{
			for (int i = 0; i < neighbourList.Count; i++)
			{
				if (neighbourList[i].walkable && neighbourList[i].sphere == null)
				{
					newList.Add(neighbourList[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < neighbourList.Count; j++)
			{
				newList.Add(neighbourList[j]);
			}
		}
		return newList;
	}

	public void ProcessWalkableNeighbour(Tile targetTile, bool walkableOnly = true)
	{
		for (int i = 0; i < neighbourList.Count; i++)
		{
			TileAStar aStar = neighbourList[i].aStar;
			bool flag = false;
			if (aStar.tile == targetTile)
			{
				flag = true;
			}
			if (!flag && aStar.tile.walkable)
			{
				if (walkableOnly)
				{
					if (aStar.tile.sphere == null)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				continue;
			}
			if (aStar.listState == _AStarListState.Unassigned)
			{
				aStar.scoreG = scoreG + 1f;
				aStar.scoreH = Vector3.Distance(aStar.tile.tilePos, targetTile.tilePos);
				aStar.UpdateScoreF();
				aStar.parent = tile;
			}
			else if (aStar.listState == _AStarListState.Open)
			{
				tempScoreG = scoreG + 1f;
				if (aStar.scoreG > tempScoreG)
				{
					aStar.parent = tile;
					aStar.scoreG = tempScoreG;
					aStar.UpdateScoreF();
				}
			}
		}
	}

	public void UpdateScoreF()
	{
		scoreF = scoreG + scoreH;
	}
}
