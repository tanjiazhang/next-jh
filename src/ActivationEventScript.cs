using RayFire;
using UnityEngine;

public class ActivationEventScript : MonoBehaviour
{
	[Header("  Rigid Activation")]
	public bool globalSubscriptionRigid;

	public bool localSubscriptionRigid;

	public RayfireRigid localRigidComponent;

	[Header("  MeshRoot Activation")]
	public bool localSubscriptionMeshRoot;

	public RayfireRigid localMeshRootComponent;

	[Header("  RigidRoot Activation")]
	public bool globalSubscriptionRoot;

	public bool localSubscriptionRoot;

	public RayfireRigidRoot localRigidRootComponentRoot;

	private void OnEnable()
	{
		if (globalSubscriptionRigid)
		{
			RFActivationEvent.GlobalEvent += GlobalMethodRigid;
		}
		if (localSubscriptionRigid && localRigidComponent != null)
		{
			localRigidComponent.activationEvent.LocalEvent += LocalMethodRigid;
		}
		if (localSubscriptionMeshRoot && localMeshRootComponent != null)
		{
			localMeshRootComponent.activationEvent.LocalEventMeshRoot += LocalMethodMeshRoot;
		}
		if (globalSubscriptionRoot)
		{
			RFActivationEvent.GlobalEventRoot += GlobalMethodRoot;
		}
		if (localSubscriptionRoot && localRigidRootComponentRoot != null)
		{
			localRigidRootComponentRoot.activationEvent.LocalEventRoot += LocalMethodRoot;
		}
	}

	private void OnDisable()
	{
		if (globalSubscriptionRigid)
		{
			RFActivationEvent.GlobalEvent -= GlobalMethodRigid;
		}
		if (localSubscriptionRigid && localRigidComponent != null)
		{
			localRigidComponent.activationEvent.LocalEvent -= LocalMethodRigid;
		}
		if (localSubscriptionMeshRoot && localMeshRootComponent != null)
		{
			localMeshRootComponent.activationEvent.LocalEventMeshRoot -= LocalMethodMeshRoot;
		}
		if (globalSubscriptionRoot)
		{
			RFActivationEvent.GlobalEventRoot -= GlobalMethodRoot;
		}
		if (localSubscriptionRoot && localRigidRootComponentRoot != null)
		{
			localRigidRootComponentRoot.activationEvent.LocalEventRoot -= LocalMethodRoot;
		}
	}

	private void LocalMethodRigid(RayfireRigid rigid)
	{
		Debug.Log("Local Rigid activation: " + rigid.name + " was just activated");
	}

	private void GlobalMethodRigid(RayfireRigid rigid)
	{
		Debug.Log("Global Rigid activation: " + rigid.name + " was just activated");
	}

	private void LocalMethodMeshRoot(RayfireRigid rigid, RayfireRigid meshRoot)
	{
		Debug.Log("Local MeshRoot activation: " + rigid.name + " was just activated");
		Debug.Log("Local MeshRoot activation: " + meshRoot.name + " is its MeshRoot parent");
	}

	private void LocalMethodRoot(RFShard shard, RayfireRigidRoot root)
	{
		Debug.Log("Local RigidRoot activation: " + shard.tm.name + " was just activated");
		Debug.Log("Local RigidRoot activation: " + root.name + " is its RigidRoot parent");
	}

	private void GlobalMethodRoot(RFShard shard, RayfireRigidRoot root)
	{
		Debug.Log("Local RigidRoot activation: " + shard.tm.name + " was just activated");
		Debug.Log("Local RigidRoot activation: " + root.name + " is its RigidRoot parent");
	}

	private void LocalMethodRoot(RayfireRigid rigid, RayfireRigidRoot root)
	{
		Debug.Log("Local RigidRoot activation: " + rigid.name + " was just activated");
		Debug.Log("Local RigidRoot activation: " + root.name + " is its RigidRoot parent");
	}

	private void GlobalMethodRoot(RayfireRigid rigid, RayfireRigidRoot root)
	{
		Debug.Log("Local RigidRoot activation: " + rigid.name + " was just activated");
		Debug.Log("Local RigidRoot activation: " + root.name + " is its RigidRoot parent");
	}
}
