using UnityEngine;

namespace SweetPotato;

public class NpcEnvironmentComponent
{
	private NpcController npcController;

	private NpcEnvironmentSound npcEnvironmentSound;

	private bool mbPlay;

	public NpcEnvironmentComponent(NpcController _npcController)
	{
		npcController = _npcController;
		if (npcController.m_NpcEntity.m_NpcPrototypeBase != null && !AppGame.Instance.mbPauseXiuXianAndPaoPao)
		{
			npcEnvironmentSound = NpcEnvironmentSound.GetInfoById(npcController.m_NpcEntity.m_NpcPrototypeBase.id);
			if (npcEnvironmentSound != null)
			{
				mbPlay = false;
			}
		}
	}

	public void ManagedUpdate()
	{
		if (!npcController.m_MeshComponent.IsLoadComplete() || npcEnvironmentSound == null)
		{
			return;
		}
		if (Vector3.Distance(npcController.Position, PlayerController.Instance.Position) < (float)npcEnvironmentSound.dis)
		{
			if (!mbPlay)
			{
				AudioController.Play(npcEnvironmentSound.sound);
				mbPlay = true;
			}
			else if (!AudioController.IsPlaying(npcEnvironmentSound.sound))
			{
				AudioController.Play(npcEnvironmentSound.sound);
			}
		}
		else if (mbPlay)
		{
			AudioController.Stop(npcEnvironmentSound.sound);
			mbPlay = false;
		}
	}
}
