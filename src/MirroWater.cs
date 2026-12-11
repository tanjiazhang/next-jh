using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class MirroWater : MonoBehaviour
{
	public enum WaterMode
	{
		Refractive = 1,
		Reflective,
		Both
	}

	public WaterMode m_WaterMode = WaterMode.Both;

	[HideInInspector]
	public bool m_bUseRenderTexture = true;

	public bool m_bUseDepthTexure = true;

	public bool m_DisablePixelLights = true;

	public int m_TextureSize = 256;

	public float m_ClipPlaneOffset = 0.07f;

	public float m_ReflectCullDist = 80f;

	private float[] m_ReflectCullDists = new float[32];

	public float m_RefractCullDist = 80f;

	private float[] m_RefractCullDists = new float[32];

	private float[] m_OriginalCullDists = new float[32];

	public LayerMask m_ReflectLayers = -1;

	public LayerMask m_ReflectNotCullLayers = 0;

	public LayerMask m_RefractLayers = -1;

	public LayerMask m_RefractNotCullLayers = 0;

	public Material m_matWater;

	private Dictionary<Camera, Camera> m_ReflectionCameras = new Dictionary<Camera, Camera>();

	private Dictionary<Camera, Camera> m_RefractionCameras = new Dictionary<Camera, Camera>();

	private Dictionary<Camera, Camera> m_DepthCameras = new Dictionary<Camera, Camera>();

	private RenderTexture m_ReflectionTexture;

	private RenderTexture m_RefractionTexture;

	private RenderTexture m_CustomDepthTexture;

	public RenderTexture m_RefractionExtTex;

	public RenderTexture m_ReflectionExtTex;

	private int m_OldReflectionTextureSize;

	private int m_OldRefractionTextureSize;

	private int m_OldCustomDepthTextureSize;

	private static bool s_InsideWater;

	private bool m_bSetCullDistance = true;

	private void Awake()
	{
		for (int i = 0; i < 32; i++)
		{
			m_OriginalCullDists[i] = 0f;
		}
		m_bSetCullDistance = true;
		if (m_matWater == null)
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null)
			{
				m_matWater = component.sharedMaterial;
			}
		}
	}

	public void SetCullDistance(bool set)
	{
		m_bSetCullDistance = set;
	}

	public void OnWillRenderObject()
	{
		if (!base.enabled || !GetComponent<Renderer>() || !GetComponent<Renderer>().sharedMaterial || !GetComponent<Renderer>().enabled || !m_bUseRenderTexture)
		{
			return;
		}
		Camera current = Camera.current;
		if (!current)
		{
			return;
		}
		current.depthTextureMode = DepthTextureMode.None;
		if (s_InsideWater)
		{
			return;
		}
		s_InsideWater = true;
		_ = m_WaterMode;
		CreateWaterObjects(current, out var reflectionCamera, out var refractionCamera, out var depthCamera);
		Vector3 position = base.transform.position;
		Vector3 up = Vector3.up;
		int pixelLightCount = QualitySettings.pixelLightCount;
		if (m_DisablePixelLights)
		{
			QualitySettings.pixelLightCount = 0;
		}
		bool flag = m_WaterMode == WaterMode.Reflective || m_WaterMode == WaterMode.Both;
		bool flag2 = m_WaterMode == WaterMode.Refractive || m_WaterMode == WaterMode.Both;
		if (m_bSetCullDistance)
		{
			for (int i = 0; i < 32; i++)
			{
				m_RefractCullDists[i] = m_RefractCullDist;
				m_ReflectCullDists[i] = m_ReflectCullDist;
			}
		}
		else
		{
			for (int j = 0; j < 32; j++)
			{
				m_RefractCullDists[j] = 0f;
				m_ReflectCullDists[j] = 0f;
			}
		}
		_ = Shader.globalMaximumLOD;
		if (m_bUseDepthTexure)
		{
			depthCamera.worldToCameraMatrix = current.worldToCameraMatrix;
			Vector3 vector = current.transform.rotation * Vector3.forward;
			Vector3 point = current.transform.position + vector * 1000f;
			Vector3 vector2 = depthCamera.worldToCameraMatrix.MultiplyPoint3x4(point);
			Matrix4x4 matrix4x = (depthCamera.projectionMatrix = current.projectionMatrix);
			_ = matrix4x * new Vector4(vector2.x, vector2.y, vector2.z, 1f);
			depthCamera.depthTextureMode = DepthTextureMode.None;
			depthCamera.transform.position = current.transform.position;
			depthCamera.transform.rotation = current.transform.rotation;
			depthCamera.targetTexture = m_CustomDepthTexture;
			Shader shader = Shader.Find("Custom/DepthRender");
			depthCamera.SetReplacementShader(shader, "");
			depthCamera.backgroundColor = Color.white;
			depthCamera.clearFlags = CameraClearFlags.Color;
			depthCamera.cullingMask = -17 & m_RefractNotCullLayers.value;
			depthCamera.layerCullDistances = m_OriginalCullDists;
			depthCamera.Render();
			depthCamera.clearFlags = CameraClearFlags.Nothing;
			depthCamera.cullingMask = -17 & ~m_RefractNotCullLayers.value & m_RefractLayers.value;
			depthCamera.layerCullSpherical = true;
			depthCamera.layerCullDistances = m_RefractCullDists;
			depthCamera.Render();
			GetComponent<Renderer>().sharedMaterial.SetTexture("_CustomDepthTex", m_CustomDepthTexture);
		}
		if (flag2)
		{
			refractionCamera.worldToCameraMatrix = current.worldToCameraMatrix;
			Vector4 clipPlane = CameraSpacePlane(refractionCamera, position, up, -1f);
			Matrix4x4 projection = current.projectionMatrix;
			CalculateObliqueMatrix(ref projection, clipPlane);
			refractionCamera.projectionMatrix = projection;
			refractionCamera.transform.position = current.transform.position;
			refractionCamera.transform.rotation = current.transform.rotation;
			refractionCamera.depthTextureMode = DepthTextureMode.None;
			refractionCamera.targetTexture = m_RefractionTexture;
			CameraClearFlags clearFlags = refractionCamera.clearFlags;
			refractionCamera.cullingMask = -17 & m_RefractNotCullLayers.value;
			refractionCamera.layerCullDistances = m_OriginalCullDists;
			refractionCamera.Render();
			refractionCamera.clearFlags = CameraClearFlags.Nothing;
			refractionCamera.cullingMask = -17 & ~m_RefractNotCullLayers.value & m_RefractLayers.value;
			refractionCamera.layerCullSpherical = true;
			refractionCamera.layerCullDistances = m_RefractCullDists;
			refractionCamera.Render();
			refractionCamera.clearFlags = clearFlags;
			GetComponent<Renderer>().sharedMaterial.SetTexture("_RefractionTex", m_RefractionTexture);
			if (m_RefractionExtTex != null)
			{
				refractionCamera.targetTexture = m_RefractionExtTex;
				refractionCamera.Render();
			}
		}
		if (flag)
		{
			float w = 0f - Vector3.Dot(up, position) - m_ClipPlaneOffset;
			Vector4 plane = new Vector4(up.x, up.y, up.z, w);
			Matrix4x4 reflectionMat = Matrix4x4.zero;
			CalculateReflectionMatrix(ref reflectionMat, plane);
			Vector3 position2 = current.transform.position;
			Vector3 position3 = reflectionMat.MultiplyPoint(position2);
			reflectionCamera.worldToCameraMatrix = current.worldToCameraMatrix * reflectionMat;
			Vector4 clipPlane2 = CameraSpacePlane(reflectionCamera, position, up, 1f);
			Matrix4x4 projection2 = current.projectionMatrix;
			CalculateObliqueMatrix(ref projection2, clipPlane2);
			reflectionCamera.projectionMatrix = projection2;
			reflectionCamera.transform.position = position3;
			Vector3 eulerAngles = current.transform.eulerAngles;
			reflectionCamera.transform.eulerAngles = new Vector3(0f - eulerAngles.x, eulerAngles.y, eulerAngles.z);
			reflectionCamera.targetTexture = m_ReflectionTexture;
			CameraClearFlags clearFlags2 = reflectionCamera.clearFlags;
			GL.invertCulling = true;
			reflectionCamera.cullingMask = -17 & m_ReflectNotCullLayers.value;
			reflectionCamera.layerCullDistances = m_OriginalCullDists;
			reflectionCamera.Render();
			reflectionCamera.clearFlags = CameraClearFlags.Nothing;
			reflectionCamera.cullingMask = -17 & ~m_ReflectNotCullLayers.value & m_ReflectLayers.value;
			reflectionCamera.layerCullSpherical = true;
			reflectionCamera.layerCullDistances = m_ReflectCullDists;
			reflectionCamera.Render();
			GL.invertCulling = false;
			GetComponent<Renderer>().sharedMaterial.SetTexture("_ReflectionTex", m_ReflectionTexture);
			reflectionCamera.clearFlags = clearFlags2;
			reflectionCamera.transform.position = position2;
			if (m_ReflectionExtTex != null)
			{
				reflectionCamera.targetTexture = m_ReflectionExtTex;
				reflectionCamera.Render();
			}
		}
		if (m_DisablePixelLights)
		{
			QualitySettings.pixelLightCount = pixelLightCount;
		}
		s_InsideWater = false;
	}

	private void OnValidate()
	{
		bool num = m_WaterMode == WaterMode.Reflective || m_WaterMode == WaterMode.Both;
		bool flag = m_WaterMode == WaterMode.Refractive || m_WaterMode == WaterMode.Both;
		if (num)
		{
			if (m_matWater != null)
			{
				m_matWater.EnableKeyword("WATER_REFLECTIVE_ON");
			}
		}
		else if (m_matWater != null)
		{
			m_matWater.DisableKeyword("WATER_REFLECTIVE_ON");
		}
		if (flag)
		{
			if (m_matWater != null)
			{
				m_matWater.EnableKeyword("WATER_REFRACTIVE_ON");
			}
		}
		else if (m_matWater != null)
		{
			m_matWater.DisableKeyword("WATER_REFRACTIVE_ON");
		}
		if (m_bUseDepthTexure)
		{
			if (m_matWater != null)
			{
				m_matWater.EnableKeyword("WATER_USE_DEPTH_TEX");
			}
		}
		else if (m_matWater != null)
		{
			m_matWater.DisableKeyword("WATER_USE_DEPTH_TEX");
		}
	}

	private void OnDisable()
	{
		if ((bool)m_ReflectionTexture)
		{
			Object.DestroyImmediate(m_ReflectionTexture);
			m_ReflectionTexture = null;
		}
		if ((bool)m_RefractionTexture)
		{
			Object.DestroyImmediate(m_RefractionTexture);
			m_RefractionTexture = null;
		}
		if ((bool)m_CustomDepthTexture)
		{
			Object.DestroyImmediate(m_CustomDepthTexture);
			m_CustomDepthTexture = null;
		}
		foreach (KeyValuePair<Camera, Camera> reflectionCamera in m_ReflectionCameras)
		{
			Object.DestroyImmediate(reflectionCamera.Value.gameObject);
		}
		m_ReflectionCameras.Clear();
		foreach (KeyValuePair<Camera, Camera> refractionCamera in m_RefractionCameras)
		{
			Object.DestroyImmediate(refractionCamera.Value.gameObject);
		}
		m_RefractionCameras.Clear();
		foreach (KeyValuePair<Camera, Camera> depthCamera in m_DepthCameras)
		{
			Object.DestroyImmediate(depthCamera.Value.gameObject);
		}
		m_DepthCameras.Clear();
	}

	private float GetFrac(float val)
	{
		return val - Mathf.Floor(val);
	}

	private void Update()
	{
		if ((bool)GetComponent<Renderer>())
		{
			_ = (bool)GetComponent<Renderer>().sharedMaterial;
		}
	}

	private void UpdateCameraModes(Camera src, Camera dest)
	{
		if (dest == null)
		{
			return;
		}
		dest.clearFlags = src.clearFlags;
		dest.backgroundColor = src.backgroundColor;
		if (src.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox skybox = src.GetComponent(typeof(Skybox)) as Skybox;
			Skybox skybox2 = dest.GetComponent(typeof(Skybox)) as Skybox;
			if (!skybox || !skybox.material)
			{
				skybox2.enabled = false;
			}
			else
			{
				skybox2.enabled = true;
				skybox2.material = skybox.material;
			}
		}
		dest.farClipPlane = src.farClipPlane;
		dest.nearClipPlane = src.nearClipPlane;
		dest.orthographic = src.orthographic;
		dest.fieldOfView = src.fieldOfView;
		dest.aspect = src.aspect;
		dest.orthographicSize = src.orthographicSize;
	}

	private void CreateWaterObjects(Camera currentCamera, out Camera reflectionCamera, out Camera refractionCamera, out Camera depthCamera)
	{
		_ = m_WaterMode;
		reflectionCamera = null;
		refractionCamera = null;
		depthCamera = null;
		bool num = m_WaterMode == WaterMode.Reflective || m_WaterMode == WaterMode.Both;
		bool flag = m_WaterMode == WaterMode.Refractive || m_WaterMode == WaterMode.Both;
		if (num)
		{
			if (!m_ReflectionTexture || m_OldReflectionTextureSize != m_TextureSize)
			{
				if ((bool)m_ReflectionTexture)
				{
					Object.DestroyImmediate(m_ReflectionTexture);
				}
				m_ReflectionTexture = new RenderTexture(m_TextureSize, m_TextureSize, 16);
				m_ReflectionTexture.name = "_WaterReflection" + GetInstanceID();
				m_ReflectionTexture.isPowerOfTwo = true;
				m_ReflectionTexture.hideFlags = HideFlags.DontSave;
				m_OldReflectionTextureSize = m_TextureSize;
			}
			m_ReflectionCameras.TryGetValue(currentCamera, out reflectionCamera);
			if (!reflectionCamera)
			{
				GameObject gameObject = new GameObject("Water Refl Camera id" + GetInstanceID() + " for " + currentCamera.GetInstanceID(), typeof(Camera), typeof(Skybox));
				reflectionCamera = gameObject.GetComponent<Camera>();
				reflectionCamera.useOcclusionCulling = false;
				reflectionCamera.enabled = false;
				reflectionCamera.transform.position = base.transform.position;
				reflectionCamera.transform.rotation = base.transform.rotation;
				reflectionCamera.gameObject.AddComponent<FlareLayer>();
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				m_ReflectionCameras[currentCamera] = reflectionCamera;
				UpdateCameraModes(currentCamera, reflectionCamera);
			}
		}
		if (flag)
		{
			if (!m_RefractionTexture || m_OldRefractionTextureSize != m_TextureSize)
			{
				if ((bool)m_RefractionTexture)
				{
					Object.DestroyImmediate(m_RefractionTexture);
				}
				m_RefractionTexture = new RenderTexture(m_TextureSize, m_TextureSize, 16);
				m_RefractionTexture.name = "_WaterRefraction" + GetInstanceID();
				m_RefractionTexture.isPowerOfTwo = true;
				m_RefractionTexture.hideFlags = HideFlags.DontSave;
				m_OldRefractionTextureSize = m_TextureSize;
			}
			m_RefractionCameras.TryGetValue(currentCamera, out refractionCamera);
			if (!refractionCamera)
			{
				GameObject gameObject2 = new GameObject("Water Refr Camera id" + GetInstanceID() + " for " + currentCamera.GetInstanceID(), typeof(Camera), typeof(Skybox));
				refractionCamera = gameObject2.GetComponent<Camera>();
				refractionCamera.enabled = false;
				refractionCamera.useOcclusionCulling = false;
				refractionCamera.transform.position = base.transform.position;
				refractionCamera.transform.rotation = base.transform.rotation;
				refractionCamera.gameObject.AddComponent<FlareLayer>();
				gameObject2.hideFlags = HideFlags.HideAndDontSave;
				m_RefractionCameras[currentCamera] = refractionCamera;
				UpdateCameraModes(currentCamera, refractionCamera);
			}
		}
		if (!m_bUseDepthTexure)
		{
			return;
		}
		if (!m_CustomDepthTexture || m_OldCustomDepthTextureSize != m_TextureSize)
		{
			if ((bool)m_CustomDepthTexture)
			{
				Object.DestroyImmediate(m_CustomDepthTexture);
			}
			int num2 = 512;
			m_CustomDepthTexture = new RenderTexture(num2, num2, 16);
			m_CustomDepthTexture.filterMode = FilterMode.Bilinear;
			m_CustomDepthTexture.anisoLevel = 2;
			m_CustomDepthTexture.name = "_CustomDepth" + GetInstanceID();
			m_CustomDepthTexture.isPowerOfTwo = true;
			m_CustomDepthTexture.hideFlags = HideFlags.DontSave;
			m_OldCustomDepthTextureSize = m_TextureSize;
		}
		m_DepthCameras.TryGetValue(currentCamera, out depthCamera);
		if (!depthCamera)
		{
			GameObject gameObject3 = new GameObject("Depth Camera id" + GetInstanceID() + " for " + currentCamera.GetInstanceID(), typeof(Camera), typeof(Skybox));
			depthCamera = gameObject3.GetComponent<Camera>();
			depthCamera.useOcclusionCulling = false;
			depthCamera.enabled = false;
			depthCamera.transform.position = base.transform.position;
			depthCamera.transform.rotation = base.transform.rotation;
			gameObject3.hideFlags = HideFlags.HideAndDontSave;
			m_DepthCameras[currentCamera] = depthCamera;
			UpdateCameraModes(currentCamera, depthCamera);
		}
	}

	private static float sgn(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		Vector3 point = pos + normal * m_ClipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
	{
		Vector4 b = projection.inverse * new Vector4(sgn(clipPlane.x), sgn(clipPlane.y), 1f, 1f);
		Vector4 vector = clipPlane * (2f / Vector4.Dot(clipPlane, b));
		projection[2] = vector.x - projection[3];
		projection[6] = vector.y - projection[7];
		projection[10] = vector.z - projection[11];
		projection[14] = vector.w - projection[15];
	}

	private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
	{
		reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
		reflectionMat.m01 = -2f * plane[0] * plane[1];
		reflectionMat.m02 = -2f * plane[0] * plane[2];
		reflectionMat.m03 = -2f * plane[3] * plane[0];
		reflectionMat.m10 = -2f * plane[1] * plane[0];
		reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
		reflectionMat.m12 = -2f * plane[1] * plane[2];
		reflectionMat.m13 = -2f * plane[3] * plane[1];
		reflectionMat.m20 = -2f * plane[2] * plane[0];
		reflectionMat.m21 = -2f * plane[2] * plane[1];
		reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
		reflectionMat.m23 = -2f * plane[3] * plane[2];
		reflectionMat.m30 = 0f;
		reflectionMat.m31 = 0f;
		reflectionMat.m32 = 0f;
		reflectionMat.m33 = 1f;
	}

	public void SetWaterMatRenderQueue(int queue)
	{
		if (m_matWater != null)
		{
			m_matWater.renderQueue = queue;
		}
	}

	public void SetWaterMatHighQuality(bool b)
	{
		if (m_matWater != null)
		{
			if (b)
			{
				m_matWater.renderQueue = -1;
				m_matWater.shader.maximumLOD = 400;
			}
			else
			{
				m_matWater.renderQueue = 2990;
				m_matWater.shader.maximumLOD = 200;
			}
		}
	}

	public void SetUseRenderTexture(bool use)
	{
		m_bUseRenderTexture = use;
	}
}
