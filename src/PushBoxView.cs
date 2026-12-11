using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class PushBoxView : Form
{
	public GameObject gbWall;

	public GameObject gbRoad;

	public GameObject gbBox;

	public GameObject gbRole;

	public GameObject gbTarget;

	public GameObject gbBoxTarget;

	public GameObject gbParent;

	public static GamePushBox m_game;

	private List<GameObject> m_lstgb = new List<GameObject>();

	protected override void Awake()
	{
		base.Awake();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_PUSH_BOX;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void StartGame(int level)
	{
		m_game = new GamePushBox();
		m_game.gameStatus = GamePushBox.GameStatus.PLAYING;
		m_game.startGame(level);
		paint();
	}

	private void paint()
	{
		for (int i = 0; i < m_lstgb.Count; i++)
		{
			Object.Destroy(m_lstgb[i]);
		}
		m_lstgb.Clear();
		int num = 0;
		for (int j = 0; j < 8; j++)
		{
			for (int k = 0; k < 8; k++)
			{
				GameObject gameObject = null;
				switch ((GamePushBox.CellType)m_game.map[j, k])
				{
				case GamePushBox.CellType.CT_WALL:
					gameObject = Object.Instantiate(gbWall, gbParent.transform);
					break;
				case GamePushBox.CellType.CT_ROAD:
					gameObject = Object.Instantiate(gbRoad, gbParent.transform);
					break;
				case GamePushBox.CellType.CT_BOX:
					gameObject = Object.Instantiate(gbBox, gbParent.transform);
					num++;
					break;
				case GamePushBox.CellType.CT_ROLE:
					gameObject = Object.Instantiate(gbRole, gbParent.transform);
					break;
				case GamePushBox.CellType.CT_TARGET:
					gameObject = Object.Instantiate(gbTarget, gbParent.transform);
					break;
				case GamePushBox.CellType.CT_BOX_TARGET:
					gameObject = Object.Instantiate(gbBoxTarget, gbParent.transform);
					break;
				}
				if (!(gameObject == null))
				{
					gameObject.SetActive(m_game.map[j, k] != 2);
					gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)(k * 77) + 38.5f - 308f, (float)(-j * 77) - 38.5f + 308f);
					m_lstgb.Add(gameObject);
				}
			}
		}
		if (num == 0)
		{
			OnWin();
		}
	}

	private void RealClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_PUSH_BOX);
	}

	public void OnClickLose()
	{
		HintUILayer.Instance.PopMsgBox(LocalString.lose);
		StartCoroutine(OnClickLoseRoutine());
	}

	private IEnumerator OnClickLoseRoutine()
	{
		yield return new WaitForSeconds(2f);
		RealClose();
		m_game.gameStatus = GamePushBox.GameStatus.DEAD;
	}

	private void OnWin()
	{
		HintUILayer.Instance.PopMsgBox(LocalString.win);
		StartCoroutine(OnWinRoutine());
	}

	private IEnumerator OnWinRoutine()
	{
		yield return new WaitForSeconds(2f);
		RealClose();
		m_game.gameStatus = GamePushBox.GameStatus.WIN;
	}

	public void OnClickBack()
	{
		if (m_game.Back())
		{
			paint();
		}
	}

	public void OnClickUp()
	{
		if (m_game.Move(GamePushBox.MoveType.MT_UP))
		{
			paint();
		}
	}

	public void OnClickDown()
	{
		if (m_game.Move(GamePushBox.MoveType.MT_DOWN))
		{
			paint();
		}
	}

	public void OnClickLeft()
	{
		if (m_game.Move(GamePushBox.MoveType.MT_LEFT))
		{
			paint();
		}
	}

	public void OnClickRight()
	{
		if (m_game.Move(GamePushBox.MoveType.MT_RIGHT))
		{
			paint();
		}
	}
}
