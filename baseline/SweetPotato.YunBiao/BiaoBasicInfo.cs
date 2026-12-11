using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato.YunBiao;

public class BiaoBasicInfo
{
	public int leaderId;

	public int memberId;

	public int memberCount;

	public static List<BiaoBasicInfo> biaoShiList;

	public static List<BiaoBasicInfo> jieFeiList;

	public static float range_JieBiaoTeam;

	public static float distance_DuiZhi;

	public static float time_DuiZhi;

	public static float distance_DuiZhiSelect;

	public static List<Vector3> queuePos;

	static BiaoBasicInfo()
	{
		biaoShiList = new List<BiaoBasicInfo>();
		jieFeiList = new List<BiaoBasicInfo>();
		queuePos = new List<Vector3>
		{
			new Vector3(-0.5f, 0f, 0f),
			new Vector3(0.5f, 0f, 0f),
			new Vector3(-0.5f, 0f, -1f),
			new Vector3(0.5f, 0f, -1f)
		};
		GetInfo();
	}

	private static void GetInfo()
	{
		AddBasicTeamData(CustomDataInfo.GetValue(9), isBiaoShi: true);
		AddBasicTeamData(CustomDataInfo.GetValue(10), isBiaoShi: false);
		range_JieBiaoTeam = float.Parse(CustomDataInfo.GetValue(11));
		distance_DuiZhi = float.Parse(CustomDataInfo.GetValue(6));
		time_DuiZhi = float.Parse(CustomDataInfo.GetValue(7));
		distance_DuiZhiSelect = float.Parse(CustomDataInfo.GetValue(8));
	}

	private static void AddBasicTeamData(string str, bool isBiaoShi)
	{
		BiaoBasicInfo biaoBasicInfo = null;
		string[] array = str.Split(";");
		foreach (string obj in array)
		{
			biaoBasicInfo = new BiaoBasicInfo();
			string[] array2 = obj.Split("|");
			biaoBasicInfo.leaderId = int.Parse(array2[0]);
			string[] array3 = array2[1].Split("&");
			biaoBasicInfo.memberId = int.Parse(array3[0]);
			biaoBasicInfo.memberCount = int.Parse(array3[1]);
			if (isBiaoShi)
			{
				biaoShiList.Add(biaoBasicInfo);
			}
			else
			{
				jieFeiList.Add(biaoBasicInfo);
			}
		}
	}
}
