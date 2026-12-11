using UnityEngine;

public class AudioTest : MonoBehaviour
{
	private static AudioTest _instance;

	public bool mbShowItemOverView;

	public static AudioTest Instance => _instance;

	private void Awake()
	{
		_instance = this;
		mbShowItemOverView = false;
		if (!SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			AudioController.m_IsInGameMode = true;
			Object.Instantiate((Resources.Load("Prefab/Audio/AudioController") as GameObject).GetComponent<AudioController>());
			AudioController.SetCategoryVolume("Immediate Music ", 1f);
			AudioController.SetCategoryVolume("Sfx", 1f);
			AudioController.SetGlobalVolume(1f);
		}
	}
}
