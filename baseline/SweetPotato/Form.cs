using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class Form : DirtyNode
{
	private enum TongYongBtnType
	{
		TYBT_DianJi,
		TYBT_OpenClose,
		TYBT_TiShi,
		TYBT_JuanZhou_Open,
		TYBT_JuanZhou_Close
	}

	public static bool m_GMForceHide = false;

	public bool mbUseTongYongDianJi = true;

	public Button[] openCloseBtn;

	public Button[] tiShiBtn;

	public Button[] juanZhouOpenBtn;

	public Button[] juanZhouCloseBtn;

	public Button[] noMusicBtn;

	private int pagecount = 1;

	public bool PCKeyMoveHor;

	public bool PCKeyMoveVer;

	public RectTransform bk;

	private int m_depth;

	protected bool m_inUse;

	protected bool m_isOpen;

	[HideInInspector]
	public UILayerStack baseLayerStack;

	[HideInInspector]
	public GameObject[] npcModelObj;

	[HideInInspector]
	public FashionComponent[] m_FashionComponent;

	public Dictionary<int, int> chacheIndexModelId = new Dictionary<int, int>();

	[HideInInspector]
	public bool m_DisableEscClose;

	[HideInInspector]
	public SelectablePanel m_SelectablePanel;

	private static int rawImageMaxCount = 20;

	private Texture[] rawImageTexture = new Texture[rawImageMaxCount];

	private Material[] rawImageMaterial = new Material[rawImageMaxCount];

	private static float m_LastCloseTime = 0f;

	public bool IsMainLayerForm { get; set; }

	public float ScaleUIWithResolution => Mathf.Min((float)Screen.width / 2560f, (float)Screen.height / 1440f);

	public int Depth => m_depth;

	public virtual bool ProcessEscKey()
	{
		FormType formType = GetFormType();
		switch (formType)
		{
		case FormType.FORM_TYPE_ARTISTRY:
			return true;
		case FormType.FORM_TYPE_ANSWER_NEW:
			if (AppGame.Instance.DisableEscOnChat)
			{
				return true;
			}
			break;
		}
		if (formType != FormType.FORM_TYPE_NPC_CHAT && formType != FormType.FORM_TYPE_MAINVIEW && formType != FormType.FORM_TYPE_MenuView && formType != FormType.FORM_TYPE_GAME_FISHVIEW && formType != FormType.FORM_TYPE_GAMEEND && formType != FormType.FORM_TYPE_LOGIN_NEW && formType != FormType.FORM_TYPE_LOGIN && formType != FormType.FORM_TYPE_INSTANTIATEVIEW)
		{
			SafeClose();
			CommonTipView.Instance.ShowItemDetail(null, Vector2.zero);
		}
		return true;
	}

	public virtual bool ProcessMenuKey(MenuKeyPairMode isBig, int dir)
	{
		if (IsMainLayerForm)
		{
			SelectablePanel selectablePanel = Selectable.Top();
			if (selectablePanel != null && selectablePanel.ProcessMenuKey(isBig, dir))
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool ProcessSelectableKey(SelectableKeyCode code)
	{
		if (IsMainLayerForm)
		{
			SelectablePanel selectablePanel = Selectable.Top();
			if (selectablePanel != null && selectablePanel.ProcessSelectableKey(code))
			{
				return true;
			}
		}
		return false;
	}

	protected virtual void Awake()
	{
		InitBtn();
		m_SelectablePanel = GetComponent<SelectablePanel>();
		if (m_SelectablePanel == null)
		{
			m_SelectablePanel = base.gameObject.AddComponent<SelectablePanel>();
		}
	}

	private void InitBtn()
	{
		Button[] componentsInChildren = base.transform.GetComponentsInChildren<Button>(includeInactive: true);
		List<Button> list = new List<Button>();
		Button[] array = componentsInChildren;
		foreach (Button item in array)
		{
			list.Add(item);
		}
		for (int j = 0; j < openCloseBtn.Length; j++)
		{
			if (!(openCloseBtn[j] == null))
			{
				openCloseBtn[j].onClick.AddListener(OnClickBtnOpenClose);
				if (list.Contains(openCloseBtn[j]))
				{
					list.Remove(openCloseBtn[j]);
				}
			}
		}
		for (int k = 0; k < tiShiBtn.Length; k++)
		{
			if (!(tiShiBtn[k] == null))
			{
				tiShiBtn[k].onClick.AddListener(OnClickBtnTiShi);
				if (list.Contains(tiShiBtn[k]))
				{
					list.Remove(tiShiBtn[k]);
				}
			}
		}
		for (int l = 0; l < juanZhouOpenBtn.Length; l++)
		{
			if (!(juanZhouOpenBtn[l] == null))
			{
				juanZhouOpenBtn[l].onClick.AddListener(OnClickBtnJuanZhouOpen);
				if (list.Contains(juanZhouOpenBtn[l]))
				{
					list.Remove(juanZhouOpenBtn[l]);
				}
			}
		}
		for (int m = 0; m < juanZhouCloseBtn.Length; m++)
		{
			if (!(juanZhouCloseBtn[m] == null))
			{
				juanZhouCloseBtn[m].onClick.AddListener(OnClickBtnJuanZhouClose);
				if (list.Contains(juanZhouCloseBtn[m]))
				{
					list.Remove(juanZhouCloseBtn[m]);
				}
			}
		}
		for (int n = 0; n < noMusicBtn.Length; n++)
		{
			if (!(noMusicBtn[n] == null) && list.Contains(noMusicBtn[n]))
			{
				list.Remove(noMusicBtn[n]);
			}
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (list[num].GetComponent<UIItemSlot>() != null)
			{
				list.RemoveAt(num);
				num--;
			}
		}
		if (mbUseTongYongDianJi)
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list[num2].onClick.AddListener(OnClickBtnDianJi);
			}
		}
	}

	private void OnClickBtnOpenClose()
	{
		OnClickBtn(TongYongBtnType.TYBT_OpenClose);
	}

	private void OnClickBtnTiShi()
	{
		OnClickBtn(TongYongBtnType.TYBT_TiShi);
	}

	private void OnClickBtnDianJi()
	{
		OnClickBtn(TongYongBtnType.TYBT_DianJi);
	}

	private void OnClickBtnJuanZhouOpen()
	{
		OnClickBtn(TongYongBtnType.TYBT_JuanZhou_Open);
	}

	private void OnClickBtnJuanZhouClose()
	{
		OnClickBtn(TongYongBtnType.TYBT_JuanZhou_Close);
	}

	private void OnClickBtn(TongYongBtnType btnType)
	{
		switch (btnType)
		{
		case TongYongBtnType.TYBT_DianJi:
			AudioController.PlayBtn("system_tongyongdj");
			break;
		case TongYongBtnType.TYBT_OpenClose:
			AudioController.PlayBtn("system_tongyongkg");
			break;
		case TongYongBtnType.TYBT_TiShi:
			AudioController.PlayBtn("system_tongyongno");
			break;
		case TongYongBtnType.TYBT_JuanZhou_Open:
			AudioController.PlayBtn("system_tongyongkai");
			break;
		case TongYongBtnType.TYBT_JuanZhou_Close:
			AudioController.PlayBtn("system_tongyongguan");
			break;
		}
	}

	private void DisableNavigation(GameObject obj)
	{
		Selectable[] componentsInChildren = obj.GetComponentsInChildren<Selectable>(includeInactive: true);
		foreach (Selectable obj2 in componentsInChildren)
		{
			Navigation defaultNavigation = Navigation.defaultNavigation;
			defaultNavigation.mode = Navigation.Mode.None;
			obj2.navigation = defaultNavigation;
		}
	}

	protected virtual void Start()
	{
	}

	public virtual bool ReOpen()
	{
		return false;
	}

	public virtual bool IsClosed()
	{
		return !m_isOpen;
	}

	public virtual void Open()
	{
		if (IsClosed())
		{
			base.gameObject.SetActive(value: true);
			m_isOpen = true;
			OnOpen();
		}
	}

	protected override void Update()
	{
		base.Update();
		FormType formType = GetFormType();
		if (formType == FormType.FORM_TYPE_NPC_CHAT || (uint)(formType - 30) <= 1u)
		{
			UpdateAllRTTCameraPosY();
		}
		if (AppGame.Instance != null && WorldManager.Instance.IsClickEscape() && MainViewSettings.X_Instance != null && !MainViewSettings.X_Instance.m_DisableInput && GetFormType() != FormType.FORM_TYPE_NPC_CHAT && GetFormType() != FormType.FORM_TYPE_ANSWER_NEW && GetFormType() != FormType.FORM_TYPE_MAINVIEW && GetFormType() != FormType.FORM_TYPE_MenuView && GetFormType() != FormType.FORM_TYPE_GAME_FISHVIEW && GetFormType() != FormType.FORM_TYPE_GAMEEND && GetFormType() != FormType.FORM_TYPE_BATTLETIP && !m_DisableEscClose && !IsMainLayerForm && baseLayerStack != null && baseLayerStack.GetFormFromStack(FormType.FORM_TYPE_MAINVIEW) != null)
		{
			AudioController.PlayBtn("system_tongyongguan");
			SafeClose();
			DaTingView daTingView = FormManager.Instance.Find("DaTingView") as DaTingView;
			if (daTingView != null)
			{
				daTingView.OnCloseClick();
			}
			if (GetFormType() == FormType.FORM_TYPE_MAILVIEW && InteractOther.Instance != null && InteractOther.Instance.gameObject.activeInHierarchy)
			{
				InteractOther.Instance.OnCloseBtnClick();
			}
		}
		if (m_GMForceHide)
		{
			base.gameObject.GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
	}

	private void ClickPages(GameObject obj)
	{
		if (!(obj == null))
		{
			if (obj.GetComponent<Button>() != null)
			{
				obj.GetComponent<Button>().onClick.Invoke();
			}
			else if (obj.GetComponent<Toggle>() != null)
			{
				obj.GetComponent<Toggle>().isOn = true;
			}
			else if (obj.GetComponent<ToggleEx>() != null)
			{
				obj.GetComponent<ToggleEx>().isOn = true;
			}
		}
	}

	public virtual void Close()
	{
		if (!IsClosed())
		{
			SetDepth(0, 0);
			baseLayerStack = null;
			OnClose();
			m_isOpen = false;
			base.gameObject.SetActive(value: false);
			FormManager.Instance.DeleteForm(this);
		}
	}

	public virtual void SetRTTParamCount(int count)
	{
		ReleaseRTT();
		npcModelObj = new GameObject[count];
		m_FashionComponent = new FashionComponent[count];
		chacheIndexModelId.Clear();
	}

	protected virtual void OnOpen()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		}
		Dirty(isRightNow: true);
		m_SelectablePanel = GetComponent<SelectablePanel>();
		if ((bool)m_SelectablePanel && IsMainLayerForm)
		{
			Selectable.Push(m_SelectablePanel);
		}
	}

	protected virtual void OnEnable()
	{
		SendToMainView(isClose: false);
	}

	protected virtual void OnDisable()
	{
		SendToMainView(isClose: true);
	}

	private void SendToMainView(bool isClose)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			MPEventArgs e = new MPEventArgs(isClose ? MPETypes.Form_Close : MPETypes.Form_Open);
			e.Params.Add(GetFormType());
			MPEventManager.Instance?.AddNewEvent(e);
		}
	}

	protected virtual void OnClose()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		}
		ReleaseRTT();
		chacheIndexModelId.Clear();
		if (RTTManager.Instance != null)
		{
			RTTManager.Instance.RemoveForm(this);
		}
		if ((bool)m_SelectablePanel && IsMainLayerForm)
		{
			Selectable.Pop(m_SelectablePanel);
			FormManager.Instance.OnReset(isShoubingMode: false);
		}
	}

	private void UpdateAllRTTCameraPosY()
	{
		for (int i = 0; i < npcModelObj.Length; i++)
		{
			if (npcModelObj[i] != null)
			{
				GameObject obj = npcModelObj[i];
				GameObject gameobjectByName = Tools.GetGameobjectByName(obj.transform, "ModelCamera");
				GameObject gameobjectByName2 = Tools.GetGameobjectByName(obj.transform, "Self");
				if (gameobjectByName != null && gameobjectByName2 != null)
				{
					Vector3 localPosition = gameobjectByName.transform.localPosition;
					gameobjectByName.transform.position = gameobjectByName2.transform.position;
					gameobjectByName.transform.localPosition = new Vector3(localPosition.x, gameobjectByName.transform.localPosition.y + 0.35f, localPosition.z);
				}
			}
		}
	}

	public void ReleaseRTT()
	{
		for (int i = 0; i < npcModelObj.Length; i++)
		{
			if (npcModelObj[i] != null)
			{
				npcModelObj[i].SetActive(value: false);
				UnityEngine.Object.DestroyImmediate(npcModelObj[i]);
				npcModelObj[i] = null;
			}
		}
		for (int j = 0; j < rawImageMaxCount; j++)
		{
			if (rawImageTexture[j] != null)
			{
				UnityEngine.Object.Destroy(rawImageTexture[j]);
			}
			if (rawImageMaterial[j] != null)
			{
				UnityEngine.Object.Destroy(rawImageMaterial[j]);
			}
			rawImageTexture[j] = null;
			rawImageMaterial[j] = null;
		}
	}

	public void ShowRTT(int index, bool mbShow)
	{
		if (index >= 0 && index < npcModelObj.Length && npcModelObj[index] != null)
		{
			npcModelObj[index].SetActive(mbShow);
		}
	}

	public void GetRawImage(ref RawImage image, int index)
	{
		if (rawImageTexture[index] == null)
		{
			rawImageTexture[index] = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<Texture>("Prefab/RTT/player_model_tex.renderTexture"));
		}
		if (rawImageMaterial[index] == null)
		{
			rawImageMaterial[index] = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<Material>("Prefab/RTT/player_model_mat.mat"));
		}
		image.texture = rawImageTexture[index];
		image.material = rawImageMaterial[index];
	}

	public virtual FormType GetFormType()
	{
		return FormType.FORM_TYPE_NONE;
	}

	protected void ShowObj(Transform trans, bool isShow)
	{
		if (isShow != trans.gameObject.activeSelf)
		{
			trans.gameObject.SetActive(isShow);
		}
	}

	public int GetHighestDepth()
	{
		return GetComponent<Canvas>().sortingOrder + 1;
	}

	public static bool ForceClose(Form form)
	{
		if (HintUILayer.Instance.StackComLayer.Count == 0)
		{
			return false;
		}
		if (HintUILayer.Instance.HasForm(form))
		{
			Form form2;
			do
			{
				form2 = HintUILayer.Instance.PopForm();
			}
			while (!(form2 == null) && !(form2 == form));
		}
		return false;
	}

	public static bool IsJustCloseForm()
	{
		return Time.time < m_LastCloseTime + 0.6f;
	}

	public static bool SafeClose(FormType formType)
	{
		if (MainUILayer.Instance.StackComLayer.Count == 0)
		{
			return false;
		}
		UILayerStack.FormDecs formDecs;
		if (MainUILayer.Instance.StackComLayer.Count != 0)
		{
			formDecs = MainUILayer.Instance.StackComLayer.Peek();
			if ((bool)formDecs.form && formDecs.form.GetFormType() == formType)
			{
				MainUILayer.Instance.PopForm();
				m_LastCloseTime = Time.time;
				return true;
			}
		}
		if (WaitingUILayer.Instance.StackComLayer.Count != 0)
		{
			formDecs = WaitingUILayer.Instance.StackComLayer.Peek();
			if ((bool)formDecs.form && formDecs.form.GetFormType() == formType)
			{
				WaitingUILayer.Instance.PopForm();
				m_LastCloseTime = Time.time;
				return true;
			}
		}
		if (HintUILayer.Instance.StackComLayer.Count == 0)
		{
			return false;
		}
		formDecs = HintUILayer.Instance.StackComLayer.Peek();
		if ((bool)formDecs.form && formDecs.form.GetFormType() == formType)
		{
			HintUILayer.Instance.PopForm();
			m_LastCloseTime = Time.time;
			return true;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogWarning("error SafeClose + " + formType);
		}
		return false;
	}

	public static bool SafeClose(Form form)
	{
		if (form != null && MainUILayer.Instance.IsTopmostFormInShowByType(form.GetFormType()))
		{
			MainUILayer.Instance.PopForm();
			return true;
		}
		return false;
	}

	public static bool SafeClose(UILayerStack stack, Form form)
	{
		if (stack == null)
		{
			return false;
		}
		if (stack.IsTopmostFormInShowByType(form.GetFormType()))
		{
			stack.PopForm();
			return true;
		}
		return false;
	}

	public virtual bool SafeClose()
	{
		return SafeClose(baseLayerStack, this);
	}

	public static void ForceCloseTopAndMe(Form form)
	{
		while (MainUILayer.Instance.GetFormStackNum() > 0)
		{
			if (MainUILayer.Instance.IsTopmostFormInShowByType(form.GetFormType()))
			{
				MainUILayer.Instance.PopForm();
				break;
			}
			MainUILayer.Instance.PopForm();
		}
	}

	protected virtual bool OnMPEventHandler(MPEventArgs args)
	{
		if (this == null)
		{
			return false;
		}
		if (base.gameObject == null)
		{
			return false;
		}
		if (IsClosed())
		{
			return false;
		}
		return true;
	}

	protected virtual void OnChuanwenHandler(int chuanwenId)
	{
	}

	public void SetDepth(int depth, int baseDepth)
	{
		if (depth != m_depth)
		{
			Canvas canvas = base.gameObject.GetComponent<Canvas>();
			if (canvas == null)
			{
				canvas = base.gameObject.AddComponent<Canvas>();
			}
			CanvasScaler component = base.gameObject.GetComponent<CanvasScaler>();
			if (component != null)
			{
				component.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			}
			if (AppGame.Instance.m_UIGammaCorrect)
			{
				canvas.renderMode = RenderMode.ScreenSpaceCamera;
			}
			else
			{
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			}
			if (AppGame.Instance != null && AppGame.Instance._UiCamera != null)
			{
				canvas.worldCamera = AppGame.Instance.uiCamera;
			}
			canvas.planeDistance = 100f;
			canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
			if (base.gameObject.GetComponent<GraphicRaycaster>() == null)
			{
				base.gameObject.AddComponent<GraphicRaycaster>();
			}
			m_depth = depth;
			canvas.sortingOrder = depth + baseDepth * 1000;
		}
	}

	public virtual bool IsInTopForm()
	{
		if (baseLayerStack != null)
		{
			return baseLayerStack.IsTopmostFormInShowByType(GetFormType());
		}
		return false;
	}

	public virtual bool CheckBtnState(string btnName, bool state)
	{
		return true;
	}

	public virtual void OnClickNotOverGameObject()
	{
	}

	public virtual void DrawLoadNpcFinished(GameObject obj)
	{
	}

	public virtual void DrawLoadPlayerWeaponFinished(GameObject obj)
	{
	}

	public void SetToTop()
	{
		baseLayerStack?.SetFormToTop(this);
	}
}
