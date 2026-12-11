using System.Collections.Generic;
using System.IO;

namespace SweetPotato;

public class HireManager
{
	private Dictionary<int, List<int>> ChacheHired = new Dictionary<int, List<int>>();

	public void Load(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int shopId = reader.ReadInt32();
			int num2 = reader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				int guid = reader.ReadInt32();
				try
				{
					AddToHireLog(shopId, guid);
				}
				catch
				{
				}
			}
		}
	}

	public void Save(BinaryWriter writer)
	{
		writer.Write(ChacheHired.Count);
		foreach (KeyValuePair<int, List<int>> item in ChacheHired)
		{
			writer.Write(item.Key);
			writer.Write(item.Value.Count);
			foreach (int item2 in item.Value)
			{
				writer.Write(item2);
			}
		}
	}

	public bool AddToHireLog(int _shopId, int _guid)
	{
		if (HasBeHired(_shopId, _guid))
		{
			return false;
		}
		if (!ChacheHired.ContainsKey(_shopId))
		{
			ChacheHired.Add(_shopId, new List<int>());
		}
		ChacheHired[_shopId].Add(_guid);
		return true;
	}

	public bool HasBeHired(int _shopId, int _guid)
	{
		if (!ChacheHired.ContainsKey(_shopId))
		{
			return false;
		}
		return ChacheHired[_shopId].Contains(_guid);
	}

	public void RemoveFromHireLog(int _guid)
	{
		int num = 0;
		foreach (KeyValuePair<int, List<int>> item in ChacheHired)
		{
			foreach (int item2 in item.Value)
			{
				if (_guid == item2)
				{
					num = item.Key;
					break;
				}
			}
			if (num != 0)
			{
				break;
			}
		}
		if (num != 0)
		{
			ChacheHired[num].Remove(_guid);
		}
	}
}
