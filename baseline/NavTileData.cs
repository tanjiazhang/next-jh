using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class NavTileData : ScriptableObject
{
	[SerializeField]
	public Vector3[] vertices;

	[SerializeField]
	public int[] indices;

	[SerializeField]
	public Vector4Int[] links;
}
