using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopPerformer : MonoBehaviour
{
	public Image img_Bg;

	public TextMeshProUGUI txt_Content;

	public RectTransform rtf_Parent;

	public RectTransform rtf_Start;

	public RectTransform rtf_End;

	public RectTransform rtf_SlowStart;

	public RectTransform rtf_SlowEnd;

	public RectTransform rtf_Performer;

	public RectTransform rtf_Pool;

	public Image img_This;

	[Range(1f, 50f)]
	public float maxSpeed = 5f;

	[Range(0.1f, 1f)]
	public float smallestNormalizedSpeed = 0.3f;

	public float currentSpeed;

	public float timer;

	public float posY;

	public float alpha;

	private float posX;

	private float startY;

	private float endY;

	private float slowSy;

	private float slowEY;

	private float speedFactor;

	private bool moving;

	private bool outPerform;

	private const int Color_R = 246;

	private const int Color_G = 244;

	private const int Color_B = 244;

	private int performIndex;

	private string[] performParam;

	public bool Moving => moving;

	private void Update()
	{
		Move();
	}

	public void PopMsg(string param, bool withPortrait = false)
	{
		if (withPortrait)
		{
			rtf_Performer.anchoredPosition = rtf_Start.anchoredPosition;
			posX = rtf_Performer.anchoredPosition.x;
			posY = rtf_Performer.anchoredPosition.y;
			startY = posY;
			slowSy = rtf_SlowStart.anchoredPosition.y;
			slowEY = rtf_SlowEnd.anchoredPosition.y;
			endY = rtf_End.anchoredPosition.y;
		}
		else
		{
			RectTransform[] performPos = MainView.instance.performPos;
			rtf_Performer.anchoredPosition = Tools.UICoordinateTransform(rtf_Pool, performPos[0].position);
			rtf_Performer.position = performPos[0].position;
			posX = rtf_Performer.anchoredPosition.x;
			posY = rtf_Performer.anchoredPosition.y;
			startY = posY;
			slowSy = Tools.UICoordinateTransform(rtf_Pool, performPos[1].position).y;
			slowEY = Tools.UICoordinateTransform(rtf_Pool, performPos[2].position).y;
			endY = Tools.UICoordinateTransform(rtf_Pool, performPos[3].position).y;
		}
		outPerform = !withPortrait;
		performParam = param.Split('|');
		performIndex = 0;
		RestData();
	}

	private void Move()
	{
		if (!moving)
		{
			return;
		}
		timer += Time.deltaTime;
		if (posY < slowSy)
		{
			float t = (slowSy - posY) / (slowSy - startY);
			speedFactor = Mathf.Lerp(1f, smallestNormalizedSpeed, t) * 2f;
			alpha = Mathf.Lerp(0f, 255f, t);
		}
		else if (posY >= slowSy && posY < slowEY)
		{
			speedFactor = smallestNormalizedSpeed;
			alpha = 255f;
		}
		else if (posY >= slowEY && posY < endY)
		{
			float t2 = (endY - posY) / (endY - slowEY);
			speedFactor = Mathf.Lerp(1f, smallestNormalizedSpeed, t2) * 2f;
			alpha = Mathf.Lerp(255f, 0f, t2);
		}
		else
		{
			posY = endY;
			moving = false;
			if (!outPerform)
			{
				rtf_Parent.gameObject.SetActive(value: false);
			}
			if (++performIndex < performParam.Length)
			{
				RestData();
				return;
			}
		}
		currentSpeed = maxSpeed * speedFactor;
		posY += currentSpeed;
		rtf_Performer.anchoredPosition = new Vector2(posX, posY);
		img_This.color = new Color(246f, 244f, 244f, alpha);
		txt_Content.color = new Color(246f, 244f, 244f, alpha);
	}

	public void RestData()
	{
		alpha = 0f;
		speedFactor = 0f;
		if (outPerform)
		{
			txt_Content.SetLocalText(performParam[performIndex]);
		}
		else
		{
			int num = int.Parse(performParam[performIndex]);
			txt_Content.SetLocalText(Stringlang.GetStr(num));
			rtf_Parent.gameObject.SetActive(value: true);
		}
		img_Bg.color = new Color(246f, 244f, 244f, alpha);
		txt_Content.color = new Color(246f, 244f, 244f, alpha);
		rtf_Performer.anchoredPosition = new Vector2(posX, startY);
		posY = startY;
		moving = true;
	}
}
