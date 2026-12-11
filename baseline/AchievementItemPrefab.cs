using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementItemPrefab : MonoBehaviour
{
	public Image bg;

	public Image icon;

	public TextMeshProUGUI txt_count;

	private Image quality;

	private Item m_item;

	public void OnRefresh(int itemID, int count)
	{
		Item item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemID);
		item.Create(itemPrototype);
		m_item = item;
		bg.sprite = Tools.GetIconByQua(item.m_Quality);
		icon.sprite = item.Icon_NOS();
		quality = base.transform.FindChildCustom<Image>("quality");
		if (quality != null)
		{
			quality.sprite = RoleBagItemListHolder.GetIconByQua(item.m_Quality);
		}
		txt_count.SetLocalText($"{count}");
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = OnMouseIn;
			orAddComponent.On_MouseOut = OnMouseOut;
		}
		else
		{
			orAddComponent.On_MouseClick = OnMouseIn;
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (m_item != null)
		{
			CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
			bool flag = false;
			if (!AppGame.Instance.m_MobileTest)
			{
				flag = GetComponentInParent<XiaYunLuView>() != null;
			}
			if (flag)
			{
				commonTipView?.ShowQuestRewardItem(m_item, new Vector2(-275f, -400f), mbFromDaTing: true);
			}
			else
			{
				commonTipView?.ShowQuestRewardItem(m_item, mbFromDaTing: true);
			}
		}
	}
}
