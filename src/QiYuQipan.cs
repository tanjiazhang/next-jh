using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class QiYuQipan : MonoBehaviour
{
	private Animator animator;

	private Dictionary<string, GameObject> qiziDic = new Dictionary<string, GameObject>();

	private void Awake()
	{
		Transform transform = Tools.FindChildRecursive(base.transform, "Cube");
		if ((bool)transform)
		{
			transform.transform.localPosition = Vector3.zero;
		}
		Transform transform2 = Tools.FindChildRecursive(base.transform, "Cube (1)");
		if ((bool)transform2)
		{
			transform2.transform.localPosition = Vector3.zero;
		}
		animator = this.GetOrAddComponent<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("Anim/SceneAction/qipan/Animator Controller");
		animator.runtimeAnimatorController = runtimeAnimatorController;
		base.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
		AddObjToWorld("qiyu_qizibai");
		AddObjToWorld("qiyu_qizibai (1)");
		AddObjToWorld("qiyu_qizihei (1)");
		AddObjToWorld("qiyu_qizihei (2)");
	}

	private void AddObjToWorld(string objName)
	{
		GameObject gameObject = GameObject.Find(objName);
		if (gameObject != null)
		{
			WorldManager.Instance.m_WorldGameObjects[objName] = gameObject;
		}
	}

	public void ShowPlayerQizi(string qiziName, bool isShow = true)
	{
		GameObject value = null;
		qiziDic.TryGetValue(qiziName, out value);
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(qiziName) && value == null)
		{
			GameObject original = WorldManager.Instance.m_WorldGameObjects[qiziName];
			Transform parent = Tools.FindChildRecursive(PlayerController.Instance.transform, "Bip001 Spine");
			GameObject gameObject = Object.Instantiate(original, parent, worldPositionStays: false);
			LODGroup component = gameObject.GetComponent<LODGroup>();
			if ((bool)component)
			{
				component.enabled = false;
			}
			gameObject.SetActive(value: true);
			gameObject.transform.localPosition = new Vector3(0f, 0.579f, 0f);
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 100f);
			qiziDic[qiziName] = gameObject;
			value = qiziDic[qiziName];
		}
		value.SetActive(isShow);
	}
}
