using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class NpcBubbleChatView : Form
{
	public static NpcBubbleChatView Instance;

	[SerializeField]
	private ChatBubble prefab_Bubble;

	[SerializeField]
	private Transform tf_BubblePool;

	private List<ChatBubble> lst_Bubbles;

	private List<ChatBubble> lst_RandomNpcBubbles;

	private Dictionary<long, BubbleChatData> dic_RandomBubbleTalk;

	private Dictionary<long, BubbleChatData> dic_TemporaryToAdd;

	private List<long> lst_TemporaryKeyToRemove;

	public bool showBubble = true;

	public bool forceShow;

	private bool HasOtherViewOpen;

	private float updateExecutableBubblesTime;

	private float updateConditionalBubblesTime;

	private float nextConditionalDialogue;

	private static readonly ProfilerMarker check1 = new ProfilerMarker("check1");

	private List<string> bubbleAnimListFemale = new List<string> { "freetime17", "3303_free_jiaoliu" };

	private List<string> bubbleAnimListMale = new List<string> { "3307_free_jiaoliu", "3305_free_jiaoliu" };

	private List<long> removeList = new List<long>();

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		lst_Bubbles = new List<ChatBubble>();
		lst_RandomNpcBubbles = new List<ChatBubble>();
		dic_RandomBubbleTalk = new Dictionary<long, BubbleChatData>();
		dic_TemporaryToAdd = new Dictionary<long, BubbleChatData>();
		lst_TemporaryKeyToRemove = new List<long>();
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	protected override void Start()
	{
		base.Start();
		if (prefab_Bubble != null)
		{
			prefab_Bubble.gameObject.SetActive(value: false);
		}
	}

	protected override void Update()
	{
		if (!WorldManager.Instance.m_bEnterEditMode && !(PlayerController.Instance == null) && !GameSaving.Instance.IsLoadingData && !WorldManager.Instance.m_bLoadingScene)
		{
			HasOtherViewOpen = Tools.HasOtherViewOpen();
			base.Update();
			if (Time.time - updateExecutableBubblesTime >= 1f)
			{
				updateExecutableBubblesTime = Time.time;
				Singleton<NpcBubbleChatRegulator>.Instance.GetExecutableBubbles();
			}
			Singleton<NpcBubbleChatRegulator>.Instance.UpdateBubbleState();
			ExecuteBubbleUI();
			using (check1.Auto())
			{
				ExecuteRandomNpcBubbleUI();
			}
			UpdateNpcConditionalBubble();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPCBUBBLECHAT;
	}

	private void UpdateNpcConditionalBubble()
	{
		if (HasOtherViewOpen || (WorldManager.Instance.m_IsInJuQing && !forceShow) || WorldManager.Instance.m_bLoadingScene)
		{
			if (lst_Bubbles.Count <= 0)
			{
				return;
			}
			{
				foreach (ChatBubble lst_Bubble in lst_Bubbles)
				{
					lst_Bubble.FadeOutM();
				}
				return;
			}
		}
		if (!(Time.time - updateConditionalBubblesTime > nextConditionalDialogue))
		{
			return;
		}
		updateConditionalBubblesTime = Time.time;
		nextConditionalDialogue = UnityEngine.Random.Range(0, 3);
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir.m_DistanceSqr2Player > 40f)
			{
				break;
			}
			if (!(dir.m_DistanceSqr2Player <= 40f))
			{
				continue;
			}
			NpcController npcController = dir as NpcController;
			if (UnityEngine.Random.Range(0, 4) != 0 || npcController == null || !npcController.gameObject.activeInHierarchy || npcController.isPoppingBubble || TeamManager.Instance.HasTeamMember(npcController.guid) || npcController.IsCompareWithPlayer() || npcController.m_Entity == null || npcController.m_Entity.m_NpcPrototype == null || Tools.IsStrAvailable(npcController.m_Entity.m_NpcPrototype.bubblegroupid) || npcController.m_Entity.m_NpcPrototype.baseId == 3061 || npcController.m_Entity.m_NpcPrototype.baseId == 3700 || npcController.m_Entity.m_NpcPrototype.chatScript != 0)
			{
				continue;
			}
			NpcPrototype npcPrototype = npcController.m_Entity.m_NpcPrototype;
			if ((npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_NPC || npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_NPCQUEST || (npcPrototype.NpcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START && npcPrototype.NpcSubType <= NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW) || npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI || npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG || npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT) && npcPrototype.npcAttribute != 32)
			{
				NpcConditionalDialogueData availableData = Singleton<NpcConditionalDialogueManager>.Instance.GetAvailableData(dir.guid);
				if (availableData != null)
				{
					PopBubbleUI(availableData.stringId, dir.guid);
					PlayAnim(availableData.anim, dir.guid);
				}
				break;
			}
		}
	}

	private void PopBubbleUI(int stringId, long npcGuid)
	{
		ChatBubble chatBubble = lst_Bubbles.Where((ChatBubble e) => !e.gameObject.activeSelf).FirstOrDefault();
		if (chatBubble == null)
		{
			chatBubble = UnityEngine.Object.Instantiate(prefab_Bubble);
			chatBubble.SetParent();
			lst_Bubbles.Add(chatBubble);
		}
		chatBubble.UpdateBubble(stringId, npcGuid);
	}

	private void PlayAnim(string animName, long npcGuid)
	{
		NpcController npc = WorldManager.Instance.GetNpc(npcGuid);
		if (!(npc == null) && npc.m_NpcEntity != null && npc.m_NpcXiuXianAnimComponent == null && npc.m_NpcEntity.IsHumanOrAnimal() && !npc.m_NpcEntity.IsAnimal() && npc.m_AnimationComponent != null)
		{
			npc.oldAnimBeforePlayBubbleAnim = npc.m_AnimationComponent.GetCurAnim();
			npc.m_AnimationComponent.PlayAnim(animName);
		}
	}

	private void ExecuteBubbleUI()
	{
		if (HasOtherViewOpen || !Singleton<NpcBubbleChatRegulator>.Instance.m_CanShowBubble || (WorldManager.Instance.m_IsInJuQing && !forceShow) || WorldManager.Instance.m_bLoadingScene)
		{
			if (lst_Bubbles.Count <= 0)
			{
				return;
			}
			{
				foreach (ChatBubble lst_Bubble in lst_Bubbles)
				{
					lst_Bubble.FadeOutM();
				}
				return;
			}
		}
		List<BubbleChatData> executableBubbles = Singleton<NpcBubbleChatRegulator>.Instance.m_ExecutableBubbles;
		if (executableBubbles.Count > 0)
		{
			foreach (BubbleChatData item in executableBubbles)
			{
				ChatBubble chatBubble = null;
				if (item.m_ChatBubble != null)
				{
					chatBubble = item.m_ChatBubble;
				}
				if (!item.Executing)
				{
					if (chatBubble != null)
					{
						chatBubble.FadeOutM();
					}
					continue;
				}
				if (chatBubble == null)
				{
					chatBubble = lst_Bubbles.Where((ChatBubble e) => !e.gameObject.activeSelf).FirstOrDefault();
					if (chatBubble == null)
					{
						chatBubble = UnityEngine.Object.Instantiate(prefab_Bubble);
						chatBubble.SetParent();
						lst_Bubbles.Add(chatBubble);
					}
				}
				item.m_ChatBubble = chatBubble;
				chatBubble.UpdateBubble(item);
				PlayBubbleAnim(item);
			}
		}
		if (executableBubbles.Count <= 0)
		{
			return;
		}
		foreach (ChatBubble lst_Bubble2 in lst_Bubbles)
		{
			if (lst_Bubble2.bubbleData == null || (lst_Bubble2.bubbleData != null && !executableBubbles.Contains(lst_Bubble2.bubbleData)))
			{
				lst_Bubble2.FadeOutM();
			}
		}
	}

	private void PlayBubbleAnim(BubbleChatData bubbleChatData)
	{
		if (bubbleChatData == null || bubbleChatData.dialogue == null)
		{
			return;
		}
		NpcController npc = WorldManager.Instance.GetNpc(bubbleChatData.guid);
		if (npc == null || npc.m_NpcEntity == null || npc.m_NpcXiuXianAnimComponent != null || !npc.m_NpcEntity.IsHumanOrAnimal() || npc.m_NpcEntity.IsAnimal())
		{
			return;
		}
		if (npc.isPlaybubbleAnim && npc.m_AnimationComponent != null)
		{
			if (npc.m_AnimationComponent.GetCurAnim() != "idle" && npc.m_AnimationComponent.IsFinishedCurAnim())
			{
				npc.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
			}
			return;
		}
		int num = -1;
		if (npc.m_NpcEntity.IsFemale())
		{
			if (bubbleAnimListFemale.Count > 0)
			{
				num = UnityEngine.Random.Range(0, bubbleAnimListFemale.Count);
				npc.oldAnimBeforePlayBubbleAnim = npc.m_AnimationComponent.GetCurAnim();
				npc.m_AnimationComponent.PlayAnim(bubbleAnimListFemale[num]);
				npc.isPlaybubbleAnim = true;
			}
		}
		else if (bubbleAnimListFemale.Count > 0)
		{
			num = UnityEngine.Random.Range(0, bubbleAnimListMale.Count);
			npc.oldAnimBeforePlayBubbleAnim = npc.m_AnimationComponent.GetCurAnim();
			npc.m_AnimationComponent.PlayAnim(bubbleAnimListMale[num]);
			npc.isPlaybubbleAnim = true;
		}
	}

	public bool IsTemporaryHave(long randomguid)
	{
		return dic_TemporaryToAdd.ContainsKey(randomguid);
	}

	public void AddNewRandomNpcBubble(long randomguid, List<Dialoguelist> dias, Action onBubbleCompleted = null, bool repeat = false)
	{
		long nextid = dias[0].nextid;
		float chatTime = 5f;
		foreach (KeyValuePair<long, BubbleChatData> item in dic_RandomBubbleTalk)
		{
			if (item.Value.dialogue.nextid == nextid)
			{
				chatTime = 1.5f;
				break;
			}
		}
		if (onBubbleCompleted != null)
		{
			chatTime = 2.5f;
		}
		BubbleChatData value = new BubbleChatData(randomguid, dias, chatTime, onBubbleCompleted, repeat);
		if (!dic_TemporaryToAdd.ContainsKey(randomguid))
		{
			dic_TemporaryToAdd.Add(randomguid, value);
		}
	}

	private void ExecuteRandomNpcBubbleUI()
	{
		if (!HasOtherViewOpen && dic_RandomBubbleTalk.Count > 0 && (!WorldManager.Instance.m_IsInJuQing || forceShow))
		{
			if (showBubble && !HasOtherViewOpen)
			{
				foreach (KeyValuePair<long, BubbleChatData> item in dic_RandomBubbleTalk)
				{
					ChatBubble chatBubble = null;
					BubbleChatData value = item.Value;
					if (value.m_ChatBubble != null)
					{
						chatBubble = value.m_ChatBubble;
					}
					else
					{
						foreach (ChatBubble lst_RandomNpcBubble in lst_RandomNpcBubbles)
						{
							if (lst_RandomNpcBubble.bubbleData == null)
							{
								chatBubble = lst_RandomNpcBubble;
								break;
							}
						}
						if (chatBubble == null)
						{
							chatBubble = UnityEngine.Object.Instantiate(prefab_Bubble);
							chatBubble.SetParent();
							chatBubble.SetActivate(active: false);
							lst_RandomNpcBubbles.Add(chatBubble);
						}
						value.m_ChatBubble = chatBubble;
					}
					if (!value.CanChat)
					{
						chatBubble.FadeOutM();
						continue;
					}
					long id = value.dialogue.id;
					long nextid = value.dialogue.nextid;
					NpcController npcController = WorldManager.Instance.GetUnit(id) as NpcController;
					if (npcController == null)
					{
						continue;
					}
					if (nextid > 0)
					{
						NpcController npcController2 = null;
						npcController2 = ((id != nextid) ? (WorldManager.Instance.GetUnit(nextid) as NpcController) : npcController);
						if (npcController2 == null)
						{
							chatBubble.FadeOutM();
						}
						else if (npcController.m_DistanceSqr2Player < 36f && npcController2.m_DistanceSqr2Player < 36f)
						{
							float num = 0f;
							Vector3 zero = Vector3.zero;
							if (id == nextid)
							{
								zero = npcController2.transform.position + npcController2.m_PosOffsetTop;
								num = 0f;
							}
							else
							{
								zero = npcController2.transform.position + npcController2.m_PosOffsetTop;
								num = (npcController.transform.position + npcController.m_PosOffsetTop - zero).sqrMagnitude;
							}
							if (num < 25f && MainView.instance.CheckWorldPointInScreen(zero))
							{
								chatBubble.UpdateBubble(value);
								continue;
							}
							chatBubble.FadeOutM();
							value.tmp_ChatTimer = 0f;
						}
						else
						{
							chatBubble.FadeOutM();
							value.tmp_ChatTimer = 0f;
						}
					}
					else
					{
						bool flag = MainView.instance.CheckWorldPointInScreen(npcController.transform.position + npcController.m_PosOffsetTop);
						if (value.onBubbleCompleted == null && flag && npcController.m_DistanceSqr2Player < 25f)
						{
							chatBubble.UpdateBubble(value);
							continue;
						}
						if (value.onBubbleCompleted != null && flag && npcController.m_DistanceSqr2Player < 225f)
						{
							chatBubble.UpdateBubble(value);
							continue;
						}
						chatBubble.FadeOutM();
						value.tmp_ChatTimer = 0f;
					}
				}
			}
			else if (lst_RandomNpcBubbles.Count > 0)
			{
				foreach (ChatBubble lst_RandomNpcBubble2 in lst_RandomNpcBubbles)
				{
					lst_RandomNpcBubble2.FadeOutM();
					if (lst_RandomNpcBubble2.bubbleData != null)
					{
						lst_RandomNpcBubble2.bubbleData.tmp_ChatTimer = 0f;
					}
				}
			}
		}
		else if (lst_RandomNpcBubbles.Count > 0)
		{
			foreach (ChatBubble lst_RandomNpcBubble3 in lst_RandomNpcBubbles)
			{
				lst_RandomNpcBubble3.FadeOutM();
				if (lst_RandomNpcBubble3.bubbleData != null)
				{
					lst_RandomNpcBubble3.bubbleData.tmp_ChatTimer = 0f;
				}
			}
		}
		if (lst_RandomNpcBubbles.Count > 0)
		{
			foreach (ChatBubble lst_RandomNpcBubble4 in lst_RandomNpcBubbles)
			{
				if (lst_RandomNpcBubble4.bubbleData == null)
				{
					lst_RandomNpcBubble4.FadeOutM();
				}
			}
		}
		if (dic_RandomBubbleTalk.Count > 0)
		{
			foreach (KeyValuePair<long, BubbleChatData> item2 in dic_RandomBubbleTalk)
			{
				BubbleChatData value2 = item2.Value;
				value2.tmp_ChatTimer += Time.deltaTime;
				if (!(value2.tmp_ChatTimer > value2.tmp_ChatTime))
				{
					continue;
				}
				if (++value2.Index >= 0 && value2.Index < value2.randomTalks.Count)
				{
					value2.tmp_ChatTimer = 0f;
					value2.dialogue = value2.randomTalks[value2.Index];
					continue;
				}
				value2.onBubbleCompleted?.Invoke();
				value2.onBubbleCompleted = null;
				if (value2.repeat)
				{
					value2.Index = -1;
					value2.tmp_ChatTimer = 0f;
					if (WorldManager.Instance.GetUnit(value2.dialogue.cameratarget) == null)
					{
						removeList.Add(item2.Key);
					}
				}
				else
				{
					removeList.Add(item2.Key);
				}
			}
		}
		if (lst_TemporaryKeyToRemove.Count > 0)
		{
			for (int i = 0; i < lst_TemporaryKeyToRemove.Count; i++)
			{
				if (!removeList.Contains(lst_TemporaryKeyToRemove[i]))
				{
					removeList.Add(lst_TemporaryKeyToRemove[i]);
				}
			}
			lst_TemporaryKeyToRemove.Clear();
		}
		if (removeList.Count > 0)
		{
			for (int j = 0; j < removeList.Count; j++)
			{
				long id2 = dic_RandomBubbleTalk[removeList[j]].randomTalks[0].id;
				NpcController npcController3 = WorldManager.Instance.GetUnit(id2) as NpcController;
				if (npcController3 != null)
				{
					long chatlangid = dic_RandomBubbleTalk[removeList[j]].randomTalks[0].chatlangid;
					if (npcController3.m_Entity.m_EntrustManager != null && !npcController3.m_Entity.m_EntrustManager.m_ChatDialogIds.Contains(chatlangid))
					{
						npcController3.m_Entity.m_EntrustManager.m_ChatDialogIds.Add(chatlangid);
					}
				}
				dic_RandomBubbleTalk.Remove(removeList[j]);
			}
			removeList.Clear();
		}
		if (dic_TemporaryToAdd.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, BubbleChatData> item3 in dic_TemporaryToAdd)
		{
			if (!dic_RandomBubbleTalk.ContainsKey(item3.Key))
			{
				dic_RandomBubbleTalk.Add(item3.Key, item3.Value);
			}
		}
		dic_TemporaryToAdd.Clear();
	}

	public bool HasRandomNpcTalkCompleted(long randomGuid)
	{
		return !dic_RandomBubbleTalk.ContainsKey(randomGuid);
	}

	public bool HasRandomNpcTemporaryTalkCompleted(long randomGuid)
	{
		return !dic_TemporaryToAdd.ContainsKey(randomGuid);
	}

	public void AddToRemoveList(long guid)
	{
		if (dic_RandomBubbleTalk.ContainsKey(guid) && !lst_TemporaryKeyToRemove.Contains(guid))
		{
			lst_TemporaryKeyToRemove.Add(guid);
		}
	}

	public string GetRenvengeStr(long guid)
	{
		if (dic_RandomBubbleTalk.ContainsKey(guid))
		{
			return DataManager.ParseString(null, dic_RandomBubbleTalk[guid].dialogue.chatlangid);
		}
		return string.Empty;
	}
}
