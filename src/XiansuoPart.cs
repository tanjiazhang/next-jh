using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XiansuoPart : MonoBehaviour
{
	public Button closeBtn;

	public Button rightBtn;

	public Button leftBtn;

	public ScrollRect scrollView;

	public RectTransform viewPort;

	public RectTransform content;

	public RectTransform toggleGroup;

	public RectTransform togglePrefab;

	public RectTransform prefabOne;

	public RectTransform prefabTow;

	public int pageSize = 6;

	private int m_currentPage;

	private List<RectTransform> pageToggles = new List<RectTransform>();

	private List<RectTransform> prefabs = new List<RectTransform>();

	private bool awaked;

	private void Awake()
	{
		if (!awaked)
		{
			base.gameObject.SetActive(value: false);
			closeBtn.onClick.RemoveAllListeners();
			closeBtn.onClick.AddListener(Close);
			togglePrefab.gameObject.SetActive(value: false);
			prefabOne.gameObject.SetActive(value: false);
			prefabTow.gameObject.SetActive(value: false);
			leftBtn.onClick.RemoveAllListeners();
			leftBtn.onClick.AddListener(delegate
			{
				ChangePage(-1);
			});
			rightBtn.onClick.RemoveAllListeners();
			rightBtn.onClick.AddListener(delegate
			{
				ChangePage(1);
			});
			m_currentPage = 0;
			awaked = true;
		}
	}

	public void Open()
	{
		if (!awaked)
		{
			Awake();
		}
		base.gameObject.SetActive(value: true);
		Refresh();
	}

	public void Close()
	{
		base.gameObject.SetActive(value: false);
		Form form = FormManager.Instance.Find("LifeView");
		if (form != null && !form.SafeClose())
		{
			form.Close();
		}
	}

	public void Refresh()
	{
		List<QuestLog> showQuestLogs = GetShowQuestLogs();
		foreach (RectTransform pageToggle in pageToggles)
		{
			Object.Destroy(pageToggle.gameObject);
		}
		pageToggles.Clear();
		foreach (RectTransform prefab in prefabs)
		{
			Object.Destroy(prefab.gameObject);
		}
		prefabs.Clear();
		int num = showQuestLogs.Count / pageSize;
		for (int i = 0; i < num; i++)
		{
			int pageIndex = i;
			RectTransform rectTransform = Object.Instantiate(togglePrefab, toggleGroup, worldPositionStays: false);
			rectTransform.gameObject.SetActive(value: true);
			rectTransform.GetComponent<Toggle>().isOn = i == m_currentPage;
			rectTransform.GetComponent<Toggle>().onValueChanged.AddListener(delegate
			{
				m_currentPage = pageIndex;
				Refresh();
			});
			pageToggles.Add(rectTransform);
		}
		content.GetComponent<HorizontalLayoutGroup>().enabled = true;
		for (int num2 = 0; num2 < showQuestLogs.Count; num2++)
		{
			if (num2 >= m_currentPage * pageSize && num2 < m_currentPage * 6 + pageSize)
			{
				QuestLog questLog = showQuestLogs[num2];
				RectTransform rectTransform2 = Object.Instantiate((num2 % 2 == 0) ? prefabOne : prefabTow, content, worldPositionStays: false);
				rectTransform2.gameObject.SetActive(value: true);
				prefabs.Add(rectTransform2);
				SetQuestItem(questLog, rectTransform2);
			}
		}
	}

	public void SetQuestItem(QuestLog questLog, RectTransform go)
	{
		RectTransform imageRect = Tools.FindChildRecursive(go.transform, "Image").GetComponent<RectTransform>();
		TextMeshProUGUI component = Tools.FindChildRecursive(go.transform, "tipcount").GetComponent<TextMeshProUGUI>();
		CanvasGroup orAddComponent = component.transform.parent.GetOrAddComponent<CanvasGroup>();
		Quaternion originRotate = imageRect.rotation;
		Quaternion targetRotate = originRotate * Quaternion.Euler(0f, 0f, -5f);
		Tools.FindChildRecursive(go.transform, "name").GetComponent<TextMeshProUGUI>().SetLocalText(QuestPrototype.GetNameStr(questLog.m_questPro));
		Tools.FindChildRecursive(go.transform, "content").GetComponent<TextMeshProUGUI>().SetLocalText(QuestPrototype.GetDescStr(questLog.m_questPro));
		Tools.FindChildRecursive(go.transform, "complete").gameObject.SetActive(WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(questLog.m_questPro.Id));
		Sequence sequence = null;
		PointerInOutClickComponnet pointerInOutClickComponnet = go.GetOrAddComponent<PointerInOutClickComponnet>();
		pointerInOutClickComponnet.On_MouseIn = delegate
		{
			if (sequence != null)
			{
				sequence.Kill();
				sequence = null;
			}
			content.GetComponent<HorizontalLayoutGroup>().enabled = false;
			pointerInOutClickComponnet.transform.SetAsLastSibling();
			sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(imageRect.DOScale(Vector3.one * 1.1f, 0.25f))
				.Join(imageRect.DORotateQuaternion(targetRotate, 0.25f))
				.AppendCallback(delegate
				{
					sequence = null;
				});
		};
		pointerInOutClickComponnet.On_MouseOut = delegate
		{
			if (sequence != null)
			{
				sequence.Kill();
				sequence = null;
			}
			sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(imageRect.DOScale(Vector3.one, 0.25f))
				.Join(imageRect.DORotateQuaternion(originRotate, 0.25f))
				.AppendCallback(delegate
				{
					sequence = null;
				});
		};
		pointerInOutClickComponnet.On_MouseClick = delegate
		{
			if (questLog.m_QuestIsFinised)
			{
				(MainUILayer.Instance.FindOrElsePushForm("LifeView") as LifeView).OpenJiemiDetailPanel(questLog, closeView: false, hideBg: false, detaiPanelSetLastSlib: true);
			}
			else
			{
				questLog.ReadXuanshangJieMi();
				JieMiQuestView.Instance.jieMiView.SetQuestLog(questLog);
			}
		};
		int num = questLog.m_ShowedXuanshangJieMi.Count - questLog.m_ShowedReadXuanshangJieMi.Count;
		if (num != 0)
		{
			component.SetLocalText(num.ToString());
			orAddComponent.alpha = 1f;
		}
		else
		{
			component.SetLocalText("");
			orAddComponent.alpha = 0f;
		}
	}

	public List<QuestLog> GetShowQuestLogs()
	{
		return WorldManager.Instance.m_PlayerEntity.m_Quest.GetXuanshangJiemiQuestLogs();
	}

	public void ChangePage(int addIndex = 0)
	{
		int num = GetShowQuestLogs().Count / pageSize;
		m_currentPage += addIndex;
		if (m_currentPage < 0)
		{
			m_currentPage = 0;
		}
		if (m_currentPage > num)
		{
			m_currentPage = num;
		}
		Refresh();
	}
}
