using System;
using UnityEngine;

[ExecuteAlways]
public class LakePolygon : MonoBehaviour
{
	public class LoadLakePolygonHandler
	{
		public string path;

		public LakePolygon go;

		public bool isLoadMeshing = true;

		public LoadLakePolygonHandler(string path, LakePolygon go)
		{
			this.path = path;
			this.go = go;
		}

		public void LoadFinished(Mesh mesh)
		{
			isLoadMeshing = false;
			if (go == null || go.gameObject == null)
			{
				Resources.UnloadAsset(mesh);
				return;
			}
			go.meshfilter.sharedMesh = mesh;
			MeshCollider component = go.GetComponent<MeshCollider>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
		}
	}

	private MeshFilter _meshFilter;

	public string meshPath = string.Empty;

	public Bounds meshAABB;

	public float floatSpeed = 10f;

	private Camera mainCamera;

	private LoadLakePolygonHandler loadLakePolygonHandler;

	public static Action<LoadLakePolygonHandler> LoadMeshFunc;

	public MeshFilter meshfilter
	{
		get
		{
			if (_meshFilter == null)
			{
				_meshFilter = base.gameObject.GetComponent<MeshFilter>();
				if (_meshFilter == null)
				{
					_meshFilter = base.gameObject.AddComponent<MeshFilter>();
				}
			}
			return _meshFilter;
		}
	}

	public Camera MainCamera
	{
		get
		{
			if (mainCamera == null)
			{
				mainCamera = Camera.main;
			}
			return mainCamera;
		}
	}

	public bool IsLoadMeshing()
	{
		if (loadLakePolygonHandler != null)
		{
			return loadLakePolygonHandler.isLoadMeshing;
		}
		return false;
	}

	private void Update()
	{
		Camera camera = MainCamera;
		if (camera == null || string.IsNullOrEmpty(meshPath))
		{
			return;
		}
		Vector3 position = camera.transform.position;
		float num = 40f;
		if (meshfilter.sharedMesh == null)
		{
			if (!IsLoadMeshing() && IsSphereIntersectingAABB(position, num, meshAABB))
			{
				LoadMeshFromPath(meshPath);
			}
			return;
		}
		num += 10f;
		if (!IsSphereIntersectingAABB(position, num, meshAABB))
		{
			Resources.UnloadAsset(meshfilter.sharedMesh);
			meshfilter.sharedMesh = null;
			MeshCollider component = GetComponent<MeshCollider>();
			if (component != null)
			{
				component.sharedMesh = null;
			}
		}
	}

	private void LoadMeshFromPath(string path)
	{
		if (path.Contains("Lake Polygon108"))
		{
			path = "Assets/Scene/LakeMesh/qiyu_guanyinchiwater_LakeMesh.mesh";
		}
		Mesh mesh = null;
		if (LoadMeshFunc != null)
		{
			if (loadLakePolygonHandler == null)
			{
				loadLakePolygonHandler = new LoadLakePolygonHandler(path, this);
			}
			loadLakePolygonHandler.isLoadMeshing = true;
			LoadMeshFunc(loadLakePolygonHandler);
		}
		if (mesh != null)
		{
			meshfilter.sharedMesh = mesh;
			MeshCollider component = GetComponent<MeshCollider>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
		}
	}

	public void ClearLakeMesh()
	{
		_meshFilter = GetComponent<MeshFilter>();
		if (_meshFilter != null)
		{
			UnityEngine.Object.DestroyImmediate(_meshFilter);
		}
		MeshCollider component = GetComponent<MeshCollider>();
		if (component != null)
		{
			component.sharedMesh = null;
		}
	}

	private bool IsSphereIntersectingAABB(Vector3 center, float radius, Bounds aabb)
	{
		Vector3 center2 = aabb.center;
		Vector3 vector = aabb.size * 0.5f;
		Vector3 vector2 = center - center2;
		Vector3 vector3 = new Vector3(Mathf.Abs(vector2.x), Mathf.Abs(vector2.y), Mathf.Abs(vector2.z));
		if (vector3.x > vector.x + radius)
		{
			return false;
		}
		if (vector3.y > vector.y + radius)
		{
			return false;
		}
		if (vector3.z > vector.z + radius)
		{
			return false;
		}
		if (vector3.x <= vector.x)
		{
			return true;
		}
		if (vector3.y <= vector.y)
		{
			return true;
		}
		if (vector3.z <= vector.z)
		{
			return true;
		}
		return Mathf.Pow(vector3.x - vector.x, 2f) + Mathf.Pow(vector3.y - vector.y, 2f) + Mathf.Pow(vector3.z - vector.z, 2f) <= Mathf.Pow(radius, 2f);
	}
}
