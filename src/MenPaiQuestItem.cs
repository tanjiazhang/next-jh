using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiQuestItem : MonoBehaviour
{
	public MenPaiQuest quest;

	public TextMeshProUGUI txt_Title;

	public Button btn_Select;

	public Image select;

	public GameObject[] levelList;

	public GameObject[] tipList;

	private void Awake()
	{
		btn_Select.onClick.AddListener(OnClick);
	}

	public void OnInit(MenPaiQuest data)
	{
		base.gameObject.SetActivate(active: true);
		quest = data;
		OnRefresh();
	}

	public void OnRefresh()
	{
		txt_Title.SetLocalText(Stringlang.GetStr(quest.GetProtype().name));
		for (int i = 0; i < levelList.Length; i++)
		{
			levelList[i].SetActivate(i <= quest.GetProtype().difficulty);
		}
		if (quest.GetCurState() == MenPaiQuestState.进行中)
		{
			tipList[0].SetActivate(active: true);
			tipList[1].SetActivate(active: false);
		}
		else if (quest.GetCurState() == MenPaiQuestState.已完成)
		{
			tipList[0].SetActivate(active: false);
			tipList[1].SetActivate(active: true);
		}
		else
		{
			tipList[0].SetActivate(active: false);
			tipList[1].SetActivate(active: false);
		}
	}

	public void OnSelect()
	{
		select.SetActivate(active: true);
	}

	public void UnSelect()
	{
		select.SetActivate(active: false);
	}

	public void OnClick()
	{
		MenPaiView.Instance.RefreshDesc(this);
	}
}
