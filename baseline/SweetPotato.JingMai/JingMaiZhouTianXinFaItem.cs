using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiZhouTianXinFaItem : MonoBehaviour
{
	public Image img_Icon;

	public Sprite[] sp_Icon;

	public TextMeshProUGUI txt_Name;

	public RectTransform layout_Effect;

	private List<JingMaiZhouTianEffectItem> m_EffectItems = new List<JingMaiZhouTianEffectItem>();

	private JingMaiZhouTianPanel ZhouTianPanel;

	private JingMaiZhouTianPanel m_ZhouTianPanel
	{
		get
		{
			if (ZhouTianPanel == null)
			{
				ZhouTianPanel = GetComponentInParent<JingMaiZhouTianPanel>(includeInactive: true);
			}
			return ZhouTianPanel;
		}
	}

	private void Awake()
	{
		m_EffectItems = GetComponentsInChildren<JingMaiZhouTianEffectItem>().ToList();
		ZhouTianPanel = GetComponentInParent<JingMaiZhouTianPanel>();
	}

	public void InitItem(long xinFaId, bool isMain)
	{
		base.gameObject.SetActive(value: true);
		img_Icon.sprite = sp_Icon[isMain ? 1 : 0];
		txt_Name.SetLocalText(SpellPrototype.GetNameStr(xinFaId));
		foreach (JingMaiZhouTianEffectItem effectItem in m_EffectItems)
		{
			effectItem.SetActivate(active: false);
		}
		List<JingMaiEffectCondition> list = m_ZhouTianPanel.effectConditionDict[xinFaId];
		int num = list.Count - m_EffectItems.Count;
		if (num > 0)
		{
			JingMaiZhouTianEffectItem component = layout_Effect.GetChild(0).GetComponent<JingMaiZhouTianEffectItem>();
			JingMaiZhouTianEffectItem jingMaiZhouTianEffectItem = null;
			for (int i = 0; i < num; i++)
			{
				jingMaiZhouTianEffectItem = Object.Instantiate(component, layout_Effect);
				m_EffectItems.Add(jingMaiZhouTianEffectItem);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			m_EffectItems[j].InitItem(list[j]);
		}
	}

	public void RefreshItem()
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		foreach (JingMaiZhouTianEffectItem effectItem in m_EffectItems)
		{
			effectItem.RefreshItem();
		}
	}

	public void ShowOrHideDetail(bool isShow)
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		foreach (JingMaiZhouTianEffectItem effectItem in m_EffectItems)
		{
			effectItem.ShowOrHideDes(isShow);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(layout_Effect);
	}
}
