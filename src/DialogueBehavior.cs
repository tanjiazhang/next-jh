using System;
using SweetPotato;
using UnityEngine.Playables;

[Serializable]
public class DialogueBehavior : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public int dialogId;

	public DialogueClip _DialogueClip;

	private double directorTime;

	private bool dialogFinished;

	private NpcChatView npcChatView;

	private bool showed;

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
		showed = false;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!showed && (bool)MainUILayer.Instance)
		{
			npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			npcChatView.ShowNpcTalk(dialogId, 0L);
			NpcChatView obj = npcChatView;
			obj.OnDialogClose = (Action)Delegate.Remove(obj.OnDialogClose, new Action(OnDialogClose));
			NpcChatView obj2 = npcChatView;
			obj2.OnDialogClose = (Action)Delegate.Combine(obj2.OnDialogClose, new Action(OnDialogClose));
			directorTime = playableDirector.time;
			dialogFinished = false;
			showed = true;
		}
	}

	private void OnDialogClose()
	{
		dialogFinished = true;
		npcChatView = null;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!showed && (bool)MainUILayer.Instance && npcChatView == null)
		{
			npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			npcChatView.ShowNpcTalk(dialogId, 0L);
			NpcChatView obj = npcChatView;
			obj.OnDialogClose = (Action)Delegate.Remove(obj.OnDialogClose, new Action(OnDialogClose));
			NpcChatView obj2 = npcChatView;
			obj2.OnDialogClose = (Action)Delegate.Combine(obj2.OnDialogClose, new Action(OnDialogClose));
			directorTime = playableDirector.time;
			dialogFinished = false;
			showed = true;
		}
		if (!dialogFinished)
		{
			double duration = playable.GetDuration();
			double time = playable.GetTime();
			if (duration - time < 0.16664999723434448)
			{
				playableDirector.time = directorTime;
			}
			if (playableDirector.time >= directorTime + duration - (double)(info.deltaTime * 3f))
			{
				playableDirector.time = directorTime;
			}
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (!dialogFinished && (bool)playableDirector)
		{
			double duration = playable.GetDuration();
			double time = playable.GetTime();
			if (duration - time < 0.16664999723434448)
			{
				playableDirector.time = directorTime;
			}
			if (playableDirector.time > directorTime + duration - (double)(info.deltaTime * 3f))
			{
				playableDirector.time = directorTime;
			}
		}
		else
		{
			playable.SetSpeed(1.0);
		}
	}
}
