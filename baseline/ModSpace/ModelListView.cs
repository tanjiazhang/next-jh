using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class ModelListView : MonoSingleton<ModelListView>
{
	[SerializeField]
	private TitleListAdapter _Adapter;

	[SerializeField]
	private Button btn_Create;

	[SerializeField]
	private Button btn_Back;

	[SerializeField]
	private Button btn_Compile;

	private bool isMode = true;

	[SerializeField]
	private Toggle _Toggle;

	[SerializeField]
	private Color[] textColor;

	[SerializeField]
	private TextMeshProUGUI[] textArray;

	[SerializeField]
	private TMP_InputField _TMP_InputField;

	protected override void Awake()
	{
		base.Awake();
		btn_Create.onClick.AddListener(CreateData);
		btn_Back.onClick.AddListener(OnClickBack);
		btn_Compile.onClick.AddListener(OnClickCompile);
		_Toggle.onValueChanged.AddListener(ToggleChance);
		_TMP_InputField.onValueChanged.AddListener(InpuFeildChance);
	}

	private void InpuFeildChance(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			SweetPotato.Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
			_TMP_InputField.text = "";
		}
		else
		{
			Refresh();
		}
	}

	private void ToggleChance(bool value)
	{
		isMode = value;
		textArray[0].color = textColor[(!isMode) ? 1u : 0u];
		textArray[1].color = textColor[isMode ? 1 : 0];
	}

	public void OnInit()
	{
		Refresh();
	}

	public void Refresh()
	{
		btn_Compile.gameObject.SetActive(MonoSingleton<ModelView>.Instance._DataType == ModelSetType.YedScript);
		List<UIItemData> list = new List<UIItemData>();
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
		{
			for (int i = 0; i < Singleton<DataMgr>.Instance.BeginQuestLine.Count; i++)
			{
				list.Add(Singleton<DataMgr>.Instance.BeginQuestLine[i]);
			}
			break;
		}
		case ModelSetType.Dialogue:
			foreach (KeyValuePair<long, List<Dialoguelist>> mTemplateGroup in Dialoguelist.mTemplateGroupList)
			{
				if (mTemplateGroup.Value.Count > 0)
				{
					list.Add(mTemplateGroup.Value[0]);
				}
			}
			break;
		case ModelSetType.Npc:
			foreach (KeyValuePair<long, NpcPrototype> mTemplate in NpcPrototype.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate.Value))
				{
					list.Add(mTemplate.Value);
				}
			}
			break;
		case ModelSetType.Item:
			foreach (KeyValuePair<long, ItemPrototype> mTemplate2 in ItemPrototype.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate2.Value))
				{
					list.Add(mTemplate2.Value);
				}
			}
			break;
		case ModelSetType.YedScript:
			foreach (KeyValuePair<long, YedScript> mTemplate3 in YedScript.mTemplateList)
			{
				if (Singleton<DataMgr>.Instance.IsModReserve(mTemplate3.Value))
				{
					list.Add(mTemplate3.Value);
				}
			}
			break;
		case ModelSetType.Shop:
			foreach (KeyValuePair<long, ShopProtoGroup> mTemplateGroup2 in ShopProto.mTemplateGroupList)
			{
				if (mTemplateGroup2.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup2.Value.list[0]);
				}
			}
			break;
		case ModelSetType.LootItem:
			foreach (KeyValuePair<long, LootItemGroup> mTemplateGroup3 in LootItem.mTemplateGroupList)
			{
				if (mTemplateGroup3.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup3.Value.list[0]);
				}
			}
			break;
		case ModelSetType.WordEntryItem:
			foreach (KeyValuePair<long, WordEntryGroup> mTemplateGroup4 in WordEntry.mTemplateGroupList)
			{
				if (mTemplateGroup4.Value.list.Count > 0)
				{
					list.Add(mTemplateGroup4.Value.list[0]);
				}
			}
			break;
		case ModelSetType.AreaTrigger:
			foreach (KeyValuePair<long, Areatrigger> mTemplate4 in Areatrigger.mTemplateList)
			{
				list.Add(mTemplate4.Value);
			}
			break;
		}
		List<TitleListAdapterModle> list2 = list.Select((UIItemData e) => new TitleListAdapterModle(e)).ToList();
		if (_TMP_InputField.text != "")
		{
			string str = _TMP_InputField.text;
			list2 = list2.Where((TitleListAdapterModle e) => e._Data.GetName().Contains(str) || e._Data.GetId().ToString().Contains(str)).ToList();
		}
		_Adapter.SetItems(list2);
	}

	private void OnClickBack()
	{
		MonoSingleton<ModelView>.Instance.EnterDefaultPanel();
	}

	private void CreateData()
	{
		_TMP_InputField.SetTextWithoutNotify("");
		switch (MonoSingleton<ModelView>.Instance._DataType)
		{
		case ModelSetType.Quest:
			Singleton<DataMgr>.Instance.CreateQuestPrototype();
			break;
		case ModelSetType.Dialogue:
			Dialoguelist.CreateDialogueListGroup();
			break;
		case ModelSetType.Npc:
			NpcPrototype.CreateNpcPrototype();
			break;
		case ModelSetType.Shop:
			ShopProto.CreatePrototypeGroup();
			break;
		case ModelSetType.LootItem:
			LootItem.CreatePrototypeGroup();
			break;
		case ModelSetType.Item:
			ItemPrototype.CreatePrototype();
			break;
		case ModelSetType.WordEntryItem:
			WordEntry.CreatePrototypeGroup();
			break;
		case ModelSetType.YedScript:
			YedScript.CreatePrototype();
			break;
		case ModelSetType.AreaTrigger:
			Areatrigger.CreatePrototype();
			break;
		}
		Refresh();
	}

	private static string GetPythonPathFromEnvironment()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("PATH");
		if (string.IsNullOrEmpty(environmentVariable))
		{
			return null;
		}
		string[] array = environmentVariable.Split(Path.PathSeparator);
		for (int i = 0; i < array.Length; i++)
		{
			string text = Path.Combine(array[i], "python.exe");
			if (File.Exists(text))
			{
				return text;
			}
		}
		return null;
	}

	private void OnClickCompile()
	{
		string text = GetPythonPathFromEnvironment();
		if (string.IsNullOrEmpty(text))
		{
			text = "C:/Python26/python.exe";
		}
		string text2 = $"{DataMgr.GetPersistentPath()}/Tools/ScriptOutput.py";
		string directoryName = Path.GetDirectoryName(Path.GetFullPath(text2));
		string modWorkPath = Singleton<DataMgr>.Instance.ModWorkPath;
		string path = $"{Singleton<DataMgr>.Instance.ModWorkPath}/Graphml/Bin";
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = text,
			Arguments = text2 + " " + modWorkPath,
			UseShellExecute = true,
			RedirectStandardOutput = false,
			RedirectStandardError = false,
			CreateNoWindow = false,
			WorkingDirectory = directoryName
		};
		try
		{
			using Process process = Process.Start(startInfo);
			process.WaitForExit();
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("Error starting Python script: " + ex.Message);
			}
			TipForm.Instance.MessageBox.OpenBox(LocalString.noproperenv, delegate
			{
				_ = $"{DataMgr.GetPersistentPath()}Tools/installAll.bat";
				Process.Start($"{DataMgr.GetPersistentPath()}Tools/ActivePython-2.6.6.17-win32-x86.msi");
			});
		}
	}
}
