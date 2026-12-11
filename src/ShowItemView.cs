using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowItemView : Form
{
	private static ShowItemView instance;

	public static Dictionary<long, ShowItemTrigger> showItemTrigger = new Dictionary<long, ShowItemTrigger>();

	public Dictionary<long, ShowItemTrigger> m_ShowItemTrigger = showItemTrigger;

	public Dictionary<int, List<ShowItemTrigger>> m_GroupTrigger;

	public Dictionary<long, List<ShowItemTrigger>> m_NpcTrigger;

	private long npcid;

	[SerializeField]
	private Transform m_selectRoot;

	[SerializeField]
	private Transform m_showItemRoot;

	[SerializeField]
	private Image m_Bg;

	public InteractSlot[] m_selectItems;

	public GameObject m_prefab;

	public UIItemGrid m_itemGrid;

	public UIItemGrid m_itemContentGrid;

	[SerializeField]
	private Button m_returnButton;

	[SerializeField]
	private Button m_showButton;

	[SerializeField]
	private TextMeshProUGUI txt_BtnDes;

	public NpcInteract.INTERACT_TYPE m_ShowItemType;

	public Item m_item;

	public bool isOpen;

	private int chessVigor = 10;

	private int qiaoqvVigor = 10;

	private float baseQiaoQv = 0.5f;

	private float length = 200f;

	private List<ShowItem> chushiItems = new List<ShowItem>();

	private List<ShowItem> qiaoqvItems = new List<ShowItem>();

	public static ShowItemView Instance => instance;

	private new void OnEnable()
	{
		isOpen = true;
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Show);
	}

	private new void OnDisable()
	{
		isOpen = false;
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Show);
	}

	private new void Awake()
	{
		instance = this;
		m_showItemRoot.SetActivate(active: false);
		if (m_itemContentGrid != null)
		{
			m_itemContentGrid.GetOrAddComponent<ScrollViewDebug>();
		}
	}

	public new void Start()
	{
		m_returnButton.onClick.AddListener(OnClickReturn);
		m_showButton.onClick.AddListener(OnShow);
		m_prefab.SetActivate(active: false);
		m_GroupTrigger = new Dictionary<int, List<ShowItemTrigger>>();
		foreach (KeyValuePair<long, ShowItemTrigger> item in m_ShowItemTrigger)
		{
			if (m_GroupTrigger.ContainsKey(item.Value.group))
			{
				m_GroupTrigger[item.Value.group].Add(item.Value);
				continue;
			}
			m_GroupTrigger[item.Value.group] = new List<ShowItemTrigger> { item.Value };
		}
		m_NpcTrigger = new Dictionary<long, List<ShowItemTrigger>>();
		foreach (KeyValuePair<long, ShowItemTrigger> item2 in m_ShowItemTrigger)
		{
			if (m_NpcTrigger.ContainsKey(item2.Value.npcId))
			{
				m_NpcTrigger[item2.Value.npcId].Add(item2.Value);
				continue;
			}
			m_NpcTrigger[item2.Value.npcId] = new List<ShowItemTrigger> { item2.Value };
		}
	}

	public override bool ProcessEscKey()
	{
		OnCloseView();
		return true;
	}

	protected override void Update()
	{
		if (Input.GetKeyDown(KeyCode.F) && m_selectRoot.gameObject.activeInHierarchy)
		{
			OnCloseView();
		}
	}

	private IEnumerator SetNpcState(bool chat)
	{
		NpcController npcController = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController;
		if (chat)
		{
			npcController.EnterChat();
			PlayerController.Instance.m_bBanMoveByScript = true;
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_CanCastSpell = false;
		}
		else
		{
			npcController.LeaveChat();
			PlayerController.Instance.m_bBanMoveByScript = false;
			PlayerController.Instance.m_CanCastSpell = true;
		}
		yield break;
	}

	public void OnInit()
	{
	}

	public void OnOpenView(long id)
	{
		this.SetActivate(active: true);
		OnInit();
		npcid = id;
		AppGame.Instance.StartCoroutine(SetNpcState(chat: true));
		OpenSelectRoot();
	}

	private void OpenSelectRoot()
	{
		RoleInteract.Instance.ActivateInteracts(active: true, dontclose: true);
		m_selectRoot.SetActivate(active: true);
		m_showItemRoot.SetActivate(active: false);
	}

	public void OpenShowItemRoot()
	{
		m_selectRoot.SetActivate(active: false);
		m_showItemRoot.SetActivate(active: true);
		OnRefrehshShowItemView();
	}

	public void OpenWineView()
	{
		(MainUILayer.Instance.FindOrElsePushForm("WineGameView") as WineGameView).OnInit(npcid);
	}

	private void OpenChess(GameModel.GameDifficulty Difficulty)
	{
		ChessView chessView = MainUILayer.Instance.FindOrElsePushForm("ChessView") as ChessView;
		if (chessView != null && ChessView.m_game != null)
		{
			ChessView.m_game.m_gameDifficulty = Difficulty;
			chessView.StartChess(npcid);
		}
	}

	private void OnClearList()
	{
		chushiItems.Clear();
		qiaoqvItems.Clear();
	}

	private void OnRefrehshShowItemView()
	{
		m_item = null;
		OnClearList();
		switch (m_ShowItemType)
		{
		case NpcInteract.INTERACT_TYPE.IT_CHUSHI:
			txt_BtnDes.SetLocalText(LocalString.title_chushi);
			OnChuShiRefresh();
			break;
		case NpcInteract.INTERACT_TYPE.IT_QIAOQV:
			txt_BtnDes.SetLocalText(LocalString.qiaoqu);
			OnQiaoQvRefresh();
			break;
		}
	}

	private void OnQiaoQvRefresh()
	{
		OnClearList();
		m_showItemRoot.SetActivate(active: true);
		List<UIItemData> allItems = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_itemStorage.GetAllItems(IncEqu: false);
		m_itemContentGrid.DataProvider = allItems;
	}

	private void OnChuShiRefresh()
	{
		OnClearList();
		m_showItemRoot.SetActivate(active: true);
		List<UIItemData> itemByType = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemByType(2, 6);
		if (itemByType.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nochushi);
			m_itemContentGrid.DataProvider = itemByType;
		}
		else
		{
			List<UIItemData> npcTrigger = GetNpcTrigger(itemByType);
			npcTrigger.AddRange(itemByType);
			m_itemContentGrid.DataProvider = npcTrigger;
		}
	}

	private List<UIItemData> GetNpcTrigger(List<UIItemData> datas)
	{
		List<UIItemData> list = new List<UIItemData>();
		m_NpcTrigger.TryGetValue(npcid, out var value);
		if (value == null)
		{
			value = new List<ShowItemTrigger>();
		}
		List<int> list2 = new List<int>();
		for (int i = 0; i < value.Count; i++)
		{
			list2.Add(value[i].group);
		}
		for (int num = datas.Count - 1; num >= 0; num--)
		{
			Item item = datas[num] as Item;
			if (list2.Contains(int.Parse(item.Proto_NOS().miscvalue2)))
			{
				datas.Remove(datas[num]);
				list.Add(item);
			}
			else if (item.m_ChuShiRandomNpcId > 0 && WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity && npcEntity.protoGuid == item.m_ChuShiRandomNpcId)
			{
				datas.Remove(datas[num]);
				list.Add(item);
			}
		}
		return list;
	}

	public void OnSelectItem(NpcInteract.INTERACT_TYPE type)
	{
		m_ShowItemType = type;
		switch (m_ShowItemType)
		{
		case NpcInteract.INTERACT_TYPE.IT_CHUSHI:
			OpenShowItemRoot();
			break;
		case NpcInteract.INTERACT_TYPE.IT_CHESS:
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(5900L))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.xianqishou);
				break;
			}
			int attriResult = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
			if (!Tools.IsPlayerVigorEng(chessVigor) || attriResult < chessVigor)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nojingli4, chessVigor));
				break;
			}
			Singleton<LivingSystem>.Instance.ModifyVigor(-chessVigor, npcid);
			OpenChess(GetChessState());
			OnCloseView();
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_QIAOQV:
			OpenShowItemRoot();
			break;
		case NpcInteract.INTERACT_TYPE.IT_DUIYIN:
			if (!WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(6200L))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.xianjiuke);
				break;
			}
			OpenWineView();
			OnCloseView();
			break;
		}
	}

	private GameModel.GameDifficulty GetChessState()
	{
		GameModel.GameDifficulty gameDifficulty = GameModel.GameDifficulty.Normal;
		int attriResult = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_AttriManager.GetAttriResult(AttriType.QiYi);
		int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QiYi);
		if (attriResult2 - attriResult >= 50)
		{
			return GameModel.GameDifficulty.Normal;
		}
		if (attriResult - attriResult2 >= 50)
		{
			return GameModel.GameDifficulty.Difficulty;
		}
		return GameModel.GameDifficulty.Middel;
	}

	private void OnShow()
	{
		if (m_item == null)
		{
			return;
		}
		switch (m_ShowItemType)
		{
		case NpcInteract.INTERACT_TYPE.IT_CHUSHI:
			AppGame.Instance.StartCoroutine(OnClickChuShiShow());
			break;
		case NpcInteract.INTERACT_TYPE.IT_QIAOQV:
			if (!Tools.IsPlayerVigorEng(qiaoqvVigor))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nojingli2, qiaoqvVigor));
				break;
			}
			Singleton<LivingSystem>.Instance.ModifyVigor(-qiaoqvVigor, npcid);
			RelationShipManager.Instance.ModifyHaoganValue(PlayerController.Instance.guid, npcid, -5);
			AppGame.Instance.StartCoroutine(OnClickQiaoQvShow());
			break;
		}
	}

	public static void DoInteactAddOrRemoveItems(ShowItemTrigger data, ShowItemView showItemView = null)
	{
		if (data != null)
		{
			AddItems(data);
			RemoveItems(data, showItemView);
		}
	}

	private static void RemoveItems(ShowItemTrigger data, ShowItemView showItemView = null)
	{
		if (showItemView != null && showItemView.m_ShowItemType == NpcInteract.INTERACT_TYPE.IT_CHUSHI && showItemView.m_item != null && showItemView.m_item.m_ChuShiRandomNpcId > 0 && showItemView.m_item.m_ChuShiRandomNpcId == showItemView.npcid)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(showItemView.m_item, 1);
		}
		else
		{
			if (string.IsNullOrEmpty(data.removeItems))
			{
				return;
			}
			string[] array = data.removeItems.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				List<int> list = (from e in array[i].Split("|")
					select int.Parse(e)).ToList();
				if (list.Count < 3)
				{
					continue;
				}
				int num = list[0];
				int num2 = list[1];
				int amount = list[2];
				if (num2 != 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(num2, amount);
				}
				else if (num != 0)
				{
					List<Loot_items> lootItemListByGroupId = LootMgr.Instance.GetLootItemListByGroupId(num);
					if (lootItemListByGroupId.Count > 0)
					{
						Loot_items loot_items = lootItemListByGroupId[UnityEngine.Random.Range(0, lootItemListByGroupId.Count)];
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(loot_items.lootItemid, amount);
					}
				}
			}
		}
	}

	private static void AddItems(ShowItemTrigger data)
	{
		if (string.IsNullOrEmpty(data.addItems))
		{
			return;
		}
		List<int> list = (from e in data.addItems.Split("|")
			select int.Parse(e)).ToList();
		if (list.Count < 3)
		{
			return;
		}
		int num = list[0];
		int num2 = list[1];
		int num3 = list[2];
		if (num2 != 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num2, num3);
		}
		else if (num != 0)
		{
			for (int num4 = 0; num4 < num3; num4++)
			{
				LootMgr.Instance.LootItemsByGroupId(num);
			}
		}
	}

	public int GetRatio(Item item)
	{
		int stuntLevel = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntLevel(AttriType.MoFaXue);
		int level = item.m_Level;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		float num = (float)(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue) - npcEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue)) / 8000f;
		float num2 = 0f;
		num2 = ((!(num < 0f)) ? Mathf.Pow(num, 1f / 3f) : (0f - Mathf.Pow(0f - num, 1f / 3f)));
		float num3 = Mathf.Clamp(Mathf.Clamp(baseQiaoQv + num2, 0f, 1f) * (1f - (float)(level - stuntLevel) * 0.325f), 0f, 1f) * 100f;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		return (int)num3;
	}

	private bool CheckQiaoQvResult()
	{
		int ratio = GetRatio(m_item);
		if (ratio <= 0)
		{
			return false;
		}
		int[] array = new int[1];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UnityEngine.Random.Range(0, 101);
			if (array[i] <= ratio)
			{
				num++;
			}
		}
		return num >= 1;
	}

	private IEnumerator OnClickQiaoQvShow()
	{
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("zhanshi", "idle", 0.5f);
		m_showItemRoot.SetActivate(active: false);
		yield return new WaitForSeconds(2f);
		if (CheckQiaoQvResult())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.getsuccess, m_item.Name_NOS));
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_item.m_pProtoId, 1);
			if (item != null)
			{
				item.CreateData(m_item);
				item.SetOverlap(1);
			}
			(WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_itemStorage.RemoveItem(m_item.m_pProtoId, 1);
			Singleton<BuYeJingManager>.Instance.OnJingYuZhuStolen(npcid);
			Singleton<BuYeJingManager>.Instance.OnAuctionQuestItemStolen(npcid, m_item.m_pProtoId);
			int num = LivingAssemblyskillGrouthDefine.GetByAttriType(AttriType.MoFaXue)?.skillPoint ?? 1;
			num += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.GetShuXingTiSheng, num);
			Tools.CalculateArtistryValue(ref num);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.MoFaXue, num);
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.getnothing);
		}
		OnRefrehshShowItemView();
	}

	private IEnumerator OnClickChuShiShow()
	{
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("pingzhuangqing", "idle", 0.5f);
		m_showItemRoot.SetActivate(active: false);
		yield return new WaitForSeconds(2f);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		int key = int.Parse(m_item.Proto_NOS().miscvalue2);
		m_GroupTrigger.TryGetValue(key, out var value);
		if (m_item != null && m_item.m_ChuShiRandomNpcId > 0 && npcEntity != null)
		{
			if (m_item.m_ChuShiRandomNpcId == npcEntity.protoGuid)
			{
				ShowItemTrigger data = value[UnityEngine.Random.Range(0, value.Count)];
				OnTrigger(data);
				OnCloseView();
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nointerest, npcEntity.GetNpcName()));
				m_showItemRoot.SetActivate(active: true);
			}
			yield break;
		}
		if (value == null)
		{
			OnCloseView();
			yield break;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < value.Count; i++)
		{
			ShowItemTrigger showItemTrigger = value[i];
			if (!AnswerViewNew.ChekECT_IsCurNpcTalkID(new AnswerCondition
			{
				conditionValue1 = (int)((showItemTrigger.npcId > 0) ? showItemTrigger.npcId : m_item.m_ChuShiRandomNpcId)
			}))
			{
				num2++;
				continue;
			}
			if (WorldManager.Instance.m_PlayerEntity.m_ShowItemTrigger.ContainsKey(showItemTrigger.index))
			{
				num3++;
				continue;
			}
			if (showItemTrigger.condition2 != null && AnswerViewNew.IsMatchAnswerExtraConditions(showItemTrigger.condition2))
			{
				num4++;
				continue;
			}
			if (string.IsNullOrEmpty(showItemTrigger.condition))
			{
				OnTrigger(showItemTrigger);
				OnCloseView();
				yield break;
			}
			if (AnswerViewNew.IsMatchAnswerExtraConditions(showItemTrigger.condition, showItemTrigger.ModId))
			{
				OnTrigger(showItemTrigger);
				OnCloseView();
				yield break;
			}
		}
		if (num != 0)
		{
			yield break;
		}
		m_showItemRoot.SetActivate(active: true);
		if (value.Count - num2 > 0)
		{
			if (num3 + num4 < value.Count - num2)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.cantchushi, npcEntity.GetNpcName()));
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nointerest2, npcEntity.GetNpcName()));
			}
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.nointerest, npcEntity.GetNpcName()));
		}
	}

	private void OnTrigger(ShowItemTrigger data)
	{
		switch (data.type)
		{
		case ShowItemTriggetType.Talk:
		{
			DoInteactAddOrRemoveItems(data, this);
			Dialoguelist infoById2 = Dialoguelist.GetInfoById(data.triggerId);
			NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj2.ShowNpcTalk(infoById2);
			obj2.OnDialogClose = delegate
			{
				RoleInteract.Instance.DisableInteract(mbPlaySound: false);
			};
			break;
		}
		case ShowItemTriggetType.Scrit:
			DoInteactAddOrRemoveItems(data);
			RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
			AutomatScriptManager.Instance.ExeScript((uint)data.triggerId, null, AutomatScript.ScriptType.ST_NONE);
			break;
		case ShowItemTriggetType.Wine:
			if (data.talkId != 0L)
			{
				Dialoguelist infoById3 = Dialoguelist.GetInfoById(data.talkId);
				NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
				obj3.ShowNpcTalk(infoById3);
				obj3.OnDialogClose = delegate
				{
					OnWineTrigger(data);
				};
			}
			else
			{
				OnWineTrigger(data);
			}
			break;
		case ShowItemTriggetType.JueDou:
			if (data.talkId != 0L)
			{
				Dialoguelist infoById5 = Dialoguelist.GetInfoById(data.talkId);
				NpcChatView obj5 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
				obj5.ShowNpcTalk(infoById5);
				obj5.OnDialogClose = delegate
				{
					OnJueDouTrigger(data);
				};
			}
			else
			{
				OnJueDouTrigger(data);
			}
			break;
		case ShowItemTriggetType.QieCuo:
			if (data.talkId != 0L)
			{
				Dialoguelist infoById6 = Dialoguelist.GetInfoById(data.talkId);
				NpcChatView obj6 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
				obj6.ShowNpcTalk(infoById6);
				obj6.OnDialogClose = delegate
				{
					OnQieCuoTrigger(data);
				};
			}
			else
			{
				OnQieCuoTrigger(data);
			}
			break;
		case ShowItemTriggetType.QingJiao:
			if (data.talkId != 0L)
			{
				Dialoguelist infoById4 = Dialoguelist.GetInfoById(data.talkId);
				NpcChatView obj4 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
				obj4.ShowNpcTalk(infoById4);
				obj4.OnDialogClose = delegate
				{
					OnQingJiaoTrigger(data);
				};
			}
			else
			{
				OnQingJiaoTrigger(data);
			}
			break;
		case ShowItemTriggetType.Chess:
			if (data.talkId != 0L)
			{
				Dialoguelist infoById = Dialoguelist.GetInfoById(data.talkId);
				NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
				obj.ShowNpcTalk(infoById);
				obj.OnDialogClose = delegate
				{
					OnChessTrigger(data);
				};
			}
			else
			{
				OnChessTrigger(data);
			}
			break;
		case ShowItemTriggetType.ShowRandomTalk:
			OnShowRandomTalkTrigger(data);
			break;
		}
		WorldManager.Instance.m_PlayerEntity.m_ShowItemTrigger.TryAdd(data.index, 1);
	}

	private void OnShowRandomTalkTrigger(ShowItemTrigger data)
	{
		if (!(WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity))
		{
			return;
		}
		NpcController npcController = npcEntity.m_Controller as NpcController;
		if (npcController == null)
		{
			return;
		}
		int[] randomTalkByNpcPopid = RandomTalk.GetRandomTalkByNpcPopid(data.triggerId);
		if (randomTalkByNpcPopid == null)
		{
			return;
		}
		List<Dialoguelist> list = new List<Dialoguelist>();
		for (int i = 0; i < randomTalkByNpcPopid.Length; i++)
		{
			Dialoguelist dialoguelist = new Dialoguelist();
			dialoguelist.id = Dialoguelist.virtualDialogueId++;
			list.Add(dialoguelist);
		}
		NpcPrototype infoById = NpcPrototype.GetInfoById(npcid);
		for (int j = 0; j < list.Count; j++)
		{
			if (randomTalkByNpcPopid[j] <= 0 || infoById != null)
			{
				Dialoguelist dialoguelist2 = list[j];
				dialoguelist2.chattype = 0;
				dialoguelist2.nameid = ((randomTalkByNpcPopid[j] < 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : infoById.nameId);
				if (!WorldManager.Instance.IsPlayer(dialoguelist2.nameid) && npcEntity.IsRandomNpc())
				{
					dialoguelist2.nameid = -1L;
					dialoguelist2.npcId = npcEntity.guid;
				}
				dialoguelist2.chatsubtype = ((randomTalkByNpcPopid[j] >= 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
				dialoguelist2.chatlangid = Mathf.Abs(randomTalkByNpcPopid[j]);
				dialoguelist2.nextid = ((j < randomTalkByNpcPopid.Length - 1) ? list[j + 1].id : 0);
				NpcPrototypeBase npcPrototypeBase = npcEntity.m_NpcPrototypeBase;
				dialoguelist2.moduleId = ((randomTalkByNpcPopid[j] > 0 && npcPrototypeBase != null) ? npcPrototypeBase.modelid : 0);
			}
		}
		if (list.Count > 0)
		{
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj.SetDialogueState();
			npcController.EnterChat();
			obj.OnDialogClose = (Action)Delegate.Remove(obj.OnDialogClose, new Action(npcController.LeaveChat));
			obj.OnDialogClose = (Action)Delegate.Combine(obj.OnDialogClose, new Action(npcController.LeaveChat));
			obj.OnDialogClose = (Action)Delegate.Combine(obj.OnDialogClose, (Action)delegate
			{
				RoleInteract.Instance.DisableInteract(mbPlaySound: false);
				DoInteactAddOrRemoveItems(data, this);
				AppGame.Instance.StartCoroutine(TriggerEntrustEvent(data));
			});
			obj.ShowRandomDialogue(list, npcid);
		}
	}

	private static void OnQingJiaoTrigger(ShowItemTrigger data)
	{
		RoleInteract.Instance.DisableInteract(mbPlaySound: false);
		DoInteactAddOrRemoveItems(data);
		MiJiPage.CreateVirtualMiJiPage(data.otherId);
	}

	private void OnChessTrigger(ShowItemTrigger data)
	{
		RoleInteract.Instance.DisableInteract(mbPlaySound: false);
		DoInteactAddOrRemoveItems(data);
		ChessView chessView = MainUILayer.Instance.FindOrElsePushForm("ChessView") as ChessView;
		if (chessView != null && ChessView.m_game != null)
		{
			ChessView.m_game.m_gameDifficulty = GameModel.GameDifficulty.Difficulty;
			chessView.StartChessByShow(npcid, delegate
			{
				AddItems(data);
			});
		}
	}

	private void OnQieCuoTrigger(ShowItemTrigger data)
	{
		RoleInteract.Instance.DisableInteract(mbPlaySound: false);
		RemoveItems(data);
		WorldManager.Instance.GetEntity(npcid);
		PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController);
		WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
		{
			AddItems(data);
		};
	}

	private void OnJueDouTrigger(ShowItemTrigger data)
	{
		RoleInteract.Instance.DisableInteract(mbPlaySound: false);
		RemoveItems(data);
		(WorldManager.Instance.GetEntity(npcid) as NpcEntity).SetCanBeKill();
	}

	private void OnWineTrigger(ShowItemTrigger data)
	{
		RoleInteract.Instance.DisableInteract(mbPlaySound: false);
		Item item = new Item();
		if (!string.IsNullOrEmpty(data.addItems))
		{
			List<int> list = (from e in data.addItems.Split("|")
				select int.Parse(e)).ToList();
			if (list.Count >= 3)
			{
				int lootGroupId = list[0];
				int num = list[1];
				_ = list[2];
				if (num != 0)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
					item.Create(itemPrototype);
				}
				else
				{
					ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(LootMgr.Instance.GetOneItemByGroupId(lootGroupId).lootItemid);
					item.Create(itemPrototype2);
				}
			}
		}
		(MainUILayer.Instance.FindOrElsePushForm("WineGameView") as WineGameView).OnInitByShow(npcid, m_item, item);
	}

	public void OnItemClick(Item item)
	{
		m_item = item;
	}

	public void OnCloseView()
	{
		m_showItemRoot.SetActivate(active: false);
		this.SetActivate(active: false);
	}

	private void OnClickReturn()
	{
		m_item = null;
		OpenSelectRoot();
	}

	private IEnumerator TriggerEntrustEvent(ShowItemTrigger ShowItem)
	{
		yield return null;
		if (ShowItem != null && ShowItem.weiTuoGroup != 0 && npcid != 0L && WorldManager.Instance.GetEntity(npcid) is NpcEntity npcEntity)
		{
			EntrustEventPrototype.m_ShowGroupEntrustEvent.TryGetValue(ShowItem.weiTuoGroup, out var value);
			if (value != null && value.Count != 0)
			{
				EntrustEventPrototype entrustEventPrototype = value[UnityEngine.Random.Range(0, value.Count)];
				npcEntity.m_EntrustManager.AcceptEntrust(entrustEventPrototype.id);
				yield return new WaitForEndOfFrame();
			}
		}
	}
}
