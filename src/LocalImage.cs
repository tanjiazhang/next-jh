using System;
using UnityEngine;
using UnityEngine.UI;

public class LocalImage : MonoBehaviour
{
	public Image image;

	public string path;

	private void Awake()
	{
		image = GetComponent<Image>();
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
		}
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.SwitchLanguage)
		{
			UpdateImage();
		}
		return true;
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
		}
	}

	private void UpdateImage()
	{
		if (image != null)
		{
			image.SetLocalImage(path);
		}
	}
}
