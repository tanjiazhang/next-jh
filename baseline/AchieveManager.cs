using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class AchieveManager
{
	public static AchieveManager Instance = new AchieveManager();

	public List<int> achieve_progress = new List<int>();

	[SerializeField]
	public Dictionary<int, List<int>> achieve_progresswithgirls = new Dictionary<int, List<int>>();

	private AchieveManager()
	{
	}

	private void Update()
	{
	}

	public int getallpoint()
	{
		int num = 0;
		foreach (int item in achieve_progress)
		{
			num += GameEnd.mTemplateList[item].rewardpoint;
		}
		return num;
	}
}
