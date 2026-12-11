using SweetPotato;
using UnityEngine.Playables;
using UnityEngine.UI;

public class ZhiZuoZuView : Form
{
	public Button btn_Close;

	public PlayableDirector m_playableDirector;

	public float endTime;

	private new void Awake()
	{
		btn_Close.onClick.AddListener(OnClickClose);
	}

	private new void Start()
	{
		AudioController.StopMusic();
	}

	private new void OnDisable()
	{
		if (AppGame.Instance.isJingjianghu == 0)
		{
			AudioController.PlayMusic("jingjianghu");
		}
		else
		{
			AudioController.PlayMusic("xiayizhanjianghu");
		}
	}

	private void OnClickClose()
	{
		m_playableDirector.time = endTime;
	}
}
