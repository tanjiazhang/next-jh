using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChessView : TableForm
{
	public enum GameResult
	{
		Fail,
		Suc,
		He
	}

	public Button okBtn;

	public GameObject gbSelect;

	public GameObject gbwhite;

	public GameObject gbBlack;

	public GameObject gbchessBk;

	public static GameModel m_game;

	private GameModel.GameType m_gametype;

	private int clickPosY;

	private int clickPosX;

	public float cellSize = 64f;

	private List<GameObject> m_lstgb = new List<GameObject>();

	[HideInInspector]
	public GameResult m_gameResult;

	[HideInInspector]
	public bool m_playerWin;

	public Image m_EnemyIcon;

	public TextMeshProUGUI m_EnemyName;

	public Image m_PlayerIcon;

	public TextMeshProUGUI m_PlayerName;

	[HideInInspector]
	private long enemyGuid;

	public Action winAction;

	private int touchCount = 1;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Game);
	}

	private new void OnDisable()
	{
		SetNpcState(chat: false);
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void Awake()
	{
		base.Awake();
		m_game = new GameModel();
		gbwhite.SetActivate(active: false);
		gbBlack.SetActivate(active: false);
		gbSelect.SetActivate(active: false);
		okBtn.SetActivate(active: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_CHESS;
	}

	private void SetNpcState(bool chat)
	{
		NpcController npcController = (WorldManager.Instance.GetEntity(enemyGuid) as NpcEntity).m_Controller as NpcController;
		if (chat)
		{
			npcController.EnterChat();
		}
		else
		{
			npcController.LeaveChat();
		}
	}

	public override bool ProcessEscKey()
	{
		OnClickClose();
		return true;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		m_gametype = GameModel.GameType.BOT;
		m_game.gameStatus = GameModel.GameStatus.PLAYING;
		m_game.startGame(m_gametype);
		for (int i = 0; i < m_lstgb.Count; i++)
		{
			UnityEngine.Object.Destroy(m_lstgb[i]);
		}
		m_lstgb.Clear();
	}

	public void StartChessByShow(long _enemyGuid, Action action)
	{
		winAction = action;
		StartChess(_enemyGuid);
	}

	public void StartChess(long _enemyGuid)
	{
		enemyGuid = _enemyGuid;
		if (WorldManager.Instance.GetEntity(enemyGuid) is NpcEntity npcEntity)
		{
			SetNpcState(chat: true);
			m_EnemyName.SetLocalText(npcEntity.GetNpcName());
			m_EnemyIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			m_PlayerName.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_name);
			PlayerPrototype playerPrototype = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype;
			if (playerPrototype != null)
			{
				m_PlayerIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, playerPrototype.headicon);
			}
		}
	}

	private void paint()
	{
		for (int i = 0; i < m_lstgb.Count; i++)
		{
			UnityEngine.Object.Destroy(m_lstgb[i]);
		}
		m_lstgb.Clear();
		for (int j = 0; j <= 16; j++)
		{
			for (int k = 0; k <= 16; k++)
			{
				if (m_game.gameMapVec[j][k] == 1)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(gbwhite, gbwhite.transform.parent);
					gameObject.SetActive(value: true);
					gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(k - 8, j - 8) * cellSize;
					m_lstgb.Add(gameObject);
					Image component = gameObject.GetComponent<Image>();
					Color color = component.color;
					color.a = 1f;
					component.color = color;
				}
				else if (m_game.gameMapVec[j][k] == -1)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gbBlack, gbwhite.transform.parent);
					gameObject2.SetActive(value: true);
					gameObject2.GetComponent<RectTransform>().anchoredPosition = new Vector2(k - 8, j - 8) * cellSize;
					m_lstgb.Add(gameObject2);
				}
			}
		}
		if (m_lstgb.Count > 0 && gbSelect != null)
		{
			gbSelect.SetActive(value: true);
			gbSelect.GetComponent<RectTransform>().anchoredPosition = new Vector2(clickPosX - 8, clickPosY - 8) * cellSize;
			gbSelect.transform.SetAsLastSibling();
		}
		if (clickPosY >= 0 && clickPosY <= 16 && clickPosX >= 0 && clickPosX <= 16 && (m_game.gameMapVec[clickPosY][clickPosX] == 1 || m_game.gameMapVec[clickPosY][clickPosX] == -1) && m_game.isWin(clickPosY, clickPosX) && m_game.gameStatus == GameModel.GameStatus.PLAYING)
		{
			if (m_game.gameMapVec[clickPosY][clickPosX] == 1)
			{
				m_game.gameStatus = GameModel.GameStatus.WIN;
				Tools.ShowItemUsedPop(LocalString.win);
				WorldManager.Instance.m_PlayerEntity.m_XiaQiSuccessCount++;
				WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnChessSuccess();
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.QiYi, 3);
				winAction?.Invoke();
			}
			else if (m_game.gameMapVec[clickPosY][clickPosX] == -1)
			{
				m_game.gameStatus = GameModel.GameStatus.DEAD;
				Tools.ShowItemUsedPop(LocalString.lose);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.QiYi, 1);
			}
			OnClickClose();
		}
		if (m_game.isDeadGame())
		{
			OnClickClose();
			HintUILayer.Instance.PopMsgBox(LocalString.heqi);
		}
	}

	protected override void Update()
	{
		if (m_game.gameStatus == GameModel.GameStatus.PLAYING)
		{
			base.Update();
			if (Input.GetMouseButtonDown(0))
			{
				SetPoint(Input.mousePosition);
			}
		}
	}

	private void SetPoint(Vector3 position)
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(position.x, position.y);
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		bool flag = false;
		bool flag2 = false;
		foreach (RaycastResult item in list)
		{
			if (item.gameObject.transform == okBtn.transform)
			{
				flag2 = true;
				break;
			}
			if (item.gameObject.transform == gbchessBk.transform)
			{
				flag = true;
			}
		}
		if (flag2)
		{
			m_game.actionByPerson(clickPosY, clickPosX);
			okBtn.SetActivate(active: false);
			gbwhite.SetActive(value: false);
			paint();
			if (m_game.gameType == GameModel.GameType.BOT && !m_game.playerFlag)
			{
				chessOneByAI();
			}
			paint();
		}
		else if (flag)
		{
			RectTransform component = gbwhite.transform.parent.GetComponent<RectTransform>();
			DebugManager.ExDebugLog(position);
			DebugManager.ExDebugLog(component.anchoredPosition);
			AppGame.ScreenPointToLocalPointInRectangle(component, position, out var localPoint);
			DebugManager.ExDebugLog($"localPoint {localPoint}");
			int num = Mathf.FloorToInt(localPoint.x / cellSize + 0.5f);
			int num2 = Mathf.FloorToInt(localPoint.y / cellSize + 0.5f);
			DebugManager.ExDebugLog($"{num} {num2}");
			clickPosX = Mathf.Clamp(num, -8, 8) + 8;
			clickPosY = Mathf.Clamp(num2, -8, 8) + 8;
			if (clickPosX <= 16 && clickPosX >= 0 && clickPosY <= 16 && clickPosY >= 0)
			{
				DebugManager.ExDebugLog($"clickPosX:{clickPosX},clickPosy:{clickPosY}");
				if (m_gametype != GameModel.GameType.BOT || m_game.playerFlag)
				{
					chessOneByPerson();
				}
			}
		}
		else
		{
			okBtn.SetActivate(active: false);
			gbwhite.SetActivate(active: false);
		}
	}

	private void chessOneByAI()
	{
		m_game.actionByAI(ref clickPosY, ref clickPosX);
		if (Debuger.EnableLog)
		{
			Debuger.LogError($"clickPosY={clickPosY},clickPosX={clickPosX}");
		}
		paint();
	}

	private void chessOneByPerson()
	{
		if (clickPosY <= m_game.gameMapVec.Count && clickPosX <= m_game.gameMapVec[clickPosY].Count && m_game.gameMapVec[clickPosY][clickPosX] == 0)
		{
			OnClickBtnChessXiaqi();
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"clickPosY={clickPosY},clickPosX={clickPosX}");
			}
			Vector2 anchoredPosition = new Vector2(clickPosX - 8, clickPosY - 8) * cellSize;
			gbwhite.SetActivate(active: true);
			Image component = gbwhite.GetComponent<Image>();
			Color color = component.color;
			color.a = 0.6f;
			component.color = color;
			gbwhite.transform.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
			anchoredPosition += Vector2.one * cellSize;
			Rect rect = gbchessBk.GetComponent<RectTransform>().rect;
			_ = okBtn.GetComponent<RectTransform>().rect;
			if (anchoredPosition.x >= rect.width / 2f - cellSize)
			{
				anchoredPosition.x -= cellSize * 2f;
			}
			if (anchoredPosition.y >= rect.height / 2f - cellSize)
			{
				anchoredPosition.y -= cellSize * 2f;
			}
			okBtn.transform.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
			okBtn.SetActivate(active: true);
			okBtn.transform.SetAsLastSibling();
		}
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_CHESS))
		{
			Close();
		}
	}

	public void OnClickLose()
	{
		m_game.gameStatus = GameModel.GameStatus.DEAD;
		Tools.ShowItemUsedPop(LocalString.lose);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.QiYi, 1);
		OnClickClose();
	}

	public void OnClickBack()
	{
		m_game.Back();
		paint();
	}

	private void OnClickBtnChessXiaqi()
	{
	}
}
