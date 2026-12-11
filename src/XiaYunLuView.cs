using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class XiaYunLuView : Form
{
	public ToggleEx wuShuangToggle;

	public ToggleEx shenBingToggle;

	public ToggleEx gzToggle;

	public ToggleEx hyToggle;

	public ToggleEx baiHuaToggle;

	public ToggleEx heiBangToggle;

	public GameObject gbWuShuang;

	public GameObject gbShenBing;

	public GameObject gbGzHy;

	public GameObject gbBaiHua;

	public XiaYunLuViewRoleListAdapter m_XiaYunLuViewRoleListAdapter;

	public XiaYunLuViewShenBingListAdapter m_XiaYunLuViewShenBingListAdapter;

	public XiaYunLuViewGzHyListAdapter m_XiaYunLuViewGzHyListAdapter;

	public XiaYunLuViewBaiHuaListAdapter m_XiaYunLuViewBaiHuaListAdapter;

	public RectTransform roleInfo;

	public RectTransform shenBingInfo;

	public Image roleBg;

	public Image roleIcon;

	public TextMeshProUGUI costMoneyText;

	public Button btnChaKanRoleInfo;

	public TextMeshProUGUI player_rankTitleText;

	public TextMeshProUGUI player_rankBangTitleText;

	public TextMeshProUGUI player_rankText;

	public TextMeshProUGUI player_mingwangTitleText;

	public TextMeshProUGUI player_mingwangText;

	public Button tipBtn;

	public Image shenBingBg;

	public Image shenBingIcon;

	public TextMeshProUGUI equipDescText;

	public TextMeshProUGUI equipNameText;

	public Button m_ChaKanWeiZhiBtn;

	public TextMeshProUGUI m_ChaKanWeiZhiBtnCostMoneyText;

	public Image m_ChaKanWeiZhiBtnCostMoneyIcon;

	private NpcEntity curSeletedNpcEntity;

	private int curRankNumWuShuang;

	private int m_CurrentChaKanWeiZhiCostMoney;

	private int m_CurrentChaKanWeiZhiRank;

	public AchievementItemPrefab[] m_rewardList;

	public AchievementItemPrefab[] m_rankRewardList;

	public TextMeshProUGUI txt_InfoDes;

	public TextMeshProUGUI roleNameText;

	public TextMeshProUGUI roleRank;

	public Button btn_ShouBangRen;

	public TextMeshProUGUI txt_dingbangren;

	public Image img_ShouBangRen;

	public TextMeshProUGUI txt_BangTitle;

	public ToggleEx[] bangToggleEx;

	public RectTransform bangshouRect;

	public Button bangshouBtn;

	public TextMeshProUGUI bangshouText;

	public RectTransform tips;

	private int curBangIndex = 1;

	public bool bangSelect;

	[SerializeField]
	private GameObject shouBangMask;

	[SerializeField]
	private TextMeshProUGUI txt_shoubangTitle;

	private bool isGz;

	public new void Awake()
	{
		m_ChaKanWeiZhiBtn.onClick.AddListener(OnClickChaKanWeiZhi);
		btn_ShouBangRen.onClick.AddListener(OnShouBangClick);
		bangshouBtn.onClick.AddListener(OnClickBangshou);
		if (!(tipBtn != null))
		{
			return;
		}
		tipBtn.onClick.AddListener(delegate
		{
			if (tips != null)
			{
				tips.SetActivate(!tips.gameObject.activeSelf);
			}
		});
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WeaponRank);
		WorldManager.Instance.FreezeTime();
	}

	private new void OnDisable()
	{
		if (!MainViewSettings.X_Instance.ActiveSelf)
		{
			WorldManager.Instance.UnFreezeTime();
		}
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.WeaponRank);
	}

	public override bool ProcessEscKey()
	{
		OnclickClose();
		return true;
	}

	protected override void OnOpen()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_CanCastSpell = false;
		}
		base.OnOpen();
		gbWuShuang.SetActive(value: false);
		gbShenBing.SetActive(value: false);
		wuShuangToggle.isOn = true;
		shenBingToggle.isOn = false;
		gzToggle.isOn = false;
		hyToggle.isOn = false;
		baiHuaToggle.isOn = false;
		heiBangToggle.isOn = false;
		OnClickRenBang();
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	public void RefreshRewards(bool fromShouBang)
	{
		if (fromShouBang)
		{
			for (int i = 0; i < m_rewardList.Length; i++)
			{
				m_rewardList[i].SetActivate(active: false);
			}
			return;
		}
		NpcRankProptype.mTemplateList.TryGetValue(m_CurrentChaKanWeiZhiRank, out var value);
		if (value.addItem.Length <= 0)
		{
			for (int j = 0; j < m_rewardList.Length; j++)
			{
				m_rewardList[j].SetActivate(active: false);
			}
			return;
		}
		string[] array = value.addItem.Split(";");
		for (int k = 0; k < m_rewardList.Length; k++)
		{
			m_rewardList[k].SetActivate(active: false);
		}
		for (int l = 0; l < array.Length; l++)
		{
			int itemID = int.Parse(array[l].Split("|")[0]);
			int count = int.Parse(array[l].Split("|")[1]);
			AchievementItemPrefab obj = m_rewardList[l];
			obj.OnRefresh(itemID, count);
			obj.SetActivate(active: true);
		}
	}

	public void RefreshRankRewards(bool fromShouBang)
	{
		if (fromShouBang)
		{
			for (int i = 0; i < m_rankRewardList.Length; i++)
			{
				m_rankRewardList[i].SetActivate(active: false);
			}
			return;
		}
		NpcRankProptype.mTemplateList.TryGetValue(m_CurrentChaKanWeiZhiRank, out var value);
		if (value.rankItem.Length <= 0)
		{
			for (int j = 0; j < m_rankRewardList.Length; j++)
			{
				m_rankRewardList[j].SetActivate(active: false);
			}
			return;
		}
		string[] array = value.rankItem.Split(";");
		for (int k = 0; k < m_rankRewardList.Length; k++)
		{
			m_rankRewardList[k].SetActivate(active: false);
		}
		for (int l = 0; l < array.Length; l++)
		{
			int itemID = int.Parse(array[l].Split("|")[0]);
			int count = int.Parse(array[l].Split("|")[1]);
			AchievementItemPrefab obj = m_rankRewardList[l];
			obj.OnRefresh(itemID, count);
			obj.SetActivate(active: true);
		}
	}

	public void BigTitleClick()
	{
		curBangIndex = 1;
		for (int i = 0; i < bangToggleEx.Length; i++)
		{
			bangToggleEx[i].isOn = ((i == curBangIndex - 1) ? true : false);
		}
		bangToggleEx[curBangIndex - 1].onValueChanged.Invoke(arg0: true);
	}

	public void OnClickRenBang()
	{
		curBangIndex = 1;
		OnClickWuShuang();
	}

	public void OnClickDiBang()
	{
		curBangIndex = 2;
		OnClickWuShuang();
	}

	public void OnClickTianBang()
	{
		curBangIndex = 3;
		OnClickWuShuang();
	}

	private void RefreshDingBangRen()
	{
		if (curBangIndex == 3)
		{
			txt_BangTitle.SetLocalText(LocalString.huashan_10);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_XiaYunLuViewRoleListAdapter.Data[0].guid) as NpcEntity;
			txt_dingbangren.SetLocalText(npcEntity.GetNpcName());
		}
		else
		{
			txt_BangTitle.SetLocalText(LocalString.shoubangren);
			NpcEntity shouBangRen = Singleton<XiaYunLuManager>.Instance.GetShouBangRen(curBangIndex);
			txt_dingbangren.SetLocalText(shouBangRen.GetNpcName());
		}
	}

	public void OnClickWuShuang()
	{
		Singleton<XiaYunLuManager>.Instance.RefreshXiaYunBang();
		tips.SetActivate(active: false);
		gbWuShuang.SetActive(value: true);
		gbShenBing.SetActive(value: false);
		gbGzHy.SetActivate(active: false);
		gbBaiHua.SetActivate(active: false);
		m_XiaYunLuViewRoleListAdapter.SetActivate(active: true);
		m_XiaYunLuViewShenBingListAdapter.SetActivate(active: false);
		m_XiaYunLuViewGzHyListAdapter.SetActivate(active: false);
		m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: false);
		RefreshOSAWuShuang();
		RefreshDingBangRen();
		if (Singleton<XiaYunLuManager>.Instance.m_XiaYunLuBang.IndexOf(WorldManager.Instance.m_PlayerEntity.guid) + 1 == 0)
		{
			player_rankTitleText.SetLocalText(LocalString.luobang);
			player_rankText.SetLocalText("");
			player_rankBangTitleText.SetLocalText("");
			return;
		}
		string bangName = Singleton<XiaYunLuManager>.Instance.GetBangName(WorldManager.Instance.m_PlayerEntity.guid);
		player_rankBangTitleText.SetLocalText(LocalString.rank, bangName);
		player_rankTitleText.SetLocalText(LocalString.myrank);
		int npcBangIndexNew = Singleton<XiaYunLuManager>.Instance.GetNpcBangIndexNew(WorldManager.Instance.m_PlayerEntity.guid);
		switch (npcBangIndexNew)
		{
		case 0:
			player_rankText.SetLocalText($"<color=#E0C87D>{npcBangIndexNew.ToString()}</color>");
			break;
		case 1:
			player_rankText.SetLocalText($"<color=#ACB5BE>{npcBangIndexNew.ToString()}</color>");
			break;
		case 2:
			player_rankText.SetLocalText($"<color=#B5A190>{npcBangIndexNew.ToString()}</color>");
			break;
		default:
			player_rankText.SetLocalText($"<color=#CBC6BF>{npcBangIndexNew.ToString()}</color>");
			break;
		}
	}

	public void OnClickShenBing()
	{
		Singleton<XiaYunLuManager>.Instance.RefreshShenBingBang();
		tips.SetActivate(active: false);
		gbWuShuang.SetActive(value: false);
		gbShenBing.SetActive(value: true);
		gbGzHy.SetActivate(active: false);
		gbBaiHua.SetActivate(active: false);
		m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
		m_XiaYunLuViewShenBingListAdapter.SetActivate(active: true);
		m_XiaYunLuViewGzHyListAdapter.SetActivate(active: false);
		m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: false);
		RefreshOSAShenBing();
	}

	public void OnClickBaoQi()
	{
		Singleton<XiaYunLuManager>.Instance.RefreshShenBingBang();
		gbWuShuang.SetActive(value: false);
		gbShenBing.SetActive(value: true);
		m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
		m_XiaYunLuViewShenBingListAdapter.SetActivate(active: true);
		RefreshOSABaoQi();
	}

	public void OnClickBaiHua()
	{
		if (baiHuaToggle.isOn)
		{
			tips.SetActivate(active: false);
			gbWuShuang.SetActive(value: false);
			gbShenBing.SetActive(value: false);
			gbGzHy.SetActivate(active: false);
			gbBaiHua.SetActivate(active: true);
			m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
			m_XiaYunLuViewShenBingListAdapter.SetActivate(active: false);
			m_XiaYunLuViewGzHyListAdapter.SetActivate(active: false);
			m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: true);
			RefreshBaiHua();
		}
	}

	public void OnClickHeiBang()
	{
		if (heiBangToggle.isOn)
		{
			tips.SetActivate(active: false);
			gbWuShuang.SetActive(value: false);
			gbShenBing.SetActive(value: false);
			gbGzHy.SetActivate(active: false);
			gbBaiHua.SetActivate(active: true);
			m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
			m_XiaYunLuViewShenBingListAdapter.SetActivate(active: false);
			m_XiaYunLuViewGzHyListAdapter.SetActivate(active: false);
			m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: true);
			RefreshHeiBang();
		}
	}

	public void OnClickGongZi()
	{
		if (gzToggle.isOn)
		{
			tips.SetActivate(active: false);
			gbWuShuang.SetActive(value: false);
			gbShenBing.SetActive(value: false);
			gbGzHy.SetActive(value: true);
			m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
			m_XiaYunLuViewShenBingListAdapter.SetActivate(active: false);
			m_XiaYunLuViewGzHyListAdapter.SetActivate(active: true);
			m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: false);
			RefreshOSAGzHy(isGz: true);
			isGz = true;
		}
	}

	public void OnClickHongYan()
	{
		if (hyToggle.isOn)
		{
			tips.SetActivate(active: false);
			gbWuShuang.SetActive(value: false);
			gbShenBing.SetActive(value: false);
			gbGzHy.SetActive(value: true);
			m_XiaYunLuViewRoleListAdapter.SetActivate(active: false);
			m_XiaYunLuViewShenBingListAdapter.SetActivate(active: false);
			m_XiaYunLuViewGzHyListAdapter.SetActivate(active: true);
			m_XiaYunLuViewBaiHuaListAdapter.SetActivate(active: false);
			RefreshOSAGzHy(isGz: false);
			isGz = false;
		}
	}

	private void RefreshOSAWuShuang()
	{
		int num = 100;
		int num2 = 0;
		List<XiaYunLuViewRoleListItemModel> list = new List<XiaYunLuViewRoleListItemModel>();
		if (curBangIndex == 1)
		{
			num2 = 30;
			num = Singleton<XiaYunLuManager>.Instance.m_XiaYunLuBang.Count;
		}
		else if (curBangIndex == 2)
		{
			num2 = 10;
			num = 30;
		}
		else
		{
			num2 = 0;
			num = 10;
		}
		for (int i = num2; i < num; i++)
		{
			XiaYunLuViewRoleListItemModel xiaYunLuViewRoleListItemModel = new XiaYunLuViewRoleListItemModel();
			xiaYunLuViewRoleListItemModel.guid = Singleton<XiaYunLuManager>.Instance.m_XiaYunLuBang[i];
			xiaYunLuViewRoleListItemModel.rankNum = i + 1;
			list.Add(xiaYunLuViewRoleListItemModel);
		}
		if (list.Count > 0)
		{
			m_XiaYunLuViewRoleListAdapter.SetItems(list);
			m_XiaYunLuViewRoleListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewRoleListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewRoleListAdapter;
				componentInParent.OnFocus();
			}
		}
	}

	private void RefreshOSAShenBing()
	{
		List<XiaYunLuViewShenBingListItemModel> list = new List<XiaYunLuViewShenBingListItemModel>();
		foreach (ItemShenBing item in Singleton<XiaYunLuManager>.Instance.m_ShenBingIdBang[0])
		{
			list.Add(new XiaYunLuViewShenBingListItemModel
			{
				shenBingId = item.equipId,
				rankNum = item.rank
			});
		}
		if (list.Count > 0)
		{
			m_XiaYunLuViewShenBingListAdapter.SetItems(list);
			m_XiaYunLuViewShenBingListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewShenBingListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewShenBingListAdapter;
				componentInParent.OnFocus();
			}
		}
	}

	private void RefreshOSABaoQi()
	{
		List<XiaYunLuViewShenBingListItemModel> list = new List<XiaYunLuViewShenBingListItemModel>();
		foreach (ItemShenBing item in Singleton<XiaYunLuManager>.Instance.m_ShenBingIdBang[1])
		{
			list.Add(new XiaYunLuViewShenBingListItemModel
			{
				shenBingId = item.equipId,
				rankNum = item.rank
			});
		}
		if (list.Count > 0)
		{
			m_XiaYunLuViewShenBingListAdapter.SetItems(list);
			m_XiaYunLuViewShenBingListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewShenBingListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewShenBingListAdapter;
				componentInParent.OnFocus();
			}
		}
	}

	private void RefreshBaiHua()
	{
		List<NpcRankProptype> list = (from e in NpcRankProptype.mTemplateList
			where e.Key > 60 && e.Key <= 90
			select e.Value).ToList();
		if (list.Count > 0)
		{
			List<XiaYunLuViewBaiHuaListItemModel> items = list.Select((NpcRankProptype e) => new XiaYunLuViewBaiHuaListItemModel(e.npcId)).ToList();
			m_XiaYunLuViewBaiHuaListAdapter.SetItems(items);
			m_XiaYunLuViewBaiHuaListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewBaiHuaListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewBaiHuaListAdapter;
				componentInParent.OnFocus();
			}
		}
	}

	private void RefreshHeiBang()
	{
		List<NpcRankProptype> list = (from e in NpcRankProptype.mTemplateList
			where e.Key > 90 && e.Key <= 120
			select e.Value).ToList();
		if (list.Count > 0)
		{
			List<XiaYunLuViewBaiHuaListItemModel> items = list.Select((NpcRankProptype e) => new XiaYunLuViewBaiHuaListItemModel(e.npcId)).ToList();
			m_XiaYunLuViewBaiHuaListAdapter.SetItems(items);
			m_XiaYunLuViewBaiHuaListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewBaiHuaListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewBaiHuaListAdapter;
				componentInParent.OnFocus();
			}
		}
	}

	private void RefreshOSAGzHy(bool isGz)
	{
		if (WorldManager.Instance.m_PlayerEntity.IsMale() == isGz)
		{
			bangshouRect.SetActivate(active: true);
			player_mingwangTitleText.SetActivate(active: true);
		}
		else
		{
			bangshouRect.SetActivate(active: false);
			player_mingwangTitleText.SetActivate(active: false);
		}
		List<XiaYunLuViewGzHyListItemModel> list = new List<XiaYunLuViewGzHyListItemModel>();
		List<long> list2 = Singleton<XiaYunLuManager>.Instance.RefreshShenWangBang(isGz);
		if (list2.Count > 0)
		{
			bangshouRect.SetActivate(active: true);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(list2[0]) as NpcEntity;
			bangshouText.SetLocalText(npcEntity.GetNpcName());
		}
		else
		{
			bangshouRect.SetActivate(active: false);
		}
		for (int i = 1; i < 10; i++)
		{
			XiaYunLuViewGzHyListItemModel xiaYunLuViewGzHyListItemModel = new XiaYunLuViewGzHyListItemModel();
			if (i < list2.Count)
			{
				xiaYunLuViewGzHyListItemModel.guid = list2[i];
			}
			else
			{
				xiaYunLuViewGzHyListItemModel.guid = -1L;
			}
			list.Add(xiaYunLuViewGzHyListItemModel);
		}
		if (list.Count > 0)
		{
			m_XiaYunLuViewGzHyListAdapter.SetItems(list);
			m_XiaYunLuViewGzHyListAdapter.AutoSelectFirst();
			SelectablePanel componentInParent = m_XiaYunLuViewGzHyListAdapter.GetComponentInParent<SelectablePanel>();
			if (componentInParent != null)
			{
				componentInParent.ReCalcSelectables();
				componentInParent.CurrentSelection(null);
				componentInParent.FirstSelectable = m_XiaYunLuViewGzHyListAdapter;
				componentInParent.OnFocus();
			}
		}
		player_mingwangText.SetLocalText($"{WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang)}");
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_XIAYUNLUVIEW;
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
		return base.SafeClose();
	}

	private int GetCostMoney(int rankNum)
	{
		int num = 0;
		switch (rankNum)
		{
		case 1:
			return 5000;
		case 2:
			return 4000;
		case 3:
			return 3000;
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
			return 2500;
		default:
			if (rankNum >= 11 && rankNum <= 30)
			{
				return 2000;
			}
			if (rankNum >= 31 && rankNum <= 50)
			{
				return 1500;
			}
			if (rankNum >= 51 && rankNum <= 70)
			{
				return 1000;
			}
			return 500;
		}
	}

	private void CheckShouBangTitle()
	{
		shouBangMask.SetActivate(active: true);
		int forcePlayerRank = Singleton<XiaYunLuManager>.Instance.m_ForcePlayerRank;
		if (curBangIndex == 1)
		{
			if (forcePlayerRank < 0 || forcePlayerRank > 31)
			{
				txt_shoubangTitle.SetLocalText(LocalString.bangtip);
			}
			else
			{
				shouBangMask.SetActivate(active: false);
			}
		}
		else if (curBangIndex == 2)
		{
			if (forcePlayerRank < 0 || forcePlayerRank > 11)
			{
				txt_shoubangTitle.SetLocalText(LocalString.bangtip2);
			}
			else
			{
				shouBangMask.SetActivate(active: false);
			}
		}
	}

	private void OnShouBangClick()
	{
		bangSelect = true;
		shouBangMask.SetActivate(active: false);
		if (curBangIndex == 3)
		{
			m_XiaYunLuViewRoleListAdapter.AutoSelectFirst();
			img_ShouBangRen.SetActivate(active: true);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_XiaYunLuViewRoleListAdapter.Data[0].guid) as NpcEntity;
			OnClickBtnInfoWuShuang(npcEntity.guid, 1);
		}
		else
		{
			m_XiaYunLuViewRoleListAdapter.AutoSelectFirst();
			NpcEntity shouBangRen = Singleton<XiaYunLuManager>.Instance.GetShouBangRen(curBangIndex);
			img_ShouBangRen.SetActivate(active: true);
			OnClickBtnInfoWuShuang(shouBangRen.guid, -1);
			CheckShouBangTitle();
		}
	}

	public void OnClickBangshou()
	{
		List<long> list = Singleton<XiaYunLuManager>.Instance.RefreshShenWangBang(isGz);
		if (list.Count > 0)
		{
			if (WorldManager.Instance.GetEntity(list[0]) as NpcEntity == WorldManager.Instance.m_PlayerEntity)
			{
				OnClickBtnInfoGzHy(list[0], WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.WeiWang));
			}
			else
			{
				OnClickBtnInfoGzHy(list[0], Npc_Mingwangbang.GetDataByGender(isGz)[list[0]].mingwang);
			}
		}
	}

	public void OnClickBtnInfoWuShuang(long guid, int rankNum)
	{
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title").SetActivate(active: true);
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title (1)").SetActivate(active: true);
		roleInfo.SetActivate(active: true);
		shenBingInfo.SetActivate(active: false);
		shouBangMask.SetActivate(active: false);
		if (rankNum != -1 && !bangSelect)
		{
			img_ShouBangRen.SetActivate(active: false);
		}
		bool fromShouBang = false;
		if (rankNum < 0)
		{
			fromShouBang = true;
		}
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			curSeletedNpcEntity = npcEntity;
			if (roleRank != null)
			{
				roleRank.SetLocalText(rankNum.ToString());
				roleRank.transform.parent.SetActivate(rankNum > 0);
			}
			rankNum = Singleton<XiaYunLuManager>.Instance.GetNpcBangIndex(guid) + 1;
			curRankNumWuShuang = rankNum;
			m_CurrentChaKanWeiZhiRank = rankNum;
			if (npcEntity.guid == PlayerController.Instance.guid)
			{
				PlayerPrototype playerInfoById = PlayerPrototype.GetPlayerInfoById(WorldManager.Instance.m_CharacterLine);
				txt_InfoDes.SetLocalText(Stringlang.GetStr(playerInfoById.des));
			}
			else
			{
				txt_InfoDes.SetLocalText(npcEntity.NpcIntroduce_NOS);
			}
			if (roleNameText != null)
			{
				roleNameText.SetLocalText(npcEntity.GetNpcName());
			}
			string iconName = (WorldManager.Instance.IsPlayer(guid) ? npcEntity.guid.ToString() : npcEntity.GetHeadIcon().ToString());
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			if (iconSprite != null)
			{
				roleIcon.sprite = iconSprite;
			}
			int costMoney = GetCostMoney(rankNum);
			costMoneyText.SetLocalText(costMoney.ToString());
			ExUtils.SetUIGray(btnChaKanRoleInfo.gameObject, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < costMoney);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			int num = 0;
			NpcRankProptype npcRankProptype = (from e in NpcRankProptype.mTemplateList
				select e.Value into e
				where e.rank == rankNum
				select e).FirstOrDefault();
			if (npcRankProptype != null)
			{
				num = npcRankProptype.chaKanWeiZhiCostMoney;
			}
			m_CurrentChaKanWeiZhiCostMoney = num;
			if (num > 0)
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetLocalText(num.ToString());
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: true);
				ExUtils.SetUIGray(m_ChaKanWeiZhiBtn.gameObject, attriResult < num);
				m_ChaKanWeiZhiBtn.interactable = attriResult >= num;
			}
			else
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: false);
			}
			RefreshRewards(fromShouBang);
			RefreshRankRewards(fromShouBang);
		}
	}

	public void OnClickChaKanRoleInfo()
	{
		if (curSeletedNpcEntity != null)
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(curSeletedNpcEntity);
			int costMoney = GetCostMoney(curRankNumWuShuang);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -costMoney);
		}
	}

	public void OnClickChaKanWeiZhi()
	{
		if (curSeletedNpcEntity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -m_CurrentChaKanWeiZhiCostMoney);
			MailManager mailManager = WorldManager.Instance.m_PlayerEntity.m_MailManager;
			string npcName = curSeletedNpcEntity.GetNpcName();
			Vector3 savePos = curSeletedNpcEntity.savePos;
			string text = MapManager.Instance.GetPosAreaName(savePos);
			MapManager.Instance.GetPosAreaNameId(savePos);
			if (!string.IsNullOrEmpty(text))
			{
				text = "（" + text + "）";
			}
			string str = Stringlang.GetStr(curSeletedNpcEntity.titleId);
			int npcBangIndexNew = Singleton<XiaYunLuManager>.Instance.GetNpcBangIndexNew(curSeletedNpcEntity.guid);
			string bangName = Singleton<XiaYunLuManager>.Instance.GetBangName(curSeletedNpcEntity.guid);
			string text2 = "";
			text2 = (curSeletedNpcEntity.isActive ? string.Format(LocalString.position, str, npcName, text, (int)savePos.x, (int)savePos.z) : string.Format(LocalString.position2, str, npcName, text, (int)savePos.x, (int)savePos.z));
			if (npcBangIndexNew > 0)
			{
				text2 = string.Format(LocalString.rank2, bangName, npcBangIndexNew) + text2;
			}
			List<long> mailContentNew = new List<long> { 0L, curSeletedNpcEntity.guid };
			mailManager.AddMail(34866L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_QINGBAO, 0, text2, 0, 0f, null, mailContentNew);
		}
	}

	public void OnClickBtnInfoShenBing(int shenBingId, int rankNum)
	{
		roleInfo.SetActivate(active: false);
		shenBingInfo.SetActivate(active: true);
		ItemShenBing info = ItemShenBing.GetInfo(shenBingId);
		if (info == null || ItemEquip.GetEntry(info.equipId) == null)
		{
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(info.equipId);
		if (itemPrototype != null)
		{
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			if (iconSprite != null)
			{
				shenBingIcon.sprite = iconSprite;
			}
			equipDescText.SetLocalText(ItemPrototype.GetBaseDescStr(info.equipId));
			if (equipNameText != null)
			{
				equipNameText.SetLocalText(ItemPrototype.GetNameStr(info.equipId));
			}
		}
	}

	public void OnClickBtnInfoGzHy(long guid, int rankNum)
	{
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title").SetActivate(active: true);
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title (1)").SetActivate(active: true);
		roleInfo.SetActivate(active: true);
		shenBingInfo.SetActivate(active: false);
		if (roleRank != null)
		{
			roleRank.transform.parent.SetActivate(active: false);
		}
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			curSeletedNpcEntity = npcEntity;
			if (npcEntity.guid == PlayerController.Instance.guid)
			{
				PlayerPrototype playerInfoById = PlayerPrototype.GetPlayerInfoById(WorldManager.Instance.m_CharacterLine);
				txt_InfoDes.SetLocalText(Stringlang.GetStr(playerInfoById.des));
			}
			else
			{
				txt_InfoDes.SetLocalText(npcEntity.NpcIntroduce_NOS);
			}
			if (roleNameText != null)
			{
				roleNameText.SetLocalText(npcEntity.GetNpcName());
			}
			string iconName = (WorldManager.Instance.IsPlayer(guid) ? npcEntity.guid.ToString() : npcEntity.GetHeadIcon().ToString());
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			if (iconSprite != null)
			{
				roleIcon.sprite = iconSprite;
			}
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			int num = 0;
			Npc_Mingwangbang npc_Mingwangbang = (from e in Npc_Mingwangbang.mTemplateList
				select e.Value into e
				where e.npcid == guid
				select e).FirstOrDefault();
			if (npc_Mingwangbang != null)
			{
				num = npc_Mingwangbang.chakanCostMoney;
			}
			m_CurrentChaKanWeiZhiCostMoney = num;
			if (num > 0)
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetLocalText(num.ToString());
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: true);
				ExUtils.SetUIGray(m_ChaKanWeiZhiBtn.gameObject, attriResult < num);
				m_ChaKanWeiZhiBtn.interactable = attriResult >= num;
			}
			else
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: false);
			}
		}
	}

	public void OnClickBtnBaiHua(long guid, int rankNum)
	{
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title").SetActivate(active: false);
		roleInfo.transform.FindChildCustom<TextMeshProUGUI>("title (1)").SetActivate(active: false);
		roleInfo.SetActivate(active: true);
		shenBingInfo.SetActivate(active: false);
		shouBangMask.SetActivate(active: false);
		_ = rankNum;
		_ = 0;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		roleInfo.SetActivate(npcEntity != null);
		if (npcEntity != null)
		{
			curSeletedNpcEntity = npcEntity;
			if (roleRank != null)
			{
				roleRank.SetLocalText(rankNum.ToString());
				roleRank.transform.parent.SetActivate(active: false);
			}
			txt_InfoDes.SetLocalText(npcEntity.NpcIntroduce_NOS);
			if (roleNameText != null)
			{
				roleNameText.SetLocalText(npcEntity.GetNpcName());
			}
			string iconName = (WorldManager.Instance.IsPlayer(guid) ? npcEntity.guid.ToString() : npcEntity.GetHeadIcon().ToString());
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
			if (iconSprite != null)
			{
				roleIcon.sprite = iconSprite;
			}
			int costMoney = GetCostMoney(rankNum);
			costMoneyText.SetLocalText(costMoney.ToString());
			ExUtils.SetUIGray(btnChaKanRoleInfo.gameObject, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) < costMoney);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			int num = 0;
			NpcRankProptype npcRankProptype = (from e in NpcRankProptype.mTemplateList
				select e.Value into e
				where e.rank == rankNum + 60
				select e).FirstOrDefault();
			m_CurrentChaKanWeiZhiRank = rankNum + 60;
			if (npcRankProptype != null)
			{
				num = npcRankProptype.chaKanWeiZhiCostMoney;
			}
			m_CurrentChaKanWeiZhiCostMoney = num;
			if (num > 0)
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: true);
				m_ChaKanWeiZhiBtnCostMoneyText.SetLocalText(num.ToString());
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: true);
				ExUtils.SetUIGray(m_ChaKanWeiZhiBtn.gameObject, attriResult < num);
				m_ChaKanWeiZhiBtn.interactable = attriResult >= num;
			}
			else
			{
				m_ChaKanWeiZhiBtn.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyText.SetActivate(active: false);
				m_ChaKanWeiZhiBtnCostMoneyIcon.SetActivate(active: false);
			}
			RefreshRewards(fromShouBang: false);
			RefreshRankRewards(fromShouBang: false);
		}
	}

	private void SetChenghao(string chenghao)
	{
		string key;
		if (string.IsNullOrEmpty(chenghao) || chenghao.Length > 7)
		{
			Tools.ShowItemUsedPop(LocalString.lengthtoolong);
		}
		else if (KeywordFilter.CanPass(chenghao, out key))
		{
			WorldManager.Instance.m_PlayerEntity.xiayunluChenghao = chenghao;
		}
	}
}
