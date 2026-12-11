using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FaceDataByPlayerPrototype
{
	public FaceSetItem[] faceSetItemList;

	public List<Vector4> EyebrowSizeBias;

	public List<Vector3> EyebrowScaleRotator;

	public List<Vector4> yanXianList;

	public List<Vector4> yanYingList;

	public List<Vector4> yanYing2List;

	public List<Vector4> chunseList;

	public List<Vector4> chunse2List;

	public List<Vector3> wenshenList;

	public List<Vector4> wenshen2List;

	public List<Vector4> wenshen3List;

	public Vector3[] modelPos;

	public Vector3[] modelRotationPos;

	public int[] cameraFiledOfView;
}
