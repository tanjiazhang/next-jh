using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AchievementTitleItem : MonoBehaviour
{
	public Image img_bg;

	public Image img_select;

	public Image img_selectLight;

	public Image img_redPoint;

	public Image img_finish;

	public TextMeshProUGUI txt_Title;

	public Sprite[] sp_bg;

	public Sprite[] sp_select;

	public Sprite[] sp_light;

	public TextMeshProUGUI countText;

	private bool hasFinish;

	private bool allFinish;

	public List<AchievementTrigger> m_achievementTrigger;

	private int finishCount;

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowTip;
		orAddComponent.On_MouseOut = OnHideTip;
		orAddComponent.On_MouseClick = OnClickTip;
		img_select.SetActivate(active: false);
		img_selectLight.SetActivate(active: false);
	}

	private void OnClickTip(PointerEventData obj)
	{
		AchievementView.Instance.OnRefresh(m_achievementTrigger[0].group);
	}

	private void OnShowTip(PointerEventData obj)
	{
		img_select.SetActivate(active: true);
		img_selectLight.SetActivate(active: true);
	}

	private void OnHideTip(PointerEventData obj)
	{
		img_select.SetActivate(active: false);
		img_selectLight.SetActivate(active: false);
	}

	public void OnInit(List<AchievementTrigger> list)
	{
		m_achievementTrigger = list;
		hasFinish = CheckFinish();
		this.SetActivate(active: true);
		if (countText != null)
		{
			countText.SetLocalText($"{finishCount}/{m_achievementTrigger.Count}");
		}
		img_select.sprite = sp_select[(!hasFinish && !allFinish) ? 1 : 0];
		img_bg.sprite = sp_bg[(!hasFinish && !allFinish) ? 1 : 0];
		img_selectLight.sprite = sp_light[(!hasFinish && !allFinish) ? 1 : 0];
		txt_Title.SetLocalText(Stringlang.GetStr(m_achievementTrigger[m_achievementTrigger.Count - 1].name));
		img_finish.SetActivate(allFinish);
	}

	public bool CheckFinish()
	{
		allFinish = false;
		img_redPoint.SetActivate(active: false);
		finishCount = 0;
		bool result = false;
		for (int i = 0; i < m_achievementTrigger.Count; i++)
		{
			if (AchievementView.Instance.CheckFinish(m_achievementTrigger[i]) == 1)
			{
				img_redPoint.SetActivate(active: true);
				result = true;
			}
			else if (AchievementView.Instance.CheckFinish(m_achievementTrigger[i]) == 2)
			{
				finishCount++;
			}
		}
		if (finishCount >= m_achievementTrigger.Count)
		{
			allFinish = true;
		}
		return result;
	}
}
