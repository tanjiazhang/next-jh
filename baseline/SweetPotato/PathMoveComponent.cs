using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class PathMoveComponent
{
	public delegate void OnPathMoveFinished();

	private UnitController m_UnitController;

	private Vector3 m_Direction;

	private Vector3 m_PathPos;

	private List<Vector3> m_movePath = new List<Vector3>();

	private int m_curPathIndex;

	private float m_speed = 4f;

	private bool m_bUpdateRotation;

	private bool MbConsiderCollision;

	private float m_collisonDis = 1.6f;

	public OnPathMoveFinished _OnPathMoveFinished;

	public bool Enable { get; set; }

	public bool MbPathMoveFinished { get; set; }

	public PathMoveComponent(UnitController _unit)
	{
		m_UnitController = _unit;
		m_Direction = Vector3.zero;
		m_PathPos = Vector3.zero;
		m_movePath.Clear();
		m_curPathIndex = 0;
		Enable = true;
		m_bUpdateRotation = true;
		MbPathMoveFinished = true;
		MbConsiderCollision = false;
	}

	public void Update()
	{
		if (Enable && !MbPathMoveFinished)
		{
			UpdateMoveToPosition();
		}
	}

	public void MovePathJumpToEnd()
	{
		if (!MbPathMoveFinished && m_movePath.Count > 0)
		{
			m_UnitController.SetPosition(m_movePath[m_movePath.Count - 1]);
			m_UnitController.m_AnimationComponent.m_curSaveAnimString = "idle";
		}
	}

	public void SetMovePath(List<Vector3> path, float speed = 0f, bool mbUpdateRotation = true, bool mbConsiderCollision = false, float collisonDis = 1.6f)
	{
		if (path.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < path.Count; i++)
		{
			m_movePath.Add(path[i]);
		}
		if (speed != 0f)
		{
			m_speed = speed;
		}
		m_bUpdateRotation = mbUpdateRotation;
		MbConsiderCollision = mbConsiderCollision;
		m_collisonDis = collisonDis;
		if (MbConsiderCollision)
		{
			CharacterController component = m_UnitController.GetComponent<CharacterController>();
			if ((bool)component)
			{
				component.stepOffset = 0f;
			}
		}
		SetMoveToPositionFinished(isFinished: false);
	}

	public void ClearMovePath()
	{
		m_movePath.Clear();
		m_curPathIndex = 0;
	}

	public void SetMoveToPositionFinished(bool isFinished)
	{
		if (MbPathMoveFinished == isFinished)
		{
			return;
		}
		MbPathMoveFinished = isFinished;
		if (MbPathMoveFinished)
		{
			if (MbConsiderCollision)
			{
				CharacterController component = m_UnitController.GetComponent<CharacterController>();
				if ((bool)component)
				{
					component.stepOffset = 0.8f;
				}
			}
			m_movePath.Clear();
			m_curPathIndex = 0;
			m_bUpdateRotation = true;
			MbConsiderCollision = false;
			if (_OnPathMoveFinished != null)
			{
				_OnPathMoveFinished();
			}
			return;
		}
		if (m_bUpdateRotation)
		{
			Vector3 dir = m_movePath[0] - m_UnitController.transform.position;
			dir.Normalize();
			if (dir.x != 0f || dir.z != 0f)
			{
				m_UnitController.SetDirection(dir, isImmi: false);
			}
		}
		m_PathPos = m_UnitController.transform.position;
	}

	private void UpdateMoveToPosition()
	{
		if (m_movePath.Count != 0)
		{
			Vector3 vector = m_movePath[m_curPathIndex];
			float num = m_speed * Time.deltaTime;
			float magnitude = (m_PathPos - vector).magnitude;
			if (magnitude <= num || (MbConsiderCollision && magnitude < m_collisonDis) || (double)magnitude < 0.01)
			{
				if (MbConsiderCollision && magnitude >= m_collisonDis)
				{
					Vector3 normalized = (vector - m_PathPos).normalized;
					m_UnitController.SetPosition(vector - normalized * m_collisonDis);
				}
				else
				{
					FinishSinglePathPoint(vector, num, magnitude);
				}
			}
			else
			{
				Vector3 vector2 = vector - m_PathPos;
				vector2.Normalize();
				m_PathPos += vector2 * num;
				m_UnitController.SetPosition(m_PathPos);
			}
		}
		else
		{
			SetMoveToPositionFinished(isFinished: true);
		}
	}

	private void FinishSinglePathPoint(Vector3 waypos, float moveDist, float wayDist)
	{
		CharacterController component = m_UnitController.GetComponent<CharacterController>();
		if (m_curPathIndex == m_movePath.Count - 1)
		{
			if (MbConsiderCollision && component != null)
			{
				Vector3 normalized = (waypos - component.transform.position).normalized;
				float magnitude = (waypos - component.transform.position).magnitude;
				if (Physics.Raycast(component.transform.position + new Vector3(0f, 0.5f, 0f), normalized, magnitude))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("waypos:{0},characterController.transform.position:{1}", waypos, component.transform.position);
					}
					Vector3 motion = waypos - component.transform.position;
					CollisionFlags collisionFlags = component.Move(motion);
					if (collisionFlags == CollisionFlags.Sides)
					{
						collisionFlags = component.Move(motion);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("new pos:" + component.transform.position.ToString() + ":" + collisionFlags);
					}
				}
				else
				{
					m_UnitController.SetPosition(waypos);
				}
			}
			else
			{
				m_UnitController.SetPosition(waypos);
			}
			SetMoveToPositionFinished(isFinished: true);
			return;
		}
		Vector3 vector;
		do
		{
			moveDist -= wayDist;
			waypos = m_movePath[m_curPathIndex];
			m_curPathIndex++;
			vector = m_movePath[m_curPathIndex];
			wayDist = (vector - waypos).magnitude;
			if (m_curPathIndex == m_movePath.Count - 1)
			{
				if (wayDist < moveDist)
				{
					moveDist = wayDist;
				}
				break;
			}
		}
		while (wayDist <= moveDist);
		Vector3 vector2 = vector - waypos;
		vector2.Normalize();
		if (m_bUpdateRotation)
		{
			m_UnitController.SetDirection(vector2, isImmi: false);
		}
		m_PathPos = waypos + vector2 * moveDist;
		m_UnitController.SetPosition(m_PathPos);
	}
}
