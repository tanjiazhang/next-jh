using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class BuildInfo : MonoBehaviour
{
	public List<BuildMeshRendererInfo> _MeshRenderer = new List<BuildMeshRendererInfo>();

	public List<BuildNodeInfo> _CheckNodeInfoList = new List<BuildNodeInfo>();

	public List<BuildNodeInfo> _ConnectorNodeInfoList = new List<BuildNodeInfo>();

	public Collider[] _Colldiers;

	public List<BuildTrigger> _CheckTriggerList = new List<BuildTrigger>();

	public BuildTrigger _Trigger;

	public int _CheckCount;

	public BuildState _State;

	public BuildPrototype _Data;

	public Transform _BuildContent;

	public AssetObjectRef assetObjectRef;

	public BuildEntity _Entity;

	private void Awake()
	{
		base.transform.Find("RigidBodyRoot")?.SetActivate(active: false);
	}

	private void OnDestroy()
	{
		if (assetObjectRef != null)
		{
			assetObjectRef.Del();
			assetObjectRef = null;
		}
	}

	public void OnInit(BuildPrototype _data, BuildState _state)
	{
		_Data = _data;
		Tools.SetLayer(base.gameObject, LayerManager.layoutBuild);
		InitBaseMesh();
		SetState(_state);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		CheckState();
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		CheckState();
	}

	private void SetState(BuildState _state)
	{
		_State = _state;
		switch (_State)
		{
		case BuildState.Virtual:
			ShowOrHideCollider(_show: false);
			break;
		case BuildState.Created:
			ShowOrHideCollider(_show: true);
			break;
		}
	}

	private void ShowOrHideCollider(bool _show)
	{
		for (int i = 0; i < _Colldiers.Length; i++)
		{
			_Colldiers[i].enabled = _show;
		}
	}

	private void InitBaseMesh()
	{
		_MeshRenderer.Clear();
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			BuildMeshRendererInfo item = new BuildMeshRendererInfo(componentsInChildren[i]);
			_MeshRenderer.Add(item);
		}
		_Colldiers = GetComponentsInChildren<Collider>();
		_CheckNodeInfoList.Clear();
		_ConnectorNodeInfoList.Clear();
		BuildNodeInfo[] componentsInChildren2 = GetComponentsInChildren<BuildNodeInfo>();
		foreach (BuildNodeInfo buildNodeInfo in componentsInChildren2)
		{
			if (buildNodeInfo._NodeType == BuildNodeType.All)
			{
				_ConnectorNodeInfoList.Add(buildNodeInfo);
				_CheckNodeInfoList.Add(buildNodeInfo);
			}
			else if (buildNodeInfo._NodeType == BuildNodeType.Check)
			{
				_CheckNodeInfoList.Add(buildNodeInfo);
			}
			else if (buildNodeInfo._NodeType == BuildNodeType.Connector)
			{
				_ConnectorNodeInfoList.Add(buildNodeInfo);
			}
		}
	}

	public void OnConnector(BuildNodeInfo _info)
	{
		BuildDirectionalType directionalType = _info._DirectionalType;
		int num = (((int)directionalType % 2 == 0) ? 1 : (-1));
		BuildDirectionalType buildDirectionalType = directionalType + num;
		BuildNodeInfo buildNodeInfo = null;
		for (int i = 0; i < _ConnectorNodeInfoList.Count; i++)
		{
			if (_ConnectorNodeInfoList[i]._DirectionalType == buildDirectionalType)
			{
				buildNodeInfo = _ConnectorNodeInfoList[i];
				break;
			}
		}
		if (!(buildNodeInfo == null))
		{
			base.transform.eulerAngles = _info.transform.eulerAngles;
			base.transform.position = _info._NodeCollider.transform.position - (buildNodeInfo._NodeCollider.transform.position - base.transform.position);
			this.SetActivate(active: true);
		}
	}

	private void Update()
	{
	}

	public bool CheckModleCollision()
	{
		int num = 0;
		for (int i = 0; i < _CheckTriggerList.Count; i++)
		{
			if (_CheckTriggerList[i].isEnter)
			{
				num++;
			}
		}
		if (num >= _CheckCount)
		{
			return !_Trigger.isEnter;
		}
		return false;
	}

	public void TriggerHandle()
	{
		bool red = CheckModleCollision();
		for (int i = 0; i < _MeshRenderer.Count; i++)
		{
			_MeshRenderer[i].RefreshMaterail(red);
		}
	}

	public void DelRayCast(bool red)
	{
		for (int i = 0; i < _MeshRenderer.Count; i++)
		{
			_MeshRenderer[i].RefreshMaterail(red);
		}
	}

	public void CheckState()
	{
		if (Singleton<BuildManager>.Instance._DelModel)
		{
			_BuildContent.SetActivate(active: false);
			return;
		}
		bool flag = Singleton<BuildManager>.Instance._CurData == null || _Data == null || Singleton<BuildManager>.Instance._CurData.id == _Data.id;
		_BuildContent.SetActivate(Singleton<BuildManager>.Instance.isModel && flag);
	}

	public void EnterBuild()
	{
		CheckState();
		Tools.SetLayer(base.gameObject, LayerManager.layoutBuild);
	}

	public void LeaveBuild()
	{
		CheckState();
	}

	public void SwitchBuild()
	{
		CheckState();
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.BuildTrigger)
		{
			TriggerHandle();
		}
		else if (args.Type == MPETypes.EnterBuild)
		{
			EnterBuild();
		}
		else if (args.Type == MPETypes.LeaveBuild)
		{
			LeaveBuild();
		}
		else if (args.Type == MPETypes.Build_Swtich)
		{
			LeaveBuild();
		}
		else if (args.Type == MPETypes.BuildModeSwitch)
		{
			CheckState();
		}
		return true;
	}
}
