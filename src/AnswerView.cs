using System.Collections.Generic;
using SweetPotato;
using UnityEngine.UI;

public class AnswerView : TableForm
{
	public Button[] btn;

	private static int m_selectId;

	public Text txtQuest;

	public Text txtname;

	public RawImage _image;

	public bool mutiAnswer;

	public static List<uint> m_MutiAnswerList = new List<uint>();

	public static uint m_MutiAnswerIndex = 0u;

	public static uint m_MutiAnswerRightCount = 0u;

	public List<AnswerViewSelect> answer = new List<AnswerViewSelect>();

	public static int SelectId => m_selectId;

	protected override void Awake()
	{
		base.Awake();
	}

	public void ShowMutiAnswer(int groupid, int num, int npcid)
	{
		mutiAnswer = true;
		NpcPrototype infoById = NpcPrototype.GetInfoById(npcid);
		int num2 = 0;
		if (infoById != null)
		{
			txtname.text = DataManager.GetStringLangById(infoById.nameId);
			NpcPrototypeBase npcBaseByGuid = NpcPrototypeBase.GetNpcBaseByGuid(npcid);
			if (npcBaseByGuid != null)
			{
				num2 = npcBaseByGuid.modelid;
			}
			else
			{
				npcBaseByGuid = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
				num2 = npcBaseByGuid.modelid;
			}
			RTTManager.Instance.DrawImage(this, _image, num2);
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, RandomQuestion> mTemplate in RandomQuestion.mTemplateList)
		{
			if (mTemplate.Value.groupid == groupid)
			{
				list.Add(mTemplate.Key);
			}
		}
		UnityHelper.shuffle(ref list);
		m_MutiAnswerList.Clear();
		for (int i = 0; i < num && i < list.Count; i++)
		{
			m_MutiAnswerList.Add(list[i]);
		}
		m_MutiAnswerIndex = 0u;
		m_MutiAnswerRightCount = 0u;
		ShowNextMutiAnswer();
	}

	public void ShowNextMutiAnswer()
	{
		if (RandomQuestion.mTemplateList.TryGetValue(m_MutiAnswerList[(int)m_MutiAnswerIndex], out var value))
		{
			answer.Clear();
			answer.Add(new AnswerViewSelect(Stringlang.GetStr(value.answer1), 1));
			answer.Add(new AnswerViewSelect(Stringlang.GetStr(value.answer2), 2));
			answer.Add(new AnswerViewSelect(Stringlang.GetStr(value.answer3), 3));
			answer.Add(new AnswerViewSelect(Stringlang.GetStr(value.answer4), 4));
			txtQuest.text = Stringlang.GetStr(value.question);
			ShowAnswer();
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("ShowNextMutiAnswer:" + m_MutiAnswerList[(int)m_MutiAnswerIndex]);
		}
	}

	public void ShowSingleAnswer(List<int> lstId)
	{
		txtQuest.text = DataManager.GetStringLangById(lstId[0]);
		txtname.text = DataManager.GetStringLangById(lstId[1]);
		int num = 0;
		mutiAnswer = false;
		if (lstId.Count >= 7)
		{
			num = lstId[6];
		}
		if (num == 0)
		{
			DebugManager.ExDebugLogErrorFormat("AnswerView.ShowInfo.guid==0");
			return;
		}
		int num2 = 0;
		if (WorldManager.Instance.IsPlayer(num))
		{
			base.name = WorldManager.Instance.m_PlayerEntity.m_name;
			num2 = 0;
		}
		else
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(num);
			if (infoById == null)
			{
				DebugManager.ExDebugLogErrorFormat("ShowInfo.npcPrototype==null,guid:{0}", num);
				return;
			}
			base.name = DataManager.GetStringLangById(infoById.nameId);
			num2 = NpcPrototypeBase.GetNpcBaseByGuid(num)?.modelid ?? NpcPrototypeBase.mTemplateList[infoById.baseId].modelid;
		}
		RTTManager.Instance.DrawImage(this, _image, num2);
		for (int i = 0; i < 4; i++)
		{
			btn[i].gameObject.SetActive(value: false);
		}
		answer.Clear();
		for (int j = 2; j < lstId.Count - 1; j++)
		{
			answer.Add(new AnswerViewSelect(DataManager.GetStringLangById(lstId[j]), j - 1));
		}
		ShowAnswer();
	}

	public void ShowAnswer()
	{
		if (!AppGame.Instance.debug)
		{
			UnityHelper.shuffle(ref answer);
		}
		for (int i = 0; i < answer.Count; i++)
		{
			btn[i].gameObject.SetActive(value: true);
			btn[i].gameObject.GetComponentInChildren<Text>().text = answer[i].text;
		}
	}

	public void OnDestroy()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ANSWER;
	}

	protected override void OnOpen()
	{
		m_selectId = 0;
		base.OnOpen();
	}

	protected override void OnClose()
	{
		OnClickClose();
	}

	public void OnClickAnswer0()
	{
		ClickAnswer(answer[0].index);
	}

	public void OnClickAnswer1()
	{
		ClickAnswer(answer[1].index);
	}

	public void OnClickAnswer2()
	{
		ClickAnswer(answer[2].index);
	}

	public void OnClickAnswer3()
	{
		ClickAnswer(answer[3].index);
	}

	private void ClickAnswer(int selectId)
	{
		if (mutiAnswer)
		{
			if (selectId == 1)
			{
				m_MutiAnswerRightCount++;
				m_MutiAnswerIndex++;
				if (m_MutiAnswerIndex >= m_MutiAnswerList.Count)
				{
					OnClickClose();
				}
				else
				{
					ShowNextMutiAnswer();
				}
			}
			else
			{
				m_MutiAnswerIndex = (uint)m_MutiAnswerList.Count;
				OnClickClose();
			}
		}
		else
		{
			m_selectId = selectId;
			OnClickClose();
		}
	}

	private void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_ANSWER);
	}
}
