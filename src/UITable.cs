using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("NGUI/Interaction/Table")]
public class UITable : MonoBehaviour
{
	public delegate void OnReposition();

	public enum Direction
	{
		Down,
		Up
	}

	public enum Sorting
	{
		None,
		Alphabetic,
		Horizontal,
		Vertical,
		Custom
	}

	public int columns;

	public Direction direction;

	public Sorting sorting;

	public bool hideInactive = true;

	public bool keepWithinPanel;

	public Vector2 padding = Vector2.zero;

	public bool m_changeX = true;

	public Image m_bkImage;

	public int itemdiff = 20;

	public int fontSize = 22;

	public int fontDiff = 5;

	public OnReposition onReposition;

	protected bool mInitDone;

	protected bool mReposition;

	protected List<Transform> mChildren = new List<Transform>();

	[HideInInspector]
	[SerializeField]
	private bool sorted;

	public float imageXoff = 20f;

	public float imageYoff = 20f;

	private float m_maxX;

	private float m_maxY;

	public bool repositionNow
	{
		set
		{
			if (value)
			{
				mReposition = true;
				base.enabled = true;
			}
		}
	}

	public List<Transform> children
	{
		get
		{
			if (mChildren.Count == 0)
			{
				Transform transform = base.transform;
				mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if ((bool)child && (bool)child.gameObject && (!hideInactive || child.gameObject.activeInHierarchy))
					{
						mChildren.Add(child);
					}
				}
				if (sorting != Sorting.None || sorted)
				{
					if (sorting == Sorting.Alphabetic)
					{
						mChildren.Sort(SortByName);
					}
					else if (sorting == Sorting.Horizontal)
					{
						mChildren.Sort(SortHorizontal);
					}
					else if (sorting == Sorting.Vertical)
					{
						mChildren.Sort(SortVertical);
					}
					else
					{
						Sort(mChildren);
					}
				}
			}
			return mChildren;
		}
	}

	public void SetInitDone(bool bInit)
	{
		mInitDone = bInit;
	}

	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	public static int SortHorizontal(Transform a, Transform b)
	{
		return a.localPosition.x.CompareTo(b.localPosition.x);
	}

	public static int SortVertical(Transform a, Transform b)
	{
		return b.localPosition.y.CompareTo(a.localPosition.y);
	}

	protected virtual void Sort(List<Transform> list)
	{
		list.Sort(SortByName);
	}

	protected void RepositionVariableSize(List<Transform> children)
	{
		m_maxX = 0f;
		m_maxY = 0f;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < children.Count; i++)
		{
			children[i].GetComponentsInChildren<RectTransform>();
			Text[] componentsInChildren = children[i].GetComponentsInChildren<Text>();
			float num = 0f;
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].preferredWidth > m_maxX)
				{
					m_maxX = componentsInChildren[j].preferredWidth;
				}
				if (!string.IsNullOrEmpty(componentsInChildren[j].text))
				{
					componentsInChildren[j].transform.localPosition = new Vector3(0f, 0f - num, 0f);
					if (j == 0)
					{
						num += 5f;
					}
					num += (float)(fontSize + fontDiff);
				}
			}
			Vector2 item = new Vector2(0f, num);
			list.Add(item);
		}
		float num2 = 0f;
		int k = 0;
		for (int count = children.Count; k < count; k++)
		{
			Transform obj = children[k];
			Vector3 localPosition = obj.localPosition;
			if (direction == Direction.Down)
			{
				localPosition.y = 0f - num2 + ((k == 0) ? 0f : children[k - 1].localPosition.y);
				num2 = list[k].y;
			}
			else
			{
				localPosition.y = num2;
			}
			int num3 = ((k != 0) ? 20 : 0);
			obj.localPosition = new Vector3(obj.localPosition.x, localPosition.y - (float)num3, localPosition.z);
		}
		m_maxY = Mathf.Abs(children[children.Count - 1].localPosition.y) + list[children.Count - 1].y;
		m_bkImage.rectTransform.sizeDelta = new Vector2(m_maxX + imageXoff, m_maxY + imageYoff);
	}

	[ContextMenu("Execute")]
	public virtual void Reposition()
	{
		if (Application.isPlaying && !mInitDone && base.isActiveAndEnabled)
		{
			mReposition = true;
			return;
		}
		if (!mInitDone)
		{
			Init();
		}
		mReposition = false;
		_ = base.transform;
		mChildren.Clear();
		List<Transform> list = children;
		if (list.Count > 0)
		{
			RepositionVariableSize(list);
		}
		if (onReposition != null)
		{
			onReposition();
		}
	}

	protected virtual void Start()
	{
		Init();
		Reposition();
		base.enabled = false;
	}

	protected virtual void Init()
	{
		mInitDone = true;
	}

	protected virtual void LateUpdate()
	{
		if (mReposition)
		{
			Reposition();
		}
		base.enabled = false;
	}
}
