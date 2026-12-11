using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiView : Form
{
	private static MenPaiView instance;

	public GameObject Mask;

	[Header("Main")]
	[SerializeField]
	private MenPaiMainPanel panel_Main;

	[Header("EventRecord")]
	[SerializeField]
	private MenPaiEventPanel panel_EventRecord;

	[Header("Work")]
	[SerializeField]
	private MenPaiWorkerPanel panel_Worker;

	[Header("WorkerSelect")]
	[SerializeField]
	private MenPaiWorkerSelectPanel panel_WorkerSelect;

	[Header("BuildInfo")]
	[SerializeField]
	private MenPaiBuildInfoPanel panel_BuildInfo;

	[Header("Entrust")]
	[SerializeField]
	private MenPaiEntrustPanel panel_Entrust;

	[Header("FaZhan")]
	[SerializeField]
	private MenPaiFaZhanPanel panel_FaZhan;

	[Header("NaXian")]
	[SerializeField]
	private MenPaiNaXianPanel panel_NaXian;

	[Header("CangBaoGe")]
	[SerializeField]
	private MenPaiCangBaoGePanel panel_CangBaoGe;

	[Header("ChuZheng")]
	[SerializeField]
	private MenPaiChuZhengPanel panel_ChuZheng;

	[Header("FangTang")]
	[SerializeField]
	private MenPaiFangTangPanel panel_FangTang;

	public static MenPaiEntity MenPaiEntity;

	public string[] attriStr;

	private BuildEntity m_CurSelectBuild;

	private bool m_IsTeleport;

	public static MenPaiView Instance => instance;

	public bool OpenByInteract { get; private set; }

	public bool IsZhangMen => WorldManager.Instance.m_PlayerEntity.IsMenPaiZhangMen();

	public BuildPrototype CreateBuildData { get; private set; }

	public MenPaiAttriType FaZhanQuestType => panel_FaZhan.QuestType;

	public override FormType GetFormType()
	{
		return FormType.MenPaiView;
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		attriStr = new string[11]
		{
			LocalString.menpaiAttriDes_1,
			LocalString.menpaiAttriDes_2,
			LocalString.menpaiAttriDes_3,
			LocalString.menpaiAttriDes_4,
			LocalString.menpaiAttriDes_5,
			LocalString.menpaiAttriDes_6,
			LocalString.menpaiAttriDes_7,
			LocalString.menpaiAttriDes_8,
			LocalString.menpaiAttriDes_9,
			LocalString.menpaiAttriDes_10,
			LocalString.menpaiAttriDes_11
		};
	}

	protected override void Update()
	{
		base.Update();
		if (!OpenByInteract && MenPaiEntity != null)
		{
			MenPaiEntity.QuestManager.UpdateQuest();
			MenPaiEntity.AttriManager.Update();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.MenPaiView);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.MenPaiView);
	}

	public void OnOpen(BuildEntity build)
	{
		CloseAllPanel();
		OpenByInteract = true;
		MenPaiEntity = WorldManager.Instance.m_PlayerEntity.GetMenPai();
		BuildType type = (BuildType)build.GetBuildPrototype().type;
		if (!OpenPanelByBuildType(type))
		{
			ShowBuildInfoPanel(build);
		}
	}

	public void OnOpen(BuildType buildType, int menPaiId = 0)
	{
		CloseAllPanel();
		OpenByInteract = true;
		if (menPaiId == 0)
		{
			MenPaiEntity = WorldManager.Instance.m_PlayerEntity.GetMenPai();
		}
		else
		{
			MenPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		}
		if (!OpenPanelByBuildType(buildType))
		{
			OnClickClose();
		}
	}

	public new void OnOpen()
	{
		CloseAllPanel();
		OpenByInteract = false;
		MenPaiEntity = WorldManager.Instance.m_PlayerEntity.GetMenPai();
		MenPaiEntity.QuestManager.CheckAllQuestRewards();
		foreach (long buildGUid in WorldManager.Instance.m_PlayerEntity.m_BuildGUidList)
		{
			if (WorldManager.Instance.GetEntity(buildGUid) is BuildEntity buildEntity)
			{
				buildEntity._MenpaiId = MenPaiEntity.m_MenPaiId;
				MenPaiEntity.AddBuildEntity(buildEntity);
			}
		}
		StartCoroutine(EnterMenPaiView());
	}

	private void CloseAllPanel()
	{
		panel_Main.ClosePanel();
		panel_Worker.ClosePanel();
		panel_EventRecord.ClosePanel();
		panel_WorkerSelect.ClosePanel();
		panel_BuildInfo.ClosePanel();
		panel_Entrust.ClosePanel();
		panel_NaXian.ClosePanel();
		panel_FaZhan.ClosePanel();
		panel_CangBaoGe.ClosePanel();
		panel_ChuZheng.ClosePanel();
		panel_FangTang.ClosePanel();
	}

	private IEnumerator EnterMenPaiView()
	{
		m_IsTeleport = true;
		Singleton<BuildManager>.Instance._BeforePos = WorldManager.Instance.m_PlayerEntity.savePos;
		Singleton<BuildManager>.Instance._IsMenPaiModel = true;
		List<BuildEntity> buildList = MenPaiEntity.GetBuildEntityByType(BuildType.宗门考核);
		if (buildList.Count == 0)
		{
			CreateBuildData = BuildPrototype.GetInfoByType(BuildType.宗门考核);
		}
		_ = WorldManager.Instance.m_PlayerEntity.savePos;
		Singleton<BuildManager>.Instance.EnterBuildModel((buildList.Count > 0) ? buildList[0].savePos : WorldManager.Instance.m_PlayerEntity.savePos);
		MainView.instance.HideAll();
		CommonTipView.Instance.ShowYun(null, delegate
		{
			if (CreateBuildData == null)
			{
				BuildEntity buildEntity = MenPaiEntity.GetBuildEntityByType(BuildType.宗门考核)[0];
				PlayerController.Instance.TransportSafePos(buildEntity.savePos);
				BuildEntity buildEntity2 = null;
				foreach (KeyValuePair<long, BuildEntity> item in WorldManager.Instance.m_BuildEntityDir)
				{
					buildEntity2 = item.Value;
					BuildPrototype buildPrototype = buildEntity2.GetBuildPrototype();
					if ((buildPrototype == null || buildPrototype.type != 9) && buildEntity2.m_UnitController == null && buildEntity2._MenpaiId == MenPaiEntity.m_MenPaiId)
					{
						buildEntity2.m_DistanceSqr2Player = (buildEntity2.savePos - buildEntity.savePos).sqrMagnitude;
						buildEntity2.m_LoadDis = 3600;
						if (buildEntity2.m_DistanceSqr2Player < (float)buildEntity2.m_LoadDis)
						{
							WorldManager.Instance.CreateObject(buildEntity2);
						}
					}
				}
			}
		}, keepMask: true);
		yield return new WaitForSecondsRealtime(1.5f);
		while (MySceneManager.Instance.m_SceneLoadingCountAll > 0)
		{
			yield return null;
		}
		panel_Main.OpenPanel();
		yield return new WaitForSecondsRealtime(0.5f);
		CommonTipView.Instance.CloseYun();
		if (buildList.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.xiandadian);
			EnterBuildView();
		}
		m_IsTeleport = false;
	}

	public override bool ProcessEscKey()
	{
		if (m_IsTeleport)
		{
			return false;
		}
		if (panel_WorkerSelect.gameObject.activeSelf)
		{
			panel_WorkerSelect.ClosePanel();
			return false;
		}
		if (panel_Worker.gameObject.activeSelf)
		{
			panel_Worker.ClosePanel();
			return false;
		}
		if (panel_EventRecord.gameObject.activeSelf)
		{
			panel_EventRecord.ClosePanel();
			return false;
		}
		if (panel_BuildInfo.gameObject.activeSelf)
		{
			return panel_BuildInfo.ProcessEscKey();
		}
		if (panel_Entrust.gameObject.activeSelf)
		{
			return panel_Entrust.ProcessEscKey();
		}
		if (panel_FaZhan.gameObject.activeSelf)
		{
			return panel_FaZhan.ProcessEscKey();
		}
		if (panel_NaXian.gameObject.activeSelf)
		{
			return panel_NaXian.ProcessEscKey();
		}
		if (panel_CangBaoGe.gameObject.activeSelf)
		{
			return panel_CangBaoGe.ProcessEscKey();
		}
		if (panel_ChuZheng.gameObject.activeSelf)
		{
			return panel_ChuZheng.ProcessEscKey();
		}
		if (panel_FangTang.gameObject.activeSelf)
		{
			return panel_FangTang.ProcessEscKey();
		}
		return base.ProcessEscKey();
	}

	public override void Close()
	{
		OnClickClose();
	}

	public void OnClickClose()
	{
		if (!Singleton<BuildManager>.Instance._IsBuildView)
		{
			if (Singleton<BuildManager>.Instance._IsMenPaiModel)
			{
				StartCoroutine(ExitMenPaiView());
				Singleton<BuildManager>.Instance._IsMenPaiModel = false;
				return;
			}
			MainView.instance.ShowAll();
			Singleton<BuildManager>.Instance.ExitBuildModel();
		}
		base.Close();
		MenPaiEntity = null;
	}

	private IEnumerator ExitMenPaiView()
	{
		m_IsTeleport = true;
		CommonTipView.Instance.ShowYun(null, delegate
		{
			PlayerController.Instance.TransportSafePos(Singleton<BuildManager>.Instance._BeforePos);
		}, keepMask: true);
		yield return new WaitForSecondsRealtime(2f);
		while (MySceneManager.Instance.m_SceneLoadingCountAll > 0)
		{
			yield return null;
		}
		Singleton<BuildManager>.Instance.ExitBuildModel();
		CommonTipView.Instance.CloseYun();
		m_IsTeleport = false;
		OnClickClose();
	}

	private bool OpenPanelByBuildType(BuildType buildType)
	{
		switch (buildType)
		{
		case BuildType.宗门考核:
			ShowEntrustPanel();
			break;
		case BuildType.藏宝阁:
			ShowCangBaoGePanel();
			break;
		case BuildType.天工巧匠:
			ShowFangTangPanel();
			break;
		case BuildType.队伍出征:
			ShowChuZhengPanel();
			break;
		case BuildType.发展巧匠:
			ShowFaZhanPanel(MenPaiAttriType.巧匠);
			break;
		case BuildType.招财纳贤:
			ShowNaXianPanel();
			break;
		case BuildType.发展人数:
			ShowFaZhanPanel(MenPaiAttriType.人数);
			break;
		case BuildType.发展商业:
			ShowFaZhanPanel(MenPaiAttriType.商业);
			break;
		case BuildType.发展矿石:
			ShowFaZhanPanel(MenPaiAttriType.矿业);
			break;
		case BuildType.发展农业:
			ShowFaZhanPanel(MenPaiAttriType.农业);
			break;
		case BuildType.发展繁荣:
			ShowFaZhanPanel(MenPaiAttriType.繁荣);
			break;
		case BuildType.发展安定:
			ShowFaZhanPanel(MenPaiAttriType.安定);
			break;
		case BuildType.发展名声:
			ShowFaZhanPanel(MenPaiAttriType.名声);
			break;
		default:
			return false;
		}
		return true;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args) && args.Type == MPETypes.MenPaiAttri)
		{
			RefreshMenPaiAllAttri();
		}
		return base.OnMPEventHandler(args);
	}

	public void RebuildRectTransform(RectTransform rectTrans)
	{
		StartCoroutine(RebuildContent(rectTrans));
	}

	private IEnumerator RebuildContent(RectTransform rectTrans)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans);
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans);
	}

	public void OnZongMenJiShiRemove()
	{
		CreateBuildData = BuildPrototype.GetInfoByType(BuildType.宗门考核);
		EnterBuildView();
	}

	public void OnZongMenJiShiBuild()
	{
		CreateBuildData = null;
		EnterBuildView();
	}

	public void EnterBuildView()
	{
		base.gameObject.SetActivate(active: false);
		Singleton<BuildManager>.Instance.EnterBuildView();
	}

	public void OnExtiBuildView()
	{
		base.gameObject.SetActivate(active: true);
		CreateBuildData = null;
		RefreshBuildTitle();
		if (MenPaiEntity.GetBuildEntityByType(BuildType.宗门考核).Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.xiandadian);
			CreateBuildData = BuildPrototype.GetInfoByType(BuildType.宗门考核);
		}
	}

	public void SetBuildScrollState(bool enable)
	{
		if (panel_Main.gameObject.activeSelf)
		{
			Singleton<BuildManager>.Instance.enableMouseScroll = enable;
		}
	}

	public void OnSubPanelClose()
	{
		if (OpenByInteract)
		{
			OnClickClose();
		}
	}

	public int GetCurAttri(MenPaiAttriType type)
	{
		return MenPaiEntity.AttriManager.GetCurAttri(type);
	}

	public void ModAttri(MenPaiAttriType type, int value)
	{
		MenPaiEntity.AttriManager.ModifyAttri(type, value);
	}

	public void OnEnterBuild()
	{
		BuildType type = (BuildType)m_CurSelectBuild.GetBuildPrototype().type;
		if (!OpenPanelByBuildType(type))
		{
			OnClickClose();
		}
	}

	public void CheckRemoveQuest()
	{
		MenPaiEntity.QuestManager.RemoveAllQuestNew();
	}

	public List<MenPaiQuest> GetQuestByGroup(MenPaiQuestGroupType type)
	{
		return MenPaiEntity.QuestManager.GetQuestByGroup(type);
	}

	public int GetNpcCountByWorkType(MenPaiWorkType type)
	{
		return MenPaiEntity.GetNpcListByWorkTypeCount(type);
	}

	public MenPaiBuildProtype GetBuildInfo(MenPaiBuildType type)
	{
		return MenPaiEntity.GetCurBuildInfo(type);
	}

	public void OnPlayerLeaveMenPai()
	{
		Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(WorldManager.Instance.m_PlayerEntity.guid, MenPaiEntity.m_MenPaiId);
		OnClickClose();
	}

	public void OnNpcLeaveMenPai(long npcId)
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcId);
		Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(npcId, npcMenPai.m_MenPaiId);
		if (npcMenPai == MenPaiEntity)
		{
			RefreshMenPaiAttri(MenPaiAttriType.门人);
		}
	}

	public bool HaveSubMenPai()
	{
		if (MenPaiEntity.IsMain)
		{
			return !MenPaiEntity.IsSingle;
		}
		return false;
	}

	public List<long> GetWorkers(bool canUse)
	{
		return MenPaiEntity.GetAllNpc(canUse);
	}

	public List<long> GetOtherMenPaiWorkers()
	{
		return MenPaiEntity.GetAllNpcInShiLi(containSelf: false);
	}

	public void RevertWorker(long npcId)
	{
		MenPaiWorkType npcWorkType = MenPaiEntity.GetNpcWorkType(npcId);
		MenPaiEntity.AssignNpcJob(npcId);
		if (npcWorkType != MenPaiWorkType.未分配 && panel_Worker.gameObject.activeSelf)
		{
			panel_Worker.OnNpcRevertWork(npcWorkType, npcId);
		}
	}

	public bool CheckNpcJoinWork(long npcId, MenPaiWorkType type)
	{
		if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcId) == MenPaiEntity)
		{
			MenPaiEntity.AssignNpcJob(npcId, type);
			return true;
		}
		if (MenPaiEntity.GetRemainMenRenCount() > 0)
		{
			MenPaiEntity.AssignNpcJob(npcId, type);
			return true;
		}
		CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menrenfull);
		return false;
	}

	public void RefreshMenPaiAllAttri()
	{
		if (panel_Main.gameObject.activeSelf)
		{
			panel_Main.RefreshAllAttri();
		}
	}

	public void RefreshMenPaiAttri(MenPaiAttriType type)
	{
		if (panel_Main.gameObject.activeSelf)
		{
			panel_Main.RefreshAttri(type);
		}
	}

	public void RefreshBuildTitle()
	{
		panel_Main.RefreshBuildTitle();
	}

	public void RefreshQuest()
	{
		if (panel_Main.gameObject.activeSelf && panel_Main.ShowQuest)
		{
			panel_Main.RefreshQuestInfo();
		}
	}

	public void ShowBuildInfoPanel(BuildEntity build)
	{
		BuildPrototype buildPrototype = build.GetBuildPrototype();
		if (buildPrototype.type != 9)
		{
			m_CurSelectBuild = build;
			panel_BuildInfo.OpenPanel(buildPrototype);
		}
	}

	public void ShowWorkPanel()
	{
		panel_Worker.OpenPanel();
	}

	public void NpcJoinWork(long npcId)
	{
		panel_Worker.OnNpcJoinWork(npcId);
	}

	public void ShowEventRecordPanel()
	{
		panel_EventRecord.OpenPanel();
	}

	public void SelectMenPaiWorker(long npcId)
	{
		panel_WorkerSelect.OpenPanel(byWorkPanel: true, npcId);
	}

	public void SelectQuestWorker()
	{
		panel_WorkerSelect.OpenPanel(byWorkPanel: false, 0L);
	}

	public void ShowEntrustPanel()
	{
		panel_Entrust.OpenPanel();
	}

	public void RefreshEntrustPanel()
	{
		panel_Entrust.RefreshPanel();
	}

	public void ShowNaXianPanel()
	{
		panel_NaXian.OpenPanel();
	}

	public void ShowFaZhanPanel(MenPaiAttriType type)
	{
		panel_FaZhan.OpenPanel(type);
	}

	public bool RefreshFaZhanPanelInfo()
	{
		if (panel_FaZhan.gameObject.activeSelf)
		{
			panel_FaZhan.RefreshInfo();
			return true;
		}
		return false;
	}

	public void ShowCangBaoGePanel()
	{
		panel_CangBaoGe.OpenPanel();
	}

	public void ShowChuZhengPanel()
	{
		panel_ChuZheng.OpenPanel();
	}

	public void ShowFangTangPanel()
	{
		panel_FangTang.OpenPanel();
	}

	public void FangTangNpcJoinWork(long npcId)
	{
		panel_FangTang.RefreshJoinNpc(npcId);
	}

	public void RefreshDesc(MenPaiQuestItem item)
	{
		panel_FangTang.m_Info.OnRefreshDesc(item);
	}

	public void RefreshFangTangItem()
	{
		panel_FangTang.RefreshItem();
	}

	public void EnterFangTangQuest()
	{
		panel_FangTang.EnterQuest();
	}

	public void HideAllFangTangItem()
	{
		panel_FangTang.HideAllItem();
	}
}
