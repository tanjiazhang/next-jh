using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateTianFuSlot : MonoBehaviour
{
	private Image bg;

	private Image tianfuicon;

	private TextMeshProUGUI tianfuname;

	private TextMeshProUGUI tianfudes;

	private TextMeshProUGUI tainfuIndexText;

	private Image hilight;

	public int index;

	public Talentprotype data;

	private void Awake()
	{
		GetCompnent();
	}

	private void GetCompnent()
	{
		if (tianfuicon == null)
		{
			bg = base.transform.GetComponent<Image>();
			tianfuicon = base.transform.FindChildCustom<Image>("tianfuicon");
			tianfuname = base.transform.FindChildCustom<TextMeshProUGUI>("tianfuname");
			tainfuIndexText = base.transform.FindChildCustom<TextMeshProUGUI>("tainfuIndexText");
			hilight = base.transform.FindChildCustom<Image>("hilight");
			tianfudes = base.transform.FindChildCustom<TextMeshProUGUI>("tianfudes");
			hilight.SetActivate(active: false);
		}
	}

	public void SetIndex(int i)
	{
		index = i;
	}

	public void SetData(Talentprotype talentprotype)
	{
		GetCompnent();
		data = talentprotype;
		Refresh();
	}

	public void Refresh()
	{
		Color color;
		if (data == null)
		{
			tianfudes.SetLocalText("");
			tianfuicon.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
			tianfuicon.SetActivate(active: false);
			tianfuname.SetLocalText("");
			tainfuIndexText.SetLocalText($"{LocalString.talentslot}{index + 1}");
			tainfuIndexText.SetActivate(active: true);
			ColorUtility.TryParseHtmlString("#9a9a9a", out color);
			tainfuIndexText.color = color;
			bg.sprite = InstantiateViewNew.Instance.m_HaveNoTianFuBgSp[0];
			return;
		}
		bg.sprite = InstantiateViewNew.Instance.m_HaveNoTianFuBgSp[1];
		tainfuIndexText.SetLocalText($"{LocalString.talent}{index + 1}");
		tainfuIndexText.SetActivate(active: false);
		ColorUtility.TryParseHtmlString("#faeab1", out color);
		tainfuIndexText.color = color;
		tianfuname.SetLocalText(Stringlang.GetStr(data.name));
		tianfudes.SetLocalText(Stringlang.GetStr(data.desc));
		tianfuicon.SetActivate(active: true);
		if (data.quality < InstantiateViewNew.Instance.m_TalentQualitySp.Count)
		{
			tianfuicon.sprite = InstantiateViewNew.Instance.m_TalentQualitySp[data.quality];
		}
		else
		{
			tianfuicon.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
		}
	}

	public void SetHilight(bool b)
	{
		hilight.SetActivate(b);
	}
}
