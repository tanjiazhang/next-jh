using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiXinFaSelectPanel : SelectablePanelHolder
{
	[Header("Toggle")]
	public MyToggleGroup toggleGroup;

	public Color[] toggleTextColor;

	private List<Toggle> m_ToggleList = new List<Toggle>();

	private List<TextMeshProUGUI> m_ToggleTextList = new List<TextMeshProUGUI>();

	private int m_ToggleIndex = -1;

	[Header("选择面板")]
	public JingMaiXinFaSelectAdapter adapter;

	public Sprite[] sp_XinFaType;

	private List<TAOLU_TYPE> m_TypeList = new List<TAOLU_TYPE>
	{
		TAOLU_TYPE.TAOLU_JIAN,
		TAOLU_TYPE.TAOLU_DAO,
		TAOLU_TYPE.TAOLU_QIANG,
		TAOLU_TYPE.TAOLU_QUAN,
		TAOLU_TYPE.TAOLU_ANQI,
		TAOLU_TYPE.TAOLU_TONGYONG
	};

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		m_ToggleList = toggleGroup.GetComponentsInChildren<Toggle>().ToList();
	}

	public void OpenPanel()
	{
		base.gameObject.SetActive(value: true);
		InitToggle();
	}

	private void InitToggle()
	{
		if (m_ToggleTextList.Count != m_ToggleList.Count)
		{
			m_ToggleTextList.Clear();
			foreach (Toggle toggle in m_ToggleList)
			{
				m_ToggleTextList.Add(toggle.GetComponentInChildren<TextMeshProUGUI>());
			}
		}
		foreach (Toggle toggle2 in m_ToggleList)
		{
			toggle2.SetActivate(active: false);
			toggle2.onValueChanged.RemoveAllListeners();
			toggle2.isOn = false;
		}
		for (int i = 0; i < m_TypeList.Count; i++)
		{
			m_ToggleList[i].SetActivate(active: true);
			m_ToggleTextList[i].SetLocalText(GetNameStr(m_TypeList[i]));
			m_ToggleList[i].onValueChanged.AddListener(OnToggleValueChange);
			if (m_TypeList[i] == GraphView.GetNpcTaoLu())
			{
				m_ToggleIndex = i;
			}
		}
		m_ToggleList[m_ToggleIndex].SetIsOnWithoutNotify(value: true);
		SwitchToggle();
	}

	private string GetNameStr(TAOLU_TYPE type)
	{
		string result = string.Empty;
		switch (type)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			result = LocalString.sword;
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			result = LocalString.knife;
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			result = LocalString.spear;
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			result = LocalString.fist;
			break;
		case TAOLU_TYPE.TAOLU_TONGYONG:
			result = LocalString.tongyong;
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			result = LocalString.attriName_anqi;
			break;
		}
		return result;
	}

	private void OnToggleValueChange(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < m_ToggleList.Count; i++)
		{
			if (m_ToggleList[i].isOn)
			{
				if (i != m_ToggleIndex)
				{
					m_ToggleIndex = i;
					SwitchToggle();
				}
				break;
			}
		}
	}

	private void SwitchToggle()
	{
		foreach (TextMeshProUGUI toggleText in m_ToggleTextList)
		{
			toggleText.color = toggleTextColor[0];
		}
		m_ToggleTextList[m_ToggleIndex].color = toggleTextColor[1];
		List<long> learntXinFaSpellList = GraphView.GetLearntXinFaSpellList(m_TypeList[m_ToggleIndex]);
		List<JingMaiXinFaSelectModel> list = new List<JingMaiXinFaSelectModel>();
		JingMaiXinFaSelectModel jingMaiXinFaSelectModel = null;
		foreach (long item in learntXinFaSpellList)
		{
			if (JingMai_ZhouTianEffect.templateDict.ContainsKey(item))
			{
				jingMaiXinFaSelectModel = new JingMaiXinFaSelectModel();
				jingMaiXinFaSelectModel.xinFaId = item;
				list.Add(jingMaiXinFaSelectModel);
			}
		}
		adapter.SetItems(list);
		adapter.SelectHolder(-1);
		adapter.SetNormalizedPosition(1.0);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}
}
