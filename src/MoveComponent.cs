using System;
using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.AI;

public class MoveComponent
{
	public delegate void OnNavFinish();

	public UnitController m_UnitController;

	public NavMeshAgent agent;

	public float speed = 2f;

	public bool ispathfinding;

	private OnNavFinish NavFinish;

	public Vector3 m_PivotPoint;

	private float m_angled;

	private float m_targetAngle;

	private float m_angularSpeed;

	private float m_RotateRadius;

	public bool m_IsMoveRotate;

	public int m_nTargetSlot;

	private bool m_ReverseClock = true;

	private float m_Pendingtime;

	private float m_KaTime;

	private Vector3 m_LastKaPos;

	private Vector2 smoothDeltaPosition = Vector2.zero;

	public NavMeshPathStatus lastPathStatus;

	private Action m_LastOnfinish;

	private string m_LastAnim;

	private Vector3 m_LastDest;

	private float m_LastSpeed;

	private bool m_FrontFace = true;

	private Coroutine m_AutoFindWayRealCoroutine;

	public ThreadRequestElement requestThreadRequest;

	public Vector3 m_PathPoint;

	public bool m_HasPathPoint;

	public int m_FindPathPoint2Count;

	public NavMeshPath m_NavPath;

	public NpcEntity m_Entity => m_UnitController.m_Entity;

	public RequestNavPath navPath
	{
		get
		{
			if (requestThreadRequest == null)
			{
				return null;
			}
			if (!requestThreadRequest.isDone || !ispathfinding)
			{
				return null;
			}
			return requestThreadRequest.request;
		}
	}

	public static bool USECUSTOMNAVMESH => false;

	public bool IsFinding => m_AutoFindWayRealCoroutine != null;

	public bool GetDestination(ref Vector3 dest)
	{
		if (navPath != null)
		{
			dest = navPath.EndPosition;
			return true;
		}
		if (agent != null && agent.updatePosition)
		{
			dest = agent.destination;
			return true;
		}
		return false;
	}

	public MoveComponent(UnitController _unit)
	{
		if (_unit == null)
		{
			return;
		}
		m_UnitController = _unit;
		if (USECUSTOMNAVMESH)
		{
			agent = _unit.gameObject.GetComponent<NavMeshAgent>();
			if (agent != null)
			{
				agent.enabled = false;
				UnityEngine.Object.Destroy(agent);
				agent = null;
			}
		}
		else
		{
			agent = Tools.ExtAddComp<NavMeshAgent>(_unit.gameObject);
			agent.radius = 0.05f;
			agent.height = 0.05f;
			agent.angularSpeed = 1200f;
			agent.autoRepath = true;
			agent.enabled = false;
			agent.acceleration = 100f;
			agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
		}
	}

	public void MoveToTargetRotate(Vector3 pivotPoint, Vector3 targetPoint, float speed)
	{
		StopFindWay();
		m_PivotPoint = pivotPoint;
		m_angularSpeed = speed;
		m_RotateRadius = (m_UnitController.transform.position - pivotPoint).magnitude;
		m_angled = Tools.Angle(m_UnitController.transform.position - pivotPoint);
		m_targetAngle = Tools.Angle(targetPoint - pivotPoint);
		float num = m_targetAngle - m_angled;
		if (num >= 0f && num <= 180f)
		{
			m_ReverseClock = false;
			m_UnitController.m_AnimationComponent.PlayAnim("combatwalk_left");
		}
		else if (num > 180f)
		{
			m_targetAngle -= 360f;
			m_ReverseClock = true;
			m_UnitController.m_AnimationComponent.PlayAnim("combatwalk_right");
		}
		else if (num < 0f && num >= -180f)
		{
			m_ReverseClock = true;
			m_UnitController.m_AnimationComponent.PlayAnim("combatwalk_right");
		}
		else if (num < -180f)
		{
			m_ReverseClock = false;
			m_targetAngle += 360f;
			m_UnitController.m_AnimationComponent.PlayAnim("combatwalk_left");
		}
		m_IsMoveRotate = true;
	}

	public void StopMoveRotate(bool playAnim = true)
	{
		m_IsMoveRotate = false;
		if (playAnim)
		{
			m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
	}

	public void UpdateMoveRotate()
	{
		float x = m_RotateRadius * Mathf.Cos(m_angled * (MathF.PI / 180f));
		float z = m_RotateRadius * Mathf.Sin(m_angled * (MathF.PI / 180f));
		Vector3 motion = new Vector3(x, 0f, z) + m_PivotPoint - m_UnitController.transform.position;
		motion.y = -0.1f;
		_ = m_UnitController.transform.position;
		if (m_UnitController.m_CharacterController.Move(motion) == CollisionFlags.Sides)
		{
			m_IsMoveRotate = false;
			m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		}
		if (!m_ReverseClock)
		{
			m_angled += m_angularSpeed * Time.deltaTime % 360f;
			if (m_angled > m_targetAngle)
			{
				m_IsMoveRotate = false;
				m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
			}
		}
		else
		{
			m_angled -= m_angularSpeed * Time.deltaTime % 360f;
			if (m_angled < m_targetAngle)
			{
				m_IsMoveRotate = false;
				m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
			}
		}
		Vector3 pivotPoint = m_PivotPoint;
		pivotPoint.y = m_UnitController.transform.position.y;
		m_UnitController.transform.LookAt(pivotPoint);
		Debug.DrawLine(m_PivotPoint, m_UnitController.transform.position, Color.red);
	}

	public static Vector3 GetPositionOnNavMesh(Vector3 pos, float maxDistance = 2f)
	{
		if (USECUSTOMNAVMESH)
		{
			if (NavMeshMgr.Instance != null)
			{
				NavMeshMgr.Instance.FindClosestCell(ref pos);
			}
			return pos;
		}
		if (NavMesh.SamplePosition(pos, out var hit, maxDistance, -1))
		{
			return hit.position;
		}
		return pos;
	}

	public static bool GetPositionOnNavMesh(Vector3 pos, out Vector3 hitPos, float maxDistance = 2f)
	{
		if (USECUSTOMNAVMESH)
		{
			if (NavMeshMgr.Instance != null)
			{
				hitPos = pos;
				if (NavMeshMgr.Instance.FindClosestCell(ref hitPos) != null)
				{
					return true;
				}
			}
			hitPos = pos;
			return false;
		}
		maxDistance = ((maxDistance < 1f) ? 1f : maxDistance);
		if (NavMesh.SamplePosition(pos, out var hit, maxDistance, -1))
		{
			hitPos = hit.position;
			return true;
		}
		hitPos = pos;
		return false;
	}

	public void Update()
	{
		if (WorldManager.Instance.m_bLoadingScene)
		{
			return;
		}
		if (ispathfinding)
		{
			if (IsFinding || navPath == null)
			{
				return;
			}
			navPath.update();
			m_UnitController?.m_Entity?.UpdateBlockIndex();
			MainView.instance?.m_MapPart?.m_MarkPosChangedNpcIds.Add(m_UnitController.guid);
			if (AppGame.Instance.optimizeNpcCull && m_UnitController.m_Index != -1)
			{
				WorldManager.Instance.SetSpherePosition(m_UnitController.transform.position, m_UnitController.m_Index);
			}
			for (int i = 0; i < navPath.paths.Count - 1; i++)
			{
				Debug.DrawLine(navPath.paths[i], navPath.paths[i + 1], Color.red, 10f);
			}
			if ((navPath.EndPosition - navPath.nextPosition).XZ().magnitude <= navPath.stoppingDistance + 0.02f)
			{
				Vector3 vector = navPath.EndPosition;
				ispathfinding = false;
				m_UnitController.m_SlopMove = false;
				int layerMask = 1;
				if (Physics.Raycast(vector + new Vector3(0f, 2f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo, 4.5f, layerMask))
				{
					vector = hitInfo.point;
				}
				m_UnitController.SetPosition(vector, findFhy: false);
				requestThreadRequest.startPos = m_UnitController.gameObject.transform.position;
				m_UnitController.ResetSlot();
				NavFinish?.Invoke();
				return;
			}
			Vector3 dir = navPath.dir;
			dir.y = 0f;
			m_UnitController.transform.rotation = Quaternion.LookRotation(dir);
			Vector3 vector2 = navPath.nextPosition;
			int layerMask2 = 1;
			if (Physics.Raycast(vector2 + new Vector3(0f, 2f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo2, 4f, layerMask2))
			{
				vector2 = hitInfo2.point;
			}
			else
			{
				for (int j = 0; j < navPath.paths.Count - 1; j++)
				{
					Debug.DrawLine(navPath.paths[j], navPath.paths[j + 1], Color.red, 10f);
				}
			}
			m_UnitController.SetPosition(vector2, findFhy: false);
			requestThreadRequest.startPos = m_UnitController.gameObject.transform.position;
		}
		else if (m_IsMoveRotate)
		{
			UpdateMoveRotate();
		}
	}

	public void StopAndSetDes()
	{
		ispathfinding = false;
		m_UnitController.m_SlopMove = false;
		m_UnitController.ResetSlot();
		m_UnitController.SetSpherePosition();
		NavFinish?.Invoke();
	}

	public bool IsNavStop()
	{
		return !ispathfinding;
	}

	public void StopFindWay(bool playAnim = true, bool isCustomAnim = false)
	{
		if (m_AutoFindWayRealCoroutine != null)
		{
			m_UnitController.StopCoroutine(m_AutoFindWayRealCoroutine);
			m_AutoFindWayRealCoroutine = null;
		}
		if (agent != null)
		{
			if (agent.isActiveAndEnabled)
			{
				agent.isStopped = true;
			}
			agent.enabled = false;
		}
		if (m_Entity != null)
		{
			m_Entity.ispathfinding = false;
		}
		ispathfinding = false;
		if (requestThreadRequest != null && !requestThreadRequest.isDone)
		{
			requestThreadRequest.isCancel = true;
		}
		else if (requestThreadRequest != null)
		{
			requestThreadRequest.startPos = m_UnitController.gameObject.transform.position;
		}
		if (playAnim)
		{
			m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, isCustomAnim);
		}
		m_UnitController.SetSpherePosition();
	}

	public void Pause()
	{
		if (agent != null)
		{
			m_LastDest = agent.destination;
			m_LastSpeed = agent.speed;
		}
		else if (navPath != null)
		{
			m_LastDest = navPath.EndPosition;
			m_LastSpeed = navPath.speed;
		}
		StopFindWay(playAnim: true, isCustomAnim: true);
	}

	public void Resume()
	{
		AutoFindWay(m_LastDest, 0.1f, m_LastSpeed, m_LastOnfinish, STATE_ID.STATE_ID_NONE, playAnim: true, frontFace: true, m_LastAnim);
	}

	public void StartFindWay()
	{
		if (!agent.enabled)
		{
			agent.enabled = true;
		}
		agent.isStopped = false;
		if (m_Entity != null)
		{
			m_Entity.ispathfinding = true;
		}
		m_UnitController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_RUN);
	}

	public bool IsMovingToTarget(Vector3 destPos, float dist)
	{
		if ((m_UnitController.gameObject.transform.position - destPos).XZ().sqrMagnitude <= dist * dist)
		{
			return true;
		}
		if (requestThreadRequest == null)
		{
			return false;
		}
		if (!requestThreadRequest.isDone || (Mathf.Abs(requestThreadRequest.startPos.x - m_UnitController.gameObject.transform.position.x) < 0.01f && Mathf.Abs(requestThreadRequest.startPos.z - m_UnitController.gameObject.transform.position.z) < 0.01f && Mathf.Abs(requestThreadRequest.endPos.x - destPos.x) < 0.01f && Mathf.Abs(requestThreadRequest.endPos.z - destPos.z) < 0.01f))
		{
			return true;
		}
		return false;
	}

	public bool AutoFindWay(Vector3 dest, float stoppingDistance, float speed = 0f, Action onfinish = null, STATE_ID state = STATE_ID.ACTION_STATE_RUN, bool playAnim = true, bool frontFace = true, string customAnim = "", bool speedIsZero = false, int maxstep = 1024)
	{
		if (IsMovingToTarget(dest, stoppingDistance))
		{
			return true;
		}
		if (agent != null)
		{
			if (!agent.enabled)
			{
				agent.enabled = true;
			}
			if (!agent.isOnNavMesh)
			{
				agent.transform.position = GetPositionOnNavMesh(agent.transform.position);
			}
			if (!agent.isOnNavMesh)
			{
				agent.enabled = false;
				return false;
			}
		}
		bool waitFrame = false;
		if (m_AutoFindWayRealCoroutine != null)
		{
			m_UnitController.StopCoroutine(m_AutoFindWayRealCoroutine);
			m_AutoFindWayRealCoroutine = null;
		}
		if (speed == 0f)
		{
			speed = m_UnitController.GetSpeed();
		}
		if (requestThreadRequest == null)
		{
			requestThreadRequest = new ThreadRequestElement();
		}
		requestThreadRequest.endPos = dest;
		requestThreadRequest.startPos = m_UnitController.gameObject.transform.position;
		m_AutoFindWayRealCoroutine = m_UnitController.StartCoroutine(AutoFindWayReal(dest, stoppingDistance, speed, onfinish, state, playAnim, frontFace, customAnim, speedIsZero, waitFrame, maxstep));
		return true;
	}

	public IEnumerator AutoFindWayReal(Vector3 dest, float stoppingDistance, float speed = 0f, Action onfinish = null, STATE_ID state = STATE_ID.ACTION_STATE_RUN, bool playAnim = true, bool frontFace = true, string customAnim = "", bool speedIsZero = false, bool waitFrame = true, int maxstep = 1024)
	{
		if (state == STATE_ID.ACTION_STATE_IDLE || state == STATE_ID.ACTION_STATE_IDLE1)
		{
			state = STATE_ID.ACTION_STATE_WALK;
		}
		ispathfinding = true;
		if (waitFrame)
		{
			yield return null;
		}
		m_UnitController.ResetSlot();
		if (agent != null)
		{
			if (!agent.enabled)
			{
				agent.enabled = true;
			}
			agent.updatePosition = false;
			agent.stoppingDistance = stoppingDistance;
			agent.updateRotation = false;
			agent.speed = speed;
			agent.SetDestination(GetPositionOnNavMesh(dest));
			agent.isStopped = false;
			while (agent.pathPending)
			{
				yield return null;
			}
			m_NavPath = agent.path;
			requestThreadRequest.request.Clear();
			if (navPath != null)
			{
				navPath.speed = speed;
				navPath.StartPosition = ((m_NavPath.corners.Length != 0) ? m_NavPath.corners[0] : agent.transform.position);
				navPath.EndPosition = ((m_NavPath.corners.Length != 0) ? m_NavPath.corners[m_NavPath.corners.Length - 1] : agent.destination);
				navPath.stoppingDistance = stoppingDistance;
				for (int i = 0; i < m_NavPath.corners.Length; i++)
				{
					navPath.paths.Add(m_NavPath.corners[i]);
				}
			}
			else
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("npcid = {0} navpath is null", m_UnitController.guid);
				}
				m_UnitController.m_entity.savePos = dest;
			}
		}
		else
		{
			if (!requestThreadRequest.isDone)
			{
				requestThreadRequest.isCancel = true;
				while (!requestThreadRequest.isDone)
				{
					yield return null;
				}
			}
			while (NavMeshMgr.Instance.RequestNavMeshCount > 3)
			{
				yield return null;
			}
			int findError = 0;
			NavMeshMgr.Instance.AsyncRequestNavmeshPath(requestThreadRequest, ref findError, maxstep);
			while (!requestThreadRequest.isDone)
			{
				yield return null;
			}
			if (requestThreadRequest.request == null || requestThreadRequest.request.paths.Count == 0)
			{
				m_AutoFindWayRealCoroutine = null;
				ispathfinding = false;
				if ((findError == 3 || findError == 4) && Debuger.EnableLog)
				{
					Debuger.LogError("Find Path Error : Vector3" + m_UnitController.gameObject.transform.position.ToString() + " to Vector3" + dest.ToString());
				}
				yield break;
			}
			navPath.speed = speed;
			navPath.stoppingDistance = stoppingDistance;
		}
		if (!m_UnitController.IsDead() && playAnim && m_UnitController.m_AnimationComponent != null)
		{
			if (customAnim != null && customAnim != "")
			{
				m_UnitController.m_AnimationComponent.PlayAnim(customAnim);
			}
			else if (m_UnitController.m_AnimationComponent.GetCurState() != state)
			{
				m_UnitController.m_AnimationComponent.EnterState(state);
			}
		}
		m_LastOnfinish = onfinish;
		if (NavFinish != null)
		{
			Delegate[] invocationList = NavFinish.GetInvocationList();
			for (int j = 0; j < invocationList.Length; j++)
			{
				NavFinish = (OnNavFinish)Delegate.Remove(NavFinish, invocationList[j] as OnNavFinish);
			}
		}
		m_FrontFace = frontFace;
		if (speed != 0f)
		{
			this.speed = speed;
		}
		if (speedIsZero)
		{
			this.speed = 0f;
		}
		NavFinish = (OnNavFinish)Delegate.Combine(NavFinish, (OnNavFinish)delegate
		{
			StopFindWay(playAnim, Tools.IsStrAvailable(customAnim));
			if (onfinish != null)
			{
				onfinish();
			}
		});
		m_AutoFindWayRealCoroutine = null;
	}

	public void FindPathPoint2(float minRadius, float maxRadius, Vector3 center, float startAngle = 0f, float endAngle = 360f)
	{
		m_FindPathPoint2Count++;
		m_HasPathPoint = false;
		m_PathPoint = Vector3.zero;
		for (int i = 0; i < 10; i++)
		{
			float num = UnityEngine.Random.Range(minRadius, maxRadius);
			float angle = UnityEngine.Random.Range(startAngle, endAngle);
			Vector3 vector = new Vector3(1f, 0f, 1f);
			vector = Quaternion.AngleAxis(angle, Vector3.up) * vector;
			vector *= num;
			if (GetPositionOnNavMesh(center + vector, out var hitPos))
			{
				m_HasPathPoint = true;
				m_PathPoint = hitPos;
				m_FindPathPoint2Count = 0;
				break;
			}
		}
	}

	public void AutoFindWay(float minRadius, float maxRadius, Vector3 center, STATE_ID state = STATE_ID.ACTION_STATE_RUN, Vector3 offset = default(Vector3), float startAngle = 0f, float endAngle = 360f, float speed = 0f, bool justCalPath = false)
	{
		if (m_NavPath == null)
		{
			m_NavPath = new NavMeshPath();
		}
		for (int i = 0; i < 10; i++)
		{
			float num = UnityEngine.Random.Range(minRadius, maxRadius);
			float angle = UnityEngine.Random.Range(startAngle, endAngle);
			if (offset == default(Vector3))
			{
				offset = new Vector3(1f, 0f, 1f);
			}
			offset = Quaternion.AngleAxis(angle, Vector3.up) * offset;
			offset *= num;
			Vector3 vector = center + offset;
			if (NavMesh.CalculatePath(agent.transform.position, GetPositionOnNavMesh(vector, 10f), -1, m_NavPath))
			{
				if (!justCalPath)
				{
					AutoFindWay(vector, 0.1f, speed, null, state);
				}
				break;
			}
		}
	}

	public void AutoFindWay(int targetGuid, float presetAngle, float aeraDistance, STATE_ID state = STATE_ID.ACTION_STATE_RUN, Action onFinish = null)
	{
		UnitController unit = WorldManager.Instance.GetUnit(targetGuid);
		if (!(unit == null))
		{
			float angle = UnityEngine.Random.Range(0f - presetAngle, presetAngle);
			float num = UnityEngine.Random.Range(aeraDistance / 3f, aeraDistance);
			Vector3 value = Quaternion.AngleAxis(angle, Vector3.up) * unit.transform.forward;
			Vector3 vector = unit.transform.position + Vector3.Normalize(value) * num;
			if (m_NavPath == null)
			{
				m_NavPath = new NavMeshPath();
			}
			if (NavMesh.CalculatePath(agent.transform.position, vector, -1, m_NavPath))
			{
				float num2 = ((state == STATE_ID.ACTION_STATE_WALK) ? 1f : 2.5f);
				AutoFindWay(vector, 0.5f, num2, onFinish, state);
			}
		}
	}
}
