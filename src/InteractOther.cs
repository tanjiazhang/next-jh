using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractOther : MonoBehaviour
{
	public static InteractOther Instance;

	[SerializeField]
	private GameObject go_Present;

	[SerializeField]
	private GameObject go_Teleport;

	public TextMeshProUGUI title;

	[SerializeField]
	private Toggle[] toggles_present;

	public TextMeshProUGUI toggleTitle;

	[SerializeField]
	private ToggleGroup tog_Group_present;

	[SerializeField]
	private GameObject go_suoyaoView;

	[SerializeField]
	private Toggle[] toggles_suoyao;

	public TextMeshProUGUI toggleTitle_suoyao;

	[SerializeField]
	private ToggleGroup tog_Group_suoyao;

	public ItemDetailView itemDetailView;

	public TextMeshProUGUI qingyiText;

	public TextMeshProUGUI text_HaoGan;

	[SerializeField]
	private UIItemGrid grid_Content;

	[SerializeField]
	private PresentListAdapter m_Adapter;

	[SerializeField]
	private Button btn_Present;

	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Button btn_Close2;

	[SerializeField]
	private Button btn_Mask;

	[SerializeField]
	private UIItemGrid grid_Teleport;

	[SerializeField]
	private Button btn_Teleport;

	[SerializeField]
	public GameObject go_zengsong;

	[SerializeField]
	public GameObject go_suoyao;

	[SerializeField]
	public TextMeshProUGUI text_qingyizhi;

	[SerializeField]
	public Sprite[] img_btnBG;

	[SerializeField]
	private Button btn_countUp;

	[SerializeField]
	private Button btn_countDown;

	[SerializeField]
	private TextMeshProUGUI text_buyCount;

	[SerializeField]
	private TextMeshProUGUI text_price;

	public TextMeshProUGUI buyTitle;

	public TextMeshProUGUI priceTitle;

	public RectTransform m_ScrollRect;

	public ScrollRect m_Scroll;

	private int buyCount = 1;

	public static int TeleportTargetGuid;

	public List<UIItemData> lst_Presents = new List<UIItemData>();

	public NpcInteract.INTERACT_TYPE iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_PRESENT;

	private int selectedTog;

	private NpcController npc;

	private NpcEntity npcEntity;

	public bool mbFromFeGe;

	private NpcChatView npcChatViewForm;

	private string oldStr = string.Empty;

	public List<PresentItemSlot> presentList = new List<PresentItemSlot>();

	private bool isRefresh;

	private Item m_TempItem;

	private bool m_IsPress;

	private bool m_IsDoPressChangeCount;

	private float m_PressTime;

	private bool m_AddPress;

	private bool m_IsPlayerBtnPress;

	private int jingli;

	public Item data { get; set; }

	public TeleportTrans teleportData { get; set; }

	private void Update()
	{
		if (m_IsPress && data != null && m_IsPlayerBtnPress && ((m_IsDoPressChangeCount && Time.time - m_PressTime >= 0.25f) || Time.time - m_PressTime >= 0.5f))
		{
			m_PressTime = Time.time;
			m_IsDoPressChangeCount = true;
			if (m_AddPress)
			{
				ChangeCount(Math.Min(buyCount + 10, data.Amount_NOS));
			}
			else
			{
				ChangeCount(Math.Max(buyCount - 10, 1));
			}
		}
	}

	private void Awake()
	{
		Instance = this;
		this.SetActivate(active: false);
		for (int i = 0; i < toggles_present.Length; i++)
		{
			toggles_present[i].onValueChanged.RemoveAllListeners();
			toggles_present[i].onValueChanged.AddListener(OnToggleClick);
		}
		for (int j = 0; j < toggles_suoyao.Length; j++)
		{
			toggles_suoyao[j].onValueChanged.RemoveAllListeners();
			toggles_suoyao[j].onValueChanged.AddListener(OnToggleClick);
		}
		btn_Present.onClick.RemoveAllListeners();
		btn_Present.onClick.AddListener(OnPresentClick);
		btn_Close.onClick.RemoveAllListeners();
		btn_Close.onClick.AddListener(OnCloseBtnClick);
		btn_Close2.onClick.RemoveAllListeners();
		btn_Close2.onClick.AddListener(OnCloseBtnClick);
		btn_Close2.SetActivate(AppGame.Instance.m_MobileTest);
		btn_Mask.onClick.RemoveAllListeners();
		btn_Mask.onClick.AddListener(OnCloseBtnClick);
		btn_Teleport.onClick.RemoveAllListeners();
		btn_Teleport.onClick.AddListener(onTeleportClick);
		btn_countUp.onClick.RemoveAllListeners();
		btn_countUp.onClick.AddListener(OnClickBuyUp);
		btn_countDown.onClick.RemoveAllListeners();
		btn_countDown.onClick.AddListener(OnClickBuyDown);
		PointerInOutClickComponnet orAddComponent = btn_countUp.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = true;
			m_IsPlayerBtnPress = true;
		};
		orAddComponent.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent.On_MouseOut = orAddComponent.On_MouseUp;
		PointerInOutClickComponnet orAddComponent2 = btn_countDown.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseDown = delegate
		{
			m_IsPress = true;
			m_PressTime = Time.time;
			m_AddPress = false;
			m_IsPlayerBtnPress = true;
		};
		orAddComponent2.On_MouseUp = delegate
		{
			m_IsPress = false;
			m_IsDoPressChangeCount = false;
		};
		orAddComponent2.On_MouseOut = orAddComponent2.On_MouseUp;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		if (npcChatViewForm != null && iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_TELEPORT)
		{
			npcChatViewForm.ModifyRightTextDirectly(oldStr);
		}
	}

	public bool SetInteract(long forceGuid = 0L, long teleportGuid = 0L)
	{
		RoleInteract.Instance.HideShowItem();
		go_Teleport.SetActivate(active: false);
		go_Present.SetActivate(active: false);
		if (forceGuid != 0L)
		{
			npcEntity = WorldManager.Instance.GetEntity(forceGuid) as NpcEntity;
			mbFromFeGe = true;
			Canvas component = GetComponent<Canvas>();
			component.overrideSorting = true;
			component.sortingOrder = 100;
			WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID = forceGuid;
		}
		else
		{
			npc = RoleInteract.Instance.Npc;
			npcEntity = npc.m_Entity;
		}
		npcChatViewForm = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_TELEPORT)
		{
			UIItemGrid uIItemGrid = grid_Teleport;
			uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnTeleportSelect));
			UIItemGrid uIItemGrid2 = grid_Teleport;
			uIItemGrid2._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid2._OnSelect, new UIItemGrid.OnSelect(OnTeleportSelect));
			go_Teleport.gameObject.SetActivate(active: true);
			List<int> teleports = TeleportTrans.GetTeleports((npcEntity != null) ? npcEntity.guid : forceGuid);
			List<UIItemData> list = new List<UIItemData>();
			for (int i = 0; i < teleports.Count; i++)
			{
				TeleportTrans info = TeleportTrans.GetInfo(teleports[i]);
				if (WorldManager.Instance.GetEntity(info.teleportTarget) is NpcEntity)
				{
					if (info.teleportTarget == teleportGuid)
					{
						list.Insert(0, info);
					}
					else
					{
						list.Add(info);
					}
				}
			}
			if (list.Count == 0)
			{
				if (npcChatViewForm != null)
				{
					npcChatViewForm.OnClickClose();
					npcChatViewForm = null;
				}
				Tools.MsgBox(LocalString.nodestination, delegate
				{
					RoleInteract.Instance.ActivateInteracts(active: true);
				}, confirmBtnOnly: true);
				return false;
			}
			if (npcChatViewForm != null)
			{
				string str = DataManager.ParseString(null, 308700354L);
				oldStr = npcChatViewForm.ModifyRightTextDirectly(str);
			}
			grid_Teleport.AutoSelect = true;
			grid_Teleport.DataProvider = list;
			teleportData = list[0] as TeleportTrans;
			grid_Teleport.SelectItemSlot(0);
			btn_Teleport.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.tour);
			if (teleportGuid != 0L)
			{
				m_Scroll.verticalNormalizedPosition = 1f;
			}
		}
		else if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO || iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT)
		{
			presentList.Clear();
			selectedTog = 0;
			tog_Group_present.allowSwitchOff = true;
			tog_Group_suoyao.allowSwitchOff = true;
			for (int num = 0; num < toggles_present.Length; num++)
			{
				toggles_present[num].isOn = false;
				toggles_suoyao[num].isOn = false;
			}
			tog_Group_present.allowSwitchOff = false;
			tog_Group_suoyao.allowSwitchOff = true;
			string text = LocalString.give;
			if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT)
			{
				lst_Presents.Clear();
				List<UIItemData> presentItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresentItems();
				int num2 = (npcEntity.jingjieGangLevel + 2) / 2;
				for (int num3 = 0; num3 < presentItems.Count; num3++)
				{
					Item item = presentItems[num3] as Item;
					if (item.m_Level >= num2 - 1)
					{
						lst_Presents.Add(item);
					}
				}
				if (lst_Presents.Count <= 0)
				{
					Tools.MsgBox(LocalString.nogive, delegate
					{
						RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
						if (roleInteract != null)
						{
							roleInteract.ActivateInteracts(active: true);
						}
					}, confirmBtnOnly: true);
					go_Present.SetActivate(active: false);
					return false;
				}
				toggles_present[selectedTog].isOn = true;
			}
			else if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO)
			{
				text = LocalString.askfor;
				lst_Presents = npcEntity.m_itemStorage.GetAllItems(IncEqu: false);
				if (lst_Presents.Count <= 0)
				{
					Tools.MsgBox(LocalString.noitemtoyou, delegate
					{
						RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
						if (roleInteract != null)
						{
							roleInteract.ActivateInteracts(active: true);
						}
					}, confirmBtnOnly: true);
					go_Present.SetActivate(active: false);
					return false;
				}
				toggles_suoyao[selectedTog].isOn = true;
			}
			OnRefresh();
			btn_Present.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(text);
			go_Present.SetActivate(active: true);
		}
		return true;
	}

	private void OnToggleClick(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT)
		{
			for (int i = 0; i < toggles_present.Length; i++)
			{
				if (!toggles_present[i].isOn)
				{
					continue;
				}
				if (toggleTitle != null)
				{
					toggleTitle.SetLocalText(LocalStringArray.interacttitles[i]);
					toggleTitle.transform.localPosition = new Vector2(toggles_present[i].transform.localPosition.x, toggleTitle.transform.localPosition.y);
				}
				switch (i)
				{
				case 0:
				{
					for (int m = 0; m < lst_Presents.Count; m++)
					{
						Item item4 = lst_Presents[m] as Item;
						if ((item4.Proto_NOS().type == 4 && item4.Proto_NOS().subType > 3 && item4.Proto_NOS().subType <= 6) || item4.Proto_NOS().subType == 9)
						{
							list.Add(item4);
						}
					}
					break;
				}
				case 1:
				{
					for (int k = 0; k < lst_Presents.Count; k++)
					{
						Item item2 = lst_Presents[k] as Item;
						if (item2.Proto_NOS().type == 4 && item2.Proto_NOS().subType == 8)
						{
							list.Add(item2);
						}
					}
					break;
				}
				case 2:
				{
					for (int l = 0; l < lst_Presents.Count; l++)
					{
						Item item3 = lst_Presents[l] as Item;
						if ((item3.Proto_NOS().type == 4 && item3.Proto_NOS().subType == 3) || item3.Proto_NOS().subType == 29)
						{
							list.Add(item3);
						}
					}
					break;
				}
				case 3:
				{
					for (int j = 0; j < lst_Presents.Count; j++)
					{
						Item item = lst_Presents[j] as Item;
						if (item.Proto_NOS().type == 1 && item.Proto_NOS().subType >= 5 && item.Proto_NOS().subType <= 8 && !item.IsEquiped_NOS)
						{
							list.Add(item);
						}
					}
					break;
				}
				}
				selectedTog = i;
				break;
			}
		}
		else
		{
			for (int n = 0; n < toggles_suoyao.Length; n++)
			{
				if (!toggles_suoyao[n].isOn)
				{
					continue;
				}
				if (toggleTitle_suoyao != null)
				{
					toggleTitle_suoyao.SetLocalText(LocalStringArray.interacttitles_suoyao[n]);
					toggleTitle_suoyao.transform.localPosition = new Vector2(toggles_suoyao[n].transform.localPosition.x, toggleTitle_suoyao.transform.localPosition.y);
				}
				switch (n)
				{
				case 0:
					list = lst_Presents;
					break;
				case 1:
				{
					for (int num7 = 0; num7 < lst_Presents.Count; num7++)
					{
						Item item11 = lst_Presents[num7] as Item;
						if (item11.Proto_NOS().type == 1 && item11.Proto_NOS().subType == 1)
						{
							list.Add(item11);
						}
					}
					break;
				}
				case 2:
				{
					for (int num9 = 0; num9 < lst_Presents.Count; num9++)
					{
						Item item13 = lst_Presents[num9] as Item;
						if (item13.Proto_NOS().type == 1 && ((item13.Proto_NOS().subType >= 2) & (item13.Proto_NOS().subType <= 4)))
						{
							list.Add(item13);
						}
					}
					break;
				}
				case 3:
				{
					for (int num5 = 0; num5 < lst_Presents.Count; num5++)
					{
						Item item9 = lst_Presents[num5] as Item;
						if (item9.Proto_NOS().type == 1 && ((item9.Proto_NOS().subType >= 5) & (item9.Proto_NOS().subType <= 8)))
						{
							list.Add(item9);
						}
					}
					break;
				}
				case 4:
				{
					for (int num2 = 0; num2 < lst_Presents.Count; num2++)
					{
						Item item6 = lst_Presents[num2] as Item;
						if (item6.Proto_NOS().type == 4 && (item6.Proto_NOS().subType <= 6 || item6.Proto_NOS().subType <= 29))
						{
							list.Add(item6);
						}
					}
					break;
				}
				case 5:
				{
					for (int num8 = 0; num8 < lst_Presents.Count; num8++)
					{
						Item item12 = lst_Presents[num8] as Item;
						if (item12.Proto_NOS().type == 3)
						{
							list.Add(item12);
						}
					}
					break;
				}
				case 6:
				{
					for (int num6 = 0; num6 < lst_Presents.Count; num6++)
					{
						Item item10 = lst_Presents[num6] as Item;
						if (item10.Proto_NOS().type == 4 && item10.Proto_NOS().subType > 6 && item10.Proto_NOS().subType != 15 && item10.Proto_NOS().subType != 8 && item10.Proto_NOS().subType != 16)
						{
							list.Add(item10);
						}
					}
					break;
				}
				case 7:
				{
					for (int num4 = 0; num4 < lst_Presents.Count; num4++)
					{
						Item item8 = lst_Presents[num4] as Item;
						if (item8.Proto_NOS().type == 4 && (item8.Proto_NOS().subType == 15 || item8.Proto_NOS().subType == 8 || item8.Proto_NOS().subType == 16))
						{
							list.Add(item8);
						}
					}
					break;
				}
				case 8:
				{
					for (int num3 = 0; num3 < lst_Presents.Count; num3++)
					{
						Item item7 = lst_Presents[num3] as Item;
						if (item7.Proto_NOS().type == 4 && item7.Proto_NOS().subType == 3)
						{
							list.Add(item7);
						}
					}
					break;
				}
				case 9:
				{
					for (int num = 0; num < lst_Presents.Count; num++)
					{
						Item item5 = lst_Presents[num] as Item;
						if (item5.Proto_NOS().type == 2)
						{
							list.Add(item5);
						}
					}
					break;
				}
				}
				selectedTog = n;
				break;
			}
		}
		if (list.Count > 0)
		{
			data = list[0] as Item;
		}
		else
		{
			data = null;
		}
		List<PresentListAdapterModle> list2 = new List<PresentListAdapterModle>();
		for (int num10 = 0; num10 < list.Count; num10++)
		{
			PresentListAdapterModle item14 = new PresentListAdapterModle(list[num10] as Item);
			list2.Add(item14);
		}
		go_Present.SetActivate(active: true);
		m_Adapter.SetItems(list2);
		if (list2.Count > 0)
		{
			m_Adapter.AutoSelectFirst();
		}
		else if (AppGame.Instance.m_MobileTest)
		{
			ShowDetails(null);
			go_suoyao.SetActivate(active: false);
			btn_Present.SetActivate(active: false);
		}
		SelectablePanel componentInParent = m_Adapter.GetComponentInParent<SelectablePanel>();
		if (componentInParent != null)
		{
			componentInParent.CurrentSelection(null);
			componentInParent.FirstSelectable = m_Adapter;
			componentInParent.OnFocus();
		}
	}

	public int CheckAddPresentItem()
	{
		int num = 0;
		for (int i = 0; i < presentList.Count; i++)
		{
			num += presentList[i].curCount;
		}
		return Mathf.FloorToInt((float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) / 5f) - num;
	}

	public void OnPresentToggleClick(PresentItemSlot slot)
	{
		if (slot.m_Toggle.isOn)
		{
			presentList.Add(slot);
		}
		else
		{
			presentList.Remove(slot);
		}
	}

	private void OnPresentClick()
	{
		if (data == null)
		{
			return;
		}
		jingli = 0;
		jingli = ((iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT) ? 5 : 10);
		if (!Tools.IsVigorEngEnough(npcEntity.guid, jingli))
		{
			return;
		}
		if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				jingli = 0;
				for (int i = 0; i < buyCount; i++)
				{
					OnPresent(data);
					jingli += 5;
				}
			}
			else
			{
				if (presentList.Count == 0)
				{
					Tools.ShowItemUsedPop(LocalString.onepresent);
					return;
				}
				jingli = 0;
				for (int j = 0; j < presentList.Count; j++)
				{
					Item item = presentList[j].data;
					for (int k = 0; k < presentList[j].curCount; k++)
					{
						OnPresent(item);
						jingli += 5;
					}
				}
			}
		}
		else if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO)
		{
			bool flag = false;
			string param = string.Empty;
			string haoGanDescription = RelationShipManager.Instance.GetHaoGanDescription(npcEntity.guid);
			if (haoGanDescription.Equals(LocalStringArray.m_HaoGanDes[0, 2]))
			{
				flag = (data.IsEquip_NOS ? (data.m_Level > 2) : (data.m_Quality > 1));
			}
			else if (haoGanDescription.Equals(LocalStringArray.m_HaoGanDes[0, 3]))
			{
				flag = (data.IsEquip_NOS ? (data.m_Level > 5) : (data.m_Quality > 3));
			}
			else if (haoGanDescription.Equals(LocalStringArray.m_HaoGanDes[0, 4]))
			{
				flag = false;
			}
			if (flag)
			{
				param = LocalString.relationunsatisfied;
			}
			if (flag)
			{
				Tools.MsgBox(param, null, confirmBtnOnly: true);
				return;
			}
			if (!QingYiBuyJudge(data))
			{
				param = LocalString.qingyiunsatisfied;
				Tools.MsgBox(param, null, confirmBtnOnly: true);
				return;
			}
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(data.m_pProtoId, buyCount);
			if (item2 != null)
			{
				item2.CreateData(data);
				item2.SetOverlap(buyCount);
			}
			npcEntity.m_itemStorage.RemoveItem(data.m_pProtoId, buyCount);
			buyCount = 1;
		}
		OnPresentComplete(npcEntity.guid, data.m_pProtoId);
		lst_Presents = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresentItems();
		RefreshQingyi();
	}

	private void OnPresent(Item _data)
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(_data.m_pProtoId, 1))
		{
			return;
		}
		if (_data.Amount_NOS <= 0)
		{
			MonoSingleton<ShotcutExecuter>.Instance.CheckAndUnEquiped(_data.m_pProtoId);
		}
		int num = 0;
		foreach (SpellAura applyedAura in PlayerController.Instance.m_ApplyedAuras)
		{
			if (applyedAura.m_SpellEffect.effectSubType == 52)
			{
				num += applyedAura.m_SpellEffect.miscValue;
			}
		}
		RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, npcEntity.guid, _data, num);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.HaoShuang, _data.m_Level);
		Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(_data.m_pProtoId, 1);
		item?.CreateData(_data);
		item.SetOverlap(1);
		Dictionary<long, List<NpcZhengSongItemInfo>> npcZhengSongItems = WorldManager.Instance.m_PlayerEntity.m_NpcZhengSongItems;
		if (!npcZhengSongItems.ContainsKey(npcEntity.guid))
		{
			npcZhengSongItems[npcEntity.guid] = new List<NpcZhengSongItemInfo>();
		}
		NpcZhengSongItemInfo npcZhengSongItemInfo = npcZhengSongItems[npcEntity.guid].Where((NpcZhengSongItemInfo e) => e.m_ItemId == _data.m_pProtoId).FirstOrDefault();
		if (npcZhengSongItemInfo == null)
		{
			npcZhengSongItemInfo = new NpcZhengSongItemInfo();
			npcZhengSongItemInfo.m_ItemId = _data.m_pProtoId;
			npcZhengSongItemInfo.m_Count = 1;
			npcZhengSongItemInfo.m_Level = _data.m_Level;
			npcZhengSongItemInfo.m_Quality = _data.m_Quality;
			npcZhengSongItems[npcEntity.guid].Add(npcZhengSongItemInfo);
		}
		else
		{
			npcZhengSongItemInfo.m_Count++;
		}
		WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnZhengSongNpcItem();
		if (mbFromFeGe)
		{
			int descId = 0;
			List<int> randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_SONGLI, 1);
			if (randomTalkDialogIdList.Count == 1)
			{
				descId = randomTalkDialogIdList[0];
			}
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(npcEntity.guid, MailType.MT_SENDMAIL, MailSubType.SEND_SONGLI, descId, item.GetItemPro().itemId.ToString());
		}
	}

	public int GetQingYiPrice(Item item)
	{
		Gift infoByItemType = Gift.GetInfoByItemType(item, Gift.GIFT_TYPE.GT_QINGFEN_GetPrice);
		if (infoByItemType != null && npc != null)
		{
			float num = infoByItemType.value;
			float num2 = num + num * ((float)item.m_Quality * ShopStoreSystem.EquipItem_QualityGradeRate + (float)item.m_Level * ShopStoreSystem.EquipItem_LevelGradeRate + (float)item.m_Intensify * 0.01f);
			float num3 = (float)(RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, npc.guid) - 50) * 0.04f;
			if ((double)num3 > 0.2)
			{
				num3 = 0.2f;
			}
			if (num3 < 0f)
			{
				num3 = 0f;
			}
			return Mathf.RoundToInt(num2 - num2 * num3);
		}
		return 0;
	}

	private int GetQingYiReward(Item item)
	{
		int giftPointToHaogan = Gift.GetGiftPointToHaogan(WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID, item.m_pProtoId, isHaogan: false);
		return giftPointToHaogan + (int)((float)giftPointToHaogan * ((float)item.m_Quality * ShopStoreSystem.EquipItem_QualityGradeRate + (float)item.m_Level * ShopStoreSystem.EquipItem_LevelGradeRate + (float)item.m_Intensify * 0.01f));
	}

	public bool QingYiBuyJudge(Item item)
	{
		bool result = false;
		int qingFenValue = RelationShipManager.Instance.GetQingFenValue(npc.guid);
		int num = buyCount * GetQingYiPrice(item);
		if (qingFenValue >= num)
		{
			RelationShipManager.Instance.ModifyQingFenValue(npc.guid, -Mathf.FloorToInt(num));
			result = true;
		}
		return result;
	}

	public void OnClickBuyUp()
	{
		if (data.Amount_NOS > 1 && buyCount < data.Amount_NOS)
		{
			ChangeCount(buyCount + 1);
		}
	}

	public void OnClickBuyDown()
	{
		if (buyCount > 1)
		{
			ChangeCount(buyCount - 1);
		}
	}

	private void ChangeCount(int count)
	{
		buyCount = count;
		OnRefresh();
	}

	private void RefreshQingyi()
	{
		if (qingyiText != null)
		{
			qingyiText.SetLocalText(RelationShipManager.Instance.GetQingFenValue(npc.guid).ToString());
		}
		if ((bool)text_HaoGan)
		{
			text_HaoGan.SetLocalText(RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, npc.guid).ToString());
		}
	}

	public void OnRefresh()
	{
		if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				title.SetLocalText(LocalString.askfor);
				buyTitle.SetLocalText(LocalString.askfornum);
				priceTitle.SetLocalText(LocalString.costqingyi);
			}
			RefreshQingyi();
			tog_Group_present.SetActivate(active: false);
			go_suoyaoView.SetActivate(active: true);
			text_qingyizhi.SetLocalText(RelationShipManager.Instance.GetQingFenValue(npc.guid).ToString());
			go_suoyao.SetActivate(active: true);
			go_zengsong.SetActivate(active: false);
			btn_Present.image.overrideSprite = img_btnBG[1];
			if (data == null)
			{
				go_suoyao.SetActivate(active: false);
				btn_Present.SetActivate(active: false);
				return;
			}
			btn_Present.SetActivate(active: true);
			if (data.Amount_NOS < buyCount)
			{
				buyCount = data.Amount_NOS;
			}
			text_buyCount.SetLocalText(buyCount.ToString());
			text_price.SetLocalText((buyCount * GetQingYiPrice(data)).ToString());
		}
		else
		{
			if (iNTERACTTYPE != NpcInteract.INTERACT_TYPE.IT_PRESENT)
			{
				return;
			}
			if (AppGame.Instance.m_MobileTest)
			{
				title.SetLocalText(LocalString.give);
				buyTitle.SetLocalText(LocalString.givenum);
				priceTitle.SetLocalText(LocalString.getqingyi);
				go_suoyao.SetActivate(active: true);
				if (data == null)
				{
					go_suoyao.SetActivate(active: false);
					btn_Present.SetActivate(active: false);
				}
				else
				{
					btn_Present.SetActivate(active: true);
					if (data.Amount_NOS < buyCount)
					{
						buyCount = data.Amount_NOS;
					}
					text_buyCount.SetLocalText(buyCount.ToString());
					text_price.SetLocalText((buyCount * GetQingYiReward(data)).ToString());
				}
			}
			else
			{
				go_suoyao.SetActivate(active: false);
			}
			tog_Group_present.SetActivate(active: true);
			go_suoyaoView.SetActivate(active: false);
			btn_Present.image.overrideSprite = img_btnBG[0];
			go_zengsong.SetActivate(active: true);
			RefreshQingyi();
		}
	}

	public void ShowDetails(Item item)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			itemDetailView.MobileScrollLimit = 420f;
		}
		if (!isRefresh || m_TempItem != item)
		{
			itemDetailView.ShowItem(item);
		}
		m_TempItem = item;
	}

	public void DisableInteract()
	{
		go_Teleport.SetActivate(active: false);
		go_Present.SetActivate(active: false);
	}

	public bool IsInteracting()
	{
		if (go_Teleport == null || go_Present == null || MainView.instance == null)
		{
			return false;
		}
		if (!go_Teleport.activeInHierarchy && !go_Present.activeInHierarchy)
		{
			return MainView.instance.Setting.ActiveSelf;
		}
		return true;
	}

	private void OnPresentComplete(long npcid, long itemid)
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, 3);
		Singleton<LivingSystem>.Instance.ModifyVigor(-jingli, npcid);
		List<int> list = new List<int>();
		long num = 0L;
		Toggle[] listTog = null;
		if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_PRESENT)
		{
			if (Npc_HaoGan.mTemplateList.TryGetValue(npcid, out var value))
			{
				num = value.dialog;
			}
			if (!mbFromFeGe)
			{
				int num2 = Gift.NpcFeelPresent(npcid, itemid);
				RandomTalk.RANDOMTALKTYPE type = RandomTalk.RANDOMTALKTYPE.RT_ZENGLI_YIBAN;
				switch (num2)
				{
				case 1:
					type = RandomTalk.RANDOMTALKTYPE.RT_ZENGLI_XIHUAN;
					break;
				case -1:
					type = RandomTalk.RANDOMTALKTYPE.RT_ZENGLI_JUJUE;
					break;
				}
				list = RandomTalk.GetRandomTalkIDByType(type);
			}
			listTog = toggles_present;
		}
		else if (iNTERACTTYPE == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO)
		{
			list = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_QINGFEN_SUOYAO);
			listTog = toggles_suoyao;
		}
		if (list.Count <= 0 && num == 0L)
		{
			return;
		}
		if (num != 0L)
		{
			base.gameObject.SetActivate(active: false);
			npcChatViewForm = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatViewForm != null)
			{
				npcChatViewForm.SetDialogueState();
			}
			else
			{
				npcChatViewForm = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			}
			NpcInteract.INTERACT_TYPE tempiNTERACTTYPE = iNTERACTTYPE;
			NpcChatView npcChatView = npcChatViewForm;
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, (Action)delegate
			{
				iNTERACTTYPE = tempiNTERACTTYPE;
				base.gameObject.SetActive(value: true);
				SetInteract(0L, 0L);
				npc.EnterChat();
				isRefresh = true;
				listTog[selectedTog].onValueChanged.Invoke(arg0: true);
				isRefresh = false;
				npcChatViewForm = null;
			});
			npcChatViewForm.ShowNpcTalk(num, npcid);
			npc.EnterChat();
			return;
		}
		List<Dialoguelist> list2 = Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(list, iNTERACTTYPE);
		if (list2 != null)
		{
			base.gameObject.SetActivate(active: false);
			npcChatViewForm = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatViewForm != null)
			{
				npcChatViewForm.SetDialogueState();
			}
			else
			{
				npcChatViewForm = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			}
			NpcInteract.INTERACT_TYPE tempiNTERACTTYPE2 = iNTERACTTYPE;
			NpcChatView npcChatView2 = npcChatViewForm;
			npcChatView2.OnDialogClose = (Action)Delegate.Combine(npcChatView2.OnDialogClose, (Action)delegate
			{
				iNTERACTTYPE = tempiNTERACTTYPE2;
				base.gameObject.SetActive(value: true);
				SetInteract(0L, 0L);
				npc.EnterChat();
				isRefresh = true;
				listTog[selectedTog].onValueChanged.Invoke(arg0: true);
				isRefresh = false;
				npcChatViewForm = null;
			});
			npcChatViewForm.ShowRandomDialogue(list2, npcid);
			npc.EnterChat();
		}
	}

	private void OnTeleportSelect(UIItemSlot slot)
	{
		if (!(slot == null))
		{
			teleportData = (slot as TeleportSlot).data;
		}
	}

	// 地图直传：复用同一套条件/扣费/落地流程，不经过驿站面板二次确认
	public bool TeleportToTarget(long stationGuid, long targetGuid)
	{
		List<int> teleports = TeleportTrans.GetTeleports(stationGuid);
		for (int i = 0; i < teleports.Count; i++)
		{
			TeleportTrans info = TeleportTrans.GetInfo(teleports[i]);
			if (info == null || info.teleportTarget != targetGuid)
			{
				continue;
			}
			teleportData = info;
			onTeleportClick();
			return true;
		}
		return false;
	}

	private void onTeleportClick()
	{
		if (teleportData == null)
		{
			return;
		}
		if (teleportData.paramTeleportStr != null && !AnswerViewNew.IsMatchAnswerExtraConditions(teleportData.paramTeleportStr))
		{
			Tools.MsgBox(LocalString.tourunsatisfied, null, confirmBtnOnly: true);
			return;
		}
		string[] array = teleportData.cost.Split('&');
		int num = int.Parse(array[0]);
		int num2 = 0;
		int num3 = 0;
		if (array.Length > 1)
		{
			num2 = int.Parse(array[1].Split('|')[0]);
			num3 = int.Parse(array[1].Split('|')[1]);
		}
		if (num > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
		{
			Tools.ShowItemUsedPop(Stringlang.GetStr(308700355L));
			return;
		}
		if (num2 > 0 && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num2) < num3)
		{
			Tools.ShowItemUsedPop(LocalString.noitem);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -num);
		if (num2 > 1)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(num2, num3);
		}
		Vector3 teleportPos = NpcPrototype.GetTeleportPos(teleportData.teleportTarget);
		TeleportTargetGuid = teleportData.teleportTarget;
		WorldManager.Instance.TeleportToPos(teleportPos);
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		RoleInteract.Instance?.DisableInteract();
		if (npcChatViewForm != null)
		{
			npcChatViewForm.OnClickClose();
			npcChatViewForm = null;
		}
		if (MapViewNew.Instance != null)
		{
			MapViewNew.Instance.OnClickClose();
		}
	}

	public void OnCloseBtnClick()
	{
		RoleInteract.Instance?.DisableInteract();
	}
}
