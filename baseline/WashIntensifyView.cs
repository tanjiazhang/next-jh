using System.Collections.Generic;
using SweetPotato;
using SweetPotato.WashIntensify;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WashIntensifyView : Form
{
	public static WashIntensifyView Instance;

	public TMP_InputField _InputField;

	public Button btn_Close;

	public ItemDetailView itemDetail;

	[Header("ItemPart")]
	public Toggle[] togs_Screen;

	public TextMeshProUGUI titleText;

	public WashIntensifyItemAdapter adapter_Item;

	public Image itemMask;

	private List<UIItemData> lst_Provider;

	[Header("PanelPart")]
	private WashIntensifyPanelSelectAdapter adapter_Panel;

	public WashPanel panel_Wash;

	public IntensifyPanel panel_Intensify;

	private ISubPanel m_CurPanel;

	private ItemStorage playerStorage;

	private List<UIItemData> playerEquip = new List<UIItemData>();

	private LivingType livingType;

	private static readonly int WEAPON = 1;

	private static readonly int ARMOR = 2;

	private static readonly int JEWELRY = 3;

	private static readonly Dictionary<int, LivingType> panelDict = new Dictionary<int, LivingType>
	{
		{
			39427,
			LivingType.L_WASH
		},
		{
			39428,
			LivingType.L_INTENSIFY
		}
	};

	private List<string> types;

	public Item selectedItem { get; private set; }

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WashIntensify);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.WashIntensify);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_WASHVIEW;
	}

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		types = new List<string>
		{
			LocalString.title_all,
			LocalString.title_wuqi,
			LocalString.title_fangju,
			LocalString.peishi
		};
		btn_Close.onClick.RemoveAllListeners();
		btn_Close.onClick.AddListener(OnClickClose);
		for (int i = 0; i < togs_Screen.Length; i++)
		{
			Toggle toggle = togs_Screen[i];
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				_InputField.SetTextWithoutNotify("");
				SetToggleText(toggle);
				OnItemToggleClick(isOn);
			});
		}
		itemMask.SetActivate(active: false);
		panel_Wash.SetActivate(active: false);
		panel_Intensify.SetActivate(active: false);
		_InputField.onValueChanged.AddListener(delegate
		{
			OnItemToggleClick(arg0: true);
		});
	}

	protected override void Update()
	{
		base.Update();
	}

	public void Show(LivingType type)
	{
		if (type != LivingType.L_WASH && type != LivingType.L_INTENSIFY)
		{
			OnClickClose();
			return;
		}
		livingType = type;
		RefreshAdapterAndPanel();
	}

	private void RefreshAdapterAndPanel()
	{
		ShowCostItemInfo(null);
		GetEquip();
		togs_Screen[0].SetIsOnWithoutNotify(value: true);
		for (int i = 0; i < togs_Screen.Length; i++)
		{
			SetToggleText(togs_Screen[i]);
		}
		OnItemToggleClick(arg0: true);
		CanShowPanel();
		OpenPanel();
		adapter_Item.SetNormalizedPosition(1.0);
	}

	private void GetEquip()
	{
		if (playerStorage == null)
		{
			playerStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		}
		playerEquip.Clear();
		List<UIItemData> list = new List<UIItemData>();
		Item item = null;
		for (int i = WEAPON; i <= JEWELRY; i++)
		{
			list = playerStorage.GetEquipItemsByType(i, -1);
			for (int j = 0; j < list.Count; j++)
			{
				item = list[j] as Item;
				if (LivingAssemblyConfig.IsWashData(item.m_pProtoId))
				{
					playerEquip.Add(item);
				}
			}
		}
		list.Clear();
		if (livingType != LivingType.L_INTENSIFY)
		{
			return;
		}
		for (int k = 0; k < playerEquip.Count; k++)
		{
			item = playerEquip[k] as Item;
			if (LivingAssemblyConfig.GetIntensifySingle(item.m_pProtoId) == null)
			{
				list.Add(playerEquip[k]);
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			playerEquip.Remove(list[l]);
		}
	}

	private void SetToggleText(Toggle toggle)
	{
		TextMeshProUGUI textMeshProUGUI = toggle.transform.FindChildCustom<TextMeshProUGUI>();
		if (textMeshProUGUI != null)
		{
			Color color;
			if (toggle.isOn)
			{
				ColorUtility.TryParseHtmlString("#141313", out color);
				textMeshProUGUI.fontSize = 46f;
			}
			else
			{
				ColorUtility.TryParseHtmlString("#999999", out color);
				textMeshProUGUI.fontSize = 44f;
			}
			textMeshProUGUI.color = color;
		}
	}

	private void OnItemToggleClick(bool arg0)
	{
		if (!arg0)
		{
			return;
		}
		selectedItem = null;
		lst_Provider = new List<UIItemData>();
		for (int i = 0; i < togs_Screen.Length; i++)
		{
			if (togs_Screen[i].isOn)
			{
				titleText.SetLocalText(types[i]);
				switch (i)
				{
				case 0:
					GetEquipByType(-1, -1, -1);
					break;
				case 1:
					GetEquipByType(1, 0, 7);
					break;
				case 2:
					GetEquipByType(2, 20, 23);
					break;
				case 3:
					GetEquipByType(3, 40, 44);
					break;
				}
				break;
			}
		}
		FilterItem();
		adapter_Item.AutoSelectFirst();
		adapter_Item.SetItems(lst_Provider);
		if (lst_Provider.Count > 0)
		{
			selectedItem = lst_Provider[0] as Item;
		}
		RefreshPanel();
		adapter_Item.SetNormalizedPosition(1.0);
	}

	private void GetEquipByType(int partType, int start, int end)
	{
		Item item = null;
		ItemEquip itemEquip = null;
		for (int i = 0; i < playerEquip.Count; i++)
		{
			if (!(playerEquip[i] is Item item2))
			{
				continue;
			}
			if (partType == -1)
			{
				lst_Provider.Add(item2);
				continue;
			}
			itemEquip = item2.GetEquip();
			if (itemEquip.partTypeId == partType && itemEquip.subTypeId >= start && itemEquip.subTypeId < end)
			{
				lst_Provider.Add(item2);
			}
		}
	}

	private void FilterItem()
	{
		if (string.IsNullOrEmpty(_InputField.text))
		{
			return;
		}
		for (int num = lst_Provider.Count - 1; num >= 0; num--)
		{
			if (lst_Provider[num] is Item item && !item.Name_NOS.Contains(_InputField.text))
			{
				lst_Provider.Remove(item);
			}
		}
	}

	public void OnItemSelect(UIItemData data)
	{
		Item item = data as Item;
		if (item != selectedItem)
		{
			selectedItem = item;
			RefreshPanel();
			adapter_Item.RefreshAllVH();
		}
	}

	public void EnableOrDisableItemMask(bool enable)
	{
		itemMask.SetActivate(enable);
	}

	private void InitPanelSelectAdapter()
	{
		int num = -1;
		int currentIndex = -1;
		List<PanelSelectItemModel> list = new List<PanelSelectItemModel>();
		PanelSelectItemModel panelSelectItemModel = null;
		foreach (KeyValuePair<int, LivingType> item in panelDict)
		{
			if (playerStorage.GetItemCount(item.Key) > 0)
			{
				panelSelectItemModel = new PanelSelectItemModel();
				panelSelectItemModel.panelType = item.Value;
				list.Add(panelSelectItemModel);
				num++;
				if (livingType == item.Value)
				{
					currentIndex = num;
				}
			}
		}
		adapter_Panel.SetItems(list);
		adapter_Panel.SelectHolder(currentIndex);
	}

	public void SwitchPanel(LivingType type)
	{
		if (!(m_CurPanel != null) || m_CurPanel.PanelType != type)
		{
			livingType = type;
			RefreshAdapterAndPanel();
		}
	}

	private bool CanShowPanel()
	{
		if (playerEquip.Count == 0)
		{
			switch (livingType)
			{
			case LivingType.L_WASH:
				Tools.MsgBox(LocalString.noweapontohuiduan, null, confirmBtnOnly: true);
				break;
			case LivingType.L_INTENSIFY:
				Tools.MsgBox(LocalString.noweapontochuilian, null, confirmBtnOnly: true);
				break;
			}
			return false;
		}
		return true;
	}

	private void OpenPanel()
	{
		CloseCurPanel();
		switch (livingType)
		{
		case LivingType.L_WASH:
			m_CurPanel = panel_Wash;
			break;
		case LivingType.L_INTENSIFY:
			m_CurPanel = panel_Intensify;
			break;
		}
		m_CurPanel.OpenPanel(selectedItem);
	}

	private void RefreshPanel()
	{
		if (!(m_CurPanel == null))
		{
			m_CurPanel.RefreshPanel(selectedItem);
		}
	}

	private void CloseCurPanel()
	{
		if (m_CurPanel != null)
		{
			m_CurPanel.ClosePanel();
			m_CurPanel = null;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		CloseCurPanel();
		CommonTipView.Instance?.CloseAllTips();
	}

	public void OnBtnDoComplete()
	{
		ShowCostItemInfo(null);
		adapter_Item.RefreshAllVH();
		m_CurPanel.RefreshPanel();
	}

	public void CheckCost(bool enough)
	{
		m_CurPanel.CheckCost(enough);
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public void ShowCostItemInfo(Item item)
	{
		if (item == null || item == itemDetail.showingitem)
		{
			itemDetail.ShowItem(null);
			return;
		}
		itemDetail.ShowItem(item);
		itemDetail.HideButtons();
	}
}
