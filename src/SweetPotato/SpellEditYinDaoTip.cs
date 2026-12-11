using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato.BagView;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class SpellEditYinDaoTip : MonoBehaviour
{
	public int index;

	public List<RectTransform> showTips;

	public Button btn_stop;

	public Button btn_last;

	public ToggleEx m_NormalMiJi;

	public ToggleEx m_StealMiJi;

	public Transform m_BeiDongGrid;

	private const int c_yingdaoId = 4;

	private Transform m_XiaLaKuang1Trans;

	private Transform m_SkillTrans;

	private bool m_IsInStartTip;

	public GameObject shubiao;

	public GameObject shoubing;

	public GameObject hand;

	public GameObject arrow;

	private float remainTime;

	private float maxTime = 10f;

	private bool enterGuide;

	public SpellEditView m_SpellEditView;

	private void Awake()
	{
		BagYinDaoTip.AddCanvasAndGraphicRaycaster(base.transform, 99);
		if (!m_IsInStartTip)
		{
			base.transform.SetActivate(active: false);
		}
		btn_last?.SetActivate(active: false);
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	public void StartTip()
	{
		m_IsInStartTip = true;
		enterGuide = true;
		base.transform.SetActivate(active: true);
		index = -1;
		DoNextTip();
	}

	private void OnEnable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = true;
		}
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = true;
			if (LearnViewNew.Instance != null)
			{
				LearnViewNew.Instance.m_IsYingDao = true;
				if ((bool)LearnViewNew.Instance.m_ToggleGroup)
				{
					Canvas component = LearnViewNew.Instance.m_ToggleGroup.GetComponent<Canvas>();
					if ((bool)component)
					{
						component.sortingOrder = 10;
					}
				}
			}
		}
		ShowTipByIndex(-1);
		btn_stop.onClick.AddListener(FinishTip);
		btn_last.onClick.AddListener(DoLastTip);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void Update()
	{
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		remainTime += Time.unscaledDeltaTime;
		if (remainTime >= maxTime && index < showTips.Count && enterGuide && index >= 0)
		{
			FinishTip();
		}
	}

	private void OnDisable()
	{
		m_IsInStartTip = false;
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = false;
		}
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = false;
			if ((bool)LearnViewNew.Instance.m_ToggleGroup)
			{
				Canvas component = LearnViewNew.Instance.m_ToggleGroup.GetComponent<Canvas>();
				if ((bool)component)
				{
					component.sortingOrder = 100;
				}
			}
		}
		btn_stop.onClick.RemoveListener(FinishTip);
		btn_last.onClick.RemoveListener(DoLastTip);
		if (m_SkillTrans != null)
		{
			MiJiSpellItemSlot component2 = m_SkillTrans.GetComponent<MiJiSpellItemSlot>();
			if (component2 != null)
			{
				component2.OnDragSuccess = null;
				component2.SetIconDragCanvas = false;
			}
		}
		if (m_BeiDongGrid != null && m_BeiDongGrid.childCount > 0)
		{
			for (int i = 0; i < m_BeiDongGrid.childCount; i++)
			{
				Transform child = m_BeiDongGrid.GetChild(i);
				if (child != null)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(child);
				}
			}
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: true);
		}
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			shubiao.SetActivate(active: false);
			shoubing.SetActivate(active: false);
			hand.SetActive(value: true);
			arrow.SetActive(value: false);
		}
		else
		{
			shubiao.SetActivate(isKey);
			shoubing.SetActivate(!isKey);
			hand.SetActive(value: false);
			arrow.SetActive(value: true);
		}
	}

	public void FinishTip()
	{
		enterGuide = false;
		this.SetActivate(active: false);
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = false;
		}
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(4);
			LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
			if (learnViewNew != null)
			{
				learnViewNew.m_IsYingDao = false;
			}
			if (LearnViewNew.Instance != null && !LearnViewNew.Instance.IsClosed())
			{
				LearnViewNew.Instance?.OnClickClose();
			}
		});
	}

	private void DoLastTip()
	{
		index--;
		btn_last.SetActivate(active: false);
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		switch (index)
		{
		case 0:
		{
			m_SkillTrans = GetCurStealSpellTrans();
			Button component4 = m_SkillTrans.parent.parent.GetComponent<Button>();
			m_XiaLaKuang1Trans = component4.transform.FindChildCustom<Transform>("bg");
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_XiaLaKuang1Trans);
			component4.onClick.RemoveListener(OnButtonClick1);
			m_NormalMiJi.isOn = true;
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_StealMiJi.transform.parent);
			m_StealMiJi.onValueChanged.AddListener(OnButtonClick0);
			break;
		}
		case 1:
		{
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_SkillTrans);
			Button component = m_SkillTrans.GetComponent<Button>();
			component.interactable = true;
			Button button = component.transform.FindChildCustom<Button>("imagexiu_selected");
			if (button != null)
			{
				button.interactable = true;
			}
			MiJiSpellItemSlot component2 = m_SkillTrans.GetComponent<MiJiSpellItemSlot>();
			component2.OnDragSuccess = null;
			component2.SetIconDragCanvas = false;
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_BeiDongGrid.GetChild(0));
			m_SkillTrans = GetCurStealSpellTrans();
			Button component3 = m_SkillTrans.parent.parent.GetComponent<Button>();
			m_XiaLaKuang1Trans = component3.transform.FindChildCustom<Transform>("bg");
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_XiaLaKuang1Trans);
			component3.onClick.Invoke();
			component3.onClick.AddListener(OnButtonClick1);
			btn_last.SetActivate(active: true);
			break;
		}
		case 2:
			break;
		}
	}

	private void DoNextTip()
	{
		index++;
		btn_last.SetActivate(active: false);
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		remainTime = 0f;
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_StealMiJi.transform.parent);
			m_StealMiJi.onValueChanged.AddListener(OnButtonClick0);
			btn_last.SetActivate(active: false);
			break;
		case 1:
		{
			m_SkillTrans = GetCurStealSpellTrans();
			Button component3 = m_SkillTrans.parent.parent.GetComponent<Button>();
			m_XiaLaKuang1Trans = component3.transform.FindChildCustom<Transform>("bg");
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_XiaLaKuang1Trans);
			component3.onClick.AddListener(OnButtonClick1);
			btn_last.SetActivate(active: false);
			component3.onClick.Invoke();
			break;
		}
		case 2:
		{
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_SkillTrans);
			Button component = m_SkillTrans.GetComponent<Button>();
			component.interactable = false;
			Button button = component.transform.FindChildCustom<Button>("imagexiu_selected");
			if (button != null)
			{
				button.interactable = false;
			}
			MiJiSpellItemSlot component2 = m_SkillTrans.GetComponent<MiJiSpellItemSlot>();
			component2.OnDragSuccess = OnButtonClick2;
			component2.SetIconDragCanvas = true;
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(m_BeiDongGrid.GetChild(0));
			btn_last.SetActivate(active: false);
			break;
		}
		}
	}

	private void OnButtonClick0(bool arg0)
	{
		BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_StealMiJi.transform.parent);
		m_StealMiJi.onValueChanged.RemoveListener(OnButtonClick0);
		DoNextTip();
	}

	private void OnButtonClick1()
	{
		BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_XiaLaKuang1Trans);
		m_SkillTrans.parent.parent.GetComponent<Button>().onClick.RemoveListener(OnButtonClick1);
		DoNextTip();
	}

	private void OnButtonClick2()
	{
		MiJiSpellItemSlot component = m_SkillTrans.GetComponent<MiJiSpellItemSlot>();
		component.OnDragSuccess = null;
		component.SetIconDragCanvas = false;
		if (m_BeiDongGrid != null && m_BeiDongGrid.childCount > 0)
		{
			for (int i = 0; i < m_BeiDongGrid.childCount; i++)
			{
				Transform child = m_BeiDongGrid.GetChild(i);
				if (child != null)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(child);
				}
			}
		}
		BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(m_SkillTrans);
		Button component2 = m_SkillTrans.GetComponent<Button>();
		component2.interactable = true;
		Button button = component2.transform.FindChildCustom<Button>("imagexiu_selected");
		if (button != null)
		{
			button.interactable = true;
		}
		DoNextTip();
	}

	private void ShowTipByIndex(int index)
	{
		for (int i = 0; i < showTips.Count; i++)
		{
			if (i < showTips.Count && i == index)
			{
				showTips[i].SetActivate(active: true);
			}
			else
			{
				showTips[i].SetActivate(active: false);
			}
		}
	}

	private RectTransform GetCurStealSpellTrans(int spellId = -1)
	{
		RectTransform result = null;
		if (m_SpellEditView != null)
		{
			List<UIItemSlot> itemSlots = m_SpellEditView.listGridSteal.GetItemSlots();
			if (itemSlots.Count == 1)
			{
				MiJiItemSlot miJiItemSlot = itemSlots[0] as MiJiItemSlot;
				if (miJiItemSlot != null)
				{
					List<UIItemSlot> itemSlots2 = miJiItemSlot.gridSubType.GetItemSlots();
					if (spellId == -1 && itemSlots2.Count > 0)
					{
						return itemSlots2.FirstOrDefault().GetComponent<RectTransform>();
					}
					foreach (UIItemSlot item in itemSlots2)
					{
						MiJiSpellItemSlot miJiSpellItemSlot = item as MiJiSpellItemSlot;
						if (!(miJiSpellItemSlot == null) && miJiSpellItemSlot.itemData.spellId == spellId)
						{
							result = miJiSpellItemSlot.GetComponent<RectTransform>();
							break;
						}
					}
				}
			}
		}
		return result;
	}
}
