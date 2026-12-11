using System;
using System.Collections.Generic;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class BubbleChatData
{
	private int groupid;

	private int index;

	private bool canchat;

	private bool executing;

	public float coolTimer;

	public bool needReset;

	public Dialoguelist dialogue;

	public List<Dialoguelist> randomTalks;

	public Action onBubbleCompleted;

	public float tmp_ChatTimer;

	public float tmp_ChatTime;

	public bool repeat;

	public long guid;

	public ChatBubble m_ChatBubble;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public bool CanChat
	{
		get
		{
			return canchat;
		}
		set
		{
			canchat = value;
		}
	}

	public bool Executing => executing;

	public int Groupid
	{
		get
		{
			return groupid;
		}
		set
		{
			groupid = value;
		}
	}

	public BubbleChatData(long _guid, List<Dialoguelist> dia, float chatTime, Action onBubbleCompleted = null, bool repeat = false)
	{
		guid = _guid;
		randomTalks = dia;
		tmp_ChatTimer = 0f;
		tmp_ChatTime = chatTime;
		CanChat = chatTime > 2f;
		index = 0;
		dialogue = randomTalks[index];
		this.onBubbleCompleted = onBubbleCompleted;
		this.repeat = repeat;
	}

	public BubbleChatData(long _guid, int groupid)
	{
		guid = _guid;
		this.groupid = groupid;
		executing = false;
		canchat = true;
		index = 0;
		tmp_ChatTimer = 0f;
		needReset = false;
		SetBubbleDialogue();
	}

	public void ExecuteBubble()
	{
		executing = true;
	}

	public void ResetBubble()
	{
		Index = 0;
		tmp_ChatTimer = 0f;
		SetBubbleDialogue();
		executing = false;
		ExitDialogueAnim();
	}

	public void SetFreeze()
	{
		canchat = false;
		needReset = false;
		coolTimer = NpcBubbleChatRegulator.INTERVERTIME;
		ResetBubble();
	}

	public void UpdateState()
	{
		if (!canchat)
		{
			coolTimer -= Time.deltaTime;
			if (coolTimer < 0f)
			{
				canchat = true;
			}
		}
		if (!CanChat || !executing)
		{
			return;
		}
		tmp_ChatTimer += Time.deltaTime;
		if (tmp_ChatTimer > tmp_ChatTime)
		{
			tmp_ChatTimer = 0f;
			int num = Index + 1;
			Index = num;
			SetBubbleDialogue();
			ExitDialogueAnim();
			if (needReset)
			{
				executing = false;
			}
		}
	}

	private void SetBubbleDialogue()
	{
		dialogue = Singleton<NpcBubbleChatRegulator>.Instance.SetBubbleDialogue(groupid, index, ref needReset);
		if (dialogue != null)
		{
			string str = Stringlang.GetStr(dialogue.chatlangid);
			tmp_ChatTime = (1f + (float)Mathf.FloorToInt((float)str.Length / (float)ChatBubble.MAX_LETTER_CTN_PER_ROW)) * NpcBubbleChatRegulator.SHOWTIME;
		}
	}

	public void ExitDialogueAnim()
	{
		if (dialogue == null)
		{
			return;
		}
		NpcController npc = WorldManager.Instance.GetNpc(guid);
		if (!(npc == null) && npc.m_NpcEntity != null && npc.isPlaybubbleAnim)
		{
			npc.isPlaybubbleAnim = false;
			if (npc.oldAnimBeforePlayBubbleAnim != "idle" && Tools.IsStrAvailable(npc.oldAnimBeforePlayBubbleAnim))
			{
				npc.m_AnimationComponent.PlayAnim(npc.oldAnimBeforePlayBubbleAnim);
				npc.oldAnimBeforePlayBubbleAnim = "";
			}
			else
			{
				npc.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
			}
		}
	}
}
