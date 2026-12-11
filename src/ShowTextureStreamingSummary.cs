using UnityEngine;

public class ShowTextureStreamingSummary : MonoBehaviour
{
	public float X = 10f;

	public float Y = 20f;

	public int MemoryBudgetPercentThreshold = 80;

	public int TextureStreamingPercentThreshold = 50;

	private ulong HighestDesiredTextureMemory;

	private Rect TextRect;

	private GUIStyle style;

	public void Start()
	{
		style = new GUIStyle();
		style.fontSize = 40;
		style.normal.textColor = Color.red;
		HighestDesiredTextureMemory = 0uL;
	}

	public string HumanReadableSize(ulong size)
	{
		return $"{(float)size / 1048576f:0.0}M";
	}

	private void ShowText(string text)
	{
		float num = GUI.skin.font.lineHeight * 3;
		GUI.Label(TextRect, text, style);
		TextRect.y += num;
	}
}
