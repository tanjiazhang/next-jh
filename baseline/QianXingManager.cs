using System.Collections.Generic;
using Excalibur;
using GameScript.Scripts.FLY;
using SweetPotato;
using UnityEngine;

public class QianXingManager : Singleton<QianXingManager>
{
	private List<NpcController> m_NpcList = new List<NpcController>();

	private List<NpcController> m_AlertNpcList = new List<NpcController>();

	private NpcController lockedNpc;

	private PlayerStateData m_StateData;

	private int m_LayerMask = (1 << LayerManager.layerPlayer) | (1 << LayerManager.layerDefault);

	private List<long> m_SpcialNpcList = new List<long>();

	private PlayerController m_PlayerCon => PlayerController.Instance;

	public void Clear()
	{
		m_SpcialNpcList.Clear();
		m_NpcList.Clear();
		m_AlertNpcList.Clear();
		if (SingletonMonoBehaviour<QianXingUI>.Instance != null)
		{
			SingletonMonoBehaviour<QianXingUI>.Instance.Clear();
		}
	}

	public void ManagedUpdate()
	{
		if (m_StateData == null)
		{
			m_StateData = ResourceManager.Instance.GetPrefabMix<PlayerStateData>("Prefab/PlayerStateData.asset");
		}
		if (m_PlayerCon != null)
		{
			if (m_PlayerCon.IsQianXing)
			{
				UpdateNpcList();
			}
			else
			{
				m_NpcList.Clear();
			}
			UpdateAlertNpcList();
			UpdateNpcAlertValue();
		}
	}

	private void UpdateNpcList()
	{
		for (int num = m_NpcList.Count - 1; num >= 0; num--)
		{
			if (m_NpcList[num] == null || m_NpcList[num].IsDead())
			{
				m_NpcList.RemoveAt(num);
			}
			else if (m_NpcList[num].DisToPlayer > m_StateData.m_AlertRadiusMax)
			{
				m_NpcList.RemoveAt(num);
			}
		}
		NpcController npcController = null;
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			npcController = dir as NpcController;
			if (!(npcController == null) && !npcController.IsDead() && !npcController.m_Entity.IsAnimal() && !m_NpcList.Contains(npcController) && (npcController.m_Entity.IsRandomNpc() || m_SpcialNpcList.Contains(npcController.guid)) && !(npcController.DisToPlayer > m_StateData.m_AlertRadiusMax))
			{
				m_NpcList.Add(npcController);
			}
		}
	}

	private void UpdateAlertNpcList()
	{
		if (m_AlertNpcList.Count > 0)
		{
			for (int num = m_AlertNpcList.Count - 1; num >= 0; num--)
			{
				if (m_AlertNpcList[num] == null)
				{
					SingletonMonoBehaviour<QianXingUI>.Instance.RefreshContainer();
					m_AlertNpcList.RemoveAt(num);
				}
				else if (m_AlertNpcList[num].IsDead() || m_AlertNpcList[num].AlertValue == 0f)
				{
					SingletonMonoBehaviour<QianXingUI>.Instance.RemoveUI(m_AlertNpcList[num].guid);
					m_AlertNpcList.RemoveAt(num);
				}
			}
		}
		if (m_NpcList.Count <= 0)
		{
			return;
		}
		foreach (NpcController npc in m_NpcList)
		{
			if (!m_AlertNpcList.Contains(npc) && IsPlayerInAlertArea(npc) && !HasObstacle(npc))
			{
				m_AlertNpcList.Add(npc);
			}
		}
	}

	private void UpdateNpcAlertValue()
	{
		if (m_AlertNpcList.Count == 0)
		{
			return;
		}
		if (!m_PlayerCon.IsQianXing)
		{
			foreach (NpcController alertNpc in m_AlertNpcList)
			{
				alertNpc.UpdateAlertValue((0f - m_StateData.m_AlertReduceRate) * Time.deltaTime);
			}
			return;
		}
		foreach (NpcController alertNpc2 in m_AlertNpcList)
		{
			if (IsPlayerInAlertArea(alertNpc2) && !HasObstacle(alertNpc2))
			{
				if (alertNpc2.DisToPlayer < m_StateData.m_AlertRadiusMin)
				{
					alertNpc2.UpdateAlertValue(1f);
					continue;
				}
				alertNpc2.UpdateAlertValue(GetAlertAddRate(alertNpc2) * Time.deltaTime);
			}
			else
			{
				alertNpc2.UpdateAlertValue((0f - m_StateData.m_AlertReduceRate) * Time.deltaTime);
			}
			SingletonMonoBehaviour<QianXingUI>.Instance.UpdateUI(alertNpc2.guid);
		}
	}

	public bool IsPlayerInAlertArea(NpcController npcCon)
	{
		Vector3 to = PlayerController.Instance.Position - npcCon.Position;
		to.y = 0f;
		float f = PlayerController.Instance.Position.y - npcCon.Position.y;
		if (to.magnitude > m_StateData.m_AlertRadiusMax || Mathf.Abs(f) > 2f || Vector3.Angle(npcCon.transform.forward, to) > 45f)
		{
			return false;
		}
		return true;
	}

	private float GetAlertAddRate(NpcController npcCon)
	{
		float time = (m_StateData.m_AlertRadiusMax - npcCon.DisToPlayer) / (m_StateData.m_AlertRadiusMax - m_StateData.m_AlertRadiusMin);
		return m_StateData.m_AlertCurve.Evaluate(time);
	}

	public bool HasObstacle(NpcController npcCon)
	{
		Vector3 direction = m_PlayerCon.Position - npcCon.Position;
		direction.y = 0f;
		if (Physics.Raycast(npcCon.Position, direction, out var hitInfo, m_StateData.m_AlertRadiusMax, m_LayerMask) && hitInfo.transform.gameObject.layer == LayerManager.layerPlayer)
		{
			return false;
		}
		if (Physics.Raycast(npcCon.Position + Vector3.up * 0.25f, direction, out var hitInfo2, m_StateData.m_AlertRadiusMax, m_LayerMask) && hitInfo2.transform.gameObject.layer == LayerManager.layerPlayer)
		{
			return false;
		}
		if (Physics.Raycast(npcCon.Position + Vector3.up * 0.5f, direction, out var hitInfo3, m_StateData.m_AlertRadiusMax, m_LayerMask) && hitInfo3.transform.gameObject.layer == LayerManager.layerPlayer)
		{
			return false;
		}
		return true;
	}

	public void AddAlertNpc(long guid)
	{
		if (!m_SpcialNpcList.Contains(guid))
		{
			m_SpcialNpcList.Add(guid);
		}
	}

	public void RemoveAlertNpc(long guid)
	{
		if (m_SpcialNpcList.Contains(guid))
		{
			m_SpcialNpcList.Remove(guid);
		}
	}
}
