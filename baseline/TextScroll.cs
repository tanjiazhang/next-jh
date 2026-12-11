using System.Collections.Generic;
using SweetPotato;
using UnityEngine.UI;

public class TextScroll : DirtyNode
{
	public delegate void HandlerAppear();

	public delegate void HandlerDisappear();

	public HandlerAppear Appear;

	public HandlerAppear Disappear;

	public Text LabelTemplate;

	public float StartPointX = 100f;

	public float EndPointX = -100f;

	public float SliderSpeed = 10f;

	public float Spacing = 40f;

	private List<Text> mLabels;

	public TextScroll()
	{
		mLabels = new List<Text>();
	}

	public void PushString(string str)
	{
		if (0 == 0 && Appear != null)
		{
			Appear();
		}
	}

	protected override void Update()
	{
		base.Update();
		for (int i = 0; i < mLabels.Count; i++)
		{
			Text text = mLabels[i];
			if (text != null)
			{
				_ = text.gameObject.activeSelf;
			}
		}
	}
}
