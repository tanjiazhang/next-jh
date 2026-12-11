using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MusicView : Form
{
	public UIItemGrid gridMusic;

	public Text progressTip;

	public Text tipTime;

	private bool mbPlaying;

	private bool mbPlayFinish;

	private float curTime;

	public bool mbCheckedMusic;

	public float CurTime
	{
		get
		{
			return curTime;
		}
		set
		{
			curTime = Mathf.Max(value, 0f);
			tipTime.SetLocalText(LocalString.usetime2, string.Format("<color=#00FF00>{0}</color>", (int)curTime + "s"));
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		mbPlaying = false;
		mbPlayFinish = false;
		mbCheckedMusic = false;
		CurTime = 0f;
		tipTime.gameObject.SetActive(value: false);
		progressTip.gameObject.SetActive(value: false);
		gridMusic._OnSelect = null;
		UIItemGrid uIItemGrid = gridMusic;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(MusicSelect));
		gridMusic.AutoSelect = false;
	}

	protected override void Update()
	{
	}

	private void MusicSelect(UIItemSlot selected)
	{
		if (selected != null)
		{
			MusicItemSlot musicItemSlot = selected as MusicItemSlot;
			if (!(musicItemSlot == null) && musicItemSlot.itemData != null && !mbCheckedMusic)
			{
				CheckMusic(musicItemSlot.itemData.musicName);
			}
		}
	}

	public void InitMusicView()
	{
	}

	private void CheckMusic(string musicname)
	{
	}

	private void PlayFinish()
	{
		mbPlayFinish = true;
		mbPlaying = false;
		tipTime.gameObject.SetActive(value: false);
		progressTip.gameObject.SetActive(value: true);
		progressTip.SetLocalText(LocalString.playend);
		Invoke("OnClickClose", 2f);
	}

	private void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_MUSIC);
		AudioController.PlayMusic(WorldManager.Instance.m_CurMapinfo.BGM);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MUSIC;
	}
}
