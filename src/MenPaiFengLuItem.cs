using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiFengLuItem : MonoBehaviour
{
	public Image img_Icon;

	public Image img_Quality;

	public Sprite[] sp_Quality;

	public TextMeshProUGUI txt_Count;

	public Item m_Item;

	public MenPaiFengLuRewardsInfo info;

	private void Awake()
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

	public void OnInit(MenPaiFengLuRewardsInfo _info)
	{
		this.SetActivate(active: true);
		info = _info;
		m_Item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(info.itemId);
		m_Item.Create(itemPrototype);
		OnRefresh();
	}

	public void OnRefresh()
	{
		img_Icon.sprite = ItemPrototype.GetIcon(m_Item.m_pProtoId);
		img_Quality.sprite = sp_Quality[m_Item.m_Quality];
		txt_Count.SetLocalText(info.count.ToString());
	}
}
