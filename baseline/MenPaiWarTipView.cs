using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class MenPaiWarTipView : MonoBehaviour
{
	public RectTransform _Content;

	public MenPaiWarTipGrid grid;

	private float refreshTime;

	private MenPaiWarInfo _Info => Singleton<MenPaiWarManager>.Instance.RealBattle;

	private void Awake()
	{
		OnHide();
	}

	public void ShowTipView()
	{
		if (Singleton<MenPaiWarManager>.Instance.RealBattle != null)
		{
			base.gameObject.SetActivate(active: true);
			RefreshTipView();
		}
	}

	public void RefreshTipView()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in Singleton<MenPaiWarManager>.Instance.RealBattle.m_ShiLiSoldierTeamDict)
		{
			MenPaiWarTeamInfo menPaiWarTeamInfo = new MenPaiWarTeamInfo();
			menPaiWarTeamInfo.mainMenPaiId = item.Key;
			list.Add(menPaiWarTeamInfo);
		}
		grid.DataProvider = list;
		CommonTipView.Instance.RefreshRectTransform(_Content);
	}

	private void Update()
	{
		refreshTime -= Time.deltaTime;
		if (refreshTime < 0f)
		{
			_Info.RealBattleUpdate(byTime: true);
			refreshTime = 5f;
		}
	}

	public void OnHide()
	{
		base.gameObject.SetActivate(active: false);
	}
}
