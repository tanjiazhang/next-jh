using SweetPotato;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class SkipTL : MonoBehaviour
{
	[SerializeField]
	private Button m_SkipBtn;

	private PlayableDirector playableDirector;

	private void Awake()
	{
		ShowBtn(isShow: false);
		m_SkipBtn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (playableDirector == null)
		{
			DestorySelf();
		}
		else
		{
			playableDirector.time = playableDirector.duration;
		}
	}

	public void Show(MyTimeline myTimeline)
	{
		playableDirector = myTimeline.transform.GetComponent<PlayableDirector>();
		if (playableDirector == null)
		{
			DestorySelf();
			return;
		}
		ShowBtn(isShow: true);
		playableDirector.stopped += delegate
		{
			DestorySelf();
			AppGame.Instance.WaitFrameDo(1, delegate
			{
				Vector3 eulerAngles = CameraControllerNew.Instance.transform.rotation.eulerAngles;
				CameraControllerNew.Instance.transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 0f);
			});
		};
	}

	private void DestorySelf()
	{
		Object.Destroy(this);
	}

	private void ShowBtn(bool isShow)
	{
		m_SkipBtn.SetActivate(isShow);
	}
}
