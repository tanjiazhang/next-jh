using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine;

public class JailState
{
	public Vector3 movePos;

	public long npcId;

	public long jailId;

	public NpcEntity GetNpcEntity()
	{
		return WorldManager.Instance.GetEntity(npcId) as NpcEntity;
	}

	public void SetMovePos()
	{
		JailInfo infoById = JailInfo.GetInfoById(jailId);
		if (infoById.move != 0)
		{
			int npcid = JailInfo.GetInfoById(jailId).npcid;
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
			NpcController npcController = GetNpcEntity().m_UnitController as NpcController;
			if (npcEntity != null && !(npcEntity.m_Controller == null) && !(npcController == null))
			{
				movePos = Tools.PolarCoordinates(npcEntity.savePos, Random.Range(0, 360), infoById.length);
				Vector3 dest = movePos;
				npcController.TryMoveToPos(dest);
			}
		}
	}

	public void CheckFriendHelp()
	{
		NpcController npcController = GetNpcEntity().m_UnitController as NpcController;
		if (!(npcController != null))
		{
			return;
		}
		List<long> jailNpcRelation = RelationShipManager.Instance.GetJailNpcRelation(npcController.guid);
		if (jailNpcRelation.Count <= 0)
		{
			return;
		}
		long guid = jailNpcRelation[Random.Range(0, jailNpcRelation.Count)];
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(55225L) as NpcEntity;
		npcEntity.savePos = npcEntity2.savePos;
		NpcController revengerController = npcEntity.m_Controller as NpcController;
		if (revengerController != null)
		{
			revengerController.m_MoveComponent.AutoFindWay(Tools.GetForwardPostionWithinAngleDistance(PlayerController.Instance), 0.5f, 1.5f, delegate
			{
				revengerController.EnterRevenge();
			});
			PlayerController.Instance.m_PlayerEntity.m_JailFriendHelp = true;
		}
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("npcId", npcId);
		data.WriteProperty("jailId", jailId);
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("npcId"))
		{
			npcId = (int)data["npcId"];
		}
		if (data.ContainsKey("jailId"))
		{
			jailId = (int)data["jailId"];
		}
	}
}
