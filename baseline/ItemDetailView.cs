using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailView : Form
{
	[Header("UIObjects")]
	public TextMeshProUGUI txt_ItemName;

	public Image img_BackGround;

	public Image img_Type;

	public TextMeshProUGUI txt_Quality;

	public TextMeshProUGUI txt_Level;

	public TextMeshProUGUI txt_Request;

	public TextMeshProUGUI txt_Durability;

	public TextMeshProUGUI txt_Amount;

	public TextMeshProUGUI txt_Description;

	public TextMeshProUGUI txt_AttriTitle;

	public Image image_AttriTitleBg;

	public RectTransform scrollRect;

	public RectTransform scrollContent;

	public RectTransform equipData;

	public TextMeshProUGUI txt_TenacityValue;

	public TextMeshProUGUI txt_SharpValue;

	public TextMeshProUGUI txt_EquipBtn;

	public TextMeshProUGUI txt_Price;

	public TextMeshProUGUI txt_PriceDes;

	public TextMeshProUGUI txt_Use;

	public TextMeshProUGUI txt_Noeffect;

	public TextMeshProUGUI[] txt_AttrName;

	public TextMeshProUGUI[] txt_BaseAttries;

	public TextMeshProUGUI[] txt_BaseAttriCompare;

	public TextMeshProUGUI txt_UsableAttri;

	public TextMeshProUGUI txt_UsableDes;

	public Image[] img_Compare;

	public Sprite[] compareUpDown;

	public Toggle[] qualityTogs;

	public Sprite[] compareFill;

	public Image img_ItemBG;

	public Image img_Item;

	public Image img_TenacityFill;

	public Image img_SharpFill;

	public Image img_TenacityFillFake;

	public Image img_SharpFillFake;

	public Button btn_Discard;

	public Button btn_Use;

	public Button btn_Equip;

	public Button btn_YuShe;

	public Button btn_Add;

	public Button btn_Mask;

	public Button btn_OutsideMask;

	public Sprite[] btn_sprites;

	public GameObject obj_Equip;

	public GameObject obj_Effect;

	public GameObject obj_Equped;

	public GameObject obj_Sell;

	public UIItemGrid effectGrid;

	public Transform citiaoLayout;

	public RectTransform citiaoTitleBg;

	public RectTransform citiaoTitle;

	[Header("Components")]
	public BagPartViewNew BagPartView;

	public EquipPart EquipPart;

	public BagViewattr bagAttr;

	public BagDiscardPop discardPop;

	public BagEquipDiscardPop equipDiscardPop;

	private const int maxNum = 99;

	[HideInInspector]
	public Item showingitem;

	[HideInInspector]
	private long itemidOnShow;

	[Header("Pos")]
	public RectTransform rtf_FromItem;

	public RectTransform rtf_FromEquip;

	public RectTransform txt_key;

	public RectTransform txt_rein;

	public RectTransform img_rein;

	public ItemDetailFabrication ItemDetailFabrication;

	public Image img_FromDesBG;

	public TextMeshProUGUI m_ItemTextFromDes;

	public List<TextMeshProUGUI> m_ItemTextSourceDes;

	public ScrollRect sourceScroll;

	public RectTransform sourceContent;

	public GameObject fromGO;

	public GameObject sourceGO;

	public GameObject sourceTitle;

	public Image imageSourceTitleBg;

	private NpcEntity entity;

	public bool cantShowSource;

	private Image sourceBg;

	public Image img_Arrow;

	private float m_MobileScrollLimit = 600f;

	[HideInInspector]
	public bool mbFromDaTing;

	public float MobileScrollLimit
	{
		set
		{
			m_MobileScrollLimit = value;
		}
	}

	public int ItemIdOnShow
	{
		set
		{
			itemidOnShow = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mbFromDaTing = false;
		if (sourceScroll == null)
		{
			sourceScroll = sourceGO.transform.GetComponentInChildren<ScrollRect>();
			sourceContent = sourceScroll.content;
		}
		if (m_ItemTextSourceDes.Count == 0)
		{
			for (int i = 0; i < sourceContent.childCount; i++)
			{
				m_ItemTextSourceDes.Add(sourceContent.GetChild(i).GetComponentInChildren<TextMeshProUGUI>());
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		btn_Discard.onClick.AddListener(OnDiscardClick);
		btn_Use.onClick.AddListener(UseItem);
		btn_Equip.onClick.AddListener(EquipOrUnEquip);
		if (btn_YuShe != null)
		{
			btn_YuShe.onClick.AddListener(delegate
			{
				MPEventArgs args = new MPEventArgs(MPETypes.EquipYuShe)
				{
					Params = { (object)showingitem }
				};
				MPEventManager.Instance.AddNewEvent(args);
			});
		}
		if (btn_Add != null)
		{
			btn_Add.onClick.AddListener(delegate
			{
				MPEventArgs args = new MPEventArgs(MPETypes.SelectItem)
				{
					Params = { (object)showingitem }
				};
				MPEventManager.Instance.AddNewEvent(args);
			});
		}
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		if (AppGame.Instance.m_MobileTest)
		{
			img_FromDesBG.raycastTarget = true;
			img_FromDesBG.GetOrAddComponent<Button>().onClick.AddListener(ShowItemSourceOnMap);
		}
	}

	private new void Update()
	{
		if (Input.GetKeyDown(KeyCode.Q) || (WorldManager.Instance.m_PlayerInputAction.UI.enabled && WorldManager.Instance.m_PlayerInputAction.UI.Locate.WasPerformedThisFrame()))
		{
			ShowItemSourceOnMap();
		}
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void EquipOrUnEquip()
	{
		AudioController.PlayBtn("system_xingnangzb");
		ItemPrototype itemPro = showingitem.GetItemPro();
		if (itemPro.type == 1 && itemPro.subType == 11 && PlayerController.Instance.m_PlayerEntity.beforeShiZhuangId != 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.taskismajor, bquest: true);
			return;
		}
		bool flag = showingitem.GetSlot() < 12;
		if (showingitem.equipedNpcId != -1)
		{
			flag = true;
		}
		MPEventArgs e = new MPEventArgs(MPETypes.ITEMDETIALEQUIPUSEBTNCLICK);
		MPEventArgs e2 = new MPEventArgs(MPETypes.ON_STORAGE_ITEM_CLICKED);
		e.Params.Add(showingitem);
		e2.Params.Add(showingitem);
		if (flag)
		{
			if (showingitem.equipedNpcId != -1)
			{
				if (WorldManager.Instance.GetEntity(showingitem.equipedNpcId) is NpcEntity npcEntity)
				{
					Item equipItemWithEquipedId = npcEntity.m_itemStorage.GetEquipItemWithEquipedId(showingitem);
					npcEntity.m_itemStorage.EquipItem(equipItemWithEquipedId, bOn: false, -1, mbRemove: false, 0L);
					npcEntity.m_itemStorage.RemoveItem(equipItemWithEquipedId, 1);
				}
				showingitem.equipedNpcId = -1L;
			}
			else if (showingitem.GetItemPro().type == 1 && showingitem.GetItemPro().subType == 9)
			{
				if (PlayerController.Instance != null && (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE || PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN))
				{
					Tools.ShowItemUsedPop(LocalString.cantunequiphoursing);
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(showingitem, bOn: false, -1, mbRemove: false, 0L);
					btn_Equip.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.tags_zhuangbei);
				}
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(showingitem, bOn: false, -1, mbRemove: false, 0L);
				btn_Equip.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.tags_zhuangbei);
			}
		}
		else
		{
			if (!showingitem.CanEquip_NOS)
			{
				Tools.ShowItemUsedPop(LocalString.noduration);
				return;
			}
			if (showingitem.Proto_NOS().subType < 9 && showingitem.Proto_NOS().useCondition != null && !AnswerViewNew.IsMatchMultCondition(showingitem.Proto_NOS().useCondition, null))
			{
				Tools.ShowItemUsedPop(LocalString.unmatchwithcurequip);
				return;
			}
			ItemEquip equip = showingitem.GetEquip();
			if (LearnViewNew.Instance.isShowNpc)
			{
				ItemStorage itemStorage = LearnViewNew.Instance.npcEntity.m_itemStorage;
				ItemStorage itemStorage2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
				Item item = itemStorage.GetItem((int)ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId));
				Item item2 = itemStorage.CreateAndAddByItemId(showingitem.GetItemPro().itemId, showingitem.GetOverlap());
				item2.CreateData(showingitem);
				item2.equipedNpcId = LearnViewNew.Instance.npcEntity.guid;
				itemStorage.EquipItem(item2, bOn: true, (int)ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId), mbRemove: false, 0L);
				if (item != null)
				{
					Item equipItemWithEquipedId2 = itemStorage2.GetEquipItemWithEquipedId(item);
					if (equipItemWithEquipedId2 != null)
					{
						equipItemWithEquipedId2.equipedNpcId = -1L;
					}
					itemStorage.RemoveItem(item, item.GetOverlap());
				}
				showingitem.equipedNpcId = LearnViewNew.Instance.npcEntity.guid;
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(showingitem, bOn: true, (int)ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId), mbRemove: false, 0L);
			}
			btn_Equip.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.xiexia);
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindao)
			{
				JingMaiYinDaoView yindaoView = LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindaoView;
				yindaoView.OnNext(2, delegate
				{
					yindaoView.AddUICanvas(LearnViewNew.Instance.m_AttriAndBagView.attriPart.yaopingParent);
				});
			}
		}
		BagTipView instance = BagTipView.Instance;
		if (instance != null)
		{
			instance.RefreshBag();
		}
		MPEventManager.Instance.AddNewEventImmediately(e);
		MPEventManager.Instance.AddNewEventImmediately(e2);
		if (PlayerAttriAndBagView.Instance != null && PlayerAttriAndBagView.Instance.attriPart != null)
		{
			PlayerAttriAndBagView.Instance.attriPart.OnReset();
		}
		if (BagPartView != null)
		{
			BagPartView.ResetShow();
		}
		if (EquipPart != null)
		{
			EquipPart.Refresh();
		}
		if (bagAttr != null)
		{
			bagAttr.Refresh();
		}
		if (btn_OutsideMask != null)
		{
			btn_OutsideMask.gameObject.SetActive(value: false);
		}
	}

	private void UseItem()
	{
		if (!btn_Use.isActiveAndEnabled)
		{
			return;
		}
		AudioController.PlayBtn("system_xingnangsd");
		MPEventArgs e = new MPEventArgs(MPETypes.ITEMDETIALEQUIPUSEBTNCLICK);
		if (PlayerAttriAndBagView.IsInitialized() && PlayerAttriAndBagView.Instance.ShowAttriPart && BagView_mobile.Instance == null && PlayerAttriAndBagView.Instance.attriPart.selectedShotcutPart)
		{
			string[] array = PlayerAttriAndBagView.Instance.attriPart.selectedShotcut.Split('.');
			int result = 0;
			int result2 = 0;
			if (int.TryParse(array[0], out result) && int.TryParse(array[1], out result2))
			{
				MonoSingleton<ShotcutExecuter>.Instance.EquipItem(result, result2, showingitem.m_pProtoId);
				BagTipView instance = BagTipView.Instance;
				if (instance != null)
				{
					instance.RefreshBag();
				}
				if (PlayerAttriAndBagView.Instance != null && PlayerAttriAndBagView.Instance.attriPart != null)
				{
					PlayerAttriAndBagView.Instance.attriPart.OnReset();
				}
				e.Params.Add(showingitem);
				MPEventManager.Instance.AddNewEvent(e);
				MPEventManager.Instance.AddNewEvent(e);
				MPEventArgs e2 = new MPEventArgs(MPETypes.ON_STORAGE_ITEM_CLICKED);
				e2.Params.Add(showingitem);
				MPEventManager.Instance.AddNewEvent(e2);
				if (LearnViewNew.Instance != null && LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindao)
				{
					LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindaoView.OnNext(3, delegate
					{
					});
				}
			}
			return;
		}
		bool flag = false;
		if (showingitem.Proto_NOS().type == 4 && (showingitem.Proto_NOS().subType == 16 || showingitem.Proto_NOS().subType == 17))
		{
			flag = true;
		}
		int num = 1;
		if (flag)
		{
			num = showingitem.GetOverlap();
		}
		bool flag2 = false;
		if (showingitem.GetItemPro().type == 4 && showingitem.GetItemPro().subType == 16)
		{
			List<AnswerViewNew.MatchResult> matchResults = new List<AnswerViewNew.MatchResult>();
			if (showingitem.GetItemPro().miscvalue1.Length > 1 && !AnswerViewNew.IsMatchMultCondition(showingitem.GetItemPro().miscvalue1, matchResults))
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.DoMatchResultsTip(matchResults, showingitem);
				return;
			}
			int num2 = 0;
			bool flag3 = true;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			while (flag3 && num2 < num)
			{
				flag3 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.UseItemAttri2(showingitem, (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc) ? LearnViewNew.Instance.npcEntity : null, out var attriresult);
				if (attriresult != null)
				{
					foreach (KeyValuePair<int, int> item2 in attriresult)
					{
						if (dictionary.TryGetValue(item2.Key, out var value))
						{
							dictionary[item2.Key] = value + item2.Value;
						}
						else
						{
							dictionary.Add(item2.Key, item2.Value);
						}
					}
				}
				num2++;
			}
			if (num2 > 0)
			{
				if (dictionary.Count > 0)
				{
					foreach (KeyValuePair<int, int> item3 in dictionary)
					{
						if (item3.Value > 0)
						{
							string msg = $"{LocalStringArray.m_AttrName[item3.Key]} x {item3.Value}";
							HintUILayer.Instance.PopGetItemMsg(msg, "<color=#2EDFA3>" + LocalString.get + "</color>");
						}
						else if (item3.Value < 0)
						{
							string msg2 = $"{LocalStringArray.m_AttrName[item3.Key]} x {-item3.Value}";
							HintUILayer.Instance.PopGetItemMsg(msg2, "<color=#e25757>" + LocalString.kouchu + "</color>");
						}
					}
				}
				NpcEntity npcEntity = ((LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc) ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity);
				if (WorldManager.Instance.IsPlayer(npcEntity.guid) && npcEntity is PlayerEntity)
				{
					PlayerEntity playerEntity = (PlayerEntity)npcEntity;
					if (!playerEntity.m_PlayerUsedItemCount.ContainsKey(showingitem.m_pProtoId))
					{
						playerEntity.m_PlayerUsedItemCount[showingitem.m_pProtoId] = 0;
					}
					playerEntity.m_PlayerUsedItemCount[showingitem.m_pProtoId] += num2;
					playerEntity.m_StuntManager.OnUsedItem();
					WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_UsedItemCount);
					Singleton<EntrustGlobalManager>.Instance.OnItemUsed(showingitem);
				}
				else
				{
					npcEntity.AddNpcUsedItemCount(showingitem.m_pProtoId, num2);
				}
				if (showingitem.GetItemPro() != null)
				{
					if (showingitem.GetItemPro().scriptId > 0)
					{
						AutomatScriptManager.Instance.ExeScript(showingitem.GetItemPro().scriptId, npcEntity, AutomatScript.ScriptType.ST_NONE);
					}
					int? num3 = showingitem.GetItemPro().useShowDialogId;
					if (num3.HasValue && num3.Value > 0)
					{
						(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "") as NpcChatView).ShowNpcTalk(num3.Value, 0L);
					}
				}
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(showingitem, num2);
			}
		}
		else
		{
			for (int num4 = 0; num4 < num; num4++)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_itemStorage.UseItem(showingitem, mbPlayerItem: false, 1, (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc) ? LearnViewNew.Instance.npcEntity : null))
				{
					break;
				}
				if (showingitem.Proto_NOS().type != 2 || showingitem.Proto_NOS().subType != 6)
				{
					if (showingitem.Proto_NOS().type == 2 && showingitem.Proto_NOS().subType == 7)
					{
						flag2 = true;
					}
					else
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(showingitem, 1);
					}
				}
			}
		}
		e.Params.Add(showingitem);
		MPEventManager.Instance.AddNewEvent(e);
		MonoSingleton<ShotcutExecuter>.Instance.RefresSlotUI();
		if (showingitem.GetOverlap() <= 0)
		{
			ShowItem(null);
		}
		else
		{
			Item item = showingitem;
			showingitem = null;
			ShowItem(item);
		}
		if (bagAttr != null)
		{
			bagAttr.Refresh();
		}
		if (BagPartView != null)
		{
			BagPartView.ResetShow();
		}
		if (btn_OutsideMask != null)
		{
			btn_OutsideMask.gameObject.SetActive(value: false);
		}
		if (flag2)
		{
			LearnViewNew.Instance?.OnClickClose();
			BagView_mobile.Instance?.Close();
		}
	}

	public void OnDiscardClick()
	{
		AudioController.PlayBtn("system_xingnangdiu");
		if (showingitem.GetEquip() != null)
		{
			equipDiscardPop.OnShow(showingitem);
			equipDiscardPop.SetActivate(active: false);
		}
		else
		{
			discardPop.OnShow(showingitem);
			discardPop.SetActivate(active: false);
		}
	}

	private void ShowItemSourceOnMap()
	{
		if (!cantShowSource && entity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = entity.savePos;
			MapManager.Instance?.OpenMapViewAndSetMapShowPos(entity.savePos);
		}
	}

	public void HidePriceAndButtons()
	{
		btn_Discard?.SetActivate(active: false);
		btn_Use?.SetActivate(active: false);
		btn_Equip?.SetActivate(active: false);
		obj_Sell?.SetActivate(active: false);
	}

	public void ShowYuSheBtn()
	{
		HideButtons();
		btn_YuShe.SetActivate(active: true);
	}

	public void ShowAddItemBtn()
	{
		HideButtons();
		btn_Add.SetActivate(active: true);
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			txt_key.SetActivate(active: false);
			txt_rein.SetActivate(active: false);
			img_rein.SetActivate(active: false);
		}
		else
		{
			txt_key.SetActivate(isKey);
			txt_rein.SetActivate(!isKey);
			img_rein.SetActivate(!isKey);
		}
	}

	public void ShowItem(Item item, bool notPlayer = false, int shopPrice = -1, Item compareItem = null, bool mb_FromDaTing = false)
	{
		mbFromDaTing = mb_FromDaTing;
		if (item == null)
		{
			showingitem = null;
			base.gameObject.SetActive(value: false);
			return;
		}
		if ((showingitem == item && shopPrice <= -1) || item == null)
		{
			base.gameObject.SetActive(value: false);
			btn_OutsideMask?.gameObject.SetActive(value: false);
			showingitem = null;
			return;
		}
		item.isNewAdd = false;
		showingitem = item;
		if (btn_OutsideMask != null)
		{
			btn_OutsideMask.gameObject.SetActive(value: true);
			btn_OutsideMask.onClick.RemoveAllListeners();
			btn_OutsideMask.onClick.AddListener(delegate
			{
				base.gameObject.SetActive(value: false);
				btn_OutsideMask.gameObject.SetActive(value: false);
				showingitem = null;
			});
		}
		if (btn_Mask != null)
		{
			btn_Mask.onClick.RemoveAllListeners();
			btn_Mask.onClick.AddListener(delegate
			{
				base.gameObject.SetActive(value: false);
				btn_OutsideMask?.gameObject.SetActive(value: false);
				showingitem = null;
			});
		}
		if (obj_Sell != null)
		{
			obj_Sell.gameObject.SetActivate(!mbFromDaTing);
		}
		obj_Equip.SetActive(value: false);
		obj_Effect.SetActive(value: false);
		btn_Discard.gameObject.SetActive(value: false);
		btn_Equip.gameObject.SetActive(value: false);
		btn_Use.gameObject.SetActive(value: false);
		btn_YuShe.SetActivate(active: false);
		btn_Add.SetActivate(active: false);
		equipData.SetActivate(active: false);
		txt_TenacityValue.transform.parent.transform.gameObject.SetActive(value: false);
		txt_SharpValue.transform.parent.transform.gameObject.SetActive(value: false);
		txt_Request.gameObject.SetActive(value: false);
		txt_Durability.gameObject.SetActive(value: false);
		txt_Noeffect.gameObject.SetActive(value: false);
		txt_UsableAttri.SetActivate(active: false);
		txt_UsableDes.SetActivate(active: false);
		obj_Equped.SetActive(showingitem.IsEquiped_NOS);
		bool flag = false;
		Item itemInNpcStorage = null;
		if (showingitem.equipedNpcId != -1 && TeamManager.Instance.IsInPlayerTeam(showingitem.equipedNpcId) && WorldManager.Instance.GetEntity(showingitem.equipedNpcId) is NpcEntity npcEntity)
		{
			itemInNpcStorage = npcEntity.m_itemStorage.GetEquipItemWithEquipedId(item);
			if (itemInNpcStorage != null && (from e in npcEntity.m_itemStorage.GetEquipedItemList()
				where e == itemInNpcStorage
				select e).Count() > 0)
			{
				flag = true;
			}
		}
		if ((from e in WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedItemList()
			where e == item
			select e).Count() > 0 || flag)
		{
			obj_Equped.SetActive(value: true);
		}
		else
		{
			obj_Equped.SetActive(value: false);
		}
		img_TenacityFillFake.fillAmount = 0f;
		img_SharpFillFake.fillAmount = 0f;
		for (int num = 0; num < txt_BaseAttriCompare.Length; num++)
		{
			txt_AttrName[num].transform.parent.SetActivate(active: true);
			txt_BaseAttriCompare[num].transform.parent.SetActivate(compareItem != null);
			img_Compare[num].SetActivate(compareItem != null);
			txt_BaseAttries[num].SetActivate(active: true);
		}
		ItemPrototype itemPro = showingitem.GetItemPro();
		ItemEquip equip = showingitem.GetEquip();
		if (itemInNpcStorage != null)
		{
			itemPro = itemInNpcStorage.GetItemPro();
			equip = itemInNpcStorage.GetEquip();
		}
		txt_ItemName.SetLocalText(showingitem.Name_NOS + showingitem.IntensifyDes_NOS);
		if (showingitem.GetItemPro().subType == 15)
		{
			if (showingitem.m_Quality == 6)
			{
				txt_Quality.enableVertexGradient = true;
				txt_Quality.overrideColorTags = true;
			}
			else
			{
				txt_Quality.enableVertexGradient = false;
				txt_Quality.overrideColorTags = false;
			}
			txt_Quality.SetLocalText($"{LocalString.quality}{showingitem.QualityDes_NOSNew}");
		}
		else
		{
			txt_Quality.enableVertexGradient = false;
			txt_Quality.overrideColorTags = false;
			txt_Quality.SetLocalText($"{LocalString.quality}{showingitem.QualityDes_NOS}");
		}
		string level = LocalString.level;
		txt_Level.SetLocalText(level + showingitem.LevelDes_NOS);
		txt_Amount.SetLocalText(showingitem.Amount_NOS.ToString());
		string nameAndPos = NpcPrototype.GetNameAndPos(showingitem.m_ChuShiRandomNpcId);
		nameAndPos = showingitem.Description_NOS.Replace("{X}", nameAndPos);
		txt_Description.SetLocalText(nameAndPos);
		txt_PriceDes.SetLocalText(LocalString.saleprice);
		txt_Price.SetLocalText((shopPrice == -1) ? showingitem.GetSellPrice().ToString() : shopPrice.ToString());
		img_ItemBG.sprite = showingitem.IconBGNotEquip_NOS();
		img_BackGround.sprite = Tools.GetIconByQuaNew(showingitem.m_Quality);
		if (showingitem.IsEquip_NOS)
		{
			img_Type.sprite = showingitem.WeaponTypeIcon_NOS();
		}
		else
		{
			img_Type.sprite = showingitem.ItemTypeIcon_NOS();
		}
		img_Item.sprite = showingitem.Icon_NOS();
		txt_Request.SetLocalText(showingitem.RequestDes_NOS);
		if (Tools.IsStrAvailable(showingitem.RequestDes_NOS))
		{
			txt_Request.gameObject.SetActive(value: true);
		}
		List<WordEntryItem> list = showingitem.m_WordEntryList;
		if (list == null || (list.Count == 0 && itemPro.type != 1))
		{
			List<WordEntry> groupWords = WordEntryLooter.Instance.GetGroupWords(itemPro.wordentrygroup);
			list = new List<WordEntryItem>();
			if (groupWords.Count == 1)
			{
				for (int num2 = 0; num2 < groupWords.Count; num2++)
				{
					long id = groupWords[num2].id;
					int min = groupWords[num2].min;
					list.Add(new WordEntryItem(id, min));
				}
			}
			else if (groupWords.Count > 1)
			{
				for (int num3 = 0; num3 < Math.Min(groupWords.Count, 5); num3++)
				{
					int num4 = -1;
					int tvalue = -1;
					list.Add(new WordEntryItem(num4, tvalue));
				}
			}
		}
		obj_Effect.SetActive(list.Count <= 0);
		if (itemPro.type == 4 && itemPro.subType == 17)
		{
			foreach (WordEntryItem item2 in list)
			{
				item2.needhidevalue_NOS = true;
			}
		}
		bool flag2 = true;
		if (itemPro.type == 3 && (itemPro.subType == 18 || itemPro.subType == 19 || (itemPro.subType == 20 && itemPro.miscvalue4 != "MIJUAN")))
		{
			flag2 = false;
			txt_Noeffect.SetActivate(active: true);
		}
		List<UIItemData> list2 = ((IEnumerable<WordEntryItem>)list).Select((Func<WordEntryItem, UIItemData>)((WordEntryItem e) => e)).ToList();
		effectGrid.DataProvider = list2;
		txt_Noeffect.SetActivate(!flag2 || list2.Count <= 0);
		citiaoLayout.SetActivate(flag2 && list2.Count > 0);
		ShowOrHideCitiao(flag2 && list2.Count > 0);
		int num5 = 0;
		bool flag3 = false;
		switch ((ItemPrototype._CLASS)itemPro.type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
		{
			txt_AttriTitle.SetLocalText(LocalString.equipproper);
			txt_Durability.gameObject.SetActive(value: true);
			txt_Durability.SetLocalText(LocalString.duration + showingitem.m_Durability);
			if (!txt_Request.gameObject.activeSelf)
			{
				txt_Request.SetActivate(active: true);
				txt_Request.SetLocalText(txt_Durability.text);
				txt_Durability.SetLocalText(string.Empty);
			}
			obj_Equip.SetActive(value: true);
			foreach (KeyValuePair<int, int> item3 in showingitem.m_BaseAttri)
			{
				txt_AttrName[num5].transform.parent.SetActivate(active: true);
				txt_AttrName[num5].SetLocalText(LocalStringArray.m_AttrName[item3.Key]);
				txt_BaseAttries[num5++].SetLocalText(Tools.IntensifyValue(item3.Value, showingitem.m_Intensify).ToString());
			}
			if (compareItem != null)
			{
				num5 = 0;
				int[] compareAttr = getCompareAttr(showingitem);
				int[] compareAttr2 = getCompareAttr(compareItem);
				for (int num10 = 0; num10 < compareAttr.Length; num10++)
				{
					num5++;
					Sprite sprite;
					if (compareAttr2.Length == 0 || compareAttr2.Length <= num10)
					{
						sprite = null;
					}
					else
					{
						sprite = ((compareAttr2[num10] > compareAttr[num10]) ? compareUpDown[1] : compareUpDown[0]);
						if (compareAttr[num10] == compareAttr2[num10])
						{
							sprite = null;
						}
						txt_BaseAttriCompare[num10].SetLocalText(compareAttr2[num10].ToString());
					}
					if (sprite != null)
					{
						img_Compare[num10].sprite = sprite;
					}
					img_Compare[num10].SetActivate(sprite != null);
					txt_BaseAttriCompare[num10].SetActivate(sprite != null);
				}
			}
			else
			{
				for (int num11 = 0; num11 < txt_BaseAttriCompare.Length; num11++)
				{
					txt_BaseAttriCompare[num11].SetActivate(active: false);
				}
			}
			equipData.SetActivate(active: true);
			txt_TenacityValue.transform.parent.transform.gameObject.SetActive(value: true);
			txt_SharpValue.transform.parent.transform.gameObject.SetActive(value: true);
			int tenacity = showingitem.m_Tenacity;
			int sharp = showingitem.m_Sharp;
			string arg = "#F0F0F0";
			Image image = img_SharpFill;
			Image image2 = img_SharpFillFake;
			Image image3 = img_TenacityFill;
			Sprite sprite2 = (img_SharpFillFake.sprite = compareFill[0]);
			Sprite sprite4 = (image3.sprite = sprite2);
			Sprite sprite6 = (image2.sprite = sprite4);
			image.sprite = sprite6;
			if (compareItem != null)
			{
				int tenacity2 = compareItem.m_Tenacity;
				int sharp2 = compareItem.m_Sharp;
				if (tenacity2 > tenacity)
				{
					arg = "#7A6F6F";
					img_TenacityFillFake.sprite = compareFill[2];
					img_TenacityFillFake.fillAmount = compareItem.TenacityProportion_NOS;
					img_TenacityFill.fillAmount = showingitem.TenacityProportion_NOS;
				}
				else if (tenacity2 < tenacity)
				{
					arg = "#A7C2C4";
					img_TenacityFill.sprite = compareFill[1];
					img_TenacityFillFake.fillAmount = showingitem.TenacityProportion_NOS;
					img_TenacityFill.fillAmount = compareItem.TenacityProportion_NOS;
				}
				txt_TenacityValue.SetLocalText($"<color={arg}>{showingitem.m_Tenacity}/</color>{showingitem.MaxTenacity_NOS}");
				arg = "#F0F0F0";
				if (sharp2 > sharp)
				{
					arg = "#7A6F6F";
					img_SharpFillFake.sprite = compareFill[2];
					img_SharpFillFake.fillAmount = compareItem.SharpProportion_NOS;
					img_SharpFill.fillAmount = showingitem.SharpProportion_NOS;
				}
				else if (sharp2 < sharp)
				{
					arg = "#A7C2C4";
					img_SharpFillFake.sprite = compareFill[1];
					img_SharpFillFake.fillAmount = showingitem.SharpProportion_NOS;
					img_SharpFill.fillAmount = compareItem.SharpProportion_NOS;
				}
				txt_SharpValue.SetLocalText($"<color={arg}>{showingitem.m_Sharp}</color>");
			}
			else
			{
				txt_TenacityValue.SetLocalText(showingitem.TenacityDes_NOS);
				txt_SharpValue.SetLocalText(showingitem.SharpDes_NOS);
				img_TenacityFill.fillAmount = showingitem.TenacityProportion_NOS;
				img_SharpFill.fillAmount = showingitem.SharpProportion_NOS;
			}
			btn_Equip.gameObject.SetActive(value: true);
			bool flag6 = showingitem.GetSlot() < 12;
			if (itemInNpcStorage != null)
			{
				flag6 = true;
			}
			if (flag6)
			{
				txt_EquipBtn.SetLocalText(LocalString.xiexia);
			}
			else
			{
				ItemStorage itemStorage = null;
				itemStorage = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity.m_itemStorage : LearnViewNew.Instance.npcEntity.m_itemStorage);
				if (itemStorage != null)
				{
					ItemStorage.ItemSlot equipSlotByPart = ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId);
					txt_EquipBtn.SetLocalText((itemStorage.m_ItemLocker[(int)equipSlotByPart] != null) ? LocalString.instead : LocalString.tags_zhuangbei);
				}
			}
			if (itemPro.type != 1 || itemPro.subType != 11)
			{
				break;
			}
			txt_UsableAttri.SetActivate(active: true);
			int.TryParse(itemPro.miscvalue2, out var result4);
			string text7 = "";
			if (result4 != 0)
			{
				SpellEffect infoById2 = SpellEffect.GetInfoById(result4);
				if (infoById2 != null && Tools.IsStrAvailable(Stringlang.GetStr(infoById2.buffdescription)))
				{
					text7 = string.Format(LocalString.geteffect, Stringlang.GetStr(infoById2.buffname), Stringlang.GetStr(infoById2.buffdescription));
				}
			}
			txt_UsableAttri.SetLocalText("<nobr>" + LocalString.geteffecttitle2 + text7 + "</nobr>");
			equipData.SetActivate(active: false);
			txt_TenacityValue.transform.parent.transform.gameObject.SetActive(value: false);
			txt_SharpValue.transform.parent.transform.gameObject.SetActive(value: false);
			break;
		}
		case ItemPrototype._CLASS.C_QUEST:
			switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				if (!string.IsNullOrEmpty(itemPro.miscvalue1))
				{
					obj_Equip.SetActive(value: true);
					btn_Use.gameObject.SetActive(value: true);
					txt_Use.SetLocalText(LocalString.tip3);
					btn_Use.interactable = true;
					txt_UsableAttri.SetActivate(active: true);
					txt_UsableAttri.SetLocalText("<nobr>" + showingitem.GetItemMiscvaluePurpose() + "</nobr>");
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
				if (!string.IsNullOrEmpty(itemPro.miscvalue1))
				{
					obj_Equip.SetActive(value: true);
					btn_Use.gameObject.SetActive(value: true);
					txt_Use.SetLocalText(LocalString.act);
					btn_Use.interactable = true;
					txt_UsableAttri.SetActivate(active: true);
					txt_UsableAttri.SetLocalText("<nobr>" + showingitem.GetItemMiscvaluePurpose() + "</nobr>");
				}
				break;
			}
			flag3 = true;
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
		{
			txt_AttriTitle.SetLocalText(LocalString.materialproper);
			obj_Equip.SetActive(value: true);
			txt_UsableAttri.SetActivate(active: true);
			string text6 = showingitem.GetItemMiscvaluePurpose();
			if (itemPro.subType == 18 || itemPro.miscvalue4 == "DAOJU")
			{
				text6 += LocalString.useasitem;
			}
			else if (itemPro.subType == 19 || itemPro.miscvalue4 == "DANYAO")
			{
				text6 += LocalString.useasdanyao;
			}
			else if (itemPro.subType == 20 || itemPro.miscvalue4 == "MIJUAN")
			{
				text6 += LocalString.useasmijuan;
			}
			txt_UsableAttri.SetLocalText("<nobr>" + text6 + "</nobr>");
			break;
		}
		case ItemPrototype._CLASS.C_USEABLE:
			txt_AttriTitle.SetLocalText(LocalString.itemproper);
			obj_Equip.SetActive(value: true);
			txt_UsableAttri.SetActivate(active: true);
			txt_UsableAttri.SetLocalText("<nobr>" + showingitem.GetItemMiscvaluePurpose() + "</nobr>");
			switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
			case ItemPrototype._SUB_CLASS.SC_BELT:
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
			case ItemPrototype._SUB_CLASS.SC_MA:
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				btn_Use.interactable = true;
				obj_Equip.SetActive(value: true);
				txt_UsableAttri.SetActivate(active: true);
				txt_UsableAttri.SetLocalText(showingitem.GetItemMiscvaluePurpose());
				if (itemPro.subType == 6 || itemPro.subType == 4)
				{
					UnitController unitController = WorldManager.Instance.m_PlayerEntity.m_Controller as UnitController;
					int num8 = 0;
					string text4 = "\n";
					bool flag4 = itemPro.subType == 4;
					bool flag5 = false;
					SpellEffect infoById = SpellEffect.GetInfoById(itemPro.spellId);
					if (infoById != null)
					{
						for (int num9 = 0; num9 < unitController.m_CurSpellList.Count; num9++)
						{
							if (unitController.m_CurSpellList[num9].m_SpellPrototype.id == (flag4 ? 1034 : 1035))
							{
								text4 += (flag4 ? LocalString.fullup : LocalString.drunk);
								flag5 = true;
								break;
							}
						}
						foreach (SpellAura applyedAura in unitController.m_ApplyedAuras)
						{
							if (!flag5 && applyedAura.m_SpellEffect.id == (flag4 ? 12000 : 14000))
							{
								text4 += (flag4 ? LocalString.fullup : LocalString.drunk);
								flag5 = true;
								break;
							}
							if (applyedAura.m_SpellEffect.overlapType == 4 && applyedAura.m_SpellEffect.overlapTypeGroup == (flag4 ? 12010 : 14010))
							{
								num8++;
							}
						}
						if (!flag5)
						{
							text4 += string.Format(LocalString.degree, flag4 ? LocalString.fullup2 : LocalString.drunk2, num8);
						}
						string text5 = Stringlang.GetStr(flag4 ? 160005 : 160007) + Stringlang.GetStr(infoById.buffdescription) + Stringlang.GetStr(flag4 ? 160006 : 160008) + text4;
						txt_UsableAttri.SetLocalText(txt_UsableAttri.text + "\n" + text5);
					}
				}
				txt_UsableAttri.SetLocalText("<nobr>" + txt_UsableAttri.text + "</nobr>");
				if (PlayerAttriAndBagView.IsInitialized() && PlayerAttriAndBagView.Instance.isLearnViewNewOpen && PlayerAttriAndBagView.Instance.ShowAttriPart)
				{
					string[] array3 = PlayerAttriAndBagView.Instance.attriPart.selectedShotcut.Split('.');
					int result2 = 0;
					int result3 = 0;
					if (!int.TryParse(array3[0], out result2) || !int.TryParse(array3[1], out result3))
					{
						return;
					}
					if (MonoSingleton<ShotcutExecuter>.Instance.Manager[result2][result3] == showingitem.m_pProtoId)
					{
						txt_Use.SetLocalText(LocalString.xiexia);
					}
					else
					{
						txt_Use.SetLocalText(LocalString.tags_zhuangbei);
					}
				}
				if (itemPro.subType == 19)
				{
					if (showingitem.m_IsCuiQu)
					{
						txt_Use.SetLocalText(LocalString.rewrite);
					}
					else
					{
						txt_Use.SetLocalText(LocalString.cuiqu);
					}
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
			case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				txt_UsableAttri.SetActivate(active: true);
				obj_Equip.SetActive(value: true);
				txt_UsableAttri.SetLocalText("<nobr>" + showingitem.GetItemMiscvaluePurpose() + "</nobr>");
				break;
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				obj_Equip.SetActive(value: true);
				txt_Durability.gameObject.SetActive(value: true);
				txt_Durability.SetLocalText(LocalString.duration + showingitem.m_Durability);
				break;
			case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
			{
				int waiGongWeiLi = 0;
				int neiGongWeiLi = 0;
				int spellId = ItemPrototype.GetItemPrototype(showingitem.m_pProtoId).spellId;
				SpellPrototype.GetNeiGongWaiGongWeiLi(spellId, ref waiGongWeiLi, ref neiGongWeiLi);
				long[] array = SpellPrototype.GetSpellProtype(spellId).effectValue.ToList().Distinct().ToArray();
				MiJi_graph.GetClassifyNodeList(PlayerController.Instance.guid, spellId);
				string text = "";
				string text2 = "";
				string text3 = "";
				long[] array2 = array;
				foreach (long num7 in array2)
				{
					if (SpellEffect.GetInfoById(num7) != null)
					{
						SpellEffect.GetInfoById(num7);
						text2 = SpellEffect.GetNameStr(num7, mbUseQualityColor: false);
						text3 = SpellEffect.GetDescStr(num7);
						if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
						{
							text = text + "(" + text2 + ")" + text3 + "。";
						}
					}
				}
				txt_UsableAttri.SetLocalText(string.Format(LocalString.propertytitle, waiGongWeiLi, neiGongWeiLi, SpellPrototype.GetRangeDescStr(spellId), Tools.IsStrAvailable(text) ? text : "造成伤害"));
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_SHOE:
				btn_Use.gameObject.SetActive(value: false);
				break;
			case ItemPrototype._SUB_CLASS.SC_WEISHI:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				btn_Use.interactable = true;
				obj_Equip.SetActive(value: true);
				txt_UsableAttri.SetActivate(active: true);
				txt_UsableAttri.SetLocalText("<nobr>" + string.Format(LocalString.propertytitle2, showingitem.NameDes_NOS) + "</nobr>");
				break;
			case ItemPrototype._SUB_CLASS.SC_CHUILIAN:
			{
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				btn_Use.interactable = true;
				obj_Equip.SetActive(value: true);
				txt_UsableAttri.SetActivate(active: true);
				int result = 0;
				if (int.TryParse(showingitem.Proto_NOS().miscvalue2, out result))
				{
					txt_UsableAttri.SetLocalText("<nobr>" + string.Format(LocalString.propertytitle3, result / 720) + "</nobr>");
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_END:
				obj_Equip.SetActive(value: true);
				break;
			case ItemPrototype._SUB_CLASS.SC_PROP_DRAW:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.act);
				btn_Use.interactable = true;
				break;
			case ItemPrototype._SUB_CLASS.SC_PROP_BUFFITEM:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				btn_Use.interactable = true;
				break;
			case ItemPrototype._SUB_CLASS.SC_PROP_BOXMAP:
			case ItemPrototype._SUB_CLASS.SC_PROP_REPEATABLE_BOXMAP:
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.SetLocalText(LocalString.use);
				btn_Use.interactable = true;
				break;
			}
			btn_Use.gameObject.SetActive(item.Proto_NOS().usable == 0);
			break;
		}
		btn_Discard.gameObject.SetActive(!flag3);
		if (itemPro.type == 1)
		{
			sbyte subType = itemPro.subType;
			if ((uint)(subType - 9) <= 2u)
			{
				btn_Discard.gameObject.SetActivate(active: false);
			}
		}
		for (int num12 = num5; num12 < txt_AttrName.Length; num12++)
		{
			txt_AttrName[num12].transform.parent.SetActivate(active: false);
		}
		base.gameObject.SetActive(value: true);
		StartCoroutine(WaitSetData());
		if (list2.Count > 0)
		{
			RectTransform[] componentsInChildren = effectGrid.GetComponentsInChildren<RectTransform>();
			for (int num13 = 0; num13 < componentsInChildren.Length; num13++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[num13]);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(effectGrid.transform as RectTransform);
		}
		if (mbFromDaTing)
		{
			btn_Discard.gameObject.SetActivate(active: false);
			btn_Equip.gameObject.SetActivate(active: false);
			btn_Use.gameObject.SetActivate(active: false);
		}
		RefreshSourceDes(item, !IsEquip(itemPro), list2.Count > 0 && !isShow(itemPro));
		ItemDetailFabrication.OnInit(item);
		bool flag7 = BagTipView.Instance != null && BagTipView.Instance.Guid != WorldManager.Instance.m_PlayerEntity.guid;
		if (item.isIllustratedHandbook || flag7)
		{
			obj_Sell.gameObject.SetActive(value: false);
			btn_Discard.gameObject.SetActive(value: false);
			btn_Equip.gameObject.SetActive(value: false);
			btn_Use.gameObject.SetActive(value: false);
		}
		if (scrollContent != null)
		{
			AppGame.Instance.WaitFrameDo(2, delegate
			{
				Canvas.ForceUpdateCanvases();
				LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent);
				Canvas.ForceUpdateCanvases();
				if (scrollContent != null && scrollRect.parent != null)
				{
					scrollContent.localPosition = Vector2.zero;
					LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.parent as RectTransform);
					img_Arrow.SetActivate(active: false);
					if (scrollContent.rect.height > m_MobileScrollLimit)
					{
						scrollRect.sizeDelta = new Vector2(scrollRect.rect.width, m_MobileScrollLimit);
						bool vertical = scrollRect.rect.height < scrollContent.rect.height;
						scrollRect.GetComponent<ScrollRect>().vertical = vertical;
						img_Arrow.SetActivate(active: true);
					}
					else
					{
						scrollRect.sizeDelta = new Vector2(scrollRect.rect.width, scrollContent.rect.height);
						scrollRect.GetComponent<ScrollRect>().vertical = false;
					}
					LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.parent as RectTransform);
				}
			});
		}
		if (PlayerAttriAndBagView.Instance != null && PlayerAttriAndBagView.Instance.isShowYuShe)
		{
			ShowYuSheBtn();
		}
		else if ((bool)FormManager.Instance.FindStack("MiJiBookView"))
		{
			ShowAddItemBtn();
		}
	}

	private bool IsEquip(ItemPrototype prototype)
	{
		if (prototype.type == 1)
		{
			ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)prototype.subType;
			if ((uint)(subType - 9) <= 2u)
			{
				return false;
			}
		}
		if (prototype.type == 6)
		{
			ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)prototype.subType;
			if ((uint)(subType - 2) <= 3u)
			{
				return false;
			}
		}
		return true;
	}

	public void HideButtons()
	{
		btn_Discard?.SetActivate(active: false);
		btn_Use?.SetActivate(active: false);
		btn_Equip?.SetActivate(active: false);
		btn_YuShe.SetActivate(active: false);
		btn_Add.SetActivate(active: false);
		btn_Mask?.SetActivate(active: false);
		btn_OutsideMask?.SetActivate(active: false);
	}

	private bool isShow(ItemPrototype prototype)
	{
		if (prototype == null)
		{
			return false;
		}
		if (prototype.type == 3 && (prototype.subType == 18 || prototype.subType == 19 || prototype.subType == 20))
		{
			return true;
		}
		if (prototype.miscvalue4 == "DAOJU" || prototype.miscvalue4 == "DANYAO" || prototype.miscvalue4 == "MIJUAN")
		{
			return true;
		}
		return false;
	}

	private IEnumerator WaitSetData()
	{
		yield return null;
		bool flag = effectGrid.GetComponent<VerticalLayoutGroup>().preferredHeight > citiaoLayout.GetComponent<ScrollRect>().viewport.GetComponent<RectTransform>().rect.height;
		citiaoLayout.GetComponent<ScrollRect>().vertical = flag;
		citiaoLayout.GetComponent<ScrollRect>().verticalScrollbar.SetActivate(flag);
	}

	private void SetShowOrHideBySourceDes(int index, bool active = true)
	{
		if (m_ItemTextSourceDes != null && index < m_ItemTextSourceDes.Count)
		{
			m_ItemTextSourceDes[index].transform.parent.SetActivate(active);
			if (active)
			{
				sourceBg = m_ItemTextSourceDes[index].transform.parent.GetComponent<Image>();
				LayoutRebuilder.ForceRebuildLayoutImmediate(sourceBg.GetComponent<RectTransform>());
				sourceBg.SetLayoutDirty();
			}
		}
	}

	private void RefreshSourceDes(Item item, bool active = true, bool hide = false)
	{
		if (hide)
		{
			entity = null;
			sourceTitle.SetActive(value: false);
			fromGO.SetActivate(active: false);
			sourceGO.SetActivate(active: false);
			imageSourceTitleBg.SetActivate(active: false);
			return;
		}
		sourceTitle.SetActive(value: true);
		imageSourceTitleBg.SetActivate(active: true);
		for (int i = 0; i < m_ItemTextSourceDes.Count; i++)
		{
			SetShowOrHideBySourceDes(i, active: false);
		}
		if (!active)
		{
			entity = null;
			fromGO.SetActivate(active: false);
			sourceGO.SetActivate(active: true);
			SetShowOrHideBySourceDes(0);
			m_ItemTextSourceDes[0].SetLocalText(LocalString.unknownsource);
			return;
		}
		if (fromGO == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("当前ItemDetailView没有设置参数对象");
			}
			return;
		}
		entity = item.GetItemFromDes();
		m_ItemTextSourceDes[0].alignment = TextAlignmentOptions.TopLeft;
		if (entity == null)
		{
			fromGO.SetActivate(active: false);
			entity = null;
		}
		else
		{
			fromGO.SetActivate(active: true);
			string text = $"{entity.GetNpcName()}({(int)entity.savePos.x},{(int)entity.savePos.z})";
			m_ItemTextFromDes.SetLocalText(text);
		}
		string sourceDes = item.Proto_NOS().GetSourceDes();
		if (Tools.IsStrAvailable(sourceDes))
		{
			string[] array = sourceDes.Split("|");
			for (int j = 0; j < array.Length; j++)
			{
				SetShowOrHideBySourceDes(j);
				m_ItemTextSourceDes[j].SetLocalText(array[j]);
				if (!AppGame.Instance.m_MobileTest)
				{
					m_ItemTextSourceDes[j].alignment = TextAlignmentOptions.Center;
				}
			}
			sourceGO.SetActivate(active: true);
		}
		else if (entity == null)
		{
			sourceGO.SetActivate(active: true);
			SetShowOrHideBySourceDes(0);
			m_ItemTextSourceDes[0].SetLocalText(LocalString.nosource);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_ItemTextSourceDes[0].alignment = TextAlignmentOptions.Center;
			}
		}
		else
		{
			sourceGO.SetActivate(active: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(sourceContent);
	}

	public void SetPosition(Vector2 localPos)
	{
		(base.transform as RectTransform).localPosition = localPos;
	}

	public void ShowItem(long itemid, int shopPrice = -1, int prequality = -1, int prelevel = -1, ShopStoreItemData shopStoreItemData = null)
	{
		if ((itemidOnShow == itemid && shopPrice <= -1) || itemid <= -1)
		{
			showingitem = null;
			base.gameObject.SetActive(value: false);
			btn_OutsideMask?.gameObject.SetActive(value: false);
			itemidOnShow = -1L;
			return;
		}
		itemidOnShow = itemid;
		if (btn_OutsideMask != null)
		{
			btn_OutsideMask.gameObject.SetActive(value: true);
			btn_OutsideMask.onClick.RemoveAllListeners();
			btn_OutsideMask.onClick.AddListener(delegate
			{
				base.gameObject.SetActive(value: false);
				btn_OutsideMask.gameObject.SetActive(value: false);
				itemidOnShow = -1L;
			});
		}
		btn_Mask.onClick.RemoveAllListeners();
		btn_Mask.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
			btn_OutsideMask?.gameObject.SetActive(value: false);
			itemidOnShow = -1L;
		});
		obj_Equip.SetActive(value: false);
		obj_Effect.SetActive(value: false);
		btn_Discard.gameObject.SetActive(value: false);
		btn_Equip.gameObject.SetActive(value: false);
		btn_Use.gameObject.SetActive(value: false);
		btn_YuShe.SetActivate(active: false);
		btn_Add.SetActivate(active: false);
		equipData.SetActivate(active: false);
		txt_TenacityValue.transform.parent.transform.gameObject.SetActive(value: false);
		txt_SharpValue.transform.parent.transform.gameObject.SetActive(value: false);
		txt_Request.gameObject.SetActive(value: false);
		txt_Durability.gameObject.SetActive(value: false);
		txt_Noeffect.gameObject.SetActive(value: false);
		txt_UsableAttri.SetActivate(active: false);
		txt_UsableDes.SetActivate(active: false);
		obj_Equped.SetActive(value: false);
		for (int num = 0; num < img_Compare.Length; num++)
		{
			txt_AttrName[num].transform.parent.SetActivate(active: true);
			img_Compare[num].SetActivate(active: false);
			txt_BaseAttriCompare[num].SetActivate(active: false);
			txt_BaseAttries[num].SetActivate(active: false);
		}
		bool num2 = ShopStoreSystem.IsFixedItem(itemid);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemidOnShow);
		ItemEquip itemEquip = null;
		if (itemPrototype.type == 1)
		{
			itemEquip = ItemEquip.GetEntry(itemidOnShow);
		}
		showingitem = new Item();
		showingitem.Create(itemPrototype);
		bool flag = itemEquip != null;
		int num3 = ((prequality <= -1) ? BaseProbability.GetMinimumValue(itemPrototype.quality) : prequality);
		int num4 = ((prelevel <= -1) ? BaseProbability.GetMinimumValue(itemPrototype.levelPro) : prelevel);
		txt_ItemName.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
		string arg = (num2 ? Tools.GetQualityDes(num3) : LocalString.random);
		txt_Quality.SetLocalText(LocalString.quality + $"{arg}");
		string text = (flag ? LocalString.equiplevel : LocalString.rarity);
		LocalExtention.SetLocalText(text: text + (num2 ? Tools.GetLevelDes(num4, flag) : LocalString.random), Text: txt_Level, o: Array.Empty<object>());
		txt_Amount.SetLocalText($"{WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemidOnShow)}");
		string nameAndPos = NpcPrototype.GetNameAndPos(showingitem.m_ChuShiRandomNpcId);
		LocalExtention.SetLocalText(text: " " + Stringlang.GetStr(itemPrototype.baseDescId).Replace("{X}", nameAndPos), Text: txt_Description, o: Array.Empty<object>());
		txt_PriceDes.SetLocalText(LocalString.price);
		int num5 = 0;
		num5 = ((shopPrice > -1) ? shopPrice : ((itemEquip != null) ? ShopStoreSystem.EquipShopItemPrice(itemPrototype.cost, itemid, 0, 0) : itemPrototype.cost));
		txt_Price.SetLocalText(num5.ToString());
		img_ItemBG.sprite = Tools.GetIconByQua(num3);
		img_BackGround.sprite = Tools.GetIconByQuaNew(num3);
		if (flag)
		{
			img_Type.sprite = showingitem.WeaponTypeIcon_NOS();
		}
		else
		{
			img_Type.sprite = showingitem.ItemTypeIcon_NOS();
		}
		img_Item.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		int num6 = 0;
		List<WordEntry> groupWords = WordEntryLooter.Instance.GetGroupWords(itemPrototype.wordentrygroup);
		obj_Effect.SetActive(groupWords.Count > 0);
		List<UIItemData> list = new List<UIItemData>();
		if (num2)
		{
			for (int num7 = 0; num7 < groupWords.Count; num7++)
			{
				long id = groupWords[num7].id;
				int min = groupWords[num7].min;
				list.Add(new WordEntryItem(id, min));
			}
		}
		else
		{
			txt_Noeffect.SetLocalText("???");
			txt_Noeffect.gameObject.SetActive(value: true);
		}
		effectGrid.DataProvider = list;
		citiaoLayout.SetActivate(list.Count > 0);
		ShowOrHideCitiao(list.Count > 0);
		switch ((ItemPrototype._CLASS)itemPrototype.type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
		{
			txt_AttriTitle.SetLocalText(LocalString.equipproper);
			txt_Durability.gameObject.SetActive(value: true);
			txt_Durability.SetLocalText(LocalString.duration + Tools.GetTSDByQuaAndLvl(2, itemidOnShow));
			if (Tools.IsStrAvailable(itemPrototype.miscvalue1))
			{
				txt_Request.gameObject.SetActive(value: true);
				int[] itemMiscvalue2Int3 = Tools.GetItemMiscvalue2Int2(itemPrototype.miscvalue1);
				txt_Request.SetLocalText(LocalStringArray.m_AttrName[itemMiscvalue2Int3[0]] + LocalString.yaoqiu + itemMiscvalue2Int3[1]);
			}
			if (!txt_Request.gameObject.activeSelf)
			{
				txt_Request.SetActivate(active: true);
				txt_Request.SetLocalText(txt_Durability.text);
				txt_Durability.SetLocalText(string.Empty);
			}
			obj_Equip.SetActive(value: true);
			List<FormulaBaseAttri> list2 = new List<FormulaBaseAttri>();
			if (ShopStoreSystem.IsFixedItem(itemid))
			{
				list2 = FormulaBaseAttri.GetInfoListByGroupId((int)itemPrototype.attributeId);
			}
			else
			{
				txt_Noeffect.gameObject.SetActive(value: true);
				list2 = FormulaBaseAttri.GetConfigsByLevelAndQuality((int)itemPrototype.attributeId, num4, num3);
			}
			for (int num9 = 0; num9 < list2.Count; num9++)
			{
				txt_AttrName[num6].SetActivate(active: true);
				FormulaBaseAttri formulaBaseAttri = list2[num9];
				string text2 = LocalStringArray.m_AttrName[formulaBaseAttri.attriType];
				txt_AttrName[num6].SetLocalText(text2 + "  ");
				txt_AttrName[num6++].SetLocalText(txt_AttrName[num6].text + ((formulaBaseAttri.minRandom < formulaBaseAttri.maxRandom) ? $"{formulaBaseAttri.minRandom}~{formulaBaseAttri.maxRandom}" : formulaBaseAttri.minRandom.ToString()));
			}
			equipData.SetActivate(active: true);
			txt_TenacityValue.transform.parent.transform.gameObject.SetActive(value: true);
			txt_SharpValue.transform.parent.transform.gameObject.SetActive(value: true);
			int tSDByQuaAndLvl = Tools.GetTSDByQuaAndLvl(0, itemidOnShow, num3, num4);
			int tSDByQuaAndLvl2 = Tools.GetTSDByQuaAndLvl(1, itemidOnShow, num3, num4);
			txt_TenacityValue.SetLocalText($"{tSDByQuaAndLvl}/{tSDByQuaAndLvl}");
			txt_SharpValue.SetLocalText($"{tSDByQuaAndLvl2}");
			img_TenacityFill.fillAmount = (float)tSDByQuaAndLvl / (float)tSDByQuaAndLvl;
			img_SharpFill.fillAmount = (float)tSDByQuaAndLvl2 / (float)tSDByQuaAndLvl2;
			break;
		}
		case ItemPrototype._CLASS.C_USEABLE:
			switch ((ItemPrototype._SUB_CLASS)itemPrototype.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
			case ItemPrototype._SUB_CLASS.SC_BELT:
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
			case ItemPrototype._SUB_CLASS.SC_MA:
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
				if (Tools.IsStrAvailable(itemPrototype.miscvalue1))
				{
					txt_Request.gameObject.SetActive(value: true);
					int[] itemMiscvalue2Int = Tools.GetItemMiscvalue2Int2(itemPrototype.miscvalue1);
					txt_Request.SetLocalText(LocalStringArray.m_AttrName[itemMiscvalue2Int[0]] + LocalString.yaoqiu + itemMiscvalue2Int[1]);
				}
				if (Tools.IsStrAvailable(itemPrototype.miscvalue2))
				{
					obj_Equip.SetActive(value: true);
					txt_AttriTitle.SetLocalText(LocalString.itemproper);
					int[][] itemMiscvalue2Int2 = Tools.GetItemMiscvalue2Int3(itemPrototype.miscvalue2);
					for (int num8 = 0; num8 < itemMiscvalue2Int2.Length; num8++)
					{
						txt_AttrName[num8].gameObject.SetActive(value: true);
						text = ((itemMiscvalue2Int2[num8][2] == 0) ? LocalStringArray.m_AttrName[itemMiscvalue2Int2[num8][0]] : (LocalStringArray.m_AttrName[itemMiscvalue2Int2[num8][0]] + LocalString.percentage));
						txt_AttrName[num8].SetLocalText($"{text}: +{itemMiscvalue2Int2[num8][1]}");
						num6++;
					}
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				txt_Request.gameObject.SetActive(value: true);
				txt_Request.SetLocalText(LocalString.duration + Tools.GetFishRodDurability(num4));
				break;
			}
			break;
		}
		for (int num10 = num6; num10 < txt_BaseAttries.Length; num10++)
		{
			txt_AttrName[num10].transform.parent.SetActivate(active: false);
		}
		base.gameObject.SetActive(value: true);
		StartCoroutine(WaitSetData());
		if (!(scrollContent != null))
		{
			return;
		}
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent);
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.parent as RectTransform);
			img_Arrow.SetActivate(active: false);
			if (scrollContent.rect.height > m_MobileScrollLimit)
			{
				scrollRect.sizeDelta = new Vector2(scrollRect.rect.width, m_MobileScrollLimit);
				bool vertical = scrollRect.rect.height < scrollContent.rect.height;
				scrollRect.GetComponent<ScrollRect>().vertical = vertical;
				img_Arrow.SetActivate(active: true);
			}
			else
			{
				scrollRect.sizeDelta = new Vector2(scrollRect.rect.width, scrollContent.rect.height);
				scrollRect.GetComponent<ScrollRect>().vertical = false;
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.parent as RectTransform);
		});
	}

	private void ShowOrHideCitiao(bool isShow = true)
	{
		txt_Noeffect.SetActivate(active: false);
		citiaoTitle.SetActivate(isShow);
		citiaoTitleBg.SetActivate(isShow);
		citiaoLayout.SetActivate(isShow);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ITEM_DETAIL_VIEW;
	}

	private int[] getCompareAttr(Item item)
	{
		int[] array = new int[item.m_BaseAttri.Count];
		int num = 0;
		foreach (KeyValuePair<int, int> item2 in item.m_BaseAttri)
		{
			array[num++] = Tools.IntensifyValue(item2.Value, item.m_Intensify);
		}
		return array;
	}
}
