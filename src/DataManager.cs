using System.Collections.Generic;
using System.Text.RegularExpressions;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class DataManager
{
	public static string m_ReplaceIStr = "";

	public static string m_ReplaceEStr = "";

	public static string m_ReplaceAStr = "";

	public static string m_ReplaceNStr = "";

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

	private static string GetOrigStringLangById(long id, bool nobr = true)
	{
		string text = Stringlang.GetStr(id).Replace("\\n", "\n");
		text = text.Replace("<color=", "<color=#");
		text = text.Replace(" ", "\u00a0");
		if (nobr)
		{
			return "<nobr>" + text + "</nobr>";
		}
		return text;
	}

	public static string GetOrigStringLangByStr(string STR, bool replaceHuanHang = true, bool nobr = true)
	{
		string text = STR.Replace("\\n", "\n");
		text = text.Replace("<color=", "<color=#");
		text = text.Replace(" ", "\u00a0");
		if (replaceHuanHang)
		{
			text = text.Replace("|", "\u00a0");
		}
		if (nobr)
		{
			return "<nobr>" + text + "</nobr>";
		}
		return text;
	}

	public static string GetBornPointByStr(string STR, int itemid, bool nobr = true)
	{
		string text = STR.Replace("\\n", "\n");
		text = text.Replace("<color=", "<color=#");
		text = text.Replace(" ", "\u00a0");
		text = text.Replace("P", "某");
		text = text.Replace("p", "某");
		if (nobr)
		{
			return "<nobr>" + text + "</nobr>";
		}
		return text;
	}

	public static string GetStringLangById(long strId, MailInfo mailInfo = null)
	{
		string origStringLangById = GetOrigStringLangById(strId);
		string text = ParseString(null, origStringLangById, null, null, null, mailInfo);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return origStringLangById;
	}

	public static bool ReplaceChatViewCustomParam(string key, ref string outtxt)
	{
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			string customReplaceParam = npcChatView.GetCustomReplaceParam(key);
			if (!string.IsNullOrEmpty(customReplaceParam))
			{
				outtxt += customReplaceParam;
				return true;
			}
		}
		return false;
	}

	public static string ParseString(QuestPrototype.QuestCondition condition, string txt, Item item = null, XuanShangQuest m_XuanShangQuest = null, ChuanWenSlotData m_ChuanWenData = null, MailInfo mailInfo = null)
	{
		string outtxt = "";
		for (int i = 0; i < txt.Length; i++)
		{
			if (txt[i] == '{' && i + 2 < txt.Length && txt[i + 2] == '}')
			{
				switch (txt[i + 1])
				{
				case 'A':
				{
					string value5;
					if (!string.IsNullOrEmpty(m_ReplaceAStr))
					{
						outtxt += m_ReplaceAStr;
						m_ReplaceAStr = "";
					}
					else if (m_ChuanWenData != null)
					{
						outtxt += LinkNpc(m_ChuanWenData.mbAcNpcName, m_ChuanWenData.mbNpcId.ToString());
					}
					else if (!ReplaceChatViewCustomParam("A", ref outtxt) && m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("A", out value5))
					{
						outtxt += value5;
					}
					break;
				}
				case 'B':
				{
					string value4;
					if (m_ChuanWenData != null)
					{
						outtxt += LinkNpc(m_ChuanWenData.mbBcNpcName, m_ChuanWenData.mbNpcId.ToString());
					}
					else if (!ReplaceChatViewCustomParam("B", ref outtxt) && m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("B", out value4))
					{
						outtxt += value4;
					}
					break;
				}
				case 'C':
				{
					string value11;
					if (m_ChuanWenData != null)
					{
						outtxt += LinkNpc(m_ChuanWenData.mbNpcName, m_ChuanWenData.mbNpcId.ToString());
					}
					else if (!ReplaceChatViewCustomParam("C", ref outtxt) && m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("C", out value11))
					{
						outtxt += value11;
					}
					break;
				}
				case 'D':
				{
					string value6;
					if (m_ChuanWenData != null)
					{
						outtxt += LinkNpc(m_ChuanWenData.mbBdqNpcName, m_ChuanWenData.mbNpcId.ToString());
					}
					else if (!ReplaceChatViewCustomParam("D", ref outtxt) && m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("D", out value6))
					{
						outtxt += value6;
					}
					break;
				}
				case 'E':
				{
					if (ReplaceChatViewCustomParam("E", ref outtxt))
					{
						break;
					}
					string value3;
					if (item != null)
					{
						int result;
						if (item.m_DesReplaceKV.ContainsKey("E"))
						{
							outtxt += item.m_DesReplaceKV["E"];
						}
						else if (item.Proto_NOS() != null && item.Proto_NOS().type == 2 && item.Proto_NOS().subType == 2 && int.TryParse(item.Proto_NOS().miscvalue3, out result))
						{
							return ParseString(null, Stringlang.GetStr(result), item);
						}
					}
					else if (m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("E", out value3))
					{
						outtxt += value3;
					}
					else if (m_XuanShangQuest != null && m_XuanShangQuest.m_NeedKillNpcItems.Count > 0)
					{
						NeedKillNpcItem needKillNpcItem = m_XuanShangQuest.m_NeedKillNpcItems[0];
						if (!string.IsNullOrEmpty(needKillNpcItem.GetNpcName()))
						{
							outtxt += UnderLine(LinkNpc(Color(needKillNpcItem.GetNpcName(), "b74417"), needKillNpcItem.npcId.ToString()));
						}
					}
					else if (!string.IsNullOrEmpty(m_ReplaceEStr))
					{
						outtxt += m_ReplaceEStr;
						m_ReplaceEStr = "";
					}
					else
					{
						NpcChatView npcChatView2 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
						if (!(npcChatView2 == null) && WorldManager.Instance.GetEntity(npcChatView2.targetNpcId) is NpcEntity npcEntity2)
						{
							outtxt += npcEntity2.GetNpcName();
						}
					}
					break;
				}
				case 'F':
				{
					if (!ReplaceChatViewCustomParam("F", ref outtxt) && m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("F", out var value2))
					{
						outtxt += value2;
					}
					break;
				}
				case 'G':
					if (!ReplaceChatViewCustomParam("G", ref outtxt))
					{
						outtxt += Singleton<SectSystem>.Instance.GetEntitySectName(WorldManager.Instance.m_PlayerEntity.guid);
					}
					break;
				case 'H':
					outtxt += NpcPrototype.GetNameStr(WorldManager.Instance.m_PlayerEntity.heroineId);
					break;
				case 'I':
				{
					if (m_ChuanWenData != null)
					{
						ItemPrototype value7 = null;
						if (ItemPrototype.mTemplateList.TryGetValue(m_ChuanWenData.zcItemId, out value7))
						{
							outtxt += LinkItem(Tools.GetQualityDes(m_ChuanWenData.itemQuality, Stringlang.GetStr(value7.nameId)), value7.nameId.ToString());
						}
						else if (ItemPrototype.mTemplateList.TryGetValue(m_ChuanWenData.mbItemId, out value7))
						{
							outtxt += LinkItem(Tools.GetQualityDes(m_ChuanWenData.itemQuality, Stringlang.GetStr(value7.nameId)), value7.nameId.ToString());
						}
						break;
					}
					if (m_XuanShangQuest != null && m_XuanShangQuest.m_ReplaceDesDic.TryGetValue("I", out var value8))
					{
						outtxt += value8;
						break;
					}
					if (m_XuanShangQuest != null && m_XuanShangQuest.m_NeedItemInfo.itemId > 0)
					{
						if (ItemPrototype.mTemplateList.TryGetValue(m_XuanShangQuest.m_NeedItemInfo.itemId, out var value9))
						{
							string str2 = Stringlang.GetStr(value9.nameId);
							if (!string.IsNullOrEmpty(str2))
							{
								outtxt += UnderLine(Link(Color(str2, "b74417"), $"ITEMID|{m_XuanShangQuest.m_NeedItemInfo.itemId}"));
							}
						}
						break;
					}
					if (!string.IsNullOrEmpty(m_ReplaceIStr))
					{
						outtxt += m_ReplaceIStr;
						m_ReplaceIStr = "";
						break;
					}
					NpcChatView npcChatView5 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
					if (!(npcChatView5 == null))
					{
						ItemPrototype value10 = null;
						if (ItemPrototype.mTemplateList.TryGetValue(npcChatView5.targetItemPropId, out value10))
						{
							string str3 = Stringlang.GetStr(value10.nameId);
							outtxt += str3;
						}
					}
					break;
				}
				case 'J':
				{
					NpcChatView npcChatView4 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
					if (!(npcChatView4 == null) && WorldManager.Instance.GetEntity(npcChatView4.npcid) is NpcEntity npcEntity3)
					{
						outtxt += npcEntity3.GetNpcName();
					}
					break;
				}
				case 'L':
					if (mailInfo != null && WorldManager.Instance.GetEntity(mailInfo.npcGuid) is NpcEntity { savePos: var pos } npcEntity)
					{
						if (npcEntity.m_UnitController != null)
						{
							pos = npcEntity.m_UnitController.Position;
						}
						outtxt = outtxt + MapManager.Instance.GetPosAreaName(pos) + $"({(int)pos.x},{(int)pos.z})";
					}
					break;
				case 'N':
				{
					if (condition != null && (long)condition.condition_type == 4)
					{
						NpcPrototype infoById = NpcPrototype.GetInfoById(condition.condition_id);
						if (infoById != null)
						{
							outtxt += GetOrigStringLangById(infoById.nameId);
						}
					}
					if (!string.IsNullOrEmpty(m_ReplaceNStr))
					{
						outtxt += m_ReplaceNStr;
						break;
					}
					NpcChatView npcChatView3 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
					if (!(npcChatView3 == null) && npcChatView3.targetItemCount != -1)
					{
						outtxt += npcChatView3.targetItemCount;
					}
					break;
				}
				case 'O':
				{
					NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
					if (!(npcChatView == null))
					{
						ItemPrototype value = null;
						if (ItemPrototype.mTemplateList.TryGetValue(npcChatView.targetItemPropId, out value))
						{
							string str = Stringlang.GetStr(value.nameId);
							outtxt += str;
						}
					}
					break;
				}
				case 'P':
					outtxt += WorldManager.Instance.m_PlayerEntity.m_name;
					break;
				case 'R':
					if (m_ChuanWenData != null)
					{
						outtxt += $"{m_ChuanWenData.x:f0},{m_ChuanWenData.z:f0}";
					}
					break;
				case 'X':
					outtxt += "{X}";
					break;
				}
				i += 2;
			}
			else
			{
				outtxt += txt[i];
			}
		}
		return outtxt;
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

	public static string EmojiSet(string str)
	{
		return ParseStrWithSceneInteractiveState(EmojiManager.FindAndSetStr(str));
	}

	public static string ParseStrWithSceneInteractiveState(string str)
	{
		string text = str;
		string pattern = "\\{S:(.*?)\\}";
		MatchCollection matchCollection = Regex.Matches(text, pattern);
		for (int i = 0; i < matchCollection.Count; i++)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.TryGetValue(matchCollection[i].Groups[1].Value, out var value))
			{
				text = text.Replace(matchCollection[i].Groups[0].Value, value.ToString());
			}
		}
		return text;
	}
}
