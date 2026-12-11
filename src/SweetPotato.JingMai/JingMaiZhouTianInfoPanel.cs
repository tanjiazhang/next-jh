using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiZhouTianInfoPanel : SelectablePanelHolder
{
	public TextMeshProUGUI txt_ZhenQi;

	public Button btn_ZhanKai;

	public RectTransform layout_XinFa;

	[Header("Mobile")]
	public Button btn_Close;

	public GameObject go_Arrow;

	public ScrollRect scroll_XinFa;

	private bool m_IsShowDetail;

	private List<JingMaiZhouTianXinFaItem> m_XinFaItems = new List<JingMaiZhouTianXinFaItem>();

	public JingMaiZhouTianPanel m_BasePanel;

	private Coroutine m_RebuildLayoutCo;

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		base.Awake();
		m_XinFaItems = layout_XinFa.GetComponentsInChildren<JingMaiZhouTianXinFaItem>().ToList();
		if ((bool)btn_ZhanKai)
		{
			btn_ZhanKai.onClick.AddListener(BtnZhanKai);
			PointerInOutComponnet orAddComponent = btn_ZhanKai.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				btn_ZhanKai.transform.Find("Select").SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				btn_ZhanKai.transform.Find("Select").SetActivate(active: false);
			};
		}
		btn_Close?.onClick.AddListener(ClosePanel);
	}

	public void ShowPanel()
	{
		base.gameObject.SetActivate(active: true);
		InitPanel();
		m_BasePanel.bZoomBlock = true;
	}

	public void InitPanel()
	{
		m_IsShowDetail = false;
		if ((bool)btn_ZhanKai)
		{
			btn_ZhanKai.transform.Find("Arrow").localEulerAngles = Vector3.forward * 90f;
		}
		foreach (JingMaiZhouTianXinFaItem xinFaItem in m_XinFaItems)
		{
			xinFaItem.SetActivate(active: false);
		}
		int num = m_BasePanel.effectConditionDict.Count - m_XinFaItems.Count;
		if (num > 0)
		{
			JingMaiZhouTianXinFaItem component = layout_XinFa.GetChild(0).GetComponent<JingMaiZhouTianXinFaItem>();
			JingMaiZhouTianXinFaItem jingMaiZhouTianXinFaItem = null;
			for (int i = 0; i < num; i++)
			{
				jingMaiZhouTianXinFaItem = Object.Instantiate(component, layout_XinFa);
				m_XinFaItems.Add(jingMaiZhouTianXinFaItem);
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<long, List<JingMaiEffectCondition>> item in m_BasePanel.effectConditionDict)
		{
			m_XinFaItems[num2].InitItem(item.Key, m_BasePanel.HasMainXinFa && num2 == 0);
			num2++;
		}
		RefreshZhanKaiState();
		RefreshPanel();
		layout_XinFa.GetComponentInParent<ScrollRect>(includeInactive: true).verticalNormalizedPosition = 1f;
	}

	public void RefreshPanel()
	{
		if ((bool)txt_ZhenQi)
		{
			txt_ZhenQi.SetLocalText($"<color=#fcfcae>{m_BasePanel.RemainZhenLiValue}</color>/{GraphView.GetTotalZhenLiValue()}");
		}
		foreach (JingMaiZhouTianXinFaItem xinFaItem in m_XinFaItems)
		{
			xinFaItem.RefreshItem();
		}
		if ((bool)scroll_XinFa && (bool)go_Arrow)
		{
			go_Arrow.SetActivate(scroll_XinFa.viewport.rect.height < scroll_XinFa.content.rect.height);
		}
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		m_BasePanel.bZoomBlock = false;
	}

	private void BtnZhanKai()
	{
		m_IsShowDetail = !m_IsShowDetail;
		RefreshZhanKaiState();
	}

	private void RefreshZhanKaiState()
	{
		if ((bool)btn_ZhanKai)
		{
			btn_ZhanKai.transform.Find("Arrow").localEulerAngles = Vector3.forward * ((!m_IsShowDetail) ? 90 : 0);
		}
		foreach (JingMaiZhouTianXinFaItem xinFaItem in m_XinFaItems)
		{
			xinFaItem.ShowOrHideDetail(m_IsShowDetail);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(layout_XinFa);
		LayoutRebuilder.ForceRebuildLayoutImmediate(layout_XinFa);
		LayoutRebuilder.ForceRebuildLayoutImmediate(layout_XinFa);
	}
}
