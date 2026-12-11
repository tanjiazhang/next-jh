using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LunDaoSetView : MonoBehaviour
{
	[SerializeField]
	private LunDaoMainView mainView;

	public List<LunDaoSlot> m_slots = new List<LunDaoSlot>(5);

	public LunDaoSlot m_selectSlot;

	public Button m_selectSkill;

	public Transform m_CardBagContent;

	public Transform otherContent;

	public Transform m_Skill1BagContent;

	public Transform m_Skill2BagContent;

	public GameObject bagItem;

	public List<XOtherTool> m_BagToggleList = new List<XOtherTool>();

	public List<XOtherTool> m_SkillToggleList = new List<XOtherTool>();

	public Sprite[] m_ToggleSP;

	public Color[] m_ToggleCo;

	private int m_SortIndex;

	private List<UIItemData> list = new List<UIItemData>();

	private List<LunDaoCard> cards = new List<LunDaoCard>();

	private List<CardSkillInfo> skill1s = new List<CardSkillInfo>();

	private List<CardSkillInfo> skill2s = new List<CardSkillInfo>();

	public List<Button> btn_List = new List<Button>();

	public GameObject m_title;

	public GameObject m_title2;

	private void Awake()
	{
		if (mainView == null)
		{
			mainView = base.transform.parent.GetComponent<LunDaoMainView>();
		}
		for (int i = 0; i < m_BagToggleList.Count; i++)
		{
			m_BagToggleList[i].index = i;
			Button btn = m_BagToggleList[i].GetComponent<Button>();
			btn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				XOtherTool component = btn.GetComponent<XOtherTool>();
				if (component.index >= 6)
				{
					for (int j = 6; j < m_BagToggleList.Count; j++)
					{
						if (j != component.index)
						{
							m_BagToggleList[j].isSelected = false;
							m_BagToggleList[j].GetComponent<Image>().sprite = m_ToggleSP[1];
							m_BagToggleList[j].transform.Find("title").GetComponent<TextMeshProUGUI>().color = m_ToggleCo[1];
						}
					}
				}
				component.isSelected = !component.isSelected;
				m_SortIndex = component.index;
				btn.GetComponent<Image>().sprite = m_ToggleSP[(!component.isSelected) ? 1u : 0u];
				btn.transform.Find("title").GetComponent<TextMeshProUGUI>().color = m_ToggleCo[(!component.isSelected) ? 1u : 0u];
				ClearCardBag();
				RefreshCardBag();
			});
		}
		for (int num = 0; num < m_SkillToggleList.Count; num++)
		{
			m_SkillToggleList[num].index = num;
			Button btn2 = m_SkillToggleList[num].GetComponent<Button>();
			btn2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				XOtherTool component = btn2.GetComponent<XOtherTool>();
				component.isSelected = !component.isSelected;
				m_SortIndex = component.index;
				btn2.GetComponent<Image>().sprite = m_ToggleSP[(!component.isSelected) ? 1u : 0u];
				btn2.transform.Find("title").GetComponent<TextMeshProUGUI>().color = m_ToggleCo[(!component.isSelected) ? 1u : 0u];
				ClearSkillBag();
				RefreshSkillBag();
			});
		}
		m_title2.SetActivate(active: false);
	}

	public void OnBagSelect(Item item, LunDaoCard card)
	{
		if (m_selectSlot != null && m_selectSlot.card.m_id != 1)
		{
			SetCardSlot(item);
			return;
		}
		for (int i = 0; i < cards.Count; i++)
		{
			cards[i].SetMaskState(active: false);
		}
		card.SetMaskState(active: true, close: false, CardColor.ConfigSelect);
	}

	public void OnSlotSelect(int slotID)
	{
		if (slotID == 1)
		{
			mainView.yindao.OnNextYindao();
		}
		for (int i = 0; i < m_slots.Count; i++)
		{
			if (i != slotID)
			{
				m_slots[i].isSelect = false;
			}
		}
		m_slots[slotID].isSelect = !m_slots[slotID].isSelect;
		m_selectSlot = (m_slots[slotID].isSelect ? m_slots[slotID] : null);
		m_title.SetActivate(m_slots[slotID].isSelect);
		if (m_slots[slotID].isSelect)
		{
			for (int j = 0; j < cards.Count; j++)
			{
				cards[j].SetMaskState(active: false);
			}
		}
		RefreshSetCardView();
	}

	public void RefreshSetSkillView()
	{
		ClearSkillBag();
		RefreshSkillBag();
	}

	public void RefreshSetCardView()
	{
		ClearCardBag();
		RefreshCardBag();
		RefreshSlot();
	}

	public void RefreshSlot()
	{
		Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(68006L, IncEqu: false);
		m_slots[0].prop_item = firstItem;
		m_slots[0].Refresh();
		List<int> cardSlots = WorldManager.Instance.m_PlayerEntity.m_CardSlots;
		for (int i = 0; i < cardSlots.Count; i++)
		{
			List<UIItemData> itemByType = (WorldManager.Instance.GetEntity(cardSlots[i]) as NpcEntity).m_itemStorage.GetItemByType(5, 0);
			firstItem = ((itemByType.Count != 0) ? (itemByType[0] as Item) : mainView.CreateCardItem(cardSlots[i], isInit: false));
			m_slots[i + 1].prop_item = firstItem;
			m_slots[i + 1].Refresh();
		}
	}

	private bool ActiveCondition(Item item)
	{
		int num = 0;
		if (item.m_pProtoId <= 68005)
		{
			item.m_cardInfo.Split("|");
		}
		else
		{
			item.Proto_NOS().miscvalue3.Split("|");
		}
		NpcEntity entity = WorldManager.Instance.GetEntity(int.Parse(item.m_cardInfo)) as NpcEntity;
		int entityCardCamp = mainView.GetEntityCardCamp(entity);
		for (int i = 0; i < m_BagToggleList.Count - 4; i++)
		{
			if (m_BagToggleList[i].isSelected && entityCardCamp == i)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			return false;
		}
		return true;
	}

	private bool ActiveConditionSkill(CardSkillInfo skill)
	{
		int num = 0;
		for (int i = 0; i < m_SkillToggleList.Count; i++)
		{
			if (m_SkillToggleList[i].isSelected && skill.m_quality == (CardQuality)i)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			return false;
		}
		return true;
	}

	public void CloseSelect()
	{
		for (int i = 0; i < btn_List.Count; i++)
		{
			btn_List[i].transform.Find("select").GetComponent<Image>().enabled = false;
		}
	}

	private List<LunDaoCard> BagSort(List<LunDaoCard> list)
	{
		if (m_SortIndex == 6)
		{
			list.Sort(delegate(LunDaoCard v1, LunDaoCard v2)
			{
				if (v1.m_baseAck < v2.m_baseAck)
				{
					return 1;
				}
				return (v1.m_baseAck > v2.m_baseAck) ? (-1) : 0;
			});
		}
		else if (m_SortIndex == 7)
		{
			list.Sort(delegate(LunDaoCard v1, LunDaoCard v2)
			{
				if (v1.m_baseHp < v2.m_baseHp)
				{
					return 1;
				}
				return (v1.m_baseHp > v2.m_baseHp) ? (-1) : 0;
			});
		}
		else if (m_SortIndex == 8)
		{
			list.Sort(delegate(LunDaoCard v1, LunDaoCard v2)
			{
				if (v1.m_CardLevel < v2.m_CardLevel)
				{
					return 1;
				}
				return (v1.m_CardLevel > v2.m_CardLevel) ? (-1) : 0;
			});
		}
		else
		{
			_ = m_SortIndex;
			_ = 9;
		}
		return list;
	}

	public void RefreshCardBag()
	{
		this.list.Clear();
		List<long> list = new List<long>();
		for (int i = 0; i < WorldManager.Instance.m_PlayerEntity.m_Friend.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(WorldManager.Instance.m_PlayerEntity.m_Friend[i]) is NpcEntity)
			{
				list.Add(WorldManager.Instance.m_PlayerEntity.m_Friend[i]);
			}
		}
		foreach (int cardSlot in WorldManager.Instance.m_PlayerEntity.m_CardSlots)
		{
			if (list.Contains(cardSlot))
			{
				list.Remove(cardSlot);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			List<UIItemData> itemByType = (WorldManager.Instance.GetEntity(list[j]) as NpcEntity).m_itemStorage.GetItemByType(5, 0);
			if (itemByType.Count == 0)
			{
				this.list.Add(mainView.CreateCardItem(list[j], isInit: false));
			}
			else
			{
				this.list.Add(itemByType[0]);
			}
		}
		int num = 0;
		for (int k = 0; k < m_BagToggleList.Count - 4; k++)
		{
			if (num > 0)
			{
				break;
			}
			if (m_BagToggleList[k].isSelected)
			{
				num++;
			}
		}
		cards.Clear();
		for (int l = 0; l < this.list.Count; l++)
		{
			Item item = this.list[l] as Item;
			if (item.m_pProtoId != 68006 && (num <= 0 || ActiveCondition(item)))
			{
				GameObject gameObject;
				if (m_CardBagContent.Find($"Item{l}") != null)
				{
					gameObject = m_CardBagContent.Find($"Item{l}").gameObject;
				}
				else
				{
					gameObject = Object.Instantiate(bagItem);
					gameObject.name = $"Item{l}";
				}
				LunDaoCard component = gameObject.GetComponent<LunDaoCard>();
				component.OnInit(item);
				gameObject.SetActivate(active: true);
				cards.Add(component);
			}
		}
		cards = BagSort(cards);
		for (int m = 0; m < cards.Count; m++)
		{
			cards[m].transform.SetParent(otherContent, worldPositionStays: false);
			cards[m].transform.SetActivate(active: false);
		}
		for (int n = 0; n < cards.Count; n++)
		{
			cards[n].transform.SetParent(m_CardBagContent, worldPositionStays: false);
			cards[n].transform.SetActivate(active: true);
		}
	}

	private void SkillSort(List<int> list)
	{
		skill1s.Clear();
		skill2s.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			if (LunDaoCardSkill.cardSkillInfo.ContainsKey(list[i]))
			{
				CardSkillInfo item = LunDaoCardSkill.cardSkillInfo[list[i]];
				if (LunDaoCardSkill.cardSkillInfo[list[i]].m_createType == CardCreateType.ZhuDong)
				{
					skill1s.Add(item);
				}
				else
				{
					skill2s.Add(item);
				}
			}
		}
	}

	public void RefreshSkillBag()
	{
		List<int> cardSkills = WorldManager.Instance.m_PlayerEntity.GetCardSkills();
		SkillSort(cardSkills);
		btn_List.Clear();
		int num = 0;
		for (int i = 0; i < m_SkillToggleList.Count; i++)
		{
			if (num > 0)
			{
				break;
			}
			if (m_SkillToggleList[i].isSelected)
			{
				num++;
			}
		}
		for (int j = 0; j < skill1s.Count; j++)
		{
			if (num > 0 && !ActiveConditionSkill(skill1s[j]))
			{
				continue;
			}
			GameObject gameObject = (m_Skill1BagContent.Find("Item(Clone)") ? m_Skill1BagContent.Find("Item(Clone)").gameObject : Object.Instantiate(mainView.btn_Skill.gameObject, m_Skill1BagContent));
			gameObject.SetActivate(active: true);
			gameObject.name = "Item(Used)";
			Button btn = gameObject.GetComponent<Button>();
			LunDaoSkillButton tool = btn.GetOrAddComponent<LunDaoSkillButton>();
			tool.skill = skill1s[j];
			btn.transform.Find("root").SetActivate(active: false);
			btn.transform.Find("name").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(skill1s[j].m_name));
			btn.transform.Find("select").GetComponent<Image>().enabled = false;
			btn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (m_selectSkill != null)
				{
					LunDaoSkillButton orAddComponent = m_selectSkill.GetOrAddComponent<LunDaoSkillButton>();
					for (int k = 0; k < mainView.m_PlayerCard.m_info.m_skill1.Count; k++)
					{
						if (mainView.m_PlayerCard.m_info.m_skill1[k].m_id == tool.skill.m_id)
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillequiped);
							return;
						}
					}
					string[] array = mainView.m_PlayerCard.prop_Item.m_cardSkill1.Split('|');
					array[orAddComponent.skillIndex] = tool.skill.m_id.ToString();
					mainView.m_PlayerCard.prop_Item.m_cardSkill1 = string.Join("|", array);
					mainView.m_PlayerCard.OnInit(mainView.m_PlayerCard.prop_Item);
					mainView.OnRefreshSkillButtonItem(orAddComponent.index, tool.skill);
					mainView.yindao.OnNextYindao();
				}
				else
				{
					CloseSelect();
					mainView.OnEntityShow(mainView.m_PlayerCard);
					btn.transform.Find("select").GetComponent<Image>().enabled = true;
					LunDaoSkillButton component = btn.transform.GetComponent<LunDaoSkillButton>();
					component.skill.m_curInfo.m_Owner = mainView.m_PlayerCard;
					mainView.m_PlayerCard.SetSkillCurValue(component.skill);
					mainView.OnRefreshSkillItem(component.skill);
				}
			});
			btn_List.Add(btn);
			btn.image.sprite = mainView.sp_SklllQuality[(int)skill1s[j].m_quality];
			btn.SetActivate(active: true);
		}
		for (int num2 = 0; num2 < skill2s.Count; num2++)
		{
			if (num > 0 && !ActiveConditionSkill(skill2s[num2]))
			{
				continue;
			}
			GameObject gameObject2 = (m_Skill2BagContent.Find("Item(Clone)") ? m_Skill2BagContent.Find("Item(Clone)").gameObject : Object.Instantiate(mainView.btn_Skill.gameObject, m_Skill2BagContent));
			gameObject2.SetActivate(active: true);
			gameObject2.name = "Item(Used)";
			Button btn2 = gameObject2.GetComponent<Button>();
			LunDaoSkillButton tool2 = btn2.GetOrAddComponent<LunDaoSkillButton>();
			tool2.skill = skill2s[num2];
			btn2.transform.Find("root").SetActivate(active: false);
			btn2.transform.Find("name").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(skill2s[num2].m_name));
			btn2.transform.Find("select").GetComponent<Image>().enabled = false;
			btn2.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (m_selectSkill != null)
				{
					LunDaoSkillButton orAddComponent = m_selectSkill.GetOrAddComponent<LunDaoSkillButton>();
					for (int k = 0; k < mainView.m_PlayerCard.m_info.m_skill2.Count; k++)
					{
						if (mainView.m_PlayerCard.m_info.m_skill2[k].m_id == tool2.skill.m_id)
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillequiped);
							return;
						}
					}
					string[] array = mainView.m_PlayerCard.prop_Item.m_cardSkill2.Split('|');
					array[orAddComponent.skillIndex] = tool2.skill.m_id.ToString();
					mainView.m_PlayerCard.prop_Item.m_cardSkill2 = string.Join("|", array);
					mainView.m_PlayerCard.OnInit(mainView.m_PlayerCard.prop_Item);
					mainView.OnRefreshSkillButtonItem(orAddComponent.index, tool2.skill);
				}
				else
				{
					CloseSelect();
					mainView.OnEntityShow(mainView.m_PlayerCard);
					btn2.transform.Find("select").GetComponent<Image>().enabled = true;
					LunDaoSkillButton component = btn2.transform.GetComponent<LunDaoSkillButton>();
					component.skill.m_curInfo.m_Owner = mainView.m_PlayerCard;
					mainView.m_PlayerCard.SetSkillCurValue(component.skill);
					mainView.OnRefreshSkillItem(component.skill);
				}
			});
			btn_List.Add(btn2);
			btn2.image.sprite = mainView.sp_SklllQuality[(int)skill2s[num2].m_quality];
			btn2.SetActivate(active: true);
		}
	}

	public void ClearSkillBag()
	{
		for (int i = 0; i < btn_List.Count; i++)
		{
			btn_List[i].name = "Item(Clone)";
			btn_List[i].SetActivate(active: false);
		}
	}

	public void ClearCardBag()
	{
		for (int i = 0; i < m_CardBagContent.childCount; i++)
		{
			m_CardBagContent.Find($"Item{i}").SetActivate(active: false);
		}
	}

	public void SetCardSlot(Item item)
	{
		m_slots[m_selectSlot.slotID].prop_item = item;
		CardSetInfo.SetSlotInfo(m_selectSlot.slotID - 1, int.Parse(item.m_cardInfo.Split("|")[0]));
		RefreshSetCardView();
		mainView.yindao.OnNextYindao();
	}
}
