using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class QuestViewNeiRongItem : ScrollViewItem, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[HideInInspector]
	public TextMeshProUGUI m_NpcName;

	[HideInInspector]
	public TextMeshProUGUI m_NeiRongText;

	private bool m_MouseIn;

	[HideInInspector]
	public QuestViewNeiRongListAdapterModel questViewNeiRongListAdapterModel;

	public override void GetComponent()
	{
		base.GetComponent();
		if (m_NpcName == null)
		{
			m_NpcName = base.transform.FindChildCustom<TextMeshProUGUI>("NpcName");
		}
		if (m_NeiRongText == null)
		{
			m_NeiRongText = base.transform.FindChildCustom<TextMeshProUGUI>("NeiRongText");
		}
	}

	public override void Reset()
	{
		base.Reset();
		Dialoguelist data = GetData<Dialoguelist>();
		if (data != null)
		{
			if (data.nameid == 0L)
			{
				if (!string.IsNullOrEmpty(questViewNeiRongListAdapterModel.m_NpcName))
				{
					if (questViewNeiRongListAdapterModel.nameNpcId > 0)
					{
						m_NpcName.SetLocalText(DataManager.LinkNpc(questViewNeiRongListAdapterModel.m_NpcName, questViewNeiRongListAdapterModel.nameNpcId.ToString()) + ":");
					}
					else
					{
						m_NpcName.SetLocalText(questViewNeiRongListAdapterModel.m_NpcName + ":");
					}
				}
				else
				{
					m_NpcName.SetLocalText(LocalString.I2);
				}
			}
			else if (questViewNeiRongListAdapterModel.nameNpcId > 0)
			{
				m_NpcName.SetLocalText(DataManager.LinkNpc(Stringlang.GetStr(data.nameid), questViewNeiRongListAdapterModel.nameNpcId.ToString()) + ":");
			}
			else
			{
				m_NpcName.SetLocalText(Stringlang.GetStr(data.nameid) + ":");
			}
			if (data.chatsubtype == Dialoguelist.ChatSubType.talkLeft)
			{
				m_NpcName.SetLocalText(LocalString.I2);
			}
			DataManager.m_ReplaceIStr = questViewNeiRongListAdapterModel.m_ReplaceIStr;
			DataManager.m_ReplaceEStr = questViewNeiRongListAdapterModel.m_ReplaceEStr;
			DataManager.m_ReplaceAStr = questViewNeiRongListAdapterModel.m_ReplaceAStr;
			DataManager.m_ReplaceNStr = questViewNeiRongListAdapterModel.m_ReplaceNStr;
			string str = Stringlang.GetStr(data.id);
			m_NeiRongText.SetLocalText(DataManager.ParseString(null, DataManager.GetOrigStringLangByStr(str, replaceHuanHang: false)).Replace("|", "\r\n"));
			DataManager.m_ReplaceIStr = "";
			DataManager.m_ReplaceEStr = "";
			DataManager.m_ReplaceAStr = "";
			DataManager.m_ReplaceNStr = "";
		}
		else
		{
			string data2 = GetData<string>();
			if (data2 != null)
			{
				m_NpcName.SetLocalText("");
				m_NeiRongText.SetLocalText(data2.Replace("|", "\r\n"));
			}
		}
	}

	private void LateUpdate()
	{
		QuestViewNew.CheckTextLink(m_NeiRongText);
		QuestViewNew.CheckTextLink(m_NpcName);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.m_TextMeshLinkTip.HideTip();
		}
	}

	public void OnDisable()
	{
		CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.m_TextMeshLinkTip.HideTip();
		}
	}
}
