using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class InputViewNew : Form
{
	[SerializeField]
	private Button btn_Close;

	[SerializeField]
	private Button btn_Save;

	[SerializeField]
	private Button btn_Default;

	[SerializeField]
	private UIItemGrid uigrid_Type;

	private List<UIItemData> lst;

	private List<KeyData> lst_ChangeData = new List<KeyData>();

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
		lst = new List<UIItemData>();
		int num = 1;
		foreach (KeyData lst_Key in Singleton<InputKit>.Instance.lst_Keys)
		{
			if (lst_Key.Config.type == num)
			{
				lst.Add(new KeyData(lst_Key.id));
				num++;
			}
		}
		RefreshUI();
	}

	public List<UIItemData> GetDatas(int keyType)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType)
			{
				list.Add(new KeyData(keyData.id, keyData.first, keyData.second));
			}
		}
		return list;
	}

	public void OnKeyChange(KeyData data)
	{
		if (!lst_ChangeData.Contains(data))
		{
			lst_ChangeData.Add(data);
		}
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
		Singleton<InputKit>.Instance.ResetKeys();
		OnReset();
	}

	private void OnClickSave()
	{
		List<KeyData> list = Singleton<InputKit>.Instance.lst_Keys.Select((KeyData e) => new KeyData(e.id, e.first, e.second)).ToList();
		foreach (KeyData lst_ChangeDatum in lst_ChangeData)
		{
			foreach (KeyData item in list)
			{
				if (lst_ChangeDatum.id == item.id)
				{
					item.first = lst_ChangeDatum.first;
					item.second = lst_ChangeDatum.second;
				}
			}
		}
		Singleton<InputKit>.Instance.UpdateKeys(list);
		GameSaving.Instance.SaveLocalFile();
		OnReset();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ANJIANVIEW;
	}
}
