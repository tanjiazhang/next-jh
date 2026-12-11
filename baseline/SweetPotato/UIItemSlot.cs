using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato;

public class UIItemSlot : DirtyNode, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public Image mSelectSprite;

	public bool instantTween = true;

	[HideInInspector]
	public int nIndex = -1;

	private UIItemData nItemData;

	public UIItemGrid mItemGrid;

	private bool m_isSelected;

	private bool m_isLongPressed;

	public bool IsSelected
	{
		get
		{
			return m_isSelected;
		}
		set
		{
			if (m_isSelected != value)
			{
				if (value)
				{
					OnSelected();
				}
				else
				{
					OnDeselected();
				}
			}
			else if (value)
			{
				OnSelected();
			}
			m_isSelected = value;
		}
	}

	public bool IsLongPressed
	{
		get
		{
			return m_isLongPressed;
		}
		set
		{
			if (m_isLongPressed != value)
			{
				if (value)
				{
					OnLongPressed();
				}
				else
				{
					UnLongPressed();
				}
			}
			else if (value)
			{
				OnLongPressed();
			}
			m_isLongPressed = value;
		}
	}

	public T GetItemData<T>() where T : UIItemData
	{
		return nItemData as T;
	}

	protected virtual void Awake()
	{
		if (mSelectSprite != null)
		{
			mSelectSprite.gameObject.SetActive(value: false);
		}
	}

	public void SetItemGrid(UIItemGrid itemGrid)
	{
		IsSelected = false;
		IsLongPressed = false;
		mItemGrid = itemGrid;
	}

	protected override void OnReset()
	{
		if (nIndex <= -1 || mItemGrid == null || mItemGrid.DataProvider == null || nIndex >= mItemGrid.DataProvider.Count)
		{
			nItemData = null;
			base.gameObject.SetActive(value: false);
		}
		else if (mItemGrid.DataProvider != null)
		{
			nItemData = mItemGrid.DataProvider[nIndex];
		}
	}

	public void UpdataData()
	{
		if (mItemGrid != null && mItemGrid.DataProvider != null && nIndex < mItemGrid.DataProvider.Count)
		{
			nItemData = mItemGrid.DataProvider[nIndex];
		}
	}

	public void SetItemData(UIItemData itemData)
	{
		nItemData = itemData;
	}

	protected virtual void OnDeselected()
	{
		if (mSelectSprite != null)
		{
			mSelectSprite.gameObject.SetActive(value: false);
		}
	}

	protected virtual void OnSelected()
	{
		if (mSelectSprite != null && base.gameObject.activeSelf && base.gameObject.transform.parent.gameObject.activeSelf)
		{
			mSelectSprite.gameObject.SetActive(value: true);
		}
	}

	protected virtual void UnLongPressed()
	{
	}

	protected virtual void OnLongPressed()
	{
	}

	public virtual bool CanSelect()
	{
		return true;
	}

	public virtual bool CanLongPress()
	{
		return true;
	}

	public virtual void OnClickItem()
	{
		UIItemGrid uIItemGrid = ((mItemGrid == null) ? base.gameObject.transform.parent.GetComponent<UIItemGrid>() : mItemGrid);
		if (uIItemGrid != null && uIItemGrid.clickDisable)
		{
			AudioController.PlayBtn("system_tongyongdj", mbOverlap: true);
			uIItemGrid.SelectItemSlot(this);
		}
	}

	public virtual void OnClickItemWithoutSound()
	{
		UIItemGrid component = base.gameObject.transform.parent.GetComponent<UIItemGrid>();
		if (component != null)
		{
			component.SelectItemSlot(this);
		}
	}

	public virtual void SelectItem()
	{
		UIItemGrid component = base.gameObject.transform.parent.GetComponent<UIItemGrid>();
		if (component != null)
		{
			component.SelectItemSlot1(this);
		}
	}

	public virtual void OnLongPressItem()
	{
		UIItemGrid component = base.gameObject.transform.parent.GetComponent<UIItemGrid>();
		if (component != null)
		{
			component.LongPressItemSlot(this);
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		UIItemGrid component = base.gameObject.transform.parent.GetComponent<UIItemGrid>();
		if (component != null)
		{
			AudioController.PlayBtn("system_tongyongdj", mbOverlap: true);
			component.SelectItemSlot(this);
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (!IsSelected)
		{
			OnDeselected();
		}
	}
}
