using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class InteractTip : MonoBehaviour
{
	[HideInInspector]
	public RoleInteract parent;

	private List<NpcInteract> interacts = new List<NpcInteract>();

	private NpcInteract.INTERACT_GROUP interact_Group;

	public TextMeshProUGUI text;

	public Button interactBtn;

	public CanvasGroup cg_Select;

	public Image bg;

	public Image icon0;

	public long guid;

	public Color m_EnterColor;

	public Color m_ExitColor;

	public GameObject m_LockGO;

	public bool m_locked;

	public TextMeshProUGUI lockDes;

	public bool isSelect;

	private const int juedouID = 6;

	private const int teshuID = 14;

	public NpcInteract Group { get; set; }

	private void Awake()
	{
		interacts.Clear();
		interactBtn.onClick.RemoveAllListeners();
		interactBtn.onClick.AddListener(onInteractClick);
		m_LockGO.SetActivate(active: false);
		lockDes.SetActivate(active: false);
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutComponnet orAddComponent = this.GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = OnPointerEnter;
			orAddComponent.On_MouseOut = OnPointerExit;
		}
	}

	public void SetColor(Color color)
	{
		icon0.color = color;
		text.color = color;
	}

	public void SetLeaveTip(UnityAction action)
	{
		Group = null;
		interactBtn.onClick.RemoveAllListeners();
		interactBtn.onClick.AddListener(action);
		text.SetLocalText(LocalString.leave);
		icon0.SetActivate(active: false);
	}

	private void onInteractClick()
	{
		if (WorldManager.Instance.IsShouBingKeyboard)
		{
			cg_Select.DOFade(1f, 0.2f);
		}
		if (Group != null)
		{
			if (m_locked)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.conditionunsatisfied2);
				return;
			}
			isSelect = true;
			MPEventArgs e = new MPEventArgs(MPETypes.InteractTipButtonClick);
			e.Params.Add(Group.group);
			MPEventManager.Instance.AddNewEvent(e);
			if (Group.param2 > 0)
			{
				InteractSlot.InteractWithNpc(Group);
				return;
			}
			interacts.Sort(delegate(NpcInteract v1, NpcInteract v2)
			{
				if (v1.id == v2.id)
				{
					return 0;
				}
				return (v1.id > v2.id) ? 1 : (-1);
			});
			List<UIItemData> list = new List<UIItemData>();
			for (int num = 0; num < interacts.Count; num++)
			{
				if ((interacts[num].type != NpcInteract.INTERACT_TYPE.IT_JIEYUAN || WorldManager.Instance.m_PlayerEntity.IsFemale() != parent.Npc.m_Entity.IsFemale()) && (interacts[num].type != NpcInteract.INTERACT_TYPE.IT_JIEYI || WorldManager.Instance.m_PlayerEntity.IsFemale() == parent.Npc.m_Entity.IsFemale()))
				{
					list.Add(interacts[num]);
				}
			}
			if (Group.id == 2 || Group.id == 5)
			{
				parent.InitShowItem(list);
			}
			else
			{
				parent.InitInteracts(list);
			}
			return;
		}
		if (interact_Group == NpcInteract.INTERACT_GROUP.CHUAN_SONG)
		{
			parent.otherInteract.iNTERACTTYPE = NpcInteract.INTERACT_TYPE.IT_TELEPORT;
			parent.otherInteract.gameObject.SetActive(value: true);
			parent.otherInteract.SetInteract(0L, 0L);
			return;
		}
		List<UIItemData> list2 = new List<UIItemData>();
		for (int num2 = 0; num2 < interacts.Count; num2++)
		{
			if (interacts[num2].condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(interacts[num2].condition))
			{
				continue;
			}
			if (interacts[num2].type == NpcInteract.INTERACT_TYPE.IT_JIEYUAN)
			{
				int num3 = parent.Npc.m_Entity.NpcGender();
				if (num3 <= 0 || num3 == WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.sex)
				{
					continue;
				}
			}
			if (interacts[num2].type == NpcInteract.INTERACT_TYPE.IT_JIEYI)
			{
				int num4 = parent.Npc.m_Entity.NpcGender();
				if (num4 > 0 && num4 != WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.sex)
				{
					continue;
				}
			}
			list2.Add(interacts[num2]);
		}
		parent.InitInteracts(list2);
	}

	private void OnDisable()
	{
		if (Group != null)
		{
			lockDes.SetActivate(active: false);
			cg_Select.DOFade(0f, 0.2f);
			icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, Group.group.ToString());
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.InteractTipButtonClick)
		{
			int.TryParse(args.Params[0].ToString(), out var result);
			if (Group != null && result != Group.group)
			{
				isSelect = false;
				cg_Select.DOFade(0f, 0.2f);
				text.color = m_ExitColor;
				icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, Group.group.ToString());
			}
		}
		return true;
	}

	public void OnInit(List<NpcInteract> npcInteracts)
	{
		interactBtn.onClick.RemoveAllListeners();
		interactBtn.onClick.AddListener(onInteractClick);
		isSelect = false;
		cg_Select.DOFade(0f, 0.2f);
		text.color = m_ExitColor;
		icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, Group.group.ToString());
		m_locked = false;
		m_LockGO.SetActivate(active: false);
		if (parent == null)
		{
			parent = RoleInteract.Instance;
		}
		guid = parent.guid;
		interacts.Clear();
		SetColor(m_ExitColor);
		if (Group != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			for (int i = 0; i < npcInteracts.Count; i++)
			{
				if (npcInteracts[i].group == Group.group)
				{
					interacts.Add(npcInteracts[i]);
				}
				AnswerConditions condition = npcInteracts[i].condition3;
				if (npcInteracts[i].type == Group.type && condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(condition))
				{
					if (Tools.IsStrAvailable(Stringlang.GetStr(npcInteracts[i].lockDes)))
					{
						lockDes.SetLocalText(Stringlang.GetStr(npcInteracts[i].lockDes));
					}
					else
					{
						lockDes.SetLocalText(Stringlang.GetStr(npcInteracts[i].des));
					}
					InteractSlot.SetCustomLockDes(lockDes, parent.Npc, npcInteracts[i]);
					m_locked = true;
					m_LockGO.SetActivate(active: true);
				}
			}
		}
		else
		{
			interacts = NpcInteract.GetNPcInteractsByGroup(interact_Group, npcInteracts);
		}
		if (Group == null || Group.param2 <= 0)
		{
			_ = interact_Group;
			_ = 7;
		}
		interactBtn.interactable = interacts.Count > 0;
		if (!interactBtn.interactable)
		{
			text.color = Color.gray;
			icon0.SetActivate(active: false);
		}
		if (Group != null)
		{
			long.TryParse(Group.paramString, out var result);
			text.SetLocalText(Stringlang.GetStr(result));
			icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, Group.group.ToString());
			if (icon0.sprite == null)
			{
				icon0.SetActivate(active: false);
			}
			else
			{
				icon0.SetActivate(active: true);
			}
		}
		else
		{
			text.SetLocalText(LocalStringArray.INTERACT_STR[(int)(interact_Group - 1)]);
		}
		base.gameObject.SetActivate(active: true);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!interactBtn.interactable)
		{
			return;
		}
		if (Group != null)
		{
			NpcInteract.INTERACT_TYPE type = Group.type;
			if ((uint)(type - 16) <= 2u || (uint)(type - 27) <= 1u || type == NpcInteract.INTERACT_TYPE.IT_LUNDAO)
			{
				AudioController.PlayBtn("system_jiaohubidou", mbOverlap: true);
			}
			else
			{
				AudioController.PlayBtn("system_tongyongdj", mbOverlap: true);
			}
			icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, $"0{Group.group}");
		}
		lockDes.SetActivate(m_locked);
		cg_Select.DOFade(1f, 0.2f);
		text.color = m_EnterColor;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!interactBtn.interactable)
		{
			return;
		}
		lockDes.SetActivate(active: false);
		if (!isSelect)
		{
			cg_Select.DOFade(0f, 0.2f);
			text.color = m_ExitColor;
			if (Group != null)
			{
				icon0.sprite = Tools.GetIconSprite(IconType.IT_INTERACT, Group.group.ToString());
			}
		}
		if (Group != null)
		{
			if (Group.id == 6)
			{
				SetColor(new Color(0.7490196f, 0.372549f, 0.5843138f));
			}
			else if (Group.id == 14)
			{
				SetColor(new Color(0.9803922f, 0.7803922f, 0.4078431f));
			}
		}
	}
}
