using UnityEngine;

[ExecuteAlways]
public class EffectInstance : MonoBehaviour
{
	public float m_fDuration = 1.5f;

	public bool m_bLoop;

	private void OnEnable()
	{
		base.name.Equals("sfx_main_hero_11_new");
	}

	private void OnDisable()
	{
		base.name.Equals("sfx_main_hero_11_new");
	}
}
