using UnityEngine;

public class RadialBlur : MonoBehaviour
{
	public Shader RadialBlurShader;

	private Material RadialBlurMaterial;

	public float SampleDist;

	public float SampleStrength;

	public float centerX;

	public float centerY;

	private void Start()
	{
		FindShaders();
		CheckSupport();
		CreateMaterials();
	}

	public void InitCenter(float x, float y)
	{
		centerX = x;
		centerY = y;
		SampleDist = 0.2f;
		SampleStrength = 3f;
	}

	private void FindShaders()
	{
		if (!RadialBlurShader)
		{
			RadialBlurShader = Shader.Find("Custom/RadialBlur");
		}
	}

	private void CreateMaterials()
	{
		if (!RadialBlurMaterial)
		{
			RadialBlurMaterial = new Material(RadialBlurShader);
			RadialBlurMaterial.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private bool Supported()
	{
		if (SystemInfo.supportsImageEffects && SystemInfo.supportsRenderTextures)
		{
			return RadialBlurShader.isSupported;
		}
		return false;
	}

	private bool CheckSupport()
	{
		if (!Supported())
		{
			base.enabled = false;
			return false;
		}
		return true;
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
		if (SampleDist != 0f && SampleStrength != 0f)
		{
			RadialBlurMaterial.SetFloat("_SampleDist", SampleDist);
			RadialBlurMaterial.SetFloat("_SampleStrength", SampleStrength);
			RadialBlurMaterial.SetFloat("_CenterX", centerX);
			RadialBlurMaterial.SetFloat("_CenterX", centerX);
			Graphics.Blit(sourceTexture, destTexture, RadialBlurMaterial, 0);
		}
		else
		{
			Graphics.Blit(sourceTexture, destTexture);
		}
	}

	public void OnDisable()
	{
		if ((bool)RadialBlurMaterial)
		{
			Object.DestroyImmediate(RadialBlurMaterial);
		}
	}
}
