using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.Events;

public class MiniFuncView : Form
{
	public CanvasGroup cg_FadeObj;

	[SerializeField]
	[Range(0.25f, 5f)]
	private float transitionTime = 0.5f;

	private float transitionTimer;

	private float stayTime;

	private float stayTimer;

	private bool spriteChanged;

	private bool fading;

	private bool fadeinComplete;

	private int index;

	private bool callInvoked;

	private List<UnityAction> calls;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Update()
	{
		base.Update();
		if (!fading)
		{
			return;
		}
		if (!fadeinComplete)
		{
			transitionTimer += Time.deltaTime;
		}
		else
		{
			transitionTimer -= Time.deltaTime;
		}
		float alpha = Mathf.Clamp01(transitionTimer / transitionTime);
		cg_FadeObj.alpha = alpha;
		if (cg_FadeObj.alpha >= 1f)
		{
			stayTimer += Time.deltaTime;
			if (stayTimer >= stayTime)
			{
				fadeinComplete = true;
			}
			if (!spriteChanged)
			{
				spriteChanged = true;
				ChangeSprite();
			}
			if (!callInvoked)
			{
				callInvoked = true;
				for (int i = 0; i < calls.Count; i++)
				{
					calls[i]?.Invoke();
				}
			}
		}
		if (cg_FadeObj.alpha <= 0f)
		{
			fading = false;
			Form.SafeClose(GetFormType());
		}
	}

	public void InitTransition(int index, bool transition, float stayTime = 0f, List<UnityAction> calls = null)
	{
		this.index = index;
		transitionTimer = 0f;
		cg_FadeObj.alpha = 0f;
		stayTimer = 0f;
		this.stayTime = Mathf.Abs(stayTime);
		spriteChanged = false;
		callInvoked = false;
		this.calls = calls;
		if (transition)
		{
			fading = true;
			fadeinComplete = false;
			return;
		}
		for (int i = 0; i < calls.Count; i++)
		{
			calls[i]?.Invoke();
		}
		ChangeSprite();
		Form.SafeClose(GetFormType());
	}

	private void ChangeSprite()
	{
		if (MainView.instance != null)
		{
			MainView.instance.ChangeSprite(index);
		}
	}

	public void StartFadeIn()
	{
		cg_FadeObj.alpha = 0f;
		transitionTimer = 0f;
		StartCoroutine(FadeIn());
	}

	private IEnumerator FadeIn()
	{
		while (cg_FadeObj.alpha < 1f)
		{
			transitionTimer += Time.deltaTime;
			cg_FadeObj.alpha = Mathf.Clamp01(transitionTimer / transitionTime);
			yield return null;
		}
	}

	public void StartFadeOut()
	{
		cg_FadeObj.alpha = 1f;
		transitionTimer = transitionTime;
		StartCoroutine(FadeOut());
	}

	private IEnumerator FadeOut()
	{
		while (cg_FadeObj.alpha > 0f)
		{
			transitionTimer -= Time.deltaTime;
			cg_FadeObj.alpha = Mathf.Clamp01(transitionTimer / transitionTime);
			yield return null;
		}
		Form.SafeClose(GetFormType());
	}

	public float GetAlpha()
	{
		return cg_FadeObj.alpha;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MINI;
	}
}
