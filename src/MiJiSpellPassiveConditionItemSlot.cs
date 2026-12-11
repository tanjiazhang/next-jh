using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class MiJiSpellPassiveConditionItemSlot : UIItemSlot
{
	public MiJiSpellPassiveConditionItemData itemData;

	public Image icon;

	public TextMeshProUGUI conditionText;

	public TextMeshProUGUI curText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MiJiSpellPassiveConditionItemData>();
		if (itemData == null)
		{
			return;
		}
		NpcEntity npcEntity = null;
		npcEntity = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity : LearnViewNew.Instance.npcEntity);
		if (npcEntity != null)
		{
			string text = "";
			switch (itemData.activeCondType)
			{
			case ActiveCondType.JingMai:
				text = "passive_jingmai";
				conditionText.SetLocalText(LocalString.activejingmai, itemData.value);
				curText.SetLocalText(LocalString.activenum2, npcEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count);
				icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_MI_JI, text);
				break;
			case ActiveCondType.WuZang:
				text = "passive_jingmai";
				conditionText.SetLocalText(LocalString.activewuzang, itemData.value);
				curText.SetLocalText(LocalString.activenum3, npcEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count);
				icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_MI_JI, text);
				break;
			case ActiveCondType.Item:
				text = "passive_danyao";
				conditionText.SetLocalText(ItemPrototype.GetNameStr(itemData.id, mbUseQuaColor: true, ColorType.XJ) + "*" + itemData.value);
				curText.SetLocalText(LocalString.own3, WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemData.id));
				icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_MI_JI, text);
				break;
			case ActiveCondType.Attri:
				text = "passive_attri";
				conditionText.SetLocalText(LocalStringArray.m_AttrName[itemData.id] + "*" + itemData.value);
				curText.SetLocalText(LocalString.own3, npcEntity.m_AttriManager.GetAttriResult((AttriType)itemData.id));
				icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_MI_JI, text);
				break;
			case ActiveCondType.JingMaiNode:
				text = "cond_jingmai";
				conditionText.SetLocalText(LocalString.activate3, JingMai_node.GetNameStr(itemData.value), JingMai_node.GetJingMaiTypeName(itemData.value));
				curText.SetLocalText(npcEntity.m_JingMaiGraphMgr.IsNodeActive(itemData.value) ? LocalString.yiactive2 : LocalString.weiactive2);
				icon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, text);
				break;
			}
			icon.GetComponent<Image>().SetNativeSize();
		}
	}
}
