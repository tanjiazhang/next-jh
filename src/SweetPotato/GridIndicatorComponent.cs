using UnityEngine;
using UnityEngine.Tilemaps;

namespace SweetPotato;

public class GridIndicatorComponent : MonoBehaviour
{
	protected static Vector3 _gridHidePosition = new Vector3(0f, 99999f, 0f);

	public GameObject m_IndicatorHovered;

	public GameObject m_IndicatorSelected;

	public GameObject m_IndicatorHostile;

	protected GameObject m_Cursor;

	protected GameObject m_Select;

	protected GameObject m_Hostile;

	public TileBase m_TileDefault;

	public TileBase m_TileMovePath;

	public TileBase m_TileWalkable;

	public TileBase m_TileHostile;

	public TileBase m_TileRange;

	public TileBase m_TileHighlight;

	public Tile hoveredTile;

	public void Awake()
	{
		InitMat();
	}

	private void InitMat()
	{
		m_TileDefault = ResourceManager.Instance.GetPrefabMix<TileBase>("Prefab/Grid/Grid_Hex/HexTile_Walkable_New.prefab");
	}

	public void HideIndicator(GameObject indicator)
	{
		if (!(indicator == null))
		{
			indicator.transform.position = _gridHidePosition;
		}
	}

	public void ShowIndicator(GameObject indicator, Vector3 posIndicator, Quaternion tileQuater)
	{
		if (!(indicator == null))
		{
			indicator.transform.position = posIndicator;
			indicator.transform.localRotation = tileQuater;
		}
	}

	public void ClearHoveredTile()
	{
		hoveredTile = null;
		HideIndicator(m_IndicatorHovered);
	}

	public void SetupHoveredTile(Tile tile)
	{
		ClearHoveredTile();
		hoveredTile = tile;
		if (tile != null)
		{
			ShowIndicator(m_IndicatorHovered, hoveredTile.tilePos, Quaternion.identity);
		}
	}
}
