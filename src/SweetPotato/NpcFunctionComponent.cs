using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcFunctionComponent : MonoBehaviour
{
	private List<long> m_inTriggerSet = new List<long>();

	private CapsuleCollider m_capsulecollider;

	public NpcController npcController => GetComponent<NpcController>();

	public void Awake()
	{
		m_capsulecollider = npcController.GetComponentInChildren<CapsuleCollider>();
		if (m_capsulecollider != null)
		{
			m_capsulecollider.radius = 5f;
		}
	}

	public void OnDestroy()
	{
		m_inTriggerSet.Clear();
		m_capsulecollider = null;
	}

	public void Update()
	{
		if (WorldManager.Instance.m_bLoadingScene || PlayerController.Instance == null || PlayerController.Instance.m_MeshComponent == null || !PlayerController.Instance.m_MeshComponent.IsLoadComplete() || npcController == null)
		{
			return;
		}
		if (_TriggerCondition(PlayerController.Instance.Position))
		{
			if (!m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
			{
				_onPlayerEnter();
			}
		}
		else if (m_inTriggerSet.Contains(WorldManager.Instance.m_PlayerEntity.guid))
		{
			_onPlayerLeave();
		}
	}

	private void _onPlayerEnter()
	{
	}

	private void _onPlayerLeave()
	{
		m_inTriggerSet.Remove(WorldManager.Instance.m_PlayerEntity.guid);
	}

	private bool _TriggerCondition(Vector3 pos)
	{
		if (!(m_capsulecollider == null))
		{
			return m_capsulecollider.bounds.Contains(pos);
		}
		return false;
	}
}
