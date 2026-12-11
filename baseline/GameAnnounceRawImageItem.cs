using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameAnnounceRawImageItem : MonoBehaviour
{
	public RawImage rawImage;

	private void Start()
	{
	}

	public void SetRawImage(string textureUrl, bool bSave)
	{
		StartCoroutine(LoadTexture(textureUrl, rawImage, bSave));
	}

	private IEnumerator LoadTexture(string url, RawImage image, bool bSave)
	{
		if (image == null)
		{
			yield break;
		}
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
			if (bSave)
			{
				byte[] data = webRequest.downloadHandler.data;
				SaveFile(url, data);
			}
			Texture2D content = DownloadHandlerTexture.GetContent(webRequest);
			if (content == null)
			{
				yield break;
			}
			image.texture = content;
			float num = (float)content.width / 1400f;
			int num2 = (int)((float)content.height / num);
			image.GetComponent<RectTransform>().sizeDelta = new Vector2(1400f, num2);
		}
		catch (Exception ex)
		{
			if (bSave)
			{
				int num3 = url.LastIndexOf("/");
				string text = url.Substring(num3 + 1, url.Length - num3 - 1);
				string url2 = Application.persistentDataPath + "/AnnouncementRes/" + text;
				StartCoroutine(LoadTexture(url2, rawImage, bSave: false));
			}
			Console.WriteLine(ex);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Load Announce texture error: " + ex?.ToString() + "\n Texture url: " + url);
			}
		}
	}

	private void SaveFile(string url, byte[] bytes)
	{
		string path = Application.persistentDataPath + "/AnnouncementRes/";
		if (!string.IsNullOrWhiteSpace(Path.GetDirectoryName(path)))
		{
			int num = url.LastIndexOf("/");
			string text = url.Substring(num + 1, url.Length - num - 1);
			SaveFile(path, text, bytes);
		}
	}

	private void SaveFile(string path, string name, byte[] bytes)
	{
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		path += name;
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		FileStream fileStream = File.Create(path);
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
		fileStream.Dispose();
	}
}
