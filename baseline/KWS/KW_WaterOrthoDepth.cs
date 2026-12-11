using System;
using UnityEngine;

namespace KWS;

public static class KW_WaterOrthoDepth
{
	[Serializable]
	public class OrthoDepthParams
	{
		[SerializeField]
		public int OtrhograpicSize;

		[SerializeField]
		public float PositionX;

		[SerializeField]
		public float PositionY;

		[SerializeField]
		public float PositionZ;

		public void SetData(int orthoSize, Vector3 pos)
		{
			OtrhograpicSize = orthoSize;
			PositionX = pos.x;
			PositionY = pos.y;
			PositionZ = pos.z;
		}
	}

	private const int WaterLayer = 16;

	public static Camera InitializeDepthCamera(float nearPlane, float farPlane, Transform parent)
	{
		GameObject gameObject = new GameObject("TopViewDepthCamera");
		gameObject.transform.parent = parent;
		Camera camera = gameObject.AddComponent<Camera>();
		camera.renderingPath = RenderingPath.Forward;
		camera.orthographic = true;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		camera.nearClipPlane = nearPlane;
		camera.farClipPlane = farPlane;
		camera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		camera.enabled = false;
		return camera;
	}

	public static void RenderDepth(Camera cam, KWS_CoreUtils.TemporaryRenderTexture depthRT, Vector3 position, int depthAreaSize, int depthTextureSize)
	{
		depthRT.AllocDepth("depthRT", depthTextureSize, depthTextureSize);
		cam.orthographicSize = (float)depthAreaSize * 0.5f;
		cam.transform.position = position;
		cam.cullingMask = -17;
		cam.targetTexture = depthRT.rt;
		cam.Render();
	}

	public static void SaveDepthTextureToFile(KWS_CoreUtils.TemporaryRenderTexture depthRT, string path)
	{
		if (depthRT.rt == null)
		{
			Debug.LogError("Can't save ortho depth");
			return;
		}
		RenderTexture renderTexture = new RenderTexture(depthRT.rt.width, depthRT.rt.height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		Graphics.Blit(depthRT.rt, renderTexture);
		renderTexture.SaveRenderTextureToFile(path, TextureFormat.RFloat);
		renderTexture.Release();
	}

	public static void SaveDepthDataToFile(OrthoDepthParams depthParams, string path)
	{
		KW_Extensions.SerializeToFile(path, depthParams);
	}

	public static void RenderAndSaveDepth(Transform parent, Vector3 position, int areaSize, int textureSize, float nearPlane, float farPlane, string pathToTexture, string pathToData)
	{
		Camera camera = InitializeDepthCamera(nearPlane, farPlane, parent);
		KWS_CoreUtils.TemporaryRenderTexture temporaryRenderTexture = new KWS_CoreUtils.TemporaryRenderTexture();
		temporaryRenderTexture.AllocDepth("depthRT", textureSize, textureSize);
		RenderDepth(camera, temporaryRenderTexture, position, areaSize, textureSize);
		OrthoDepthParams orthoDepthParams = new OrthoDepthParams();
		orthoDepthParams.SetData(areaSize, position);
		SaveDepthTextureToFile(temporaryRenderTexture, pathToTexture);
		SaveDepthDataToFile(orthoDepthParams, pathToData);
		KW_Extensions.SafeDestroy(camera.gameObject);
		temporaryRenderTexture.Release(unlink: true);
	}
}
