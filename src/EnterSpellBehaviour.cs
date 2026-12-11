using SweetPotato;
using UnityEngine;

public class EnterSpellBehaviour : StateMachineBehaviour
{
	private PlayerController _playerController;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_playerController == null)
		{
			_playerController = animator.GetComponentInParent<PlayerController>();
		}
		if (_playerController != null)
		{
			_playerController.m_CanCombo = false;
		}
	}
}
