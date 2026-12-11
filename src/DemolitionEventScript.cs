using RayFire;
using UnityEngine;

public class DemolitionEventScript : MonoBehaviour
{
	public bool globalSubscription;

	public bool localSubscription;

	public RayfireRigid localRigidComponent;

	private void OnEnable()
	{
		if (globalSubscription)
		{
			RFDemolitionEvent.GlobalEvent += GlobalMethod;
		}
		if (localSubscription && localRigidComponent != null)
		{
			localRigidComponent.demolitionEvent.LocalEvent += LocalMethod;
		}
	}

	private void OnDisable()
	{
		if (globalSubscription)
		{
			RFActivationEvent.GlobalEvent -= GlobalMethod;
		}
		if (localSubscription && localRigidComponent != null)
		{
			localRigidComponent.demolitionEvent.LocalEvent -= LocalMethod;
		}
	}

	private void LocalMethod(RayfireRigid rigid)
	{
		Debug.Log("Local demolition: " + rigid.name + " was just demolished and created " + rigid.fragments.Count + " fragments");
		Debug.Log("Contact point: " + rigid.limitations.contactVector3.ToString());
		base.transform.position = rigid.limitations.contactVector3;
	}

	private void GlobalMethod(RayfireRigid rigid)
	{
		Debug.Log("Global demolition: " + rigid.name + " was just demolished and created " + rigid.fragments.Count + " fragments");
		Debug.Log("Contact point: " + rigid.limitations.contactVector3.ToString());
		base.transform.position = rigid.limitations.contactVector3;
	}
}
