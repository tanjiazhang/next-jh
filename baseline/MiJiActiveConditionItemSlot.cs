using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiActiveConditionItemSlot : UIItemSlot
{
	public MiJiActiveConditionItemData itemData;

	public TextMeshProUGUI m_nameText;

	public TextMeshProUGUI m_curText;

	public Image condIcon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MiJiActiveConditionItemData>();
		if (itemData == null)
		{
			return;
		}
		condIcon.gameObject.SetActive(value: false);
		m_nameText.gameObject.SetActive(value: true);
		m_curText.gameObject.SetActive(value: true);
		condIcon.gameObject.SetActive(value: true);
		condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, itemData.tiaojianIcon);
		switch (itemData.tiaojianIcon)
		{
		case "cond_danyao":
			m_nameText.SetLocalText(ItemPrototype.GetNameStr(itemData.itemId, mbUseQuaColor: false) + ":" + itemData.itemCount);
			m_curText.SetLocalText(itemData.mbMatch ? LocalString.yiown : LocalString.weiown);
			break;
		case "cond_gengu":
			if (itemData.jingJieNodeId >= 0)
			{
				m_nameText.SetLocalText(string.Format(LocalString.activate2, JingJie_node.GetNameStr(itemData.jingJieNodeId)));
				m_curText.SetLocalText(itemData.mbMatch ? LocalString.yiactive2 : LocalString.weiactive2);
			}
			else
			{
				m_nameText.SetLocalText(LocalStringArray.m_AttrName[(int)itemData.attriType] + ":" + itemData.attriValue);
				m_curText.SetLocalText(itemData.mbMatch ? LocalString.yiown : LocalString.weiown);
			}
			break;
		case "cond_jingmai":
			m_nameText.SetLocalText(string.Format(LocalString.activate3, JingMai_node.GetNameStr(itemData.jingMaiNodeId), JingMai_node.GetJingMaiTypeName(itemData.jingMaiNodeId)));
			m_curText.SetLocalText(itemData.mbMatch ? LocalString.yiactive2 : LocalString.weiactive2);
			break;
		case "cond_wuzang":
			m_nameText.SetLocalText(string.Format(LocalString.activate3, JingMai_node.GetNameStr(itemData.jingMaiNodeId), LocalString.wuzang2));
			m_curText.SetLocalText(itemData.mbMatch ? LocalString.yiactive2 : LocalString.weiactive2);
			break;
		}
		m_curText.color = (itemData.mbMatch ? new Color(0.6039216f, 23f / 85f, 9f / 85f) : new Color(0.36078432f, 0.36078432f, 0.36078432f));
	}
}
