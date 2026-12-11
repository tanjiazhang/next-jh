using System.Collections.Generic;
using SweetPotato;

public class TriggerTipManager
{
	public static Dictionary<int, TipItemTrigger> mTemplateList = new Dictionary<int, TipItemTrigger>();

	public static Dictionary<long, TipItemTrigger> AllTriggerTips = new Dictionary<long, TipItemTrigger>();

	public static void CheckTriggerID(TipItemTriggerType type, long id)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_TriggerTips.Contains(id))
		{
			return;
		}
		bool flag = false;
		AllTriggerTips.TryGetValue(id, out var value);
		if (value == null)
		{
			return;
		}
		switch (value.type)
		{
		case TipItemTriggerType.AddItem:
			flag = true;
			break;
		case TipItemTriggerType.KillUnit:
			flag = true;
			break;
		case TipItemTriggerType.AddMiji:
		{
			if (type == TipItemTriggerType.KillUnit)
			{
				return;
			}
			_ = value.triggerId;
			string str = Stringlang.GetStr(value.name);
			string str2 = Stringlang.GetStr(value.description);
			CommonTipView.Instance.MiJiTipView.OnShow(id, str, str2, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_TriggerTips.Add(id);
				int talkId2 = AllTriggerTips[id].talkId;
				if (talkId2 != 0)
				{
					Dialoguelist infoById3 = Dialoguelist.GetInfoById(talkId2);
					if (PlayerController.Instance.IsInSightCombat() && infoById3 != null)
					{
						(HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatView") as NpcAutoChatView).ShowAutoDialog(talkId2);
					}
					else
					{
						Dialoguelist infoById4 = Dialoguelist.GetInfoById(AllTriggerTips[id].talkId);
						(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(infoById4);
					}
				}
			});
			flag = true;
			return;
		}
		}
		if (flag)
		{
			WorldManager.Instance.m_PlayerEntity.m_TriggerTips.Add(id);
			int talkId = AllTriggerTips[id].talkId;
			Dialoguelist infoById = Dialoguelist.GetInfoById(talkId);
			if (PlayerController.Instance.IsInSightCombat() && infoById != null)
			{
				(HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatView") as NpcAutoChatView).ShowAutoDialog(talkId);
				return;
			}
			Dialoguelist infoById2 = Dialoguelist.GetInfoById(AllTriggerTips[id].talkId);
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(infoById2);
		}
	}
}
