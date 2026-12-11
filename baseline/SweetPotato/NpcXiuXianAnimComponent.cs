using System.Collections.Generic;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class NpcXiuXianAnimComponent
{
	private NpcController npcController;

	private NpcXiuXianAnim npcXiuXianAnim;

	private float totalXiuxianTime;

	private bool mbXiuXian;

	private float curXiuXianTime;

	private bool mbPlayAnim;

	private string curXiuXianAnim;

	private string curXiuXianSound;

	public NpcXiuXianAnimComponent(NpcController _npcController)
	{
		npcController = _npcController;
		if (npcController.m_NpcEntity.m_NpcPrototypeBase != null && !AppGame.Instance.mbPauseXiuXianAndPaoPao)
		{
			npcXiuXianAnim = NpcXiuXianAnim.GetInfoById(npcController.m_NpcEntity.m_NpcPrototypeBase.id);
			if (npcXiuXianAnim != null)
			{
				totalXiuxianTime = (float)npcXiuXianAnim.intervalTime / 1000f;
				mbXiuXian = false;
				curXiuXianTime = 0f;
				mbPlayAnim = false;
				curXiuXianAnim = null;
				curXiuXianSound = null;
			}
		}
	}

	public void ManagedUpdate()
	{
		if (AppGame.Instance.mbPauseXiuXianAndPaoPao || !mbXiuXian || !npcController.m_MeshComponent.IsLoadComplete() || npcXiuXianAnim == null || !npcController.m_MeshComponent.m_MeshObject.activeInHierarchy)
		{
			return;
		}
		if (WorldManager.Instance.m_IsInJuQing)
		{
			if (mbPlayAnim)
			{
				npcController.m_AnimationComponent.BreakPrimAnm();
				npcController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
				NpcBubbleChatView.Instance.AddToRemoveList(npcController.guid);
			}
			curXiuXianTime = 0f;
			mbPlayAnim = false;
			curXiuXianAnim = null;
			curXiuXianSound = null;
		}
		else if (mbPlayAnim)
		{
			if (npcController.m_AnimationComponent.IsAnimName(curXiuXianAnim) && npcController.m_AnimationComponent.IsFinishedCurAnim())
			{
				mbPlayAnim = false;
				npcController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
				curXiuXianAnim = null;
				if (Tools.IsStrAvailable(curXiuXianSound))
				{
					AudioController.Stop(curXiuXianSound);
					curXiuXianSound = null;
				}
			}
		}
		else
		{
			curXiuXianTime += Time.deltaTime;
			if (curXiuXianTime >= totalXiuxianTime)
			{
				curXiuXianTime = 0f;
				PlayAnim();
			}
		}
	}

	public void EnterXiuXian()
	{
		if (!AppGame.Instance.mbPauseXiuXianAndPaoPao && npcXiuXianAnim != null)
		{
			mbXiuXian = true;
			curXiuXianTime = 0f;
			mbPlayAnim = false;
			curXiuXianAnim = null;
			curXiuXianSound = null;
		}
	}

	public void ExitXiuXian()
	{
		if (mbXiuXian)
		{
			mbXiuXian = false;
			curXiuXianTime = 0f;
			mbPlayAnim = false;
			curXiuXianAnim = null;
			curXiuXianSound = null;
			if (npcController != null && npcController.m_AnimationComponent != null)
			{
				npcController.m_AnimationComponent.BreakPrimAnm();
				npcController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
			}
			if (NpcBubbleChatView.Instance != null && npcController != null)
			{
				NpcBubbleChatView.Instance.AddToRemoveList(npcController.guid);
			}
		}
	}

	public bool IsCurAnimMatchDialog(Dialoguelist dialog)
	{
		if (dialog == null)
		{
			return true;
		}
		if (mbXiuXian && mbPlayAnim)
		{
			string xiuxianAnimCondition = dialog.xiuxianAnimCondition;
			if (Tools.IsStrAvailable(xiuxianAnimCondition))
			{
				return xiuxianAnimCondition.Contains(curXiuXianAnim);
			}
		}
		return true;
	}

	private void PlayAnim()
	{
		if (AppGame.Instance.mbPauseXiuXianAndPaoPao || npcXiuXianAnim == null || npcController == null || npcController.m_NpcEntity == null || npcController.m_NpcEntity.m_NpcPrototype == null || !npcController.m_MeshComponent.m_MeshObject.activeInHierarchy)
		{
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < npcXiuXianAnim.conds.Length; i++)
		{
			if (AnswerViewNew.IsMatchMultCondition(npcXiuXianAnim.conds[i], 0) && Tools.IsStrAvailable(npcXiuXianAnim.animAndPopIds[i]) && npcXiuXianAnim.animAndPopIds[i].Contains("&" + npcController.m_NpcEntity.m_NpcPrototype.bubblegroupid))
			{
				list.Add(npcXiuXianAnim.animAndPopIds[i]);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		int index = Random.Range(0, list.Count);
		string[] array = list[index].Split('|');
		if (array.Length == 0)
		{
			return;
		}
		int num = Random.Range(0, array.Length);
		string[] array2 = array[num].Split('&');
		if (array2.Length != 2)
		{
			return;
		}
		curXiuXianAnim = array2[0];
		npcController.m_AnimationComponent.PlayAnim(curXiuXianAnim);
		mbPlayAnim = true;
		int popid = int.Parse(array2[1]);
		Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(npcController.guid, popid, RandomTalk.RANDOMTALKTYPE.RT_XIUXIANANIM);
		if (!Tools.IsStrAvailable(npcXiuXianAnim.sound) || !(Vector3.Distance(npcController.Position, PlayerController.Instance.Position) < 5.5f))
		{
			return;
		}
		string[] array3 = npcXiuXianAnim.sound.Split('|');
		if (array3.Length != 0)
		{
			int num2 = Random.Range(0, array3.Length);
			if (Tools.IsStrAvailable(array3[num2]))
			{
				AudioController.Play(array3[num2]);
				curXiuXianSound = array3[num2];
			}
		}
	}

	public List<string> GetAllAnims()
	{
		List<string> result = new List<string>();
		if (npcXiuXianAnim != null)
		{
			return npcXiuXianAnim.anims;
		}
		return result;
	}
}
