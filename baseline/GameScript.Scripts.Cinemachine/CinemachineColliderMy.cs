using Cinemachine;

namespace GameScript.Scripts.Cinemachine;

public class CinemachineColliderMy : CinemachineCollider
{
	private CinemachineFramingTransposer _framingTransposer;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (_framingTransposer == null && vcam is CinemachineVirtualCamera cinemachineVirtualCamera)
		{
			_framingTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		}
		else if (vcam.Follow != null)
		{
			state.ReferenceLookAt = vcam.Follow.position + _framingTransposer.m_TrackedObjectOffset;
		}
		base.PostPipelineStageCallback(vcam, stage, ref state, deltaTime);
	}
}
