using System.Collections.Generic;
using RayFire;
using UnityEngine;

public class ConnectivityEventScript : MonoBehaviour
{
	public bool globalSubscription;

	public bool localSubscription;

	public RayfireConnectivity localConnectivityComponent;

	private void OnEnable()
	{
		if (globalSubscription)
		{
			RFConnectivityEvent.GlobalEvent += GlobalMethodConnectivity;
		}
		if (localSubscription && localConnectivityComponent != null)
		{
			localConnectivityComponent.connectivityEvent.LocalEvent += LocalMethodConnectivity;
		}
	}

	private void OnDisable()
	{
		if (globalSubscription)
		{
			RFConnectivityEvent.GlobalEvent -= GlobalMethodConnectivity;
		}
		if (localSubscription && localConnectivityComponent != null)
		{
			localConnectivityComponent.connectivityEvent.LocalEvent -= LocalMethodConnectivity;
		}
	}

	private void LocalMethodConnectivity(RayfireConnectivity connectivity, List<RFShard> shards, List<RFCluster> clusters)
	{
		Debug.Log("Local Connectivity activation: " + connectivity.name + " has " + connectivity.AmountIntegrity + " % Integrity");
		if ((shards != null) & (shards.Count > 0))
		{
			Debug.Log("Local Connectivity activation: " + shards.Count + " shards were activated.");
		}
		if ((clusters != null) & (clusters.Count > 0))
		{
			Debug.Log("Local Connectivity activation: " + clusters.Count + " clusters were activated.");
		}
	}

	private void GlobalMethodConnectivity(RayfireConnectivity connectivity, List<RFShard> shards, List<RFCluster> clusters)
	{
		Debug.Log("Global Connectivity activation: " + connectivity.name + " has " + connectivity.AmountIntegrity + " % Integrity");
		if ((shards != null) & (shards.Count > 0))
		{
			Debug.Log("Global Connectivity activation: " + shards.Count + " shards were activated.");
		}
		if ((clusters != null) & (clusters.Count > 0))
		{
			Debug.Log("Global Connectivity activation: " + clusters.Count + " clusters were activated.");
		}
	}
}
