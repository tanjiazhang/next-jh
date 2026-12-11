using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class Tile
{
	public Grid _hexGrid;

	public Vector2Int tileSerialNum;

	public TileAStar aStar;

	public GameObject sphere;

	public GameObject gbTip;

	public bool walkable = true;

	public bool isJingMaiNode;

	public Vector3 tilePos = Vector3.zero;

	public Vector3 tileLocPos = Vector3.zero;

	public int nodeGroupId;

	public void ResetTileData()
	{
		walkable = true;
		nodeGroupId = 0;
	}

	public void ShowTip(bool mbShow)
	{
		gbTip.SetActivate(mbShow);
	}

	private Tile GetNeighbourInDir(int angle)
	{
		int x = tileSerialNum.x;
		int y = tileSerialNum.y;
		Vector2Int vector2Int = default(Vector2Int);
		switch (_hexGrid.cellLayout)
		{
		case GridLayout.CellLayout.Hexagon:
			switch (_hexGrid.cellSwizzle)
			{
			case GridLayout.CellSwizzle.XYZ:
				vector2Int = angle switch
				{
					60 => new Vector2Int(x, y + 1), 
					120 => new Vector2Int(x - 1, y + 1), 
					180 => new Vector2Int(x - 1, y), 
					240 => new Vector2Int(x - 1, y - 1), 
					300 => new Vector2Int(x, y - 1), 
					_ => new Vector2Int(x + 1, y), 
				};
				break;
			case GridLayout.CellSwizzle.YXZ:
				vector2Int = angle switch
				{
					90 => new Vector2Int(x + 1, y), 
					150 => (y % 2 == 1 || y % 2 == -1) ? new Vector2Int(x + 1, y - 1) : new Vector2Int(x, y - 1), 
					210 => (y % 2 == 1 || y % 2 == -1) ? new Vector2Int(x, y - 1) : new Vector2Int(x - 1, y - 1), 
					270 => new Vector2Int(x - 1, y), 
					330 => (y % 2 == 1 || y % 2 == -1) ? new Vector2Int(x, y + 1) : new Vector2Int(x - 1, y + 1), 
					_ => (y % 2 == 1 || y % 2 == -1) ? new Vector2Int(x + 1, y + 1) : new Vector2Int(x, y + 1), 
				};
				break;
			}
			break;
		case GridLayout.CellLayout.Rectangle:
			if (_hexGrid.cellSwizzle == GridLayout.CellSwizzle.XYZ)
			{
				switch (angle)
				{
				case 0:
					vector2Int = new Vector2Int(x + 1, y);
					break;
				case 90:
					vector2Int = new Vector2Int(x, y + 1);
					break;
				case 180:
					vector2Int = new Vector2Int(x - 1, y);
					break;
				case 270:
					vector2Int = new Vector2Int(x, y - 1);
					break;
				}
			}
			break;
		case GridLayout.CellLayout.Isometric:
			if (_hexGrid.cellSwizzle == GridLayout.CellSwizzle.XYZ)
			{
				switch (angle)
				{
				case 0:
					vector2Int = new Vector2Int(x + 1, y - 1);
					break;
				case 45:
					vector2Int = new Vector2Int(x + 1, y);
					break;
				case 90:
					vector2Int = new Vector2Int(x + 1, y + 1);
					break;
				case 135:
					vector2Int = new Vector2Int(x, y + 1);
					break;
				case 180:
					vector2Int = new Vector2Int(x - 1, y + 1);
					break;
				case 225:
					vector2Int = new Vector2Int(x - 1, y);
					break;
				case 270:
					vector2Int = new Vector2Int(x - 1, y - 1);
					break;
				case 315:
					vector2Int = new Vector2Int(x, y - 1);
					break;
				}
			}
			break;
		}
		return NormalGridMap.Instance.GetTileBySerialNum(vector2Int);
	}

	public void GetNeighbourInAllDirRange(int range, ref List<Tile> neighbourList)
	{
		neighbourList.Clear();
		int num = 0;
		int num2 = 0;
		switch (_hexGrid.cellLayout)
		{
		case GridLayout.CellLayout.Hexagon:
			switch (_hexGrid.cellSwizzle)
			{
			case GridLayout.CellSwizzle.YXZ:
				num = 30;
				num2 = 60;
				break;
			case GridLayout.CellSwizzle.XYZ:
				num = 0;
				num2 = 60;
				break;
			}
			break;
		case GridLayout.CellLayout.Rectangle:
			if (_hexGrid.cellSwizzle == GridLayout.CellSwizzle.XYZ)
			{
				num = 0;
				num2 = 90;
			}
			break;
		case GridLayout.CellLayout.Isometric:
			if (_hexGrid.cellSwizzle == GridLayout.CellSwizzle.XYZ)
			{
				num = 0;
				num2 = 45;
			}
			break;
		}
		for (int i = num; i < 360; i += num2)
		{
			for (int j = 0; j < range; j++)
			{
				Tile neighbourInDir = GetNeighbourInDir(i);
				if (neighbourInDir == null)
				{
					break;
				}
				neighbourList.Add(neighbourInDir);
			}
		}
	}
}
