using System.Collections.Generic;
using UnityEngine;

namespace ModSpace;

public class DataManager
{
	public static string m_ReplaceIStr = "";

	public static string m_ReplaceEStr = "";

	public static string m_ReplaceAStr = "";

	public static string m_ReplaceNStr = "";

	public static string GetStringLangById(long strId)
	{
		string origStringLangById = GetOrigStringLangById(strId);
		string text = ParseString(null, origStringLangById);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return origStringLangById;
	}

	public static string GetCommandName(CommandName comType)
	{
		return comType switch
		{
			CommandName.eOK => "确认", 
			CommandName.eCancel => "取消", 
			CommandName.eReceive => GetOrigStringLangById(510000070L), 
			CommandName.eCool => GetOrigStringLangById(510000071L), 
			CommandName.eLearn => GetOrigStringLangById(510000072L), 
			CommandName.eLevelUp => GetOrigStringLangById(510000073L), 
			CommandName.eBuy => GetOrigStringLangById(510000074L), 
			CommandName.eAck => GetOrigStringLangById(510000075L), 
			_ => null, 
		};
	}

	private static string GetOrigStringLangById(long id)
	{
		return Stringlang.GetStr(id).Replace("\\n", "\n").Replace("<color=", "<color=#")
			.Replace(" ", "\u00a0");
	}

	public static string GetOrigStringLangByStr(string STR, bool replaceHuanHang = true)
	{
		string text = STR.Replace("\\n", "\n");
		text = text.Replace("<color=", "<color=#");
		text = text.Replace(" ", "\u00a0");
		if (replaceHuanHang)
		{
			text = text.Replace("|", "\u00a0");
		}
		return text;
	}

	public static string GetBornPointByStr(string STR, int itemid)
	{
		return STR.Replace("\\n", "\n").Replace("<color=", "<color=#").Replace(" ", "\u00a0")
			.Replace("P", "某")
			.Replace("p", "某");
	}

	public static string ParseString(QuestPrototype.QuestCondition condition, string txt)
	{
		string text = "";
		for (int i = 0; i < txt.Length; i++)
		{
			if (txt[i] == '{' && i + 2 < txt.Length && txt[i + 2] == '}')
			{
				switch (txt[i + 1])
				{
				case 'A':
					if (!string.IsNullOrEmpty(m_ReplaceAStr))
					{
						text += m_ReplaceAStr;
						m_ReplaceAStr = "";
					}
					break;
				case 'X':
					text += "{X}";
					break;
				}
				i += 2;
			}
			else
			{
				text += txt[i];
			}
		}
		return text;
	}

	public static string UnderLine(string str)
	{
		return "<u>" + str + "</u>";
	}

	public static string Link(string str, string id)
	{
		return "<link=\"" + id + "\">" + str + "</link>";
	}

	public static string LinkNpc(string str, string id)
	{
		return "<link=\"NPCID|" + id + "\">" + str + "</link>";
	}

	public static string LinkItem(string str, string id)
	{
		return "<link=\"ITEMID|" + id + "\">" + str + "</link>";
	}

	public static string Color(string str, string color)
	{
		if (string.IsNullOrEmpty(color))
		{
			return str;
		}
		return "<color=#" + color + ">" + str + "</color>";
	}

	public static string ParseString(QuestPrototype.QuestCondition condition, long id = 0L)
	{
		if (condition != null)
		{
			id = condition.txtid;
		}
		string origStringLangById = GetOrigStringLangById(id);
		return ParseString(condition, origStringLangById);
	}

	public static Bounds CalculateRelativeWidgetBounds(RectTransform relativeTo, RectTransform content)
	{
		Bounds b = new Bounds(Vector3.zero, Vector3.zero);
		if (content != null)
		{
			Matrix4x4 toLocal = relativeTo.worldToLocalMatrix;
			GetBounds(content, ref toLocal, ref b);
		}
		return b;
	}

	public static void UIGameObjectSort(List<GameObject> lstobj, Vector3 startPos, int layOutInv, int normalHeight = 80)
	{
		if (lstobj.Count >= 2)
		{
			lstobj[0].transform.localPosition = startPos;
			for (int i = 1; i < lstobj.Count; i++)
			{
				Bounds bounds = CalculateRelativeWidgetBounds(lstobj[i - 1].GetComponent<RectTransform>(), lstobj[i - 1].GetComponent<RectTransform>());
				int num = ((bounds.size.y > (float)normalHeight) ? (-10) : (layOutInv - 10));
				lstobj[i].transform.localPosition = lstobj[i - 1].transform.localPosition + new Vector3(0f, 0f - (bounds.size.y + (float)num), 0f);
			}
		}
	}

	public static void GetBounds(RectTransform content, ref Matrix4x4 toLocal, ref Bounds b)
	{
		Vector3[] array = new Vector3[4];
		content.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector3 point = toLocal.MultiplyPoint3x4(array[i]);
			b.Encapsulate(point);
		}
		int j = 0;
		for (int childCount = content.childCount; j < childCount; j++)
		{
			if (content.GetChild(j).gameObject.activeInHierarchy)
			{
				GetBounds((RectTransform)content.GetChild(j), ref toLocal, ref b);
			}
		}
	}

	public static string ParseStrWithSceneInteractiveState(string str)
	{
		return str;
	}
}
