using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class FaceParamCollection : ScriptableObject
{
	public string[] faceNodes;

	public FACENODETYPE[] faceNodesType;

	public string[] range;

	public string[] hintName;

	public string[] boneGroup;
}
