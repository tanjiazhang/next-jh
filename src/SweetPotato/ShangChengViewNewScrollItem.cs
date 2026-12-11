using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ShangChengViewNewScrollItem : MonoBehaviour
{
	public Image m_Bg;

	public Image m_select;

	public Image m_icon;

	public TextMeshProUGUI m_name;

	public Image m_typeIcon;

	public Image m_lock;

	public Image m_qiyong;

	public Image m_Quality;

	public ItemPrototype _Data;

	public Action<ShangChengViewNewScrollItem> onClickAction;

	public Item itemProxy;

	public int ShangChengType { get; private set; }

	private void Awake()
	{
		this.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClick();
		};
	}

	public void OnClick()
	{
		onClickAction?.Invoke(this);
	}

	public void SetData(ItemPrototype data, int type)
	{
		_Data = data;
		itemProxy = new Item();
		itemProxy.Create(data);
		ShangChengType = type;
		Refresh();
	}

	public static Sprite GetIconByQua(int quality)
	{
		string text = ((!AppGame.Instance.m_MobileTest) ? "Prefab/UISprite/UI_ItemBG/道具框-" : "Prefab/UISprite/UI_ItemBG_mobile/背包品质");
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public void Refresh()
	{
		m_typeIcon.sprite = itemProxy.WeaponTypeIcon_NOS();
		m_typeIcon.SetActivate(active: true);
		m_name.SetLocalText(itemProxy.Name_NOS);
		if (m_Quality != null)
		{
			m_Quality.sprite = GetIconByQua(itemProxy.m_Quality);
		}
		if (itemProxy.m_Quality < ShangChengViewNew.Instance.m_ListItemBg.Count)
		{
			m_Bg.sprite = ShangChengViewNew.Instance.m_ListItemBg[itemProxy.m_Quality];
		}
		else
		{
			m_Bg.sprite = ShangChengViewNew.Instance.m_ListItemBg[0];
		}
		if (itemProxy.Proto_NOS().subType == 9 || itemProxy.Proto_NOS().subType == 10)
		{
			m_icon.sprite = itemProxy.Icon_NOS();
		}
		else if (itemProxy.Proto_NOS().subType == 11)
		{
			m_icon.sprite = Tools.GetIconSprite(IconType.IT_Shangchengicon, itemProxy.Proto_NOS().miscvalue1.ToString());
		}
		else if (itemProxy.Proto_NOS().subType == 1 && itemProxy.Proto_NOS().type == 6)
		{
			m_icon.sprite = itemProxy.Icon_NOS();
			m_typeIcon.SetActivate(active: false);
		}
		else if (itemProxy.Proto_NOS().subType > 1 && itemProxy.Proto_NOS().subType <= 5 && itemProxy.Proto_NOS().type == 6)
		{
			m_icon.sprite = itemProxy.Icon_NOS();
			m_typeIcon.SetActivate(active: false);
		}
		else if (itemProxy.Proto_NOS().type == 6 && itemProxy.Proto_NOS().subType == 6)
		{
			m_icon.sprite = itemProxy.Icon_NOS();
			m_typeIcon.SetActivate(active: false);
		}
	}

	public void Select()
	{
		m_select.SetActivate(active: true);
	}

	public void UnSelect()
	{
		m_select.SetActivate(active: false);
	}

	public void Lock()
	{
		m_lock.SetActivate(active: true);
	}

	public void UnLock()
	{
		m_lock.SetActivate(active: false);
	}

	public void Use()
	{
		m_qiyong.SetActivate(active: true);
	}

	public void UnUse()
	{
		m_qiyong.SetActivate(active: false);
	}
}
