using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MultipleArmySelectedPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_Name;

	public TeamSoldierSlot slotPre;

	public Transform gridTrans;

	private List<TeamSoldierSlot> slotList = new List<TeamSoldierSlot>();

	private Dictionary<long, TeamSoldierSlot> showedSlot = new Dictionary<long, TeamSoldierSlot>();

	public void OpenPanel()
	{
		base.gameObject.SetActive(value: true);
		txt_Name.SetLocalText(Stringlang.GetStr(MapAreaShiLiPrototype.GetInfoByID(WorldManager.Instance.m_PlayerEntity.GetMenPai().MainMenPaiId).name));
	}

	public void AddNpcCursor(MenPaiSoldierTeamInfo teamInfo)
	{
		if (!showedSlot.ContainsKey(teamInfo.MainNpcId))
		{
			TeamSoldierSlot slot = GetSlot();
			slot.InitSlot(teamInfo.SelfMenPai, teamInfo.MainNpcId, interactable: false);
			slotList.Add(slot);
			showedSlot.Add(teamInfo.MainNpcId, slot);
		}
	}

	public void RemoveNpcCursor(MenPaiSoldierTeamInfo teamInfo)
	{
		if (showedSlot.ContainsKey(teamInfo.MainNpcId))
		{
			showedSlot[teamInfo.MainNpcId].HideSlot();
			showedSlot.Remove(teamInfo.MainNpcId);
		}
	}

	public void ClosePanel()
	{
		for (int i = 0; i < slotList.Count; i++)
		{
			slotList[i].HideSlot();
		}
		base.gameObject.SetActive(value: false);
		showedSlot.Clear();
	}

	private TeamSoldierSlot GetSlot()
	{
		for (int i = 0; i < slotList.Count; i++)
		{
			if (!slotList[i].IsActive)
			{
				return slotList[i];
			}
		}
		TeamSoldierSlot teamSoldierSlot = Object.Instantiate(slotPre, gridTrans);
		slotList.Add(teamSoldierSlot);
		return teamSoldierSlot;
	}
}
