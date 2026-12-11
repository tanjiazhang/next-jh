using RayFire;
using UnityEngine;

public class AddRigidComponent : MonoBehaviour
{
	public GameObject targetObject;

	private void Update()
	{
		if (Input.GetKeyDown("space") && targetObject != null)
		{
			RayfireRigid rayfireRigid = targetObject.AddComponent<RayfireRigid>();
			rayfireRigid.simulationType = SimType.Dynamic;
			rayfireRigid.demolitionType = DemolitionType.Runtime;
			rayfireRigid.objectType = ObjectType.Mesh;
			rayfireRigid.Initialize();
		}
	}
}
