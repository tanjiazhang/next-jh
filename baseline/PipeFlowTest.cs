using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class PipeFlowTest : MonoBehaviour
{
	private static PipeFlowTest _instance;

	public static PipeFlowTest Instance => _instance;

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		List<Vector3> list = new List<Vector3>();
		list.Add(new Vector3(0f, -1000f, 10.39f));
		list.Add(new Vector3(0.75f, -1000f, 9.96f));
		list.Add(new Vector3(1.5f, -1000f, 9.53f));
		list.Add(new Vector3(2.25f, -1000f, 9.09f));
		list.Add(new Vector3(2.25f, -1000f, 8.23f));
		list.Add(new Vector3(3f, -1000f, 7.79f));
		list.Add(new Vector3(3f, -1000f, 6.93f));
		list.Add(new Vector3(3.75f, -1000f, 6.49f));
		list.Add(new Vector3(3.75f, -1000f, 5.63f));
		list.Add(new Vector3(4.5f, -1000f, 5.2f));
		list.Add(new Vector3(4.5f, -1000f, 1f));
		Singleton<PipeFlow>.Instance.DrawAirDuct(new Vector3(0f, -1000f, 0f), list, 0.05f);
	}

	private void Update()
	{
	}
}
