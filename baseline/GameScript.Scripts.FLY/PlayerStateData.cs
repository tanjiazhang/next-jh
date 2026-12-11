using UnityEngine;

namespace GameScript.Scripts.FLY;

[CreateAssetMenu(fileName = "PlayerStateData", menuName = "ScriptableObject/PlayerStateData", order = 0)]
public class PlayerStateData : ScriptableObject
{
	public AnimationCurve m_DashCurve;

	public float m_DashTime;

	public float m_DashSpeed;

	public float m_LockMoveSpeedFrontMut = 1f;

	public float m_LockMoveSpeedBackMut = 0.6f;

	public float m_DunZhenAnimSpeed;

	public float m_DunZhenTime = 0.1f;

	public float m_DunZhenCameraInpuseTimeScale;

	public AnimationCurve m_RunCurve;

	public AnimationCurve m_AlertCurve;

	public float m_AlertReduceRate;

	public float m_AlertRadiusMax;

	public float m_AlertRadiusMin;
}
