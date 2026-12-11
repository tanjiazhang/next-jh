using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.VisualScripting;
using UnityEngine;

public class NpcBubbleChatRegulator : Excalibur.Singleton<NpcBubbleChatRegulator>
{
	public static readonly float fadeTime = 0.5f;

	public static readonly float SHOWTIME = 3.5f;

	public static readonly float INTERVERTIME = 10f;

	public bool m_CanShowBubble = true;

	private Dictionary<long, List<int>> dic_npcHasBubbleChat = new Dictionary<long, List<int>>();

	private Dictionary<long, BubbleChatData> dic_npcCurrentChat = new Dictionary<long, BubbleChatData>();

	private Dictionary<long, Dialoguelist[]> dic_bubbleDialogueOfGroup = new Dictionary<long, Dialoguelist[]>();

	public List<RandomEventBubbleTalk> waitShowRandomEventBubbleTalks = new List<RandomEventBubbleTalk>();

	public List<int> finishedRandomEventBubbleTalkId = new List<int>();

	private float checkShowRandomEventBubbleTalkTime;

	private Dictionary<long, int> npcShowRandomEventBubbleTalkJianGe = new Dictionary<long, int>();

	private List<long> lst_HappendChat = new List<long>();

	private NpcBubbleChatView bubbleView;

	public List<BubbleChatData> m_ExecutableBubbles = new List<BubbleChatData>();

	private Dictionary<int, int> bugedGroupId = new Dictionary<int, int>
	{
		{ 2067, 371001 },
		{ 2060, 371101 },
		{ 2005, 380001 },
		{ 2027, 381401 },
		{ 2081, 390901 }
	};

	public NpcBubbleChatView BubbleView
	{
		get
		{
			if (bubbleView == null)
			{
				bubbleView = WaitingUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPCBUBBLECHAT, "NpcBubbleChatView") as NpcBubbleChatView;
			}
			return bubbleView;
		}
	}

	protected override void Init()
	{
		base.Init();
	}

	public void InitBubbleDataOnGameStart()
	{
		dic_npcHasBubbleChat = new Dictionary<long, List<int>>();
		dic_npcCurrentChat = new Dictionary<long, BubbleChatData>();
		Dictionary<long, NpcPrototype>.ValueCollection.Enumerator enumerator = NpcPrototype.mTemplateList.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NpcPrototype current = enumerator.Current;
			string bubblegroupid = current.bubblegroupid;
			if (Tools.IsStrAvailable(bubblegroupid))
			{
				dic_npcHasBubbleChat.Add(current.id, new List<int>());
				string[] array = bubblegroupid.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					dic_npcHasBubbleChat[current.id].Add(int.Parse(array[i]));
				}
			}
		}
		dic_bubbleDialogueOfGroup = new Dictionary<long, Dialoguelist[]>();
		Dictionary<long, Dialoguelist>.ValueCollection.Enumerator enumerator2 = Dialoguelist.mTemplateList.Values.GetEnumerator();
		List<Dialoguelist> list = new List<Dialoguelist>();
		while (enumerator2.MoveNext())
		{
			Dialoguelist current2 = enumerator2.Current;
			if (current2.chattype == 4 && current2.groupId > 0)
			{
				list.Add(enumerator2.Current);
			}
		}
		list.Reverse();
		List<Dialoguelist>.Enumerator enumerator3 = list.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			Dialoguelist dialoguelist = enumerator3.Current;
			long groupId = dialoguelist.groupId;
			if (!dic_bubbleDialogueOfGroup.ContainsKey(groupId))
			{
				List<Dialoguelist> list2 = new List<Dialoguelist>();
				while (dialoguelist != null)
				{
					list2.Add(dialoguelist);
					dialoguelist = ((dialoguelist.nextid > 0) ? Dialoguelist.GetInfoById(dialoguelist.nextid) : null);
				}
				dic_bubbleDialogueOfGroup.Add(groupId, list2.ToArray());
			}
		}
		RandomNpcChat(0L);
	}

	public void NpcBubbleChat(NpcController npcController)
	{
		long guid = npcController.guid;
		if (dic_npcCurrentChat.ContainsKey(guid) && dic_npcCurrentChat[guid].needReset && !dic_npcCurrentChat[guid].Executing)
		{
			HasChatComplete(dic_npcCurrentChat[guid].Groupid);
			RandomNpcChat(guid);
			dic_npcCurrentChat[guid].SetFreeze();
		}
		else
		{
			if (!dic_npcCurrentChat.ContainsKey(guid))
			{
				return;
			}
			BubbleChatData bubbleChatData = dic_npcCurrentChat[guid];
			RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
			if (LoadingView.Instance != null || BlackScreenView.Instance != null || (roleInteract != null && roleInteract.IsInteracting) || PlayerController.Instance.IsInSightCombat() || Tools.HasOtherViewOpen() || WorldManager.Instance.m_IsInJuQing)
			{
				bubbleChatData.ResetBubble();
				return;
			}
			Dialoguelist[] value = null;
			dic_bubbleDialogueOfGroup.TryGetValue(bubbleChatData.Groupid, out value);
			if (value != null && value.Length != 0)
			{
				AnswerConditions[] bubbleCondition = Dialoguelist.GetBubbleCondition2(value[0]);
				if (bubbleCondition != null && AnswerViewNew.IsMatchMultCondition(bubbleCondition, null))
				{
					RandomNpcChat(guid);
					return;
				}
			}
			if (value != null && value.Length != 0)
			{
				AnswerConditions[] bubbleCondition2 = value[0].bubbleCondition;
				if (bubbleCondition2 != null && !AnswerViewNew.IsMatchMultCondition(bubbleCondition2, null))
				{
					RandomNpcChat(guid);
					return;
				}
			}
			if (bubbleChatData.CanChat && !bubbleChatData.Executing)
			{
				_ = BubbleView;
				bubbleChatData.ExecuteBubble();
			}
		}
	}

	public void ResetNpcBubble(long guid)
	{
		if (dic_npcCurrentChat.ContainsKey(guid))
		{
			dic_npcCurrentChat[guid].ResetBubble();
		}
	}

	private void RandomNpcChat(long guid = 0L)
	{
		if (dic_npcHasBubbleChat == null || dic_npcHasBubbleChat.Count == 0)
		{
			return;
		}
		if (guid <= 0)
		{
			foreach (KeyValuePair<long, List<int>> item in dic_npcHasBubbleChat)
			{
				int index = UnityEngine.Random.Range(0, item.Value.Count);
				dic_npcCurrentChat.Add(item.Key, new BubbleChatData(item.Key, item.Value[index]));
			}
			return;
		}
		if (dic_npcCurrentChat.TryGetValue(guid, out var value))
		{
			if (dic_npcHasBubbleChat[guid].Count < 2)
			{
				value.ResetBubble();
				return;
			}
			int index2 = UnityEngine.Random.Range(0, dic_npcHasBubbleChat[guid].Count);
			int groupid = dic_npcHasBubbleChat[guid][index2];
			value.Groupid = groupid;
			value.ResetBubble();
		}
	}

	public List<BubbleChatData> GetExecutableBubbles()
	{
		m_ExecutableBubbles.Clear();
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir.m_DistanceSqr2Player > 400f)
			{
				break;
			}
			if (dir.m_DistanceSqr2Player <= 400f && dic_npcCurrentChat.TryGetValue(dir.guid, out var value))
			{
				if (value.CanChat && value.Executing && !WayPointEventManager.Instance.wayPointEventGuidList.Contains(value.guid))
				{
					m_ExecutableBubbles.Add(value);
				}
				else if (value.coolTimer > 0f)
				{
					m_ExecutableBubbles.Add(value);
				}
			}
		}
		return m_ExecutableBubbles;
	}

	public void UpdateBubbleState()
	{
		foreach (BubbleChatData executableBubble in m_ExecutableBubbles)
		{
			executableBubble.UpdateState();
		}
	}

	public bool NpcHasBubbleChat(long guid)
	{
		return dic_npcHasBubbleChat.ContainsKey(guid);
	}

	public bool ChatHasHappened(long groupid)
	{
		return lst_HappendChat.Contains(groupid);
	}

	public void HasChatComplete(int groupid)
	{
		bool flag = false;
		if (bugedGroupId.ContainsKey(groupid))
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.ConditionArchivedTIme.ContainsKey(bugedGroupId[groupid]))
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag || !lst_HappendChat.Contains(groupid))
		{
			if (!lst_HappendChat.Contains(groupid))
			{
				lst_HappendChat.Add(groupid);
			}
			MPEventArgs args = new MPEventArgs(MPETypes.BUBBLE_TALK, (ulong)groupid);
			MPEventManager.Instance.AddNewEvent(args);
			WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.IsBubbleChatHappened, groupid);
			WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.IsBubbleChatHappened, groupid, NewConditionType.IsBubbleChatHappened);
		}
	}

	public Dialoguelist SetBubbleDialogue(int groupid, int index, ref bool reset)
	{
		if (!dic_bubbleDialogueOfGroup.ContainsKey(groupid))
		{
			return null;
		}
		Dialoguelist[] array = dic_bubbleDialogueOfGroup[groupid];
		if (index >= 0 && index < array.Length)
		{
			reset = false;
			return array[index];
		}
		reset = true;
		return null;
	}

	public void AddRandomNpcBubbleDialogue(long randomguid, int popid, RandomTalk.RANDOMTALKTYPE interactType, Action onBubbleCompleted = null, bool repeat = false, string customStr = "")
	{
		if (BubbleView.IsTemporaryHave(randomguid))
		{
			return;
		}
		NpcController npcController = WorldManager.Instance.GetUnit(randomguid) as NpcController;
		if (npcController == null || npcController.IsInSightCombat())
		{
			return;
		}
		RandomTalk randomBubbleTalk = RandomTalk.GetRandomBubbleTalk(popid, interactType);
		if (randomBubbleTalk == null)
		{
			return;
		}
		int[] andNextStr = randomBubbleTalk.andNextStr;
		List<Dialoguelist> list = new List<Dialoguelist>();
		long targetOfRandomNpc = npcController.m_Entity.targetOfRandomNpc;
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.id = randomguid;
		dialoguelist.nextid = ((targetOfRandomNpc > 0) ? targetOfRandomNpc : randomguid);
		dialoguelist.chatString = customStr;
		dialoguelist.cameratarget = ((randomBubbleTalk.stringId > 0) ? targetOfRandomNpc : randomguid);
		dialoguelist.chatlangid = Mathf.Abs(randomBubbleTalk.stringId);
		list.Add(dialoguelist);
		if (andNextStr != null)
		{
			for (int i = 0; i < andNextStr.Length; i++)
			{
				Dialoguelist dialoguelist2 = new Dialoguelist();
				dialoguelist2.id = randomguid;
				dialoguelist2.nextid = ((targetOfRandomNpc > 0) ? targetOfRandomNpc : randomguid);
				dialoguelist2.chatString = customStr;
				int num = andNextStr[i];
				if (num == 0)
				{
					break;
				}
				dialoguelist2.chatlangid = num;
				dialoguelist2.cameratarget = ((num > 0) ? targetOfRandomNpc : randomguid);
				dialoguelist2.chatlangid = Math.Abs(dialoguelist2.chatlangid);
				list.Add(dialoguelist2);
			}
		}
		BubbleView.AddNewRandomNpcBubble(randomguid, list, onBubbleCompleted, repeat);
	}

	public void AddNpcBubbleDialogue(int npcId, int stringlangid)
	{
		List<Dialoguelist> list = new List<Dialoguelist>();
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.id = npcId;
		dialoguelist.chatlangid = stringlangid;
		list.Add(dialoguelist);
		if (list.Count > 0)
		{
			BubbleView.AddNewRandomNpcBubble(npcId, list);
		}
	}

	public void ClearBubble()
	{
		if (lst_HappendChat != null)
		{
			lst_HappendChat.Clear();
		}
	}

	public void CheckRandomEventBubble()
	{
		HashSet<int> showedIds = LinqUtility.ToHashSet(finishedRandomEventBubbleTalkId);
		showedIds.AddRange(waitShowRandomEventBubbleTalks.Select((RandomEventBubbleTalk e) => e._randomTalkId));
		foreach (RandomTalk item2 in (from e in RandomTalk.GetRandomTalkIDSByType(RandomTalk.RANDOMTALKTYPE.RT_EVENT_Chat)
			where !showedIds.Contains(e.id)
			select e).ToList())
		{
			if (item2.condition != null && AnswerViewNew.IsMatchMultCondition(item2.condition, null))
			{
				finishedRandomEventBubbleTalkId.Add(item2.id);
				RandomEventBubbleTalk item = new RandomEventBubbleTalk
				{
					_randomTalkId = item2.id,
					_eventStartTime = PlayerQuest.mainQuestTimeSecond
				};
				waitShowRandomEventBubbleTalks.Add(item);
			}
		}
	}

	public void UpdateWaitShowRandomEventBubbleTalks()
	{
		if (waitShowRandomEventBubbleTalks.Count > 0)
		{
			for (int num = waitShowRandomEventBubbleTalks.Count - 1; num >= 0; num--)
			{
				RandomEventBubbleTalk item = waitShowRandomEventBubbleTalks[num];
				RandomTalk infoById = RandomTalk.GetInfoById(item._randomTalkId);
				if (infoById == null)
				{
					waitShowRandomEventBubbleTalks.Remove(item);
				}
				else if (PlayerQuest.mainQuestTimeSecond - item._eventStartTime >= (double)infoById.eventBubbleTime)
				{
					waitShowRandomEventBubbleTalks.Remove(item);
				}
			}
		}
		CheckPlayerRandomNpcAndAddRandomNpcRandomEventBubble();
	}

	public void CheckPlayerRandomNpcAndAddRandomNpcRandomEventBubble()
	{
		if (Time.time - checkShowRandomEventBubbleTalkTime < 1f)
		{
			return;
		}
		checkShowRandomEventBubbleTalkTime = Time.time;
		if (PlayerController.Instance == null)
		{
			return;
		}
		int count = WorldManager.Instance.m_DirList.Count;
		for (int i = 0; i < count; i++)
		{
			UnitController unitController = WorldManager.Instance.m_DirList[i] as UnitController;
			if (!(unitController == null) && unitController.m_Entity != null && !(unitController == PlayerController.Instance))
			{
				if (unitController.m_DistanceSqr2Player >= 36f)
				{
					break;
				}
				if (unitController.m_Entity.IsRandomNpc() && (!npcShowRandomEventBubbleTalkJianGe.ContainsKey(unitController.m_Entity.guid) || !(PlayerQuest.mainQuestTimeSecond < (double)npcShowRandomEventBubbleTalkJianGe[unitController.m_Entity.guid])) && UnityEngine.Random.Range(0f, 1f) < 0.25f)
				{
					AddRandomNpcRandomEventBubbleDialogue(unitController.m_Entity.guid);
					npcShowRandomEventBubbleTalkJianGe[unitController.m_Entity.guid] = (int)(PlayerQuest.mainQuestTimeSecond + (double)UnityEngine.Random.Range(30, 60));
					break;
				}
			}
		}
	}

	public void AddRandomNpcRandomEventBubbleDialogue(long randomguid)
	{
		if (BubbleView.IsTemporaryHave(randomguid) || waitShowRandomEventBubbleTalks.Count <= 0)
		{
			return;
		}
		NpcController npcController = WorldManager.Instance.GetUnit(randomguid) as NpcController;
		if (npcController == null || npcController.IsInSightCombat())
		{
			return;
		}
		RandomTalk infoById = RandomTalk.GetInfoById(Tools.RandomOne(waitShowRandomEventBubbleTalks)._randomTalkId);
		if (infoById == null)
		{
			return;
		}
		int[] andNextStr = infoById.andNextStr;
		List<Dialoguelist> list = new List<Dialoguelist>();
		long targetOfRandomNpc = npcController.m_Entity.targetOfRandomNpc;
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.id = randomguid;
		dialoguelist.nextid = ((targetOfRandomNpc > 0) ? targetOfRandomNpc : randomguid);
		dialoguelist.cameratarget = randomguid;
		dialoguelist.chatlangid = Mathf.Abs(infoById.stringId);
		list.Add(dialoguelist);
		if (andNextStr != null)
		{
			for (int i = 0; i < andNextStr.Length; i++)
			{
				Dialoguelist dialoguelist2 = new Dialoguelist();
				dialoguelist2.id = randomguid;
				dialoguelist2.nextid = ((targetOfRandomNpc > 0) ? targetOfRandomNpc : randomguid);
				int num = andNextStr[i];
				if (num == 0)
				{
					break;
				}
				dialoguelist2.chatlangid = num;
				dialoguelist2.cameratarget = ((num > 0) ? targetOfRandomNpc : randomguid);
				dialoguelist2.chatlangid = Math.Abs(dialoguelist2.chatlangid);
				list.Add(dialoguelist2);
			}
		}
		BubbleView.AddNewRandomNpcBubble(randomguid, list);
	}

	public void Load(JsonData json)
	{
		ClearBubble();
		if (json.ContainsKey("happendchat"))
		{
			lst_HappendChat = JsonMapper.ToObject<List<long>>(json["happendchat"].ToString());
		}
		if (json.ContainsKey("waitShowRandomEventBubbleTalks"))
		{
			waitShowRandomEventBubbleTalks = JsonMapper.ToObject<List<RandomEventBubbleTalk>>(json["waitShowRandomEventBubbleTalks"].ToString());
		}
		if (json.ContainsKey("finishedRandomEventBubbleTalkId"))
		{
			finishedRandomEventBubbleTalkId = JsonMapper.ToObject<List<int>>(json["finishedRandomEventBubbleTalkId"].ToString());
		}
		if (json.ContainsKey("npcShowRandomEventBubbleTalkJianGe"))
		{
			npcShowRandomEventBubbleTalkJianGe = JsonMapper.ToObject<Dictionary<long, int>>(json["npcShowRandomEventBubbleTalkJianGe"].ToString());
		}
	}

	public void Save(JsonWriterWrap json)
	{
		json.WritePropertyJson("happendchat", lst_HappendChat);
		json.WritePropertyJson("waitShowRandomEventBubbleTalks", waitShowRandomEventBubbleTalks);
		json.WritePropertyJson("finishedRandomEventBubbleTalkId", finishedRandomEventBubbleTalkId);
	}

	public void Clear()
	{
		ReGenerateInstance();
		Excalibur.Singleton<NpcBubbleChatRegulator>.Instance.InitBubbleDataOnGameStart();
	}
}
