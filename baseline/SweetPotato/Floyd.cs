using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class Floyd
{
	public int guid;

	private int vexCount;

	private Dictionary<short, short> vexDir = new Dictionary<short, short>();

	private short[,] Fpath;

	public void Save(JsonData jsonData)
	{
		if (!jsonData.ContainsKey(guid.ToString()))
		{
			jsonData[guid.ToString()] = new JsonData();
		}
		jsonData[guid.ToString()]["guid"] = guid;
		jsonData[guid.ToString()]["vexCount"] = vexCount;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<short, short> item in vexDir)
		{
			dictionary.Add(item.Key, item.Value);
		}
		List<int> list = new List<int>();
		for (int i = 0; i < vexCount; i++)
		{
			for (int j = 0; j < vexCount; j++)
			{
				list.Add(Fpath[i, j]);
			}
		}
		jsonData[guid.ToString()]["vexDirTemp"] = JsonMapper.ToJson(dictionary);
		jsonData[guid.ToString()]["list"] = JsonMapper.ToJson(list);
	}

	public void Load(JsonData data)
	{
		guid = (int)data["guid"];
		vexCount = (int)data["vexCount"];
		foreach (KeyValuePair<int, int> item in JsonMapper.ToObject<Dictionary<int, int>>(data["vexDirTemp"].ToString()))
		{
			vexDir.Add((short)item.Key, (short)item.Value);
		}
		List<int> list = JsonMapper.ToObject<List<int>>(data["list"].ToString());
		Fpath = new short[vexCount, vexCount];
		for (int i = 0; i < vexCount; i++)
		{
			for (int j = 0; j < vexCount; j++)
			{
				Fpath[i, j] = (short)list[i * vexCount + j];
			}
		}
	}

	public void CreateByWayPoint(int floydGuid, List<WayPoint> wayPointsList)
	{
		guid = floydGuid;
		List<Vertex> list = new List<Vertex>();
		List<Edge> list2 = new List<Edge>();
		Dictionary<short, List<short>> dictionary = new Dictionary<short, List<short>>();
		foreach (WayPoint wayPoints in wayPointsList)
		{
			if (wayPoints == null)
			{
				continue;
			}
			list.Add(new Vertex((short)(wayPoints.id - 100000)));
			long[] joint = wayPoints.joint;
			foreach (long num in joint)
			{
				WayPoint infoById = WayPoint.GetInfoById(num);
				if (infoById == null || !wayPointsList.Contains(infoById))
				{
					continue;
				}
				Edge edge = new Edge((short)(num - 100000), (short)(wayPoints.id - 100000), (short)Vector3.Distance(wayPoints.position, infoById.position));
				if ((!dictionary.ContainsKey(edge.tail) || !dictionary[edge.tail].Contains(edge.head)) && (!dictionary.ContainsKey(edge.head) || !dictionary[edge.head].Contains(edge.tail)))
				{
					if (!dictionary.ContainsKey(edge.tail))
					{
						dictionary.Add(edge.tail, new List<short>());
					}
					if (!dictionary.ContainsKey(edge.head))
					{
						dictionary.Add(edge.head, new List<short>());
					}
					dictionary[edge.tail].Add(edge.head);
					dictionary[edge.head].Add(edge.tail);
					list2.Add(edge);
				}
			}
		}
		GraphAndCalculate(list, list2);
	}

	public void GraphAndCalculate(List<Vertex> vexList, List<Edge> edgeList)
	{
		vexDir.Clear();
		if (vexList.Count == 0 || edgeList.Count == 0)
		{
			return;
		}
		short[,] array = new short[vexList.Count, vexList.Count];
		for (short num = 0; num < vexList.Count; num++)
		{
			vexDir.Add(vexList[num].data, num);
			for (short num2 = 0; num2 < vexList.Count; num2++)
			{
				if (num != num2)
				{
					array[num, num2] = short.MaxValue;
				}
			}
		}
		vexCount = vexList.Count;
		for (short num3 = 0; num3 < edgeList.Count; num3++)
		{
			short num4 = vexDir[edgeList[num3].tail];
			short num5 = vexDir[edgeList[num3].head];
			array[num4, num5] = edgeList[num3].width;
			array[num5, num4] = edgeList[num3].width;
		}
		short[,] array2 = array;
		Fpath = new short[vexCount, vexCount];
		for (short num6 = 0; num6 < vexCount; num6++)
		{
			for (short num7 = 0; num7 < vexCount; num7++)
			{
				Fpath[num6, num7] = vexList[num7].data;
			}
		}
		for (short num8 = 0; num8 < vexCount; num8++)
		{
			for (short num9 = 0; num9 < vexCount; num9++)
			{
				for (short num10 = 0; num10 < vexCount; num10++)
				{
					if (array2[num9, num10] > array2[num9, num8] + array2[num8, num10])
					{
						array2[num9, num10] = (short)(array2[num9, num8] + array2[num8, num10]);
						Fpath[num9, num10] = Fpath[num9, num8];
					}
				}
			}
		}
	}

	public List<short> GetPath(short startPointId, short endPointId)
	{
		List<short> list = new List<short>();
		if (vexDir.ContainsKey(startPointId) && vexDir.ContainsKey(endPointId))
		{
			short num = vexDir[startPointId];
			short num2 = vexDir[endPointId];
			for (short num3 = Fpath[num, num2]; num3 != endPointId; num3 = Fpath[vexDir[num3], vexDir[endPointId]])
			{
				list.Add(num3);
			}
			list.Add(endPointId);
			if (startPointId != endPointId)
			{
				list.Insert(0, startPointId);
			}
		}
		return list;
	}
}
