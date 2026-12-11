using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class PlayerAfterImageBehavior : PlayableBehaviour
{
	private PlayableDirector playableDirector;

	public float _SurvivalTime;

	public float _IntervalTime;

	public bool _NeedSetOriginMatTexture;

	public Material _Material;

	public Material _MaterialNiuQu;

	public Gradient _ColorGradient;

	private float _SurvivalTimeOld;

	private float _IntervalTimeOld;

	private bool _NeedSetOriginMatTextureOld;

	private Material _MaterialOld;

	private Material _MaterialNiuQuOld;

	private Gradient _ColorGradientOld;

	public override void OnPlayableCreate(Playable playable)
	{
		playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_AfterImageEffectsComponent != null)
		{
			PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = true;
			_SurvivalTimeOld = PlayerController.Instance.m_AfterImageEffectsComponent._SurvivalTime;
			_IntervalTimeOld = PlayerController.Instance.m_AfterImageEffectsComponent._IntervalTime;
			_MaterialOld = PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat;
			_MaterialNiuQuOld = PlayerController.Instance.m_AfterImageEffectsComponent._LoadMatNiuQu;
			_NeedSetOriginMatTextureOld = PlayerController.Instance.m_AfterImageEffectsComponent._NeedSetOriginMatTexture;
			_ColorGradientOld = PlayerController.Instance.m_AfterImageEffectsComponent._ColorGradient;
			PlayerController.Instance.m_AfterImageEffectsComponent._SurvivalTime = _SurvivalTime;
			PlayerController.Instance.m_AfterImageEffectsComponent._IntervalTime = _IntervalTime;
			PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat = _Material;
			PlayerController.Instance.m_AfterImageEffectsComponent._LoadMatNiuQu = _MaterialNiuQu;
			PlayerController.Instance.m_AfterImageEffectsComponent._NeedSetOriginMatTexture = _NeedSetOriginMatTexture;
			PlayerController.Instance.m_AfterImageEffectsComponent._ColorGradient = _ColorGradient;
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AfterImageEffectsComponent.ManagedUpdate();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_AfterImageEffectsComponent != null && PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage)
		{
			PlayerController.Instance.m_AfterImageEffectsComponent.OpenAfterImage = false;
			PlayerController.Instance.m_AfterImageEffectsComponent._SurvivalTime = _SurvivalTimeOld;
			PlayerController.Instance.m_AfterImageEffectsComponent._IntervalTime = _IntervalTimeOld;
			PlayerController.Instance.m_AfterImageEffectsComponent._LoadMat = _MaterialOld;
			PlayerController.Instance.m_AfterImageEffectsComponent._LoadMatNiuQu = _MaterialNiuQuOld;
			PlayerController.Instance.m_AfterImageEffectsComponent._NeedSetOriginMatTexture = _NeedSetOriginMatTextureOld;
			PlayerController.Instance.m_AfterImageEffectsComponent._ColorGradient = _ColorGradientOld;
		}
	}
}
