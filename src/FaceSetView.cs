using System;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FaceSetView : Form
{
	public static FaceSetView Instance;

	public ScreenShotFaceParam ScreenShotFaceParam;

	public RectTransform panel;

	public Toggle facesetToggle;

	public Toggle shopToggle;

	public Toggle jihuomaToggle;

	public Button btn_Data;

	public Button btn_Revert;

	public RectTransform mainRoot;

	public RectTransform twoRoot;

	public RectTransform dataRoot;

	public FaceDataView dataView;

	public FaceModelView modelView;

	public Button btn_Last;

	[SerializeField]
	private Button btn_Save;

	public CanvasGroup canvasGroup;

	[SerializeField]
	private Button btn_return;

	public RectTransform inputRoot;

	public TMP_InputField m_InputField;

	public Button btn_Input;

	public Item curItem;

	public bool SetName;

	public Action onClose;

	public GameObject lightRoot;

	public CanvasGroup modelImgCanvas;

	public Button btn_YiGui;

	public RectTransform scrollRect;

	public GameObject tip_key;

	public GameObject tip_rein;

	public RawImage m_RawImage;

	public GameObject backgroundGO;

	public Camera m_faceCamera;

	private RenderTexture renderTexture;

	private bool isOpen;

	private GameObject sunObj;

	public override FormType GetFormType()
	{
		return FormType.FaceSetView;
	}

	private new void OnEnable()
	{
		WorldManager.Instance.m_MainLightData.color = new Color(0.86f, 0.86f, 0.86f);
		SetHDRP(res: false);
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Face);
		PlayerController.Instance.m_AllowPlayerAction = false;
		UnityHelper.SetPlayerLayerSfx(PlayerController.Instance.gameObject, LayerManager.layerDefault);
	}

	protected override void Update()
	{
		base.Update();
		SwitchReinOrMouse(!WorldManager.Instance.IsShouBing());
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		uint lightLayer = 1u;
		Tools.HDRPLightToURPLight(base.gameObject, lightLayer);
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		UnityHelper.SetPlayerLayerSfx(PlayerController.Instance.gameObject, LayerManager.layerPlayer);
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	private new void OnDisable()
	{
		if (WorldManager.Instance.m_MainLightData != null)
		{
			WorldManager.Instance.m_MainLightData.color = new Color(1f, 1f, 0.9873f, 1f);
		}
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Face);
		PlayerController.Instance.m_AllowPlayerAction = true;
	}

	private new void Awake()
	{
		Instance = this;
		canvasGroup.alpha = 0f;
		if (AppGame.Instance.m_MobileTest)
		{
			btn_Data.SetActivate(active: false);
		}
		btn_Data.onClick.AddListener(OnDataBtnClick);
		btn_Revert.onClick.AddListener(OnRevertInfo);
		btn_Save.onClick.AddListener(delegate
		{
			OnFinishBtnClick();
		});
		btn_return.onClick.AddListener(ReturnMainView);
		btn_YiGui.onClick.AddListener(OnEnterYiGui);
		inputRoot.SetActivate(active: false);
		btn_Input.onClick.AddListener(delegate
		{
			WorldManager.Instance.m_PlayerEntity.m_name = m_InputField.text;
			SetName = false;
			OnClickClose();
		});
		m_InputField.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				btn_Input.interactable = false;
				Tools.MsgBox(LocalString.illegelname, null, confirmBtnOnly: true);
				m_InputField.text = LocalString.noname;
			}
			else if (newStr.Length > 7)
			{
				btn_Input.interactable = false;
				Tools.MsgBox(LocalString.remarktoolong, null, confirmBtnOnly: true);
				m_InputField.text = newStr.Substring(0, 7);
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				btn_Input.interactable = true;
			}
			else
			{
				btn_Input.interactable = false;
			}
		});
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		facesetToggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				panel.SetActivate(active: true);
				ShangChengViewNew shangChengViewNew = FormManager.Instance.FindStack("ShangChengViewNew") as ShangChengViewNew;
				if (shangChengViewNew != null && !shangChengViewNew.SafeClose())
				{
					shangChengViewNew.Close();
				}
				if (!isOpen)
				{
					OpenFace();
				}
				else
				{
					ReturnMainView();
				}
			}
		});
		shopToggle.onValueChanged.AddListener(OpenYiGui);
		jihuomaToggle.onValueChanged.AddListener(OpenJIhuoma);
		renderTexture = new RenderTexture((int)m_RawImage.rectTransform.rect.width, (int)m_RawImage.rectTransform.rect.height, 1);
		renderTexture.name = "faceSet";
		m_RawImage.texture = renderTexture;
		m_faceCamera.targetTexture = renderTexture;
	}

	private void OpenFace()
	{
		if (SetName)
		{
			btn_YiGui.SetActivate(active: false);
		}
		curItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(11);
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ShowYun(canvasGroup);
		this.SetActivate(active: true);
		base.transform.eulerAngles = new Vector3(0f, 180f, 0f);
		base.gameObject.SetActivate(active: true);
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnInit前");
		}
		ScreenShotFaceParam.OnInit();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("Show前");
		}
		ScreenShotFaceParam.Show();
		if (PlayerController.Instance?.m_AnimationComponent.m_curAnimString != "idle")
		{
			PlayerController.Instance?.m_AnimationComponent?.PlayAnim("idle");
			PlayerController.Instance?.m_AnimationComponent?.ManagedUpdate();
		}
		if (m_RawImage == null)
		{
			m_RawImage = UnityHelper.FindContain(base.gameObject, "RawImage", contain: true).GetComponent<RawImage>();
		}
		m_RawImage.texture = ScreenShotFaceParam.m_RenderTexture;
		m_RawImage.material.SetTexture("_MainTex", ScreenShotFaceParam.m_RenderTexture);
		m_RawImage.material.SetFloat("_IsGammaSpace", 0f);
		if ((bool)m_RawImage.material)
		{
			Debuger.Log("rawimage:" + m_RawImage.material.name);
		}
		if (m_RawImage.material.HasFloat("_RenderTargetUI"))
		{
			Debuger.Log("_RenderTargetUI:" + m_RawImage.material.GetFloat("_RenderTargetUI"));
		}
		Debuger.Log("hasKeyEnabled=" + m_RawImage.material.IsKeywordEnabled("UNITY_UI_RENDERTEXTURE"));
		if (m_RawImage.material.GetFloat("_RenderTargetUI") == 1f)
		{
			m_RawImage.material.EnableKeyword("UNITY_UI_RENDERTEXTURE");
		}
		else
		{
			m_RawImage.material.DisableKeyword("UNITY_UI_RENDERTEXTURE");
		}
		modelView.OnInit();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("ModelView前");
		}
		ReturnMainView();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("Return后");
		}
		AppGame.Instance.WaitFrameDo(10, delegate
		{
			ScreenShotFaceParam.OnRevertEnterFace();
		});
		PlayerController.Instance.m_HorseComponent?.HideHorse();
		SetHDRP(res: false);
		m_InputField.SetTextWithoutNotify(Tools.GetPlayerBaseName());
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 4)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idle_5");
		}
		UnityHelper.SetPlayerLayerSfx(PlayerController.Instance.gameObject, LayerManager.layerDefault);
		isOpen = true;
	}

	private void OpenYiGui(bool isOn)
	{
		if (isOn)
		{
			OnEnterYiGui();
		}
	}

	private void OpenJIhuoma(bool isOn)
	{
		if (isOn)
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.ShangChengViewNew, "ShangChengViewNew") as ShangChengViewNew).OpenJihuama();
			HideRoot();
		}
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args) && args.Type == MPETypes.Switch_Rein)
		{
			SwitchReinOrMouse(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	private void SwitchReinOrMouse(bool isKey = true)
	{
		tip_key.SetActivate(isKey);
		tip_rein.SetActivate(!isKey);
	}

	public void Finish()
	{
	}

	private void OnEnterYiGui()
	{
		if (ScreenShotFaceParam.isDirtyData)
		{
			MessageBox.Instance.Show(LocalString.savedata, delegate
			{
				ScreenShotFaceParam.Save();
				EnterYiGui();
			}, confirmBtnOnly: false, LocalString.yes, LocalString.no, delegate
			{
				EnterYiGui();
			});
		}
		else
		{
			EnterYiGui();
		}
	}

	private void EnterYiGui()
	{
		MainViewSettings.X_Instance?.OnClickShangCheng();
		this.SetActivate(AppGame.Instance.m_MobileTest);
		HideRoot();
	}

	private void HideRoot()
	{
		panel.SetActivate(active: false);
	}

	public void OnReturnView()
	{
		this.SetActivate(active: true);
		panel.SetActivate(active: true);
		curItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(11);
		modelView.OnInit();
		UnityHelper.SetPlayerLayerSfx(PlayerController.Instance.gameObject, LayerManager.layerDefault);
	}

	private void Hide()
	{
		ScreenShotFaceParam.target.transform.localEulerAngles = Vector3.zero;
		ScreenShotFaceParam.xscVolume2?.SetActive(value: true);
		ScreenShotFaceParam.xscVolume?.SetActive(value: true);
		ScreenShotFaceParam.DesertVolume?.SetActive(value: true);
		base.gameObject.SetActivate(active: false);
		ScreenShotFaceParam.Hide();
	}

	public void Show()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			facesetToggle.isOn = true;
		}
		else
		{
			OpenFace();
		}
	}

	private void SetHDRP(bool res)
	{
		WorldManager.Instance.SetTodEnable(res);
	}

	public void OnRevertInfo()
	{
		ScreenShotFaceParam.RevertInfo();
	}

	public void OnDataBtnClick()
	{
		btn_return.SetActivate(active: true);
		btn_Save.SetActivate(active: false);
		mainRoot.SetActivate(active: false);
		twoRoot.SetActivate(active: false);
		dataRoot.SetActivate(active: true);
		dataView.Refresh();
	}

	public void ReturnMainView()
	{
		ScreenShotFaceParam.ReturnMainView();
		btn_return.SetActivate(active: false);
		btn_Save.SetActivate(active: true);
		mainRoot.SetActivate(active: true);
		twoRoot.SetActivate(active: false);
		dataRoot.SetActivate(active: false);
	}

	public void EnterTwoView()
	{
		btn_return.SetActivate(!AppGame.Instance.m_MobileTest);
		btn_Save.SetActivate(active: false);
		mainRoot.SetActivate(active: false);
		twoRoot.SetActivate(active: true);
		dataRoot.SetActivate(active: false);
	}

	private void CheckSetFace()
	{
		if (modelView.m_Item == null)
		{
			if (curItem != null)
			{
				curItem.GetEquip();
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(curItem, bOn: false, -1, mbRemove: false, 0L);
			}
			PlayerController.Instance.ClearShiZhuangFromItemEquip();
			PlayerController.Instance.m_PlayerEntity.modelClothesId = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId;
			ScreenShotFaceParam.Save();
		}
		else
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(modelView.m_Item.m_pProtoId) > 0)
			{
				ScreenShotFaceParam.Save();
				Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(modelView.m_Item.m_pProtoId);
				ItemEquip equip = firstItem.GetEquip();
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(firstItem, bOn: true, (int)ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId), mbRemove: false, 0L);
			}
			else
			{
				RevertItem();
			}
			PlayerController.Instance.LoadWeaponSfx();
		}
		PlayerController.Instance.SetFaceInfo();
	}

	private void RevertItem()
	{
		if (curItem != null)
		{
			ItemEquip equip = curItem.GetEquip();
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(curItem, bOn: true, (int)ItemStorage.GetEquipSlotByPart(equip.partTypeId, (int)equip.subTypeId), mbRemove: false, 0L);
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.ApplyShiZhuang(curItem);
		}
		else
		{
			PlayerController.Instance.ClearShiZhuangFromItemEquip();
			PlayerController.Instance.m_PlayerEntity.modelClothesId = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId;
		}
	}

	public void OnFinishBtnClick()
	{
		if (SetName)
		{
			inputRoot.SetActivate(active: true);
		}
		else
		{
			OnClickClose();
		}
	}

	public void OnClickClose()
	{
		OnCloseHide();
	}

	private void OnCloseHide()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			Form form = FormManager.Instance.FindStack("ShangChengViewNew");
			if (form != null)
			{
				form.SafeClose();
				if (renderTexture != null)
				{
					renderTexture.Release();
					renderTexture = null;
				}
			}
			else if (twoRoot.gameObject.activeSelf)
			{
				ReturnMainView();
				return;
			}
		}
		modelImgCanvas.DOFade(0f, 0.2f).OnComplete(delegate
		{
			lightRoot.SetActivate(active: false);
			SetHDRP(res: true);
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).HideYun(canvasGroup, delegate
			{
				UnityHelper.SetPlayerLayerSfx(PlayerController.Instance.gameObject, LayerManager.layerPlayer);
				PlayerController.Instance.ShowWeaponSfx();
				CheckSetFace();
				ScreenShotFaceParam.Close();
				onClose?.Invoke();
				base.Close();
			});
		});
	}

	public override void Close()
	{
		OnClickClose();
	}
}
