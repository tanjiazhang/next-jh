using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class SpriteOutLine : MonoBehaviour
{
	public Color color = Color.white;

	private Image m_image;

	private SpriteRenderer spriteRenderer;

	private void OnEnable()
	{
		m_image = GetComponent<Image>();
	}

	private void OnDisable()
	{
	}

	public void UpdateOutline(bool outline, Color clr)
	{
		color = clr;
		m_image.material.SetFloat("_Outline", outline ? 1f : 0f);
		m_image.material.SetColor("_OutlineColor", color);
	}
}
