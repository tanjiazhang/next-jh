using SweetPotato;
using UnityEngine.UI;

public class MassageView : Form
{
	public static MassageView instance;

	public UIItemGrid grid;

	private MassageView()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Refresh();
		HideLockedMsg();
	}

	public void HideLockedMsg()
	{
		base.transform.Find("toggroup/task").gameObject.SetActive(value: false);
		base.transform.Find("toggroup/other").gameObject.SetActive(value: false);
		base.transform.Find("toggroup/db").GetComponent<Toggle>().isOn = true;
	}

	public void ShowLockedMsg()
	{
		base.transform.Find("toggroup/task").gameObject.SetActive(value: true);
		base.transform.Find("toggroup/other").gameObject.SetActive(value: true);
		base.transform.Find("toggroup/task").GetComponent<Toggle>().isOn = true;
		base.transform.Find("toggroup/db").GetComponent<Toggle>().isOn = false;
		base.transform.Find("toggroup/task").GetComponent<Toggle>().onValueChanged.Invoke(arg0: true);
	}

	public static void InitMsgViewData()
	{
	}

	public static void RefreshData()
	{
	}

	public static bool Refresh(bool isothertype = false)
	{
		if (isothertype)
		{
			RefreshData();
		}
		if (instance == null)
		{
			return false;
		}
		Toggle[] componentsInChildren = instance.transform.Find("toggroup").GetComponentsInChildren<Toggle>();
		foreach (Toggle toggle in componentsInChildren)
		{
			if (toggle.isOn)
			{
				toggle.onValueChanged.Invoke(arg0: true);
			}
		}
		return true;
	}

	public void ShowUnlock(bool isshow)
	{
	}

	public void ShowDeleteMsg(bool isshow)
	{
	}

	public void ShowTaskLocked(bool isshow)
	{
	}

	public void ShowOtherLocked(bool isshow)
	{
	}

	public void HideDetailePanel()
	{
		base.transform.Find("Detailpanel").gameObject.SetActive(value: false);
	}

	public static bool ShowMsgChuanWen()
	{
		if (instance == null)
		{
			return false;
		}
		return true;
	}

	public static bool ShowMsgCancleTips()
	{
		if (instance == null)
		{
			return false;
		}
		return true;
	}

	protected override void Update()
	{
		base.Update();
	}

	public void ClosePanel()
	{
		Form.SafeClose(FormType.FORM_TYPE_MassageView);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MassageView;
	}
}
