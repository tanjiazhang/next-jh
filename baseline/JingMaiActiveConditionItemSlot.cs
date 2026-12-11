using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiActiveConditionItemSlot : UIItemSlot
{
	public JingMaiActiveConditionItemData itemData;

	public TextMeshProUGUI m_nameText;

	public TextMeshProUGUI m_curText;

	public GameObject gb_1_liang;

	public GameObject gb_1_hui;

	public GameObject gb_2_liang;

	public GameObject gb_2_hui;

	public GameObject gb_3_liang;

	public GameObject gb_3_hui;

	public Image condIcon;

	public TextMeshProUGUI m_tipText;

	public TextMeshProUGUI m_tipTextCur;

	private NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiActiveConditionItemData>();
		if (itemData == null)
		{
			return;
		}
		gb_1_liang.SetActive(value: false);
		gb_1_hui.SetActive(value: false);
		gb_2_liang.SetActive(value: false);
		gb_2_hui.SetActive(value: false);
		gb_3_liang.SetActive(value: false);
		gb_3_hui.SetActive(value: false);
		condIcon.gameObject.SetActive(value: false);
		m_nameText.gameObject.SetActive(value: false);
		m_curText.gameObject.SetActive(value: false);
		m_tipText.gameObject.SetActive(value: false);
		if (Tools.IsStrAvailable(itemData.fixStr))
		{
			condIcon.gameObject.SetActive(value: true);
			m_tipText.gameObject.SetActive(value: true);
			condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_jingmai");
			m_tipText.SetLocalText(itemData.fixStr);
			int count = m_Entity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count;
			bool flag = count >= 6;
			m_tipTextCur.SetLocalText(string.Format(LocalString.activenum, count));
			m_tipTextCur.color = (flag ? new Color(76f / 85f, 46f / 51f, 58f / 85f) : new Color(0.6313726f, 0.6313726f, 0.6313726f));
			return;
		}
		JingMai_node infoById = JingMai_node.GetInfoById(itemData.jingmaiNodeId);
		if (infoById == null)
		{
			return;
		}
		switch ((JingMaiBigType)infoById.type)
		{
		case JingMaiBigType.JINGMAI_NORMAl:
			if (JingMai_node_pos.GetInfoById(itemData.jingmaiGroupId) != null)
			{
				bool flag4 = m_Entity.m_JingMaiGraphMgr.IsNodeActive(itemData.jingmaiNodeId);
				m_nameText.gameObject.SetActive(value: true);
				m_curText.gameObject.SetActive(value: true);
				m_nameText.SetLocalText(LocalString.jingmai3 + JingMai_node.GetNameStr(itemData.jingmaiNodeId));
				m_curText.SetLocalText(flag4 ? LocalString.yiactive2 : LocalString.weiactive2);
				m_curText.color = (flag4 ? new Color(76f / 85f, 46f / 51f, 58f / 85f) : new Color(0.6313726f, 0.6313726f, 0.6313726f));
				condIcon.gameObject.SetActive(value: true);
				condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_jingmai");
			}
			break;
		case JingMaiBigType.JINGMAI_WUZANG:
		{
			condIcon.gameObject.SetActive(value: true);
			if (itemData.itemId == 0)
			{
				m_tipText.gameObject.SetActive(value: true);
				condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_jingmai");
				m_tipText.SetLocalText(LocalString.active8jingmais);
				bool flag2 = m_Entity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count >= 8;
				m_tipTextCur.SetLocalText(flag2 ? LocalString.yiactive2 : LocalString.weiactive2);
				m_tipTextCur.color = (flag2 ? new Color(76f / 85f, 46f / 51f, 58f / 85f) : new Color(0.6313726f, 0.6313726f, 0.6313726f));
				break;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.itemId);
			if (itemPrototype != null)
			{
				switch ((ItemPrototype._CLASS)itemPrototype.type)
				{
				case ItemPrototype._CLASS.C_EQUIP:
					condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_gengu");
					m_nameText.SetLocalText(LocalString.zhuangbei2 + ItemPrototype.GetNameStr(itemData.itemId));
					break;
				case ItemPrototype._CLASS.C_MATERIAL:
					condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_danyao");
					m_nameText.SetLocalText(LocalString.daoju + ItemPrototype.GetNameStr(itemData.itemId));
					break;
				case ItemPrototype._CLASS.C_USEABLE:
					condIcon.sprite = Tools.GetIconSprite(IconType.IT_JING_MAI_NEW, "cond_miji");
					m_nameText.SetLocalText(LocalString.sucai + ItemPrototype.GetNameStr(itemData.itemId));
					break;
				}
				bool flag3 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemData.itemId, IncEqu: false) > 0;
				m_nameText.gameObject.SetActive(value: true);
				m_curText.gameObject.SetActive(value: true);
				m_curText.SetLocalText(flag3 ? LocalString.yiown : LocalString.weiown);
				m_curText.color = (flag3 ? new Color(76f / 85f, 46f / 51f, 58f / 85f) : new Color(0.6313726f, 0.6313726f, 0.6313726f));
			}
			break;
		}
		}
	}
}
