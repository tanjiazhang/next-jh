using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FaceSetSlider : MonoBehaviour
{
	public ScreenShotFaceParam screenShotFaceParam;

	public FaceSetItem faceSetItem;

	public string textureTitle;

	public string texturePath;

	public Slider slider;

	public FaceType faceType;

	public TextMeshProUGUI text;

	public float min;

	public float max;

	public float defaultValue;

	private void Awake()
	{
		slider.onValueChanged.AddListener(OnValueChance);
		slider.minValue = min;
		slider.maxValue = max;
		text.SetLocalText(slider.value.ToString("0.00"));
	}

	public void OnRevert()
	{
		OnValueChance(defaultValue);
	}

	public void SetSlider(float value)
	{
		text.SetLocalText(value.ToString("0.00"));
		if (slider.value != value)
		{
			slider.value = value;
		}
	}

	public void OnValueChance(float value)
	{
		screenShotFaceParam.SetFaceByType(faceType, textureTitle, value);
		SetSlider(value);
	}
}
