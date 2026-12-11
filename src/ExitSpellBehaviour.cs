using SweetPotato;
using UnityEngine;

public class ExitSpellBehaviour : StateMachineBehaviour
{
	private PlayerController _playerController;

	public bool _IsAfterImage;

	public bool _IsComBo;

	public bool _IsAudioStop;

	public string _AudioName;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_playerController == null)
		{
			_playerController = animator.GetComponentInParent<PlayerController>();
		}
		if (_playerController != null)
		{
			if (_IsAfterImage)
			{
				_playerController.m_AfterImageEffectsComponent.OpenAfterImage = false;
			}
			if (_IsComBo)
			{
				_playerController.m_CanCombo = false;
			}
		}
		if (_IsAudioStop && !string.IsNullOrEmpty(_AudioName))
		{
			AudioController.Stop(_AudioName);
		}
	}
}
