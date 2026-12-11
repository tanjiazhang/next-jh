using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ShangChengShiChuanSlot : MonoBehaviour
{
	public RectTransform m_RectTransform;

	public Image m_ItemBg;

	public Image m_ItemIcon;

	public ShangChengPrototype m_ShangChengPrototype;

	public void SetData(ShangChengPrototype prototype)
	{
		m_ItemIcon.SetActivate(active: true);
		m_ShangChengPrototype = prototype;
		if (prototype == null)
		{
			m_ItemIcon.SetActivate(active: false);
			m_ItemBg.sprite = Tools.GetIconByQua(3);
			return;
		}
		m_RectTransform = GetComponent<RectTransform>();
		m_ItemBg.sprite = Tools.GetIconByQua(prototype.quality);
		m_ItemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, prototype.icon);
		this.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
		};
	}

	public int GetShangChengProtetypeID()
	{
		if (m_ShangChengPrototype != null)
		{
			return m_ShangChengPrototype.id;
		}
		return 0;
	}
}
