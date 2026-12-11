using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailRoleItemSlot : MonoBehaviour
{
	public MailView m_mailView;

	public MailRoleItemData itemData;

	public Image icon;

	public GameObject gbTip;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI typeText;

	public TextMeshProUGUI relationText;

	public TextMeshProUGUI tipUnReadCountText;

	public Image img_Bg;

	public Color[] color_Name;

	public Color[] color_Type;

	public Color[] color_Relation;

	public Sprite[] sp_Bg;

	public Button btn;

	public NpcEntity npcEntity => WorldManager.Instance.GetEntity(itemData.guid, mbFromUI: true) as NpcEntity;

	public bool isSelect => m_mailView.curSelectedNpcGuid == itemData.guid;

	public void OnInit(MailRoleItemData _itemData)
	{
		itemData = _itemData;
		Refresh();
	}

	public void Refresh()
	{
		if (!WorldManager.Instance.IsPlayer(itemData.guid) && npcEntity != null)
		{
			img_Bg.sprite = sp_Bg[isSelect ? 1 : 0];
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD_MAIL, npcEntity.GetHeadIcon().ToString());
			nameText.SetLocalText(npcEntity.GetNpcName());
			nameText.color = color_Name[isSelect ? 1 : 0];
			typeText.color = color_Type[isSelect ? 1 : 0];
			typeText.SetLocalText(RelationShipManager.Instance.GetTypeDes(RelationShipManager.Instance.GetNpcRelationByGuid(itemData.guid, WorldManager.Instance.m_PlayerEntity.guid)));
			relationText.color = color_Relation[isSelect ? 1 : 0];
			relationText.SetLocalText(RelationShipManager.Instance.GetHaoGanDescription(itemData.guid));
			int mailUnReadCount = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailUnReadCount(itemData.guid);
			gbTip.SetActive(mailUnReadCount > 0);
			tipUnReadCountText.SetLocalText(mailUnReadCount.ToString());
		}
	}

	public void OnSelected()
	{
		if (itemData != null && m_mailView != null)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcLingJun(itemData.guid))
			{
				WorldManager.Instance.m_PlayerEntity.m_MailManager.ResetLingJunMail();
			}
			m_mailView.OnRefreshCenter(itemData.guid);
		}
	}
}
