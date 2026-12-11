using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class WarInfoPanel : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_Title;

	public TeamSoldierSlot slotPre;

	public Transform gridTrans;

	private RectTransform selfRect;

	private RectTransform followRect;

	private int warMenPaiId = -1;

	private TeamSoldierSlot m_SelectSlot;

	private List<TeamSoldierSlot> slotList = new List<TeamSoldierSlot>();

	private void Awake()
	{
		selfRect = GetComponent<RectTransform>();
		PointerInOutComponnet orAddComponent = base.transform.Find("ScrollView").GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			MapViewNew.Instance.m_IsHoverWarInfo = true;
		};
		orAddComponent.On_MouseOut = delegate
		{
			MapViewNew.Instance.m_IsHoverWarInfo = false;
		};
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void Update()
	{
		selfRect.anchoredPosition = followRect.anchoredPosition + Vector2.up * (followRect.rect.height / 2f + 20f);
	}

	public void OpenPanel(RectTransform rect, MenPaiWarInfo warInfo)
	{
		base.gameObject.SetActivate(active: true);
		warMenPaiId = warInfo.DefenderMenPaiId;
		RefreshTitle(warInfo);
		RefreshSlot(warInfo);
		followRect = rect;
		selfRect.anchoredPosition = followRect.anchoredPosition + Vector2.up * (followRect.rect.height / 2f + 20f);
	}

	private void RefreshTitle(MenPaiWarInfo warInfo)
	{
		if (warInfo.IsOneOnOne)
		{
			if (warInfo.IsInRealBattle)
			{
				txt_Title.SetLocalText(LocalString.oneononebattle);
			}
			else
			{
				txt_Title.SetLocalText(LocalString.oneononeprepare);
			}
		}
		else
		{
			txt_Title.SetLocalText(LocalString.onbattle);
		}
	}

	private void RefreshSlot(MenPaiWarInfo warInfo)
	{
		HideAllSlot();
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in warInfo.m_ShiLiSoldierTeamDict)
		{
			foreach (MenPaiSoldierTeamInfo item2 in item.Value)
			{
				GetSlot().InitSlot(item2.SelfMenPai, item2.MainNpcId);
			}
		}
	}

	public void ClosePanel()
	{
		followRect = null;
		HideAllSlot();
		if (m_SelectSlot != null)
		{
			m_SelectSlot = null;
			MapViewNew.Instance.HideArmyPanel();
		}
		warMenPaiId = -1;
		MapViewNew.Instance.m_IsHoverWarInfo = false;
		base.gameObject.SetActivate(active: false);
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
		TeamSoldierSlot teamSoldierSlot = UnityEngine.Object.Instantiate(slotPre, gridTrans);
		slotList.Add(teamSoldierSlot);
		return teamSoldierSlot;
	}

	private void HideAllSlot()
	{
		for (int i = 0; i < slotList.Count; i++)
		{
			slotList[i].HideSlot();
		}
	}

	public void SelectSlot(TeamSoldierSlot slot)
	{
		if (m_SelectSlot != null)
		{
			m_SelectSlot.UnSelected();
		}
		m_SelectSlot = slot;
		MapViewNew.Instance.m_ShiLiInfo.ShowArmyPanelWithoutIteractBtn(slot.m_MenPai, slot.m_MainNpcId);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.OnMenPaiWarTeamChange)
		{
			int num = (int)args.Params[0];
			if (num == warMenPaiId)
			{
				MenPaiWarInfo curWarInfo = Singleton<MenPaiWarManager>.Instance.GetCurWarInfo(num);
				RefreshTitle(curWarInfo);
				int num2 = (int)args.Params[1];
				if (num2 == -1)
				{
					RefreshSlot(curWarInfo);
				}
				else
				{
					MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(num2);
					long mainNpcId = (long)args.Params[2];
					GetSlot().InitSlot(menPaiEntity, mainNpcId);
				}
			}
		}
		return true;
	}
}
