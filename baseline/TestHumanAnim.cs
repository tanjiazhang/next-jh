using UnityEngine;

public class TestHumanAnim : MonoBehaviour
{
	public string anim = "idle";

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F1))
		{
			Animator[] componentsInChildren = GetComponentsInChildren<Animator>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].CrossFade(anim, 0f);
			}
		}
	}
}
