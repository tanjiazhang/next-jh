using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class LocalExtention
{
	public static void SetLocalText(this Text Text, string text, params object[] o)
	{
		if (o != null && o.Length != 0)
		{
			try
			{
				text = string.Format(text, o);
			}
			catch (Exception)
			{
			}
		}
		if (Text.text == text)
		{
			return;
		}
		LocalText[] components = Text.GetComponents<LocalText>();
		if (components != null)
		{
			LocalText[] array = components;
			foreach (LocalText obj in array)
			{
				obj.id = 0;
				obj.param = null;
			}
		}
		Text.text = text;
	}

	public static void SetLocalText(this TMP_Text Text, string text, params object[] o)
	{
		if (o != null && o.Length != 0)
		{
			try
			{
				text = string.Format(text, o);
			}
			catch (Exception)
			{
			}
		}
		if (Text.text == text)
		{
			return;
		}
		LocalText[] components = Text.GetComponents<LocalText>();
		if (components != null)
		{
			LocalText[] array = components;
			foreach (LocalText obj in array)
			{
				obj.id = 0;
				obj.param = null;
			}
		}
		Text.text = text;
	}

	public static void SetLocalText(this TMP_InputField inputField, string text, params object[] o)
	{
	}

	public static void SetLocalText(this Text Text, int key, string defaultValue, params object[] o)
	{
		string text = Singleton<LocalMgr>.Instance.GetStr(key, defaultValue);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (o != null && o.Length != 0)
		{
			try
			{
				text = string.Format(text, o);
			}
			catch (Exception)
			{
			}
		}
		if (Text.text == text)
		{
			return;
		}
		LocalText[] components = Text.GetComponents<LocalText>();
		if (components != null)
		{
			LocalText[] array = components;
			foreach (LocalText obj in array)
			{
				obj.id = key;
				obj.param = o;
				obj.defaultVaule = defaultValue;
			}
		}
		Text.text = text;
	}

	public static void SetLocalText(this TMP_Text Text, int key, string defaultValue, params object[] o)
	{
		string text = Singleton<LocalMgr>.Instance.GetStr(key, defaultValue);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (o != null && o.Length != 0)
		{
			try
			{
				text = string.Format(text, o);
			}
			catch (Exception)
			{
			}
		}
		if (Text.text == text)
		{
			return;
		}
		LocalText[] components = Text.GetComponents<LocalText>();
		if (components != null)
		{
			LocalText[] array = components;
			foreach (LocalText obj in array)
			{
				obj.id = key;
				obj.param = o;
				obj.defaultVaule = defaultValue;
			}
		}
		Text.text = text;
	}

	public static void AddLocalOptions(this TMP_Dropdown dropdown, List<string> options, bool needClear = true)
	{
		if (needClear)
		{
			dropdown.ClearOptions();
		}
		if (options == null || options.Count <= 0)
		{
			return;
		}
		LocalText[] components = dropdown.captionText.GetComponents<LocalText>();
		if (components != null)
		{
			LocalText[] array = components;
			foreach (LocalText obj in array)
			{
				obj.id = 0;
				obj.param = null;
			}
		}
		dropdown.AddOptions(options);
	}

	public static void SetLocalImage(this Image image, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		LocalImage[] components = image.GetComponents<LocalImage>();
		if (components != null)
		{
			LocalImage[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].path = path;
			}
		}
		Sprite sprite = ResourceManager.Instance.GetSprite(path);
		if (!(sprite == null))
		{
			image.sprite = sprite;
		}
	}
}
