using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class AnimationForm : Form
{
	[Serializable]
	public class UIAnimStruct
	{
		public GameObject animGameObj;

		public Vector3 animFromPos;

		private Vector3 animToPos;

		public float startTime;

		public float durationTime = 0.3f;

		public Vector3 AnimToPos
		{
			get
			{
				return animToPos;
			}
			set
			{
				animToPos = new Vector3(value.x, value.y, value.z);
			}
		}
	}

	protected int _runAnimCount;

	public List<UIAnimStruct> animList = new List<UIAnimStruct>();

	private List<UIAnimStruct> mAnimList = new List<UIAnimStruct>();

	[HideInInspector]
	public virtual bool IsRunAnim()
	{
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
	}

	private bool HaveAnim(GameObject go)
	{
		foreach (UIAnimStruct mAnim in mAnimList)
		{
			if (mAnim.animGameObj == go)
			{
				return true;
			}
		}
		return false;
	}

	public override void Open()
	{
		base.Open();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}
}
