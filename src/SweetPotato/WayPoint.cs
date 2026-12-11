using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class WayPoint
{
	public enum RandomNpcPointType
	{
		RNPT_PATH_POINT,
		RNPT_111
	}

	public static Dictionary<int, List<WayPoint>> mTemplateListDir = new Dictionary<int, List<WayPoint>>();

	public static Dictionary<long, WayPoint> mTemplateList = new Dictionary<long, WayPoint>();

	public static Dictionary<int, List<WayPoint>> mTemplateGroupDir = new Dictionary<int, List<WayPoint>>();

	public static List<long> mSingleJointList = new List<long>();

	public long id;

	public Vector3 position;

	public long[] joint = new long[4];

	public short group;

	public int eventGroup;

	public int flagTuoLiKaSi;

	public static float MIN_X = -256f;

	public static float MIN_Z = -256f;

	public static float BLOCK_LENGTH = 64f;

	public static float MAX_X = 2560f;

	public static float MAX_Z = 2560f;

	public static int COUNT_X = (int)((MAX_X - MIN_X) / BLOCK_LENGTH);

	public static int COUNT_Z = (int)((MAX_Z - MIN_Z) / BLOCK_LENGTH);

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WayPoint wayPoint = new WayPoint();
			int num = 0;
			long.TryParse(array[num++], out wayPoint.id);
			wayPoint.position = new Vector3(float.Parse(array[num++]), float.Parse(array[num++]), float.Parse(array[num++]));
			int num2 = 0;
			long.TryParse(array[num++], out wayPoint.joint[0]);
			if (wayPoint.joint[0] != 0L)
			{
				num2++;
			}
			long.TryParse(array[num++], out wayPoint.joint[1]);
			if (wayPoint.joint[1] != 0L)
			{
				num2++;
			}
			long.TryParse(array[num++], out wayPoint.joint[2]);
			if (wayPoint.joint[2] != 0L)
			{
				num2++;
			}
			long.TryParse(array[num++], out wayPoint.joint[3]);
			if (wayPoint.joint[3] != 0L)
			{
				num2++;
			}
			if (num2 == 1 && !mSingleJointList.Contains(wayPoint.id))
			{
				mSingleJointList.Add(wayPoint.id);
			}
			short.TryParse(array[num++], out wayPoint.group);
			int.TryParse(array[num++], out wayPoint.eventGroup);
			int.TryParse(array[num++], out wayPoint.flagTuoLiKaSi);
			mTemplateList[wayPoint.id] = wayPoint;
			int indexFromPoint = GetIndexFromPoint(wayPoint.position.x, wayPoint.position.z);
			if (mTemplateListDir.ContainsKey(indexFromPoint))
			{
				mTemplateListDir[indexFromPoint].Add(wayPoint);
			}
			else
			{
				mTemplateListDir.Add(indexFromPoint, new List<WayPoint> { wayPoint });
			}
			if (!mTemplateGroupDir.ContainsKey(wayPoint.group))
			{
				mTemplateGroupDir.Add(wayPoint.group, new List<WayPoint>());
			}
			mTemplateGroupDir[wayPoint.group].Add(wayPoint);
		}
	}

	public static WayPoint GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetIndexFromPoint(float srcX, float srcZ)
	{
		if (srcX < MIN_X || srcZ < MIN_Z || srcX > MAX_X || srcZ > MAX_Z)
		{
			return -1;
		}
		_ = (srcX - MIN_X) / BLOCK_LENGTH;
		return (int)((srcZ - MIN_Z) / BLOCK_LENGTH) * COUNT_X;
	}

	public static List<int> GetAroundIndexFromPoint(float srcX, float srcZ, int around = 1)
	{
		if (srcX < MIN_X || srcZ < MIN_Z || srcX > MAX_X || srcZ > MAX_Z)
		{
			return null;
		}
		int indexFromPoint = GetIndexFromPoint(srcX, srcZ);
		List<int> list = new List<int>();
		for (int i = -around; i <= around; i++)
		{
			int num = i * COUNT_X;
			for (int j = -around; j <= around; j++)
			{
				AddIndex2List(ref list, indexFromPoint + j + num);
			}
		}
		return list;
	}

	public static void AddIndex2List(ref List<int> list, int index)
	{
		int num = COUNT_X * COUNT_Z;
		if (index >= 0 && index < num)
		{
			list.Add(index);
		}
	}

	public static List<Vector3> GetPointList(int id, int count)
	{
		Random.Range(0, 10000);
		List<Vector3> list = new List<Vector3>();
		WayPoint wayPoint = mTemplateList[id];
		list.Add(wayPoint.position);
		return list;
	}

	public static List<Vector3> GetRandomPoint(Vector3 srcPoint, int maxcount, float maxDis, int around = 1)
	{
		List<Vector3> list = new List<Vector3>();
		List<int> aroundIndexFromPoint = GetAroundIndexFromPoint(srcPoint.x, srcPoint.z, around);
		if (aroundIndexFromPoint != null)
		{
			for (int i = 0; i < aroundIndexFromPoint.Count; i++)
			{
				if (!mTemplateListDir.TryGetValue(aroundIndexFromPoint[i], out var value))
				{
					continue;
				}
				foreach (WayPoint item in value)
				{
					if (Vector3.Distance(srcPoint, item.position) < maxDis)
					{
						list.Add(item.position);
						if (list.Count >= maxcount)
						{
							return list;
						}
					}
				}
			}
		}
		return list;
	}

	public static long GetClosestPointIndex(Vector3 srcPoint, int around = 1)
	{
		List<int> aroundIndexFromPoint = GetAroundIndexFromPoint(srcPoint.x, srcPoint.z, around);
		float num = float.MaxValue;
		long result = -1L;
		if (aroundIndexFromPoint != null)
		{
			for (int i = 0; i < aroundIndexFromPoint.Count; i++)
			{
				if (!mTemplateListDir.TryGetValue(aroundIndexFromPoint[i], out var value))
				{
					continue;
				}
				foreach (WayPoint item in value)
				{
					float num2 = Vector3.Distance(srcPoint, item.position);
					if (num2 < num)
					{
						num = num2;
						result = item.id;
					}
				}
			}
		}
		return result;
	}

	public static string GetTableName()
	{
		return "way_point";
	}
}
