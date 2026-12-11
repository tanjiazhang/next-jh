using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class SheepView : Form
{
	public GameObject m_root;

	public Transform m_mapContent;

	public GameObject m_rowItem;

	public SheepItem m_geziItem;

	public GameObject m_sheep;

	public bool m_gameInfo = true;

	public Button btn_Close;

	private int[][] m_map;

	private List<List<SheepItem>> m_sheepItems;

	private int maplength;

	public GameObject pojie;

	public GameObject weipojie;

	public bool result;

	public static SheepView Instance;

	public bool isFinish;

	private Vector2 pojiebgOriginSize;

	public RectTransform pojiebg;

	private Sequence openAnimSequece;

	public RectTransform bgMask;

	private bool doCloseAnim;

	private SheepItem m_sheepItem;

	private SheepItem m_lastItem;

	private int h;

	private int w;

	private int hValue;

	private int vValue;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
	}

	private new void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		btn_Close.onClick.AddListener(OnClickClose);
		pojiebgOriginSize = pojiebg.sizeDelta;
		m_sheep.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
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

	public bool IsSheepGameFinished()
	{
		return isFinish;
	}

	public bool GetResult()
	{
		return result;
	}

	public void OpenSheepView(int length, int count)
	{
		SetMap(length, count);
		pojiebg.SetActivate(active: false);
	}

	private void SetMap(int length, int count)
	{
		maplength = length;
		int num = length;
		int num2 = 1;
		m_map = new int[length * 2 - 1][];
		m_sheepItems = new List<List<SheepItem>>();
		for (int i = 0; i < length * 2 - 1; i++)
		{
			m_map[i] = new int[num];
			m_sheepItems.Add(new List<SheepItem>());
			GameObject gameObject = Object.Instantiate(m_rowItem);
			gameObject.SetActivate(active: true);
			for (int j = 0; j < num; j++)
			{
				SheepItem component = Object.Instantiate(m_geziItem.gameObject).GetComponent<SheepItem>();
				component.SetActivate(active: true);
				component.gameObject.transform.SetParent(gameObject.transform, worldPositionStays: false);
				component.h = i;
				component.w = j;
				m_map[i][j] = ((component.m_State > SheepItemState.Noaml) ? 1 : 0);
				m_sheepItems[i].Add(component);
				component.mainView = this;
			}
			num += num2;
			if (num == length * 2 - 1)
			{
				num2 = -1;
			}
			gameObject.transform.SetParent(m_mapContent, worldPositionStays: false);
		}
		SetZhangAi(count);
		InitSheep();
	}

	private void SetZhangAi(int count)
	{
		for (int i = 0; i < count; i++)
		{
			int index = Random.Range(1, m_sheepItems.Count - 1);
			int index2 = Random.Range(1, m_sheepItems[index].Count - 1);
			m_sheepItems[index][index2].SetState(SheepItemState.Other);
		}
	}

	private void InitSheep()
	{
		h = maplength - 1;
		w = maplength - 1;
		m_sheepItem = m_sheepItems[h][w];
		m_sheepItem.SetState(SheepItemState.Sheep);
	}

	private void GameFinish()
	{
		m_root.SetActivate(active: false);
		weipojie.SetActivate(!result);
		pojie.SetActivate(result);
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
				isFinish = true;
				OnClickClose();
			});
	}

	public void SheepRun()
	{
		m_sheepItem.SetState(SheepItemState.Noaml);
		List<SheepItem> geZi = GetGeZi();
		if (geZi.Count == 0)
		{
			GameFinish();
			return;
		}
		if (geZi.Count > 1 && geZi.Contains(m_lastItem))
		{
			geZi.Remove(m_lastItem);
		}
		List<SheepItem> list = new List<SheepItem>();
		if (m_lastItem != null)
		{
			for (int i = 0; i < geZi.Count; i++)
			{
				if ((int)geZi[i].dir % 2 == (int)m_sheepItem.dir % 2 && Mathf.Abs((int)m_sheepItem.dir / 2 - (int)geZi[i].dir / 2) <= 1)
				{
					list.Add(geZi[i]);
				}
			}
		}
		m_lastItem = m_sheepItem;
		if (list.Count == 0)
		{
			m_sheepItem = geZi[Random.Range(0, geZi.Count)];
		}
		else
		{
			m_sheepItem = list[Random.Range(0, list.Count)];
		}
		h = m_sheepItem.h;
		w = m_sheepItem.w;
		StartCoroutine(Run());
	}

	private IEnumerator Run()
	{
		m_sheep.SetActivate(active: true);
		m_sheep.transform.DOMove(m_sheepItem.transform.position, 0.5f);
		yield return new WaitForSeconds(0.5f);
		m_sheepItem.SetState(SheepItemState.Sheep);
		m_gameInfo = true;
	}

	private List<SheepItem> GetGeZi()
	{
		List<SheepItem> list = new List<SheepItem>();
		int num = 0;
		int num2 = 0;
		if (h == maplength - 1)
		{
			num = 0;
			num2 = 0;
		}
		else if (h < maplength - 1)
		{
			num = 0;
			num2 = 1;
		}
		else
		{
			num = 1;
			num2 = 0;
		}
		if (h - 1 >= 0)
		{
			if (w - 1 + num >= 0)
			{
				if (m_sheepItems[h - 1][w - 1 + num].m_State == SheepItemState.Noaml)
				{
					m_sheepItems[h - 1][w - 1 + num].dir = SheepDirection.LeftUp;
					list.Add(m_sheepItems[h - 1][w - 1 + num]);
				}
				if (m_sheepItems[h - 1].Count - 1 >= w + num)
				{
					if (m_sheepItems[h - 1][w + num].m_State == SheepItemState.Noaml)
					{
						m_sheepItems[h - 1][w + num].dir = SheepDirection.RightUp;
						list.Add(m_sheepItems[h - 1][w + num]);
					}
					if (w - 1 >= 0)
					{
						if (m_sheepItems[h][w - 1].m_State == SheepItemState.Noaml)
						{
							m_sheepItems[h][w - 1].dir = SheepDirection.LeftMid;
							list.Add(m_sheepItems[h][w - 1]);
						}
						if (m_sheepItems[h].Count - 1 >= w + 1)
						{
							if (m_sheepItems[h][w + 1].m_State == SheepItemState.Noaml)
							{
								m_sheepItems[h][w + 1].dir = SheepDirection.RightMid;
								list.Add(m_sheepItems[h][w + 1]);
							}
							if (h + 1 <= (maplength - 1) * 2)
							{
								if (w - 1 + num2 >= 0)
								{
									if (m_sheepItems[h + 1][w - 1 + num2].m_State == SheepItemState.Noaml)
									{
										m_sheepItems[h + 1][w - 1 + num2].dir = SheepDirection.LeftDown;
										list.Add(m_sheepItems[h + 1][w - 1 + num2]);
									}
									if (m_sheepItems[h + 1].Count - 1 >= w + num2)
									{
										if (m_sheepItems[h + 1][w + num2].m_State == SheepItemState.Noaml)
										{
											m_sheepItems[h + 1][w + num2].dir = SheepDirection.RightDown;
											list.Add(m_sheepItems[h + 1][w + num2]);
										}
										if (list.Count == 0)
										{
											result = true;
										}
										return list;
									}
									list.Clear();
									result = false;
									return list;
								}
								list.Clear();
								result = false;
								return list;
							}
							list.Clear();
							result = false;
							return list;
						}
						list.Clear();
						result = false;
						return list;
					}
					list.Clear();
					result = false;
					return list;
				}
				list.Clear();
				result = false;
				return list;
			}
			list.Clear();
			result = false;
			return list;
		}
		list.Clear();
		result = false;
		return list;
	}
}
