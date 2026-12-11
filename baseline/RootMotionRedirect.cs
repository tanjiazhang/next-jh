using SweetPotato;
using UnityEngine;

public class RootMotionRedirect : MonoBehaviour
{
	public Animator m_animator;

	public UnitController m_UnitController;

	public bool m_bIsPlayer;

	public bool m_bIsBody = true;

	public AnimatorPlayable m_AnimatorPlayable;

	private void OnAnimatorMove()
	{
		if (m_animator == null)
		{
			m_animator = GetComponent<Animator>();
		}
		if (m_AnimatorPlayable == null)
		{
			m_AnimatorPlayable = GetComponent<AnimatorPlayable>();
		}
		if (m_bIsPlayer && m_bIsBody && m_UnitController != null)
		{
			m_UnitController.OnAnimatorMoveing(this);
		}
		else if (m_bIsBody && m_AnimatorPlayable != null && m_AnimatorPlayable.playerAnimClipWrap != null && (m_UnitController.m_EnableRootMove || m_AnimatorPlayable.playerAnimClipWrap.animationClip.name.Contains("spell") || m_AnimatorPlayable.playerAnimClipWrap.animationClip.name.Contains("hurt")))
		{
			m_UnitController.OnAnimatorMoveing(this);
		}
	}
}
