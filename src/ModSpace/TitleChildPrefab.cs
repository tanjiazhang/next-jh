using System;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ModSpace;

public class TitleChildPrefab : MonoBehaviour
{
	[SerializeField]
	private TitleSlot _Slot;

	[SerializeField]
	private Button _Btn;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private RectTransform selectImage;

	private UIItemData _Data;

	public bool _Create;

	private UnityAction _Action;

	private void Awake()
	{
		_Btn.onClick.AddListener(OnSelect);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.ModNameChanged)
		{
			txt_Title.SetLocalText(_Data.GetName());
		}
		return true;
	}

	public void Init(string _title, UIItemData _data, UnityAction _action = null)
	{
		bool create = _data == null;
		_Create = create;
		_Data = _data;
		txt_Title.SetLocalText(_title);
		_Action = _action;
		SetSelected(_select: false);
	}

	public void OnSelect()
	{
		_Action?.Invoke();
		if (_Data != null)
		{
			SetSelected(_select: true);
			MonoSingleton<ModelView>.Instance._SetView.SetSelectedSlot(this);
		}
		else
		{
			SetSelected(_select: false);
		}
	}

	public void SetSelected(bool _select)
	{
		selectImage.SetActivate(_select);
	}
}
