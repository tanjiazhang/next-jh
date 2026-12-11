using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace SweetPotato;

public class BaseGridMap : MonoBehaviour
{
	public NpcEntity npcEntity;

	public Grid _hexGrid;

	public Tilemap m_WalkableTileMap;

	public List<Tile> m_TileList = new List<Tile>();

	protected static List<Tile> m_PoolList = new List<Tile>();

	public int xMinWalkable;

	public int xMaxWalkable;

	public int yMinWalkable;

	public int yMaxWalkable;

	public GridIndicatorComponent m_gridIndicatorComponent;

	public GridWalkComponent m_gridWalkComponent;

	public NpcEntity targetNpcEntity
	{
		get
		{
			if (npcEntity == null)
			{
				return WorldManager.Instance.m_PlayerEntity;
			}
			return npcEntity;
		}
	}

	public virtual void MousePos(Vector3 delta)
	{
	}

	public virtual void MouseClick(Vector3 delta)
	{
	}

	public virtual void Awake()
	{
		if (!(_hexGrid == null))
		{
			m_gridIndicatorComponent = Tools.ExtAddComp<GridIndicatorComponent>(base.gameObject);
			m_gridWalkComponent = Tools.ExtAddComp<GridWalkComponent>(base.gameObject);
			m_TileList.Clear();
			m_WalkableTileMap = Tools.GetGameobjectByName(_hexGrid.transform, "Range_" + 999).GetComponent<Tilemap>();
			if (AppGame.Instance.UseNewJingMaiSystem)
			{
				m_WalkableTileMap.SetActivate(active: false);
				m_WalkableTileMap = Tools.GetGameobjectByName(_hexGrid.transform, "Range_New").GetComponent<Tilemap>();
			}
			else
			{
				Tools.GetGameobjectByName(_hexGrid.transform, "Range_New")?.SetActive(value: false);
			}
		}
	}

	private Tile GetTileFrowMainCameraScreenPosToRTTCameraScreenPos(Vector3 screenPosMainCamera)
	{
		Tile result = null;
		Camera rttCamera = LearnViewNew.Instance.rttCamera;
		RawImage rawImage = JingMaiEditView.Instance.rawImage;
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			rawImage = JingMaiGraphViewNew.Instance.GetZhouTianRawImg();
		}
		if (RectTransformUtility.RectangleContainsScreenPoint(rawImage.rectTransform, screenPosMainCamera, AppGame.Instance.m_UIGammaCorrect ? AppGame.Instance.uiCamera : null) && AppGame.ScreenPointToLocalPointInRectangle(rawImage.rectTransform, screenPosMainCamera, out var localPoint))
		{
			float num = (localPoint.x + rawImage.rectTransform.pivot.x * rawImage.rectTransform.sizeDelta.x) / rawImage.rectTransform.sizeDelta.x;
			float num2 = (localPoint.y + rawImage.rectTransform.pivot.y * rawImage.rectTransform.sizeDelta.y) / rawImage.rectTransform.sizeDelta.y;
			int num3 = Mathf.FloorToInt(num * (float)rawImage.texture.width);
			int num4 = Mathf.FloorToInt(num2 * (float)rawImage.texture.height);
			Ray ray = rttCamera.ScreenPointToRay(new Vector2(num3, num4));
			Debug.DrawRay(ray.origin, ray.direction * 2000f, Color.red, 1f);
			if (Physics.Raycast(ray, out var hitInfo))
			{
				result = GetTileByWorldPos(hitInfo.point);
			}
		}
		return result;
	}

	public Tile GetTileByScreenPos(Vector3 screenPos)
	{
		Tile result = null;
		if (targetNpcEntity.m_JingMaiEditManager == null || LearnViewNew.Instance.rttCamera == null)
		{
			return result;
		}
		return GetTileFrowMainCameraScreenPosToRTTCameraScreenPos(screenPos);
	}

	public Tile GetTileByWorldPos(Vector3 worldPos)
	{
		Tile result = null;
		if (m_WalkableTileMap == null)
		{
			return result;
		}
		Vector3Int vector3Int = m_WalkableTileMap.WorldToCell(worldPos);
		return GetTileBySerialNum(new Vector2Int(vector3Int.x, vector3Int.y));
	}

	public Tile GetTileBySerialNum(Vector2Int tileSerialNum)
	{
		foreach (Tile tile in m_TileList)
		{
			if (tile.tileSerialNum == tileSerialNum)
			{
				return tile;
			}
		}
		return null;
	}

	public Tile GetTileBySerialNum(Vector2 tileSerialNum)
	{
		foreach (Tile tile in m_TileList)
		{
			if (tile.tileSerialNum == tileSerialNum)
			{
				return tile;
			}
		}
		return null;
	}

	public void SetTilesNeighbourList()
	{
		Tile tile = null;
		for (int i = 0; i < m_TileList.Count; i++)
		{
			tile = m_TileList[i];
			tile.GetNeighbourInAllDirRange(1, ref tile.aStar.neighbourList);
		}
	}

	public static void PreLoadPool()
	{
		AppGame.Instance.StartCoroutine(LoadPool());
	}

	protected Tile GetTileByIndex(int index)
	{
		if (index < m_PoolList.Count)
		{
			return m_PoolList[index];
		}
		Tile tile = new Tile();
		m_PoolList.Add(tile);
		return tile;
	}

	private static IEnumerator LoadPool()
	{
		int num = 0;
		while (m_PoolList.Count < 3000)
		{
			Tile tile = new Tile();
			tile.aStar = new TileAStar(tile);
			m_PoolList.Add(tile);
			num++;
			if (num > 99)
			{
				yield return null;
				yield return null;
				num = 0;
			}
		}
	}
}
