using System;
using System.Collections.Generic;
using System.IO;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class LanguageUI : MonoBehaviour
{
	public UIItemGrid grid;

	private void OnEnable()
	{
		InitLanguageData();
	}

	public void InitLanguageData()
	{
		List<UIItemData> list = new List<UIItemData>();
		Array values = Enum.GetValues(typeof(Language));
		for (int i = 0; i < values.Length; i++)
		{
			Language language = (Language)values.GetValue(i);
			if ((language == Language.zh_CN || language == Language.zh_TC || AppGame.Instance.m_IsSteamTest) && File.Exists(ResourcePath.GetPersistentPath() + "/DB/" + Singleton<LocalMgr>.Instance.GetDB(language) + ".txt"))
			{
				list.Add(new LanguageData
				{
					language = language
				});
			}
		}
		grid.DataProvider = list;
	}
}
