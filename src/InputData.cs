using System;
using SweetPotato;
using UnityEngine;

public class InputData : UIItemData
{
	private int defautID;

	private KeyCode[] keysF = new KeyCode[ExInputSystem.MACKEYNUM];

	private KeyCode[] keysS = new KeyCode[ExInputSystem.MACKEYNUM];

	private KeyList.InputType inputType;

	private KeyValue value;

	public KeyValue Value => value;

	public int ID => defautID;

	public KeyList.InputType InputType => inputType;

	public KeyCode[] DefaultKeys => keysF;

	public KeyCode[] CustomKeys => keysS;

	public InputData()
	{
	}

	public InputData(int id, string keyf, string keys, KeyValue value)
	{
		defautID = id;
		string[] array = keyf.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			keysF[i] = (KeyCode)Enum.Parse(typeof(KeyCode), array[i]);
		}
		array = keys.Split('&');
		for (int j = 0; j < array.Length; j++)
		{
			keysS[j] = (KeyCode)Enum.Parse(typeof(KeyCode), array[j]);
		}
		inputType = (KeyList.InputType)KeyList.GetInfo(defautID).intputKeyType;
		this.value = value;
	}

	public InputData(int id, KeyCode[] keyf, KeyCode[] keys, KeyValue value)
	{
		defautID = id;
		for (int i = 0; i < keyf.Length; i++)
		{
			keysF[i] = keyf[i];
		}
		for (int j = 0; j < keys.Length; j++)
		{
			keysS[j] = keys[j];
		}
		inputType = (KeyList.InputType)KeyList.GetInfo(defautID).intputKeyType;
		this.value = value;
	}

	public KeyList GetConfig()
	{
		return KeyList.GetInfo(defautID);
	}

	public bool IsFMouse()
	{
		for (int i = 0; i < keysF.Length; i++)
		{
			if (keysF[i] >= KeyCode.Mouse0 && keysF[i] <= KeyCode.Mouse2)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSMouse()
	{
		for (int i = 0; i < keysS.Length; i++)
		{
			if (keysS[i] >= KeyCode.Mouse0 && keysS[i] <= KeyCode.Mouse2)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetFKeys()
	{
		bool result = false;
		switch (inputType)
		{
		case KeyList.InputType.IT_BACKUP:
		{
			for (int j = 0; j < keysF.Length; j++)
			{
				if (keysF[j] != KeyCode.None)
				{
					result = Input.GetKeyDown(keysF[j]);
				}
			}
			break;
		}
		case KeyList.InputType.IT_ONEKEY:
		{
			for (int i = 0; i < keysF.Length; i++)
			{
				if (keysF[i] != KeyCode.None)
				{
					result = Input.GetKey(keysF[i]);
				}
			}
			break;
		}
		}
		return result;
	}

	public bool GetSKeys()
	{
		bool result = false;
		switch (inputType)
		{
		case KeyList.InputType.IT_BACKUP:
		{
			for (int j = 0; j < keysS.Length; j++)
			{
				if (keysS[j] != KeyCode.None)
				{
					result = Input.GetKeyDown(keysS[j]);
				}
			}
			break;
		}
		case KeyList.InputType.IT_ONEKEY:
		{
			for (int i = 0; i < keysS.Length; i++)
			{
				if (keysS[i] != KeyCode.None)
				{
					result = Input.GetKey(keysS[i]);
				}
			}
			break;
		}
		}
		return result;
	}

	public void UpdateKeys(InputData newData)
	{
		UpdateKeys(newData.DefaultKeys);
		UpdateKeys(newData.CustomKeys, updateCustom: true);
	}

	public void UpdateKeys(KeyCode[] keys, bool updateCustom = false)
	{
		if (updateCustom)
		{
			keysS = new KeyCode[ExInputSystem.MACKEYNUM];
			for (int i = 0; i < keys.Length; i++)
			{
				keysS[i] = keys[i];
			}
		}
		else
		{
			keysF = new KeyCode[ExInputSystem.MACKEYNUM];
			for (int j = 0; j < keys.Length; j++)
			{
				keysF[j] = keys[j];
			}
		}
	}
}
