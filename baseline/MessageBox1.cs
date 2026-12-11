using SweetPotato;
using TMPro;

public class MessageBox1 : Form
{
	public TextMeshProUGUI txtContent;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MEESAGEBOX1;
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void Show(string txt)
	{
		txtContent.SetLocalText(txt);
	}

	public void OnClickClose()
	{
		Form.SafeClose(FormType.FORM_TYPE_MEESAGEBOX1);
	}
}
