using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponTransformView : Form
{
	public List<Toggle> toggles;

	public MyButtonsGroup btnGroup;

	public ItemTransformAdapter itemTransformAdapter;

	public TMP_Dropdown dropdown_BagSort;

	public TMP_Dropdown dropdown_BagLevel;

	public TMP_InputField m_InputField;

	public RectTransform itemInfo;

	public RawImage m_RawImage;

	public Image itemIcon;

	public TextMeshProUGUI itemName;

	public TextMeshProUGUI itemDes;

	public TextMeshProUGUI itemSource;

	public Button replaceCurBtn;

	public Button replaceAllBtn;

	public Button cancelBtn;

	public TextMeshProUGUI equipText;

	public Button tipBtn;

	public RectTransform tipRect;

	private ItemTransformModel selectModel;

	private ItemStorage storage;

	private List<Item> datas = new List<Item>();

	private NpcEntity npcEntity;

	private List<ItemTransformModel> showdatas = new List<ItemTransformModel>();

	private List<ItemTransformModel> data = new List<ItemTransformModel>();

	private bool isDragging;

	private float lastMouseX;

	private float touchDistance;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(j, isOn);
			});
		}
		replaceAllBtn.onClick.AddListener(delegate
		{
			Transform(isOn: true, isall: true);
		});
		replaceCurBtn.onClick.AddListener(delegate
		{
			Transform(isOn: true, isall: false);
		});
		cancelBtn.onClick.AddListener(delegate
		{
			MessageBox.Instance.Show(LocalString.canceltransform, delegate
			{
				Transform(isOn: false, isall: true);
			});
		});
		dropdown_BagSort.AddLocalOptions(LocalStringArray.bagtipsorts);
		dropdown_BagLevel.AddLocalOptions(LocalStringArray.bagtiplevels);
		dropdown_BagLevel.SetValueWithoutNotify(0);
		dropdown_BagSort.SetValueWithoutNotify(0);
		dropdown_BagSort.onValueChanged.AddListener(delegate
		{
			RefreshAdapter();
		});
		dropdown_BagLevel.onValueChanged.AddListener(delegate
		{
			RefreshAdapter();
		});
		m_InputField.SetTextWithoutNotify("");
		m_InputField.onValueChanged.AddListener(InpuFeildChance);
		m_InputField.onSelect.AddListener(InpuFeildOnSelect);
		m_InputField.onDeselect.AddListener(InpuFeildOnDeselect);
		m_InputField.onEndEdit.AddListener(InpuFeildOnEndEdit);
		tipBtn.onClick.AddListener(delegate
		{
			tipRect.SetActivate(!tipRect.gameObject.activeSelf);
		});
		npcEntity = (LearnViewNew.Instance.isShowNpc ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity);
		storage = npcEntity.m_itemStorage;
		datas = storage.GetEquipItemList();
		RefreshInfo(null);
		tipRect.SetActivate(active: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		toggles[0].isOn = true;
		CameraStackingCompositing.m_NorRenderCamera.Add(PlayerFaceCamera.Instance.m_Camera);
		WorldManager.Instance.UnFreezeTime();
	}

	private void ShowBtnGroup(int index)
	{
		btnGroup.ReCalcButtons();
		List<string> list = new List<string>();
		list.Add(LocalString.jianghubenpian);
		list.Add(LocalString.dlcextent);
		int num = list.Count - btnGroup.m_Buttons.Count;
		for (int i = 0; i < num; i++)
		{
			btnGroup.m_Buttons.Add(Object.Instantiate(btnGroup.m_Buttons[0], btnGroup.transform));
		}
		for (int j = 0; j < btnGroup.m_Buttons.Count; j++)
		{
			btnGroup.m_Buttons[j].SetActivate(j < list.Count);
			if (j < list.Count)
			{
				btnGroup.m_Buttons[j].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(list[j]);
				int type = index;
				int selectIndex = j;
				btnGroup.m_Buttons[j].onClick.RemoveAllListeners();
				btnGroup.m_Buttons[j].onClick.AddListener(delegate
				{
					btnGroup.clickedButtonIndex = selectIndex;
					OnBtnGroupClick(type, selectIndex);
					SetBtnColor(selectIndex);
				});
			}
		}
		btnGroup.ClickButton(0);
	}

	private void SetBtnColor(int index)
	{
		for (int i = 0; i < btnGroup.m_Buttons.Count; i++)
		{
			TextMeshProUGUI componentInChildren = btnGroup.m_Buttons[i].GetComponentInChildren<TextMeshProUGUI>();
			if (ColorUtility.TryParseHtmlString((i == index) ? "#ffeca9" : "#c9c9c9", out var color))
			{
				componentInChildren.color = color;
			}
		}
	}

	private void OnBtnGroupClick(int type, int subtype)
	{
		bool flag = subtype != 0;
		data.Clear();
		foreach (ItemTransformModel showdata in showdatas)
		{
			bool flag2 = ItemTransform.Get(showdata.m_Item.m_pProtoId)?.isdlc ?? false;
			if (flag == flag2)
			{
				data.Add(showdata);
			}
		}
		RefreshInfo(null);
		RefreshAdapter();
		itemTransformAdapter.AutoSelectFirst();
	}

	private void OnToggleClick(int index, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		TAOLU_TYPE tAOLU_TYPE = ((index == 4) ? TAOLU_TYPE.TAOLU_ANQI : ((TAOLU_TYPE)index));
		showdatas.Clear();
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, ItemTransform> mTemplate in ItemTransform.mTemplateList)
		{
			ItemEquip entry = ItemEquip.GetEntry(mTemplate.Key);
			if (entry.partTypeId == 1 && (ulong)entry.subTypeId == (ulong)tAOLU_TYPE && !list.Contains(mTemplate.Key))
			{
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(mTemplate.Key);
				if (itemPrototype != null)
				{
					Item item = new Item();
					item.Create(itemPrototype);
					bool isPlayer = string.IsNullOrEmpty(mTemplate.Value.unlockcondition) || AnswerViewNew.IsMatchAnswerExtraConditions(mTemplate.Value.unlockcondition, 0);
					showdatas.Add(new ItemTransformModel(item, isPlayer));
				}
			}
		}
		ShowBtnGroup(index);
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		m_InputField.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText("");
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			m_InputField.text = "";
		}
		else
		{
			RefreshAdapter();
		}
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			m_InputField.text = "";
		}
	}

	private void RefreshAdapter()
	{
		List<ItemTransformModel> list = new List<ItemTransformModel>();
		long num = npcEntity.m_itemStorage.GetTransformItem(null)?.m_pProtoId ?? 0;
		foreach (ItemTransformModel datum in data)
		{
			bool isTransform = num == datum.m_Item.m_pProtoId;
			datum.Settransform(isTransform);
			if (string.IsNullOrEmpty(m_InputField.text) || datum.m_Item.Name_NOS.Contains(m_InputField.text))
			{
				list.Add(datum);
			}
		}
		list = GetItemsForLevel(list);
		list = GetItemsForSort(list);
		itemTransformAdapter.SetItems(list);
	}

	private List<ItemTransformModel> GetItemsForSort(List<ItemTransformModel> items)
	{
		int num = 0;
		num = dropdown_BagSort.value;
		bool isAscending = num == 1;
		items.Sort(delegate(ItemTransformModel item1, ItemTransformModel item2)
		{
			if (item1 == null)
			{
				if (item2 != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (item2 == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			Item item3 = item1.m_Item;
			Item item4 = item2.m_Item;
			int num2 = item3.m_Level.CompareTo(item4.m_Level);
			if (num2 != 0)
			{
				if (!isAscending)
				{
					return -num2;
				}
				return num2;
			}
			int num3 = item3.m_Quality.CompareTo(item4.m_Quality);
			if (num3 != 0)
			{
				if (!isAscending)
				{
					return -num3;
				}
				return num3;
			}
			int num4 = item3.GetSellPrice().CompareTo(item4.GetSellPrice());
			return (!isAscending) ? (-num4) : num4;
		});
		return items;
	}

	private List<ItemTransformModel> GetItemsForLevel(List<ItemTransformModel> items)
	{
		int num = 0;
		num = dropdown_BagLevel.value;
		bool flag = num == 0;
		List<ItemTransformModel> list = new List<ItemTransformModel>();
		foreach (ItemTransformModel item in items)
		{
			if (flag)
			{
				list.Add(item);
			}
			else if (item.m_Item.m_Level == num - 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void Transform(bool isOn, bool isall)
	{
		if (selectModel == null)
		{
			return;
		}
		TAOLU_TYPE curTaoluType = npcEntity.m_SpellManager.curTaoluType;
		ItemEquip equip = selectModel.m_Item.GetEquip();
		if ((ulong)equip.subTypeId != (ulong)curTaoluType)
		{
			Tools.ShowItemUsedPop(LocalString.transformtip);
			return;
		}
		if (isOn)
		{
			if (!isall)
			{
				Item equipedItemBySlotType = npcEntity.m_itemStorage.GetEquipedItemBySlotType(ItemStorage.ItemSlot.SlotBegin);
				if (equipedItemBySlotType != null)
				{
					equipedItemBySlotType.transformItemId = selectModel.m_Item.m_pProtoId;
				}
			}
			else
			{
				foreach (Item data in datas)
				{
					equip = data.GetEquip();
					if (equip != null && (ulong)equip.subTypeId == (ulong)curTaoluType)
					{
						data.transformItemId = 0L;
						data.transformItemId = selectModel.m_Item.m_pProtoId;
					}
				}
			}
		}
		else
		{
			foreach (Item data2 in datas)
			{
				equip = data2.GetEquip();
				if (equip != null && (ulong)equip.subTypeId == (ulong)curTaoluType)
				{
					data2.transformItemId = 0L;
				}
			}
		}
		selectModel.Settransform(isOn);
		PlayerController.Instance.ResetWeaponAppearance();
		RefreshInfo(selectModel);
		RefreshAdapter();
	}

	protected override void Update()
	{
		base.Update();
		float num = 1f;
		if (WorldManager.Instance.useMouse)
		{
			if (Input.GetMouseButtonDown(1))
			{
				AppGame.ScreenPointToLocalPointInRectangle(m_RawImage.rectTransform, Input.mousePosition, out var localPoint);
				if (m_RawImage.rectTransform.rect.Contains(localPoint))
				{
					isDragging = true;
					lastMouseX = Input.mousePosition.x;
				}
			}
			if (Input.GetMouseButtonUp(1))
			{
				isDragging = false;
			}
			if (isDragging)
			{
				num = Input.mousePosition.x - lastMouseX;
				lastMouseX = Input.mousePosition.x;
			}
		}
		if (num != 0f && PlayerFaceCamera.Instance.m_CurrentLookObj != null)
		{
			PlayerFaceCamera.Instance.m_CurrentLookObj.transform.Rotate(Vector3.up, (0f - num) * 30f * Time.unscaledDeltaTime, Space.World);
		}
	}

	public void RefreshInfo(ItemTransformModel model)
	{
		selectModel = model;
		m_RawImage.SetActivate(active: false);
		if (model == null)
		{
			itemInfo.SetActivate(active: false);
			return;
		}
		ItemPrototype itemPro = model.m_Item.GetItemPro();
		PlayerFaceCamera.Instance.ShowWuqi(itemPro, delegate
		{
			m_RawImage.SetActivate(active: true);
			m_RawImage.texture = PlayerFaceCamera.Instance.m_RenderTexture;
			m_RawImage.GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.height);
			m_RawImage.material.SetTexture("_MainTex", PlayerFaceCamera.Instance.m_RenderTexture);
			if ((bool)m_RawImage.material)
			{
				Debuger.Log("rawimage:" + m_RawImage.material.name);
			}
			if (m_RawImage.material.HasFloat("_RenderTargetUI"))
			{
				Debuger.Log("_RenderTargetUI:" + m_RawImage.material.GetFloat("_RenderTargetUI"));
			}
			Debuger.Log("hasKeyEnabled=" + m_RawImage.material.IsKeywordEnabled("UNITY_UI_RENDERTEXTURE"));
			if (m_RawImage.material.GetFloat("_RenderTargetUI") == 1f)
			{
				m_RawImage.material.EnableKeyword("UNITY_UI_RENDERTEXTURE");
			}
			else
			{
				m_RawImage.material.DisableKeyword("UNITY_UI_RENDERTEXTURE");
			}
			m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
		});
		itemInfo.SetActivate(active: true);
		Item item = model.m_Item;
		itemIcon.sprite = item.Icon_NOS();
		itemName.SetLocalText(Stringlang.GetStr(itemPro.nameId));
		string nameAndPos = NpcPrototype.GetNameAndPos(item.m_ChuShiRandomNpcId);
		nameAndPos = item.Description_NOS.Replace("{X}", nameAndPos);
		itemDes.SetLocalText(nameAndPos);
		ItemTransform itemTransform = ItemTransform.Get(item.m_pProtoId);
		npcEntity.m_itemStorage.GetItemCount(item.m_pProtoId);
		if (itemTransform != null)
		{
			if ((!model.isPlayer || itemTransform.isdlc) && Tools.IsStrAvailable(Stringlang.GetStr(itemTransform.condition)))
			{
				itemSource.SetLocalText(Stringlang.GetStr(itemTransform.condition));
			}
			else
			{
				itemSource.SetLocalText("");
			}
		}
		else
		{
			itemSource.SetLocalText("");
		}
		if (model.isPlayer)
		{
			if (model.isTransform)
			{
				cancelBtn.SetActivate(active: true);
				replaceAllBtn.SetActivate(active: false);
				replaceCurBtn.SetActivate(active: false);
			}
			else
			{
				cancelBtn.SetActivate(active: false);
				replaceAllBtn.SetActivate(active: true);
				replaceCurBtn.SetActivate(active: true);
			}
		}
		else
		{
			cancelBtn.SetActivate(active: false);
			replaceAllBtn.SetActivate(active: false);
			replaceCurBtn.SetActivate(active: false);
		}
	}

	public void OnClickClose()
	{
		Close();
	}

	public override void Close()
	{
		base.Close();
		WorldManager.Instance.FreezeTime();
		CameraStackingCompositing.m_NorRenderCamera.Remove(PlayerFaceCamera.Instance.m_Camera);
		PlayerFaceCamera.Instance.ClearModels();
		PlayerFaceCamera.Instance.Hide();
	}
}
