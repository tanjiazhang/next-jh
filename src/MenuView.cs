using System.Collections;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MenuView : Form
{
	public DOTweenAnimation m_tweenMenuView;

	public RectTransform m_part;

	public TextMeshProUGUI m_PQ_text;

	public GameObject tips;

	public GameObject showtipsbtn;

	public GameObject exitbtn;

	public bool ismove;

	protected override void Awake()
	{
		base.Awake();
		exitbtn.SetActive(AppGame.Instance != null && AppGame.Instance.IsPC);
		m_tweenMenuView.onComplete.AddListener(delegate
		{
			ismove = false;
		});
	}

	protected override void OnOpen()
	{
		m_tweenMenuView.gameObject.SetActive(value: true);
		base.gameObject.SetActive(value: true);
		m_tweenMenuView.DORestart();
		if (m_PQ_text != null)
		{
			if (!GameSaving.Instance.m_bIsHighP)
			{
				m_PQ_text.SetLocalText(LocalString.openshaoji);
			}
			else
			{
				m_PQ_text.SetLocalText(LocalString.closeshaoji);
			}
		}
		WorldManager.Instance.FreezeTime();
	}

	protected override void OnClose()
	{
		base.OnClose();
		WorldManager.Instance.UnFreezeTime();
	}

	protected override void Update()
	{
		base.Update();
	}

	public void OnClickClose()
	{
		if (!ismove)
		{
			StartCoroutine(OnCloseRoutine());
		}
	}

	private IEnumerator OnCloseRoutine()
	{
		m_tweenMenuView.DOPlayBackwards();
		ismove = true;
		MainUILayer.Instance.StackComLayer.Pop();
		yield return new WaitForSeconds(m_tweenMenuView.duration + m_tweenMenuView.delay);
		MainView mainView = FormManager.Instance.FindStack("MainView") as MainView;
		if (mainView != null && mainView._MapPart != null)
		{
			mainView._MapPart.SetActive(value: true);
		}
		ismove = false;
		Close();
	}

	public void OnClickBackGame()
	{
		OnClickClose();
	}

	public void OnClickBackMain()
	{
		OnClickClose();
		AppGame.Instance.BeginGame();
	}

	public void OnClickSave()
	{
		if (AppGame.Instance.IsSaveableNow())
		{
			OnClickClose();
			FileView obj = MainUILayer.Instance.PushForm("FileView") as FileView;
			obj.Show(isLoad: false);
			obj.HasChecked();
		}
	}

	public void OnClickAnJian()
	{
		OnClickClose();
		MainUILayer.Instance.PushForm("InputView");
	}

	public void OnClickSeting()
	{
		OnClickClose();
		MainUILayer.Instance.PushForm("SettingView");
	}

	public void OnClickRead()
	{
		if (FormManager.Instance.Find("MenuView") as MenuView != null)
		{
			OnClickClose();
		}
		(MainUILayer.Instance.PushForm("FileView") as FileView).Show(isLoad: true);
	}

	public void OnClickJieShao()
	{
		if (FormManager.Instance.Find("SystemIntroduceView") as SystemIntroduceView != null)
		{
			OnClickClose();
		}
		MainUILayer.Instance.PushForm("SystemIntroduceView");
	}

	public void OnButtonExit()
	{
		AppGame.Instance.RequestExitGame();
	}

	public void OnclickShowTips()
	{
		tips.SetActive(value: true);
	}

	public void OnclickCloseTips()
	{
		tips.SetActive(value: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MenuView;
	}
}
