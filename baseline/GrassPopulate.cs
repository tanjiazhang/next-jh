using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class GrassPopulate : MonoBehaviour
{
	public Terrain[] terrainList;

	public int[] grassCountPerPixel = new int[1600];

	public float[] channelIntersection = new float[16]
	{
		0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f,
		0.8f, 0.8f, 0.8f, 0.8f, 0.8f, 0.8f
	};

	public bool realTimeChange;

	public Texture layerTexture;

	public Vector2 scrollPosition;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
