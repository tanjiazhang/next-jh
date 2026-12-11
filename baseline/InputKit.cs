using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

public class InputKit : Singleton<InputKit>
{
	private static readonly string JSONKEYVALUE = "keyvalue";

	private static readonly string COUNT = "count";

	private static readonly string ID = "id";

	private static readonly string FIRST = "first";

	private static readonly string SECOND = "second";

	public List<KeyData> lst_Keys = new List<KeyData>();

	private Dictionary<int, KeyData> dic_value_keysf = new Dictionary<int, KeyData>();

	private Dictionary<int, KeyData> dic_value_keyss = new Dictionary<int, KeyData>();

	protected override void Init()
	{
		base.Init();
	}

	public void InitKey(JsonData json)
	{
		if (lst_Keys.Count > 0)
		{
			lst_Keys.Clear();
		}
		if (json == null || !json.ContainsKey(JSONKEYVALUE))
		{
			foreach (KeyList value in KeyList.mTemplateList.Values)
			{
				KeyCode result = KeyCode.None;
				KeyCode result2 = KeyCode.None;
				Enum.TryParse<KeyCode>(value.key_first, out result);
				Enum.TryParse<KeyCode>(value.key_second, out result2);
				KeyData item = new KeyData(value.id, result, result2);
				lst_Keys.Add(item);
			}
		}
		else
		{
			if (!json.ContainsKey(JSONKEYVALUE))
			{
				return;
			}
			int num = int.Parse(json[JSONKEYVALUE][COUNT].ToString());
			for (int i = 0; i < num; i++)
			{
				int id = int.Parse(json[JSONKEYVALUE][i.ToString()][ID].ToString());
				if (KeyList.GetInfo(id) != null)
				{
					KeyCode result3 = KeyCode.None;
					KeyCode result4 = KeyCode.None;
					Enum.TryParse<KeyCode>(json[JSONKEYVALUE][i.ToString()][FIRST].ToString(), out result3);
					Enum.TryParse<KeyCode>(json[JSONKEYVALUE][i.ToString()][SECOND].ToString(), out result4);
					KeyData item2 = new KeyData(id, result3, result4);
					lst_Keys.Add(item2);
				}
			}
		}
		if (lst_Keys.Count != KeyList.mTemplateList.Count)
		{
			lst_Keys.Clear();
			foreach (KeyList value2 in KeyList.mTemplateList.Values)
			{
				KeyCode result5 = KeyCode.None;
				KeyCode result6 = KeyCode.None;
				Enum.TryParse<KeyCode>(value2.key_first, out result5);
				Enum.TryParse<KeyCode>(value2.key_second, out result6);
				KeyData item3 = new KeyData(value2.id, result5, result6);
				lst_Keys.Add(item3);
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("lst_Keys.Count ： " + lst_Keys.Count);
		}
	}

	public void SaveKey(JsonData json)
	{
		json[JSONKEYVALUE] = new JsonData();
		json[JSONKEYVALUE][COUNT] = lst_Keys.Count;
		for (int i = 0; i < lst_Keys.Count; i++)
		{
			json[JSONKEYVALUE][i.ToString()] = new JsonData();
			KeyData keyData = lst_Keys[i];
			json[JSONKEYVALUE][i.ToString()][ID] = keyData.id;
			json[JSONKEYVALUE][i.ToString()][FIRST] = keyData.first.ToString();
			json[JSONKEYVALUE][i.ToString()][SECOND] = keyData.second.ToString();
		}
	}

	public string GetKeyDes(KeyValue value)
	{
		for (int i = 0; i < lst_Keys.Count; i++)
		{
			if (lst_Keys[i].Config.keyvalue == (int)value)
			{
				return lst_Keys[i].GetDes();
			}
		}
		return string.Empty;
	}

	public KeyCode InputF(KeyValue value)
	{
		KeyData value2 = null;
		if (dic_value_keysf.TryGetValue((int)value, out value2))
		{
			return value2.first;
		}
		for (int i = 0; i < lst_Keys.Count; i++)
		{
			value2 = lst_Keys[i];
			if (value2.Config.keyvalue == (int)value)
			{
				dic_value_keysf[(int)value] = value2;
				return value2.first;
			}
		}
		return KeyCode.None;
	}

	public KeyCode InputS(KeyValue value)
	{
		KeyData value2 = null;
		if (dic_value_keyss.TryGetValue((int)value, out value2))
		{
			return value2.second;
		}
		for (int i = 0; i < lst_Keys.Count; i++)
		{
			value2 = lst_Keys[i];
			if (value2.Config.keyvalue == (int)value)
			{
				dic_value_keyss[(int)value] = value2;
				return value2.second;
			}
		}
		return KeyCode.None;
	}

	public void UpdateKeys(List<KeyData> data)
	{
		lst_Keys.Clear();
		lst_Keys.AddRange(data);
		dic_value_keysf.Clear();
		dic_value_keyss.Clear();
		MonoSingleton<PlayerStatusUI>.Instance?.SetKeyTexts();
		MonoSingleton<ShotcutExecuter>.Instance?.SetKeyTexts();
	}

	public void ResetKeys()
	{
		for (int i = 0; i < lst_Keys.Count; i++)
		{
			lst_Keys[i].ResetKey();
		}
	}
}
