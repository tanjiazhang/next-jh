using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerRelationView : SelectablePanelHolder
{
	[SerializeField]
	private RelationMapNew relationMapNew;

	[SerializeField]
	private RoleInformation roleInformation;

	public MenPaiRelation menPaiRelation;

	public Button btn_Switch;

	public Sprite[] sp_relationBtn;

	public Image img_title;

	public Sprite[] sp_relationTitle;

	public Image img_Icon;

	public TextMeshProUGUI txt_des;

	public TextMeshProUGUI txt_Name;

	private NpcEntity m_Entity;

	private TextMeshProUGUI manText;

	private TextMeshProUGUI sectText;

	private bool boolRelationMenpai;

	private Color _selectedNameColor = new Color(0.078f, 0.078f, 0.078f);

	private Color _unSelectedNameColor = new Color(0.658f, 0.658f, 0.658f);

	[Header("移动端")]
	public Toggle raletionToggle;

	public Toggle menpaiToggle;

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Relation);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Relation);
	}

	private new void Awake()
	{
		base.Awake();
		Button[] componentsInChildren = base.transform.GetComponentsInChildren<Button>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].onClick.AddListener(OnClickBtnDianJi);
		}
		btn_Switch.onClick.AddListener(OnRelationSwitch);
		manText = Tools.FindComponentByPath<TextMeshProUGUI>(btn_Switch.transform, "1");
		sectText = Tools.FindComponentByPath<TextMeshProUGUI>(btn_Switch.transform, "2");
		SetToggleEvent();
		menPaiRelation.SetActivate(active: false);
	}

	private void OnClickBtnDianJi()
	{
		AudioController.PlayBtn("system_guanxidian");
	}

	public void OnOpen()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Relation);
		AudioController.PlayBtn("system_guanxi");
		base.gameObject.SetActivate(active: true);
		if (LearnViewNew.Instance.isShowNpc)
		{
			m_Entity = LearnViewNew.Instance.npcEntity;
		}
		else
		{
			m_Entity = WorldManager.Instance.m_PlayerEntity;
		}
		boolRelationMenpai = true;
		btn_Switch.enabled = true;
		CheckEnable();
		OnRelationSwitch();
		if (AppGame.Instance.m_MobileTest)
		{
			raletionToggle.isOn = true;
		}
		RefreshInfo();
		relationMapNew.OnInit(m_Entity.guid);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		CheckSelectablePanel();
	}

	public bool ProcessEscKey()
	{
		if (CommonTipView.Instance.IsPopInfoOpening())
		{
			CommonTipView.Instance.ClosePopInfo();
			return true;
		}
		return false;
	}

	private void RefreshInfo()
	{
		if (!LearnViewNew.Instance.isShowNpc)
		{
			if (PlayerController.Instance != null && PlayerController.Instance.m_PlayerEntity != null && PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype != null)
			{
				img_Icon.sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, PlayerController.Instance.guid.ToString());
				txt_des.SetLocalText(DataManager.ParseString(null, PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype.des));
				txt_Name.SetLocalText(PlayerController.Instance.m_PlayerEntity.GetNpcName());
			}
		}
		else
		{
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, m_Entity.GetHeadIcon().ToString());
			txt_des.SetLocalText(DataManager.ParseString(null, m_Entity.NpcIntroduce_NOS));
			txt_Name.SetLocalText(m_Entity.GetNpcName());
		}
		img_Icon.SetNativeSize();
	}

	public void OnRelationSwitch()
	{
		if (LearnViewNew.Instance.isShowNpc)
		{
			boolRelationMenpai = false;
		}
		else
		{
			boolRelationMenpai = !boolRelationMenpai;
		}
		btn_Switch.image.sprite = sp_relationBtn[(!boolRelationMenpai) ? 1u : 0u];
		img_title.sprite = sp_relationTitle[(!boolRelationMenpai) ? 1u : 0u];
		if (manText != null)
		{
			manText.color = ((!boolRelationMenpai) ? _selectedNameColor : _unSelectedNameColor);
		}
		if (sectText != null)
		{
			sectText.color = (boolRelationMenpai ? _selectedNameColor : _unSelectedNameColor);
		}
		if (boolRelationMenpai)
		{
			menPaiRelation.SetActivate(active: true);
			relationMapNew.SetActivate(active: false);
			menPaiRelation.Init();
			return;
		}
		menPaiRelation.SetActivate(active: false);
		relationMapNew.SetActivate(active: true);
		relationMapNew.OnInit(m_Entity.guid);
		m_SelectablePanel.FirstSelectable = relationMapNew.selfRole.GetComponent<Selectable>();
		m_SelectablePanel.CurrentSelection(null);
		m_SelectablePanel.OnFocus();
	}

	public void OnClose()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		base.gameObject.SetActivate(active: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Teammate)
		{
			base.gameObject.SetActivate(active: true);
			if (LearnViewNew.Instance.isShowNpc)
			{
				m_Entity = LearnViewNew.Instance.npcEntity;
			}
			else
			{
				m_Entity = WorldManager.Instance.m_PlayerEntity;
			}
			btn_Switch.enabled = !LearnViewNew.Instance.isShowNpc;
			boolRelationMenpai = true;
			OnRelationSwitch();
			RefreshInfo();
		}
		return true;
	}

	private void SetToggleEvent()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			raletionToggle.onValueChanged.AddListener(OnRelationToggle);
			menpaiToggle.onValueChanged.AddListener(OnMenpaiToggle);
		}
	}

	private void OnRelationToggle(bool value)
	{
		if (value)
		{
			boolRelationMenpai = true;
			OnRelationSwitch();
		}
	}

	private void OnMenpaiToggle(bool value)
	{
		if (value)
		{
			boolRelationMenpai = false;
			OnRelationSwitch();
		}
	}

	private void CheckEnable()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			raletionToggle.enabled = !LearnViewNew.Instance.isShowNpc;
			menpaiToggle.enabled = !LearnViewNew.Instance.isShowNpc;
		}
	}
}
