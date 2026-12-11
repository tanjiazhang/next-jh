using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ArmyInfoPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_ShiLiName;

	public Image icon;

	public TextMeshProUGUI txt_ZhuJiang;

	public TextMeshProUGUI txt_ShiQi;

	public Image fill_ShiQi;

	public TextMeshProUGUI txt_YaoLiang;

	public TextMeshProUGUI txt_Realm;

	public TextMeshProUGUI txt_State;

	public LayoutGroup fuJiangLayout;

	public GameObject fuJiangPre;

	private MenPaiSoldierTeamInfo m_TeamInfo;

	private List<FuJiangSlot> slots = new List<FuJiangSlot>();

	public void OpenPanel(MenPaiEntity menPai, long mainNpcId)
	{
		base.gameObject.SetActivate(active: true);
		fuJiangPre.SetActivate(active: false);
		m_TeamInfo = menPai.GetSoldierTeamByMainNpc(mainNpcId);
		txt_ShiLiName.SetLocalText(menPai.m_MenPaiProptype.name);
		HideAllSlots();
		NpcEntity mainNpc = m_TeamInfo.MainNpc;
		if (mainNpc == null)
		{
			return;
		}
		icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, mainNpc.GetHeadIcon().ToString());
		txt_ZhuJiang.SetLocalText(mainNpc.GetNpcName());
		string text = LocalString.jingjieName_14;
		if (mainNpc.jingjieGangLevel > 0)
		{
			text = LocalStringArray.JingJieMiaoShu[mainNpc.jingjieGangLevel - 1];
		}
		txt_Realm.SetLocalText(text);
		txt_Realm.color = Tools.GetRealmColor(mainNpc.jingjieGangLevel);
		txt_ShiQi.SetLocalText("100");
		fill_ShiQi.fillAmount = 1f;
		txt_YaoLiang.SetLocalText(m_TeamInfo.Food.ToString());
		foreach (long item in m_TeamInfo.GetAllNpc())
		{
			if (item != m_TeamInfo.MainNpcId)
			{
				GetSlot().InitSlot(item);
			}
		}
		RefreshPanel();
	}

	public void RefreshPanel()
	{
		string text = LocalString.soldierstandby;
		string arg = ((m_TeamInfo.TargetMenPai == null) ? string.Empty : m_TeamInfo.TargetMenPai.m_MenPaiProptype.name);
		switch (m_TeamInfo.SoldierState)
		{
		case MenPaiSoldierState.移动:
			text = LocalString.soldiermove;
			break;
		case MenPaiSoldierState.行军:
			text = string.Format(LocalString.soldiermarch, arg);
			break;
		case MenPaiSoldierState.战斗:
			text = ((!m_TeamInfo.IsBattlePrepare()) ? LocalString.soldierbattle : LocalString.soldierprepare);
			break;
		case MenPaiSoldierState.驻守:
			text = string.Format(LocalString.soldierguard, arg);
			break;
		case MenPaiSoldierState.支援:
			text = string.Format(LocalString.soldiersupport, arg);
			break;
		}
		txt_State.SetLocalText(text);
	}

	public void ClosePanel()
	{
		m_TeamInfo = null;
		base.gameObject.SetActivate(active: false);
	}

	private void HideAllSlots()
	{
		for (int i = 0; i < slots.Count; i++)
		{
			slots[i].HideSlot();
		}
	}

	private FuJiangSlot GetSlot()
	{
		FuJiangSlot fuJiangSlot = null;
		for (int i = 0; i < slots.Count; i++)
		{
			if (!slots[i].isActive)
			{
				fuJiangSlot = slots[i];
				break;
			}
		}
		if (fuJiangSlot == null)
		{
			fuJiangSlot = Object.Instantiate(fuJiangPre, fuJiangLayout.transform).GetComponent<FuJiangSlot>();
		}
		slots.Add(fuJiangSlot);
		return fuJiangSlot;
	}
}
