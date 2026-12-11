using UnityEngine;

namespace ModSpace;

public static class Tools
{
	public static bool IsStrAvailable(string str)
	{
		if (!string.IsNullOrEmpty(str) && !string.IsNullOrWhiteSpace(str))
		{
			return str != "0";
		}
		return false;
	}

	public static int[] SplitToIntArray(string src, char split, bool needCheckEmpty = true)
	{
		if (needCheckEmpty && !IsStrAvailable(src))
		{
			return null;
		}
		string[] array = src.Split(split);
		if (array.Length != 0)
		{
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out array2[i]);
			}
			return array2;
		}
		return null;
	}

	public static string GetQualityColorStr(int quality, ColorType colorType = ColorType.CZX)
	{
		string result = "<color=#E4F5E8>{0}</color>";
		switch (colorType)
		{
		case ColorType.CZX:
			switch (quality)
			{
			case 0:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 1:
				result = "<color=#3AD67C>{0}</color>";
				break;
			case 2:
				result = "<color=#5DBCF3>{0}</color>";
				break;
			case 3:
				result = "<color=#BA7EFE>{0}</color>";
				break;
			case 4:
				result = "<color=#FFDA5A>{0}</color>";
				break;
			case 5:
				result = "<color=#FF0000>{0}</color>";
				break;
			case 6:
				result = "<color=#FF0000>{0}</color>";
				break;
			}
			break;
		case ColorType.XJ:
			switch (quality)
			{
			case 0:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 1:
				result = "<color=#3AD67C>{0}</color>";
				break;
			case 2:
				result = "<color=#5DBCF3>{0}</color>";
				break;
			case 3:
				result = "<color=#BA7EFE>{0}</color>";
				break;
			case 4:
				result = "<color=#FFDA5A>{0}</color>";
				break;
			case 5:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 6:
				result = "<color=#FF0000>{0}</color>";
				break;
			}
			break;
		}
		return result;
	}

	public static void SetActivate<T>(this T component, bool active) where T : Component
	{
		if (!(component == null) && component.gameObject.activeSelf != active)
		{
			component.gameObject.SetActivate(active);
		}
	}

	public static void SetActivate(this GameObject gameObject, bool active)
	{
		if (!(gameObject == null) && gameObject.activeSelf != active)
		{
			gameObject.SetActive(active);
		}
	}
}
