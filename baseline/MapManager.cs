using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class MapManager
{
	private static MapManager _instance;

	public int m_CurrentInsedeAreaGroupId = -1;

	public float m_CheckAreaTime = Time.time;

	private bool m_IsFirstCheck = true;

	private List<int> m_LastInsideGroups = new List<int>();

	private Dictionary<int, Transform> areaMeshs = new Dictionary<int, Transform>();

	private Coroutine m_ShowCoroutine;

	private Dictionary<Vector3, List<int>> m_PosInsideGroupMap = new Dictionary<Vector3, List<int>>();

	private Dictionary<int, List<Vector2>> m_SortedGroupPoints = new Dictionary<int, List<Vector2>>();

	private Dictionary<int, float> m_ShowEnterMapAreaTipTime = new Dictionary<int, float>();

	private Task m_Task;

	private bool m_NeedResumeMusic;

	public static MapManager Instance
	{
		get
		{
			lock (AppGame.Instance)
			{
				if (_instance == null)
				{
					_instance = new MapManager();
				}
			}
			return _instance;
		}
	}

	public void ClearData()
	{
		m_CurrentInsedeAreaGroupId = -1;
		m_IsFirstCheck = true;
		m_CheckAreaTime = Time.time;
		m_LastInsideGroups.Clear();
		m_PosInsideGroupMap.Clear();
		m_SortedGroupPoints.Clear();
		m_ShowEnterMapAreaTipTime.Clear();
		if (m_ShowCoroutine != null)
		{
			AppGame.Instance.StopCoroutine(m_ShowCoroutine);
			m_ShowCoroutine = null;
		}
		WorldManager.Instance.mbPlayFightMusic = false;
		WorldManager.Instance.mbPlayMusicByJuQing = false;
		WorldManager.Instance.mbPlaySpecialMusic = false;
	}

	public void ManagerUpdate()
	{
		if (PlayerController.Instance == null || PlayerController.Instance.m_Entity == null || Time.time - m_CheckAreaTime < 1f)
		{
			return;
		}
		m_CheckAreaTime = Time.time;
		if (m_IsFirstCheck)
		{
			m_CurrentInsedeAreaGroupId = GetCurrentInsideAreaGroupId(out var currentLevel);
			m_IsFirstCheck = false;
			WorldManager.Instance.mbPlaySpecialMusic = false;
			if (MapAreaPrototype.mTemplateListByGroupId.ContainsKey(m_CurrentInsedeAreaGroupId))
			{
				MapAreaPrototype mapAreaPrototype = MapAreaPrototype.mTemplateListByGroupId[m_CurrentInsedeAreaGroupId].Where((MapAreaPrototype e) => e.level == currentLevel).FirstOrDefault();
				if (mapAreaPrototype == null)
				{
					mapAreaPrototype = MapAreaPrototype.mTemplateListByGroupId[m_CurrentInsedeAreaGroupId].FirstOrDefault();
				}
				PlayMapAreaMusic(mapAreaPrototype);
			}
			else
			{
				PlaySpecialMapAreaMusic();
			}
		}
		else
		{
			int currentInsedeAreaGroupId = m_CurrentInsedeAreaGroupId;
			m_CurrentInsedeAreaGroupId = GetCurrentInsideAreaGroupId(out var _);
			if (m_CurrentInsedeAreaGroupId != currentInsedeAreaGroupId)
			{
				OnPlayerEnterNewArea(m_CurrentInsedeAreaGroupId, currentInsedeAreaGroupId);
			}
			else
			{
				PlaySpecialMapAreaMusic();
			}
		}
	}

	private void PlaySpecialMapAreaMusic()
	{
		if (!WorldManager.Instance.mbPlayFightMusic && !WorldManager.Instance.mbPlayMusicByJuQing && !WorldManager.Instance.mbPlaySpecialMusic && Tools.IsStrAvailable(GameSaving.Instance.specialMapMusic))
		{
			AudioController.PlayMusic(GameSaving.Instance.specialMapMusic);
		}
	}

	public void PlayMapAreaMusic(MapAreaPrototype newPrototype)
	{
		if (!WorldManager.Instance.mbPlayFightMusic && !WorldManager.Instance.mbPlayMusicByJuQing && !WorldManager.Instance.mbPlaySpecialMusic && newPrototype != null && Tools.IsStrAvailable(newPrototype.areaMusic))
		{
			if (FormManager.Instance.Find("PrologueView") != null)
			{
				AudioController.StopMusic();
			}
			else if ((!(InstantiateViewNewNew.Instance != null) || !InstantiateViewNewNew.Instance.gameObject.activeInHierarchy) && (!(InstantiateViewNewNew_mobile.Instance != null) || !InstantiateViewNewNew_mobile.Instance.gameObject.activeInHierarchy))
			{
				AudioController.PlayMusic(newPrototype.areaMusic);
			}
		}
	}

	private int GetCurrentInsideAreaGroupId(out int O_currentLevel)
	{
		Vector3 playerPos = PlayerController.Instance.Position;
		Vector3 key = new Vector3((int)playerPos.x, 0f, (int)playerPos.z);
		Vector2 p = new Vector2(playerPos.x, playerPos.z);
		int num = -1;
		int num2 = -1;
		List<int> value = null;
		lock (m_PosInsideGroupMap)
		{
			m_PosInsideGroupMap.TryGetValue(key, out value);
		}
		if (value == null)
		{
			value = new List<int>();
			foreach (KeyValuePair<int, List<MapAreaPrototype>> item in MapAreaPrototype.mTemplateListByGroupId.Where((KeyValuePair<int, List<MapAreaPrototype>> e) => e.Value.Count > 0 && e.Value.First().notShow == 0).ToList())
			{
				int key2 = item.Key;
				List<MapAreaPrototype> value2 = item.Value;
				List<Vector3> list = new List<Vector3>();
				foreach (MapAreaPrototype item2 in value2)
				{
					list.Add(item2.pointPos);
				}
				List<Vector2> value3 = null;
				if (!m_SortedGroupPoints.TryGetValue(key2, out value3))
				{
					value3 = (from e in Tools.SortPolyPoints(list.Select((Vector3 e) => new Vector3(e.x, e.z, 0f)).ToList())
						select new Vector2(e.x, e.y)).ToList();
					m_SortedGroupPoints[key2] = value3;
				}
				if (Tools.IsPointInPolygon(p, value3))
				{
					value.Add(key2);
				}
			}
			lock (m_PosInsideGroupMap)
			{
				m_PosInsideGroupMap[key] = value;
			}
			if (m_Task == null || m_Task.IsCompleted)
			{
				m_Task = Task.Run(delegate
				{
					Vector3 vector = playerPos;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					List<KeyValuePair<int, List<MapAreaPrototype>>> list2 = MapAreaPrototype.mTemplateListByGroupId.Where((KeyValuePair<int, List<MapAreaPrototype>> e) => e.Value.Count > 0 && e.Value.First().notShow == 0).ToList();
					for (int num3 = -25; num3 < 25; num3++)
					{
						for (int num4 = -25; num4 < 25; num4++)
						{
							Vector3 key3 = new Vector3((int)vector.x + num3, 0f, (int)vector.z + num4);
							Vector2 p2 = new Vector2(key3.x, key3.z);
							List<int> list3 = new List<int>();
							foreach (KeyValuePair<int, List<MapAreaPrototype>> item3 in list2)
							{
								int key4 = item3.Key;
								List<MapAreaPrototype> value4 = item3.Value;
								List<Vector3> list4 = new List<Vector3>();
								foreach (MapAreaPrototype item4 in value4)
								{
									list4.Add(item4.pointPos);
								}
								List<Vector2> value5 = null;
								if (!m_SortedGroupPoints.TryGetValue(key4, out value5))
								{
									value5 = (from e in Tools.SortPolyPoints(list4.Select((Vector3 e) => new Vector3(e.x, e.z, 0f)).ToList())
										select new Vector2(e.x, e.y)).ToList();
									m_SortedGroupPoints[key4] = value5;
								}
								if (Tools.IsPointInPolygon(p2, value5))
								{
									list3.Add(key4);
								}
							}
							lock (m_PosInsideGroupMap)
							{
								m_PosInsideGroupMap[key3] = list3;
							}
						}
					}
					stopwatch.Stop();
					if (Debuger.EnableLog)
					{
						Debuger.LogWarningFormat("MapManager Task Finished {0}ms count {1}", stopwatch.ElapsedMilliseconds, m_PosInsideGroupMap.Count);
					}
				});
			}
		}
		num = ((!value.Contains(m_CurrentInsedeAreaGroupId)) ? (-1) : m_CurrentInsedeAreaGroupId);
		foreach (int item5 in value)
		{
			MapAreaPrototype mapAreaPrototype = MapAreaPrototype.mTemplateListByGroupId[item5].FirstOrDefault();
			if ((!m_LastInsideGroups.Contains(item5) || m_CurrentInsedeAreaGroupId == -1) && mapAreaPrototype.level >= num2)
			{
				num2 = mapAreaPrototype.level;
				num = item5;
			}
		}
		m_LastInsideGroups.Clear();
		m_LastInsideGroups.AddRange(value);
		lock (m_PosInsideGroupMap)
		{
			if (m_PosInsideGroupMap.Count > 50000)
			{
				m_PosInsideGroupMap.Clear();
			}
		}
		O_currentLevel = num2;
		return num;
	}

	public void OnRefreshCurMusic()
	{
		_ = m_CurrentInsedeAreaGroupId;
		m_CurrentInsedeAreaGroupId = GetCurrentInsideAreaGroupId(out var _);
		OnPlayerEnterNewArea(m_CurrentInsedeAreaGroupId, -1);
	}

	private void OnPlayerEnterNewArea(int newAreaGroupId, int oldAreaGroupId)
	{
		if (newAreaGroupId == oldAreaGroupId)
		{
			return;
		}
		bool flag = MapAreaPrototype.mTemplateListByGroupId.ContainsKey(newAreaGroupId);
		bool flag2 = MapAreaPrototype.mTemplateListByGroupId.ContainsKey(oldAreaGroupId);
		if (flag && flag2)
		{
			MapAreaPrototype mapAreaPrototype = MapAreaPrototype.mTemplateListByGroupId[newAreaGroupId].FirstOrDefault();
			MapAreaPrototype mapAreaPrototype2 = MapAreaPrototype.mTemplateListByGroupId[oldAreaGroupId].FirstOrDefault();
			if (mapAreaPrototype == null || mapAreaPrototype2 == null)
			{
				return;
			}
			int level = mapAreaPrototype.level;
			int level2 = mapAreaPrototype.level;
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("你离开了：{0}", GetAreaName(mapAreaPrototype2));
			}
			if (level >= level2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("你进入了：{0}", GetAreaName(mapAreaPrototype));
				}
				ShowEnterMapAreaTip(newAreaGroupId);
				PlayMapAreaMusic(mapAreaPrototype);
			}
		}
		else if (flag && !flag2)
		{
			MapAreaPrototype mapAreaPrototype3 = MapAreaPrototype.mTemplateListByGroupId[newAreaGroupId].FirstOrDefault();
			MPEventArgs e = new MPEventArgs(MPETypes.ENTER_MAP_AREA);
			e.Params.Add(mapAreaPrototype3);
			MPEventManager.Instance.AddNewEvent(e);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("你进入了：{0}", GetAreaName(mapAreaPrototype3));
			}
			Singleton<XuanShangManager>.Instance.NotifyEvent(e);
			ShowEnterMapAreaTip(newAreaGroupId);
			PlayMapAreaMusic(mapAreaPrototype3);
		}
		else if (!flag && flag2)
		{
			MapAreaPrototype mapAreaPrototype4 = MapAreaPrototype.mTemplateListByGroupId[oldAreaGroupId].FirstOrDefault();
			MPEventArgs e2 = new MPEventArgs(MPETypes.LEAVE_MAP_AREA);
			e2.Params.Add(mapAreaPrototype4);
			MPEventManager.Instance.AddNewEvent(e2);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("你离开了：{0}", GetAreaName(mapAreaPrototype4));
			}
		}
	}

	private void ShowEnterMapAreaTip(int newAreaGroupId)
	{
		if (!m_ShowEnterMapAreaTipTime.ContainsKey(newAreaGroupId) || !(Time.realtimeSinceStartup - m_ShowEnterMapAreaTipTime[newAreaGroupId] <= 1800f))
		{
			if (m_ShowCoroutine != null)
			{
				AppGame.Instance.StopCoroutine(m_ShowCoroutine);
				m_ShowCoroutine = null;
			}
			m_ShowCoroutine = AppGame.Instance.StartCoroutine(DelayShowEnterMapAreaTip(newAreaGroupId));
		}
	}

	private IEnumerator DelayShowEnterMapAreaTip(int newAreaGroupId)
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			if (MySceneManager.Instance.IsLoading() || Tools.HasOtherViewOpen())
			{
				flag = true;
			}
			UILayerStack.FormDecs[] allForm = HintUILayer.Instance.GetAllForm();
			for (int i = 0; i < allForm.Length; i++)
			{
				UILayerStack.FormDecs formDecs = allForm[i];
				if (formDecs.form != null && (formDecs.form.name.Equals("LoadingView") || formDecs.form.GetFormType() == FormType.YingDaoView))
				{
					flag = true;
					break;
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(0.5f);
		HintUILayer.Instance.FindOrElsePushFormAsync(FormType.Form_Type_MapAreaTipView, "MapAreaTipView", delegate(Form f)
		{
			MapAreaTipView mapAreaTipView = f as MapAreaTipView;
			if (mapAreaTipView != null && !mapAreaTipView.IsPlaying())
			{
				MapAreaPrototype areaPrototype = MapAreaPrototype.mTemplateListByGroupId[newAreaGroupId].FirstOrDefault();
				mapAreaTipView.Open();
				mapAreaTipView.Show(GetAreaName(areaPrototype), GetAreaDes(areaPrototype));
				m_ShowEnterMapAreaTipTime[newAreaGroupId] = Time.realtimeSinceStartup;
			}
		});
	}

	private string GetAreaName(MapAreaPrototype areaPrototype)
	{
		string str = Stringlang.GetStr(areaPrototype.name);
		int nameStringlangId = areaPrototype.nameStringlangId;
		if (string.IsNullOrEmpty(str))
		{
			str = Stringlang.GetStr(nameStringlangId);
		}
		return str;
	}

	private string GetAreaDes(MapAreaPrototype areaPrototype)
	{
		string str = Stringlang.GetStr(areaPrototype.des);
		int desStringlangId = areaPrototype.desStringlangId;
		if (string.IsNullOrEmpty(str))
		{
			str = Stringlang.GetStr(desStringlangId);
		}
		return str;
	}

	public void OpenOrCloseMap()
	{
		Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_MAP_VIEW_NEW);
		if (form == null)
		{
			MainUILayer.Instance.PushForm("MapView");
		}
		else
		{
			(form as MapViewNew).OnClickClose();
		}
	}

	public void OpenOrCloseMap(Vector3 worldPos)
	{
		Form form = FormManager.Instance.Find("MapView");
		if (form == null)
		{
			form = MainUILayer.Instance.PushForm("MapView");
			(form as MapViewNew).SetShowWorldPos(worldPos);
		}
		else
		{
			(form as MapViewNew).OnClickClose();
		}
	}

	public void SetMapShowPos(Vector3 worldPos)
	{
		Form form = FormManager.Instance.Find("MapView");
		if (form != null)
		{
			(form as MapViewNew).SetShowWorldPos(worldPos);
		}
	}

	public void OpenMapViewAndSetMapShowPos(Vector3 worldPos)
	{
		MapViewNew mapViewNew = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_VIEW_NEW, "MapView") as MapViewNew;
		if (mapViewNew != null)
		{
			mapViewNew.SetShowWorldPos(worldPos);
		}
	}

	public void OpenMapViewAndSetMapShowPosByTeleport(Vector3 worldPos, long guid)
	{
		MapViewNew mapViewNew = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_VIEW_NEW, "MapView") as MapViewNew;
		if (mapViewNew != null)
		{
			mapViewNew.OnSetTelePort(guid);
			mapViewNew.SetShowWorldPos(worldPos, smooth: true, setTargetZoomScale: false);
		}
	}

	public bool CheckPlayerIsInAreaGroup(int mapAreaGroupId)
	{
		Vector3 position = PlayerController.Instance.Position;
		return CheckPointIsInAreaGroup(position, mapAreaGroupId);
	}

	public bool CheckPointIsInAreaGroup(Vector3 pos, int mapAreaGroupId)
	{
		if (GetPosAreaGroupIds(pos).Contains(mapAreaGroupId))
		{
			return true;
		}
		return false;
	}

	public string GetPosAreaName(Vector3 pos)
	{
		return Stringlang.GetStr(GetPosAreaNameId(pos));
	}

	public long GetPosAreaNameId(Vector3 pos)
	{
		List<int> posAreaGroupIds = GetPosAreaGroupIds(pos);
		if (posAreaGroupIds.Count > 0)
		{
			return MapAreaPrototype.mTemplateListByGroupId[posAreaGroupIds.First()].First().name;
		}
		return 0L;
	}

	public List<int> GetPosAreaGroupIds(Vector3 pos)
	{
		Vector3 vector = pos;
		Vector3 key = new Vector3((int)vector.x, 0f, (int)vector.z);
		Vector2 p = new Vector2(vector.x, vector.z);
		List<int> value = null;
		lock (m_PosInsideGroupMap)
		{
			if (m_PosInsideGroupMap.TryGetValue(key, out value))
			{
				return value;
			}
		}
		value = new List<int>();
		foreach (KeyValuePair<int, List<MapAreaPrototype>> item in MapAreaPrototype.mTemplateListByGroupId)
		{
			int key2 = item.Key;
			List<Vector2> value2 = null;
			if (!m_SortedGroupPoints.TryGetValue(key2, out value2))
			{
				List<MapAreaPrototype> value3 = item.Value;
				List<Vector3> list = new List<Vector3>();
				foreach (MapAreaPrototype item2 in value3)
				{
					list.Add(item2.pointPos);
				}
				value2 = (from e in Tools.SortPolyPoints(list.Select((Vector3 e) => new Vector3(e.x, e.z, 0f)).ToList())
					select new Vector2(e.x, e.y)).ToList();
				m_SortedGroupPoints[key2] = value2;
			}
			if (Tools.IsPointInPolygon(p, value2))
			{
				value.Add(key2);
			}
		}
		lock (m_PosInsideGroupMap)
		{
			m_PosInsideGroupMap[key] = value;
			return value;
		}
	}
}
