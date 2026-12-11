using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiZhouTianEffectItem : MonoBehaviour
{
	public bool mergeNameAndDes;

	public Image img_Active;

	public TextMeshProUGUI txt_Name;

	public Color[] color_Name;

	public RectTransform layout_Condition;

	public Color[] color_Condition;

	public Color[] color_Des;

	public TextMeshProUGUI txt_Des;

	public TextMeshProUGUI txt_Condition;

	private Dictionary<int, int> m_ConditionDict = new Dictionary<int, int>();

	private List<TextMeshProUGUI> m_ConditionItems = new List<TextMeshProUGUI>();

	private JingMaiZhouTianPanel ZhoutTianPanel;

	private JingMaiZhouTianPanel m_ZhoutTianPanel
	{
		get
		{
			if (ZhoutTianPanel == null)
			{
				ZhoutTianPanel = GetComponentInParent<JingMaiZhouTianPanel>(includeInactive: true);
			}
			return ZhoutTianPanel;
		}
	}

	private void Awake()
	{
		m_ConditionItems = layout_Condition.GetComponentsInChildren<TextMeshProUGUI>().ToList();
		ZhoutTianPanel = GetComponentInParent<JingMaiZhouTianPanel>(includeInactive: true);
	}

	public void InitItem(JingMaiEffectCondition condition)
	{
		base.gameObject.SetActive(value: true);
		string nameStr = SpellEffect.GetNameStr(condition.spellEffectId, mbUseQualityColor: false);
		if (mergeNameAndDes)
		{
			txt_Name.SetLocalText("[" + nameStr + "]:  " + SpellEffect.GetDescStr(condition.spellEffectId));
		}
		else
		{
			txt_Name.SetLocalText("[" + nameStr + "]");
			if ((bool)txt_Des)
			{
				txt_Des.SetLocalText(SpellEffect.GetDescStr(condition.spellEffectId));
			}
		}
		m_ConditionDict = condition.conditionDict;
		foreach (TextMeshProUGUI conditionItem in m_ConditionItems)
		{
			conditionItem.SetActivate(active: false);
		}
		int num = m_ConditionDict.Count - m_ConditionItems.Count;
		if (num > 0)
		{
			TextMeshProUGUI component = layout_Condition.GetChild(0).GetComponent<TextMeshProUGUI>();
			TextMeshProUGUI textMeshProUGUI = null;
			for (int i = 0; i < num; i++)
			{
				textMeshProUGUI = Object.Instantiate(component, layout_Condition);
				m_ConditionItems.Add(textMeshProUGUI);
			}
		}
		for (int j = 0; j < m_ConditionDict.Count; j++)
		{
			m_ConditionItems[j].SetActivate(active: true);
		}
		RefreshItem();
		txt_Des.SetActivate(active: false);
	}

	private string GetJingMaiName(int type)
	{
		string result = string.Empty;
		switch ((JingMaiType)type)
		{
		case JingMaiType.JMT_RenMai:
			result = LocalString.renmai;
			break;
		case JingMaiType.JMT_DuMai:
			result = LocalString.dumai;
			break;
		case JingMaiType.JMT_DaiMai:
			result = LocalString.daimai;
			break;
		case JingMaiType.JMT_ChongMai:
			result = LocalString.chongmai;
			break;
		case JingMaiType.JMT_YangWei:
			result = LocalString.yangwei;
			break;
		case JingMaiType.JMT_YinWei:
			result = LocalString.yinwei;
			break;
		case JingMaiType.JMT_YinQiao:
			result = LocalString.yinqiao;
			break;
		case JingMaiType.JMT_YangQiao:
			result = LocalString.yangqiao;
			break;
		}
		return result;
	}

	public void RefreshItem()
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		bool flag = true;
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_ConditionDict)
		{
			bool flag2 = m_ZhoutTianPanel.IsZhouTianEffectConditionActive(item.Key, item.Value);
			int num2 = (flag2 ? item.Value : m_ZhoutTianPanel.GetZhouTianNodeCount(item.Key));
			m_ConditionItems[num].SetLocalText($"{GetJingMaiName(item.Key)}({num2}/{item.Value})");
			m_ConditionItems[num].color = color_Condition[flag2 ? 1 : 0];
			if (!flag2)
			{
				flag = false;
			}
			num++;
		}
		img_Active.SetActivate(flag);
		txt_Name.color = color_Name[flag ? 1 : 0];
		if ((bool)txt_Des)
		{
			txt_Des.color = color_Des[flag ? 1 : 0];
		}
		if ((bool)txt_Condition)
		{
			txt_Condition.color = color_Condition[flag ? 1 : 0];
		}
	}

	public void ShowOrHideDes(bool isShow)
	{
		txt_Des.SetActivate(isShow);
	}
}
