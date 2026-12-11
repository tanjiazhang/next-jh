using UnityEngine;

namespace SweetPotato;

public class EntrustTargetData
{
	public long m_spawnPointId;

	public long m_WaitEntrustTargetNpcId;

	public long m_WaitEntrustTargetItemId;

	public long m_WaitEntrustFromNpcId;

	public Vector3 m_CachedTargetPos = Vector3.zero;

	public int m_WaitEntrustTargetDialogId;

	public int m_WaitEntrustDialogId;

	public float m_CachedTargetPosTime;

	public bool m_dynamicRefreshNpc;
}
