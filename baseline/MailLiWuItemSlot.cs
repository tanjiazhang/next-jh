using SweetPotato;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MailLiWuItemSlot : UIItemSlot
{
	public MailView m_mailView;

	public MailLiWuItemData itemData;

	public Image icon;

	public TextMeshProUGUI nameText;

	public Item m_Item;

	private new void Awake()
	{
		PointerInOutClickComponnet orAddComponent = base.gameObject.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = OnMouseIn;
			return;
		}
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MailLiWuItemData>();
		if (itemData != null)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.id);
			m_Item = new Item();
			m_Item.Create(itemPrototype);
			icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			if (nameText != null)
			{
				nameText.SetLocalText((itemData.count == 0) ? "1" : itemData.count.ToString());
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (m_Item != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(m_Item, mbFromDaTing: true);
		}
	}
}
