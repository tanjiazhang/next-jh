using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class PreSceneProcess : MonoBehaviour
{
	private static string[] mobileSFXHide = new string[4] { "Denglu_ShuiHua", "Denglu_lianyi", "Denglu_TijIWu_kaichang", "Maps_wu" };

	private static readonly List<Light> s_LightsBuffer = new List<Light>();

	private static readonly List<MeshRenderer> s_RenderersBuffer = new List<MeshRenderer>(256);

	private static readonly List<Material> s_MaterialsBuffer = new List<Material>(4);

	private static readonly Dictionary<Shader, bool> shaderCache = new Dictionary<Shader, bool>();

	private static readonly ProfilerMarker m_PreSceneProcessMarker = new ProfilerMarker("PreSceneProcess.Optimized");

	private void OnEnable()
	{
	}
}
