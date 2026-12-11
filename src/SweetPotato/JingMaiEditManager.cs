using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace SweetPotato;

public class JingMaiEditManager
{
	[MemoryInclude(false)]
	private NpcEntity m_UnitEntity;

	private Tile tileCenter;

	public List<Tile> pathSphereTile = new List<Tile>();

	private List<Tile> curEditZhouTianPathList = new List<Tile>();

	private List<Tile> curEditZhouTianAllPathList = new List<Tile>();

	[MemoryInclude(false)]
	private GameObject curEditPipeFlow;

	[MemoryInclude(false)]
	public Dictionary<int, GameObject> m_DirZhouTianGb = new Dictionary<int, GameObject>();

	private Dictionary<int, JingMaiEditInfo> m_DirPlaneJingMaiEditInfo = new Dictionary<int, JingMaiEditInfo>();

	public Tile clickTile;

	private int tempZhenLiCost;

	private int circleIdMax = 100;

	private int curSelectedActiveZhouTianId;

	private int curSelectedActiveCircleId;

	public bool mbEdit;

	public JingMaiEditManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
		m_DirPlaneJingMaiEditInfo.Clear();
		CheckDefaultPlane();
		clickTile = null;
	}

	private void CheckDefaultPlane()
	{
		if (m_DirPlaneJingMaiEditInfo.Count == 0)
		{
			JingMaiEditInfo jingMaiEditInfo = new JingMaiEditInfo();
			jingMaiEditInfo.planId = 0;
			m_DirPlaneJingMaiEditInfo.Add(0, jingMaiEditInfo);
		}
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("editInfos");
		jsonWriterWrap.WriteObjectStart();
		foreach (KeyValuePair<int, JingMaiEditInfo> item in m_DirPlaneJingMaiEditInfo)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(item.Value.planId.ToString());
			jsonWriterWrap2.WriteObjectStart();
			item.Value.Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
		data.WriteProperty("circleIdMax", circleIdMax);
	}

	public void Load(JsonData data)
	{
		m_DirPlaneJingMaiEditInfo.Clear();
		if (data.ContainsKey("editInfos"))
		{
			foreach (string key in data["editInfos"].Keys)
			{
				JingMaiEditInfo jingMaiEditInfo = new JingMaiEditInfo();
				jingMaiEditInfo.planId = int.Parse(key);
				jingMaiEditInfo.Load(data["editInfos"][key]);
				m_DirPlaneJingMaiEditInfo.TryAdd(jingMaiEditInfo.planId, jingMaiEditInfo);
			}
		}
		if (data.ContainsKey("circleIdMax"))
		{
			circleIdMax = int.Parse(data["circleIdMax"].ToString());
		}
	}

	public void InitLoad()
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.TryGetValue(curEditPlanId, out var value) && value.mbHasData)
		{
			List<long> oldEffect = new List<long>();
			List<long> list = new List<long>();
			list.AddRange(value.m_SpellEffectList);
			CastZhouTianEffect(oldEffect, list);
			m_UnitEntity.m_AttriManager.SetDirty();
		}
	}

	public void OnCloseView()
	{
		ClearUnSuccessData();
		if (LearnViewNew.Instance.normalGridMap != null)
		{
			LearnViewNew.Instance.normalGridMap.ResetAllTile();
		}
		foreach (KeyValuePair<int, GameObject> item in m_DirZhouTianGb)
		{
			Object.DestroyImmediate(item.Value);
		}
		m_DirZhouTianGb.Clear();
		m_UnitEntity.m_JingMaiEditManager.mbEdit = false;
	}

	public List<WordEntryItem> GetEditWordEntryList(int planId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (!m_DirPlaneJingMaiEditInfo.ContainsKey(planId))
		{
			return list;
		}
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (KeyValuePair<int, List<WordEntryItem>> item in m_DirPlaneJingMaiEditInfo[planId].m_WordEntryListDir)
		{
			if (!m_DirPlaneJingMaiEditInfo[planId].m_ActiveZhouTianList.Contains(item.Key))
			{
				continue;
			}
			foreach (WordEntryItem item2 in item.Value)
			{
				if (!dictionary.ContainsKey(item2.id))
				{
					dictionary.Add(item2.id, item2.wvalue);
				}
				else
				{
					dictionary[item2.id] += item2.wvalue;
				}
			}
		}
		foreach (KeyValuePair<long, int> item3 in dictionary)
		{
			WordEntryItem wordEntryItem = new WordEntryItem();
			wordEntryItem.id = item3.Key;
			wordEntryItem.wvalue = item3.Value;
			list.Add(wordEntryItem);
		}
		return list;
	}

	public List<WordEntryItem> GetEquipedWordEntryList()
	{
		int curEquipedPlanId = m_UnitEntity.m_GuanTongManager.curEquipedPlanId;
		return GetEditWordEntryList(curEquipedPlanId);
	}

	public List<int> GetEquipedActiveZhouTianList()
	{
		int curEquipedPlanId = m_UnitEntity.m_GuanTongManager.curEquipedPlanId;
		if (!m_DirPlaneJingMaiEditInfo.ContainsKey(curEquipedPlanId))
		{
			return new List<int>();
		}
		return m_DirPlaneJingMaiEditInfo[curEquipedPlanId].m_ActiveZhouTianList;
	}

	public List<WordEntryItem> GetWordEntry(int planId, int zhoutianId = -1)
	{
		bool flag = false;
		if (!m_DirPlaneJingMaiEditInfo.ContainsKey(planId))
		{
			m_DirPlaneJingMaiEditInfo.Add(planId, new JingMaiEditInfo());
			flag = true;
		}
		if (!m_DirPlaneJingMaiEditInfo[planId].m_WordEntryListDir.ContainsKey(zhoutianId))
		{
			m_DirPlaneJingMaiEditInfo[planId].m_WordEntryListDir.Add(zhoutianId, new List<WordEntryItem>());
			flag = true;
		}
		if (flag)
		{
			m_DirPlaneJingMaiEditInfo[planId].m_WordEntryListDir[zhoutianId] = CreateOrWashWordEntry(zhoutianId);
		}
		return m_DirPlaneJingMaiEditInfo[planId].m_WordEntryListDir[zhoutianId];
	}

	private List<WordEntryItem> CreateOrWashWordEntry(int zhoutianId)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		JingMai_node_zhoutian infoById = JingMai_node_zhoutian.GetInfoById(zhoutianId);
		if (infoById != null)
		{
			List<WordEntryItem> list2 = WordEntryLooter.Instance.LootEntryByGroup(m_UnitEntity, infoById.wordentrygroup, 1, WordEntryLooter.CreateHighWordEntryType.None, -1L);
			if (list2.Count >= 1)
			{
				if (list2.Count > 1 && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("经脉zhoutianId:{0}画线的词条配置，数量多余1个", zhoutianId);
				}
				list.Add(list2[0]);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("经脉zhoutianId:{0}画线的词条配置，数量是0个", zhoutianId);
			}
		}
		return list;
	}

	public bool IsZhouTianContainTile(Tile tile)
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		foreach (KeyValuePair<int, List<Vector2Int>> item in m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath)
		{
			if (item.Value.Contains(tile.tileSerialNum))
			{
				curSelectedActiveZhouTianId = item.Key;
				return true;
			}
		}
		return false;
	}

	public List<Vector2Int> GetZhouTianContainClickTile()
	{
		List<Vector2Int> result = new List<Vector2Int>();
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.ContainsKey(curEditPlanId) && m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath.ContainsKey(curSelectedActiveZhouTianId))
		{
			result = m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath[curSelectedActiveZhouTianId];
		}
		return result;
	}

	public bool UpGradeNode(int zhoutianId, int circleId)
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ActiveZhouTianList.Contains(zhoutianId))
		{
			return false;
		}
		if (m_DirZhouTianGb.ContainsKey(zhoutianId))
		{
			return false;
		}
		if (curEditPipeFlow == null)
		{
			return false;
		}
		DebugManager.ExDebugLog("willActivezhoutianId " + zhoutianId);
		m_DirPlaneJingMaiEditInfo[curEditPlanId].mbHasData = true;
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ActiveZhouTianList.Add(zhoutianId);
		m_DirZhouTianGb.Add(zhoutianId, curEditPipeFlow);
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath.Add(zhoutianId, new List<Vector2Int>());
		foreach (Tile curEditZhouTianAllPath in curEditZhouTianAllPathList)
		{
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath[zhoutianId].Add(new Vector2Int(curEditZhouTianAllPath.tileSerialNum.x, curEditZhouTianAllPath.tileSerialNum.y));
		}
		tempZhenLiCost = 0;
		pathSphereTile.Clear();
		curEditZhouTianPathList.Clear();
		curEditZhouTianAllPathList.Clear();
		curSelectedActiveZhouTianId = zhoutianId;
		curSelectedActiveCircleId = circleId;
		if (zhoutianId != circleId)
		{
			GetWordEntry(curEditPlanId, zhoutianId);
			m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
		}
		JingMaiEditView.Instance.HideCurZhouTianCirclePanel();
		return true;
	}

	public void CreateNormalGridMap()
	{
		RawImage rawImage = (AppGame.Instance.UseNewJingMaiSystem ? JingMaiGraphViewNew.Instance.GetZhouTianRawImg() : JingMaiEditView.Instance.GetZhouTianRawImage());
		if ((rawImage == null || rawImage.texture == null) && Debuger.EnableLog)
		{
			Debuger.LogError("texture is null");
		}
		if (LearnViewNew.Instance.RTT_0 == null)
		{
			GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Grid/Grid_Hex/RTT_0.prefab");
			LearnViewNew.Instance.RTT_0 = Object.Instantiate(prefabMix, AppGame.Instance._RTTObjectRoot.transform);
			GameObject gameObject = Tools.FindChild(LearnViewNew.Instance.RTT_0.transform, "Grid").gameObject;
			LearnViewNew.Instance.grid = gameObject.GetComponent<Grid>();
			if (LearnViewNew.Instance.grid == null)
			{
				return;
			}
			LearnViewNew.Instance.tilemapRange = Tools.FindChild(gameObject.transform, "Range_999").GetComponent<Tilemap>();
			if (AppGame.Instance.UseNewJingMaiSystem)
			{
				LearnViewNew.Instance.tilemapRange = Tools.FindChild(gameObject.transform, "Range_New").GetComponent<Tilemap>();
			}
			LearnViewNew.Instance.grid.gameObject.SetActive(value: true);
			LearnViewNew.Instance.normalGridMap = Tools.ExtAddComp<NormalGridMap>(LearnViewNew.Instance.tilemapRange.gameObject);
			LearnViewNew.Instance.normalGridMap.npcEntity = m_UnitEntity;
			RTTManager.Instance.DrawGridMap(LearnViewNew.Instance, m_UnitEntity, rawImage);
			GridMapRTTCamera gridMapRTTCamera = Object.FindObjectOfType<GridMapRTTCamera>();
			gridMapRTTCamera.pivot = LearnViewNew.Instance.grid.transform;
			LearnViewNew.Instance.rttCamera = gridMapRTTCamera.GetComponent<Camera>();
		}
		else
		{
			LearnViewNew.Instance.rttCamera.aspect = rawImage.texture.width / rawImage.texture.height;
			LearnViewNew.Instance.rttCamera.targetTexture = (RenderTexture)rawImage.texture;
		}
		if (LearnViewNew.Instance.tilemapRange != null)
		{
			LearnViewNew.Instance.normalGridMap.npcEntity = m_UnitEntity;
			Init(mbFirstCreate: false);
		}
	}

	public void Init(bool mbFirstCreate)
	{
		CheckDefaultPlane();
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			return;
		}
		tileCenter = LearnViewNew.Instance.normalGridMap.GetTileBySerialNum(new Vector2Int(0, 0));
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		foreach (KeyValuePair<int, List<Vector2Int>> item in m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath)
		{
			if (m_DirZhouTianGb.ContainsKey(item.Key))
			{
				continue;
			}
			List<Tile> list = new List<Tile>();
			foreach (Vector2Int item2 in item.Value)
			{
				Tile tileBySerialNum = LearnViewNew.Instance.normalGridMap.GetTileBySerialNum(item2);
				if (tileBySerialNum != null)
				{
					list.Add(tileBySerialNum);
				}
			}
			GameObject value = DrawPipeFlow(list);
			m_DirZhouTianGb.Add(item.Key, value);
			LearnViewNew.Instance.normalGridMap.SetWalkable(curEditZhouTianPathList, mbWalkable: false);
		}
		if (!mbFirstCreate && LearnViewNew.Instance.normalGridMap != null)
		{
			LearnViewNew.Instance.normalGridMap.RefreshAllTileIcon();
		}
	}

	public bool HasData()
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.ContainsKey(curEditPlanId))
		{
			return m_DirPlaneJingMaiEditInfo[curEditPlanId].mbHasData;
		}
		return false;
	}

	public void ResetAllActiveZhouTian()
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.ContainsKey(curEditPlanId))
		{
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ZhouTianNodeList.Clear();
			List<long> list = new List<long>();
			List<long> newEffect = new List<long>();
			list.AddRange(m_DirPlaneJingMaiEditInfo[curEditPlanId].m_SpellEffectList);
			CastZhouTianEffect(list, newEffect);
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_SpellEffectList.Clear();
		}
		ClearUnSuccessData();
		foreach (KeyValuePair<int, GameObject> item in m_DirZhouTianGb)
		{
			Object.DestroyImmediate(item.Value);
		}
		m_DirZhouTianGb.Clear();
		CheckDefaultPlane();
		if (m_DirPlaneJingMaiEditInfo.Count != 0)
		{
			foreach (KeyValuePair<int, List<Vector2Int>> item2 in m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath)
			{
				ClearActiveZhouTianZhenLiValue(curEditPlanId, item2.Key);
			}
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ActiveZhouTianList.Clear();
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath.Clear();
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_WordEntryListDir.Clear();
			m_DirPlaneJingMaiEditInfo[curEditPlanId].mbHasData = false;
		}
		if (LearnViewNew.Instance.normalGridMap != null)
		{
			LearnViewNew.Instance.normalGridMap.ResetAllTile();
		}
		m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
		m_UnitEntity.m_AttriManager.SetDirty();
		if (JingMaiEditView.Instance != null)
		{
			JingMaiEditView.Instance.HideCurZhouTianCirclePanel();
			JingMaiEditView.Instance.Refresh();
		}
		clickTile = null;
	}

	public void ClearUnSuccessData()
	{
		m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(tempZhenLiCost);
		tempZhenLiCost = 0;
		if (LearnViewNew.Instance.normalGridMap != null)
		{
			pathSphereTile.Clear();
			LearnViewNew.Instance.normalGridMap.SetWalkable(curEditZhouTianPathList, mbWalkable: true);
			curEditZhouTianPathList.Clear();
			curEditZhouTianAllPathList.Clear();
			Object.DestroyImmediate(curEditPipeFlow);
		}
		curSelectedActiveZhouTianId = 0;
		if (JingMaiEditView.Instance != null)
		{
			JingMaiEditView.Instance.ShowResetCurActiveZhouTianBtn(mbShow: false);
			JingMaiEditView.Instance.HideCurZhouTianCirclePanel();
			JingMaiEditView.Instance.Refresh();
		}
		clickTile = null;
	}

	public void ResetActiveZhouTian()
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (pathSphereTile.Count == 1)
		{
			pathSphereTile.Clear();
			JingMaiEditView.Instance.HideCurZhouTianCirclePanel();
		}
		else if (curSelectedActiveZhouTianId == 0)
		{
			ClearUnSuccessData();
		}
		else
		{
			int num = curSelectedActiveZhouTianId;
			m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ActiveZhouTianList.Remove(num);
			ClearActiveZhouTianZhenLiValue(curEditPlanId, num);
			ClearActiveZhouTianTilePath(num);
			ClearActiveZhouTianGb(num);
			if (m_DirPlaneJingMaiEditInfo[curEditPlanId].m_WordEntryListDir.ContainsKey(num))
			{
				m_DirPlaneJingMaiEditInfo[curEditPlanId].m_WordEntryListDir.Remove(num);
			}
			curSelectedActiveZhouTianId = 0;
			m_DirPlaneJingMaiEditInfo[curEditPlanId].mbHasData = false;
			m_UnitEntity.m_WordEntryManager.ReCalWordEntry();
			JingMaiEditView.Instance.HideCurZhouTianCirclePanel();
			JingMaiEditView.Instance.Refresh();
		}
		clickTile = null;
	}

	private void ClearActiveZhouTianTilePath(int zhoutianId)
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (!m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath.ContainsKey(zhoutianId))
		{
			return;
		}
		foreach (Vector2Int item in m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath[zhoutianId])
		{
			Tile tileBySerialNum = LearnViewNew.Instance.normalGridMap.GetTileBySerialNum(item);
			if (tileBySerialNum != null)
			{
				tileBySerialNum.walkable = tileBySerialNum.nodeGroupId == 0;
			}
		}
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_DirActiveZhouTianTilePath.Remove(zhoutianId);
		clickTile = null;
	}

	private void ClearActiveZhouTianGb(int zhoutianId)
	{
		if (m_DirZhouTianGb.ContainsKey(zhoutianId))
		{
			Object.DestroyImmediate(m_DirZhouTianGb[zhoutianId]);
			m_DirZhouTianGb.Remove(zhoutianId);
			clickTile = null;
		}
	}

	private void ClearActiveZhouTianZhenLiValue(int planId, int zhoutianId)
	{
		int num = 0;
		List<Vector2Int> list = m_DirPlaneJingMaiEditInfo[planId].m_DirActiveZhouTianTilePath[zhoutianId];
		for (int i = 0; i < list.Count - 1; i++)
		{
			if (LearnViewNew.Instance.normalGridMap == null)
			{
				continue;
			}
			Tile tileBySerialNum = LearnViewNew.Instance.normalGridMap.GetTileBySerialNum(list[i]);
			if (tileBySerialNum != null)
			{
				JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(tileBySerialNum.nodeGroupId);
				if (infoByGroup != null)
				{
					num += infoByGroup.costzhenli;
				}
			}
		}
		m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(num);
	}

	public void GetPendingSuccessZhouTianId(ref int perferctPendingId, ref int pendingId)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < pathSphereTile.Count; i++)
		{
			list.Add(pathSphereTile[i].nodeGroupId);
		}
		int num = 0;
		foreach (KeyValuePair<int, JingMai_node_zhoutian> mTemplate in JingMai_node_zhoutian.mTemplateList)
		{
			List<int> nodeGroupList = mTemplate.Value.nodeGroupList;
			if (list.Intersect(nodeGroupList).Count() == nodeGroupList.Count)
			{
				if (nodeGroupList.Count == list.Count)
				{
					pendingId = mTemplate.Key;
					perferctPendingId = mTemplate.Key;
					break;
				}
				if (nodeGroupList.Count > num)
				{
					pendingId = mTemplate.Key;
					num = nodeGroupList.Count;
				}
			}
		}
	}

	public void OnClickTile(Vector3 delta)
	{
		if (!(JingMaiEditView.Instance == null) && JingMaiEditView.Instance.CanClickTile(delta))
		{
			AppGame.Instance.StartCoroutine(OnClickTileRoutine(delta));
		}
	}

	public IEnumerator OnClickTileRoutine(Vector3 delta)
	{
		Time.timeScale = 1f;
		yield return null;
		clickTile = LearnViewNew.Instance.normalGridMap.GetTileByScreenPos(delta);
		if (clickTile == null)
		{
			yield break;
		}
		JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(clickTile.nodeGroupId);
		if (infoByGroup == null)
		{
			yield break;
		}
		Quaternion targetRot = Quaternion.Euler(new Vector3(90f, 0f, 0f));
		EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_ui_dianji", LearnViewNew.Instance.grid.gameObject, follow: false, clickTile.tilePos, targetRot, Vector3.one, LayerManager.layerCharactor, 0.5f);
		Time.timeScale = 0f;
		bool flag = false;
		if (JingMaiGraphView.Instance.yindao)
		{
			if (JingMaiGraphView.Instance.yindaoView.m_Index == 0 && infoByGroup.id == 30000)
			{
				JingMaiGraphView.Instance.m_JingmaiEditView.scrollRect.vertical = false;
				JingMaiGraphView.Instance.m_JingmaiEditView.scrollRect.horizontal = false;
				JingMaiGraphView.Instance.yindaoView.OnNext(10);
				JingMaiGraphView.Instance.yindaoView.m_Index = 1;
				flag = true;
			}
			else if (JingMaiGraphView.Instance.yindaoView.m_Index == 1 && infoByGroup.id == 30010)
			{
				JingMaiGraphView.Instance.yindaoView.OnNext(11);
				JingMaiGraphView.Instance.yindaoView.m_Index = 2;
				flag = true;
			}
			else if (JingMaiGraphView.Instance.yindaoView.m_Index == 2 && infoByGroup.id == 30020)
			{
				JingMaiGraphView.Instance.yindaoView.OnNext(12);
				JingMaiGraphView.Instance.yindaoView.m_Index = 3;
				flag = true;
			}
			else if (JingMaiGraphView.Instance.yindaoView.m_Index == 3 && infoByGroup.id == 30000)
			{
				flag = true;
			}
		}
		if ((JingMaiGraphView.Instance.yindao && flag) || !JingMaiGraphView.Instance.yindao)
		{
			if (!m_UnitEntity.m_JingMaiGraphMgr.IsNodeActive(infoByGroup.id))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.pointweiactive);
				yield break;
			}
			if (pathSphereTile.Count > 0)
			{
				if (clickTile.tileSerialNum == pathSphereTile[pathSphereTile.Count - 1].tileSerialNum)
				{
					yield break;
				}
				if (AStar.SearchWalkableTile(pathSphereTile[pathSphereTile.Count - 1], clickTile).Count < 2)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nopath);
					yield break;
				}
			}
			if (IsZhouTianContainTile(clickTile))
			{
				JingMaiEditView.Instance.ShowCurZhouTianCirclePanel(clickTile.nodeGroupId, mbSetCurSelectedSlotNull: true);
				JingMaiEditView.Instance.ShowResetCurActiveZhouTianBtn(mbShow: true);
			}
			else
			{
				curSelectedActiveZhouTianId = 0;
				JingMaiEditView.Instance.ShowResetCurActiveZhouTianBtn(mbShow: true);
				if (pathSphereTile.Count == 0)
				{
					JingMaiEditView.Instance.ShowCurZhouTianCirclePanel(clickTile.nodeGroupId, mbSetCurSelectedSlotNull: true);
					pathSphereTile.Add(clickTile);
				}
				else if (pathSphereTile.Contains(clickTile))
				{
					if (clickTile.tileSerialNum == pathSphereTile[pathSphereTile.Count - 1].tileSerialNum)
					{
						yield break;
					}
					if (clickTile.tileSerialNum == pathSphereTile[0].tileSerialNum)
					{
						int perferctPendingId = 0;
						int pendingId = 0;
						GetPendingSuccessZhouTianId(ref perferctPendingId, ref pendingId);
						if (perferctPendingId != 0)
						{
							if (IsZhenLiValueEnough(pathSphereTile[pathSphereTile.Count - 1]))
							{
								JingMaiEditView.Instance.ShowZhouTianActiveTip(perferctPendingId, circleIdMax++, mbPerfect: true);
								if (JingMaiGraphView.Instance.yindao)
								{
									JingMaiGraphView.Instance.yindaoView.OnNext(13, delegate
									{
										JingMaiGraphView.Instance.yindaoView.AddUICanvas(JingMaiEditView.Instance.btn_Sure.gameObject);
									});
								}
							}
						}
						else if (pathSphereTile.Count < 3)
						{
							ClearUnSuccessData();
						}
						else if (IsZhenLiValueEnough(pathSphereTile[pathSphereTile.Count - 1]))
						{
							if (pendingId != 0)
							{
								JingMaiEditView.Instance.ShowZhouTianActiveTip(pendingId, circleIdMax++, mbPerfect: false);
							}
							else
							{
								pendingId = circleIdMax++;
								JingMaiEditView.Instance.ShowZhouTianActiveTip(pendingId, pendingId, mbPerfect: false);
							}
						}
					}
					else
					{
						int count = pathSphereTile.Count;
						for (int num = pathSphereTile.Count - 1; num >= 0; num--)
						{
							if (pathSphereTile[num] == clickTile)
							{
								UnConnectNode(pathSphereTile[num]);
								break;
							}
							if (num != count - 1)
							{
								UnConnectNode(pathSphereTile[num]);
							}
							pathSphereTile.RemoveAt(num);
						}
						DrawPipeFlow(pathSphereTile, destroyCurPipeFlow: true);
					}
				}
				else if (IsZhenLiValueEnough(pathSphereTile[pathSphereTile.Count - 1]))
				{
					ConnectNewNode(pathSphereTile[pathSphereTile.Count - 1]);
					pathSphereTile.Add(clickTile);
					bool destroyCurPipeFlow = pathSphereTile.Count > 2;
					DrawPipeFlow(pathSphereTile, destroyCurPipeFlow);
				}
			}
		}
		JingMaiEditView.Instance.Refresh();
	}

	private bool IsZhenLiValueEnough(Tile connectTile)
	{
		JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(connectTile.nodeGroupId);
		if (infoByGroup == null)
		{
			return false;
		}
		int editZhenLiValue = m_UnitEntity.m_GuanTongManager.GetEditZhenLiValue();
		if (infoByGroup.costzhenli > editZhenLiValue)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nozhenqi);
			return false;
		}
		return true;
	}

	public void SuccessZhouTian(int zhoutianId, int circleId)
	{
		List<Tile> list = new List<Tile>();
		list.AddRange(pathSphereTile);
		list.Add(pathSphereTile[0]);
		if (DrawPipeFlow(list, destroyCurPipeFlow: true) != null)
		{
			ConnectNewNode(pathSphereTile[pathSphereTile.Count - 1]);
			UpGradeNode(zhoutianId, circleId);
			JingMaiEditView.Instance.Refresh();
			if (JingMaiGraphView.Instance.yindao)
			{
				JingMaiGraphView.Instance.yindaoView.OnNext(14);
			}
		}
		else
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nopath);
		}
	}

	public void SuccessZhouTian(List<int> nodeList, List<long> newEffectList)
	{
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		m_DirPlaneJingMaiEditInfo[curEditPlanId].mbHasData = true;
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ZhouTianNodeList.Clear();
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_ZhouTianNodeList.AddRange(nodeList);
		List<long> activeSpellEffectList = GetActiveSpellEffectList();
		CastZhouTianEffect(activeSpellEffectList, newEffectList);
		m_UnitEntity.m_AttriManager.SetDirty();
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_SpellEffectList.Clear();
		m_DirPlaneJingMaiEditInfo[curEditPlanId].m_SpellEffectList.AddRange(newEffectList);
	}

	private void CastZhouTianEffect(List<long> oldEffect, List<long> newEffect)
	{
		foreach (long item in oldEffect)
		{
			m_UnitEntity.m_UnitController?.RemoveSpellAuraBySpellEffectId(item, m_UnitEntity.m_UnitController, forceRemove: true);
		}
		foreach (long item2 in newEffect)
		{
			m_UnitEntity.m_UnitController?.CastEffect(item2, null, 0L);
		}
	}

	private void ConnectNewNode(Tile connectTile)
	{
		JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(connectTile.nodeGroupId);
		if (infoByGroup != null)
		{
			tempZhenLiCost += infoByGroup.costzhenli;
			m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(-infoByGroup.costzhenli);
		}
	}

	private void UnConnectNode(Tile unConnectTile)
	{
		JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(unConnectTile.nodeGroupId);
		if (infoByGroup != null)
		{
			tempZhenLiCost -= infoByGroup.costzhenli;
			m_UnitEntity.m_GuanTongManager.ChangeZhenLiValue(infoByGroup.costzhenli);
		}
	}

	private GameObject DrawPipeFlow(List<Tile> tempPathTile)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < tempPathTile.Count; i++)
		{
			tempPathTile[i].walkable = false;
			list.Add(tempPathTile[i].tilePos);
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j] = new Vector3(list[j].x, list[j].y - 0.05f, list[j].z);
		}
		GameObject gameObject = Singleton<PipeFlow>.Instance.DrawAirDuct(tileCenter.tilePos, list, 0.03f);
		gameObject.transform.SetParent(LearnViewNew.Instance.RTT_0.transform);
		gameObject.transform.localPosition = Vector3.zero;
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			gameObject.transform.localPosition += Vector3.forward * NormalGridMap.Instance._hexGrid.cellSize.x / 2f;
		}
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UnityHelper.SetGameObjectLayer(gameObject, LayerManager.layerCharactor);
		curEditPipeFlow = gameObject;
		return gameObject;
	}

	private GameObject DrawPipeFlow(List<Tile> tempPathSphereTile, bool destroyCurPipeFlow)
	{
		LearnViewNew.Instance.normalGridMap.SetWalkable(curEditZhouTianPathList, mbWalkable: true);
		curEditZhouTianAllPathList.Clear();
		curEditZhouTianPathList.Clear();
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < tempPathSphereTile.Count; i++)
		{
			curEditZhouTianAllPathList.Add(tempPathSphereTile[i]);
			list.Add(tempPathSphereTile[i].tilePos);
			if (i < tempPathSphereTile.Count - 1)
			{
				List<Tile> list2 = AStar.SearchWalkableTile(tempPathSphereTile[i], tempPathSphereTile[i + 1]);
				if (list2.Count < 2)
				{
					return null;
				}
				for (int j = 1; j < list2.Count; j++)
				{
					list2[j].walkable = false;
					list.Add(list2[j].tilePos);
					curEditZhouTianPathList.Add(list2[j]);
					curEditZhouTianAllPathList.Add(list2[j]);
				}
			}
		}
		if (destroyCurPipeFlow)
		{
			Object.DestroyImmediate(curEditPipeFlow);
		}
		for (int k = 0; k < list.Count; k++)
		{
			list[k] = new Vector3(list[k].x, list[k].y - 0.05f, list[k].z);
		}
		GameObject gameObject = Singleton<PipeFlow>.Instance.DrawAirDuct(tileCenter.tilePos, list, 0.03f);
		gameObject.transform.SetParent(LearnViewNew.Instance.RTT_0.transform);
		gameObject.transform.SetAsFirstSibling();
		gameObject.transform.localPosition = Vector3.zero;
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			gameObject.transform.localPosition += Vector3.forward * NormalGridMap.Instance._hexGrid.cellSize.x / 2f;
		}
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UnityHelper.SetGameObjectLayer(gameObject, LayerManager.layerCharactor);
		curEditPipeFlow = gameObject;
		return gameObject;
	}

	public List<int> GetZhouTianLinkedNodeList()
	{
		List<int> list = new List<int>();
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.TryGetValue(curEditPlanId, out var value))
		{
			list.AddRange(value.m_ZhouTianNodeList);
		}
		return list;
	}

	public List<long> GetActiveSpellEffectList()
	{
		List<long> list = new List<long>();
		int curEditPlanId = m_UnitEntity.m_GuanTongManager.curEditPlanId;
		if (m_DirPlaneJingMaiEditInfo.TryGetValue(curEditPlanId, out var value))
		{
			list.AddRange(value.m_SpellEffectList);
		}
		return list;
	}
}
