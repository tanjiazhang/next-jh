using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class MapInitInfo
{
	public MAP_INIT_TYPE mapInitType;

	public Vector3 cameraPos;

	public Vector3 cameraRot;

	public float cameraFov;

	public List<int> npcList = new List<int>();

	public Vector3 lastPlayerPos;

	public int lastMapId;
}
