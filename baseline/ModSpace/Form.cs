using Excalibur;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class Form : MonoBehaviour
{
	private int m_depth;

	protected bool m_isOpen;

	public int Depth => m_depth;

	public void SetDepth(int depth, int baseDepth)
	{
		if (depth != m_depth)
		{
			Canvas canvas = base.gameObject.GetComponent<Canvas>();
			if (canvas == null)
			{
				canvas = base.gameObject.AddComponent<Canvas>();
			}
			CanvasScaler canvasScaler = base.gameObject.GetComponent<CanvasScaler>();
			if (canvasScaler == null)
			{
				canvasScaler = base.gameObject.AddComponent<CanvasScaler>();
			}
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(2560f, 1440f);
			canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.planeDistance = 100f;
			canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
			if (AppGame.Instance != null && AppGame.Instance.m_UIGammaCorrect)
			{
				canvas.renderMode = RenderMode.ScreenSpaceCamera;
			}
			else
			{
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			}
			if (AppGame.Instance != null && AppGame.Instance._UiCamera != null)
			{
				canvas.worldCamera = AppGame.Instance.uiCamera;
			}
			if (base.gameObject.GetComponent<GraphicRaycaster>() == null)
			{
				base.gameObject.AddComponent<GraphicRaycaster>();
			}
			m_depth = baseDepth + depth;
			canvas.sortingOrder = Depth + 1000;
		}
	}

	public virtual FormType GetFormType()
	{
		return FormType.FORM_TYPE_NONE;
	}

	public virtual bool IsClosed()
	{
		return !m_isOpen;
	}

	public virtual void Open()
	{
		if (IsClosed())
		{
			base.gameObject.SetActive(value: true);
			m_isOpen = true;
			OnOpen();
		}
	}

	public virtual void Close()
	{
		if (!IsClosed())
		{
			OnClose();
			m_isOpen = false;
			base.gameObject.SetActive(value: false);
			MonoSingleton<FormMgr>.Instance.DeleteForm(this);
		}
	}

	protected virtual void OnClose()
	{
	}

	protected virtual void OnOpen()
	{
	}

	protected virtual void Awake()
	{
	}
}
