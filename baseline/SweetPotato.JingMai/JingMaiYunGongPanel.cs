using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiYunGongPanel : SelectablePanelHolder
{
	[Header("运功选择")]
	public UIItemGrid selectGrid;

	[Header("心法选择")]
	public JingMaiXinFaSelectPanel panel_XinFaSelect;

	private long m_CurSelectXinFaId;

	private List<long> m_XinFaList = new List<long>();

	[Header("信息")]
	public TextMeshProUGUI txt_ZhenQiValue;

	public ScrollRect scroll_EffectDes;

	public RectTransform rect_EffectDes;

	public GameObject effectDesPre;

	private List<JingMaiYunGongEffectItem> m_EffectDesItems = new List<JingMaiYunGongEffectItem>();

	[Header("确认面板")]
	public GameObject panel_Confirm;

	public Button btn_Confirm;

	public Button btn_Cancel;

	[Space]
	public Button btn_Close;

	public Button btn_OK;

	public int XinFaClickIndex { get; private set; }

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		base.Awake();
		effectDesPre.SetActive(value: false);
		btn_Close?.onClick.AddListener(delegate
		{
			ClosePanel(skipCheck: false);
		});
		btn_OK.onClick.AddListener(OnBtnOkClick);
		btn_Confirm.onClick.AddListener(OnBtnConfirmClick);
		btn_Cancel.onClick.AddListener(OnBtnCancelClick);
	}

	public void OpenPanel()
	{
		Canvas component = GetComponent<Canvas>();
		if (component != null)
		{
			component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 100;
		}
		base.gameObject.SetActive(value: true);
		panel_XinFaSelect.ClosePanel();
		panel_Confirm.SetActive(value: false);
		m_XinFaList = GraphView.GetYunGongEquipedSpell();
		RefreshYunGongSelectPart();
		RefreshInfoPart();
		GraphView.ChangeJingMaiPanelZoomState(canZoom: false);
	}

	private void RefreshYunGongSelectPart()
	{
		XinFaClickIndex = -1;
		List<UIItemData> list = new List<UIItemData>();
		JingMaiYunGongSelectItemData jingMaiYunGongSelectItemData = null;
		for (int i = 0; i < 4; i++)
		{
			jingMaiYunGongSelectItemData = new JingMaiYunGongSelectItemData();
			if (i < m_XinFaList.Count)
			{
				jingMaiYunGongSelectItemData.xinFaId = m_XinFaList[i];
			}
			else
			{
				jingMaiYunGongSelectItemData.xinFaId = 0L;
			}
			list.Add(jingMaiYunGongSelectItemData);
		}
		selectGrid.DataProvider = list;
	}

	private void RefreshInfoPart()
	{
		txt_ZhenQiValue.SetLocalText("+" + GetTotalZhenLiValue());
		foreach (JingMaiYunGongEffectItem effectDesItem in m_EffectDesItems)
		{
			effectDesItem.SetActivate(active: false);
		}
		List<long> effectIdList = JingMai_ZhouTianEffect.GetEffectIdList(m_XinFaList);
		int num = effectIdList.Count - m_EffectDesItems.Count;
		if (num > 0)
		{
			JingMaiYunGongEffectItem jingMaiYunGongEffectItem = null;
			for (int i = 0; i < num; i++)
			{
				jingMaiYunGongEffectItem = Object.Instantiate(effectDesPre, rect_EffectDes).GetComponent<JingMaiYunGongEffectItem>();
				jingMaiYunGongEffectItem.SetActivate(active: false);
				m_EffectDesItems.Add(jingMaiYunGongEffectItem);
			}
		}
		for (int j = 0; j < effectIdList.Count; j++)
		{
			m_EffectDesItems[j].InitItem(effectIdList[j]);
		}
		scroll_EffectDes.verticalNormalizedPosition = 1f;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rect_EffectDes);
	}

	private int GetTotalZhenLiValue()
	{
		SpellPrototype spellPrototype = null;
		int num = 0;
		for (int i = 0; i < m_XinFaList.Count; i++)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(m_XinFaList[i]);
			if (spellPrototype != null)
			{
				num += ((i == 0) ? spellPrototype.equipaddzhenli : ((int)((float)spellPrototype.equipaddzhenli * 0.3f)));
			}
		}
		return num;
	}

	private bool HasZhouTianXinFaChanged()
	{
		List<long> yunGongEquipedSpell = GraphView.GetYunGongEquipedSpell();
		for (int i = 0; i < yunGongEquipedSpell.Count; i++)
		{
			if (yunGongEquipedSpell[i] != m_XinFaList[i])
			{
				return true;
			}
		}
		return false;
	}

	private void OnBtnOkClick()
	{
		if (panel_XinFaSelect.gameObject.activeSelf)
		{
			panel_XinFaSelect.ClosePanel();
		}
		if (HasZhouTianXinFaChanged())
		{
			if (GraphView.HasZhouTianOrWuZangData())
			{
				panel_Confirm.SetActivate(active: true);
				return;
			}
			EquipCurXinFa();
		}
		ClosePanel();
	}

	private void EquipCurXinFa()
	{
		List<long> yunGongEquipedSpell = GraphView.GetYunGongEquipedSpell();
		for (int i = 0; i < m_XinFaList.Count; i++)
		{
			if (yunGongEquipedSpell[i] != m_XinFaList[i])
			{
				if (m_XinFaList[i] == 0L)
				{
					GraphView.UnequipYunGongXinFa(yunGongEquipedSpell[i]);
				}
				else
				{
					GraphView.EquipYunGongXinFa(i, m_XinFaList[i]);
				}
				yunGongEquipedSpell = GraphView.GetYunGongEquipedSpell();
			}
		}
		GraphView.SetZhenLiValue(GetTotalZhenLiValue());
	}

	private void OnBtnConfirmClick()
	{
		GraphView.ResetZhoutTianAndWuZang();
		EquipCurXinFa();
		ClosePanel();
	}

	private void OnBtnCancelClick()
	{
		ClosePanel();
	}

	public void OnYunGongXinFaSelect(int slotIndex, long xinFaId)
	{
		XinFaClickIndex = slotIndex;
		m_CurSelectXinFaId = xinFaId;
		selectGrid.RefreshSlots(selectGrid.DataProvider.Count);
		panel_XinFaSelect.OpenPanel();
	}

	public void OnXinFaSelect(long xinFaId)
	{
		panel_XinFaSelect.ClosePanel();
		if (SpellPrototype.GetSpellProtype(xinFaId) == null)
		{
			return;
		}
		if (m_XinFaList.Contains(xinFaId))
		{
			int num = m_XinFaList.IndexOf(xinFaId);
			if (num == XinFaClickIndex)
			{
				m_XinFaList[XinFaClickIndex] = 0L;
			}
			else
			{
				m_XinFaList[num] = 0L;
				m_XinFaList[XinFaClickIndex] = xinFaId;
			}
		}
		else
		{
			m_XinFaList[XinFaClickIndex] = xinFaId;
		}
		RefreshYunGongSelectPart();
		RefreshInfoPart();
	}

	public bool ProcessEscKey()
	{
		if (panel_XinFaSelect.gameObject.activeSelf)
		{
			panel_XinFaSelect.ClosePanel();
			return true;
		}
		if (panel_Confirm.activeSelf)
		{
			panel_Confirm.SetActive(value: false);
			return true;
		}
		return false;
	}

	public void ClosePanel(bool skipCheck = true)
	{
		if (!skipCheck && HasZhouTianXinFaChanged())
		{
			(HintUILayer.Instance.PushForm("MessageBox") as MessageBox).Show(LocalString.savexinfa, delegate
			{
				ClosePanel();
			}, confirmBtnOnly: false, LocalString.yes, LocalString.no);
		}
		else
		{
			base.gameObject.SetActive(value: false);
			GraphView.ChangeJingMaiPanelZoomState(canZoom: true);
		}
	}

	public bool IsZhuXinFa(long xinFaId)
	{
		if (m_XinFaList.Count > 0 && m_XinFaList[0] == xinFaId)
		{
			return true;
		}
		return false;
	}

	public bool IsYunGongXinFa(long xinFaId)
	{
		return m_XinFaList.Contains(xinFaId);
	}
}
