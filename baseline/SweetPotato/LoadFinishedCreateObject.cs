using UnityEngine;

namespace SweetPotato;

public class LoadFinishedCreateObject : LoadFinishedProcessor
{
	public GameObject parentGameObject;

	public LoadFinishedCreateObject()
	{
	}

	public LoadFinishedCreateObject(GameObject parentGameObject, LoadFinishedCallback callFunc)
	{
		this.parentGameObject = parentGameObject;
		callBack = callFunc;
	}

	public override bool OnLoadAssetFinished(Object prefabObject)
	{
		if (parentGameObject == null)
		{
			return false;
		}
		assetObject = prefabObject;
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		zero = parentGameObject.transform.position;
		identity = parentGameObject.transform.rotation;
		GameObject gameObject = Object.Instantiate(prefabObject, zero, identity) as GameObject;
		gameObject.transform.parent = parentGameObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.SetActive(value: true);
		return base.OnLoadAssetFinished(gameObject);
	}
}
