using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowResultView : MonoBehaviour
{
	public TextMeshProUGUI txtNameCtn;

	public TextMeshProUGUI txtItemDes;

	public GameObject goItem;

	public Image itemBG;

	public Image itemS;

	public Button btnMask;

	public Button btnClose;

	public Transform tfContent;

	private void Awake()
	{
		btnMask.onClick.AddListener(CloseView);
		btnClose.onClick.AddListener(CloseView);
	}

	public void ShowResult(List<UIItemData> data, int count = 1)
	{
		if (data == null)
		{
			return;
		}
		base.gameObject.SetActive(value: true);
		txtItemDes.SetActivate(data[0] == null);
		for (int i = 0; i < tfContent.childCount; i++)
		{
			tfContent.Find($"Item{i}").SetActivate(active: false);
		}
		if (data[0] == null)
		{
			txtItemDes.SetLocalText(LocalString.getnothing2);
			return;
		}
		for (int j = 0; j < data.Count; j++)
		{
			if (data[j] != null)
			{
				GameObject gameObject;
				if (tfContent.Find($"Item{j}") != null)
				{
					gameObject = tfContent.Find($"Item{j}").gameObject;
				}
				else
				{
					gameObject = Object.Instantiate(goItem);
					gameObject.name = $"Item{j}";
				}
				gameObject.SetActivate(active: true);
				gameObject.transform.SetParent(tfContent, worldPositionStays: false);
				itemBG = gameObject.transform.GetComponent<Image>();
				itemS = gameObject.transform.Find("ImgItem").GetComponent<Image>();
				txtNameCtn = gameObject.transform.Find("txtNameCtn").GetComponent<TextMeshProUGUI>();
				Item item = data[j] as Item;
				itemBG.sprite = Tools.GetIconByQua(item.m_Quality);
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro == null)
				{
					base.gameObject.SetActive(value: false);
				}
				itemS.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPro.icon);
				txtNameCtn.SetLocalText($"{Stringlang.GetStr(itemPro.nameId)}  x{count}");
			}
		}
	}

	public void ShowResult(List<UIItemData> data)
	{
		ShowResult(data, 1);
	}

	public void CloseView()
	{
		base.gameObject.SetActive(value: false);
	}
}
