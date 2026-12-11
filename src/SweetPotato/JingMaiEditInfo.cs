using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class JingMaiEditInfo
{
	public List<int> m_ActiveZhouTianList = new List<int>();

	public Dictionary<int, List<Vector2Int>> m_DirActiveZhouTianTilePath = new Dictionary<int, List<Vector2Int>>();

	public Dictionary<int, List<WordEntryItem>> m_WordEntryListDir = new Dictionary<int, List<WordEntryItem>>();

	public List<int> m_ZhouTianNodeList = new List<int>();

	public List<long> m_SpellEffectList = new List<long>();

	public int planId;

	public bool mbHasData;

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("planId", planId);
		if (m_ActiveZhouTianList != null && m_ActiveZhouTianList.Count != 0)
		{
			data.WritePropertyJson("m_ActiveZhouTianList", m_ActiveZhouTianList);
		}
		if (m_DirActiveZhouTianTilePath != null && m_DirActiveZhouTianTilePath.Count != 0)
		{
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, List<Vector2Int>> item in m_DirActiveZhouTianTilePath)
			{
				dictionary.Add(item.Key, new List<int>());
				dictionary2.Add(item.Key, new List<int>());
				foreach (Vector2Int item2 in item.Value)
				{
					dictionary[item.Key].Add(item2.x);
					dictionary2[item.Key].Add(item2.y);
				}
			}
			data.WritePropertyJson("pathX", dictionary);
			data.WritePropertyJson("pathY", dictionary2);
		}
		if (m_WordEntryListDir != null && m_WordEntryListDir.Count != 0)
		{
			data.WritePropertyJson("m_WordEntryListDir", m_WordEntryListDir);
		}
		if (m_ZhouTianNodeList != null && m_ZhouTianNodeList.Count > 0)
		{
			data.WritePropertyJson("m_ZhouTianNodeList", m_ZhouTianNodeList);
		}
		if (m_SpellEffectList.Count > 0)
		{
			data.WritePropertyJson("m_SpellEffectList", m_SpellEffectList);
		}
		data.WriteProperty("mbHasData", mbHasData);
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("planId"))
		{
			planId = (int)data["planId"];
		}
		if (data.Keys.Contains("m_ActiveZhouTianList"))
		{
			m_ActiveZhouTianList = JsonMapper.ToObject<List<int>>(data["m_ActiveZhouTianList"].ToString());
		}
		if (data.ContainsKey("pathX") && data.ContainsKey("pathY"))
		{
			Dictionary<int, List<int>> dictionary = JsonMapper.ToObject<Dictionary<int, List<int>>>(data["pathX"].ToString());
			Dictionary<int, List<int>> dictionary2 = JsonMapper.ToObject<Dictionary<int, List<int>>>(data["pathY"].ToString());
			foreach (KeyValuePair<int, List<int>> item in dictionary)
			{
				if (!m_DirActiveZhouTianTilePath.ContainsKey(item.Key))
				{
					m_DirActiveZhouTianTilePath.Add(item.Key, new List<Vector2Int>());
				}
				for (int i = 0; i < item.Value.Count; i++)
				{
					m_DirActiveZhouTianTilePath[item.Key].Add(new Vector2Int(item.Value[i], dictionary2[item.Key][i]));
				}
			}
		}
		if (data.Keys.Contains("m_WordEntryListDir"))
		{
			m_WordEntryListDir = JsonMapper.ToObject<Dictionary<int, List<WordEntryItem>>>(data["m_WordEntryListDir"].ToString());
		}
		if (data.Keys.Contains("m_ZhouTianNodeList"))
		{
			m_ZhouTianNodeList = JsonMapper.ToObject<List<int>>(data["m_ZhouTianNodeList"].ToString());
		}
		if (data.Keys.Contains("m_SpellEffectList"))
		{
			m_SpellEffectList = JsonMapper.ToObject<List<long>>(data["m_SpellEffectList"].ToString());
		}
		if (data.Keys.Contains("mbHasData"))
		{
			mbHasData = (bool)data["mbHasData"];
		}
	}
}
