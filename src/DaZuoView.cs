using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DaZuoView : Form, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public RectTransform bgMask;

	public RectTransform maskk;

	public Button m_CloseBtn;

	public TMP_InputField m_YueText;

	public TMP_InputField m_RiText;

	public TMP_InputField m_ShiText;

	public RectTransform m_SelectYue;

	public RectTransform m_SelectRi;

	public RectTransform m_SelectShi;

	public Image m_ZhiZhengJinDu;

	public Image m_shizhengziimg;

	public RectTransform m_Zheng1;

	public RectTransform m_Zheng2;

	public Sprite m_ZiRiSprite;

	public Sprite m_ZiYueSprite;

	public Button m_NextBtn;

	public Button m_LastBtn;

	public Button m_KaiShiDaZuoBtn;

	public TextMeshProUGUI m_Finishtimetext;

	public RectTransform m_PlayerTip;

	private Vector2 m_PlayerTipOriginPos;

	private Sequence m_PlayerTipSeq;

	private RectTransform m_Panel;

	private Vector2 panelOriginPos;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private List<Toggle> toggles = new List<Toggle>();

	private List<XiaoxiItem> m_XiaoxiItems = new List<XiaoxiItem>();

	private int lastToggleOnIndex;

	private int m_Yue;

	private int m_Ri;

	private float m_Shi;

	private int m_SelectIndex;

	private float m_TempZheng1Angle;

	private CinemachineVirtualCamera loadVirtualCamera;

	private bool m_ShowPlayerTip;

	private double finishTime;

	private float m_CloseNeedAddTime;

	public int maxMonth = 12;

	public int maxDay = 30;

	public int maxHour = 12;

	private long npcId;

	public GameObject xiulianRoot;

	public Image img_MaxBg;

	public TextMeshProUGUI txt_Rewards;

	public TextMeshProUGUI txt_Time;

	public RectTransform center;

	public RectTransform right;

	public RectTransform sideBG;

	private DaZuoInfo info;

	public int m_XiuXingAddXiuWei;

	private TextMeshProUGUI[] days;

	private const float CameraMinGroundOffset = 0.35f;

	private bool m_PlayerSound;

	public RectTransform LimitContainer;

	private Vector3 m_DragStart;

	private new void OnEnable()
	{
		PlayerController.Instance.FinishMove();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.DaZuo);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.DaZuo);
	}

	protected override void Awake()
	{
		base.Awake();
		m_PlayerTipOriginPos = m_PlayerTip.anchoredPosition;
		m_Panel = base.transform.FindChildCustom<RectTransform>("panel");
		panelOriginPos = m_Panel.anchoredPosition;
		if (!AppGame.Instance.m_MobileTest)
		{
			m_Panel.anchoredPosition = panelOriginPos + Vector2.right * m_Panel.rect.width;
			doCloseAnim = false;
			CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
			bgMaskCanvasGroup.alpha = 0f;
			openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 1f, 0.25f))
				.Join(m_Panel.DOAnchorPos(panelOriginPos, 0.25f));
		}
		else
		{
			m_YueText.interactable = true;
			m_RiText.interactable = true;
			m_ShiText.interactable = true;
		}
		m_CloseBtn.onClick.AddListener(OnClickClose);
		m_YueText.onSelect.AddListener(OnSelectYue);
		m_RiText.onSelect.AddListener(OnSelectRi);
		m_ShiText.onSelect.AddListener(OnSelectShi);
		m_YueText.onEndEdit.AddListener(delegate
		{
			m_Yue = int.Parse(m_YueText.text);
			m_Yue = Mathf.Clamp(m_Yue, 0, maxMonth);
			RefreshYueRiShi();
		});
		m_RiText.onEndEdit.AddListener(delegate
		{
			m_Ri = int.Parse(m_RiText.text);
			m_Ri = Mathf.Clamp(m_Ri, 0, maxDay);
			RefreshYueRiShi();
		});
		m_ShiText.onEndEdit.AddListener(delegate
		{
			m_Shi = int.Parse(m_ShiText.text);
			m_Shi = Mathf.Clamp(m_Shi, 0f, maxHour);
			RefreshYueRiShi();
		});
		m_NextBtn.onClick.AddListener(SelectNext);
		m_LastBtn.onClick.AddListener(SelectLast);
		m_KaiShiDaZuoBtn.onClick.RemoveAllListeners();
		m_KaiShiDaZuoBtn.onClick.AddListener(OnKaiShiDaZuoBtnClick);
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView).HideMainView();
		m_PlayerTip.SetActivate(active: false);
		CinemachineVirtualCamera orAddComponent = Camera.main.GetOrAddComponent<CinemachineVirtualCamera>();
		orAddComponent.enabled = true;
		orAddComponent.m_Lens.FieldOfView = 60f;
		CinemachineBrain orAddComponent2 = Camera.main.GetOrAddComponent<CinemachineBrain>();
		orAddComponent.enabled = true;
		orAddComponent2.m_DefaultBlend.m_Time = 0.5f;
		loadVirtualCamera = PlayerController.Instance.transform.GetComponentInChildren<CinemachineVirtualCamera>();
		if (loadVirtualCamera == null)
		{
			loadVirtualCamera = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/dazuocamera.prefab"), PlayerController.Instance.transform).GetComponent<CinemachineVirtualCamera>();
			loadVirtualCamera.enabled = false;
		}
		xiulianRoot.SetActivate(active: false);
		days = m_shizhengziimg.GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true);
		if (AppGame.Instance.m_MobileTest)
		{
			center.SetActivate(active: true);
			right.SetActivate(active: true);
			sideBG.sizeDelta = new Vector2(Screen.width * 8 / 9, 0f);
			center.localPosition = Vector2.zero;
		}
		StartCoroutine(AsyncSetLoadVirtualCamera(orAddComponent));
	}

	public void OnSelectYue(string value)
	{
		m_SelectIndex = 0;
		ResetYueRiShi();
		RefreshYueRiShi();
	}

	public void OnSelectRi(string value)
	{
		m_SelectIndex = 1;
		ResetYueRiShi();
		RefreshYueRiShi();
	}

	public void OnSelectShi(string value)
	{
		m_SelectIndex = 2;
		ResetYueRiShi();
		RefreshYueRiShi();
	}

	public void SetInfo(long _npcId)
	{
		npcId = _npcId;
		info = DaZuoInfo.GetInfoById(npcId);
		if (info != null)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
			xiulianRoot.SetActivate(active: true);
			int num = Math.Clamp(info.max - npcEntity.m_DaZuoTime, 0, 99);
			string arg = num.ToString();
			if (info.timetype == 0)
			{
				maxMonth = num;
				img_MaxBg.fillAmount = (float)maxMonth / 12f;
				arg = LocalString.month;
			}
			else if (info.timetype == 1)
			{
				maxDay = num;
				img_MaxBg.fillAmount = (float)maxDay / 30f;
				arg = LocalString.day2;
			}
			else if (info.timetype == 1)
			{
				maxHour = num;
				img_MaxBg.fillAmount = (float)maxHour / 12f;
				arg = LocalString.day;
			}
			txt_Time.SetLocalText($"{LocalString.timeramain}<color=#4DD58D>{num}{arg}</color>");
			if (num <= 0)
			{
				txt_Time.SetLocalText($"{LocalString.xiuxingtime}{info.max}{arg}");
			}
			RefreshRewards(0);
			m_NextBtn.interactable = false;
			m_LastBtn.interactable = false;
			m_YueText.interactable = false;
			m_RiText.interactable = false;
			m_ShiText.interactable = false;
			SelectIndex(info.timetype);
		}
	}

	private int GetMaxNumber()
	{
		int result = 0;
		if (info.timetype == 0)
		{
			result = maxMonth;
		}
		else if (info.timetype == 1)
		{
			result = maxDay;
		}
		else if (info.timetype == 2)
		{
			result = maxDay;
		}
		return result;
	}

	private float GetAttriRatio()
	{
		int num = 0;
		int num2 = 100;
		SpellPrototype curXinFa = PlayerController.Instance.m_PlayerEntity.m_SpellManager.GetCurXinFa();
		if (curXinFa != null)
		{
			num = curXinFa.m_Quality + 1;
			switch ((PIANXIANG_STATE)curXinFa.pianxiang)
			{
			case PIANXIANG_STATE.PV_NULL:
				num2 = info.nil;
				break;
			case PIANXIANG_STATE.PV_YANG:
				num2 = info.yang;
				break;
			case PIANXIANG_STATE.PV_YIN:
				num2 = info.yin;
				break;
			case PIANXIANG_STATE.PV_ROU:
				num2 = info.rou;
				break;
			case PIANXIANG_STATE.PV_GANG:
				num2 = info.gang;
				break;
			case PIANXIANG_STATE.PV_DU:
				num2 = info.du;
				break;
			}
		}
		else
		{
			num2 = info.nil;
		}
		return (float)(1 + num) / 6f * ((float)num2 / 100f);
	}

	private void AddRewards(int number)
	{
		if (info == null)
		{
			return;
		}
		Dictionary<AttriType, int> dictionary = new Dictionary<AttriType, int>();
		string[] array = info.attri.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (Tools.IsStrAvailable(array[i]))
			{
				string[] array2 = array[i].Split('|');
				int.TryParse(array2[0], out var result);
				AttriType key = (AttriType)result;
				int.TryParse(array2[1], out var result2);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, result2);
				}
			}
		}
		foreach (KeyValuePair<AttriType, int> item in dictionary)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(item.Key, (int)((float)item.Value * ((float)number * 1f / (float)info.max) * GetAttriRatio()));
		}
	}

	public override bool ProcessEscKey()
	{
		if (!maskk.gameObject.activeSelf)
		{
			OnClickClose();
		}
		return true;
	}

	private void RefreshRewards(int number)
	{
		if (info == null)
		{
			return;
		}
		Dictionary<AttriType, int> dictionary = new Dictionary<AttriType, int>();
		string[] array = info.attri.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (Tools.IsStrAvailable(array[i]))
			{
				string[] array2 = array[i].Split('|');
				int.TryParse(array2[0], out var result);
				AttriType key = (AttriType)result;
				int.TryParse(array2[1], out var result2);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, result2);
				}
			}
		}
		string text = "";
		float num = 0f;
		if (info.timetype == 0)
		{
			num = Tools.mMouth;
		}
		else if (info.timetype == 1)
		{
			num = Tools.mDay;
		}
		else if (info.timetype == 2)
		{
			num = Tools.mHour;
		}
		float num2 = num * (float)number / 120f;
		m_XiuXingAddXiuWei = GetAddXiuWei(num2);
		text += $"<color=#CCA46C>{LocalString.attriName_xiuwei}</color> {m_XiuXingAddXiuWei}  ";
		foreach (KeyValuePair<AttriType, int> item in dictionary)
		{
			text += $"<color=#CCA46C>{LocalStringArray.m_AttrName[(int)item.Key]}</color> {(int)((float)item.Value * ((float)number * 1f / (float)info.max) * GetAttriRatio())}  ";
		}
		txt_Rewards.SetLocalText(text);
	}

	private int GetAddXiuWei(float finishTime)
	{
		int num = Mathf.FloorToInt(finishTime / WorldManager.Instance.m_PlayerEntity.m_GetXiuWeiInterval);
		int value = (int)PlayerController.Instance.GetXiuWei();
		PlayerController.Instance.GetAttriGainAdditionRand(69, ref value);
		return value * num;
	}

	private IEnumerator AsyncSetLoadVirtualCamera(CinemachineVirtualCamera cinemachineVirtualCamera)
	{
		yield return new WaitForEndOfFrame();
		loadVirtualCamera.name = "dazuocamera";
		loadVirtualCamera.enabled = true;
		loadVirtualCamera.m_Lens.FieldOfView = cinemachineVirtualCamera.m_Lens.FieldOfView;
		loadVirtualCamera.Priority = cinemachineVirtualCamera.Priority + 1;
		ClampLoadVirtualCameraHeight();
	}

	private void ClampLoadVirtualCameraHeight()
	{
		if (loadVirtualCamera == null || !loadVirtualCamera.enabled)
		{
			return;
		}
		loadVirtualCamera.transform.localPosition = new Vector3(-0.02f, 0.5f, 1.8f);
		Vector3 position = loadVirtualCamera.transform.position;
		if (Physics.Raycast(position + Vector3.up * 5f, Vector3.down, out var hitInfo, 30f, -5, QueryTriggerInteraction.Ignore))
		{
			float num = hitInfo.point.y + 0.35f;
			if (position.y < num)
			{
				position.y = num;
				loadVirtualCamera.transform.position = position;
			}
		}
	}

	private void OnKaiShiDaZuoBtnClick()
	{
		if (m_Yue == 0 && m_Ri == 0 && m_Shi == 0f)
		{
			return;
		}
		AudioController.PlayBtn("system_renwudian", mbOverlap: true);
		float num = 0f;
		int npcTime = 0;
		if (m_Yue > 0)
		{
			num = 20 * m_Yue / 12;
			npcTime = m_Yue;
		}
		else if (m_Ri > 0)
		{
			num = 20 * m_Ri / 30;
			npcTime = m_Ri;
		}
		else if (m_Shi > 0f)
		{
			num = 20f * m_Shi / 12f;
			npcTime = (int)m_Shi;
		}
		num = 5f;
		float addTime = (float)m_Yue * Tools.mMouth / 24f + (float)m_Ri * Tools.mDay / 24f + m_Shi * 2f * Tools.mHour / 24f;
		maskk.SetActivate(active: true);
		float zheng2Angle = GetZheng2Angle();
		if (AppGame.Instance.m_MobileTest)
		{
			center.SetActivate(active: true);
			right.SetActivate(active: false);
			sideBG.sizeDelta = new Vector2(Screen.width / 2, 0f);
		}
		PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("zhujuexiulian", "zhujuedazuo", 0.1f, 0.15f);
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(2f)
			.AppendCallback(delegate
			{
				m_PlayerSound = true;
				StartCoroutine(PlayZhiZhengSound());
				AudioController.PlayBtn("system_jiemikai", mbOverlap: true);
				m_ShowPlayerTip = true;
			})
			.Append(DOTween.To(() => m_ZhiZhengJinDu.fillAmount, delegate(float v)
			{
				m_ZhiZhengJinDu.fillAmount = v;
			}, 0f, num).SetEase(Ease.Linear))
			.Join(DOTween.To(() => zheng2Angle, delegate(float v)
			{
				m_Zheng2.rotation = Quaternion.Euler(0f, 0f, v);
			}, m_TempZheng1Angle, num).SetEase(Ease.Linear))
			.AppendCallback(delegate
			{
				m_PlayerSound = false;
				m_ShowPlayerTip = false;
				PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("zhujuedazuojieshu", "idle", 0.1f, 0.15f);
				ResetYueRiShi();
				RefreshYueRiShi();
				m_CloseNeedAddTime += addTime;
			})
			.AppendInterval(2f)
			.AppendCallback(delegate
			{
				maskk.SetActivate(active: false);
				if (AppGame.Instance.m_MobileTest)
				{
					center.SetActivate(active: true);
					right.SetActivate(active: true);
					sideBG.sizeDelta = new Vector2(Screen.width * 8 / 9, 0f);
				}
				CheckDaZuoNpcInfo(npcTime);
			});
	}

	private void CheckDaZuoNpcInfo(int time)
	{
		if (npcId != 0L)
		{
			(WorldManager.Instance.GetEntity(npcId) as NpcEntity).m_DaZuoTime += time;
			m_XiuXingAddXiuWei = GetAddXiuWei(m_CloseNeedAddTime);
			PlayerController.Instance.m_PlayerEntity.m_XiuXingAddXiuWei = PlayerController.Instance.m_PlayerEntity.m_TotalGetXiuWei + m_XiuXingAddXiuWei;
			AddRewards(time);
		}
		SetInfo(npcId);
	}

	private IEnumerator AddTime(float needAddTime, float totalRealTime)
	{
		WorldManager.Instance.m_SceneHourChangeStarted = false;
		float addOneFrameTime = needAddTime / (totalRealTime * 60f);
		while (needAddTime > 0f)
		{
			needAddTime -= addOneFrameTime;
			PlayerQuest.mainQuestTimeSecond += addOneFrameTime;
			yield return new WaitForSeconds(1f / 60f);
		}
		WorldManager.Instance.m_SceneHourChangeStarted = true;
		PlayerController instance = PlayerController.Instance;
		if (instance != null && instance.IsGetXiuWeiShangXian())
		{
			Tools.PopMsgCenter(LocalString.dazuomax);
		}
	}

	private IEnumerator PlayZhiZhengSound()
	{
		while (m_PlayerSound)
		{
			AudioController.PlayBtn("system_jiemikai");
			yield return null;
		}
		yield return null;
	}

	public new void Update()
	{
		RefreshFinishTime();
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.DaZuo) && !maskk.gameObject.activeSelf)
		{
			OnClickClose();
		}
		if (WorldManager.Instance.IsShouBingKeyboard)
		{
			if (WorldManager.Instance.m_PlayerInputAction.UI.ToForward.WasPerformedThisFrame())
			{
				Move(isUp: true);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.ToBack.WasPerformedThisFrame())
			{
				Move(isUp: false);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.ToLeft.WasPerformedThisFrame() && npcId <= 0)
			{
				SelectLast();
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.ToRight.WasPerformedThisFrame() && npcId <= 0)
			{
				SelectNext();
			}
		}
		if (!maskk.gameObject.activeSelf)
		{
			return;
		}
		if (m_ShowPlayerTip)
		{
			if (m_PlayerTipSeq == null)
			{
				ShowPlayerTip(show: true, LocalString.dazuotip);
			}
		}
		else if (m_PlayerTipSeq != null)
		{
			ShowPlayerTip(show: false, "");
		}
	}

	private void Move(bool isUp)
	{
		if (m_SelectIndex == 0)
		{
			m_Yue = (isUp ? (m_Yue + 1) : (m_Yue - 1));
			m_Yue = Mathf.Clamp(m_Yue, 0, maxMonth);
			RefreshRewards(m_Yue);
		}
		if (m_SelectIndex == 1)
		{
			m_Ri = (isUp ? (m_Ri + 1) : (m_Ri - 1));
			m_Ri = Mathf.Clamp(m_Ri, 0, maxDay);
			RefreshRewards(m_Ri);
		}
		if (m_SelectIndex == 2)
		{
			m_Shi = (isUp ? (m_Shi + 1f) : (m_Shi - 1f));
			m_Shi = Mathf.Clamp(m_Shi, 0f, maxHour);
			RefreshRewards((int)m_Shi);
		}
		RefreshYueRiShi();
	}

	private void ShowPlayerTip(bool show, string text)
	{
		CanvasGroup canvasGroup = m_PlayerTip.GetOrAddComponent<CanvasGroup>();
		m_PlayerTip.FindChildCustom<TextMeshProUGUI>("playertiptext").SetLocalText(text);
		if (show)
		{
			if (m_PlayerTipSeq != null)
			{
				m_PlayerTipSeq.Kill();
				m_PlayerTipSeq = null;
			}
			m_PlayerTip.anchoredPosition = m_PlayerTipOriginPos;
			m_PlayerTip.SetActivate(active: true);
			canvasGroup.alpha = 0f;
			m_PlayerTipSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_PlayerTipSeq.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 1f, 0.25f).SetEase(Ease.InSine)).AppendInterval(1f).Append(DOTween.To(() => 0f, delegate(float v)
			{
				m_PlayerTip.anchoredPosition = Vector2.Lerp(m_PlayerTipOriginPos, m_PlayerTipOriginPos + Vector2.up * 300f, v);
			}, 1f, 1.5f).SetEase(Ease.InSine))
				.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
				{
					canvasGroup.alpha = v;
				}, 0f, 0.25f).SetEase(Ease.OutSine))
				.AppendInterval(2f)
				.AppendCallback(delegate
				{
					m_PlayerTipSeq = null;
				});
		}
		else
		{
			if (m_PlayerTipSeq != null)
			{
				m_PlayerTipSeq.Kill();
				m_PlayerTipSeq = null;
			}
			m_PlayerTip.anchoredPosition = m_PlayerTipOriginPos;
			canvasGroup.alpha = 0f;
			m_PlayerTip.SetActivate(active: false);
		}
	}

	public override void Close()
	{
		base.Close();
		(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView).ShowMainView();
	}

	private void SelectIndex(int index)
	{
		AudioController.PlayBtn("system_renwudian");
		if (m_SelectIndex > 0)
		{
			m_SelectIndex = index;
			ResetYueRiShi();
			RefreshYueRiShi();
		}
	}

	private void SelectLast()
	{
		AudioController.PlayBtn("system_renwudian");
		if (m_SelectIndex > 0)
		{
			m_SelectIndex--;
			ResetYueRiShi();
			RefreshYueRiShi();
		}
	}

	private void SelectNext()
	{
		AudioController.PlayBtn("system_renwudian");
		if (m_SelectIndex < 2)
		{
			m_SelectIndex++;
			ResetYueRiShi();
			RefreshYueRiShi();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_DaZuoView;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ResetYueRiShi();
		RefreshYueRiShi();
		WorldManager.Instance.m_SceneHourChangeStarted = false;
	}

	private void ResetYueRiShi()
	{
		m_Yue = 0;
		m_Ri = 0;
		m_Shi = 0f;
		RefreshRewards(0);
	}

	private void RefreshYueRiShi()
	{
		m_YueText.SetTextWithoutNotify(m_Yue.ToString());
		m_RiText.SetTextWithoutNotify(m_Ri.ToString());
		m_ShiText.SetTextWithoutNotify(m_Shi.ToString());
		m_SelectYue.SetActivate(m_SelectIndex == 0);
		m_SelectRi.SetActivate(m_SelectIndex == 1);
		m_SelectShi.SetActivate(m_SelectIndex == 2);
		m_shizhengziimg.sprite = ((m_SelectIndex == 1) ? m_ZiRiSprite : m_ZiYueSprite);
		if (days != null)
		{
			for (int i = 0; i < days.Length; i++)
			{
				days[i].SetLocalText((m_SelectIndex == 1) ? LocalStringArray.dazuoDays[i] : LocalStringArray.dazuoMonths[i]);
			}
		}
		SetZheng2();
		SetZheng1();
		RefreshFinishTime();
	}

	private void RefreshFinishTime()
	{
		double num = PlayerQuest.mainQuestTimeSecond;
		if (m_CloseNeedAddTime > 0f)
		{
			num += (double)m_CloseNeedAddTime;
		}
		if (m_Yue > 0)
		{
			num += (double)((float)m_Yue * Tools.mMouth / 24f);
		}
		if (m_Ri > 0)
		{
			num += (double)((float)m_Ri * Tools.mDay / 24f);
		}
		if (m_Shi > 0f)
		{
			num += (double)(m_Shi * 2f * Tools.mHour / 24f);
		}
		finishTime = num;
		m_Finishtimetext.SetLocalText(Tools.GetGameTimeDate(num));
	}

	private void SetZheng1()
	{
		float zheng2Angle = GetZheng2Angle();
		if (m_Yue == 0 && m_Ri == 0 && m_Shi == 0f)
		{
			m_ZhiZhengJinDu.fillAmount = 0f;
			m_Zheng1.rotation = Quaternion.Euler(0f, 0f, zheng2Angle);
			return;
		}
		int num = 0;
		float num2 = 0f;
		if (m_SelectIndex == 0)
		{
			num = 360;
			num2 = m_Yue * 30 + m_Ri;
		}
		if (m_SelectIndex == 1)
		{
			num = 360;
			num2 = (float)(m_Ri * 12) + m_Shi;
		}
		if (m_SelectIndex == 2)
		{
			num = 12;
			num2 = m_Shi;
		}
		float num3 = zheng2Angle + -360f * num2 / (float)num;
		m_Zheng1.rotation = Quaternion.Euler(0f, 0f, num3);
		m_ZhiZhengJinDu.rectTransform.rotation = Quaternion.Euler(0f, 0f, num3);
		m_ZhiZhengJinDu.fillAmount = Mathf.Abs(zheng2Angle - num3) / 360f;
		m_TempZheng1Angle = num3;
	}

	private void SetZheng2()
	{
		m_Zheng2.rotation = Quaternion.Euler(0f, 0f, GetZheng2Angle());
	}

	private float GetZheng2Angle()
	{
		int num = 12;
		float num2 = 0f;
		if (m_SelectIndex == 0)
		{
			num = 12;
			num2 = 0f;
		}
		else if (m_SelectIndex == 1)
		{
			num = 30;
			num2 = 0f;
		}
		else if (m_SelectIndex == 2)
		{
			num = 12;
			num2 = 0f;
		}
		return -360f * num2 / (float)num;
	}

	public void OnClickClose()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (loadVirtualCamera != null)
			{
				loadVirtualCamera.enabled = false;
			}
			if (!SafeClose())
			{
				Close();
			}
		}
		else
		{
			if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
			{
				return;
			}
			doCloseAnim = true;
			CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
			bgMaskCanvasGroup.alpha = 1f;
			if (loadVirtualCamera != null)
			{
				loadVirtualCamera.enabled = false;
			}
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
			{
				bgMaskCanvasGroup.alpha = v;
			}, 0f, 0.25f))
				.Join(m_Panel.DOAnchorPos(panelOriginPos + Vector2.right * m_Panel.rect.width, 0.25f))
				.AppendInterval(0.25f)
				.AppendCallback(delegate
				{
					if (!SafeClose())
					{
						Close();
					}
				});
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (loadVirtualCamera != null)
		{
			loadVirtualCamera.enabled = false;
		}
		Camera.main.GetOrAddComponent<CinemachineVirtualCamera>().enabled = false;
		WorldManager.Instance.m_SceneHourChangeStarted = true;
		if (m_CloseNeedAddTime > 0f)
		{
			AppGame.Instance.StartCoroutine(AddTime(m_CloseNeedAddTime, 2f));
			m_CloseNeedAddTime = 0f;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (maskk.gameObject.activeSelf || eventData.button != PointerEventData.InputButton.Left || !AppGame.ScreenPointToLocalPointInRectangle(LimitContainer, eventData.position, out var localPoint))
		{
			return;
		}
		float num = Vector2.Angle(m_Zheng2.up, localPoint.normalized);
		if (Vector3.Cross(m_Zheng2.up, localPoint.normalized).z > 0f)
		{
			num = 360f - num;
		}
		int yue = m_Yue;
		int ri = m_Ri;
		float shi = m_Shi;
		if (m_SelectIndex == 0)
		{
			m_Yue = Mathf.FloorToInt(num / 30f);
			if (m_Yue == 11 && num >= 345f)
			{
				m_Yue = 12;
			}
			m_Yue = Math.Clamp(m_Yue, 0, maxMonth);
			RefreshRewards(m_Yue);
		}
		else if (m_SelectIndex == 1)
		{
			m_Ri = Mathf.FloorToInt(num / 12f);
			if (m_Ri == 29 && num >= 354f)
			{
				m_Ri = 30;
			}
			m_Ri = Math.Clamp(m_Ri, 0, maxDay);
			RefreshRewards(m_Ri);
		}
		else if (m_SelectIndex == 2)
		{
			m_Shi = (float)Math.Round(num / 30f, 0);
			if (m_Shi == 11f && num >= 345f)
			{
				m_Shi = 12f;
			}
			m_Shi = Math.Clamp(m_Shi, 0f, maxHour);
			RefreshRewards((int)m_Shi);
		}
		if (yue != m_Yue || ri != m_Ri || shi != m_Shi)
		{
			AudioController.PlayBtn("system_jiemikai", mbOverlap: true);
		}
		RefreshYueRiShi();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (!maskk.gameObject.activeSelf && eventData.button == PointerEventData.InputButton.Left && RectTransformUtility.ScreenPointToWorldPointInRectangle(LimitContainer, eventData.position, eventData.pressEventCamera, out var worldPoint))
		{
			m_DragStart = worldPoint;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}
}
