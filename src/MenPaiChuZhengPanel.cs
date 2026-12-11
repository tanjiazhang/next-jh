using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiChuZhengPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_MenPai;

	[SerializeField]
	private TextMeshProUGUI txt_MenPaiName;

	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private ChuZhengNpcItem[] list_NpcItem;

	[SerializeField]
	private Button btn_Change;

	[SerializeField]
	private Button btn_ChuZheng;

	[SerializeField]
	private ChuZhengNpcInfoPanel panel_Info;

	[SerializeField]
	private ChuZhengNpcSelectPanel panel_NpcSelect;

	[SerializeField]
	private ChuZhengMenPaiSelectPanel panel_MenPaiSelect;

	private MenPaiView BaseView;

	private MenPaiEntity m_CurMenPai;

	private ChuZhengNpcItem m_SelectNpcItem;

	public int MaxMoney => m_CurMenPai.AttriManager.GetCurAttri(MenPaiAttriType.资金);

	public int MaxFood => m_CurMenPai.AttriManager.GetCurAttri(MenPaiAttriType.药粮);

	private ChuZhengNpcType CurNpcType
	{
		get
		{
			if (!(m_SelectNpcItem == list_NpcItem[0]))
			{
				return ChuZhengNpcType.副将;
			}
			return ChuZhengNpcType.主将;
		}
	}

	private void Awake()
	{
		btn_MenPai.onClick.AddListener(OnButtonMenPaiClick);
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		btn_Change.onClick.AddListener(OnButtonChangeClick);
		btn_ChuZheng.onClick.AddListener(OnButtonChuZhengClick);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		CloseAllSubPanel();
		base.gameObject.SetActivate(active: true);
		m_CurMenPai = MenPaiView.MenPaiEntity;
		RefreshMenPai();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	private void CloseAllSubPanel()
	{
		panel_Info.ClosePanel(clearData: true);
		panel_NpcSelect.ClosePanel();
		panel_MenPaiSelect.ClosePanel();
	}

	public bool ProcessEscKey()
	{
		if (panel_NpcSelect.gameObject.activeSelf)
		{
			panel_NpcSelect.ClosePanel(byEsc: true);
			return false;
		}
		if (panel_MenPaiSelect.gameObject.activeSelf)
		{
			panel_MenPaiSelect.ClosePanel(byEsc: true);
			return false;
		}
		OnButtonCloseClick();
		return true;
	}

	public void OnNpcItemClick(ChuZhengNpcItem item)
	{
		if (m_SelectNpcItem != item)
		{
			m_SelectNpcItem?.RefreshSelectState(isSelect: false);
			m_SelectNpcItem = item;
			m_SelectNpcItem.RefreshSelectState(isSelect: true);
			RefreshButtonChangeState();
			if (m_SelectNpcItem.HasNpc)
			{
				panel_Info.OpenPanel(m_SelectNpcItem.NpcId);
			}
			else
			{
				panel_Info.ClosePanel();
			}
		}
		if (!m_SelectNpcItem.HasNpc)
		{
			panel_NpcSelect.OpenPanel(CurNpcType, 0L);
		}
	}

	private void RefreshButtonChangeState()
	{
		btn_Change.SetActivate(m_SelectNpcItem != null && m_SelectNpcItem.HasNpc);
	}

	private void RefreshMenPai()
	{
		txt_MenPaiName.SetLocalText(m_CurMenPai.GetMenPaiName());
		m_SelectNpcItem?.RefreshSelectState(isSelect: false);
		m_SelectNpcItem = null;
		ClearNpc();
	}

	private void ClearNpc()
	{
		ChuZhengNpcItem[] array = list_NpcItem;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ClearInfo();
		}
		panel_Info.ClosePanel(clearData: true);
		RefreshButtonChangeState();
	}

	private void OnButtonChangeClick()
	{
		panel_NpcSelect.OpenPanel(CurNpcType, m_SelectNpcItem.NpcId);
	}

	private void OnButtonChuZhengClick()
	{
		if (!list_NpcItem[0].HasNpc)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nozhujiang);
			return;
		}
		long npcId = list_NpcItem[0].NpcId;
		List<long> list = new List<long>();
		ChuZhengNpcItem[] array = list_NpcItem;
		foreach (ChuZhengNpcItem chuZhengNpcItem in array)
		{
			if (chuZhengNpcItem.HasNpc)
			{
				list.Add(chuZhengNpcItem.NpcId);
			}
		}
		MenPaiSoldierTeamInfo info = new MenPaiSoldierTeamInfo(npcId, list, m_CurMenPai.m_MenPaiId, m_CurMenPai.m_MenPaiId, panel_Info.Money, panel_Info.Food);
		Singleton<MenPaiWarManager>.Instance.AddArmy(m_CurMenPai, info);
		ClearNpc();
	}

	public List<long> GetAllNpc()
	{
		List<long> allNpc = m_CurMenPai.GetAllNpc();
		ChuZhengNpcItem[] array = list_NpcItem;
		foreach (ChuZhengNpcItem chuZhengNpcItem in array)
		{
			if (chuZhengNpcItem.HasNpc)
			{
				if (chuZhengNpcItem != m_SelectNpcItem)
				{
					allNpc.Remove(chuZhengNpcItem.NpcId);
					continue;
				}
				int index = allNpc.IndexOf(chuZhengNpcItem.NpcId);
				allNpc.RemoveAt(index);
				allNpc.Insert(0, chuZhengNpcItem.NpcId);
			}
		}
		return allNpc;
	}

	public void OnChuZhengNpcSelect(long npcId)
	{
		m_SelectNpcItem.SetInfo(npcId);
		panel_Info.OpenPanel(npcId);
		RefreshButtonChangeState();
		if (npcId == 0L)
		{
			m_SelectNpcItem.RefreshSelectState(isSelect: false);
			m_SelectNpcItem = null;
		}
	}

	private void OnButtonMenPaiClick()
	{
		panel_MenPaiSelect.OpenPanel();
	}

	public List<int> GetAllMenPai()
	{
		int menPaiId = m_CurMenPai.m_MenPaiId;
		List<int> allMenPaiIdInShiLi = Singleton<MenPaiWarManager>.Instance.GetAllMenPaiIdInShiLi(menPaiId);
		int index = allMenPaiIdInShiLi.IndexOf(menPaiId);
		allMenPaiIdInShiLi.RemoveAt(index);
		allMenPaiIdInShiLi.Insert(0, menPaiId);
		return allMenPaiIdInShiLi;
	}

	public void OnMenPaiSelect(int menPaiId)
	{
		if (menPaiId != m_CurMenPai.m_MenPaiId)
		{
			m_CurMenPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
			RefreshMenPai();
		}
	}
}
