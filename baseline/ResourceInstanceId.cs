using System;
using UnityEngine;

[Serializable]
public class ResourceInstanceId
{
	[SerializeField]
	public string name;

	[SerializeField]
	public int instanceId;

	public WeakReference<UnityEngine.Object> Object;

	public ResourceInstanceId(string name, int instanceId)
	{
		this.name = name;
		this.instanceId = instanceId;
	}

	public bool Equals(ResourceInstanceId other)
	{
		if (other != null)
		{
			return instanceId == other.instanceId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ResourceInstanceId resourceInstanceId)
		{
			return instanceId == resourceInstanceId.instanceId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return instanceId;
	}
}
