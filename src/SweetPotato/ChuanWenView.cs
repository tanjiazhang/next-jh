using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChuanWenView : Form
{
	private Button closebtn;

	private Button maskClose;

	private Transform btngroup;

	private Toggle allBtn;

	private Toggle zcBtn;

	private Toggle mbBtn;

	private Toggle zdBtn;

	private Toggle hdBtn;

	private ChuanWenDetail DetailNode;

	private Transform showGroup;

	private List<ChuanWenSlotData> chuanwenDataList = new List<ChuanWenSlotData>();

	public Toggle[] m_Toggles;

	public Color[] colors;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ChuanWen;
	}

	protected override void Awake()
	{
		base.Awake();
		FindComponent();
		AddListerner();
		AudioController.PlayBtn("system_ditu");
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		for (int i = 0; i < showGroup.childCount; i++)
		{
			showGroup.GetChild(i).localPosition = ((i == 0) ? Vector3.zero : (Vector3.one * 10000f));
			showGroup.GetChild(i).GetComponent<ChuanWenCategorySlotItem>().ShowDetail((ChuanWenType)i);
		}
		OnRefreshToggleColor();
		PlayerController.Instance.FinishMove();
		PlayerController.Instance.m_PlayerEntity.m_ChuanwenMgr.ClearNewChuanWen();
	}

	private void FindComponent()
	{
		closebtn = base.transform.FindChildCustom<Button>("Close");
		maskClose = base.transform.FindChildCustom<Button>("Mask");
		btngroup = base.transform.FindChildCustom("BtnGroup");
		allBtn = btngroup.FindChildCustom<Toggle>("All");
		zcBtn = btngroup.FindChildCustom<Toggle>("ZC");
		mbBtn = btngroup.FindChildCustom<Toggle>("MB");
		zdBtn = btngroup.FindChildCustom<Toggle>("ZD");
		hdBtn = btngroup.FindChildCustom<Toggle>("HD");
		DetailNode = base.transform.FindChildCustom<ChuanWenDetail>("Detail");
		showGroup = base.transform.FindChildCustom("ShowGroup");
	}

	private void AddListerner()
	{
		closebtn.onClick.AddListener(OnClickCloseCall);
		maskClose.onClick.AddListener(OnClickCloseCall);
		allBtn.onValueChanged.AddListener(delegate(bool p)
		{
			OnSelectShowCall(ChuanWenType.ALL, p);
		});
		zcBtn.onValueChanged.AddListener(delegate(bool p)
		{
			OnSelectShowCall(ChuanWenType.ZhenCai, p);
		});
		mbBtn.onValueChanged.AddListener(delegate(bool p)
		{
			OnSelectShowCall(ChuanWenType.MiBao, p);
		});
		zdBtn.onValueChanged.AddListener(delegate(bool p)
		{
			OnSelectShowCall(ChuanWenType.ZhengDou, p);
		});
		hdBtn.onValueChanged.AddListener(delegate(bool p)
		{
			OnSelectShowCall(ChuanWenType.HuoDong, p);
		});
	}

	private void OnRefreshToggleColor()
	{
		Toggle[] toggles = m_Toggles;
		foreach (Toggle toggle in toggles)
		{
			TextMeshProUGUI componentInChildren = toggle.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.color = colors[toggle.isOn ? 1 : 0];
			}
		}
	}

	private void OnSelectShowCall(ChuanWenType type, bool isOn)
	{
		AudioController.PlayBtn("system_tongyongdj");
		showGroup.GetChild((int)type).localPosition = (isOn ? Vector3.zero : (Vector3.one * 10000f));
		OnRefreshToggleColor();
	}

	public void OnClickCloseCall()
	{
		Form.SafeClose(GetFormType());
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.ChuanWen);
		CommonTipView.NoCreateInstance?.m_TextMeshLinkTip?.HideTip();
		CommonTipView.NoCreateInstance?.HideQuestRewardItem();
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.ChuanWen);
	}
}
