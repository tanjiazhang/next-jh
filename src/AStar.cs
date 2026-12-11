using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class AStar : MonoBehaviour
{
	private static List<Tile> closeList = new List<Tile>();

	private static List<Tile> openList = new List<Tile>();

	public static List<Tile> SearchWalkableTile(Tile _srcTile, Tile _targetTile, bool _walkableOnly = true)
	{
		closeList.Clear();
		openList.Clear();
		Tile tile = AStarCalculate(_srcTile, _targetTile, ref closeList, ref openList, _walkableOnly);
		if (tile == null)
		{
			float num = 1f;
			float num2 = float.PositiveInfinity;
			for (int i = 0; i < closeList.Count; i++)
			{
				float num3 = Vector3.Distance(_targetTile.tilePos, closeList[i].tilePos);
				if (num3 < num2)
				{
					num2 = num3;
					tile = closeList[i];
					if (num3 < num * 1f)
					{
						break;
					}
				}
			}
		}
		List<Tile> list = new List<Tile>();
		if (tile != null && _targetTile.aStar.GetNeighbourList(_walkableOnly).Contains(tile))
		{
			while (tile != null)
			{
				list.Add(tile);
				if (tile == _srcTile || tile == tile.aStar.parent)
				{
					break;
				}
				tile = tile.aStar.parent;
			}
		}
		list = InvertTileArray(list);
		ResetGraph(_targetTile, openList, closeList);
		return list;
	}

	public static int GetDistance(Tile _srcTile, Tile _targetTile, bool _walkableOnly = false)
	{
		List<Tile> _closeList = new List<Tile>();
		List<Tile> _openList = new List<Tile>();
		Tile tile = AStarCalculate(_srcTile, _targetTile, ref _closeList, ref _openList, _walkableOnly);
		int num = 0;
		while (tile != null)
		{
			num++;
			tile = tile.aStar.parent;
		}
		ResetGraph(_targetTile, _openList, _closeList);
		return num - 1;
	}

	private static Tile AStarCalculate(Tile _srcTile, Tile _targetTile, ref List<Tile> _closeList, ref List<Tile> _openList, bool _walkableOnly = false)
	{
		Tile tile = _srcTile;
		if (_srcTile == null)
		{
			DebugManager.ExDebugLog("src tile is null!!!");
		}
		float num = float.PositiveInfinity;
		int num2 = 0;
		int num3 = 0;
		while (tile != _targetTile)
		{
			_closeList.Add(tile);
			tile.aStar.listState = TileAStar._AStarListState.Close;
			tile.aStar.ProcessWalkableNeighbour(_targetTile, _walkableOnly);
			foreach (Tile neighbour in tile.aStar.GetNeighbourList(_walkableOnly))
			{
				if ((!_walkableOnly || !(neighbour.sphere != null) || neighbour == _targetTile) && neighbour.aStar.listState == TileAStar._AStarListState.Unassigned)
				{
					neighbour.aStar.listState = TileAStar._AStarListState.Open;
					_openList.Add(neighbour);
				}
			}
			tile = null;
			num = float.PositiveInfinity;
			num2 = 0;
			for (num3 = 0; num3 < _openList.Count; num3++)
			{
				if (_openList[num3].aStar.scoreF < num)
				{
					num = _openList[num3].aStar.scoreF;
					tile = _openList[num3];
					num2 = num3;
				}
			}
			if (tile == null)
			{
				break;
			}
			_openList.RemoveAt(num2);
		}
		return tile;
	}

	private static List<Vector3> InvertArray(List<Vector3> p)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < p.Count; i++)
		{
			list.Add(p[p.Count - (i + 1)]);
		}
		return list;
	}

	private static List<Tile> InvertTileArray(List<Tile> p)
	{
		int num = 0;
		int num2 = p.Count - 1;
		while (num < num2)
		{
			Tile value = p[num];
			p[num] = p[num2];
			p[num2] = value;
			num++;
			num2--;
		}
		return p;
	}

	private static void ResetGraph(Tile hTile, List<Tile> oList, List<Tile> cList)
	{
		hTile.aStar.listState = TileAStar._AStarListState.Unassigned;
		hTile.aStar.parent = null;
		foreach (Tile o in oList)
		{
			o.aStar.listState = TileAStar._AStarListState.Unassigned;
			o.aStar.parent = null;
		}
		foreach (Tile c in cList)
		{
			c.aStar.listState = TileAStar._AStarListState.Unassigned;
			c.aStar.parent = null;
		}
	}
}
