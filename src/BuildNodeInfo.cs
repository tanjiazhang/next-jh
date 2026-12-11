using System;
using Excalibur;
using UnityEngine;

[Serializable]
public class BuildNodeInfo : MonoBehaviour
{
	public BuildNodeType _NodeType;

	public BuildDirectionalType _DirectionalType;

	public Collider _Collider;

	public SphereCollider _NodeCollider;

	public MeshRenderer _MeshRenderer;

	public float _RayHitTime;

	public BuildInfo _Prefab;

	private void Awake()
	{
		if (_Collider == null)
		{
			_Collider = GetComponent<Collider>();
		}
		if (_MeshRenderer == null)
		{
			_MeshRenderer = GetComponent<MeshRenderer>();
		}
		_MeshRenderer.enabled = false;
		_NodeCollider = GetComponentInChildren<SphereCollider>();
		if (_NodeType == BuildNodeType.Connector)
		{
			ShowOrHideCollider(_show: false);
		}
	}

	private void Update()
	{
		bool flag = _RayHitTime > 0f;
		if (flag)
		{
			_RayHitTime -= Time.unscaledDeltaTime;
		}
		_MeshRenderer.enabled = flag;
	}

	public void OnRayCastHit(BuildInfo _prefab)
	{
		_Prefab = _prefab;
		_Prefab.OnConnector(this);
		_RayHitTime = Singleton<BuildManager>.Instance.m_BuildMeshTime;
	}

	public void ShowOrHideCollider(bool _show)
	{
		_NodeCollider.enabled = _show;
		_Collider.enabled = _show;
	}
}
