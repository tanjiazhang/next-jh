using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayOverrideVolumeController : MonoBehaviour
{
	[SerializeField]
	private static HDRPTimeOfDayOverrideVolumeController m_instance;

	public List<HDRPTimeOfDayOverrideVolume> m_dayTimeOverrideVolumes = new List<HDRPTimeOfDayOverrideVolume>();

	public List<HDRPTimeOfDayOverrideVolume> m_nightTimeOverrideVolumes = new List<HDRPTimeOfDayOverrideVolume>();

	[SerializeField]
	[HideInInspector]
	private bool m_lastIsDayValue;

	public static HDRPTimeOfDayOverrideVolumeController Instance => m_instance;

	private void OnEnable()
	{
		m_instance = this;
		CheckState(overrideApply: true);
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
		if (Application.isPlaying)
		{
			CheckState();
		}
	}

	public void AddOverrideVolume(HDRPTimeOfDayOverrideVolume volume, OverrideTODType type, bool cleanUpMissing = true)
	{
		if (!(volume != null))
		{
			return;
		}
		switch (type)
		{
		case OverrideTODType.Day:
			if (!m_dayTimeOverrideVolumes.Contains(volume))
			{
				m_dayTimeOverrideVolumes.Add(volume);
			}
			if (m_nightTimeOverrideVolumes.Contains(volume))
			{
				m_nightTimeOverrideVolumes.Remove(volume);
			}
			break;
		case OverrideTODType.Night:
			if (!m_nightTimeOverrideVolumes.Contains(volume))
			{
				m_nightTimeOverrideVolumes.Add(volume);
			}
			if (m_dayTimeOverrideVolumes.Contains(volume))
			{
				m_dayTimeOverrideVolumes.Remove(volume);
			}
			break;
		}
		if (cleanUpMissing)
		{
			CleanUpMissingVolumes(type, cleanAll: true);
		}
		CheckState(overrideApply: true);
	}

	public void RemoveOverrideVolume(HDRPTimeOfDayOverrideVolume volume, OverrideTODType type, bool cleanUpMissing = true)
	{
		if (!(volume != null))
		{
			return;
		}
		switch (type)
		{
		case OverrideTODType.Day:
			if (m_dayTimeOverrideVolumes.Contains(volume))
			{
				m_dayTimeOverrideVolumes.Remove(volume);
			}
			break;
		case OverrideTODType.Night:
			if (m_nightTimeOverrideVolumes.Contains(volume))
			{
				m_nightTimeOverrideVolumes.Remove(volume);
			}
			break;
		}
		if (cleanUpMissing)
		{
			CleanUpMissingVolumes(type, cleanAll: true);
		}
		CheckState(overrideApply: true);
	}

	public void CheckState(bool overrideApply = false)
	{
		HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
		if (instance != null && instance.UseOverrideVolumes)
		{
			bool flag = instance.IsDayTime();
			if (overrideApply)
			{
				m_lastIsDayValue = flag;
				ProcessVolumes(flag);
				instance.ResetOverrideVolumeBlendTime(resetIsInVolume: true);
			}
			else if (flag != m_lastIsDayValue)
			{
				m_lastIsDayValue = flag;
				ProcessVolumes(flag);
				instance.ResetOverrideVolumeBlendTime(resetIsInVolume: true);
			}
		}
	}

	private void SetupOverrideVolumes(HDRPTimeOfDayOverrideVolume volumeObject)
	{
		if (volumeObject != null)
		{
			volumeObject.LoadVolume();
		}
	}

	private void CleanUpMissingVolumes(OverrideTODType type, bool cleanAll = false)
	{
		if (!cleanAll)
		{
			switch (type)
			{
			case OverrideTODType.Day:
			{
				int count2 = m_dayTimeOverrideVolumes.Count;
				while (count2-- > 0)
				{
					if (m_dayTimeOverrideVolumes[count2] == null)
					{
						m_dayTimeOverrideVolumes.RemoveAt(count2);
					}
				}
				break;
			}
			case OverrideTODType.Night:
			{
				int count = m_nightTimeOverrideVolumes.Count;
				while (count-- > 0)
				{
					if (m_nightTimeOverrideVolumes[count] == null)
					{
						m_nightTimeOverrideVolumes.RemoveAt(count);
					}
				}
				break;
			}
			}
			return;
		}
		int count3 = m_dayTimeOverrideVolumes.Count;
		while (count3-- > 0)
		{
			if (m_dayTimeOverrideVolumes[count3] == null)
			{
				m_dayTimeOverrideVolumes.RemoveAt(count3);
			}
		}
		int count4 = m_nightTimeOverrideVolumes.Count;
		while (count4-- > 0)
		{
			if (m_nightTimeOverrideVolumes[count4] == null)
			{
				m_nightTimeOverrideVolumes.RemoveAt(count4);
			}
		}
	}

	private void ProcessVolumes(bool isDay)
	{
		if (isDay)
		{
			if (m_dayTimeOverrideVolumes.Count > 0)
			{
				foreach (HDRPTimeOfDayOverrideVolume dayTimeOverrideVolume in m_dayTimeOverrideVolumes)
				{
					if (dayTimeOverrideVolume != null)
					{
						dayTimeOverrideVolume.enabled = true;
						SetupOverrideVolumes(dayTimeOverrideVolume);
						dayTimeOverrideVolume.ApplyLocalFogVolume(runTimeSyncOnly: true);
					}
				}
			}
			if (m_nightTimeOverrideVolumes.Count <= 0)
			{
				return;
			}
			{
				foreach (HDRPTimeOfDayOverrideVolume nightTimeOverrideVolume in m_nightTimeOverrideVolumes)
				{
					if (nightTimeOverrideVolume != null)
					{
						nightTimeOverrideVolume.enabled = false;
						nightTimeOverrideVolume.ApplyLocalFogVolume(runTimeSyncOnly: true);
					}
				}
				return;
			}
		}
		if (m_dayTimeOverrideVolumes.Count > 0)
		{
			foreach (HDRPTimeOfDayOverrideVolume dayTimeOverrideVolume2 in m_dayTimeOverrideVolumes)
			{
				if (dayTimeOverrideVolume2 != null)
				{
					dayTimeOverrideVolume2.enabled = false;
					dayTimeOverrideVolume2.ApplyLocalFogVolume(runTimeSyncOnly: true);
				}
			}
		}
		if (m_nightTimeOverrideVolumes.Count <= 0)
		{
			return;
		}
		foreach (HDRPTimeOfDayOverrideVolume nightTimeOverrideVolume2 in m_nightTimeOverrideVolumes)
		{
			if (nightTimeOverrideVolume2 != null)
			{
				nightTimeOverrideVolume2.enabled = true;
				SetupOverrideVolumes(nightTimeOverrideVolume2);
				nightTimeOverrideVolume2.ApplyLocalFogVolume(runTimeSyncOnly: true);
			}
		}
	}

	private void EditorUpdate()
	{
		CheckState();
	}
}
