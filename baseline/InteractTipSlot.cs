using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractTipSlot : UIItemSlot
{
	private TextMeshProUGUI txt_Content;

	private TextMeshProUGUI txt_Tip;

	private Image img_Tip;

	private GameObject go_KeyBG;

	private Button btn_This;

	private RectTransform rectText;

	public Image bg;

	public Image spot;

	public List<Sprite> bgSprites;

	public List<Sprite> spotSprites;

	private MainView m_MainView;

	private string m_KeyboardStr = string.Empty;

	public InteractTipData data { get; set; }

	protected override void Awake()
	{
		base.Awake();
		txt_Content = base.transform.FindChildCustom("Text").GetComponent<TextMeshProUGUI>();
		rectText = txt_Content.GetComponent<RectTransform>();
		btn_This = base.transform.GetChildComponentRecursively<Button>("Button");
		img_Tip = base.transform.GetChildComponentRecursively<Image>("shoubing");
		txt_Tip = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("KeyText");
		go_KeyBG = base.transform.FindChildGameObjectRecursively("KeyTextBG");
		btn_This.onClick.RemoveAllListeners();
		btn_This.onClick.AddListener(delegate
		{
			base.OnClickItem();
			MPEventArgs args = new MPEventArgs(MPETypes.InteractWithTarget)
			{
				Params = { (object)data }
			};
			PlayerController.Instance.onPlayerInteract(args);
		});
		if (AppGame.Instance.m_MobileTest)
		{
			PointerInOutComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				PointerInOut(isIn: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				PointerInOut(isIn: false);
			};
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected override void Update()
	{
		base.Update();
		SetKeyOrRein();
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public KeyData GetKeyCodeData(int keyType, int keyValue)
	{
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType && keyData.Config.keyvalue == keyValue)
			{
				return keyData;
			}
		}
		return null;
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			SetKeyOrRein();
		}
		return true;
	}

	private void SetKeyOrRein()
	{
		if (m_MainView.currentInteractSelectIndex == nIndex)
		{
			go_KeyBG.SetActivate(active: true);
			if (AppGame.Instance.m_MobileTest)
			{
				txt_Tip.SetActivate(active: false);
				img_Tip.SetActivate(active: false);
			}
			else if (WorldManager.Instance.IsShouBing())
			{
				txt_Tip.SetActivate(active: false);
				img_Tip.SetActivate(active: true);
			}
			else
			{
				txt_Tip.SetActivate(active: true);
				txt_Tip.SetLocalText(m_KeyboardStr);
				img_Tip.SetActivate(active: false);
			}
		}
		else
		{
			go_KeyBG.SetActivate(active: false);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (m_MainView == null)
		{
			m_MainView = MainView.instance;
		}
		data = GetItemData<InteractTipData>();
		KeyData keyCodeData = GetKeyCodeData(3, 19);
		m_KeyboardStr = ((keyCodeData == null) ? string.Empty : keyCodeData.GetDes());
		if (m_MainView != null)
		{
			go_KeyBG.SetActivate(m_MainView.currentInteractSelectIndex == nIndex);
			txt_Tip.SetLocalText((nIndex == m_MainView.currentInteractSelectIndex) ? m_KeyboardStr : string.Empty);
		}
		else
		{
			go_KeyBG.SetActivate(nIndex == 0);
			txt_Tip.SetLocalText((nIndex == 0) ? m_KeyboardStr : string.Empty);
		}
		if (data != null && data.horseController != null)
		{
			if (PlayerController.Instance.IsQiMa())
			{
				txt_Content.SetLocalText(LocalString.getoff);
			}
			else
			{
				txt_Content.SetLocalText(LocalString.geton);
			}
		}
		else if (data != null && !data.isLoot && WorldManager.Instance.GetEntity(data.guid) != null)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(data.guid) as NpcEntity;
			if (npcEntity.IsDead())
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			base.gameObject.SetActive(value: true);
			NpcPrototype npcPrototype = npcEntity.m_NpcPrototype;
			string text = string.Empty;
			switch (npcPrototype.NpcSubType)
			{
			case NpcPrototype.NPC_SUB_TYPE.NST_NPC:
			case NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_MENPAI:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_WANJIA:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW:
			case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI:
			case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG:
			case NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT:
				text = ((npcEntity.m_EntrustManager == null || !npcEntity.m_EntrustManager.m_DirectChatWeituo) ? npcEntity.GetNpcName() : LocalString.weituo2);
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
				if (npcEntity.m_NpcPrototype.miscValue > 0)
				{
					switch ((LivingType)npcEntity.m_NpcPrototype.miscValue)
					{
					case LivingType.L_ELIXIR:
						text = LocalString.attriName_liandao;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					case LivingType.L_SMELT:
						text = LocalString.duanzao;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					case LivingType.L_DAB:
						text = LocalString.attriName_qiaoshou;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					case LivingType.L_SEW:
						text = LocalString.attriName_fengren;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					case LivingType.L_WINE:
						text = LocalString.attriName_niangjiu;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					case LivingType.L_COOK:
						text = LocalString.attriName_cook;
						if (!string.IsNullOrEmpty(npcEntity.GetNpcName()))
						{
							text = npcEntity.GetNpcName();
						}
						break;
					}
				}
				else
				{
					text = LocalString.interact;
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT:
				text = LocalString.fish;
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
				text = LocalString.collect;
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
				if (!(npcEntity is TreasureEntity { m_nOpenedTimes: <=0 } treasureEntity))
				{
					return;
				}
				text = LocalString.open;
				if (treasureEntity.m_NpcPrototype != null && treasureEntity.m_NpcPrototype.nameId != 0L)
				{
					text = treasureEntity.GetNpcName();
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG:
				text = LocalString.xuanshuangbang;
				if (npcPrototype.nameId > 0)
				{
					text = Stringlang.GetStr(npcPrototype.nameId);
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH:
			case NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat:
				text = ((npcPrototype.nameId <= 0) ? "" : Stringlang.GetStr(npcPrototype.nameId));
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_DaZuo:
				text = LocalString.xiuxing;
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_Jail:
				text = LocalString.interact;
				break;
			}
			if (!Tools.IsStrAvailable(text))
			{
				text = LocalString.interact;
			}
			txt_Content.SetLocalText(text);
		}
		else if (data != null && data.isLoot && data.guid >= 0 && data.guid < WorldManager.Instance.m_LootItemDir.Count)
		{
			txt_Content.SetLocalText(LocalString.pickup);
		}
		else if (data != null && data.isHoldQiZi)
		{
			txt_Content.SetLocalText(LocalString.takeoff);
		}
		PointerInOut(isIn: false);
	}

	private void PointerInOut(bool isIn)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			bg.sprite = bgSprites[isIn ? 1 : 0];
			spot.sprite = spotSprites[isIn ? 1 : 0];
			ColorUtility.TryParseHtmlString(isIn ? "#141313" : "#f0f0f0", out var color);
			txt_Content.color = color;
		}
	}
}
