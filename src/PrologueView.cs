using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;

public class PrologueView : Form
{
	public Image bg;

	public Queue<string> desList = new Queue<string>();

	public TextMeshProUGUI txt_horizontalDes;

	public TextMeshProUGUI txt_verticalDes;

	public float waitTime = 0.2f;

	public string des = "";

	public GameObject[] go_Point;

	public GameObject[] go_War;

	public GameObject[] go_Dot;

	public GameObject[] go_Map;

	public bool isEnd;

	public Dictionary<string, int> dic_point = new Dictionary<string, int>();

	public string[] stringList;

	public Transform[] textPos;

	public GameObject textBg;

	public Transform textBgContent;

	public int textIndex = -1;

	public float textDisTime;

	public float pointWaitTime;

	public float warWaitTime;

	public float dotWaitTime;

	public float mapWaitTime;

	public bool m_init;

	public Button btn_close;

	public float endTime;

	public PlayableDirector m_playableDirector;

	public bool m_Continue;

	private new void Awake()
	{
		dic_point["s"] = 0;
		dic_point["t"] = 1;
		dic_point["y"] = 2;
		dic_point["z"] = 3;
		dic_point["b"] = 4;
		dic_point["j"] = 5;
		dic_point["l"] = 6;
		dic_point["f"] = 7;
		dic_point["q"] = 8;
		dic_point["d"] = 9;
		dic_point["h"] = 10;
		dic_point["S"] = 11;
		dic_point["x"] = 12;
		dic_point["g"] = 13;
		for (int i = 0; i < go_Point.Length; i++)
		{
			go_Point[i].GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
		for (int j = 0; j < go_War.Length; j++)
		{
			go_War[j].GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
		for (int k = 0; k < go_Dot.Length; k++)
		{
			go_Dot[k].GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
		for (int l = 0; l < go_Map.Length; l++)
		{
			go_Map[l].GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
		PointerInOutClickComponnet orAddComponent = btn_close.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowTip;
		orAddComponent.On_MouseOut = OnHideTip;
		orAddComponent.On_MouseClick = CloseView;
	}

	public void Open(bool _Continue = false)
	{
		m_Continue = _Continue;
	}

	public override bool ProcessEscKey()
	{
		return false;
	}

	private void OnShowTip(PointerEventData obj)
	{
		btn_close.GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
	}

	private void OnHideTip(PointerEventData obj)
	{
		btn_close.GetComponent<CanvasGroup>().DOFade(0.5f, 0.3f);
	}

	private new void Start()
	{
		AudioController.StopMusic();
		if (base.Depth == 0)
		{
			SetDepth(9999, 5);
		}
	}

	public void PlaySound()
	{
	}

	public void CloseView(PointerEventData obj)
	{
		m_playableDirector.time = endTime;
		OnFinish();
	}

	public void OnFinish()
	{
		btn_close.GetComponent<CanvasGroup>().alpha = 0f;
		isEnd = true;
		AudioController.ResumeMusic();
	}

	public void SetStartInit()
	{
		m_init = true;
		if (m_Continue)
		{
			m_playableDirector.time = endTime;
			OnFinish();
		}
	}

	public void ShowRunHorizontalText()
	{
		textIndex++;
		des = stringList[textIndex];
		StartCoroutine(OnRunDes(isVertical: false));
	}

	public void ShowRunVerticalText()
	{
		textIndex++;
		des = stringList[textIndex];
		StartCoroutine(OnRunDes(isVertical: true));
	}

	public void ShowPoint()
	{
		StartCoroutine(OnShowPoint());
	}

	public void ShowWar()
	{
		StartCoroutine(OnShowWar());
	}

	public void ShowDot()
	{
		StartCoroutine(OnShowDot());
	}

	public void ShowMapPoint()
	{
		StartCoroutine(OnShowMapPoint());
	}

	private IEnumerator OnShowMapPoint()
	{
		for (int i = 0; i < go_Map.Length; i++)
		{
			go_Map[i].GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
			yield return new WaitForSeconds(mapWaitTime);
		}
	}

	private IEnumerator OnShowDot()
	{
		while (go_Dot.Length != 0)
		{
			int num = Random.Range(0, go_Dot.Length);
			go_Dot[num].GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
			yield return new WaitForSeconds(dotWaitTime);
		}
	}

	private IEnumerator OnShowWar()
	{
		for (int i = 0; i < go_War.Length; i++)
		{
			go_War[i].GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
			yield return new WaitForSeconds(warWaitTime);
		}
	}

	private IEnumerator OnShowPoint()
	{
		for (int i = 0; i < go_Point.Length; i++)
		{
			go_Point[i].GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
			yield return new WaitForSeconds(pointWaitTime);
		}
	}

	private IEnumerator OnRunDes(bool isVertical)
	{
		if (des.Length == 0)
		{
			yield break;
		}
		TextMeshProUGUI text = (isVertical ? txt_verticalDes : txt_horizontalDes);
		string s = (isVertical ? "<rotate=90></align>" : "");
		text.SetLocalText(s);
		CanvasGroup group = text.GetComponent<CanvasGroup>();
		group.DOFade(1f, 0.3f);
		for (int i = 0; i < des.ToCharArray().Length; i++)
		{
			string text2 = des.ToCharArray()[i].ToString();
			if (text2 == "n")
			{
				text2 = "\n";
			}
			desList.Enqueue(text2);
		}
		List<GameObject> bgs = new List<GameObject>();
		GameObject bg = null;
		if (isVertical)
		{
			bg = Object.Instantiate(textBg, textBgContent);
			bg.GetOrAddComponent<CanvasGroup>().alpha = 1f;
			bgs.Add(bg);
		}
		while (desList.Count > 0)
		{
			string text3 = desList.Dequeue();
			if (dic_point.ContainsKey(text3))
			{
				go_Point[dic_point[text3]].GetComponent<CanvasGroup>().DOFade(1f, 0.3f);
				continue;
			}
			if (isVertical)
			{
				if (text3 == "\n")
				{
					bg = Object.Instantiate(textBg, textBgContent);
					bg.GetOrAddComponent<CanvasGroup>().alpha = 1f;
					bgs.Add(bg);
				}
				else
				{
					RectTransform rectTransform = bg.transform as RectTransform;
					rectTransform.DOSizeDelta(new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y + 50f), waitTime);
				}
			}
			s += text3;
			text.SetLocalText(s);
			yield return new WaitForSeconds(waitTime);
		}
		yield return new WaitForSeconds(textDisTime);
		group?.DOFade(0f, textDisTime);
		for (int j = 0; j < bgs.Count; j++)
		{
			bgs[j].GetOrAddComponent<CanvasGroup>().DOFade(0f, textDisTime);
		}
		yield return new WaitForSeconds(textDisTime);
		for (int k = 0; k < bgs.Count; k++)
		{
			bgs[k].SetActivate(active: false);
		}
	}
}
