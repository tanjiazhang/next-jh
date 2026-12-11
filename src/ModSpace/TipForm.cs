using Excalibur;

namespace ModSpace;

public class TipForm : Form
{
	private static TipForm instance;

	public MessageBox MessageBox;

	public static TipForm Instance
	{
		get
		{
			if (instance == null)
			{
				(MonoSingleton<FormMgr>.Instance.CreateAndPushForm("TipForm") as TipForm).transform.SetParent(MonoSingleton<FormMgr>.Instance.tipRoot);
			}
			instance.SetActivate(active: true);
			return instance;
		}
	}

	private new void Awake()
	{
		instance = this;
		MessageBox.OnHide();
	}
}
