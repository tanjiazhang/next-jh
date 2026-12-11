using System;
using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class CinemachineShotPlayableEx : PlayableBehaviour
{
	public CinemachineVirtualCameraBase VirtualCamera;

	public string BindVirtualCameraName;

	public bool IsValid => VirtualCamera != null;

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
		CheckBindVirtualCamera();
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		CheckBindVirtualCamera();
	}

	private void CheckBindVirtualCamera()
	{
		if (VirtualCamera == null && !string.IsNullOrEmpty(BindVirtualCameraName))
		{
			GameObject gameObject = GameObject.Find(BindVirtualCameraName);
			if (gameObject != null && gameObject.TryGetComponent<CinemachineVirtualCameraBase>(out var component))
			{
				VirtualCamera = component;
			}
		}
	}
}
