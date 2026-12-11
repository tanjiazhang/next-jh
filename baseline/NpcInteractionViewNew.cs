using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcInteractionViewNew : Form
{
	private static NpcInteractionViewNew _instance;

	[SerializeField]
	private Sprite[] sp_Weapon;

	[SerializeField]
	private Sprite[] sp_Quality;

	[Header("右边，面板/结点")]
	public List<Toggle> toggles;

	public List<NpcBaseNode> nodes;

	[Header("物品信息蒙版")]
	public Button detailViewMask;

	public static NpcInteractionViewNew Instance => _instance;

	public NpcEntity NpcEntity { get; set; }

	public NpcController npcContro { get; set; }

	public Sprite this[int type, int index]
	{
		get
		{
			Sprite result = null;
			switch (type)
			{
			case 0:
				result = sp_Weapon[index];
				break;
			case 1:
				result = sp_Quality[index];
				break;
			}
			return result;
		}
	}

	protected override void Awake()
	{
		if (_instance == null)
		{
			_instance = this;
		}
		detailViewMask.onClick.AddListener(delegate
		{
			detailViewMask.gameObject.SetActive(value: false);
		});
	}

	protected override void Start()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnToggleValueChanged);
		}
	}

	private void OnToggleValueChanged(bool isOn)
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			nodes[i].SetNodeStatus(toggles[i].isOn);
		}
		detailViewMask.gameObject.SetActive(value: false);
	}

	public void RigisterEntity(NpcController npcController)
	{
		npcContro = npcController;
		NpcEntity = npcController.m_Entity;
		npcContro.EnterChat();
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes[i].SetNodeStatus(isShow: false);
		}
		for (int j = 0; j < nodes.Count; j++)
		{
			nodes[j].RegisterEntity(NpcEntity);
		}
		nodes[0].SetNodeStatus(isShow: true);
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
	}

	public void CloseView()
	{
		npcContro.LeaveChat();
		Form.SafeClose(GetFormType());
	}
}
