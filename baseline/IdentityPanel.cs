using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IdentityPanel : MonoBehaviour
{
	public Button closeBtn;

	public TextMeshProUGUI titleText;

	public TextMeshProUGUI des0Text;

	public TextMeshProUGUI des1Text;

	public MyButtonsGroup btnGroup;

	public TextMeshProUGUI stuntNameText;

	public TextMeshProUGUI stuntDesText;

	public TextMeshProUGUI conditionText;

	public GameObject inactivateGO;

	public ScrollRect scrollRect;

	public RectTransform contentRect;

	public RectTransform startPointRect;

	public List<IdentityStuntSlot> stuntSlots;

	public RectTransform m_lockbg;

	public RectTransform m_tejichengzhangluxian;

	public Sprite m_TitleBgJieshuoSP;

	public Sprite m_TitleBgWeiJieshuoSP;

	public RectTransform m_ZhuGong;

	public TextMeshProUGUI m_ZhuGongText;

	public RectTransform m_ShuXing;

	public UIItemGrid m_AttriGrid;

	public Button m_EquipBtn;

	public Button m_UnEquipBtn;

	private List<IdentityPrototype> typeIdentities;

	private void Awake()
	{
		closeBtn.onClick.AddListener(delegate
		{
			base.gameObject.SetActivate(active: false);
			AudioController.PlayBtn("system_tongyongguan");
		});
	}

	public void ShowIdentity(int index)
	{
		m_lockbg.SetActivate(active: false);
		base.gameObject.SetActivate(active: true);
		typeIdentities = IdentityView.Instance.TypeIdentities;
		btnGroup.ReCalcButtons();
		int num = typeIdentities.Count - btnGroup.m_Buttons.Count;
		for (int i = 0; i < num; i++)
		{
			btnGroup.m_Buttons.Add(Object.Instantiate(btnGroup.m_Buttons[0], btnGroup.transform));
		}
		for (int j = 0; j < btnGroup.m_Buttons.Count; j++)
		{
			btnGroup.m_Buttons[j].SetActivate(j < typeIdentities.Count);
			if (j < typeIdentities.Count)
			{
				btnGroup.m_Buttons[j].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(typeIdentities[j].typeName));
				int selectIndex = j;
				btnGroup.m_Buttons[j].onClick.AddListener(delegate
				{
					btnGroup.clickedButtonIndex = selectIndex;
					OnBtnGroupClick();
					SetBtnColor(selectIndex);
				});
			}
		}
		btnGroup.ClickButton(index);
		switch ((IdentityPrototype.IdentityType)IdentityView.Instance.GetPlayerIdentity(typeIdentities[btnGroup.clickedButtonIndex]).group)
		{
		case IdentityPrototype.IdentityType.Begin:
			AudioController.PlayBtn("system_shengfensh");
			break;
		case IdentityPrototype.IdentityType.Xueshi:
			AudioController.PlayBtn("system_shengfenxs");
			break;
		case IdentityPrototype.IdentityType.Jiyi:
			AudioController.PlayBtn("system_shengfenjy");
			break;
		case IdentityPrototype.IdentityType.Teshu:
			AudioController.PlayBtn("system_shengfents");
			break;
		}
	}

	private void SetBtnColor(int index)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		for (int i = 0; i < btnGroup.m_Buttons.Count; i++)
		{
			TextMeshProUGUI componentInChildren = btnGroup.m_Buttons[i].GetComponentInChildren<TextMeshProUGUI>();
			if (ColorUtility.TryParseHtmlString((i == index) ? "#ffeca9" : "#c9c9c9", out var color))
			{
				componentInChildren.color = color;
			}
		}
	}

	public void OnBtnGroupClick()
	{
		AudioController.PlayBtn("system_shengfendian");
		IdentityPrototype identityPrototype = null;
		identityPrototype = typeIdentities[btnGroup.clickedButtonIndex];
		StuntPrototype firstLevelStuntPrototype = (from e in StuntPrototype.GetByAttriType((AttriType)identityPrototype.type)
			where e.level == 0
			select e).FirstOrDefault();
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(firstLevelStuntPrototype.id))
		{
			m_lockbg.SetActivate(active: false);
			m_ZhuGong.SetActivate(active: true);
			m_ShuXing.SetActivate(active: true);
			titleText.SetLocalText(Stringlang.GetStr(identityPrototype.typeName) + "·" + Stringlang.GetStr(identityPrototype.levelName));
			des0Text.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(identityPrototype.levelDes)));
			des1Text.SetLocalText("");
			m_ZhuGong.GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(identityPrototype.typeName));
			m_ZhuGongText.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(identityPrototype.des1)));
			List<StuntPrototype> list = (from e in StuntPrototype.GetByAttriType((AttriType)identityPrototype.type)
				where e.level > 0
				select e).ToList();
			int num = list.Count - stuntSlots.Count;
			for (int num2 = 0; num2 < num; num2++)
			{
				stuntSlots.Add(Object.Instantiate(stuntSlots[0], contentRect));
			}
			List<IdentityStuntSlot> list2 = new List<IdentityStuntSlot>();
			for (int num3 = 0; num3 < stuntSlots.Count; num3++)
			{
				stuntSlots[num3].SetActivate(num3 < list.Count);
				if (num3 < list.Count)
				{
					stuntSlots[num3].Refresh(list[num3]);
					list2.Add(stuntSlots[num3]);
				}
			}
			list2.Sort(delegate(IdentityStuntSlot v1, IdentityStuntSlot v2)
			{
				if (v1.Stunt.level > v2.Stunt.level)
				{
					return 1;
				}
				return (v1.Stunt.level < v2.Stunt.level) ? (-1) : 0;
			});
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				bool flag = num4 % 2 == 0;
				if (num4 < list2.Count - 1)
				{
					list2[num4].SetLine(flag);
				}
				if (num4 == 0)
				{
					list2[num4].SetPosition(startPointRect.localPosition);
				}
				else
				{
					list2[num4].transform.position = (flag ? list2[num4 - 1].UpPoint : list2[num4 - 1].DownPoint);
				}
				list2[num4].transform.SetAsLastSibling();
			}
			if (list2.Count > 0)
			{
				list2[0].OnClickEvent();
			}
			scrollRect.SetActivate(active: true);
			contentRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, startPointRect.localPosition.x * 2f + 251f * (float)list2.Count);
			scrollRect.horizontalNormalizedPosition = 0f;
			m_tejichengzhangluxian.SetActivate(active: true);
			List<UIItemData> list3 = new List<UIItemData>();
			foreach (int item in identityPrototype.m_AttriId)
			{
				IdentityAttriInfo identityAttriInfo = new IdentityAttriInfo();
				identityAttriInfo.attriType = item;
				list3.Add(identityAttriInfo);
			}
			m_AttriGrid.DataProvider = list3;
			int skillLevel = 0;
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(list[num5].id) && list[num5].level > skillLevel)
				{
					skillLevel = list[num5].level;
				}
			}
			IdentityPrototype identityPrototype2 = (from e in IdentityPrototype.mTemplateList
				where e.Value.level == skillLevel && e.Value.type == firstLevelStuntPrototype.stunt_type
				select e.Value).FirstOrDefault();
			IdentityPrototype identityPrototype3 = (from e in IdentityPrototype.mTemplateList
				where e.Value.level == skillLevel && e.Value.type == firstLevelStuntPrototype.stunt_type
				select e.Value).FirstOrDefault();
			if (identityPrototype2 != null)
			{
				if (identityPrototype2.level == 0)
				{
					titleText.SetLocalText(Stringlang.GetStr(identityPrototype2.typeName));
				}
				else
				{
					titleText.SetLocalText(Stringlang.GetStr(identityPrototype3.typeName) + "·" + Stringlang.GetStr(identityPrototype3.levelName));
				}
			}
		}
		else
		{
			IdentityPrototype identityPrototype4 = (from e in IdentityPrototype.mTemplateList
				where e.Value.level == firstLevelStuntPrototype.level && e.Value.type == firstLevelStuntPrototype.stunt_type
				select e.Value).FirstOrDefault();
			titleText.SetLocalText(LocalString.unknownidentity);
			des0Text.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(identityPrototype4.getConditionDes)));
			des1Text.SetLocalText("");
			m_lockbg.SetActivate(active: true);
			stuntNameText.SetLocalText("");
			stuntDesText.SetLocalText("");
			conditionText.SetLocalText("");
			inactivateGO.SetActivate(active: false);
			m_ZhuGong.SetActivate(active: false);
			m_ShuXing.SetActivate(active: false);
			m_tejichengzhangluxian.SetActivate(active: false);
			scrollRect.SetActivate(active: false);
			m_EquipBtn.SetActivate(active: false);
			m_UnEquipBtn.SetActivate(active: false);
		}
	}

	public void InactivateSlotEffect()
	{
		for (int i = 0; i < stuntSlots.Count; i++)
		{
			stuntSlots[i].SetEffect(active: false);
		}
	}

	public void ShowStunt(StuntPrototype stunt)
	{
		bool flag = WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(stunt.id);
		stuntNameText.SetLocalText(Stringlang.GetStr(stunt.name));
		if (ColorUtility.TryParseHtmlString(flag ? "#FFB556" : "#8e8f8e", out var color))
		{
			stuntNameText.color = color;
		}
		stuntDesText.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(stunt.description)));
		conditionText.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(stunt.unlockcondition)));
		inactivateGO.SetActivate(!flag);
		m_EquipBtn.SetActivate(active: false);
		m_UnEquipBtn.SetActivate(active: false);
		if (stunt.autoEquip == 0 || !flag)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(stunt.id))
		{
			m_UnEquipBtn.SetActivate(active: true);
			m_UnEquipBtn.onClick.RemoveAllListeners();
			m_UnEquipBtn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_shengfendian");
				WorldManager.Instance.m_PlayerEntity.m_StuntManager.UnEquipStunt(stunt.id);
				ShowStunt(stunt);
				Tools.ShowItemUsedPop(LocalString.losteffect);
			});
		}
		else
		{
			m_EquipBtn.SetActivate(active: true);
			m_EquipBtn.onClick.RemoveAllListeners();
			m_EquipBtn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_shengfendian");
				WorldManager.Instance.m_PlayerEntity.m_StuntManager.EquipStunt(stunt.id);
				ShowStunt(stunt);
				Tools.ShowItemUsedPop(LocalString.geteffect2);
			});
		}
	}
}
