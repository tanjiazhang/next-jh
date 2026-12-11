using System.Collections;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingView : Form
{
	public DOTweenAnimation m_tweenView;

	public DOTweenAnimation m_tweenJoyStick;

	public DOTweenAnimation m_tweenPeiYin;

	public Slider m_soundMusicSlider;

	public Slider m_soundNormalSlider;

	public Slider m_soundVoiceSlider;

	public TextMeshProUGUI m_soundMusicCur;

	public TextMeshProUGUI m_soundNormalCur;

	public TextMeshProUGUI m_soundVoiceCur;

	public GameObject m_High;

	public GameObject m_Middle;

	public GameObject m_Low;

	public GameObject m_HighDiff;

	public GameObject m_MiddleDiff;

	public GameObject m_LowDiff;

	public GameObject m_AutoTidy;

	public GameObject m_Frame30;

	public GameObject m_Frame60;

	private GameSaving.PIC_QUALITY tmpQuality;

	private GameSaving.GAME_DIFF tmpDiff;

	private int tmpFrameLocked;

	private static int pixvalue;

	public Dropdown SetPixs;

	public GameObject fullscreen;

	public GameObject yaogan;

	public static bool isfullscreen = true;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		m_tweenView.gameObject.SetActive(value: true);
		base.gameObject.SetActive(value: true);
		m_soundMusicSlider.value = SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Music").Volume;
		m_soundMusicCur.SetLocalText(((int)(m_soundMusicSlider.value * 100f)).ToString());
		m_soundNormalSlider.value = SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume;
		m_soundNormalCur.SetLocalText(((int)(m_soundNormalSlider.value * 100f)).ToString());
		Refresh();
		m_tweenView.DORestart();
		SetTempQuality(GameSaving.Instance.m_PictureQuality);
		SetTempFrame(GameSaving.Instance.m_FrameLocked);
		SetTempDiff(GameSaving.Instance.m_GameDiff);
		SetAutoTidy(GameSaving.Instance.bagAutoTidy);
		ShowJoyStick();
		ShowPeiYin();
		if (AppGame.Instance.IsPC)
		{
			yaogan.SetActive(value: false);
			fullscreen.SetActive(value: true);
			fullscreen.transform.Find("bg/icon/chooseLow").gameObject.SetActive(isfullscreen);
			SetPixs.gameObject.SetActive(value: true);
			SetPixs.value = pixvalue;
		}
	}

	public void SetFullScreen()
	{
		fullscreen.transform.Find("bg/icon/chooseLow").gameObject.SetActive(!fullscreen.transform.Find("bg/icon/chooseLow").gameObject.activeSelf);
	}

	public void SetPix(int value)
	{
		switch (value)
		{
		case 0:
			Screen.SetResolution(1920, 1080, isfullscreen);
			break;
		case 1:
			Screen.SetResolution(1600, 900, isfullscreen);
			break;
		case 2:
			Screen.SetResolution(1366, 768, isfullscreen);
			break;
		case 3:
			Screen.SetResolution(1280, 720, isfullscreen);
			break;
		}
	}

	protected override void Update()
	{
		base.Update();
		Refresh();
	}

	private void Refresh()
	{
		if (SingletonMonoBehaviour<AudioController>.Instance != null)
		{
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Music").Volume = m_soundMusicSlider.value;
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume = m_soundNormalSlider.value;
			m_soundMusicCur.SetLocalText(((int)(m_soundMusicSlider.value * 100f)).ToString());
			m_soundNormalCur.SetLocalText(((int)(m_soundNormalSlider.value * 100f)).ToString());
			m_soundVoiceCur.SetLocalText(((int)(m_soundVoiceSlider.value * 100f)).ToString());
		}
	}

	public void OnClickClose()
	{
		StartCoroutine(OnCloseRoutine());
	}

	private IEnumerator OnCloseRoutine()
	{
		m_tweenView.DOPlayBackwards();
		yield return new WaitForSeconds(m_tweenView.duration + m_tweenView.delay);
		JoystickView joystickView = MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_JOYSTICK) as JoystickView;
		if (joystickView != null && !joystickView.IsClosed())
		{
			joystickView.ResetPosition();
		}
		Form.SafeClose(FormType.FORM_TYPE_SettingView);
	}

	public void OnClickHigh()
	{
		SetTempQuality(GameSaving.PIC_QUALITY.PQ_HIGH);
	}

	public void OnClickMiddle()
	{
		SetTempQuality(GameSaving.PIC_QUALITY.PQ_MIDDLE);
	}

	public void OnClickLow()
	{
		SetTempQuality(GameSaving.PIC_QUALITY.PQ_LOW);
	}

	public void onClickAutoTidy()
	{
		SetAutoTidy(!GameSaving.Instance.bagAutoTidy);
	}

	public void SetTempQuality(GameSaving.PIC_QUALITY quality)
	{
		tmpQuality = quality;
		if (tmpQuality == GameSaving.PIC_QUALITY.PQ_HIGH)
		{
			m_High.gameObject.SetActive(value: true);
			m_Middle.gameObject.SetActive(value: false);
			m_Low.gameObject.SetActive(value: false);
		}
		else if (tmpQuality == GameSaving.PIC_QUALITY.PQ_MIDDLE)
		{
			m_High.gameObject.SetActive(value: false);
			m_Middle.gameObject.SetActive(value: true);
			m_Low.gameObject.SetActive(value: false);
		}
		else
		{
			m_High.gameObject.SetActive(value: false);
			m_Middle.gameObject.SetActive(value: false);
			m_Low.gameObject.SetActive(value: true);
		}
	}

	public void OnClickDiffJiangHuXiaoZu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU);
	}

	public void OnClickDiffWuLinXinXiu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_WULINXINXIU);
	}

	public void OnClickDiffWuDaoZongShi()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_WUDAOZONGSHI);
	}

	public void OnClickDiffGaiShiBaZhu()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_GAISHIBAZHU);
	}

	public void OnClickDiffDuBuTianXia()
	{
		SetTempDiff(GameSaving.GAME_DIFF.GD_DUBUTIANXIA);
	}

	public void SetTempDiff(GameSaving.GAME_DIFF diff)
	{
		tmpDiff = diff;
	}

	public void OnClickFrame30()
	{
		GameSaving.Instance.m_FrameLocked = 30;
		m_Frame30.gameObject.SetActive(value: true);
		m_Frame60.gameObject.SetActive(value: false);
	}

	public void OnClickFrame60()
	{
		GameSaving.Instance.m_FrameLocked = 60;
		m_Frame30.gameObject.SetActive(value: false);
		m_Frame60.gameObject.SetActive(value: true);
	}

	public void SetTempFrame(int frameLock)
	{
		tmpFrameLocked = frameLock;
		if (tmpFrameLocked == 30)
		{
			m_Frame30.gameObject.SetActive(value: true);
			m_Frame60.gameObject.SetActive(value: false);
		}
		else if (tmpFrameLocked == 60)
		{
			m_Frame30.gameObject.SetActive(value: false);
			m_Frame60.gameObject.SetActive(value: true);
		}
	}

	public void OnClickSaveSetting()
	{
		if ((bool)SingletonMonoBehaviour<AudioController>.DoesInstanceExist())
		{
			if (GameSaving.Instance != null)
			{
				GameSaving.Instance.m_musicVolume = m_soundMusicSlider.value;
			}
			if (GameSaving.Instance != null)
			{
				GameSaving.Instance.m_soundVolume = m_soundNormalSlider.value;
			}
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Music").Volume = (float)GameSaving.Instance.m_musicVolume;
			SingletonMonoBehaviour<AudioController>.Instance._GetCategory("Sfx").Volume = (float)GameSaving.Instance.m_soundVolume;
		}
		if (GameSaving.Instance.m_PictureQuality != tmpQuality)
		{
			AppGame.Instance.SetPictureQuality(tmpQuality);
		}
		GameSaving.Instance.m_PictureQuality = tmpQuality;
		if (GameSaving.Instance.m_FrameLocked != tmpFrameLocked)
		{
			AppGame.Instance.SetFrameLock(tmpFrameLocked);
		}
		if (AppGame.Instance.IsPC)
		{
			isfullscreen = fullscreen.transform.Find("bg/icon/chooseLow").gameObject.activeSelf;
			SetPix(SetPixs.value);
			pixvalue = SetPixs.value;
		}
		GameSaving.Instance.SaveLocalFile();
		OnClickClose();
	}

	public void OnClickJoyStick()
	{
		GameSaving.Instance.m_bShowJoyStickAlways = !GameSaving.Instance.m_bShowJoyStickAlways;
		ShowJoyStick();
	}

	private void ShowJoyStick()
	{
		if (GameSaving.Instance.m_bShowJoyStickAlways)
		{
			m_tweenJoyStick.DORestart();
		}
		else
		{
			m_tweenJoyStick.DOPlayBackwards();
		}
	}

	public void OnClickPeiYin()
	{
		GameSaving.Instance.MbOpenPeiYin = !GameSaving.Instance.MbOpenPeiYin;
		ShowPeiYin();
	}

	public void SetAutoTidy(bool auto)
	{
		m_AutoTidy.SetActive(auto);
		GameSaving.Instance.bagAutoTidy = auto;
	}

	private void ShowPeiYin()
	{
		if (GameSaving.Instance.MbOpenPeiYin)
		{
			m_tweenPeiYin.DORestart();
		}
		else
		{
			m_tweenPeiYin.DOPlayBackwards();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SettingView;
	}
}
