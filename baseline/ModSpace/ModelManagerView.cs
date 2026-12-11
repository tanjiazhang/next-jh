using Excalibur;
using SweetPotato;
using UnityEngine.UI;

namespace ModSpace;

public class ModelManagerView : Form
{
	public Toggle toggleForLocal;

	public Toggle toggleForShop;

	public LocalModelPanel localModelPanel;

	public ShopModelPanel shopModelPanel;

	public Button btn_close;

	protected override void Awake()
	{
		base.Awake();
		btn_close.onClick.AddListener(Close);
		toggleForLocal.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				shopModelPanel.Close();
				localModelPanel.Open();
			}
		});
		toggleForShop.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				localModelPanel.Close();
				shopModelPanel.Open();
			}
		});
	}

	public override void Open()
	{
		base.Open();
		toggleForLocal.isOn = true;
	}

	public override void Close()
	{
		base.Close();
		MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEnterView").Open();
		GameSaving.Instance.SaveLocalFile();
	}
}
