using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class LocalMgr : Singleton<LocalMgr>
{
	public Language curLanguage;

	private static string savePath = "language";

	private Dictionary<TMP_Text, List<LocalText>> m_dic_text = new Dictionary<TMP_Text, List<LocalText>>();

	private int csvpos;

	protected override void Init()
	{
		base.Init();
		Load();
	}

	private void Load()
	{
		try
		{
			curLanguage = (Language)GetPlayerPrefsInt("curLanguage", 0);
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
			curLanguage = Language.zh_CN;
		}
	}

	public int GetPlayerPrefsInt(string key, int defaultValue)
	{
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	public void SetPlayerPrefsInt(string key, int defaultValue)
	{
		PlayerPrefs.SetInt(key, defaultValue);
	}

	private void Save()
	{
		try
		{
			SetPlayerPrefsInt("curLanguage", (int)curLanguage);
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}

	public bool SwitchLanguage(Language language)
	{
		if (language == curLanguage)
		{
			return false;
		}
		curLanguage = language;
		Save();
		LoadDB();
		LocalStringArray.Init();
		return true;
	}

	public string GetDB(Language language)
	{
		return language switch
		{
			Language.zh_CN => "db2", 
			Language.zh_TC => "db2_tc", 
			Language.en => "db2_eng", 
			Language.vt => "db2_vt", 
			Language.thai => "db2_thai", 
			_ => "db2", 
		};
	}

	public string GetLanguageName(Language language)
	{
		return language switch
		{
			Language.zh_CN => "中文（简体）", 
			Language.zh_TC => "中文（繁體）", 
			Language.en => "English", 
			Language.vt => "người Việt", 
			Language.thai => "ภาษาไทย", 
			_ => "中文（简体）", 
		};
	}

	public string GetStr(int id, string defaultValue = "")
	{
		if (LocalTextString.TryGetInfoByKey(id, out var content))
		{
			return content;
		}
		return defaultValue;
	}

	public void RigisterText(TMP_Text Text, LocalText localText)
	{
		if (m_dic_text.TryGetValue(Text, out var value))
		{
			if (!value.Contains(localText))
			{
				value.Add(localText);
			}
		}
		else
		{
			m_dic_text[Text] = new List<LocalText> { localText };
		}
	}

	public List<LocalText> GetTexts(TMP_Text Text)
	{
		if (m_dic_text.TryGetValue(Text, out var value))
		{
			return value;
		}
		return null;
	}

	public void UnrigisterText(TMP_Text Text, LocalText localText)
	{
		if (m_dic_text.TryGetValue(Text, out var value))
		{
			value.Remove(localText);
			if (value.Count == 0)
			{
				m_dic_text.Remove(Text);
			}
		}
	}

	public void LoadDB()
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		dictionary.Clear();
		dictionary.Add(Stringlang.GetTableName(), typeof(Stringlang));
		dictionary.Add(LocalTextString.GetTableName(), typeof(LocalTextString));
		LoadDB(dictionary);
	}

	private void LoadDB(Dictionary<string, Type> m_dic_csv)
	{
		csvpos = 0;
		byte[] bs = null;
		string suffix = GetSuffix();
		if (string.IsNullOrEmpty(AppGame.Instance.dbVersionFilePath))
		{
			try
			{
				string path = ResourcePath.GetPersistentPath() + "/DB/" + GetDB(curLanguage) + ".txt";
				if (!File.Exists(path))
				{
					return;
				}
				bs = File.ReadAllBytes(path);
			}
			catch (Exception ex)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("loaddb from streamingAssetsPath error : {0}", ex);
				}
			}
		}
		else
		{
			bs = DataMgr.ReadFileToBytes(AppGame.Instance.dbVersionFilePath);
		}
		if (AppGame.Instance.m_LoadDBUseTask)
		{
			Dictionary<string, List<string[]>> dictionary = new Dictionary<string, List<string[]>>();
			string[] array = Encoding.UTF8.GetString(bs).Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				string[] array2 = text.TrimEnd('\r').Split('|');
				if (array2.Length == 2)
				{
					string key = RemoveSuffix(array2[0], suffix);
					int num = int.Parse(array2[1]);
					dictionary[key] = new List<string[]>();
					for (int j = 0; j < num; j++)
					{
						string text2 = array[i + 1 + j];
						dictionary[key].Add(text2.Split('#'));
					}
					i += num;
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat(i + " " + text);
				}
			}
			List<Task> list = new List<Task>();
			foreach (KeyValuePair<string, List<string[]>> item in dictionary)
			{
				string tableName = item.Key;
				List<string[]> lists = item.Value;
				list.Add(Task.Run(delegate
				{
					if (m_dic_csv.TryGetValue(tableName, out var value2))
					{
						MethodInfo method2 = value2.GetMethod("ChangeLanguageFuc");
						value2.GetMethod("preLoad")?.Invoke(null, new object[1] { lists.Count });
						foreach (string[] item2 in lists)
						{
							try
							{
								method2?.Invoke(null, new object[1] { item2 });
							}
							catch (Exception message)
							{
								if (Debuger.EnableLog)
								{
									Debuger.LogError(message);
								}
							}
						}
						value2.GetMethod("postLoad")?.Invoke(null, null);
					}
				}));
			}
			Task.WaitAll(list.ToArray());
			return;
		}
		string str;
		while (ReadCsvLine(ref bs, out str))
		{
			string[] array3 = str.Split('|');
			if (array3.Length != 2)
			{
				break;
			}
			int result = 0;
			int.TryParse(array3[1], out result);
			string key2 = RemoveSuffix(array3[0], suffix);
			if (!m_dic_csv.TryGetValue(key2, out var value) || result == 0)
			{
				for (int num2 = 0; num2 < result; num2++)
				{
					ReadCsvLine(ref bs, out var _);
				}
				continue;
			}
			try
			{
				MethodInfo method = value.GetMethod("ChangeLanguageFuc");
				for (int num3 = 0; num3 < result; num3++)
				{
					if (ReadCsvLine(ref bs, out var str3))
					{
						string[] array4 = str3.Split('#');
						method?.Invoke(null, new object[1] { array4 });
					}
					else
					{
						Debuger.LogError("DB 读取错误，请检查");
					}
				}
			}
			catch (Exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("table name:" + array3[0] + " DB 读取错误");
				}
			}
		}
		GC.Collect(0, GCCollectionMode.Optimized);
	}

	private string GetSuffix()
	{
		return curLanguage switch
		{
			Language.zh_TC => "_tc", 
			Language.en => "_eng", 
			Language.vt => "_vt", 
			Language.thai => "_thai", 
			_ => "", 
		};
	}

	private string RemoveSuffix(string input, string suffix)
	{
		if (!input.EndsWith(suffix, StringComparison.Ordinal))
		{
			return input;
		}
		return input.Substring(0, input.Length - suffix.Length);
	}

	public bool ReadCsvLine(ref byte[] bs, out string str)
	{
		str = "";
		for (int i = csvpos; i < bs.Length; i++)
		{
			if (bs[i] == 10 && i > csvpos)
			{
				str = Encoding.UTF8.GetString(bs, csvpos, i - csvpos);
				csvpos = i + 1;
				return true;
			}
		}
		return false;
	}
}
