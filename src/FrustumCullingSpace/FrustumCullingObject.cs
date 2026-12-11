using UnityEngine;

namespace FrustumCullingSpace;

public class FrustumCullingObject : MonoBehaviour
{
	public Transform[] edges = new Transform[4];

	[Tooltip("Shows the edges in scene view as yellow wire spheres.")]
	public bool showEdges = true;

	[Tooltip("Change the radius size of the shown edges to make it easier to be seen.")]
	public float edgesRadius = 0.1f;

	public GameObject sphere;

	public Renderer[] renderers { get; private set; }

	public bool turnedOff { get; private set; }

	private void Start()
	{
		renderers = GetComponentsInChildren<Renderer>();
		if (FrustumCulling.instance == null)
		{
			Debug.LogWarning("No Frustum Culling instance has been added to the scene");
			return;
		}
		if (renderers.Length != 0)
		{
			FrustumCulling.instance.Add(base.gameObject);
		}
		else
		{
			Debug.LogWarning("No renderer found on gameobject: " + base.gameObject.name + ". You must put this script on an object with a renderer.");
		}
		if (edges.Length == 0)
		{
			MonoBehaviour.print("No edges set on gameobject " + base.gameObject.name + ". You need to Build Edges from the FrustumCullingObject component.");
			return;
		}
		Transform[] array = edges;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				MonoBehaviour.print("There seems to be missing edges on the gameobject " + base.gameObject.name + ". Make sure to Build Edges from the FrustumCullingObject component.");
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!showEdges)
		{
			return;
		}
		for (int i = 0; i < edges.Length; i++)
		{
			if (!(edges[i] == null))
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(edges[i].position, edgesRadius);
			}
		}
	}

	public void DisableObject(bool disableRoot = false)
	{
		if (!turnedOff)
		{
			turnedOff = true;
			if (disableRoot)
			{
				base.transform.root.gameObject.SetActive(value: false);
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	public void EnableObject(bool disableRoot = false)
	{
		if (turnedOff)
		{
			turnedOff = false;
			if (disableRoot)
			{
				base.transform.root.gameObject.SetActive(value: true);
			}
			else
			{
				base.gameObject.SetActive(value: true);
			}
		}
	}

	public void BuildEdges()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			Debug.LogWarning("The game object needs to have a mesh filter.");
			return;
		}
		_ = Vector3.zero;
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.NegativeInfinity;
		float num4 = float.PositiveInfinity;
		Vector3 localPosition = Vector3.zero;
		Vector3 localPosition2 = Vector3.zero;
		Vector3 localPosition3 = Vector3.zero;
		Vector3 localPosition4 = Vector3.zero;
		MeshFilter[] array = componentsInChildren;
		foreach (MeshFilter meshFilter in array)
		{
			int num5 = meshFilter.sharedMesh.vertices.Length - 1;
			for (int j = 0; j < num5; j++)
			{
				Vector3 vector = meshFilter.sharedMesh.vertices[j];
				if (vector.y > num)
				{
					num = vector.y;
					localPosition = new Vector3(0f, vector.y, 0f);
				}
				else if (vector.y < num2)
				{
					num2 = vector.y;
					localPosition2 = new Vector3(0f, vector.y, 0f);
				}
			}
			for (int k = 0; k < num5; k++)
			{
				Vector3 vector2 = meshFilter.sharedMesh.vertices[k];
				if (vector2.x > num3)
				{
					num3 = vector2.x;
					if (localPosition.y <= 0.5f)
					{
						localPosition3 = new Vector3(vector2.x, 0f, 0f);
						continue;
					}
					localPosition3 = new Vector3(vector2.x, Mathf.Clamp(localPosition.y / 2f, 0f, vector2.y), 0f);
				}
				if (vector2.x < num4)
				{
					num4 = vector2.x;
					localPosition4 = ((!(localPosition.y <= 0.5f)) ? new Vector3(vector2.x, Mathf.Clamp(localPosition.y / 2f, 0f, vector2.y), 0f) : new Vector3(vector2.x, 0f, 0f));
				}
			}
		}
		edges = new Transform[4];
		for (int l = 0; l < 4; l++)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = base.transform;
			gameObject.AddComponent(typeof(FrustumCullingEdge));
			edges[l] = gameObject.transform;
			switch (l)
			{
			case 0:
				gameObject.name = "TopEdge";
				gameObject.transform.localPosition = localPosition;
				break;
			case 1:
				gameObject.name = "BottomEdge";
				gameObject.transform.localPosition = localPosition2;
				break;
			case 2:
				gameObject.name = "RightEdge";
				gameObject.transform.localPosition = localPosition3;
				break;
			case 3:
				gameObject.name = "LeftEdge";
				gameObject.transform.localPosition = localPosition4;
				break;
			}
		}
	}

	public void BuildEdgesOld()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		if (component == null)
		{
			Debug.LogWarning("The game object needs to have a mesh filter.");
			return;
		}
		_ = Vector3.zero;
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.NegativeInfinity;
		float num4 = float.PositiveInfinity;
		Vector3 localPosition = Vector3.zero;
		Vector3 localPosition2 = Vector3.zero;
		Vector3 localPosition3 = Vector3.zero;
		Vector3 localPosition4 = Vector3.zero;
		int num5 = component.sharedMesh.vertices.Length - 1;
		for (int i = 0; i < num5; i++)
		{
			Vector3 vector = component.sharedMesh.vertices[i];
			if (vector.y > num)
			{
				num = vector.y;
				localPosition = new Vector3(0f, vector.y, 0f);
			}
			else if (vector.y < num2)
			{
				num2 = vector.y;
				localPosition2 = new Vector3(0f, vector.y, 0f);
			}
		}
		for (int j = 0; j < num5; j++)
		{
			Vector3 vector2 = component.sharedMesh.vertices[j];
			if (vector2.x > num3)
			{
				num3 = vector2.x;
				if (localPosition.y <= 0.5f)
				{
					localPosition3 = new Vector3(vector2.x, 0f, 0f);
					continue;
				}
				localPosition3 = new Vector3(vector2.x, Mathf.Clamp(localPosition.y / 2f, 0f, vector2.y), 0f);
			}
			if (vector2.x < num4)
			{
				num4 = vector2.x;
				localPosition4 = ((!(localPosition.y <= 0.5f)) ? new Vector3(vector2.x, Mathf.Clamp(localPosition.y / 2f, 0f, vector2.y), 0f) : new Vector3(vector2.x, 0f, 0f));
			}
		}
		edges = new Transform[4];
		for (int k = 0; k < 4; k++)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = base.transform;
			gameObject.AddComponent(typeof(FrustumCullingEdge));
			edges[k] = gameObject.transform;
			switch (k)
			{
			case 0:
				gameObject.name = "TopEdge";
				gameObject.transform.localPosition = localPosition;
				break;
			case 1:
				gameObject.name = "BottomEdge";
				gameObject.transform.localPosition = localPosition2;
				break;
			case 2:
				gameObject.name = "RightEdge";
				gameObject.transform.localPosition = localPosition3;
				break;
			case 3:
				gameObject.name = "LeftEdge";
				gameObject.transform.localPosition = localPosition4;
				break;
			}
		}
	}

	public Transform[] GetEdges()
	{
		return edges;
	}

	public bool CheckIfEdgesBuilt()
	{
		if (edges.Length < 4)
		{
			return false;
		}
		for (int i = 0; i < 4; i++)
		{
			if (edges[i] != null)
			{
				return true;
			}
		}
		return false;
	}
}
