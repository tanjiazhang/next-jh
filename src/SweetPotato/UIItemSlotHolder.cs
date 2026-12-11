using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SweetPotato;

public class UIItemSlotHolder : CellViewsHolder, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public IItemGrid Adapter;

	public GameObject selectImage;

	public bool IsSelected
	{
		get
		{
			if (ItemData != null)
			{
				return ItemData.m_Select;
			}
			return false;
		}
		set
		{
			if (ItemData == null)
			{
				return;
			}
			if (ItemData.m_Select != value)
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
			ItemData.m_Select = value;
		}
	}

	public UIItemData ItemData { get; set; }

	public T GetItemData<T>() where T : UIItemData
	{
		return ItemData as T;
	}

	public virtual void UpdateFromModel(UIItemData model)
	{
	}

	public virtual void OnClickItem()
	{
		Adapter.SelectHolder(ItemIndex);
	}

	protected virtual void OnDeselected()
	{
		if (selectImage != null)
		{
			selectImage.gameObject.SetActive(value: false);
		}
	}

	protected virtual void OnSelected()
	{
		if (selectImage != null)
		{
			selectImage.gameObject.SetActive(value: true);
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		OnSelected();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		OnDeselected();
	}
}
