using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SweetPotato;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GameAnnouncement : Form
{
	public GameObject tagItemTemplate;

	public GameObject tagLineTemplate;

	public RectTransform tagParent;

	public GameObject titleItemTemplate;

	public RectTransform titleParent;

	public GameObject contentRawImageTemplate;

	public GameObject activityItemTemplate;

	public RectTransform contentParent;

	public Button closeBtn;

	public Toggle defaultShowToggle;

	public ScrollRect m_TitleScrollRect;

	public Image m_TitleScrollRectUpArrow;

	public Image m_TitleScrollRectDownArrow;

	private AnnouncementData m_LocalAnnouncementData;

	public const string m_SaveFolder = "/AnnouncementRes/";

	public const string m_AnnouncementJsonName = "AnnouncementData.json";

	private List<Toggle> m_TagToggles = new List<Toggle>();

	private List<Toggle> m_TitleToggles = new List<Toggle>();

	private int selectedTagIndex;

	private int selectedTitleIndex;

	private bool m_bSaveTexture;

	private ActivityNewsData m_ActivityNewsData;

	protected override void Awake()
	{
		m_LocalAnnouncementData = null;
		m_ActivityNewsData = null;
		CheckUIElements();
		if (closeBtn != null)
		{
			closeBtn.onClick.AddListener(delegate
			{
				SafeClose();
			});
		}
		if (defaultShowToggle != null)
		{
			defaultShowToggle.isOn = !GameSaving.Instance.defaultShowAnnounce;
			defaultShowToggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				GameSaving.Instance.defaultShowAnnounce = !isOn;
				GameSaving.Instance.SaveLocalFile();
			});
		}
	}

	protected new void OnEnable()
	{
		if (m_TitleScrollRect != null)
		{
			StartCoroutine(TitleScrollRectArrow());
		}
		CheckActivityNews();
	}

	protected new void OnDisable()
	{
		StopAllCoroutines();
		if (AppGame.Instance.m_MobileTest)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.CloseAnnounce);
		}
	}

	private void CheckUIElements()
	{
		_ = tagItemTemplate == null;
		if (!(tagParent == null))
		{
			ClearChildren(tagParent);
		}
		_ = titleItemTemplate == null;
		if (!(titleParent == null))
		{
			ClearChildren(titleParent);
		}
		_ = contentRawImageTemplate == null;
		if (!(contentParent == null))
		{
			ClearChildren(contentParent);
		}
	}

	private void ClearDynamicUICreation()
	{
		ClearChildren(tagParent);
		ClearChildren(titleParent);
		ClearChildren(contentParent);
	}

	private void ClearChildren(Transform parent)
	{
		if (!(parent == null))
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
			}
		}
	}

	private void CheckAnnouncement()
	{
		string text = "";
		bool bSave = false;
		m_bSaveTexture = false;
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			text = Application.persistentDataPath + "/AnnouncementRes/AnnouncementData.json";
		}
		else
		{
			text = "http://jh.inmotiongame.com/portal/gonggao/index";
			bSave = true;
			m_bSaveTexture = true;
		}
		StartCoroutine(LoadJson(text, bSave));
	}

	private IEnumerator LoadWebPage(string url)
	{
		using UnityWebRequest webRequest = UnityWebRequest.Get(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result != UnityWebRequest.Result.ConnectionError)
		{
			_ = webRequest.downloadHandler.text;
		}
	}

	private IEnumerator LoadJson(string url, bool bSave)
	{
		using UnityWebRequest webRequest = UnityWebRequest.Get(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result != UnityWebRequest.Result.ConnectionError && webRequest.result != UnityWebRequest.Result.ProtocolError)
		{
			try
			{
				string text = webRequest.downloadHandler.text;
				m_LocalAnnouncementData = JsonUtility.FromJson<AnnouncementData>(text);
				if (bSave)
				{
					byte[] data = webRequest.downloadHandler.data;
					SaveFile(Application.persistentDataPath + "/AnnouncementRes/", "AnnouncementData.json", data);
				}
			}
			catch (Exception value)
			{
				if (bSave)
				{
					string url2 = Application.persistentDataPath + "/AnnouncementRes/AnnouncementData.json";
					StartCoroutine(LoadJson(url2, bSave: false));
				}
				Console.WriteLine(value);
			}
		}
		OnLoadAnnouncementDataFinish();
	}

	private IEnumerator LoadTexture(string url, RawImage image, bool bSave)
	{
		if (image == null)
		{
			yield break;
		}
		using UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result != UnityWebRequest.Result.ConnectionError)
		{
			if (bSave)
			{
				byte[] data = webRequest.downloadHandler.data;
				SaveFile(url, data);
			}
			Texture2D content = DownloadHandlerTexture.GetContent(webRequest);
			image.texture = content;
			image.GetComponent<RectTransform>().sizeDelta = new Vector2(image.texture.width, image.texture.height);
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

	private void CheckActivityNews()
	{
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			string url = "http://jh.inmotiongame.com/portal/gonggao/fuli";
			StartCoroutine(LoadActivityNewsJson(url));
		}
	}

	private IEnumerator LoadActivityNewsJson(string url)
	{
		using UnityWebRequest webRequest = UnityWebRequest.Get(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result != UnityWebRequest.Result.ConnectionError && webRequest.result != UnityWebRequest.Result.ProtocolError)
		{
			try
			{
				string text = webRequest.downloadHandler.text;
				m_ActivityNewsData = JsonUtility.FromJson<ActivityNewsData>(text);
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		CheckAnnouncement();
	}

	private void OnLoadAnnouncementDataFinish()
	{
		if (m_LocalAnnouncementData != null && m_LocalAnnouncementData.announcements.Count > 0)
		{
			CreateTags();
		}
	}

	private void CreateTags()
	{
		m_TagToggles.Clear();
		ClearChildren(tagParent);
		for (int i = 0; i < m_LocalAnnouncementData.announcements.Count; i++)
		{
			Announcement announcement = m_LocalAnnouncementData.announcements[i];
			GameObject obj = UnityEngine.Object.Instantiate(tagItemTemplate);
			obj.GetComponent<GameAnnounceTagItem>().SetTag(announcement.tag, bReddPoint: false);
			obj.transform.SetParent(tagParent);
			obj.transform.localScale = Vector3.one;
			obj.transform.localPosition = Vector3.zero;
			obj.SetActive(value: true);
			Toggle component = obj.GetComponent<Toggle>();
			if (!(component == null))
			{
				m_TagToggles.Add(component);
				component.onValueChanged.AddListener(OnTagChanged);
			}
			GameObject obj2 = UnityEngine.Object.Instantiate(tagLineTemplate);
			obj2.transform.SetParent(tagParent);
			obj2.transform.localScale = Vector3.one;
			obj2.transform.localPosition = Vector3.zero;
			obj2.SetActive(value: true);
		}
		if (m_ActivityNewsData != null && m_ActivityNewsData.activity.Count > 0)
		{
			GameObject obj3 = UnityEngine.Object.Instantiate(tagItemTemplate);
			obj3.GetComponent<GameAnnounceTagItem>().SetTag(m_ActivityNewsData.tag, bReddPoint: true);
			obj3.transform.SetParent(tagParent);
			obj3.transform.localScale = Vector3.one;
			obj3.transform.localPosition = Vector3.zero;
			obj3.SetActive(value: true);
			Toggle component2 = obj3.GetComponent<Toggle>();
			if (!(component2 == null))
			{
				m_TagToggles.Add(component2);
				component2.onValueChanged.AddListener(OnTagChanged);
			}
		}
		StartCoroutine(SelectFirst(m_TagToggles));
	}

	private IEnumerator SelectFirst(List<Toggle> toggles)
	{
		yield return null;
		if (toggles.Count > 0)
		{
			toggles[0].isOn = true;
		}
	}

	private void OnTagChanged(bool isOn)
	{
		for (int i = 0; i < m_TagToggles.Count; i++)
		{
			if (m_TagToggles[i].isOn)
			{
				selectedTagIndex = i;
				CreateTitles();
			}
		}
	}

	private void CreateTitles()
	{
		m_TitleToggles.Clear();
		ClearChildren(titleParent);
		if (selectedTagIndex < m_LocalAnnouncementData.announcements.Count)
		{
			Announcement announcement = m_LocalAnnouncementData.announcements[selectedTagIndex];
			for (int i = 0; i < announcement.announces.Count; i++)
			{
				AnnouncementItem announcementItem = announcement.announces[i];
				GameObject obj = UnityEngine.Object.Instantiate(titleItemTemplate);
				obj.GetComponent<GameAnnounceTitleItem>().SetTitle(announcementItem.title);
				obj.transform.SetParent(titleParent);
				obj.transform.localScale = Vector3.one;
				obj.transform.localPosition = Vector3.zero;
				obj.SetActive(value: true);
				Toggle component = obj.GetComponent<Toggle>();
				if (component != null)
				{
					m_TitleToggles.Add(component);
					component.onValueChanged.AddListener(OnTitleChanged);
				}
			}
		}
		else if (selectedTagIndex - m_LocalAnnouncementData.announcements.Count < m_ActivityNewsData.activity.Count)
		{
			for (int j = 0; j < m_ActivityNewsData.activity.Count; j++)
			{
				ActivityNewsItem activityNewsItem = m_ActivityNewsData.activity[j];
				GameObject obj2 = UnityEngine.Object.Instantiate(titleItemTemplate);
				obj2.GetComponent<GameAnnounceTitleItem>().SetTitle(activityNewsItem.title);
				obj2.transform.SetParent(titleParent);
				obj2.transform.localScale = Vector3.one;
				obj2.transform.localPosition = Vector3.zero;
				obj2.SetActive(value: true);
				Toggle component2 = obj2.GetComponent<Toggle>();
				if (component2 != null)
				{
					m_TitleToggles.Add(component2);
					component2.onValueChanged.AddListener(OnActivityTitleChanged);
				}
			}
		}
		StartCoroutine(SelectFirst(m_TitleToggles));
	}

	private void OnTitleChanged(bool isOn)
	{
		for (int i = 0; i < m_TitleToggles.Count; i++)
		{
			if (m_TitleToggles[i].isOn)
			{
				selectedTitleIndex = i;
				CreateContents();
			}
		}
	}

	private void CreateContents()
	{
		ClearChildren(contentParent);
		foreach (string imgUrl in m_LocalAnnouncementData.announcements[selectedTagIndex].announces[selectedTitleIndex].imgUrls)
		{
			GameObject obj = UnityEngine.Object.Instantiate(contentRawImageTemplate);
			obj.transform.SetParent(contentParent);
			obj.transform.localScale = Vector3.one;
			obj.transform.localPosition = Vector3.zero;
			obj.SetActive(value: true);
			GameAnnounceRawImageItem component = obj.GetComponent<GameAnnounceRawImageItem>();
			string textureUrl = imgUrl;
			if (!m_bSaveTexture)
			{
				int num = imgUrl.LastIndexOf("/");
				textureUrl = string.Concat(str2: imgUrl.Substring(num + 1, imgUrl.Length - num - 1), str0: Application.persistentDataPath, str1: "/AnnouncementRes/");
			}
			component.SetRawImage(textureUrl, m_bSaveTexture);
		}
	}

	private void OnActivityTitleChanged(bool isOn)
	{
		for (int i = 0; i < m_TitleToggles.Count; i++)
		{
			if (m_TitleToggles[i].isOn)
			{
				CreateActivityContents(i);
			}
		}
	}

	private void CreateActivityContents(int index)
	{
		ClearChildren(contentParent);
		ActivityNewsItem activityNewsItem = m_ActivityNewsData.activity[index];
		for (int i = 0; i < activityNewsItem.urls.Count; i++)
		{
			ActivityItemData data = activityNewsItem.urls[i];
			GameObject obj = UnityEngine.Object.Instantiate(activityItemTemplate);
			GameActivityItem component = obj.GetComponent<GameActivityItem>();
			obj.transform.SetParent(contentParent);
			obj.transform.localScale = Vector3.one;
			obj.transform.localPosition = Vector3.zero;
			obj.SetActive(value: true);
			component.SetData(data);
		}
	}

	private IEnumerator TitleScrollRectArrow()
	{
		m_TitleScrollRectDownArrow.gameObject.SetActive(m_TitleScrollRect.verticalNormalizedPosition > 0f);
		m_TitleScrollRectUpArrow.gameObject.SetActive(m_TitleScrollRect.verticalNormalizedPosition < 1f);
		yield return null;
		while (true)
		{
			m_TitleScrollRectDownArrow.gameObject.SetActive(m_TitleScrollRect.verticalNormalizedPosition > 0f);
			m_TitleScrollRectUpArrow.gameObject.SetActive(m_TitleScrollRect.verticalNormalizedPosition < 1f);
			yield return new WaitForSecondsRealtime(1f);
		}
	}
}
