using System;
using SweetPotato;
using UnityEngine;

[Serializable]
public class AnimationStateProxy
{
	[SerializeField]
	public string name;

	[SerializeField]
	public int animationClipIndex;

	[SerializeField]
	public bool isAfterImage;

	[SerializeField]
	public bool isComBo;

	[SerializeField]
	public string _AudioName;

	public void ExitState()
	{
		if (PlayerController.Instance != null)
		{
			if (isAfterImage)
			{
				PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = false;
			}
			if (isComBo)
			{
				PlayerController.Instance.m_CanCombo = false;
			}
		}
		if (!string.IsNullOrEmpty(_AudioName))
		{
			AudioController.Stop(_AudioName);
		}
	}
}
