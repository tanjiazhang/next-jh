using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MailView : Form
{
	public TMP_InputField findInput;

	public UIItemGrid listGrid;

	private ShaiXuanType shaiXuanType;

	public int curSelectIndex;

	public GameObject gbCenter;

	public TextMeshProUGUI centerTitleText;

	public UIItemGrid chatGrid;

	public GameObject gbReplayPart;

	public UIItemGrid replyGrid;

	public GameObject gbSendChatPart;

	public UIItemGrid sendChatGrid;

	public GameObject gbBagPart;

	public GameObject gbSendPart;

	public GameObject gbBtnGeiYuWuPin;

	private bool mbShowSendPart;

	public long curSelectedNpcGuid;

	public GameObject gbMailType;

	public GameObject gbBtnBagScreen;

	public MailAdapter m_LefNpcListAdapter;

	public MailTalkAdapter m_RightNpcListAdapter;

	public TextMeshProUGUI txt_LeftCount;

	public TextMeshProUGUI txt_Filter;

	public string[] str_FilterDes;

	public XToggle leftFilter;

	public Button btn_Filter;

	public RectTransform ToggleRoot;

	public RectTransform handleRoot;

	private new void OnEnable()
	{
		PlayerController.Instance.FinishMove();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.FeiGe);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.FeiGe);
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void Awake()
	{
		btn_Filter.onClick.AddListener(delegate
		{
			ToggleRoot.SetActivate(!ToggleRoot.gameObject.activeInHierarchy);
			leftFilter.ResetColor();
		});
		handleRoot.SetActivate(active: false);
		findInput.SetTextWithoutNotify("");
		findInput.onValueChanged.AddListener(delegate
		{
			ToggleRoot.SetActivate(!ToggleRoot.gameObject.activeInHierarchy);
			OnFilterClick(curSelectIndex);
		});
		findInput.onSelect.AddListener(InpuFeildOnSelect);
		findInput.onDeselect.AddListener(InpuFeildOnDeselect);
		str_FilterDes = LocalStringArray.mailgroupTitles;
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void OnOpen()
	{
		AudioController.PlayBtn("system_feige");
		if (PlayerController.Instance != null)
		{
			if (PlayerController.Instance.m_PlayerStateComponent.isFlying)
			{
				PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_FALL);
			}
			else
			{
				PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			}
			PlayerController.Instance.m_CanCastSpell = false;
		}
		base.OnOpen();
		gbReplayPart.SetActive(value: false);
		gbSendPart.SetActive(value: false);
		gbSendChatPart.SetActive(value: false);
		gbBagPart.SetActive(value: false);
		mbShowSendPart = false;
		shaiXuanType = ShaiXuanType.None;
		gbBtnBagScreen.SetActive(value: false);
		XToggle.HandlerExeFunc[] array = new XToggle.HandlerExeFunc[str_FilterDes.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = OnFilterClick;
		}
		leftFilter.Init(str_FilterDes, array, (int)shaiXuanType, XToggleSwapType.文字变色);
		ToggleRoot.SetActivate(active: false);
		OnFilterClick(0);
	}

	public bool OnFilterClick(int _index)
	{
		ToggleRoot.SetActivate(active: false);
		shaiXuanType = ((_index != 0) ? ShaiXuanType.ShengFen : ShaiXuanType.None);
		curSelectIndex = _index;
		txt_Filter.SetLocalText(str_FilterDes[_index]);
		curSelectedNpcGuid = 0L;
		OnRefresh(shaiXuanType, (shaiXuanType == ShaiXuanType.None) ? 999 : (curSelectIndex - 1));
		return true;
	}

	public void OnRefresh(ShaiXuanType shaiXuanType, int shaiXuanSubType = 999)
	{
		List<UIItemData> list = new List<UIItemData>();
		List<long> list2 = new List<long>();
		foreach (KeyValuePair<long, List<MailInfo>> item in WorldManager.Instance.m_PlayerEntity.m_MailManager.guidMailDirFinish)
		{
			if (!list2.Contains(item.Key) && WorldManager.Instance.GetEntity(item.Key) is NpcEntity npcEntity)
			{
				if (string.IsNullOrEmpty(findInput.text))
				{
					list2.Add(item.Key);
				}
				else if (npcEntity.GetNpcName().Contains(findInput.text))
				{
					list2.Add(item.Key);
				}
			}
		}
		gbCenter.SetActive(WorldManager.Instance.m_PlayerEntity.m_MailManager.lingJunIdList.Count > 0 || list2.Count > 0 || WorldManager.Instance.m_PlayerEntity.m_MailManager.systemIdList.Count > 0);
		switch (shaiXuanType)
		{
		case ShaiXuanType.None:
			foreach (long item2 in list2)
			{
				MailRoleItemData mailRoleItemData3 = new MailRoleItemData();
				mailRoleItemData3.guid = item2;
				list.Add(mailRoleItemData3);
			}
			break;
		case ShaiXuanType.HaoGan:
		{
			Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
			foreach (long item3 in list2)
			{
				int haoganValue = RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, item3);
				switch (shaiXuanSubType)
				{
				case 0:
					if (haoganValue >= -100 && haoganValue < -75)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 1:
					if (haoganValue >= -75 && haoganValue < -50)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 2:
					if (haoganValue >= -50 && haoganValue < -25)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 3:
					if (haoganValue >= -25 && haoganValue < -5)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 4:
					if (haoganValue >= -5 && haoganValue < 5)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 5:
					if (haoganValue >= 5 && haoganValue < 25)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 6:
					if (haoganValue >= 25 && haoganValue < 50)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 7:
					if (haoganValue >= 50 && haoganValue < 75)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 8:
					if (haoganValue >= 75 && haoganValue < 100)
					{
						dictionary2.Add(item3, haoganValue);
					}
					break;
				case 999:
					dictionary2.Add(item3, haoganValue);
					break;
				}
			}
			dictionary2 = dictionary2.OrderByDescending((KeyValuePair<long, int> o) => o.Value).ToDictionary((KeyValuePair<long, int> o) => o.Key, (KeyValuePair<long, int> p) => p.Value);
			foreach (KeyValuePair<long, int> item4 in dictionary2)
			{
				MailRoleItemData mailRoleItemData4 = new MailRoleItemData();
				mailRoleItemData4.guid = item4.Key;
				list.Add(mailRoleItemData4);
			}
			if (shaiXuanSubType == 999)
			{
			}
			break;
		}
		case ShaiXuanType.Gang:
		{
			Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
			foreach (long item5 in list2)
			{
				if (WorldManager.Instance.GetEntity(item5) is NpcEntity npcEntity2 && (shaiXuanSubType == 999 || npcEntity2.sectid == shaiXuanSubType))
				{
					if (!dictionary.ContainsKey(npcEntity2.sectid))
					{
						dictionary.Add(npcEntity2.sectid, new List<long>());
					}
					dictionary[npcEntity2.sectid].Add(item5);
				}
			}
			dictionary = dictionary.OrderBy((KeyValuePair<int, List<long>> o) => o.Key).ToDictionary((KeyValuePair<int, List<long>> o) => o.Key, (KeyValuePair<int, List<long>> p) => p.Value);
			foreach (KeyValuePair<int, List<long>> item6 in dictionary)
			{
				foreach (long item7 in item6.Value)
				{
					MailRoleItemData mailRoleItemData2 = new MailRoleItemData();
					mailRoleItemData2.guid = item7;
					list.Add(mailRoleItemData2);
				}
			}
			if (shaiXuanSubType == 999)
			{
			}
			break;
		}
		case ShaiXuanType.ShengFen:
			foreach (long item8 in list2)
			{
				switch (shaiXuanSubType)
				{
				case 0:
					if (!WorldManager.Instance.m_PlayerEntity.m_MailManager.roleOnly389List.Contains(item8) && !WorldManager.Instance.m_PlayerEntity.m_MailManager.roleBoth389AndNormalList.Contains(item8))
					{
						continue;
					}
					break;
				case 1:
					if (!WorldManager.Instance.m_PlayerEntity.m_MailManager.roleOnlyNormalList.Contains(item8) && !WorldManager.Instance.m_PlayerEntity.m_MailManager.roleBoth389AndNormalList.Contains(item8))
					{
						continue;
					}
					break;
				case 2:
					if (WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailUnReadCount(item8) <= 0)
					{
						continue;
					}
					break;
				}
				if (WorldManager.Instance.GetEntity(item8) is NpcEntity)
				{
					MailRoleItemData mailRoleItemData = new MailRoleItemData();
					mailRoleItemData.guid = item8;
					list.Add(mailRoleItemData);
				}
			}
			if (shaiXuanSubType != 999 && shaiXuanSubType != 0)
			{
				_ = 1;
			}
			break;
		}
		List<MailAdapterModle> list3 = list.Select((UIItemData e) => new MailAdapterModle(e as MailRoleItemData)).ToList();
		m_LefNpcListAdapter.SetItems(list3);
		if (list3.Count > 0)
		{
			m_LefNpcListAdapter.AutoSelectFirst();
		}
		txt_LeftCount.SetLocalText(list3.Count.ToString());
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAILVIEW;
	}

	public void OnclickClose()
	{
		SafeClose();
	}

	public override bool SafeClose()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_PlayerStateComponent.SetEnable(enable: true);
			PlayerController.Instance.m_CanCastSpell = true;
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.ResetLingJunMail();
		return base.SafeClose();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.ON_MAIL_REFRESH && curSelectedNpcGuid == (int)args.UID)
			{
				OnRefreshCenter(curSelectedNpcGuid);
			}
			return true;
		}
		return false;
	}

	public void OnRefreshCenter(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return;
		}
		gbMailType.SetActive(!WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcLingJun(guid) && !WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcSystem(guid));
		curSelectedNpcGuid = guid;
		centerTitleText.SetLocalText(string.Format(LocalString.letter, npcEntity.GetNpcName()));
		WorldManager.Instance.m_PlayerEntity.m_MailManager.SetMailRead(guid);
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = (from e in WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailInfoList(guid)
			select new MailTalkAdapterModle(e)).Cast<UIItemData>().ToList();
		if (list2.Count > 100)
		{
			for (int num = list2.Count - 100; num < list2.Count; num++)
			{
				if (list2[num] != null)
				{
					list.Add(list2[num]);
				}
			}
		}
		else
		{
			foreach (UIItemData item in list2)
			{
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		List<MailTalkAdapterModle> items = list.Select((UIItemData e) => e as MailTalkAdapterModle).ToList();
		m_RightNpcListAdapter.SetItems(items);
		m_RightNpcListAdapter.SetNormalizedPosition(0.0);
		if ((bool)chatGrid.m_scrollView)
		{
			chatGrid.m_scrollView.verticalNormalizedPosition = 0f;
		}
	}

	public void OnClickShowReply(MailInfo mailInfo)
	{
		AudioController.PlayBtn("system_tongyongdj");
		mbShowSendPart = false;
		gbSendPart.SetActive(value: false);
		gbReplayPart.SetActive(value: true);
		gbSendChatPart.SetActive(value: false);
		List<UIItemData> list = new List<UIItemData>();
		foreach (int randomTalkDialogId in WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_CHAT_REPLY, 3))
		{
			MailReplyItemData mailReplyItemData = new MailReplyItemData();
			mailReplyItemData.guid = curSelectedNpcGuid;
			mailReplyItemData.stringId = randomTalkDialogId;
			list.Add(mailReplyItemData);
		}
		replyGrid.AutoSelect = false;
		replyGrid.DataProvider = list;
	}

	private void OnClickShowSendChat()
	{
		AudioController.PlayBtn("system_tongyongdj");
		gbSendChatPart.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		foreach (int randomTalkDialogId in WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_CHAT, 3))
		{
			MailSendChatItemData mailSendChatItemData = new MailSendChatItemData();
			mailSendChatItemData.guid = curSelectedNpcGuid;
			mailSendChatItemData.stringId = randomTalkDialogId;
			list.Add(mailSendChatItemData);
		}
		sendChatGrid.AutoSelect = false;
		sendChatGrid.DataProvider = list;
	}

	public void OnClickShowSendPart()
	{
		AudioController.PlayBtn("system_tongyongdj");
		mbShowSendPart = !mbShowSendPart;
		gbSendPart.SetActive(mbShowSendPart);
		if (mbShowSendPart)
		{
			gbReplayPart.SetActive(value: false);
			gbSendChatPart.SetActive(value: false);
			List<MailInfo> mailInfoList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailInfoList(curSelectedNpcGuid, MailType.MT_SENDMAIL, MailSubType.INCOME_SUOYAOLIWU, mbReply: false);
			gbBtnGeiYuWuPin.SetActive(mailInfoList.Count > 0);
			MailTypeItemSlot[] componentsInChildren = gbSendPart.GetComponentsInChildren<MailTypeItemSlot>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Reset();
			}
		}
	}

	public void OnClickSendSongLi()
	{
		OnClickShowSendPart();
		gbBagPart.SetActivate(active: true);
		if (curSelectedNpcGuid != 0L)
		{
			RoleInteract roleInteract = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_RoleInteract, "RoleInteract") as RoleInteract;
			roleInteract.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_PRESENT;
			roleInteract.otherInteract.gameObject.SetActive(value: true);
			roleInteract.ActivateInteracts(active: false, dontclose: true);
			if (!roleInteract.otherInteract.SetInteract(curSelectedNpcGuid, 0L))
			{
				roleInteract.SafeClose();
			}
		}
	}

	public void OnClickSendChat()
	{
		OnClickShowSendPart();
		OnClickShowSendChat();
	}

	public void OnClickSendVisit()
	{
		OnClickShowSendPart();
		int descId = 0;
		List<int> randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_VISIT, 1);
		if (randomTalkDialogIdList.Count == 1)
		{
			descId = randomTalkDialogIdList[0];
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_VISIT, descId);
		if (!(WorldManager.Instance.GetEntity(curSelectedNpcGuid) is NpcEntity npcEntity))
		{
			return;
		}
		descId = 0;
		if (TeamManager.Instance.IsInPlayerTeam(npcEntity.guid))
		{
			descId = 155215;
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_VISIT, descId);
		}
		else if (npcEntity.isActive)
		{
			randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.INCOME_VISIT, 1);
			if (randomTalkDialogIdList.Count == 1)
			{
				descId = randomTalkDialogIdList[0];
			}
			Vector3 pos = ((npcEntity.m_UnitController == null) ? npcEntity.savePos : npcEntity.m_UnitController.Position);
			string posAreaName = MapManager.Instance.GetPosAreaName(pos);
			long posAreaNameId = MapManager.Instance.GetPosAreaNameId(pos);
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_VISIT, descId, posAreaName, 0, 0f, null, new List<long> { posAreaNameId });
		}
		else
		{
			descId = 155215;
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_VISIT, descId);
		}
	}

	public void OnClickDelete()
	{
		MessageBox.Instance.Show(LocalString.deletefriend, delegate
		{
			WorldManager.Instance.m_PlayerEntity.m_MailManager.RemoveMailByGuid(curSelectedNpcGuid);
			OnRefresh(shaiXuanType, (shaiXuanType == ShaiXuanType.None) ? 999 : (curSelectIndex - 1));
		}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
		{
			handleRoot.SetActivate(active: true);
		});
	}

	public void OnClickAskForHelp()
	{
		if (!PlayerController.Instance.m_IsInCombat && WorldManager.Instance.TuiChuZhanDouHideNpcIds.Count == 0)
		{
			Tools.ShowItemUsedPop(LocalString.nohelp);
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 80)
		{
			Tools.ShowItemUsedPop(LocalString.no80jinglis);
			return;
		}
		if (!(WorldManager.Instance.GetEntity(curSelectedNpcGuid) is NpcEntity npcEntity) || npcEntity.IsDead())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noinfo);
			return;
		}
		int descId = 0;
		List<int> randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_Help, 1);
		if (randomTalkDialogIdList.Count == 1)
		{
			descId = randomTalkDialogIdList[0];
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_Help, descId);
		if (TeamManager.Instance.IsInPlayerTeam(npcEntity.guid))
		{
			descId = 155215;
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_Help_Fail, descId);
		}
		if (npcEntity == null)
		{
			return;
		}
		descId = 0;
		randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.INCOME_Help_Suc, 1);
		if (randomTalkDialogIdList.Count == 1)
		{
			descId = randomTalkDialogIdList[0];
		}
		if (npcEntity.IsRandomNpc())
		{
			SpawnPointPrototype minDistanceSpawnPointPrototype = WorldManager.Instance.GetMinDistanceSpawnPointPrototype(WorldManager.Instance.m_PlayerEntity.savePos);
			npcEntity.savePos = minDistanceSpawnPointPrototype.pos;
			if (Tools.GetRandomResult(100, 0, 100))
			{
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_Help_Suc, descId);
				TeamManager.Instance.OnAddTempPlayerTeam(curSelectedNpcGuid);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -80);
				return;
			}
		}
		else
		{
			descId = 155215;
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_Help_Fail, descId);
	}

	public void OnClickSendTeleport()
	{
		int descId = 0;
		List<int> randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.SEND_Teleport, 1);
		if (randomTalkDialogIdList.Count == 1)
		{
			descId = randomTalkDialogIdList[0];
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_SENDMAIL, MailSubType.SEND_Teleport, descId);
		if (!(WorldManager.Instance.GetEntity(curSelectedNpcGuid) is NpcEntity npcEntity))
		{
			return;
		}
		descId = 0;
		if (TeamManager.Instance.IsInPlayerTeam(npcEntity.guid))
		{
			descId = 155215;
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_VISIT, descId);
			return;
		}
		randomTalkDialogIdList = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetRandomTalkDialogIdList(MailSubType.INCOME_Teleport, 1);
		if (randomTalkDialogIdList.Count == 1)
		{
			descId = randomTalkDialogIdList[0];
		}
		if (npcEntity.IsRandomNpc())
		{
			SpawnPointPrototype minDistanceSpawnPointPrototype = WorldManager.Instance.GetMinDistanceSpawnPointPrototype(WorldManager.Instance.m_PlayerEntity.savePos);
			npcEntity.savePos = minDistanceSpawnPointPrototype.pos;
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(curSelectedNpcGuid, MailType.MT_INCOMEMAIL, MailSubType.INCOME_Teleport, descId);
	}

	public void OnClickSendSpecialEvent()
	{
		OnClickShowSendPart();
	}

	public void OnClickSendGeiYuWuPin()
	{
		AudioController.PlayBtn("system_tongyongdj");
		if (WorldManager.Instance.m_PlayerEntity.m_MailManager.GetMailInfoList(curSelectedNpcGuid, MailType.MT_SENDMAIL, MailSubType.INCOME_SUOYAOLIWU, mbReply: false).Count > 0)
		{
			sendChatGrid.GetItemSlots();
		}
	}

	public void OnClickBagScreen()
	{
		AudioController.PlayBtn("system_tongyongdj");
		gbBtnBagScreen.SetActive(value: false);
	}
}
