using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcPatrolComponent
{
	private NpcController npcController;

	private List<Vector3> patrolWaypointPosList = new List<Vector3>();

	public NpcPatrolComponent(NpcController _npcController)
	{
		npcController = _npcController;
		if (npcController.m_NpcEntity.m_NpcPrototypeBase != null)
		{
			npcController.m_nPatrolIndex = 0;
			int maxcount = Random.Range(3, 8);
			patrolWaypointPosList = WayPoint.GetRandomPoint(npcController.Position, maxcount, 15f);
		}
	}

	public void EnterPatrol()
	{
		if (npcController.m_MeshComponent.IsLoadComplete())
		{
			npcController.MoveAlongPointPatrol(patrolWaypointPosList);
		}
	}

	public void ExitPatrol()
	{
		if (npcController.m_MeshComponent.IsLoadComplete())
		{
			npcController.StopMoveAlongWayPoint();
		}
	}
}
