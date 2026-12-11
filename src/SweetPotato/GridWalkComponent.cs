using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class GridWalkComponent : MonoBehaviour
{
	public List<Tile> movePathTileList = new List<Tile>();

	public List<Tile> walkableTileList = new List<Tile>();

	public void Clear()
	{
		movePathTileList.Clear();
		walkableTileList.Clear();
	}

	private void ClearMovePathTileList()
	{
		movePathTileList.Clear();
	}

	public List<Tile> GetMovePathTileList(Tile srcTile, Tile targetTile, int moveRange)
	{
		ClearMovePathTileList();
		if (srcTile != null)
		{
		}
		return movePathTileList;
	}

	public void ClearWalkableTileList()
	{
		walkableTileList.Clear();
	}

	public List<Tile> GetWalkableTileList(Tile srcTile, int moveRange)
	{
		ClearWalkableTileList();
		return walkableTileList;
	}

	public void ShowWalkableTileList(Tile srcTile, int moveRange)
	{
		if (srcTile != null)
		{
			GetWalkableTileList(srcTile, moveRange);
		}
	}

	public Tile GetRandomWalkableTile(long guid)
	{
		return null;
	}

	private bool IsWalkableOnlyForTileWithUnit(long guid)
	{
		return true;
	}
}
