using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace SweetPotato;

public class LoadFinishedDrawModel : LoadFinishedProcessor
{
	public static float[,] cameraPos = new float[3, 7]
	{
		{ 15f, 0f, 1.47f, 12.19f, 0f, 180f, 0f },
		{ 15f, 0f, 1.72f, 10.56f, 2f, 180f, 0f },
		{ 15f, 0f, 1.4f, 10.92f, 0f, 180f, 0f }
	};

	private GameObject parentGameObject;

	private RawImage targetTexture;

	public static int m_CameraIndex = 0;

	public LoadFinishedDrawModel(GameObject targetGO, RawImage uitexture, LoadFinishedCallback callback, int cameraIndex = -1)
	{
		m_CameraIndex = cameraIndex;
		callBack = callback;
		parentGameObject = targetGO;
		targetTexture = uitexture;
		targetTexture.gameObject.SetActive(value: false);
	}

	public static void SetCamarea(GameObject bundleObject)
	{
		if (bundleObject == null)
		{
			return;
		}
		Camera componentInChildren = bundleObject.transform.parent.parent.GetComponentInChildren<Camera>();
		if (!(componentInChildren == null))
		{
			componentInChildren.gameObject.layer = LayerManager.layerCharactor;
			componentInChildren.GetComponent<Camera>().orthographic = false;
			componentInChildren.GetComponent<Camera>().orthographicSize = 0.9f;
			componentInChildren.GetComponent<Camera>().cullingMask = 1 << LayerManager.layerCharactor;
			componentInChildren.GetComponent<Camera>().fieldOfView = 30f;
			componentInChildren.GetComponent<Camera>().nearClipPlane = 0.1f;
			componentInChildren.GetComponent<Camera>().farClipPlane = 200f;
			componentInChildren.GetComponent<Camera>().depth = 3f;
			componentInChildren.GetComponent<Camera>().clearFlags = CameraClearFlags.Color;
			componentInChildren.GetComponent<Camera>().backgroundColor = new Color(0f, 0f, 0f, 0f);
			UnityHelper.SetGameObjectLayer(bundleObject, LayerManager.layerCharactor);
			NavMeshAgent componentInChildren2 = bundleObject.GetComponentInChildren<NavMeshAgent>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.enabled = false;
			}
			Animation componentInChildren3 = bundleObject.GetComponentInChildren<Animation>();
			if (componentInChildren3 != null && componentInChildren3.GetClip("ui_idle") != null)
			{
				componentInChildren3.Play("ui_idle", PlayMode.StopAll);
			}
			else if (componentInChildren3 != null && componentInChildren3.GetClip("idle") != null)
			{
				componentInChildren3.Play("idle", PlayMode.StopAll);
			}
			float num = 2.5f;
			GameObject gameObject = UnityHelper.FindContain(bundleObject.transform.parent.gameObject, "Top");
			if (gameObject != null)
			{
				num = gameObject.transform.position.y - bundleObject.transform.position.y;
			}
			float y = num * 0.5f;
			GameObject gameObject2 = UnityHelper.FindContain(bundleObject.transform.parent.gameObject, "Htop");
			if (gameObject2 != null)
			{
				y = (gameObject2.transform.position.y - bundleObject.transform.position.y) * 0.5f;
			}
			componentInChildren.transform.localPosition = new Vector3(0f, y, num * 2f);
			componentInChildren.transform.forward = new Vector3(0f, num * 0.5f, 0f) - componentInChildren.transform.localPosition;
			m_CameraIndex = 0;
			componentInChildren.GetComponent<Camera>().fieldOfView = cameraPos[m_CameraIndex, 0];
			componentInChildren.transform.localPosition = new Vector3(cameraPos[m_CameraIndex, 1], cameraPos[m_CameraIndex, 2], cameraPos[m_CameraIndex, 3]);
			Vector3 euler = new Vector3(cameraPos[m_CameraIndex, 4], cameraPos[m_CameraIndex, 5], cameraPos[m_CameraIndex, 6]);
			componentInChildren.transform.localRotation = Quaternion.Euler(euler);
		}
	}

	public override bool OnLoadAssetFinished(Object prefabObject)
	{
		if (parentGameObject == null)
		{
			return false;
		}
		GameObject gameObject = (GameObject)Object.Instantiate(prefabObject, Vector3.zero, Quaternion.identity);
		gameObject.transform.parent = parentGameObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		targetTexture.gameObject.SetActive(value: true);
		SetCamarea(gameObject);
		return base.OnLoadAssetFinished(gameObject);
	}
}
