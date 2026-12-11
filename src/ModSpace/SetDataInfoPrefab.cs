using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class SetDataInfoPrefab : MonoBehaviour
{
	[SerializeField]
	private RectTransform scrollView1;

	[SerializeField]
	private RectTransform scrollView2;

	[SerializeField]
	private SetDataGrid _Grid1;

	[SerializeField]
	private SetDataIconGrid _Grid2;

	public TextMeshProUGUI txt_Title;

	public InputGroupType _InputGroupType;

	public void OnInit(string _title, UIItemData _data, bool isIcon = false, string filter = "")
	{
		txt_Title.SetLocalText(_title);
		MonoSingleton<ModelView>.Instance.TargetReflectObject = _data;
		if (isIcon)
		{
			scrollView1.SetActivate(active: false);
			scrollView2.SetActivate(active: true);
			List<string> list = new List<string>();
			PropertyDescription propertyDescription = _data as PropertyDescription;
			if (propertyDescription.target is NpcPrototype)
			{
				list = GetResourcesPathFromAB(IconType.IT_NPCPortrait);
				list = list.Where((string x) => !x.Contains("-1_") && !x.Contains("1_")).ToList();
			}
			else if (propertyDescription.target is ItemPrototype)
			{
				list = GetResourcesPathFromAB(IconType.IT_ITEM);
			}
			Filter(list, filter);
			_Grid2.OnInit(_data, list);
		}
		else
		{
			scrollView1.SetActivate(active: true);
			scrollView2.SetActivate(active: false);
			_Grid1.OnInit(_data);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform as RectTransform);
	}

	public List<string> GetResourcesPathFromAB(IconType iconType)
	{
		List<string> list = new List<string>();
		AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Gui/gui");
		if (loadedBundle != null)
		{
			string[] allAssetNames = loadedBundle.GetAllAssetNames();
			foreach (string text in allAssetNames)
			{
				string text2 = text.Replace("\\", "/");
				text2 = text2.Split('/')[^1];
				text2 = text2.Replace(".png", "");
				switch (iconType)
				{
				case IconType.IT_ITEM:
					if (text.Contains("UI_Item".ToLower()))
					{
						list.Add(text2);
					}
					break;
				case IconType.IT_NPCPortrait:
					if (text.Contains("UI_NPCPortrait".ToLower()))
					{
						list.Add(text2);
					}
					break;
				}
			}
		}
		else
		{
			string path = "";
			switch (iconType)
			{
			case IconType.IT_ITEM:
				path = "Prefab\\UISprite\\UI_Item";
				break;
			case IconType.IT_NPCPortrait:
				path = "Prefab\\UISprite\\UI_NPCPortrait";
				break;
			}
			Object[] array = Resources.LoadAll(path, typeof(Sprite));
			foreach (Object obj in array)
			{
				list.Add(obj.name);
			}
		}
		return list;
	}

	public void Filter(List<string> list, string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!list[num].Contains(filter))
			{
				list.RemoveAt(num);
			}
		}
	}
}
