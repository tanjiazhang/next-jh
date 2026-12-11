using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ShangChengListItem : MonoBehaviour
{
	public RectTransform m_RectTransform;

	public Image m_Select;

	public Image m_ItemBg;

	public Image m_ItemIcon;

	public TextMeshProUGUI m_ItemName;

	public RectTransform m_Lock;

	public ShangChengPrototype m_ShangChengPrototype;

	public void SetData(ShangChengPrototype prototype)
	{
		m_Select.SetActivate(active: false);
		m_ShangChengPrototype = prototype;
		m_RectTransform = GetComponent<RectTransform>();
		m_ItemBg.sprite = Tools.GetIconByQua(prototype.quality);
		m_ItemIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, prototype.icon);
		m_ItemName.SetLocalText(Tools.GetQualityDes(prototype.quality, Stringlang.GetStr(prototype.name)));
		bool flag = Singleton<ShangChengManager>.Instance.IsUnLock(prototype.id);
		m_Lock.SetActivate(!flag);
		this.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			ShangChengView.Instance.SelectShangChengItem(this);
		};
	}

	public void Select()
	{
		m_Select.SetActivate(active: true);
	}

	public void UnSelect()
	{
		m_Select.SetActivate(active: false);
	}
}
