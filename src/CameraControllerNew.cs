using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

[RequireComponent(typeof(Camera))]
public class CameraControllerNew : MonoBehaviour
{
	public Transform target;

	public Vector3 offsetVector = new Vector3(0f, 0.7f, 0f);

	public Vector3 cameraOffsetVector = new Vector3(0f, 0.2f, 0f);

	public float desiredDistance = 5f;

	public float collisionDistance = 0.2f;

	public float maxThickness = 0.3f;

	public int maxThicknessIterations = 5;

	public float zoomOutStepValue = 0.25f;

	public float zoomOutStepValuePerFrame = 0.25f;

	public bool smoothTargetMode;

	public float smoothTargetValue = 7f;

	public float SmoothWaterAngleSpeed = 50f;

	public bool hideSkinnedMeshRenderers;

	public LayerMask collisionLayer;

	public LayerMask playerLayer;

	public Vector3 m_lockPreSet = new Vector3(0f, 2f, 4f);

	public float zoomOutSpeed = 0.08f;

	public float zoomInSpeed = 0.1f;

	public float distanceChangeSpeed = 5f;

	[HideInInspector]
	public bool isLookingAtTarget;

	[HideInInspector]
	public bool playerCollision;

	private bool initDone;

	private Vector3 prevTargetPos;

	private Vector3 prevPosition;

	private float distance;

	private RaycastHit? occlusionHit;

	private RaycastHit groundHit;

	private RaycastHit thicknessHit;

	private RaycastHit hitSmartPivot;

	private RaycastHit offsetTest;

	private SortRayCastsCamera sortMethodCamera;

	private SortRayCastsTarget sortMethodTarget;

	private Vector3 targetPosition;

	private Vector3 smoothTargetPosition;

	private Transform m_lockedTarget;

	private Vector3 m_lockOffset;

	public bool controllerEnabled;

	public bool controllerInvertY = true;

	public float minDistance = 1f;

	public float maxDistance = 7f;

	public Vector2 mouseSensitivity = new Vector2(5f, 4f);

	public Vector2 controllerSensitivity = new Vector2(1f, 0.7f);

	public bool LimitWaterYMin;

	public float yAngleLimitMin = 50f;

	public float yAngleLimitMax = 160f;

	public float x;

	public float y;

	public string rightAxisXName;

	public string rightAxisYName;

	private Vector3 upVector;

	private Vector3 downVector;

	private bool smartPivotInit;

	private float smoothX;

	private float smoothY;

	public bool smoothing;

	public float smoothSpeed = 3f;

	public bool forceCharacterDirection;

	public bool m_CameraFarAway;

	private static readonly int DEFAULT_FIELD_VIEW = 60;

	[HideInInspector]
	public CameraCtrlType m_Camera_type;

	[HideInInspector]
	public CameraCtrlType m_Camera_last_type;

	public bool m_EnableYRotate = true;

	private bool isLockDistance;

	private float m_OldDesiredDistance;

	private float m_LastScrollShotTipTime;

	private bool isSnaking;

	private CinemachineVirtualCamera m_VertualCamera;

	public CinemachineVirtualCamera _CinemachineVirtualCamera;

	private float m_CustomDistance;

	private Vector3 m_CameraTargetPos = Vector3.zero;

	private float cameraPosLerpSpeed = 1f;

	public float curDisToPlayer;

	private float collisionRadius;

	private Vector3 lockRotateVelocity;

	private Vector3 positionVelocity;

	private bool m_MenPaiZhanState;

	private Vector3 m_MenPaiZhanRot = new Vector3(15f, 0f, 0f);

	private bool m_isFollowEularAngle;

	private int presssX;

	private int presssY;

	private float touchDistance;

	private float m_CamPosLerpTimeLeft;

	private bool m_bRotateToLookNpcPos;

	private ShakeStruct m_ShakeStruct = new ShakeStruct();

	private Vector3 _resetLocalPosition;

	private bool _lockX;

	private bool _lockY;

	private bool _lockZ;

	private AnimatorPlayable _animator;

	private Vector3 _additivePosition;

	private Coroutine _maintainBindCoroutine;

	private int oldLayerMask;

	public static CameraControllerNew Instance { get; set; }

	public int CullMasking
	{
		get
		{
			if (oldLayerMask != 0)
			{
				return oldLayerMask;
			}
			return Camera.main.cullingMask;
		}
		set
		{
			if (oldLayerMask != 0)
			{
				oldLayerMask = value;
			}
			else
			{
				Camera.main.cullingMask = value;
			}
		}
	}

	private void Awake()
	{
		CinemachineBrain[] components = Camera.main.gameObject.GetComponents<CinemachineBrain>();
		if (components.Length > 1)
		{
			for (int i = 1; i < components.Length; i++)
			{
				UnityEngine.Object.Destroy(components[i]);
			}
		}
		initDone = false;
		Instance = this;
		sortMethodCamera = new SortRayCastsCamera();
		sortMethodTarget = new SortRayCastsTarget();
		distance = desiredDistance;
		Camera.main.cullingMask &= -33;
		playerCollision = false;
		if (PlayerController.Instance != null)
		{
			target = PlayerController.Instance.transform;
		}
		InitFromTarget();
		SetCameraCtrlType(CameraCtrlType.Camera_Follow);
		base.gameObject.AddComponent<AnimEventDispatcher>();
		Camera.main.gameObject.AddComponent<HighlightingEffect>();
		base.gameObject.AddComponent<CinematicManager>();
		Camera.main.farClipPlane = 2000f;
		UnityEngine.Object.DontDestroyOnLoad(this);
		Camera.main.fieldOfView = DEFAULT_FIELD_VIEW;
		if (_CinemachineVirtualCamera == null)
		{
			_CinemachineVirtualCamera = base.transform.GetOrAddComponent<CinemachineVirtualCamera>();
			_CinemachineVirtualCamera.Priority = 0;
		}
		Camera.main.GetComponent<HDAdditionalCameraData>().stopNaNs = true;
		collisionRadius = GetComponent<CharacterController>().radius;
	}

	public void Start()
	{
		x = 0f;
		y = 0f;
		smartPivotInit = true;
		upVector = Vector3.up;
		downVector = Vector3.down;
		AudioReverbFilter component = GetComponent<AudioReverbFilter>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
	}

	public void Snake(float duration, float strength)
	{
		isSnaking = true;
		base.transform.DOShakePosition(duration, strength).OnComplete(delegate
		{
			isSnaking = false;
		});
	}

	public void CreateVirtualCameraAgent()
	{
		if (m_VertualCamera == null && Camera.main != null)
		{
			InitFromTarget();
			GameObject gameObject = new GameObject("VirtualCameraAgent");
			m_VertualCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
			gameObject.transform.SetParent(base.transform.parent);
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			m_VertualCamera.enabled = true;
			m_VertualCamera.m_Lens.FieldOfView = Camera.main.fieldOfView;
			m_VertualCamera.transform.position = base.transform.position;
			SetDistance(3f);
		}
	}

	public void RemoveVirtualCameraAgent()
	{
		if (m_VertualCamera != null)
		{
			UnityEngine.Object.Destroy(m_VertualCamera.gameObject);
		}
	}

	public void SetVirtualCameraAgentPriority(int priority)
	{
		if (m_VertualCamera != null)
		{
			m_VertualCamera.Priority = priority;
		}
	}

	private void InitFromTarget()
	{
		InitFromTarget(target);
	}

	public void InitFromTarget(Transform newTarget)
	{
		target = newTarget;
		if (!(target != null))
		{
			return;
		}
		prevTargetPos = target.position;
		prevPosition = base.transform.position;
		targetPosition = target.position;
		smoothTargetPosition = target.position;
		Collider[] componentsInChildren = target.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			if (!playerLayer.IsInLayerMask(collider.gameObject) && Debuger.EnableLog)
			{
				Debuger.LogWarning("The target \"" + collider.gameObject.name + "\" has a collider which is not in the player layer. To fix: Change the layer of " + collider.gameObject.name + " to the layer referenced in CameraController->Player layer");
			}
		}
		initDone = true;
	}

	public void SetCameraCtrlType(CameraCtrlType newType)
	{
		if (newType != m_Camera_type)
		{
			m_Camera_last_type = m_Camera_type;
			m_Camera_type = newType;
			Camera.main.fieldOfView = DEFAULT_FIELD_VIEW;
			Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
			eulerAngles.z = 0f;
			Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		}
		MainUILayer.Instance.CheckShouBingLayer();
	}

	public void ActivateCameraBrain(bool enable)
	{
		CinemachineBrain[] components = GetComponents<CinemachineBrain>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].enabled = enable;
		}
	}

	public CameraCtrlType GetCameraCtrlType()
	{
		return m_Camera_type;
	}

	public void EndAutoFollowDirection()
	{
		m_isFollowEularAngle = false;
	}

	private void SetZoomState(bool isZoomingOut)
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.mbEdit)
		{
			if (isZoomingOut && !m_CameraFarAway)
			{
				m_OldDesiredDistance = desiredDistance;
			}
			desiredDistance = (isZoomingOut ? maxDistance : m_OldDesiredDistance);
			zoomOutStepValuePerFrame = (isZoomingOut ? zoomOutSpeed : zoomInSpeed);
			m_CameraFarAway = isZoomingOut;
			MainView.instance?.PlayerBattling(isZoomingOut);
		}
	}

	public void ScrollOut()
	{
		SetZoomState(isZoomingOut: true);
	}

	public void ScrollIn()
	{
		SetZoomState(isZoomingOut: false);
	}

	private void UpdateInput()
	{
		if (isLookingAtTarget || (PlayerController.Instance != null && !PlayerController.Instance.m_AllowPlayerAction) || (!AppGame.Instance.IsPC && !WorldManager.Instance.useMouse) || target == null || (Tools.HasOtherViewOpen() && (WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager == null || !WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.mbEdit)) || Singleton<BuildManager>.Instance.isModel || (MainView.instance != null && MainView.instance.Setting.gameObject.activeInHierarchy) || m_bRotateToLookNpcPos || WorldManager.Instance.m_PlayerEntity.m_EnterChat)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		UpdateWheel(axis);
		if (!AppGame.Instance.m_LockCameraView)
		{
			if (Input.GetMouseButtonDown(1))
			{
				Vector2 cursorPos = AppGame.GetCursorPos();
				presssX = (int)cursorPos.x;
				presssY = (int)cursorPos.y;
				WorldManager.Instance.ShowOrHideCursor(show: false, checkCameraLock: false);
			}
			if (Input.GetMouseButton(1))
			{
				float num = Mathf.Lerp(1f, 9f, (float)GameSaving.Instance.m_ShuBiaoLingMingDu / 100f);
				float num2 = Mathf.Lerp(2f, 8f, (float)GameSaving.Instance.m_ShuBiaoLingMingDu / 100f);
				x = Input.GetAxis("Mouse X") * num;
				y = Input.GetAxis("Mouse Y") * num2;
				AppGame.Instance.SetCursorPosDefault(presssX, presssY);
			}
			else
			{
				x = 0f;
				y = 0f;
			}
			if (Input.GetMouseButtonUp(1))
			{
				WorldManager.Instance.ShowOrHideCursor(show: true, checkCameraLock: false);
			}
		}
		if (controllerEnabled && x == 0f && y == 0f)
		{
			x = Input.GetAxis(rightAxisXName) * controllerSensitivity.x;
			y = Input.GetAxis(rightAxisYName) * controllerSensitivity.y;
			if (controllerInvertY)
			{
				y *= -1f;
			}
		}
		if (smoothing)
		{
			smoothX = Mathf.Lerp(smoothX, x, Time.deltaTime * smoothSpeed);
			smoothY = Mathf.Lerp(smoothY, y, Time.deltaTime * smoothSpeed);
		}
		else
		{
			smoothX = x;
			smoothY = y;
		}
		UpdateRotate();
	}

	private static Vector3 WorldNearWorldPos(GameObject go)
	{
		float num = go.GetComponent<Camera>().nearClipPlane * Mathf.Tan(MathF.PI / 180f * go.GetComponent<Camera>().fieldOfView / 2f);
		Vector4 vector = new Vector4(0f, 0f - num, 0f, 1f);
		return go.GetComponent<Camera>().transform.localToWorldMatrix.MultiplyPoint(vector);
	}

	public static bool SafeWaterCamera(GameObject go)
	{
		return false;
	}

	private void LateUpdate()
	{
		if (WorldManager.Instance.m_PlayerEntity == null || target == null)
		{
			return;
		}
		if (!Mathf.Approximately(distance, desiredDistance))
		{
			distance = Mathf.Lerp(distance, desiredDistance, Time.deltaTime * distanceChangeSpeed);
		}
		if (Camera.main.fieldOfView != 60f)
		{
			Camera.main.fieldOfView = 60f;
		}
		if ((WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager != null && WorldManager.Instance.m_PlayerEntity.m_JingMaiEditManager.mbEdit) || (MainView.instance != null && MainView.instance.Setting.gameObject.activeInHierarchy) || m_Camera_type == CameraCtrlType.Camera_Anim || isSnaking)
		{
			return;
		}
		if (!initDone)
		{
			InitFromTarget();
			return;
		}
		if (smoothTargetMode)
		{
			smoothTargetPosition = Vector3.Lerp(smoothTargetPosition, target.position, smoothTargetValue * Time.deltaTime);
			targetPosition = smoothTargetPosition;
		}
		else
		{
			targetPosition = target.position;
		}
		targetPosition += target.rotation * offsetVector;
		if (m_lockedTarget != null && target != null)
		{
			Vector3 normalized = (m_lockedTarget.position - base.transform.position).normalized;
			if (normalized != Vector3.zero)
			{
				Vector3 vector = m_lockedTarget.position - target.position;
				Vector3 normalized2 = vector.normalized;
				float num = Mathf.Sqrt(normalized2.x * normalized2.x + normalized2.z * normalized2.z);
				normalized2 = (Quaternion.Euler(Mathf.Atan2(0f - normalized2.y, num) * 57.29578f, 0f, 0f) * Vector3.forward).normalized * vector.magnitude;
				Vector3 vector2 = Quaternion.Euler(30f, 0f, 0f) * Vector3.forward * distance;
				Vector3 normalized3 = (normalized2 + vector2).normalized;
				normalized3.y = Mathf.Clamp(normalized3.y, -0.7f, 0f);
				float num2 = Quaternion.LookRotation(normalized3).eulerAngles.x;
				normalized = normalized.normalized;
				Quaternion quaternion = Quaternion.LookRotation(normalized);
				normalized = Quaternion.Euler(new Vector3(num2, quaternion.eulerAngles.y, quaternion.z)) * Vector3.forward;
				normalized.y = Mathf.Clamp(normalized.y, -0.7f, 0f);
				Vector3 eulerAngles = Quaternion.LookRotation(normalized).eulerAngles;
				Vector3 eulerAngles2 = base.transform.rotation.eulerAngles;
				float num3 = Mathf.SmoothDampAngle(eulerAngles2.x, eulerAngles.x, ref lockRotateVelocity.x, 0.05f, float.PositiveInfinity, Time.deltaTime);
				float num4 = Mathf.SmoothDampAngle(eulerAngles2.y, eulerAngles.y, ref lockRotateVelocity.y, 0.05f, float.PositiveInfinity, Time.deltaTime);
				float z = Mathf.SmoothDampAngle(eulerAngles2.z, eulerAngles.z, ref lockRotateVelocity.z, 0.05f, float.PositiveInfinity, Time.deltaTime);
				base.transform.rotation = Quaternion.Euler(num3, num4, z);
			}
		}
		else
		{
			UpdateInput();
		}
		if (m_MenPaiZhanState)
		{
			Vector3 vector3 = m_MenPaiZhanRot - base.transform.eulerAngles;
			if (vector3.magnitude < 1f)
			{
				MenPaiZhanStart();
			}
			else
			{
				smoothX = Mathf.Lerp(0f, vector3.y, Time.deltaTime * 2f);
				smoothY = 0f - Mathf.Lerp(0f, vector3.x, Time.deltaTime * 2f);
				UpdateRotate();
			}
		}
		else
		{
			LockY();
		}
		Vector3 vector4 = UpdateShake();
		targetPosition += base.transform.up * _additivePosition.y;
		targetPosition += base.transform.forward * _additivePosition.x;
		targetPosition += base.transform.right * _additivePosition.z;
		Vector3 vector5 = base.transform.rotation * cameraOffsetVector + vector4 + targetPosition;
		float magnitude = (base.transform.position - vector5).magnitude;
		curDisToPlayer = ((curDisToPlayer > magnitude) ? curDisToPlayer : magnitude);
		curDisToPlayer = Mathf.Lerp(curDisToPlayer, distance, Time.deltaTime * cameraPosLerpSpeed);
		curDisToPlayer = Mathf.Clamp(curDisToPlayer, 0f, distance);
		m_CameraTargetPos = base.transform.rotation * new Vector3(0f, 0f, 0f - curDisToPlayer) + vector5;
		base.transform.position = m_CameraTargetPos;
		Camera.main.cullingMask |= 1 << LayerManager.layerPlayer;
		Vector3 vector6 = targetPosition + vector4;
		Vector3 direction = vector5 - vector6;
		if (Physics.SphereCast(vector6, collisionDistance, direction, out offsetTest, direction.magnitude, collisionLayer, QueryTriggerInteraction.Ignore))
		{
			vector5 = offsetTest.point + offsetTest.normal * collisionDistance * 2f;
		}
		Vector3 vector7 = base.transform.position - vector5;
		Mathf.Min(vector7.magnitude, desiredDistance);
		vector7 = vector7.normalized;
		RaycastHit[] array = Physics.SphereCastAll(vector5, collisionDistance, vector7, distance, collisionLayer, QueryTriggerInteraction.Ignore);
		if (array.Length != 0)
		{
			List<RayCastWithMags> list = new List<RayCastWithMags>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(new RayCastWithMags
				{
					hit = array[i],
					distanceFromCamera = (prevPosition - array[i].point).magnitude,
					distanceFromTarget = (vector6 - array[i].point).magnitude
				});
			}
			List<RayCastWithMags> list2 = new List<RayCastWithMags>(list);
			list2.Sort(sortMethodTarget);
			float distanceFromTarget = list2[0].distanceFromTarget;
			for (int num5 = list2.Count - 1; num5 >= 0; num5--)
			{
				if (list2[num5].distanceFromTarget > distanceFromTarget + collisionDistance * 2f)
				{
					list2.RemoveAt(num5);
				}
			}
			if (list2[0].hit.distance > 0f)
			{
				occlusionHit = list2[0].hit;
			}
		}
		else
		{
			occlusionHit = null;
		}
		if (occlusionHit.HasValue)
		{
			bool flag = false;
			if (occlusionHit.Value.collider.name.Contains("terrain") || (occlusionHit.Value.point - base.transform.position).magnitude < collisionRadius)
			{
				flag = true;
			}
			if (!flag && (CheckCameraCollision() || CheckCameraMoveOverlap()))
			{
				flag = true;
			}
			if (flag)
			{
				base.transform.position = occlusionHit.Value.point + occlusionHit.Value.normal.normalized * collisionDistance;
			}
			if (!(base.transform.position.x - targetPosition.x < 0.1f))
			{
				_ = base.transform.position.z - targetPosition.z;
				_ = 0.1f;
			}
		}
		prevTargetPos = targetPosition;
		prevPosition = base.transform.position;
		if (m_VertualCamera != null)
		{
			m_VertualCamera.transform.position = base.transform.position;
			m_VertualCamera.transform.rotation = base.transform.rotation;
			Camera component = GetComponent<Camera>();
			if (component != null)
			{
				m_VertualCamera.m_Lens.FieldOfView = component.fieldOfView;
			}
		}
		if (prevPosition != base.transform.position || prevTargetPos != target.position)
		{
			LimitWaterYMin = SafeWaterCamera(base.gameObject);
		}
	}

	private void LockY()
	{
		if (GameSaving.Instance.lockView != 0)
		{
			base.transform.rotation = Quaternion.Euler(30f, base.transform.localEulerAngles.y, 0f);
		}
	}

	private bool CheckCameraMoveOverlap()
	{
		if (Vector3.Distance(prevPosition, base.transform.position) > 2f * collisionRadius)
		{
			if (Physics.OverlapCapsule(prevPosition, base.transform.position, collisionRadius, collisionLayer, QueryTriggerInteraction.Ignore).Length != 0)
			{
				return true;
			}
		}
		else if (Physics.OverlapSphere(base.transform.position, collisionRadius, collisionLayer, QueryTriggerInteraction.Ignore).Length != 0)
		{
			return true;
		}
		return false;
	}

	private bool CheckCameraCollision()
	{
		float num = collisionRadius * 4f;
		Ray ray = new Ray(base.transform.position - base.transform.forward * num, base.transform.forward);
		if (IsCameraRayCollision(ray, num))
		{
			return true;
		}
		Ray ray2 = new Ray(base.transform.position + base.transform.forward * num, -base.transform.forward);
		if (IsCameraRayCollision(ray2, num))
		{
			return true;
		}
		Ray ray3 = new Ray(base.transform.position - base.transform.right * num, base.transform.right);
		if (IsCameraRayCollision(ray3, num))
		{
			return true;
		}
		Ray ray4 = new Ray(base.transform.position + base.transform.right * num, -base.transform.right);
		if (IsCameraRayCollision(ray4, num))
		{
			return true;
		}
		Ray ray5 = new Ray(base.transform.position - base.transform.up * num, base.transform.up);
		if (IsCameraRayCollision(ray5, num))
		{
			return true;
		}
		Ray ray6 = new Ray(base.transform.position + base.transform.up * num, -base.transform.up);
		if (IsCameraRayCollision(ray6, num))
		{
			return true;
		}
		return false;
	}

	private bool IsCameraRayCollision(Ray ray, float rayDistance)
	{
		RaycastHit[] array = Physics.SphereCastAll(ray, collisionRadius, rayDistance, collisionLayer, QueryTriggerInteraction.Ignore);
		foreach (RaycastHit raycastHit in array)
		{
			if ((raycastHit.point - base.transform.position).magnitude < collisionRadius)
			{
				return true;
			}
		}
		return false;
	}

	public void RotateTo(Quaternion targetRotation, float timeModifier)
	{
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, targetRotation, timeModifier);
	}

	public float AngleSigned(Vector3 v1, Vector3 v2, Vector3 n)
	{
		return Mathf.Atan2(Vector3.Dot(n, Vector3.Cross(v1, v2)), Vector3.Dot(v1, v2)) * 57.29578f;
	}

	public void OnTriggerEnter(Collider c)
	{
		if (c.transform == target)
		{
			playerCollision = true;
		}
	}

	public void OnTriggerExit(Collider c)
	{
		if (c.transform == target)
		{
			playerCollision = false;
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
			UnityEngine.Object.Destroy(screenToColorEffect);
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

	public void SetCameraMove(Vector3 newCameraPos, Vector3 newCameraEularAngle, float newCamerafov = 0f, float lerpTime = 1f)
	{
		if (WorldManager.Instance.m_TouchInput != null)
		{
			WorldManager.Instance.m_TouchInput.TouchEnd(Vector3.zero, 0);
		}
		Quaternion rotation = Quaternion.AngleAxis(newCameraEularAngle.y, Vector3.up) * Quaternion.AngleAxis(newCameraEularAngle.x, Vector3.right);
		base.transform.DOKill();
		Camera.main.DOKill();
		if (lerpTime > 0f)
		{
			base.transform.DOMove(newCameraPos, lerpTime).SetEase(Ease.Linear);
			base.transform.DORotate(newCameraEularAngle, lerpTime).SetEase(Ease.Linear);
			Camera.main.DOFieldOfView(newCamerafov, lerpTime).SetEase(Ease.Linear);
			StartCoroutine(WaitLerpTime(lerpTime));
		}
		else
		{
			base.transform.position = newCameraPos;
			base.transform.rotation = rotation;
			base.transform.DOMove(newCameraPos, lerpTime).SetEase(Ease.Linear);
			base.transform.DORotate(newCameraEularAngle, lerpTime).SetEase(Ease.Linear);
			Camera.main.fieldOfView = newCamerafov;
		}
	}

	public void CameraRotateAroundPoint(Vector3 centerPos, Vector3 startPos, Vector3 endPos, float fov, float lerpTime)
	{
		if (WorldManager.Instance.m_TouchInput != null)
		{
			WorldManager.Instance.m_TouchInput.TouchEnd(Vector3.zero, 0);
		}
		float magnitude = (startPos - centerPos).magnitude;
		Vector3 vector = startPos - centerPos;
		Vector3 vector2 = endPos - centerPos;
		Vector3 vector3 = (vector + vector2).normalized * magnitude;
		base.transform.DOKill();
		Camera.main.DOKill();
		base.transform.position = startPos;
		base.transform.rotation = Quaternion.LookRotation(-vector);
		if (lerpTime > 0f)
		{
			Vector3[] path = new Vector3[3] { startPos, vector3, endPos };
			base.transform.DOPath(path, lerpTime, PathType.CatmullRom).SetLookAt(centerPos).SetEase(Ease.Linear);
			Camera.main.DOFieldOfView(fov, lerpTime).SetEase(Ease.Linear);
			StartCoroutine(WaitLerpTime(lerpTime));
		}
		else
		{
			base.transform.position = endPos;
			base.transform.rotation = Quaternion.LookRotation(-vector2);
			Camera.main.fieldOfView = fov;
		}
	}

	private IEnumerator WaitLerpTime(float lerpTime)
	{
		m_CamPosLerpTimeLeft = lerpTime;
		while (m_CamPosLerpTimeLeft > 0f)
		{
			m_CamPosLerpTimeLeft -= Time.deltaTime;
			yield return null;
		}
		m_CamPosLerpTimeLeft = 0f;
		LockCameraRotateYAndDistance(islock: false);
	}

	public bool IsCameraActivityFinish(bool mbIncludeShake = true)
	{
		if (m_CamPosLerpTimeLeft > 0f)
		{
			return false;
		}
		return true;
	}

	public void RotateToLookNpcPos(Vector3 npcPos, float lerpTime)
	{
		Vector3 normalized = (npcPos - target.position).normalized;
		normalized.y = 0f;
		normalized = normalized.normalized;
		Vector3 forward = base.transform.forward;
		forward.y = 0f;
		forward = forward.normalized;
		float num = Vector3.Angle(forward, normalized);
		if (Vector3.Cross(forward, normalized).y < 0f)
		{
			num = 0f - num;
		}
		Vector3 offset = target.transform.rotation * offsetVector;
		float num2 = 10f - base.transform.rotation.eulerAngles.x;
		StartCoroutine(WaitRotateToLookNpcPos(num, num2, 0.3f, offset));
	}

	private IEnumerator WaitRotateToLookNpcPos(float x, float y, float lerpTime, Vector3 offset)
	{
		if (y < -180f)
		{
			y += 360f;
		}
		m_bRotateToLookNpcPos = true;
		float curLerpTime = 0f;
		while (curLerpTime < lerpTime)
		{
			base.transform.RotateAround(target.position + offset, target.up, x * Time.deltaTime / lerpTime);
			base.transform.RotateAround(target.position + offset, base.transform.right, y * Time.deltaTime / lerpTime);
			curLerpTime += Time.deltaTime;
			yield return null;
		}
		m_bRotateToLookNpcPos = false;
	}

	public void RotateToLookNpcPos(Vector3 npcPos)
	{
		Vector3 normalized = (npcPos - target.position).normalized;
		normalized.y = 0f;
		normalized = normalized.normalized;
		Vector3 forward = base.transform.forward;
		forward.y = 0f;
		forward = forward.normalized;
		float num = Vector3.Angle(forward, normalized);
		if (Vector3.Cross(forward, normalized).y < 0f)
		{
			num = 0f - num;
		}
		Vector3 vector = target.transform.rotation * offsetVector;
		base.transform.RotateAround(target.position + vector, target.up, num);
		float angle = 30f - base.transform.rotation.eulerAngles.x;
		base.transform.RotateAround(target.position + vector, base.transform.right, angle);
	}

	public void SetLockDistance(bool isLock)
	{
		isLockDistance = isLock;
	}

	public void SetDistance(float distance)
	{
		this.distance = distance;
		desiredDistance = distance;
	}

	public void SetDistance(float newDistance, float lerpSpeed, bool isInit = false)
	{
		desiredDistance = newDistance;
		distanceChangeSpeed = lerpSpeed;
		m_CustomDistance = newDistance;
		if (isInit)
		{
			distance = desiredDistance;
		}
	}

	public void RevertToCustomDistance()
	{
		if (m_CustomDistance > 0f)
		{
			desiredDistance = m_CustomDistance;
		}
		else if (MainView.instance != null)
		{
			MainView.instance.ChangeCameraToTargetDistanceDirectly(1);
		}
		else
		{
			desiredDistance = 5f;
		}
	}

	public void LockCameraRotateYAndDistance(bool islock)
	{
		if (islock)
		{
			SetLockDistance(isLock: true);
			SetDistance(distance);
			m_EnableYRotate = false;
		}
		else
		{
			SetLockDistance(isLock: false);
			SetDistance(distance);
			m_EnableYRotate = true;
		}
	}

	public void LockCameraRotateY(bool isLock)
	{
		if (isLock)
		{
			m_EnableYRotate = false;
		}
		else
		{
			m_EnableYRotate = true;
		}
	}

	public void SetCameraLookTarget(Transform targetToLock, Vector3? offset = null)
	{
		m_lockedTarget = targetToLock;
		m_lockOffset = offset ?? m_lockPreSet;
		isLookingAtTarget = targetToLock != null;
		if (AppGame.Instance.m_MobileTest && targetToLock == null)
		{
			MonoSingleton<PlayerStatusUI>.Instance?.SwtichAimState(isAimed: false);
		}
	}

	public void SetCameraLookTarget(Vector3 targetPos, float duration = 0f)
	{
		m_lockedTarget = null;
		base.transform.DOKill();
		isLookingAtTarget = true;
		Quaternion rotation = Quaternion.LookRotation((targetPos - base.transform.position).normalized);
		if (duration > 0f)
		{
			base.transform.DORotate(rotation.eulerAngles, duration).SetEase(Ease.Linear).OnComplete(delegate
			{
				isLookingAtTarget = false;
			});
		}
		else
		{
			base.transform.rotation = rotation;
			isLookingAtTarget = false;
		}
	}

	public void LoadShake(SpellPrototype spellPrototype, float duration = 0f, List<int> newShakeTimeList = null)
	{
		if (spellPrototype == null || !Tools.IsStrAvailable(spellPrototype.spellshake))
		{
			return;
		}
		string spellshake = spellPrototype.spellshake;
		GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Shake/" + spellshake + ".prefab");
		if (prefabMix == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("spellPrototype.id:{0} cameraShakeObject==null", spellPrototype.id);
			}
			return;
		}
		m_ShakeStruct.shakeCurve = prefabMix.GetComponent<ShakeCurve>();
		if (spellshake == "1" && newShakeTimeList != null)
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

	public Vector3 UpdateShake()
	{
		Vector3 zero = Vector3.zero;
		if (m_ShakeStruct.active)
		{
			m_ShakeStruct.UpdateShake();
			zero += base.transform.right * m_ShakeStruct.x;
			zero += base.transform.up * m_ShakeStruct.y;
			zero += base.transform.forward * m_ShakeStruct.z;
		}
		return zero;
	}

	private bool CheckScroll()
	{
		if (MainView.instance.CheckMouseState(MouseScrollState.Exploring) || AppGame.Instance.m_MobileTest)
		{
			return true;
		}
		if (MainView.instance.CheckMouseState(MouseScrollState.NPCSelection) && PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE)
		{
			return true;
		}
		return false;
	}

	public void UpdateWheel(float scrollIn)
	{
		if (scrollIn != 0f && isLockDistance && Time.time - m_LastScrollShotTipTime > 5f)
		{
			Tools.PopMsgCenter(LocalString.cameralock);
			m_LastScrollShotTipTime = Time.time;
		}
		if (isLockDistance || !CheckScroll())
		{
			return;
		}
		if (scrollIn < 0f)
		{
			if (Tools.HasOtherViewOpen())
			{
				return;
			}
			desiredDistance += zoomOutStepValue;
			if (desiredDistance > maxDistance)
			{
				desiredDistance = maxDistance;
			}
		}
		if (scrollIn > 0f)
		{
			if (Tools.HasOtherViewOpen())
			{
				return;
			}
			desiredDistance -= zoomOutStepValue;
			if (desiredDistance < minDistance)
			{
				desiredDistance = minDistance;
			}
		}
		if (desiredDistance < 0f)
		{
			desiredDistance = 0f;
		}
		if (distance < desiredDistance)
		{
			distance += zoomOutStepValuePerFrame;
		}
		if (distance > desiredDistance)
		{
			distance -= zoomOutStepValuePerFrame;
		}
		if (distance < 0f)
		{
			distance = 0f;
		}
	}

	private void UpdateRotate()
	{
		base.transform.RotateAround(targetPosition, target.up, smoothX);
		if (m_EnableYRotate)
		{
			float num = 0f - smoothY;
			float num2 = Vector3.Angle(base.transform.forward, upVector);
			float value = num2 + num;
			value = Mathf.Clamp(value, yAngleLimitMin, yAngleLimitMax);
			if (LimitWaterYMin && value < 96f)
			{
				value = Mathf.Lerp(value, 96f, Time.deltaTime * SmoothWaterAngleSpeed);
			}
			num = value - num2;
			if (LimitWaterYMin && num < 0f)
			{
				num = 0f;
			}
			Quaternion rotation = base.transform.rotation;
			base.transform.RotateAround(targetPosition, base.transform.right, num);
			if (!LimitWaterYMin)
			{
				Vector3 position = base.transform.position;
				LimitWaterYMin = SafeWaterCamera(base.gameObject);
				if (LimitWaterYMin)
				{
					base.transform.rotation = rotation;
					base.transform.position = position;
					LimitWaterYMin = false;
				}
			}
			LockY();
		}
		if (forceCharacterDirection)
		{
			target.rotation = Quaternion.AngleAxis(base.transform.rotation.eulerAngles.y, Vector3.up);
		}
	}

	public void SetCurFrameRotate(Vector3 delta)
	{
		smoothX = delta.x;
		smoothY = delta.y;
		UpdateRotate();
	}

	public void ApplyAnimationCurve(AnimatorPlayable animator, bool lockX = false, bool lockY = false, bool lockZ = false)
	{
		if (!(animator == null) && !(PlayerController.Instance == null))
		{
			_lockX = lockX;
			_lockY = lockY;
			_lockZ = lockZ;
			_animator = animator;
			_resetLocalPosition = PlayerController.Instance.transform.position - base.transform.position;
			_maintainBindCoroutine = StartCoroutine(MaintainBind());
		}
	}

	private IEnumerator MaintainBind()
	{
		while (!(_animator == null))
		{
			_additivePosition.y = _animator.GetFloat("CameraAdditiveY");
			if (_additivePosition.y == float.MaxValue)
			{
				_additivePosition.y = 0f;
				break;
			}
			yield return new WaitForSeconds(Time.deltaTime);
		}
		yield return null;
	}

	public void StopBindTransformPosition()
	{
		if (_maintainBindCoroutine != null)
		{
			StopCoroutine(_maintainBindCoroutine);
			_maintainBindCoroutine = null;
			base.transform.position = PlayerController.Instance.transform.position - _resetLocalPosition;
		}
		_animator = null;
		InitFromTarget(PlayerController.Instance.transform);
	}

	public void SceneHide(bool isHide)
	{
	}

	public void MenPaiZhanStartRotate()
	{
		m_MenPaiZhanState = true;
		m_MenPaiZhanRot.y = PlayerController.Instance.transform.eulerAngles.y;
	}

	public void MenPaiZhanStart()
	{
		base.transform.rotation = Quaternion.Euler(m_MenPaiZhanRot);
		m_MenPaiZhanState = false;
	}
}
