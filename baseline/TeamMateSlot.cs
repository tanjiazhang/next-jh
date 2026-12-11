using System;
using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeamMateSlot : UIItemSlot
{
	public Image icon;

	public Image taolu;

	public Image inline;

	public SwitchMatePanel switchMatePanel;

	public NpcEntity npc;

	protected override void OnReset()
	{
		base.OnReset();
		Refresh();
	}

	private void Refresh()
	{
		bool flag = switchMatePanel.team[nIndex] == 1;
		npc = WorldManager.Instance.GetEntity(switchMatePanel.team[nIndex], mbFromUI: true) as NpcEntity;
		if (npc != null)
		{
			if (icon != null)
			{
				if (flag)
				{
					npc.InitLoad();
					icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, WorldManager.Instance.m_PlayerEntity.modelClothesId.ToString() ?? "");
				}
				else
				{
					icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npc.GetHeadIcon().ToString());
				}
			}
			TAOLU_TYPE curTaoluType = npc.m_SpellManager.curTaoluType;
			taolu.sprite = switchMatePanel.huashanView.taolus[Mathf.Clamp((int)curTaoluType, 0, switchMatePanel.huashanView.taolus.Count - 1)];
			if (switchMatePanel.huashanView.editPanel.selectedTeamIndex >= switchMatePanel.huashanView.mainPanel.myTeamInfos.Count)
			{
				inline.SetActivate(active: false);
			}
			else
			{
				ZrData zrData = switchMatePanel.huashanView.mainPanel.myTeamInfos[switchMatePanel.huashanView.editPanel.selectedTeamIndex];
				new JsonData();
				JsonMapper.ToObject(zrData.zhenrong_json);
				List<NpcEntity> list = switchMatePanel.huashanView.mainPanel.myTeams[switchMatePanel.huashanView.editPanel.selectedTeamIndex];
				if (TeamManager.Instance.GetAllPlayerTeam() == null)
				{
					inline.SetActivate(active: false);
				}
				else
				{
					long npcId = switchMatePanel.team[nIndex];
					NpcEntity npcEntity = list.Find((NpcEntity e) => e.guid == npcId);
					inline.SetActivate(npcEntity != null);
					if (npcEntity != null)
					{
						npc = npcEntity;
						npc.InitLoad();
						if (flag)
						{
							icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npc as PlayerEntity).modelClothesId.ToString() ?? "");
						}
					}
				}
			}
		}
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnMouseClick;
	}

	private void OnMouseClick(PointerEventData data)
	{
		OnClickItem();
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		switchMatePanel.RefreshNpcInfo(npc);
	}
}
public class TeammateSlot : MonoBehaviour
{
	private int index = -1;

	private bool isPlayer;

	public RectTransform itemRect;

	public Image icon;

	public GameObject goBattleState;

	public Toggle toggle;

	private RecruitedTeamPartView manager;

	public Sprite[] sprite_Bg;

	private Image img_Bg;

	public Sprite[] sprite_Frame;

	private Image img_Frame;

	public RectTransform healRect;

	public int Index => index;

	public bool IsPlayer => isPlayer;

	public bool CanSelected => toggle.interactable;

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.EquipItem && isPlayer)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, PlayerController.Instance.guid.ToString());
		}
		return true;
	}

	public void InitItem(bool isPlayer, int index, ToggleGroup group)
	{
		base.gameObject.SetActivate(active: true);
		this.isPlayer = isPlayer;
		if (!isPlayer)
		{
			this.index = index;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			itemRect.anchoredPosition = Vector2.zero;
		}
		else if (isPlayer || index % 2 == 1)
		{
			itemRect.anchoredPosition = new Vector2((0f - itemRect.rect.width) / 4f, 0f);
		}
		else if (index % 2 == 0)
		{
			itemRect.anchoredPosition = new Vector2(itemRect.rect.width / 4f, 0f);
		}
		goBattleState.SetActive(value: false);
		manager = GetComponentInParent<RecruitedTeamPartView>();
		toggle = GetComponentInChildren<Toggle>();
		toggle.group = group;
		toggle.onValueChanged.AddListener(OnSlotSelected);
		img_Bg = itemRect.GetComponent<Image>();
		img_Frame = itemRect.Find("Frame").GetComponent<Image>();
	}

	public void CheckDeployState()
	{
		if (!isPlayer)
		{
			long npcId = manager.GetNpcId(index);
			if (npcId == -1)
			{
				goBattleState.SetActivate(active: false);
			}
			else
			{
				goBattleState.SetActivate(TeamManager.Instance.IsInDeployTeam(npcId));
			}
		}
	}

	public void SetSlotEnabled(bool enabled, bool isPlot = false)
	{
		img_Bg.sprite = sprite_Bg[0];
		img_Frame.sprite = sprite_Frame[0];
		if (!toggle.interactable && !enabled)
		{
			return;
		}
		toggle.interactable = enabled;
		if (!toggle.interactable)
		{
			icon.SetActivate(active: false);
			healRect.SetActivate(active: false);
			goBattleState.SetActive(value: false);
			return;
		}
		if (isPlayer)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, PlayerController.Instance.guid.ToString());
			icon.SetActivate(active: true);
			healRect.SetActivate(active: false);
			return;
		}
		long npcId = manager.GetNpcId(index);
		if (npcId == -1)
		{
			SetSlotEnabled(enabled: false);
			return;
		}
		if (TeamManager.Instance.IsInPlayerPlotTeam(npcId))
		{
			img_Bg.sprite = sprite_Bg[1];
			img_Frame.sprite = sprite_Frame[1];
		}
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			goBattleState.SetActive(npcEntity.isActive);
			icon.SetActivate(active: true);
			bool active = TeamManager.Instance.IsPlayerMemberDead(npcId);
			healRect.SetActivate(active);
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("查找的Npc不存在，无法设置Slot头像");
			}
			icon.SetActivate(active: false);
			healRect.SetActivate(active: false);
		}
	}

	public void OnSlotSelected(bool isOn)
	{
		if (!(LearnViewNew.Instance != null) || !LearnViewNew.Instance.m_IsYingDao)
		{
			if (isOn)
			{
				manager.SlotSelected(this);
			}
			toggle.isOn = isOn;
		}
	}
}
