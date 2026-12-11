using System.Collections.Generic;
using System.Text.RegularExpressions;
using SweetPotato;
using UnityEngine;

public class EmojiManager : MonoBehaviour
{
	public static Dictionary<int, EmojiPrototype> mTemplateList = new Dictionary<int, EmojiPrototype>();

	public static Dictionary<int, Dictionary<long, EmojiPrototype>> emojiDir = new Dictionary<int, Dictionary<long, EmojiPrototype>>();

	public static void AddProto(EmojiPrototype _DataInfo)
	{
		mTemplateList[_DataInfo.id] = _DataInfo;
		if (!emojiDir.ContainsKey(_DataInfo.group))
		{
			emojiDir.Add(_DataInfo.group, new Dictionary<long, EmojiPrototype>());
		}
		if (!emojiDir[_DataInfo.group].ContainsKey(_DataInfo.name))
		{
			emojiDir[_DataInfo.group].Add(_DataInfo.name, _DataInfo);
		}
	}

	public static string FindAndSetStr(string title)
	{
		string input = title;
		string pattern = "\\[(.*?)\\]";
		foreach (Match item in Regex.Matches(input, pattern))
		{
			EmojiPrototype emojiPrototype = null;
			if (emojiDir.ContainsKey(WorldManager.Instance.m_PlayerEntity.modelClothesId) && emojiPrototype != null)
			{
				title = title.Replace(item.Groups[0].Value, emojiPrototype.des);
			}
		}
		return title;
	}

	public static EmojiPrototype GetEmojiByStr(string title)
	{
		string pattern = "\\[(.*?)\\]";
		foreach (Match item in Regex.Matches(title, pattern))
		{
			_ = item;
			EmojiPrototype emojiPrototype = null;
			if (emojiDir.ContainsKey(WorldManager.Instance.m_PlayerEntity.modelClothesId) && emojiPrototype != null)
			{
				return emojiPrototype;
			}
		}
		return null;
	}

	public static string RemoveEmoji(string title)
	{
		string input = title;
		string pattern = "\\[(.*?)\\]";
		foreach (Match item in Regex.Matches(input, pattern))
		{
			EmojiPrototype emojiPrototype = null;
			if (emojiDir.ContainsKey(WorldManager.Instance.m_PlayerEntity.modelClothesId) && emojiPrototype != null)
			{
				title = title.Replace(item.Groups[0].Value, string.Empty);
			}
		}
		return title;
	}
}
