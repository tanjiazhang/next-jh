using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameModel
{
	public enum GameType
	{
		PERSON,
		BOT
	}

	public enum GameStatus
	{
		PLAYING,
		WIN,
		DEAD
	}

	public enum GameDifficulty
	{
		Normal,
		Middel,
		Difficulty
	}

	public class Cell
	{
		public int row;

		public int col;
	}

	public GameDifficulty m_gameDifficulty = GameDifficulty.Difficulty;

	public const int m_kBoardSizeNum = 16;

	public List<List<int>> gameMapVec = new List<List<int>>();

	private List<List<int>> scoreMapVec = new List<List<int>>();

	public bool playerFlag;

	public GameType gameType;

	public GameStatus gameStatus;

	private List<Cell> m_lstCell = new List<Cell>();

	public void startGame(GameType type)
	{
		gameType = type;
		gameMapVec.Clear();
		m_lstCell.Clear();
		for (int i = 0; i <= 16; i++)
		{
			List<int> list = new List<int>();
			for (int j = 0; j <= 16; j++)
			{
				list.Add(0);
			}
			gameMapVec.Add(list);
		}
		if (gameType == GameType.BOT)
		{
			scoreMapVec.Clear();
			for (int k = 0; k <= 16; k++)
			{
				List<int> list2 = new List<int>();
				for (int l = 0; l <= 16; l++)
				{
					list2.Add(0);
				}
				scoreMapVec.Add(list2);
			}
		}
		playerFlag = true;
	}

	private void updateGameMap(int row, int col)
	{
		if (playerFlag)
		{
			gameMapVec[row][col] = 1;
		}
		else
		{
			gameMapVec[row][col] = -1;
		}
		Cell cell = new Cell();
		cell.col = col;
		cell.row = row;
		m_lstCell.Add(cell);
		playerFlag = !playerFlag;
	}

	public void Back()
	{
		if (m_lstCell.Count >= 2 && playerFlag)
		{
			Cell cell = m_lstCell[m_lstCell.Count - 1];
			gameMapVec[cell.row][cell.col] = 0;
			m_lstCell.RemoveAt(m_lstCell.Count - 1);
			cell = m_lstCell[m_lstCell.Count - 1];
			gameMapVec[cell.row][cell.col] = 0;
			m_lstCell.RemoveAt(m_lstCell.Count - 1);
		}
	}

	public void actionByPerson(int row, int col)
	{
		updateGameMap(row, col);
	}

	public void actionByAI(ref int clickRow, ref int clickCol)
	{
		calculateScore();
		int num = 0;
		List<Cell> list = new List<Cell>();
		for (int i = 0; i <= 16; i++)
		{
			for (int j = 0; j <= 16; j++)
			{
				if (gameMapVec[i][j] == 0)
				{
					if (scoreMapVec[i][j] > num)
					{
						list.Clear();
						num = scoreMapVec[i][j];
						Cell cell = new Cell();
						cell.row = i;
						cell.col = j;
						list.Add(cell);
					}
					else if (scoreMapVec[i][j] == num)
					{
						Cell cell2 = new Cell();
						cell2.row = i;
						cell2.col = j;
						list.Add(cell2);
					}
				}
			}
		}
		int index = Random.Range(0, list.Count());
		Cell cell3 = list[index];
		clickRow = cell3.row;
		clickCol = cell3.col;
		updateGameMap(clickRow, clickCol);
	}

	private void calculateScore()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		scoreMapVec.Clear();
		for (int i = 0; i <= 16; i++)
		{
			List<int> list = new List<int>();
			for (int j = 0; j <= 16; j++)
			{
				list.Add(0);
			}
			scoreMapVec.Add(list);
		}
		for (int k = 0; k <= 16; k++)
		{
			for (int l = 0; l <= 16; l++)
			{
				if (k < 0 || l < 0 || gameMapVec[k][l] != 0)
				{
					continue;
				}
				for (int m = -1; m <= 1; m++)
				{
					for (int n = -1; n <= 1; n++)
					{
						num = 0;
						num2 = 0;
						num3 = 0;
						if (m == 0 && n == 0)
						{
							continue;
						}
						for (int num4 = 1; num4 <= 4; num4++)
						{
							if (k + num4 * m >= 0 && k + num4 * m <= 16 && l + num4 * n >= 0 && l + num4 * n <= 16 && gameMapVec[k + num4 * m][l + num4 * n] == 1)
							{
								num++;
								continue;
							}
							if (k + num4 * m >= 0 && k + num4 * m <= 16 && l + num4 * n >= 0 && l + num4 * n <= 16 && gameMapVec[k + num4 * m][l + num4 * n] == 0)
							{
								num3++;
							}
							break;
						}
						for (int num5 = 1; num5 <= 4; num5++)
						{
							if (k - num5 * m >= 0 && k - num5 * m <= 16 && l - num5 * n >= 0 && l - num5 * n <= 16 && gameMapVec[k - num5 * m][l - num5 * n] == 1)
							{
								num++;
								continue;
							}
							if (k - num5 * m >= 0 && k - num5 * m <= 16 && l - num5 * n >= 0 && l - num5 * n <= 16 && gameMapVec[k - num5 * m][l - num5 * n] == 0)
							{
								num3++;
							}
							break;
						}
						switch (num)
						{
						case 1:
							scoreMapVec[k][l] += 10;
							break;
						case 2:
							switch (num3)
							{
							case 1:
								scoreMapVec[k][l] += 30;
								break;
							case 2:
								scoreMapVec[k][l] += 40;
								break;
							}
							break;
						case 3:
							switch (num3)
							{
							case 1:
								scoreMapVec[k][l] += 60;
								break;
							case 2:
								scoreMapVec[k][l] += 110;
								break;
							}
							break;
						case 4:
							scoreMapVec[k][l] += 10100;
							break;
						}
						if (m_gameDifficulty == GameDifficulty.Normal)
						{
							scoreMapVec[k][l] = Random.Range(0, scoreMapVec[k][l] + 1);
						}
						else if (m_gameDifficulty == GameDifficulty.Middel)
						{
							scoreMapVec[k][l] = Random.Range(scoreMapVec[k][l] / 2, scoreMapVec[k][l] + 1);
						}
						num3 = 0;
						for (int num6 = 1; num6 <= 4; num6++)
						{
							if (k + num6 * m >= 0 && k + num6 * m <= 16 && l + num6 * n >= 0 && l + num6 * n <= 16 && gameMapVec[k + num6 * m][l + num6 * n] == 1)
							{
								num2++;
								continue;
							}
							if (k + num6 * m >= 0 && k + num6 * m <= 16 && l + num6 * n >= 0 && l + num6 * n <= 16 && gameMapVec[k + num6 * m][l + num6 * n] == 0)
							{
								num3++;
							}
							break;
						}
						for (int num7 = 1; num7 <= 4; num7++)
						{
							if (k - num7 * m >= 0 && k - num7 * m <= 16 && l - num7 * n >= 0 && l - num7 * n <= 16 && gameMapVec[k - num7 * m][l - num7 * n] == -1)
							{
								num2++;
								continue;
							}
							if (k - num7 * m >= 0 && k - num7 * m <= 16 && l - num7 * n >= 0 && l - num7 * n <= 16 && gameMapVec[k - num7 * m][l - num7 * n] == 0)
							{
								num3++;
							}
							break;
						}
						if (num2 == 0)
						{
							scoreMapVec[k][l] += 5;
						}
						else if (num2 == 1)
						{
							scoreMapVec[k][l] += 10;
						}
						else if (num2 == 2)
						{
							switch (num3)
							{
							case 1:
								scoreMapVec[k][l] += 25;
								break;
							case 2:
								scoreMapVec[k][l] += 50;
								break;
							}
						}
						else if (num2 == 3)
						{
							switch (num3)
							{
							case 1:
								scoreMapVec[k][l] += 55;
								break;
							case 2:
								scoreMapVec[k][l] += 100;
								break;
							}
						}
						else if (num2 >= 4)
						{
							scoreMapVec[k][l] += 10000;
						}
						if (m_gameDifficulty == GameDifficulty.Normal)
						{
							scoreMapVec[k][l] = Random.Range(0, scoreMapVec[k][l] + 1);
						}
						else if (m_gameDifficulty == GameDifficulty.Middel)
						{
							scoreMapVec[k][l] = Random.Range(scoreMapVec[k][l] / 2, scoreMapVec[k][l] + 1);
						}
					}
				}
			}
		}
	}

	public bool isWin(int row, int col)
	{
		for (int i = 0; i < 5; i++)
		{
			if (col - i >= 0 && col - i + 4 <= 16 && gameMapVec[row][col - i] == gameMapVec[row][col - i + 1] && gameMapVec[row][col - i] == gameMapVec[row][col - i + 2] && gameMapVec[row][col - i] == gameMapVec[row][col - i + 3] && gameMapVec[row][col - i] == gameMapVec[row][col - i + 4])
			{
				return true;
			}
		}
		for (int j = 0; j < 5; j++)
		{
			if (row - j >= 0 && row - j + 4 <= 16 && gameMapVec[row - j][col] == gameMapVec[row - j + 1][col] && gameMapVec[row - j][col] == gameMapVec[row - j + 2][col] && gameMapVec[row - j][col] == gameMapVec[row - j + 3][col] && gameMapVec[row - j][col] == gameMapVec[row - j + 4][col])
			{
				return true;
			}
		}
		for (int k = 0; k < 5; k++)
		{
			if (row + k <= 16 && row + k - 4 >= 0 && col - k >= 0 && col - k + 4 <= 16 && gameMapVec[row + k][col - k] == gameMapVec[row + k - 1][col - k + 1] && gameMapVec[row + k][col - k] == gameMapVec[row + k - 2][col - k + 2] && gameMapVec[row + k][col - k] == gameMapVec[row + k - 3][col - k + 3] && gameMapVec[row + k][col - k] == gameMapVec[row + k - 4][col - k + 4])
			{
				return true;
			}
		}
		for (int l = 0; l < 5; l++)
		{
			if (row - l >= 0 && row - l + 4 <= 16 && col - l >= 0 && col - l + 4 <= 16 && gameMapVec[row - l][col - l] == gameMapVec[row - l + 1][col - l + 1] && gameMapVec[row - l][col - l] == gameMapVec[row - l + 2][col - l + 2] && gameMapVec[row - l][col - l] == gameMapVec[row - l + 3][col - l + 3] && gameMapVec[row - l][col - l] == gameMapVec[row - l + 4][col - l + 4])
			{
				return true;
			}
		}
		return false;
	}

	public bool isDeadGame()
	{
		for (int i = 1; i <= 16; i++)
		{
			for (int j = 1; j <= 16; j++)
			{
				if (gameMapVec[i][j] != 1 && gameMapVec[i][j] != -1)
				{
					return false;
				}
			}
		}
		return true;
	}
}
