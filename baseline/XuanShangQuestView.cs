using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class XuanShangQuestView : Form
{
	[Serializable]
	public struct QuestData
	{
		public GameObject gb;

		public Text textDesc;

		public Text textState;

		public GameObject selecteIcon;

		public Image slNoImage;
	}

	private List<QuestPrototype> questList;

	public QuestData[] m_QuestData = new QuestData[3];

	public Image titleImage;

	public Image lineImage;

	private int m_pageIndex;

	private int id0;

	private int id1;

	private int id2;

	private static Color staticColor = new Color(29f, 103f, 48f, 255f) / 255f;

	public List<QuestPrototype> QuestList
	{
		set
		{
			questList = value;
			questList.Sort(Compare);
			Dirty(isRightNow: true);
		}
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		m_pageIndex = 0;
		base.OnOpen();
		MPEventManager.Instance.AddNewEvent(MPETypes.HIDE_MAINVIEW_GBMAP);
		titleImage.color = Color.white;
		lineImage.color = Color.white;
	}

	protected override void OnReset()
	{
		base.OnReset();
		ShowQuestInfo();
	}

	private void ShowQuestInfo()
	{
		if (questList != null)
		{
			id0 = m_pageIndex * 3;
			id1 = id0 + 1;
			id2 = id0 + 2;
			ShowDetail(id0, 0);
			ShowDetail(id1, 1);
			ShowDetail(id2, 2);
		}
	}

	private void ShowDetail(int index, int id1)
	{
		if (index < questList.Count)
		{
			m_QuestData[id1].gb.SetActive(value: true);
			m_QuestData[id1].textDesc.text = QuestPrototype.GetDescStr(questList[index]);
			m_QuestData[id1].selecteIcon.SetActive(value: false);
			m_QuestData[id1].selecteIcon.GetComponent<Image>().color = Color.white;
			m_QuestData[id1].slNoImage.color = Color.white;
		}
		else
		{
			m_QuestData[id1].gb.SetActive(value: false);
		}
	}

	public void OnClickPre()
	{
		if (m_pageIndex > 0)
		{
			m_pageIndex--;
			Dirty(isRightNow: true);
		}
	}

	public void OnClickNext()
	{
		if (questList.Count > 0 && m_pageIndex < (questList.Count - 1) / 3)
		{
			m_pageIndex++;
			Dirty(isRightNow: true);
		}
	}

	public void OnClickBtn0()
	{
		OnClickBtn(0);
	}

	private void OnClickBtn(int id)
	{
		id = m_pageIndex * 3 + id;
		Dirty(isRightNow: true);
	}

	public void OnClickBtn1()
	{
		OnClickBtn(1);
	}

	public void OnClickBtn2()
	{
		OnClickBtn(2);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_XUANSHANG_QUEST;
	}

	public void OnClickClose()
	{
		WorldManager.Instance.ShowMapAndTouch(mbShow: true);
		Form.SafeClose(FormType.FORM_TYPE_XUANSHANG_QUEST);
	}

	private int Compare(QuestPrototype a, QuestPrototype b)
	{
		if (a.Id <= b.Id)
		{
			return -1;
		}
		return 1;
	}
}
