using SweetPotato;
using UnityEngine;
using UnityEngine.Video;

public class VideoView : Form
{
	public VideoPlayer m_VideoPlayer;

	public GameObject gb_Tips;

	protected override void OnOpen()
	{
		base.OnOpen();
		gb_Tips.SetActive(value: false);
	}

	protected override void Update()
	{
		if (m_VideoPlayer.isPrepared && !m_VideoPlayer.isPlaying)
		{
			OnClickClose();
		}
	}

	private void OnClickClose()
	{
		WorldManager.Instance.LoadScene(1);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_VIDEO;
	}

	public void OnClickSkip()
	{
		gb_Tips.SetActive(value: true);
	}

	public void OnClickSure()
	{
		gb_Tips.SetActive(value: false);
		OnClickClose();
	}

	public void OnClickCancel()
	{
		gb_Tips.SetActive(value: false);
	}
}
