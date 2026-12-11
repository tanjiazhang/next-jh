using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class JingJieActiveConditionItemSlot : UIItemSlot
{
	public JingJieActiveConditionItemData itemData;

	public TextMeshProUGUI m_jingjieText;

	public Image icon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingJieActiveConditionItemData>();
		if (itemData != null)
		{
			string iconName = "";
			switch (itemData.activeCondType)
			{
			case ActiveCondType.JingMai:
				iconName = "cond_jingmai";
				m_jingjieText.SetLocalText(string.Format(LocalString.activejingmai, itemData.value));
				break;
			case ActiveCondType.WuZang:
				iconName = "cond_wuzang";
				m_jingjieText.SetLocalText(string.Format(LocalString.activewuzang, itemData.value));
				break;
			case ActiveCondType.Item:
				iconName = "cond_danyao";
				m_jingjieText.SetLocalText(ItemPrototype.GetNameStr(itemData.id, mbUseQuaColor: true, ColorType.XJ) + "*" + itemData.value);
				break;
			case ActiveCondType.Attri:
				iconName = "cond_attri";
				m_jingjieText.SetLocalText(LocalStringArray.m_AttrName[itemData.id] + "*" + itemData.value);
				break;
			case ActiveCondType.MiJi:
				iconName = "cond_miji";
				m_jingjieText.SetLocalText(LocalString.book + ":" + ItemPrototype.GetNameStr(itemData.id, mbUseQuaColor: true, ColorType.XJ));
				break;
			}
			icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_JING_JIE, iconName);
			icon.GetComponent<Image>().SetNativeSize();
		}
	}
}
