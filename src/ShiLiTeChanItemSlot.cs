using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShiLiTeChanItemSlot : UIItemSlot
{
	public Image img_Icon;

	public Image img_Quality;

	public Sprite[] sp_Quality;

	public TextMeshProUGUI txt_Count;

	private ShiLiTeChanItemData m_Data;

	private Item m_Item;

	private new void Awake()
	{
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(m_Item);
			};
			return;
		}
		orAddComponent.On_MouseIn = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ShowQuestRewardItem(m_Item);
		};
		orAddComponent.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).HideQuestRewardItem();
		};
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_Data = GetItemData<ShiLiTeChanItemData>();
		m_Item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(m_Data.itemId);
		m_Item.Create(itemPrototype);
		img_Icon.sprite = ItemPrototype.GetIcon(m_Data.itemId);
		img_Quality.sprite = sp_Quality[m_Item.m_Quality];
		txt_Count.SetLocalText(m_Data.count.ToString());
	}
}
