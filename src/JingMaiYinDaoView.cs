using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiYinDaoView : Form
{
	[SerializeField]
	private GameObject[] maskList;

	[SerializeField]
	private YinDaoType yinDaoType;

	private List<int> useList = new List<int>();

	public Button btn;

	public Button btn_over;

	public Button btn_AttriNext;

	public int m_Index;

	public int curIndex = -1;

	public GameObject canvasObj;

	public Button[] btnList;

	private float remainTime;

	private float maxTime = 10f;

	private bool enterGuide;

	private new void Awake()
	{
		btn_over.onClick.AddListener(Over);
		base.transform.SetActivate(active: false);
	}

	private new void OnEnable()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains((int)yinDaoType))
		{
			base.transform.SetActivate(active: false);
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected override void Update()
	{
		base.Update();
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		remainTime += Time.unscaledDeltaTime;
		if (remainTime >= maxTime && curIndex < maskList.Length && enterGuide && curIndex >= 0)
		{
			Over();
		}
	}

	public void OnInit()
	{
		useList.Clear();
		m_Index = 0;
		curIndex = -1;
		enterGuide = true;
		base.transform.SetActivate(active: true);
		m_DisableEscClose = true;
		LearnViewNew.Instance.m_IsYingDao = true;
		btn.SetActivate(active: false);
		for (int i = 0; i < maskList.Length; i++)
		{
			maskList[i].SetActivate(active: false);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains((int)yinDaoType))
		{
			base.transform.SetActivate(active: false);
		}
		OnNext(0);
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	public void OnNext(int index)
	{
		if (useList.Contains(index) || curIndex + 1 != index)
		{
			return;
		}
		curIndex = index;
		if (index + 1 > maskList.Length)
		{
			Over();
			return;
		}
		remainTime = 0f;
		RemoveUICanvas();
		useList.Add(index);
		maskList[index].SetActivate(active: true);
		if (index != 0)
		{
			maskList[index - 1].SetActivate(active: false);
		}
	}

	public void OnNext(int index, Action action = null)
	{
		if (useList.Contains(index) || curIndex + 1 != index)
		{
			return;
		}
		curIndex = index;
		if (index + 1 > maskList.Length)
		{
			Over();
			return;
		}
		remainTime = 0f;
		RemoveUICanvas();
		action?.Invoke();
		useList.Add(index);
		maskList[index].SetActivate(active: true);
		if (index != 0)
		{
			maskList[index - 1].SetActivate(active: false);
		}
	}

	public void Over()
	{
		switch (yinDaoType)
		{
		case YinDaoType.JingMai:
			LearnViewNew.Instance.m_jingmaiGraphView.CloseYinDao();
			break;
		case YinDaoType.ShuXing:
			LearnViewNew.Instance?.m_AttriAndBagView.attriPart.CloseYinDao();
			break;
		case YinDaoType.Spell:
			LearnViewNew.Instance?.m_spellEditView.CloseYinDao();
			break;
		case YinDaoType.WanZong:
			LearnViewNew.Instance.m_LianZhaoPartView.CloseYinDao();
			break;
		}
		WorldManager.Instance.m_PlayerEntity.m_Yindao.Add((int)yinDaoType);
		LearnViewNew.Instance.m_IsYingDao = false;
		m_DisableEscClose = false;
		base.transform.SetActivate(active: false);
		enterGuide = false;
	}

	public void AddUICanvas(GameObject go)
	{
		canvasObj = go;
		Canvas orAddComponent = go.GetOrAddComponent<Canvas>();
		go.SetActivate(active: true);
		if (!go.activeInHierarchy)
		{
			Transform parent = go.transform.parent;
			while (parent != null && !parent.gameObject.activeInHierarchy)
			{
				parent.SetActivate(active: true);
				parent = parent.parent;
			}
		}
		orAddComponent.overrideSorting = true;
		orAddComponent.sortingOrder = 100;
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.Normal;
		go.GetOrAddComponent<GraphicRaycaster>();
	}

	public void RemoveUICanvas()
	{
		if (canvasObj != null)
		{
			canvasObj.GetOrAddComponent<Canvas>().overrideSorting = false;
			canvasObj = null;
		}
	}

	private new void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: true);
		}
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		if (!new List<YinDaoType>
		{
			YinDaoType.ShuXing,
			YinDaoType.JingMai,
			YinDaoType.Spell
		}.Contains(yinDaoType))
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			maskList[0].transform.Find("xiahua/mouse").SetActivate(active: false);
			maskList[0].transform.Find("xiahua/shoubing").SetActivate(active: false);
			maskList[5].transform.Find("jiantou/shubiao").SetActivate(active: false);
			maskList[5].transform.Find("jiantou/lunpan").SetActivate(active: false);
		}
		else
		{
			maskList[0].transform.Find("xiahua/mouse").SetActivate(isKey);
			maskList[0].transform.Find("xiahua/shoubing").SetActivate(!isKey);
			maskList[5].transform.Find("jiantou/shubiao").SetActivate(isKey);
			maskList[5].transform.Find("jiantou/lunpan").SetActivate(!isKey);
		}
		maskList[0].transform.Find("xiahua/Hand").SetActivate(AppGame.Instance.m_MobileTest);
		maskList[1].transform.Find("kuang_Small/Hand").SetActivate(AppGame.Instance.m_MobileTest);
		maskList[2].transform.Find("kuang_Small/Hand").SetActivate(AppGame.Instance.m_MobileTest);
		maskList[5].transform.Find("jiantou/Hand").SetActivate(AppGame.Instance.m_MobileTest);
		Transform transform = maskList[0].transform.Find("ChatMsg/ContentBg/Image/ContentText");
		Transform transform2 = maskList[5].transform.Find("ChatMsg/ContentBg/Image/ContentText");
		Transform transform3 = maskList[2].transform.Find("ChatMsg/ContentBg/Image/ContentText");
		if (transform != null)
		{
			TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					component.SetLocalText(component.text.Replace(LocalString.scollleftup, LocalString.scollupdown));
				}
				else if (isKey)
				{
					component.SetLocalText(component.text.Replace(LocalString.cursorhover, LocalString.cursorhover2).Replace(LocalString.dragattri, LocalString.scollleftup));
				}
				else
				{
					component.SetLocalText(component.text.Replace(LocalString.cursorhover2, LocalString.cursorhover).Replace(LocalString.scollleftup, LocalString.dragattri));
				}
			}
		}
		if (transform2 != null)
		{
			TextMeshProUGUI component2 = transform2.GetComponent<TextMeshProUGUI>();
			if (component2 != null)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					component2.SetLocalText(component2.text.Replace(LocalString.dragtoflip, LocalString.dragtoflip2));
				}
				else if (isKey)
				{
					component2.SetLocalText(component2.text.Replace(LocalString.dragtoflip2, LocalString.dragtoflip));
				}
				else
				{
					component2.SetLocalText(component2.text.Replace(LocalString.dragtoflip, LocalString.dragtoflip2));
				}
			}
		}
		if (!(transform3 != null))
		{
			return;
		}
		TextMeshProUGUI component3 = transform3.GetComponent<TextMeshProUGUI>();
		if (component3 != null)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				component3.SetLocalText(component3.text.Replace(LocalString.cursorhover2, LocalString.click).Replace(LocalString.selectxinfa2, LocalString.selectxinfa));
			}
			else if (isKey)
			{
				component3.SetLocalText(component3.text.Replace(LocalString.cursorhover, LocalString.cursorhover2).Replace(LocalString.selectxinfa, LocalString.selectxinfa2));
			}
			else
			{
				component3.SetLocalText(component3.text.Replace(LocalString.cursorhover2, LocalString.cursorhover).Replace(LocalString.selectxinfa2, LocalString.selectxinfa));
			}
		}
	}
}
