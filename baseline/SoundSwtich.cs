using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoundSwtich : MonoBehaviour
{
	[Serializable]
	public class SongInfo
	{
		public string songName;

		public Toggle songToggle;

		public string songFileName;

		public void Select(SoundSwtich soundSwtich, int index)
		{
			if (songToggle != null)
			{
				songToggle.isOn = true;
				songToggle.interactable = false;
				soundSwtich.SelectSongByIndex(index);
			}
		}
	}

	public RectTransform textTransform;

	public RectTransform viewportTransform;

	public float scrollSpeed = 50f;

	public bool loop = true;

	public Button songButton;

	public TMP_Text songText;

	public float endXEx = 20f;

	public float waitTimeBeforeReset = 3f;

	public Image backgroundImage;

	public SongInfo[] songs;

	private int currentSongIndex;

	private float startX;

	private float endX;

	private bool isWaitingToReset;

	private float resetTimer;

	protected virtual void Start()
	{
		startX = viewportTransform.rect.width;
		endX = 0f - textTransform.rect.width;
		ResetPosition();
		currentSongIndex = AppGame.Instance.isJingjianghu;
		if (backgroundImage != null)
		{
			backgroundImage.enabled = true;
		}
		if (songs != null && songs.Length != 0 && songText != null)
		{
			songText.SetLocalText(1861, "", songs[currentSongIndex].songName);
			UpdateTogglesState();
		}
		if (songButton != null)
		{
			songButton.onClick.AddListener(OnSongButtonClick);
		}
		DisableAllToggles();
	}

	private void DisableAllToggles()
	{
		if (songs == null)
		{
			return;
		}
		for (int i = 0; i < songs.Length; i++)
		{
			if (songs[i].songToggle != null)
			{
				songs[i].songToggle.interactable = false;
			}
		}
	}

	protected virtual void Update()
	{
		if (isWaitingToReset)
		{
			resetTimer -= Time.unscaledDeltaTime;
			if (resetTimer <= 0f)
			{
				ResetPosition();
				isWaitingToReset = false;
			}
			return;
		}
		textTransform.anchoredPosition += Vector2.left * scrollSpeed * Time.unscaledDeltaTime;
		if (loop && textTransform.anchoredPosition.x <= endX)
		{
			if (waitTimeBeforeReset > 0f)
			{
				isWaitingToReset = true;
				resetTimer = waitTimeBeforeReset;
			}
			else
			{
				ResetPosition();
			}
		}
	}

	private void ResetPosition()
	{
		textTransform.anchoredPosition = new Vector2(startX, textTransform.anchoredPosition.y);
	}

	private void OnSongButtonClick()
	{
		if (songs != null && songs.Length != 0 && !AudioController.IsMusicPaused())
		{
			currentSongIndex = (currentSongIndex + 1) % songs.Length;
			UpdateSongText();
			UpdateTogglesState();
			AudioController.PlayMusic(songs[currentSongIndex].songFileName);
			AppGame.Instance.isJingjianghu = currentSongIndex;
		}
	}

	private void UpdateTogglesState()
	{
		if (songs == null)
		{
			return;
		}
		for (int i = 0; i < songs.Length; i++)
		{
			if (songs[i].songToggle != null)
			{
				songs[i].songToggle.isOn = i == currentSongIndex;
				songs[i].songToggle.interactable = false;
			}
		}
	}

	public void SelectSongByIndex(int index)
	{
		if (songs != null && index >= 0 && index < songs.Length)
		{
			currentSongIndex = index;
			UpdateSongText();
			UpdateTogglesState();
		}
	}

	private void UpdateSongText()
	{
		if (songs != null && currentSongIndex < songs.Length && songText != null)
		{
			songText.SetLocalText(LocalString.playing, songs[currentSongIndex].songName);
			ResetPosition();
			isWaitingToReset = false;
			songText.ForceMeshUpdate();
			Canvas.ForceUpdateCanvases();
			endX = 0f - (textTransform.rect.width + endXEx);
		}
	}

	protected virtual void OnDestroy()
	{
		if (songButton != null)
		{
			songButton.onClick.RemoveListener(OnSongButtonClick);
		}
		if (backgroundImage != null)
		{
			backgroundImage.enabled = false;
		}
	}
}
