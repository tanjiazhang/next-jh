using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.WashIntensify;

public class IntensifyPanel : ISubPanel
{
	[Header("PC")]
	public TextMeshProUGUI[] txts_NameOnIntensify;

	public TextMeshProUGUI[] txts_IntensifyIntensify;

	public GameObject[] gos_EquipOnIntensify;

	public TextMeshProUGUI[] txts_BaseAttriIntensify;

	public Image[] fills_ValueIntensify;

	public TextMeshProUGUI[] txts_ValueIntensify;

	public TextMeshProUGUI[] txts_AfterIntensify;

	public GameObject[] gos_IntensifyMax;

	public Image[] imgTips;

	public Sprite[] imgTipsIcon;

	public TextMeshProUGUI[] txtBeforeAttri;

	[Header("Mobile")]
	public TextMeshProUGUI txt_CurLevel;

	public TextMeshProUGUI txt_NextLevel;

	public TextMeshProUGUI[] txt_AttriNames;

	public TextMeshProUGUI[] txt_BeforeAttris;

	public TextMeshProUGUI[] txt_AfterAttris;

	public TextMeshProUGUI txt_JianRen;

	public TextMeshProUGUI txt_FengRui;

	public Image[] img_Fills;

	public GameObject tip_MaxLevel;

	private Vector3 m_CurLevelPos;

	public override LivingType PanelType => LivingType.L_INTENSIFY;

	protected override void Awake()
	{
		base.Awake();
		if ((bool)txt_CurLevel)
		{
			m_CurLevelPos = txt_CurLevel.transform.localPosition;
		}
	}

	public override void OpenPanel(Item item)
	{
		base.OpenPanel(item);
	}

	public override void RefreshPanel()
	{
		base.RefreshPanel();
		if (m_Item == null)
		{
			HidePanel();
			return;
		}
		RefreshCostList();
		if (AppGame.Instance.m_MobileTest)
		{
			RefreshInfoMobile();
		}
		else
		{
			RefreshInfoPC();
		}
		if (m_Item.m_Intensify >= 9 && go_NotEnough.activeInHierarchy)
		{
			go_NotEnough.SetActivate(active: false);
		}
	}

	public override void ClosePanel()
	{
		base.ClosePanel();
	}

	private void RefreshInfoPC()
	{
		for (int i = 0; i < txts_NameOnIntensify.Length; i++)
		{
			txts_NameOnIntensify[i].SetLocalText(LocalString.chuilian);
		}
		txts_IntensifyIntensify[0].SetLocalText(m_Item.IntensifyDes_NOS);
		if (m_Item.IntensifyDes_NOS.Length > 0)
		{
			txts_IntensifyIntensify[0].SetLocalText(m_Item.IntensifyDes_NOS[2].ToString());
		}
		for (int j = 0; j < gos_EquipOnIntensify.Length; j++)
		{
			gos_EquipOnIntensify[j].SetActive(m_Item.IsEquiped_NOS);
		}
		int num = Mathf.Clamp(m_Item.m_Intensify + 1, 0, 9);
		txts_IntensifyIntensify[1].SetLocalText($"{num}");
		gos_IntensifyMax[0].SetActive(m_Item.m_Intensify < 9);
		gos_IntensifyMax[1].SetActive(m_Item.m_Intensify < 9);
		gos_IntensifyMax[2].SetActive(m_Item.m_Intensify >= 9);
		string[] baseAttriDes_NOS = m_Item.BaseAttriDes_NOS;
		int k;
		for (k = 0; k < txts_BaseAttriIntensify.Length / 2; k++)
		{
			if (k < baseAttriDes_NOS.Length)
			{
				txts_BaseAttriIntensify[k].SetLocalText(baseAttriDes_NOS[k]);
			}
			txts_BaseAttriIntensify[k].gameObject.SetActive(k < baseAttriDes_NOS.Length);
		}
		foreach (KeyValuePair<int, int> item in m_Item.m_BaseAttri)
		{
			int num2 = Tools.IntensifyValue(item.Value, m_Item.m_Intensify);
			int num3 = Tools.IntensifyValue(item.Value, num);
			if (num2 != num3)
			{
				imgTips[k - 4].SetActivate(active: true);
				txtBeforeAttri[k - 4].SetActivate(active: true);
				txts_BaseAttriIntensify[k].transform.GetChild(0).SetActivate(active: true);
				if (num2 > num3)
				{
					imgTips[k - 4].sprite = imgTipsIcon[0];
				}
				else
				{
					imgTips[k - 4].sprite = imgTipsIcon[1];
				}
			}
			else
			{
				imgTips[k - 4].SetActivate(active: false);
				txtBeforeAttri[k - 4].SetActivate(active: false);
				txts_BaseAttriIntensify[k].transform.GetChild(0).SetActivate(active: false);
			}
			txtBeforeAttri[k - 4].SetLocalText(Tools.IntensifyValue(item.Value, num - 1).ToString());
			txts_AfterIntensify[k - 4].SetActivate(active: true);
			txts_AfterIntensify[k - 4].SetLocalText(LocalStringArray.m_AttrName[item.Key]);
			txts_BaseAttriIntensify[k].SetLocalText($"{num3}");
			txts_BaseAttriIntensify[k].gameObject.SetActive(value: true);
			k++;
		}
		for (int l = k; l < txts_BaseAttriIntensify.Length; l++)
		{
			txts_BaseAttriIntensify[l].gameObject.SetActive(value: false);
			txts_AfterIntensify[l - 4].gameObject.SetActive(value: false);
			imgTips[l - 4].gameObject.SetActive(value: false);
			txtBeforeAttri[l - 4].gameObject.SetActive(value: false);
		}
		string text = m_Item.TenacityDes_NOS.Split("/")[0];
		fills_ValueIntensify[0].fillAmount = float.Parse(text) / 1000f;
		fills_ValueIntensify[1].fillAmount = m_Item.SharpProportion_NOS;
		fills_ValueIntensify[2].fillAmount = fills_ValueIntensify[0].fillAmount;
		fills_ValueIntensify[5].fillAmount = fills_ValueIntensify[1].fillAmount;
		int num4 = Mathf.Clamp(m_Item.m_Tenacity - ISubPanel.INTENSIFY_TENACITY_SHARP_CHANGE, 0, m_Item.MaxTenacity_NOS);
		fills_ValueIntensify[3].fillAmount = (float)num4 / 1000f;
		int num5 = Mathf.Clamp(m_Item.m_Sharp + ISubPanel.INTENSIFY_TENACITY_SHARP_CHANGE, 0, m_Item.MaxSharp_NOS);
		fills_ValueIntensify[4].fillAmount = (float)num5 / (float)m_Item.MaxSharp_NOS;
		txts_ValueIntensify[0].SetLocalText(text);
		txts_ValueIntensify[1].SetLocalText(m_Item.SharpDes_NOS);
		txts_ValueIntensify[2].SetLocalText(num4.ToString());
		txts_ValueIntensify[3].SetLocalText($"{num5}");
	}

	private void RefreshInfoMobile()
	{
		int num = m_Item.m_Intensify + 1;
		txt_CurLevel.SetLocalText(LocalString.chuilian + ((m_Item.m_Intensify == 0) ? "" : ((object)m_Item.m_Intensify)));
		txt_CurLevel.transform.localPosition = ((num > 9) ? Vector3.zero : m_CurLevelPos);
		txt_NextLevel.transform.parent.gameObject.SetActive(num <= 9);
		tip_MaxLevel.SetActivate(m_Item.m_Intensify == 9);
		TextMeshProUGUI[] array = txt_AfterAttris;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.parent.SetActivate(active: false);
		}
		Dictionary<int, int> baseAttri = m_Item.m_BaseAttri;
		int num2 = 0;
		foreach (KeyValuePair<int, int> item in baseAttri)
		{
			if (num2 < txt_AttriNames.Length)
			{
				txt_AttriNames[num2].SetLocalText(LocalStringArray.m_AttrName[item.Key]);
				txt_BeforeAttris[num2].SetLocalText(Tools.IntensifyValue(item.Value, m_Item.m_Intensify).ToString());
				num2++;
			}
		}
		string text = m_Item.TenacityDes_NOS.Split("/")[0];
		img_Fills[0].fillAmount = float.Parse(text) / (float)m_Item.MaxTenacity_NOS;
		img_Fills[1].fillAmount = m_Item.SharpProportion_NOS;
		img_Fills[2].fillAmount = 0f;
		img_Fills[3].fillAmount = 0f;
		string text2 = text;
		string text3 = m_Item.SharpDes_NOS.Split("/")[0];
		if (num <= 9)
		{
			txt_NextLevel.SetLocalText(LocalString.chuilian + num);
			int num3 = 0;
			int num4 = 0;
			num2 = 0;
			foreach (KeyValuePair<int, int> item2 in baseAttri)
			{
				if (num2 < txt_AfterAttris.Length)
				{
					num3 = Tools.IntensifyValue(item2.Value, m_Item.m_Intensify);
					num4 = Tools.IntensifyValue(item2.Value, num);
					if (num4 != num3)
					{
						txt_AfterAttris[num2].transform.parent.SetActivate(active: true);
						txt_AfterAttris[num2].SetLocalText(num4.ToString());
					}
					num2++;
				}
			}
			float num5 = Mathf.Clamp(m_Item.m_Tenacity - ISubPanel.INTENSIFY_TENACITY_SHARP_CHANGE, 0, m_Item.MaxTenacity_NOS);
			img_Fills[0].fillAmount = num5 / (float)m_Item.MaxTenacity_NOS;
			img_Fills[2].fillAmount = float.Parse(text) / (float)m_Item.MaxTenacity_NOS;
			text2 = $"<color=#726464>{num5}</color>";
			float num6 = Mathf.Clamp(m_Item.m_Sharp + ISubPanel.INTENSIFY_TENACITY_SHARP_CHANGE, 0, m_Item.MaxSharp_NOS);
			img_Fills[3].fillAmount = num6 / (float)m_Item.MaxSharp_NOS;
			text3 = $"<color=#7D9D9C>{num6}</color>";
		}
		text2 = text2 + "/" + m_Item.MaxTenacity_NOS;
		text3 = text3 + "/" + m_Item.MaxSharp_NOS;
		txt_JianRen.SetLocalText(text2);
		txt_FengRui.SetLocalText(text3);
	}

	protected override int CalculateCost(int baseCtn, int minQua, int minLevel)
	{
		int num = Mathf.FloorToInt((float)baseCtn * (0.1f * (float)(m_Item.m_Quality - minQua)));
		int num2 = Mathf.FloorToInt((float)baseCtn * (0.05f * (float)(m_Item.m_Level - minLevel)));
		int num3 = Mathf.FloorToInt((float)baseCtn * (0.25f * (float)m_Item.m_Intensify));
		return baseCtn + num + num2 + num3;
	}

	protected override void OnBtnDoAnimOver()
	{
		DetectMaterial();
		m_Item.Intensify();
		WashIntensifyView.Instance.OnBtnDoComplete();
	}
}
