using UnityEngine;

public class MotionBlur1 : MonoBehaviour
{
	public Shader RadialBlurShader;

	private Material RadialBlurMaterial;

	private RenderTexture lastFrame;

	private RenderTexture temp;

	private void Start()
	{
		FindShaders();
		CheckSupport();
		CreateMaterials();
	}

	private void FindShaders()
	{
		if (!RadialBlurShader)
		{
			RadialBlurShader = Shader.Find("Unlit/MotionUnlit");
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
		if (lastFrame == null)
		{
			lastFrame = RenderTexture.GetTemporary(sourceTexture.width, sourceTexture.height, 0);
			Graphics.Blit(sourceTexture, destTexture);
			Graphics.Blit(sourceTexture, lastFrame);
			temp = RenderTexture.GetTemporary(sourceTexture.width, sourceTexture.height, 0);
		}
		else
		{
			RadialBlurMaterial.SetTexture("_SubTex", lastFrame);
			Graphics.Blit(sourceTexture, temp, RadialBlurMaterial, 0);
			Graphics.Blit(temp, destTexture);
			Graphics.Blit(temp, lastFrame);
		}
	}

	public void OnDisable()
	{
		if ((bool)RadialBlurMaterial)
		{
			Object.DestroyImmediate(RadialBlurMaterial);
		}
		Object.Destroy(lastFrame);
		Object.Destroy(temp);
	}
}
