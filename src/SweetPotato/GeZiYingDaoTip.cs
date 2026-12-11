using System.Collections.Generic;
using SweetPotato.BagView;
using SweetPotato.MiniGames.GeZi1;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato;

public class GeZiYingDaoTip : MonoBehaviour
{
	public int index;

	public List<RectTransform> showTips;

	public Button bgBtn;

	public Button btn_stop;

	public Button btn_last;

	public GeZiView m_GeZiView;

	private const int c_yingdaoId = 8;

	public bool m_WaitPressKey;

	private TextMeshProUGUI txt1;

	private TextMeshProUGUI txt2;

	private Transform key_img;

	private Transform rein_imag;

	private void Awake()
	{
		BagYinDaoTip.AddCanvasAndGraphicRaycaster(base.transform, 9000);
		btn_stop = base.transform.FindChildCustom<Button>("btn_stop");
		btn_last = base.transform.FindChildCustom<Button>("btn_last");
		btn_stop.onClick.AddListener(FinishTipFromBtn);
		btn_last.onClick.AddListener(BackLastTip);
		Transform transform = showTips[0].transform.FindChildRecursively("ContentText");
		Transform transform2 = showTips[4].transform.FindChildRecursively("ContentText");
		if (transform != null)
		{
			txt1 = transform.GetComponent<TextMeshProUGUI>();
		}
		if (transform2 != null)
		{
			txt2 = transform2.GetComponent<TextMeshProUGUI>();
		}
		key_img = showTips[5].FindChildRecursively("jian");
		rein_imag = showTips[5].FindChildRecursively("rein");
		if (AppGame.Instance.m_MobileTest)
		{
			key_img.SetActivate(active: false);
			rein_imag.SetActivate(active: false);
			if (txt1 != null)
			{
				txt1.SetLocalText(txt1.text.Replace("WASD", LocalString.scoll));
			}
			if (txt2 != null)
			{
				txt2.SetLocalText(txt2.text.Replace(LocalString.clickdkey, LocalString.scolltoright));
			}
		}
	}

	private void OnEnable()
	{
		ShowTipByIndex(-1);
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = true;
		}
	}

	private void OnDisable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_IsYingDao = false;
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.D) && m_WaitPressKey)
		{
			OnStep6();
			m_WaitPressKey = false;
		}
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void FinishTipFromBtn()
	{
		FinishTip();
		WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(8);
	}

	public void FinishTip()
	{
		ExitCurrentTip();
		this.SetActivate(active: false);
		WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(8);
	}

	public void StartTip()
	{
		index = -1;
		EnterNextTip();
	}

	private void BackLastTip()
	{
		ExitCurrentTip();
		index = Mathf.Max(-1, index - 2);
		EnterNextTip();
	}

	private void ExitCurrentTip()
	{
		bgBtn.onClick.RemoveAllListeners();
		switch (index)
		{
		case 0:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem3 in geZiViewItem)
			{
				RectTransform component3 = geZiViewItem3.GetComponent<RectTransform>();
				if (geZiViewItem3.isPlayer)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component3);
					PointerInOutClickComponnet component4 = component3.GetComponent<PointerInOutClickComponnet>();
					if (component4 != null)
					{
						Object.Destroy(component4);
					}
				}
			}
			RectTransform component5 = m_GeZiView.m_Player.GetComponent<RectTransform>();
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component5);
			PointerInOutClickComponnet orAddComponent = component5.GetOrAddComponent<PointerInOutClickComponnet>();
			if (orAddComponent != null)
			{
				Object.Destroy(orAddComponent);
			}
			break;
		}
		case 1:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem5 in geZiViewItem)
			{
				RectTransform component8 = geZiViewItem5.GetComponent<RectTransform>();
				if (geZiViewItem5.m_GeZiCell.type == GeZiType.上 || geZiViewItem5.m_GeZiCell.type == GeZiType.下 || geZiViewItem5.m_GeZiCell.type == GeZiType.左 || geZiViewItem5.m_GeZiCell.type == GeZiType.右)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component8);
					PointerInOutClickComponnet component9 = component8.GetComponent<PointerInOutClickComponnet>();
					if (component9 != null)
					{
						Object.Destroy(component9);
					}
				}
			}
			break;
		}
		case 2:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem6 in geZiViewItem)
			{
				RectTransform component10 = geZiViewItem6.GetComponent<RectTransform>();
				if (geZiViewItem6.m_GeZiCell.type == GeZiType.金 || geZiViewItem6.m_GeZiCell.type == GeZiType.木 || geZiViewItem6.m_GeZiCell.type == GeZiType.水 || geZiViewItem6.m_GeZiCell.type == GeZiType.火 || geZiViewItem6.m_GeZiCell.type == GeZiType.土)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component10);
					PointerInOutClickComponnet component11 = component10.GetComponent<PointerInOutClickComponnet>();
					if (component11 != null)
					{
						Object.Destroy(component11);
					}
				}
			}
			break;
		}
		case 3:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem4 in geZiViewItem)
			{
				RectTransform component6 = geZiViewItem4.GetComponent<RectTransform>();
				if (geZiViewItem4.m_GeZiCell.type == GeZiType.石块)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component6);
					PointerInOutClickComponnet component7 = component6.GetComponent<PointerInOutClickComponnet>();
					if (component7 != null)
					{
						Object.Destroy(component7);
					}
				}
			}
			break;
		}
		case 4:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem2 in geZiViewItem)
			{
				RectTransform component = geZiViewItem2.GetComponent<RectTransform>();
				if (geZiViewItem2.m_GeZiCell.type == GeZiType.上 || geZiViewItem2.m_GeZiCell.type == GeZiType.下 || geZiViewItem2.m_GeZiCell.type == GeZiType.左 || geZiViewItem2.m_GeZiCell.type == GeZiType.右)
				{
					BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(component);
					PointerInOutClickComponnet component2 = component.GetComponent<PointerInOutClickComponnet>();
					if (component2 != null)
					{
						Object.Destroy(component2);
					}
				}
			}
			break;
		}
		case 5:
			m_WaitPressKey = false;
			GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.5f);
			break;
		}
	}

	private void EnterNextTip()
	{
		index++;
		btn_last.SetActivate(index != 0);
		if (index >= showTips.Count)
		{
			FinishTip();
			return;
		}
		ShowTipByIndex(index);
		switch (index)
		{
		case 0:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem3 in geZiViewItem)
			{
				RectTransform component2 = geZiViewItem3.GetComponent<RectTransform>();
				if (geZiViewItem3.isPlayer)
				{
					BagYinDaoTip.AddCanvasAndGraphicRaycaster(component2, 10000);
					component2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnStep1;
				}
			}
			RectTransform component3 = m_GeZiView.m_Player.GetComponent<RectTransform>();
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(component3, 10000);
			component3.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnStep1;
			bgBtn.onClick.AddListener(delegate
			{
				OnStep1(null);
			});
			break;
		}
		case 1:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem6 in geZiViewItem)
			{
				RectTransform component6 = geZiViewItem6.GetComponent<RectTransform>();
				if (geZiViewItem6.m_GeZiCell.type == GeZiType.上 || geZiViewItem6.m_GeZiCell.type == GeZiType.下 || geZiViewItem6.m_GeZiCell.type == GeZiType.左 || geZiViewItem6.m_GeZiCell.type == GeZiType.右)
				{
					BagYinDaoTip.AddCanvasAndGraphicRaycaster(component6, 10000);
					component6.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnStep2;
				}
			}
			bgBtn.onClick.AddListener(delegate
			{
				OnStep2(null);
			});
			break;
		}
		case 2:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem4 in geZiViewItem)
			{
				RectTransform component4 = geZiViewItem4.GetComponent<RectTransform>();
				if (geZiViewItem4.m_GeZiCell.type == GeZiType.金 || geZiViewItem4.m_GeZiCell.type == GeZiType.木 || geZiViewItem4.m_GeZiCell.type == GeZiType.水 || geZiViewItem4.m_GeZiCell.type == GeZiType.火 || geZiViewItem4.m_GeZiCell.type == GeZiType.土)
				{
					BagYinDaoTip.AddCanvasAndGraphicRaycaster(component4, 10000);
					component4.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnStep3;
				}
			}
			bgBtn.onClick.AddListener(delegate
			{
				OnStep3(null);
			});
			break;
		}
		case 3:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem5 in geZiViewItem)
			{
				RectTransform component5 = geZiViewItem5.GetComponent<RectTransform>();
				if (geZiViewItem5.m_GeZiCell.type == GeZiType.石块)
				{
					BagYinDaoTip.AddCanvasAndGraphicRaycaster(component5, 10000);
					component5.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnStep4;
				}
			}
			bgBtn.onClick.AddListener(delegate
			{
				OnStep4(null);
			});
			break;
		}
		case 4:
		{
			GeZiViewItem[,] geZiViewItem = m_GeZiView.m_GeZiViewItem;
			foreach (GeZiViewItem geZiViewItem2 in geZiViewItem)
			{
				RectTransform component = geZiViewItem2.GetComponent<RectTransform>();
				if (geZiViewItem2.m_GeZiCell.type == GeZiType.左)
				{
					BagYinDaoTip.AddCanvasAndGraphicRaycaster(component, 10000);
				}
			}
			bgBtn.onClick.AddListener(delegate
			{
				OnStep5(null);
			});
			break;
		}
		case 5:
			m_WaitPressKey = true;
			GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
			break;
		}
	}

	private void OnStep1(PointerEventData obj)
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	private void OnStep2(PointerEventData obj)
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	private void OnStep3(PointerEventData obj)
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	private void OnStep4(PointerEventData obj)
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	private void OnStep5(PointerEventData obj)
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	private void OnStep6()
	{
		ExitCurrentTip();
		EnterNextTip();
	}

	public void ShowTipByIndex(int index)
	{
		for (int i = 0; i < showTips.Count; i++)
		{
			if (i < showTips.Count && i == index)
			{
				showTips[i].SetActivate(active: true);
			}
			else
			{
				showTips[i].SetActivate(active: false);
			}
		}
	}

	private void ShowKeyOrRein(bool isKey)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			return;
		}
		if (isKey)
		{
			if (txt1 != null)
			{
				txt1.SetLocalText(txt1.text.Replace(LocalString.dpad, "WASD"));
			}
			if (txt2 != null)
			{
				txt2.SetLocalText(txt2.text.Replace(LocalString.dpadright, "D"));
			}
		}
		else
		{
			if (txt1 != null)
			{
				txt1.SetLocalText(txt1.text.Replace("WASD", LocalString.dpad));
			}
			if (txt2 != null)
			{
				txt2.SetLocalText(txt2.text.Replace("D", LocalString.dpadright));
			}
		}
		key_img.SetActivate(isKey);
		rein_imag.SetActivate(!isKey);
	}
}
