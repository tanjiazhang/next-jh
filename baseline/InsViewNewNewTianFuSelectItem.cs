using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InsViewNewNewTianFuSelectItem : UIItemSlot
{
	public Image tianfuicon;

	public TextMeshProUGUI tianfunametext;

	public TextMeshProUGUI tianfudestext;

	public TextMeshProUGUI costpointtext;

	public GameObject go_Select;

	public TalentData data;

	public Talentprotype talentprotype;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<TalentData>();
		if (data == null)
		{
			return;
		}
		talentprotype = data.talentprotype;
		PointerInOutClickComponnet orAddComponent = tianfuicon.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseDown = delegate
			{
				go_Select.SetActivate(active: true);
			};
			orAddComponent.On_MouseUp = delegate
			{
				go_Select.SetActivate(active: false);
			};
		}
		else
		{
			orAddComponent.On_MouseIn = delegate
			{
				go_Select.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				go_Select.SetActivate(active: false);
			};
		}
		orAddComponent.On_MouseClick = delegate
		{
			if (InstantiateViewNewNew_mobile.Instance != null)
			{
				InstantiateViewNewNew_mobile.Instance.OnClickSelectedItem(nIndex, remove: true);
			}
		};
		go_Select.SetActivate(active: false);
		Refresh();
	}

	private void Refresh()
	{
		if (InstantiateViewNewNew.Instance != null)
		{
			if (talentprotype.quality < InstantiateViewNewNew.Instance.m_TianFuBgSps.Length)
			{
				tianfuicon.sprite = InstantiateViewNewNew.Instance.m_TianFuBgSps[talentprotype.quality];
			}
			else
			{
				tianfuicon.sprite = InstantiateViewNewNew.Instance.m_TianFuBgSps[0];
			}
			tianfunametext.SetLocalText(Stringlang.GetStr(talentprotype.name));
			tianfudestext.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(talentprotype.desc)));
		}
		else if (InstantiateViewNewNew_mobile.Instance != null)
		{
			if (talentprotype.quality < InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps.Length)
			{
				tianfuicon.sprite = InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps[talentprotype.quality];
			}
			else
			{
				tianfuicon.sprite = InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps[0];
			}
			tianfunametext.SetLocalText(Stringlang.GetStr(talentprotype.name));
			tianfudestext.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(talentprotype.desc)));
		}
		if (talentprotype.costDianShu > 0)
		{
			costpointtext.SetLocalText("+" + Mathf.Abs(talentprotype.costDianShu));
		}
		else
		{
			costpointtext.SetLocalText("-" + Mathf.Abs(talentprotype.costDianShu));
		}
		ColorUtility.TryParseHtmlString((talentprotype.costDianShu > 0) ? "#D3B884" : "#57AE5B", out var color);
		costpointtext.color = color;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
