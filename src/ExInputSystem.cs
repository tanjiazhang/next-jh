using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class ExInputSystem : Singleton<ExInputSystem>
{
	private static readonly string INPUTKEY = "inputkeyvalues";

	private static readonly string DEFAULTKEY = "default";

	private static readonly string CUSTOMKEY = "custom";

	private static readonly string IDKEY = "idkey";

	public static readonly int MACKEYNUM = 2;

	private Dictionary<KeyValue, InputData> dic_Input = new Dictionary<KeyValue, InputData>();

	public bool GetKeyDown(KeyValue v)
	{
		if (!Input.GetKeyDown(GetInputF(v)))
		{
			return Input.GetKeyDown(GetInputS(v));
		}
		return true;
	}

	public bool GetKey(KeyValue v)
	{
		if (!Input.GetKey(GetInputF(v)))
		{
			return Input.GetKey(GetInputS(v));
		}
		return true;
	}

	public bool GetKeyUp(KeyValue v)
	{
		if (!Input.GetKeyUp(GetInputF(v)))
		{
			return Input.GetKeyUp(GetInputS(v));
		}
		return true;
	}

	protected override void Init()
	{
		base.Init();
	}

	public void InitOnStart(JsonData json)
	{
		if (dic_Input.Count > 0)
		{
			dic_Input.Clear();
		}
		if (json == null || !json.Keys.Contains(INPUTKEY))
		{
			InitDefault();
		}
		else
		{
			if (!json.Keys.Contains(INPUTKEY))
			{
				return;
			}
			for (int i = 1; i < 56; i++)
			{
				KeyValue keyValue = (KeyValue)i;
				int id = int.Parse(json[INPUTKEY][i.ToString()][IDKEY].ToString());
				int[] array = JsonMapper.ToObject<int[]>(json[INPUTKEY][i.ToString()][DEFAULTKEY].ToString());
				KeyCode[] array2 = new KeyCode[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = (KeyCode)array[j];
				}
				array = JsonMapper.ToObject<int[]>(json[INPUTKEY][i.ToString()][CUSTOMKEY].ToString());
				KeyCode[] array3 = new KeyCode[array.Length];
				for (int k = 0; k < array.Length; k++)
				{
					array3[k] = (KeyCode)array[k];
				}
				InputData value = new InputData(id, array2, array3, keyValue);
				dic_Input.Add(keyValue, value);
			}
		}
	}

	public void InitDefault()
	{
		dic_Input.Clear();
		Dictionary<int, KeyList>.ValueCollection.Enumerator enumerator = KeyList.mTemplateList.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyList current = enumerator.Current;
			KeyValue keyvalue = (KeyValue)current.keyvalue;
			InputData value = new InputData(current.id, current.key_first, current.key_second, keyvalue);
			dic_Input.Add(keyvalue, value);
		}
	}

	[Obsolete("叭用了", true)]
	public void UpdateInput()
	{
		if (FormManager.Instance.Find("InputView") != null)
		{
			return;
		}
		foreach (KeyValuePair<KeyValue, InputData> item in dic_Input)
		{
			if (item.Value.InputType != KeyList.InputType.IT_TWOKEY && (item.Value.GetFKeys() || item.Value.GetSKeys()))
			{
				switch (item.Key)
				{
				case KeyValue.Propfast1:
					MonoSingleton<ShotcutExecuter>.Instance.OnUseItem(0);
					break;
				case KeyValue.Propfast2:
					MonoSingleton<ShotcutExecuter>.Instance.OnUseItem(1);
					break;
				case KeyValue.Propfast3:
					MonoSingleton<ShotcutExecuter>.Instance.OnUseItem(2);
					break;
				case KeyValue.Propfast4:
					MonoSingleton<ShotcutExecuter>.Instance.OnUseItem(3);
					break;
				case KeyValue.SwitchPropfast:
					MonoSingleton<ShotcutExecuter>.Instance.OnSwitchShotcuts();
					break;
				case KeyValue.Skillfast1:
					MonoSingleton<PlayerStatusUI>.Instance.OnCastSkill(0);
					break;
				case KeyValue.Skillfast2:
					MonoSingleton<PlayerStatusUI>.Instance.OnCastSkill(1);
					break;
				case KeyValue.Skillfast3:
					MonoSingleton<PlayerStatusUI>.Instance.OnCastSkill(2);
					break;
				case KeyValue.Skillfast4:
					MonoSingleton<PlayerStatusUI>.Instance.OnCastSkill(3);
					break;
				case KeyValue.MentalSkill:
					MonoSingleton<PlayerStatusUI>.Instance.OnCastMental();
					break;
				case KeyValue.Back:
					MainView.instance.OpenQuanQuan();
					break;
				case KeyValue.CharacterView:
					MainViewSettings.X_Instance.OnClickCharacter();
					break;
				case KeyValue.StorageView:
					MainViewSettings.X_Instance.OnClickBag();
					break;
				case KeyValue.MapView:
					MainView.instance.OnClickMap();
					break;
				case KeyValue.QingGong:
					MainViewSettings.X_Instance.OnClickQingGong();
					break;
				case KeyValue.WuXue:
					MainViewSettings.X_Instance.OnClickSpell();
					break;
				case KeyValue.RealmView:
					MainViewSettings.X_Instance.OnClickJingJie();
					break;
				case KeyValue.JingMaiView:
					MainViewSettings.X_Instance.OnClickJingMai();
					break;
				case KeyValue.ChuanWenView:
					MainViewSettings.X_Instance.OnClickChronicle();
					break;
				case KeyValue.JiShiView:
					MainViewSettings.X_Instance.OnClickChuanWen();
					break;
				case KeyValue.SettingView:
					MainViewSettings.X_Instance.OnClickMenu();
					break;
				}
			}
		}
	}

	public void UpdateKeys(List<InputData> data)
	{
		int num = 0;
		foreach (InputData value in dic_Input.Values)
		{
			value.UpdateKeys(data[num++]);
		}
		MonoSingleton<PlayerStatusUI>.Instance.SetKeyTexts();
		MonoSingleton<ShotcutExecuter>.Instance.SetKeyTexts();
	}

	public KeyCode GetInputF(KeyValue value)
	{
		if (PlayerController.Instance != null && !PlayerController.Instance.m_AllowPlayerAction && KeyValue.Back != value)
		{
			return KeyCode.None;
		}
		return Singleton<InputKit>.Instance.InputF(value);
	}

	public KeyCode GetInputS(KeyValue value)
	{
		if (PlayerController.Instance != null && !PlayerController.Instance.m_AllowPlayerAction && KeyValue.Back != value)
		{
			return KeyCode.None;
		}
		return Singleton<InputKit>.Instance.InputS(value);
	}

	public string GetKeysDes(KeyValue type, bool getCustom = false)
	{
		string text = string.Empty;
		if (dic_Input.TryGetValue(type, out var value))
		{
			KeyCode[] array = (getCustom ? value.CustomKeys : value.DefaultKeys);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != KeyCode.None)
				{
					string text2 = array[i].ToString();
					if (text2.Contains("Alpha"))
					{
						text2 = text2.Substring(5, 1);
					}
					text = ((i != 0) ? (text + "+" + text2) : (text + text2));
				}
			}
		}
		return text.Equals(KeyCode.None.ToString()) ? " " : text;
	}

	public InputData GetFirstData(KeyList.KeyType type)
	{
		foreach (InputData value in dic_Input.Values)
		{
			if (value.GetConfig().type == (int)type)
			{
				return value;
			}
		}
		return null;
	}

	public List<UIItemData> GetDatas(KeyList.KeyType type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (InputData value in dic_Input.Values)
		{
			if (value.GetConfig().type == (int)type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void SaveKeys(JsonData json)
	{
		json[INPUTKEY] = new JsonData();
		for (int i = 1; i < 56; i++)
		{
			KeyValue key = (KeyValue)i;
			if (dic_Input.TryGetValue(key, out var value))
			{
				json[INPUTKEY][i.ToString()] = new JsonData();
				json[INPUTKEY][i.ToString()][IDKEY] = value.ID;
				int[] array = new int[value.DefaultKeys.Length];
				for (int j = 0; j < value.DefaultKeys.Length; j++)
				{
					array[j] = (int)value.DefaultKeys[j];
				}
				json[INPUTKEY][i.ToString()][DEFAULTKEY] = JsonMapper.ToJson(array);
				array = new int[value.CustomKeys.Length];
				for (int k = 0; k < value.CustomKeys.Length; k++)
				{
					array[k] = (int)value.CustomKeys[k];
				}
				json[INPUTKEY][i.ToString()][CUSTOMKEY] = JsonMapper.ToJson(array);
			}
		}
	}

	public void UpdateKey(InputData newData)
	{
		HandleConflict(newData);
		if (dic_Input.TryGetValue(newData.Value, out var value))
		{
			value.UpdateKeys(newData);
		}
	}

	public List<InputData> GetInputDatas()
	{
		List<InputData> list = new List<InputData>();
		foreach (InputData value in dic_Input.Values)
		{
			list.Add(value);
		}
		return list;
	}

	private void HandleConflict(InputData newData)
	{
		foreach (InputData value in dic_Input.Values)
		{
			bool flag = true;
			bool flag2 = true;
			if (value.Value == newData.Value)
			{
				continue;
			}
			if (newData.DefaultKeys.Length == value.DefaultKeys.Length)
			{
				for (int i = 0; i < newData.DefaultKeys.Length; i++)
				{
					if (newData.DefaultKeys[i] != value.DefaultKeys[i])
					{
						flag = false;
						break;
					}
				}
			}
			if (newData.CustomKeys.Length == value.DefaultKeys.Length)
			{
				for (int j = 0; j < newData.CustomKeys.Length; j++)
				{
					if (newData.DefaultKeys[j] != value.CustomKeys[j])
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				for (int k = 0; k < value.DefaultKeys.Length; k++)
				{
					value.DefaultKeys[k] = KeyCode.None;
				}
			}
			if (newData.DefaultKeys.Length == value.CustomKeys.Length)
			{
				for (int l = 0; l < newData.DefaultKeys.Length; l++)
				{
					if (newData.DefaultKeys[l] != value.CustomKeys[l])
					{
						flag2 = false;
						break;
					}
				}
			}
			if (newData.CustomKeys.Length == value.CustomKeys.Length)
			{
				for (int m = 0; m < newData.CustomKeys.Length; m++)
				{
					if (newData.CustomKeys[m] != value.CustomKeys[m])
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				for (int n = 0; n < value.CustomKeys.Length; n++)
				{
					value.CustomKeys[n] = KeyCode.None;
				}
			}
		}
	}
}
