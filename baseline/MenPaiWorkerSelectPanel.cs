using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiWorkerSelectPanel : MonoBehaviour
{
	[SerializeField]
	private Button btn_Mask;

	[Space]
	[SerializeField]
	private GameObject go_Toggle;

	[SerializeField]
	private Toggle toggle_Self;

	[SerializeField]
	private Toggle toggle_Other;

	[SerializeField]
	private Color[] color_ToggleFont;

	[SerializeField]
	private MenPaiWorkerSelectAdapter adapter;

	[Space]
	[SerializeField]
	private RectTransform rect_Option;

	[SerializeField]
	private Button btn_HideOption;

	[SerializeField]
	private Button btn_Info;

	[SerializeField]
	private Button btn_Revert;

	[SerializeField]
	private Button btn_Assign;

	[SerializeField]
	private Button btn_Expel;

	private MenPaiView BaseView;

	private bool m_ByWorkPanel;

	private bool m_SelfMenPai;

	private MenPaiWorkerSelectItem m_SelectItem;

	public long SelectNpcId
	{
		get
		{
			if (!(m_SelectItem == null))
			{
				return m_SelectItem.NpcId;
			}
			return 0L;
		}
	}

	public bool ShowJobTitle { get; private set; }

	private void Awake()
	{
		btn_Mask.onClick.AddListener(ClosePanel);
		adapter.onScrollValueChanged.AddListener(OnScrollValueChanged);
		toggle_Self.onValueChanged.AddListener(OnToggleSelfValueChanged);
		toggle_Other.onValueChanged.AddListener(OnToggleOtherValueChanged);
		btn_HideOption.onClick.AddListener(OnButtonHideOptionClick);
		btn_Info.onClick.AddListener(OnButtonInfoClick);
		btn_Revert.onClick.AddListener(OnButtonRevertClick);
		btn_Assign.onClick.AddListener(OnButtonAssignClick);
		btn_Expel.onClick.AddListener(OnButtonExpelClick);
	}

	public void OpenPanel(bool byWorkPanel, long npcId = 0L)
	{
		if (BaseView == null)
		{
			BaseView = GetComponentInParent<MenPaiView>();
		}
		base.gameObject.SetActivate(active: true);
		m_ByWorkPanel = byWorkPanel;
		CancelItemSelect();
		go_Toggle.SetActive(value: false);
		ShowJobTitle = false;
		if (byWorkPanel)
		{
			if (BaseView.HaveSubMenPai())
			{
				go_Toggle.SetActive(value: true);
			}
			toggle_Self.isOn = true;
			OnToggleSelfValueChanged(isOn: true);
		}
		else
		{
			List<long> workers = BaseView.GetWorkers(canUse: true);
			RefreshAdapter(workers);
		}
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private void OnScrollValueChanged()
	{
		if (!(m_SelectItem == null))
		{
			CancelItemSelect();
		}
	}

	private void OnToggleSelfValueChanged(bool isOn)
	{
		toggle_Self.GetComponentInChildren<TextMeshProUGUI>().color = color_ToggleFont[isOn ? 1 : 0];
		if (isOn)
		{
			m_SelfMenPai = true;
			ShowJobTitle = true;
			List<long> workers = BaseView.GetWorkers(canUse: false);
			RefreshAdapter(workers);
		}
	}

	private void OnToggleOtherValueChanged(bool isOn)
	{
		toggle_Other.GetComponentInChildren<TextMeshProUGUI>().color = color_ToggleFont[isOn ? 1 : 0];
		if (isOn)
		{
			m_SelfMenPai = false;
			ShowJobTitle = false;
			List<long> otherMenPaiWorkers = BaseView.GetOtherMenPaiWorkers();
			RefreshAdapter(otherMenPaiWorkers);
		}
	}

	private void OnButtonHideOptionClick()
	{
		CancelItemSelect();
	}

	private void OnButtonInfoClick()
	{
		if (!(m_SelectItem == null))
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(m_SelectItem.Npc);
		}
	}

	private void OnButtonRevertClick()
	{
		BaseView.RevertWorker(SelectNpcId);
		m_SelectItem.RefreshJobTitle();
		CancelItemSelect();
	}

	private void OnButtonAssignClick()
	{
		if (m_ByWorkPanel)
		{
			BaseView.NpcJoinWork(SelectNpcId);
		}
		else
		{
			BaseView.FangTangNpcJoinWork(SelectNpcId);
		}
		ClosePanel();
	}

	private void OnButtonExpelClick()
	{
		if (m_SelfMenPai && MenPaiView.MenPaiEntity.CheckNpcIsInSoldierTeam(SelectNpcId))
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.npcinsoldierteam);
			return;
		}
		BaseView.OnNpcLeaveMenPai(SelectNpcId);
		CancelItemSelect();
		List<long> list = new List<long>();
		list = ((!m_SelfMenPai) ? BaseView.GetOtherMenPaiWorkers() : BaseView.GetWorkers(canUse: false));
		RefreshAdapter(list);
	}

	private void CancelItemSelect()
	{
		m_SelectItem?.ChangeItemSelectState(isSelect: false);
		m_SelectItem = null;
		rect_Option.SetActivate(active: false);
	}

	private void RefreshAdapter(List<long> npcList)
	{
		CancelItemSelect();
		List<MenPaiWorkerSelectItemModel> list = new List<MenPaiWorkerSelectItemModel>();
		foreach (long npc in npcList)
		{
			list.Add(new MenPaiWorkerSelectItemModel(npc));
		}
		adapter.SetItems(list);
	}

	public void OnItemClick(MenPaiWorkerSelectItem item)
	{
		m_SelectItem?.ChangeItemSelectState(isSelect: false);
		m_SelectItem = item;
		m_SelectItem.ChangeItemSelectState(isSelect: true);
		rect_Option.SetActivate(active: true);
		Vector3 vector = AppGame.WorldToScreenPoint(item.transform.position);
		AppGame.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), vector, out var localPoint);
		rect_Option.anchoredPosition = new Vector2(localPoint.x + 50f, localPoint.y + 50f);
		Tools.SetUIInScreen(rect_Option);
		bool flag = item.WorkType != MenPaiWorkType.未分配;
		btn_Revert.SetActivate(m_ByWorkPanel && flag);
		btn_Expel.SetActivate(m_ByWorkPanel && !flag);
	}
}
