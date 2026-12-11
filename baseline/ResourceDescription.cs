using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ResourceDescription
{
	[SerializeField]
	public string name;

	[SerializeField]
	public List<ResourceInstanceId> terrains = new List<ResourceInstanceId>();

	[SerializeField]
	public List<ResourceInstanceId> meshes = new List<ResourceInstanceId>();

	[SerializeField]
	public List<ResourceInstanceId> materials = new List<ResourceInstanceId>();

	[SerializeField]
	public List<ResourceInstanceId> textures = new List<ResourceInstanceId>();
}
