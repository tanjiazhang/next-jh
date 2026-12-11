using SweetPotato;

public class GetNewapp : Form
{
	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_NEWAPP);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NEWAPP;
	}

	public void UpdateApp()
	{
		AppGame.OpenURLHack(AppGame.Instance.newappurl);
	}

	public void OnClickEnterGame()
	{
		Form.SafeClose(FormType.FORM_TYPE_SIGN);
	}
}
