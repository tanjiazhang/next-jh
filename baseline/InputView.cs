using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class InputView : Form
{
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Button btn_Save;

	[SerializeField]
	private Button btn_Default;

	[SerializeField]
	private UIItemGrid uigrid_Type;

	private List<UIItemData> lst = new List<UIItemData>();

	private List<InputData> lst_Data;

	protected override void Start()
	{
		base.Start();
		btn_Close.onClick.AddListener(delegate
		{
			Form.SafeClose(GetFormType());
		});
		btn_Save.onClick.AddListener(OnClickSave);
		btn_Default.onClick.AddListener(OnClickDefault);
	}

	protected override void OnReset()
	{
		base.OnReset();
		lst_Data = Singleton<ExInputSystem>.Instance.GetInputDatas();
		lst.Clear();
		int num = 1;
		foreach (KeyList value in KeyList.mTemplateList.Values)
		{
			if (value.type == num)
			{
				InputData firstData = Singleton<ExInputSystem>.Instance.GetFirstData((KeyList.KeyType)num);
				lst.Add(firstData);
				num++;
			}
		}
		RefreshUI();
	}

	public void UpdateInputData(InputData data)
	{
		for (int i = 0; i < lst_Data.Count; i++)
		{
			InputData inputData = lst_Data[i];
			if (inputData.ID != data.ID)
			{
				if (inputData.DefaultKeys[0] == data.DefaultKeys[0] && inputData.DefaultKeys[1] == data.DefaultKeys[1])
				{
					inputData.UpdateKeys(new KeyCode[ExInputSystem.MACKEYNUM]);
				}
				if (inputData.DefaultKeys[0] == data.CustomKeys[0] && inputData.DefaultKeys[1] == data.CustomKeys[1])
				{
					inputData.UpdateKeys(new KeyCode[ExInputSystem.MACKEYNUM]);
				}
				if (inputData.CustomKeys[0] == data.DefaultKeys[0] && inputData.CustomKeys[1] == data.DefaultKeys[1])
				{
					inputData.UpdateKeys(new KeyCode[ExInputSystem.MACKEYNUM], updateCustom: true);
				}
				if (inputData.CustomKeys[0] == data.CustomKeys[0] && inputData.CustomKeys[1] == data.CustomKeys[1])
				{
					inputData.UpdateKeys(new KeyCode[ExInputSystem.MACKEYNUM], updateCustom: true);
				}
			}
		}
		RefreshUI();
	}

	public List<UIItemData> GetDatas(KeyList.KeyType type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (InputData lst_Datum in lst_Data)
		{
			if (lst_Datum.GetConfig().type == (int)type)
			{
				list.Add(lst_Datum);
			}
		}
		return list;
	}

	public void RefreshUI()
	{
		if (lst.Count <= 0)
		{
			Form.SafeClose(GetFormType());
		}
		else
		{
			uigrid_Type.DataProvider = lst;
		}
	}

	private void OnClickDefault()
	{
		Singleton<ExInputSystem>.Instance.InitDefault();
		OnReset();
	}

	private void OnClickSave()
	{
		Singleton<ExInputSystem>.Instance.UpdateKeys(lst_Data);
		GameSaving.Instance.SaveLocalFile();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ANJIANVIEW;
	}
}
