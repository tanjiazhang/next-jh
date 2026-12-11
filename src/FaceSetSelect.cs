using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class FaceSetSelect : MonoBehaviour
{
	public ScreenShotFaceParam screenShotFaceParam;

	public FaceSetItem faceSetItem;

	public Image _image;

	public Image _select;

	public int _index;

	public FaceType _faceType;

	public string textureTitle;

	public string texturePath;

	public void Init(int index)
	{
		_index = index + 1;
		_image.sprite = faceSetItem.sprites[_index - 1];
		_select.SetActivate(active: false);
		if (faceSetItem.hideIndex.Contains(_index))
		{
			this.SetActivate(active: false);
		}
	}

	public void OnClick()
	{
		faceSetItem.curSelectIndex = _index - 1;
		string path = string.Format(texturePath, _index);
		screenShotFaceParam.SetFaceByType(_faceType, textureTitle, 0f, path, Color.black, _index - 1);
		faceSetItem.HideAllSetSelect();
		ShowSelect();
	}

	public void Focus()
	{
		faceSetItem.curSelectIndex = _index - 1;
		faceSetItem.HideAllSetSelect();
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
