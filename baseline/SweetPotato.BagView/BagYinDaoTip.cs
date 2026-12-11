using System;
using System.Collections.Generic;
using SweetPotato.ExcaliburView.ExcaliburSystem.LearnViewNew;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato.BagView;

public class BagYinDaoTip : MonoBehaviour
{
	public int index;

	public List<RectTransform> showTips;

	public RoleBag _RoleBag;

	public ItemDetailView _ItemDetailView;

	public SpellEditView _SpellEditView;

	public Button btn_stop;

	public Button btn_last;

	public Transform m_ToggleWuXueParent;

	public Toggle m_ToggleWuXue;

	private RoleBagItemListHolder _roleBagItemListHolder;

	private const int c_yingdaoId = 4;

	private SpellEditYinDaoTip _SpellEditYinDaoTip;

	private TextMeshProUGUI tiptxt;

	private float remainTime;

	private float maxTime = 10f;

	private bool enterGuide;

	private void Awake()
	{
		AddCanvasAndGraphicRaycaster(base.transform, 99);
		if (_SpellEditView == null)
		{
			_SpellEditView = UnityEngine.Object.FindObjectOfType<SpellEditView>(includeInactive: true);
		}
		tiptxt = showTips[0].transform.FindChildRecursively("ContentText").GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		ShowTipByIndex(-1);
		btn_stop.onClick.AddListener(FinishTipFromBtn);
		btn_last.onClick.AddListener(DoLastTip);
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = true;
			if ((bool)learnViewNew.m_ToggleGroup)
			{
				Canvas component = learnViewNew.m_ToggleGroup.GetComponent<Canvas>();
				if ((bool)component)
				{
					component.sortingOrder = 10;
				}
			}
		}
		if (_SpellEditView == null)
		{
			_SpellEditView = UnityEngine.Object.FindObjectOfType<SpellEditView>(includeInactive: true);
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void OnDisable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = false;
			if ((bool)learnViewNew.m_ToggleGroup)
			{
				Canvas component = learnViewNew.m_ToggleGroup.GetComponent<Canvas>();
				if ((bool)component)
				{
					component.sortingOrder = 100;
				}
			}
		}
		btn_stop.onClick.RemoveListener(FinishTipFromBtn);
		btn_last.onClick.RemoveListener(DoLastTip);
		_RoleBag.m_InputField.text = "";
		_RoleBag.isFullMatch = false;
		if (_roleBagItemListHolder != null)
		{
			if (_roleBagItemListHolder.root != null)
			{
				RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			}
			PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
		}
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
		_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: true);
		}
	}

	private void Start()
	{
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void Update()
	{
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		remainTime += Time.unscaledDeltaTime;
		if (remainTime >= maxTime && index < showTips.Count && enterGuide && index >= 0)
		{
			FinishTipFromBtn();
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
			tiptxt.SetLocalText(tiptxt.text.Replace(LocalString.clickleftbtn, LocalString.click));
		}
		else if (isKey)
		{
			tiptxt.SetLocalText(tiptxt.text.Replace(LocalString.okbtn, LocalString.clickleftbtn));
		}
		else
		{
			tiptxt.SetLocalText(tiptxt.text.Replace(LocalString.clickleftbtn, LocalString.okbtn));
		}
	}

	public void StartTip()
	{
		enterGuide = true;
		index = -1;
		DoNextTip();
	}

	private void FinishTipFromBtn()
	{
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.m_IsYingDao = false;
		}
		FinishTip();
		WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(4);
	}

	public void FinishTip()
	{
		enterGuide = false;
		this.SetActivate(active: false);
	}

	public void DoLastTip()
	{
		index--;
		btn_last.SetActivate(index != 0);
		if (index >= showTips.Count)
		{
			this.SetActivate(active: false);
			return;
		}
		remainTime = 0f;
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
		{
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
			RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			_roleBagItemListHolder.OnMouseClick(null);
			_RoleBag.OpenAllBag();
			_RoleBag.isFullMatch = true;
			_RoleBag.m_InputField.text = LocalString.wanfasenluo;
			_RoleBag.btn_Find.onClick.Invoke();
			_roleBagItemListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			AddCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet2 = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet2.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet2.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			break;
		}
		case 1:
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.AddListener(OnButtonClick2);
			break;
		}
	}

	public void DoNextTip()
	{
		index++;
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		remainTime = 0f;
		btn_last.SetActivate(active: false);
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
		{
			_RoleBag.OpenAllBag();
			_RoleBag.isFullMatch = true;
			_RoleBag.m_InputField.text = LocalString.wanfasenluo;
			_RoleBag.btn_Find.onClick.Invoke();
			_roleBagItemListHolder = _RoleBag.m_RoleBagItemListAdapter.GetCellViewsHolder(0);
			AddCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
			PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
			pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
			break;
		}
		case 1:
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
			AddCanvasAndGraphicRaycaster(_ItemDetailView.btn_Equip.transform);
			_ItemDetailView.btn_Use.onClick.AddListener(OnButtonClick2);
			break;
		case 2:
		{
			if (m_ToggleWuXueParent == null)
			{
				m_ToggleWuXueParent = m_ToggleWuXue.gameObject.transform;
			}
			AddCanvasAndGraphicRaycaster(m_ToggleWuXueParent);
			TextMeshProUGUI textMeshProUGUI = m_ToggleWuXueParent.FindChildCustom<TextMeshProUGUI>("Text");
			string text = textMeshProUGUI.text;
			textMeshProUGUI.SetLocalText(" " + text + " ");
			textMeshProUGUI.SetLocalText(text);
			textMeshProUGUI.SetLocalText(text);
			m_ToggleWuXue.onValueChanged.AddListener(OnButtonClick3);
			break;
		}
		}
	}

	private void OnButtonClick2()
	{
		_ItemDetailView.btn_Use.onClick.RemoveListener(OnButtonClick2);
		RemoveCanvasAndGraphicRaycaster(_ItemDetailView.btn_Use.transform);
		DoNextTip();
	}

	private void OnButtonClick1(PointerEventData obj)
	{
		PointerInOutClickComponnet pointerInOutClickComponnet = _roleBagItemListHolder.PointerInOutClickComponnet;
		pointerInOutClickComponnet.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet.On_MouseClick, new Action<PointerEventData>(OnButtonClick1));
		RemoveCanvasAndGraphicRaycaster(_roleBagItemListHolder.root);
		DoNextTip();
	}

	private void OnButtonClick3(bool arg0)
	{
		RemoveCanvasAndGraphicRaycaster(m_ToggleWuXueParent);
		m_ToggleWuXue.onValueChanged.RemoveListener(OnButtonClick3);
		AppGame.Instance.WaitFrameDo(2, delegate
		{
			if (_SpellEditView == null)
			{
				_SpellEditView = UnityEngine.Object.FindObjectOfType<SpellEditView>(includeInactive: true);
			}
			_SpellEditView._SpellEditYinDaoTip.StartTip();
		});
		DoNextTip();
	}

	public static void AddCanvasAndGraphicRaycaster(Transform transform, int order = -1)
	{
		Canvas orAddComponent = transform.GetOrAddComponent<Canvas>();
		transform.SetActivate(active: true);
		if (!transform.gameObject.activeInHierarchy)
		{
			Transform parent = transform.parent;
			while (parent != null && !parent.gameObject.activeInHierarchy)
			{
				parent.SetActivate(active: true);
				parent = parent.parent;
			}
		}
		orAddComponent.overrideSorting = true;
		orAddComponent.sortingOrder = ((order == -1) ? 100 : order);
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		transform.GetOrAddComponent<GraphicRaycaster>();
		orAddComponent.overrideSorting = true;
	}

	public static void RemoveCanvasAndGraphicRaycaster(Transform transform)
	{
		GraphicRaycaster component = transform.GetComponent<GraphicRaycaster>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		Canvas component2 = transform.GetComponent<Canvas>();
		if (component2 != null)
		{
			UnityEngine.Object.DestroyImmediate(component2);
		}
	}

	public void ShowTipByIndex(int index)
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
}
