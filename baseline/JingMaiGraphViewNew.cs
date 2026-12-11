using System;
using System.Collections.Generic;
using SweetPotato;
using SweetPotato.JingMai;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiGraphViewNew : SelectablePanelHolder
{
	public static JingMaiGraphViewNew Instance;

	[Header("页面选择")]
	[SerializeField]
	private Toggle[] toggle_Panel;

	private List<TextMeshProUGUI> m_ToggleTextList = new List<TextMeshProUGUI>();

	[SerializeField]
	private Color[] color_ToggleText;

	private int m_ToggleIndex;

	[Header("经脉")]
	[SerializeField]
	private JingMaiPanel panel_JingMai;

	[Header("五脏")]
	[SerializeField]
	private WuZangPanel panel_WuZang;

	[Header("信息")]
	[SerializeField]
	private JingMaiDetailPanel panel_Detail;

	[Header("修为感悟")]
	[SerializeField]
	private TextMeshProUGUI txt_XiuWei;

	[SerializeField]
	private TextMeshProUGUI txt_GanWu;

	private NpcEntity m_NpcEntity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	private new void Awake()
	{
		base.Awake();
		Instance = this;
		Toggle[] array = toggle_Panel;
		foreach (Toggle toggle in array)
		{
			toggle.onValueChanged.AddListener(OnToggleValueChange);
			m_ToggleTextList.Add(toggle.GetComponentInChildren<TextMeshProUGUI>());
		}
	}

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingMai);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.JingMai);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		RenderTexture renderTexture = panel_JingMai.panel_ZhouTian.rimg_BG.texture as RenderTexture;
		if (renderTexture != null)
		{
			if (LearnViewNew.Instance.rttCamera != null)
			{
				LearnViewNew.Instance.rttCamera.targetTexture = null;
			}
			renderTexture.Release();
			UnityEngine.Object.DestroyImmediate(renderTexture, allowDestroyingAssets: true);
			renderTexture = null;
		}
	}

	public void OnOpen()
	{
		base.gameObject.SetActive(value: true);
		panel_Detail.GetComponent<Canvas>().sortingOrder = LearnViewNew.Instance.CanvasSorting + 4;
		LearnViewNew.Instance.ShowOrHideResource(isShow: true);
		m_ToggleIndex = 0;
		toggle_Panel[m_ToggleIndex].SetIsOnWithoutNotify(value: true);
		SwtichPanel();
		panel_Detail.ClosePanel(isEnforce: true);
		txt_XiuWei.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
		txt_GanWu.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
	}

	public void RefreshPanel()
	{
		LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei);
		txt_XiuWei.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
		txt_GanWu.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
	}

	private void OnToggleValueChange(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		for (int i = 0; i < toggle_Panel.Length; i++)
		{
			if (toggle_Panel[i].isOn)
			{
				if (m_ToggleIndex != i)
				{
					m_ToggleIndex = i;
					SwtichPanel();
					CloseDetailPanel();
				}
				break;
			}
		}
	}

	private void SwtichPanel()
	{
		foreach (TextMeshProUGUI toggleText in m_ToggleTextList)
		{
			toggleText.color = color_ToggleText[0];
		}
		m_ToggleTextList[m_ToggleIndex].color = color_ToggleText[1];
		if (m_ToggleIndex == 0)
		{
			panel_JingMai.OpenPanel();
			panel_WuZang.ClosePanel();
		}
		else if (m_ToggleIndex == 1)
		{
			panel_JingMai.ClosePanel();
			panel_WuZang.OpenPanel();
		}
	}

	public void OpenDetailPanel(int nodeId)
	{
		panel_Detail.OpenPanel(nodeId);
	}

	public void CloseDetailPanel()
	{
		panel_Detail.ClosePanel();
	}

	public bool ProcessEscKey()
	{
		if (panel_JingMai.gameObject.activeSelf && panel_JingMai.ProcessEscKey())
		{
			return true;
		}
		if (panel_Detail.gameObject.activeSelf)
		{
			panel_Detail.ClosePanel();
			return true;
		}
		return false;
	}

	public void OnClose()
	{
		panel_Detail.ClosePanel(isEnforce: true);
		panel_JingMai.ClosePanel();
		panel_WuZang.ClosePanel();
		base.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.UPDATE_JINGMAI_VIEW:
			RefreshPanel();
			break;
		case MPETypes.Switch_Teammate:
			panel_Detail.ClosePanel(isEnforce: true);
			RefreshPanel();
			break;
		}
		return true;
	}

	public List<NodeAttriItemData> GetJingMaiNodeAttri(int nodeId)
	{
		return m_NpcEntity.m_JingMaiGraphMgr.GetAttri(nodeId);
	}

	public int GetNeedXiuWei(int nodeId)
	{
		return m_NpcEntity.m_JingMaiGraphMgr.GetNeedXiuWei(nodeId, 0L);
	}

	public void ActiveNode(int nodeGroup)
	{
		m_NpcEntity.m_JingMaiGraphMgr.UpGradeNode(nodeGroup, bForceUpdate: false, mbInit: false, 0L);
	}

	public bool IsNodeCanActive(int nodeId)
	{
		return m_NpcEntity.m_JingMaiGraphMgr.IsNodeCanActive(nodeId);
	}

	public List<NodeAttriItemData> GetWuZangEquipedAttri()
	{
		return m_NpcEntity.m_JingMaiGraphMgr.GetPlayerWuZangEquipedAttri();
	}

	public bool IsNodeActive(int nodeId)
	{
		if (m_NpcEntity == null)
		{
			return false;
		}
		return m_NpcEntity.m_JingMaiGraphMgr.IsNodeActive(nodeId);
	}

	public int GetRemainAttriPoint()
	{
		return m_NpcEntity.m_JingMaiGraphMgr.GetAttriPointCount() - m_NpcEntity.m_JingMaiGraphMgr.GetUsedAttriPointCount();
	}

	public void UseAttriPoint(int type, int count)
	{
		m_NpcEntity.m_JingMaiGraphMgr.UseAttriPoint(type, count);
	}

	public int GetAttriUsedPointByType(int type)
	{
		return m_NpcEntity.m_JingMaiGraphMgr.GetUsedPointByType(type);
	}

	public void ChangeJingMaiPanelZoomState(bool canZoom)
	{
		panel_JingMai.CanZoom = canZoom;
	}

	public List<long> GetYunGongEquipedSpell()
	{
		return m_NpcEntity.m_GuanTongManager.GetEquipSpell(m_NpcEntity.m_GuanTongManager.curEditPlanId);
	}

	public TAOLU_TYPE GetNpcTaoLu()
	{
		return m_NpcEntity.m_SpellManager.curTaoluType;
	}

	public List<long> GetLearntXinFaSpellList(TAOLU_TYPE type)
	{
		return m_NpcEntity.GetLearntSpellByType(SpellType.ST_GONGTI, type);
	}

	public bool HasZhouTianOrWuZangData()
	{
		if (!m_NpcEntity.m_JingMaiEditManager.HasData())
		{
			return m_NpcEntity.m_JingMaiGraphMgr.m_DirEquipedNodeWuZang.Count > 0;
		}
		return true;
	}

	public void EquipYunGongXinFa(int index, long xinFaId)
	{
		m_NpcEntity.m_GuanTongManager.EquipSpell(index, xinFaId, 0);
	}

	public void UnequipYunGongXinFa(long xinFaId)
	{
		m_NpcEntity.m_GuanTongManager.UnEquipSpell(xinFaId, 0);
	}

	public void ResetZhoutTianAndWuZang()
	{
		m_NpcEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
		m_NpcEntity.m_JingMaiGraphMgr.UnEquipWuZangNodeAll();
	}

	public RawImage GetZhouTianRawImg()
	{
		if (panel_JingMai.panel_ZhouTian.rimg_BG.texture == null)
		{
			panel_JingMai.panel_ZhouTian.rimg_BG.texture = new RenderTexture(1024, 1024, 0, RenderTextureFormat.ARGB4444);
		}
		return panel_JingMai.panel_ZhouTian.rimg_BG;
	}

	public void CreateNormalGridMap()
	{
		m_NpcEntity.m_JingMaiEditManager.CreateNormalGridMap();
	}

	public List<int> GetZhouTianLinkedNodeList()
	{
		return m_NpcEntity.m_JingMaiEditManager.GetZhouTianLinkedNodeList();
	}

	public int GetZhouTianUseableZhenLiValue()
	{
		return GetTotalZhenLiValue() - m_NpcEntity.m_JingMaiGraphMgr.GetWuZangUsedZhenLiValue();
	}

	public int GetRemainZhenLiValue()
	{
		return m_NpcEntity.m_GuanTongManager.GetEditZhenLiValue();
	}

	public int GetTotalZhenLiValue()
	{
		return m_NpcEntity.m_GuanTongManager.GetTotalZhenLiValue();
	}

	public void ResetAllZhouTian()
	{
		m_NpcEntity.m_JingMaiEditManager.ResetAllActiveZhouTian();
	}

	public void SuccessZhouTian(List<int> nodeList, List<long> newSpellList)
	{
		m_NpcEntity.m_JingMaiEditManager.SuccessZhouTian(nodeList, newSpellList);
	}

	public void SetZhenLiValue(int value)
	{
		m_NpcEntity.m_GuanTongManager.SetZhenLiValue(value);
	}

	public bool IsWuZangNodeEquiped(int nodeId)
	{
		return m_NpcEntity.m_JingMaiGraphMgr.IsWuZangNodeEquiped(nodeId);
	}

	public void EquipWuZangNode(int nodeId)
	{
		m_NpcEntity.m_JingMaiGraphMgr.EquipWuZangNode(nodeId);
	}

	public void UnequipWuZangNode(int nodeId)
	{
		m_NpcEntity.m_JingMaiGraphMgr.UnEquipWuZangNode(nodeId);
	}
}
