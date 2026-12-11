using SweetPotato;
using UnityEngine;

[ExecuteInEditMode]
public class ScreenToColorEffect : MonoBehaviour
{
	public delegate void CallBack();

	private CallBack _callBack;

	public Shader curShader;

	public float grayScaleAmout = 1f;

	private Material curMaterial;

	private float nowlerpTime;

	private bool fadeToColor;

	public float Lerptime;

	public static float RunTime = 1f;

	private Material material
	{
		get
		{
			if (curMaterial == null)
			{
				curMaterial = new Material(curShader);
				curMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return curMaterial;
		}
	}

	public bool IsFinished
	{
		get
		{
			if (!base.enabled || !(grayScaleAmout >= 1f))
			{
				return !base.enabled;
			}
			return true;
		}
	}

	private void Awake()
	{
		curShader = ResourceManager.Instance.GetShader("Custom/UI/ScreenToColor");
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
		}
		if (!curShader && !curShader.isSupported)
		{
			base.enabled = false;
		}
	}

	public bool BeginEffect(Color color, float time, CallBack callBack)
	{
		if (curMaterial != null)
		{
			DebugManager.ExDebugLog("has begin color effect");
			return false;
		}
		base.enabled = true;
		nowlerpTime = 0f;
		grayScaleAmout = 0f;
		Lerptime = time;
		material.SetColor("_Color", color);
		_callBack = callBack;
		fadeToColor = true;
		return true;
	}

	public bool EndEffect(CallBack callBack)
	{
		if (curMaterial == null || !fadeToColor)
		{
			return false;
		}
		nowlerpTime = 0f;
		base.enabled = true;
		grayScaleAmout = 0f;
		fadeToColor = false;
		return true;
	}

	private void Update()
	{
		if (AppGame.Instance != null)
		{
			nowlerpTime += AppGame.Instance.realDeltaTime;
		}
		grayScaleAmout = Mathf.Clamp01(nowlerpTime / Lerptime);
		if (nowlerpTime > Lerptime + 1f && _callBack != null)
		{
			_callBack();
		}
		if (!fadeToColor && grayScaleAmout >= 1f)
		{
			Lerptime = 0f;
			base.enabled = false;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture target)
	{
		if (curShader != null)
		{
			if (!fadeToColor)
			{
				grayScaleAmout = 1f - grayScaleAmout;
			}
			material.SetFloat("_gryAlpha", grayScaleAmout);
			Graphics.Blit(source, target, material);
		}
		else
		{
			Graphics.Blit(source, target);
		}
	}

	private void OnDisable()
	{
		if ((bool)curMaterial)
		{
			Object.DestroyImmediate(curMaterial);
		}
	}
}
