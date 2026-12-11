using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementPrefab : MonoBehaviour
{
	public AchievementItem m_group;

	public TextMeshProUGUI index;

	public TextMeshProUGUI title;

	public TextMeshProUGUI conditionDes;

	public TextMeshProUGUI planDes;

	public TextMeshProUGUI youlivalue;

	public AchievementTrigger data;

	public RectTransform content;

	public Button btn_finish;

	public Image img_finish;

	private Dictionary<int, int> rewards = new Dictionary<int, int>();

	private bool isfinish;

	public TextMeshProUGUI txt_Des;

	private void Awake()
	{
		btn_finish.SetActivate(active: false);
		btn_finish.onClick.AddListener(AddRewards);
		img_finish.SetActivate(active: false);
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

	private void Clear()
	{
		rewards?.Clear();
	}

	public void OnInit(AchievementTrigger achievementTrigger, AchievementItem group)
	{
		this.SetActivate(active: true);
		m_group = group;
		OnPool();
		Clear();
		data = achievementTrigger;
		index.SetLocalText(LocalString.stage + Tools.NumberToChinese(data.index));
		title.SetLocalText(Stringlang.GetStr(data.name));
		conditionDes.SetLocalText(Stringlang.GetStr(data.lockdes));
		txt_Des.SetLocalText(Stringlang.GetStr(data.des));
		youlivalue.SetLocalText(data.value1.ToString());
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
		isfinish = AchievementView.Instance.CheckFinish(this);
		planDes.SetActivate(!AchievementView.Instance.isMainView);
		planDes.SetLocalText(GetStrDes());
	}

	public string GetStrDes()
	{
		string[] array = new string[2];
		string[] array2 = data.plandes.Split("/");
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].Contains("attri"))
			{
				array[i] = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult((AttriType)int.Parse(array2[i].Split("|")[1])).ToString();
			}
			else if (array2[i].Contains("killcount"))
			{
				array[i] = WorldManager.Instance.m_PlayerEntity.m_KilledNpcCount.ToString();
			}
			else if (array2[i].Contains("shopcount"))
			{
				int.TryParse(data.value3, out var result);
				if (!WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.ContainsKey(result))
				{
					array[i] = "0";
				}
				else
				{
					array[i] = WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic[result].ToString();
				}
			}
			else if (array2[i].Contains("lifecount"))
			{
				int.TryParse(data.value3, out var result2);
				if (!WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes.ContainsKey(result2))
				{
					array[i] = "0";
				}
				else
				{
					array[i] = WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes[result2].ToString();
				}
			}
			else if (array2[i].Contains("value1"))
			{
				array[i] = data.value1.ToString();
			}
			else if (array2[i].Contains("value2"))
			{
				array[i] = data.value2;
			}
		}
		if (array2.Length <= 1)
		{
			array = new string[2]
			{
				isfinish ? "1" : "0",
				"1"
			};
		}
		return string.Join("/", array);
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
		WorldManager.Instance.m_PlayerEntity.m_AchievementYouli += data.value1;
		HintUILayer.Instance.PopGetItemMsg(LocalString.gettalentpoint + $"{data.addTalent}");
		HintUILayer.Instance.PopGetItemMsg(LocalString.getinheritpoint + $"{data.inheritPoint}");
		AppGame.Instance.OnAchievementComplete(data.id);
		GameSaving.Instance.SaveLocalFile();
		AchievementView.Instance.SetSliderValue();
		if (!m_group.CheckFinish())
		{
			AchievementView.Instance.RewardRed(data.type);
		}
		m_group.RefreshCount();
		AchievementView.Instance.CheckChengHao();
		if (!data.steamAPIName.Equals(string.Empty))
		{
			if (AppGame.Instance.m_IsSteamTest)
			{
				AchievementSteam.SetAchiByName(data.steamAPIName);
			}
			else if (AppGame.Instance.m_IsHey)
			{
				HeyboxUnityClient.Instance.UnlockAchievement(data.steamAPIName);
			}
			if (JHTapSDK.Instance != null)
			{
				JHTapSDK.Instance.UnlockAchievement(data.steamAPIName);
			}
		}
	}
}
