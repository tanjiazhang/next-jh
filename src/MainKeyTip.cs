using System;
using SweetPotato;
using UnityEngine;

public class MainKeyTip : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private CanvasGroup group;

	[SerializeField]
	private float waitTime = 6f;

	[SerializeField]
	private float hideTime = 2f;

	[SerializeField]
	private float showTime = 1.5f;

	private float curTime;

	private bool show;

	public float refreshTime = 5f;

	[SerializeField]
	private MainKeyItem[] list;

	[SerializeField]
	private GameObject keys;

	private void Awake()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			base.gameObject.SetActivate(active: false);
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		OnRefresh();
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private void Update()
	{
		curTime += Time.unscaledDeltaTime;
		if (curTime >= waitTime)
		{
			OnRefresh();
			curTime = 0f;
		}
		if (root.gameObject.activeSelf)
		{
			RefreshKey(!WorldManager.Instance.IsShouBing());
		}
	}

	public void OnRefresh()
	{
		show = AppGame.Instance.showRightTip;
		root.SetActivate(show);
		if (show)
		{
			for (int i = 0; i < list.Length; i++)
			{
				list[i].Init();
			}
			group.alpha = 1f;
		}
	}

	private void OnShow()
	{
		root.gameObject?.SetActive(value: true);
	}

	private void Hide()
	{
		root.gameObject?.SetActive(value: false);
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.EquipItem)
		{
			OnRefresh();
		}
		else if (args.Type == MPETypes.Switch_Rein)
		{
			OnRefresh();
		}
		return true;
	}

	private void RefreshKey(bool isKey = true)
	{
		for (int i = 0; i < list.Length; i++)
		{
			if (isKey)
			{
				list[i].Init();
			}
			else
			{
				list[i].SetActivate(active: false);
			}
		}
		keys.SetActivate(!isKey);
	}
}
