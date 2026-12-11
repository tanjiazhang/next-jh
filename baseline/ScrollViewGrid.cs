using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewGrid : MonoBehaviour
{
	public Form m_View;

	public ScrollRect m_scrollRect;

	public RectTransform m_Content;

	public RectTransform m_ViewPort;

	public LayoutGroup m_LayoutGroup;

	public ContentSizeFitter m_ContentSizeFitter;

	public RectTransform m_ItemPrefab;

	public int m_ShowItemCount = 20;

	public Image m_EmptyImage;

	public bool m_ContentLastContentSpacing;

	[HideInInspector]
	public List<ScrollViewItemData> m_ScrollViewItemDatas = new List<ScrollViewItemData>();

	[HideInInspector]
	public List<ScrollViewItem> m_CreatedScrollViewItems = new List<ScrollViewItem>();

	[HideInInspector]
	public List<ScrollViewItem> m_ShowedScrollViewItems = new List<ScrollViewItem>();

	[HideInInspector]
	public int m_ItemCount;

	private bool m_ItemSizeDeltaChange;

	private Vector2 m_ItemPrefabAnchorMax;

	private Vector2 m_ItemPrefabAnchorMin;

	private Vector2 m_ContentSizeDelta;

	private int m_NeedAddShowItemCount;

	private void Awake()
	{
		m_ItemPrefabAnchorMax = m_ItemPrefab.anchorMax;
		m_ItemPrefabAnchorMin = m_ItemPrefab.anchorMin;
		m_ContentSizeDelta = m_Content.sizeDelta;
		m_ContentSizeFitter.enabled = false;
		m_LayoutGroup.enabled = false;
		m_scrollRect.onValueChanged.RemoveAllListeners();
		m_scrollRect.onValueChanged.AddListener(OnChildPositionChange);
		if (m_ShowItemCount <= 2)
		{
			m_ShowItemCount = 2;
		}
		if (m_ItemPrefab != null && m_ItemPrefab.gameObject.activeSelf)
		{
			m_ItemPrefab.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (m_ScrollViewItemDatas.Count <= 0 || (!(m_LayoutGroup is VerticalLayoutGroup) && !(m_LayoutGroup is HorizontalLayoutGroup) && !(m_LayoutGroup is GridLayoutGroup)))
		{
			return;
		}
		ShowInSightItems();
		int num = 0;
		foreach (ScrollViewItem showedScrollViewItem in m_ShowedScrollViewItems)
		{
			showedScrollViewItem.CheckView();
			if (showedScrollViewItem.m_InView)
			{
				num++;
			}
		}
		if (m_ShowedScrollViewItems.Count > 0)
		{
			ScrollViewItem scrollViewItem = m_ShowedScrollViewItems.Last();
			if (m_LayoutGroup is HorizontalLayoutGroup && GetItemLocalPos(m_ViewPort, scrollViewItem).x + (1f - scrollViewItem.m_RectTransform.pivot.x) * scrollViewItem.m_RectTransform.rect.width <= m_ViewPort.rect.width)
			{
				m_NeedAddShowItemCount++;
			}
		}
	}

	public virtual void OnChildPositionChange(Vector2 pos)
	{
	}

	public void SetDatas(List<ScrollViewItemData> scrollViewItemDatas)
	{
		m_ScrollViewItemDatas.Clear();
		m_ScrollViewItemDatas.AddRange(scrollViewItemDatas);
		m_ShowedScrollViewItems.Clear();
		m_ItemCount = m_ScrollViewItemDatas.Count;
		m_scrollRect.verticalNormalizedPosition = 1f;
		ShowInSightItems();
		foreach (ScrollViewItem showedScrollViewItem in m_ShowedScrollViewItems)
		{
			showedScrollViewItem.CheckView();
		}
		if (m_EmptyImage != null)
		{
			if (m_ShowedScrollViewItems.Count <= 0 && !m_EmptyImage.gameObject.activeSelf)
			{
				m_EmptyImage.gameObject.SetActive(value: true);
			}
			else if (m_ShowedScrollViewItems.Count > 0 && m_EmptyImage.gameObject.activeSelf)
			{
				m_EmptyImage.gameObject.SetActive(value: false);
			}
		}
		m_scrollRect.verticalNormalizedPosition = 1f;
	}

	public void ShowInSightItems(bool customMinMax = false, int customMin = 0, int customMax = 0)
	{
		if (m_ScrollViewItemDatas.Count <= 0 || m_ShowedScrollViewItems.Count == 0)
		{
			for (int i = 0; i < m_CreatedScrollViewItems.Count; i++)
			{
				if (m_CreatedScrollViewItems[i].gameObject.activeSelf)
				{
					m_CreatedScrollViewItems[i].gameObject.SetActive(value: false);
				}
			}
		}
		if (m_ShowedScrollViewItems.Count >= m_ScrollViewItemDatas.Count)
		{
			return;
		}
		int lineCount = 1;
		int rowCount = 1;
		GetLineCountAndRowCount(out lineCount, out rowCount);
		int num = 0;
		if (m_LayoutGroup is VerticalLayoutGroup)
		{
			num = Mathf.FloorToInt((1f - m_scrollRect.verticalNormalizedPosition) * (float)rowCount * (float)lineCount);
		}
		else if (m_LayoutGroup is HorizontalLayoutGroup)
		{
			num = Mathf.FloorToInt(m_scrollRect.horizontalNormalizedPosition * (float)rowCount * (float)lineCount);
		}
		else if (m_LayoutGroup is GridLayoutGroup)
		{
			num = Mathf.FloorToInt((1f - m_scrollRect.verticalNormalizedPosition) * (float)rowCount * (float)lineCount);
		}
		int indexMin = num - m_ShowItemCount / 2;
		if (indexMin <= 0)
		{
			indexMin = 0;
		}
		int indexMax = num + m_ShowItemCount / 2 + m_NeedAddShowItemCount;
		if (indexMax - indexMin + 1 < 20)
		{
			indexMax = 19 + indexMin;
		}
		if (indexMax >= m_ScrollViewItemDatas.Count)
		{
			indexMax = m_ScrollViewItemDatas.Count - 1;
		}
		if (customMinMax)
		{
			indexMax = customMax;
			indexMin = customMin;
		}
		if (indexMax < indexMin)
		{
			return;
		}
		_ = indexMax;
		_ = indexMin;
		if (m_ShowedScrollViewItems.Count <= 0)
		{
			for (int j = indexMin; j <= indexMax; j++)
			{
				ScrollViewItem item = CreateOneScrollViewItem(j);
				if (!m_ShowedScrollViewItems.Contains(item))
				{
					m_ShowedScrollViewItems.Add(item);
				}
			}
		}
		else
		{
			int k;
			for (k = indexMin; k <= indexMax; k++)
			{
				ScrollViewItem scrollViewItem = m_ShowedScrollViewItems.Where((ScrollViewItem e) => e.m_ItemIndex == k).FirstOrDefault();
				if (!(scrollViewItem != null))
				{
					scrollViewItem = m_CreatedScrollViewItems.Where((ScrollViewItem e) => !e.m_InView && e.m_ItemIndex != k && (e.m_ItemIndex < indexMin || e.m_ItemIndex > indexMax)).FirstOrDefault();
					if (scrollViewItem != null)
					{
						scrollViewItem.m_ItemIndex = k;
						scrollViewItem.m_Data = m_ScrollViewItemDatas[k];
						scrollViewItem.Reset();
					}
					else
					{
						scrollViewItem = CreateOneScrollViewItem(k, force: true);
					}
					if (!m_ShowedScrollViewItems.Contains(scrollViewItem))
					{
						m_ShowedScrollViewItems.Add(scrollViewItem);
					}
				}
			}
		}
		m_ShowedScrollViewItems.Sort((ScrollViewItem v1, ScrollViewItem v2) => (v1.m_ItemIndex > v2.m_ItemIndex) ? 1 : (-1));
		Rebuild();
	}

	private ScrollViewItem CreateOneScrollViewItem(int index, bool force = false)
	{
		ScrollViewItem scrollViewItem = null;
		if (force)
		{
			scrollViewItem = Object.Instantiate(m_ItemPrefab, m_Content).GetComponent<ScrollViewItem>();
			m_CreatedScrollViewItems.Add(scrollViewItem);
		}
		else if (index < m_CreatedScrollViewItems.Count)
		{
			scrollViewItem = m_CreatedScrollViewItems[index];
		}
		else
		{
			scrollViewItem = Object.Instantiate(m_ItemPrefab, m_Content).GetComponent<ScrollViewItem>();
			m_CreatedScrollViewItems.Add(scrollViewItem);
		}
		scrollViewItem.m_View = m_View;
		scrollViewItem.m_Grid = this;
		scrollViewItem.m_Data = m_ScrollViewItemDatas[index];
		scrollViewItem.m_ItemIndex = index;
		RectTransform component = scrollViewItem.GetComponent<RectTransform>();
		component.anchorMax = m_ItemPrefabAnchorMax;
		component.anchorMin = m_ItemPrefabAnchorMin;
		if (!scrollViewItem.gameObject.activeSelf)
		{
			scrollViewItem.gameObject.SetActive(value: true);
		}
		scrollViewItem.Reset();
		return scrollViewItem;
	}

	private void GetLineCountAndRowCount(out int lineCount, out int rowCount)
	{
		lineCount = 1;
		rowCount = m_ScrollViewItemDatas.Count;
		if (m_LayoutGroup is VerticalLayoutGroup)
		{
			lineCount = 1;
			rowCount = m_ScrollViewItemDatas.Count;
		}
		else if (m_LayoutGroup is HorizontalLayoutGroup)
		{
			lineCount = m_ScrollViewItemDatas.Count;
			rowCount = 1;
		}
		else
		{
			if (!(m_LayoutGroup is GridLayoutGroup))
			{
				return;
			}
			GridLayoutGroup gridLayoutGroup = m_LayoutGroup as GridLayoutGroup;
			if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedColumnCount && gridLayoutGroup.constraintCount > 0)
			{
				rowCount = Mathf.FloorToInt(m_ScrollViewItemDatas.Count / gridLayoutGroup.constraintCount);
				lineCount = gridLayoutGroup.constraintCount;
				if (m_ScrollViewItemDatas.Count % gridLayoutGroup.constraintCount > 0)
				{
					rowCount++;
				}
			}
			else
			{
				if (!(gridLayoutGroup.cellSize.magnitude > 0f))
				{
					return;
				}
				lineCount = 0;
				int num = (int)(m_Content.rect.width / gridLayoutGroup.cellSize.x);
				float num2 = 0f;
				for (int i = 1; i <= num; i++)
				{
					num2 += m_ItemPrefab.rect.width;
					if (!(num2 <= m_Content.rect.width - (float)gridLayoutGroup.padding.left - (float)gridLayoutGroup.padding.right))
					{
						break;
					}
					lineCount++;
					num2 += gridLayoutGroup.spacing.x;
				}
				if (lineCount <= 0)
				{
					lineCount = 1;
				}
				rowCount = Mathf.FloorToInt(m_ScrollViewItemDatas.Count / lineCount);
				if (m_ScrollViewItemDatas.Count % gridLayoutGroup.constraintCount > 0)
				{
					rowCount++;
				}
			}
		}
	}

	private void Rebuild()
	{
		Vector2 sizeDelta = m_Content.sizeDelta;
		if (m_LayoutGroup is VerticalLayoutGroup)
		{
			VerticalLayoutGroup verticalLayoutGroup = m_LayoutGroup as VerticalLayoutGroup;
			if (m_ItemSizeDeltaChange)
			{
				sizeDelta.y = (float)(verticalLayoutGroup.padding.top + verticalLayoutGroup.padding.bottom) + (float)(m_ScrollViewItemDatas.Count - 1) * verticalLayoutGroup.spacing;
				for (int i = 0; i < m_ShowedScrollViewItems.Count; i++)
				{
					ScrollViewItem scrollViewItem = m_ShowedScrollViewItems[i];
					sizeDelta.y += scrollViewItem.m_RectTransform.sizeDelta.y;
				}
			}
			else
			{
				sizeDelta.y = (float)(verticalLayoutGroup.padding.top + verticalLayoutGroup.padding.bottom) + (float)(m_ScrollViewItemDatas.Count - 1) * verticalLayoutGroup.spacing + (float)m_ScrollViewItemDatas.Count * m_ItemPrefab.sizeDelta.y;
			}
			if (m_ContentLastContentSpacing)
			{
				sizeDelta.y += verticalLayoutGroup.spacing;
			}
			m_Content.sizeDelta = sizeDelta;
			float num = 0f;
			{
				foreach (ScrollViewItem showedScrollViewItem in m_ShowedScrollViewItems)
				{
					Vector2 anchoredPosition = showedScrollViewItem.m_RectTransform.anchoredPosition;
					float y = showedScrollViewItem.m_RectTransform.pivot.y;
					if (m_ItemSizeDeltaChange)
					{
						float num2 = num + (1f - y) * showedScrollViewItem.m_RectTransform.rect.height;
						num += showedScrollViewItem.m_RectTransform.rect.height;
						anchoredPosition.y = 0f - (num2 + verticalLayoutGroup.spacing * (float)showedScrollViewItem.m_ItemIndex + (float)verticalLayoutGroup.padding.top);
					}
					else
					{
						anchoredPosition.y = 0f - (((float)showedScrollViewItem.m_ItemIndex + (1f - y)) * showedScrollViewItem.m_RectTransform.rect.height + verticalLayoutGroup.spacing * (float)showedScrollViewItem.m_ItemIndex + (float)verticalLayoutGroup.padding.top);
					}
					showedScrollViewItem.m_RectTransform.anchoredPosition = anchoredPosition;
					showedScrollViewItem.m_RectTransform.SetAsLastSibling();
				}
				return;
			}
		}
		if (m_LayoutGroup is HorizontalLayoutGroup)
		{
			HorizontalLayoutGroup horizontalLayoutGroup = m_LayoutGroup as HorizontalLayoutGroup;
			if (m_ItemSizeDeltaChange)
			{
				sizeDelta.x = (float)(horizontalLayoutGroup.padding.left + horizontalLayoutGroup.padding.right) + (float)(m_ScrollViewItemDatas.Count - 1) * horizontalLayoutGroup.spacing;
				for (int j = 0; j < m_ShowedScrollViewItems.Count; j++)
				{
					ScrollViewItem scrollViewItem2 = m_ShowedScrollViewItems[j];
					sizeDelta.x += scrollViewItem2.m_RectTransform.sizeDelta.x;
				}
			}
			else
			{
				sizeDelta.x = (float)(horizontalLayoutGroup.padding.left + horizontalLayoutGroup.padding.right) + (float)(m_ScrollViewItemDatas.Count - 1) * horizontalLayoutGroup.spacing + (float)m_ScrollViewItemDatas.Count * m_ItemPrefab.sizeDelta.x;
			}
			if (m_ContentLastContentSpacing)
			{
				sizeDelta.x += horizontalLayoutGroup.spacing;
			}
			m_Content.sizeDelta = sizeDelta;
			float num3 = 0f;
			{
				foreach (ScrollViewItem showedScrollViewItem2 in m_ShowedScrollViewItems)
				{
					Vector2 anchoredPosition2 = showedScrollViewItem2.m_RectTransform.anchoredPosition;
					float x = showedScrollViewItem2.m_RectTransform.pivot.x;
					if (m_ItemSizeDeltaChange)
					{
						float num4 = num3 + (1f - x) * showedScrollViewItem2.m_RectTransform.rect.width;
						num3 += showedScrollViewItem2.m_RectTransform.rect.width;
						anchoredPosition2.x = num4 + horizontalLayoutGroup.spacing * (float)showedScrollViewItem2.m_ItemIndex + (float)horizontalLayoutGroup.padding.left;
					}
					else
					{
						anchoredPosition2.x = ((float)showedScrollViewItem2.m_ItemIndex + (1f - x)) * showedScrollViewItem2.m_RectTransform.rect.width + horizontalLayoutGroup.spacing * (float)showedScrollViewItem2.m_ItemIndex + (float)horizontalLayoutGroup.padding.left;
					}
					showedScrollViewItem2.m_RectTransform.anchoredPosition = anchoredPosition2;
					showedScrollViewItem2.m_RectTransform.SetAsLastSibling();
				}
				return;
			}
		}
		if (!(m_LayoutGroup is GridLayoutGroup))
		{
			return;
		}
		GridLayoutGroup gridLayoutGroup = m_LayoutGroup as GridLayoutGroup;
		int rowCount = 0;
		int lineCount = 0;
		GetLineCountAndRowCount(out lineCount, out rowCount);
		if (rowCount > 0)
		{
			sizeDelta.y = (float)(gridLayoutGroup.padding.top + gridLayoutGroup.padding.bottom) + gridLayoutGroup.spacing.y * (float)(rowCount - 1) + m_ItemPrefab.rect.height * (float)rowCount;
		}
		if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedColumnCount && gridLayoutGroup.constraintCount > 0)
		{
			sizeDelta.x = (float)(gridLayoutGroup.padding.left + gridLayoutGroup.padding.right) + gridLayoutGroup.spacing.x * (float)gridLayoutGroup.constraintCount + m_ItemPrefab.rect.width * (float)gridLayoutGroup.constraintCount;
		}
		else if (gridLayoutGroup.cellSize.magnitude > 0f && lineCount > 0)
		{
			sizeDelta.x = (float)(gridLayoutGroup.padding.left + gridLayoutGroup.padding.right) + gridLayoutGroup.spacing.x * (float)lineCount + m_ItemPrefab.rect.width * (float)lineCount;
		}
		if (m_ShowedScrollViewItems.Count > 0 && rowCount > 0 && lineCount > 0)
		{
			foreach (ScrollViewItem showedScrollViewItem3 in m_ShowedScrollViewItems)
			{
				int itemIndex = showedScrollViewItem3.m_ItemIndex;
				int num5 = itemIndex / lineCount;
				int num6 = itemIndex % lineCount;
				Vector2 anchoredPosition3 = showedScrollViewItem3.m_RectTransform.anchoredPosition;
				float y2 = showedScrollViewItem3.m_RectTransform.pivot.y;
				float x2 = showedScrollViewItem3.m_RectTransform.pivot.x;
				anchoredPosition3.x = ((float)num6 + (1f - x2)) * showedScrollViewItem3.m_RectTransform.rect.width + gridLayoutGroup.spacing.x * (float)num6 + (float)gridLayoutGroup.padding.left;
				anchoredPosition3.y = 0f - (((float)num5 + (1f - y2)) * showedScrollViewItem3.m_RectTransform.rect.height + gridLayoutGroup.spacing.y * (float)num5 + (float)gridLayoutGroup.padding.top);
				showedScrollViewItem3.m_RectTransform.anchoredPosition = anchoredPosition3;
				showedScrollViewItem3.m_RectTransform.SetAsLastSibling();
			}
		}
		m_Content.sizeDelta = sizeDelta;
	}

	private Vector2 GetItemLocalPos(RectTransform parent, ScrollViewItem scrollViewItem)
	{
		Vector3 position = scrollViewItem.m_RectTransform.position;
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, null, out var localPoint);
		return localPoint;
	}

	public bool CheckItemInView(ScrollViewItem scrollViewItem)
	{
		Vector2 itemLocalPos = GetItemLocalPos(m_ViewPort, scrollViewItem);
		float num = 0f;
		if (m_LayoutGroup is VerticalLayoutGroup)
		{
			num = (m_LayoutGroup as VerticalLayoutGroup).spacing;
		}
		else if (m_LayoutGroup is HorizontalLayoutGroup)
		{
			num = (m_LayoutGroup as HorizontalLayoutGroup).spacing;
		}
		if (itemLocalPos.y > (scrollViewItem.m_RectTransform.rect.height + num) * 2f || itemLocalPos.y < 0f - (m_ViewPort.rect.height + (scrollViewItem.m_RectTransform.rect.height + num) * 2f))
		{
			return false;
		}
		if (itemLocalPos.x < (0f - (scrollViewItem.m_RectTransform.rect.width + num)) * 2f || itemLocalPos.x > m_ViewPort.rect.width + (scrollViewItem.m_RectTransform.rect.width + num) * 2f)
		{
			return false;
		}
		return true;
	}

	public void MarkItemSizeDeltaChange()
	{
		m_ItemSizeDeltaChange = true;
	}
}
