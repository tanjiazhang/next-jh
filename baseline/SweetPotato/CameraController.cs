using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace SweetPotato;

public class CameraController : CameraBaseController
{
	public float maxCameraScale = 1f;

	public float minCameraScale = 0.3f;

	[HideInInspector]
	public CameraCtrlType m_Camera_type;

	[HideInInspector]
	public CameraCtrlType m_Camera_last_type;

	public ShakeStruct m_ShakeStruct = new ShakeStruct();

	private Vector3 m_OriginalDirection;

	public Vector3 m_targetDirection;

	public Vector3 m_targetDirection_High;

	public Vector3 m_targetDirection_Low;

	public Vector3 m_targetOffset;

	public Vector3 m_targetOffset_High;

	public Vector3 m_targetOffset_Low;

	private Vector3 m_Direction;

	[HideInInspector]
	public Transform m_CameraFollowTrans;

	public Vector3 m_CameraFollowPos = Vector3.zero;

	public Vector3 m_CameraFollowLocalScale = Vector3.zero;

	private Vector3 cameraVelocityPos = Vector3.zero;

	private float cameraVelocityDist;

	private float cameraVelocityScale;

	private float m_CamPosLerpTimeTotal;

	private float m_CamPosLerpTimeLeft;

	private bool m_CamPosLerpExeuted = true;

	private Vector3 m_LerpBeginPos = Vector3.zero;

	private Vector3 m_CurCamPos;

	private Quaternion m_CameraFollowRotation;

	private float m_CamRotationLerpTimeTotal;

	private float m_CamRotationLerpTimeLeft;

	private Quaternion m_LerpBeginRotation;

	private Quaternion m_CurCamRotation;

	private float m_CameraFollowFov;

	private float m_CamFovLerpTimeTotal;

	private float m_CamFovLerpTimeLeft;

	private float m_LerpBeginFov;

	private float m_CurCamFov;

	[HideInInspector]
	public float m_CameraScale = 1f;

	public float m_CameraTargetScale = 1f;

	private float camerafov;

	public Camera m_mainCamera;

	public float m_CameraDistance;

	public float m_CameraTargetDistance;

	[HideInInspector]
	public Vector3 m_CameraPosOffset = Vector3.zero;

	[HideInInspector]
	public Vector3 m_CameraAtPos = Vector3.zero;

	public Vector3 m_CameraAtDir = Vector3.zero;

	public float m_CameraAtDis;

	public Vector3 eularAngle = Vector3.zero;

	protected int m_myCullMask;

	public float cameraClampMin = -60f;

	public float cameraClampMax = 80f;

	public float followEularAngleX = 20f;

	public float followEularAngleY;

	private bool m_isFollowEularAngle;

	private float m_FollowAngleSmoothTime = 1.5f;

	public Vector3 cinematicPos;

	public Vector3 cinematicRot;

	public float cinematicMoveSpeed;

	private bool m_isDirChange;

	private bool m_bCameraRot;

	public bool Is3DCamera = true;

	private Vector3 followNpcStartPos;

	private int followNpcId;

	public bool m_IsMove2CinematicCode;

	public bool IsClickBossComeForm;

	public float targetHeight;

	private float m_SmoothDis;

	private float fvelocity;

	public Vector3 lookAtoffset = new Vector3(0f, 0.78f, 0f);

	public static CameraController Instance { get; set; }

	public Vector3 EularAngle
	{
		get
		{
			return eularAngle;
		}
		set
		{
			if (eularAngle != value)
			{
				eularAngle = value;
				m_bCameraRot = true;
				m_SmoothDis = 0f;
			}
		}
	}

	public Camera MyCamera => m_mainCamera;

	public Vector3 ForwardDir
	{
		get
		{
			if (m_Camera_type == CameraCtrlType.Camera_Follow)
			{
				return m_mainCamera.transform.forward;
			}
			return m_OriginalDirection;
		}
	}

	private Vector3 TopPos
	{
		get
		{
			if (m_CameraFollowTrans != null)
			{
				return m_CameraFollowTrans.transform.position + Vector3.up * targetHeight;
			}
			return m_CameraFollowPos + Vector3.up * targetHeight;
		}
	}

	public void SetAutoFollowDirection(Vector3 moveDirection, float angle)
	{
		if (WorldManager.Instance.m_CurMapinfo.type != 4 && !(angle > 125f))
		{
			m_FollowAngleSmoothTime = angle / 30f;
			m_FollowAngleSmoothTime = Mathf.Clamp(m_FollowAngleSmoothTime, 1f, 4f);
			followEularAngleY = Quaternion.LookRotation(moveDirection).eulerAngles.y;
			m_isFollowEularAngle = true;
		}
	}

	public void EndAutoFollowDirection()
	{
		m_isFollowEularAngle = false;
	}

	public void SetCinematicCode2CurrentPos(Vector3 cPos, Vector3 cRot)
	{
		cinematicPos = cPos;
		cinematicRot = cRot;
	}

	public void SetCinematicCode2FollowNpc(int npcid)
	{
		UnitController unit = WorldManager.Instance.GetUnit(npcid);
		if (unit != null)
		{
			followNpcStartPos = unit.transform.position;
			followNpcId = npcid;
		}
	}

	public void SetCameraCinematic2FixCurrentPos()
	{
		cinematicPos = base.transform.position;
		cinematicRot = base.transform.rotation.eulerAngles;
	}

	public void SetCinematicCode2TargetPos(Vector3 cTargetPos, float duration)
	{
		if (followNpcId != 0)
		{
			Vector3 vector = Vector3.zero;
			UnitController unit = WorldManager.Instance.GetUnit(followNpcId);
			if (unit != null)
			{
				vector = unit.transform.position - followNpcStartPos;
			}
			cinematicPos += vector;
			followNpcId = 0;
		}
		StartCoroutine(WaitSetCinematicCode2TargetPos(cTargetPos, duration));
	}

	private IEnumerator WaitSetCinematicCode2TargetPos(Vector3 cPos, float duration)
	{
		m_IsMove2CinematicCode = true;
		float ct = 0f;
		Vector3 vspeed = (cPos - cinematicPos) / duration;
		while (ct < duration)
		{
			ct += Time.deltaTime;
			cinematicPos += vspeed * Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		cinematicPos = cPos;
		m_IsMove2CinematicCode = false;
	}

	public void OnMouseMove(Vector3 delta)
	{
		if (WorldManager.Instance.m_CurMapinfo.type == 4)
		{
			return;
		}
		_ = WorldManager.Instance.m_CurMapinfo.type;
		_ = 1;
		m_isFollowEularAngle = false;
		if (Is3DCamera)
		{
			eularAngle.x -= delta.y * 0.1f;
			eularAngle.x = Mathf.Clamp(eularAngle.x, cameraClampMin, cameraClampMax);
			eularAngle.y += delta.x * 0.2f;
			m_isDirChange = true;
			m_bCameraRot = true;
			m_SmoothDis = 0f;
			if (MiniMapTable.Instance != null)
			{
				MiniMapTable.Instance.UpdateCamera();
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_mainCamera = GetComponent(typeof(Camera)) as Camera;
		m_mainCamera.farClipPlane = 2000f;
		m_mainCamera.cullingMask = ~(1 << LayerMask.NameToLayer("GUILayer"));
		m_mainCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("UnActiveGUILayer"));
		m_mainCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("PostLayer"));
		m_Camera_type = CameraCtrlType.Camera_Follow;
		m_Camera_last_type = m_Camera_type;
		m_Direction = m_mainCamera.transform.forward;
		m_targetDirection = m_mainCamera.transform.forward;
		_ = Quaternion.LookRotation(m_targetDirection).eulerAngles;
		m_targetOffset_Low = new Vector3(0f, -0.4f, 0f);
		m_OriginalDirection = m_mainCamera.transform.forward;
		camerafov = m_mainCamera.fieldOfView;
		eularAngle = base.transform.rotation.eulerAngles;
		Object.DontDestroyOnLoad(this);
		if (Camera.main.gameObject.GetComponent<CameraBaseController>() == null)
		{
			Camera.main.gameObject.AddComponent<CameraBaseController>();
		}
		m_CurCamPos = base.gameObject.transform.position;
		m_CamPosLerpTimeTotal = 0f;
		if (PlayerController.Instance != null)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_bTelePos)
			{
				SetFollowTarget(PlayerController.Instance.transform);
			}
			else if (born_points.GetHeroBornPoint(WorldManager.Instance.m_CurMapinfo.id, 2) == null)
			{
				SetFollowTarget(PlayerController.Instance.transform);
			}
			else
			{
				_ = Instance != null;
			}
		}
		SetCameraCtrlType(CameraCtrlType.Camera_Follow);
		base.gameObject.AddComponent<AnimEventDispatcher>();
		Camera.main.gameObject.AddComponent<HighlightingEffect>();
		base.gameObject.AddComponent<CinematicManager>();
	}

	public void SetCameraOffset(Vector3 vecOffset)
	{
		m_CameraPosOffset = vecOffset;
	}

	public void WaitCheckClickForm()
	{
		StartCoroutine(CheckClickForm());
	}

	private IEnumerator CheckClickForm()
	{
		Animator animator = base.gameObject.GetComponent<Animator>();
		animator.speed = 0f;
		while (!IsClickBossComeForm)
		{
			yield return new WaitForSeconds(0f);
		}
		animator.speed = 1f;
	}

	private bool IsCameraPosLerpFinish()
	{
		return m_CamPosLerpTimeLeft == 0f;
	}

	public Vector3 GetCameraOriginalDirection()
	{
		return m_OriginalDirection;
	}

	public bool IsCameraActivityFinish(bool mbIncludeShake = true)
	{
		if (!IsCameraPosLerpFinish())
		{
			return false;
		}
		if (m_isDirChange)
		{
			return false;
		}
		if (mbIncludeShake && IsShaking())
		{
			return false;
		}
		return true;
	}

	public void SetCameraDistance(float dist)
	{
		m_CameraTargetDistance = dist;
	}

	public void SetCameraAtPos(Vector3 atPos)
	{
		m_CameraAtPos = atPos;
	}

	public void SetCamTargetScale(float targetScale)
	{
		targetScale = Mathf.Clamp(targetScale, minCameraScale, maxCameraScale);
		m_CameraTargetScale = targetScale;
	}

	private void SetCamScale(float scale)
	{
		scale = Mathf.Clamp(scale, minCameraScale, maxCameraScale);
		m_CameraScale = scale;
		m_SmoothDis = 0f;
		if (!Is3DCamera)
		{
			float num = 0f;
			num = (m_CameraScale - minCameraScale) / (maxCameraScale - minCameraScale);
			m_targetDirection = Vector3.Lerp(m_targetDirection_Low, m_targetDirection_High, num);
			SetCameraRot(m_CameraFollowTrans, Vector3.up * m_CameraScale + Vector3.up / 2f);
		}
	}

	public void LoadShake(string shakeName, float duration = 0f, List<int> newShakeTimeList = null)
	{
		GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Shake/" + shakeName + ".prefab");
		if (prefabMix == null)
		{
			DebugManager.ExDebugLogFormat("cameraShakeObject==null");
			return;
		}
		m_ShakeStruct.shakeCurve = prefabMix.GetComponent<ShakeCurve>();
		if (shakeName == "1" && newShakeTimeList != null)
		{
			m_ShakeStruct.shakeCurve.shakeCurveX = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(duration / 1000f, 0f));
			for (int i = 0; i < newShakeTimeList.Count; i++)
			{
				if (newShakeTimeList[i] != 0)
				{
					float num = (float)newShakeTimeList[i] / 1000f;
					m_ShakeStruct.shakeCurve.shakeCurveX.AddKey(num - 0.06f, 0f);
					m_ShakeStruct.shakeCurve.shakeCurveX.AddKey(num - 0.03f, 0.22f);
					m_ShakeStruct.shakeCurve.shakeCurveX.AddKey(num, 0f);
					m_ShakeStruct.shakeCurve.shakeCurveX.AddKey(num + 0.03f, -0.22f);
					m_ShakeStruct.shakeCurve.shakeCurveX.AddKey(num + 0.06f, 0f);
				}
			}
		}
		if (duration != 0f)
		{
			m_ShakeStruct.shakeCurve.duration = duration / 1000f;
		}
		m_ShakeStruct.curDuration = 0f;
		m_ShakeStruct.active = true;
	}

	private bool IsShaking()
	{
		return m_ShakeStruct.active;
	}

	public void UpdateShake()
	{
		if (m_ShakeStruct.active)
		{
			m_ShakeStruct.UpdateShake();
		}
	}

	private void UpdateScale()
	{
		LerpCameraScale();
		SetCamScale(m_CameraScale);
	}

	private void Update()
	{
		if (m_CameraFollowTrans == null && PlayerController.Instance != null)
		{
			m_CameraFollowTrans = PlayerController.Instance.gameObject.transform;
		}
		UpdateScale();
		UpdateShake();
		if (m_Camera_type != CameraCtrlType.Camera_None)
		{
			LerpCameraDistance();
			if (m_Camera_type == CameraCtrlType.Camera_Follow)
			{
				UpdateThreeCamera();
			}
		}
	}

	private void ResetFollowCameraDirection()
	{
		m_Direction.Normalize();
		SetCameraRot(m_CameraFollowTrans, Vector3.up * m_CameraScale + Vector3.up / 2f);
	}

	public CameraCtrlType GetCameraCtrlType()
	{
		return m_Camera_type;
	}

	public void SetCameraCtrlType(CameraCtrlType newType)
	{
		if (newType != m_Camera_type)
		{
			if (newType == CameraCtrlType.Camera_Follow)
			{
				ResetFollowCameraDirection();
			}
			m_Camera_last_type = m_Camera_type;
			m_Camera_type = newType;
			cameraVelocityPos = Vector3.zero;
			cameraVelocityDist = 0f;
		}
	}

	public bool PosEqual(Vector3 p1, Vector3 p2, float Val)
	{
		if (Mathf.Abs(p1.x - p2.x) < Val && Mathf.Abs(p1.y - p2.y) < Val)
		{
			return Mathf.Abs(p1.z - p2.z) < Val;
		}
		return false;
	}

	private void UpdateThreeCamera()
	{
		if (!(m_CameraFollowTrans == null))
		{
			UpdateThreeCamera(m_CameraFollowTrans.transform.position);
		}
	}

	private void UpdateThreeCamera(Vector3 followPos)
	{
		if (AppGame.Instance == null)
		{
			return;
		}
		float num = 0f;
		num = m_CameraScale * m_CameraDistance;
		if (m_isFollowEularAngle)
		{
			eularAngle.y = Mathf.SmoothDampAngle(eularAngle.y, followEularAngleY, ref fvelocity, m_FollowAngleSmoothTime);
		}
		Quaternion rotation = base.transform.rotation;
		rotation = Quaternion.AngleAxis(eularAngle.y, Vector3.up) * Quaternion.AngleAxis(eularAngle.x, Vector3.right);
		float num2 = num;
		if (Physics.Raycast(TopPos, rotation * Vector3.forward * -1f, out var hitInfo, num, 1 << LayerMask.NameToLayer("RoadLayer")))
		{
			m_SmoothDis = 0f;
			num2 = hitInfo.distance - 0.5f;
		}
		else
		{
			Vector3 vector = TopPos - rotation * Vector3.forward * num2;
			if (vector.y < followPos.y)
			{
				m_SmoothDis = 0f;
				num2 = 2f / (TopPos.y - vector.y) * num2;
			}
		}
		if (m_isDirChange)
		{
			m_isDirChange = false;
		}
		if (m_SmoothDis == 0f)
		{
			m_SmoothDis = num2;
		}
		else if (Mathf.Abs(m_SmoothDis - num2) < 0.1f)
		{
			m_SmoothDis = num2;
		}
		else if (m_SmoothDis < num2)
		{
			m_SmoothDis = Mathf.Lerp(m_SmoothDis, num2, 0.5f * Time.deltaTime);
		}
		else
		{
			m_SmoothDis = Mathf.Lerp(m_SmoothDis, num2, Time.deltaTime);
		}
		Vector3 vector2 = TopPos - rotation * Vector3.forward * m_SmoothDis;
		_ = Vector3.zero;
		if (m_ShakeStruct.active)
		{
			vector2 = vector2 + base.transform.right * m_ShakeStruct.x + base.transform.up * m_ShakeStruct.y + base.transform.forward * m_ShakeStruct.z;
		}
		if (m_CamPosLerpTimeTotal > 0f)
		{
			vector2 = Vector3.Lerp(m_LerpBeginPos, vector2, 1f - m_CamPosLerpTimeLeft / m_CamPosLerpTimeTotal);
		}
		SetCameraPos(vector2 + m_CameraScale * Vector3.up);
		SetCameraRot(m_CameraFollowTrans, lookAtoffset);
	}

	private void UpdateCodeCinematic2()
	{
		if (AppGame.Instance == null)
		{
			return;
		}
		_ = m_CameraScale * m_CameraDistance;
		Quaternion rotation = Quaternion.Euler(cinematicRot.x, cinematicRot.y, cinematicRot.z);
		base.transform.rotation = rotation;
		Vector3 vector = Vector3.zero;
		if (followNpcId != 0)
		{
			UnitController unit = WorldManager.Instance.GetUnit(followNpcId);
			if (unit != null)
			{
				vector = unit.transform.position - followNpcStartPos;
			}
		}
		Vector3 vector2 = cinematicPos + vector;
		if (m_ShakeStruct.active)
		{
			vector2 = vector2 + base.transform.right * m_ShakeStruct.x + base.transform.up * m_ShakeStruct.y + base.transform.forward * m_ShakeStruct.z;
		}
		SetCameraPos(vector2 + m_CameraScale * Vector3.up);
	}

	private void LerpCameraDistance()
	{
		if (m_CameraDistance != m_CameraTargetDistance)
		{
			m_CameraDistance = Mathf.SmoothDamp(m_CameraDistance, m_CameraTargetDistance, ref cameraVelocityDist, 1f);
			if (cameraVelocityDist < 1f)
			{
				m_CameraDistance = m_CameraTargetDistance;
			}
		}
	}

	private void LerpCameraScale()
	{
		if (m_CameraScale != m_CameraTargetScale)
		{
			m_CameraScale = Mathf.SmoothDamp(m_CameraScale, m_CameraTargetScale, ref cameraVelocityScale, 1f);
			if (cameraVelocityScale < 1f)
			{
				m_CameraScale = m_CameraTargetScale;
			}
		}
	}

	private void UpdatePosToFollow(Transform followTrans, bool isSmoothDamp)
	{
		if (!(followTrans == null))
		{
			UpdatePosToFollow(followTrans.position, followTrans.localScale, isSmoothDamp);
		}
	}

	private void UpdatePosToFollow(Vector3 followPos, Vector3 followLocalScale, bool isSmoothDamp)
	{
		if (!(AppGame.Instance == null))
		{
			_ = Vector3.zero;
			Vector3 zero = Vector3.zero;
			zero = followPos - m_Direction * m_CameraDistance * m_CameraScale;
			SetCameraPos(zero + m_CameraScale * Vector3.up + Vector3.up / 2f);
		}
	}

	private void UpdateRotationToFollow(Quaternion followRotation, bool isSmoothDamp)
	{
		if (AppGame.Instance != null)
		{
			_ = Vector3.zero;
			if (isSmoothDamp && m_CamRotationLerpTimeTotal > 0f)
			{
				m_CurCamRotation = Quaternion.Lerp(m_LerpBeginRotation, followRotation, 1f - m_CamRotationLerpTimeLeft / m_CamRotationLerpTimeTotal);
			}
			else
			{
				m_CurCamRotation = followRotation;
			}
		}
		SetCameraRot(m_CameraFollowTrans, Vector3.up * m_CameraScale + Vector3.up / 2f);
	}

	private void UpdateFovToFollow(float followFov, bool isSmoothDamp)
	{
		if (AppGame.Instance != null)
		{
			float num = 0f;
			float num2 = followFov;
			num2 += num;
			if (isSmoothDamp && m_CamFovLerpTimeTotal > 0f)
			{
				m_CurCamFov = Mathf.Lerp(m_LerpBeginFov, num2, 1f - m_CamFovLerpTimeLeft / m_CamFovLerpTimeTotal);
			}
			else
			{
				m_CurCamFov = num2;
			}
		}
		SetCameraFov(m_CurCamFov);
	}

	public void SetFollowTarget(Transform target, float distanceLerpTime = 1f, float newCamerafov = 0f)
	{
		ResetCameraTarget(mbTargetTrans: true);
		cameraVelocityPos = Vector3.zero;
		SetCameraFov(newCamerafov);
		m_CameraDistance = (m_CameraTargetDistance = 3f);
		m_CameraFollowTrans = target.transform;
		SetCameraCtrlType(CameraCtrlType.Camera_Follow);
	}

	public void SetFollowTarget(Transform target, Vector3 newCameraPos, float newCamerafov = 0f)
	{
		base.transform.position = newCameraPos;
		SetCameraFov(newCamerafov);
		m_Direction = target.transform.position - newCameraPos;
		ResetFollowCameraDirection();
		eularAngle = base.transform.rotation.eulerAngles;
		ResetCameraTarget(mbTargetTrans: true);
		cameraVelocityPos = Vector3.zero;
		m_Direction = base.transform.forward;
		Vector3 localScale = target.transform.localScale;
		m_CameraDistance = Vector3.Distance(target.transform.position, newCameraPos) / (m_Direction.magnitude * localScale.x * m_CameraScale);
		m_CameraTargetDistance = m_CameraDistance;
		m_CameraFollowTrans = target.transform;
		SetCameraCtrlType(CameraCtrlType.Camera_Follow);
	}

	private void ResetCameraTarget(bool mbTargetTrans)
	{
		if (mbTargetTrans)
		{
			m_CameraFollowPos = Vector3.zero;
			m_CameraFollowLocalScale = Vector3.zero;
		}
		else
		{
			m_CameraFollowTrans = null;
		}
	}

	public void FixedCameraDistance(float cameraDis)
	{
		m_CameraTargetDistance = (m_CameraDistance = cameraDis);
	}

	private IEnumerator LerpPos(float lerpTime)
	{
		m_LerpBeginPos = base.transform.position;
		m_CamPosLerpTimeTotal = lerpTime;
		m_CamPosLerpTimeLeft = m_CamPosLerpTimeTotal;
		while (m_CamPosLerpTimeLeft > 0f)
		{
			m_CamPosLerpTimeLeft -= Time.deltaTime;
			yield return null;
		}
		m_CamPosLerpTimeTotal = 0f;
		m_CamPosLerpTimeLeft = 0f;
	}

	private IEnumerator LerpRotation(float lerpTime)
	{
		m_LerpBeginRotation = base.transform.rotation;
		m_CamRotationLerpTimeTotal = lerpTime;
		m_CamRotationLerpTimeLeft = m_CamRotationLerpTimeTotal;
		while (m_CamRotationLerpTimeLeft > 0f)
		{
			m_CamRotationLerpTimeLeft -= Time.deltaTime;
			yield return null;
		}
		m_CamRotationLerpTimeTotal = 0f;
		m_CamRotationLerpTimeLeft = 0f;
	}

	private IEnumerator LerpFov(float lerpTime)
	{
		m_LerpBeginFov = base.transform.GetComponent<Camera>().fieldOfView;
		m_CamFovLerpTimeTotal = lerpTime;
		m_CamFovLerpTimeLeft = m_CamFovLerpTimeTotal;
		while (m_CamFovLerpTimeLeft > 0f)
		{
			m_CamFovLerpTimeLeft -= Time.deltaTime;
			yield return null;
		}
		m_CamFovLerpTimeTotal = 0f;
		m_CamFovLerpTimeLeft = 0f;
	}

	public void SetCameraEularAngle(Vector3 newCameraEularAngle)
	{
		m_isFollowEularAngle = false;
		eularAngle = newCameraEularAngle;
	}

	public void SetCameraFov(float newCameraFov)
	{
		if (newCameraFov == 0f)
		{
			newCameraFov = (MapInfo.EMAPTYPE)WorldManager.Instance.m_CurMapinfo.type switch
			{
				MapInfo.EMAPTYPE.MAP_TYPE_CITY => 45f, 
				MapInfo.EMAPTYPE.MAP_TYPE_WORLD => 40f, 
				_ => 40f, 
			};
		}
		m_mainCamera.fieldOfView = newCameraFov;
	}

	public void SetFocusTarget(Transform target, float cameraDis, float posLerpTime = 0f, float newCamerafov = 0f)
	{
		SetCameraFov(newCamerafov);
		ResetCameraTarget(mbTargetTrans: true);
		FixedCameraDistance(cameraDis);
		m_CameraFollowTrans = target.transform;
		if (posLerpTime > 0f)
		{
			StartCoroutine(LerpPos(posLerpTime));
		}
	}

	public void SetFocusTarget(Vector3 targetPos, Vector3 targetLocalScale, float cameraDis, float posLerpTime = 0f, float newCamerafov = 0f)
	{
		SetCameraFov(newCamerafov);
		ResetCameraTarget(mbTargetTrans: false);
		FixedCameraDistance(cameraDis);
		cameraVelocityPos = Vector3.zero;
		m_CameraFollowPos = targetPos;
		m_CameraFollowLocalScale = targetLocalScale;
		if (posLerpTime > 0f)
		{
			StartCoroutine(LerpPos(posLerpTime));
		}
	}

	public void SetCameraMove(Vector3 newCameraPos, Vector3 newCameraEularAngle, float newCamerafov = 0f, float lerpTime = 1f)
	{
		if (WorldManager.Instance.m_TouchInput != null)
		{
			WorldManager.Instance.m_TouchInput.TouchEnd(Vector3.zero, 0);
		}
		cameraVelocityPos = Vector3.zero;
		m_CameraFollowPos = newCameraPos;
		m_CameraFollowLocalScale = Vector3.one;
		m_CameraTargetDistance = (m_CameraDistance = 0f);
		m_CameraFollowRotation = Quaternion.AngleAxis(newCameraEularAngle.y, Vector3.up) * Quaternion.AngleAxis(newCameraEularAngle.x, Vector3.right);
		m_CameraFollowFov = newCamerafov;
		m_CamPosLerpExeuted = false;
		if (lerpTime > 0f)
		{
			base.transform.DOKill();
			m_mainCamera.DOKill();
			base.transform.DOMove(m_CameraFollowPos, lerpTime).SetEase(Ease.Linear);
			base.transform.DORotate(newCameraEularAngle, lerpTime).SetEase(Ease.Linear);
			m_mainCamera.DOFieldOfView(m_CameraFollowFov, lerpTime).SetEase(Ease.Linear);
			StartCoroutine(LerpPos(lerpTime));
			StartCoroutine(LerpRotation(lerpTime));
			StartCoroutine(LerpFov(lerpTime));
		}
		else
		{
			base.transform.position = m_CameraFollowPos;
			base.transform.rotation = m_CameraFollowRotation;
			m_mainCamera.fieldOfView = m_CameraFollowFov;
		}
	}

	public ScreenToColorEffect GetScreenToColorEffect()
	{
		return FormManager.Instance.GetUiCamera().gameObject.AddComponent<ScreenToColorEffect>();
	}

	public IEnumerator PlayerScreenToColorBegin(Color color, float lerpTime, ScreenToColorEffect.CallBack callBack, ScreenToColorEffect screenToColorEffect)
	{
		screenToColorEffect.BeginEffect(color, lerpTime, callBack);
		yield return new WaitForSeconds(lerpTime);
	}

	public IEnumerator PlayerScreenToColorEnd(ScreenToColorEffect screenToColorEffect, bool destroy)
	{
		screenToColorEffect.EndEffect(null);
		yield return new WaitForSeconds(screenToColorEffect.Lerptime);
		if (destroy)
		{
			Object.Destroy(screenToColorEffect);
		}
	}

	public IEnumerator WaitBeginAnim(float time)
	{
		ScreenToColorEffect screenToColorEffect = GetScreenToColorEffect();
		yield return PlayerScreenToColorBegin(Color.black, time, null, screenToColorEffect);
		yield return PlayerScreenToColorEnd(screenToColorEffect, destroy: true);
	}

	public IEnumerator WaitEndAnim(float time)
	{
		ScreenToColorEffect screenToColorEffect = GetScreenToColorEffect();
		yield return PlayerScreenToColorBegin(Color.black, time, null, screenToColorEffect);
		yield return PlayerScreenToColorEnd(screenToColorEffect, destroy: true);
	}

	public void RadialBlurEffect(float x, float y, float time)
	{
		if (!(base.gameObject.GetComponent<RadialBlur>() != null))
		{
			RadialBlur radialBlur = base.gameObject.AddComponent<RadialBlur>();
			if ((bool)radialBlur)
			{
				radialBlur.InitCenter(x, y);
			}
			StartCoroutine(ResetRadialBlur(time));
		}
	}

	public IEnumerator ResetRadialBlur(float time)
	{
		yield return new WaitForSeconds(time);
		RadialBlur component = base.gameObject.GetComponent<RadialBlur>();
		if (component != null)
		{
			Object.Destroy(component);
		}
	}

	public void MotionBlurEffect(float time)
	{
		if (!(base.gameObject.GetComponent<MotionBlur1>() != null))
		{
			base.gameObject.AddComponent<MotionBlur1>();
			StartCoroutine(ResetMotionBlur(time));
		}
	}

	public IEnumerator ResetMotionBlur(float time)
	{
		yield return new WaitForSeconds(time);
		MotionBlur1 component = base.gameObject.GetComponent<MotionBlur1>();
		if (component != null)
		{
			Object.Destroy(component);
		}
	}
}
