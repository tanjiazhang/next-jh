using System;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SweetPotato;

public class RoleInteract : Form
{
	private InteractTip interactPrefab;

	private List<InteractTip> interactList;

	private InteractTip[] interacts;

	public Sprite[] interactBG;

	private Vector2 startPos;

	[NonSerialized]
	public long guid;

	private NpcController npc;

	[SerializeField]
	private UIItemGrid gridInteract;

	[SerializeField]
	private CanvasGroup gridInteractCanvas;

	public ShowItemView m_ShowItem;

	[SerializeField]
	private CanvasGroup showItemCanvas;

	private RectTransform interactsParent;

	private RectTransform nodeLeave;

	private Camera mainCam;

	[HideInInspector]
	public InteractOther otherInteract;

	public Vector2[] posesLeft;

	public Vector2[] posesRight;

	private const float DELTA_X = 25f;

	private const float DELTA_Y = 80f;

	private const float DELTA_R = 300f;

	private const int juedouID = 6;

	private const int teshuID = 14;

	public bool isWaitClose;

	public RectTransform prefabContent;

	public ScrollRect m_TalkScroll;

	public ScrollRect m_TalkScrollRect;

	public ScrollRect m_ShowItemScrollRect;

	private int curCount;

	public GameObject arrow;

	public RectTransform newArrow;

	public bool isWaitForDo;

	public TextMeshProUGUI txt_leaveTip;

	public TextMeshProUGUI txt_leaveTiponrein;

	private MyButtonsGroup buttonGroups;

	public RectTransform m_Mask;

	public Button screenBtn;

	public RelationPanelNew relationPanel;

	public float animaTime = 0.3f;

	public RectTransform m_RLBg;

	public CanvasGroup canvas_RL;

	private static readonly ProfilerMarker sDisableInteract = new ProfilerMarker("DisableInteract");

	private static readonly ProfilerMarker sDisableInteractTweenDone = new ProfilerMarker("DisableInteract.TweenDone");

	private bool m_teleport;

	public NpcController Npc => npc;

	public bool IsInteracting { get; set; }

	public static RoleInteract Instance { get; set; }

	private void ShowItemScrollChange(Vector2 value)
	{
		if (curCount > 5 && m_ShowItemScrollRect.verticalNormalizedPosition > 1f / (float)curCount)
		{
			arrow.SetActivate(active: true);
		}
		else
		{
			arrow.SetActivate(active: false);
		}
	}

	private void TalkScrollChange(Vector2 value)
	{
		if (curCount > 5 && m_TalkScrollRect.verticalNormalizedPosition > 1f / (float)curCount)
		{
			arrow.SetActivate(active: true);
		}
		else
		{
			arrow.SetActivate(active: false);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_TalkScroll.verticalNormalizedPosition = 1f;
		PlayerController.Instance?.EnterTalk();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Interact);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Interact);
		isWaitForDo = false;
		PlayerController.Instance?.HideTalk();
		CommonTipView.Instance.ShowItemDetail(null, new Vector2(-210f, 40f));
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_RoleInteract;
	}

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		buttonGroups = prefabContent.parent.GetComponent<MyButtonsGroup>();
		if (buttonGroups == null && Debuger.EnableLog)
		{
			Debuger.LogError("buttonGroups is null!  Expect: not null.");
		}
		AudioController.PlayBtn("system_tongyongdj");
		interactList = new List<InteractTip>();
		interactPrefab = base.transform.GetChildComponentRecursively<InteractTip>("interact");
		interactPrefab.SetActivate(active: false);
		startPos = base.transform.GetChildComponentRecursively<RectTransform>("start").anchoredPosition;
		mainCam = Camera.main;
		interacts = GetComponentsInChildren<InteractTip>(includeInactive: true);
		interactsParent = base.transform.GetChildComponentRecursively<RectTransform>("interacts");
		if (gridInteract == null)
		{
			gridInteract = base.transform.GetChildComponentRecursively<UIItemGrid>("InteractGrid");
		}
		otherInteract = base.transform.GetChildComponentRecursively<InteractOther>("OtherInteract");
		nodeLeave = interactsParent.GetChildComponentRecursively<RectTransform>("node_leave");
		if (gridInteractCanvas == null)
		{
			gridInteractCanvas = gridInteract.transform.GetOrAddComponent<CanvasGroup>();
		}
		if (showItemCanvas == null)
		{
			showItemCanvas = m_ShowItem.transform.GetOrAddComponent<CanvasGroup>();
		}
		m_ShowItemScrollRect.onValueChanged.AddListener(ShowItemScrollChange);
		m_TalkScrollRect.onValueChanged.AddListener(TalkScrollChange);
		arrow.SetActivate(active: false);
		posesLeft = new Vector2[NpcInteract.mTemplateInteractGroup.Count / 2];
		posesRight = new Vector2[NpcInteract.mTemplateInteractGroup.Count / 2];
		int num = 0;
		float num2 = 270f;
		for (int i = 0; i < posesLeft.Length; i++)
		{
			float y = 300f * Mathf.Cos(num2 * (MathF.PI / 180f)) * (float)((num % 2 == 1) ? 1 : (-1));
			float x = 300f * Mathf.Sin(num2 * (MathF.PI / 180f));
			posesLeft[i] = new Vector2(x, y);
			if (num % 2 == 0)
			{
				num2 += 20f;
			}
			num++;
		}
		num = 0;
		num2 = 90f;
		for (int j = 0; j < posesRight.Length; j++)
		{
			float y2 = 300f * Mathf.Cos(num2 * (MathF.PI / 180f)) * (float)((num % 2 == 1) ? 1 : (-1));
			float x2 = 300f * Mathf.Sin(num2 * (MathF.PI / 180f));
			posesRight[j] = new Vector2(x2, y2);
			if (num % 2 == 0)
			{
				num2 += 20f;
			}
			num++;
		}
		base.gameObject.SetActivate(active: false);
		relationPanel.SetActivate(active: false);
		PreLoadGroupSprite();
	}

	public override bool ProcessEscKey()
	{
		if (isWaitForDo)
		{
			return false;
		}
		DisableInteract();
		return true;
	}

	private new void Update()
	{
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.NpcInteract))
		{
			DisableInteract();
		}
		if (Npc != null && npc.DisToPlayer > 1.5f)
		{
			bool num = npc.m_Entity.IsJailNpc();
			bool flag = MapViewNew.Instance != null && MapViewNew.Instance.isFromItem;
			if (!num && !flag)
			{
				DisableInteract();
			}
		}
		SetInteractsPosition();
		SetKeyOrRein();
	}

	public void PreLoadGroupSprite()
	{
		foreach (int key in NpcInteract.mTemplateInteractGroup.Keys)
		{
			Tools.GetIconSprite(IconType.IT_INTERACT, key.ToString());
		}
	}

	public void SetInteractNpc(UnitController npc)
	{
		if (npc != null)
		{
			this.npc = npc as NpcController;
			guid = npc.guid;
		}
	}

	public void OnInit(UnitController npc, List<NpcInteract> customList = null, bool teleport = false)
	{
		m_teleport = teleport;
		if (npc != null && WorldManager.Instance.IsPlayer(npc.guid))
		{
			return;
		}
		SetInteractsPosition();
		List<NpcInteract> list = null;
		if (npc != null)
		{
			this.npc = npc as NpcController;
			guid = npc.guid;
			list = GetNpcInteracts(-1L);
		}
		else
		{
			list = customList;
		}
		if (list == null)
		{
			return;
		}
		if (list.Count <= 0)
		{
			base.gameObject.SetActivate(active: false);
			return;
		}
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list2.Contains(list[i].group))
			{
				list2.Add(list[i].group);
			}
		}
		list.Sort(delegate(NpcInteract v1, NpcInteract v2)
		{
			if (v1.group == v2.group)
			{
				return 0;
			}
			return (v1.group > v2.group) ? 1 : (-1);
		});
		if (list2.Count == 0)
		{
			base.gameObject.SetActivate(active: false);
			return;
		}
		base.gameObject.SetActivate(active: true);
		int num = list2.Count - interactList.Count;
		if (num > 0)
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				InteractTip interactTip = UnityEngine.Object.Instantiate(interactPrefab, prefabContent);
				interactTip.SetActivate(active: true);
				interactList.Add(interactTip);
			}
		}
		list2.Sort(delegate(int v1, int v2)
		{
			if (v1 == v2)
			{
				return 0;
			}
			return (v1 > v2) ? 1 : (-1);
		});
		_ = posesLeft.Length;
		_ = list2.Count / 2;
		List<InteractTip> list3 = new List<InteractTip>(20);
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			if (NpcInteract.mTemplateInteractGroup.ContainsKey(list2[num3]))
			{
				interactList[num3].Group = NpcInteract.mTemplateInteractGroup[list2[num3]];
				list3.Add(interactList[num3]);
			}
		}
		list3.Sort(delegate(InteractTip v1, InteractTip v2)
		{
			if (v1 == v2)
			{
				return 0;
			}
			return (v1.Group.id > v2.Group.id) ? 1 : (-1);
		});
		Vector2 vector = new Vector2(0f, 0f);
		for (int num4 = 0; num4 < list3.Count; num4++)
		{
			list3[num4].transform.localPosition = vector;
			list3[num4].parent = this;
			list3[num4].OnInit(list);
			if (list3[num4].Group.id == 6)
			{
				list3[num4].SetColor(new Color(0.7490196f, 0.372549f, 0.5843138f));
			}
			else if (list3[num4].Group.id == 14)
			{
				list3[num4].SetColor(new Color(0.9803922f, 0.7803922f, 0.4078431f));
			}
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (list2.Count >= interactList.Count && list2.Count == interactList.Count)
			{
				InteractTip item = UnityEngine.Object.Instantiate(interactPrefab, prefabContent);
				interactList.Add(item);
			}
			InteractTip interactTip2 = interactList[list3.Count];
			interactTip2.SetActivate(active: true);
			interactTip2.parent = this;
			list3.Add(interactTip2);
			interactTip2.SetLeaveTip(delegate
			{
				DisableInteract();
			});
			ShowScreenBtn(isShow: true, delegate
			{
				DisableInteract();
			});
		}
		IsInteracting = true;
		if (npc != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_EnterChat = true;
			WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID = npc.guid;
		}
		if (!m_teleport)
		{
			ActivateInteracts(active: true);
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_bBanMoveByScript = true;
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_CanCastSpell = false;
		}
		if (buttonGroups != null)
		{
			buttonGroups.ReCalcButtons();
			buttonGroups.clickedButtonIndex = -1;
		}
		newArrow.SetActivate(active: false);
	}

	private void SetInteractsPosition()
	{
	}

	public void InitShowItem(List<UIItemData> interacts)
	{
		if (interacts.Count == 0)
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			interacts.Add(new NpcInteract
			{
				type = NpcInteract.INTERACT_TYPE.IT_BACK
			});
		}
		curCount = interacts.Count;
		m_ShowItem.isOpen = true;
		gridInteract.SetActivate(active: false);
		ActivateInteracts(active: true, dontclose: true, stayslots: true);
		m_ShowItem.m_itemGrid.DataProvider = interacts;
		m_ShowItem.OnOpenView(guid);
		m_ShowItemScrollRect.verticalNormalizedPosition = 1f;
		ShowItemScrollChange(Vector2.one);
		ShowScreenBtn(isShow: true, delegate
		{
			ActivateInteracts(active: true);
			ShowScreenBtn(isShow: true, delegate
			{
				DisableInteract();
			});
		});
		if (interacts.Count > 0)
		{
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			m_ShowItem.m_itemGrid.SelectItemSlot(0);
			m_SelectablePanel.FirstSelectable = m_ShowItem.m_itemGrid.SelectItem.gameObject.GetComponent<Selectable>();
			m_SelectablePanel.OnFocus();
		}
		newArrow.SetActivate(interacts.Count > 7);
	}

	public void InitInteracts(List<UIItemData> interacts)
	{
		if (interacts.Count == 0)
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			interacts.Add(new NpcInteract
			{
				type = NpcInteract.INTERACT_TYPE.IT_BACK
			});
		}
		curCount = interacts.Count;
		m_ShowItem.OnCloseView();
		ActivateInteracts(active: true, dontclose: true, stayslots: true);
		gridInteract.DataProvider = interacts;
		m_TalkScrollRect.verticalNormalizedPosition = 1f;
		TalkScrollChange(Vector2.one);
		ShowScreenBtn(isShow: true, delegate
		{
			ActivateInteracts(active: true);
			ShowScreenBtn(isShow: true, delegate
			{
				DisableInteract();
			});
		});
		if (interacts.Count > 0)
		{
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			gridInteract.SelectItemSlot(0);
			m_SelectablePanel.FirstSelectable = gridInteract.SelectItem.gameObject.GetComponent<Selectable>();
			m_SelectablePanel.OnFocus();
		}
		newArrow.SetActivate(interacts.Count > 7);
	}

	public void HideShowItem()
	{
		showItemCanvas.DOFade(0f, 0.35f).SetUpdate(isIndependentUpdate: true);
	}

	public KeyData GetKeyCodeData(int keyType, int keyValue)
	{
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType && keyData.Config.keyvalue == keyValue)
			{
				return keyData;
			}
		}
		return null;
	}

	public void RefreshLeaveTip()
	{
		KeyData keyCodeData = GetKeyCodeData(3, 19);
		string text = ((keyCodeData == null) ? string.Empty : keyCodeData.GetDes());
		txt_leaveTip.SetLocalText(LocalString.leave3, text);
		SetKeyOrRein();
	}

	private new bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			SetKeyOrRein();
		}
		return true;
	}

	private void SetKeyOrRein()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			txt_leaveTip.transform.parent.SetActivate(active: false);
			return;
		}
		txt_leaveTip.transform.parent.SetActivate(active: true);
		if (WorldManager.Instance.IsShouBing())
		{
			txt_leaveTiponrein.SetActivate(active: true);
			txt_leaveTip.SetActivate(active: false);
		}
		else
		{
			txt_leaveTiponrein.SetActivate(active: false);
			txt_leaveTip.SetActivate(active: true);
		}
	}

	public void DisableInteract(bool mbPlaySound = true)
	{
		using (sDisableInteract.Auto())
		{
			if (isWaitClose)
			{
				return;
			}
			MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Interact);
			if (base.gameObject == null || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			m_ShowItem?.OnCloseView();
			if (mbPlaySound)
			{
				AudioController.PlayBtn("system_tongyongguan");
			}
			if (npc != null)
			{
				npc.LeaveChat();
			}
			isWaitClose = true;
			Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			if (interactsParent.localScale != Vector3.zero)
			{
				s.Append(interactsParent.DOScale(0f, 0.1f).SetUpdate(isIndependentUpdate: true));
				s.Append(m_ShowItem.transform.DOScale(0f, 0.1f).SetUpdate(isIndependentUpdate: true));
			}
			if (gridInteract.transform.localScale != Vector3.zero)
			{
				s.Append(gridInteractCanvas.DOFade(0f, 0.1f).SetUpdate(isIndependentUpdate: true));
			}
			s.AppendCallback(delegate
			{
				using (sDisableInteractTweenDone.Auto())
				{
					PlayerController.Instance?.LeaveTalk();
					isWaitClose = false;
					base.gameObject.SetActivate(active: false);
					IsInteracting = false;
					if (npc != null && npc.m_NpcXiuXianAnimComponent != null)
					{
						npc.m_NpcXiuXianAnimComponent.EnterXiuXian();
					}
					npc = null;
					if (PlayerController.Instance != null)
					{
						PlayerController.Instance.m_bBanMoveByScript = false;
						PlayerController.Instance.m_CanCastSpell = true;
					}
					for (int i = 0; i < interactList.Count; i++)
					{
						interactList[i].SetActivate(active: false);
					}
					otherInteract.DisableInteract();
					if (!Form.SafeClose(GetFormType()))
					{
						Close();
					}
				}
			});
		}
	}

	public void ActivateInteracts(bool active, bool dontclose = false, bool stayslots = false)
	{
		isWaitForDo = false;
		RefreshLeaveTip();
		m_TalkScroll.SetActivate(active: true);
		if (dontclose)
		{
			if (active)
			{
				if (AppGame.Instance.m_MobileTest)
				{
					m_TalkScroll.SetActivate(active: false);
				}
				if (stayslots)
				{
					if (!m_ShowItem.isOpen)
					{
						gridInteract.SetActivate(active: true);
						gridInteractCanvas.DOFade(1f, 0.35f).SetUpdate(isIndependentUpdate: true);
					}
					else
					{
						m_ShowItem.SetActivate(active: true);
						showItemCanvas.DOFade(1f, 0.35f).SetUpdate(isIndependentUpdate: true);
					}
					return;
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(prefabContent);
				interactsParent.DOScale(1f, 0.35f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate(prefabContent);
				});
				if (!m_ShowItem.isOpen)
				{
					gridInteract.SetActivate(active: true);
					gridInteractCanvas.DOFade(1f, 0.35f).SetUpdate(isIndependentUpdate: true);
				}
				else if (interactsParent.transform.localScale != Vector3.one)
				{
					m_ShowItem.transform.DOScale(1f, 0.35f).SetUpdate(isIndependentUpdate: true);
				}
				else
				{
					m_ShowItem.transform.localScale = Vector3.one;
				}
			}
			else
			{
				interactsParent.DOScale(0f, 0.35f).SetUpdate(isIndependentUpdate: true);
				m_ShowItem.transform.DOScale(0f, 0.35f).SetUpdate(isIndependentUpdate: true);
				gridInteract.SetActivate(active: false);
				gridInteractCanvas.DOFade(0f, 0.35f).SetUpdate(isIndependentUpdate: true);
			}
			return;
		}
		if (active)
		{
			Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(prefabContent);
			if (m_ShowItem.transform.localScale != Vector3.zero)
			{
				if (showItemCanvas.alpha == 0f)
				{
					m_ShowItem.SetActivate(active: false);
				}
				s.Join(showItemCanvas.DOFade(0f, 0.01f)).SetUpdate(isIndependentUpdate: true).AppendCallback(delegate
				{
					m_ShowItem.SetActivate(active: false);
				});
			}
			s.Join(interactsParent.DOScale(1f, 0.01f)).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(prefabContent);
			});
			if (gridInteract.transform.localScale != Vector3.zero)
			{
				if (gridInteractCanvas.alpha == 0f)
				{
					gridInteract.SetActivate(active: false);
				}
				s.Join(gridInteractCanvas.DOFade(0f, 0.01f).SetUpdate(isIndependentUpdate: true)).AppendCallback(delegate
				{
					gridInteract.SetActivate(active: false);
				});
			}
		}
		else
		{
			Sequence s2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			s2.Join(interactsParent.DOScale(0f, 0.35f)).SetUpdate(isIndependentUpdate: true);
			s2.Join(m_ShowItem.transform.DOScale(0f, 0.35f)).SetUpdate(isIndependentUpdate: true);
			if (gridInteract.transform.localScale != Vector3.zero)
			{
				s2.Join(gridInteractCanvas.DOFade(0f, 0.35f)).SetUpdate(isIndependentUpdate: true).AppendCallback(delegate
				{
					gridInteract.SetActivate(active: false);
				});
			}
			if (m_ShowItem.transform.localScale != Vector3.zero)
			{
				s2.Join(showItemCanvas.DOFade(0f, 0.35f)).SetUpdate(isIndependentUpdate: true).AppendCallback(delegate
				{
					m_ShowItem.SetActivate(active: false);
				});
			}
		}
		if (otherInteract.mbFromFeGe)
		{
			otherInteract.GetComponent<Canvas>().overrideSorting = false;
			base.gameObject.SetActivate(active: false);
			otherInteract.gameObject.SetActive(value: false);
			otherInteract.mbFromFeGe = false;
			WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID = 0L;
		}
	}

	private void ShowScreenBtn(bool isShow, UnityAction action)
	{
		screenBtn.SetActivate(isShow);
		if (screenBtn != null)
		{
			screenBtn.onClick.RemoveAllListeners();
			screenBtn.onClick.AddListener(action);
		}
	}

	public List<NpcInteract> GetNpcInteracts(long npcGuid = -1L)
	{
		List<NpcInteract> list = new List<NpcInteract>();
		if (npc != null && npc.m_Entity.m_Revenge)
		{
			list.Add(new NpcInteract());
			list.Add(new NpcInteract());
			list[0].group = 1000;
			list[0].type = NpcInteract.INTERACT_TYPE.IT_KILLHIM;
			list[1].group = 1001;
			list[1].type = NpcInteract.INTERACT_TYPE.IT_GIVEUPHIM;
			return list;
		}
		if (npc != null && npc.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && npc.m_Entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Jail)
		{
			if (!Singleton<JailManager>.Instance.HaveNpc(npc.guid))
			{
				NpcInteract npcInteract = new NpcInteract
				{
					type = NpcInteract.INTERACT_TYPE.IT_EXIT
				};
				npcInteract.paramString = LocalString.interact;
				list.Add(npcInteract);
				return list;
			}
			List<NpcInteract.INTERACT_TYPE> list2 = new List<NpcInteract.INTERACT_TYPE>
			{
				NpcInteract.INTERACT_TYPE.IT_LetOff,
				NpcInteract.INTERACT_TYPE.IT_XiuRu,
				NpcInteract.INTERACT_TYPE.IT_KongHe,
				NpcInteract.INTERACT_TYPE.IT_LeSuo
			};
			list.Add(new NpcInteract());
			list[0].group = 2000;
			for (int i = 0; i < list2.Count; i++)
			{
				NpcInteract npcInteract2 = new NpcInteract();
				npcInteract2.group = 2001;
				npcInteract2.type = list2[i];
				list.Add(npcInteract2);
			}
			return list;
		}
		long npcID = npcGuid;
		if (npc != null)
		{
			npcID = npc.m_Entity.guid;
			AnswerViewNew.m_CurrentEntity = npc.m_Entity;
		}
		List<NpcInteract> npcInteractsByNpcID = NpcInteract.GetNpcInteractsByNpcID(npcID);
		for (int j = 0; j < npcInteractsByNpcID.Count; j++)
		{
			if (npc != null)
			{
				AnswerViewNew.m_CurrentEntity = npc.m_Entity;
			}
			if (npcInteractsByNpcID[j].condition2 != null && AnswerViewNew.IsMatchAnswerExtraConditions(npcInteractsByNpcID[j].condition2))
			{
				if (npcInteractsByNpcID[j].id == 93005001)
				{
					Singleton<XiaYunLuManager>.Instance.shoubangId = Mathf.Clamp(Singleton<XiaYunLuManager>.Instance.shoubangId, 1, 10);
				}
				else if (npcInteractsByNpcID[j].id == 93006001)
				{
					Singleton<XiaYunLuManager>.Instance.shoubangId = Mathf.Clamp(Singleton<XiaYunLuManager>.Instance.shoubangId, 2, 10);
				}
				continue;
			}
			if (npc != null)
			{
				AnswerViewNew.m_CurrentEntity = npc.m_Entity;
			}
			if (npcInteractsByNpcID[j].condition == null || AnswerViewNew.IsMatchAnswerExtraConditions(npcInteractsByNpcID[j].condition))
			{
				list.Add(npcInteractsByNpcID[j]);
			}
		}
		return list;
	}

	public void OnEnterTeleport()
	{
		m_Mask.SetActivate(active: false);
		interactsParent.transform.localScale = Vector3.zero;
		m_ShowItem.transform.localScale = Vector3.zero;
		gridInteract.SetActivate(active: false);
		gridInteractCanvas.alpha = 0f;
		ActivateInteracts(active: false, dontclose: true);
	}

	public void ShowOrHideRelationPanel(bool _show, long _npcid = 0L, RelationInteractType type = RelationInteractType.TanLun)
	{
		if (_show)
		{
			OnInitRelationPanel(_npcid, type);
			LeftShow();
		}
		else
		{
			LeftHide();
		}
	}

	public void OnInitRelationPanel(long _npcid, RelationInteractType type)
	{
		relationPanel.OnInit(_npcid, 0, 0, type);
	}

	public void LeftShow()
	{
		canvas_RL.alpha = 0f;
		canvas_RL.DOFade(1f, animaTime).SetUpdate(isIndependentUpdate: true);
		m_RLBg.DOAnchorPosX(0f, animaTime).SetUpdate(isIndependentUpdate: true);
	}

	public void LeftHide()
	{
		canvas_RL.alpha = 1f;
		canvas_RL.DOFade(0f, animaTime).SetUpdate(isIndependentUpdate: true);
		int num = ((AppGame.Instance.m_MobileTest || !AppGame.Instance.useOldMainView) ? 1 : (-1));
		m_RLBg.DOAnchorPosX(m_RLBg.rect.width * (float)num, animaTime).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			relationPanel.OnHide();
		});
	}
}
