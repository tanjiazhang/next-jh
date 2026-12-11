using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

[ExecuteAlways]
public class NavMeshMgr : MonoBehaviour
{
	public NavTile[][] navTiles;

	public GameObject StartGO;

	public GameObject EndGO;

	public GameObject FollowGO;

	private AssetBundle bundle;

	private NavigationHeap _navHeap;

	private ConcurrentQueue<ThreadRequestElement> _requestQueue = new ConcurrentQueue<ThreadRequestElement>();

	private static NavMeshMgr mInstance;

	private Thread thread;

	private SceneConfig<string> m_NavMeshConfig;

	private NavigationPath _NavigationPath;

	private static readonly ProfilerMarker LineTest = new ProfilerMarker("LineTest");

	private static readonly ProfilerMarker NavFind = new ProfilerMarker("NavFind");

	public int RequestNavMeshCount;

	public static NavMeshMgr Instance => mInstance;

	public static Vector3 NavMeshMinPos => new Vector3(-256f, 0f, -256f);

	public static Vector3 NavMeshMaxPos => new Vector3(-256f, 0f, -256f) + new Vector3(256f, 0f, 256f) * 100f;

	public Vector2Int NavTileSize => new Vector2Int((int)((NavMeshMaxPos.x - NavMeshMinPos.x) / (float)PerTileSize + 0.5f), (int)((NavMeshMaxPos.z - NavMeshMinPos.z) / (float)PerTileSize + 0.5f));

	public static float PerMiniTileSize => 25.6f;

	public static int PerTileSize => 256;

	private void Awake()
	{
		Init();
		OnDestroy();
		mInstance = this;
		if (MoveComponent.USECUSTOMNAVMESH)
		{
			thread = new Thread(ThreadFindNavPath);
			thread.Start();
		}
	}

	private void OnDestroy()
	{
		mInstance = null;
		if (thread != null)
		{
			thread.Abort();
			thread = null;
		}
	}

	private void Start()
	{
		Init();
	}

	private bool IsValidLoadNavMesh(int x, int y)
	{
		if (Mathf.Abs(m_NavMeshConfig.m_nCurrentIndex.x - x) <= 1)
		{
			return Mathf.Abs(m_NavMeshConfig.m_nCurrentIndex.y - y) <= 1;
		}
		return false;
	}

	private void Init()
	{
		if (navTiles == null)
		{
			navTiles = new NavTile[10][];
			for (int i = 0; i < 10; i++)
			{
				navTiles[i] = new NavTile[10];
			}
			if (ResourceManager.Instance != null)
			{
				bundle = ResourceManager.Instance.GetLoadedBundle("NavMesh/navmesh");
			}
		}
		if (m_NavMeshConfig == null)
		{
			m_NavMeshConfig = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_BIG_LP_256, 256, "scenebiglp256", 7f);
			m_NavMeshConfig.m_fTolerence = 5f;
			m_NavMeshConfig.m_BlockSize = PerTileSize;
		}
	}

	private IEnumerator LoadNavMesh(int x, int y)
	{
		NavTileData navTileData;
		if (bundle != null)
		{
			AssetBundleRequest request = bundle.LoadAssetAsync<NavTileData>($"NavMesh_{x}_{y}");
			while (!request.isDone)
			{
				yield return null;
			}
			navTileData = request.asset as NavTileData;
		}
		else
		{
			ResourceRequest request2 = Resources.LoadAsync($"NavMesh/NavMesh_{x}_{y}");
			while (!request2.isDone)
			{
				yield return null;
			}
			navTileData = request2.asset as NavTileData;
		}
		if (navTileData == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("LoadNavMesh Error " + x + " " + y);
			}
		}
		else
		{
			if (!IsValidLoadNavMesh(x, y))
			{
				yield break;
			}
			NavTile navTile = new NavTile();
			navTile.Data = navTileData;
			navTile.tilePos = new Vector2Int(x, y);
			if (Application.isPlaying)
			{
				Task task = Task.Run(delegate
				{
					navTile.Init();
				});
				while (!task.IsCompleted)
				{
					yield return null;
				}
			}
			else
			{
				if (navTile.Data == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("LoadNavMesh Error " + x + " " + y);
					}
					yield break;
				}
				navTile.Init();
				if (Debuger.EnableLog)
				{
					Debuger.Log("LoadNavMesh Success " + x + " " + y);
				}
			}
			if (IsValidLoadNavMesh(x, y))
			{
				lock (this)
				{
					navTiles[x][y] = navTile;
					yield break;
				}
			}
			Resources.UnloadAsset(navTileData);
		}
	}

	private void Update()
	{
		if (RequestNavMeshCount > 0)
		{
			RequestNavMeshCount = 0;
		}
		Init();
		mInstance = this;
		if (Application.isPlaying)
		{
			if (PlayerController.Instance != null)
			{
				FollowGO = PlayerController.Instance.gameObject;
			}
			else
			{
				FollowGO = null;
			}
		}
		if (FollowGO != null)
		{
			if (!MySceneManager.IsPositionInBlock(FollowGO.transform.position - NavMeshMinPos, m_NavMeshConfig))
			{
				int num = (int)((FollowGO.transform.position.x - NavMeshMinPos.x) / (float)PerTileSize);
				int num2 = (int)((FollowGO.transform.position.z - NavMeshMinPos.z) / (float)PerTileSize);
				List<Vector2Int> list = new List<Vector2Int>();
				List<Vector2Int> list2 = new List<Vector2Int>();
				if (num != m_NavMeshConfig.m_nCurrentIndex.x || num2 != m_NavMeshConfig.m_nCurrentIndex.y)
				{
					for (int i = m_NavMeshConfig.m_nCurrentIndex.x - 1; i <= m_NavMeshConfig.m_nCurrentIndex.x + 1; i++)
					{
						for (int j = m_NavMeshConfig.m_nCurrentIndex.y - 1; j <= m_NavMeshConfig.m_nCurrentIndex.y + 1; j++)
						{
							if (i >= 0 && j >= 0 && !(i >= 10 || j >= 10))
							{
								list.Add(new Vector2Int(i, j));
							}
						}
					}
				}
				for (int k = num - 1; k <= num + 1; k++)
				{
					for (int l = num2 - 1; l <= num2 + 1; l++)
					{
						if (k >= 0 && l >= 0 && !(k >= 10 || l >= 10))
						{
							list2.Add(new Vector2Int(k, l));
						}
					}
				}
				m_NavMeshConfig.m_nCurrentIndex.x = num;
				m_NavMeshConfig.m_nCurrentIndex.y = num2;
				List<Vector2Int> list3 = list2.Except(list).ToList();
				List<Vector2Int> list4 = list.Except(list2).ToList();
				for (int m = 0; m < list3.Count; m++)
				{
					StartCoroutine(LoadNavMesh(list3[m].x, list3[m].y));
				}
				lock (this)
				{
					for (int n = 0; n < list4.Count; n++)
					{
						NavTile navTile = navTiles[list4[n].x][list4[n].y];
						navTiles[list4[n].x][list4[n].y] = null;
						if (navTile != null && navTile.Data != null)
						{
							Resources.UnloadAsset(navTile.Data);
						}
					}
				}
				if (Debuger.EnableLog)
				{
					Debuger.Log("NavMesh Load " + list3.Count + " UnLoad " + list4.Count);
				}
			}
			if (!Application.isPlaying)
			{
				int num3 = 0;
				for (int num4 = 0; num4 < 10; num4++)
				{
					for (int num5 = 0; num5 < 10; num5++)
					{
						NavTile navTile2 = navTiles[num4][num5];
						if (navTile2 != null)
						{
							num3++;
							Vector3 tileCenterPos = navTile2.GetTileCenterPos();
							float num6 = PerTileSize / 2;
							Debug.DrawLine(tileCenterPos + new Vector3(0f - num6, 0f, 0f - num6), tileCenterPos + new Vector3(0f - num6, 0f, num6), Color.yellow);
							Debug.DrawLine(tileCenterPos + new Vector3(0f - num6, 0f, num6), tileCenterPos + new Vector3(num6, 0f, num6), Color.yellow);
							Debug.DrawLine(tileCenterPos + new Vector3(num6, 0f, num6), tileCenterPos + new Vector3(num6, 0f, 0f - num6), Color.yellow);
							Debug.DrawLine(tileCenterPos + new Vector3(num6, 0f, 0f - num6), tileCenterPos + new Vector3(0f - num6, 0f, 0f - num6), Color.yellow);
						}
					}
				}
				if (Debuger.EnableLog)
				{
					Debuger.Log("xxxxxxxxxx " + num3);
				}
			}
		}
		if (Application.isPlaying)
		{
			return;
		}
		NavCell navCell = null;
		Vector3 startPos = Vector3.zero;
		NavCell navCell2 = null;
		Vector3 endPos = Vector3.zero;
		if (StartGO != null)
		{
			Vector3 Point = StartGO.transform.position;
			NavCell navCell3 = FindClosestCell(ref Point);
			if (navCell3 != null)
			{
				navCell3.GetTriangle(out var p, out var p2, out var p3);
				Debug.DrawLine(p, p2, Color.yellow);
				Debug.DrawLine(p2, p3, Color.yellow);
				Debug.DrawLine(p3, p, Color.yellow);
				Debug.DrawLine(StartGO.transform.position, Point, Color.blue);
				startPos = Point;
				navCell = navCell3;
			}
		}
		if (EndGO != null)
		{
			Vector3 Point2 = EndGO.transform.position;
			NavCell navCell4 = FindClosestCell(ref Point2);
			if (navCell4 != null)
			{
				navCell4.GetTriangle(out var p4, out var p5, out var p6);
				Debug.DrawLine(p4, p5, Color.yellow);
				Debug.DrawLine(p5, p6, Color.yellow);
				Debug.DrawLine(p6, p4, Color.yellow);
				Debug.DrawLine(EndGO.transform.position, Point2, Color.blue);
				navCell2 = navCell4;
				endPos = Point2;
			}
		}
		if (navCell2 == null || navCell == null)
		{
			return;
		}
		int findError = 0;
		RequestNavPath requestNavPath = RequestNavmeshPath(startPos, endPos, ref findError);
		if (requestNavPath != null)
		{
			for (int num7 = 0; num7 < requestNavPath.paths.Count - 1; num7++)
			{
				Debug.DrawLine(requestNavPath.paths[num7], requestNavPath.paths[num7 + 1], Color.green);
			}
		}
	}

	public NavTile GetNavTile(int x, int y)
	{
		if (x < 0 || y < 0 || x > 10 || y > 10)
		{
			return null;
		}
		return navTiles[x][y];
	}

	public RequestNavPath RequestNavmeshPath(Vector3 startPos, Vector3 endPos, ref int findError, RequestNavPath callRequest = null, int maxstep = 1024)
	{
		RequestNavPath requestNavPath = callRequest;
		if (requestNavPath == null)
		{
			requestNavPath = new RequestNavPath();
		}
		requestNavPath.Clear();
		requestNavPath.StartPosition = startPos;
		requestNavPath.EndPosition = endPos;
		NavCell navCell = FindClosestCell(ref requestNavPath.StartPosition);
		if (navCell == null)
		{
			findError = 1;
			return requestNavPath;
		}
		NavCell navCell2 = FindClosestCell(ref requestNavPath.EndPosition);
		if (navCell2 == null)
		{
			findError = 2;
			return requestNavPath;
		}
		if (_navHeap == null)
		{
			_navHeap = new NavigationHeap();
		}
		if (_NavigationPath == null)
		{
			_NavigationPath = new NavigationPath();
		}
		using (LineTest.Auto())
		{
			NavigationPath.WAYPOINT wAYPOINT = new NavigationPath.WAYPOINT
			{
				Position = requestNavPath.StartPosition,
				Cell = navCell
			};
			NavigationPath.WAYPOINT wAYPOINT2 = new NavigationPath.WAYPOINT
			{
				Position = requestNavPath.EndPosition,
				Cell = navCell2
			};
			requestNavPath.paths.Add(wAYPOINT.Position);
			if (NavTile.LineOfSightTest(wAYPOINT.Cell, ref wAYPOINT.Position, wAYPOINT2.Cell, ref wAYPOINT2.Position, requestNavPath.paths))
			{
				requestNavPath.paths.Add(wAYPOINT2.Position);
				return requestNavPath;
			}
			requestNavPath.paths.Clear();
		}
		using (NavFind.Auto())
		{
			if (BuildNavigationPath(_NavigationPath, navCell, requestNavPath.StartPosition, navCell2, requestNavPath.EndPosition, _navHeap, maxstep))
			{
				int num = 0;
				requestNavPath.paths.Add(_NavigationPath.m_WaypointList[num].Position);
				while (num != _NavigationPath.m_WaypointList.Count)
				{
					num = _NavigationPath.GetFurthestVisibleWayPoint(num);
					if (num != _NavigationPath.m_WaypointList.Count)
					{
						requestNavPath.paths.Add(_NavigationPath.m_WaypointList[num].Position);
					}
				}
				if (requestNavPath.paths.Count == 0)
				{
					findError = 3;
				}
				return requestNavPath;
			}
			findError = 4;
			return requestNavPath;
		}
	}

	public bool BuildNavigationPath(NavigationPath NavPath, NavCell StartCell, Vector3 StartPos, NavCell EndCell, Vector3 EndPos, NavigationHeap navHeap, int maxDepth)
	{
		bool flag = false;
		navHeap.Setup(StartPos);
		navHeap.EndCell = EndCell;
		navHeap.StartCell = StartCell;
		navHeap.EndPos = EndPos;
		navHeap.GetNavNode(EndCell).QueryForPath(navHeap, null, 0f);
		NavigationNode navigationNode = null;
		while (navHeap.NotEmpty() && !flag && navHeap.m_NodePools.Count <= maxDepth)
		{
			navigationNode = navHeap.GetTop();
			if (navigationNode.cell == StartCell)
			{
				flag = true;
			}
			else
			{
				navigationNode.ProcessCell(navHeap);
			}
		}
		if (flag)
		{
			NavPath.Setup(StartPos, StartCell, EndPos, EndCell);
			while (navigationNode.cell != null && navigationNode.cell != EndCell && NavPath.m_WaypointList.Count < maxDepth)
			{
				int edge = navigationNode.ArrivalWall();
				Vector3 point = navigationNode.cell.WallMidpoint(edge);
				NavPath.AddWayPoint(point, navigationNode.cell);
				navigationNode = navHeap.GetNavNode(navigationNode.cell.GetLinkNavCell(edge));
			}
			if (NavPath.m_WaypointList.Count >= maxDepth)
			{
				navHeap.Clean();
				return false;
			}
			NavPath.EndPath();
			navHeap.Clean();
			return true;
		}
		navHeap.Clean();
		return false;
	}

	public NavCell FindClosestCell(ref Vector3 Point)
	{
		int x = (int)(Point.x - NavMeshMinPos.x) / PerTileSize;
		int y = (int)(Point.z - NavMeshMinPos.z) / PerTileSize;
		if (GetNavTile(x, y) == null)
		{
			return null;
		}
		return GetNavTile(x, y).FindClosestCell(ref Point);
	}

	public void AsyncRequestNavmeshPath(ThreadRequestElement request, ref int findError, int maxstep)
	{
		RequestNavMeshCount++;
		request.isDone = false;
		request.request = RequestNavmeshPath(request.startPos, request.endPos, ref findError, request.request, maxstep);
		request.isDone = true;
	}

	private void ThreadFindNavPath()
	{
		while (thread.ThreadState != ThreadState.Aborted)
		{
			ThreadRequestElement result;
			while (_requestQueue.TryDequeue(out result))
			{
				if (result.isCancel)
				{
					result.isCancel = false;
					result.isDone = true;
					continue;
				}
				lock (this)
				{
					int findError = 0;
					result.request = RequestNavmeshPath(result.startPos, result.endPos, ref findError);
				}
				result.isDone = true;
			}
			Thread.Sleep(100);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Find Path Thread Exit");
		}
	}
}
