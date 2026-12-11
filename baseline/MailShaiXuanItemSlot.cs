using SweetPotato;
using TMPro;
using UnityEngine.EventSystems;

public class MailShaiXuanItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public MailView m_mailView;

	public MailShaiXuanItemData itemData;

	public TextMeshProUGUI nameText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MailShaiXuanItemData>();
		if (itemData == null)
		{
			return;
		}
		if (itemData.subtype == 999)
		{
			nameText.SetLocalText(LocalString.title_all);
			return;
		}
		switch (itemData.shaiXuanType)
		{
		case ShaiXuanType.HaoGan:
			if (itemData.subtype < 5)
			{
				nameText.SetLocalText(LocalStringArray.m_HaoGanDes[0, 4 - itemData.subtype].ToString());
			}
			else
			{
				nameText.SetLocalText(LocalStringArray.m_HaoGanDes[1, itemData.subtype - 4].ToString());
			}
			break;
		case ShaiXuanType.Gang:
			if (MenPai.GetInfoById(itemData.subtype) == null)
			{
				nameText.SetLocalText(LocalString.unknown2);
			}
			else
			{
				nameText.SetLocalText(MenPai.GetInfoById(itemData.subtype).name);
			}
			break;
		case ShaiXuanType.ShengFen:
			switch ((MailShenFenType)itemData.subtype)
			{
			case MailShenFenType.XiTongQingBao:
				nameText.SetLocalText(LocalString.chuanjian);
				break;
			case MailShenFenType.HaoYou:
				nameText.SetLocalText(LocalString.quality_2);
				break;
			}
			break;
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
			AudioController.PlayBtn("system_renwudian");
			if (m_mailView != null)
			{
				m_mailView.OnRefresh(itemData.shaiXuanType, itemData.subtype);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		AudioController.PlayBtn("system_renwudian", mbOverlap: true);
		mSelectSprite.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		mSelectSprite.gameObject.SetActive(value: false);
	}
}
