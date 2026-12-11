using System.Collections.Generic;
using Cinemachine;
using SweetPotato;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SetCameraTarget : BasicPlayableBehaviour
{
	public ExposedReference<CinemachineVirtualCameraBase> m_VirtualCamera;

	private CinemachineVirtualCameraBase VirtualCamera;

	[SerializeField]
	private List<SetCameraTargetStruct> m_CameraTargets = new List<SetCameraTargetStruct>();

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		VirtualCamera = m_VirtualCamera.Resolve(playable.GetGraph().GetResolver());
		foreach (SetCameraTargetStruct cameraTarget in m_CameraTargets)
		{
			SetOne(cameraTarget.m_VisulCameraName, cameraTarget.m_TargetGameObjName, cameraTarget.m_NpcId);
		}
	}

	private void SetOne(string cameraName, string targetName, int npcId)
	{
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = null;
		if (VirtualCamera != null)
		{
			cinemachineVirtualCameraBase = VirtualCamera;
		}
		else
		{
			GameObject gameObject = GameObject.Find(cameraName);
			if (gameObject == null)
			{
				return;
			}
			cinemachineVirtualCameraBase = gameObject.GetComponent<CinemachineVirtualCameraBase>();
		}
		if (cinemachineVirtualCameraBase == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(targetName))
		{
			GameObject gameObject2 = GameObject.Find(targetName);
			if (!(gameObject2 == null))
			{
				cinemachineVirtualCameraBase.LookAt = gameObject2.transform;
			}
		}
		else if (npcId != 0)
		{
			UnitController unit = WorldManager.Instance.GetUnit(npcId);
			if (unit != null)
			{
				cinemachineVirtualCameraBase.LookAt = unit.transform;
			}
		}
	}
}
