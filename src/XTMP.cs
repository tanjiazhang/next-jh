using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XTMP : MonoBehaviour
{
	public Image mask;

	private TMP_SubMeshUI subMeshUI;

	private void Start()
	{
		StartCoroutine(WaitFrameDoIEnumerator());
	}

	private IEnumerator WaitFrameDoIEnumerator()
	{
		yield return null;
		subMeshUI = base.transform.FindChildCustom<TMP_SubMeshUI>();
		if (subMeshUI != null)
		{
			subMeshUI.GetOrAddComponent<Mask>();
			if (mask != null)
			{
				mask.transform.SetParent(subMeshUI.transform);
			}
		}
		else
		{
			base.transform.GetOrAddComponent<Mask>();
			mask.transform.SetParent(base.transform);
		}
	}
}
