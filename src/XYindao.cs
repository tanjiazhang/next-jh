using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class XYindao : MonoBehaviour
{
	public bool yindao = true;

	public List<GameObject> yindaoItems;

	public List<GameObject> tipItems;

	public int m_yindaoIndex;

	public GameObject yindaoMask;

	public int m_yindaoID;

	public Button btn_stop;

	public Button btn_last;

	public float m_NextInterval;

	public bool m_JieMiQuestViewNewDisableEsc;

	public bool btnStopFollowTipItem;

	private float m_LastDoNextTime = -1f;

	private Vector3 btnStopStartPos;

	private static List<AnswerConditions> StaticAnswerCondition;

	private void Awake()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(m_yindaoID))
		{
			yindao = false;
		}
		yindaoMask.SetActivate(yindao);
		btn_stop.onClick.AddListener(OnStopYinDao);
		btn_last.onClick.AddListener(OnLastYinDao);
		btn_last.SetActivate(active: false);
		btnStopStartPos = btn_stop.transform.position;
	}

	private void OnCloseTip()
	{
		for (int i = 0; i < tipItems.Count; i++)
		{
			tipItems[i].SetActivate(active: false);
		}
	}

	private void OnStopYinDao()
	{
		if (m_JieMiQuestViewNewDisableEsc)
		{
			JieMiQuestViewNew.Instance.m_DisableEscClose = false;
		}
		CloseMask();
	}

	public void StartYingDao()
	{
		if (m_JieMiQuestViewNewDisableEsc)
		{
			JieMiQuestViewNew.Instance.m_DisableEscClose = true;
		}
		m_yindaoIndex = 0;
		OnNextYindao();
	}

	public void OnLastYinDao()
	{
		m_yindaoIndex -= 2;
		if (m_yindaoIndex <= 0)
		{
			m_yindaoIndex = 0;
		}
		if (m_yindaoIndex >= 0)
		{
			RemoveUICanvas(yindaoItems[m_yindaoIndex + 1]);
			tipItems[m_yindaoIndex + 1].SetActivate(active: false);
		}
		btn_last.SetActivate(m_yindaoIndex > 0);
		OnNextYindao();
	}

	public void OnNextYindao()
	{
		if (m_NextInterval > 0f && Time.realtimeSinceStartup - m_LastDoNextTime < m_NextInterval)
		{
			return;
		}
		m_LastDoNextTime = Time.realtimeSinceStartup;
		if (!CheckUseYinDao())
		{
			return;
		}
		if (m_yindaoIndex == 0)
		{
			OnCloseTip();
		}
		btn_last.SetActivate(m_yindaoIndex > 0);
		if (new List<int> { 1, 2, 7, 6 }.Contains(m_yindaoID))
		{
			yindao = false;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(m_yindaoID))
		{
			yindao = false;
		}
		if (!yindao)
		{
			OnCloseTip();
			CloseMask();
			return;
		}
		if (m_yindaoIndex > 0)
		{
			RemoveUICanvas(yindaoItems[m_yindaoIndex - 1]);
			tipItems[m_yindaoIndex - 1].SetActivate(active: false);
		}
		if (m_yindaoIndex >= yindaoItems.Count)
		{
			CloseMask();
			return;
		}
		AddUICanvas(yindaoItems[m_yindaoIndex]);
		tipItems[m_yindaoIndex].SetActivate(active: true);
		if (btnStopFollowTipItem)
		{
			RectTransform rectTransform = tipItems[m_yindaoIndex].transform.FindChildGameObjectRecursively("Image")?.GetComponent<RectTransform>();
			if (rectTransform != null)
			{
				Vector2 screenPoint = AppGame.WorldToScreenPoint(rectTransform.position);
				if (AppGame.ScreenPointToLocalPointInRectangle(btn_stop.transform.parent.GetComponent<RectTransform>(), screenPoint, out var localPoint))
				{
					if (AppGame.Instance.m_MobileTest)
					{
						RectTransform component = btn_stop.GetComponent<RectTransform>();
						btn_stop.transform.localPosition = localPoint + Vector2.right * (rectTransform.rect.width / 2f + 40f) + new Vector2(component.rect.width / 2f, (component.rect.height - rectTransform.rect.height) / 2f);
					}
					else
					{
						btn_stop.transform.localPosition = localPoint + Vector2.down * (rectTransform.rect.height / 2f + 60f);
					}
				}
				else
				{
					btn_stop.transform.position = btnStopStartPos;
				}
			}
			else
			{
				btn_stop.transform.position = btnStopStartPos;
			}
		}
		else
		{
			btn_stop.transform.position = btnStopStartPos;
		}
		m_yindaoIndex++;
	}

	private static void InitGlobal()
	{
		if (StaticAnswerCondition == null)
		{
			StaticAnswerCondition = new List<AnswerConditions>();
			string[] array = new string[9] { "0&24|951078|1", "1&24|956331|1;24|945489|1", "1&24|956325|1;24|945472|1", "1&24|956313|1;24|945470|1", "1&24|956307|1;24|945469|1", "1&24|956301|1;24|945468|1", "1&24|956307|1;24|945469|1", "1&24|938092|1", "1&24|956319|1;24|945471|1;24|937365|1" };
			for (int i = 0; i < array.Length; i++)
			{
				StaticAnswerCondition.Add(AnswerManager.ParseAnswers(array[i], 0));
			}
		}
	}

	public bool CheckUseYinDao()
	{
		InitGlobal();
		bool result = true;
		switch ((YinDaoType)m_yindaoID)
		{
		case YinDaoType.JieMi:
			if (!AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[0]))
			{
				result = false;
				OnCloseTip();
				yindaoMask.SetActivate(active: false);
				yindao = false;
			}
			break;
		case YinDaoType.Live:
		{
			int num = 0;
			for (int i = 1; i < StaticAnswerCondition.Count - 1; i++)
			{
				if (AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[i]))
				{
					num++;
					return true;
				}
			}
			if (num == 0)
			{
				result = false;
				OnCloseTip();
				yindaoMask.SetActivate(active: false);
				yindao = false;
			}
			break;
		}
		case YinDaoType.QiaoShou:
			if (!AnswerViewNew.IsMatchAnswerExtraConditions(StaticAnswerCondition[StaticAnswerCondition.Count - 1]))
			{
				result = false;
				OnCloseTip();
				yindaoMask.SetActivate(active: false);
				yindao = false;
			}
			break;
		}
		return result;
	}

	private void CloseMask()
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(m_yindaoID) && (m_yindaoID != 1 || !FabricationView.m_Instance.dontAddYindao))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(m_yindaoID);
		}
		OnCloseTip();
		yindaoMask.SetActivate(active: false);
		yindao = false;
	}

	public void AddUICanvas(GameObject go, int sortOrder = 100, bool needRaycaster = true)
	{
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
		orAddComponent.sortingOrder = sortOrder;
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
		orAddComponent.additionalShaderChannels |= AdditionalCanvasShaderChannels.Normal;
		GraphicRaycaster orAddComponent2 = go.GetOrAddComponent<GraphicRaycaster>();
		if (!needRaycaster)
		{
			orAddComponent2.enabled = false;
		}
	}

	public void RemoveUICanvas(GameObject go, bool needRaycaster = true)
	{
		go.GetOrAddComponent<Canvas>().overrideSorting = false;
		GraphicRaycaster component = go.GetComponent<GraphicRaycaster>();
		if (!needRaycaster && (bool)component)
		{
			component.enabled = true;
		}
	}
}
