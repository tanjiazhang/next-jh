using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato.MiniGames.GeZi1;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GeZiView : Form
{
	public GeZiView Instance;

	public RectTransform bgMask;

	public Button m_CloseBtn;

	public Button m_TipBtn;

	public RectTransform m_TipPanel;

	public RectTransform pojiebg;

	public RectTransform m_Bg1;

	public List<Image> m_Blocks = new List<Image>();

	public Image[,] m_BlockImgs;

	public Vector3[,] m_BlockOriginPos;

	public GeZiViewItem[,] m_GeZiViewItem;

	public List<TextMeshProUGUI> m_GeZiInfoTexts = new List<TextMeshProUGUI>();

	public GeZiYingDaoTip m_GeZiYingDaoTip;

	private Vector2 blockOffset;

	private Vector2 pojiebgOriginSize;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private GeZiGame GeZiGame;

	public GeZiViewItem m_Player;

	private bool m_IsPlayerMove;

	private RectTransform m_PlayerTemp;

	public Button upBtn;

	public Button downBtn;

	public Button leftBtn;

	public Button rightBtn;

	public Sprite guang;

	public float time = 0.2f;

	public Dictionary<GeZiViewItem, RectTransform> m_BlockTempDic = new Dictionary<GeZiViewItem, RectTransform>();

	private int remainGeZiCount;

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_CloseBtn.onClick.AddListener(OnClickClose);
		m_Bg1.SetActivate(active: true);
		pojiebgOriginSize = pojiebg.sizeDelta;
		pojiebg.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_BlockImgs = new Image[8, 8];
		m_GeZiViewItem = new GeZiViewItem[8, 8];
		m_BlockOriginPos = new Vector3[8, 8];
		int num = 0;
		for (int num2 = 0; num2 < 8; num2++)
		{
			for (int num3 = 0; num3 < 8; num3++)
			{
				m_BlockImgs[num2, num3] = m_Blocks[num];
				m_GeZiViewItem[num2, num3] = m_BlockImgs[num2, num3].GetOrAddComponent<GeZiViewItem>();
				m_GeZiViewItem[num2, num3].gameObject.name = num2 + "_" + num3;
				m_GeZiViewItem[num2, num3].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(m_GeZiViewItem[num2, num3].gameObject.name);
				m_GeZiViewItem[num2, num3].GetComponentInChildren<TextMeshProUGUI>().SetActivate(active: false);
				m_BlockOriginPos[num2, num3] = m_GeZiViewItem[num2, num3].GetComponent<RectTransform>().anchoredPosition;
				num++;
			}
		}
		blockOffset = m_BlockImgs[0, 0].GetComponent<RectTransform>().anchoredPosition - m_BlockImgs[0, 1].GetComponent<RectTransform>().anchoredPosition;
		blockOffset.y = m_BlockImgs[0, 0].GetComponent<RectTransform>().anchoredPosition.y - m_BlockImgs[1, 0].GetComponent<RectTransform>().anchoredPosition.y;
		m_TipPanel.SetActivate(active: false);
		m_TipBtn.onClick.AddListener(delegate
		{
			m_TipPanel.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(DataManager.GetStringLangById(101005L));
			m_TipPanel.SetActivate(!m_TipPanel.gameObject.activeInHierarchy);
		});
		m_GeZiYingDaoTip.SetActivate(active: false);
		upBtn.SetActivate(AppGame.Instance.m_MobileTest);
		downBtn.SetActivate(AppGame.Instance.m_MobileTest);
		leftBtn.SetActivate(AppGame.Instance.m_MobileTest);
		rightBtn.SetActivate(AppGame.Instance.m_MobileTest);
		upBtn.onClick.AddListener(delegate
		{
			OnClickDirBtn(0, -1);
		});
		downBtn.onClick.AddListener(delegate
		{
			OnClickDirBtn(0, 1);
		});
		leftBtn.onClick.AddListener(delegate
		{
			OnClickDirBtn(-1, 0);
		});
		rightBtn.onClick.AddListener(delegate
		{
			OnClickDirBtn(1, 0);
		});
	}

	public void LoadGame(int gameid)
	{
		if (GeZiGame == null)
		{
			GeZiGame = new GeZiGame();
		}
		GeZiGame.InitGame(m_GeZiViewItem, gameid);
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				m_GeZiViewItem[i, j].InitView();
				if (m_GeZiViewItem[i, j].isPlayer)
				{
					m_Player = Object.Instantiate(m_GeZiViewItem[i, j], m_GeZiViewItem[i, j].transform.parent);
					m_GeZiViewItem[i, j].isPlayer = false;
					m_GeZiViewItem[i, j].m_GeZiCell.type = GeZiType.无;
					m_GeZiViewItem[i, j].GetComponent<Image>().sprite = null;
					m_GeZiViewItem[i, j].GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
					m_Player.InitGuang(guang);
				}
			}
		}
		RefreshGeZiInfo();
		GeZiGame.m_LastGameSuccess = false;
	}

	private void OnClickDirBtn(int diry, int dirx)
	{
		if (m_Player != null && !m_Player.isMoveing)
		{
			StartCoroutine(PlayerMove(new Vector2(dirx, diry)));
		}
	}

	private new void Update()
	{
		if ((!m_GeZiYingDaoTip.isActiveAndEnabled || (Input.GetKeyDown(KeyCode.D) && m_GeZiYingDaoTip.m_WaitPressKey)) && m_Player != null && !m_Player.isMoveing)
		{
			if (Input.GetKeyDown(KeyCode.A) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.ToLeft.WasPerformedThisFrame()))
			{
				StartCoroutine(PlayerMove(new Vector2(0f, -1f)));
			}
			else if (Input.GetKeyDown(KeyCode.S) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.ToBack.WasPerformedThisFrame()))
			{
				StartCoroutine(PlayerMove(new Vector2(1f, 0f)));
			}
			else if (Input.GetKeyDown(KeyCode.D) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.ToRight.WasPerformedThisFrame()))
			{
				StartCoroutine(PlayerMove(new Vector2(0f, 1f)));
			}
			else if (Input.GetKeyDown(KeyCode.W) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.ToForward.WasPerformedThisFrame()))
			{
				StartCoroutine(PlayerMove(new Vector2(-1f, 0f)));
			}
		}
	}

	private void RefreshGeZiInfo()
	{
		float num = GetTypeCount(GeZiType.金);
		float num2 = GetTypeCount(GeZiType.火);
		float num3 = GetTypeCount(GeZiType.木);
		float num4 = GetTypeCount(GeZiType.水);
		float num5 = GetTypeCount(GeZiType.土);
		m_GeZiInfoTexts[0].SetLocalText($"<color=#8b8988>{LocalString.jin}</color>   <color=#fdfbdc>x{num}");
		m_GeZiInfoTexts[1].SetLocalText($"<color=#8b8988>{LocalString.huo}</color>   <color=#fdfbdc>x{num2}");
		m_GeZiInfoTexts[2].SetLocalText($"<color=#8b8988>{LocalString.mu}</color>   <color=#fdfbdc>x{num3}");
		m_GeZiInfoTexts[3].SetLocalText($"<color=#8b8988>{LocalString.shui}</color>   <color=#fdfbdc>x{num4}");
		m_GeZiInfoTexts[4].SetLocalText($"<color=#8b8988>{LocalString.tu}</color>   <color=#fdfbdc>x{num5}");
		remainGeZiCount = (int)(num + num2 + num3 + num4 + num5);
	}

	private int GetTypeCount(GeZiType geZiType)
	{
		int num = 0;
		for (int i = 0; i < m_GeZiViewItem.GetLength(0); i++)
		{
			for (int j = 0; j < m_GeZiViewItem.GetLength(1); j++)
			{
				if (!m_GeZiViewItem[i, j].isXiaochu && m_GeZiViewItem[i, j].m_GeZiCell.type == geZiType)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void CheckGameFinish()
	{
		if (remainGeZiCount <= 0)
		{
			m_Bg1.SetActivate(active: false);
			pojiebg.SetActivate(active: true);
			pojiebg.sizeDelta = new Vector2(0f, pojiebgOriginSize.y);
			pojiebg.DOSizeDelta(pojiebgOriginSize, 1.5f);
			RectMask2D rectMask2D = pojiebg.GetComponent<RectMask2D>();
			rectMask2D.softness = Vector2Int.one * 2000;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => rectMask2D.softness, delegate(Vector2 v)
			{
				rectMask2D.softness = new Vector2Int((int)v.x, (int)v.y);
			}, Vector2.one * 50f, 1.5f))
				.AppendInterval(0.5f)
				.AppendCallback(delegate
				{
					OnClickClose();
					GeZiGame.m_LastGameSuccess = true;
				});
		}
	}

	private IEnumerator PlayerMove(Vector2 dir)
	{
		Vector2 vector2;
		Vector2 vector = (vector2 = new Vector2(m_Player.x, m_Player.y) + dir);
		if (vector2.x < 0f)
		{
			vector2.x = 7f;
		}
		if (vector2.x > 7f)
		{
			vector2.x = 0f;
		}
		if (vector2.y < 0f)
		{
			vector2.y = 7f;
		}
		if (vector2.y > 7f)
		{
			vector2.y = 0f;
		}
		if (vector != vector2 || !CanPlayerMove(vector2))
		{
			yield break;
		}
		m_Player.isMoveing = true;
		yield return StartCoroutine(MoveOneBlock(dir, m_Player, 3f, 2f));
		GeZiViewItem geZiViewItem = m_GeZiViewItem[m_Player.x, m_Player.y];
		if (geZiViewItem.m_GeZiCell.type != GeZiType.无)
		{
			yield return StartCoroutine(MoveGeZiCellItems(m_Player.x, m_Player.y, geZiViewItem.m_GeZiCell.type));
			List<GeZiViewItem[]> collection = FindAllAdjacentGeZiCells(GeZiType.金);
			List<GeZiViewItem[]> collection2 = FindAllAdjacentGeZiCells(GeZiType.木);
			List<GeZiViewItem[]> collection3 = FindAllAdjacentGeZiCells(GeZiType.水);
			List<GeZiViewItem[]> collection4 = FindAllAdjacentGeZiCells(GeZiType.火);
			List<GeZiViewItem[]> collection5 = FindAllAdjacentGeZiCells(GeZiType.土);
			List<GeZiViewItem[]> list = new List<GeZiViewItem[]>();
			list.AddRange(collection);
			list.AddRange(collection2);
			list.AddRange(collection3);
			list.AddRange(collection4);
			list.AddRange(collection5);
			foreach (GeZiViewItem[] item in list)
			{
				if (item == null || item.Length <= 1)
				{
					continue;
				}
				GeZiViewItem[] array = item;
				for (int i = 0; i < array.Length; i++)
				{
					GeZiViewItem component = array[i].GetComponent<GeZiViewItem>();
					component.SetXiaochu(xiaochu: true);
					if (m_BlockTempDic.ContainsKey(component))
					{
						m_BlockTempDic[component].GetComponent<GeZiViewItem>().SetXiaochu(xiaochu: true);
					}
				}
				RefreshGeZiInfo();
			}
		}
		m_Player.isMoveing = false;
		CheckGameFinish();
	}

	private IEnumerator MoveGeZiCellItems(int x, int y, GeZiType type)
	{
		List<GeZiViewItem> columnCells = new List<GeZiViewItem>();
		switch (type)
		{
		case GeZiType.上:
		case GeZiType.下:
		{
			for (int j = 0; j < m_GeZiViewItem.GetLength(0); j++)
			{
				columnCells.Add(m_GeZiViewItem[j, y]);
			}
			break;
		}
		case GeZiType.左:
		case GeZiType.右:
		{
			for (int i = 0; i < m_GeZiViewItem.GetLength(1); i++)
			{
				columnCells.Add(m_GeZiViewItem[x, i]);
			}
			break;
		}
		}
		switch (type)
		{
		case GeZiType.上:
		{
			for (int m = 0; m < columnCells.Count - 1; m++)
			{
				StartCoroutine(MoveOneBlock(new Vector2(-1f, 0f), columnCells[m], 3f, 2f));
			}
			yield return StartCoroutine(MoveOneBlock(new Vector2(-1f, 0f), columnCells[columnCells.Count - 1], 3f, 2f));
			GeZiViewItem item3 = columnCells[0];
			columnCells.RemoveAt(0);
			columnCells.Add(item3);
			break;
		}
		case GeZiType.下:
		{
			for (int n = 0; n < columnCells.Count - 1; n++)
			{
				StartCoroutine(MoveOneBlock(new Vector2(1f, 0f), columnCells[n], 3f, 2f));
			}
			yield return StartCoroutine(MoveOneBlock(new Vector2(1f, 0f), columnCells[columnCells.Count - 1], 3f, 2f));
			GeZiViewItem item4 = columnCells[columnCells.Count - 1];
			columnCells.RemoveAt(columnCells.Count - 1);
			columnCells.Insert(0, item4);
			break;
		}
		case GeZiType.左:
		{
			for (int l = 0; l < columnCells.Count - 1; l++)
			{
				StartCoroutine(MoveOneBlock(new Vector2(0f, -1f), columnCells[l], 3f, 2f));
			}
			yield return StartCoroutine(MoveOneBlock(new Vector2(0f, -1f), columnCells[columnCells.Count - 1], 3f, 2f));
			GeZiViewItem item2 = columnCells[0];
			columnCells.RemoveAt(0);
			columnCells.Add(item2);
			break;
		}
		case GeZiType.右:
		{
			for (int k = 0; k < columnCells.Count - 1; k++)
			{
				StartCoroutine(MoveOneBlock(new Vector2(0f, 1f), columnCells[k], 3f, 2f));
			}
			yield return StartCoroutine(MoveOneBlock(new Vector2(0f, 1f), columnCells[columnCells.Count - 1], 3f, 2f));
			GeZiViewItem item = columnCells[columnCells.Count - 1];
			columnCells.RemoveAt(columnCells.Count - 1);
			columnCells.Insert(0, item);
			break;
		}
		}
		switch (type)
		{
		case GeZiType.上:
		case GeZiType.下:
		{
			for (int num2 = 0; num2 < m_GeZiViewItem.GetLength(0); num2++)
			{
				m_GeZiViewItem[num2, y] = columnCells[num2];
			}
			break;
		}
		case GeZiType.左:
		case GeZiType.右:
		{
			for (int num = 0; num < m_GeZiViewItem.GetLength(1); num++)
			{
				m_GeZiViewItem[x, num] = columnCells[num];
			}
			break;
		}
		}
		yield return null;
	}

	private IEnumerator MoveOneBlock(Vector2 dir, GeZiViewItem geZiViewItem, float moveSpeed = 1f, float despeed = 0f)
	{
		Vector2 vector = new Vector2(geZiViewItem.x, geZiViewItem.y) + dir;
		Vector2 realNextPos = vector;
		if (realNextPos.x < 0f)
		{
			realNextPos.x = 7f;
		}
		if (realNextPos.x > 7f)
		{
			realNextPos.x = 0f;
		}
		if (realNextPos.y < 0f)
		{
			realNextPos.y = 7f;
		}
		if (realNextPos.y > 7f)
		{
			realNextPos.y = 0f;
		}
		float moveT = 0f;
		RectTransform rect = geZiViewItem.GetComponent<RectTransform>();
		if (realNextPos == vector)
		{
			Vector2 currentUIPos = rect.anchoredPosition;
			_ = (Vector2)m_BlockOriginPos[(int)vector.x, (int)vector.y];
			Vector2 realNextUIPos = m_BlockOriginPos[(int)realNextPos.x, (int)realNextPos.y];
			if (geZiViewItem == m_Player)
			{
				m_Player.transform.SetAsLastSibling();
			}
			while (moveT <= 1f)
			{
				moveT += Time.deltaTime * moveSpeed;
				moveSpeed -= Time.deltaTime * despeed;
				rect.anchoredPosition = Vector2.Lerp(currentUIPos, realNextUIPos, moveT);
				if (moveT >= time && geZiViewItem != m_Player)
				{
					m_Player.ShowPlayerGuuang(isShow: false);
				}
				yield return null;
			}
			if (geZiViewItem == m_Player)
			{
				m_Player.ShowPlayerGuuang(isShow: true);
			}
		}
		else
		{
			if (!m_BlockTempDic.ContainsKey(geZiViewItem))
			{
				m_BlockTempDic[geZiViewItem] = Object.Instantiate(geZiViewItem.gameObject, geZiViewItem.transform.parent).GetComponent<RectTransform>();
			}
			RectTransform tempRect = m_BlockTempDic[geZiViewItem];
			tempRect.anchoredPosition = Vector2.one * -100000f;
			if (geZiViewItem == m_Player)
			{
				m_Player.transform.SetAsLastSibling();
			}
			Vector2 realNextUIPos = rect.anchoredPosition;
			Vector2 currentUIPos = m_BlockOriginPos[(int)realNextPos.x, (int)realNextPos.y];
			Vector2 tempTargetPos = realNextUIPos;
			Vector2 realFromPos = currentUIPos;
			if (vector.x < 0f)
			{
				tempTargetPos.y += Mathf.Abs(blockOffset.y);
				realFromPos.y -= Mathf.Abs(blockOffset.y);
			}
			else if (vector.x > 7f)
			{
				tempTargetPos.y -= Mathf.Abs(blockOffset.y);
				realFromPos.y += Mathf.Abs(blockOffset.y);
			}
			else if (vector.y < 0f)
			{
				tempTargetPos.x -= Mathf.Abs(blockOffset.x);
				realFromPos.x += Mathf.Abs(blockOffset.x);
			}
			else if (vector.y > 7f)
			{
				tempTargetPos.x += Mathf.Abs(blockOffset.x);
				realFromPos.x -= Mathf.Abs(blockOffset.x);
			}
			while (moveT <= 1f)
			{
				moveT += Time.deltaTime * moveSpeed;
				moveSpeed -= Time.deltaTime * despeed;
				tempRect.anchoredPosition = Vector2.Lerp(realNextUIPos, tempTargetPos, moveT);
				rect.anchoredPosition = Vector2.Lerp(realFromPos, currentUIPos, moveT);
				yield return null;
			}
			tempRect.anchoredPosition = Vector2.one * -100000f;
		}
		geZiViewItem.x = (int)realNextPos.x;
		geZiViewItem.y = (int)realNextPos.y;
		yield return null;
	}

	private bool CanPlayerMove(Vector2 nextPos)
	{
		GeZiViewItem geZiViewItem = m_GeZiViewItem[(int)nextPos.x, (int)nextPos.y];
		if (geZiViewItem.m_GeZiCell.type == GeZiType.上 || geZiViewItem.m_GeZiCell.type == GeZiType.下 || geZiViewItem.m_GeZiCell.type == GeZiType.左 || geZiViewItem.m_GeZiCell.type == GeZiType.右 || geZiViewItem.m_GeZiCell.type == GeZiType.金 || geZiViewItem.m_GeZiCell.type == GeZiType.木 || geZiViewItem.m_GeZiCell.type == GeZiType.水 || geZiViewItem.m_GeZiCell.type == GeZiType.火 || geZiViewItem.m_GeZiCell.type == GeZiType.土 || geZiViewItem.m_GeZiCell.type == GeZiType.无 || geZiViewItem.isXiaochu)
		{
			return true;
		}
		return false;
	}

	public List<GeZiViewItem[]> FindAllAdjacentGeZiCells(GeZiType targetType)
	{
		List<GeZiViewItem[]> list = new List<GeZiViewItem[]>();
		bool[,] array = new bool[m_GeZiViewItem.GetLength(0), m_GeZiViewItem.GetLength(1)];
		for (int i = 0; i < m_GeZiViewItem.GetLength(0); i++)
		{
			for (int j = 0; j < m_GeZiViewItem.GetLength(1); j++)
			{
				if (!array[i, j] && m_GeZiViewItem[i, j].m_GeZiCell.type == targetType)
				{
					List<GeZiViewItem> list2 = new List<GeZiViewItem>();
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

	private void FloodFill(int x, int y, GeZiType targetType, bool[,] visited, List<GeZiViewItem> adjacentCells)
	{
		if (x >= 0 && x < m_GeZiViewItem.GetLength(0) && y >= 0 && y < m_GeZiViewItem.GetLength(1) && !visited[x, y] && m_GeZiViewItem[x, y].m_GeZiCell.type == targetType && !m_GeZiViewItem[x, y].isXiaochu)
		{
			visited[x, y] = true;
			adjacentCells.Add(m_GeZiViewItem[x, y]);
			FloodFill(x - 1, y, targetType, visited, adjacentCells);
			FloodFill(x + 1, y, targetType, visited, adjacentCells);
			FloodFill(x, y - 1, targetType, visited, adjacentCells);
			FloodFill(x, y + 1, targetType, visited, adjacentCells);
		}
	}

	public void StartGeZiYingDaoTip()
	{
		m_GeZiYingDaoTip.SetActivate(active: true);
		m_GeZiYingDaoTip.StartTip();
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_GEZIVIEW;
	}
}
