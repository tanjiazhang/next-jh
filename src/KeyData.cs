using System;
using SweetPotato;
using UnityEngine;

public class KeyData : UIItemData
{
	public int id;

	public KeyCode defaultkey;

	public KeyCode first;

	public KeyCode second;

	private KeyList _Config;

	public KeyList Config
	{
		get
		{
			if (_Config == null)
			{
				_Config = KeyList.GetInfo(id);
			}
			return _Config;
		}
	}

	public KeyData(int id)
	{
		this.id = id;
	}

	public KeyData(int id, KeyCode key)
	{
		this.id = id;
		defaultkey = key;
		first = defaultkey;
		second = KeyCode.None;
	}

	public KeyData(int id, KeyCode first, KeyCode second)
	{
		this.id = id;
		if (Enum.TryParse(typeof(KeyCode), Config.key_first, ignoreCase: true, out var result))
		{
			defaultkey = (KeyCode)result;
		}
		this.first = first;
		this.second = second;
	}

	public bool IsDefault()
	{
		if (first == KeyCode.None)
		{
			return second == KeyCode.None;
		}
		return false;
	}

	public void ResetKey()
	{
		first = defaultkey;
		second = KeyCode.None;
	}

	public void UpdateKey(KeyData data)
	{
		first = data.first;
		second = data.second;
	}

	public string GetDes(bool getFirst = true)
	{
		string text = ((!getFirst) ? second.ToString() : first.ToString());
		if (text.Contains("Alpha") || text.Contains("Mouse"))
		{
			text = text.Substring(5, 1);
		}
		if (text.Equals(KeyCode.None.ToString()))
		{
			text = " ";
		}
		return text;
	}
}
