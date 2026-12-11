using System.Collections.Generic;
using LitJson;

namespace SweetPotato;

public class SomeBoneManager
{
	public NpcEntity m_UnitEntity;

	public Dictionary<int, SomeBone> m_socialunit = new Dictionary<int, SomeBone>();

	public SomeBoneManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		m_socialunit.Clear();
	}

	public void Save(JsonData data)
	{
		if (m_socialunit == null || m_socialunit.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		data["sbValuesGuid"] = new JsonData();
		data["sbValuesHate"] = new JsonData();
		foreach (KeyValuePair<int, SomeBone> item in m_socialunit)
		{
			list.Add(item.Key);
			data["sbValuesGuid"][item.Key.ToString()] = item.Value.guid;
			data["sbValuesHate"][item.Key.ToString()] = item.Value.GetUnitSocialData(SomeDataType.DATA_HATE);
		}
		data["sblist"] = JsonMapper.ToJson(list);
	}

	public void Load(JsonData data)
	{
		m_socialunit = new Dictionary<int, SomeBone>();
		if (!data.Keys.Contains("sblist") || !data.Keys.Contains("sbValuesGuid") || !data.Keys.Contains("sbValuesHate"))
		{
			return;
		}
		foreach (int item in JsonMapper.ToObject<List<int>>(data["sblist"].ToString()))
		{
			SomeBone someBone = new SomeBone();
			_ = (int)data["sbValuesGuid"][item.ToString()];
			int data2 = (int)data["sbValuesHate"][item.ToString()];
			someBone.ChangeUnitSocialData(SomeDataType.DATA_HATE, data2);
			m_socialunit.Add(item, someBone);
		}
	}

	public SomeBone AddUnitSocial(int unitId)
	{
		if (!m_socialunit.TryGetValue(unitId, out var value))
		{
			value = new SomeBone(unitId);
			m_socialunit.Add(unitId, value);
		}
		return value;
	}

	public SomeBone GetUnitSocial(int unitId)
	{
		SomeBone result = null;
		if (m_socialunit.ContainsKey(unitId))
		{
			result = m_socialunit[unitId];
		}
		return result;
	}

	public void ChangeUnitSocialData(int unitId, SomeDataType dataType, int value, bool bshow = false)
	{
		AddUnitSocial(unitId).ChangeUnitSocialData(dataType, value);
		if (bshow)
		{
			string text = null;
			switch (dataType)
			{
			case SomeDataType.DATA_HAO_GAN:
				text = string.Format(LocalString.haoganadd, NpcPrototype.GetNameStr(unitId), value);
				break;
			case SomeDataType.DATA_SHAN_E:
				text = string.Format(LocalString.shanechange, value);
				break;
			}
			HintUILayer.Instance.PopMsgBox(text);
		}
	}

	public int GetUnitSocialData(int unitId, SomeDataType dataType)
	{
		int result = 0;
		if (m_socialunit.TryGetValue(unitId, out var value))
		{
			result = value.GetUnitSocialData(dataType);
		}
		return result;
	}
}
