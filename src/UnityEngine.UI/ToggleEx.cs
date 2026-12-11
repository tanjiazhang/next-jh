using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace UnityEngine.UI;

[AddComponentMenu("UI/ToggleEx", 31)]
[RequireComponent(typeof(RectTransform))]
public class ToggleEx : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement, ISelectHandler
{
	public enum ToggleExTransition
	{
		None,
		Fade
	}

	[Serializable]
	public class ToggleExEvent : UnityEvent<bool>
	{
	}

	public ToggleExTransition toggleTransition = ToggleExTransition.Fade;

	public Graphic graphic;

	public Graphic checkMark;

	[SerializeField]
	private ToggleExGroup m_Group;

	public ToggleExEvent onValueChanged = new ToggleExEvent();

	[FormerlySerializedAs("m_IsActive")]
	[Tooltip("Is the ToggleEx currently on or off?")]
	[SerializeField]
	private bool m_IsOn;

	private bool mbAllowClick;

	public ToggleExGroup group
	{
		get
		{
			return m_Group;
		}
		set
		{
			m_Group = value;
			SetToggleExGroup(m_Group, setMemberValue: true);
			PlayEffect(instant: true);
		}
	}

	public bool isOn
	{
		get
		{
			return m_IsOn;
		}
		set
		{
			Set(value);
		}
	}

	public bool AllowClick
	{
		get
		{
			return mbAllowClick;
		}
		set
		{
			mbAllowClick = value;
		}
	}

	protected ToggleEx()
	{
	}

	public virtual void Rebuild(CanvasUpdate executing)
	{
	}

	public virtual void LayoutComplete()
	{
	}

	public virtual void GraphicUpdateComplete()
	{
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AllowClick = true;
		SetToggleExGroup(m_Group, setMemberValue: false);
		PlayEffect(instant: true);
	}

	protected override void OnDisable()
	{
		SetToggleExGroup(null, setMemberValue: false);
		base.OnDisable();
	}

	protected override void OnDidApplyAnimationProperties()
	{
		if (graphic != null)
		{
			bool flag = !Mathf.Approximately(graphic.canvasRenderer.GetColor().a, 0f);
			if (m_IsOn != flag)
			{
				m_IsOn = flag;
				Set(!flag);
			}
		}
		base.OnDidApplyAnimationProperties();
	}

	private void SetToggleExGroup(ToggleExGroup newGroup, bool setMemberValue)
	{
		ToggleExGroup toggleExGroup = m_Group;
		if (m_Group != null)
		{
			m_Group.UnregisterToggleEx(this);
		}
		if (setMemberValue)
		{
			m_Group = newGroup;
		}
		if (m_Group != null && IsActive())
		{
			m_Group.RegisterToggleEx(this);
		}
		if (newGroup != null && newGroup != toggleExGroup && isOn && IsActive())
		{
			m_Group.NotifyToggleExOn(this);
		}
	}

	private void Set(bool value)
	{
		Set(value, sendCallback: true);
	}

	private void Set(bool value, bool sendCallback)
	{
		if (m_IsOn == value)
		{
			return;
		}
		if (m_Group != null && IsActive() && (value || (!m_Group.AnyToggleExsOn() && !m_Group.allowSwitchOff)))
		{
			if (m_Group.AnyToggleExsOn())
			{
				PlaySound(value);
			}
			m_IsOn = true;
			m_Group.NotifyToggleExOn(this);
		}
		m_IsOn = value;
		PlayEffect(toggleTransition == ToggleExTransition.None);
		if (sendCallback)
		{
			onValueChanged.Invoke(m_IsOn);
		}
	}

	private void PlayEffect(bool instant)
	{
		if (checkMark != null)
		{
			checkMark.gameObject.SetActive(!m_IsOn);
		}
		if (!(graphic == null))
		{
			graphic.gameObject.SetActive(m_IsOn);
		}
	}

	protected override void Start()
	{
		PlayEffect(instant: true);
	}

	private void InternalToggleEx()
	{
		if (IsActive() && IsInteractable() && !isOn)
		{
			isOn = !isOn;
		}
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && AllowClick)
		{
			InternalToggleEx();
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		InternalToggleEx();
	}

	public new void OnSelect(BaseEventData eventData)
	{
		OnSubmit(eventData);
	}

	private void PlaySound(bool value)
	{
	}

	// 还原补丁：反编译器将显式接口属性 getter 输出成了方法，改为属性
	Transform ICanvasElement.transform => base.transform;
}
