using System.Collections;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PreachView : Form
{
	[Header("UI Components")]
	public TextMeshProUGUI txt_Counter;

	public TextMeshProUGUI txt_Progress;

	public TextMeshProUGUI txt_Question;

	public Button[] btn_Answers;

	private TextMeshProUGUI[] txt_Answers;

	private ArtistrySystem.PreachItem[] preaches;

	private int preachi;

	private int selecti;

	private float examTimer;

	private const float TIME_PER_PREACH = 20f;

	private UnityAction<bool, string> artistryCall;

	private bool success;

	protected override void Awake()
	{
		base.Awake();
		txt_Answers = new TextMeshProUGUI[btn_Answers.Length];
		for (int i = 0; i < btn_Answers.Length; i++)
		{
			txt_Answers[i] = btn_Answers[i].GetComponentInChildren<TextMeshProUGUI>();
		}
	}

	protected override void Start()
	{
		base.Start();
		btn_Answers[0].onClick.AddListener(SelectTheFirst);
		btn_Answers[1].onClick.AddListener(SelectTheSecond);
		btn_Answers[2].onClick.AddListener(SelectTheThird);
		btn_Answers[3].onClick.AddListener(SelectTheForth);
	}

	public override bool ProcessEscKey()
	{
		if (examTimer > 0f)
		{
			return true;
		}
		return base.ProcessEscKey();
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	public void InitPreach(AttriType attri, int group, UnityAction<bool, string> call)
	{
		preaches = Singleton<ArtistrySystem>.Instance.GetRandomPeaches(attri, group);
		if (preaches == null)
		{
			call?.Invoke(arg0: false, "");
			Form.SafeClose(GetFormType());
			return;
		}
		artistryCall = call;
		if (0.01f * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DatiZhijieHuosheng, 0f) >= Random.value)
		{
			success = true;
			ExamOver(LocalString.jingpei);
		}
		else
		{
			ExamStart();
		}
	}

	public void ExamStart()
	{
		examTimer = (float)preaches.Length * 20f;
		success = true;
		StartCoroutine(ExamCounter());
		preachi = 0;
		ShowExam();
		SetTimerText();
		SetProgressText();
	}

	private void SelectTheFirst()
	{
		selecti = 0;
		OnSelectedAnswer();
	}

	private void SelectTheSecond()
	{
		selecti = 1;
		OnSelectedAnswer();
	}

	private void SelectTheThird()
	{
		selecti = 2;
		OnSelectedAnswer();
	}

	private void SelectTheForth()
	{
		selecti = 3;
		OnSelectedAnswer();
	}

	private void OnSelectedAnswer()
	{
		if (!preaches[preachi].answers[selecti].isanswer)
		{
			success = false;
			ExamOver();
		}
		else if (++preachi >= preaches.Length)
		{
			ExamOver();
		}
		else
		{
			ShowExam();
			SetProgressText();
		}
	}

	private void ExamOver(string tip = "")
	{
		examTimer = 0f;
		artistryCall?.Invoke(success, tip);
		Form.SafeClose(GetFormType());
	}

	private IEnumerator ExamCounter()
	{
		while (examTimer > 0f)
		{
			examTimer -= Time.deltaTime;
			SetTimerText();
			yield return null;
		}
		if (examTimer <= 0f)
		{
			success = false;
			ExamOver();
		}
	}

	private void ShowExam()
	{
		ArtistrySystem.PreachItem preachItem = preaches[preachi];
		txt_Question.SetLocalText(preachItem.question);
		for (int i = 0; i < txt_Answers.Length; i++)
		{
			txt_Answers[i].SetLocalText(preachItem.answers[i].answer);
		}
	}

	private void SetTimerText()
	{
		txt_Counter.SetLocalText(string.Format("{0}s", Mathf.Max(examTimer, 0f).ToString("#0.0")));
	}

	private void SetProgressText()
	{
		txt_Progress.SetLocalText($"{preachi + 1}/{preaches.Length}");
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_PREACH;
	}
}
