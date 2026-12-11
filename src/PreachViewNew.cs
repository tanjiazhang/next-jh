using System.Collections;
using Excalibur;
using SweetPotato;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PreachViewNew : Form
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

	public static bool success;

	public static bool complete;

	private AttriType attriType;

	private int successCount;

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

	protected override void OnReset()
	{
		base.OnReset();
	}

	public void InitPreach(AttriType attri)
	{
		attriType = attri;
		preaches = Excalibur.Singleton<ArtistrySystem>.Instance.GetPeachesByCount(AttriType.HpMax, (int)attri, 5);
		if (preaches == null)
		{
			Form.SafeClose(GetFormType());
		}
		else
		{
			ExamStart();
		}
	}

	public void InitPreach(AttriType attri, int group)
	{
		attriType = attri;
		preaches = Excalibur.Singleton<ArtistrySystem>.Instance.GetPeachesByCount(attriType, group, 5);
		if (preaches == null)
		{
			Form.SafeClose(GetFormType());
		}
		else
		{
			ExamStart();
		}
	}

	public void ExamStart()
	{
		examTimer = (float)preaches.Length * 20f;
		success = false;
		complete = false;
		StartCoroutine(ExamCounter());
		preachi = 0;
		successCount = 0;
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
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.wrong);
			success = false;
			ExamOver();
		}
		else if (++preachi >= preaches.Length)
		{
			successCount++;
			ExamOver();
		}
		else
		{
			successCount++;
			ShowExam();
			SetProgressText();
		}
	}

	private void Reward()
	{
		if (successCount > 0)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID) as NpcEntity;
			if (!npcEntity.IsUnityNull())
			{
				npcEntity.m_DaTiTime = PlayerQuest.mainQuestTimeSecond;
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(attriType, successCount);
			if (successCount != preaches.Length)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.kexi);
				return;
			}
			success = true;
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.correct2);
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.again);
		}
	}

	private void ExamOver(string tip = "")
	{
		Reward();
		complete = true;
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
