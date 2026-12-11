using System;
using SweetPotato;
using UnityEngine;

public class SelectPanel : MonoBehaviour
{
	public Action<Item> OnSelect;

	public UIItemGrid Grid;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void closePanel()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
