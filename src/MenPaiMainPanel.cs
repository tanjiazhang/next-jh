using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MenPaiMainPanel : MonoBehaviour
{
	[SerializeField]
	private MenPaiBuildTitleGroup panel_BuildTitle;

	[Space]
	[SerializeField]
	private Button btn_Quest;

	[SerializeField]
	private RectTransform rect_QuestArrow;

	[SerializeField]
	private RectTransform rect_QuestPanel;

	[SerializeField]
	private MenPaiQuestAdapter adapter_Quest;

	[SerializeField]
	private MenPaiQuestInfoPanel panel_QuestInfo;

	[Space]
	[SerializeField]
	private Button btn_Resource;

	[SerializeField]
	private RectTransform rect_ResArrow;

	[Space]
	[SerializeField]
	private Button btn_Build;

	[SerializeField]
	private Button btn_Worker;

	[SerializeField]
	private Button btn_Event;

	[SerializeField]
	private Button btn_Leave;

	[SerializeField]
	private Button btn_Close;

	[Space]
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	private MenPaiView BaseView;

	private bool m_IsQuestShow = true;

	private MenPaiQuestPrefab m_SelectQuestItem;

	private bool m_IsResourceShow = true;

	private Dictionary<MenPaiAttriType, MenPaiAttriPrefab> m_AttriItemDict = new Dictionary<MenPaiAttriType, MenPaiAttriPrefab>();

	public MenPaiQuest SelectQuest
	{
		get
		{
			if (!(m_SelectQuestItem == null))
			{
				return m_SelectQuestItem.QuestData;
			}
			return null;
		}
	}

	public bool ShowQuest => m_IsQuestShow;

	private void Awake()
	{
		btn_Quest.onClick.AddListener(OnButtonQuestClick);
		btn_Resource.onClick.AddListener(OnButtonResourceClick);
		btn_Build.onClick.AddListener(OnButtonBuildClick);
		btn_Worker.onClick.AddListener(OnButtonWorkClick);
		btn_Event.onClick.AddListener(OnButtonEventClick);
		btn_Leave.onClick.AddListener(OnButtonLeaveClick);
		btn_Close.onClick.AddListener(OnButtonCloseClick);
	}

	public void OpenPanel()
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
			PointerInOutComponnet orAddComponent = adapter_Quest.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				BaseView.SetBuildScrollState(enable: false);
			};
			orAddComponent.On_MouseOut = delegate
			{
				BaseView.SetBuildScrollState(enable: true);
			};
		}
		base.gameObject.SetActivate(active: true);
		btn_Leave.SetActivate(BaseView.IsZhangMen);
		txt_Name.SetLocalText(MenPaiView.MenPaiEntity.m_MenPaiProptype.name);
		txt_Des.SetLocalText(Stringlang.GetStr(MenPaiView.MenPaiEntity.m_MenPaiProptype.des));
		panel_BuildTitle.OpenPanel();
		InitQuestPanel();
		InitResource();
		BaseView.SetBuildScrollState(enable: true);
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	public void RefreshBuildTitle()
	{
		panel_BuildTitle.RefreshTitle();
	}

	public void OnQuestItemClick(MenPaiQuestPrefab item)
	{
		m_SelectQuestItem?.ChangeSelectState(isSelect: false);
		m_SelectQuestItem = item;
		m_SelectQuestItem.ChangeSelectState(isSelect: true);
		panel_QuestInfo.OpenPanel(item.QuestData);
	}

	private void InitQuestPanel()
	{
		if (!BaseView.IsZhangMen)
		{
			rect_QuestPanel.SetActivate(active: false);
		}
		else
		{
			RefreshQuestPanelState();
		}
	}

	private void OnButtonQuestClick()
	{
		m_IsQuestShow = !m_IsQuestShow;
		RefreshQuestPanelState();
	}

	private void RefreshQuestPanelState()
	{
		rect_QuestArrow.transform.localEulerAngles = Vector3.forward * (m_IsQuestShow ? 180 : 0);
		adapter_Quest.SetActivate(m_IsQuestShow);
		panel_QuestInfo.ClosePanel();
		if (m_IsQuestShow)
		{
			RefreshQuestInfo();
		}
	}

	public void RefreshQuestInfo()
	{
		BaseView.CheckRemoveQuest();
		List<MenPaiQuest> list = new List<MenPaiQuest>();
		list.AddRange(BaseView.GetQuestByGroup(MenPaiQuestGroupType.纳贤));
		list.AddRange(BaseView.GetQuestByGroup(MenPaiQuestGroupType.发展));
		list.AddRange(BaseView.GetQuestByGroup(MenPaiQuestGroupType.天工));
		List<MenPaiQuestAdapterModle> items = list.Select((MenPaiQuest e) => new MenPaiQuestAdapterModle(e)).ToList();
		adapter_Quest.SetItems(items);
	}

	private void InitResource()
	{
		if (m_AttriItemDict.Count == 0)
		{
			MenPaiAttriPrefab[] componentsInChildren = GetComponentsInChildren<MenPaiAttriPrefab>();
			foreach (MenPaiAttriPrefab menPaiAttriPrefab in componentsInChildren)
			{
				if (!m_AttriItemDict.ContainsKey(menPaiAttriPrefab._Type))
				{
					m_AttriItemDict.Add(menPaiAttriPrefab._Type, menPaiAttriPrefab);
				}
			}
		}
		RefreshResourceState();
		RefreshAllAttri();
	}

	private void OnButtonResourceClick()
	{
		m_IsResourceShow = !m_IsResourceShow;
		RefreshResourceState();
	}

	private void RefreshResourceState()
	{
		rect_ResArrow.transform.localEulerAngles = Vector3.forward * (m_IsResourceShow ? 180 : 0);
		foreach (KeyValuePair<MenPaiAttriType, MenPaiAttriPrefab> item in m_AttriItemDict)
		{
			item.Value.ShowOrHideAttriItem(m_IsResourceShow);
		}
	}

	public void RefreshAllAttri()
	{
		foreach (KeyValuePair<MenPaiAttriType, MenPaiAttriPrefab> item in m_AttriItemDict)
		{
			item.Value.Init();
		}
	}

	public void RefreshAttri(MenPaiAttriType type)
	{
		if (m_AttriItemDict.ContainsKey(type))
		{
			m_AttriItemDict[type].Refresh();
		}
	}

	private void OnButtonBuildClick()
	{
		BaseView.EnterBuildView();
	}

	private void OnButtonWorkClick()
	{
		if (!BaseView.IsZhangMen)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.zhangmenlock);
		}
		else
		{
			BaseView.ShowWorkPanel();
		}
	}

	private void OnButtonEventClick()
	{
		BaseView.ShowEventRecordPanel();
	}

	private void OnButtonLeaveClick()
	{
		MessageBox.Instance.Show(LocalString.leavemenpai, delegate
		{
			BaseView.OnPlayerLeaveMenPai();
		});
	}

	private void OnButtonCloseClick()
	{
		BaseView.OnClickClose();
	}
}
