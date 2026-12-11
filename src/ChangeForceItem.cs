using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChangeForceItem : MonoBehaviour
{
	public ChangeForceView forceView;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI num;

	public Image selected;

	public Image bg;

	public Transform timeTrans;

	public TextMeshProUGUI timeText;

	public Sprite[] sprites;

	public bool isSelected;

	public int teamId;

	private bool isHostility;

	private string hostilityColor = "#c9669b";

	private string neutralityColor = "#c7b16b";

	private string friendColor = "#63c461";

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = base.gameObject.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
		orAddComponent.On_MouseClick = OnPointerClick;
	}

	private void Update()
	{
		float remainTime = GetRemainTime();
		if (remainTime > 0f)
		{
			timeTrans.SetActivate(active: true);
			timeText.SetLocalText($"{Mathf.FloorToInt(remainTime / 60f):D2}:{Mathf.FloorToInt(remainTime % 60f):D2}");
		}
		else
		{
			timeTrans.SetActivate(active: false);
		}
	}

	private float GetRemainTime()
	{
		float num = (float)(PlayerQuest.mainQuestTimeSecond - GetLastRefreshTime());
		return Mathf.Max(0f, 300f - num);
	}

	private double GetLastRefreshTime()
	{
		if (GameSaving.Instance.changeForceInfos == null)
		{
			return 0.0;
		}
		foreach (ChangeForceTime changeForceInfo in GameSaving.Instance.changeForceInfos)
		{
			if (changeForceInfo.teamId == teamId)
			{
				return changeForceInfo.lastChangeTime;
			}
		}
		return 0.0;
	}

	public void Init(int data)
	{
		selected.SetActivate(active: false);
		teamId = data;
		isSelected = false;
		isHostility = false;
		string npcTeamName = NpcTeamInfo.GetNpcTeamName(teamId);
		string colorStrAndSetBg = GetColorStrAndSetBg();
		if (!string.IsNullOrEmpty(npcTeamName))
		{
			teamName.SetLocalText($"<color={colorStrAndSetBg}>{npcTeamName}</color>");
		}
		else
		{
			List<long> teamInfo = TeamManager.Instance.GetTeamInfo(teamId);
			if (teamInfo != null)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(teamInfo[0], mbFromUI: true) as NpcEntity;
				teamName.SetLocalText(string.Format(LocalString.team, colorStrAndSetBg, npcEntity.GetNpcName()));
			}
			else
			{
				teamName.SetLocalText(string.Format(LocalString.team, colorStrAndSetBg, ""));
			}
		}
		num.SetLocalText($"<size=36>{TeamManager.Instance.GetTeamMemberCount(teamId)}</size><size=32>{LocalString.man}</size>");
	}

	private string GetColorStrAndSetBg()
	{
		string result;
		if (TeamManager.Instance.IsFriend(WorldManager.Instance.m_PlayerEntity.m_TeamId, teamId))
		{
			result = friendColor;
			bg.sprite = sprites[0];
		}
		else
		{
			isHostility = TeamManager.Instance.IsHostility(WorldManager.Instance.m_PlayerEntity.m_TeamId, teamId);
			isSelected = isHostility;
			if (isHostility)
			{
				result = hostilityColor;
				bg.sprite = sprites[1];
			}
			else
			{
				result = neutralityColor;
				bg.sprite = sprites[0];
			}
		}
		return result;
	}

	private void OnPointerEnter(PointerEventData eventData)
	{
		forceView.ShowDetail(this);
	}

	private void OnPointerExit(PointerEventData eventData)
	{
		forceView.HideDetail();
	}

	private void OnPointerClick(PointerEventData eventData)
	{
		if (timeTrans.gameObject.activeSelf)
		{
			Tools.ShowItemUsedPop(LocalString.noreachrefreshtime);
			return;
		}
		isSelected = !isSelected;
		selected.SetActivate(active: true);
		bg.sprite = sprites[isSelected ? 1 : 0];
	}

	public bool IsChanged()
	{
		return isHostility != isSelected;
	}
}
