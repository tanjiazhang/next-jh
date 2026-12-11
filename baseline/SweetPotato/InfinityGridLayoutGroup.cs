using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

[RequireComponent(typeof(GridLayoutGroup))]
public class InfinityGridLayoutGroup : MonoBehaviour
{
	public delegate void UpdateChildrenCallbackDelegate(int index, Transform trans);

	[SerializeField]
	private int minAmount;

	private int amount;

	private int realIndex;

	private Vector2 startPosition;

	private GridLayoutGroup gridLayoutGroup;

	private ScrollRect scrollRect;

	public UpdateChildrenCallbackDelegate updateChildrenCallback;

	private RectTransform rectTransform;

	private Vector2 gridLayoutSizeOrig;

	private Vector2 gridLayoutPosOrig;

	private List<RectTransform> children = new List<RectTransform>();

	private Dictionary<Transform, Vector2> childsAnchoredPositionOrig = new Dictionary<Transform, Vector2>();

	private Dictionary<Transform, int> childsSiblingIndexOrig = new Dictionary<Transform, int>();

	private void Awake()
	{
		GetOriginalData();
		ResetData();
	}

	private void GetOriginalData()
	{
		rectTransform = GetComponent<RectTransform>();
		gridLayoutGroup = GetComponent<GridLayoutGroup>();
		gridLayoutPosOrig = rectTransform.anchoredPosition;
		gridLayoutSizeOrig = rectTransform.sizeDelta;
		scrollRect = base.transform.parent.GetComponent<ScrollRect>();
		scrollRect.onValueChanged.AddListener(delegate(Vector2 data)
		{
			ScrollCallback(data);
		});
		for (int num = 0; num < base.transform.childCount; num++)
		{
			Transform child = base.transform.GetChild(num);
			RectTransform component = child.GetComponent<RectTransform>();
			childsAnchoredPositionOrig.Add(child, component.anchoredPosition);
			childsSiblingIndexOrig.Add(child, child.GetSiblingIndex());
		}
	}

	private void ResetData()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		gridLayoutGroup.enabled = true;
		children.Clear();
		realIndex = -1;
		rectTransform.anchoredPosition = gridLayoutPosOrig;
		rectTransform.sizeDelta = gridLayoutSizeOrig;
		startPosition = rectTransform.anchoredPosition;
		if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			int num = (minAmount - amount) / gridLayoutGroup.constraintCount;
			if (num > 0)
			{
				rectTransform.sizeDelta -= new Vector2(0f, (gridLayoutGroup.cellSize.y + gridLayoutGroup.spacing.y) * (float)num);
			}
		}
		else
		{
			int num2 = (minAmount - amount) / gridLayoutGroup.constraintCount;
			if (num2 > 0)
			{
				rectTransform.sizeDelta -= new Vector2((gridLayoutGroup.cellSize.x + gridLayoutGroup.spacing.x) * (float)num2, 0f);
			}
		}
		foreach (KeyValuePair<Transform, int> item in childsSiblingIndexOrig)
		{
			item.Key.SetSiblingIndex(item.Value);
		}
		foreach (KeyValuePair<Transform, Vector2> item2 in childsAnchoredPositionOrig)
		{
			item2.Key.GetComponent<RectTransform>().anchoredPosition = item2.Value;
		}
		for (int j = 0; j < base.transform.childCount; j++)
		{
			base.transform.GetChild(j).gameObject.SetActive(value: true);
			children.Add(base.transform.GetChild(j).GetComponent<RectTransform>());
			UpdateChildrenCallback(j, base.transform.GetChild(j));
		}
		realIndex = children.Count - 1;
		for (int k = 0; k < minAmount; k++)
		{
			children[k].gameObject.SetActive(k < amount);
		}
	}

	private void ScrollCallback(Vector2 data)
	{
		UpdateChildren();
	}

	private void UpdateChildren()
	{
		if (base.transform.childCount < minAmount)
		{
			return;
		}
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			if (anchoredPosition.y - startPosition.y > 0f)
			{
				if (realIndex >= amount - 1)
				{
					startPosition = anchoredPosition;
					return;
				}
				float y = scrollRect.transform.TransformPoint(Vector3.zero).y;
				Vector3 position = new Vector3(children[0].anchoredPosition.x, children[0].anchoredPosition.y - gridLayoutGroup.cellSize.y, 0f);
				float y2 = base.transform.TransformPoint(position).y;
				DebugManager.ExDebugLogFormat("scrollRectUp:{0},childBottom:{1}", y, y2);
				if (y2 >= y)
				{
					for (int i = 0; i < gridLayoutGroup.constraintCount; i++)
					{
						children[i].SetAsLastSibling();
						children[i].anchoredPosition = new Vector2(children[i].anchoredPosition.x, children[children.Count - 1].anchoredPosition.y - gridLayoutGroup.cellSize.y - gridLayoutGroup.spacing.y);
						realIndex++;
						if (realIndex > amount - 1)
						{
							children[i].gameObject.SetActive(value: false);
						}
						else
						{
							UpdateChildrenCallback(realIndex, children[i]);
						}
					}
					rectTransform.sizeDelta += new Vector2(0f, gridLayoutGroup.cellSize.y + gridLayoutGroup.spacing.y);
					for (int j = 0; j < children.Count; j++)
					{
						children[j] = base.transform.GetChild(j).GetComponent<RectTransform>();
					}
				}
			}
			else
			{
				if (realIndex + 1 <= children.Count)
				{
					startPosition = anchoredPosition;
					return;
				}
				RectTransform component = scrollRect.GetComponent<RectTransform>();
				Vector3 position2 = new Vector3(0f, 0f - component.rect.height - gridLayoutGroup.spacing.y, 0f);
				float y3 = scrollRect.transform.TransformPoint(position2).y;
				Vector3 position3 = new Vector3(children[children.Count - 1].anchoredPosition.x, children[children.Count - 1].anchoredPosition.y, 0f);
				if (base.transform.TransformPoint(position3).y < y3)
				{
					for (int k = 0; k < gridLayoutGroup.constraintCount; k++)
					{
						children[children.Count - 1 - k].SetAsFirstSibling();
						children[children.Count - 1 - k].anchoredPosition = new Vector2(children[children.Count - 1 - k].anchoredPosition.x, children[0].anchoredPosition.y + gridLayoutGroup.cellSize.y + gridLayoutGroup.spacing.y);
						children[children.Count - 1 - k].gameObject.SetActive(value: true);
						UpdateChildrenCallback(realIndex - children.Count - k, children[children.Count - 1 - k]);
					}
					realIndex -= gridLayoutGroup.constraintCount;
					rectTransform.sizeDelta -= new Vector2(0f, gridLayoutGroup.cellSize.y + gridLayoutGroup.spacing.y);
					for (int l = 0; l < children.Count; l++)
					{
						children[l] = base.transform.GetChild(l).GetComponent<RectTransform>();
					}
				}
			}
		}
		else if (anchoredPosition.x - startPosition.x < 0f)
		{
			if (realIndex >= amount - 1)
			{
				startPosition = anchoredPosition;
				return;
			}
			float x = scrollRect.transform.TransformPoint(Vector3.zero).x;
			Vector3 position4 = new Vector3(children[0].anchoredPosition.x + gridLayoutGroup.cellSize.x, children[0].anchoredPosition.y, 0f);
			if (base.transform.TransformPoint(position4).x <= x)
			{
				for (int m = 0; m < gridLayoutGroup.constraintCount; m++)
				{
					children[m].SetAsLastSibling();
					children[m].anchoredPosition = new Vector2(children[children.Count - 1].anchoredPosition.x + gridLayoutGroup.cellSize.x + gridLayoutGroup.spacing.x, children[m].anchoredPosition.y);
					realIndex++;
					if (realIndex > amount - 1)
					{
						children[m].gameObject.SetActive(value: false);
					}
					else
					{
						UpdateChildrenCallback(realIndex, children[m]);
					}
				}
				rectTransform.sizeDelta += new Vector2(gridLayoutGroup.cellSize.x + gridLayoutGroup.spacing.x, 0f);
				for (int n = 0; n < children.Count; n++)
				{
					children[n] = base.transform.GetChild(n).GetComponent<RectTransform>();
				}
			}
		}
		else
		{
			if (realIndex + 1 <= children.Count)
			{
				startPosition = anchoredPosition;
				return;
			}
			RectTransform component2 = scrollRect.GetComponent<RectTransform>();
			Vector3 position5 = new Vector3(component2.rect.width + gridLayoutGroup.spacing.x, 0f, 0f);
			float x2 = scrollRect.transform.TransformPoint(position5).x;
			Vector3 position6 = new Vector3(children[children.Count - 1].anchoredPosition.x, children[children.Count - 1].anchoredPosition.y, 0f);
			if (base.transform.TransformPoint(position6).x >= x2)
			{
				for (int num = 0; num < gridLayoutGroup.constraintCount; num++)
				{
					children[children.Count - 1 - num].SetAsFirstSibling();
					children[children.Count - 1 - num].anchoredPosition = new Vector2(children[0].anchoredPosition.x - gridLayoutGroup.cellSize.x - gridLayoutGroup.spacing.x, children[children.Count - 1 - num].anchoredPosition.y);
					children[children.Count - 1 - num].gameObject.SetActive(value: true);
					UpdateChildrenCallback(realIndex - children.Count - num, children[children.Count - 1 - num]);
				}
				rectTransform.sizeDelta -= new Vector2(gridLayoutGroup.cellSize.x + gridLayoutGroup.spacing.x, 0f);
				for (int num2 = 0; num2 < children.Count; num2++)
				{
					children[num2] = base.transform.GetChild(num2).GetComponent<RectTransform>();
				}
				realIndex -= gridLayoutGroup.constraintCount;
			}
		}
		startPosition = anchoredPosition;
	}

	private void UpdateChildrenCallback(int index, Transform trans)
	{
		if (updateChildrenCallback != null)
		{
			updateChildrenCallback(index, trans);
		}
	}

	public void SetAmount(int count)
	{
		amount = count;
	}
}
