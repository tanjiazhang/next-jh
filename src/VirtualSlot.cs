using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public abstract class VirtualSlot : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private VirtualGrid m_VirtualGrid;

	[SerializeField]
	private GameObject m_Select;

	private bool interactable = true;

	private Image m_Background;

	private RectTransform m_RectTransform;

	private Vector3[] m_Corners;

	private int m_DataIndex;

	internal VirtualGrid virtualGrid
	{
		get
		{
			if (m_VirtualGrid == null)
			{
				m_VirtualGrid = base.transform.parent.GetComponent<VirtualGrid>();
			}
			return m_VirtualGrid;
		}
	}

	protected Image background
	{
		get
		{
			if (m_Background == null)
			{
				m_Background = GetComponent<Image>();
			}
			return m_Background;
		}
	}

	public bool IsSelected
	{
		get
		{
			return virtualGrid.IsSlotSelected(this);
		}
		set
		{
			SetSelectedActive(value);
		}
	}

	public UIItemData ItemData => virtualGrid.Internal_GetItemData(m_DataIndex);

	public RectTransform Rect
	{
		get
		{
			if (m_RectTransform == null)
			{
				m_RectTransform = base.transform as RectTransform;
			}
			return m_RectTransform;
		}
	}

	public Vector2 AnchoredPosition => Rect.anchoredPosition;

	public float Width => virtualGrid.slotSize[0];

	public float Height => virtualGrid.slotSize[1];

	public Vector3[] Corners
	{
		get
		{
			if (m_Corners == null)
			{
				m_Corners = new Vector3[4];
			}
			Rect.GetWorldCorners(m_Corners);
			return m_Corners;
		}
	}

	private Vector3[] ViewPortWorldCorners => virtualGrid.viewPortWorldCorners;

	internal int DataIndex
	{
		get
		{
			return m_DataIndex;
		}
		set
		{
			m_DataIndex = value;
			if (!virtualGrid.Internal_IndexValid(m_DataIndex))
			{
				Internal_SetActive(active: false);
				return;
			}
			Internal_SetActive(active: true);
			Reset();
		}
	}

	public void SetSelectedActive(bool active)
	{
		if (m_Select != null && m_Select.activeSelf != active)
		{
			m_Select.SetActive(active);
		}
	}

	protected virtual void Awake()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public void Reset()
	{
		OnRefresh();
	}

	public void ResetDirectly()
	{
		DataIndex = m_DataIndex;
	}

	protected abstract void OnRefresh();

	protected T GetItemData<T>() where T : UIItemData
	{
		return (T)ItemData;
	}

	internal void Internal_OnSlotClicked()
	{
		if (m_VirtualGrid.Selectable)
		{
			virtualGrid.OnVirtualSlotClicked(this);
			OnClickedHandler();
			if (IsSelected)
			{
				OnSelectedHandler();
			}
			else
			{
				OnCancelSelectedHandler();
			}
		}
	}

	protected virtual void OnClickedHandler()
	{
	}

	protected virtual void OnSelectedHandler()
	{
	}

	protected virtual void OnCancelSelectedHandler()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (interactable && eventData.button == PointerEventData.InputButton.Left)
		{
			Internal_OnSlotClicked();
		}
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
	}

	internal void Internal_SetActive(bool active)
	{
		if (base.gameObject.activeSelf != active)
		{
			base.gameObject.SetActive(active);
		}
		SetSelectedActive(active && IsSelected);
	}

	internal void Internal_SetPosition(Vector2 position)
	{
		Rect.anchoredPosition = position;
	}

	internal bool Internal_AboveViewPort()
	{
		Vector3[] corners = Corners;
		if (virtualGrid.isVertical)
		{
			if (corners[0].y > ViewPortWorldCorners[1].y)
			{
				return true;
			}
		}
		else if (corners[3].x < ViewPortWorldCorners[0].x)
		{
			return true;
		}
		return false;
	}

	internal bool Internal_BelowViewPort()
	{
		Vector3[] corners = Corners;
		if (virtualGrid.isVertical)
		{
			if (corners[1].y < ViewPortWorldCorners[0].y)
			{
				return true;
			}
		}
		else if (corners[0].x > ViewPortWorldCorners[3].x)
		{
			return true;
		}
		return false;
	}

	internal bool Internal_PartInViewPort()
	{
		Vector3[] corners = Corners;
		if (virtualGrid.isVertical)
		{
			if ((corners[1].y >= ViewPortWorldCorners[0].y && corners[0].y < ViewPortWorldCorners[0].y) || (corners[0].y <= ViewPortWorldCorners[1].y && corners[1].y > ViewPortWorldCorners[1].y))
			{
				return true;
			}
		}
		else if ((corners[0].x < ViewPortWorldCorners[0].x && corners[3].x >= ViewPortWorldCorners[0].x) || (corners[3].x >= ViewPortWorldCorners[3].y && corners[0].x < ViewPortWorldCorners[3].x))
		{
			return true;
		}
		return false;
	}

	internal void Internal_SetPivotAnchorSize()
	{
		Rect.pivot = Vector2.one * 0.5f;
		Vector2 vector = new Vector2(0f, 1f);
		Rect.anchorMin = vector;
		Rect.anchorMax = vector;
	}

	protected void SetInteractable(bool interactable)
	{
		this.interactable = interactable;
	}
}
