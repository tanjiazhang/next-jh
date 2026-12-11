using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class TeamMatePool : MonoBehaviour
{
	public TeamMateUI matePrefab;

	private List<TeamMateUI> mateUIs = new List<TeamMateUI>();

	private void Awake()
	{
		matePrefab.SetActivate(active: false);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		UpdateTeamMate();
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public bool OnMPEventHandler(MPEventArgs mPEventArgs)
	{
		if (mPEventArgs.Type == MPETypes.TeamMateChanged)
		{
			UpdateTeamMate();
		}
		return true;
	}

	public void UpdateTeamMate()
	{
		List<long> deployInfo = TeamManager.Instance.GetDeployInfo();
		if (mateUIs != null)
		{
			foreach (TeamMateUI mateUI in mateUIs)
			{
				mateUI.SetActivate(active: false);
			}
		}
		if (deployInfo == null)
		{
			return;
		}
		int count = mateUIs.Count;
		if (deployInfo.Count > count)
		{
			for (int i = 0; i < deployInfo.Count - count; i++)
			{
				TeamMateUI item = UnityEngine.Object.Instantiate(matePrefab, base.transform, worldPositionStays: false);
				mateUIs.Add(item);
			}
		}
		for (int j = 0; j < deployInfo.Count; j++)
		{
			TeamMateUI teamMateUI = mateUIs[j];
			teamMateUI.GetOrAddComponent<TeamMateUI>().Init(deployInfo[j]);
			teamMateUI.SetActivate(active: true);
		}
	}
}
