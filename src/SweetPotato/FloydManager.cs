using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class FloydManager : Singleton<FloydManager>
{
	public static bool s_Loaded;

	private static string path = Application.dataPath + "/Resources/floyd";

	private static int wholeMapFloydGuid = 88888888;

	private Dictionary<int, Floyd> partFloyds = new Dictionary<int, Floyd>();

	private Floyd wholeMapFloyd;

	private Dictionary<int, List<long>> edgeWayPointsDir = new Dictionary<int, List<long>>();

	public void InitData()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (KeyValuePair<int, List<WayPoint>> item in WayPoint.mTemplateGroupDir)
		{
			Floyd floyd = new Floyd();
			floyd.CreateByWayPoint(item.Key, item.Value);
			partFloyds.Add(item.Key, floyd);
		}
		wholeMapFloyd = new Floyd();
		wholeMapFloyd.guid = wholeMapFloydGuid;
		List<int> list = new List<int>();
		List<Vertex> list2 = new List<Vertex>();
		List<Edge> list3 = new List<Edge>();
		Dictionary<short, List<short>> dictionary = new Dictionary<short, List<short>>();
		foreach (KeyValuePair<long, WayPoint> mTemplate in WayPoint.mTemplateList)
		{
			WayPoint infoById = WayPoint.GetInfoById(mTemplate.Key);
			long[] joint = mTemplate.Value.joint;
			foreach (long num in joint)
			{
				WayPoint infoById2 = WayPoint.GetInfoById(num);
				if (infoById2 == null)
				{
					if (num != 0L)
					{
						DebugManager.ExDebugLogErrorFormat("WayPoint,id:{0}中的joint:{1}点不存在", mTemplate.Key, num);
					}
				}
				else
				{
					if (infoById2.group == mTemplate.Value.group)
					{
						continue;
					}
					if (!edgeWayPointsDir.ContainsKey(mTemplate.Value.group))
					{
						edgeWayPointsDir.Add(mTemplate.Value.group, new List<long>());
					}
					if (!edgeWayPointsDir[mTemplate.Value.group].Contains(infoById.id))
					{
						edgeWayPointsDir[mTemplate.Value.group].Add(infoById.id);
					}
					if (!edgeWayPointsDir.ContainsKey(infoById2.group))
					{
						edgeWayPointsDir.Add(infoById2.group, new List<long>());
					}
					if (!edgeWayPointsDir[infoById2.group].Contains(infoById2.id))
					{
						edgeWayPointsDir[infoById2.group].Add(infoById2.id);
					}
					if (!list.Contains((short)(infoById.id - 100000)))
					{
						list.Add((short)(infoById.id - 100000));
						list2.Add(new Vertex((short)(infoById.id - 100000)));
					}
					Edge edge = new Edge((short)(infoById2.id - 100000), (short)(infoById.id - 100000), (short)Vector3.Distance(infoById.position, infoById2.position));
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
						list3.Add(edge);
					}
				}
			}
		}
		foreach (KeyValuePair<int, List<long>> item2 in edgeWayPointsDir)
		{
			for (int j = 0; j < item2.Value.Count; j++)
			{
				WayPoint infoById3 = WayPoint.GetInfoById(item2.Value[j]);
				for (int k = j + 1; k < item2.Value.Count; k++)
				{
					WayPoint infoById4 = WayPoint.GetInfoById(item2.Value[k]);
					Edge edge2 = new Edge((short)(infoById4.id - 100000), (short)(infoById3.id - 100000), (short)Vector3.Distance(infoById3.position, infoById4.position));
					if ((!dictionary.ContainsKey(edge2.tail) || !dictionary[edge2.tail].Contains(edge2.head)) && (!dictionary.ContainsKey(edge2.head) || !dictionary[edge2.head].Contains(edge2.tail)))
					{
						if (!dictionary.ContainsKey(edge2.tail))
						{
							dictionary.Add(edge2.tail, new List<short>());
						}
						if (!dictionary.ContainsKey(edge2.head))
						{
							dictionary.Add(edge2.head, new List<short>());
						}
						dictionary[edge2.tail].Add(edge2.head);
						dictionary[edge2.head].Add(edge2.tail);
						list3.Add(edge2);
					}
				}
			}
		}
		wholeMapFloyd.GraphAndCalculate(list2, list3);
		stopwatch.Stop();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("InitData   Use " + stopwatch.ElapsedMilliseconds + "ms");
		}
	}

	public void Save()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (File.Exists(path + ".txt"))
		{
			File.Delete(path + ".txt");
		}
		try
		{
			JsonData jsonData = new JsonData();
			jsonData["edgeWayPointsDir"] = JsonMapper.ToJson(edgeWayPointsDir);
			JsonData jsonData2 = new JsonData();
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, Floyd> partFloyd in partFloyds)
			{
				try
				{
					partFloyd.Value.Save(jsonData2);
					list.Add(partFloyd.Key);
				}
				catch (Exception ex)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("entity {0} save error", partFloyd.Key);
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat(ex.StackTrace);
					}
					throw ex;
				}
			}
			wholeMapFloyd.Save(jsonData2);
			list.Add(wholeMapFloyd.guid);
			jsonData["allFloydIds"] = JsonMapper.ToJson(list);
			jsonData["saveFloyds"] = jsonData2;
			string value = jsonData.ToJson();
			StreamWriter streamWriter = new FileInfo(path + ".txt").CreateText();
			streamWriter.WriteLine(value);
			streamWriter.Flush();
			streamWriter.Dispose();
			streamWriter.Close();
		}
		catch (Exception ex2)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("saving error " + ex2.Message + " This came from " + ex2.StackTrace);
			}
		}
		stopwatch.Stop();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("Save   Use " + stopwatch.ElapsedMilliseconds + "ms");
		}
	}

	public void Load()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		s_Loaded = true;
		if (!AppGame.Instance.mbCreateFloyd)
		{
			JsonData jsonData = null;
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("Load From Path");
			}
			jsonData = JsonMapper.ToObject((Resources.Load("floyd", typeof(TextAsset)) as TextAsset).text);
			if (jsonData != null)
			{
				Load(jsonData);
			}
		}
		stopwatch.Stop();
		DebugManager.ExDebugLog("Load   Use " + stopwatch.ElapsedMilliseconds + "ms");
	}

	private void Load(JsonData jsonData)
	{
		if (jsonData.Keys.Contains("edgeWayPointsDir"))
		{
			edgeWayPointsDir = JsonMapper.ToObject<Dictionary<int, List<long>>>(jsonData["edgeWayPointsDir"].ToString());
		}
		if (!jsonData.Keys.Contains("allFloydIds") || !jsonData.Keys.Contains("saveFloyds"))
		{
			return;
		}
		List<int> list = JsonMapper.ToObject<List<int>>(jsonData["allFloydIds"].ToString());
		List<Task> list2 = new List<Task>();
		foreach (int id in list)
		{
			Task item = Task.Run(delegate
			{
				try
				{
					Floyd floyd = new Floyd();
					floyd.Load(jsonData["saveFloyds"][id.ToString()]);
					if (floyd.guid != wholeMapFloydGuid)
					{
						partFloyds.Add(floyd.guid, floyd);
					}
					else
					{
						wholeMapFloyd = floyd;
					}
				}
				catch (Exception ex)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("{0} entity load error {1}", id, ex);
					}
					throw ex;
				}
			});
			list2.Add(item);
		}
		Task.WaitAll(list2.ToArray());
	}

	private List<Vector3> GetPathPiontPos(WayPoint startWayPoint, WayPoint endWayPoint)
	{
		List<Vector3> list = new List<Vector3>();
		if (startWayPoint == null || endWayPoint == null)
		{
			return list;
		}
		int num = startWayPoint.group;
		int num2 = endWayPoint.group;
		if (!partFloyds.ContainsKey(num) || !partFloyds.ContainsKey(num2))
		{
			return list;
		}
		if (num == num2)
		{
			foreach (short item in partFloyds[num].GetPath((short)(startWayPoint.id - 100000), (short)(endWayPoint.id - 100000)))
			{
				WayPoint infoById = WayPoint.GetInfoById(item + 100000);
				if (infoById != null)
				{
					list.Add(infoById.position);
				}
			}
		}
		else
		{
			float num3 = float.MaxValue;
			WayPoint wayPoint = null;
			if (!edgeWayPointsDir.ContainsKey(num))
			{
				return list;
			}
			foreach (long item2 in edgeWayPointsDir[num])
			{
				WayPoint infoById2 = WayPoint.GetInfoById(item2);
				float num4 = Vector3.Distance(startWayPoint.position, infoById2.position);
				if (num4 < num3)
				{
					num3 = num4;
					wayPoint = infoById2;
				}
			}
			num3 = float.MaxValue;
			WayPoint wayPoint2 = null;
			if (!edgeWayPointsDir.ContainsKey(num2))
			{
				return list;
			}
			foreach (long item3 in edgeWayPointsDir[num2])
			{
				WayPoint infoById3 = WayPoint.GetInfoById(item3);
				float num5 = Vector3.Distance(endWayPoint.position, infoById3.position);
				if (num5 < num3)
				{
					num3 = num5;
					wayPoint2 = infoById3;
				}
			}
			if (wayPoint == null || wayPoint2 == null)
			{
				DebugManager.ExDebugLogErrorFormat("WayPoint配置有错误");
			}
			else
			{
				List<short> list2 = wholeMapFloyd.GetPath((short)(wayPoint.id - 100000), (short)(wayPoint2.id - 100000));
				List<int> list3 = new List<int>();
				Dictionary<int, List<WayPoint>> dictionary = new Dictionary<int, List<WayPoint>>();
				foreach (short item4 in list2)
				{
					WayPoint infoById4 = WayPoint.GetInfoById(item4 + 100000);
					if (infoById4 != null)
					{
						if (!list3.Contains(infoById4.group))
						{
							list3.Add(infoById4.group);
						}
						if (!dictionary.ContainsKey(infoById4.group))
						{
							dictionary.Add(infoById4.group, new List<WayPoint>());
						}
						dictionary[infoById4.group].Add(infoById4);
					}
				}
				foreach (int item5 in list3)
				{
					new List<short>();
					List<WayPoint> value = null;
					if (!dictionary.TryGetValue(item5, out value))
					{
						return list;
					}
					if (value.Count == 0)
					{
						return list;
					}
					WayPoint wayPoint3 = value[0];
					WayPoint wayPoint4 = value[value.Count - 1];
					short num6 = 0;
					short num7 = 0;
					if (item5 == num)
					{
						num6 = (short)(startWayPoint.id - 100000);
						num7 = (short)(wayPoint4.id - 100000);
					}
					else if (item5 == num2)
					{
						num6 = (short)(wayPoint3.id - 100000);
						num7 = (short)(endWayPoint.id - 100000);
					}
					else
					{
						num6 = (short)(wayPoint3.id - 100000);
						num7 = (short)(wayPoint4.id - 100000);
					}
					foreach (short item6 in partFloyds[item5].GetPath(num6, num7))
					{
						WayPoint infoById5 = WayPoint.GetInfoById(item6 + 100000);
						if (infoById5 != null)
						{
							list.Add(infoById5.position);
						}
					}
				}
			}
		}
		return list;
	}

	public List<Vector3> GetPathPiontPos(Vector3 startPos, Vector3 endPos, bool endRandom = true)
	{
		List<Vector3> result = new List<Vector3>();
		WayPoint infoById = WayPoint.GetInfoById(WayPoint.GetClosestPointIndex(startPos));
		WayPoint infoById2 = WayPoint.GetInfoById(WayPoint.GetClosestPointIndex(endPos));
		if (infoById == null || infoById2 == null)
		{
			return result;
		}
		result = GetPathPiontPos(infoById, infoById2);
		if (result.Count > 1)
		{
			if (Vector3.Distance(result[result.Count - 2], result[result.Count - 1]) >= Vector3.Distance(result[result.Count - 2], endPos))
			{
				result.RemoveAt(result.Count - 1);
			}
		}
		else if (result.Count == 1 && Vector3.Distance(startPos, result[result.Count - 1]) >= Vector3.Distance(startPos, endPos))
		{
			result.RemoveAt(result.Count - 1);
		}
		result.Add(endPos);
		Vector3 vector = result[result.Count - 1];
		if (endRandom)
		{
			vector = result[result.Count - 1] + new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f));
		}
		if (MoveComponent.GetPositionOnNavMesh(vector + new Vector3(0f, 5f, 0f), out var hitPos, 10f))
		{
			vector = hitPos;
		}
		result[result.Count - 1] = vector;
		return result;
	}

	public List<Vector3> GetPathPiontPos(Vector3 startPos, UnitController targetUnit)
	{
		List<Vector3> result = new List<Vector3>();
		if (targetUnit == null)
		{
			return result;
		}
		result = GetPathPiontPos(startPos, targetUnit.transform.position);
		float angle = UnityEngine.Random.Range(20, 160);
		float num = UnityEngine.Random.Range(0.9f, 1.2f);
		Vector3 value = Quaternion.AngleAxis(angle, Vector3.up) * targetUnit.transform.forward;
		Vector3 vector = targetUnit.transform.position + Vector3.Normalize(value) * num;
		if (MoveComponent.GetPositionOnNavMesh(vector + new Vector3(0f, 5f, 0f), out var hitPos, 10f))
		{
			vector = hitPos;
		}
		result[result.Count - 1] = vector;
		return result;
	}
}
