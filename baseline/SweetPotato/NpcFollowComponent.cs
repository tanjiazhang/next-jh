using UnityEngine;

namespace SweetPotato;

public class NpcFollowComponent : MonoBehaviour
{
	public bool m_bFollowClick;

	public bool m_bFollowTrigger;

	public bool m_bFollowing;

	public int m_bFollowPos = 1;

	public NpcController npcController => GetComponent<NpcController>();

	public void Awake()
	{
		m_bFollowClick = true;
	}

	public void OnDestroy()
	{
		m_bFollowClick = false;
		m_bFollowTrigger = false;
		m_bFollowing = false;
		m_bFollowPos = 1;
	}

	public void CalFollowPos()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Team.m_questFollowNpc == npcController.m_Entity.guid)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_Team.GetFollowNpc() == 0L)
			{
				m_bFollowPos = 1;
			}
			else
			{
				m_bFollowPos = 2;
			}
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_Team.GetFollowNpc() == npcController.m_Entity.guid)
		{
			m_bFollowPos = 1;
		}
	}

	public void Follow(bool findFhy = true)
	{
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			npcController.Sync();
			Vector3 pos = PlayerController.Instance.Position - PlayerController.Instance.transform.forward * 1.5f * m_bFollowPos;
			npcController.SetPosition(pos, findFhy);
			npcController.Rotation = PlayerController.Instance.Rotation;
			m_bFollowing = true;
		}
	}

	public void UnFollow()
	{
		m_bFollowing = false;
		npcController.SetPosition(npcController.m_Entity.savePos);
		npcController.transform.eulerAngles = new Vector3(0f, npcController.m_Entity.saveAngleY, 0f);
		if (npcController.m_Entity.saveAnim != "")
		{
			npcController.m_AnimationComponent.ClearPrimAnm();
			npcController.m_AnimationComponent.ClearSecondAnm();
			npcController.m_AnimationComponent.PlayPriAnim(npcController.m_Entity.saveAnim);
		}
	}
}
