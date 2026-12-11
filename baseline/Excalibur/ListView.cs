using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Excalibur;

public class ListView : MonoBehaviour
{
	public enum ESelectType
	{
		Single,
		Multiple
	}

	public enum EFlowType
	{
		Horizontal,
		Vertical
	}

	private class ItemInfo
	{
		public ListItem item;

		public bool isSelected;
	}

	[SerializeField]
	private bool m_isVirtual;

	[SerializeField]
	private ESelectType m_selectType;

	[SerializeField]
	private EFlowType m_flowType;

	[SerializeField]
	private int m_constraintCount;

	[SerializeField]
	private Vector2 m_itemSpace;

	private Action<int, ListItem> m_onItemRefresh;

	private Action<int, bool> m_onItemValueChanged;

	private Action<ListItem> m_onItemClicked;

	public Action onSelectedItemCleared;

	private int m_rowCount;

	private int m_columnCount;

	private Vector2 m_initialSize;

	private Vector2 m_itemSize;

	private RectTransform m_rectTransform;

	private ScrollRect m_scrollRect;

	private ObjectPool m_pool;

	private List<ItemInfo> m_itemInfoList;

	private int m_itemRealCount;

	private int m_startIndex;

	private int m_endIndex;

	private bool m_isBoundsDirty;

	private List<ListItem> m_itemList;

	private List<ListItem> m_selectedItemList;

	public GameObject itemPrefab { get; set; }

	public bool isVirtual => m_isVirtual;

	public int itemCount
	{
		get
		{
			if (!m_isVirtual)
			{
				return m_itemList.Count;
			}
			return m_itemRealCount;
		}
		set
		{
			ResetPosition();
			ClearAllSelectedItem();
			if (m_isVirtual)
			{
				m_itemRealCount = value;
				SetSize();
				int count = m_itemInfoList.Count;
				if (m_itemRealCount > count)
				{
					for (int i = count; i < m_itemRealCount; i++)
					{
						ItemInfo item = new ItemInfo();
						m_itemInfoList.Add(item);
					}
				}
				else
				{
					for (int j = m_itemRealCount; j < count; j++)
					{
						if (m_itemInfoList[j].item != null)
						{
							RemoveItem(m_itemInfoList[j].item);
							m_itemInfoList[j].item = null;
						}
					}
				}
			}
			else
			{
				int count2 = m_itemList.Count;
				if (value > count2)
				{
					for (int k = count2; k < value; k++)
					{
						AddItem();
					}
				}
				else
				{
					RemoveItem(value, count2 - 1);
				}
			}
			Refresh();
		}
	}

	private void Awake()
	{
		m_rectTransform = GetComponent<RectTransform>();
		m_rectTransform.pivot = Vector2.up;
		m_rectTransform.anchorMax = Vector2.up;
		m_rectTransform.anchorMin = Vector2.up;
		m_itemList = new List<ListItem>();
		m_selectedItemList = new List<ListItem>();
		m_itemInfoList = new List<ItemInfo>();
		m_scrollRect = m_rectTransform.GetComponentInParent<ScrollRect>();
		if (m_scrollRect == null && Debuger.EnableLog)
		{
			Debuger.LogError("ListView can not find ScrollRect");
		}
		m_scrollRect.onValueChanged.AddListener(OnScroll);
	}

	private void Update()
	{
		if (m_isBoundsDirty)
		{
			UpdateBounds();
		}
	}

	public void Init(GameObject prefab, Action<int, ListItem> refresh, Action<int, bool> valueChanged, Action<ListItem> clicked)
	{
		if (prefab.GetComponent<ListItem>() == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("ListView prefab 没有 ListViewItem Component");
			}
			return;
		}
		itemPrefab = prefab;
		m_pool = new ObjectPool(m_rectTransform, itemPrefab);
		m_onItemRefresh = refresh;
		m_onItemValueChanged = valueChanged;
		m_onItemClicked = clicked;
		GetLayoutAttribute();
	}

	public void Refresh()
	{
		if (m_isVirtual)
		{
			RenderVirtualItem(isForceRender: true);
			return;
		}
		int i = 0;
		for (int count = m_itemList.Count; i < count; i++)
		{
			ListItem arg = m_itemList[i];
			m_onItemRefresh?.Invoke(i, arg);
		}
	}

	public void ClearAllSelectedItem()
	{
		if (m_isVirtual)
		{
			for (int i = m_startIndex; i < itemCount; i++)
			{
				m_itemInfoList[i].isSelected = false;
			}
		}
		else
		{
			int j = 0;
			for (int count = m_selectedItemList.Count; j < count; j++)
			{
				m_selectedItemList[j].isSelected = false;
			}
			m_selectedItemList.Clear();
		}
		onSelectedItemCleared?.Invoke();
	}

	public ListItem AddItem()
	{
		if (itemPrefab == null)
		{
			return null;
		}
		GameObject obj = m_pool.Get();
		obj.transform.SetParent(m_rectTransform);
		obj.transform.localScale = Vector3.one;
		ListItem component = obj.GetComponent<ListItem>();
		m_itemList.Add(component);
		component.Init(m_selectType, OnValueChanged, m_onItemClicked);
		obj.SetActive(value: true);
		SetBoundsDirty();
		return component;
	}

	public void RemoveItem(ListItem item)
	{
		if (item.isSelected)
		{
			item.isSelected = false;
			OnValueChanged(item);
		}
		m_pool.Push(item.gameObject);
		m_itemList.Remove(item);
		SetBoundsDirty();
	}

	public void RemoveItem(int index)
	{
		if (index >= 0 && index < m_itemList.Count)
		{
			RemoveItem(m_itemList[index]);
		}
	}

	public void RemoveItem(int beginIndex, int endIndex)
	{
		if (beginIndex <= endIndex)
		{
			for (int i = beginIndex; i <= endIndex; i++)
			{
				RemoveItem(beginIndex);
			}
		}
	}

	public void RemoveAllItem()
	{
		RemoveItem(0, itemCount - 1);
	}

	private void SetBoundsDirty()
	{
		m_isBoundsDirty = true;
	}

	private void UpdateBounds()
	{
		if (!m_isVirtual)
		{
			SetSize();
			int i = 0;
			for (int num = itemCount; i < num; i++)
			{
				m_itemList[i].transform.localPosition = CalculatePosition(i);
			}
			m_isBoundsDirty = false;
		}
	}

	private void SetSize()
	{
		m_rectTransform.sizeDelta = ((m_flowType == EFlowType.Horizontal) ? new Vector2(GetContentLength(), m_initialSize.y) : new Vector2(m_initialSize.x, GetContentLength()));
	}

	private void ResetPosition()
	{
		m_startIndex = 0;
		m_endIndex = 0;
		m_rectTransform.localPosition = Vector3.zero;
	}

	private Vector2 CalculatePosition(int index)
	{
		int num;
		int num2;
		if (m_flowType == EFlowType.Horizontal)
		{
			num = index % m_rowCount;
			num2 = index / m_rowCount;
		}
		else
		{
			num = index / m_columnCount;
			num2 = index % m_columnCount;
		}
		float x = (float)num2 * (m_itemSize.x + m_itemSpace.x) + m_itemSize.x / 2f;
		float num3 = (float)num * (m_itemSize.y + m_itemSpace.y) + m_itemSize.y / 2f;
		return new Vector2(x, 0f - num3);
	}

	private float GetContentLength()
	{
		if (itemCount == 0)
		{
			return 0f;
		}
		if (m_flowType == EFlowType.Horizontal)
		{
			int num = Mathf.CeilToInt((float)itemCount / (float)m_rowCount);
			return m_itemSize.x * (float)num + m_itemSpace.x * (float)(num - 1);
		}
		int num2 = Mathf.CeilToInt((float)itemCount / (float)m_columnCount);
		return m_itemSize.y * (float)num2 + m_itemSpace.y * (float)(num2 - 1);
	}

	private void OnScroll(Vector2 position)
	{
		if (m_isVirtual)
		{
			RenderVirtualItem(isForceRender: false);
		}
	}

	private void RenderVirtualItem(bool isForceRender)
	{
		ScrollAndRender(isForceRender);
	}

	private void ScrollAndRender(bool isForceRender)
	{
		int startIndex = m_startIndex;
		int endIndex = m_endIndex;
		if (m_flowType == EFlowType.Horizontal)
		{
			float x = m_rectTransform.localPosition.x;
			m_startIndex = GetCurrentIndex(x);
			float position = x - m_initialSize.x - m_itemSize.x - m_itemSpace.x;
			m_endIndex = GetCurrentIndex(position);
		}
		else
		{
			float y = m_rectTransform.localPosition.y;
			m_startIndex = GetCurrentIndex(y);
			float position2 = y + m_initialSize.y + m_itemSize.y + m_itemSpace.y;
			m_endIndex = GetCurrentIndex(position2);
		}
		if (startIndex == m_startIndex && endIndex == m_endIndex)
		{
			return;
		}
		for (int i = m_startIndex; i < itemCount && i < m_endIndex; i++)
		{
			bool flag = false;
			ItemInfo itemInfo = m_itemInfoList[i];
			if (itemInfo.item == null)
			{
				int j;
				int startIndex2;
				if (startIndex < m_startIndex || endIndex < m_endIndex)
				{
					j = 0;
					startIndex2 = m_startIndex;
				}
				else
				{
					j = m_endIndex;
					startIndex2 = itemCount;
				}
				for (; j < startIndex2; j++)
				{
					if (m_itemInfoList[j].item != null)
					{
						itemInfo.item = m_itemInfoList[j].item;
						m_itemInfoList[j].item = null;
						flag = true;
						break;
					}
				}
			}
			if (itemInfo.item == null)
			{
				itemInfo.item = AddItem();
				flag = true;
			}
			if (isForceRender || flag)
			{
				itemInfo.item.transform.localPosition = CalculatePosition(i);
				itemInfo.item.isSelected = itemInfo.isSelected;
				m_onItemRefresh?.Invoke(i, itemInfo.item);
			}
		}
	}

	private int GetCurrentIndex(float position)
	{
		if (m_flowType == EFlowType.Horizontal)
		{
			position = 0f - position;
			if (position < m_itemSize.x)
			{
				return 0;
			}
			position -= m_itemSize.x;
			return (Mathf.FloorToInt(position / (m_itemSize.x + m_itemSpace.x)) + 1) * m_rowCount;
		}
		if (position < m_itemSize.y)
		{
			return 0;
		}
		position -= m_itemSize.y;
		return (Mathf.FloorToInt(position / (m_itemSize.y + m_itemSpace.y)) + 1) * m_columnCount;
	}

	public void SetVirtual()
	{
		if (!m_isVirtual)
		{
			int num = itemCount;
			m_itemInfoList.Clear();
			RemoveAllItem();
			m_isVirtual = true;
			if (num != 0)
			{
				itemCount = num;
			}
		}
	}

	private void GetLayoutAttribute()
	{
		m_itemSize = itemPrefab.GetComponent<RectTransform>().rect.size;
		m_initialSize = m_rectTransform.parent.GetComponent<RectTransform>().rect.size;
		if (m_flowType == EFlowType.Horizontal)
		{
			m_rowCount = m_constraintCount;
			if (m_rowCount <= 0)
			{
				m_rowCount = Mathf.FloorToInt((m_initialSize.y + m_itemSpace.y) / (m_itemSize.y + m_itemSpace.y));
			}
			if (m_rowCount == 0)
			{
				m_rowCount = 1;
			}
		}
		else
		{
			m_columnCount = m_constraintCount;
			if (m_columnCount <= 0)
			{
				m_columnCount = Mathf.FloorToInt((m_initialSize.x + m_itemSpace.x) / (m_itemSize.x + m_itemSpace.x));
			}
			if (m_columnCount == 0)
			{
				m_columnCount = 1;
			}
		}
	}

	private void OnValueChanged(ListItem item)
	{
		if (m_isVirtual)
		{
			if (item.isSelected)
			{
				if (m_selectType == ESelectType.Single)
				{
					for (int i = 0; i < itemCount; i++)
					{
						if (m_itemInfoList[i].item == item)
						{
							m_itemInfoList[i].isSelected = true;
							m_onItemValueChanged?.Invoke(i, arg2: true);
						}
						else if (m_itemInfoList[i].isSelected)
						{
							m_itemInfoList[i].isSelected = false;
							if (m_itemInfoList[i].item != null)
							{
								m_itemInfoList[i].item.isSelected = false;
							}
							m_onItemValueChanged?.Invoke(i, arg2: false);
						}
					}
					return;
				}
				for (int j = m_startIndex; j < itemCount; j++)
				{
					if (m_itemInfoList[j].item == item)
					{
						m_itemInfoList[j].isSelected = true;
						m_onItemValueChanged?.Invoke(j, arg2: true);
						break;
					}
				}
				return;
			}
			for (int k = m_startIndex; k < itemCount; k++)
			{
				if (m_itemInfoList[k].item == item)
				{
					m_itemInfoList[k].isSelected = false;
					m_onItemValueChanged?.Invoke(k, arg2: false);
					break;
				}
			}
			return;
		}
		if (item.isSelected)
		{
			if (m_selectType == ESelectType.Single)
			{
				if (m_selectedItemList.Count > 0)
				{
					m_selectedItemList[0].isSelected = false;
					int arg = m_itemList.IndexOf(m_selectedItemList[0]);
					m_onItemValueChanged?.Invoke(arg, arg2: false);
					m_selectedItemList.Clear();
				}
				m_selectedItemList.Add(item);
			}
			else
			{
				m_selectedItemList.Add(item);
			}
		}
		else
		{
			m_selectedItemList.Remove(item);
		}
		int arg2 = m_itemList.IndexOf(item);
		m_onItemValueChanged?.Invoke(arg2, item.isSelected);
	}

	private void OnDestroy()
	{
		m_pool?.Clear();
		m_itemList.Clear();
		m_selectedItemList.Clear();
		m_itemInfoList.Clear();
	}
}
