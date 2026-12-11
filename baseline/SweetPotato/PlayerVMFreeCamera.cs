using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using GameScript.Scripts.Cinemachine;
using UnityEngine;

namespace SweetPotato;

public class PlayerVMFreeCamera : MonoBehaviour
{
	public bool m_Enable;

	public CinemachineVirtualCamera m_VMFreeCamera;

	public CinemachineFramingTransposer m_VMFreeCameraFramingTransposer;

	public CinemachinePOV m_VMFreeCameraCinemachinePOV;

	public CinemachineVirtualCamera m_VMLockCamera;

	public CinemachineFramingTransposer m_VMLockCameraFramingTransposer;

	public CinemachineComposer m_VMLockCameraComposer;

	public float m_TargetScrrolScale = 1f;

	public bool m_IsForceTargetScrrolScale;

	public float m_ForceTargetScrrolScale = 1f;

	public Transform m_FollowTarget;

	public Transform m_LookTarget;

	public PlayerVMFreeCameraType m_PlayerVMFreeCameraType;

	private GameObject m_LoadedPlayerCMLockLookObj;

	private float m_CurScrrolScale = 1f;

	private Dictionary<int, Vector2> m_originOrbitsHeightRadius = new Dictionary<int, Vector2>();

	private CinemachineVirtualCamera m_TopRig;

	private CinemachineVirtualCamera m_MiddleRig;

	private CinemachineVirtualCamera m_BottomRig;

	private float m_BasicCameraDistance = 1.5f;

	private float m_TargetY;

	private float m_TargetX;

	private bool m_IsSetOnAttack;

	private PlayerVMCameraData m_PlayerVMCameraData;

	private Vector3 m_VMLockCameraComposerAimOriginTrackedObjectOffset;

	private bool m_CanControl = true;

	public float m_CurY;

	public float m_CurX;

	public UnitController m_PlayerLockTargetUnit;

	[Header("角度限制设置")]
	private float m_MinVerticalAngle;

	private float m_MaxVerticalAngle = 45f;

	private float m_CustomScrollScale;

	public void Awake()
	{
		if (m_PlayerVMCameraData == null)
		{
			m_PlayerVMCameraData = ResourceManager.Instance.GetPrefabMix<PlayerVMCameraData>("Prefab/PlayerVMCameraData.asset");
		}
		m_VMFreeCamera = base.transform.GetComponent<CinemachineVirtualCamera>();
		m_VMFreeCameraFramingTransposer = m_VMFreeCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		m_VMFreeCameraCinemachinePOV = m_VMFreeCamera.GetCinemachineComponent<CinemachinePOV>();
		m_LoadedPlayerCMLockLookObj = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/PlayerCMLockLook.prefab");
		GameObject gameObject = Object.Instantiate(m_LoadedPlayerCMLockLookObj, AppGame.Instance.transform);
		m_VMLockCamera = gameObject.GetComponent<CinemachineVirtualCamera>();
		m_VMLockCameraFramingTransposer = m_VMLockCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		m_VMLockCameraComposer = m_VMLockCamera.GetCinemachineComponent<CinemachineComposer>();
		m_TargetScrrolScale = 1f;
		m_CurScrrolScale = 1f;
		m_PlayerVMFreeCameraType = PlayerVMFreeCameraType.FreeLook;
		m_TargetY = m_VMLockCamera.transform.rotation.eulerAngles.y;
		m_TargetX = m_VMLockCamera.transform.rotation.eulerAngles.x;
		m_CurY = m_TargetY;
		m_CurX = m_TargetX;
		m_VMLockCameraComposerAimOriginTrackedObjectOffset = m_VMLockCameraComposer.m_TrackedObjectOffset;
		UpdateScrrolScale();
		SetCameraDataOnAttack(isAttack: false);
	}

	public void Update()
	{
		if (!(PlayerController.Instance == null))
		{
			HandleAttackState();
			UpdateScrollScale();
			UpdateCameraControl();
			UpdateCameraSettingFade();
			UpdateCameraPriority();
		}
	}

	private void HandleAttackState()
	{
		if (m_CanControl)
		{
			bool flag = PlayerController.Instance.IsCastingSpellAnim() || PlayerController.Instance.m_PlayerStateComponent.m_IsDashing;
			if (flag && !m_IsSetOnAttack)
			{
				SetCameraDataOnAttack(isAttack: true);
				m_IsSetOnAttack = true;
			}
			else if (!flag && m_IsSetOnAttack)
			{
				SetCameraDataOnAttack(isAttack: false);
				m_IsSetOnAttack = false;
			}
		}
	}

	private void UpdateScrollScale()
	{
		if (m_CurScrrolScale != m_TargetScrrolScale || m_IsForceTargetScrrolScale)
		{
			UpdateScrrolScale();
		}
	}

	private void UpdateCameraControl()
	{
		UpdateInputControl();
		if (m_PlayerVMFreeCameraType == PlayerVMFreeCameraType.LockLook)
		{
			UpdateLockMode();
		}
		else if (m_PlayerVMFreeCameraType == PlayerVMFreeCameraType.FreeLook)
		{
			UpdateFreeMode();
		}
	}

	private void UpdateInputControl()
	{
		if (!m_CanControl || Tools.HasOtherViewOpen() || !PlayerController.Instance.m_AllowPlayerAction || m_PlayerVMFreeCameraType == PlayerVMFreeCameraType.LockLook)
		{
			m_VMFreeCameraCinemachinePOV.m_VerticalAxis.m_MaxSpeed = 0f;
			m_VMFreeCameraCinemachinePOV.m_HorizontalAxis.m_MaxSpeed = 0f;
		}
		else
		{
			float maxSpeed = (float)(3 * GameSaving.Instance.m_ShuBiaoLingMingDu) / 100f;
			m_VMFreeCameraCinemachinePOV.m_VerticalAxis.m_MaxSpeed = maxSpeed;
			m_VMFreeCameraCinemachinePOV.m_HorizontalAxis.m_MaxSpeed = maxSpeed;
		}
	}

	private void UpdateLockMode()
	{
		if (m_VMLockCameraComposer != null)
		{
			m_VMLockCameraComposer.enabled = false;
		}
		UpdateLockLookCamera();
	}

	private void UpdateFreeMode()
	{
		if (m_VMLockCameraComposer != null)
		{
			m_VMLockCameraComposer.enabled = true;
		}
		if (PlayerController.Instance.m_AllowPlayerAction && !Tools.HasOtherViewOpen())
		{
			if (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.ShiJiaoKongZhi != null)
			{
				HandleGamepadInput();
			}
			else
			{
				HandleScrollInput();
			}
		}
	}

	private void HandleGamepadInput()
	{
		Vector2 vector = WorldManager.Instance.m_PlayerInputAction.Main.ShiJiaoKongZhi.ReadValue<Vector2>();
		if (vector.magnitude > 0f)
		{
			float x = (AppGame.Instance.shoubingViewReverse_lr ? (0f - vector.x) : vector.x);
			float num = (AppGame.Instance.shoubingViewReverse_ud ? (0f - vector.y) : vector.y);
			Vector2 vector2 = new Vector2(x, 0f - num) * GameSaving.Instance.m_ShiJiaoSuDu;
			m_VMFreeCameraCinemachinePOV.m_VerticalAxis.Value += vector2.y / 8f;
			m_VMFreeCameraCinemachinePOV.m_HorizontalAxis.Value += vector2.x / 8f;
		}
	}

	private void HandleScrollInput()
	{
		float num = 0f;
		num = ((!WorldManager.Instance.m_PlayerInputAction.Main.enabled || !WorldManager.Instance.IsShouBingMainUIMouseShow || WorldManager.Instance.m_PlayerInputAction.Main.ShiJiaoKongZhi == null) ? Input.GetAxis("Mouse ScrollWheel") : WorldManager.Instance.m_PlayerInputAction.Main.ShiJiaoKongZhi.ReadValue<Vector2>().y);
		if (num != 0f)
		{
			SetScrrolScale(0f - num);
		}
	}

	private void UpdateCameraPriority()
	{
		m_VMFreeCamera.Priority = 2;
		m_VMLockCamera.Priority = 1;
	}

	public void LockTarget(Transform target)
	{
		if (target == null)
		{
			ChangeToFreeTargetView();
			return;
		}
		if (m_PlayerVMFreeCameraType != PlayerVMFreeCameraType.LockLook)
		{
			m_PlayerVMFreeCameraType = PlayerVMFreeCameraType.LockLook;
			m_VMLockCamera.ForceCameraPosition(m_VMFreeCamera.transform.position, m_VMFreeCamera.transform.rotation);
		}
		m_LookTarget = target;
		m_PlayerLockTargetUnit = target.GetComponent<UnitController>();
		SetPlayerLockLookTarget(target);
	}

	private void UpdateLockLookCamera()
	{
		if (!(PlayerController.Instance == null) && !(m_LookTarget == null))
		{
			Vector3 position = m_LookTarget.position;
			Vector3 position2 = m_VMFreeCamera.transform.position;
			Vector3 normalized = (position - position2).normalized;
			float target = Mathf.Atan2(normalized.x, normalized.z) * 57.29578f;
			float value = (0f - Mathf.Asin(normalized.y)) * 57.29578f;
			value = Mathf.Clamp(value, m_MinVerticalAngle, m_MaxVerticalAngle);
			float value2 = m_VMFreeCameraCinemachinePOV.m_HorizontalAxis.Value;
			float value3 = m_VMFreeCameraCinemachinePOV.m_VerticalAxis.Value;
			float num = Mathf.DeltaAngle(value2, target);
			float num2 = Mathf.DeltaAngle(value3, value);
			float num3 = 0.5f;
			if (Mathf.Abs(num) < num3)
			{
				num = 0f;
			}
			if (Mathf.Abs(num2) < num3)
			{
				num2 = 0f;
			}
			float num4 = Mathf.Clamp01(Mathf.Abs(num) / 90f);
			float num5 = Mathf.Clamp01(Mathf.Abs(num2) / 30f);
			float num6 = GameSaving.Instance.m_CameraMoveSpeed / 2;
			float num7 = num6 * (0.3f + num4 * 0.7f);
			float num8 = num6 * (0.3f + num5 * 0.7f);
			float value4 = Mathf.LerpAngle(value2, value2 + num, Time.deltaTime * num7);
			float value5 = Mathf.LerpAngle(value3, value3 + num2, Time.deltaTime * num8);
			m_VMFreeCameraCinemachinePOV.m_HorizontalAxis.Value = value4;
			m_VMFreeCameraCinemachinePOV.m_VerticalAxis.Value = value5;
		}
	}

	public void UpdateWhenLock(float inputx, float inputy)
	{
		if (inputx != 0f || inputy != 0f)
		{
			m_VMLockCameraComposer.m_ScreenX = Mathf.Clamp(m_VMLockCameraComposer.m_ScreenX + (0f - inputx) * Time.deltaTime, 0.35f, 0.65f);
			m_VMLockCameraComposer.m_ScreenY = Mathf.Clamp(m_VMLockCameraComposer.m_ScreenY + inputy * Time.deltaTime, 0.35f, 0.65f);
		}
		if (m_VMLockCamera.LookAt != null)
		{
			float num = Vector3.Distance(PlayerController.Instance.transform.position, m_VMLockCamera.LookAt.position);
			if (num <= 3f)
			{
				m_VMLockCameraComposer.m_TrackedObjectOffset = Vector3.Lerp(m_VMLockCameraComposerAimOriginTrackedObjectOffset, m_VMLockCameraComposerAimOriginTrackedObjectOffset + Vector3.up * 0.5f, 1f - (num - 1.5f) / 1.5f);
			}
		}
	}

	public void UpdateWhenFree()
	{
	}

	public void UpdateCameraSettingFade()
	{
		float t = Time.deltaTime * 5f;
		float num = 1f;
		if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerStateComponent.m_IsDashing)
		{
			num = 2f;
		}
		if (m_IsSetOnAttack)
		{
			if (m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset != m_PlayerVMCameraData.m_TrackedObjectOffset_Attack)
			{
				if (Vector3.Distance(m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_TrackedObjectOffset_Attack) > 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset = Vector3.Lerp(m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_TrackedObjectOffset_Attack, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset = m_PlayerVMCameraData.m_TrackedObjectOffset_Attack;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_XDamping != m_PlayerVMCameraData.m_XYZDamping_Attack.x * num)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_XDamping - m_PlayerVMCameraData.m_XYZDamping_Attack.x * num) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_XDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_XDamping, m_PlayerVMCameraData.m_XYZDamping_Attack.x * num, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_XDamping = m_PlayerVMCameraData.m_XYZDamping_Attack.x * num;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_YDamping != m_PlayerVMCameraData.m_XYZDamping_Attack.y * num)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_YDamping - m_PlayerVMCameraData.m_XYZDamping_Attack.y * num) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_YDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_YDamping, m_PlayerVMCameraData.m_XYZDamping_Attack.y * num, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_YDamping = m_PlayerVMCameraData.m_XYZDamping_Attack.y * num;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_ZDamping != m_PlayerVMCameraData.m_XYZDamping_Attack.z * num)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ZDamping - m_PlayerVMCameraData.m_XYZDamping_Attack.z * num) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_ZDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ZDamping, m_PlayerVMCameraData.m_XYZDamping_Attack.z * num, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_ZDamping = m_PlayerVMCameraData.m_XYZDamping_Attack.z * num;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_ScreenX != m_PlayerVMCameraData.m_ScreenXY_Attack.x)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ScreenX - m_PlayerVMCameraData.m_ScreenXY_Attack.x) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_ScreenX = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ScreenX, m_PlayerVMCameraData.m_ScreenXY_Attack.x, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_ScreenX = m_PlayerVMCameraData.m_ScreenXY_Attack.x;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_ScreenY != m_PlayerVMCameraData.m_ScreenXY_Attack.y)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ScreenY - m_PlayerVMCameraData.m_ScreenXY_Attack.y) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_ScreenY = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ScreenY, m_PlayerVMCameraData.m_ScreenXY_Attack.y, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_ScreenY = m_PlayerVMCameraData.m_ScreenXY_Attack.y;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_DeadZoneHeight != m_PlayerVMCameraData.m_DeadZoneHeight_Attack)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_DeadZoneHeight - m_PlayerVMCameraData.m_DeadZoneHeight_Attack) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_DeadZoneHeight = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_DeadZoneHeight, m_PlayerVMCameraData.m_DeadZoneHeight_Attack, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_DeadZoneHeight = m_PlayerVMCameraData.m_DeadZoneHeight_Attack;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_DeadZoneWidth != m_PlayerVMCameraData.m_DeadZoneWidth_Attack)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_DeadZoneWidth - m_PlayerVMCameraData.m_DeadZoneWidth_Attack) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_DeadZoneWidth = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_DeadZoneWidth, m_PlayerVMCameraData.m_DeadZoneWidth_Attack, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_DeadZoneWidth = m_PlayerVMCameraData.m_DeadZoneWidth_Attack;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_SoftZoneHeight != m_PlayerVMCameraData.m_SoftZoneHeight_Attack)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_SoftZoneHeight - m_PlayerVMCameraData.m_SoftZoneHeight_Attack) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_SoftZoneHeight = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_SoftZoneHeight, m_PlayerVMCameraData.m_SoftZoneHeight_Attack, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_SoftZoneHeight = m_PlayerVMCameraData.m_SoftZoneHeight_Attack;
				}
			}
			if (m_VMFreeCameraFramingTransposer.m_SoftZoneWidth != m_PlayerVMCameraData.m_SoftZoneWidth_Attack)
			{
				if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_SoftZoneWidth - m_PlayerVMCameraData.m_SoftZoneWidth_Attack) >= 0.001f)
				{
					m_VMFreeCameraFramingTransposer.m_SoftZoneWidth = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_SoftZoneWidth, m_PlayerVMCameraData.m_SoftZoneWidth_Attack, t);
				}
				else
				{
					m_VMFreeCameraFramingTransposer.m_SoftZoneWidth = m_PlayerVMCameraData.m_SoftZoneWidth_Attack;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_TrackedObjectOffset != m_PlayerVMCameraData.m_Lock_TrackedObjectOffset_Attack)
			{
				if (Vector3.Distance(m_VMLockCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_Lock_TrackedObjectOffset_Attack) > 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_TrackedObjectOffset = Vector3.Lerp(m_VMLockCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_Lock_TrackedObjectOffset_Attack, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_TrackedObjectOffset = m_PlayerVMCameraData.m_Lock_TrackedObjectOffset_Attack;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_XDamping != m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.x)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_XDamping - m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.x) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_XDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_XDamping, m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.x, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_XDamping = m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.x;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_YDamping != m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.y)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_YDamping - m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.y) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_YDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_YDamping, m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.y, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_YDamping = m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.y;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_ZDamping != m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.z)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ZDamping - m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.z) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_ZDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ZDamping, m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.z, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_ZDamping = m_PlayerVMCameraData.m_Lock_XYZDamping_Attack.z;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_ScreenX != m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.x)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ScreenX - m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.x) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_ScreenX = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ScreenX, m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.x, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_ScreenX = m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.x;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_ScreenY != m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.y)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ScreenY - m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.y) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_ScreenY = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ScreenY, m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.y, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_ScreenY = m_PlayerVMCameraData.m_Lock_ScreenXY_Attack.y;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_DeadZoneHeight != m_PlayerVMCameraData.m_Lock_DeadZoneHeight_Attack)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_DeadZoneHeight - m_PlayerVMCameraData.m_Lock_DeadZoneHeight_Attack) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_DeadZoneHeight = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_DeadZoneHeight, m_PlayerVMCameraData.m_Lock_DeadZoneHeight_Attack, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_DeadZoneHeight = m_PlayerVMCameraData.m_Lock_DeadZoneHeight_Attack;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_DeadZoneWidth != m_PlayerVMCameraData.m_Lock_DeadZoneWidth_Attack)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_DeadZoneWidth - m_PlayerVMCameraData.m_Lock_DeadZoneWidth_Attack) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_DeadZoneWidth = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_DeadZoneWidth, m_PlayerVMCameraData.m_Lock_DeadZoneWidth_Attack, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_DeadZoneWidth = m_PlayerVMCameraData.m_Lock_DeadZoneWidth_Attack;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_SoftZoneHeight != m_PlayerVMCameraData.m_Lock_SoftZoneHeight_Attack)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_SoftZoneHeight - m_PlayerVMCameraData.m_Lock_SoftZoneHeight_Attack) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_SoftZoneHeight = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_SoftZoneHeight, m_PlayerVMCameraData.m_Lock_SoftZoneHeight_Attack, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_SoftZoneHeight = m_PlayerVMCameraData.m_Lock_SoftZoneHeight_Attack;
				}
			}
			if (m_VMLockCameraFramingTransposer.m_SoftZoneWidth != m_PlayerVMCameraData.m_Lock_SoftZoneWidth_Attack)
			{
				if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_SoftZoneWidth - m_PlayerVMCameraData.m_Lock_SoftZoneWidth_Attack) >= 0.001f)
				{
					m_VMLockCameraFramingTransposer.m_SoftZoneWidth = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_SoftZoneWidth, m_PlayerVMCameraData.m_Lock_SoftZoneWidth_Attack, t);
				}
				else
				{
					m_VMLockCameraFramingTransposer.m_SoftZoneWidth = m_PlayerVMCameraData.m_Lock_SoftZoneWidth_Attack;
				}
			}
			return;
		}
		if (m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset != m_PlayerVMCameraData.m_TrackedObjectOffset)
		{
			if (Vector3.Distance(m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_TrackedObjectOffset) > 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset = Vector3.Lerp(m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_TrackedObjectOffset, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_TrackedObjectOffset = m_PlayerVMCameraData.m_TrackedObjectOffset;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_XDamping != m_PlayerVMCameraData.m_XYZDamping.x)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_XDamping - m_PlayerVMCameraData.m_XYZDamping.x) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_XDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_XDamping, m_PlayerVMCameraData.m_XYZDamping.x, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_XDamping = m_PlayerVMCameraData.m_XYZDamping.x;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_YDamping != m_PlayerVMCameraData.m_XYZDamping.y)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_YDamping - m_PlayerVMCameraData.m_XYZDamping.y) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_YDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_YDamping, m_PlayerVMCameraData.m_XYZDamping.y, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_YDamping = m_PlayerVMCameraData.m_XYZDamping.y;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_ZDamping != m_PlayerVMCameraData.m_XYZDamping.z)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ZDamping - m_PlayerVMCameraData.m_XYZDamping.z) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_ZDamping = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ZDamping, m_PlayerVMCameraData.m_XYZDamping.z, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_ZDamping = m_PlayerVMCameraData.m_XYZDamping.z;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_ScreenX != m_PlayerVMCameraData.m_ScreenXY.x)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ScreenX - m_PlayerVMCameraData.m_ScreenXY.x) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_ScreenX = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ScreenX, m_PlayerVMCameraData.m_ScreenXY.x, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_ScreenX = m_PlayerVMCameraData.m_ScreenXY.x;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_ScreenY != m_PlayerVMCameraData.m_ScreenXY.y)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_ScreenY - m_PlayerVMCameraData.m_ScreenXY.y) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_ScreenY = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_ScreenY, m_PlayerVMCameraData.m_ScreenXY.y, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_ScreenY = m_PlayerVMCameraData.m_ScreenXY.y;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_DeadZoneHeight != m_PlayerVMCameraData.m_DeadZoneHeight)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_DeadZoneHeight - m_PlayerVMCameraData.m_DeadZoneHeight) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_DeadZoneHeight = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_DeadZoneHeight, m_PlayerVMCameraData.m_DeadZoneHeight, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_DeadZoneHeight = m_PlayerVMCameraData.m_DeadZoneHeight;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_DeadZoneWidth != m_PlayerVMCameraData.m_DeadZoneWidth)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_DeadZoneWidth - m_PlayerVMCameraData.m_DeadZoneWidth) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_DeadZoneWidth = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_DeadZoneWidth, m_PlayerVMCameraData.m_DeadZoneWidth, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_DeadZoneWidth = m_PlayerVMCameraData.m_DeadZoneWidth;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_SoftZoneHeight != m_PlayerVMCameraData.m_SoftZoneHeight)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_SoftZoneHeight - m_PlayerVMCameraData.m_SoftZoneHeight) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_SoftZoneHeight = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_SoftZoneHeight, m_PlayerVMCameraData.m_SoftZoneHeight, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_SoftZoneHeight = m_PlayerVMCameraData.m_SoftZoneHeight;
			}
		}
		if (m_VMFreeCameraFramingTransposer.m_SoftZoneWidth != m_PlayerVMCameraData.m_SoftZoneWidth)
		{
			if (Mathf.Abs(m_VMFreeCameraFramingTransposer.m_SoftZoneWidth - m_PlayerVMCameraData.m_SoftZoneWidth) >= 0.001f)
			{
				m_VMFreeCameraFramingTransposer.m_SoftZoneWidth = Mathf.Lerp(m_VMFreeCameraFramingTransposer.m_SoftZoneWidth, m_PlayerVMCameraData.m_SoftZoneWidth, t);
			}
			else
			{
				m_VMFreeCameraFramingTransposer.m_SoftZoneWidth = m_PlayerVMCameraData.m_SoftZoneWidth;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_TrackedObjectOffset != m_PlayerVMCameraData.m_Lock_TrackedObjectOffset)
		{
			if (Vector3.Distance(m_VMLockCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_Lock_TrackedObjectOffset) > 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_TrackedObjectOffset = Vector3.Lerp(m_VMLockCameraFramingTransposer.m_TrackedObjectOffset, m_PlayerVMCameraData.m_Lock_TrackedObjectOffset, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_TrackedObjectOffset = m_PlayerVMCameraData.m_Lock_TrackedObjectOffset;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_XDamping != m_PlayerVMCameraData.m_Lock_XYZDamping.x)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_XDamping - m_PlayerVMCameraData.m_Lock_XYZDamping.x) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_XDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_XDamping, m_PlayerVMCameraData.m_Lock_XYZDamping.x, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_XDamping = m_PlayerVMCameraData.m_Lock_XYZDamping.x;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_YDamping != m_PlayerVMCameraData.m_Lock_XYZDamping.y)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_YDamping - m_PlayerVMCameraData.m_Lock_XYZDamping.y) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_YDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_YDamping, m_PlayerVMCameraData.m_Lock_XYZDamping.y, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_YDamping = m_PlayerVMCameraData.m_Lock_XYZDamping.y;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_ZDamping != m_PlayerVMCameraData.m_Lock_XYZDamping.z)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ZDamping - m_PlayerVMCameraData.m_Lock_XYZDamping.z) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_ZDamping = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ZDamping, m_PlayerVMCameraData.m_Lock_XYZDamping.z, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_ZDamping = m_PlayerVMCameraData.m_Lock_XYZDamping.z;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_ScreenX != m_PlayerVMCameraData.m_Lock_ScreenXY.x)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ScreenX - m_PlayerVMCameraData.m_Lock_ScreenXY.x) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_ScreenX = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ScreenX, m_PlayerVMCameraData.m_Lock_ScreenXY.x, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_ScreenX = m_PlayerVMCameraData.m_Lock_ScreenXY.x;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_ScreenY != m_PlayerVMCameraData.m_Lock_ScreenXY.y)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_ScreenY - m_PlayerVMCameraData.m_Lock_ScreenXY.y) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_ScreenY = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_ScreenY, m_PlayerVMCameraData.m_Lock_ScreenXY.y, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_ScreenY = m_PlayerVMCameraData.m_Lock_ScreenXY.y;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_DeadZoneHeight != m_PlayerVMCameraData.m_Lock_DeadZoneHeight)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_DeadZoneHeight - m_PlayerVMCameraData.m_Lock_DeadZoneHeight) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_DeadZoneHeight = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_DeadZoneHeight, m_PlayerVMCameraData.m_Lock_DeadZoneHeight, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_DeadZoneHeight = m_PlayerVMCameraData.m_Lock_DeadZoneHeight;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_DeadZoneWidth != m_PlayerVMCameraData.m_Lock_DeadZoneWidth)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_DeadZoneWidth - m_PlayerVMCameraData.m_Lock_DeadZoneWidth) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_DeadZoneWidth = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_DeadZoneWidth, m_PlayerVMCameraData.m_Lock_DeadZoneWidth, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_DeadZoneWidth = m_PlayerVMCameraData.m_Lock_DeadZoneWidth;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_SoftZoneHeight != m_PlayerVMCameraData.m_Lock_SoftZoneHeight)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_SoftZoneHeight - m_PlayerVMCameraData.m_Lock_SoftZoneHeight) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_SoftZoneHeight = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_SoftZoneHeight, m_PlayerVMCameraData.m_Lock_SoftZoneHeight, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_SoftZoneHeight = m_PlayerVMCameraData.m_Lock_SoftZoneHeight;
			}
		}
		if (m_VMLockCameraFramingTransposer.m_SoftZoneWidth != m_PlayerVMCameraData.m_Lock_SoftZoneWidth)
		{
			if (Mathf.Abs(m_VMLockCameraFramingTransposer.m_SoftZoneWidth - m_PlayerVMCameraData.m_Lock_SoftZoneWidth) >= 0.001f)
			{
				m_VMLockCameraFramingTransposer.m_SoftZoneWidth = Mathf.Lerp(m_VMLockCameraFramingTransposer.m_SoftZoneWidth, m_PlayerVMCameraData.m_Lock_SoftZoneWidth, t);
			}
			else
			{
				m_VMLockCameraFramingTransposer.m_SoftZoneWidth = m_PlayerVMCameraData.m_Lock_SoftZoneWidth;
			}
		}
	}

	public void SetEnable(bool enable)
	{
		if (m_Enable != enable || m_VMFreeCamera.enabled != enable)
		{
			m_Enable = enable;
			if (enable)
			{
				m_VMFreeCamera.enabled = true;
				m_VMLockCamera.enabled = true;
				m_VMLockCamera.ForceCameraPosition(Camera.main.transform.position, Camera.main.transform.rotation);
				m_VMFreeCamera.ForceCameraPosition(Camera.main.transform.position, Camera.main.transform.rotation);
			}
			else
			{
				m_VMFreeCamera.enabled = false;
				m_VMLockCamera.enabled = false;
			}
		}
	}

	public void InitCameraDistance()
	{
		float scale = (Camera.main.transform.position - m_VMFreeCameraFramingTransposer.FollowTargetPosition).magnitude / m_PlayerVMCameraData.m_BaseDistance;
		ForceSetScrrolScale(scale);
	}

	public void SetFollowTarget(Transform target)
	{
		if (!(m_FollowTarget == target))
		{
			m_FollowTarget = target;
			m_VMFreeCamera.Follow = target;
			m_VMLockCamera.Follow = target;
		}
	}

	public void SetScrrolScale(float scaleOffset)
	{
		if (scaleOffset != 0f)
		{
			m_TargetScrrolScale += scaleOffset * 2f;
			m_TargetScrrolScale = Mathf.Clamp(m_TargetScrrolScale, m_PlayerVMCameraData.m_MinDistanceScale, m_PlayerVMCameraData.m_MaxDistanceScale);
		}
	}

	private void UpdateScrrolScale()
	{
		m_TargetScrrolScale = Mathf.Clamp(m_TargetScrrolScale, m_PlayerVMCameraData.m_MinDistanceScale, m_PlayerVMCameraData.m_MaxDistanceScale);
		if (m_IsForceTargetScrrolScale)
		{
			m_TargetScrrolScale = m_ForceTargetScrrolScale;
			m_CurScrrolScale = Mathf.Lerp(m_CurScrrolScale, m_TargetScrrolScale, 4f * Time.deltaTime);
		}
		else
		{
			m_CurScrrolScale = Mathf.Lerp(m_CurScrrolScale, m_TargetScrrolScale, 2f * Time.deltaTime);
		}
		if (Mathf.Abs(m_CurScrrolScale - m_TargetScrrolScale) <= 0.02f)
		{
			m_CurScrrolScale = m_TargetScrrolScale;
		}
		m_VMLockCameraFramingTransposer.m_CameraDistance = m_PlayerVMCameraData.m_BaseDistance * m_CurScrrolScale;
		m_VMFreeCameraFramingTransposer.m_CameraDistance = m_PlayerVMCameraData.m_BaseDistance * m_CurScrrolScale;
	}

	private void ForceSetScrrolScale(float scale)
	{
		m_TargetScrrolScale = Mathf.Clamp(scale, m_PlayerVMCameraData.m_MinDistanceScale, m_PlayerVMCameraData.m_MaxDistanceScale);
		m_CurScrrolScale = m_TargetScrrolScale;
		m_VMLockCameraFramingTransposer.m_CameraDistance = m_PlayerVMCameraData.m_BaseDistance * m_CurScrrolScale;
		m_VMFreeCameraFramingTransposer.m_CameraDistance = m_PlayerVMCameraData.m_BaseDistance * m_CurScrrolScale;
	}

	public void ChangeToLockTargetView(Transform target)
	{
	}

	public void ChangeToFreeTargetView()
	{
		if (m_PlayerVMFreeCameraType != PlayerVMFreeCameraType.FreeLook)
		{
			m_PlayerVMFreeCameraType = PlayerVMFreeCameraType.FreeLook;
		}
		m_VMLockCamera.LookAt = null;
	}

	public void SetPlayerLockLookTarget(Transform target)
	{
		m_VMLockCamera.Follow = PlayerController.Instance.transform;
		m_VMLockCamera.LookAt = target.transform;
	}

	public void SetControl(bool canControl)
	{
		m_CanControl = canControl;
	}

	public void SetCameraDataOnAttack(bool isAttack)
	{
		AxisState horizontalAxis = m_VMFreeCameraCinemachinePOV.m_HorizontalAxis;
		horizontalAxis.m_AccelTime = m_PlayerVMCameraData.m_VerticalHorizontalAccelDecelTime.x;
		horizontalAxis.m_DecelTime = m_PlayerVMCameraData.m_VerticalHorizontalAccelDecelTime.y;
		horizontalAxis.m_MaxSpeed = m_PlayerVMCameraData.m_VerticalHorizontalSpeed.y;
		m_VMFreeCameraCinemachinePOV.m_HorizontalAxis = horizontalAxis;
		horizontalAxis = m_VMFreeCameraCinemachinePOV.m_VerticalAxis;
		horizontalAxis.m_AccelTime = m_PlayerVMCameraData.m_VerticalHorizontalAccelDecelTime.x;
		horizontalAxis.m_DecelTime = m_PlayerVMCameraData.m_VerticalHorizontalAccelDecelTime.y;
		horizontalAxis.m_MaxSpeed = m_PlayerVMCameraData.m_VerticalHorizontalSpeed.x;
		m_VMFreeCameraCinemachinePOV.m_VerticalAxis = horizontalAxis;
	}

	public void SetCameraLookTarget(Vector3 targetPos, float duration = 0f)
	{
		_ = Camera.main.transform.forward;
		Vector3 normalized = (targetPos - m_VMFreeCamera.transform.position).normalized;
		Quaternion originQua = Camera.main.transform.rotation;
		Quaternion targetQua = Quaternion.LookRotation(normalized);
		if (duration > 0f)
		{
			float a = 0f;
			DOTween.To(() => a, delegate(float e)
			{
				Quaternion rot2 = Quaternion.Lerp(originQua, targetQua, e);
				m_VMFreeCameraCinemachinePOV.ForceCameraPosition(targetPos, rot2);
			}, 1f, duration);
		}
		else
		{
			Quaternion rot = targetQua;
			m_VMFreeCameraCinemachinePOV.ForceCameraPosition(targetPos, rot);
		}
	}

	public void SetCameraRotate(Quaternion quaternion, float duration = 0f)
	{
		if (duration > 0f)
		{
			float a = 0f;
			DOTween.To(() => a, delegate
			{
				m_VMFreeCameraCinemachinePOV.ForceCameraPosition(Vector3.zero, quaternion);
			}, 1f, duration);
		}
		else
		{
			m_VMFreeCameraCinemachinePOV.ForceCameraPosition(Vector3.zero, quaternion);
		}
	}

	public void EnableForceTargetScrrolScale(float targetScale)
	{
		m_IsForceTargetScrrolScale = true;
		m_ForceTargetScrrolScale = targetScale;
	}

	public void DisableForceTargetScrrolScale()
	{
		m_IsForceTargetScrrolScale = false;
		m_TargetScrrolScale = Mathf.Clamp(m_TargetScrrolScale, m_PlayerVMCameraData.m_MinDistanceScale, m_PlayerVMCameraData.m_MaxDistanceScale);
	}

	public void SetTargetScrollScale(float targetScale)
	{
		m_TargetScrrolScale = targetScale;
		m_CustomScrollScale = targetScale;
	}

	public void RevertToCustomScale()
	{
		if (m_CustomScrollScale > 0f)
		{
			m_TargetScrrolScale = m_CustomScrollScale;
		}
		else if (MainView.instance != null)
		{
			MainView.instance.ChangeCameraToTargetDistanceDirectly(1);
		}
		else
		{
			m_TargetScrrolScale = 5f;
		}
	}
}
