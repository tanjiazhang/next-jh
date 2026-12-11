using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialView : Form
{
	public RectTransform PanelRect;

	public Button closeBtn;

	public Button lastPageBtn;

	public Button nextPageBtn;

	public GameObject pageItemTemplate;

	public RectTransform pagesPanel;

	public TextMeshProUGUI title;

	public TextMeshProUGUI description;

	public Image imageContent;

	public VideoPlayer videoContent;

	private int m_YingDaoPrototypeId;

	private List<YingDaoPrototype> m_YingDaoPrototypeList = new List<YingDaoPrototype>();

	private int m_currentPageIndex;

	private YingDaoPrototype m_CurrentYingDaoPrototype;

	private float m_DisplayDuration = 2f;

	private List<VideoClip> m_VideoClipCache;

	private Coroutine m_DisplayDurationCoroutine;

	private Coroutine m_LoadVideoCoroutine;

	protected override void Awake()
	{
		if (closeBtn != null)
		{
			closeBtn.onClick.AddListener(delegate
			{
				SafeClose();
			});
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("closeBtn is null!  Expect: not null");
		}
		if (lastPageBtn != null)
		{
			lastPageBtn.onClick.AddListener(delegate
			{
				m_currentPageIndex--;
				TriggerToggle(m_currentPageIndex);
			});
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("lastPageBtn is null!  Expect: not null");
		}
		if (nextPageBtn != null)
		{
			nextPageBtn.onClick.AddListener(delegate
			{
				m_currentPageIndex++;
				TriggerToggle(m_currentPageIndex);
			});
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("nextPageBtn is null!  Expect: not null");
		}
	}

	private new void Start()
	{
		if (m_YingDaoPrototypeList.Count > 0)
		{
			TriggerToggle(0);
		}
	}

	private new void OnEnable()
	{
		WorldManager.Instance.FreezeTime();
	}

	private new void OnDisable()
	{
		WorldManager.Instance.UnFreezeTime();
		StopAllCoroutines();
		m_DisplayDurationCoroutine = null;
		RawImage component = videoContent.gameObject.GetComponent<RawImage>();
		if (component.texture != null)
		{
			(component.texture as RenderTexture).Release();
		}
	}

	private void OnDestroy()
	{
		videoContent.clip = null;
		if (m_VideoClipCache != null && m_VideoClipCache.Count > 0)
		{
			foreach (VideoClip item in m_VideoClipCache)
			{
				if (item != null)
				{
					Resources.UnloadAsset(item);
				}
			}
		}
		RawImage component = videoContent.gameObject.GetComponent<RawImage>();
		if (component.texture != null)
		{
			(component.texture as RenderTexture).Release();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_TUTORIAL;
	}

	private void Reset()
	{
		m_YingDaoPrototypeId = 0;
		m_YingDaoPrototypeList.Clear();
		for (int i = 0; i < pagesPanel.childCount; i++)
		{
			Object.Destroy(pagesPanel.GetChild(i).gameObject);
		}
		m_currentPageIndex = 0;
		m_CurrentYingDaoPrototype = null;
	}

	public void ShowTutorial(int id)
	{
		if (id == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("yingdao_prototype table id is 0.  Expect: not 0.");
			}
			return;
		}
		Reset();
		m_YingDaoPrototypeId = (AppGame.Instance.m_MobileTest ? (100 + id) : id);
		YingDaoPrototype value;
		while (YingDaoPrototype.mTemplateList.TryGetValue(m_YingDaoPrototypeId, out value))
		{
			m_YingDaoPrototypeList.Add(value);
			if (m_YingDaoPrototypeId == value.nextId || value.nextId == 0)
			{
				break;
			}
			m_YingDaoPrototypeId = value.nextId;
		}
		CreatePages();
		if (PanelRect != null)
		{
			PanelRect.localScale = (AppGame.Instance.m_MobileTest ? Vector3.one : (Vector3.one * 0.8f));
		}
	}

	private void ShowPage(int index)
	{
		if (m_YingDaoPrototypeList.Count == 0)
		{
			return;
		}
		m_currentPageIndex = index % m_YingDaoPrototypeList.Count;
		m_CurrentYingDaoPrototype = m_YingDaoPrototypeList[index];
		m_DisplayDuration = m_CurrentYingDaoPrototype.showTime;
		if (m_DisplayDurationCoroutine != null)
		{
			StopCoroutine(m_DisplayDurationCoroutine);
		}
		m_DisplayDurationCoroutine = StartCoroutine(CoroutineForDisplayDuration());
		title.SetLocalText(m_CurrentYingDaoPrototype.GetDesStr());
		description.SetLocalText(Stringlang.GetStr(m_CurrentYingDaoPrototype.des2));
		imageContent.gameObject.SetActive(value: false);
		videoContent.gameObject.SetActive(value: false);
		if (m_CurrentYingDaoPrototype.spritePath.Contains(".mp4"))
		{
			RawImage component = videoContent.gameObject.GetComponent<RawImage>();
			if (component.texture == null)
			{
				RenderTexture renderTexture = new RenderTexture((int)component.rectTransform.rect.width, (int)component.rectTransform.rect.height, 0);
				renderTexture.name = "log";
				component.texture = renderTexture;
				videoContent.targetTexture = renderTexture;
			}
			videoContent.gameObject.SetActive(value: true);
			if (m_LoadVideoCoroutine != null)
			{
				StopCoroutine(m_LoadVideoCoroutine);
				m_LoadVideoCoroutine = null;
			}
			m_LoadVideoCoroutine = StartCoroutine(CoroutineForLoadVideo(m_CurrentYingDaoPrototype.spritePath));
		}
		else
		{
			imageContent.gameObject.SetActive(value: true);
			imageContent.sprite = Tools.GetIconSprite(IconType.IT_YingDao, m_CurrentYingDaoPrototype.spritePath);
		}
		lastPageBtn.SetActivate(m_YingDaoPrototypeList.Count > 1);
		nextPageBtn.SetActivate(m_YingDaoPrototypeList.Count > 1);
		pagesPanel.SetActivate(m_YingDaoPrototypeList.Count > 1);
	}

	private void CreatePages()
	{
		if (m_YingDaoPrototypeList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_YingDaoPrototypeList.Count; i++)
		{
			GameObject obj = Object.Instantiate(pageItemTemplate);
			obj.transform.SetParent(pagesPanel);
			obj.transform.localScale = Vector3.one;
			obj.transform.localPosition = Vector3.zero;
			obj.SetActive(value: true);
			Toggle component = obj.GetComponent<Toggle>();
			int index = i;
			component.onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					ShowPage(index);
				}
			});
		}
		TriggerToggle(0);
	}

	private void TriggerToggle(int index)
	{
		if (m_YingDaoPrototypeList.Count != 0)
		{
			m_currentPageIndex %= m_YingDaoPrototypeList.Count;
			if (m_YingDaoPrototypeList.Count == 1)
			{
				ShowPage(0);
			}
			else
			{
				pagesPanel.GetChild(m_currentPageIndex).GetComponent<Toggle>().isOn = true;
			}
		}
	}

	private IEnumerator CoroutineForDisplayDuration()
	{
		yield return new WaitForSecondsRealtime(m_DisplayDuration);
		SafeClose();
	}

	private IEnumerator CoroutineForLoadVideo(string videoName)
	{
		AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Gui/gui");
		VideoClip videoClip;
		if (loadedBundle == null)
		{
			videoName = videoName.Replace(".mp4", string.Empty);
			ResourceRequest request = Resources.LoadAsync("Prefab/UISprite/UI_YingDao/" + videoName);
			while (!request.isDone)
			{
				yield return null;
			}
			videoClip = request.asset as VideoClip;
		}
		else
		{
			AssetBundleRequest request2 = loadedBundle.LoadAssetAsync<VideoClip>(videoName);
			while (!request2.isDone)
			{
				yield return null;
			}
			videoClip = request2.asset as VideoClip;
		}
		if (m_VideoClipCache == null)
		{
			m_VideoClipCache = new List<VideoClip>();
		}
		if (!m_VideoClipCache.Contains(videoClip))
		{
			m_VideoClipCache.Add(videoClip);
		}
		videoContent.clip = videoClip;
		if (videoClip == null)
		{
			Debuger.LogError("name=" + videoName + "的音源片段不存在!!!");
		}
		if (AppGame.Instance.m_MobileTest)
		{
			float num = (float)videoClip.width / (float)videoClip.height;
			RectTransform component = videoContent.transform.parent.GetComponent<RectTransform>();
			Rect rect = component.rect;
			rect.width = rect.height * num;
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rect.width);
		}
	}
}
