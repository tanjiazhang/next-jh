using System.Collections.Generic;
using FrustumCullingSpace;
using UnityEngine;

[DisallowMultipleComponent]
public class FrustumCulling : MonoBehaviour
{
	public bool autoCatchCamera = true;

	public Camera mainCam;

	[Range(0f, 1f)]
	public float activationDirection = 0.7f;

	[Range(0f, 10f)]
	public int runEveryFrames = 5;

	public bool cullInScene = true;

	public bool disableRootObject;

	public bool distanceCulling;

	public float distanceToCull;

	public bool prioritizeDistanceCulling;

	public bool distanceCullingOnly;

	public static FrustumCulling instance;

	private List<FrustumCullingObject> objectsList = new List<FrustumCullingObject>();

	private int frames;

	private void Awake()
	{
		if (autoCatchCamera)
		{
			mainCam = Camera.main;
		}
		if (!instance)
		{
			instance = this;
		}
	}

	private void Update()
	{
		if (frames < runEveryFrames)
		{
			frames++;
			return;
		}
		frames = 0;
		if (autoCatchCamera && mainCam == null)
		{
			mainCam = Camera.main;
			if (mainCam == null)
			{
				MonoBehaviour.print("No camera found.");
				return;
			}
			MonoBehaviour.print("Caught camera during runtime.");
		}
		if (mainCam == null)
		{
			MonoBehaviour.print("No camera set or found.");
		}
		else if (distanceCulling && distanceCullingOnly)
		{
			DistanceCulling();
		}
		else
		{
			CameraCulling();
		}
	}

	private void CameraCulling()
	{
		for (int i = 0; i < objectsList.Count; i++)
		{
			FrustumCullingObject frustumCullingObject = objectsList[i];
			bool flag = false;
			if (distanceCulling)
			{
				flag = !(Vector3.Distance(frustumCullingObject.transform.position, mainCam.transform.position) > distanceToCull);
				if (prioritizeDistanceCulling && !flag)
				{
					frustumCullingObject.DisableObject(disableRootObject);
					continue;
				}
			}
			else
			{
				flag = true;
			}
			if ((!Application.isEditor || !cullInScene) && frustumCullingObject.renderers.Length != 0 && frustumCullingObject.renderers[0].isVisible)
			{
				continue;
			}
			Transform[] edges = frustumCullingObject.GetEdges();
			for (int j = 0; j < 4; j++)
			{
				if (!(edges[j] == null))
				{
					if (mainCam.WorldToViewportPoint(edges[j].position).normalized.z >= activationDirection && flag)
					{
						frustumCullingObject.EnableObject(disableRootObject);
						break;
					}
					frustumCullingObject.DisableObject(disableRootObject);
				}
			}
		}
	}

	private void DistanceCulling()
	{
		for (int i = 0; i < objectsList.Count; i++)
		{
			FrustumCullingObject frustumCullingObject = objectsList[i];
			if (Vector3.Distance(frustumCullingObject.transform.position, mainCam.transform.position) > distanceToCull)
			{
				frustumCullingObject.DisableObject(disableRootObject);
			}
			else
			{
				frustumCullingObject.EnableObject(disableRootObject);
			}
		}
	}

	public void Add(GameObject go)
	{
		FrustumCullingObject component = go.GetComponent<FrustumCullingObject>();
		if (!component)
		{
			MonoBehaviour.print("Gameobject: " + go.name + " doesn't have FrustumCullingObject script.");
		}
		else if (!objectsList.Contains(component))
		{
			objectsList.Add(component);
		}
	}

	public void Remove(GameObject go)
	{
		FrustumCullingObject component = go.GetComponent<FrustumCullingObject>();
		if (component == null)
		{
			MonoBehaviour.print("The passed object " + go.name + " doesn't have a FrustumCullingObject component attached thus nothing can be removed from the Frustum Culling system.");
		}
		else if (objectsList.Contains(component))
		{
			objectsList.Remove(component);
		}
	}
}
