using UnityEngine;

namespace SweetPotato;

public class MySignalScript : MonoBehaviour
{
	public void PlayMusic(string param)
	{
		AudioController.PlayMusic(param);
	}

	public void PlayBtnSound(string param)
	{
		AudioController.PlayBtn(param);
	}

	public void PlayerEnterIdelState()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idel", 0.2f);
		}
	}
}
