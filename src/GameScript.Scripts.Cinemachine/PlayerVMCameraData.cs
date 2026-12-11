using UnityEngine;

namespace GameScript.Scripts.Cinemachine;

[CreateAssetMenu(fileName = "PlayerVMCameraData", menuName = "ScriptableObject/PlayerVMCameraData", order = 0)]
public class PlayerVMCameraData : ScriptableObject
{
	public float m_BaseDistance = 1f;

	public float m_MinDistanceScale = 1f;

	public float m_MaxDistanceScale = 3f;

	public Vector2 m_VerticalHorizontalSpeed = new Vector2(120f, 120f);

	public Vector2 m_VerticalHorizontalAccelDecelTime = new Vector2(0f, 0f);

	[Header("FreeCamera")]
	public Vector3 m_TrackedObjectOffset = new Vector3(0f, 1f, 0f);

	public Vector3 m_XYZDamping = new Vector3(0f, 0f, 0f);

	public Vector2 m_ScreenXY = new Vector2(0.5f, 0.5f);

	public float m_DeadZoneWidth = 0.05f;

	public float m_DeadZoneHeight = 0.05f;

	public float m_SoftZoneWidth = 0.2f;

	public float m_SoftZoneHeight = 0.2f;

	[Header("FreeCameraAttack")]
	public Vector3 m_TrackedObjectOffset_Attack = new Vector3(0f, 1f, 0f);

	public Vector3 m_XYZDamping_Attack = new Vector3(1f, 1f, 1f);

	public Vector2 m_ScreenXY_Attack = new Vector2(0.5f, 0.5f);

	public float m_DeadZoneWidth_Attack = 0.2f;

	public float m_DeadZoneHeight_Attack = 0.2f;

	public float m_SoftZoneWidth_Attack = 0.4f;

	public float m_SoftZoneHeight_Attack = 0.4f;

	[Header("LockCamera")]
	public Vector3 m_Lock_TrackedObjectOffset = new Vector3(0f, 1f, 0f);

	public Vector3 m_Lock_XYZDamping = new Vector3(0f, 0f, 0f);

	public Vector2 m_Lock_ScreenXY = new Vector2(0.5f, 0.5f);

	public float m_Lock_DeadZoneWidth = 0.05f;

	public float m_Lock_DeadZoneHeight = 0.05f;

	public float m_Lock_SoftZoneWidth = 0.2f;

	public float m_Lock_SoftZoneHeight = 0.2f;

	[Header("FreeCameraAttack")]
	public Vector3 m_Lock_TrackedObjectOffset_Attack = new Vector3(0f, 1f, 0f);

	public Vector3 m_Lock_XYZDamping_Attack = new Vector3(1f, 1f, 1f);

	public Vector2 m_Lock_ScreenXY_Attack = new Vector2(0.5f, 0.5f);

	public float m_Lock_DeadZoneWidth_Attack = 0.2f;

	public float m_Lock_DeadZoneHeight_Attack = 0.2f;

	public float m_Lock_SoftZoneWidth_Attack = 0.4f;

	public float m_Lock_SoftZoneHeight_Attack = 0.4f;
}
