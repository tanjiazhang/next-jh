using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using Excalibur;
using UnityEngine;

namespace ModSpace;

public class YedScript : UIItemData
{
	public static Dictionary<long, YedScript> mTemplateList = new Dictionary<long, YedScript>();

	[MyCustom(LocalStringType.modreflect_yed_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long m_nScriptId;

	[Name]
	[MyCustom(LocalStringType.modreflect_yed_file_name, LocalStringType.modreflect_yed_file_des, InputGroupType.None, "", false)]
	public string m_strScriptFileName;

	public static int ModReserveId = 0;

	public static void LoadCSV(int modid, string[] array)
	{
		if (array.Length != 0)
		{
			YedScript yedScript = new YedScript();
			int num = 0;
			long.TryParse(array[num++], out yedScript.m_nScriptId);
			yedScript.m_strScriptFileName = array[num++];
			mTemplateList[yedScript.m_nScriptId] = yedScript;
			ModReserveId = Math.Max(ModReserveId, (int)yedScript.m_nScriptId);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public override long GetId()
	{
		return m_nScriptId;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(m_strScriptFileName))
		{
			m_strScriptFileName = $"id_{m_nScriptId}";
		}
		return m_strScriptFileName;
	}

	public override void SetName(string name)
	{
		RenameFile(name, m_strScriptFileName);
		m_strScriptFileName = name;
	}

	public static string GetTableName()
	{
		return "scriptsclient";
	}

	public static bool IsModReserve(long id)
	{
		return id >= 10000000;
	}

	public string ToStringDB()
	{
		return string.Join("#", m_nScriptId, m_strScriptFileName) + "#";
	}

	public static void CreatePrototype()
	{
		YedScript yedScript = new YedScript();
		yedScript.m_nScriptId = ++ModReserveId;
		mTemplateList.Add(yedScript.m_nScriptId, yedScript);
	}

	private static void CreateEmptyGraphML(string filePath)
	{
		XmlWriterSettings settings = new XmlWriterSettings
		{
			Indent = true,
			IndentChars = "  ",
			NewLineOnAttributes = true
		};
		using (XmlWriter xmlWriter = XmlWriter.Create(filePath, settings))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("graphml", "http://graphml.graphdrawing.org/xmlns");
			xmlWriter.WriteStartElement("graph");
			xmlWriter.WriteAttributeString("id", "G");
			xmlWriter.WriteAttributeString("edgedefault", "directed");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		Console.WriteLine("GraphML file created successfully at " + filePath);
	}

	public void RemoveFile()
	{
		string path = $"{Singleton<DataMgr>.Instance.ModWorkPath}/Graphml/Source/{m_strScriptFileName}.graphml";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	public static void OpenFile(string filename)
	{
		string text = $"{Singleton<DataMgr>.Instance.ModWorkPath}/Graphml/Source/{filename}.graphml";
		if (!Directory.Exists(Path.GetDirectoryName(text)))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
		}
		if (!File.Exists(text))
		{
			CreateEmptyGraphML(text);
		}
		string text2 = "C:\\Program Files\\yWorks\\yEd\\yEd.exe";
		try
		{
			Process.Start(text);
			Console.WriteLine("yEd started successfully.");
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error starting yEd: " + ex.Message);
			if (!File.Exists(text2))
			{
				TipForm.Instance.MessageBox.OpenBox("yed未找到，请安装到指定路径" + text2 + "，是否需要安装？", delegate
				{
					Application.OpenURL("https://www.yworks.com/products/yed/download#download");
				});
			}
		}
	}

	public static void RenameFile(string newName, string oldName)
	{
		string text = $"{Singleton<DataMgr>.Instance.ModWorkPath}/Graphml/Source/{oldName}.graphml";
		string text2 = $"{Singleton<DataMgr>.Instance.ModWorkPath}/Graphml/Source/{newName}.graphml";
		if (!Directory.Exists(Path.GetDirectoryName(text)))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
		}
		if (!File.Exists(text))
		{
			if (!File.Exists(text2))
			{
				using (File.Create(text2))
				{
					return;
				}
			}
			return;
		}
		try
		{
			File.Move(text, text2);
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error starting yEd: " + ex.Message);
		}
	}
}
