using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MailSendChatItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public MailView m_MailView;

	public MailSendChatItemData itemData;

	public GameObject gb0;

	public GameObject gb1;

	public TextMeshProUGUI descText0;

	public TextMeshProUGUI descText1;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MailSendChatItemData>();
		if (itemData != null)
		{
			gb0.SetActive(value: true);
			gb1.SetActive(value: false);
			descText0.SetLocalText(DataManager.GetStringLangById(itemData.stringId));
			descText1.SetLocalText(DataManager.GetStringLangById(itemData.stringId));
			VerticalLayoutGroup[] componentsInChildren = GetComponentsInChildren<VerticalLayoutGroup>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i].GetComponent<RectTransform>());
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(itemData.guid, MailType.MT_SENDMAIL, MailSubType.SEND_CHAT, itemData.stringId);
			if (m_MailView != null && m_MailView.gbSendChatPart != null)
			{
				m_MailView.gbSendChatPart.SetActive(value: false);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		gb0.SetActive(value: false);
		gb1.SetActive(value: true);
		VerticalLayoutGroup[] componentsInChildren = GetComponentsInChildren<VerticalLayoutGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i].GetComponent<RectTransform>());
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		gb0.SetActive(value: true);
		gb1.SetActive(value: false);
		VerticalLayoutGroup[] componentsInChildren = GetComponentsInChildren<VerticalLayoutGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i].GetComponent<RectTransform>());
		}
	}
}
