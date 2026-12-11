using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class FaceSetColor : MonoBehaviour
{
	public FaceSetItem faceSetItem;

	public ScreenShotFaceParam screenShotFaceParam;

	public Color _color;

	public Color _backgroundColor;

	public Image _image;

	public Image _select;

	public string colorTitle;

	public FaceType _faceType;

	public int _index;

	public void Init(Color color, int index)
	{
		_index = index + 1;
		_color = color;
		_image.color = color;
		_select.SetActivate(active: false);
	}

	public void Init(Vector3 color, Color showColor, int index)
	{
		_index = index + 1;
		_color = new Color(color.x, color.y, color.z, 1f);
		_backgroundColor = showColor;
		_image.color = showColor;
		_select.SetActivate(active: false);
	}

	public void Init(Color color, Color showColor, int index)
	{
		_index = index + 1;
		_color = color;
		_backgroundColor = showColor;
		_image.color = showColor;
		_select.SetActivate(active: false);
	}

	public void OnClick()
	{
		faceSetItem.curColorIndex = _index - 1;
		screenShotFaceParam.SetFaceByType(_faceType, colorTitle, 0f, null, _color, _index);
		faceSetItem.HideAllSetColor();
		ShowSelect();
	}

	public void Focus()
	{
		faceSetItem.curColorIndex = _index - 1;
		faceSetItem.HideAllSetColor();
		ShowSelect();
	}

	public void ShowSelect()
	{
		_select.SetActivate(active: true);
	}

	public void HideSelect()
	{
		_select.SetActivate(active: false);
	}
}
