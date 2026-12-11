using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiActiveConditionItemSlot_mobile : UIItemSlot
{
	public MiJiActiveConditionItemData itemData;

	public MiJiSpellPassiveConditionItemData itemPassiveData;

	public TextMeshProUGUI m_nameText;

	public TextMeshProUGUI m_curText;

	public Image condIcon;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MiJiActiveConditionItemData>();
		itemPassiveData = GetItemData<MiJiSpellPassiveConditionItemData>();
		if (itemData == null && itemPassiveData == null)
		{
			return;
		}
		if (itemData != null)
		{
			m_nameText.gameObject.SetActive(value: true);
			m_curText.gameObject.SetActive(value: false);
			condIcon.gameObject.SetActive(value: false);
			condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, itemData.tiaojianIcon);
			switch (itemData.tiaojianIcon)
			{
			case "cond_danyao":
				m_nameText.SetLocalText(ItemPrototype.GetNameStr(itemData.itemId, mbUseQuaColor: false) + "X" + $"{itemData.itemCount}");
				break;
			case "cond_gengu":
				if (itemData.jingJieNodeId >= 0)
				{
					m_nameText.SetLocalText(string.Format(LocalString.activate2, JingJie_node.GetNameStr(itemData.jingJieNodeId)));
				}
				else
				{
					m_nameText.SetLocalText(LocalStringArray.m_AttrName[(int)itemData.attriType] + ":" + $"{itemData.attriValue}");
				}
				break;
			case "cond_jingmai":
				m_nameText.SetLocalText(string.Format(LocalString.activate3, JingMai_node.GetNameStr(itemData.jingMaiNodeId), JingMai_node.GetJingMaiTypeName(itemData.jingMaiNodeId)));
				break;
			case "cond_wuzang":
				m_nameText.SetLocalText(string.Format(LocalString.activate3, JingMai_node.GetNameStr(itemData.jingMaiNodeId), LocalString.wuzang2));
				break;
			}
			RefreshColor(itemData.mbMatch ? "#f0f0f0" : "#d65b5b");
			return;
		}
		NpcEntity npcEntity = null;
		npcEntity = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity : LearnViewNew.Instance.npcEntity);
		if (npcEntity != null)
		{
			bool flag = false;
			switch (itemPassiveData.activeCondType)
			{
			case ActiveCondType.JingMai:
				m_nameText.SetLocalText(string.Format(LocalString.activatejingmai, itemPassiveData.value, npcEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count));
				flag = itemPassiveData.value <= npcEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count;
				break;
			case ActiveCondType.WuZang:
				m_nameText.SetLocalText(string.Format(LocalString.activatewuzang, itemPassiveData.value, npcEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count));
				flag = itemPassiveData.value <= npcEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count;
				break;
			case ActiveCondType.Item:
				m_nameText.SetLocalText(string.Format(LocalString.own2, ItemPrototype.GetNameStr(itemPassiveData.id, mbUseQuaColor: true, ColorType.XJ), itemPassiveData.value, WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemPassiveData.id)));
				flag = itemPassiveData.value <= WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemPassiveData.id);
				break;
			case ActiveCondType.Attri:
				m_nameText.SetLocalText(string.Format(LocalString.own2, LocalStringArray.m_AttrName[itemPassiveData.id], itemPassiveData.value, npcEntity.m_AttriManager.GetAttriResult((AttriType)itemPassiveData.id)));
				flag = itemPassiveData.value <= npcEntity.m_AttriManager.GetAttriResult((AttriType)itemPassiveData.id);
				break;
			case ActiveCondType.JingMaiNode:
				m_nameText.SetLocalText(string.Format(LocalString.activateother, JingMai_node.GetNameStr(itemPassiveData.value), JingMai_node.GetJingMaiTypeName(itemPassiveData.value)));
				flag = npcEntity.m_JingMaiGraphMgr.IsNodeActive(itemPassiveData.value);
				break;
			}
			RefreshColor(flag ? "#f0f0f0" : "#d65b5b");
		}
	}

	private void RefreshColor(string colorStr)
	{
		ColorUtility.TryParseHtmlString(colorStr, out var color);
		m_curText.color = color;
		m_nameText.color = color;
	}
}
