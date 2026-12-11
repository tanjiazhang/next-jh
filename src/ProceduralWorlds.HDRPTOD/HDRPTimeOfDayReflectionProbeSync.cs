using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayReflectionProbeSync : MonoBehaviour
{
	public float m_waitBeforeRefreshTime = 4.5f;

	public ReflectionProbe m_reflectionProbe;

	public HDAdditionalReflectionData m_reflectionProbeData;

	public bool m_refreshOnTODChanged;

	[SerializeField]
	private HDRPTimeOfDay m_timeOfDaySystem;

	private float m_generatedWaitTime = 1f;

	[SerializeField]
	[HideInInspector]
	private float m_lastTimeOfDayValue = -1f;

	private bool m_syncing;

	public float LastTimeOfDayValue
	{
		set
		{
			if (m_lastTimeOfDayValue != value)
			{
				m_lastTimeOfDayValue = value;
				if (m_refreshOnTODChanged)
				{
					StartSync();
				}
			}
		}
	}

	private void Start()
	{
		Setup();
	}

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			Setup();
		}
	}

	private void LateUpdate()
	{
		LastTimeOfDayValue = HDRPTimeOfDayAPI.GetCurrentTime();
	}

	public void StartSync()
	{
		StopSync();
		if (m_reflectionProbe != null && m_reflectionProbeData != null)
		{
			m_generatedWaitTime = Random.Range(m_waitBeforeRefreshTime / 2f, m_waitBeforeRefreshTime);
			m_reflectionProbeData.mode = ProbeSettings.Mode.Realtime;
			m_reflectionProbeData.realtimeMode = ProbeSettings.RealtimeMode.OnDemand;
			StartCoroutine(RefreshAllProbes(m_reflectionProbe));
		}
	}

	public void StopSync()
	{
		StopAllCoroutines();
	}

	public void Setup()
	{
		if (m_reflectionProbe == null)
		{
			m_reflectionProbe = GetComponent<ReflectionProbe>();
		}
		if (m_reflectionProbe != null)
		{
			if (m_reflectionProbeData == null)
			{
				m_reflectionProbeData = m_reflectionProbe.GetComponent<HDAdditionalReflectionData>();
			}
			m_reflectionProbe.RequestRenderNextUpdate();
		}
		if (m_timeOfDaySystem == null)
		{
			m_timeOfDaySystem = HDRPTimeOfDay.Instance;
		}
	}

	private IEnumerator RefreshAllProbes(ReflectionProbe reflectionProbe)
	{
		while (true)
		{
			yield return new WaitForSeconds(m_generatedWaitTime);
			if (reflectionProbe != null && !m_syncing)
			{
				m_syncing = true;
				reflectionProbe.RequestRenderNextUpdate();
			}
			yield return new WaitForEndOfFrame();
			m_syncing = false;
			StopSync();
		}
	}
}
