using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengMenPaiSelectItem : MonoBehaviour
{
	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_Select;

	[SerializeField]
	private TextMeshProUGUI txt_ShiLiName;

	[SerializeField]
	private TextMeshProUGUI txt_MenPaiName;

	[SerializeField]
	private TextMeshProUGUI txt_FenDuo;

	[SerializeField]
	private TextMeshProUGUI txt_MenRen;

	[SerializeField]
	private TextMeshProUGUI txt_BuDui;

	[SerializeField]
	private TextMeshProUGUI txt_BangZhong;

	[SerializeField]
	private TextMeshProUGUI txt_ZiJin;

	[SerializeField]
	private TextMeshProUGUI txt_YaoLiang;

	[SerializeField]
	private TextMeshProUGUI txt_KuangShi;

	private ChuZhengMenPaiSelectPanel BasePanel;

	private int m_MenPaiId;

	private List<TextMeshProUGUI> m_TxtList = new List<TextMeshProUGUI>();

	public int MenPaiId => m_MenPaiId;

	private void Awake()
	{
		btn_Self.onClick.AddListener(OnButtonSelfClick);
	}

	public void InitItem(int menPaiId)
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<ChuZhengMenPaiSelectPanel>();
		}
		m_MenPaiId = 0;
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		if (menPaiEntity != null)
		{
			m_MenPaiId = menPaiId;
			txt_ShiLiName.SetLocalText(menPaiEntity.MainMenPai.GetMenPaiName());
			txt_MenPaiName.SetLocalText(menPaiEntity.GetMenPaiName());
			txt_FenDuo.SetLocalText(menPaiEntity.GetMenPaiName());
			txt_MenRen.SetLocalText(menPaiEntity.AttriManager.GetCurAttri(MenPaiAttriType.门人).ToString());
			txt_BuDui.SetLocalText(menPaiEntity.SoldierManager.TeamCount.ToString());
			txt_BangZhong.SetLocalText("0");
			txt_ZiJin.SetLocalText(menPaiEntity.AttriManager.GetCurAttri(MenPaiAttriType.资金).ToString());
			txt_YaoLiang.SetLocalText(menPaiEntity.AttriManager.GetCurAttri(MenPaiAttriType.药粮).ToString());
			txt_KuangShi.SetLocalText(menPaiEntity.AttriManager.GetCurAttri(MenPaiAttriType.矿石).ToString());
			RefreshSelectState();
		}
	}

	public void RefreshSelectState()
	{
		bool flag = m_MenPaiId != 0 && BasePanel.SelectMenPaiId == m_MenPaiId;
		img_Select.SetActivate(flag);
		if (m_TxtList.Count == 0)
		{
			m_TxtList = GetComponentsInChildren<TextMeshProUGUI>().ToList();
		}
		ColorUtility.TryParseHtmlString(flag ? "#f0f0f0" : "#cecece", out var color);
		foreach (TextMeshProUGUI txt in m_TxtList)
		{
			txt.color = color;
		}
	}

	private void OnButtonSelfClick()
	{
		BasePanel.OnMenPaiSelect(m_MenPaiId);
	}
}
