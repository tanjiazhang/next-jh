using System.Collections.Generic;

public class GamePushBox
{
	public enum GameStatus
	{
		PLAYING,
		WIN,
		DEAD
	}

	public enum MoveType
	{
		MT_UP,
		MT_DOWN,
		MT_LEFT,
		MT_RIGHT
	}

	public class Cell
	{
		public int row;

		public int col;

		public int num;

		public Cell(int _row, int _col, int _num)
		{
			row = _row;
			col = _col;
			num = _num;
		}
	}

	public enum CellType
	{
		CT_BG,
		CT_WALL,
		CT_ROAD,
		CT_BOX,
		CT_ROLE,
		CT_TARGET,
		CT_BOX_TARGET
	}

	public const int m_kBoardSizeNum = 8;

	public int[,] map = new int[8, 8];

	public int[,] map0 = new int[8, 8];

	public List<List<Cell>> mapRecord = new List<List<Cell>>();

	private int x;

	private int y;

	public GameStatus gameStatus;

	public void startGame(int level)
	{
		switch (level)
		{
		case 1:
			map = new int[8, 8]
			{
				{ 0, 1, 1, 1, 1, 1, 1, 0 },
				{ 1, 1, 2, 2, 2, 2, 1, 1 },
				{ 1, 2, 5, 5, 2, 2, 2, 1 },
				{ 1, 2, 1, 2, 3, 3, 3, 1 },
				{ 1, 2, 2, 2, 1, 4, 5, 1 },
				{ 1, 1, 1, 1, 1, 1, 1, 1 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 }
			};
			map0 = new int[8, 8]
			{
				{ 0, 1, 1, 1, 1, 1, 1, 0 },
				{ 1, 1, 2, 2, 2, 2, 1, 1 },
				{ 1, 2, 5, 5, 2, 2, 2, 1 },
				{ 1, 2, 1, 2, 2, 2, 2, 1 },
				{ 1, 2, 2, 2, 1, 2, 5, 1 },
				{ 1, 1, 1, 1, 1, 1, 1, 1 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 }
			};
			break;
		case 2:
			map = new int[8, 8]
			{
				{ 0, 1, 1, 1, 1, 1, 1, 0 },
				{ 0, 1, 2, 2, 5, 2, 1, 0 },
				{ 0, 1, 2, 1, 5, 2, 1, 1 },
				{ 0, 1, 2, 2, 5, 2, 2, 1 },
				{ 0, 1, 2, 3, 3, 3, 2, 1 },
				{ 0, 1, 2, 2, 1, 2, 4, 1 },
				{ 0, 1, 1, 1, 1, 1, 1, 1 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 }
			};
			map0 = new int[8, 8]
			{
				{ 0, 1, 1, 1, 1, 1, 1, 0 },
				{ 0, 1, 2, 2, 5, 2, 1, 0 },
				{ 0, 1, 2, 1, 5, 2, 1, 1 },
				{ 0, 1, 2, 2, 5, 2, 2, 1 },
				{ 0, 1, 2, 2, 2, 2, 2, 1 },
				{ 0, 1, 2, 2, 1, 2, 2, 1 },
				{ 0, 1, 1, 1, 1, 1, 1, 1 },
				{ 0, 0, 0, 0, 0, 0, 0, 0 }
			};
			break;
		}
		mapRecord.Clear();
		Record();
	}

	private void Record()
	{
		List<Cell> list = new List<Cell>();
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Cell cell = null;
				switch ((CellType)map[i, j])
				{
				case CellType.CT_ROAD:
				case CellType.CT_BOX:
				case CellType.CT_TARGET:
				case CellType.CT_BOX_TARGET:
					cell = new Cell(i, j, map[i, j]);
					list.Add(cell);
					break;
				case CellType.CT_ROLE:
					y = i;
					x = j;
					cell = new Cell(i, j, map[i, j]);
					list.Add(cell);
					break;
				}
			}
		}
		mapRecord.Add(list);
	}

	public bool Back()
	{
		if (mapRecord.Count < 2)
		{
			return false;
		}
		mapRecord.RemoveAt(mapRecord.Count - 1);
		foreach (Cell item in CurRecord())
		{
			map[item.row, item.col] = item.num;
			if (item.num == 4)
			{
				y = item.row;
				x = item.col;
			}
		}
		return true;
	}

	public List<Cell> CurRecord()
	{
		return mapRecord[mapRecord.Count - 1];
	}

	public List<Cell> LastRecord()
	{
		if (mapRecord.Count < 2)
		{
			return new List<Cell>();
		}
		return mapRecord[mapRecord.Count - 2];
	}

	public bool Move(MoveType moveType)
	{
		int num = 0;
		int num2 = 0;
		switch (moveType)
		{
		case MoveType.MT_UP:
			num = -1;
			break;
		case MoveType.MT_DOWN:
			num = 1;
			break;
		case MoveType.MT_LEFT:
			num2 = -1;
			break;
		case MoveType.MT_RIGHT:
			num2 = 1;
			break;
		}
		switch (moveType)
		{
		case MoveType.MT_UP:
		case MoveType.MT_DOWN:
			switch ((CellType)map[y + num, x])
			{
			case CellType.CT_ROAD:
			case CellType.CT_TARGET:
				map[y + num, x] = 4;
				map[y, x] = map0[y, x];
				y += num;
				break;
			case CellType.CT_WALL:
				return false;
			case CellType.CT_BOX:
			case CellType.CT_BOX_TARGET:
				switch ((CellType)map[y + num * 2, x])
				{
				case CellType.CT_WALL:
				case CellType.CT_BOX:
				case CellType.CT_BOX_TARGET:
					return false;
				case CellType.CT_ROAD:
					map[y + num * 2, x] = 3;
					map[y + num, x] = 4;
					map[y, x] = map0[y, x];
					y += num;
					break;
				case CellType.CT_TARGET:
					map[y + num * 2, x] = 6;
					map[y + num, x] = 4;
					map[y, x] = map0[y, x];
					y += num;
					break;
				}
				break;
			}
			break;
		case MoveType.MT_LEFT:
		case MoveType.MT_RIGHT:
			switch ((CellType)map[y, x + num2])
			{
			case CellType.CT_ROAD:
			case CellType.CT_TARGET:
				map[y, x + num2] = 4;
				map[y, x] = map0[y, x];
				x += num2;
				break;
			case CellType.CT_WALL:
				return false;
			case CellType.CT_BOX:
			case CellType.CT_BOX_TARGET:
				switch ((CellType)map[y, x + num2 * 2])
				{
				case CellType.CT_WALL:
				case CellType.CT_BOX:
				case CellType.CT_BOX_TARGET:
					return false;
				case CellType.CT_ROAD:
					map[y, x + num2 * 2] = 3;
					map[y, x + num2] = 4;
					map[y, x] = map0[y, x];
					x += num2;
					break;
				case CellType.CT_TARGET:
					map[y, x + num2 * 2] = 6;
					map[y, x + num2] = 4;
					map[y, x] = map0[y, x];
					x += num2;
					break;
				}
				break;
			}
			break;
		}
		Record();
		return true;
	}
}
