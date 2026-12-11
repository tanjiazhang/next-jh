using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private NpcInteract data;

	public TextMeshProUGUI text;

	public CanvasGroup graphic;

	public Button btnSlot;

	public RectTransform selectIcon;

	public GameObject m_LockGO;

	public bool m_locked;

	public GameObject lockDesGo;

	public TextMeshProUGUI lockDes;

	protected override void Awake()
	{
		base.Awake();
		if (text == null)
		{
			text = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Text");
		}
		if (graphic == null)
		{
			graphic = base.transform.GetChildComponentRecursively<CanvasGroup>("Graphic");
		}
		if (selectIcon == null)
		{
			selectIcon = base.transform.GetChildComponentRecursively<RectTransform>("selectIcon");
		}
		if (btnSlot == null)
		{
			btnSlot = GetComponent<Button>();
		}
		btnSlot.onClick.RemoveAllListeners();
		btnSlot.onClick.AddListener(OnClickItem);
		graphic.alpha = 0f;
		text.color = Color.white;
		m_LockGO.SetActivate(active: false);
		lockDesGo.SetActivate(active: false);
		lockDes.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseDown = OnPointerEnter;
			orAddComponent.On_MouseUp = OnPointerExit;
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		graphic.alpha = 0f;
		OnInteractWithNpc(data);
	}

	public void OnInteractWithNpc(NpcInteract data)
	{
		if (m_locked)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied2);
		}
		else
		{
			InteractWithNpc(data);
		}
	}

	public static void InteractWithNpc(NpcInteract data)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		if (data.type != NpcInteract.INTERACT_TYPE.IT_BACK)
		{
			if (data.type == NpcInteract.INTERACT_TYPE.IT_PRESENT || data.type == NpcInteract.INTERACT_TYPE.IT_TELEPORT || data.type == NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO || data.type == NpcInteract.INTERACT_TYPE.IT_CHUSHI || data.type == NpcInteract.INTERACT_TYPE.IT_QIAOQV || data.type == NpcInteract.INTERACT_TYPE.IT_TanLunNpc || data.type == NpcInteract.INTERACT_TYPE.IT_DiHuiNpc)
			{
				RoleInteract.Instance.ActivateInteracts(active: false, dontclose: true);
			}
			else
			{
				RoleInteract.Instance.DisableInteract(mbPlaySound: false);
			}
		}
		long guid = npc.guid;
		_ = npc.m_Entity.m_NpcPrototype;
		NpcInteract.INTERACT_TYPE type = data.type;
		Singleton<LivingSystem>.Instance.UpdateVigor(guid);
		WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID = guid;
		if ((uint)(type - 16) <= 2u || (uint)(type - 27) <= 1u || type == NpcInteract.INTERACT_TYPE.IT_LUNDAO)
		{
			AudioController.PlayBtn("system_jiaohubidou");
		}
		else
		{
			AudioController.PlayBtn("system_tongyongdj");
		}
		switch (type)
		{
		case NpcInteract.INTERACT_TYPE.IT_INTERACT:
			Handle_IT_INTERACT(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TALK:
			Handle_IT_TALK();
			break;
		case NpcInteract.INTERACT_TYPE.IT_BAISHI:
			Handle_IT_BAISHI();
			break;
		case NpcInteract.INTERACT_TYPE.IT_JIEYUAN:
			Handle_IT_JIEYUAN();
			break;
		case NpcInteract.INTERACT_TYPE.IT_JIEYI:
			Handle_IT_JIEYI(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_PRESENT:
			Handle_IT_PRESENT();
			break;
		case NpcInteract.INTERACT_TYPE.IT_SHOP:
			Handle_IT_SHOP();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG:
			Handle_IT_MENPAIXUANSHANG();
			break;
		case NpcInteract.INTERACT_TYPE.IT_SCRIPT:
			Handle_IT_SCRIPT(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_ELIXIR:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_ELIXIR);
			break;
		case NpcInteract.INTERACT_TYPE.IT_SMELT:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_SMELT);
			break;
		case NpcInteract.INTERACT_TYPE.IT_DAB:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_DAB);
			break;
		case NpcInteract.INTERACT_TYPE.IT_SEW:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_SEW);
			break;
		case NpcInteract.INTERACT_TYPE.IT_WINE:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_WINE);
			break;
		case NpcInteract.INTERACT_TYPE.IT_COOK:
			FabricationView.Instance.OpenFabrication(RoleInteract.Instance.Npc.guid, LivingType.L_COOK);
			break;
		case NpcInteract.INTERACT_TYPE.IT_CONSULT:
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QING_JIAO_VIEW, "QingJiaoView") as QingJiaoView).SetTargetNpc(RoleInteract.Instance.Npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_COMPARE:
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Compare, (AttriType)data.param2, RoleInteract.Instance.Npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_PREACH:
			Singleton<ArtistrySystem>.Instance.OpenArtistryPreach(ArtistryLearnType.Preach, (AttriType)data.param1, data.param2, RoleInteract.Instance.Npc.m_Entity);
			break;
		case NpcInteract.INTERACT_TYPE.IT_WASH:
			(MainUILayer.Instance.PushForm("WashIntensifyView") as WashIntensifyView).Show(LivingType.L_WASH);
			break;
		case NpcInteract.INTERACT_TYPE.IT_INTENSIFY:
			(MainUILayer.Instance.PushForm("WashIntensifyView") as WashIntensifyView).Show(LivingType.L_INTENSIFY);
			break;
		case NpcInteract.INTERACT_TYPE.IT_ENTRUST:
			AppGame.Instance.StartCoroutine(OnEnTrust(data.npcId, data));
			break;
		case NpcInteract.INTERACT_TYPE.IT_MENPAIJIARU:
		{
			int sectid = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.sectid;
			Singleton<SectSystem>.Instance.ModifySectMember(sectid, PlayerController.Instance.m_Entity);
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_MENPAITUICHU:
		{
			int sectid = MonoSingleton<InteractOnChat>.Instance.npc.m_Entity.sectid;
			Singleton<SectSystem>.Instance.ModifySectMember(0, PlayerController.Instance.m_Entity);
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_ROB:
			Handle_IT_ROB(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TATAKAIYI:
			Handle_IT_TATAKAIYI(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_JINGYUZHU:
			if (WorldManager.Instance.GetEntity(data.npcId) is NpcEntity holder)
			{
				AutomatScriptManager.Instance.ExeScript((uint)data.script, holder, AutomatScript.ScriptType.ST_NPC_INTREACT);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZHENGDUOLEI:
			if (WorldManager.Instance.GetEntity(data.npcId) is NpcEntity)
			{
				AutomatScriptManager.Instance.ExeScript((uint)data.script, Singleton<BuYeJingManager>.Instance.m_ZhengDuoLeiScriptEntity, AutomatScript.ScriptType.ST_NPC_INTREACT);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_KILLHIM:
			RoleInteract.Instance.Npc.LeaveRevenge(kill: true);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -3);
			break;
		case NpcInteract.INTERACT_TYPE.IT_GIVEUPHIM:
			RoleInteract.Instance.Npc.LeaveRevenge(kill: false);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, 3);
			break;
		case NpcInteract.INTERACT_TYPE.IT_PAIMAIHANG:
			Handle_IT_PAIMAIHANG();
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUANSHANG_FUZEREN:
			if (!Singleton<XuanShangManager>.Instance.TalkWithXuanShangFuZeRen(guid))
			{
				MessageBox.Instance.Show(LocalString.nocancompletetask, delegate
				{
				}, confirmBtnOnly: true);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO:
			Handle_IT_QINGFEN_SUOYAO();
			break;
		case NpcInteract.INTERACT_TYPE.IT_TELEPORT:
		{
			MapViewNew mapViewNew = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_VIEW_NEW, "MapView") as MapViewNew;
			if (mapViewNew != null)
			{
				mapViewNew.OpenTelePortByRoleInteract(RoleInteract.Instance.Npc.guid);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_BACK:
			RoleInteract.Instance.ActivateInteracts(active: true);
			break;
		case NpcInteract.INTERACT_TYPE.IT_GEZI:
			WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMailRole(npc.guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TIAOZHANXIAYUNLU:
			Handle_IT_TIAOZHANXIAYUNLU();
			break;
		case NpcInteract.INTERACT_TYPE.IT_DATING:
			Handle_IT_DATING();
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUNWEN:
			Handle_IT_XUNWEN(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_LUNDAO:
			Handle_IT_LUNDAO();
			break;
		case NpcInteract.INTERACT_TYPE.IT_REPAIR:
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW, "RepairView") as RepairView).OpenXiuLi();
			break;
		case NpcInteract.INTERACT_TYPE.IT_AcceptMapAreaEvent:
			if (data.param0 != 0)
			{
				Singleton<MapAreaEventManager>.Instance.AcceptEvent(data.param0);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUNHUA:
			if (npc != null)
			{
				PlayerController.Instance?.m_PlayerEntity?.m_Team?.AddFollowPlayerNpc(npc.guid);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_QVZHU:
			if (npc != null)
			{
				PlayerController.Instance?.m_PlayerEntity?.m_Team?.RemoveFollowPlayerNpc(npc.guid);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_WEISHI:
			CommonTipView.Instance.OpenXsySelect(guid, XsySelectItemType.ChongWuEat);
			break;
		case NpcInteract.INTERACT_TYPE.IT_YIWANG:
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.weikaifang2);
			break;
		case NpcInteract.INTERACT_TYPE.IT_GENGMING:
			CommonTipView.Instance.ItemCreateAndCoverName.OnInit((int)guid, ItemCoverNameType.NpcName);
			break;
		case NpcInteract.INTERACT_TYPE.IT_GUANZHU:
			CommonTipView.Instance.OpenXsySelect(guid, XsySelectItemType.ChongWuSkill);
			break;
		case NpcInteract.INTERACT_TYPE.IT_DUIYIN:
			RoleInteract.Instance.m_ShowItem.OnSelectItem(type);
			break;
		case NpcInteract.INTERACT_TYPE.IT_CHESS:
			RoleInteract.Instance.m_ShowItem.OnSelectItem(type);
			break;
		case NpcInteract.INTERACT_TYPE.IT_QIAOQV:
			RoleInteract.Instance.m_ShowItem.OnSelectItem(type);
			break;
		case NpcInteract.INTERACT_TYPE.IT_CHUSHI:
			RoleInteract.Instance.m_ShowItem.OnSelectItem(type);
			break;
		case NpcInteract.INTERACT_TYPE.IT_JoinMenPai:
			Handle_IT_JoinMenPai(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_LeaveMenPai:
			Handle_IT_LeaveMenPai(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiUpLevel:
			Handle_IT_MenPaiUpLevel(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiGetGongZi:
			Handle_IT_MenPaiGetGongZi();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiZhongMenDaBi:
			Handle_IT_MenPaiZhongMenDaBi();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiQieCuo:
			Handle_IT_MenPaiQieCuo();
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiTiaoZhan:
			Handle_IT_MenPaiTiaoZhan();
			break;
		case NpcInteract.INTERACT_TYPE.IT_DaTi:
			Handle_IT_DaTi(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_MoJiaDaTi:
			Handle_IT_MoJiaDaTi(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_BingJiaDaTi:
			Handle_IT_BingJiaDaTi(guid);
			break;
		case NpcInteract.INTERACT_TYPE.暗杀指派:
			MainUILayer.Instance.FindOrElsePushForm("JueYingLouView");
			break;
		case NpcInteract.INTERACT_TYPE.IT_NpcJoinShiLi:
			Handle_IT_NpcJoinMenPai(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_XiaGu:
			Handle_IT_XiaGu(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_Jail:
			Handle_IT_Jail(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_AddTeam:
			TeamManager.Instance.AddTeamMember(1L, guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhuaBu:
			Handle_IT_ZhuaBu(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_HuiLu:
			Handle_IT_HuiLu();
			break;
		case NpcInteract.INTERACT_TYPE.IT_AiMei:
			Handle_IT_AiMei(WorldManager.Instance.m_PlayerEntity.guid, guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanLunNpc:
			Handle_IT_TanLunNpc(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_DiHuiNpc:
			Handle_IT_DiHuiNpc(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanLunMenPai:
			Handle_IT_TanLunMenPai(guid);
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanTing:
			Handle_IT_TanTing();
			break;
		case NpcInteract.INTERACT_TYPE.IT_TiaoZhan:
			Handle_IT_TiaoZhan();
			break;
		case NpcInteract.INTERACT_TYPE.IT_PlotJieYi:
			Handle_IT_PlotJIEYI(data);
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTa:
			Handle_IT_ZhanShenTa();
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaRecord:
			Handle_IT_ZhanShenTaRecord();
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaExit:
			Singleton<GuanQiaManager>.Instance.OnExitGuanQia();
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaNextRound:
			Singleton<GuanQiaManager>.Instance.OnContinueGuanQia();
			break;
		}
		if ((data.flag & 2) > 0)
		{
			npc.m_NpcEntity.AddInreactedIds(data.id);
		}
		if (data.param3 > 0)
		{
			NpcChatView npcChatViewForm = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatViewForm != null)
			{
				npcChatViewForm.OnDialogClose = delegate
				{
					DoInteactAddOrRemoveItems(data);
					npcChatViewForm = null;
				};
			}
		}
		else
		{
			DoInteactAddOrRemoveItems(data);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<NpcInteract>();
		m_locked = false;
		m_LockGO.SetActivate(active: false);
		if (data == null)
		{
			return;
		}
		NpcInteract.INTERACT_TYPE type = data.type;
		string text = string.Empty;
		switch (type)
		{
		case NpcInteract.INTERACT_TYPE.IT_INTERACT:
			text = LocalString.checkinfo;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TALK:
			text = LocalString.talk3;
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
			text = LocalString.LianDan2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_SMELT:
			text = LocalString.DuanZao2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_DAB:
			text = LocalString.QiaoShou2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_SEW:
			text = LocalString.FengRen2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_WINE:
			text = LocalString.NiangJiu2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_COOK:
			text = LocalString.PengRen2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_SCRIPT:
			text = "<color=#FFFD78>" + Stringlang.GetStr(data.des) + "</color>";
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
			text = LocalString.huiduan;
			break;
		case NpcInteract.INTERACT_TYPE.IT_INTENSIFY:
			text = LocalString.chuilian;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ENTRUST:
			text = LocalString.weituo2;
			if (Tools.IsStrAvailable(Stringlang.GetStr(data.des)))
			{
				text = Stringlang.GetStr(data.des);
			}
			text = "<color=#FAC768>" + text + "</color>";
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
			text = LocalString.jiesha2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TATAKAIYI:
			text = LocalString.qiechuo2;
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
			text = LocalString.completexuanshang;
			break;
		case NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO:
			text = LocalString.askfor;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TELEPORT:
			text = LocalString.tour;
			break;
		case NpcInteract.INTERACT_TYPE.IT_BACK:
			text = LocalString.fanhui;
			break;
		case NpcInteract.INTERACT_TYPE.IT_EXIT:
			text = LocalString.leave;
			break;
		case NpcInteract.INTERACT_TYPE.IT_GEZI:
			text = LocalString.feige;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TIAOZHANXIAYUNLU:
		{
			NpcController npc = RoleInteract.Instance.Npc;
			int npcBangIndexNew = Singleton<XiaYunLuManager>.Instance.GetNpcBangIndexNew(npc.guid);
			string bangName = Singleton<XiaYunLuManager>.Instance.GetBangName(npc.guid);
			text = string.Format(LocalString.rankinxiayunlu, bangName, Tools.NumberToChinese(npcBangIndexNew), npc.m_NpcEntity.GetNpcName());
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_DATING:
			text = LocalString.dating;
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUNWEN:
		{
			text = "";
			XunWenPrototype byId = XunWenPrototype.GetById(data.xunwenId);
			if (byId != null)
			{
				text += Stringlang.GetStr(byId.name);
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_LUNDAO:
			text = LocalString.lunbian;
			break;
		case NpcInteract.INTERACT_TYPE.IT_REPAIR:
			text = LocalString.repair;
			break;
		case NpcInteract.INTERACT_TYPE.IT_AcceptMapAreaEvent:
			text = LocalString.shijian;
			if (Tools.IsStrAvailable(Stringlang.GetStr(data.des)))
			{
				text = Stringlang.GetStr(data.des);
			}
			break;
		case NpcInteract.INTERACT_TYPE.IT_XUNHUA:
			text = LocalString.xunhua2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_QVZHU:
			text = LocalString.quzhu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_WEISHI:
			text = LocalString.feed;
			break;
		case NpcInteract.INTERACT_TYPE.IT_YIWANG:
			text = LocalString.yiwang;
			break;
		case NpcInteract.INTERACT_TYPE.IT_GENGMING:
			text = LocalString.rename;
			break;
		case NpcInteract.INTERACT_TYPE.IT_GUANZHU:
			text = LocalString.guanzhu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_DUIYIN:
			text = LocalString.duiyin;
			break;
		case NpcInteract.INTERACT_TYPE.IT_CHESS:
			text = LocalString.duiyi;
			break;
		case NpcInteract.INTERACT_TYPE.IT_QIAOQV:
			text = LocalString.qiaoqu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_CHUSHI:
			text = LocalString.title_chushi;
			break;
		case NpcInteract.INTERACT_TYPE.IT_JoinMenPai:
			text = LocalString.joinmenpai;
			break;
		case NpcInteract.INTERACT_TYPE.IT_LeaveMenPai:
			text = LocalString.exitmenpai;
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiUpLevel:
		{
			text = LocalString.improvemenpaishenfen;
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(data.param0);
			if (infoById != null && Tools.IsStrAvailable(infoById.GetCustomShowName()))
			{
				text = infoById.GetCustomShowName();
			}
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_MenPaiGetGongZi:
			text = LocalString.getfenglu2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiZhongMenDaBi:
			text = LocalString.zhongmendabi;
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiQieCuo:
			text = LocalString.yiwuhuiyou;
			break;
		case NpcInteract.INTERACT_TYPE.IT_MenPaiTiaoZhan:
			text = LocalString.tiguan;
			break;
		case NpcInteract.INTERACT_TYPE.IT_DaTi:
			text = LocalString.wenda;
			break;
		case NpcInteract.INTERACT_TYPE.IT_MoJiaDaTi:
			text = LocalString.wenda2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_BingJiaDaTi:
			text = LocalString.tuiyan;
			break;
		case NpcInteract.INTERACT_TYPE.暗杀指派:
			text = LocalString.ansha;
			break;
		case NpcInteract.INTERACT_TYPE.IT_NpcJoinShiLi:
		{
			NpcEntity npcEntity = RoleInteract.Instance.Npc.m_NpcEntity;
			int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity).m_MenPaiId;
			int menPaiId2 = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity).m_MenPaiId;
			if (menPaiId == menPaiId2)
			{
				text = LocalString.naru;
				break;
			}
			bool num = Tools.IsStrAvailable(Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity).m_MenPaiProptype.attri);
			int haoganValue = RelationShipManager.Instance.GetHaoganValue(npcEntity.guid, PlayerController.Instance.guid);
			float num2 = (int)(num ? (5f + (float)haoganValue * 0.45f) : (25f + (float)haoganValue * 0.75f));
			text = string.Format(LocalString.naru2, num2);
			break;
		}
		case NpcInteract.INTERACT_TYPE.IT_XiaGu:
			text = LocalString.xiagu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_Jail:
			text = LocalString.shouya;
			break;
		case NpcInteract.INTERACT_TYPE.IT_XiuRu:
			text = LocalString.xiuru;
			break;
		case NpcInteract.INTERACT_TYPE.IT_KongHe:
			text = LocalString.konghe;
			break;
		case NpcInteract.INTERACT_TYPE.IT_LeSuo:
			text = LocalString.lesuo;
			break;
		case NpcInteract.INTERACT_TYPE.IT_AddTeam:
			text = LocalString.zhaomu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhuaBu:
			text = LocalString.zhuabu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_HuiLu:
			text = LocalString.huilu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_AiMei:
			text = LocalString.shiyi;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanLunNpc:
			text = LocalString.talk2;
			break;
		case NpcInteract.INTERACT_TYPE.IT_DiHuiNpc:
			text = LocalString.dihui;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanLunMenPai:
			text = LocalString.talkmenpai;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TanTing:
			text = LocalString.tanting;
			break;
		case NpcInteract.INTERACT_TYPE.IT_TiaoZhan:
			text = LocalString.tiaozhan;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTa:
			text = LocalString.zhanshentulu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaRecord:
			text = LocalString.chakanjilu;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaExit:
			text = LocalString.tuichutiaozhan;
			break;
		case NpcInteract.INTERACT_TYPE.IT_ZhanShenTaNextRound:
			text = LocalString.xiayilun;
			break;
		}
		this.text.color = Color.white;
		this.text.SetLocalText(text);
		TMP_TextInfo textInfo = this.text.GetTextInfo(text);
		if (textInfo.characterInfo.Length != 0 && !RoleInteract.Instance.m_ShowItem.isOpen)
		{
			_ = ref textInfo.characterInfo[0];
		}
		selectIcon.SetActivate(active: false);
		AnswerConditions condition = data.condition3;
		AnswerViewNew.m_CurrentEntity = RoleInteract.Instance.Npc.m_NpcEntity;
		if (condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(condition))
		{
			if (Tools.IsStrAvailable(Stringlang.GetStr(data.lockDes)))
			{
				lockDes.SetLocalText(Stringlang.GetStr(data.lockDes));
			}
			else
			{
				lockDes.SetLocalText(Stringlang.GetStr(data.des));
			}
			NpcController npc2 = RoleInteract.Instance.Npc;
			SetCustomLockDes(lockDes, npc2, data);
			m_locked = true;
			m_LockGO.SetActivate(active: true);
		}
		this.text.SetActivate(active: true);
		lockDesGo.SetActivate(active: false);
		lockDes.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			ColorUtility.TryParseHtmlString(m_locked ? "#96918e" : "#f0f0f0", out var color);
			this.text.color = color;
			lockDesGo.SetActivate(m_locked);
			lockDes.SetActivate(m_locked);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		lockDesGo.SetActivate(m_locked);
		lockDes.SetActivate(m_locked);
		selectIcon.SetActivate(active: true);
		graphic.DOFade(1f, 0.2f);
		if (AppGame.Instance.m_MobileTest)
		{
			if (!m_locked)
			{
				ColorUtility.TryParseHtmlString("#141313", out var color);
				text.color = color;
			}
		}
		else
		{
			text.SetActivate(!m_locked);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		text.SetActivate(active: true);
		graphic.DOFade(0f, 0.2f);
		selectIcon.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			if (!m_locked)
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				text.color = color;
			}
		}
		else
		{
			lockDesGo.SetActivate(active: false);
			lockDes.SetActivate(active: false);
		}
	}

	protected override void OnSelected()
	{
		if (WorldManager.Instance.IsShouBingKeyboard)
		{
			OnPointerEnter(null);
		}
	}

	protected override void OnDeselected()
	{
		if (WorldManager.Instance.IsShouBingKeyboard)
		{
			OnPointerExit(null);
		}
	}

	private static IEnumerator OnEnTrust(long npcid, NpcInteract npcInteract)
	{
		if (npcInteract != null && (npcInteract.flag & 1) != 0)
		{
			RoleInteract.Instance?.Npc?.m_NpcEntity?.m_EntrustManager.ForceRefreshWaitEntrust(npcInteract.param0);
		}
		if (npcInteract != null && (npcInteract.flag & 8) != 0)
		{
			RoleInteract.Instance?.Npc?.m_NpcEntity?.m_EntrustManager.ForceSetWaitEntrust(npcInteract.param0);
		}
		RoleInteract.Instance?.Npc?.m_NpcEntity?.m_EntrustManager?.OnNpcChatEntrust(npcInteract);
		yield return new WaitForEndOfFrame();
	}

	public static void NpcTalk(NpcInteract.INTERACT_TYPE interactType, RandomTalk.RANDOMTALKTYPE randomtalktype, Action action = null, int popId = -1)
	{
		NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		npcChatView.SetDialogueState();
		NpcController npcController = (WorldManager.Instance.GetEntity(PlayerController.Instance.m_Entity.m_curNpcTalkID) as NpcEntity).m_Controller as NpcController;
		npcController.EnterChat();
		npcChatView.OnDialogClose = (Action)Delegate.Remove(npcChatView.OnDialogClose, new Action(npcController.LeaveChat));
		npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, new Action(npcController.LeaveChat));
		if (action != null)
		{
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, action);
		}
		List<int> randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(randomtalktype, popId);
		randomTalkIDByType = randomTalkIDByType.ToHashSet().ToList();
		List<Dialoguelist> list = Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(randomTalkIDByType, interactType);
		if (list != null && list.Count > 0)
		{
			npcChatView.ShowRandomDialogue(list, npcController.guid);
		}
		else
		{
			npcChatView.OnClickClose();
		}
	}

	public static void DoInteactAddOrRemoveItems(NpcInteract data)
	{
		if (data == null)
		{
			return;
		}
		string additems = data.additems;
		string[] array;
		try
		{
			if (!string.IsNullOrEmpty(additems))
			{
				array = additems.Split(";");
				for (int i = 0; i < array.Length; i++)
				{
					int result;
					List<int> list = (from e in array[i].Split("|")
						where int.TryParse(e, out result)
						select int.Parse(e)).ToList();
					if (list.Count >= 3)
					{
						int num = list[0];
						int num2 = list[1];
						int num3 = list[2];
						if (num2 != 0)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num2, num3);
						}
						else if (num != 0)
						{
							LootMgr.Instance.LootItemsByGroupId(num, 10000f, isFromCaiJi: false, 0, num3);
						}
					}
				}
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
		string removeitems = data.removeitems;
		if (string.IsNullOrEmpty(removeitems))
		{
			return;
		}
		array = removeitems.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			List<int> list2 = (from e in array[i].Split("|")
				select int.Parse(e)).ToList();
			if (list2.Count < 3)
			{
				continue;
			}
			int num4 = list2[0];
			int num5 = list2[1];
			int amount = list2[2];
			if (num5 != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(num5, amount);
			}
			else if (num4 != 0)
			{
				List<Loot_items> lootItemListByGroupId = LootMgr.Instance.GetLootItemListByGroupId(num4);
				if (lootItemListByGroupId.Count > 0)
				{
					Loot_items loot_items = lootItemListByGroupId[UnityEngine.Random.Range(0, lootItemListByGroupId.Count)];
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(loot_items.lootItemid, amount);
				}
			}
		}
	}

	public static void SetCustomLockDes(TextMeshProUGUI lockDes, NpcController npcController, NpcInteract npcInteract)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		if (npc != null && npcInteract.type == NpcInteract.INTERACT_TYPE.IT_XUNHUA && Stringlang.GetStr(npcInteract.des).Contains("{") && npc.m_NpcEntity.IsChongWu() && npc.m_NpcEntity.m_NpcChongWuPrototype.spellId > 0)
		{
			string nameStr = SpellPrototype.GetNameStr(npc.m_NpcEntity.m_NpcChongWuPrototype.spellId);
			lockDes.SetLocalText(string.Format(Stringlang.GetStr(npcInteract.des), nameStr));
		}
	}

	public static void Handle_IT_INTERACT(NpcInteract data)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long guid = npc.guid;
		if (!(WorldManager.Instance.GetEntity(guid) as NpcEntity).IsRandomNpc() && data.param0 == 1)
		{
			foreach (NpcInteract npcInteract in RoleInteract.Instance.GetNpcInteracts(guid))
			{
				if (npcInteract.type == NpcInteract.INTERACT_TYPE.IT_INTERACT && npcInteract.param0 != 1)
				{
					Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npc.m_NpcEntity);
					return;
				}
			}
			List<int> list = new List<int> { 5000116 };
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], guid, showInteract: false, useNpcName: true);
		}
		else
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npc.m_NpcEntity);
		}
	}

	public static void Handle_IT_TALK()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long guid = npc.guid;
		NpcPrototype npcPrototype = npc.m_Entity.m_NpcPrototype;
		bool flag = false;
		int[] array = ((npcPrototype != null && npcPrototype.popoId != null) ? npcPrototype.popoId : new int[1] { 1 });
		if (array.Length < 2)
		{
			flag = array[0] <= 1;
		}
		List<Dialoguelist> list = ((!flag) ? Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(null, NpcInteract.INTERACT_TYPE.IT_TALK) : Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(null, NpcInteract.INTERACT_TYPE.IT_TALK, defaultTalk: false, ellipsis: true));
		if (list != null)
		{
			NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			npcChatView.SetDialogueState();
			npc.EnterChat();
			npcChatView.OnDialogClose = (Action)Delegate.Remove(npcChatView.OnDialogClose, new Action(npc.LeaveChat));
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, new Action(npc.LeaveChat));
			if (!RelationShipManager.Instance.HasNpcXianLiaoGuo(guid))
			{
				npcChatView.OnDialogClose = (Action)Delegate.Remove(npcChatView.OnDialogClose, new Action(npc.OnClickNpc));
				npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, new Action(npc.OnClickNpc));
				RelationShipManager.Instance.AddXianLiao(guid);
			}
			npcChatView.ShowRandomDialogue(list, guid);
		}
	}

	public static void Handle_IT_BAISHI()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		long num = RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.ET_BAISHI, npcid);
		MessageBox box;
		RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE;
		if (num == npcid)
		{
			string str = Stringlang.GetStr(5000022L);
			box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
			box.Show(str, delegate
			{
				box.OnClickClose();
			});
		}
		else if (num > 0)
		{
			string str = Stringlang.GetStr(5000023L);
			string nameStr = NpcPrototype.GetNameStr(num);
			str = string.Format(str, nameStr, nameStr);
			box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
			box.Show(str, delegate
			{
				bool flag2 = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
				rANDOMTALKTYPE = ((!flag2) ? RandomTalk.RANDOMTALKTYPE.RT_BAISHI_FAIL : RandomTalk.RANDOMTALKTYPE.RT_BAISHI_SUC);
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_BAISHI, rANDOMTALKTYPE);
				if (flag2)
				{
					RelationShipManager.Instance.AddShiTu(npcid, PlayerController.Instance.guid);
				}
			});
		}
		else
		{
			bool flag = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
			rANDOMTALKTYPE = ((!flag) ? RandomTalk.RANDOMTALKTYPE.RT_BAISHI_FAIL : RandomTalk.RANDOMTALKTYPE.RT_BAISHI_SUC);
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_BAISHI, rANDOMTALKTYPE);
			if (flag)
			{
				RelationShipManager.Instance.AddShiTu(npcid, PlayerController.Instance.guid);
			}
		}
	}

	public static void Handle_IT_JIEYUAN()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		long num = RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYUAN, npcid);
		MessageBox box;
		RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE;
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
			string npcName = (WorldManager.Instance.GetEntity(num, mbFromUI: true) as NpcEntity).GetNpcName();
			str = string.Format(str, npcName, npcName);
			box = MainUILayer.Instance.PushForm("MessageBox") as MessageBox;
			box.Show(str, delegate
			{
				bool flag2 = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
				rANDOMTALKTYPE = (flag2 ? RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_FAIL);
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
				if (flag2)
				{
					RelationShipManager.Instance.AddJieYuan(npcid, PlayerController.Instance.guid);
				}
			});
		}
		else
		{
			bool flag = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
			rANDOMTALKTYPE = (flag ? RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYUAN_FAIL);
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYUAN, rANDOMTALKTYPE);
			if (flag)
			{
				RelationShipManager.Instance.AddJieYuan(npcid, PlayerController.Instance.guid);
			}
		}
	}

	public static void Handle_IT_PlotJIEYI(NpcInteract data)
	{
		long guid = RoleInteract.Instance.Npc.guid;
		if (data.script > 0)
		{
			AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(data.script, RoleInteract.Instance.Npc.m_Entity, AutomatScript.ScriptType.ST_NPC_INTREACT);
			if (automatScript != null)
			{
				automatScript.scriptNpcId = guid;
				automatScript.Update();
			}
		}
		else
		{
			DebugManager.ExDebugLogError("error");
		}
	}

	public static void Handle_IT_JIEYI(NpcInteract data)
	{
		long guid = RoleInteract.Instance.Npc.guid;
		if (data.script > 0)
		{
			AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(data.script, RoleInteract.Instance.Npc.m_Entity, AutomatScript.ScriptType.ST_NPC_INTREACT);
			if (automatScript != null)
			{
				automatScript.scriptNpcId = guid;
				automatScript.Update();
			}
			return;
		}
		if (RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYI, guid) == guid)
		{
			MessageBox.Instance.Show(LocalString.yijieyi, delegate
			{
			}, confirmBtnOnly: true);
			return;
		}
		bool num = Tools.NPC_INTERACT_RATE >= UnityEngine.Random.value;
		RandomTalk.RANDOMTALKTYPE randomtalktype = (num ? RandomTalk.RANDOMTALKTYPE.RT_JIEYI_SUC : RandomTalk.RANDOMTALKTYPE.RT_JIEYI_FAIL);
		NpcTalk(NpcInteract.INTERACT_TYPE.IT_JIEYI, randomtalktype);
		if (num)
		{
			RelationShipManager.Instance.AddJieYi(guid, PlayerController.Instance.guid);
		}
	}

	public static void Handle_IT_PRESENT()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long guid = npc.guid;
		if (RelationShipManager.Instance.CanPresentNpc(guid))
		{
			RoleInteract.Instance.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_PRESENT;
			RoleInteract.Instance.otherInteract.gameObject.SetActive(value: true);
			RoleInteract.Instance.otherInteract.SetInteract(0L, 0L);
		}
		else
		{
			Tools.MsgBox(string.Format(LocalString.guanxibuhe, npc.m_NpcEntity.GetNpcName()), delegate
			{
				RoleInteract.Instance.ActivateInteracts(active: true);
			}, confirmBtnOnly: true);
		}
	}

	public static void Handle_IT_SHOP()
	{
		long guid = RoleInteract.Instance.Npc.guid;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		if (npcEntity.m_NpcPrototype.shopID == 0L)
		{
			List<int> list = new List<int> { 5000113 };
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], npcEntity.guid, showInteract: false, useNpcName: true);
		}
		else
		{
			Singleton<ShopStoreSystem>.Instance.OpenNpcShopNew(guid);
		}
	}

	public static void Handle_IT_MENPAIXUANSHANG()
	{
		if (!(RoleInteract.Instance.Npc == null) && RoleInteract.Instance.Npc.m_Entity != null)
		{
			NpcEntity entity = RoleInteract.Instance.Npc.m_Entity;
			if (MenPaiPaiBie.m_MenPaiPaiBieDic.ContainsKey(entity.sectid) && WorldManager.Instance.m_PlayerEntity.GetMenPai() != null && WorldManager.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId == entity.sectid)
			{
				(MainUILayer.Instance.FindOrElsePushForm("PaiBieXuanShangView") as PaiBieXuanShangView).SetData(entity.guid, entity.sectid);
			}
			else
			{
				(MainUILayer.Instance.FindOrElsePushForm("XuanShangBangView") as XuanShangBangView).RefreshXuanShangBang(entity.guid);
			}
		}
	}

	public static void Handle_IT_SCRIPT(NpcInteract data)
	{
		long guid = RoleInteract.Instance.Npc.guid;
		if (data.script > 0 && data.param3 <= 0)
		{
			AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(data.script, RoleInteract.Instance.Npc.m_Entity, AutomatScript.ScriptType.ST_NPC_INTREACT);
			if (automatScript != null)
			{
				automatScript.scriptNpcId = guid;
				automatScript.Update();
			}
		}
		else if (data.script <= 0 && data.param3 > 0)
		{
			NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			npcChatView.SetDialogueState();
			if ((data.flag & 4) > 0)
			{
				npcChatView.ShowNpcTalk(data.param3, guid, showInteract: false, useNpcName: true);
			}
			else
			{
				npcChatView.ShowNpcTalk(data.param3, data.npcId);
			}
		}
		else
		{
			DebugManager.ExDebugLogErrorFormat("npcdata表id={0}的script：{1}字段和param3：{2}字段配置错误，只能有一个大于0", data.id, data.script, data.param3);
		}
	}

	public static void Handle_IT_ROB(NpcInteract data)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		if (!Tools.IsVigorEngEnough(RoleInteract.Instance.Npc.guid, 20))
		{
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.DanShi, 30);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		bool flag = !npcEntity.IsRandomNpc();
		int num = 0;
		foreach (NpcInteract npcInteract in RoleInteract.Instance.GetNpcInteracts(npcid))
		{
			if (npcInteract.type == NpcInteract.INTERACT_TYPE.IT_ROB && npcInteract.param0 != 1)
			{
				num++;
				break;
			}
		}
		if (flag && num == 0 && data.type == NpcInteract.INTERACT_TYPE.IT_ROB && !npcEntity.m_MastCanJueDou)
		{
			List<int> list = new List<int> { 5000119 };
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], npcid, showInteract: false, useNpcName: true);
			return;
		}
		NpcTalk(NpcInteract.INTERACT_TYPE.IT_ROB, RandomTalk.RANDOMTALKTYPE.RT_ROB_SUC, delegate
		{
			PlayerController.Instance.EnterRobState(WorldManager.Instance.GetUnit(npcid) as NpcController);
		});
		Singleton<LivingSystem>.Instance.ModifyVigor(-20, npcid);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -5);
	}

	public static void Handle_IT_TATAKAIYI(NpcInteract data)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		if (!Tools.IsVigorEngEnough(RoleInteract.Instance.Npc.guid, 15))
		{
			return;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		bool flag = npcEntity.IsRandomNpc();
		int num = 0;
		foreach (NpcInteract npcInteract in RoleInteract.Instance.GetNpcInteracts(npcid))
		{
			if (npcInteract.type == NpcInteract.INTERACT_TYPE.IT_TATAKAIYI && npcInteract.param0 != 1)
			{
				num++;
				break;
			}
		}
		if (!flag && data.param0 == 1 && num == 0 && !npcEntity.m_MastCanQieCuo)
		{
			List<int> list = new List<int> { 5000117 };
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], npcid, showInteract: false, useNpcName: true);
			return;
		}
		float num2 = (npcEntity.GetZhanLi() - WorldManager.Instance.m_PlayerEntity.GetZhanLi()) / 1000f / 275f;
		float num3 = 0f;
		num3 = ((!(num2 < 0f)) ? Mathf.Pow(num2, 2f) : (0f - Mathf.Pow(0f - num2, 2f)));
		bool flag2 = 0.75f + num3 * (1f + (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.DanShi) / 100f * 0.01f) >= UnityEngine.Random.value;
		if (npcEntity.m_MastCanQieCuo)
		{
			flag2 = true;
		}
		if (!flag)
		{
			flag2 = true;
		}
		RandomTalk.RANDOMTALKTYPE rANDOMTALKTYPE = (flag2 ? RandomTalk.RANDOMTALKTYPE.RT_TATAKAIYI_SUC : RandomTalk.RANDOMTALKTYPE.RT_TATAKAIYI_FAIL);
		(npcEntity.m_Controller as NpcController).EnterChat();
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(10304L))
		{
			flag2 = true;
			Tools.ShowItemUsedPop(string.Format(LocalString.stuntstart, Stringlang.GetStr(StuntPrototype.GetById(10304L).name)));
		}
		List<int> randomTalkIDByType;
		if (flag2)
		{
			randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_WAITTHINK);
			List<Dialoguelist> list2 = Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(randomTalkIDByType, NpcInteract.INTERACT_TYPE.IT_TATAKAIYI);
			if (list2 == null)
			{
				return;
			}
			NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatView != null)
			{
				npcChatView.SetDialogueState();
			}
			else
			{
				npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
			}
			npcChatView.OnDialogClose = delegate
			{
				((WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController).EnterChat();
				PlayerController.Instance.m_AllowPlayerAction = false;
				NpcAutoChatViewXSY obj = HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
				obj.ShowAutoDialog(5001006);
				obj.m_OnFinished = delegate
				{
					NpcAutoChatViewXSY obj2 = HintUILayer.Instance.PushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
					obj2.ShowAutoDialog(5001009);
					obj2.m_OnFinished = delegate
					{
						PlayerController.Instance.m_AllowPlayerAction = true;
						NpcTalk(NpcInteract.INTERACT_TYPE.IT_TATAKAIYI, rANDOMTALKTYPE, delegate
						{
							Singleton<LivingSystem>.Instance.ModifyVigor(-15, npcid);
							PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController);
						});
					};
				};
			};
			npcChatView.ShowRandomDialogue(list2, npcid);
			return;
		}
		randomTalkIDByType = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_WAITTHINK);
		List<Dialoguelist> list3 = Singleton<NpcInteractionSystem>.Instance.CombineRandomDialogue(randomTalkIDByType, NpcInteract.INTERACT_TYPE.IT_TATAKAIYI);
		if (list3 == null)
		{
			return;
		}
		NpcChatView npcChatView2 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView2 != null)
		{
			npcChatView2.SetDialogueState();
		}
		else
		{
			npcChatView2 = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		}
		npcChatView2.OnDialogClose = delegate
		{
			((WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController).EnterChat();
			PlayerController.Instance.m_AllowPlayerAction = false;
			NpcAutoChatViewXSY obj = HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
			obj.ShowAutoDialog(5001006);
			obj.m_OnFinished = delegate
			{
				NpcAutoChatViewXSY obj2 = HintUILayer.Instance.PushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
				obj2.ShowAutoDialog(5001010);
				obj2.m_OnFinished = delegate
				{
					PlayerController.Instance.m_AllowPlayerAction = true;
					NpcTalk(NpcInteract.INTERACT_TYPE.IT_TATAKAIYI, rANDOMTALKTYPE);
				};
			};
		};
		npcChatView2.ShowRandomDialogue(list3, npcid);
	}

	public static void Handle_IT_PAIMAIHANG()
	{
		if (AppGame.Instance.UseNewAuctionHouse)
		{
			NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			if (Singleton<BuYeJingManager>.Instance.isFirstAuctionNewTalk)
			{
				npcChatView.ShowNpcTalk(884758L, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
				Singleton<BuYeJingManager>.Instance.isFirstAuctionNewTalk = false;
			}
			else if (Singleton<BuYeJingManager>.Instance.InAuctionProgress)
			{
				Dialoguelist dialoguelist = null;
				dialoguelist = Dialoguelist.GetAuctionDialogue(Dialoguelist.AuctionDialogueGroup.OPEN);
				npcChatView.ShowNpcTalk(dialoguelist.id, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
			}
			else
			{
				npcChatView.ShowNpcTalk(884759L, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
			}
			npcChatView.OnDialogClose = delegate
			{
				if (Singleton<BuYeJingManager>.Instance.isFirstAuctionNew && !Singleton<BuYeJingManager>.Instance.InAuctionProgress)
				{
					Singleton<BuYeJingManager>.Instance.OnAuctionStart(isFirst: true);
				}
				MainUILayer.Instance.FindOrElsePushForm("AuctionHouseView");
			};
			return;
		}
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		if (Singleton<BuYeJingManager>.Instance.m_PaiMaiHangCurrentLunCi == 1)
		{
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			obj.ShowNpcTalk(957851L, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
			obj.OnDialogClose = delegate
			{
				(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_PAIMAIHANGVIEW, "PaiMaiHangView") as PaiMaiHangView).enterNpcId = npcid;
			};
			return;
		}
		if (Singleton<BuYeJingManager>.Instance.m_PaiMaiHangCurrentLunCi == 2)
		{
			NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			obj2.ShowNpcTalk(957849L, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
			obj2.OnDialogClose = delegate
			{
				(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_PAIMAIHANGVIEW, "PaiMaiHangView") as PaiMaiHangView).enterNpcId = npcid;
			};
			return;
		}
		NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		obj3.ShowNpcTalk(957847L, BuYeJingManager.m_YunYanNpcId, showInteract: false, useNpcName: true);
		obj3.OnDialogClose = delegate
		{
			PaiMaiHangView obj4 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_PAIMAIHANGVIEW, "PaiMaiHangView") as PaiMaiHangView;
			obj4.enterNpcId = npcid;
			obj4.OpenGuaPai();
		};
	}

	public static void Handle_IT_QINGFEN_SUOYAO()
	{
		long guid = RoleInteract.Instance.Npc.guid;
		RoleInteract.Instance.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_QINGFEN_SUOYAO;
		RoleInteract.Instance.otherInteract.gameObject.SetActive(value: true);
		if (RoleInteract.Instance.otherInteract.SetInteract(0L, 0L))
		{
			List<int> list = new List<int> { 5000111, 5000112 };
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], guid, showInteract: false, useNpcName: true, isJuQing: false, isLeaveChat: false);
		}
	}

	public static void Handle_IT_TIAOZHANXIAYUNLU()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		long npcid = npc.guid;
		if (Singleton<XiaYunLuManager>.Instance.IsCanTiaoZhan(WorldManager.Instance.GetEntity(npcid) as NpcEntity))
		{
			PlayerController.Instance.m_PlayerEntity.m_curXiaYunLuID = npcid;
			RandomTalk.RANDOMTALKTYPE randomtalktype = RandomTalk.RANDOMTALKTYPE.RT_XiaYunLuSuccess;
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_TIAOZHANXIAYUNLU, randomtalktype, delegate
			{
				PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController);
			});
		}
		else
		{
			RandomTalk.RANDOMTALKTYPE randomtalktype = RandomTalk.RANDOMTALKTYPE.RT_XiaYunLuFail;
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_TIAOZHANXIAYUNLU, randomtalktype, delegate
			{
			});
		}
	}

	public static void Handle_IT_DATING()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		(MainUILayer.Instance.FindOrElsePushForm("DaTingView") as DaTingView).RefreshByNpc(npc.m_NpcEntity);
		List<int> list = new List<int> { 5001901, 5001902 };
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.SetFiniseNotClose(notClose: false);
		obj.ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], npc.m_NpcEntity.guid, showInteract: false, useNpcName: true);
	}

	public static void Handle_IT_XUNWEN(NpcInteract data)
	{
		NpcController npcCon = RoleInteract.Instance.Npc;
		long guid = npcCon.guid;
		XunWenPrototype byId = XunWenPrototype.GetById(data.xunwenId);
		if (byId != null)
		{
			npcCon?.EnterChat();
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj.ShowNpcTalkDialoguelists(byId.GetDialoguelist(), guid, useNpcName: true);
			obj.OnDialogClose = delegate
			{
				npcCon?.LeaveChat();
			};
		}
	}

	public static void Handle_IT_LUNDAO()
	{
		NpcController npcCon = RoleInteract.Instance.Npc;
		long npcid = npcCon.guid;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		if (!npcEntity.IsRandomNpc())
		{
			List<int> list = new List<int> { 5000097 };
			NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj.ShowNpcTalk(list[UnityEngine.Random.Range(0, list.Count)], npcid, showInteract: false, useNpcName: true);
			obj.OnDialogClose = delegate
			{
				npcCon.LeaveChat();
				RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
			};
			return;
		}
		AttriType[] array = new AttriType[6]
		{
			AttriType.DaoXue,
			AttriType.NongXue,
			AttriType.FoXue,
			AttriType.RuXue,
			AttriType.MoFaXue,
			AttriType.MoXue
		};
		int num = 0;
		int num2 = 0;
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			num += npcEntity.m_AttriManager.GetAttriResult(array[num3]);
			num2 += WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(array[num3]);
		}
		float num4 = (float)(num - num2) / 135000f;
		if (num4 < 0f)
		{
			Mathf.Pow(0f - num4, 1f / 3f);
		}
		else
		{
			Mathf.Pow(num4, 1f / 3f);
		}
		bool num5 = 0.65f + num4 * (1f + (float)npcEntity.m_AttriManager.GetAttriResult(AttriType.KouCai) / 100f * 0.01f) >= UnityEngine.Random.value;
		NpcController npcController = npcEntity.m_Controller as NpcController;
		npcController.EnterChat();
		if (num5)
		{
			List<int> list2 = new List<int> { 952174 };
			NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
			obj2.ShowNpcTalk(list2[UnityEngine.Random.Range(0, list2.Count)], npcid, showInteract: false, useNpcName: true);
			obj2.OnDialogClose = delegate
			{
				NpcAutoChatViewXSY obj4 = HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
				obj4.ShowAutoDialog(5001011);
				PlayerController.Instance.m_AllowPlayerAction = false;
				npcController.EnterChat();
				obj4.m_OnFinished = delegate
				{
					NpcAutoChatViewXSY obj5 = HintUILayer.Instance.PushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
					obj5.ShowAutoDialog(5001009);
					obj5.m_OnFinished = delegate
					{
						List<int> list4 = new List<int> { 952170 };
						NpcChatView obj6 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
						obj6.ShowNpcTalk(list4[UnityEngine.Random.Range(0, list4.Count)], npcid, showInteract: false, useNpcName: true);
						obj6.OnDialogClose = delegate
						{
							PlayerController.Instance.m_AllowPlayerAction = true;
							Form form = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LunDaoMainView, "LunDaoCardView");
							LunDaoMainView component = form.gameObject.GetComponent<LunDaoMainView>();
							form.Open();
							component.OnOpenView(npcid);
						};
					};
				};
			};
			return;
		}
		List<int> list3 = new List<int> { 952174 };
		NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj3.ShowNpcTalk(list3[UnityEngine.Random.Range(0, list3.Count)], npcid, showInteract: false, useNpcName: true);
		obj3.OnDialogClose = delegate
		{
			NpcAutoChatViewXSY obj4 = HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
			obj4.ShowAutoDialog(5001011);
			PlayerController.Instance.m_AllowPlayerAction = false;
			npcController.EnterChat();
			obj4.m_OnFinished = delegate
			{
				NpcAutoChatViewXSY obj5 = HintUILayer.Instance.PushForm("NpcAutoChatViewByX") as NpcAutoChatViewXSY;
				obj5.ShowAutoDialog(5001010);
				obj5.m_OnFinished = delegate
				{
					List<int> list4 = new List<int> { 952172 };
					NpcChatView obj6 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
					obj6.ShowNpcTalk(list4[UnityEngine.Random.Range(0, list4.Count)], npcid, showInteract: false, useNpcName: true);
					obj6.OnDialogClose = delegate
					{
						PlayerController.Instance.m_AllowPlayerAction = true;
						npcCon.LeaveChat();
						RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
					};
				};
			};
		};
	}

	public static void Handle_IT_JoinMenPai(NpcInteract data)
	{
		GetMenPai(out var _, out var OutPlayerMenPaiEntity, out var menPai);
		if (Singleton<MenPaiManager>.Instance.IsNpcCanJoinMenPai(WorldManager.Instance.m_PlayerEntity.guid, menPai.sectid))
		{
			MessageBox.Instance.Show(string.Format(LocalString.surejoin, menPai.name), delegate
			{
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_JoinMenPai, RandomTalk.RANDOMTALKTYPE.RT_JoinMenPai, delegate
				{
					Singleton<MenPaiManager>.Instance.NpcJoinMenPai(WorldManager.Instance.m_PlayerEntity.guid, menPai.sectid);
				}, data.param0);
			});
		}
		else if (OutPlayerMenPaiEntity != null)
		{
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_JoinMenPai, RandomTalk.RANDOMTALKTYPE.RT_JoinMenPai, delegate
			{
			}, data.param1);
		}
	}

	public static void Handle_IT_LeaveMenPai(NpcInteract data)
	{
		GetMenPai(out var _, out var OutPlayerMenPaiEntity, out var menPai);
		if (menPai == null || OutPlayerMenPaiEntity == null || OutPlayerMenPaiEntity.m_MenPaiId != menPai.sectid)
		{
			return;
		}
		MessageBox.Instance.Show(string.Format(LocalString.sureleave, menPai.name), delegate
		{
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_LeaveMenPai, RandomTalk.RANDOMTALKTYPE.RT_LeaveMenPai, delegate
			{
				Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(WorldManager.Instance.m_PlayerEntity.guid, menPai.sectid);
			}, data.param0);
		});
	}

	public static void Handle_IT_MenPaiUpLevel(NpcInteract data)
	{
		GetMenPai(out var _, out var OutPlayerMenPaiEntity, out var OutMenPai);
		if (OutMenPai != null && OutPlayerMenPaiEntity != null && OutPlayerMenPaiEntity.m_MenPaiId == OutMenPai.sectid)
		{
			AppGame.Instance.StartCoroutine(OnEnTrust(data.npcId, data));
		}
	}

	public static void Handle_IT_MenPaiGetGongZi()
	{
		NpcController npcCon = RoleInteract.Instance.Npc;
		GetMenPai(out var _, out var playerMenPaiEntity, out var OutMenPai);
		if (OutMenPai == null || playerMenPaiEntity == null || playerMenPaiEntity.m_MenPaiId != OutMenPai.sectid)
		{
			return;
		}
		long playerGuid = WorldManager.Instance.m_PlayerEntity.guid;
		switch (playerMenPaiEntity.NpcGetCurMonthGongZi(playerGuid, npcCon.m_Entity.guid))
		{
		case MenPaiGetGongZiResult.Geted:
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiGetGongZi, RandomTalk.RANDOMTALKTYPE.RT_MenPaiGongZiGeted, delegate
			{
			});
			break;
		case MenPaiGetGongZiResult.NotFinishEntrust:
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiGetGongZi, RandomTalk.RANDOMTALKTYPE.RT_MenPaiGongZiNotFinished, delegate
			{
			});
			break;
		case MenPaiGetGongZiResult.FailedEntrust:
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiGetGongZi, RandomTalk.RANDOMTALKTYPE.RT_MenPaiGongZiFailed, delegate
			{
				AppGame.Instance.WaitFrameDo(1, delegate
				{
					playerMenPaiEntity.AcceptGongZiQuest(playerGuid, npcCon.m_Entity.guid);
				});
			});
			break;
		}
	}

	public static void Handle_IT_MenPaiZhongMenDaBi()
	{
		GetMenPai(out var _, out var playerMenPaiEntity, out var OutMenPai);
		if (OutMenPai == null || playerMenPaiEntity == null || playerMenPaiEntity.m_MenPaiId != OutMenPai.sectid)
		{
			return;
		}
		switch (Singleton<MenPaiZhongMenDaBiManager>.Instance.IsCanJoin(OutMenPai.sectid))
		{
		case ZhongMenDaBiCheckResult.Joined:
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiZhongMenDaBi, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBiJoined, delegate
			{
			});
			break;
		case ZhongMenDaBiCheckResult.CanJoin:
			MessageBox.Instance.Show(LocalString.canjiadabi, delegate
			{
				NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiZhongMenDaBi, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBiCanJoin, delegate
				{
					MenPaiMenType npcMenPaiMenType = playerMenPaiEntity.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
					Singleton<MenPaiZhongMenDaBiManager>.Instance.Init(playerMenPaiEntity.m_MenPaiId, (int)npcMenPaiMenType);
					Singleton<MenPaiZhongMenDaBiManager>.Instance.Start();
				});
			});
			break;
		}
	}

	public static void Handle_IT_MenPaiQieCuo()
	{
		NpcController npc = RoleInteract.Instance.Npc;
		GetMenPai(out var OutMenPaiEntity, out var _, out var _, popMessageBox: false);
		if (!OutMenPaiEntity.IsCanQieCuo())
		{
			NpcTalk(NpcInteract.INTERACT_TYPE.IT_MenPaiQieCuo, RandomTalk.RANDOMTALKTYPE.RT_MenPaiCantQieCuo, delegate
			{
			});
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 20)
		{
			Tools.ShowItemUsedPop(LocalString.no20jingli);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -20);
		if (!OutMenPaiEntity.IsCreatedQieCuoRandomNpc())
		{
			OutMenPaiEntity.CreateQieCuoRandomNpc();
		}
		OutMenPaiEntity.MenPaiQieCuoGenerateRewardItems();
		long currentQieCuoNpcId = OutMenPaiEntity.GetCurrentQieCuoNpcId();
		if (WorldManager.Instance.GetEntity(currentQieCuoNpcId) is NpcEntity)
		{
			OutMenPaiEntity.StartQieCuo(npc.m_Entity.guid);
		}
	}

	public static void Handle_IT_MenPaiTiaoZhan()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 40)
		{
			Tools.ShowItemUsedPop(LocalString.no40jingli);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -40);
		NpcController npc = RoleInteract.Instance.Npc;
		GetMenPai(out var OutMenPaiEntity, out var _, out var _, popMessageBox: false);
		OutMenPaiEntity.StartTiaoZhan(npc.m_Entity.guid);
	}

	public static void Handle_IT_DaTi(NpcInteract data)
	{
		long npcId = data.npcId;
		WorldManager.Instance.GetEntity(npcId);
		(MainUILayer.Instance.PushForm("PreachViewNew") as PreachViewNew).InitPreach((AttriType)data.param0, data.param1);
	}

	public static void Handle_IT_MoJiaDaTi(long npcid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		float num = (float)(PlayerQuest.mainQuestTimeSecond - npcEntity.m_DaTiTime);
		if (npcEntity.m_DaTiTime != 0.0 && num < 21600f)
		{
			int remainDayCount = Tools.GetRemainDayCount(21600f - num);
			if (remainDayCount <= 0)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.afterhours, Tools.GetRemainHourCount(21600f - num)));
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.afterdays2, remainDayCount));
			}
		}
		else
		{
			(MainUILayer.Instance.PushForm("PreachViewNew") as PreachViewNew).InitPreach(AttriType.MoXue);
		}
	}

	public static void Handle_IT_BingJiaDaTi(long npcid)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		float num = (float)(PlayerQuest.mainQuestTimeSecond - npcEntity.m_DaTiTime);
		if (npcEntity.m_DaTiTime != 0.0 && num < 21600f)
		{
			int remainDayCount = Tools.GetRemainDayCount(21600f - num);
			if (remainDayCount <= 0)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.afterhours, Tools.GetRemainHourCount(21600f - num)));
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.afterdays2, remainDayCount));
			}
		}
		(MainUILayer.Instance.PushForm("PreachViewNew") as PreachViewNew).InitPreach(AttriType.BinXue);
	}

	private static NpcChatView SafePushNpcChatView()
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
		return npcChatView;
	}

	public static void Handle_IT_NpcJoinMenPai(long npcid)
	{
		if (TeamManager.Instance.IsInPlayerTeam(npcid))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.dontneedjoin);
			return;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
		int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity).m_MenPaiId;
		int playerMenPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.guid).m_MenPaiId;
		int haogan = RelationShipManager.Instance.GetHaoganValue(npcid, PlayerController.Instance.guid);
		if (menPaiId == playerMenPaiId)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai);
			return;
		}
		if (PlayerController.Instance.m_PlayerEntity.GetMenPai().AttriManager.IsMenRenFull())
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaifull);
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 20)
		{
			Tools.ShowItemUsedPop(LocalString.no20jingli);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -20);
		NpcController npcController = npcEntity.m_Controller as NpcController;
		npcController.EnterChat();
		List<int> rdmTalks;
		if (!Tools.IsStrAvailable(Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity).m_MenPaiProptype.attri))
		{
			if (Singleton<MenPaiManager>.Instance.CheckShouTu(1f, have: false, haogan))
			{
				rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiInvite_Suc);
				List<Dialoguelist> list = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
				if (list != null)
				{
					NpcChatView npcChatView = SafePushNpcChatView();
					npcChatView.OnDialogClose = delegate
					{
						PlayerController.Instance.m_AllowPlayerAction = true;
						Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcid, playerMenPaiId, fromInteract: true);
						npcController.LeaveChat();
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai2);
					};
					npcChatView.ShowRandomDialogue(list, npcid);
				}
				return;
			}
			rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiInvite_Fail);
			List<Dialoguelist> list2 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
			if (list2 == null)
			{
				return;
			}
			NpcChatView npcChatView2 = SafePushNpcChatView();
			npcChatView2.OnDialogClose = delegate
			{
				npcController.EnterChat();
				MessageBox.Instance.Show(LocalString.yilifuren, delegate
				{
					PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController, anima: true, NpcInteract.QieCuo_Type.MenPai);
					WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
					{
						if (Singleton<MenPaiManager>.Instance.CheckShouTu(1.5f, have: false, haogan))
						{
							rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuo_Suc);
							List<Dialoguelist> list3 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
							if (list3 != null)
							{
								SafePushNpcChatView().ShowRandomDialogue(list3, npcid);
							}
							Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcid, playerMenPaiId, fromInteract: true);
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai2);
						}
						else
						{
							rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuo_Fail);
							List<Dialoguelist> list4 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
							if (list4 != null)
							{
								SafePushNpcChatView().ShowRandomDialogue(list4, npcid);
							}
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.herefuse);
						}
					};
				}, confirmBtnOnly: false, LocalString.qiechuo, LocalString.suanle, delegate
				{
					npcController.LeaveChat();
					PlayerController.Instance.m_AllowPlayerAction = true;
				});
			};
			npcChatView2.ShowRandomDialogue(list2, npcid);
			return;
		}
		MessageBox.Instance.Show(LocalString.cancelnaru, delegate
		{
			if (Singleton<MenPaiManager>.Instance.CheckShouTu(1f, have: true, haogan))
			{
				rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiInvite_Suc);
				List<Dialoguelist> list3 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
				if (list3 != null)
				{
					NpcChatView npcChatView3 = SafePushNpcChatView();
					npcChatView3.OnDialogClose = delegate
					{
						PlayerController.Instance.m_AllowPlayerAction = true;
						Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcid, playerMenPaiId, fromInteract: true);
						npcController.LeaveChat();
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai2);
					};
					npcChatView3.ShowRandomDialogue(list3, npcid);
				}
			}
			else
			{
				rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiInvite_Fail);
				List<Dialoguelist> list4 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
				if (list4 != null)
				{
					NpcChatView npcChatView4 = SafePushNpcChatView();
					npcChatView4.OnDialogClose = delegate
					{
						npcController.EnterChat();
						MessageBox.Instance.Show(LocalString.yilifuren, delegate
						{
							PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController, anima: true, NpcInteract.QieCuo_Type.MenPai);
							WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
							{
								if (Singleton<MenPaiManager>.Instance.CheckShouTu(1.5f, have: true, haogan))
								{
									rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuo_Suc);
									List<Dialoguelist> list5 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
									if (list5 != null)
									{
										SafePushNpcChatView().ShowRandomDialogue(list5, npcid);
									}
									Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcid, playerMenPaiId, fromInteract: true);
									CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.joinedmenpai2);
								}
								else
								{
									rdmTalks = RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuo_Fail);
									List<Dialoguelist> list6 = MenPaiZhongMenDaBiManager.CombineRandomDialogue(rdmTalks, npcEntity);
									if (list6 != null)
									{
										SafePushNpcChatView().ShowRandomDialogue(list6, npcid);
									}
									CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.herefuse);
								}
							};
						}, confirmBtnOnly: false, LocalString.qiechuo, LocalString.suanle, delegate
						{
							npcController.LeaveChat();
							PlayerController.Instance.m_AllowPlayerAction = true;
						});
					};
					npcChatView4.ShowRandomDialogue(list4, npcid);
				}
			}
		}, confirmBtnOnly: false, LocalString.qiangxingnaru, LocalString.cancelnaru2, delegate
		{
			PlayerController.Instance.m_AllowPlayerAction = true;
			npcController.LeaveChat();
		});
	}

	public static void Handle_IT_XiaGu(long npcid)
	{
		Dialoguelist infoById = Dialoguelist.GetInfoById(940576L);
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.ShowNpcTalk(infoById);
		obj.OnDialogClose = delegate
		{
			RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
			WorldManager.Instance.GetEntity(npcid);
			PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController, anima: false, NpcInteract.QieCuo_Type.XiaGu);
		};
	}

	public static void Handle_IT_Jail(long npcid)
	{
		int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcid).m_MenPaiId;
		int menPaiId2 = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity).m_MenPaiId;
		if (menPaiId2 != 0 && menPaiId == menPaiId2)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantbattletotongmen);
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 20)
		{
			Tools.ShowItemUsedPop(LocalString.no20jingli);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -20);
		Dialoguelist infoById = Dialoguelist.GetInfoById(937760L);
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.ShowNpcTalk(infoById);
		obj.OnDialogClose = delegate
		{
			RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
			PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcid) as NpcController, anima: false, NpcInteract.QieCuo_Type.Jail);
			WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
			{
				(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(LocalString.imprisoning);
				AppGame.Instance.WaitTimeDo(4f, delegate
				{
					BlackScreenView.Instance.OnClickClose();
					PlayerController.Instance.compareTarget = null;
					npcEntity.m_JailValue = 20;
					npcEntity.m_JailPos = npcEntity._savePos;
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, -3);
					if (Singleton<JailManager>.Instance.EnterJailByGroup(npcid, 0))
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.guanjinnaofang);
					}
					else
					{
						CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noemptynaofang);
					}
				});
			};
		};
	}

	public static void Handle_IT_ZhuaBu(NpcInteract data)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < 20)
		{
			Tools.ShowItemUsedPop(LocalString.no20jingli);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -20);
		NpcController npc = RoleInteract.Instance.Npc;
		long npcId = npc.guid;
		Dialoguelist infoById = Dialoguelist.GetInfoById(927767L);
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
		obj.ShowNpcTalk(infoById);
		obj.OnDialogClose = delegate
		{
			RoleInteract.Instance?.DisableInteract(mbPlaySound: false);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
			NpcController npcController = WorldManager.Instance.GetNpc(npcId);
			PlayerController.Instance.EnterCompareState(npcController, anima: false, NpcInteract.QieCuo_Type.Jail);
			WorldManager.Instance.m_PlayerEntity.m_QieCuoReward = delegate
			{
				if (data.script > 0)
				{
					npcController.m_AnimationComponent.BreakPrimAnm();
					npcController.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
					npcController.ExitFightScript();
					npcController.m_Entity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
					npcController.SetInSightCombat(set: false);
					npcController.m_AnimationComponent.PlayAnim("cuanqi");
					npcController.m_MoveComponent.StopFindWay();
					AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript((uint)data.script, npcEntity, AutomatScript.ScriptType.ST_NPC_INTREACT);
					if (automatScript != null)
					{
						automatScript.scriptNpcId = npcId;
						automatScript.Update();
					}
				}
			};
		};
	}

	public static void Handle_IT_HuiLu()
	{
		_ = Singleton<XuanShangManager>.Instance.HasPlayerXuanShang;
	}

	public static void Handle_IT_AiMei(long _guid, long _npcid)
	{
		RelationShipManager.Instance.AddAiMei(_guid, _npcid);
	}

	public static void Handle_IT_TanLunNpc(long _npcid)
	{
		RoleInteract.Instance.ShowOrHideRelationPanel(_show: true, _npcid);
	}

	public static void Handle_IT_DiHuiNpc(long _npcid)
	{
		RoleInteract.Instance.ShowOrHideRelationPanel(_show: true, _npcid, RelationInteractType.DiHui);
	}

	public static void Handle_IT_TanLunMenPai(long _npcid)
	{
	}

	public static void Handle_IT_TanTing()
	{
		long guid = RoleInteract.Instance.guid;
		NpcConditionalDialogueData availableData = Singleton<NpcConditionalDialogueManager>.Instance.GetAvailableData(guid);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		new List<int>();
		List<Dialoguelist> list = MenPaiZhongMenDaBiManager.CombineRandomDialogue(RandomTalk.GetRandomTalkIDByType(RandomTalk.RANDOMTALKTYPE.RT_TanTing), npcEntity);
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
			npcChatView.OnDialogClose = delegate
			{
			};
			int num = availableData?.stringId ?? 155214;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list[num2].chatlangid = num;
			}
			npcChatView.ShowRandomDialogue(list, guid);
			RoleInteract.Instance?.DisableInteract();
		}
	}

	public static void GetMenPai(out MenPaiEntity OutMenPaiEntity, out MenPaiEntity OutPlayerMenPaiEntity, out MenPai OutMenPai, bool popMessageBox = true)
	{
		NpcController npc = RoleInteract.Instance.Npc;
		int num = npc.m_Entity.sectid;
		OutMenPaiEntity = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npc.m_Entity);
		if (OutMenPaiEntity != null)
		{
			num = OutMenPaiEntity.m_MenPaiId;
		}
		OutMenPai = MenPai.GetInfoById(num);
		OutPlayerMenPaiEntity = Singleton<MenPaiManager>.Instance.GetNpcMenPai(WorldManager.Instance.m_PlayerEntity);
		if ((OutPlayerMenPaiEntity == null || OutPlayerMenPaiEntity.m_MenPaiId != num) && popMessageBox)
		{
			MessageBox.Instance.Show(string.Format(LocalString.notjoin, OutMenPai.name), delegate
			{
			});
		}
	}

	public static void Handle_IT_TiaoZhan()
	{
		List<NpcController> list = new List<NpcController>();
		list.Add(RoleInteract.Instance.Npc);
		List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(RoleInteract.Instance.Npc.guid, NpcInteract.INTERACT_TYPE.IT_TiaoZhan);
		if (npcInteractsByNpcIdAndType.Count > 0)
		{
			string[] array = npcInteractsByNpcIdAndType[0].paramString.Split("|");
			NpcController npcController = null;
			string[] array2 = array;
			foreach (string s in array2)
			{
				npcController = WorldManager.Instance.GetNpc(int.Parse(s));
				if (!(npcController == null))
				{
					list.Add(npcController);
				}
			}
		}
		PlayerController.Instance.EnterTiaoZhanState(list);
	}

	public static void Handle_IT_ZhanShenTa()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_ZhanShenTaFinishRound == -1)
		{
			MessageBox.Instance.Show(LocalString.zhanshentaentertip, delegate
			{
				WorldManager.Instance.m_PlayerEntity.m_ZhanShenTaFinishRound = 0;
				Singleton<GuanQiaManager>.Instance.InitGuanQia(101);
			});
		}
		else
		{
			Singleton<GuanQiaManager>.Instance.InitGuanQia(101);
		}
	}

	public static void Handle_IT_ZhanShenTaRecord()
	{
		int zhanShenTaFinishRound = WorldManager.Instance.m_PlayerEntity.m_ZhanShenTaFinishRound;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = zhanShenTaFinishRound / GuanQiaInfo.GetInfoListByGroup(101).Count + 1;
		dictionary.Add("A", zhanShenTaFinishRound.ToString());
		dictionary.Add("B", num.ToString());
		NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		obj.ClearCustomReplaceParam();
		obj.SetCustomReplaceParams(dictionary);
		obj.ShowNpcTalk(17506936L, RoleInteract.Instance.Npc.guid, showInteract: false, useNpcName: true);
	}
}
