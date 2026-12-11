using System;
using SweetPotato;
using TMPro;
using UnityEngine;

public class StealView : Form
{
	public ActionExecuter actionExecuter;

	[Header("偷窃")]
	public StealArtistry steal;

	public TextMeshProUGUI[] txts;

	public static bool Success;

	public static bool Fail;

	public override FormType GetFormType()
	{
		return FormType.FORM_STEAL;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Other);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Other);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Success = false;
		Fail = false;
		WorldManager.Instance.m_TouchInput.moveEnable = false;
		AddEvent();
		OnActicityStartToReset();
	}

	public void SetSpeed(int speed)
	{
		steal.SetSpeed(speed);
	}

	public override bool ProcessEscKey()
	{
		Fail = true;
		return base.ProcessEscKey();
	}

	protected override void OnClose()
	{
		base.OnClose();
		AddEvent(add: false);
		WorldManager.Instance.m_TouchInput.moveEnable = true;
		CommonTipView.Instance?.CloseAllTips();
	}

	private void AddEvent(bool add = true)
	{
		if (add)
		{
			StealArtistry stealArtistry = steal;
			stealArtistry.ontealStart = (Action)Delegate.Combine(stealArtistry.ontealStart, new Action(OnActicityStartToReset));
			StealArtistry stealArtistry2 = steal;
			stealArtistry2.onStealComplete = (Action<bool>)Delegate.Combine(stealArtistry2.onStealComplete, new Action<bool>(OnStealComplete));
			StealArtistry stealArtistry3 = steal;
			stealArtistry3.onStealStateChangeToSlider = (Action<float>)Delegate.Combine(stealArtistry3.onStealStateChangeToSlider, new Action<float>(UpdateSliderState));
			StealArtistry stealArtistry4 = steal;
			stealArtistry4.onCloseView = (Action)Delegate.Combine(stealArtistry4.onCloseView, new Action(CloseView));
			actionExecuter.PrintStateContent(LocalString.stealing);
		}
		else
		{
			StealArtistry stealArtistry5 = steal;
			stealArtistry5.ontealStart = (Action)Delegate.Remove(stealArtistry5.ontealStart, new Action(OnActicityStartToReset));
			StealArtistry stealArtistry6 = steal;
			stealArtistry6.onStealComplete = (Action<bool>)Delegate.Remove(stealArtistry6.onStealComplete, new Action<bool>(OnStealComplete));
			StealArtistry stealArtistry7 = steal;
			stealArtistry7.onStealStateChangeToSlider = (Action<float>)Delegate.Remove(stealArtistry7.onStealStateChangeToSlider, new Action<float>(UpdateSliderState));
			StealArtistry stealArtistry8 = steal;
			stealArtistry8.onCloseView = (Action)Delegate.Remove(stealArtistry8.onCloseView, new Action(CloseView));
		}
	}

	private void CloseView()
	{
		SafeClose();
	}

	protected override void Update()
	{
		base.Update();
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		for (int i = 0; i < txts.Length; i++)
		{
			if (isKey)
			{
				txts[i].SetLocalText(txts[i].text.Replace(LocalString.x, LocalString.space));
			}
			else
			{
				txts[i].SetLocalText(txts[i].text.Replace(LocalString.space, LocalString.x));
			}
		}
	}

	private void UpdateSliderState(float tValue)
	{
		actionExecuter.UpdateSldValue(1f - tValue);
	}

	private void OnStealComplete(bool success)
	{
		Success = success;
		Fail = !success;
		UpdateSliderState(0f);
		actionExecuter.SetActive(steal.IsStealing);
		Close();
	}

	private void OnActicityStartToReset()
	{
		UpdateSliderState(0f);
		actionExecuter.SetActive(steal.IsStealing);
	}
}
