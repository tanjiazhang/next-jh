using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using MySql.Data.MySqlClient;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EditorDataPanel : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	public static long MINID_Real;

	public static string conStr = "Server=192.168.1.7; port=3306; Database=db_jianxia2; Uid=code; Pwd=code123; Connection Timeout = 60000;charset=utf8";

	public static EditorDataPanel instance;

	public Button StartEditorMode;

	public GameObject editorpanel;

	public GameObject page1;

	public GameObject page2;

	public GameObject DetailInfo;

	public GameObject attritem;

	private Transform followTarget;

	public EditData script;

	private int changecount;

	public static bool isclickui = false;

	public static bool isclicknpc = false;

	public Vector3 m_DragStartPoint;

	public static Dictionary<string, GameObject> m_LoadedGameObjectDic = new Dictionary<string, GameObject>();

	public static Dictionary<string, AssetBundle> m_LoadedAssetBundleDic = new Dictionary<string, AssetBundle>();

	public static Dictionary<long, NpcPrototype_Editor> m_NpcPrototypeList = new Dictionary<long, NpcPrototype_Editor>();

	public static Dictionary<long, Areatrigger> m_AreatriggerList = new Dictionary<long, Areatrigger>();

	public static Dictionary<long, teleport_spot> m_TeleportspotList = new Dictionary<long, teleport_spot>();

	public static Dictionary<long, born_points> m_BornPointsList = new Dictionary<long, born_points>();

	public static Dictionary<long, SpawnPointPrototype_Editor> m_SpawnPointPrototypeList = new Dictionary<long, SpawnPointPrototype_Editor>();

	public static Dictionary<long, EntrustEventPointPrototype> m_EntrustEventPointPrototypeList = new Dictionary<long, EntrustEventPointPrototype>();

	public static Dictionary<long, WayPoint> m_RandomNpcPointList = new Dictionary<long, WayPoint>();

	private static GameObject m_Sphere = null;

	private static GameObject m_Arrow = null;

	public static Color[] m_WayPointColors = new Color[12]
	{
		new Color(1f, 0f, 0f, 1f),
		new Color(1f, 0.502f, 0f, 1f),
		new Color(1f, 1f, 0f, 1f),
		new Color(0.502f, 1f, 0f, 1f),
		new Color(0f, 1f, 0f, 1f),
		new Color(0f, 1f, 0.502f, 1f),
		new Color(0f, 1f, 1f, 1f),
		new Color(0f, 0.502f, 1f, 1f),
		new Color(0f, 0f, 1f, 1f),
		new Color(0.502f, 0f, 1f, 1f),
		new Color(1f, 0f, 1f, 1f),
		new Color(1f, 0f, 0.502f, 1f)
	};

	private void Start()
	{
		if (AppGame.Instance.Editjianxia4)
		{
			conStr = "Server=192.168.1.7; port=3306; Database=db_jianxia4; Uid=code; Pwd=code123; Connection Timeout = 60000;charset=utf8";
		}
		m_Sphere = Resources.Load<GameObject>("Prefab/editmodel/Sphere");
		m_Arrow = Resources.Load<GameObject>("Prefab/editmodel/Arrow1");
		if (editorpanel != null)
		{
			editorpanel.SetActive(value: false);
		}
		if (DetailInfo != null)
		{
			DetailInfo.SetActive(value: false);
		}
		MINID_Real = AppGame.Instance.MINID;
		StartEditorMode.GetComponent<Button>().onClick.AddListener(EnterEditMode);
		editorpanel.transform.Find("jump").GetComponent<Button>().onClick.AddListener(delegate
		{
			Transform transform = AppGame.Instance._ObjectRoot.transform.Find(editorpanel.transform.Find("jumpid").Find("InputField").GetComponent<InputField>()
				.text);
				if (transform != null)
				{
					CameraFly.instance.m_TargetCameraState.x = transform.transform.position.x;
					CameraFly.instance.m_TargetCameraState.y = transform.transform.position.y;
					CameraFly.instance.m_TargetCameraState.z = transform.transform.position.z;
					CameraFly.instance.m_InterpolatingCameraState.x = transform.transform.position.x;
					CameraFly.instance.m_InterpolatingCameraState.y = transform.transform.position.y;
					CameraFly.instance.m_InterpolatingCameraState.z = transform.transform.position.z;
				}
			});
			editorpanel.transform.Find("refresh").GetComponent<Button>().onClick.AddListener(delegate
			{
				RefreshModel();
				RefreshNew();
			});
			instance = this;
		}

		public void SetRefreshRandomNpcPoint()
		{
			page2.transform.Find("back").gameObject.SetActive(value: false);
			editorpanel.transform.Find("refresh").GetComponent<Button>().onClick.RemoveAllListeners();
			editorpanel.transform.Find("refresh").GetComponent<Button>().onClick.AddListener(delegate
			{
				RefreshModel();
				RefreshNew(EditorType.RandomNpcPoint);
			});
			editorpanel.transform.Find("check").GetComponent<Button>().onClick.RemoveAllListeners();
			editorpanel.transform.Find("check").GetComponent<Button>().onClick.AddListener(delegate
			{
				SetWayPointGroup();
			});
		}

		public void SetWayPointGroup()
		{
			EditWayPointData editWayPointData = script as EditWayPointData;
			if (!int.TryParse(editorpanel.transform.Find("jumpid").Find("InputField").GetComponent<InputField>()
				.text, out var result))
				{
					return;
				}
				foreach (int wayPointId in editWayPointData.m_WayPointIds)
				{
					m_RandomNpcPointList[wayPointId].group = (short)result;
				}
				foreach (int wayPointId2 in editWayPointData.m_WayPointIds)
				{
					SetWayPointColor(wayPointId2);
				}
			}

			public void CheckWayPoint()
			{
				foreach (KeyValuePair<long, WayPoint> randomNpcPoint in m_RandomNpcPointList)
				{
					if (MoveComponent.GetPositionOnNavMesh(randomNpcPoint.Value.position, out var hitPos, 10f))
					{
						randomNpcPoint.Value.position = hitPos;
					}
				}
				RefreshNew(EditorType.RandomNpcPoint);
			}

			public void RefreshWayPoint(int id)
			{
				if (!m_RandomNpcPointList.ContainsKey(id))
				{
					return;
				}
				WayPoint wayPoint = m_RandomNpcPointList[id];
				string text = "WayPoint_" + id;
				Tools.FindChildRecursive(AppGame.Instance._ObjectRoot.transform, text);
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] != 0L)
					{
						string arrowName = GetArrowName(id, wayPoint.joint[i]);
						Transform transform = Tools.FindChildRecursive(AppGame.Instance._ObjectRoot.transform, arrowName);
						if (transform != null)
						{
							WayPoint wayPoint2 = m_RandomNpcPointList[wayPoint.joint[i]];
							transform.position = (wayPoint.position + wayPoint2.position) / 2f;
							transform.LookAt(wayPoint2.position);
							float magnitude = (wayPoint.position - wayPoint2.position).magnitude;
							transform.localScale = new Vector3(1f, 1f, magnitude);
						}
					}
				}
			}

			public bool DeleteWayPoint(int id)
			{
				if (!m_RandomNpcPointList.ContainsKey(id))
				{
					return false;
				}
				WayPoint wayPoint = m_RandomNpcPointList[id];
				string text = "WayPoint_" + id;
				Transform transform = Tools.FindChildRecursive(AppGame.Instance._ObjectRoot.transform, text);
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == 0L)
					{
						continue;
					}
					if (m_RandomNpcPointList.ContainsKey(wayPoint.joint[i]))
					{
						WayPoint wayPoint2 = m_RandomNpcPointList[wayPoint.joint[i]];
						for (int j = 0; j < 4; j++)
						{
							if (wayPoint2.joint[j] == wayPoint.id)
							{
								wayPoint2.joint[j] = 0L;
							}
						}
					}
					string arrowName = GetArrowName(id, wayPoint.joint[i]);
					Transform transform2 = Tools.FindChildRecursive(AppGame.Instance._ObjectRoot.transform, arrowName);
					if (transform2 != null)
					{
						UnityEngine.Object.Destroy(transform2.gameObject);
					}
				}
				m_RandomNpcPointList.Remove(id);
				UnityEngine.Object.Destroy(transform.gameObject);
				return true;
			}

			public static string GetArrowName(long id1, long id2)
			{
				string result = "Arrow_" + id1 + "_" + id2;
				if (id1 > id2)
				{
					result = "Arrow_" + id2 + "_" + id1;
				}
				return result;
			}

			public void DeleteArrow(long id1, long id2)
			{
				if (!m_RandomNpcPointList.ContainsKey(id1) || !m_RandomNpcPointList.ContainsKey(id2))
				{
					return;
				}
				WayPoint wayPoint = m_RandomNpcPointList[id1];
				WayPoint wayPoint2 = m_RandomNpcPointList[id2];
				string arrowName = GetArrowName(id1, id2);
				Transform transform = Tools.FindChildRecursive(AppGame.Instance._ObjectRoot.transform, arrowName);
				if (transform != null)
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == id2)
					{
						wayPoint.joint[i] = 0L;
					}
					if (wayPoint2.joint[i] == id1)
					{
						wayPoint2.joint[i] = 0L;
					}
				}
			}

			public bool AddArrow(int id1, long id2)
			{
				if (!m_RandomNpcPointList.ContainsKey(id1) || !m_RandomNpcPointList.ContainsKey(id2))
				{
					return false;
				}
				WayPoint wayPoint = m_RandomNpcPointList[id1];
				WayPoint wayPoint2 = m_RandomNpcPointList[id2];
				int num = FindWayPointFreeIndex(wayPoint);
				int num2 = FindWayPointFreeIndex(wayPoint2);
				if (num == -1 || num2 == -1)
				{
					return false;
				}
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == id2)
					{
						return false;
					}
					if (wayPoint2.joint[i] == id1)
					{
						return false;
					}
				}
				wayPoint.joint[num] = id2;
				wayPoint2.joint[num2] = id1;
				AddArrowModel(id1, id2);
				return true;
			}

			public void SetWayPointColor(long id)
			{
				WayPoint wayPoint = m_RandomNpcPointList[id];
				Color color = m_WayPointColors[wayPoint.group % m_WayPointColors.Count()];
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == 0L || !m_RandomNpcPointList.ContainsKey(wayPoint.joint[i]))
					{
						continue;
					}
					WayPoint wayPoint2 = m_RandomNpcPointList[wayPoint.joint[i]];
					string arrowName = GetArrowName(wayPoint.id, wayPoint2.id);
					Transform transform = Tools.FindChild(AppGame.Instance._ObjectRoot.transform, arrowName);
					if (transform != null)
					{
						if (wayPoint2.group == wayPoint.group)
						{
							SetArrowColor(transform.gameObject, color);
						}
						else
						{
							SetArrowColor(transform.gameObject, Color.black);
						}
					}
				}
			}

			public static void SetWayPointColorGame(long id)
			{
				WayPoint wayPoint = WayPoint.mTemplateList[id];
				Color color = m_WayPointColors[wayPoint.group % m_WayPointColors.Count()];
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == 0L || !WayPoint.mTemplateList.ContainsKey(wayPoint.joint[i]))
					{
						continue;
					}
					WayPoint wayPoint2 = WayPoint.mTemplateList[wayPoint.joint[i]];
					string arrowName = GetArrowName(wayPoint.id, wayPoint2.id);
					Transform transform = Tools.FindChild(AppGame.Instance._ObjectRoot.transform, arrowName);
					if (transform != null)
					{
						if (wayPoint2.group == wayPoint.group)
						{
							SetArrowColor(transform.gameObject, color);
						}
						else
						{
							SetArrowColor(transform.gameObject, Color.black);
						}
					}
				}
			}

			public static void SetArrowColor(GameObject arrow, Color color)
			{
				arrow.GetComponentInChildren<MeshRenderer>().material.SetColor("_UnlitColor", color);
			}

			public void AddArrowModel(long id1, long id2)
			{
				WayPoint wayPoint = m_RandomNpcPointList[id1];
				WayPoint wayPoint2 = m_RandomNpcPointList[id2];
				string arrowName = GetArrowName(id1, id2);
				if (!(Tools.FindChild(AppGame.Instance._ObjectRoot.transform, arrowName) != null))
				{
					GameObject obj = UnityEngine.Object.Instantiate(m_Arrow);
					obj.name = arrowName;
					obj.transform.parent = AppGame.Instance._ObjectRoot.transform;
					obj.transform.position = (wayPoint.position + wayPoint2.position) / 2f;
					obj.transform.LookAt(wayPoint2.position);
					float magnitude = (wayPoint.position - wayPoint2.position).magnitude;
					obj.transform.localScale = new Vector3(1f, 1f, magnitude);
				}
			}

			private int FindWayPointFreeIndex(WayPoint wayPoint)
			{
				for (int i = 0; i < 4; i++)
				{
					if (wayPoint.joint[i] == 0L)
					{
						return i;
					}
				}
				return -1;
			}

			private void Update()
			{
				isclickui = EventSystem.current.IsPointerOverGameObject();
				if (isclickui)
				{
					return;
				}
				if (Input.GetMouseButtonDown(0))
				{
					if (followTarget != null)
					{
						UnityEngine.Object.Destroy(followTarget.GetComponent<HighlightableObject>());
					}
					if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
					{
						if (int.TryParse(hitInfo.transform.name, out var result))
						{
							isclicknpc = true;
							followTarget = hitInfo.transform;
							followTarget.gameObject.AddComponent<HighlightableObject>().ConstantOn();
							DetailInfo.SetActive(value: true);
							m_DragStartPoint = followTarget.position;
							SyncID(result, followTarget.gameObject);
							if (script != null && !script.isDeleteMode)
							{
								script.closetoggle();
							}
							return;
						}
						if (script != null && script.CheckSelect(hitInfo.transform))
						{
							result = script.GetIdFromObjName(hitInfo.transform);
							isclicknpc = true;
							followTarget = hitInfo.transform;
							followTarget.gameObject.AddComponent<HighlightableObject>().ConstantOn();
							DetailInfo.SetActive(value: true);
							m_DragStartPoint = followTarget.position;
							SyncID(result, followTarget.gameObject);
							if (script != null && !script.isDeleteMode && !script.isModifyArrowMode)
							{
								script.closetoggle();
							}
							return;
						}
					}
					followTarget = null;
				}
				if (followTarget == null)
				{
					DetailInfo.SetActive(value: false);
				}
				if (Input.GetMouseButtonUp(0))
				{
					isclicknpc = false;
					if (script != null && script.isModifyArrowMode && followTarget != null)
					{
						Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
						RaycastHit[] array = Physics.RaycastAll(ray);
						if (array.Length != 0)
						{
							RaycastHit raycastHit = array[0];
							RaycastHit[] array2 = array;
							for (int i = 0; i < array2.Length; i++)
							{
								RaycastHit raycastHit2 = array2[i];
								if (!(raycastHit2.transform == followTarget.transform) && Vector3.Distance(ray.origin, raycastHit2.point) < Vector3.Distance(ray.origin, raycastHit.point))
								{
									raycastHit = raycastHit2;
								}
							}
							if (raycastHit.transform == null || raycastHit.transform == followTarget.transform || Vector3.Distance(m_DragStartPoint, raycastHit.point) < 0.3f)
							{
								return;
							}
							if (followTarget.transform.name.StartsWith("WayPoint_"))
							{
								int num = int.Parse(followTarget.transform.name.Replace("WayPoint_", ""));
								if (m_RandomNpcPointList.ContainsKey(num))
								{
									Transform transform = raycastHit.transform;
									if (transform.name.StartsWith("WayPoint_"))
									{
										int num2 = int.Parse(transform.transform.name.Replace("WayPoint_", ""));
										if (script.isModifyArrowMode)
										{
											AddArrow(num, num2);
										}
									}
								}
							}
						}
					}
				}
				if (!isclicknpc || !(script != null) || script.isDeleteMode || !(followTarget != null) || !Input.GetMouseButton(0))
				{
					return;
				}
				Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit[] array3 = Physics.RaycastAll(ray2);
				if (array3.Length == 0)
				{
					return;
				}
				RaycastHit raycastHit3 = (from e in array3.ToList()
					where e.transform != followTarget.transform
					select e).FirstOrDefault();
				foreach (RaycastHit item in from e in array3.ToList()
					where e.transform != followTarget.transform
					select e)
				{
					if (Vector3.Distance(ray2.origin, item.point) < Vector3.Distance(ray2.origin, raycastHit3.point))
					{
						raycastHit3 = item;
					}
				}
				if (raycastHit3.transform == null || raycastHit3.transform == followTarget.transform || Vector3.Distance(m_DragStartPoint, raycastHit3.point) < 0.3f || script.isModifyArrowMode)
				{
					return;
				}
				followTarget.transform.position = raycastHit3.point;
				if (followTarget.transform.name.StartsWith("EntrustEventPoint_"))
				{
					int id = int.Parse(followTarget.transform.name.Replace("EntrustEventPoint_", ""));
					EntrustEventPointPrototype entrustEventPointPrototype = EditEntrustEventPointData.createobjs.Where((EntrustEventPointPrototype e) => e.id == id).FirstOrDefault();
					if (entrustEventPointPrototype == null && m_EntrustEventPointPrototypeList.ContainsKey(id))
					{
						entrustEventPointPrototype = m_EntrustEventPointPrototypeList[id];
					}
					if (entrustEventPointPrototype != null)
					{
						SetTransformValue(entrustEventPointPrototype, followTarget.gameObject);
					}
				}
				if (followTarget.transform.name.StartsWith("WayPoint_"))
				{
					int num3 = int.Parse(followTarget.transform.name.Replace("WayPoint_", ""));
					if (m_RandomNpcPointList.ContainsKey(num3))
					{
						SetTransformValue(m_RandomNpcPointList[num3], followTarget.gameObject);
						RefreshWayPoint(num3);
					}
				}
				else if (m_NpcPrototypeList.ContainsKey(int.Parse(followTarget.transform.name)))
				{
					SetTransformValue(m_NpcPrototypeList[int.Parse(followTarget.transform.name)], followTarget.gameObject);
				}
				else if (m_AreatriggerList.ContainsKey(int.Parse(followTarget.transform.name)))
				{
					SetTransformValue(m_AreatriggerList[int.Parse(followTarget.transform.name)], followTarget.gameObject);
				}
				else if (m_BornPointsList.ContainsKey(int.Parse(followTarget.transform.name)))
				{
					SetTransformValue(m_BornPointsList[int.Parse(followTarget.transform.name)], followTarget.gameObject);
				}
				else if (m_TeleportspotList.ContainsKey(int.Parse(followTarget.transform.name)))
				{
					SetTransformValue(m_TeleportspotList[int.Parse(followTarget.transform.name)], followTarget.gameObject);
				}
				else if (m_SpawnPointPrototypeList.ContainsKey(int.Parse(followTarget.transform.name)))
				{
					SetTransformValue(m_SpawnPointPrototypeList[int.Parse(followTarget.transform.name)], followTarget.gameObject);
				}
			}

			private void SyncID(int id, GameObject obj)
			{
				foreach (KeyValuePair<long, NpcPrototype_Editor> npcPrototype in m_NpcPrototypeList)
				{
					if (npcPrototype.Key == id)
					{
						ShowNpcDetailPanel(npcPrototype.Value, obj);
					}
				}
				foreach (KeyValuePair<long, Areatrigger> areatrigger in m_AreatriggerList)
				{
					if (areatrigger.Key == id)
					{
						ShowNpcDetailPanel(areatrigger.Value, obj);
					}
				}
				foreach (KeyValuePair<long, teleport_spot> teleportspot in m_TeleportspotList)
				{
					if (teleportspot.Key == id)
					{
						ShowNpcDetailPanel(teleportspot.Value, obj);
					}
				}
				foreach (KeyValuePair<long, born_points> bornPoints in m_BornPointsList)
				{
					if (bornPoints.Key == id)
					{
						ShowNpcDetailPanel(bornPoints.Value, obj);
					}
				}
				foreach (KeyValuePair<long, SpawnPointPrototype_Editor> spawnPointPrototype in m_SpawnPointPrototypeList)
				{
					if (spawnPointPrototype.Key == id)
					{
						ShowNpcDetailPanel(spawnPointPrototype.Value, obj);
					}
				}
				foreach (NpcPrototype_Editor createnpc in EditNpcData.createnpcs)
				{
					if (createnpc.id == id)
					{
						ShowNpcDetailPanel(createnpc, obj);
					}
				}
				foreach (born_points createobj in EditBornData.createobjs)
				{
					if (createobj.id == id)
					{
						ShowNpcDetailPanel(createobj, obj);
					}
				}
				foreach (teleport_spot createobj2 in EditTeleData.createobjs)
				{
					if (createobj2.id == id)
					{
						ShowNpcDetailPanel(createobj2, obj);
					}
				}
				foreach (Areatrigger createobj3 in EditTriggerData.createobjs)
				{
					if (createobj3.id == id)
					{
						ShowNpcDetailPanel(createobj3, obj);
					}
				}
				foreach (SpawnPointPrototype_Editor createobj4 in EditSpwData.createobjs)
				{
					if (createobj4.id == id)
					{
						ShowNpcDetailPanel(createobj4, obj);
					}
				}
				foreach (KeyValuePair<long, EntrustEventPointPrototype> entrustEventPointPrototype in m_EntrustEventPointPrototypeList)
				{
					if (entrustEventPointPrototype.Key == id)
					{
						ShowNpcDetailPanel(entrustEventPointPrototype.Value, obj);
					}
				}
				foreach (EntrustEventPointPrototype createobj5 in EditEntrustEventPointData.createobjs)
				{
					if (createobj5.id == id)
					{
						ShowNpcDetailPanel(createobj5, obj);
					}
				}
				foreach (KeyValuePair<long, WayPoint> randomNpcPoint in m_RandomNpcPointList)
				{
					if (randomNpcPoint.Key == id)
					{
						ShowNpcDetailPanel(randomNpcPoint.Value, obj);
					}
				}
				foreach (WayPoint createobj6 in EditWayPointData.createobjs)
				{
					if (createobj6.id == id)
					{
						ShowNpcDetailPanel(createobj6, obj);
					}
				}
			}

			private void ShowNpcDetailPanel(object info, GameObject prefab)
			{
				SetOperateFuc(info, prefab);
				for (int i = 0; i < attritem.transform.parent.childCount; i++)
				{
					if (attritem.transform.parent.GetChild(i) != attritem.transform)
					{
						UnityEngine.Object.Destroy(attritem.transform.parent.GetChild(i).gameObject);
					}
				}
				attritem.SetActive(value: true);
				FieldInfo[] fields = info.GetType().GetFields();
				foreach (FieldInfo fieldInfo in fields)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(attritem, attritem.transform.parent);
					SetAttriItemInfo(fieldInfo, info, gameObject);
					if (fieldInfo.Name == "id")
					{
						gameObject.transform.Find("InputField").GetComponent<InputField>().interactable = false;
					}
					if (fieldInfo.Name == "mTemplateList")
					{
						gameObject.transform.Find("InputField").GetComponent<InputField>().interactable = false;
					}
					if (fieldInfo.Name == "tempList")
					{
						gameObject.transform.Find("InputField").GetComponent<InputField>().interactable = false;
					}
					if (fieldInfo.Name == "patrolList")
					{
						gameObject.transform.Find("InputField").GetComponent<InputField>().interactable = false;
					}
				}
				attritem.SetActive(value: false);
			}

			private void SetOperateFuc(object info, GameObject obj)
			{
				Transform transform = base.transform.Find("DetailInfo/edittrans");
				Button[] componentsInChildren = transform.GetComponentsInChildren<Button>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].onClick.RemoveAllListeners();
				}
				transform.Find("left").GetComponent<Button>().onClick.AddListener(delegate
				{
					SetTransformValue(info, obj);
					obj.transform.Translate(-Vector3.right, Space.Self);
				});
				transform.Find("right").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Translate(Vector3.right / 5f, Space.Self);
					SetTransformValue(info, obj);
				});
				transform.Find("forward").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Translate(Vector3.forward / 5f, Space.Self);
					SetTransformValue(info, obj);
				});
				transform.Find("back").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Translate(-Vector3.forward / 5f, Space.Self);
					SetTransformValue(info, obj);
				});
				transform.Find("up").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Translate(Vector3.up / 5f);
					SetTransformValue(info, obj);
				});
				transform.Find("down").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Translate(-Vector3.up / 5f);
					SetTransformValue(info, obj);
				});
				transform.Find("rotateL").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Rotate(Vector3.up * 3f);
					SetTransformValue(info, obj);
				});
				transform.Find("rotateR").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.Rotate(-Vector3.up * 3f);
					SetTransformValue(info, obj);
				});
				transform.Find("rotation").GetComponent<Slider>().onValueChanged.RemoveAllListeners();
				transform.Find("rotation").GetComponent<Slider>().onValueChanged.AddListener(delegate(float value)
				{
					obj.transform.rotation = Quaternion.Euler(0f, value * 360f, 0f);
					SetTransformValue(info, obj);
				});
				transform.Find("larger").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.localScale = new Vector3(1.1f * obj.transform.localScale.x, 1.1f * obj.transform.localScale.y, 1.1f * obj.transform.localScale.z);
					SetTransformValue(info, obj);
				});
				transform.Find("smaller").GetComponent<Button>().onClick.AddListener(delegate
				{
					obj.transform.localScale = new Vector3(obj.transform.localScale.x / 1.1f, obj.transform.localScale.y / 1.1f, obj.transform.localScale.z / 1.1f);
					SetTransformValue(info, obj);
				});
			}

			public void SetTransformValue(object info, GameObject obj)
			{
				if (null != info.GetType().GetField("x"))
				{
					info.GetType().GetField("x").SetValue(info, obj.transform.position.x);
				}
				if (null != info.GetType().GetField("y"))
				{
					info.GetType().GetField("y").SetValue(info, obj.transform.position.y);
				}
				if (null != info.GetType().GetField("z"))
				{
					info.GetType().GetField("z").SetValue(info, obj.transform.position.z);
				}
				if (null != info.GetType().GetField("position"))
				{
					info.GetType().GetField("position").SetValue(info, obj.transform.position);
				}
				if (null != info.GetType().GetField("o"))
				{
					info.GetType().GetField("o").SetValue(info, obj.transform.rotation.eulerAngles.y);
				}
				if (null != info.GetType().GetField("scale"))
				{
					info.GetType().GetField("scale").SetValue(info, obj.transform.localScale.x);
				}
				if (null != info.GetType().GetField("radiusx"))
				{
					info.GetType().GetField("radiusx").SetValue(info, obj.transform.localScale.x);
				}
				if (null != info.GetType().GetField("radiusy"))
				{
					info.GetType().GetField("radiusy").SetValue(info, obj.transform.localScale.y);
				}
				if (null != info.GetType().GetField("radiusz"))
				{
					info.GetType().GetField("radiusz").SetValue(info, obj.transform.localScale.z);
				}
				ShowNpcDetailPanel(info, obj);
			}

			private void SetAttriItemInfo(FieldInfo info, object obj, GameObject item)
			{
				item.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = info.Name;
				if (info.GetValue(obj) != null)
				{
					item.transform.Find("InputField").GetComponent<InputField>().text = info.GetValue(obj).ToString();
				}
				if ("mTemplateList" == info.Name)
				{
					string text = info.GetValue(obj).ToString();
					text = text.Substring(text.LastIndexOf('.') + 1);
					text = text.Substring(text.LastIndexOf(',') + 1);
					item.transform.Find("InputField").GetComponent<InputField>().text = text;
				}
				item.transform.Find("InputField").GetComponent<InputField>().onEndEdit.AddListener(delegate(string call)
				{
					if (info.FieldType == 1.GetType())
					{
						int.TryParse(call, out var result);
						info.SetValue(obj, result);
					}
					else if (info.FieldType == " ".GetType())
					{
						info.SetValue(obj, call);
					}
					else if (info.FieldType == 1f.GetType())
					{
						float.TryParse(call, out var result2);
						info.SetValue(obj, result2);
					}
					changecount++;
				});
			}

			public static void CallBack(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
			{
			}

			private IEnumerator refresh(EditorType type = EditorType.All)
			{
				yield return new WaitForSeconds(1f);
				Refresh(type);
			}

			public void RefreshModel(EditorType type = EditorType.All)
			{
				ReadFromDB();
			}

			public static void ReadFromDB()
			{
				using MySqlConnection mySqlConnection = new MySqlConnection(conStr);
				if (mySqlConnection == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.Log("读取数据库失败");
					}
					return;
				}
				m_NpcPrototypeList.Clear();
				mySqlConnection.Open();
				MySqlDataReader mySqlDataReader = new MySqlCommand("SELECT * FROM npc_prototype", mySqlConnection).ExecuteReader();
				while (mySqlDataReader.Read())
				{
					NpcPrototype_Editor npcPrototype_Editor = new NpcPrototype_Editor();
					npcPrototype_Editor.id = mySqlDataReader.GetInt32("id");
					npcPrototype_Editor.name = mySqlDataReader.GetString("Name");
					npcPrototype_Editor.nameId = mySqlDataReader.GetInt32("nameid");
					npcPrototype_Editor.titleId = mySqlDataReader.GetInt32("titleid");
					npcPrototype_Editor.NpcType = (byte)mySqlDataReader.GetInt32("NpcType");
					npcPrototype_Editor.NpcSubType = (ushort)mySqlDataReader.GetInt32("NpcSubType");
					npcPrototype_Editor.shopID = mySqlDataReader.GetInt32("ShopID");
					npcPrototype_Editor.popoId = mySqlDataReader.GetString("popID");
					npcPrototype_Editor.chatScript = mySqlDataReader.GetInt32("ChatScript");
					npcPrototype_Editor.miscValue = mySqlDataReader.GetInt32("misvalue");
					npcPrototype_Editor.lootGroupId = mySqlDataReader.GetString("lootGroupId");
					npcPrototype_Editor.mapId = (byte)mySqlDataReader.GetInt32("mapId");
					npcPrototype_Editor.x = mySqlDataReader.GetFloat("x");
					npcPrototype_Editor.y = mySqlDataReader.GetFloat("y");
					npcPrototype_Editor.z = mySqlDataReader.GetFloat("z");
					npcPrototype_Editor.o = mySqlDataReader.GetFloat("o");
					int result;
					if (Convert.IsDBNull(mySqlDataReader.GetValue(16)))
					{
						npcPrototype_Editor.isactive = 0;
					}
					else if (int.TryParse(mySqlDataReader.GetString("isactive"), out result))
					{
						if (result == 1)
						{
							npcPrototype_Editor.isactive = 1;
						}
						else
						{
							npcPrototype_Editor.isactive = 0;
						}
					}
					npcPrototype_Editor.aiScript = ((!Convert.IsDBNull(mySqlDataReader.GetValue(17))) ? mySqlDataReader.GetInt32("aiScript") : 0);
					npcPrototype_Editor.introduceId = mySqlDataReader.GetInt32("IntroduceId");
					npcPrototype_Editor.defaultAnim = mySqlDataReader.GetString("defaultAnim");
					npcPrototype_Editor.bag = mySqlDataReader.GetString("bag");
					npcPrototype_Editor.equip = mySqlDataReader.GetString("equip");
					npcPrototype_Editor.scale = (float)mySqlDataReader.GetInt32("scale") / 100f;
					npcPrototype_Editor.relationfilter = (ushort)mySqlDataReader.GetInt32("relationfilter");
					npcPrototype_Editor.sectGenreId = mySqlDataReader.GetString("sectGenreId");
					npcPrototype_Editor.baseId = mySqlDataReader.GetInt32("baseId");
					npcPrototype_Editor.npcAttribute = (ushort)mySqlDataReader.GetInt32("npcAttribute");
					npcPrototype_Editor.miscValue2 = mySqlDataReader.GetInt32("misvalue2");
					npcPrototype_Editor.miscValue3 = mySqlDataReader.GetInt32("misvalue3");
					npcPrototype_Editor.bubblegroupid = mySqlDataReader.GetString("bubblegroupid");
					npcPrototype_Editor.talents = mySqlDataReader.GetString("talents");
					npcPrototype_Editor.stunts = mySqlDataReader.GetString("stunts");
					npcPrototype_Editor.shopInitMoney = mySqlDataReader.GetString("shopInitMoney");
					npcPrototype_Editor.menpaitalents = (Convert.IsDBNull(mySqlDataReader.GetValue(33)) ? "" : mySqlDataReader.GetString("menpaitalents"));
					npcPrototype_Editor.characterlineFlag = mySqlDataReader.GetString("characterlineFlag");
					npcPrototype_Editor.menpaiinfo = (Convert.IsDBNull(mySqlDataReader.GetValue(35)) ? "" : mySqlDataReader.GetString("menpaiinfo"));
					try
					{
						m_NpcPrototypeList.Add(npcPrototype_Editor.id, npcPrototype_Editor);
					}
					catch (Exception)
					{
						DebugManager.ExDebugLogErrorFormat("npc_prototype中id为{0}的数据重复", npcPrototype_Editor.id);
					}
				}
				mySqlDataReader.Close();
				m_AreatriggerList.Clear();
				MySqlDataReader mySqlDataReader2 = new MySqlCommand("SELECT * FROM areatrigger", mySqlConnection).ExecuteReader();
				while (mySqlDataReader2.Read())
				{
					Areatrigger areatrigger = new Areatrigger();
					areatrigger.id = mySqlDataReader2.GetInt32("id");
					areatrigger.mapID = (byte)mySqlDataReader2.GetInt32("mapId");
					areatrigger.x = mySqlDataReader2.GetFloat("x");
					areatrigger.y = mySqlDataReader2.GetFloat("y");
					areatrigger.z = mySqlDataReader2.GetFloat("z");
					areatrigger.o = mySqlDataReader2.GetFloat("o");
					areatrigger.script_in = ((!Convert.IsDBNull(mySqlDataReader2.GetValue(6))) ? mySqlDataReader2.GetInt32("script_in") : 0);
					areatrigger.script_out = mySqlDataReader2.GetInt32("script_out");
					areatrigger.isactive = ((mySqlDataReader2.GetChar("isactive") == '1') ? 1 : 0);
					areatrigger.radiusx = mySqlDataReader2.GetFloat("radiusx");
					areatrigger.radiusy = mySqlDataReader2.GetFloat("radiusy");
					areatrigger.radiusz = mySqlDataReader2.GetFloat("radiusz");
					areatrigger.triggertype = (byte)mySqlDataReader2.GetInt32("triggertype");
					areatrigger.displayerId = mySqlDataReader2.GetInt32("displayerId");
					areatrigger.triggerCount = mySqlDataReader2.GetInt32("triggerCount");
					areatrigger.triggerresulttype = (byte)mySqlDataReader2.GetInt32("triggerresulttype");
					areatrigger.bSave = (byte)mySqlDataReader2.GetInt32("bSave");
					areatrigger.bgm = mySqlDataReader2.GetString("bgm");
					areatrigger.byTable = (byte)mySqlDataReader2.GetInt32("bytable");
					m_AreatriggerList.Add(areatrigger.id, areatrigger);
				}
				mySqlDataReader2.Close();
				m_TeleportspotList.Clear();
				MySqlDataReader mySqlDataReader3 = new MySqlCommand("SELECT * FROM teleport_spot", mySqlConnection).ExecuteReader();
				mySqlDataReader3.Read();
				while (mySqlDataReader3.Read())
				{
					teleport_spot teleport_spot = new teleport_spot();
					teleport_spot.id = mySqlDataReader3.GetInt32(0);
					teleport_spot.mapId = mySqlDataReader3.GetInt32(1);
					teleport_spot.name = mySqlDataReader3.GetString(2);
					teleport_spot.x = mySqlDataReader3.GetFloat(3);
					teleport_spot.y = mySqlDataReader3.GetFloat(4);
					teleport_spot.z = mySqlDataReader3.GetFloat(5);
					teleport_spot.targetmapid = mySqlDataReader3.GetInt32(6);
					teleport_spot.targetbornid = mySqlDataReader3.GetInt32(7);
					teleport_spot.levelmin = mySqlDataReader3.GetInt32(8);
					teleport_spot.levelmax = mySqlDataReader3.GetInt32(9);
					teleport_spot.itemid = mySqlDataReader3.GetInt32(10);
					teleport_spot.itemcout = mySqlDataReader3.GetInt32(11);
					teleport_spot.displayerid = mySqlDataReader3.GetInt32(12);
					teleport_spot.isactive = mySqlDataReader3.GetInt32(13);
					teleport_spot.scriptid = mySqlDataReader3.GetInt32(14);
					m_TeleportspotList.Add(teleport_spot.id, teleport_spot);
				}
				mySqlDataReader3.Close();
				m_BornPointsList.Clear();
				MySqlDataReader mySqlDataReader4 = new MySqlCommand("SELECT * FROM born_points", mySqlConnection).ExecuteReader();
				while (mySqlDataReader4.Read())
				{
					born_points born_points = new born_points();
					born_points.id = mySqlDataReader4.GetInt32(0);
					born_points.x = mySqlDataReader4.GetFloat(1);
					born_points.y = mySqlDataReader4.GetFloat(2);
					born_points.z = mySqlDataReader4.GetFloat(3);
					born_points.o = mySqlDataReader4.GetFloat(4);
					born_points.borntype = (byte)mySqlDataReader4.GetInt32(5);
					born_points.mapId = (byte)mySqlDataReader4.GetInt32(6);
					born_points.faction = (byte)mySqlDataReader4.GetInt32(7);
					m_BornPointsList.Add(born_points.id, born_points);
				}
				mySqlDataReader4.Close();
				m_SpawnPointPrototypeList.Clear();
				MySqlDataReader mySqlDataReader5 = new MySqlCommand("SELECT * FROM spawnpoint", mySqlConnection).ExecuteReader();
				while (mySqlDataReader5.Read())
				{
					SpawnPointPrototype_Editor spawnPointPrototype_Editor = new SpawnPointPrototype_Editor();
					spawnPointPrototype_Editor.id = mySqlDataReader5.GetInt32(0);
					spawnPointPrototype_Editor.mapId = mySqlDataReader5.GetInt32(1);
					spawnPointPrototype_Editor.spawntype = mySqlDataReader5.GetInt32(2);
					spawnPointPrototype_Editor.x = mySqlDataReader5.GetFloat(3);
					spawnPointPrototype_Editor.y = mySqlDataReader5.GetFloat(4);
					spawnPointPrototype_Editor.z = mySqlDataReader5.GetFloat(5);
					spawnPointPrototype_Editor.o = mySqlDataReader5.GetFloat(6);
					spawnPointPrototype_Editor.rateType = mySqlDataReader5.GetInt32(7);
					spawnPointPrototype_Editor.template = mySqlDataReader5.GetString(8);
					spawnPointPrototype_Editor.refreshCount = mySqlDataReader5.GetInt32(9);
					spawnPointPrototype_Editor.refreshInterval = (ushort)((!Convert.IsDBNull(mySqlDataReader5.GetValue(10))) ? mySqlDataReader5.GetInt32(10) : 0);
					spawnPointPrototype_Editor.isActive = mySqlDataReader5.GetInt32(11);
					spawnPointPrototype_Editor.param1 = (ushort)mySqlDataReader5.GetInt32(12);
					spawnPointPrototype_Editor.radius = mySqlDataReader5.GetString(13);
					spawnPointPrototype_Editor.refreshType = ((!Convert.IsDBNull(mySqlDataReader5.GetValue(14))) ? mySqlDataReader5.GetInt32(14) : 0);
					spawnPointPrototype_Editor.condition1 = mySqlDataReader5.GetString(15);
					spawnPointPrototype_Editor.shenBingId = mySqlDataReader5.GetInt32(16);
					m_SpawnPointPrototypeList.Add(spawnPointPrototype_Editor.id, spawnPointPrototype_Editor);
				}
				mySqlDataReader5.Close();
				m_EntrustEventPointPrototypeList.Clear();
				MySqlDataReader mySqlDataReader6 = new MySqlCommand("SELECT * FROM entrust_event_point_prototype", mySqlConnection).ExecuteReader();
				while (mySqlDataReader6.Read())
				{
					EntrustEventPointPrototype entrustEventPointPrototype = new EntrustEventPointPrototype();
					entrustEventPointPrototype.id = mySqlDataReader6.GetInt32("id");
					entrustEventPointPrototype.mapId = mySqlDataReader6.GetInt32("mapId");
					entrustEventPointPrototype.x = mySqlDataReader6.GetFloat("x");
					entrustEventPointPrototype.y = mySqlDataReader6.GetFloat("y");
					entrustEventPointPrototype.z = mySqlDataReader6.GetFloat("z");
					entrustEventPointPrototype.type = mySqlDataReader6.GetString("type");
					m_EntrustEventPointPrototypeList[entrustEventPointPrototype.id] = entrustEventPointPrototype;
				}
				mySqlDataReader6.Close();
				m_RandomNpcPointList.Clear();
				MySqlDataReader mySqlDataReader7 = new MySqlCommand("SELECT * FROM way_point", mySqlConnection).ExecuteReader();
				while (mySqlDataReader7.Read())
				{
					WayPoint wayPoint = new WayPoint();
					wayPoint.id = mySqlDataReader7.GetInt32("id");
					wayPoint.position.x = mySqlDataReader7.GetFloat("x");
					wayPoint.position.y = mySqlDataReader7.GetFloat("y");
					wayPoint.position.z = mySqlDataReader7.GetFloat("z");
					wayPoint.joint[0] = mySqlDataReader7.GetInt32("joint1");
					wayPoint.joint[1] = mySqlDataReader7.GetInt32("joint2");
					wayPoint.joint[2] = mySqlDataReader7.GetInt32("joint3");
					wayPoint.joint[3] = mySqlDataReader7.GetInt32("joint4");
					wayPoint.group = (short)mySqlDataReader7.GetInt32("attribute");
					wayPoint.eventGroup = mySqlDataReader7.GetInt32("eventGroup");
					m_RandomNpcPointList[wayPoint.id] = wayPoint;
				}
				mySqlDataReader7.Close();
			}

			public static void Refresh(EditorType type = EditorType.All)
			{
			}

			public static void SetProtoType()
			{
				NpcPrototype_Editor.mTemplateList.Clear();
				foreach (KeyValuePair<long, NpcPrototype_Editor> npcPrototype in m_NpcPrototypeList)
				{
					if (npcPrototype.Value.id > AppGame.Instance.MINID && npcPrototype.Value.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = npcPrototype.Value.id;
					}
					if (!NpcPrototype_Editor.mTemplateList.ContainsKey(npcPrototype.Value.id))
					{
						NpcPrototype_Editor.mTemplateList.Add(npcPrototype.Value.id, npcPrototype.Value);
					}
					else
					{
						NpcPrototype_Editor.mTemplateList[npcPrototype.Value.id] = npcPrototype.Value;
					}
				}
				Areatrigger.mTemplateList.Clear();
				foreach (KeyValuePair<long, Areatrigger> areatrigger in m_AreatriggerList)
				{
					Areatrigger value = areatrigger.Value;
					if (value.id > AppGame.Instance.MINID && value.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value.id;
					}
					if (!Areatrigger.mTemplateList.ContainsKey(value.id))
					{
						Areatrigger.mTemplateList.Add(value.id, value);
					}
					else
					{
						Areatrigger.mTemplateList[value.id] = value;
					}
				}
				teleport_spot.mTemplateList.Clear();
				foreach (KeyValuePair<long, teleport_spot> teleportspot in m_TeleportspotList)
				{
					teleport_spot value2 = teleportspot.Value;
					if (value2.id > AppGame.Instance.MINID && value2.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value2.id;
					}
					if (!teleport_spot.mTemplateList.ContainsKey(value2.id))
					{
						teleport_spot.mTemplateList.Add(value2.id, value2);
					}
					else
					{
						teleport_spot.mTemplateList[value2.id] = value2;
					}
				}
				born_points.mTemplateList.Clear();
				foreach (KeyValuePair<long, born_points> bornPoints in m_BornPointsList)
				{
					born_points value3 = bornPoints.Value;
					if (value3.id > AppGame.Instance.MINID && value3.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value3.id;
					}
					if (!born_points.mTemplateList.ContainsKey(value3.id))
					{
						born_points.mTemplateList.Add(value3.id, value3);
					}
					else
					{
						born_points.mTemplateList[value3.id] = value3;
					}
				}
				SpawnPointPrototype_Editor.mTemplateList.Clear();
				foreach (KeyValuePair<long, SpawnPointPrototype_Editor> spawnPointPrototype in m_SpawnPointPrototypeList)
				{
					SpawnPointPrototype_Editor value4 = spawnPointPrototype.Value;
					if (value4.id > AppGame.Instance.MINID && value4.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value4.id;
					}
					if (!SpawnPointPrototype_Editor.mTemplateList.ContainsKey(value4.id))
					{
						SpawnPointPrototype_Editor.mTemplateList.Add(value4.id, value4);
					}
					else
					{
						SpawnPointPrototype_Editor.mTemplateList[value4.id] = value4;
					}
				}
				EntrustEventPointPrototype.mTemplateList.Clear();
				foreach (KeyValuePair<long, EntrustEventPointPrototype> entrustEventPointPrototype in m_EntrustEventPointPrototypeList)
				{
					EntrustEventPointPrototype value5 = entrustEventPointPrototype.Value;
					if (value5.id > AppGame.Instance.MINID && value5.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value5.id;
					}
					EntrustEventPointPrototype.mTemplateList[value5.id] = value5;
				}
				WayPoint.mTemplateList.Clear();
				foreach (KeyValuePair<long, WayPoint> randomNpcPoint in m_RandomNpcPointList)
				{
					WayPoint value6 = randomNpcPoint.Value;
					if (value6.id > AppGame.Instance.MINID && value6.id < AppGame.Instance.MAXID)
					{
						AppGame.Instance.MINID = value6.id;
					}
					WayPoint.mTemplateList[value6.id] = value6;
				}
			}

			public static void RefreshNew(EditorType type = EditorType.All)
			{
				Transform[] componentsInChildren = AppGame.Instance._ObjectRoot.GetComponentsInChildren<Transform>();
				foreach (Transform transform in componentsInChildren)
				{
					if (transform != AppGame.Instance._ObjectRoot.transform)
					{
						UnityEngine.Object.Destroy(transform.gameObject);
					}
				}
				SetProtoType();
				componentsInChildren = AppGame.Instance._ObjectRoot.GetComponentsInChildren<Transform>();
				foreach (Transform transform2 in componentsInChildren)
				{
					if (transform2 != AppGame.Instance._ObjectRoot.transform)
					{
						UnityEngine.Object.Destroy(transform2.gameObject);
					}
				}
				if (type == EditorType.All || type == EditorType.NPC)
				{
					foreach (KeyValuePair<long, NpcPrototype_Editor> npc in m_NpcPrototypeList)
					{
						if (WorldManager.Instance.m_CurMapinfo.id != npc.Value.mapId)
						{
							continue;
						}
						string text = ((!NpcPrototypeBase.mTemplateList.ContainsKey(npc.Value.baseId)) ? ("Creature/" + ResoureNode.GetPathById(20000)) : ("Creature/" + ResoureNode.GetPathById(NpcPrototypeBase.mTemplateList[npc.Value.baseId].modelid)));
						if (AppGame.Instance.m_QuickLoadEditor == 1)
						{
							text = "Creature/3304_creature_heyou";
						}
						Path.GetFileNameWithoutExtension(text);
						if (AppGame.Instance.m_QuickLoadEditor == 2)
						{
							if (npc.Value.NpcSubType == 12)
							{
								LoadFinishedProcessor loadFinishedProcessor = new LoadFinishedProcessor();
								loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj7, LoadFinishedProcessor _params)
								{
									if (obj7 == null)
									{
										if (Debuger.EnableLog)
										{
											Debuger.LogError("id:" + npc.Value.id + "  没有模型:");
										}
										else
										{
											GameObject obj8 = UnityEngine.Object.Instantiate(obj7, AppGame.Instance._ObjectRoot.transform) as GameObject;
											obj8.transform.position = new Vector3(npc.Value.x, npc.Value.y, npc.Value.z);
											obj8.transform.rotation = Quaternion.Euler(new Vector3(0f, npc.Value.o, 0f));
											obj8.name = npc.Value.id.ToString();
											obj8.AddComponent<ShowEditObjID>();
										}
									}
								};
								ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/" + text, loadFinishedProcessor);
							}
							else
							{
								GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"), AppGame.Instance._ObjectRoot.transform);
								obj.transform.position = new Vector3(npc.Value.x, npc.Value.y, npc.Value.z);
								obj.transform.rotation = Quaternion.Euler(new Vector3(0f, npc.Value.o, 0f));
								obj.name = npc.Value.id.ToString();
								obj.AddComponent<ShowEditObjID>();
							}
							continue;
						}
						LoadFinishedProcessor loadFinishedProcessor2 = new LoadFinishedProcessor();
						loadFinishedProcessor2.callBack = delegate(UnityEngine.Object obj7, LoadFinishedProcessor _params)
						{
							if (obj7 == null)
							{
								if (Debuger.EnableLog)
								{
									Debuger.LogError("id:" + npc.Value.id + "  没有模型:");
								}
								else
								{
									GameObject obj8 = UnityEngine.Object.Instantiate(obj7, AppGame.Instance._ObjectRoot.transform) as GameObject;
									obj8.transform.position = new Vector3(npc.Value.x, npc.Value.y, npc.Value.z);
									obj8.transform.rotation = Quaternion.Euler(new Vector3(0f, npc.Value.o, 0f));
									obj8.name = npc.Value.id.ToString();
									obj8.AddComponent<ShowEditObjID>();
								}
							}
						};
						ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/" + text, loadFinishedProcessor2);
					}
				}
				if (type == EditorType.All || type == EditorType.Trigger)
				{
					foreach (KeyValuePair<long, Areatrigger> areatrigger in m_AreatriggerList)
					{
						Areatrigger value = areatrigger.Value;
						if (WorldManager.Instance.m_CurMapinfo.id == value.mapID)
						{
							GameObject gameObject;
							if (value.radiusy == 0f)
							{
								gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
								gameObject.GetComponent<Renderer>().material.color = Color.red;
								gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
								gameObject.transform.localScale = new Vector3(value.radiusx, value.radiusx, value.radiusx);
							}
							else
							{
								gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Cube"));
								gameObject.GetComponent<Renderer>().material.color = Color.red;
								gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
								gameObject.transform.localScale = new Vector3(value.radiusx, value.radiusy, value.radiusz);
							}
							gameObject.name = value.id.ToString();
							gameObject.transform.position = new Vector3(value.x, value.y, value.z);
							gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, value.o, 0f));
							gameObject.AddComponent<ShowEditObjID>();
						}
					}
				}
				if (type == EditorType.All || type == EditorType.Teleport)
				{
					foreach (KeyValuePair<long, teleport_spot> teleportspot in m_TeleportspotList)
					{
						teleport_spot value2 = teleportspot.Value;
						if (WorldManager.Instance.m_CurMapinfo.id == value2.mapId)
						{
							GameObject obj2 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
							obj2.GetComponent<Renderer>().material.color = Color.blue;
							obj2.transform.parent = AppGame.Instance._ObjectRoot.transform;
							obj2.name = value2.id.ToString();
							obj2.transform.position = new Vector3(value2.x, value2.y, value2.z);
							obj2.AddComponent<ShowEditObjID>();
						}
					}
				}
				if (type == EditorType.All || type == EditorType.Born)
				{
					foreach (KeyValuePair<long, born_points> bornPoints in m_BornPointsList)
					{
						born_points value3 = bornPoints.Value;
						if (WorldManager.Instance.m_CurMapinfo.id == value3.mapId)
						{
							GameObject obj3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
							obj3.GetComponent<Renderer>().material.color = Color.yellow;
							obj3.transform.parent = AppGame.Instance._ObjectRoot.transform;
							obj3.name = value3.id.ToString();
							obj3.transform.position = new Vector3(value3.x, value3.y, value3.z);
							obj3.transform.rotation = Quaternion.Euler(new Vector3(0f, value3.o, 0f));
							obj3.AddComponent<ShowEditObjID>();
						}
					}
				}
				if (type == EditorType.All || type == EditorType.SpawnPoint)
				{
					foreach (KeyValuePair<long, SpawnPointPrototype_Editor> spawnPointPrototype in m_SpawnPointPrototypeList)
					{
						SpawnPointPrototype_Editor value4 = spawnPointPrototype.Value;
						if (WorldManager.Instance.m_CurMapinfo.id == value4.mapId)
						{
							GameObject obj4 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
							obj4.GetComponent<Renderer>().material.color = Color.gray;
							obj4.transform.parent = AppGame.Instance._ObjectRoot.transform;
							obj4.name = value4.id.ToString();
							obj4.transform.position = new Vector3(value4.x, value4.y, value4.z);
							obj4.transform.rotation = Quaternion.Euler(new Vector3(0f, value4.o, 0f));
							obj4.AddComponent<ShowEditObjID>();
						}
					}
				}
				if (type == EditorType.All || type == EditorType.EntrustEventPoint)
				{
					foreach (KeyValuePair<long, EntrustEventPointPrototype> entrustEventPointPrototype in m_EntrustEventPointPrototypeList)
					{
						EntrustEventPointPrototype value5 = entrustEventPointPrototype.Value;
						if (WorldManager.Instance.m_CurMapinfo.id == value5.mapId)
						{
							GameObject obj5 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Prefab/editmodel/Sphere"));
							obj5.GetComponent<Renderer>().material.color = new Color(29f / 85f, 50f / 51f, 1f, 0.5f);
							obj5.transform.parent = AppGame.Instance._ObjectRoot.transform;
							obj5.name = "EntrustEventPoint_" + value5.id;
							obj5.transform.position = new Vector3(value5.x, value5.y, value5.z);
							obj5.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
							obj5.AddComponent<ShowEditObjID>();
						}
					}
				}
				if (type != EditorType.RandomNpcPoint)
				{
					return;
				}
				foreach (KeyValuePair<long, WayPoint> randomNpcPoint in m_RandomNpcPointList)
				{
					WayPoint value6 = randomNpcPoint.Value;
					GameObject obj6 = UnityEngine.Object.Instantiate(m_Sphere);
					obj6.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 0.5f);
					obj6.transform.parent = AppGame.Instance._ObjectRoot.transform;
					obj6.name = "WayPoint_" + value6.id;
					obj6.transform.position = value6.position;
					obj6.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
					obj6.AddComponent<ShowEditObjID>();
					for (int num = 0; num < 4; num++)
					{
						if (value6.joint[num] != 0L)
						{
							instance.AddArrowModel(value6.id, value6.joint[num]);
						}
					}
				}
				foreach (KeyValuePair<long, WayPoint> randomNpcPoint2 in m_RandomNpcPointList)
				{
					instance.SetWayPointColor(randomNpcPoint2.Key);
				}
			}

			public void EnterEditMode()
			{
				WorldManager.Instance.m_bEnterEditMode = true;
				UnityEngine.Object.Destroy(Camera.main.gameObject.GetComponent<CameraController>());
				WorldManager.Instance.DeleteAllGameObject();
				MainView.instance.gameObject.transform.Find("Root").Find("mapPart").gameObject.SetActive(value: false);
				MainView.instance.gameObject.transform.Find("Root").Find("questpart").gameObject.SetActive(value: false);
				MainView.instance.gameObject.transform.Find("Root").Find("RightTip").gameObject.SetActive(value: false);
				MainView.instance.gameObject.transform.Find("Root").Find("ObtainItemList").gameObject.SetActive(value: false);
				MainView.instance.gameObject.transform.Find("Root").Find("ShotcutUseItem").gameObject.SetActive(value: false);
				RefreshModel();
				RefreshNew(AppGame.Instance.editorType);
				Camera.main.gameObject.AddComponent<CameraFly>();
				GameObject.Find("UnitIcon2DView").SetActive(value: false);
				StartEditorMode.gameObject.SetActive(value: false);
				editorpanel.SetActive(value: true);
			}

			public void StartEdit(EditData script, bool showcreate2 = false, bool showmodify = false, bool deletearrow = false)
			{
				this.script = script;
				page1.SetActive(value: false);
				page2.SetActive(value: true);
				page2.transform.Find("create").GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
				page2.transform.Find("find").GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
				page2.transform.Find("delete").GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
				page2.transform.Find("save").GetComponent<Button>().onClick.RemoveAllListeners();
				page2.transform.Find("back").GetComponent<Button>().onClick.RemoveAllListeners();
				page2.transform.Find("create").GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.Create();
					}
				});
				Transform obj = page2.transform.Find("create2");
				obj.gameObject.SetActive(showcreate2);
				obj.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.Create2();
					}
				});
				Transform obj2 = page2.transform.Find("modify");
				obj2.gameObject.SetActive(showmodify);
				obj2.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.Modify();
					}
				});
				Transform obj3 = page2.transform.Find("deletearrow");
				obj3.gameObject.SetActive(deletearrow);
				obj3.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.SettingGroup();
					}
				});
				page2.transform.Find("find").GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.Find();
					}
				});
				page2.transform.Find("delete").GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool isOn)
				{
					script.closetoggle();
					if (isOn)
					{
						script.Delete();
					}
				});
				page2.transform.Find("save").GetComponent<Button>().onClick.AddListener(script.Save);
				page2.transform.Find("back").GetComponent<Button>().onClick.AddListener(script.Back);
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				isclickui = true;
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				isclickui = false;
			}

			public void OnPointerDown(PointerEventData eventData)
			{
			}

			public void OnPointerUp(PointerEventData eventData)
			{
			}

			private void OnApplicationQuit()
			{
			}
		}
