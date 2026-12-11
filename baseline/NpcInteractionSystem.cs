using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class NpcInteractionSystem : Singleton<NpcInteractionSystem>
{
	public NpcController InteractNPC { get; set; }

	public void OpenNpcInteractionView(NpcEntity npcEntity)
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPCINFO, "NpcInformationView") as NpcInformationView).OnInit(npcEntity);
	}

	public List<Dialoguelist> CombineRandomDialogue(List<int> randomTalks, NpcInteract.INTERACT_TYPE interactType, bool defaultTalk = false, bool ellipsis = false)
	{
		List<Dialoguelist> list = new List<Dialoguelist>();
		NpcEntity entity = InteractNPC.m_Entity;
		NpcPrototype npcPrototype = entity.m_NpcPrototype;
		switch (interactType)
		{
		case NpcInteract.INTERACT_TYPE.IT_TALK:
		{
			if (npcPrototype == null)
			{
				break;
			}
			NpcPrototypeBase npcPrototypeBase = entity.m_NpcPrototypeBase;
			int num2 = 1;
			if (!defaultTalk)
			{
				int[] popoId = npcPrototype.popoId;
				if (popoId == null || popoId.Length == 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError($"npcid={npcPrototype.id}未配置对话！！");
					}
				}
				else
				{
					num2 = popoId[Random.Range(0, popoId.Length)];
					if (num2 <= 0)
					{
						num2 = 1;
					}
				}
			}
			int[] array = ((!ellipsis) ? RandomTalk.GetRandomTalkByNpcPopid(num2) : null);
			if (array == null)
			{
				Dialoguelist dialoguelist5 = new Dialoguelist();
				dialoguelist5.id = Dialoguelist.virtualDialogueId++;
				dialoguelist5.chattype = 0;
				dialoguelist5.nameid = npcPrototype.nameId;
				if (!WorldManager.Instance.IsPlayer(dialoguelist5.nameid) && entity.IsRandomNpc())
				{
					dialoguelist5.nameid = -1L;
					dialoguelist5.npcId = entity.guid;
				}
				dialoguelist5.chatsubtype = Dialoguelist.ChatSubType.talkRight;
				dialoguelist5.chatlangid = 1000000L;
				dialoguelist5.nextid = 0L;
				dialoguelist5.moduleId = npcPrototypeBase.modelid;
				list.Add(dialoguelist5);
				return list;
			}
			for (int m = 0; m < array.Length; m++)
			{
				Dialoguelist dialoguelist6 = new Dialoguelist();
				dialoguelist6.id = Dialoguelist.virtualDialogueId++;
				list.Add(dialoguelist6);
			}
			for (int n = 0; n < list.Count; n++)
			{
				Dialoguelist dialoguelist7 = list[n];
				dialoguelist7.chattype = 0;
				dialoguelist7.nameid = ((array[n] < 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
				if (!WorldManager.Instance.IsPlayer(dialoguelist7.nameid) && entity.IsRandomNpc())
				{
					dialoguelist7.nameid = -1L;
					dialoguelist7.npcId = entity.guid;
				}
				dialoguelist7.chatsubtype = ((array[n] >= 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist7.chatlangid = Mathf.Abs(array[n]);
				dialoguelist7.nextid = ((n < array.Length - 1) ? list[n + 1].id : 0);
				dialoguelist7.moduleId = ((array[n] >= 0) ? npcPrototypeBase.modelid : 0);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_BAISHI:
		case NpcInteract.INTERACT_TYPE.IT_JIEYUAN:
		case NpcInteract.INTERACT_TYPE.IT_JIEYI:
		case NpcInteract.INTERACT_TYPE.IT_PRESENT:
		case NpcInteract.INTERACT_TYPE.IT_TATAKAIYI:
		case NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO:
		{
			for (int num3 = 0; num3 < randomTalks.Count; num3++)
			{
				Dialoguelist dialoguelist8 = new Dialoguelist();
				dialoguelist8.id = Dialoguelist.virtualDialogueId++;
				list.Add(dialoguelist8);
			}
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				Dialoguelist dialoguelist9 = list[num4];
				dialoguelist9.chattype = 0;
				dialoguelist9.nameid = ((num4 % 2 == 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
				if (entity.IsRandomNpc())
				{
					dialoguelist9.nameid = -1L;
					dialoguelist9.npcId = entity.guid;
				}
				dialoguelist9.chatsubtype = ((num4 % 2 != 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist9.chatlangid = randomTalks[num4];
				dialoguelist9.nextid = ((num4 < randomTalks.Count - 1) ? list[num4 + 1].id : 0);
				dialoguelist9.moduleId = ((num4 % 2 != 0) ? entity.m_NpcPrototypeBase.modelid : 0);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_ROB:
		case NpcInteract.INTERACT_TYPE.IT_TELEPORT:
		{
			for (int k = 0; k < randomTalks.Count; k++)
			{
				Dialoguelist dialoguelist3 = new Dialoguelist();
				dialoguelist3.id = Dialoguelist.virtualDialogueId++;
				list.Add(dialoguelist3);
			}
			for (int l = 0; l < list.Count; l++)
			{
				Dialoguelist dialoguelist4 = list[l];
				dialoguelist4.chattype = 0;
				dialoguelist4.nameid = ((l % 2 != 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
				if (entity.IsRandomNpc())
				{
					dialoguelist4.nameid = -1L;
					dialoguelist4.npcId = entity.guid;
				}
				dialoguelist4.chatsubtype = ((l % 2 == 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist4.chatlangid = randomTalks[l];
				dialoguelist4.nextid = ((l < randomTalks.Count - 1) ? list[l + 1].id : 0);
				dialoguelist4.moduleId = ((l % 2 == 0) ? entity.m_NpcPrototypeBase.modelid : 0);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_TIAOZHANXIAYUNLU:
		case NpcInteract.INTERACT_TYPE.IT_JoinMenPai:
		case NpcInteract.INTERACT_TYPE.IT_LeaveMenPai:
		{
			for (int num5 = 0; num5 < randomTalks.Count; num5++)
			{
				Dialoguelist dialoguelist10 = new Dialoguelist();
				dialoguelist10.id = Dialoguelist.virtualDialogueId++;
				list.Add(dialoguelist10);
			}
			for (int num6 = 0; num6 < list.Count; num6++)
			{
				int num7 = randomTalks[num6];
				Dialoguelist dialoguelist11 = list[num6];
				dialoguelist11.chattype = 0;
				dialoguelist11.nameid = ((num7 > 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
				if (entity.IsRandomNpc())
				{
					dialoguelist11.nameid = -1L;
					dialoguelist11.npcId = entity.guid;
				}
				dialoguelist11.chatsubtype = ((num7 <= 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist11.chatlangid = Mathf.Abs(randomTalks[num6]);
				dialoguelist11.nextid = ((num6 < randomTalks.Count - 1) ? list[num6 + 1].id : 0);
				dialoguelist11.moduleId = ((num7 <= 0) ? entity.m_NpcPrototypeBase.modelid : 0);
			}
			break;
		}
		default:
		{
			for (int i = 0; i < randomTalks.Count; i++)
			{
				Dialoguelist dialoguelist = new Dialoguelist();
				dialoguelist.id = Dialoguelist.virtualDialogueId++;
				list.Add(dialoguelist);
			}
			for (int j = 0; j < list.Count; j++)
			{
				int num = randomTalks[j];
				Dialoguelist dialoguelist2 = list[j];
				dialoguelist2.chattype = 0;
				dialoguelist2.nameid = ((num > 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
				if (entity.IsRandomNpc())
				{
					dialoguelist2.nameid = -1L;
					dialoguelist2.npcId = entity.guid;
				}
				dialoguelist2.chatsubtype = ((num <= 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist2.chatlangid = Mathf.Abs(randomTalks[j]);
				dialoguelist2.nextid = ((j < randomTalks.Count - 1) ? list[j + 1].id : 0);
				dialoguelist2.moduleId = ((num <= 0) ? entity.m_NpcPrototypeBase.modelid : 0);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_TALK2:
		case NpcInteract.INTERACT_TYPE.IT_PK:
			break;
		}
		return list;
	}
}
