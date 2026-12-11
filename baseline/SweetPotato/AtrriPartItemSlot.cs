using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato;

public class AtrriPartItemSlot : UIItemSlot
{
	public Image itembg;

	public Image itemIcon;

	public Button btn;

	protected override void Awake()
	{
		itembg = base.gameObject.GetComponent<Image>();
		btn = base.gameObject.GetComponent<Button>();
		itemIcon = btn.transform.GetChildComponentRecursively<Image>("Icon");
		mSelectSprite = btn.transform.GetChildComponentRecursively<Image>("Select");
		btn.onClick.AddListener(base.OnClickItem);
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutComponnet orAddComponent = base.gameObject.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = OnPointerEnter;
			orAddComponent.On_MouseOut = OnPointerExit;
		}
		base.Awake();
	}

	public void EnableMouseHover()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			base.gameObject.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnPointerEnter;
			return;
		}
		PointerInOutComponnet orAddComponent = base.gameObject.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
	}

	protected override void OnReset()
	{
		base.OnReset();
		AtrriPartItemData itemData = GetItemData<AtrriPartItemData>();
		Image childComponentRecursively = btn.transform.GetChildComponentRecursively<Image>("quality");
		if (itemData == null || itemData.m_Item == null)
		{
			int equipType = ((nIndex > 0) ? 1 : 0);
			itemIcon.sprite = Tools.GetDefaultEquipSprite(nIndex);
			itemIcon.transform.localEulerAngles = Vector3.zero;
			if (!AppGame.Instance.m_MobileTest)
			{
				itembg.sprite = Tools.GetEquipBGByQua(equipType);
				return;
			}
			itemIcon.SetNativeSize();
			childComponentRecursively.SetActivate(active: false);
			if (nIndex == 0)
			{
				TextMeshProUGUI childComponentRecursively2 = btn.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
				if (childComponentRecursively2 != null)
				{
					childComponentRecursively2.SetLocalText("");
				}
			}
			return;
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			itembg.sprite = itemData.m_Item.IconBGEquip_NOS();
		}
		else
		{
			childComponentRecursively.SetActivate(active: true);
			if (childComponentRecursively != null)
			{
				childComponentRecursively.sprite = RoleBagItemListHolder.GetIconByQua(itemData.m_Item.m_Quality);
			}
			if (nIndex == 0)
			{
				itemIcon.transform.localEulerAngles = new Vector3(0f, 0f, -45f);
				(itemIcon.transform as RectTransform).sizeDelta = new Vector2(128f, 179.2f);
				TextMeshProUGUI childComponentRecursively3 = btn.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
				if (childComponentRecursively3 != null)
				{
					childComponentRecursively3.SetLocalText(itemData.m_Item.Name_NOS);
				}
			}
			else
			{
				(itemIcon.transform as RectTransform).sizeDelta = Vector2.one * ((nIndex >= 4 && nIndex <= 7) ? 100f : 116f);
			}
		}
		itemIcon.sprite = itemData.m_Item.Icon_NOS();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		AtrriPartItemData itemData = GetItemData<AtrriPartItemData>();
		if (itemData != null && itemData.m_Item != null)
		{
			CommonTipView.Instance.ShowItemDetailOnHover(itemData.m_Item, Input.mousePosition);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		AtrriPartItemData itemData = GetItemData<AtrriPartItemData>();
		if (itemData != null && itemData.m_Item != null)
		{
			CommonTipView.Instance.ShowItemDetailOnHover(null, Input.mousePosition);
		}
	}
}
