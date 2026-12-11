using Excalibur;
using TMPro;
using UnityEngine;

namespace ModSpace;

public class TipsForm : Form
{
	public static TipsForm Instance;

	public RectTransform rect;

	public TMP_Text _tipsText;

	public new void Awake()
	{
		Instance = this;
	}

	public void OnDestroy()
	{
		Instance = null;
	}

	public void Update()
	{
		Vector2 vector = Input.mousePosition;
		rect.anchoredPosition = vector + new Vector2(5f, 5f);
	}

	public void ShowTips(Vector3 pos, string text)
	{
		base.gameObject.transform.parent = MonoSingleton<FormMgr>.Instance.transform;
		base.gameObject.transform.localPosition = Vector3.zero;
		Canvas canvas = base.gameObject.GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = base.gameObject.AddComponent<Canvas>();
		}
		canvas.sortingOrder = 1000000;
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.planeDistance = 100f;
		canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		_tipsText.text = text;
		Vector2 vector = Input.mousePosition;
		rect.anchoredPosition = vector + new Vector2(5f, 5f);
	}
}
