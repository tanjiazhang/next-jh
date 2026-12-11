using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayReflectionProbeProfile : ScriptableObject
{
	public List<ReflectionProbeTODData> m_probeTODData = new List<ReflectionProbeTODData>();

	public AnimationCurve m_transitionIntensityCurve = AnimationCurve.Constant(0f, 1f, 1f);

	public AnimationCurve m_transitionIntensityCurveRT = AnimationCurve.Constant(0f, 1f, 1f);

	public ProbeTimeMode m_probeTimeMode = ProbeTimeMode.CustomSetTime;

	public ProbeRenderMode m_renderMode = ProbeRenderMode.Sky;

	public bool m_followPlayer = true;

	public float m_renderDistance = 5000f;

	public float m_seaLevelOffset;
}
