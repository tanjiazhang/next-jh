using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FishLootItem : MonoBehaviour
{
	public Image bg;

	public Image icon;

	public Image quality;

	public TextMeshProUGUI m_name;

	public TextMeshProUGUI ratio;

	public ItemPrototype model;

	private Item m_Item;

	private void Start()
	{
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = OnMouseIn;
			return;
		}
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
	}

	private void OnMouseOut(PointerEventData obj)
	{
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (m_Item != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(m_Item, mbFromDaTing: true);
		}
	}

	public void OnInit(ItemPrototype model, int chance)
	{
		Item item = new Item();
		item.Create(model);
		m_Item = item;
		bg.sprite = Tools.GetIconByQua(item.m_Quality);
		icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, model.icon);
		if (quality != null)
		{
			quality.sprite = GetIconByQua(item.m_Quality);
		}
		m_name.SetLocalText(ItemPrototype.GetNameStr(model));
		ratio.SetLocalText(Tools.GetQualityDes(item.m_Quality, ((float)chance / 100f).ToString("0.0") + "%"));
	}

	public Sprite GetIconByQua(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG_mobile/背包品质";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}
}
