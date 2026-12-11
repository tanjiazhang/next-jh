using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcInteractButtonSlot : MonoBehaviour
{
	public int serialNum;

	private RectTransform rtf_Self;

	private NpcInteract _interact;

	private NpcInteract.INTERACT_TYPE _interactType;

	private Text txt_Text;

	private Button btn_This;

	private Image img_BG;

	private readonly float bgWDelta = 90f;

	public NpcInteract Interact
	{
		get
		{
			return _interact;
		}
		set
		{
			_interact = value;
			_interactType = _interact.type;
			string text = string.Empty;
			switch (_interactType)
			{
			case NpcInteract.INTERACT_TYPE.IT_INTERACT:
				text = LocalString.checkinfo;
				break;
			case NpcInteract.INTERACT_TYPE.IT_TALK:
				text = LocalString.talk;
				break;
			case NpcInteract.INTERACT_TYPE.IT_BAISHI:
				text = LocalString.baishi;
				break;
			case NpcInteract.INTERACT_TYPE.IT_JIEYUAN:
				text = LocalString.jieyuan;
				break;
			case NpcInteract.INTERACT_TYPE.IT_JIEYI:
				text = LocalString.jieyi;
				break;
			case NpcInteract.INTERACT_TYPE.IT_PRESENT:
				text = LocalString.give;
				break;
			case NpcInteract.INTERACT_TYPE.IT_TALK2:
				text = LocalString.talk2;
				break;
			case NpcInteract.INTERACT_TYPE.IT_SHOP:
				text = LocalString.shop;
				break;
			case NpcInteract.INTERACT_TYPE.IT_PK:
				text = LocalString.biwu;
				break;
			case NpcInteract.INTERACT_TYPE.IT_ELIXIR:
				text = LocalString.attriName_liandao;
				break;
			case NpcInteract.INTERACT_TYPE.IT_SMELT:
				text = LocalString.duanzao;
				break;
			case NpcInteract.INTERACT_TYPE.IT_DAB:
				text = LocalString.attriName_qiaoshou;
				break;
			case NpcInteract.INTERACT_TYPE.IT_SEW:
				text = LocalString.attriName_fengren;
				break;
			case NpcInteract.INTERACT_TYPE.IT_WINE:
				text = LocalString.attriName_niangjiu;
				break;
			case NpcInteract.INTERACT_TYPE.IT_COOK:
				text = LocalString.attriName_cook;
				break;
			case NpcInteract.INTERACT_TYPE.IT_SCRIPT:
				text = Stringlang.GetStr(_interact.des);
				break;
			case NpcInteract.INTERACT_TYPE.IT_CONSULT:
				text = LocalString.qingjiao;
				break;
			case NpcInteract.INTERACT_TYPE.IT_COMPARE:
				text = LocalString.bidou;
				break;
			case NpcInteract.INTERACT_TYPE.IT_PREACH:
				text = LocalString.zhidian;
				break;
			case NpcInteract.INTERACT_TYPE.IT_WASH:
				text = LocalString.livingType_9;
				break;
			case NpcInteract.INTERACT_TYPE.IT_INTENSIFY:
				text = LocalString.livingType_10;
				break;
			case NpcInteract.INTERACT_TYPE.IT_ENTRUST:
				text = LocalString.weituo2;
				if (!string.IsNullOrEmpty(Stringlang.GetStr(_interact.des)))
				{
					text = Stringlang.GetStr(_interact.des);
				}
				break;
			case NpcInteract.INTERACT_TYPE.IT_MENPAISHANGDIAN:
				text = LocalString.menpaishop;
				break;
			case NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG:
				text = LocalString.xuanshang;
				break;
			case NpcInteract.INTERACT_TYPE.IT_MENPAICHUANGONG:
				text = LocalString.chuangong;
				break;
			case NpcInteract.INTERACT_TYPE.IT_MENPAIJIARU:
				text = LocalString.joinmenpai;
				break;
			case NpcInteract.INTERACT_TYPE.IT_MENPAITUICHU:
				text = LocalString.exitmenpai;
				break;
			case NpcInteract.INTERACT_TYPE.IT_ROB:
				text = LocalString.jiesha;
				break;
			case NpcInteract.INTERACT_TYPE.IT_TATAKAIYI:
				text = LocalString.qiechuo;
				break;
			case NpcInteract.INTERACT_TYPE.IT_JINGYUZHU:
				text = LocalString.jingyuzhu;
				break;
			case NpcInteract.INTERACT_TYPE.IT_ZHENGDUOLEI:
				text = LocalString.zhengduolei;
				break;
			case NpcInteract.INTERACT_TYPE.IT_KILLHIM:
				text = LocalString.liaojie;
				break;
			case NpcInteract.INTERACT_TYPE.IT_GIVEUPHIM:
				text = LocalString.fangma;
				break;
			case NpcInteract.INTERACT_TYPE.IT_PAIMAIHANG:
				text = LocalString.paimaihang;
				break;
			case NpcInteract.INTERACT_TYPE.IT_XUANSHANG_FUZEREN:
				text = LocalString.xuanshang;
				break;
			case NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO:
				text = LocalString.askfor;
				break;
			case NpcInteract.INTERACT_TYPE.IT_TELEPORT:
				text = LocalString.tour;
				break;
			}
			txt_Text.SetLocalText(text);
			_ = txt_Text.GetComponent<RectTransform>().sizeDelta;
			rtf_Self.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)(txt_Text.text.Length * txt_Text.fontSize) + bgWDelta);
		}
	}

	private void Awake()
	{
		rtf_Self = GetComponent<RectTransform>();
		txt_Text = GetComponentInChildren<Text>();
		btn_This = GetComponent<Button>();
		img_BG = GetComponent<Image>();
		btn_This.onClick.AddListener(OnThisBtnClick);
	}

	private void Update()
	{
		rtf_Self.localScale = Vector3.one;
		if (serialNum < 3 && RectTransformUtility.RectangleContainsScreenPoint(rtf_Self, Input.mousePosition))
		{
			rtf_Self.localScale = Vector3.one * 1.15f;
		}
	}

	public void ResetData(NpcInteract npcInteract)
	{
		Interact = npcInteract;
		if (npcInteract.type == NpcInteract.INTERACT_TYPE.IT_SCRIPT || npcInteract.type == NpcInteract.INTERACT_TYPE.IT_ENTRUST)
		{
			img_BG.sprite = MonoSingleton<InteractOnChat>.Instance.spt_bg[1];
		}
		else
		{
			img_BG.sprite = MonoSingleton<InteractOnChat>.Instance.spt_bg[0];
		}
	}

	private void OnThisBtnClick()
	{
		long npcid = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.guid;
		NpcPrototype npcPrototype = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.m_NpcPrototype;
		NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		MessageBox box;
		bool success;
		RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE;
		switch (_interactType)
		{
		case NpcInteract.INTERACT_TYPE.IT_INTERACT:
			CloseNpcChat();
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(MonoSingleton<InteractOnChat>.Instance.npc.m_NpcEntity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TALK:
		{
			bool flag = false;
			int[] array = ((npcPrototype != null) ? npcPrototype.popoId : new int[1] { 1 });
			if (array.Length < 2)
			{
				flag = array[0] <= 1;
			}
			List<Dialoguelist> list = ((!flag) ? Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(null, NpcInteract.INTERACT_TYPE.IT_TALK) : Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(null, NpcInteract.INTERACT_TYPE.IT_TALK, defaultTalk: false, ellipsis: true));
			if (list != null)
			{
				npcChatView.SetDialogueState();
				MonoSingleton<InteractOnChat>.Instance.npc.EnterChat();
				NpcChatView npcChatView2 = npcChatView;
				npcChatView2.OnDialogClose = (Action)Delegate.Remove(npcChatView2.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.LeaveChat));
				NpcChatView npcChatView3 = npcChatView;
				npcChatView3.OnDialogClose = (Action)Delegate.Combine(npcChatView3.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.LeaveChat));
				if (!RelationShipManager.Instance.HasNpcXianLiaoGuo(npcid))
				{
					NpcChatView npcChatView4 = npcChatView;
					npcChatView4.OnDialogClose = (Action)Delegate.Remove(npcChatView4.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.OnClickNpc));
					NpcChatView npcChatView5 = npcChatView;
					npcChatView5.OnDialogClose = (Action)Delegate.Combine(npcChatView5.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.OnClickNpc));
					RelationShipManager.Instance.AddXianLiao(npcid);
				}
				npcChatView.ShowRandomDialogue(list, npcid);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_BAISHI:
		{
			long num2 = RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.ET_BAISHI, npcid);
			if (num2 == npcid)
			{
				string str = Stringlang.GetStr(5000022L);
				box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
				box.Show(str, delegate
				{
					box.OnClickClose();
				});
			}
			else if (num2 > 0)
			{
				string str = Stringlang.GetStr(5000023L);
				string nameStr2 = NpcPrototype.GetNameStr(num2);
				str = string.Format(str, nameStr2, nameStr2);
				box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
				box.Show(str, delegate
				{
					success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
					rANDOMTALKTYPE = ((!success) ? RandomTalk.RANDOMTALKTYPE.RT_BAISHI_FAIL : RandomTalk.RANDOMTALKTYPE.RT_BAISHI_SUC);
					NpcTalk(NpcInteract.INTERACT_TYPE.IT_BAISHI, rANDOMTALKTYPE);
					if (success)
					{
						RelationShipManager.Instance.AddShiTu(npcid, PlayerController.Instance.guid);
					}
				});
			}
			else
			{
				success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
				rANDOMTALKTYPE = ((!success) ? RandomTalk.RANDOMTALKTYPE.RT_BAISHI_FAIL : RandomTalk.RANDOMTALKTYPE.RT_BAISHI_SUC);
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_BAISHI, rANDOMTALKTYPE);
				if (success)
				{
					RelationShipManager.Instance.AddShiTu(npcid, PlayerController.Instance.guid);
				}
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_JIEYUAN:
		{
			long num = RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYUAN, npcid);
			if (num == npcid)
			{
				string str = Stringlang.GetStr(5000017L);
				box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
				box.Show(str, delegate
				{
					box.OnClickClose();
				});
			}
			else if (num > 0)
			{
				string str = Stringlang.GetStr(5000018L);
				string nameStr = NpcPrototype.GetNameStr(num);
				str = string.Format(str, nameStr, nameStr);
				box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
				box.Show(str, delegate
				{
					success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
					rANDOMTALKTYPE = (success ? RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_FAIL);
					NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
					if (success)
					{
						RelationShipManager.Instance.AddJieYuan(npcid, PlayerController.Instance.guid);
					}
				});
			}
			else
			{
				success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
				rANDOMTALKTYPE = (success ? RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_FAIL);
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
				if (success)
				{
					RelationShipManager.Instance.AddJieYuan(npcid, PlayerController.Instance.guid);
				}
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_JIEYI:
			success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
			rANDOMTALKTYPE = (success ? RandomTalk.RANDOMTALKTYPE.RT_JIEYI_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYI_FAIL);
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYI, rANDOMTALKTYPE);
			if (success)
			{
				RelationShipManager.Instance.AddJieYi(npcid, PlayerController.Instance.guid);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_PRESENT:
			if (RelationShipManager.Instance.CanPresentNpc(npcid))
			{
				MonoSingleton<InteractOnChat>.Instance.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_PRESENT;
				MonoSingleton<InteractOnChat>.Instance.otherInteract.gameObject.SetActive(value: true);
				MonoSingleton<InteractOnChat>.Instance.otherInteract.SetInteract(0L, 0L);
			}
			else
			{
				Tools.MsgBox(string.Format(LocalString.guanxibuhe, NpcPrototype.GetNameStr(npcid)), null, confirmBtnOnly: true);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG:
			CloseNpcChat();
			Handle_IT_MENPAIXUANSHANG();
			break;
		case NpcInteract.INTERACT_TYPE.IT_SCRIPT:
			CloseNpcChat();
			if (_interact.script > 0 && _interact.param3 <= 0)
			{
				AutomatScriptManager.Instance.ExeScript(_interact.script, MonoSingleton<InteractOnChat>.Instance.npc.m_Entity, AutomatScript.ScriptType.ST_NPC_INTREACT)?.Update();
			}
			else if (_interact.script <= 0 && _interact.param3 > 0)
			{
				npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				npcChatView.SetDialogueState();
				npcChatView.ShowNpcTalk(_interact.param3, _interact.npcId);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("npc_interact表id={0}的script：{1}字段和param3：{2}字段配置错误，只能有一个大于0", _interact.id, _interact.script, _interact.param3);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_ELIXIR:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_ELIXIR, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_SMELT:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_SMELT, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_DAB:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_DAB, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_SEW:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_SEW, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_WINE:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_WINE, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_COOK:
			Singleton<LivingSystem>.Instance.Npc = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			CloseNpcChat();
			Singleton<LivingSystem>.Instance.OpenLivingView(LivingType.L_COOK, _interact.param2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_CONSULT:
			CloseNpcChat();
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Consult, (AttriType)_interact.param2, MonoSingleton<InteractOnChat>.Instance.npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_COMPARE:
			CloseNpcChat();
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Compare, (AttriType)_interact.param2, MonoSingleton<InteractOnChat>.Instance.npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_PREACH:
			CloseNpcChat();
			Singleton<ArtistrySystem>.Instance.OpenArtistryPreach(ArtistryLearnType.Preach, (AttriType)_interact.param1, _interact.param2, MonoSingleton<InteractOnChat>.Instance.npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_WASH:
			CloseNpcChat();
			(MainUILayer.Instance.PushForm("WashIntensifyView") as WashIntensifyView).Show(LivingType.L_WASH);
			break;
		case NpcInteract.INTERACT_TYPE.IT_INTENSIFY:
			CloseNpcChat();
			(MainUILayer.Instance.PushForm("WashIntensifyView") as WashIntensifyView).Show(LivingType.L_INTENSIFY);
			break;
		case NpcInteract.INTERACT_TYPE.IT_ENTRUST:
			CloseNpcChat();
			AppGame.Instance.StartCoroutine(OnEnTrust());
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAISHANGDIAN:
			CloseNpcChat();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAICHUANGONG:
			CloseNpcChat();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAIJIARU:
		{
			CloseNpcChat();
			int sectid = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.sectid;
			Singleton<SectSystem>.Instance.ModifySectMember(sectid, PlayerController.Instance.m_Entity);
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_MENPAITUICHU:
		{
			CloseNpcChat();
			int sectid = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.sectid;
			Singleton<SectSystem>.Instance.ModifySectMember(0, PlayerController.Instance.m_Entity);
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_ROB:
			CloseNpcChat();
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_ROB, RandomTalk.RANDOMTALKTYPE.RT_ROB_SUC, delegate
			{
				PlayerController.Instance.EnterRobState(WorldManager.Instance.GetUnit(npcid) as NpcController);
			});
			break;
		case NpcInteract.INTERACT_TYPE.IT_TATAKAIYI:
			success = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
			rANDOMTALKTYPE = (success ? RandomTalk.RANDOMTALKTYPE.RT_TATAKAIYI_SUC : RandomTalk.RANDOMTALKTYPE.RT_TATAKAIYI_FAIL);
			if (success)
			{
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_TATAKAIYI, rANDOMTALKTYPE, delegate
				{
					PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController);
				});
			}
			else
			{
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_TATAKAIYI, rANDOMTALKTYPE);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_JINGYUZHU:
			CloseNpcChat();
			if (WorldManager.Instance.GetEntity(Interact.npcId) is NpcEntity holder)
			{
				AutomatScriptManager.Instance.ExeScript(_interact.script, holder, AutomatScript.ScriptType.ST_NPC_INTREACT);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZHENGDUOLEI:
			CloseNpcChat();
			if (WorldManager.Instance.GetEntity(Interact.npcId) is NpcEntity)
			{
				AutomatScriptManager.Instance.ExeScript(_interact.script, Singleton<BuYeJingManager>.Instance.m_ZhengDuoLeiScriptEntity, AutomatScript.ScriptType.ST_NPC_INTREACT);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_KILLHIM:
			CloseNpcChat();
			MonoSingleton<InteractOnChat>.Instance.npc.LeaveRevenge(kill: true);
			break;
		case NpcInteract.INTERACT_TYPE.IT_GIVEUPHIM:
			CloseNpcChat();
			MonoSingleton<InteractOnChat>.Instance.npc.LeaveRevenge(kill: false);
			break;
		case NpcInteract.INTERACT_TYPE.IT_PAIMAIHANG:
			CloseNpcChat();
			(MainUILayer.Instance.FindOrElsePushForm("PaiMaiHangView") as PaiMaiHangView).enterNpcId = npcid;
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUANSHANG_FUZEREN:
			CloseNpcChat();
			if (!Singleton<XuanShangManager>.Instance.TalkWithXuanShangFuZeRen(npcid) && Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("没有可完成的悬赏任务");
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO:
			MonoSingleton<InteractOnChat>.Instance.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO;
			MonoSingleton<InteractOnChat>.Instance.otherInteract.gameObject.SetActive(value: true);
			MonoSingleton<InteractOnChat>.Instance.otherInteract.SetInteract(0L, 0L);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TELEPORT:
			MonoSingleton<InteractOnChat>.Instance.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_TELEPORT;
			MonoSingleton<InteractOnChat>.Instance.otherInteract.gameObject.SetActive(value: true);
			MonoSingleton<InteractOnChat>.Instance.otherInteract.SetInteract(0L, 0L);
			break;
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.InteractButtonClick);
	}

	private IEnumerator OnEnTrust()
	{
		UnitController npcUnitController = WorldManager.Instance.GetUnit(Interact.npcId);
		if (!(npcUnitController == null))
		{
			yield return new WaitForEndOfFrame();
			(npcUnitController as NpcController).m_NpcEntity.m_EntrustManager.OnNpcChatEntrust();
		}
	}

	private void NpcTalk(NpcInteract.INTERACT_TYPE iNTERACT_TYPE, RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE, Action action = null)
	{
		NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		npcChatView.SetDialogueState();
		MonoSingleton<InteractOnChat>.Instance.npc.EnterChat();
		npcChatView.OnDialogClose = (Action)Delegate.Remove(npcChatView.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.LeaveChat));
		npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, new Action(MonoSingleton<InteractOnChat>.Instance.npc.LeaveChat));
		if (action != null)
		{
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, action);
		}
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(rANDOMTALKTYPE);
		List<Dialoguelist> list = Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(randomTalkIDByType, iNTERACT_TYPE);
		if (list != null && list.Count > 0)
		{
			npcChatView.ShowRandomDialogue(list, MonoSingleton<InteractOnChat>.Instance.npc.guid);
		}
		else
		{
			npcChatView.OnClickClose();
		}
	}

	private void CloseNpcChat()
	{
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			npcChatView.OnClickClose();
		}
	}

	private void Handle_IT_MENPAIXUANSHANG()
	{
		if (!(MonoSingleton<InteractOnChat>.Instance.npc == null) && MonoSingleton<InteractOnChat>.Instance.npc.m_Entity != null)
		{
			NpcEntity entity = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity;
			if (MenPaiPaiBie.m_MenPaiPaiBieDic.ContainsKey(entity.sectid) && WorldManager.Instance.m_PlayerEntity.GetMenPai() != null && WorldManager.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId == entity.sectid)
			{
				(MainUILayer.Instance.FindOrElsePushForm("PaiBieXuanShangView") as PaiBieXuanShangView).SetData(entity.m_NpcPrototype.id, entity.sectid);
			}
			else
			{
				(MainUILayer.Instance.FindOrElsePushForm("XuanShangBangView") as XuanShangBangView).RefreshXuanShangBang(entity.m_NpcPrototype.id);
			}
		}
	}
}
