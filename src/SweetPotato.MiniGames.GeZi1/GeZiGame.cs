using System.Collections.Generic;

namespace SweetPotato.MiniGames.GeZi1;

public class GeZiGame
{
	public static GeZiGame Instance;

	public GeZiCell[,] GeZiCells;

	public GeZiCellSaveData geZiCellSaveData;

	public bool m_LastGameSuccess;

	public void InitGame(GeZiViewItem[,] geZiViewItems, int gameDataIndex)
	{
		Instance = this;
		geZiCellSaveData = ResourceManager.Instance.GetPrefabMix<GeZiCellSaveData>("MiniGame/GeZiCell/" + gameDataIndex + "/GeZiCellDatas.asset");
		if (geZiCellSaveData == null && Debuger.EnableLog)
		{
			Debuger.LogError("MiniGame/GeZiCell/" + gameDataIndex + "/GeZiCellDatas 数据为空");
		}
		GeZiCells = new GeZiCell[8, 8];
		int num = 0;
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				GeZiCell geZiCell = geZiCellSaveData.Datas[num++];
				GeZiCells[i, j] = geZiCell;
				GeZiCells[i, j].gameObject = geZiViewItems[i, j].gameObject;
				geZiViewItems[i, j].m_GeZiCell = GeZiCells[i, j];
			}
		}
	}

	public List<GeZiCell[]> FindAllAdjacentGeZiCells(GeZiType targetType)
	{
		List<GeZiCell[]> list = new List<GeZiCell[]>();
		bool[,] array = new bool[GeZiCells.GetLength(0), GeZiCells.GetLength(1)];
		for (int i = 0; i < GeZiCells.GetLength(0); i++)
		{
			for (int j = 0; j < GeZiCells.GetLength(1); j++)
			{
				if (!array[i, j] && GeZiCells[i, j].type == targetType)
				{
					List<GeZiCell> list2 = new List<GeZiCell>();
					FloodFill(i, j, targetType, array, list2);
					if (list2.Count > 0)
					{
						list.Add(list2.ToArray());
					}
				}
			}
		}
		return list;
	}

	private void FloodFill(int x, int y, GeZiType targetType, bool[,] visited, List<GeZiCell> adjacentCells)
	{
		if (x >= 0 && x < GeZiCells.GetLength(0) && y >= 0 && y < GeZiCells.GetLength(1) && !visited[x, y] && GeZiCells[x, y].type == targetType)
		{
			visited[x, y] = true;
			adjacentCells.Add(GeZiCells[x, y]);
			FloodFill(x - 1, y, targetType, visited, adjacentCells);
			FloodFill(x + 1, y, targetType, visited, adjacentCells);
			FloodFill(x, y - 1, targetType, visited, adjacentCells);
			FloodFill(x, y + 1, targetType, visited, adjacentCells);
		}
	}

	public void MoveGeZiCells(int x, int y, GeZiType type)
	{
		List<GeZiCell> list = new List<GeZiCell>();
		for (int i = 0; i < GeZiCells.GetLength(0); i++)
		{
			list.Add(GeZiCells[i, x]);
		}
		switch (type)
		{
		case GeZiType.上:
		{
			GeZiCell item4 = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			list.Insert(0, item4);
			break;
		}
		case GeZiType.下:
		{
			GeZiCell item3 = list[0];
			list.RemoveAt(0);
			list.Add(item3);
			break;
		}
		case GeZiType.左:
		{
			GeZiCell item2 = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			list.Insert(0, item2);
			break;
		}
		case GeZiType.右:
		{
			GeZiCell item = list[0];
			list.RemoveAt(0);
			list.Add(item);
			break;
		}
		}
		for (int j = 0; j < GeZiCells.GetLength(0); j++)
		{
			GeZiCells[j, x] = list[j];
		}
	}
}
