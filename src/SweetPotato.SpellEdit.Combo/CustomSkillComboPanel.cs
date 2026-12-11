using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.SpellEdit.Combo;

public class CustomSkillComboPanel : SelectablePanelHolder
{
	public Button btn_Close;

	public Button btn_OK;

	[Header("技能选择")]
	public ToggleEx toggle_MiJi;

	public ToggleEx toggle_ZhaoShi;

	public UIItemGrid grid_Spell;

	private RectTransform m_GridRect;

	private float m_ContentHeight;

	private float m_SpellItemHeight;

	[Space]
	[SerializeField]
	private List<ComboChainItem> m_ChainItems = new List<ComboChainItem>();

	private TAOLU_TYPE m_TaoLu;

	private Canvas canvas;

	public Image img_MobileMask;

	public TMP_Dropdown sortDropdown;

	public TMP_InputField findInput;

	public MiJiItemSlot CurMiJiSpellItem { get; private set; }

	public NpcEntity m_Entity => WorldManager.Instance.m_PlayerEntity;

	private new void Awake()
	{
		m_GridRect = grid_Spell.GetComponent<RectTransform>();
		m_ContentHeight = m_GridRect.sizeDelta.y;
		m_SpellItemHeight = grid_Spell.m_template.GetComponent<RectTransform>().sizeDelta.y;
		btn_Close.onClick.AddListener(ClosePanel);
		btn_OK.onClick.AddListener(ClosePanel);
		toggle_MiJi.onValueChanged.AddListener(OnToggleValueChange);
		toggle_ZhaoShi.onValueChanged.AddListener(OnToggleValueChange);
		canvas = GetComponent<Canvas>();
		if ((bool)img_MobileMask)
		{
			img_MobileMask.GetComponent<Button>().onClick.AddListener(OnMobileMaskButtonClick);
			img_MobileMask.SetActivate(active: false);
		}
		sortDropdown.AddLocalOptions(LocalStringArray.bagtipsorts);
		sortDropdown.SetValueWithoutNotify(0);
		sortDropdown.onValueChanged.AddListener(OnRefresh);
		findInput.SetTextWithoutNotify("");
		findInput.onValueChanged.AddListener(OnRefresh);
		findInput.onSelect.AddListener(InpuFeildOnSelect);
		findInput.onDeselect.AddListener(InpuFeildOnDeselect);
		findInput.onEndEdit.AddListener(InpuFeildOnEndEdit);
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		findInput.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		findInput.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			findInput.text = "";
		}
	}

	private void OnRefresh(string value)
	{
		OnRefresh();
	}

	private void OnRefresh(int value)
	{
		OnRefresh();
	}

	private void OnRefresh()
	{
		ShowMiJi(toggle_MiJi.isOn);
	}

	private void SortAndFilter(List<Item> items)
	{
		if (!string.IsNullOrEmpty(findInput.text))
		{
			for (int num = items.Count - 1; num >= 0; num--)
			{
				if (!items[num].Name_NOS.Contains(findInput.text))
				{
					items.RemoveAt(num);
				}
			}
		}
		if (sortDropdown.value == 0)
		{
			return;
		}
		bool isAscending = sortDropdown.value == 1;
		items.Sort(delegate(Item a, Item b)
		{
			if (a == null)
			{
				if (b != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (b == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			int num2 = a.m_Quality.CompareTo(b.m_Quality);
			return (!isAscending) ? (-num2) : num2;
		});
	}

	private new void OnEnable()
	{
		base.OnEnable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	public void OpenPanel(TAOLU_TYPE type)
	{
		base.gameObject.SetActive(value: true);
		m_TaoLu = type;
		toggle_MiJi.isOn = true;
		ShowMiJi(isMiJi: true);
		List<List<long>> lianZhaoInfo = m_Entity.m_SpellManager.GetLianZhaoInfo((int)m_TaoLu, bCanCreate: true);
		if (lianZhaoInfo != null && lianZhaoInfo.Count == m_ChainItems.Count)
		{
			for (int i = 0; i < m_ChainItems.Count; i++)
			{
				m_ChainItems[i].InitItem(lianZhaoInfo[i], m_TaoLu);
			}
			if (canvas != null && LearnViewNew.Instance != null)
			{
				canvas.sortingOrder = LearnViewNew.Instance.Depth + 1;
			}
		}
	}

	public void OnMiJiItemSelect(MiJiItemSlot item, bool isShow)
	{
		if (!(item == null))
		{
			CurMiJiSpellItem = item;
			ShowOrHideSubtype(isShow);
			if (isShow)
			{
				item.RefreshEquipState();
			}
		}
	}

	public void OnToggleValueChange(bool isOn)
	{
		if (isOn)
		{
			ShowMiJi(toggle_MiJi.isOn);
		}
	}

	private void ShowMiJi(bool isMiJi)
	{
		if (m_Entity == null)
		{
			return;
		}
		if (CurMiJiSpellItem != null)
		{
			ShowOrHideSubtype(mbShow: false);
		}
		List<Item> list = new List<Item>();
		if (isMiJi)
		{
			list = m_Entity.m_MiJiMgr.GetMiJi((int)m_TaoLu).ConvertAll((UIItemData x) => x as Item);
		}
		else
		{
			for (int num = 34989; num <= 35020; num++)
			{
				if (num >= 34993 && num <= 35019)
				{
					continue;
				}
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
				if (itemPrototype != null)
				{
					int result = 0;
					if (int.TryParse(itemPrototype.miscvalue2, out result) && result == (int)m_TaoLu)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						list.Add(item);
						break;
					}
				}
			}
		}
		SortAndFilter(list);
		grid_Spell.DataProvider = list.ConvertAll((Converter<Item, UIItemData>)((Item x) => x));
		m_ContentHeight = m_GridRect.sizeDelta.y;
	}

	private void ShowOrHideSubtype(bool mbShow)
	{
		if (!(CurMiJiSpellItem == null))
		{
			CurMiJiSpellItem.mbexpand = mbShow;
			UIItemGrid gridSubType = CurMiJiSpellItem.gridSubType;
			RectTransform component = gridSubType.GetComponent<RectTransform>();
			RectTransform component2 = CurMiJiSpellItem.GetComponent<RectTransform>();
			if (mbShow)
			{
				component2.sizeDelta = new Vector2(y: 0f - component.anchoredPosition.y + component.rect.height, x: component2.sizeDelta.x);
				m_GridRect.sizeDelta = new Vector2(m_GridRect.sizeDelta.x, m_GridRect.sizeDelta.y + component.rect.height);
			}
			else
			{
				component2.sizeDelta = new Vector2(component2.sizeDelta.x, m_SpellItemHeight);
				m_GridRect.sizeDelta = new Vector2(m_GridRect.sizeDelta.x, m_ContentHeight);
			}
			gridSubType.transform.gameObject.SetActive(mbShow);
		}
	}

	public void RefreshSpellEquipState()
	{
		if (CurMiJiSpellItem != null)
		{
			CurMiJiSpellItem.RefreshEquipState();
		}
	}

	public void ClosePanel()
	{
		ShowOrHideSubtype(mbShow: false);
		CurMiJiSpellItem = null;
		base.gameObject.SetActive(value: false);
	}

	public void ShowOrHideMobileMask(bool isShow)
	{
		img_MobileMask.SetActivate(isShow);
	}

	private void OnMobileMaskButtonClick()
	{
		ShowOrHideMobileMask(isShow: false);
		OnEquipFinish();
		MPEventArgs e = new MPEventArgs(MPETypes.EQUIP_SPELLFROMTIP);
		e.Params.Add(0L);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void OnEquipFinish()
	{
		foreach (ComboChainItem chainItem in m_ChainItems)
		{
			chainItem.OnEquipFinish();
		}
	}

	public bool EquipSpell(int index, List<long> list)
	{
		return m_Entity.m_SpellManager.SetLianZhaoInfo((int)m_TaoLu, index, list);
	}

	public bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.EQUIP_SPELL)
		{
			List<List<long>> lianZhaoInfo = m_Entity.m_SpellManager.GetLianZhaoInfo((int)m_TaoLu);
			if (lianZhaoInfo == null || lianZhaoInfo.Count != m_ChainItems.Count)
			{
				return true;
			}
			for (int i = 0; i < m_ChainItems.Count; i++)
			{
				m_ChainItems[i].InitItem(lianZhaoInfo[i], m_TaoLu);
			}
		}
		return true;
	}
}
