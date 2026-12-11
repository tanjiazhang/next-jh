using System.Collections;
using UnityEngine;

public class EffectDelay : MonoBehaviour
{
	private GameObject target;

	public float delay;

	private void Awake()
	{
		target = base.gameObject.transform.GetChild(0).gameObject;
		target.SetActive(value: false);
	}

	private void OnEnable()
	{
		target.SetActive(value: false);
		StartCoroutine(WaitPlayParticleSystem(delay));
	}

	private IEnumerator WaitPlayParticleSystem(float time)
	{
		yield return new WaitForSeconds(time);
		target.SetActive(value: true);
		ParticleSystem[] componentsInChildren = target.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Play();
		}
	}

	private void Update()
	{
	}
}
