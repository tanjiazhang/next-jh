using UnityEngine;

namespace SweetPotato;

public class TeleportController : LocatableController
{
	public enum EnterState
	{
		outState,
		enterState,
		stayState
	}

	public teleport_spot m_teleportPrototype;

	private EnterState curEnterState;

	public override void ConfigComponent()
	{
		Vector3 position = new Vector3(m_teleportPrototype.x, m_teleportPrototype.y, m_teleportPrototype.z);
		base.gameObject.transform.position = position;
		if (m_entity != null)
		{
			m_entity.m_EntityType = EntityType.P_TELEPORT;
		}
		base.ConfigComponent();
		m_MeshComponent.LoadMesh((uint)m_teleportPrototype.displayerid);
		MiniMapTable.Instance.ShowLocatable(m_teleportPrototype.id, isShow: true);
	}

	protected override void OnDestroy()
	{
		MiniMapTable.Instance.ShowLocatable(m_teleportPrototype.id, isShow: false);
		base.OnDestroy();
	}

	public override void LoadBodyComplete(Object obj, LoadFinishedProcessor _customParams)
	{
		base.LoadBodyComplete(obj, _customParams);
	}

	public void DoAction()
	{
		WorldManager.Instance.TeleportToBornPoint(m_teleportPrototype.targetmapid, m_teleportPrototype.targetbornid);
	}

	public override void ManagedUpdate()
	{
		if (m_MeshComponent.m_MeshObject == null || !m_MeshComponent.m_MeshObject.gameObject.activeSelf || PlayerController.Instance == null)
		{
			return;
		}
		if ((base.transform.position - PlayerController.Instance.transform.position).sqrMagnitude < 2f)
		{
			if (curEnterState == EnterState.outState)
			{
				curEnterState = EnterState.enterState;
			}
			else
			{
				curEnterState = EnterState.stayState;
			}
			if (m_teleportPrototype.scriptid == 0)
			{
				DoAction();
			}
		}
		else
		{
			curEnterState = EnterState.outState;
		}
	}
}
