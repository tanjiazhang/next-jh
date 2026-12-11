using System;
using UnityEngine;
using UnityEngine.UI;

public class ExUtils
{
	private static Material _uiGreyMat;

	private static Material _uiDissoveMat;

	private static Material uiGreyMat
	{
		get
		{
			if (!_uiGreyMat)
			{
				Shader shader = Shader.Find("UI/DefaultGray");
				if ((bool)shader)
				{
					_uiGreyMat = new Material(shader);
					_uiGreyMat.hideFlags = HideFlags.HideAndDontSave;
				}
			}
			return _uiGreyMat;
		}
	}

	public static Material uiDissoveMat
	{
		get
		{
			if (!_uiDissoveMat)
			{
				Shader shader = Shader.Find("UI/UI/Dissolve2");
				if ((bool)shader)
				{
					_uiDissoveMat = new Material(shader);
					_uiDissoveMat.hideFlags = HideFlags.HideAndDontSave;
				}
			}
			return _uiDissoveMat;
		}
	}

	public static void SetUIGray(GameObject uiObj, bool isGrey = true)
	{
		Graphic[] componentsInChildren = uiObj.GetComponentsInChildren<Graphic>();
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			try
			{
				componentsInChildren[i].material = (isGrey ? uiGreyMat : null);
			}
			catch (Exception)
			{
			}
		}
	}
}
