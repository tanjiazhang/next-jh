using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapTipView : Form
{
	public RectTransform mapTip;

	public TextMeshProUGUI npcName;

	public RectTransform slider;

	public RectTransform targetContent;

	public RectTransform targetPrefab;

	public List<RectTransform> targetPrefabs = new List<RectTransform>();

	public NpcEntity m_NpcEntity;

	public QuestPrototype m_QuestPrototype;

	public EntrustManager m_EntrustManager;

	public XuanShangQuest m_XuanShangQuest;

	private CanvasScaler canvasScaler;

	public Vector2 followMouseOffset;

	public Button btn_Ok;

	public Button btn_Cancel;

	public RectTransform panel_Button;

	private Vector2 followPos = Vector2.zero;

	protected override void Awake()
	{
		base.Awake();
		canvasScaler = GetComponent<CanvasScaler>();
		targetPrefab.gameObject.SetActive(value: false);
		SetMouseFollow();
	}

	protected override void Update()
	{
		base.Update();
		if (!AppGame.Instance.m_MobileTest)
		{
			SetMouseFollow();
		}
	}

	public void Init(NpcEntity npcEntity, bool teleport = false)
	{
		base.gameObject.SetActive(value: true);
		foreach (RectTransform targetPrefab in targetPrefabs)
		{
			targetPrefab.gameObject.SetActive(value: false);
		}
		_ = npcEntity.m_NpcPrototype.NpcSubType;
		if (teleport)
		{
			List<int> teleports = TeleportTrans.GetTeleports(PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID);
			for (int i = 0; i < teleports.Count; i++)
			{
				if (TeleportTrans.GetInfo(teleports[i]).teleportTarget == npcEntity.guid)
				{
					npcName.SetLocalText(Stringlang.GetStr(TeleportTrans.GetInfo(teleports[i]).detination));
					break;
				}
			}
		}
		else
		{
			npcName.SetLocalText(npcEntity.GetNpcName());
		}
		m_NpcEntity = npcEntity;
		slider.SetActivate(active: false);
		targetContent.SetActivate(active: false);
		panel_Button.SetActivate(active: false);
		SetMouseFollow();
	}

	public void Init(string name)
	{
		base.gameObject.SetActive(value: true);
		slider.gameObject.SetActive(value: false);
		targetContent.gameObject.SetActive(value: false);
		panel_Button.SetActivate(active: false);
		npcName.SetLocalText(name);
		SetMouseFollow();
	}

	public void Init(EntrustManager entrustManager)
	{
		m_EntrustManager = entrustManager;
		base.gameObject.SetActive(value: true);
		foreach (RectTransform targetPrefab in targetPrefabs)
		{
			targetPrefab.gameObject.SetActive(value: false);
		}
		NpcEntity unitEntity = entrustManager.m_UnitEntity;
		string arg = "";
		if (unitEntity != null)
		{
			arg = unitEntity.GetNpcName();
		}
		npcName.SetLocalText(string.Format(LocalString.weituo3, arg));
		RectTransform rectTransform = null;
		if (targetPrefabs.Count >= 1)
		{
			rectTransform = targetPrefabs[0];
		}
		else
		{
			rectTransform = UnityEngine.Object.Instantiate(this.targetPrefab, targetContent);
			targetPrefabs.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		rectTransform.GetComponentInChildren<Image>();
		componentInChildren.SetLocalText(EntrustManager.GetMuBiaoDes(Singleton<EntrustGlobalManager>.Instance.EntrstManagerToEntrustInfo(entrustManager)));
		RebuildLayout(mapTip);
		SetMouseFollow();
	}

	public void Init(XuanShangQuest xuanShangQuest)
	{
		m_XuanShangQuest = xuanShangQuest;
		base.gameObject.SetActive(value: true);
		foreach (RectTransform targetPrefab in targetPrefabs)
		{
			targetPrefab.gameObject.SetActive(value: false);
		}
		string text = "";
		string text2 = "";
		text2 = Singleton<SectSystem>.Instance.GetEntitySectName(xuanShangQuest.m_NpcId);
		string arg = "";
		if (xuanShangQuest.m_CurrentXuanShangLevel >= 0 && xuanShangQuest.m_CurrentXuanShangLevel < LocalStringArray.m_StarStr.Length)
		{
			arg = LocalStringArray.m_StarStr[xuanShangQuest.m_CurrentXuanShangLevel];
		}
		text = string.Format(LocalString.level3, text2, arg, LocalString.xuanshang);
		if (!string.IsNullOrEmpty(xuanShangQuest.Prototype.GetCustomShowName()))
		{
			text = xuanShangQuest.Prototype.GetCustomShowName();
		}
		npcName.SetLocalText(text);
		RectTransform rectTransform = null;
		if (targetPrefabs.Count >= 1)
		{
			rectTransform = targetPrefabs[0];
		}
		else
		{
			rectTransform = UnityEngine.Object.Instantiate(this.targetPrefab, targetContent);
			targetPrefabs.Add(rectTransform);
		}
		rectTransform.SetActivate(active: true);
		TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		rectTransform.GetComponentInChildren<Image>();
		componentInChildren.SetLocalText(xuanShangQuest.GetMuBiaoDes());
		RebuildLayout(mapTip);
		SetMouseFollow();
	}

	public void ShowAndBindButton(RectTransform followRect, Action cancelFunc, bool onlyCancel, string cancelStr, string okStr, Action okFunc = null)
	{
		panel_Button.SetActivate(active: true);
		btn_Ok.SetActivate(active: false);
		btn_Cancel.SetActivate(active: false);
		if (cancelFunc == null)
		{
			return;
		}
		SetFollowRect(followRect);
		btn_Cancel.SetActivate(active: true);
		btn_Cancel.onClick.RemoveAllListeners();
		btn_Cancel.onClick.AddListener(delegate
		{
			cancelFunc();
		});
		btn_Cancel.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(cancelStr);
		if (!onlyCancel)
		{
			btn_Ok.SetActivate(active: true);
			btn_Ok.onClick.RemoveAllListeners();
			btn_Ok.onClick.AddListener(delegate
			{
				okFunc();
			});
			btn_Ok.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(okStr);
			if (panel_Button.pivot.y == 1f)
			{
				btn_Ok.transform.SetAsFirstSibling();
			}
			else
			{
				btn_Ok.transform.SetAsLastSibling();
			}
		}
	}

	public void HideButton()
	{
		panel_Button.SetActivate(active: false);
	}

	public void Hide()
	{
		base.gameObject.SetActivate(active: false);
		panel_Button.SetActivate(active: false);
	}

	private void RebuildLayout(RectTransform rectTransform)
	{
		foreach (RectTransform item in rectTransform)
		{
			RebuildLayout(item);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
	}

	private void SetMouseFollow()
	{
		RectTransform component = GetComponent<RectTransform>();
		Vector2 screenPoint = Input.mousePosition;
		_ = component.sizeDelta;
		AppGame.ScreenPointToLocalPointInRectangle(component, screenPoint, out var localPoint);
		mapTip.anchoredPosition = localPoint;
		Tools.SetUIInScreen(mapTip);
	}

	public void SetFollowRect(RectTransform rect)
	{
		RectTransform component = GetComponent<RectTransform>();
		Vector2 screenPoint = AppGame.WorldToScreenPoint(rect.position);
		AppGame.ScreenPointToLocalPointInRectangle(component, screenPoint, out var localPoint);
		bool flag = localPoint.y > 0f;
		panel_Button.anchorMin = new Vector2(0.5f, (!flag) ? 1 : 0);
		panel_Button.anchorMax = new Vector2(0.5f, (!flag) ? 1 : 0);
		panel_Button.pivot = new Vector2(0.5f, flag ? 1 : 0);
		panel_Button.anchoredPosition = Vector2.zero;
		float num = 0f - mapTip.rect.height - rect.rect.height * rect.localScale.y * rect.pivot.y;
		if (!flag)
		{
			num = rect.rect.height * rect.localScale.y * (1f - rect.pivot.y);
		}
		mapTip.anchoredPosition = localPoint + Vector2.up * num;
		Tools.SetUIInScreen(mapTip);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAP_VIEW_TIP;
	}
}
