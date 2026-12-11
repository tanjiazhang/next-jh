using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class MapShiLiSpriteInfo : MonoBehaviour
{
	private MapShiLiPanelType m_NeedShowPanelType;

	public GameObject shiLiAreaPre;

	public GameObject shiLiNamePre;

	[Header("势力界面")]
	public ShiLiInfoPanel shiLiPanel;

	[Header("队伍界面")]
	public ArmyInfoPanel armyPanel;

	[Header("交互按钮")]
	public GameObject buttonPanel;

	public UIItemGrid interactGrid;

	[Header("交战队伍界面")]
	public WarInfoPanel warInfoPanel;

	[Header("队伍多重选中界面")]
	public MultipleArmySelectedPanel multipleArmyPanel;

	public MapShiLiPanelType NeedShowPanelType => m_NeedShowPanelType;

	private MapViewNew mapView => MapViewNew.Instance;

	private MenPaiEntity playerMenPai => WorldManager.Instance.m_PlayerEntity.GetMenPai();

	private void Awake()
	{
		shiLiPanel.ClosePanel();
		armyPanel.SetActivate(active: false);
		buttonPanel.SetActivate(active: false);
		warInfoPanel.SetActivate(active: false);
		multipleArmyPanel.SetActivate(active: false);
	}

	public void ShowOrHideChengChiPanel(bool show, MapShiLiItem data = null)
	{
		if (!show)
		{
			shiLiPanel.ClosePanel();
			ShowOrHideInteractSlot(show: false);
			return;
		}
		m_NeedShowPanelType = MapShiLiPanelType.MSP_ChengChi;
		mapView.HideShiLiPanel(m_NeedShowPanelType);
		shiLiPanel.OpenPanel(data);
		ShowOrHideInteractSlot(show: true);
		ShowChengChiInteractButton(data);
	}

	public void ShowOrHideArmyPanel(bool show, MenPaiEntity menPai = null, long mainNpcId = -1L)
	{
		if (!show)
		{
			armyPanel.ClosePanel();
			ShowOrHideInteractSlot(show: false);
			return;
		}
		m_NeedShowPanelType = MapShiLiPanelType.MSP_Army;
		mapView.HideShiLiPanel(m_NeedShowPanelType);
		armyPanel.OpenPanel(menPai, mainNpcId);
		ShowOrHideInteractSlot(show: true);
		ShowArmyInteractButton(menPai);
	}

	public void RefreshArmyPanel()
	{
		if (armyPanel.gameObject.activeSelf)
		{
			armyPanel.RefreshPanel();
		}
	}

	public void ShowArmyPanelWithoutIteractBtn(MenPaiEntity menPai, long mainNpcId)
	{
		armyPanel.OpenPanel(menPai, mainNpcId);
		ShowOrHideInteractSlot(show: false);
	}

	public void ShowOrHideWarInfoPanel(bool isShow, RectTransform rect = null, MenPaiWarInfo warInfo = null)
	{
		if (!isShow)
		{
			warInfoPanel.ClosePanel();
			return;
		}
		m_NeedShowPanelType = MapShiLiPanelType.MSP_War;
		mapView.HideShiLiPanel(m_NeedShowPanelType);
		warInfoPanel.OpenPanel(rect, warInfo);
	}

	public void ShowOrHideMultipleArmyPanel(bool isShow)
	{
		if (!isShow)
		{
			ShowOrHideInteractSlot(show: false);
			multipleArmyPanel.ClosePanel();
			return;
		}
		m_NeedShowPanelType = MapShiLiPanelType.MSP_MultipleArmy;
		mapView.HideShiLiPanel(m_NeedShowPanelType);
		multipleArmyPanel.OpenPanel();
		ShowOrHideInteractSlot(show: true);
		ShowArmyInteractButton(WorldManager.Instance.m_PlayerEntity.GetMenPai(), isMultiple: true);
	}

	public void UpdateMultipleArmyPanel(MenPaiSoldierTeamInfo teamInfo, bool isAdd)
	{
		if (isAdd)
		{
			multipleArmyPanel.AddNpcCursor(teamInfo);
		}
		else
		{
			multipleArmyPanel.RemoveNpcCursor(teamInfo);
		}
	}

	public void ShowOrHideInteractSlot(bool show)
	{
		buttonPanel.SetActivate(show);
	}

	public void ShowChengChiInteractButton(MapShiLiItem shiLiItem)
	{
		if (playerMenPai == null || playerMenPai.m_MenPaiId == 0)
		{
			ShowOrHideInteractSlot(show: false);
			return;
		}
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(shiLiItem.data.id);
		List<UIItemData> list = new List<UIItemData>();
		if (menPaiEntity.IsPlayerShiLi)
		{
			ShiLiItemInteract shiLiItemInteract = new ShiLiItemInteract();
			shiLiItemInteract = new ShiLiItemInteract();
			shiLiItemInteract.type = ShiLiItemInteract.ShiLiInteract.SLI_ChuZheng;
			shiLiItemInteract.menPaiId = menPaiEntity.m_MenPaiId;
			list.Add(shiLiItemInteract);
		}
		else
		{
			ShiLiItemInteract shiLiItemInteract2 = new ShiLiItemInteract();
			shiLiItemInteract2.type = ShiLiItemInteract.ShiLiInteract.SLI_QinZheng;
			shiLiItemInteract2.menPaiId = menPaiEntity.m_MenPaiId;
			list.Add(shiLiItemInteract2);
		}
		interactGrid.DataProvider = list;
	}

	public void ShowArmyInteractButton(MenPaiEntity menPai, bool isMultiple = false)
	{
		if (playerMenPai == null || playerMenPai.m_MenPaiId == 0)
		{
			ShowOrHideInteractSlot(show: false);
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		if (playerMenPai.MainMenPaiId == menPai.MainMenPaiId)
		{
			ShiLiItemInteract shiLiItemInteract = new ShiLiItemInteract();
			shiLiItemInteract.type = ShiLiItemInteract.ShiLiInteract.SLI_YiDong;
			shiLiItemInteract.menPaiId = menPai.m_MenPaiId;
			shiLiItemInteract.isMultipleArmy = isMultiple;
			list.Add(shiLiItemInteract);
			shiLiItemInteract = new ShiLiItemInteract();
			shiLiItemInteract.type = ShiLiItemInteract.ShiLiInteract.SLI_GongJi;
			shiLiItemInteract.menPaiId = menPai.m_MenPaiId;
			shiLiItemInteract.isMultipleArmy = isMultiple;
			list.Add(shiLiItemInteract);
			shiLiItemInteract = new ShiLiItemInteract();
			shiLiItemInteract.type = ShiLiItemInteract.ShiLiInteract.SLI_ZhuShou;
			shiLiItemInteract.menPaiId = menPai.m_MenPaiId;
			shiLiItemInteract.isMultipleArmy = isMultiple;
			list.Add(shiLiItemInteract);
		}
		else
		{
			ShowOrHideInteractSlot(show: false);
		}
		interactGrid.DataProvider = list;
	}
}
