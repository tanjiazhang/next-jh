using UnityEngine;

namespace SweetPotato;

public class CustomCameraParams
{
	public int layer;

	public bool isOrtho;

	public float orthoSize;

	public int cullingMask;

	public float fov;

	public float depth;

	public CameraClearFlags clearFlags;

	public float nearClip;

	public float farClip;

	public Color backgroundColor;

	public float aspect;

	public Vector2 OffsetPercent;

	public CustomCameraParams()
	{
	}

	public CustomCameraParams(CustomCameraParams other)
	{
		layer = other.layer;
		isOrtho = other.isOrtho;
		orthoSize = other.orthoSize;
		cullingMask = other.cullingMask;
		fov = other.fov;
		depth = other.depth;
		clearFlags = other.clearFlags;
		nearClip = other.nearClip;
		farClip = other.farClip;
		backgroundColor = other.backgroundColor;
		aspect = other.aspect;
		OffsetPercent = new Vector2(other.OffsetPercent.x, other.OffsetPercent.y);
	}
}
