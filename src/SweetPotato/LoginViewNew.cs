using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cinemachine;
using DG.Tweening;
using Excalibur;
using LitJson;
using ModSpace;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SweetPotato;

public class LoginViewNew : Form
{
	public static LoginViewNew Instance;

	public static bool m_IsInLoginView;

	public Button announcement;

	public Button activity;

	public Button m_18Button;

	public RectTransform denglu1;

	public RectTransform denglu2;

	public RectTransform zuoxiajiao;

	public RectTransform zhezhao;

	public Image reyianniu;

	public TextMeshProUGUI reyianniuText;

	public RectTransform banbenBg;

	public TextMeshProUGUI banbentext;

	public RectTransform mTapLogin;

	public Button btn_ExitTapTap;

	private Button m_TapLoginBtn;

	public Button langauageBtn;

	public LanguageUI languageUI;

	private RectTransform m_TapLoginMask;

	public List<RectTransform> buttons = new List<RectTransform>();

	private Dictionary<RectTransform, Vector2> buttonsOriginPos = new Dictionary<RectTransform, Vector2>();
	private RectTransform m_ContinueButton;

	private CanvasGroup denglu1CG;

	private CanvasGroup denglu2CG;

	private bool m_renyianniuClicked;

	private bool m_IsLoadClecked;

	public static CinemachineVirtualCamera loadVirtualCamera;

	public RawImage rawImage;

	public VideoPlayer videoPlayer;

	private GameObject m_PreLoad_newgameplayercamera;

	private RenderTexture renderTexture;

	public bool firstEnter;

	private bool isPlayeringForward = true;

	private double startTime;

	private bool hasTapTapLogin;

	protected override void Awake()
	{
		Instance = this;
		if (mTapLogin != null)
		{
			mTapLogin.localScale = Vector3.one;
			RectTransform rectTransform = mTapLogin;
			if ((object)rectTransform != null)
			{
				rectTransform.SetActivate(active: false);
			}
			m_TapLoginBtn = mTapLogin.Find("LoginButton").GetComponent<Button>();
			Button tapLoginBtn = m_TapLoginBtn;
			if ((object)tapLoginBtn != null)
			{
				tapLoginBtn.SetActivate(active: false);
			}
			m_TapLoginMask = mTapLogin.Find("Mask").GetComponent<RectTransform>();
			RectTransform tapLoginMask = m_TapLoginMask;
			if ((object)tapLoginMask != null)
			{
				tapLoginMask.SetActivate(active: false);
			}
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			langauageBtn.SetActivate(active: true);
		}
		else
		{
			langauageBtn.SetActivate(active: false);
		}
		languageUI.SetActivate(active: false);
		if (langauageBtn != null)
		{
			langauageBtn.onClick.AddListener(delegate
			{
				languageUI.SetActivate(active: true);
			});
		}
		JHTapSDK tapSDKInstance = JHTapSDK.Instance;
		m_TapLoginBtn?.onClick.AddListener(delegate
		{
			tapSDKInstance?.OnClickLogin();
		});
		Button button = btn_ExitTapTap;
		if ((object)button != null)
		{
			button.SetActivate(active: true);
		}
		btn_ExitTapTap?.onClick.AddListener(delegate
		{
			tapSDKInstance?.OnClickExit();
			mTapLogin.SetActivate(active: true);
		});
		Button button2 = btn_ExitTapTap;
		if ((object)button2 != null)
		{
			button2.SetActivate(active: false);
		}
		base.Awake();
		PreLoadResources();
		m_IsInLoginView = true;
		buttons[7].SetActivate(!AppGame.Instance.m_MobileTest);
		denglu1.SetActivate(active: true);
		denglu2.SetActivate(active: false);
		denglu1CG = denglu1.GetOrAddComponent<CanvasGroup>();
		denglu1CG.alpha = 0f;
		zhezhao.GetOrAddComponent<CanvasGroup>().alpha = 0f;
		denglu2CG = denglu2.GetOrAddComponent<CanvasGroup>();
		m_renyianniuClicked = false;
		VerticalLayoutGroup component = buttons.First().parent.transform.GetComponent<VerticalLayoutGroup>();
		component.enabled = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(component.GetComponent<RectTransform>());
		component.enabled = false;
		if (AppGame.Instance.m_MobileTest)
		{
			renderTexture = new RenderTexture((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height, 0);
			renderTexture.name = "log";
			rawImage.texture = renderTexture;
			videoPlayer.targetTexture = renderTexture;
			StartCoroutine(LoadVideo("login"));
		}
		foreach (RectTransform rect in buttons)
		{
			int index = buttons.IndexOf(rect);
			Image image = rect.FindChildCustom<Image>("Image");
			image.raycastTarget = false;
			image.color = new Color(1f, 1f, 1f, 0f);
			Image unselect = rect.FindChildCustom<Image>("unselect");
			Image select = rect.FindChildCustom<Image>("select");
			unselect.SetActivate(active: true);
			select.SetActivate(active: false);
			Transform sfx = null;
			if (image.transform.childCount > 0)
			{
				sfx = image.transform.GetChild(0);
			}
			sfx.SetActivate(active: false);
			TextMeshProUGUI btnname = rect.FindChildCustom<TextMeshProUGUI>("btnname");
			float originFontsize = btnname.fontSize;
			PointerInOutClickComponnet orAddComponent = rect.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseClick = delegate
			{
				OnButtonClick(index, rect);
			};
			buttonsOriginPos[rect] = rect.anchoredPosition;
			if (index == 4 && AppGame.Instance.m_MobileTest)
			{
				continue;
			}
			orAddComponent.On_MouseIn = delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				btnname.fontSize = 50f;
				if (AppGame.Instance.m_MobileTest && ColorUtility.TryParseHtmlString("#fff2ce", out var color))
				{
					btnname.color = color;
				}
				image.color = new Color(1f, 1f, 1f, 1f);
				unselect.SetActivate(active: false);
				select.SetActivate(active: true);
				sfx.SetActivate(active: true);
				if (sfx != null)
				{
					ParticleSystemRenderer[] componentsInChildren = sfx.transform.GetComponentsInChildren<ParticleSystemRenderer>();
					if (componentsInChildren != null)
					{
						ParticleSystemRenderer[] array = componentsInChildren;
						for (int i = 0; i < array.Length; i++)
						{
							array[i].sortingOrder = base.Depth + 1;
						}
					}
				}
			};
			orAddComponent.On_MouseOut = delegate
			{
				btnname.fontSize = originFontsize;
				if (AppGame.Instance.m_MobileTest && ColorUtility.TryParseHtmlString("#adaeb0", out var color))
				{
					btnname.color = color;
				}
				image.color = new Color(1f, 1f, 1f, 0f);
				unselect.SetActivate(active: true);
				select.SetActivate(active: false);
				sfx.SetActivate(active: false);
			};
		}
		SetupContinueGameButton();
		StartCoroutine(WaitLoadingFinish());
		AppGame.Instance.m_LockCameraView = false;
		WorldManager.Instance.ShowOrHideCursor(show: true, checkCameraLock: false);
		banbentext.SetLocalText(1172, ComString.curversion, Application.version + "(" + Tools.gameVersion + ") " + CustomVersion.Text);
		AppGame.Instance.CheckDlc();
		if (WorldManager.Instance != null)
		{
			WorldManager.Instance.SetFixTod(13f);
		}
		announcement.onClick.AddListener(delegate
		{
			if (!AppGame.IsLowMemoryIphone() && !AppGame.IsIOSTiShen)
			{
				MainUILayer.Instance.PushForm("GameAnnouncementView");
			}
		});
		if (activity != null)
		{
			activity.onClick.AddListener(delegate
			{
				MainUILayer.Instance.PushForm("ActivityView");
			});
		}
	}

	private IEnumerator LoadVideo(string name)
	{
		AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Gui/gui");
		VideoClip clip;
		if (loadedBundle == null)
		{
			name = name.Replace(".mp4", string.Empty);
			ResourceRequest request = Resources.LoadAsync("Prefab/UISprite/UI_YingDao/" + name);
			while (!request.isDone)
			{
				yield return null;
			}
			clip = request.asset as VideoClip;
		}
		else
		{
			AssetBundleRequest request2 = loadedBundle.LoadAssetAsync<VideoClip>(name);
			while (!request2.isDone)
			{
				yield return null;
			}
			clip = request2.asset as VideoClip;
		}
		videoPlayer.clip = clip;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type != MPETypes.CloseAnnounce)
		{
			return true;
		}
		if (firstEnter)
		{
			MainUILayer.Instance.PushForm("ActivityView");
		}
		firstEnter = false;
		return true;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	public void SetTapLoginVisibility(bool bBtnVisible, bool bMaskVisible)
	{
		Button tapLoginBtn = m_TapLoginBtn;
		if ((object)tapLoginBtn != null)
		{
			tapLoginBtn.SetActivate(bBtnVisible);
		}
		RectTransform tapLoginMask = m_TapLoginMask;
		if ((object)tapLoginMask != null)
		{
			tapLoginMask.SetActivate(bMaskVisible);
		}
		RectTransform rectTransform = mTapLogin;
		if ((object)rectTransform != null)
		{
			rectTransform.SetActivate(bBtnVisible || bMaskVisible);
		}
	}

	private void PreLoadResources()
	{
		m_PreLoad_newgameplayercamera = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/newgameplayercamera.prefab");
	}

	private IEnumerator WaitLoadingFinish()
	{
		while (FormManager.Instance.GetForm(FormType.FORM_TYPE_LOADING) != null)
		{
			yield return null;
		}
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_MeshComponent.SetObjectActive(state: false);
			PlayerController.Instance.m_AllowPlayerAction = false;
		}
		while (FormManager.Instance.GetForm(FormType.FORM_TYPE_SIGN) != null)
		{
			yield return null;
		}
		CanvasGroup zhezhaoCG = zhezhao.GetOrAddComponent<CanvasGroup>();
		zhezhaoCG.alpha = 0f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(1f)
			.Append(DOTween.To(() => denglu1CG.alpha, delegate(float v)
			{
				denglu1CG.alpha = v;
			}, 1f, 1f))
			.Join(DOTween.To(() => zhezhaoCG.alpha, delegate(float v)
			{
				zhezhaoCG.alpha = v;
			}, 1f, 1f))
			.AppendCallback(delegate
			{
				StartCoroutine(BreathRenyianniu());
			});
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (AppGame.Instance.openBgm)
		{
			if (AppGame.Instance.isJingjianghu == 0)
			{
				AudioController.PlayMusic("jingjianghu");
			}
			else
			{
				AudioController.PlayMusic("xiayizhanjianghu");
			}
		}
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
		if (AppGame.Instance.m_bfcm != 0 && !GameSaving.Instance.m_bShiMing)
		{
			MainUILayer.Instance.PushForm("SignView");
		}
		Selectable.Pop(m_SelectablePanel);
		if (GameSaving.Instance.defaultShowAnnounce)
		{
			if (!AppGame.IsLowMemoryIphone() && !AppGame.IsIOSTiShen)
			{
				MainUILayer.Instance.PushForm("GameAnnouncementView");
			}
			firstEnter = true;
		}
		AppGame.Instance.UseNewJingMaiSystem = false;
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
		if (m_IsLoadClecked)
		{
			LoadComplete.SetLoginVirtulCamera(enable: false);
			PlayerController.Instance?.m_MeshComponent.SetObjectActive(state: false);
		}
		Instance = null;
		m_IsInLoginView = false;
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AllowPlayerAction = true;
		}
		if (renderTexture != null)
		{
			renderTexture.Release();
			renderTexture = null;
		}
	}

	private void OnDestroy()
	{
		CommonTipView.NoCreateInstance?.ShowOrHideMusicToggle(show: false);
		CommonTipView.NoCreateInstance?.SwitchMusicToggle(isJingjianghu: false);
		m_IsInLoginView = false;
		if (videoPlayer != null && videoPlayer.clip != null)
		{
			Resources.UnloadAsset(videoPlayer.clip);
			videoPlayer.clip = null;
		}
	}

	private void SetupContinueGameButton()
	{
		if (buttons.Count < 2 || buttons[0] == null || buttons[1] == null)
		{
			return;
		}
		string autoSlot = GameSaving.GetAutoSlotPath();
		if (!File.Exists(autoSlot) || !File.Exists(autoSlot + ".json"))
		{
			return;
		}
		RectTransform continueBtn = (buttons.Count > 9 && buttons[9] != null && buttons[9].parent == buttons[0].parent) ? buttons[9] : null;
		if (continueBtn == null)
		{
			continueBtn = UnityEngine.Object.Instantiate(buttons[0], buttons[0].parent);
			continueBtn.name = "ContinueGameButton";
			buttons.Add(continueBtn);
			buttonsOriginPos[continueBtn] = continueBtn.anchoredPosition;
		}
		m_ContinueButton = continueBtn;
		Vector2 step = buttonsOriginPos[buttons[0]] - buttonsOriginPos[buttons[1]];
		if (Mathf.Abs(step.y) < 1f)
		{
			return;
		}
		Vector2 top = buttonsOriginPos[buttons[0]];
		foreach (RectTransform button in buttons)
		{
			if (button == null || button == continueBtn)
			{
				continue;
			}
			if (buttonsOriginPos.ContainsKey(button))
			{
				buttonsOriginPos[button] -= step;
			}
			button.anchoredPosition -= step;
		}
		continueBtn.SetActivate(true);
		continueBtn.anchoredPosition = top;
		buttonsOriginPos[continueBtn] = continueBtn.anchoredPosition;
		SetContinueButtonText(continueBtn.FindChildCustom<TextMeshProUGUI>("btnname"));
		Image unselect = continueBtn.FindChildCustom<Image>("unselect");
		if (unselect != null)
		{
			SetContinueButtonText(unselect.transform.FindChildCustom<TextMeshProUGUI>());
		}
		Image select = continueBtn.FindChildCustom<Image>("select");
		if (select != null)
		{
			SetContinueButtonText(select.transform.FindChildCustom<TextMeshProUGUI>());
		}
		PointerInOutClickComponnet com = continueBtn.GetComponent<PointerInOutClickComponnet>();
		if (com != null)
		{
			com.On_MouseClick = delegate { OnContinueGameClick(); };
		}
		Image hoverImage = continueBtn.FindChildCustom<Image>("Image");
		Image hoverUnselect = continueBtn.FindChildCustom<Image>("unselect");
		Image hoverSelect = continueBtn.FindChildCustom<Image>("select");
		Transform hoverSfx = (hoverImage != null && hoverImage.transform.childCount > 0) ? hoverImage.transform.GetChild(0) : null;
		TextMeshProUGUI hoverName = continueBtn.FindChildCustom<TextMeshProUGUI>("btnname");
		float hoverFontSize = (hoverName != null) ? hoverName.fontSize : 40f;
		if (com != null && hoverImage != null)
		{
			com.On_MouseIn = delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				if (hoverName != null)
				{
					hoverName.fontSize = 50f;
				}
				hoverImage.color = new Color(1f, 1f, 1f, 1f);
				if (hoverUnselect != null)
				{
					hoverUnselect.SetActivate(active: false);
				}
				if (hoverSelect != null)
				{
					hoverSelect.SetActivate(active: true);
				}
				if (hoverSfx != null)
				{
					hoverSfx.SetActivate(active: true);
					ParticleSystemRenderer[] renderers = hoverSfx.transform.GetComponentsInChildren<ParticleSystemRenderer>();
					if (renderers != null)
					{
						for (int i = 0; i < renderers.Length; i++)
						{
							renderers[i].sortingOrder = base.Depth + 1;
						}
					}
				}
			};
			com.On_MouseOut = delegate
			{
				if (hoverName != null)
				{
					hoverName.fontSize = hoverFontSize;
				}
				hoverImage.color = new Color(1f, 1f, 1f, 0f);
				if (hoverUnselect != null)
				{
					hoverUnselect.SetActivate(active: true);
				}
				if (hoverSelect != null)
				{
					hoverSelect.SetActivate(active: false);
				}
				if (hoverSfx != null)
				{
					hoverSfx.SetActivate(active: false);
				}
			};
		}
	}

	private void SetContinueButtonText(TextMeshProUGUI label)
	{
		if (label == null)
		{
			return;
		}
		global::LocalText localText = label.GetComponent<global::LocalText>();
		if (localText != null)
		{
			localText.enabled = false;
		}
		label.text = "继续游戏";
	}

	private void OnContinueGameClick()
	{
		string path = GameSaving.GetAutoSlotPath();
		if (!File.Exists(path) || !File.Exists(path + ".json"))
		{
			return;
		}
		AudioController.PlayBtn("system_jiudehuiyi");
		m_IsLoadClecked = true;
		CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
		FileView.OnCreateRoleEvent?.Invoke();
		GameSaving.Instance.Load(path, null);
	}

	private void OnButtonClick(int index, RectTransform rect)
	{
		m_IsLoadClecked = false;
		rect.FindChildCustom<TextMeshProUGUI>("btnname").text.Trim();
		switch (index)
		{
		case 0:
			AudioController.PlayBtn("system_jinrujianghu");
			OnButtonNewGame();
			break;
		case 1:
			AudioController.PlayBtn("system_jiudehuiyi");
			(MainUILayer.Instance.PushForm("FileView") as FileView).Show(isLoad: true);
			m_IsLoadClecked = true;
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
			break;
		case 2:
			AudioController.PlayBtn("system_tongyongdj");
			(MainUILayer.Instance.PushForm("AchievementView") as AchievementView).OnOpen(isFromMainView: true);
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
			break;
		case 3:
			AudioController.PlayBtn("system_xitongshezhi");
			(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SETTINGVIEWNEW, "SettingViewNew") as SettingViewNew).HideXitongButtons();
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
			break;
		case 4:
			AudioController.PlayBtn("system_jiudehuiyi");
			MainUILayer.Instance.FindOrElsePushForm("ZhiZuoZuView");
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
			break;
		case 5:
			AudioController.PlayBtn("system_yintuijianghu");
			AppGame.Instance.RequestExitGame();
			break;
		case 9:
			AudioController.PlayBtn("system_tongyongdj");
			break;
		case 6:
			AudioController.PlayBtn("system_tongyongdj");
			MainUILayer.Instance.PushForm("DLCShowView");
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
			break;
		case 7:
		case 8:
			break;
		}
	}

	public void OnEnterModEditor()
	{
		base.gameObject.SetActivate(active: false);
		CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: false);
		if (MonoSingleton<FormMgr>.Instance == null)
		{
			AppGame.Instance.gameObject.AddComponent<FormMgr>();
		}
		MonoSingleton<FormMgr>.Instance.rootGo = MainUILayer.Instance.gameObject;
		if (MonoSingleton<CameraFreeController>.Instance == null)
		{
			CameraControllerNew.Instance.gameObject.AddComponent<CameraFreeController>();
		}
		MonoSingleton<CameraFreeController>.Instance.EnterFreeController();
		MonoSingleton<FormMgr>.Instance.CreateAndPushForm("ModelEnterView");
	}

	public void OnButtonNewGame()
	{
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_FILE_VIEW) != null)
		{
			(FormManager.Instance.GetForm(FormType.FORM_TYPE_FILE_VIEW) as FileView).OnClickClose();
		}
		if (!SafeClose())
		{
			Close();
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AllowPlayerAction = false;
		}
		if (AppGame.Instance.m_UseNewInstantiateViewNewNew)
		{
			MainUILayer.Instance.FindOrElsePushForm("InstantiateViewNewNewNew").Open();
			return;
		}
		MainUILayer.Instance.FindOrElsePushForm("InstantiateViewNew");
		GameObject gameObject = GameObject.Find("LoginOriginCamera");
		if (gameObject == null)
		{
			gameObject = new GameObject("LoginOriginCamera");
			gameObject.transform.position = Camera.main.transform.position;
			gameObject.transform.rotation = Camera.main.transform.rotation;
		}
		CinemachineVirtualCamera orAddComponent = gameObject.GetOrAddComponent<CinemachineVirtualCamera>();
		orAddComponent.enabled = true;
		orAddComponent.m_Lens.FieldOfView = 60f;
		CinemachineBrain orAddComponent2 = Camera.main.GetOrAddComponent<CinemachineBrain>();
		orAddComponent2.m_DefaultBlend.m_Time = 2f;
		orAddComponent2.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
		if (loadVirtualCamera == null)
		{
			loadVirtualCamera = UnityEngine.Object.Instantiate(m_PreLoad_newgameplayercamera).GetComponent<CinemachineVirtualCamera>();
			loadVirtualCamera.enabled = false;
		}
		AppGame.Instance.StartCoroutine(AsyncSetLoadVirtualCamera(orAddComponent));
	}

	private IEnumerator AsyncSetLoadVirtualCamera(CinemachineVirtualCamera cinemachineVirtualCamera)
	{
		yield return new WaitForEndOfFrame();
		loadVirtualCamera.name = "newgameplayercamera";
		loadVirtualCamera.enabled = true;
		loadVirtualCamera.Priority = cinemachineVirtualCamera.Priority + 1;
		yield return new WaitForSeconds(2f);
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
		}
		GameObject m_PreLoad_LoginUpDownSignalReciver = null;
		PlayableAsset m_PreLoad_LoginUpDown = null;
		yield return ResourceManager.Instance.LoadAssetBundle("Timeline/timeline", "Timeline/timeline", 0u, 0uL);
		yield return ResourceManager.Instance.AsyncLoadAsset("Timeline/timeline", "Timeline/Login/LoginUpDownSignalReciver", delegate(GameObject go)
		{
			m_PreLoad_LoginUpDownSignalReciver = go;
		});
		yield return ResourceManager.Instance.AsyncLoadAsset("Timeline/timeline", "Timeline/Login/LoginUpDown", delegate(PlayableAsset go)
		{
			m_PreLoad_LoginUpDown = go;
		});
		GameObject original = m_PreLoad_LoginUpDownSignalReciver;
		GameObject createdObjLoginUpDownSignalReciver = UnityEngine.Object.Instantiate(original);
		PlayableDirector playableDirector = PlayerController.Instance.GetOrAddComponent<PlayableDirector>();
		playableDirector.playableAsset = m_PreLoad_LoginUpDown;
		Animator meshAnimator = null;
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (output.streamName.Equals("PlayerControllerAnimator") && output.sourceObject is AnimationTrack)
			{
				Animator value = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).FirstOrDefault();
				playableDirector.SetGenericBinding(output.sourceObject, value);
			}
			for (int num = 1; num <= 3; num++)
			{
				if (output.streamName.Equals("PlayerControllerAnimator" + num) && output.sourceObject is AnimationTrack)
				{
					List<Animator> list = PlayerController.Instance.m_AnimationComponent.m_animators.Where((Animator e) => e != null).ToList();
					if (list.Count > num)
					{
						playableDirector.SetGenericBinding(output.sourceObject, list[num]);
					}
				}
			}
			if (output.streamName.Equals("PlayerControllerMesh") && output.sourceObject is AnimationTrack)
			{
				meshAnimator = PlayerController.Instance.m_MeshComponent.m_MeshObject.GetOrAddComponent<Animator>();
				playableDirector.SetGenericBinding(output.sourceObject, PlayerController.Instance.m_MeshComponent.m_MeshObject);
			}
			if (output.streamName.Equals("CustomSignalReciver") && output.sourceObject is SignalTrack)
			{
				PlayerController.Instance.GetOrAddComponent<MySignalScript>();
				playableDirector.SetGenericBinding(output.sourceObject, createdObjLoginUpDownSignalReciver);
			}
		}
		playableDirector.Play();
		playableDirector.stopped += delegate
		{
			if (playableDirector != null)
			{
				UnityEngine.Object.Destroy(playableDirector);
			}
			if (meshAnimator != null)
			{
				UnityEngine.Object.Destroy(meshAnimator);
			}
			if (createdObjLoginUpDownSignalReciver != null)
			{
				UnityEngine.Object.Destroy(createdObjLoginUpDownSignalReciver);
			}
			PlayerController.Instance?.SetInSightCombat(set: false);
			PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Timeline/timeline");
			if (loadedBundle != null)
			{
				loadedBundle.Unload(unloadAllLoadedObjects: true);
			}
		};
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("播放timeline跳下来");
		}
		yield return new WaitForSeconds(1f);
		m_IsInLoginView = false;
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_AllowPlayerAction = true;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("AsyncSetLoadVirtualCamera Finished 这不是报错");
		}
		MainUILayer.Instance.FindOrElsePushForm("InstantiateViewNew");
	}

	public static void SetLoadVirtualCameraEnabled(bool enable)
	{
		if (loadVirtualCamera != null)
		{
			loadVirtualCamera.enabled = enable;
		}
	}

	public static void HideNewGameVirtualCamera()
	{
		CinemachineBrain orAddComponent = Camera.main.GetOrAddComponent<CinemachineBrain>();
		orAddComponent.m_DefaultBlend.m_Time = 0.5f;
		orAddComponent.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
		GameObject gameObject = GameObject.Find("LoginOriginCamera");
		if (gameObject != null)
		{
			gameObject.SetActivate(active: false);
		}
		if (loadVirtualCamera != null)
		{
			loadVirtualCamera.SetActivate(active: false);
		}
	}

	protected override void Update()
	{
		base.Update();
		if ((mTapLogin == null || !mTapLogin.gameObject.activeSelf) && Input.anyKey && !m_renyianniuClicked)
		{
			AudioController.PlayBtn("system_tongyongdj");
			m_renyianniuClicked = true;
		}
		if (AppGame.Instance.m_IsTapTap && !hasTapTapLogin && (MySceneManager.Instance == null || !MySceneManager.Instance.IsLoading()) && JHTapSDK.Instance != null && !JHTapSDK.Instance.IsLogin)
		{
			hasTapTapLogin = true;
			RectTransform rectTransform = mTapLogin;
			if ((object)rectTransform != null)
			{
				rectTransform.SetActivate(active: true);
			}
			RectTransform tapLoginMask = m_TapLoginMask;
			if ((object)tapLoginMask != null)
			{
				tapLoginMask.SetActivate(active: true);
			}
			JHTapSDK.Instance.CheckLaunchedFromTapPC();
		}
	}

	private IEnumerator BreathRenyianniu()
	{
		Color color = reyianniu.color;
		while (!m_renyianniuClicked && !AppGame.Instance.m_MobileTest)
		{
			float a = (color.a = 1f * Mathf.Abs(Mathf.Sin(Time.time)));
			reyianniu.color = color;
			if (reyianniuText != null)
			{
				Color color2 = reyianniuText.color;
				color2.a = a;
				reyianniuText.color = color2;
			}
			yield return null;
		}
		CanvasGroup zuoxiajiaoCG = zuoxiajiao.GetOrAddComponent<CanvasGroup>();
		zuoxiajiaoCG.alpha = 0f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => denglu1CG.alpha, delegate(float v)
		{
			denglu1CG.alpha = v;
		}, 0f, 1f))
			.Append(DOTween.To(() => zuoxiajiaoCG.alpha, delegate(float v)
			{
				zuoxiajiaoCG.alpha = v;
			}, 1f, 1f));
		denglu2.SetActivate(active: true);
		denglu2CG.alpha = 1f;
		if (!AppGame.Instance.m_MobileTest)
		{
			foreach (RectTransform button in buttons)
			{
				if (button == m_ContinueButton)
				{
					continue;
				}
				button.anchoredPosition = buttonsOriginPos[button] + Vector2.left * 1000f;
			}
			yield return new WaitForSeconds(0.8f);
			foreach (RectTransform button2 in buttons)
			{
				if (button2 == m_ContinueButton)
				{
					continue;
				}
				button2.DOAnchorPos(buttonsOriginPos[button2], 0.3f);
				yield return new WaitForSeconds(0.1f);
			}
			if ((bool)m_SelectablePanel)
			{
				Selectable.Push(m_SelectablePanel);
			}
		}
		else
		{
			buttons[0].GetComponent<PointerInOutClickComponnet>().On_MouseIn?.Invoke(null);
			buttons[0].GetComponent<PointerInOutClickComponnet>().On_MouseOut = null;
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LOGIN_NEW;
	}

	public IEnumerator WaitActivateCodeData()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogError("开始获取激活码1");
		}
		yield return null;
		string text = "";
		WWWForm wWWForm = new WWWForm();
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		wWWForm.AddField("uid", text);
		wWWForm.AddField("time", $"{num}");
		string value = UploadFile.Encrypt(text + num + "digua").Substring(8, 16);
		wWWForm.AddField("token", value);
		WWW postData = new WWW(UploadFile.getActivateUrl, wWWForm);
		if (Debuger.EnableLog)
		{
			Debuger.LogError("开始获取激活码2" + UploadFile.getActivateUrl + text);
		}
		yield return postData;
		if (Debuger.EnableLog)
		{
			Debuger.LogError("激活码" + postData.text);
		}
		JsonData jsonData = JsonMapper.ToObject(postData.text);
		if (!jsonData.Keys.Contains("errcode"))
		{
			yield break;
		}
		switch ((int)jsonData["errcode"])
		{
		case 0:
		{
			UploadFile.m_ActivationCodeGetItems.Clear();
			if (!jsonData.ContainsKey("data"))
			{
				break;
			}
			JsonData jsonData2 = jsonData["data"];
			for (int i = 0; i < jsonData2.Count; i++)
			{
				if (!UploadFile.m_ActivationCodeGetItems.Contains(jsonData2[i].ToString()))
				{
					UploadFile.m_ActivationCodeGetItems.Add(jsonData2[i].ToString());
				}
			}
			try
			{
				foreach (string activationCodeGetItem in UploadFile.m_ActivationCodeGetItems)
				{
					string[] array = activationCodeGetItem.Split("&");
					for (int j = 0; j < array.Length; j++)
					{
						string[] array2 = array[j].Split("|");
						if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2) && ItemPrototype.GetItemPrototype(result) != null)
						{
							if (!UploadFile.m_ActivatedItemIds.ContainsKey(result))
							{
								UploadFile.m_ActivatedItemIds[result] = 0;
							}
							UploadFile.m_ActivatedItemIds[result] += result2;
						}
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			break;
		}
		default:
		{
			string text2 = "请求失败";
			if (jsonData.Keys.Contains("errinfo"))
			{
				_ = text2 + "：" + jsonData["errinfo"];
			}
			break;
		}
		case 1:
		case 6:
		case 100:
			break;
		}
		postData.Dispose();
	}
}
