using System.Collections.Generic;
using System.Linq;
using System.Text;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class VirtualGrid : MonoBehaviour
{
	public enum FadeType
	{
		None,
		Alpha,
		Scale,
		Rotate
	}

	private const int DYNAMIC_ROW_COLUMN = 2;

	private RectTransform m_Rect;

	private int m_Row;

	private int m_Column;

	private bool m_Scrollable;

	private int m_CurrentPage;

	private int m_LastPage;

	private int m_PageCount;

	private bool m_AutoScrolling;

	private bool m_AdsorbAfterInput;

	private bool m_InputScrolling;

	private float m_CurrentAutoScrollTime;

	private float m_CurrentAutoScrollIntervalTime;

	private float m_AutoScrollTime;

	private StringBuilder m_PageSB;

	private Vector2 m_AutoScrollPosition;

	private Vector2[] m_PagePositions;

	private RectOffset m_Padding;

	private Vector2 m_Spacing;

	[SerializeField]
	private ScrollRect m_ScrollRect;

	[SerializeField]
	private RectTransform m_ViewPort;

	private Vector3[] m_ViewPortWorldCorners;

	private Vector2 m_SlotSize;

	private List<UIItemData> m_PreSelections;

	private List<UIItemData> m_Selections;

	private UIItemData m_SelectedData;

	private List<VirtualSlot> m_Slots;

	private List<UIItemData> m_Datas;

	private Vector2 m_PreAnchoredPosition;

	private Vector2 m_PrePageScrollPosition;

	private VirtualSlot m_Current;

	private bool m_Initialized;

	[SerializeField]
	private bool m_IsVirtual = true;

	[SerializeField]
	private Tumble m_Tumble = Tumble.Tumble_Vertical;

	[SerializeField]
	private VirtualSlot m_Prefab;

	private List<FadeType> m_FadeTypes;

	[Range(0f, 1f)]
	private float m_MinScaleValue = 0.35f;

	[Range(0f, 90f)]
	private float m_MaxRotateAngle = 60f;

	[SerializeField]
	private bool m_Selectable = true;

	[SerializeField]
	private bool m_AutoSelect = true;

	[SerializeField]
	private bool m_MultiSelect;

	[SerializeField]
	private bool m_UseMouseWheel;

	[SerializeField]
	private Vector2Int m_RowAndColumn;

	[SerializeField]
	private Button m_PreButton;

	[SerializeField]
	private Button m_NextButton;

	[SerializeField]
	private Text m_PageText;

	[SerializeField]
	private TextMeshProUGUI m_PageTextTMP;

	[SerializeField]
	private bool m_ShowPageCount = true;

	[SerializeField]
	private bool m_PageScrollEnable = true;

	[SerializeField]
	private bool m_AutoScroll;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float m_AutoScrollInterval = 3f;

	[SerializeField]
	[Range(50f, 2000f)]
	private float m_AutoScrollSpeed = 500f;

	internal RectTransform rect => m_Rect;

	private int row
	{
		get
		{
			if (m_Row == 0)
			{
				m_Row = m_RowAndColumn[0];
				switch (m_Tumble)
				{
				case Tumble.Tumble_Vertical:
					m_Row += 2;
					break;
				case Tumble.PageTurning_Vertical:
					if (m_PageScrollEnable)
					{
						m_Row += 2;
					}
					break;
				}
			}
			return m_Row;
		}
	}

	private int column
	{
		get
		{
			if (m_Column == 0)
			{
				m_Column = m_RowAndColumn[1];
				switch (m_Tumble)
				{
				case Tumble.Tumble_Horizontal:
					m_Column += 2;
					break;
				case Tumble.PageTurning_Horizontal:
					if (m_PageScrollEnable)
					{
						m_Column += 2;
					}
					break;
				}
			}
			return m_Column;
		}
	}

	private int countPerPage => m_RowAndColumn[0] * m_RowAndColumn[1];

	private bool pageScrollEnable
	{
		get
		{
			if (isPageScroll)
			{
				return base.gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	internal bool isVertical
	{
		get
		{
			if (m_Tumble != Tumble.Tumble_Vertical)
			{
				return m_Tumble == Tumble.PageTurning_Vertical;
			}
			return true;
		}
	}

	internal bool isHorizontal
	{
		get
		{
			if (m_Tumble != Tumble.Tumble_Horizontal)
			{
				return m_Tumble == Tumble.PageTurning_Horizontal;
			}
			return true;
		}
	}

	private bool isPageScroll
	{
		get
		{
			if (m_Tumble != Tumble.PageTurning_Horizontal)
			{
				return m_Tumble == Tumble.PageTurning_Vertical;
			}
			return true;
		}
	}

	public ScrollRect scrollRect => m_ScrollRect;

	internal RectTransform viewPort => m_ViewPort;

	internal Vector3[] viewPortWorldCorners
	{
		get
		{
			m_ViewPortWorldCorners = new Vector3[4];
			viewPort.GetWorldCorners(m_ViewPortWorldCorners);
			return m_ViewPortWorldCorners;
		}
	}

	internal Vector2 slotSize => m_SlotSize;

	internal List<UIItemData> preSelections
	{
		get
		{
			if (m_PreSelections == null)
			{
				m_PreSelections = new List<UIItemData>();
			}
			return m_PreSelections;
		}
	}

	internal List<UIItemData> selections
	{
		get
		{
			if (m_Selections == null)
			{
				m_Selections = new List<UIItemData>();
			}
			return m_Selections;
		}
	}

	public UIItemData selectedData => m_SelectedData;

	internal List<FadeType> fadeTypes
	{
		get
		{
			if (m_FadeTypes == null)
			{
				m_FadeTypes = new List<FadeType>();
			}
			return m_FadeTypes;
		}
	}

	internal float m_scaleValue => m_MinScaleValue;

	internal float rotateAngle => m_MaxRotateAngle;

	public bool Selectable
	{
		get
		{
			return m_Selectable;
		}
		set
		{
			m_Selectable = value;
		}
	}

	public bool autoSelect
	{
		get
		{
			return m_AutoSelect;
		}
		set
		{
			m_AutoSelect = value;
		}
	}

	public bool multiSelect
	{
		get
		{
			return m_MultiSelect;
		}
		set
		{
			m_MultiSelect = value;
		}
	}

	public event OnSelect onClickedEvent;

	public event OnSelect onSelectEvent;

	public event OnSelect onCancelSelectEvent;

	public event OnAddItem onAddItemEvent;

	public event OnRefreshSelectData onRefreshSelectedEvent;

	public event OnDeleteSelectedData onDeleteSelectedEvent;

	public event OnDeleteSelectedData onDeleteSelectsEvent;

	private void Awake()
	{
		OnInitialized();
	}

	private void Start()
	{
		if (m_PreButton != null)
		{
			m_PreButton.onClick.AddListener(OnScrollToPreviousPage);
		}
		if (m_NextButton != null)
		{
			m_NextButton.onClick.AddListener(OnScrollToNextPage);
		}
		if (m_PageText != null)
		{
			m_PageText.text = string.Empty;
		}
		if (m_PageTextTMP != null)
		{
			m_PageTextTMP.text = string.Empty;
		}
	}

	private void Update()
	{
		if (m_Datas.Count != 0)
		{
			BuildOnScroll();
			PageScrollAffair();
		}
	}

	public void ProvideDatas<T>(List<T> provider) where T : UIItemData
	{
		OnInitialized();
		m_Datas.Clear();
		for (int i = 0; i < provider.Count; i++)
		{
			m_Datas.Add(provider[i]);
		}
		if (isPageScroll)
		{
			m_AdsorbAfterInput = false;
		}
		CalculateRectSize();
		selections.Clear();
		if (preSelections.Count > 0)
		{
			for (int j = 0; j < preSelections.Count; j++)
			{
				selections.Add(preSelections[j]);
			}
			preSelections.Clear();
		}
		m_SelectedData = null;
		if (m_Scrollable && (!isPageScroll || m_PageScrollEnable))
		{
			m_PreAnchoredPosition = rect.anchoredPosition;
			if (isPageScroll)
			{
				CalculatePagePosition();
				m_CurrentPage = 0;
				m_LastPage = -1;
				SetPageText();
				m_AdsorbAfterInput = true;
			}
			ResetPosition();
			for (int k = 0; k < m_Slots.Count; k++)
			{
				m_Slots[k].DataIndex = k;
			}
		}
		else if (m_Scrollable)
		{
			m_PageCount = Mathf.CeilToInt((float)m_Datas.Count / (float)countPerPage);
			m_CurrentPage = 0;
			m_LastPage = -1;
			SetPageScroll();
		}
		else
		{
			if (m_Datas.Count > m_Slots.Count)
			{
				int num = m_Datas.Count - m_Slots.Count;
				for (int l = 0; l < num; l++)
				{
					VirtualSlot virtualSlot = Object.Instantiate(m_Prefab, base.transform);
					virtualSlot.name = m_Prefab.name;
					m_Slots.Add(virtualSlot);
				}
			}
			for (int m = 0; m < m_Slots.Count; m++)
			{
				m_Slots[m].DataIndex = m;
			}
		}
		if (m_AutoSelect && m_Datas.Count > 0 && m_Slots.Count > 0)
		{
			m_Slots[0].Internal_OnSlotClicked();
		}
	}

	public void ProvideDatas(List<UIItemData> provider)
	{
		this.ProvideDatas<UIItemData>(provider);
	}

	public void ProvideDatas<T>(T[] provider) where T : UIItemData
	{
		ProvideDatas(provider.ToList());
	}

	public void ProvideDatas(UIItemData[] provider)
	{
		this.ProvideDatas<UIItemData>(provider.ToList());
	}

	public void PreSelections<T>(List<T> selections) where T : UIItemData
	{
		preSelections.Clear();
		for (int i = 0; i < selections.Count; i++)
		{
			preSelections.Add(selections[i]);
		}
	}

	public void PreSelections(List<UIItemData> selections)
	{
		PreSelections(selections);
	}

	public void PreSelection<T>(T selection) where T : UIItemData
	{
		PreSelections(new List<T> { selection });
	}

	public void PreSelection(UIItemData selection)
	{
		PreSelection(selection);
	}

	public void SetSelections<T>(List<T> selections) where T : UIItemData
	{
		this.selections.Clear();
		for (int i = 0; i < selections.Count; i++)
		{
			this.selections.Add(selections[i]);
		}
		OnRefreshSelectedData();
	}

	public void OnAddItem(List<UIItemData> provider)
	{
		this.OnAddItem<UIItemData>(provider);
	}

	public void OnAddItem<T>(List<T> provider) where T : UIItemData
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int num = provider.Count - 1; num >= 0; num--)
		{
			if (num >= m_Datas.Count)
			{
				m_Datas.Add(provider[num]);
				list.Add(provider[num]);
			}
		}
		for (int i = 0; i < m_Slots.Count; i++)
		{
			m_Slots[i].ResetDirectly();
		}
		this.onAddItemEvent?.Invoke(list);
		CalculateRectSize();
		if (isPageScroll && m_PageScrollEnable)
		{
			CalculatePagePosition();
		}
	}

	public void OnAddItem(UIItemData item)
	{
		OnAddItem(item);
	}

	public void OnAddItem<T>(T item) where T : UIItemData
	{
		List<UIItemData> provider = new List<UIItemData> { item };
		OnAddItem(provider);
	}

	public void OnRefreshSelectedData()
	{
		for (int i = 0; i < m_Slots.Count; i++)
		{
			m_Slots[i].ResetDirectly();
		}
		this.onRefreshSelectedEvent?.Invoke();
	}

	public void OnDeleteCurrentSelectedData()
	{
		int num = -1;
		for (int i = 0; i < m_Datas.Count; i++)
		{
			if (m_Datas[i] == selectedData)
			{
				num = i;
				break;
			}
		}
		if (num > -1)
		{
			m_Datas.RemoveAt(num);
		}
		selections.Remove(selectedData);
		m_SelectedData = null;
		for (int j = 0; j < m_Slots.Count; j++)
		{
			m_Slots[j].ResetDirectly();
		}
		this.onDeleteSelectedEvent?.Invoke();
		CalculateRectSize();
		AutoScrollAfterDelete();
	}

	public void OnDeleteSelectedDatas()
	{
		for (int i = 0; i < selections.Count; i++)
		{
			m_Datas.Remove(selections[i]);
		}
		selections.Clear();
		m_SelectedData = null;
		for (int j = 0; j < m_Slots.Count; j++)
		{
			m_Slots[j].ResetDirectly();
		}
		this.onDeleteSelectsEvent?.Invoke();
		CalculateRectSize();
		AutoScrollAfterDelete();
	}

	internal UIItemData Internal_GetItemData(int index)
	{
		if (Internal_IndexValid(index))
		{
			return m_Datas[index];
		}
		return null;
	}

	internal T Internal_GetItemData<T>(int index) where T : UIItemData
	{
		if (Internal_IndexValid(index))
		{
			return (T)m_Datas[index];
		}
		return null;
	}

	internal bool Internal_IndexValid(int index)
	{
		if (index >= 0)
		{
			return index < m_Datas.Count;
		}
		return false;
	}

	internal void OnVirtualSlotClicked(VirtualSlot slot)
	{
		OnVirtualSlotClickedBase(slot);
		if (this.onClickedEvent != null)
		{
			this.onClickedEvent(slot);
		}
		if (slot.IsSelected)
		{
			if (this.onSelectEvent != null)
			{
				this.onSelectEvent(slot);
			}
		}
		else if (this.onCancelSelectEvent != null)
		{
			this.onCancelSelectEvent(slot);
		}
	}

	private void OnVirtualSlotClickedBase(VirtualSlot slot)
	{
		if (slot.IsSelected)
		{
			selections.Remove(slot.ItemData);
			m_SelectedData = null;
		}
		else
		{
			if (!m_MultiSelect)
			{
				if (selections.Count == 0)
				{
					selections.Add(slot.ItemData);
				}
				else
				{
					selections[0] = slot.ItemData;
				}
			}
			else
			{
				selections.Add(slot.ItemData);
			}
			m_SelectedData = slot.ItemData;
		}
		for (int i = 0; i < m_Slots.Count; i++)
		{
			m_Slots[i].ResetDirectly();
		}
	}

	internal bool IsSlotSelected(VirtualSlot slot)
	{
		for (int i = 0; i < selections.Count; i++)
		{
			if (selections[i] == slot.ItemData)
			{
				return true;
			}
		}
		return false;
	}

	private void CalculateRectSize()
	{
		if ((isPageScroll && !m_PageScrollEnable) || !m_Scrollable)
		{
			return;
		}
		if (isPageScroll)
		{
			m_PageCount = Mathf.CeilToInt((float)m_Datas.Count / (float)countPerPage);
			m_LastPage = -1;
			if (isVertical)
			{
				float size = m_ViewPort.rect.height * (float)m_PageCount;
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
			}
			else
			{
				float size2 = m_ViewPort.rect.width * (float)m_PageCount;
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size2);
			}
		}
		else if (isVertical)
		{
			float size3 = (float)(m_Padding.top + m_Padding.bottom) + (slotSize[1] + m_Spacing.y) * (float)Mathf.CeilToInt((float)m_Datas.Count / (float)column) - m_Spacing.y;
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size3);
		}
		else
		{
			float size4 = (float)(m_Padding.left + m_Padding.right) + (slotSize[0] + m_Spacing.x) * (float)Mathf.CeilToInt((float)m_Datas.Count / (float)row) - m_Spacing.x;
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size4);
		}
	}

	private void ResetPosition()
	{
		if (!m_Scrollable)
		{
			return;
		}
		int num = 0;
		Vector2 zero = Vector2.zero;
		float width = m_Prefab.Width;
		float height = m_Prefab.Height;
		if (isVertical)
		{
			if (scrollRect != null)
			{
				scrollRect.verticalNormalizedPosition = 1f;
			}
			for (int i = 0; i < row; i++)
			{
				for (int j = 0; j < column; j++)
				{
					zero[0] = (float)m_Padding.left + (m_Spacing.x + width) * (float)j + width * 0.5f;
					zero[1] = 0f - ((float)m_Padding.top + (m_Spacing.y + height) * (float)i + height * 0.5f);
					m_Slots[num].Internal_SetPosition(zero);
					num++;
				}
			}
			return;
		}
		if (scrollRect != null)
		{
			scrollRect.horizontalNormalizedPosition = 0f;
		}
		for (int k = 0; k < column; k++)
		{
			for (int l = 0; l < row; l++)
			{
				zero[0] = (float)m_Padding.left + (m_Spacing.x + width) * (float)k + width * 0.5f;
				zero[1] = 0f - ((float)m_Padding.top + (m_Spacing.y + height) * (float)l + height * 0.5f);
				m_Slots[num].Internal_SetPosition(zero);
				num++;
			}
		}
	}

	private void OnInitialized()
	{
		if (m_Initialized)
		{
			return;
		}
		if (m_ScrollRect == null && base.transform.parent != null && base.transform.parent.parent != null)
		{
			m_ScrollRect = base.transform.parent.parent.GetComponent<ScrollRect>();
		}
		if (m_ViewPort == null && base.transform.parent != null)
		{
			m_ViewPort = (RectTransform)base.transform.parent;
		}
		m_Scrollable = scrollRect != null;
		if (m_ScrollRect != null)
		{
			m_ScrollRect = viewPort.parent.GetComponent<ScrollRect>();
			m_ScrollRect.horizontal = m_Tumble == Tumble.Tumble_Horizontal || m_Tumble == Tumble.PageTurning_Horizontal;
			m_ScrollRect.vertical = m_Tumble == Tumble.Tumble_Vertical || m_Tumble == Tumble.PageTurning_Vertical;
			m_ScrollRect.movementType = ScrollRect.MovementType.Elastic;
			m_ScrollRect.elasticity = 0.1f;
			m_ScrollRect.scrollSensitivity = 0f;
			if (m_UseMouseWheel && m_ScrollRect.scrollSensitivity < 50f)
			{
				m_ScrollRect.scrollSensitivity = 50f;
			}
			switch (m_Tumble)
			{
			case Tumble.Tumble_Horizontal:
			case Tumble.Tumble_Vertical:
				m_ScrollRect.inertia = true;
				m_ScrollRect.enabled = true;
				break;
			case Tumble.PageTurning_Horizontal:
			case Tumble.PageTurning_Vertical:
				m_ScrollRect.inertia = m_PageScrollEnable;
				m_ScrollRect.enabled = m_PageScrollEnable;
				break;
			}
		}
		m_Rect = (RectTransform)base.transform;
		if (m_Scrollable)
		{
			m_Rect.anchorMin = new Vector2(0f, 1f);
			m_Rect.anchorMax = new Vector2(0f, 1f);
			m_Rect.pivot = new Vector2(0f, 1f);
			m_Rect.anchoredPosition = Vector2.zero;
		}
		if (m_Prefab == null)
		{
			m_Prefab = base.transform.GetComponentInChildren<VirtualSlot>();
		}
		if (m_Prefab == null && Debuger.EnableLog)
		{
			Debuger.LogError("Virtual Grid 未添加预制体");
		}
		if (m_Prefab != null && m_Prefab.gameObject.activeSelf)
		{
			m_Prefab.Internal_SetPivotAnchorSize();
			m_Prefab.Internal_SetActive(active: false);
		}
		m_SlotSize = new Vector2(m_Prefab.Rect.rect.width, m_Prefab.Rect.rect.height);
		LayoutGroup component = GetComponent<LayoutGroup>();
		if (component != null)
		{
			component.enabled = !m_Scrollable;
			if (component is GridLayoutGroup gridLayoutGroup)
			{
				m_Spacing = gridLayoutGroup.spacing;
				m_SlotSize = gridLayoutGroup.cellSize;
				m_Prefab.Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, slotSize[0]);
				m_Prefab.Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, slotSize[1]);
			}
			else if (component is VerticalLayoutGroup verticalLayoutGroup)
			{
				m_Spacing = new Vector2(0f, verticalLayoutGroup.spacing);
			}
			else if (component is HorizontalLayoutGroup horizontalLayoutGroup)
			{
				m_Spacing = new Vector2(horizontalLayoutGroup.spacing, 0f);
			}
			m_Padding = new RectOffset(component.padding.left, component.padding.right, component.padding.top, component.padding.bottom);
		}
		else
		{
			m_Padding = new RectOffset(10, 10, 10, 10);
			m_Spacing = Vector2.one * 10f;
		}
		m_PageSB = new StringBuilder(64);
		m_Datas = new List<UIItemData>();
		m_Slots = new List<VirtualSlot>();
		m_Slots.Add(m_Prefab);
		StringBuilder stringBuilder = new StringBuilder(m_Prefab.name.Length);
		stringBuilder.Append(m_Prefab.name);
		int num = row * column;
		for (int i = 0; i < num - 1; i++)
		{
			VirtualSlot virtualSlot = Object.Instantiate(m_Prefab, base.transform);
			virtualSlot.name = stringBuilder.ToString();
			m_Slots.Add(virtualSlot);
		}
		switch (m_Tumble)
		{
		case Tumble.Tumble_Horizontal:
		case Tumble.Tumble_Vertical:
			if (scrollRect != null)
			{
				scrollRect.inertia = true;
				scrollRect.enabled = true;
				m_PageScrollEnable = true;
			}
			break;
		case Tumble.PageTurning_Horizontal:
		case Tumble.PageTurning_Vertical:
			m_CurrentAutoScrollIntervalTime = m_AutoScrollInterval;
			m_LastPage = -1;
			m_PrePageScrollPosition = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
			if (scrollRect != null)
			{
				scrollRect.inertia = false;
				m_ScrollRect.enabled = m_PageScrollEnable;
			}
			else
			{
				m_Scrollable = !m_PageScrollEnable;
			}
			break;
		}
		if (m_Scrollable)
		{
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, viewPort.rect.width);
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, viewPort.rect.height);
			CalculateRectSize();
			ResetPosition();
		}
		m_Initialized = true;
	}

	private void BuildOnScroll()
	{
		if (!m_Scrollable || m_PreAnchoredPosition == rect.anchoredPosition)
		{
			return;
		}
		if (isVertical)
		{
			float y = m_PreAnchoredPosition.y;
			float y2 = rect.anchoredPosition.y;
			if (y < y2)
			{
				for (int i = 0; i < m_Slots.Count; i++)
				{
					m_Current = m_Slots[i];
					if (m_Current.Internal_AboveViewPort())
					{
						VirtualSlot virtualSlot = SeekOutButtomSlot(m_Current);
						m_Current.Internal_SetPosition(new Vector2(m_Current.AnchoredPosition.x, virtualSlot.AnchoredPosition.y - slotSize[1] - m_Spacing.y));
						m_Current.DataIndex = virtualSlot.DataIndex + column;
					}
				}
			}
			else if (y > y2)
			{
				for (int i = 0; i < m_Slots.Count; i++)
				{
					m_Current = m_Slots[i];
					if (m_Current.Internal_BelowViewPort())
					{
						VirtualSlot virtualSlot = SeekOutTopSlot(m_Current);
						m_Current.Internal_SetPosition(new Vector2(m_Current.AnchoredPosition.x, virtualSlot.AnchoredPosition.y + slotSize[1] + m_Spacing.y));
						m_Current.DataIndex = virtualSlot.DataIndex - column;
					}
				}
			}
		}
		else if (isHorizontal)
		{
			float y = m_PreAnchoredPosition.x;
			float y2 = rect.anchoredPosition.x;
			if (y < y2)
			{
				for (int i = 0; i < m_Slots.Count; i++)
				{
					m_Current = m_Slots[i];
					if (m_Current.Internal_BelowViewPort())
					{
						VirtualSlot virtualSlot = SeekOutTopSlot(m_Current);
						m_Current.Internal_SetPosition(new Vector2(virtualSlot.AnchoredPosition.x - slotSize[0] - m_Spacing.x, m_Current.AnchoredPosition.y));
						m_Current.DataIndex = virtualSlot.DataIndex - row;
					}
				}
			}
			else if (y > y2)
			{
				for (int i = 0; i < m_Slots.Count; i++)
				{
					m_Current = m_Slots[i];
					if (m_Current.Internal_AboveViewPort())
					{
						VirtualSlot virtualSlot = SeekOutButtomSlot(m_Current);
						m_Current.Internal_SetPosition(new Vector2(virtualSlot.AnchoredPosition.x + slotSize[0] + m_Spacing.x, m_Current.AnchoredPosition.y));
						m_Current.DataIndex = virtualSlot.DataIndex + row;
					}
				}
			}
		}
		m_PreAnchoredPosition = rect.anchoredPosition;
	}

	private VirtualSlot SeekOutTopSlot(VirtualSlot slot)
	{
		VirtualSlot virtualSlot = null;
		if (isVertical)
		{
			for (int i = 0; i < m_Slots.Count; i++)
			{
				if ((object)m_Slots[i] != slot && !(Mathf.Abs(m_Slots[i].AnchoredPosition.x - slot.AnchoredPosition.x) > 0.1f))
				{
					if (virtualSlot == null)
					{
						virtualSlot = m_Slots[i];
					}
					else if (virtualSlot.AnchoredPosition.y < m_Slots[i].AnchoredPosition.y)
					{
						virtualSlot = m_Slots[i];
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < m_Slots.Count; j++)
			{
				if ((object)m_Slots[j] != slot && !(Mathf.Abs(m_Slots[j].AnchoredPosition.y - slot.AnchoredPosition.y) > 0.1f))
				{
					if (virtualSlot == null)
					{
						virtualSlot = m_Slots[j];
					}
					else if (virtualSlot.AnchoredPosition.x > m_Slots[j].AnchoredPosition.x)
					{
						virtualSlot = m_Slots[j];
					}
				}
			}
		}
		return virtualSlot;
	}

	private VirtualSlot SeekOutButtomSlot(VirtualSlot slot)
	{
		VirtualSlot virtualSlot = null;
		if (isVertical)
		{
			for (int i = 0; i < m_Slots.Count; i++)
			{
				if ((object)m_Slots[i] != slot && !(Mathf.Abs(m_Slots[i].AnchoredPosition.x - slot.AnchoredPosition.x) > 0.1f))
				{
					if (virtualSlot == null)
					{
						virtualSlot = m_Slots[i];
					}
					else if (virtualSlot.AnchoredPosition.y > m_Slots[i].AnchoredPosition.y)
					{
						virtualSlot = m_Slots[i];
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < m_Slots.Count; j++)
			{
				if ((object)m_Slots[j] != slot && !(Mathf.Abs(m_Slots[j].AnchoredPosition.y - slot.AnchoredPosition.y) > 0.1f))
				{
					if (virtualSlot == null)
					{
						virtualSlot = m_Slots[j];
					}
					else if (virtualSlot.AnchoredPosition.x < m_Slots[j].AnchoredPosition.x)
					{
						virtualSlot = m_Slots[j];
					}
				}
			}
		}
		return virtualSlot;
	}

	private void PageScrollAffair()
	{
		if (!isPageScroll)
		{
			return;
		}
		if (m_PageScrollEnable)
		{
			if (!m_Scrollable)
			{
				return;
			}
			if ((Input.GetMouseButtonDown(0) || Input.mouseScrollDelta != Vector2.zero) && RectTransformUtility.RectangleContainsScreenPoint(viewPort, Input.mousePosition))
			{
				m_InputScrolling = true;
			}
			else if ((!m_InputScrolling || !Input.GetMouseButton(0)) && (Input.GetMouseButtonUp(0) || Input.mouseScrollDelta == Vector2.zero))
			{
				m_InputScrolling = false;
			}
			if (m_InputScrolling)
			{
				m_AdsorbAfterInput = true;
				m_AutoScrolling = false;
			}
			else if (m_AdsorbAfterInput)
			{
				m_AdsorbAfterInput = false;
				SetPageScroll();
			}
			else if (m_AutoScroll && !m_AutoScrolling)
			{
				m_CurrentAutoScrollIntervalTime -= Time.unscaledDeltaTime;
				if (m_CurrentAutoScrollIntervalTime < 0f)
				{
					m_AutoScrolling = true;
					AutoPageScroll();
				}
			}
			if (m_AutoScrolling)
			{
				m_CurrentAutoScrollTime += Time.unscaledDeltaTime;
				rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, m_AutoScrollPosition, m_CurrentAutoScrollTime / m_AutoScrollTime);
				if (m_CurrentAutoScrollTime >= m_AutoScrollTime)
				{
					m_AutoScrolling = false;
					rect.anchoredPosition = m_AutoScrollPosition;
				}
			}
			CalculatePageOnScroll();
			return;
		}
		if (m_UseMouseWheel && Input.mouseScrollDelta.y != 0f && RectTransformUtility.RectangleContainsScreenPoint(viewPort, Input.mousePosition))
		{
			m_InputScrolling = true;
			m_AutoScrolling = true;
		}
		if (m_AutoScroll && !m_AutoScrolling)
		{
			m_CurrentAutoScrollIntervalTime -= Time.unscaledDeltaTime;
			if (m_CurrentAutoScrollIntervalTime < 0f)
			{
				m_AutoScrolling = true;
				AutoPageScroll();
			}
		}
		if (!m_AutoScrolling)
		{
			return;
		}
		if (m_InputScrolling)
		{
			m_InputScrolling = false;
			if (Input.mouseScrollDelta.y < 0f)
			{
				OnScrollToNextPage();
			}
			else
			{
				OnScrollToPreviousPage();
			}
		}
		else
		{
			m_AutoScrolling = false;
		}
	}

	private void OnScrollToPreviousPage()
	{
		if (pageScrollEnable)
		{
			m_CurrentPage--;
			if (m_CurrentPage < 0)
			{
				m_CurrentPage = 0;
			}
			if (m_LastPage != m_CurrentPage)
			{
				SetPageScroll();
			}
		}
	}

	private void OnScrollToNextPage()
	{
		if (pageScrollEnable)
		{
			m_CurrentPage++;
			if (m_CurrentPage >= m_PageCount)
			{
				m_CurrentPage = m_PageCount - 1;
			}
			if (m_LastPage != m_CurrentPage)
			{
				SetPageScroll();
			}
		}
	}

	private void AutoPageScroll()
	{
		if (pageScrollEnable)
		{
			m_CurrentPage++;
			if (m_CurrentPage >= m_PageCount)
			{
				m_CurrentPage = ((!m_AutoScroll) ? (m_PageCount - 1) : 0);
			}
			SetPageScroll();
		}
	}

	private void SetPageScroll()
	{
		if (!pageScrollEnable || !m_Scrollable)
		{
			return;
		}
		if (m_CurrentAutoScrollIntervalTime != m_AutoScrollInterval)
		{
			m_CurrentAutoScrollIntervalTime = m_AutoScrollInterval;
		}
		if (m_PageScrollEnable)
		{
			m_AutoScrollPosition = m_PagePositions[m_CurrentPage];
			m_AutoScrollTime = (isVertical ? (Mathf.Abs(m_AutoScrollPosition.y - rect.anchoredPosition.y) / m_AutoScrollSpeed) : (Mathf.Abs(m_AutoScrollPosition.x - rect.anchoredPosition.x) / m_AutoScrollSpeed));
			m_CurrentAutoScrollTime = 0f;
		}
		else
		{
			int num = m_CurrentPage * countPerPage;
			for (int i = 0; i < m_Slots.Count; i++)
			{
				m_Slots[i].DataIndex = num++;
			}
			SetPageText();
		}
		m_AutoScrolling = true;
	}

	private void SetPageText()
	{
		if ((!(m_PageText == null) || !(m_PageTextTMP == null)) && m_LastPage != m_CurrentPage)
		{
			m_LastPage = m_CurrentPage;
			m_PageSB.Clear();
			if (m_PageCount == 0)
			{
				m_PageSB.Append(string.Empty);
			}
			else
			{
				m_PageSB.Append(m_ShowPageCount ? $"{m_CurrentPage + 1}/{m_PageCount}" : $"{m_CurrentPage + 1}");
			}
			if (m_PageText != null && m_PageText.text != m_PageSB.ToString())
			{
				m_PageText.text = m_PageSB.ToString();
			}
			if (m_PageTextTMP != null && m_PageTextTMP.text != m_PageSB.ToString())
			{
				m_PageTextTMP.text = m_PageSB.ToString();
			}
		}
	}

	private void CalculatePagePosition()
	{
		m_PagePositions = new Vector2[m_PageCount];
		for (int i = 0; i < m_PageCount; i++)
		{
			m_PagePositions[i][0] = (isVertical ? rect.anchoredPosition.x : ((0f - (slotSize[0] + m_Spacing.x)) * (float)m_RowAndColumn[1] * (float)i));
			m_PagePositions[i][1] = (isVertical ? ((slotSize[1] + m_Spacing.y) * (float)m_RowAndColumn[0] * (float)i) : rect.anchoredPosition.y);
		}
	}

	private void AutoScrollAfterDelete()
	{
		if (isPageScroll && m_PageScrollEnable)
		{
			m_PrePageScrollPosition = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
			m_LastPage = -1;
			CalculatePagePosition();
			CalculatePageOnScroll();
			SetPageScroll();
		}
	}

	private void CalculatePageOnScroll()
	{
		if (!m_Scrollable || m_PrePageScrollPosition == rect.anchoredPosition)
		{
			return;
		}
		Vector2 anchoredPosition = rect.anchoredPosition;
		m_CurrentPage = 0;
		switch (m_Tumble)
		{
		case Tumble.PageTurning_Horizontal:
		{
			for (int j = 0; j < m_PageCount; j++)
			{
				if (Mathf.Abs(anchoredPosition.x - m_PagePositions[j].x) < Mathf.Abs(anchoredPosition.x - m_PagePositions[m_CurrentPage].x))
				{
					m_CurrentPage = j;
				}
			}
			break;
		}
		case Tumble.PageTurning_Vertical:
		{
			for (int i = 0; i < m_PageCount; i++)
			{
				if (Mathf.Abs(anchoredPosition.y - m_PagePositions[i].y) < Mathf.Abs(anchoredPosition.y - m_PagePositions[m_CurrentPage].y))
				{
					m_CurrentPage = i;
				}
			}
			break;
		}
		}
		SetPageText();
		m_PrePageScrollPosition = rect.anchoredPosition;
	}
}
