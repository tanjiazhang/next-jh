using System;
using Excalibur;
using UnityEngine;

[Serializable]
public class BuildMeshRendererInfo
{
	public MeshRenderer _Mesh;

	public Material[] _BaseMaterial;

	public BuildMeshRendererInfo(MeshRenderer _mesh)
	{
		_Mesh = _mesh;
		_BaseMaterial = _Mesh.materials;
	}

	public void RefreshMaterail(bool _red)
	{
		if (_red)
		{
			_Mesh.material = Singleton<BuildManager>.Instance.GetBuildMaterial()[_red ? 1 : 0];
		}
		else
		{
			_Mesh.materials = _BaseMaterial;
		}
	}
}
