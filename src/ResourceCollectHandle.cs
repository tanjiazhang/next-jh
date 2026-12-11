using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ResourceCollectHandle
{
	[SerializeField]
	public List<Mesh> meshes = new List<Mesh>();

	[SerializeField]
	public List<Material> materials = new List<Material>();

	[SerializeField]
	public List<Texture> textures = new List<Texture>();

	[SerializeField]
	public List<AudioClip> audioClips = new List<AudioClip>();

	public void Clear()
	{
		meshes.Clear();
		materials.Clear();
		textures.Clear();
		audioClips.Clear();
	}
}
