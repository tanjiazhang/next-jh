using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiAttriPrefab : MonoBehaviour
{
	public MenPaiAttriType _Type;

	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Num;

	public Image img_Fill;

	private MenPaiAttriManager MenPaiAttri => MenPaiView.MenPaiEntity.AttriManager;

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			string tip = MenPaiView.Instance.attriStr[(int)_Type];
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(tip);
		};
		orAddComponent.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.HideTip();
		};
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = orAddComponent.On_MouseIn;
			orAddComponent.On_MouseIn = null;
			orAddComponent.On_MouseOut = null;
		}
	}

	public void Init()
	{
		txt_Title.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)_Type]);
		Refresh();
	}

	public void Refresh()
	{
		float num = 0f;
		float num2 = 0f;
		if (_Type == MenPaiAttriType.商业 || _Type == MenPaiAttriType.农业 || _Type == MenPaiAttriType.矿业 || _Type == MenPaiAttriType.名声 || _Type == MenPaiAttriType.繁荣)
		{
			txt_Num.SetLocalText(LocalString.level4, MenPaiAttri.GetCurLevelByType(_Type).ToString());
			num = MenPaiAttri.GetCurAttri(_Type);
			num2 = MenPaiAttri.GetCurMaxValueByType(_Type);
			if (img_Fill != null)
			{
				img_Fill.fillAmount = num / num2;
			}
		}
		else if (MenPaiAttri.GetMaxAttri(_Type) != 0)
		{
			num = MenPaiAttri.GetCurAttri(_Type);
			num2 = MenPaiAttri.GetMaxAttri(_Type);
			if (!(num >= 10000f))
			{
				num.ToString();
			}
			else
			{
				_ = $"{MathF.Round(num / 10000f, 2)}{LocalString.wan}";
			}
			if (!(num2 >= 10000f))
			{
				num2.ToString();
			}
			else
			{
				_ = $"{MathF.Round(num2 / 10000f, 2)}{LocalString.wan}";
			}
			txt_Num.SetLocalText($"{num}/{num2}");
		}
		else
		{
			num = MenPaiAttri.GetCurAttri(_Type);
			if (!(num >= 10000f))
			{
				num.ToString();
			}
			else
			{
				_ = $"{MathF.Round(num / 10000f, 2)}{LocalString.wan}";
			}
			txt_Num.SetLocalText($"{num}");
		}
	}

	public void ShowOrHideAttriItem(bool isShow)
	{
		if (_Type != MenPaiAttriType.商业 && _Type != MenPaiAttriType.农业 && _Type != MenPaiAttriType.矿业 && _Type != MenPaiAttriType.名声 && _Type != MenPaiAttriType.繁荣)
		{
			base.gameObject.SetActivate(isShow);
		}
	}
}
