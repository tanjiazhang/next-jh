using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MenPaiWarTipSlot : UIItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_RemainCount;

	[SerializeField]
	private MenPaiWarTipGrid grid;

	private int m_MainMenPaiId;

	private MenPaiWarInfo WarInfo => Singleton<MenPaiWarManager>.Instance.RealBattle;

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected override void OnReset()
	{
		base.OnReset();
		MenPaiWarTeamInfo itemData = GetItemData<MenPaiWarTeamInfo>();
		if (itemData == null)
		{
			base.gameObject.SetActivate(active: false);
			return;
		}
		base.gameObject.SetActivate(active: true);
		m_MainMenPaiId = itemData.mainMenPaiId;
		txt_Name.SetLocalText(Singleton<MenPaiManager>.Instance.GetMenPaiEntity(itemData.mainMenPaiId).GetMenPaiName());
		RefreshRemainCount();
		RefreshTeamList();
	}

	private void RefreshRemainCount()
	{
		int remainSoldierCount = WarInfo.GetRemainSoldierCount(m_MainMenPaiId);
		int soldierCount = WarInfo.GetSoldierCount(m_MainMenPaiId);
		txt_RemainCount.SetLocalText($"{remainSoldierCount}/{soldierCount}");
	}

	private void RefreshTeamList()
	{
		List<MenPaiSoldierTeamInfo> teamList = WarInfo.GetTeamList(m_MainMenPaiId);
		List<UIItemData> list = new List<UIItemData>();
		foreach (MenPaiSoldierTeamInfo item in teamList)
		{
			MenPaiWarTipTeamInfo menPaiWarTipTeamInfo = new MenPaiWarTipTeamInfo();
			menPaiWarTipTeamInfo.teamInfo = item;
			list.Add(menPaiWarTipTeamInfo);
		}
		grid.DataProvider = list;
		CommonTipView.Instance.RefreshRectTransform(grid.transform as RectTransform);
		CommonTipView.Instance.RefreshRectTransform(CommonTipView.Instance.MenPaiWarTip._Content);
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.OnMenPaiRealWarNpcRefresh)
		{
			if ((int)args.Params[0] == m_MainMenPaiId)
			{
				RefreshRemainCount();
			}
		}
		else if (args.Type == MPETypes.OnMenPaiRealWarTeamRefresh && (int)args.Params[0] == m_MainMenPaiId)
		{
			RefreshTeamList();
			RefreshRemainCount();
		}
		return true;
	}
}
