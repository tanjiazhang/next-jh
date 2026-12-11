using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InsViewNewNewTianFuItem : UIItemSlot
{
	public Image m_tianfuicon;

	public TextMeshProUGUI m_costpointtext;

	public TextMeshProUGUI m_tianfunametext;

	public Image m_Select;

	public Image m_equip;

	public GameObject go_ActiveMask;

	public Talentprotype data;

	public TalentData talentData;

	private bool m_IsEquiped;

	private new void Awake()
	{
		m_Select.SetActivate(active: false);
		m_equip.SetActivate(active: false);
		go_ActiveMask.SetActive(value: false);
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseDown = delegate
			{
				m_Select.SetActivate(active: true);
			};
			orAddComponent.On_MouseUp = delegate
			{
				m_Select.SetActivate(active: false);
			};
		}
		else
		{
			orAddComponent.On_MouseIn = delegate
			{
				m_Select.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				m_Select.SetActivate(active: false);
			};
		}
		orAddComponent.On_MouseClick = delegate
		{
			if (InstantiateViewNewNew.Instance != null)
			{
				InstantiateViewNewNew.Instance.OnTianFuItemClick(this);
			}
			if (InstantiateViewNewNew_mobile.Instance != null)
			{
				InstantiateViewNewNew_mobile.Instance.OnTianFuItemSelect(this, remove: true);
				InstantiateViewNewNew_mobile.Instance.OnTianFuItemClick(this);
			}
		};
	}

	public void SetData(Talentprotype d)
	{
		data = d;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (data.costDianShu > 0)
		{
			m_costpointtext.SetLocalText("+" + Mathf.Abs(data.costDianShu));
		}
		else
		{
			m_costpointtext.SetLocalText("-" + Mathf.Abs(data.costDianShu));
		}
		ColorUtility.TryParseHtmlString((data.costDianShu > 0) ? "#D3B884" : "#57AE5B", out var color);
		m_costpointtext.color = color;
		m_tianfunametext.SetLocalText(Stringlang.GetStr(data.name));
		m_IsEquiped = false;
		if (InstantiateViewNewNew.Instance != null)
		{
			m_IsEquiped = InstantiateViewNewNew.Instance.IsSelectedTianFuItem(this);
			if (data.quality < InstantiateViewNewNew.Instance.m_TianFuBgSps.Length)
			{
				m_tianfuicon.sprite = InstantiateViewNewNew.Instance.m_TianFuBgSps[data.quality];
			}
			else
			{
				m_tianfuicon.sprite = InstantiateViewNewNew.Instance.m_TianFuBgSps[0];
			}
		}
		if (InstantiateViewNewNew_mobile.Instance != null)
		{
			m_IsEquiped = InstantiateViewNewNew_mobile.Instance.IsSelectedTianFuItem(this);
			if (data.quality < InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps.Length)
			{
				m_tianfuicon.sprite = InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps[data.quality];
			}
			else
			{
				m_tianfuicon.sprite = InstantiateViewNewNew_mobile.Instance.m_TianFuBgSps[0];
			}
		}
		m_equip.SetActivate(m_IsEquiped);
		if (go_ActiveMask == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("name: " + base.gameObject.name + " parent3: " + base.transform.parent.parent.parent.name + " parent4: " + base.transform.parent.parent.parent.parent.name + " parent5: " + base.transform.parent.parent.parent.parent.parent.name);
			}
		}
		else
		{
			go_ActiveMask.SetActive(m_IsEquiped);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		talentData = GetItemData<TalentData>();
		if (talentData != null)
		{
			data = talentData.talentprotype;
			RefreshUI();
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
