using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementTip : MonoBehaviour
{
	public RectTransform content;

	public TextMeshProUGUI title;

	public AchievementTrigger data;

	public CanvasScaler m_CanvasScaler;

	public RectTransform m_Rect;

	public Button btn_finish;

	public Image img_finish;

	private Dictionary<int, int> rewards = new Dictionary<int, int>();

	private void Awake()
	{
		btn_finish.SetActivate(active: false);
		btn_finish.onClick.AddListener(AddRewards);
		img_finish.SetActivate(active: false);
	}

	public void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
		OnPool();
	}

	private void OnPool()
	{
		for (int num = content.childCount - 1; num >= 0; num--)
		{
			AchievementItemPrefab component = content.GetChild(num).GetComponent<AchievementItemPrefab>();
			AchievementView.Instance.OnEnQueueReward(component);
		}
	}

	public void OnClick(AchievementTrigger achievementTrigger)
	{
		if (achievementTrigger != data)
		{
			data = achievementTrigger;
			OnShow();
		}
		else if (base.gameObject.activeInHierarchy)
		{
			OnHide();
		}
		else
		{
			OnShow();
		}
	}

	public void OnShow()
	{
		base.gameObject.SetActive(value: true);
		OnPool();
		title.SetLocalText(Stringlang.GetStr(data.name));
		rewards = AchievementView.GetRewards(data);
		if (rewards == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> reward in rewards)
		{
			GameObject gameObject = ((AchievementView.Instance.rewardQueue.Count == 0) ? Object.Instantiate(AchievementView.Instance.rewardPrefab.gameObject, content) : AchievementView.Instance.OnDeQueueReward().gameObject);
			gameObject.SetActive(value: true);
			gameObject.transform.SetParent(content);
			gameObject.GetComponent<AchievementItemPrefab>().OnRefresh(reward.Key, reward.Value);
		}
		AchievementView.Instance.CheckFinish(this);
	}

	private void SetMouseFollow()
	{
		Vector2 vector = Input.mousePosition;
		float num = m_CanvasScaler.referenceResolution.x / (float)Screen.width;
		float num2 = m_CanvasScaler.referenceResolution.y / (float)Screen.height;
		m_Rect.anchoredPosition = vector * ((num > num2) ? num : num2) - m_CanvasScaler.referenceResolution / 2f;
		Tools.SetUIInScreen(GetComponent<RectTransform>());
	}

	public void AddRewards()
	{
		img_finish.SetActivate(active: true);
		btn_finish.SetActivate(active: false);
		foreach (KeyValuePair<int, int> reward in rewards)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(reward.Key, reward.Value);
		}
		WorldManager.Instance.m_PlayerEntity.m_AchievementList.Add(data.id);
		AppGame.Instance.OnAchievementComplete(data.id);
		HintUILayer.Instance.PopGetItemMsg(LocalString.gettalentpoint + $"{data.addTalent}");
		HintUILayer.Instance.PopGetItemMsg(LocalString.getinheritpoint + $"{data.inheritPoint}");
		AchievementView.Instance.SetSliderValue();
	}
}
