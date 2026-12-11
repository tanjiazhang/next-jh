using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public sealed class NormalGridMap : BaseGridMap
{
	public static NormalGridMap Instance;

	public override void Awake()
	{
		Instance = this;
		_hexGrid = base.gameObject.transform.parent.GetComponent<Grid>();
		base.Awake();
		if (m_WalkableTileMap == null)
		{
			return;
		}
		GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Grid/Grid_Hex/gridNodeIcon.prefab");
		Transform parent = Tools.FindChild(_hexGrid.transform, "parentGridNodeIcon");
		xMinWalkable = m_WalkableTileMap.origin.x;
		xMaxWalkable = m_WalkableTileMap.size.x - Mathf.Abs(xMinWalkable);
		yMinWalkable = m_WalkableTileMap.origin.y;
		yMaxWalkable = m_WalkableTileMap.size.y - Mathf.Abs(yMinWalkable);
		Vector2Int tileSerialNum = default(Vector2Int);
		Vector3Int position = default(Vector3Int);
		int num = 0;
		Tile tile = null;
		for (int i = xMinWalkable; i < xMaxWalkable; i++)
		{
			tileSerialNum.x = i;
			position.x = i;
			for (int j = yMinWalkable; j < yMaxWalkable; j++)
			{
				tileSerialNum.y = j;
				position.y = j;
				if (!(m_WalkableTileMap.GetTile(position) != null))
				{
					continue;
				}
				tile = GetTileByIndex(num);
				tile.ResetTileData();
				tile._hexGrid = _hexGrid;
				tile.tileSerialNum = tileSerialNum;
				tile.tilePos = m_WalkableTileMap.GetCellCenterWorld(position);
				if (AppGame.Instance.UseNewJingMaiSystem)
				{
					tile.tilePos += Vector3.forward * _hexGrid.cellSize.x / 2f;
				}
				m_TileList.Add(tile);
				num++;
				if (AppGame.Instance.UseNewJingMaiSystem)
				{
					tile.sphere = null;
					tile.walkable = true;
					if (tile.tileSerialNum != Vector2Int.zero && JingMai_node_pos.m_ZhenShiJiangHuTileList.ContainsKey(tile.tileSerialNum))
					{
						tile.walkable = false;
						tile.isJingMaiNode = true;
					}
				}
				else if (tile.tileSerialNum != Vector2Int.zero && JingMai_node_pos.mTemplateTileList.ContainsKey(tile.tileSerialNum))
				{
					JingMai_node_pos jingMai_node_pos = JingMai_node_pos.mTemplateTileList[tile.tileSerialNum];
					JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(jingMai_node_pos.id);
					if (infoByGroup == null)
					{
						continue;
					}
					GameObject gameObject = Object.Instantiate(prefabMix, parent);
					gameObject.name = jingMai_node_pos.id.ToString();
					gameObject.transform.position = tile.tilePos;
					gameObject.transform.localScale = Vector3.one;
					string text = "";
					switch ((JingMaiType)jingMai_node_pos.jingmaiType)
					{
					case JingMaiType.JMT_RenMai:
						text = "renmai_";
						break;
					case JingMaiType.JMT_DuMai:
						text = "dumai_";
						break;
					case JingMaiType.JMT_DaiMai:
						text = "daimai_";
						break;
					case JingMaiType.JMT_ChongMai:
						text = "chongmai_";
						break;
					case JingMaiType.JMT_YangWei:
						text = "yangwei_";
						break;
					case JingMaiType.JMT_YinWei:
						text = "yinwei_";
						break;
					case JingMaiType.JMT_YangQiao:
						text = "yangqiao_";
						break;
					case JingMaiType.JMT_YinQiao:
						text = "yinqiao_";
						break;
					}
					if (base.targetNpcEntity.m_JingMaiGraphMgr.IsNodeActive(infoByGroup.id))
					{
						gameObject.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/" + text + jingMai_node_pos.nodeType + "_liang");
					}
					else
					{
						gameObject.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/" + text + jingMai_node_pos.nodeType + "_hui");
					}
					Transform transform = gameObject.transform.Find("tiletip");
					if (jingMai_node_pos.nodeType == 1)
					{
						transform.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/tile_tip_big");
					}
					else
					{
						transform.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/tile_tip_small");
					}
					transform.SetActivate(active: false);
					tile.nodeGroupId = jingMai_node_pos.id;
					tile.sphere = gameObject;
					tile.gbTip = transform.gameObject;
					tile.walkable = false;
				}
				else
				{
					tile.sphere = null;
					tile.walkable = true;
				}
				m_WalkableTileMap.SetTile(position, null);
			}
		}
		SetTilesNeighbourList();
	}

	private void Start()
	{
		base.targetNpcEntity.m_JingMaiEditManager.Init(mbFirstCreate: true);
	}

	public void ResetAllTile()
	{
		for (int i = 0; i < m_TileList.Count; i++)
		{
			if (m_TileList[i].sphere != null || m_TileList[i].isJingMaiNode)
			{
				m_TileList[i].walkable = false;
			}
			else
			{
				m_TileList[i].walkable = true;
			}
		}
	}

	public void RefreshAllTileIcon()
	{
		for (int i = 0; i < m_TileList.Count; i++)
		{
			Tile tile = m_TileList[i];
			if (tile == null || tile.sphere == null || !(tile.tileSerialNum != new Vector2Int(0, 0)) || !JingMai_node_pos.mTemplateTileList.ContainsKey(tile.tileSerialNum))
			{
				continue;
			}
			JingMai_node_pos jingMai_node_pos = JingMai_node_pos.mTemplateTileList[tile.tileSerialNum];
			JingMai_node infoByGroup = JingMai_node.GetInfoByGroup(jingMai_node_pos.id);
			if (infoByGroup != null)
			{
				string text = "";
				switch ((JingMaiType)jingMai_node_pos.jingmaiType)
				{
				case JingMaiType.JMT_RenMai:
					text = "renmai_";
					break;
				case JingMaiType.JMT_DuMai:
					text = "dumai_";
					break;
				case JingMaiType.JMT_DaiMai:
					text = "daimai_";
					break;
				case JingMaiType.JMT_ChongMai:
					text = "chongmai_";
					break;
				case JingMaiType.JMT_YangWei:
					text = "yangwei_";
					break;
				case JingMaiType.JMT_YinWei:
					text = "yinwei_";
					break;
				case JingMaiType.JMT_YangQiao:
					text = "yangqiao_";
					break;
				case JingMaiType.JMT_YinQiao:
					text = "yinqiao_";
					break;
				}
				GameObject sphere = tile.sphere;
				if (base.targetNpcEntity.m_JingMaiGraphMgr.IsNodeActive(infoByGroup.id))
				{
					sphere.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/" + text + jingMai_node_pos.nodeType + "_liang");
				}
				else
				{
					sphere.GetComponent<MeshRenderer>().material = (Material)Resources.Load("Materials/jingmai/" + text + jingMai_node_pos.nodeType + "_hui");
				}
			}
		}
	}

	public void SetWalkable(List<Tile> tileList, bool mbWalkable)
	{
		for (int i = 0; i < tileList.Count; i++)
		{
			tileList[i].walkable = mbWalkable;
		}
	}

	public override void MousePos(Vector3 delta)
	{
		Tile tileByScreenPos = GetTileByScreenPos(delta);
		if (tileByScreenPos == null || !tileByScreenPos.walkable)
		{
			m_gridIndicatorComponent.ClearHoveredTile();
		}
		else if (m_gridIndicatorComponent.hoveredTile != tileByScreenPos)
		{
			m_gridIndicatorComponent.SetupHoveredTile(tileByScreenPos);
		}
	}
}
