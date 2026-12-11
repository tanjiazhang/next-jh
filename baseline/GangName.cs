using SweetPotato;
using UnityEngine.UI;

public class GangName : Form
{
	public static bool m_CreateComplete;

	public InputField gangName1;

	public bool m_NewCustom;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		m_CreateComplete = false;
		base.OnOpen();
		m_NewCustom = false;
		gangName1.text = LocalString.lysz;
	}

	public void SetNewCustomGang()
	{
		base.transform.Find("regislogin/BtnExit").gameObject.SetActive(value: false);
		base.transform.Find("regislogin/btnlogin/Text").gameObject.GetComponent<Text>().text = LocalString.createunion;
		m_NewCustom = true;
		gangName1.text = LocalString.hg;
	}

	public void OnClickClose()
	{
		m_CreateComplete = true;
		Form.SafeClose(FormType.FORM_TYPE_CREATECUSTOMGANG);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_CREATECUSTOMGANG;
	}

	public void OnClickCreateGang()
	{
		string text = gangName1.text.Trim();
		if (text == "")
		{
			HintUILayer.Instance.PopMsgBox(LocalString.inputmenpai);
			return;
		}
		if (!KeywordFilter.CanPass(text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.illegelcontent);
			return;
		}
		if (m_NewCustom)
		{
			GangMgr.Instance.JoinGang(GangType.GT_CUSTOM2, text);
		}
		else
		{
			GangMgr.Instance.JoinGang(text);
		}
		m_CreateComplete = true;
		Form.SafeClose(FormType.FORM_TYPE_CREATECUSTOMGANG);
	}
}
