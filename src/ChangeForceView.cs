using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeForceView : Form
{
	public TextMeshProUGUI areaTitle;

	public Button btn_ok;

	public Button btn_cancel;

	public Transform teamContent;

	public RectTransform teamContentPrefab;

	public Transform detailContent;

	public Transform detailContentPrefab;

	public Sprite[] jingjieImgs;

	private List<ChangeForceItem> forceItems;

	private Dictionary<int, int> jingjieDic;

	protected override void Awake()
	{
		base.Awake();
		RefreshTeam();
		HideDetail();
		btn_ok.onClick.AddListener(delegate
		{
			ChangeForce();
			OnClickClose();
		});
		btn_cancel.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		teamContentPrefab.SetActivate(active: false);
		detailContentPrefab.SetActivate(active: false);
		areaTitle.SetLocalText("");
		if (PlayerController.Instance != null)
		{
			Vector3 position = PlayerController.Instance.gameObject.transform.position;
			_ = $"{position.x:F0},{position.z:F0}";
			string posAreaName = MapManager.Instance.GetPosAreaName(new Vector3(position.x, position.y, position.z));
			areaTitle.SetLocalText(LocalString.curarea + $"{posAreaName}");
		}
	}

	private new void OnEnable()
	{
	}

	private new void OnDisable()
	{
	}

	private void ChangeForce()
	{
		if (forceItems == null)
		{
			return;
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_IsInCombat)
		{
			Tools.ShowItemUsedPop(LocalString.changeforce);
			return;
		}
		for (int i = 0; i < forceItems.Count; i++)
		{
			if (forceItems[i].IsChanged())
			{
				if (forceItems[i].isSelected)
				{
					TeamManager.Instance.TurnNeutrality2Hostility(forceItems[i].teamId);
				}
				else
				{
					TeamManager.Instance.TurnHostility2Neutrality(forceItems[i].teamId);
				}
				RefreshChangeTime(forceItems[i].teamId);
			}
		}
	}

	private void RefreshChangeTime(int teamId)
	{
		if (GameSaving.Instance.changeForceInfos == null)
		{
			GameSaving.Instance.changeForceInfos = new List<ChangeForceTime>();
		}
		foreach (ChangeForceTime changeForceInfo in GameSaving.Instance.changeForceInfos)
		{
			if (changeForceInfo.teamId == teamId)
			{
				changeForceInfo.lastChangeTime = PlayerQuest.mainQuestTimeSecond;
				return;
			}
		}
		GameSaving.Instance.changeForceInfos.Add(new ChangeForceTime
		{
			teamId = teamId,
			lastChangeTime = PlayerQuest.mainQuestTimeSecond
		});
	}

	private void RefreshTeam()
	{
		List<int> neutralityInfo = TeamManager.Instance.GetNeutralityInfo();
		if (neutralityInfo != null)
		{
			forceItems = new List<ChangeForceItem>();
			for (int i = 0; i < neutralityInfo.Count; i++)
			{
				ChangeForceItem component = Object.Instantiate(teamContentPrefab, teamContent, worldPositionStays: false).GetComponent<ChangeForceItem>();
				component.forceView = this;
				component.Init(neutralityInfo[i]);
				forceItems.Add(component);
			}
		}
	}

	public void HideDetail()
	{
		detailContent.SetActivate(active: false);
	}

	public void ShowDetail(ChangeForceItem forceItem)
	{
		List<long> teamInfo = TeamManager.Instance.GetTeamInfo(forceItem.teamId);
		if (teamInfo != null)
		{
			detailContent.SetActivate(active: true);
			for (int i = 0; i < detailContent.childCount; i++)
			{
				detailContent.GetChild(i).SetActivate(active: false);
			}
			jingjieDic = new Dictionary<int, int>();
			for (int j = 0; j < 13; j++)
			{
				jingjieDic.TryAdd(j, 0);
			}
			for (int k = 0; k < teamInfo.Count; k++)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(teamInfo[k], mbFromUI: true) as NpcEntity;
				jingjieDic[npcEntity.jingjieGangLevel]++;
			}
			int num = 0;
			foreach (KeyValuePair<int, int> item in jingjieDic)
			{
				if (item.Value != 0)
				{
					Transform child = GetChild(num);
					child.SetActivate(active: true);
					child.FindChildCustom<Image>("jingjie").sprite = jingjieImgs[item.Key];
					child.FindChildCustom<TextMeshProUGUI>("num").SetLocalText(item.Value + LocalString.man);
					num++;
				}
			}
			detailContent.GetComponent<RectTransform>().anchoredPosition = forceItem.GetComponent<Transform>().localPosition + new Vector3(-240f, 240f);
		}
		else
		{
			detailContent.SetActivate(active: false);
		}
	}

	private Transform GetChild(int index)
	{
		if (index < detailContent.childCount)
		{
			return detailContent.GetChild(index);
		}
		return Object.Instantiate(detailContentPrefab, detailContent, worldPositionStays: false);
	}

	public void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
	}
}
