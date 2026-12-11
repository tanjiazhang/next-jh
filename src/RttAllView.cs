using System.Collections.Generic;
using System.IO;
using SweetPotato;

public class RttAllView : Form
{
	public UIItemGrid gridRttList;

	protected override void OnOpen()
	{
		base.OnOpen();
		ShowAllRTT();
	}

	public void ShowAllRTT()
	{
		string path = "Assets/StreamingAssets/Creature/";
		List<string> list = new List<string>();
		if (Directory.Exists(path))
		{
			FileInfo[] files = new DirectoryInfo(path).GetFiles("*", SearchOption.AllDirectories);
			for (int i = 0; i < files.Length; i++)
			{
				if (files[i].Name.EndsWith(".assetbundle"))
				{
					string item = files[i].Name.Substring(0, files[i].Name.Length - 12);
					list.Add(item);
				}
			}
		}
		SetRTTParamCount(list.Count);
		List<UIItemData> list2 = new List<UIItemData>();
		for (int j = 0; j < list.Count; j++)
		{
			RttInfoItemData rttInfoItemData = new RttInfoItemData();
			rttInfoItemData.modelpath = list[j];
			list2.Add(rttInfoItemData);
		}
		gridRttList.DataProvider = list2;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_RTT_ALL_VIEW;
	}
}
