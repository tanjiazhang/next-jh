using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcInteractionView : Form
{
	private static NpcInteractionView _instance;

	[Header("右边，面板/结点")]
	public List<Toggle> toggles;

	public List<NpcBaseNode> nodes;

	public GameObject detailView;

	[Header("左边，人物")]
	public Text roleNameText;

	public Button relationBtn;

	public Button closeBtn;

	public RawImage rawImage;

	[Header("物品信息蒙版")]
	public Button detailViewMask;

	public int m_NpcOldLayer = -1;

	[Range(0.01f, 1.5f)]
	public float upDelta = 0.64f;

	[Range(0.01f, 1.5f)]
	public float forwwardDelata = 0.83f;

	[Range(-90f, 90f)]
	public float camXRotation;

	public static NpcInteractionView Instance => _instance;

	public NpcEntity NpcEntity { get; set; }

	public NpcController npcContro { get; set; }

	private Camera renderCamera { get; set; }

	protected override void Awake()
	{
		base.Awake();
		if (_instance == null)
		{
			_instance = this;
		}
	}

	protected override void Start()
	{
		base.Start();
		for (int i = 0; i < toggles.Count; i++)
		{
			toggles[i].onValueChanged.AddListener(OnToggleValueChanged);
		}
		relationBtn.onClick.AddListener(OnRelationBtnClick);
		closeBtn.onClick.AddListener(CloseView);
		detailViewMask.onClick.AddListener(delegate
		{
			detailView.SetActive(value: false);
			detailViewMask.gameObject.SetActive(value: false);
		});
	}

	protected override void Update()
	{
		base.Update();
	}

	private void OnToggleValueChanged(bool isOn)
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			nodes[i].SetNodeStatus(toggles[i].isOn);
		}
		detailView.SetActive(value: false);
		detailViewMask.gameObject.SetActive(value: false);
	}

	public void RigisterEntity(NpcController npcController)
	{
		npcContro = npcController;
		NpcEntity = npcController.m_Entity;
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes[i].RegisterEntity(NpcEntity);
		}
		for (int j = 0; j < nodes.Count; j++)
		{
			nodes[j].SetNodeStatus(isShow: false);
		}
		nodes[0].SetNodeStatus(isShow: true);
		roleNameText.text = Stringlang.GetStr(NpcEntity.m_NpcPrototype.nameId);
		SetCameraPosition();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPCINTERACTIONVIEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes[i].OnViewClosed();
		}
		Tools.SetLayer(npcContro.gameObject.gameObject, m_NpcOldLayer);
		if (renderCamera != null)
		{
			Object.Destroy(renderCamera.gameObject);
		}
	}

	public void CloseView()
	{
		SafeClose();
	}

	private void OnRelationBtnClick()
	{
	}

	private void SetCameraPosition()
	{
		m_NpcOldLayer = npcContro.gameObject.layer;
		Tools.SetLayer(npcContro.gameObject.gameObject, 16);
		renderCamera = AppGame.Instance.InitRenderCamera();
		RenderTexture renderTexture = new RenderTexture((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height, 1);
		rawImage.texture = renderTexture;
		renderCamera.targetTexture = renderTexture;
		Vector3 vector = npcContro.transform.position + new Vector3(0f, upDelta, 0f);
		renderCamera.transform.position = vector + npcContro.transform.forward * forwwardDelata;
		renderCamera.transform.LookAt(vector);
		camXRotation = renderCamera.transform.rotation.x;
	}
}
