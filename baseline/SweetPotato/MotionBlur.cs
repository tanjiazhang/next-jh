using UnityEngine;

namespace SweetPotato;

public class MotionBlur : MonoBehaviour
{
	private RenderTexture accumTex;

	private Material material;

	[Range(0f, 1f)]
	public float _vr;

	private Material material2;

	private bool first;

	private void Awake()
	{
		accumTex = Resources.Load<RenderTexture>("RenderTures/motionBlur");
		Shader shader = Shader.Find("Custom/MotionBlur");
		material = new Material(shader);
		Shader shader2 = Shader.Find("Custom/NormalImg");
		material2 = new Material(shader2);
	}

	private void OnEnable()
	{
		first = true;
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (first)
		{
			first = false;
			Graphics.Blit(src, accumTex);
		}
		material.SetTexture("_MainTex", accumTex);
		material.SetFloat("_AccumOrig", 1f - _vr);
		accumTex.MarkRestoreExpected();
		Graphics.Blit(src, accumTex, material);
		Graphics.Blit(src, accumTex, material2);
		Graphics.Blit(accumTex, dest);
	}
}
