using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JailView : Form
{
	public Button btn_Close;

	public long npcId;

	public long jailId;

	public JailSelectItem[] itemList;

	public TextMeshProUGUI text;

	private NpcEntity jail;

	private NpcEntity npcEntity;

	public int movePosX = 100;

	private bool m_Interact = true;

	public static Dictionary<int, List<int>> interacDict = new Dictionary<int, List<int>>
	{
		{
			0,
			new List<int> { 3, 0, 1, 2, 5, 6, 7, 8 }
		},
		{
			1,
			new List<int> { 101, 102, 103, 104 }
		}
	};

	private new void Awake()
	{
		btn_Close.onClick.AddListener(OnClickClose);
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JailView);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.JailView);
	}

	public void OnOpen(long _jailId, bool isKaoWen = false)
	{
		for (int i = 0; i < itemList.Length; i++)
		{
			itemList[i].SetActivate(active: false);
		}
		jailId = _jailId;
		npcId = Singleton<JailManager>.Instance.m_JailDict[jailId].npcId;
		jail = WorldManager.Instance.GetEntity(jailId) as NpcEntity;
		npcEntity = WorldManager.Instance.GetEntity(jail.m_JailNpcId) as NpcEntity;
		List<int> list = interacDict[isKaoWen ? 1 : 0];
		for (int j = 0; j < list.Count; j++)
		{
			itemList[j].SetActivate(active: true);
			itemList[j].type = (JailInteractType)list[j];
			itemList[j].OnInit(npcId);
		}
		RefreshText();
	}

	private bool ModifyJingLi(int _value)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < _value)
		{
			Tools.ShowItemUsedPop(string.Format(LocalString.nojingli3, _value));
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -_value);
		return true;
	}

	public void OnBtnClick(JailInteractType type)
	{
		if (!m_Interact)
		{
			return;
		}
		switch (type)
		{
		case JailInteractType.查看信息:
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npcEntity);
			break;
		case JailInteractType.出言羞辱:
			if (ModifyJingLi(10))
			{
				XiuRu();
			}
			break;
		case JailInteractType.威逼恐吓:
			if (ModifyJingLi(10))
			{
				KongHe();
			}
			break;
		case JailInteractType.说服入队:
			ModifyJingLi(10);
			break;
		case JailInteractType.说服入派:
			JoinMenPai();
			break;
		case JailInteractType.勒索物件:
			GetNpcItemOne();
			break;
		case JailInteractType.抢夺绝学:
			CreateSpell();
			break;
		case JailInteractType.谋财害命:
			if (ModifyJingLi(10))
			{
				KillNpc();
			}
			break;
		case JailInteractType.放人离去:
			Singleton<JailManager>.Instance.LeaveJaillAndBack(jailId);
			OnClickClose();
			break;
		case JailInteractType.恐吓:
			KaoWen_KongHe();
			break;
		case JailInteractType.上刑:
			KaoWen_ShangXing();
			break;
		case JailInteractType.认罪:
			KaoWen_RenZui();
			break;
		case JailInteractType.交代:
			KaoWen_JiaoDai();
			break;
		}
	}

	private void RefreshText()
	{
		text.SetLocalText($"{npcEntity.m_JailValue}%");
	}

	private void ModifyJailValue(int _value)
	{
		if (npcEntity.m_JailValue >= 60 && _value > 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.tosurvivevalue);
			return;
		}
		npcEntity.m_JailValue += _value;
		npcEntity.m_JailValue = Mathf.Clamp(npcEntity.m_JailValue, 0, 60);
		if (!Singleton<XuanShangManager>.Instance.CheckNpcIsGuanMenQuestTarget(npcEntity) && npcEntity.m_JailValue <= 0)
		{
			npcEntity.m_JailValue = 0;
			m_Interact = false;
			AppGame.Instance.WaitTimeDo(2f, delegate
			{
				if (Random.Range(0, 100) <= 50)
				{
					EnterNpcKillSelf();
				}
				else
				{
					EnterPrisonBreak();
				}
			});
		}
		RefreshText();
	}

	private void EnterPrisonBreak()
	{
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailPrisonBreak);
		Randomalk(randomTalkIDByType).OnDialogClose = delegate
		{
			PrisonBreak();
		};
	}

	private void EnterNpcKillSelf()
	{
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailKillSelf);
		Randomalk(randomTalkIDByType).OnDialogClose = delegate
		{
			NpcKillSelf();
		};
	}

	public void GetNpcItemOne()
	{
		Item randomOneItem = npcEntity.m_itemStorage.GetRandomOneItem(IncEqu: false);
		if (randomOneItem == null)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.canttake);
		}
		else if (ModifyJingLi(10))
		{
			if (!GetResult())
			{
				ModifyJailValue(-10);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.extortfail);
				return;
			}
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.extortsuccess);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(randomOneItem.GetItemPro().itemId, 1);
			npcEntity.m_itemStorage.RemoveItem(randomOneItem, 1);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -3);
		}
	}

	public void NpcKillSelf()
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -20);
		Singleton<JailManager>.Instance.LeaveJail(jailId, 0L);
		npcEntity.m_UnitController.OnDead(PlayerController.Instance);
		OnClickClose();
	}

	public void PrisonBreak()
	{
		Singleton<JailManager>.Instance.LeaveJail(jailId, 0L);
		PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcEntity.guid) as NpcController, anima: false, NpcInteract.QieCuo_Type.PrisonBreak);
		WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
		{
			List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailKillSelf);
			Randomalk(randomTalkIDByType).OnDialogClose = delegate
			{
				KillNpc();
			};
		};
		WorldManager.Instance.m_PlayerEntity.m_QieCuoDefeated = delegate
		{
			NpcController npc = WorldManager.Instance.GetNpc(npcEntity.guid);
			npc.m_entity.mbSaveMapPos = true;
			npc.SetPosition(npc.m_Entity.m_JailPos);
			(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(LocalString.runaway);
			AppGame.Instance.WaitTimeDo(2f, delegate
			{
				BlackScreenView.Instance.OnClickClose();
			});
		};
		OnClickClose();
	}

	public void KillNpc()
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -8);
		Singleton<JailManager>.Instance.LeaveJail(jailId, 0L);
		(npcEntity.m_UnitController as NpcController).EnterRobbed();
		npcEntity.m_UnitController.OnDead(PlayerController.Instance);
		OnClickClose();
	}

	public void CreateSpell()
	{
		List<long> learntSpellByType = npcEntity.m_SpellManager.GetLearntSpellByType(SpellType.ST_AOYI);
		if (learntSpellByType.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nomichuan);
			return;
		}
		List<long> list = new List<long>();
		for (int i = 0; i < learntSpellByType.Count; i++)
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsHaveVirturlSpell(learntSpellByType[i]))
			{
				list.Add(learntSpellByType[i]);
			}
		}
		if (list.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantrob);
		}
		else
		{
			if (!ModifyJingLi(10))
			{
				return;
			}
			if (!GetResult())
			{
				ModifyJailValue(-10);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.robfail);
				return;
			}
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.robsuccess);
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(list[Random.Range(0, list.Count)]);
			MiJiPage.CreateVirtualMiJiPage(spellProtype.id);
			if (SpellPrototype.IsVirtualSpell(spellProtype.id) && npcEntity.m_SpellManager != null)
			{
				VirtualSpell virtualSpellById = npcEntity.m_SpellManager.GetVirtualSpellById(spellProtype.id);
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.AddVirtualSpellPlayerSteal(virtualSpellById);
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -3);
		}
	}

	public void JoinMenPai()
	{
		if (!PlayerController.Instance.m_PlayerEntity.IsMenPaiZhangMen())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.xianzhangmen);
			return;
		}
		if (PlayerController.Instance.m_PlayerEntity.GetMenPai().AttriManager.IsMenRenFull())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaifull);
			return;
		}
		int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcId).m_MenPaiId;
		int playerMenPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity).m_MenPaiId;
		if (menPaiId == playerMenPaiId)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai);
		}
		else
		{
			if (!ModifyJingLi(10))
			{
				return;
			}
			if (!GetResult())
			{
				ModifyJailValue(-10);
				List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailShuoFu_Fail);
				Randomalk(randomTalkIDByType);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.refuseinvite);
				return;
			}
			List<int> randomTalkIDByType2 = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailShuiFu_Suc);
			NpcChatView npcChatView = Randomalk(randomTalkIDByType2);
			if (npcChatView != null)
			{
				npcChatView.OnDialogClose = delegate
				{
					PlayerController.Instance.m_AllowPlayerAction = true;
					Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcId, playerMenPaiId, fromInteract: true);
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai2);
					Singleton<JailManager>.Instance.LeaveJaillAndBack(jailId);
					OnClickClose();
				};
			}
		}
	}

	public void KongHe()
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -1);
		JailTorture infoByGroup = JailTorture.GetInfoByGroup(0);
		ModifyJailValue(infoByGroup.value);
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailKongHe);
		Randomalk(randomTalkIDByType);
	}

	public void XiuRu()
	{
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -1);
		JailTorture infoByGroup = JailTorture.GetInfoByGroup(1);
		ModifyJailValue(infoByGroup.value);
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_JailXiuRu);
		Randomalk(randomTalkIDByType);
	}

	private void KaoWen_KongHe()
	{
		JailTorture infoByGroup = JailTorture.GetInfoByGroup(101);
		ModifyJailValue(infoByGroup.value);
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenKongHe);
		Randomalk(randomTalkIDByType);
	}

	private void KaoWen_ShangXing()
	{
		JailTorture infoByGroup = JailTorture.GetInfoByGroup(102);
		ModifyJailValue(infoByGroup.value);
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenShangXing);
		Randomalk(randomTalkIDByType);
	}

	private void KaoWen_RenZui()
	{
		List<JailTorture> list = (from e in JailTorture.GetInfoListByGroup(103)
			where e.value > 0
			select e).ToList();
		JailTorture jailTorture = list[Random.Range(0, list.Count)];
		List<int> list2 = new List<int>();
		if (npcEntity.m_JailValue >= jailTorture.value && GetResult())
		{
			OnClickClose();
			XuanShangQuest quest = Singleton<XuanShangManager>.Instance.GetXuanShangQestByTargetNpc(npcEntity);
			list2 = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenRenZuiChengGong);
			Randomalk(list2).OnDialogClose = delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(quest.m_NeedItemInfo.itemId, quest.m_NeedItemInfo.count).m_UniqueId = (ulong)npcEntity.guid;
				quest.m_GetQuestItem = true;
			};
			return;
		}
		list = (from e in JailTorture.GetInfoListByGroup(103)
			where e.value < 0
			select e).ToList();
		if (list == null || list.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("拷问认罪失败的对话配置错误");
			}
		}
		else
		{
			jailTorture = list[Random.Range(0, list.Count)];
			list2 = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenRenZuiShiBai);
			ModifyJailValue(jailTorture.value);
			Randomalk(list2);
		}
	}

	private void KaoWen_JiaoDai()
	{
		XuanShangQuest quest = Singleton<XuanShangManager>.Instance.GetXuanShangQestByTargetNpc(npcEntity);
		if (quest.m_GetExtraReward)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.gottolditem);
			return;
		}
		List<JailTorture> list = (from e in JailTorture.GetInfoListByGroup(104)
			where e.value > 0
			select e).ToList();
		JailTorture jailTorture = list[0];
		List<int> list2 = new List<int>();
		if (npcEntity.m_JailValue >= jailTorture.value && GetResult())
		{
			list2 = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenJiaoDaiChengGong);
			Randomalk(list2).OnDialogClose = delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(quest.m_ExtraItemInfo.itemId, quest.m_ExtraItemInfo.count);
				quest.m_GetExtraReward = true;
			};
			return;
		}
		list = (from e in JailTorture.GetInfoListByGroup(104)
			where e.value < 0
			select e).ToList();
		if (list == null || list.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("拷问交代失败的对话配置错误");
			}
		}
		else
		{
			jailTorture = list[Random.Range(0, list.Count)];
			list2 = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_KaoWenJiaoDaiShiBai);
			ModifyJailValue(jailTorture.value);
			Randomalk(list2);
		}
	}

	private bool GetResult()
	{
		int num = Random.Range(0, 100);
		if ((float)npcEntity.m_JailValue < (float)num)
		{
			return false;
		}
		return true;
	}

	private NpcChatView Randomalk(List<int> rdmTalks)
	{
		List<Dialoguelist> list = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
		if (list != null)
		{
			NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatView != null)
			{
				npcChatView.SetDialogueState();
			}
			else
			{
				npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			}
			npcChatView.ShowRandomDialogue(list, jail.m_JailNpcId);
			return npcChatView;
		}
		return null;
	}

	private void HideOrShowView(bool show = true)
	{
		this.SetActivate(show);
	}

	public void OnClickClose()
	{
		base.Close();
	}
}
