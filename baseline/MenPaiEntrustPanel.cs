using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiEntrustPanel : MonoBehaviour
{
	public MenPaiEntrustAdapter m_Adapter;

	public Image img_Icon;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Job;

	public TextMeshProUGUI txt_Level;

	public TextMeshProUGUI txt_PingFen;

	public Image img_Level;

	public string[] str_Level;

	public Sprite[] sp_Level;

	public Button btn_Close;

	public Button btn_Get;

	public MenPaiFengLuItem m_Prefab;

	public RectTransform m_Content;

	public List<MenPaiFengLuItem> fengluItemList;

	private MenPaiView BaseView;

	public PlayerEntity player => WorldManager.Instance.m_PlayerEntity;

	public MenPaiEntity menpai => player.GetMenPai();

	public MenPaiFengLuPrototype protype => MenPaiFengLuPrototype.GetCurFengLuByPlayerLevel();

	private void Awake()
	{
		btn_Close.onClick.AddListener(OnButtonCloseClick);
		btn_Get.onClick.AddListener(GetRewards);
		m_Prefab.SetActivate(active: false);
		for (int i = 0; i < 5; i++)
		{
			MenPaiFengLuItem item = Object.Instantiate(m_Prefab, m_Content);
			fengluItemList.Add(item);
		}
		HideAllItem();
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		BaseView.SetBuildScrollState(enable: false);
		base.gameObject.SetActivate(active: true);
		RefreshPanel();
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
		if (BaseView != null)
		{
			BaseView.SetBuildScrollState(enable: true);
		}
	}

	private void OnButtonCloseClick()
	{
		ClosePanel();
		BaseView.OnSubPanelClose();
	}

	public bool ProcessEscKey()
	{
		OnButtonCloseClick();
		return true;
	}

	public void RefreshPanel()
	{
		OnRefreshPlayerInfo();
		RefreshItemList();
		RefreshFengLu();
	}

	public void HideAllItem()
	{
		for (int i = 0; i < fengluItemList.Count; i++)
		{
			fengluItemList[i].SetActivate(active: false);
		}
	}

	public void RefreshFengLu()
	{
		HideAllItem();
		List<MenPaiFengLuRewardsInfo> rewards = protype.GetRewards();
		for (int i = 0; i < rewards.Count; i++)
		{
			fengluItemList[i].OnInit(rewards[i]);
		}
	}

	public void RefreshItemList()
	{
		List<MenPaiEntrustAdapterModle> items = (from e in MenPaiEntrustPrototype.GetInfoListByType(player.GetMenPai().GetNpcMenPaiMenType(player.guid))
			where EntrustEventPrototype.GetInfoById(e.entrust) != null
			select new MenPaiEntrustAdapterModle(e)).ToList();
		m_Adapter.SetItems(items);
	}

	public void OnRefreshPlayerInfo()
	{
		string iconName = $"{player.modelClothesId}";
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		img_Icon.sprite = iconSprite;
		txt_Name.SetLocalText(player.GetNpcName());
		txt_Job.SetLocalText(LocalStringArray.menpaiNameList[(int)player.GetMenPai().GetNpcMenPaiMenType(player.guid)]);
		img_Level.sprite = sp_Level[protype.level];
		txt_Level.SetLocalText(str_Level[protype.level]);
		txt_PingFen.SetLocalText(menpai.entrustPingFen.ToString());
	}

	public void GetRewards()
	{
		MenPaiFengLuPrototype curFengLuByPlayerLevel = MenPaiFengLuPrototype.GetCurFengLuByPlayerLevel();
		menpai.RefreshEntrust();
		List<MenPaiFengLuRewardsInfo> rewards = curFengLuByPlayerLevel.GetRewards();
		for (int i = 0; i < rewards.Count; i++)
		{
			MenPaiFengLuRewardsInfo menPaiFengLuRewardsInfo = rewards[i];
			player.m_itemStorage.CreateAndAddByItemId(menPaiFengLuRewardsInfo.itemId, menPaiFengLuRewardsInfo.count);
		}
		RefreshPanel();
	}
}
