using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class XToggle : MonoBehaviour
{
	public delegate bool HandlerExeFunc(int cmd);

	[SerializeField]
	private XToggleSwapType m_SwapType;

	[SerializeField]
	private XOtherTool[] m_List;

	[SerializeField]
	private Image img_HighLighted;

	[SerializeField]
	private float m_Duration;

	[SerializeField]
	private Color[] m_SwapColor;

	[SerializeField]
	private Sprite[] sp_Swap;

	public int curSelectedIndex;

	public Dictionary<int, HandlerExeFunc> handlerMap = new Dictionary<int, HandlerExeFunc>(500);

	private bool m_Inited;

	private void Awake()
	{
		for (int i = 0; i < m_List.Length; i++)
		{
			Button btn = m_List[i]._button;
			btn.onClick.AddListener(delegate
			{
				OnBtnClick(btn.GetComponent<XOtherTool>().index);
			});
		}
	}

	public void Init(string[] _titles, HandlerExeFunc[] _funcs, int _defalutIndex, XToggleSwapType _type = XToggleSwapType.光标)
	{
		m_SwapType = _type;
		for (int i = 0; i < _titles.Length; i++)
		{
			m_List[i]._Text.SetLocalText(_titles[i]);
		}
		curSelectedIndex = _defalutIndex;
		OnBtnClick(curSelectedIndex);
		if (!m_Inited)
		{
			for (int j = 0; j < _funcs.Length; j++)
			{
				AddFunc(j, _funcs[j]);
			}
			m_Inited = true;
		}
	}

	public void AddFunc(int _index, HandlerExeFunc func)
	{
		handlerMap.Add(_index, func);
	}

	public void ResetColor()
	{
		for (int i = 0; i < m_List.Length; i++)
		{
			m_List[i]._Text.color = m_SwapColor[0];
			if (m_List[i]._Image != null && m_SwapType == XToggleSwapType.切换)
			{
				m_List[i]._Image.sprite = sp_Swap[0];
			}
		}
	}

	public void OnSwap()
	{
		ResetColor();
		switch (m_SwapType)
		{
		case XToggleSwapType.光标:
			img_HighLighted.transform.DOMove(m_List[curSelectedIndex].transform.position, m_Duration).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				m_List[curSelectedIndex]._Text.color = m_SwapColor[1];
			});
			break;
		case XToggleSwapType.切换:
			m_List[curSelectedIndex]._Text.color = m_SwapColor[1];
			m_List[curSelectedIndex]._Image.sprite = sp_Swap[1];
			break;
		case XToggleSwapType.文字变色:
			m_List[curSelectedIndex]._Text.color = m_SwapColor[1];
			break;
		}
	}

	public bool OnBtnClick(int _index)
	{
		curSelectedIndex = _index;
		if (handlerMap.TryGetValue(curSelectedIndex, out var value))
		{
			value(curSelectedIndex);
		}
		OnSwap();
		return true;
	}
}
