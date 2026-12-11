using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace SweetPotato.JingMai;

public class WuZangInfoPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_ZhenQi;

	public GameObject go_NoEquiped;

	public RectTransform layout_Attri;

	private List<WuZangInfoAttriItem> m_AttriItems = new List<WuZangInfoAttriItem>();

	private WuZangPanel m_BasePanel;

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private void Awake()
	{
		m_AttriItems = layout_Attri.GetComponentsInChildren<WuZangInfoAttriItem>().ToList();
		m_BasePanel = GetComponentInParent<WuZangPanel>();
	}

	public void InitPanel()
	{
		RefreshPanel();
	}

	public void RefreshPanel()
	{
		txt_ZhenQi.SetLocalText($"<color=#fcfcae>{GraphView.GetRemainZhenLiValue()}</color>/{GraphView.GetTotalZhenLiValue()}");
		go_NoEquiped.SetActive(!m_BasePanel.HasEquipedNode);
		foreach (WuZangInfoAttriItem attriItem in m_AttriItems)
		{
			attriItem.SetActivate(active: false);
		}
		if (!m_BasePanel.HasEquipedNode)
		{
			return;
		}
		List<NodeAttriItemData> wuZangEquipedAttri = GraphView.GetWuZangEquipedAttri();
		int num = wuZangEquipedAttri.Count - m_AttriItems.Count;
		if (num > 0)
		{
			WuZangInfoAttriItem component = layout_Attri.GetChild(0).GetComponent<WuZangInfoAttriItem>();
			WuZangInfoAttriItem wuZangInfoAttriItem = null;
			for (int i = 0; i < num; i++)
			{
				wuZangInfoAttriItem = Object.Instantiate(component, layout_Attri);
				m_AttriItems.Add(wuZangInfoAttriItem);
			}
		}
		for (int j = 0; j < wuZangEquipedAttri.Count; j++)
		{
			m_AttriItems[j].InitItem(wuZangEquipedAttri[j].attriType, wuZangEquipedAttri[j].value);
		}
		go_NoEquiped.SetActive(value: false);
	}
}
