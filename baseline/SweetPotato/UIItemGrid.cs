using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato;

public class UIItemGrid : Selectable, ISubmitHandler, IEventSystemHandler
{
	public delegate void OnSelectChange(UIItemSlot selected, UIItemSlot oldSelected);

	public delegate void OnLongPressChange(UIItemSlot longPressed, UIItemSlot oldLongPressed);

	public new delegate void OnSelect(UIItemSlot selected);

	public delegate void OnLongPress(UIItemSlot longPressed);

	[SerializeField]
	public GameObject m_template;

	public ScrollRect m_scrollView;

	public int maxViewCount;

	private int curMaxShowedIndex;

	[HideInInspector]
	public OnSelectChange _OnSelectChange;

	[HideInInspector]
	public OnSelect _OnSelect;

	[HideInInspector]
	public OnLongPress _OnLongPress;

	[HideInInspector]
	public OnLongPressChange _OnLongPressChange;

	[HideInInspector]
	public OnSelect _OnChoose;

	[HideInInspector]
	private List<UIItemData> dataList;

	[HideInInspector]
	public bool canSelectMultiple;

	[HideInInspector]
	public bool clickDisable = true;

	[HideInInspector]
	public LinkedList<UIItemSlot> mMultipleSelect = new LinkedList<UIItemSlot>();

	[HideInInspector]
	private UIItemSlot mLastSelect;

	private UIItemSlot mSelect;

	private int mLastSelectIndex = -1;

	private int mSelectIndex = -1;

	private UIItemSlot mLongPress;

	private int mLongPressIndex = -1;

	public bool bChangeChildName = true;

	public bool bNeedDragBoxCollider = true;

	public bool mChooseAll;

	public bool bHideBoxcolliderNotShow;

	public Navigation.Mode m_InNavigationMode = Navigation.Mode.Vertical;

	public bool mbRoutine;

	private List<UIItemSlot> m_ItemSlots = new List<UIItemSlot>();

	private bool mAutoSelect;

	public int SelectIndex
	{
		get
		{
			return mSelectIndex;
		}
		set
		{
			LastSelectIndex = mSelectIndex;
			mSelectIndex = value;
		}
	}

	public int LastSelectIndex
	{
		get
		{
			return mLastSelectIndex;
		}
		set
		{
			mLastSelectIndex = value;
		}
	}

	public UIItemSlot SelectItem
	{
		get
		{
			return mSelect;
		}
		set
		{
			LastSelectItem = mSelect;
			mSelect = value;
		}
	}

	public UIItemSlot LastSelectItem
	{
		get
		{
			return mLastSelect;
		}
		set
		{
			mLastSelect = value;
		}
	}

	public int LongPressIndex
	{
		get
		{
			return mLongPressIndex;
		}
		set
		{
			mLongPressIndex = value;
		}
	}

	public UIItemSlot LongPressItem
	{
		get
		{
			return mLongPress;
		}
		set
		{
			mLongPress = value;
		}
	}

	public List<UIItemData> DataProvider
	{
		get
		{
			return dataList;
		}
		set
		{
			dataList = value;
			if (dataList != null)
			{
				RefreshSlots(dataList.Count);
			}
			else
			{
				RefreshSlots(0);
			}
		}
	}

	public bool AutoSelect
	{
		get
		{
			return mAutoSelect;
		}
		set
		{
			mAutoSelect = value;
			SelectIndex = -1;
			if (SelectItem != null)
			{
				SelectItem.IsSelected = false;
			}
			SelectItem = null;
		}
	}

	public void DisableExcept(UIItemSlot selected)
	{
		foreach (UIItemSlot itemSlot in GetItemSlots())
		{
			if (itemSlot != selected)
			{
				BoxCollider component = itemSlot.GetComponent<BoxCollider>();
				if ((bool)component)
				{
					component.enabled = false;
				}
			}
		}
	}

	public void Enable(bool enable)
	{
		foreach (UIItemSlot itemSlot in GetItemSlots())
		{
			BoxCollider componentInChildren = itemSlot.GetComponentInChildren<BoxCollider>();
			if ((bool)componentInChildren)
			{
				componentInChildren.enabled = enable;
			}
		}
	}

	public virtual List<UIItemSlot> GetItemSlots()
	{
		return m_ItemSlots;
	}

	public void AutoSelectReq(bool isEnable)
	{
		mAutoSelect = isEnable;
	}

	protected override void Awake()
	{
		CalcItems();
	}

	public void CalcItems()
	{
		m_ItemSlots.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UIItemSlot component = base.transform.GetChild(i).GetComponent<UIItemSlot>();
			if (component != null)
			{
				component.nIndex = ((component.nIndex == -1) ? i : component.nIndex);
				m_ItemSlots.Add(component);
			}
		}
	}

	public void RefreshSlots(int targetCount)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.StartCoroutine(RefreshSlotsRoutine(targetCount));
		}
	}

	private IEnumerator RefreshSlotsRoutine(int targetCount)
	{
		UIItemSlot targetSelect = null;
		int targetSelectIndex = -1;
		List<UIItemSlot> slots = GetItemSlots();
		int num = Math.Max(targetCount, slots.Count);
		if (mAutoSelect)
		{
			targetSelectIndex = ((targetCount == 0) ? (-1) : ((SelectIndex != -1) ? Mathf.Clamp(SelectIndex, -1, targetCount - 1) : 0));
		}
		for (int i = 0; i < num; i++)
		{
			UIItemSlot uIItemSlot = null;
			if (i < slots.Count)
			{
				uIItemSlot = slots[i];
			}
			else if (m_template != null)
			{
				uIItemSlot = UnityHelper.AddChild(base.gameObject, m_template).GetComponent<UIItemSlot>();
			}
			if (uIItemSlot == null)
			{
				yield break;
			}
			if (bChangeChildName)
			{
				uIItemSlot.gameObject.name = (1000 + i + 1).ToString();
			}
			uIItemSlot.nIndex = i;
			uIItemSlot.gameObject.SetActive(i < targetCount);
			uIItemSlot.transform.SetSiblingIndex(i);
			if (i < targetCount)
			{
				uIItemSlot.SetItemGrid(this);
				uIItemSlot.Dirty(isRightNow: true);
			}
			if (targetSelectIndex == i)
			{
				targetSelect = uIItemSlot;
			}
			if (mbRoutine)
			{
				yield return null;
			}
		}
		if (canSelectMultiple)
		{
			mMultipleSelect.Clear();
		}
		else
		{
			SelectItemSlot(targetSelect);
		}
		mChooseAll = false;
		DragFinished();
		if (m_template != null)
		{
			RectTransform component = GetComponent<RectTransform>();
			RectTransform component2 = m_template.GetComponent<RectTransform>();
			if (component != null && component2 != null)
			{
				VerticalLayoutGroup component3 = GetComponent<VerticalLayoutGroup>();
				HorizontalLayoutGroup component4 = GetComponent<HorizontalLayoutGroup>();
				GridLayoutGroup component5 = GetComponent<GridLayoutGroup>();
				if (component4 != null)
				{
					component.sizeDelta = new Vector2((float)(component4.padding.left + component4.padding.right) + (component4.spacing + component2.rect.width) * (float)targetCount, 0f);
				}
				else if (component3 != null)
				{
					component.sizeDelta = new Vector2(0f, (float)(component3.padding.top + component3.padding.bottom) + (component3.spacing + component2.rect.height) * (float)targetCount);
				}
				else if (component5 != null)
				{
					num = ((num % component5.constraintCount == 0) ? (num / component5.constraintCount) : (num / component5.constraintCount + 1));
					if (component5.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
					{
						component.sizeDelta = new Vector2(0f, (float)(component5.padding.top + component5.padding.bottom) + (component5.spacing.y + component5.cellSize.y) * (float)num);
					}
					else if (component5.constraint == GridLayoutGroup.Constraint.FixedRowCount)
					{
						component.sizeDelta = new Vector2((float)(component5.padding.left + component5.padding.right) + (component5.spacing.x + component5.cellSize.x) * (float)num, 0f);
					}
				}
			}
		}
		CalcItems();
		yield return null;
		if (!(this == null))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}
	}

	private IEnumerator CreateItemsRoutine()
	{
		yield return null;
	}

	public void SelectMultipleSlot(List<UIItemSlot> selects)
	{
		if (selects == null)
		{
			return;
		}
		for (int i = 0; i < selects.Count; i++)
		{
			if (!mMultipleSelect.Contains(selects[i]))
			{
				mMultipleSelect.AddLast(selects[i]);
				selects[i].IsSelected = true;
			}
		}
	}

	public void RemoveMultipleSlot(List<UIItemSlot> selects)
	{
		if (selects == null)
		{
			return;
		}
		for (int i = 0; i < selects.Count; i++)
		{
			if (mMultipleSelect.Contains(selects[i]))
			{
				mMultipleSelect.Remove(selects[i]);
				selects[i].IsSelected = false;
			}
		}
	}

	public void SelectItemSlot(UIItemSlot selectItem, bool notifyMsg = true)
	{
		if (canSelectMultiple)
		{
			if (mMultipleSelect.Contains(selectItem))
			{
				mMultipleSelect.Remove(selectItem);
				selectItem.IsSelected = false;
			}
			else
			{
				mMultipleSelect.AddLast(selectItem);
				selectItem.IsSelected = true;
			}
			if (_OnSelect != null)
			{
				_OnSelect(selectItem);
			}
			return;
		}
		UIItemSlot selectItem2 = SelectItem;
		if (SelectItem != selectItem)
		{
			if (SelectItem != null)
			{
				SelectItem.IsSelected = false;
			}
			SelectItem = selectItem;
			if (SelectItem != null && !SelectItem.CanSelect())
			{
				SelectItem = null;
			}
			if (SelectItem != null)
			{
				SelectIndex = selectItem.nIndex;
				SelectItem.IsSelected = true;
			}
		}
		else
		{
			SelectItem = selectItem;
			if (SelectItem != null)
			{
				SelectIndex = selectItem.nIndex;
				SelectItem.IsSelected = true;
			}
			else
			{
				SelectIndex = -1;
			}
		}
		if (notifyMsg)
		{
			if (_OnSelectChange != null)
			{
				_OnSelectChange(SelectItem, selectItem2);
			}
			if (_OnSelect != null)
			{
				_OnSelect(SelectItem);
			}
		}
	}

	public void SelectItemSlot1(UIItemSlot selectItem)
	{
		if (canSelectMultiple)
		{
			if (mMultipleSelect.Contains(selectItem))
			{
				mMultipleSelect.Remove(selectItem);
				selectItem.IsSelected = false;
			}
			else
			{
				mMultipleSelect.AddLast(selectItem);
				selectItem.IsSelected = true;
			}
			return;
		}
		UIItemSlot selectItem2 = SelectItem;
		if (SelectItem != null)
		{
			SelectItem.IsSelected = false;
		}
		SelectItem = selectItem;
		if (SelectItem != null && !SelectItem.CanSelect())
		{
			SelectItem = null;
		}
		if (SelectItem != null)
		{
			SelectIndex = selectItem.nIndex;
			SelectItem.IsSelected = true;
		}
		if (_OnSelectChange != null)
		{
			_OnSelectChange(SelectItem, selectItem2);
		}
	}

	public bool SelectItemSlot(int itemSlotIndex)
	{
		if (itemSlotIndex < 0)
		{
			return false;
		}
		List<UIItemSlot> itemSlots = GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			if (itemSlots[i].CanSelect() && itemSlots[i].nIndex == itemSlotIndex)
			{
				SelectItemSlot(itemSlots[i], notifyMsg: false);
				return true;
			}
		}
		return false;
	}

	public bool SelectAutoItemSlot()
	{
		List<UIItemSlot> itemSlots = GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			if (itemSlots[i].CanSelect())
			{
				itemSlots[i].OnClickItemWithoutSound();
				return true;
			}
		}
		return false;
	}

	public void SelectItemSlotWithData(UIItemData itemData, bool notifyMsg = true)
	{
		List<UIItemSlot> itemSlots = GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			if (itemSlots[i].gameObject.activeSelf && itemSlots[i].GetItemData<UIItemData>() == itemData)
			{
				SelectItemSlot(itemSlots[i], notifyMsg);
				break;
			}
		}
	}

	public void AutoScrollWithContraint(int indexItem)
	{
	}

	public void Dirty()
	{
		List<UIItemSlot> itemSlots = GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			itemSlots[i].UpdataData();
			itemSlots[i].Dirty(isRightNow: true);
		}
	}

	public void ChooseAll()
	{
		if (!mChooseAll)
		{
			mMultipleSelect.Clear();
			List<UIItemSlot> itemSlots = GetItemSlots();
			for (int i = 0; i < itemSlots.Count && i < 50; i++)
			{
				if (!mMultipleSelect.Contains(itemSlots[i]))
				{
					mMultipleSelect.AddLast(itemSlots[i]);
					itemSlots[i].IsSelected = true;
				}
			}
		}
		else
		{
			mMultipleSelect.Clear();
			List<UIItemSlot> itemSlots2 = GetItemSlots();
			for (int j = 0; j < itemSlots2.Count; j++)
			{
				itemSlots2[j].IsSelected = false;
			}
		}
		mChooseAll = !mChooseAll;
	}

	public void ShowChoose()
	{
	}

	private void DragFinished()
	{
	}

	public void InitPos(bool isImmi = false)
	{
		_ = m_scrollView == null;
	}

	public void TargetSelectPos()
	{
		if (!(SelectItem == null))
		{
			BoxCollider[] componentsInChildren = SelectItem.GetComponentsInChildren<BoxCollider>(includeInactive: true);
			if (componentsInChildren.Length != 0)
			{
				Vector3 vector = componentsInChildren[0].transform.TransformPoint(componentsInChildren[0].center - componentsInChildren[0].size / 2f);
				Vector3 vector2 = componentsInChildren[0].transform.TransformPoint(componentsInChildren[0].center + componentsInChildren[0].size / 2f) - vector;
				_ = vector + vector2.x * new Vector3(1f, 0f, 0f);
				_ = vector + vector2.y * new Vector3(0f, 1f, 0f);
			}
		}
	}

	public void ChooseFirst()
	{
		List<UIItemSlot> itemSlots = GetItemSlots();
		if (itemSlots.Count > 0)
		{
			itemSlots[0].OnClickItemWithoutSound();
		}
	}

	public void LongPressItemSlot(UIItemSlot longPressItem, bool notifyMsg = true)
	{
		UIItemSlot oldLongPressed = mLongPress;
		if (mLongPress != longPressItem)
		{
			mLongPressIndex = -1;
			if (mLongPress != null)
			{
				mLongPress.IsLongPressed = false;
			}
			mLongPress = longPressItem;
			if (mLongPress != null && !mLongPress.CanLongPress())
			{
				mLongPress = null;
			}
			if (mLongPress != null)
			{
				mLongPress.IsLongPressed = true;
				mLongPressIndex = mLongPress.nIndex;
			}
		}
		else if (mLongPress != null)
		{
			mLongPress.IsLongPressed = true;
			mLongPressIndex = mLongPress.nIndex;
		}
		else
		{
			mLongPressIndex = -1;
		}
		if (notifyMsg)
		{
			if (_OnLongPressChange != null)
			{
				_OnLongPressChange(mLongPress, oldLongPressed);
			}
			if (_OnLongPress != null)
			{
				_OnLongPress(mLongPress);
			}
		}
	}

	public void OnShowLeft()
	{
		OnShowLeftOrRight(mbShowLeft: true);
	}

	public void OnShowRight()
	{
		OnShowLeftOrRight(mbShowLeft: false);
	}

	private void OnShowLeftOrRight(bool mbShowLeft)
	{
		if (m_scrollView == null)
		{
			return;
		}
		int num = 0;
		HorizontalLayoutGroup component = GetComponent<HorizontalLayoutGroup>();
		GridLayoutGroup component2 = GetComponent<GridLayoutGroup>();
		if (component != null && component2 == null)
		{
			num = DataProvider.Count;
		}
		else if (component2 != null && component == null)
		{
			num = ((DataProvider.Count % component2.constraintCount == 0) ? (DataProvider.Count / component2.constraintCount) : (DataProvider.Count / component2.constraintCount + 1));
		}
		if (num == 0 || num <= maxViewCount)
		{
			return;
		}
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
		float horizontalNormalizedPosition = m_scrollView.horizontalNormalizedPosition;
		horizontalNormalizedPosition = Mathf.Min(Mathf.Max(0f, horizontalNormalizedPosition), 1f);
		for (int i = 0; i < num; i++)
		{
			if (!(horizontalNormalizedPosition >= (float)i / (float)num) || !(horizontalNormalizedPosition <= (float)(i + 1) / (float)num))
			{
				continue;
			}
			float num2 = 0f;
			float num3 = 0f;
			if (component != null && component2 == null)
			{
				List<UIItemSlot> itemSlots = GetItemSlots();
				if (itemSlots.Count > 0)
				{
					num2 = itemSlots[0].GetComponent<RectTransform>().sizeDelta.x;
				}
				num3 = num2 + GetComponent<HorizontalLayoutGroup>().spacing;
			}
			else if (component2 != null && component == null)
			{
				num2 = component2.cellSize.x;
				num3 = num2 + component2.spacing.x;
			}
			float num4 = GetComponent<RectTransform>().rect.width - m_scrollView.GetComponent<RectTransform>().rect.width;
			horizontalNormalizedPosition = ((!mbShowLeft) ? (horizontalNormalizedPosition + num3 / num4) : (horizontalNormalizedPosition - num3 / num4));
			if (Mathf.Abs(horizontalNormalizedPosition - 0f) < 0.025f)
			{
				horizontalNormalizedPosition = 0f;
			}
			if (Mathf.Abs(horizontalNormalizedPosition - 1f) < 0.025f)
			{
				horizontalNormalizedPosition = 1f;
			}
			horizontalNormalizedPosition = Mathf.Min(Mathf.Max(0f, horizontalNormalizedPosition), 1f);
			m_scrollView.horizontalNormalizedPosition = horizontalNormalizedPosition;
			break;
		}
	}

	public void OnShowUp()
	{
		OnShowUpOrDown(mbShowDown: false);
	}

	public void OnShowDown()
	{
		OnShowUpOrDown(mbShowDown: true);
	}

	private void OnShowUpOrDown(bool mbShowDown)
	{
		if (m_scrollView == null)
		{
			return;
		}
		int num = 0;
		VerticalLayoutGroup component = GetComponent<VerticalLayoutGroup>();
		GridLayoutGroup component2 = GetComponent<GridLayoutGroup>();
		if (component != null && component2 == null)
		{
			num = DataProvider.Count;
		}
		else if (component2 != null && component == null)
		{
			num = ((DataProvider.Count % component2.constraintCount == 0) ? (DataProvider.Count / component2.constraintCount) : (DataProvider.Count / component2.constraintCount + 1));
		}
		if (num == 0 || num <= maxViewCount)
		{
			return;
		}
		float verticalNormalizedPosition = m_scrollView.verticalNormalizedPosition;
		verticalNormalizedPosition = Mathf.Min(Mathf.Max(0f, verticalNormalizedPosition), 1f);
		for (int i = 0; i < num; i++)
		{
			if (!(1f - verticalNormalizedPosition >= (float)i / (float)num) || !(1f - verticalNormalizedPosition <= (float)(i + 1) / (float)num))
			{
				continue;
			}
			float num2 = 0f;
			float num3 = 0f;
			if (component != null && component2 == null)
			{
				List<UIItemSlot> itemSlots = GetItemSlots();
				if (itemSlots.Count > 0)
				{
					num2 = itemSlots[0].GetComponent<RectTransform>().sizeDelta.y;
				}
				num3 = num2 + GetComponent<VerticalLayoutGroup>().spacing;
			}
			else if (component2 != null && component == null)
			{
				num2 = component2.cellSize.y;
				num3 = num2 + component2.spacing.y;
			}
			float num4 = GetComponent<RectTransform>().rect.height - m_scrollView.GetComponent<RectTransform>().rect.height;
			verticalNormalizedPosition = ((!mbShowDown) ? (verticalNormalizedPosition + num3 / num4) : (verticalNormalizedPosition - num3 / num4));
			if (Mathf.Abs(verticalNormalizedPosition - 0f) < 0.025f)
			{
				verticalNormalizedPosition = 0f;
			}
			if (Mathf.Abs(verticalNormalizedPosition - 1f) < 0.025f)
			{
				verticalNormalizedPosition = 1f;
			}
			verticalNormalizedPosition = Mathf.Min(Mathf.Max(0f, verticalNormalizedPosition), 1f);
			m_scrollView.verticalNormalizedPosition = verticalNormalizedPosition;
			break;
		}
	}

	public void HoriAnchorAtIndexItem(int index, bool mbkeyboradAnchor = false)
	{
		if (m_scrollView == null)
		{
			return;
		}
		float width = base.transform.GetChild(index).GetComponent<UIItemSlot>().GetComponent<RectTransform>()
			.rect.width;
		float num = 0f;
		HorizontalLayoutGroup component = GetComponent<HorizontalLayoutGroup>();
		GridLayoutGroup component2 = GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			_ = component.spacing;
			_ = component.padding.left;
			num = ((!mbkeyboradAnchor) ? ((float)component.padding.left + (float)index * (width + component.spacing)) : ((float)component.padding.left + (float)(index + 1) * (width + component.spacing)));
		}
		else if (component2 != null)
		{
			_ = component2.spacing;
			_ = component2.padding.left;
			num = ((!mbkeyboradAnchor) ? ((float)component2.padding.left + (float)index * (width + component2.spacing.x)) : ((float)component2.padding.left + (float)(index + 1) * (width + component2.spacing.x)));
		}
		float width2 = GetComponent<RectTransform>().rect.width;
		Mask component3 = m_scrollView.viewport.GetComponent<Mask>();
		if (!(component3 != null))
		{
			return;
		}
		float width3 = component3.GetComponent<RectTransform>().rect.width;
		float num2 = width2 - width3;
		float num3 = 0f;
		num3 = ((!mbkeyboradAnchor) ? num : ((num > width3) ? (num - width3) : 0f));
		float b = num3 / num2;
		b = Mathf.Min(Mathf.Max(0f, b), 1f);
		if (!mbkeyboradAnchor)
		{
			if (Mathf.Abs(b - 0f) < 0.025f)
			{
				b = 0f;
			}
			if (Mathf.Abs(b - 1f) < 0.025f)
			{
				b = 1f;
			}
		}
		m_scrollView.horizontalNormalizedPosition = b;
	}

	public void VertAnchorAtIndexItem(int index, bool mbkeyboradAnchor = false)
	{
		if (m_scrollView == null)
		{
			return;
		}
		float height = base.transform.GetChild(index).GetComponent<UIItemSlot>().GetComponent<RectTransform>()
			.rect.height;
		float num = 0f;
		VerticalLayoutGroup component = GetComponent<VerticalLayoutGroup>();
		GridLayoutGroup component2 = GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			_ = component.spacing;
			_ = component.padding.top;
			num = ((!mbkeyboradAnchor) ? ((float)component.padding.top + (float)index * (height + component.spacing)) : ((float)component.padding.top + (float)(index + 1) * (height + component.spacing)));
		}
		else if (component2 != null)
		{
			_ = component2.spacing;
			_ = component2.padding.top;
			num = ((!mbkeyboradAnchor) ? ((float)component2.padding.top + (float)index * (height + component2.spacing.y)) : ((float)component2.padding.top + (float)(index + 1) * (height + component2.spacing.y)));
		}
		float height2 = GetComponent<RectTransform>().rect.height;
		Mask component3 = m_scrollView.viewport.GetComponent<Mask>();
		if (!(component3 != null))
		{
			return;
		}
		float height3 = component3.GetComponent<RectTransform>().rect.height;
		float num2 = height2 - height3;
		float num3 = 0f;
		num3 = ((!mbkeyboradAnchor) ? num : ((num > height3) ? (num - height3) : 0f));
		float b = 1f - num3 / num2;
		b = Mathf.Min(Mathf.Max(0f, b), 1f);
		if (!mbkeyboradAnchor)
		{
			if (Mathf.Abs(b - 0f) < 0.025f)
			{
				b = 0f;
			}
			if (Mathf.Abs(b - 1f) < 0.025f)
			{
				b = 1f;
			}
		}
		m_scrollView.verticalNormalizedPosition = b;
	}

	public void SwapSlot(int index1, int index2)
	{
		UIItemSlot slot = GetSlot(index1);
		UIItemSlot slot2 = GetSlot(index2);
		if (!(slot == null) && !(slot2 == null))
		{
			if (index1 < index2)
			{
				slot2.transform.SetSiblingIndex(index1);
				slot.transform.SetSiblingIndex(index2);
			}
			else
			{
				slot.transform.SetSiblingIndex(index2);
				slot2.transform.SetSiblingIndex(index1);
			}
			slot.nIndex = index2;
			slot2.nIndex = index1;
		}
	}

	public UIItemSlot GetSlot(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (index >= base.transform.childCount)
		{
			return null;
		}
		return base.transform.GetChild(index).GetComponent<UIItemSlot>();
	}

	public void OnSubmit(BaseEventData eventData)
	{
		if (SelectItem != null)
		{
			SelectItem.OnClickItem();
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		if (!eventData.IsLeftMove)
		{
			base.OnMove(eventData);
			return;
		}
		switch (eventData.moveDir)
		{
		case MoveDirection.Right:
			if ((m_InNavigationMode & Navigation.Mode.Horizontal) != Navigation.Mode.None)
			{
				SelectItemSlot(SelectIndex + 1);
			}
			break;
		case MoveDirection.Up:
			if ((m_InNavigationMode & Navigation.Mode.Vertical) != Navigation.Mode.None)
			{
				SelectItemSlot(SelectIndex - 1);
			}
			break;
		case MoveDirection.Left:
			if ((m_InNavigationMode & Navigation.Mode.Horizontal) != Navigation.Mode.None)
			{
				SelectItemSlot(SelectIndex - 1);
			}
			break;
		case MoveDirection.Down:
			if ((m_InNavigationMode & Navigation.Mode.Vertical) != Navigation.Mode.None)
			{
				SelectItemSlot(SelectIndex + 1);
			}
			break;
		}
	}

	public override bool ProcessSelectableKey(SelectableKeyCode code)
	{
		if (SelectItem == null)
		{
			return false;
		}
		Selectable component = SelectItem.GetComponent<Selectable>();
		if (component != null)
		{
			return component.ProcessSelectableKey(code);
		}
		return false;
	}
}
