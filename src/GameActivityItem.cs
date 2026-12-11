using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameActivityItem : MonoBehaviour
{
	private ActivityItemData m_ActivityItemData;

	public RawImage m_Image;

	private void Start()
	{
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMouseClick;
	}

	private void OnMouseClick(PointerEventData data)
	{
		if (m_ActivityItemData == null || string.IsNullOrEmpty(m_ActivityItemData.url))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Game Activity URL is null !!!");
			}
		}
		else
		{
			AppGame.OpenURLHack(m_ActivityItemData.url);
		}
	}

	public void SetData(ActivityItemData inData)
	{
		m_ActivityItemData = inData;
		if (m_Image != null)
		{
			StartCoroutine(LoadTexture(m_ActivityItemData.imgurl, m_Image));
		}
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
