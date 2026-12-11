using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato.laoying;

public class LaoYing : MonoBehaviour
{
	private float leaveTime;

	private static GameObject m_LoadedWanderPointsObj;

	private PlayerController _playerController;

	private void Awake()
	{
		MeshCollider component = base.transform.GetComponent<MeshCollider>();
		if (component != null)
		{
			component.isTrigger = true;
		}
		if (m_LoadedWanderPointsObj == null)
		{
			m_LoadedWanderPointsObj = Resources.Load<GameObject>("Prefab/LaoYing_1");
		}
		RandomOneFlyPoints();
	}

	public void RandomOneFlyPoints()
	{
		int num = Random.Range(0, m_LoadedWanderPointsObj.transform.childCount);
		if (num < m_LoadedWanderPointsObj.transform.childCount)
		{
			Transform child = m_LoadedWanderPointsObj.transform.GetChild(num);
			if (child.name.Equals("100"))
			{
				RandomOneFlyPoints();
				return;
			}
			if (child.transform.childCount > 0)
			{
				SetVulturePoints(child);
			}
		}
		if (!base.gameObject.transform.parent.parent.name.Equals("qiyu_ying1"))
		{
			return;
		}
		for (int i = 0; i < m_LoadedWanderPointsObj.transform.childCount; i++)
		{
			Transform child2 = m_LoadedWanderPointsObj.transform.GetChild(i);
			if (child2.gameObject.name.Equals("1"))
			{
				SetVulturePoints(child2);
			}
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		TriggerEnter(other.transform);
	}

	private void OnCollisionExit(Collision other)
	{
		leaveTime = Time.time;
	}

	private void TriggerEnter(Transform other)
	{
		PlayerController playerController = other.transform.GetComponent<PlayerController>();
		if (playerController == null)
		{
			playerController = other.transform.GetComponentInParent<PlayerController>();
		}
		if (playerController != null && Time.time - leaveTime >= 1f && playerController.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_STAND_IN_LAOYING)
		{
			leaveTime = Time.time;
			playerController.m_PlayerStateComponent.m_LaoYingObj = base.transform.parent.FindChildCustom<Transform>("Body");
			playerController.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_STAND_IN_LAOYING);
			_playerController = playerController;
			if (!AutomatScriptManager.Instance.IsExeScript(3804L, playerController.m_Entity))
			{
				AutomatScriptManager.Instance.ExeScript(3804L, playerController.m_Entity, AutomatScript.ScriptType.ST_NONE);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		TriggerEnter(other.transform);
	}

	private void OnTriggerExit(Collider other)
	{
		leaveTime = Time.time;
	}

	public void EnterNewHour(int mGameTimeYear, int mGameTimeMonth, int mGameTimeDay, int mGameTimeHour)
	{
		if (!base.gameObject.transform.parent.parent.name.Equals("qiyu_ying1"))
		{
			return;
		}
		if (mGameTimeHour >= 13 && mGameTimeHour < 15)
		{
			for (int i = 0; i < m_LoadedWanderPointsObj.transform.childCount; i++)
			{
				Transform child = m_LoadedWanderPointsObj.transform.GetChild(i);
				if (child.gameObject.name.Equals("100"))
				{
					SetVulturePoints(child);
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("当前游戏时间 {0}点 老鹰切换100路径", mGameTimeHour);
			}
		}
		else
		{
			RandomOneFlyPoints();
		}
	}

	private void SetVulturePoints(Transform pointsParent)
	{
		if (pointsParent.transform.childCount > 0)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < pointsParent.transform.childCount; i++)
			{
				list.Add(pointsParent.transform.GetChild(i).transform.position);
			}
			Vulture componentInParent = GetComponentInParent<Vulture>();
			if (componentInParent != null && list.Count > 0)
			{
				componentInParent.SetWanderPoints(list);
			}
		}
	}
}
