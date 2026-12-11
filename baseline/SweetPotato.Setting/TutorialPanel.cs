using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SweetPotato.Setting;

public class TutorialPanel : SelectablePanel
{
	public TextMeshProUGUI txt_Title;

	public Image bg;

	public Image img;

	public VideoPlayer video;

	public Button btn_Last;

	public Button btn_Next;

	public TextMeshProUGUI txt_Page;

	public TextMeshProUGUI txt_Des;

	public MyToggleGroup toggleGroup;

	public Toggle toggle;

	private int m_Index;

	private List<int> m_SortList = new List<int>();

	private Coroutine co_LoadVideo;

	private List<VideoClip> m_VideoCache = new List<VideoClip>();

	private void OnEnable()
	{
		m_SortList.Clear();
		foreach (KeyValuePair<int, YingDaoPrototype> mTemplate in YingDaoPrototype.mTemplateList)
		{
			if (mTemplate.Key > 100 && AppGame.Instance.m_MobileTest)
			{
				m_SortList.Add(mTemplate.Key);
			}
			else if (mTemplate.Key < 100 && !AppGame.Instance.m_MobileTest)
			{
				m_SortList.Add(mTemplate.Key);
			}
		}
		if (AppGame.Instance.m_MobileTest)
		{
			for (int i = toggleGroup.transform.childCount; i < m_SortList.Count; i++)
			{
				Toggle obj = Object.Instantiate(toggle, toggleGroup.transform);
				int j = i;
				obj.name = $"tog_{j}";
				obj.onValueChanged.AddListener(delegate(bool isOn)
				{
					if (isOn)
					{
						m_Index = j;
						RefreshPanel();
					}
				});
			}
			for (int num = 0; num < toggleGroup.transform.childCount; num++)
			{
				Transform child = toggleGroup.transform.GetChild(num);
				if (num >= m_SortList.Count)
				{
					child.SetActivate(active: false);
					continue;
				}
				child.SetActivate(active: true);
				child.FindChildCustom<TextMeshProUGUI>().SetLocalText(YingDaoPrototype.mTemplateList[m_SortList[num]].GetDesStr());
			}
			StartCoroutine(SelectFirstToggleCoroutine());
		}
		else
		{
			m_Index = 0;
			RefreshPanel();
		}
	}

	private IEnumerator SelectFirstToggleCoroutine()
	{
		yield return new WaitForEndOfFrame();
		Canvas.ForceUpdateCanvases();
		if (toggleGroup.transform.childCount > 0)
		{
			Toggle component = toggleGroup.transform.GetChild(0).GetComponent<Toggle>();
			component.isOn = true;
			toggleGroup.NotifyToggleOn(component);
		}
	}

	private void Start()
	{
		btn_Last.onClick.RemoveAllListeners();
		btn_Last.onClick.AddListener(delegate
		{
			Btn_Switch(isNext: false);
		});
		btn_Next.onClick.RemoveAllListeners();
		btn_Next.onClick.AddListener(delegate
		{
			Btn_Switch(isNext: true);
		});
	}

	private void Update()
	{
		if (WorldManager.Instance.IsShouBingMode && WorldManager.Instance.m_PlayerInputAction.UI.enabled)
		{
			if (WorldManager.Instance.m_PlayerInputAction.UI.ToLeft.WasPerformedThisFrame())
			{
				btn_Last.onClick?.Invoke();
			}
			else if (WorldManager.Instance.m_PlayerInputAction.UI.ToRight.WasPerformedThisFrame())
			{
				btn_Next.onClick?.Invoke();
			}
		}
	}

	private void OnDisable()
	{
		if (co_LoadVideo != null)
		{
			StopCoroutine(co_LoadVideo);
		}
		co_LoadVideo = null;
		video.clip = null;
	}

	private void OnDestroy()
	{
		foreach (VideoClip item in m_VideoCache)
		{
			if (!(item == null))
			{
				Resources.UnloadAsset(item);
			}
		}
	}

	private void Btn_Switch(bool isNext)
	{
		if (isNext)
		{
			m_Index++;
		}
		else
		{
			m_Index--;
		}
		if (m_Index >= m_SortList.Count)
		{
			m_Index = 0;
		}
		if (m_Index < 0)
		{
			m_Index = m_SortList.Count - 1;
		}
		RefreshPanel();
	}

	private void RefreshPanel()
	{
		YingDaoPrototype yingDaoPrototype = YingDaoPrototype.mTemplateList[m_SortList[m_Index]];
		txt_Title.SetLocalText(yingDaoPrototype.GetDesStr());
		txt_Page.SetLocalText($"{m_Index + 1}/{m_SortList.Count}");
		txt_Des.SetLocalText(Stringlang.GetStr(yingDaoPrototype.des2));
		ShowContent(yingDaoPrototype.spritePath);
	}

	private void ShowContent(string name)
	{
		if (co_LoadVideo != null)
		{
			StopCoroutine(co_LoadVideo);
			co_LoadVideo = null;
		}
		bg.SetActivate(active: false);
		img.SetActivate(active: false);
		video.SetActivate(active: false);
		if (name.Contains(".mp4"))
		{
			video.SetActivate(active: true);
			co_LoadVideo = StartCoroutine(LoadVideo(name));
			return;
		}
		bg.SetActivate(active: true);
		img.SetActivate(active: true);
		string path = "Prefab/UISprite/UI_YingDao/提示-" + name;
		img.sprite = ResourceManager.Instance.GetSprite(path);
		img.SetNativeSize();
	}

	private IEnumerator LoadVideo(string name)
	{
		AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Gui/gui");
		VideoClip videoClip;
		if (loadedBundle == null)
		{
			name = name.Replace(".mp4", string.Empty);
			ResourceRequest request = Resources.LoadAsync("Prefab/UISprite/UI_YingDao/" + name);
			while (!request.isDone)
			{
				yield return null;
			}
			videoClip = request.asset as VideoClip;
		}
		else
		{
			AssetBundleRequest request2 = loadedBundle.LoadAssetAsync<VideoClip>(name);
			while (!request2.isDone)
			{
				yield return null;
			}
			videoClip = request2.asset as VideoClip;
		}
		if (!m_VideoCache.Contains(videoClip))
		{
			m_VideoCache.Add(videoClip);
		}
		video.clip = videoClip;
	}
}
