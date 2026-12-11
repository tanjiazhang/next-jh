using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;

public class SystemIntroduceView : Form
{
	private static SystemIntroduceView _instance;

	[SerializeField]
	private UIItemGrid grid_Content;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private TextMeshProUGUI txt_Introduce;

	[SerializeField]
	private TextMeshProUGUI[] txts_Function;

	public static SystemIntroduceView Instance => _instance;

	protected override void Awake()
	{
		if (_instance != null)
		{
			Object.Destroy(this);
		}
		_instance = this;
	}

	protected override void OnReset()
	{
		base.OnReset();
		List<UIItemData> introduceData = SystemIntroduce.GetIntroduceData();
		grid_Content.AutoSelect = true;
		grid_Content.DataProvider = introduceData;
		if (introduceData.Count > 0)
		{
			UpdateDescrition(introduceData[0] as SystemIntroduceData);
			return;
		}
		Tools.MsgBox(LocalString.systemnodata, null, confirmBtnOnly: true);
		OnClickClose();
	}

	public void UpdateDescrition(SystemIntroduceData data)
	{
		if (data == null)
		{
			return;
		}
		SystemIntroduce info = SystemIntroduce.GetInfo(data.id);
		txt_Title.SetLocalText(LocalString.introduce, Stringlang.GetStr(info.typedes));
		txt_Introduce.SetLocalText(Stringlang.GetStr(info.introduce));
		string[] array = Stringlang.GetStr(info.description).Split('|');
		for (int i = 0; i < txts_Function.Length; i++)
		{
			txts_Function[i].transform.parent.gameObject.SetActive(i < array.Length);
			if (i < array.Length)
			{
				txts_Function[i].SetLocalText(LocalString.shouming, i + 1, array[i]);
			}
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SystemIntroduce;
	}

	public void OnClickClose()
	{
		Form.SafeClose(GetFormType());
	}
}
