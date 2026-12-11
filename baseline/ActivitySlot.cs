using System;
using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ActivitySlot : UIItemSlot
{
	public RawImage image;

	private ActivtyData itemData;

	protected override void Awake()
	{
		base.Awake();
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMouseClick;
	}

	private void OnMouseClick(PointerEventData data)
	{
		if (itemData == null || string.IsNullOrEmpty(itemData.url))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("数据不对！");
			}
		}
		else
		{
			AppGame.OpenURLHack(itemData.url);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ActivtyData>();
		if (itemData != null)
		{
			SetRawImage(itemData.imgurl);
		}
	}

	public void SetRawImage(string textureUrl)
	{
		StartCoroutine(LoadTexture(textureUrl, image));
	}

	private IEnumerator LoadTexture(string url, RawImage image)
	{
		if (image == null)
		{
			yield break;
		}
		image.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
		using UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result == UnityWebRequest.Result.ConnectionError)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(webRequest.error);
			}
			yield break;
		}
		try
		{
			Texture2D content = DownloadHandlerTexture.GetContent(webRequest);
			if (content == null)
			{
				yield break;
			}
			image.texture = content;
			image.GetComponent<RectTransform>().sizeDelta = new Vector2(content.width, content.height);
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Load activity texture error: " + ex?.ToString() + "\n Texture url: " + url);
			}
		}
	}
}
