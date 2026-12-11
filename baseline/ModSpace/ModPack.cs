using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LitJson;

namespace ModSpace;

[Serializable]
public class ModPack
{
	public ulong publishedFileId;

	public string fileName = "";

	public string title = "New Title";

	public string contentFolder = "";

	public string changeNote = "Version 1.0";

	public string description = "no description";

	public string previewUrl = "";

	public string metadata = "";

	public int visibility;

	public int modId;

	public List<string> tags = new List<string>();

	public static ModPack Load(string filename)
	{
		ModPack modPack = null;
		using (FileStream input = new FileStream(filename, FileMode.Open))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			JsonData jsonData = JsonMapper.ToObject(binaryReader.ReadString());
			modPack = new ModPack();
			modPack.fileName = filename;
			if (jsonData.Keys.Contains("publishedFileId"))
			{
				long num = (long)jsonData["publishedFileId"];
				modPack.publishedFileId = (ulong)num;
			}
			if (jsonData.Keys.Contains("fileName"))
			{
				modPack.fileName = jsonData["fileName"].ToString();
			}
			if (jsonData.Keys.Contains("title"))
			{
				modPack.title = jsonData["title"].ToString();
			}
			if (jsonData.Keys.Contains("contentFolder"))
			{
				modPack.contentFolder = jsonData["contentFolder"].ToString();
			}
			if (jsonData.Keys.Contains("changeNote"))
			{
				modPack.changeNote = jsonData["changeNote"].ToString();
			}
			if (jsonData.Keys.Contains("description"))
			{
				modPack.description = jsonData["description"].ToString();
			}
			if (jsonData.Keys.Contains("previewUrl"))
			{
				modPack.previewUrl = jsonData["previewUrl"].ToString();
			}
			if (jsonData.Keys.Contains("metadata"))
			{
				modPack.metadata = jsonData["metadata"].ToString();
			}
			if (jsonData.Keys.Contains("visibility"))
			{
				modPack.visibility = (int)jsonData["visibility"];
			}
			if (jsonData.Keys.Contains("modId"))
			{
				modPack.modId = (int)jsonData["modId"];
			}
			if (jsonData.Keys.Contains("tags"))
			{
				modPack.tags = JsonMapper.ToObject<List<string>>(jsonData["tags"].ToString());
			}
		}
		return modPack;
	}

	private int GenerateModId()
	{
		return (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
	}

	public void Save(string filename)
	{
		JsonMapper.ToJson(this);
		if (File.Exists(filename))
		{
			File.Delete(filename);
		}
		modId = GenerateModId();
		using FileStream output = new FileStream(filename, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		string value = PrettyPrintJson(new JsonData
		{
			["publishedFileId"] = (long)publishedFileId,
			["fileName"] = fileName,
			["title"] = title,
			["contentFolder"] = contentFolder,
			["changeNote"] = changeNote,
			["description"] = description,
			["previewUrl"] = previewUrl,
			["metadata"] = metadata,
			["visibility"] = visibility,
			["modId"] = modId,
			["tags"] = JsonMapper.ToJson(tags)
		}.ToJson());
		binaryWriter.Write(value);
	}

	public static string PrettyPrintJson(string json)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		foreach (char c in json)
		{
			if (flag)
			{
				flag = false;
				stringBuilder.Append(c);
				continue;
			}
			switch (c)
			{
			case '\\':
				flag = true;
				stringBuilder.Append(c);
				continue;
			case '"':
				flag2 = !flag2;
				stringBuilder.Append(c);
				continue;
			}
			if (!flag2)
			{
				switch (c)
				{
				case '[':
				case '{':
					stringBuilder.Append(c);
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(new string(' ', ++num * 4));
					break;
				case ']':
				case '}':
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(new string(' ', --num * 4));
					stringBuilder.Append(c);
					break;
				case ',':
					stringBuilder.Append(c);
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(new string(' ', num * 4));
					break;
				case ':':
					stringBuilder.Append(c);
					stringBuilder.Append(' ');
					break;
				default:
					stringBuilder.Append(c);
					break;
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
