using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapViewNewLeftScrollViewItem : MonoBehaviour
{
	[HideInInspector]
	public MapViewNewLeftScrollViewItemType m_MapViewNewLeftScrollViewItemType;

	public TextMeshProUGUI m_Title;

	public Image m_NpcIcon;

	public Image m_QuestIcon;

	public Image m_RightZhen;

	public Image m_BaoXiangIcon;

	public Image m_Bg;

	public Toggle m_IsShowToggle;

	public List<Sprite> m_QuestIcons = new List<Sprite>();

	public List<Sprite> m_NpcIcons = new List<Sprite>();

	public List<Sprite> m_RightZhenSP = new List<Sprite>();

	public List<Sprite> m_BgSP = new List<Sprite>();

	private bool m_IsSelected;

	private bool m_LastToggleIsOn;

	private MapViewNewQuestNpcPanel m_MapViewNewQuestNpcPanel;

	private void Awake()
	{
		m_IsSelected = false;
		m_NpcIcon.SetActivate(active: false);
		m_QuestIcon.SetActivate(active: false);
		m_BaoXiangIcon.SetActivate(active: false);
		m_MapViewNewQuestNpcPanel = MapViewNew.Instance.m_MapViewNewQuestNpcPanel;
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
		orAddComponent.On_MouseClick = OnMouseClick;
	}

	private void OnMouseClick(PointerEventData obj)
	{
		if (!m_IsSelected)
		{
			MapViewNew.Instance.UnSelectAllMapViewNewLeftScrollViewItem();
			Select();
		}
	}

	private void ShowPanel()
	{
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		m_MapViewNewQuestNpcPanel.Close();
		MapViewNew.Instance.ExitMarkState();
		MapViewNew.Instance.InvokeMapTipAction();
		if (AppGame.Instance.m_MobileTest)
		{
			MapViewNew.Instance.OnMobileLeftScrollSelected();
		}
		switch (m_MapViewNewLeftScrollViewItemType)
		{
		case MapViewNewLeftScrollViewItemType.主线:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<QuestLog> data10 = (from e in quest.GetDoingQuestLogByType(QUEST_TYPE.QUEST_TYPE_MAIN)
				where e != null
				select e as QuestLog).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data10, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.支线:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<QuestLog> data8 = (from e in quest.GetDoingQuestLogByType(QUEST_TYPE.QUEST_TYPE_BRANCH)
				where e != null
				select e as QuestLog).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data8, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.悬赏:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<XuanShangQuest> doingXuanShangQuests = Singleton<XuanShangManager>.Instance.GetDoingXuanShangQuests();
			m_MapViewNewQuestNpcPanel.SetData(doingXuanShangQuests, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.委托:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<EntrustInfo> doingEntrustInfos = Singleton<EntrustGlobalManager>.Instance.GetDoingEntrustInfos();
			m_MapViewNewQuestNpcPanel.SetData(doingEntrustInfos, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.固定NPC:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data4 = (from e in WorldManager.Instance.m_DirList.Where(delegate(LocatableController e)
				{
					if (e is NpcController npcController)
					{
						if (npcController.IsHostile(PlayerController.Instance))
						{
							return false;
						}
						NpcPrototype.NPC_SUB_TYPE npcSubType = npcController.m_Entity.m_NpcPrototype.NpcSubType;
						if (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT)
						{
							return false;
						}
						NpcEntity entity = npcController.m_Entity;
						if ((entity.m_NpcPrototype.npcAttribute & 0x10) != 0 && entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
						{
							return false;
						}
						switch (npcSubType)
						{
						case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
							return false;
						case NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat:
							return false;
						}
						bool flag = npcController.m_NpcEntity.IsCaoYao();
						bool flag2 = npcController.m_NpcEntity.IsKuangShi();
						bool flag3 = false;
						flag = false;
						flag2 = false;
						if (npcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && !npcController.m_NpcEntity.IsRandomNpc() && !flag && !flag2 && !flag3)
						{
							return false;
						}
						if (string.IsNullOrEmpty(npcController.m_NpcEntity.GetNpcName()))
						{
							return false;
						}
						if (!npcController.m_Entity.IsJiaoHuNpc())
						{
							return false;
						}
						if (!npcController.m_NpcEntity.IsRandomNpc())
						{
							return true;
						}
						if (npcController.IsHostile(PlayerController.Instance))
						{
							return true;
						}
					}
					return false;
				})
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data4, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.问号NPC:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data6 = (from e in WorldManager.Instance.m_DirList.Where(delegate(LocatableController e)
				{
					if (e is NpcController npcController)
					{
						if (npcController.IsHostile(PlayerController.Instance))
						{
							return false;
						}
						NpcPrototype.NPC_SUB_TYPE npcSubType = npcController.m_Entity.m_NpcPrototype.NpcSubType;
						if (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT)
						{
							return false;
						}
						NpcEntity entity = npcController.m_Entity;
						if ((entity.m_NpcPrototype.npcAttribute & 0x10) != 0 && entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
						{
							return false;
						}
						switch (npcSubType)
						{
						case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
							return false;
						case NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat:
							return false;
						default:
						{
							bool flag = npcController.m_NpcEntity.IsCaoYao();
							bool flag2 = npcController.m_NpcEntity.IsKuangShi();
							bool flag3 = false;
							flag = false;
							flag2 = false;
							if (npcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && !npcController.m_NpcEntity.IsRandomNpc() && !flag && !flag2 && !flag3)
							{
								return false;
							}
							if (string.IsNullOrEmpty(npcController.m_NpcEntity.GetNpcName()))
							{
								return false;
							}
							if (npcController.m_Entity.IsJiaoHuNpc())
							{
								return true;
							}
							if (!npcController.m_NpcEntity.IsRandomNpc())
							{
								return false;
							}
							npcController.IsHostile(PlayerController.Instance);
							return false;
						}
						}
					}
					return false;
				})
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data6, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.随机NPC:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data7 = (from e in WorldManager.Instance.m_DirList
				where (e is NpcController npcController && npcController.m_NpcEntity.IsRandomNpc()) ? true : false
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data7, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.红名NPC:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data2 = (from e in WorldManager.Instance.m_DirList
				where (e is NpcController npcController && npcController.IsHostile(PlayerController.Instance)) ? true : false
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data2, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.商人:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data3 = (from e in WorldManager.Instance.m_DirList
				where (e is NpcController npcController && NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_SHOP).Count > 0) ? true : false
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data3, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.悬赏接取人:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data9 = (from e in WorldManager.Instance.m_DirList.Where(delegate(LocatableController e)
				{
					if (e is NpcController npcController)
					{
						if (npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG)
						{
							return true;
						}
						if (NpcInteract.GetNpcInteractsByNpcIdAndType(npcController.m_Entity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG).Count > 0)
						{
							return true;
						}
					}
					return false;
				})
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data9, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.车夫:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data5 = (from e in WorldManager.Instance.m_DirList.Where(delegate(LocatableController e)
				{
					if (e is NpcController npcController)
					{
						if (npcController.m_NpcEntity.m_EntityType == EntityType.P_TELEPORT)
						{
							return true;
						}
						if (npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
						{
							return true;
						}
					}
					return false;
				})
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data5, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.生活:
		{
			m_MapViewNewQuestNpcPanel.Open();
			List<NpcController> data = (from e in WorldManager.Instance.m_DirList
				where (e is NpcController npcController && npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION) ? true : false
				select e as NpcController).ToList();
			m_MapViewNewQuestNpcPanel.SetData(data, m_MapViewNewLeftScrollViewItemType);
			break;
		}
		case MapViewNewLeftScrollViewItemType.宝箱:
			break;
		}
	}

	private void HidePanel()
	{
		m_MapViewNewQuestNpcPanel.Close();
	}

	private void OnMouseIn(PointerEventData obj)
	{
		ColorUtility.TryParseHtmlString("#141313", out var color);
		m_Title.color = color;
		m_Bg.sprite = m_BgSP[1];
		m_RightZhen.sprite = m_RightZhenSP[1];
	}

	private void OnMouseOut(PointerEventData obj)
	{
		Color color;
		if (m_IsSelected)
		{
			ColorUtility.TryParseHtmlString("#141313", out color);
			m_Title.color = color;
			m_Bg.sprite = m_BgSP[1];
			m_RightZhen.sprite = m_RightZhenSP[1];
		}
		else
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
			m_Title.color = color;
			m_Bg.sprite = m_BgSP[0];
			m_RightZhen.sprite = m_RightZhenSP[0];
		}
	}

	private void Select()
	{
		m_IsSelected = true;
		OnMouseIn(null);
		ShowPanel();
		m_RightZhen.GetComponent<RectTransform>().localScale = new Vector3(-1f, 1f, 1f);
	}

	public void UnSelect()
	{
		m_IsSelected = false;
		OnMouseOut(null);
		m_RightZhen.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}

	public void SetData(MapViewNewLeftScrollViewItemType type, bool isOn = true)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_MapViewNewFilterToggle.ContainsKey((int)type))
		{
			isOn = WorldManager.Instance.m_PlayerEntity.m_MapViewNewFilterToggle[(int)type];
		}
		m_MapViewNewLeftScrollViewItemType = type;
		m_IsShowToggle.SetIsOnWithoutNotify(isOn);
		m_LastToggleIsOn = m_IsShowToggle.isOn;
		MapViewNew.Instance.OnFilterToggleChange(type, isOn);
		ResetUI();
	}

	public void ResetUI()
	{
		m_IsShowToggle.onValueChanged.RemoveListener(OnIsShowToggleChanged);
		m_IsShowToggle.onValueChanged.AddListener(OnIsShowToggleChanged);
		m_NpcIcon.SetActivate(active: false);
		m_QuestIcon.SetActivate(active: false);
		m_BaoXiangIcon.SetActivate(active: false);
		m_RightZhen.SetActivate(active: false);
		switch (m_MapViewNewLeftScrollViewItemType)
		{
		case MapViewNewLeftScrollViewItemType.主线:
			m_RightZhen.SetActivate(active: true);
			m_QuestIcon.SetActivate(active: true);
			m_QuestIcon.sprite = m_QuestIcons[0];
			m_Title.SetLocalText(LocalString.zhuxian);
			break;
		case MapViewNewLeftScrollViewItemType.支线:
			m_RightZhen.SetActivate(active: true);
			m_QuestIcon.SetActivate(active: true);
			m_QuestIcon.sprite = m_QuestIcons[1];
			m_Title.SetLocalText(LocalString.zhixian);
			break;
		case MapViewNewLeftScrollViewItemType.悬赏:
			m_RightZhen.SetActivate(active: true);
			m_QuestIcon.SetActivate(active: true);
			m_QuestIcon.sprite = m_QuestIcons[2];
			m_Title.SetLocalText(LocalString.xuanshang);
			break;
		case MapViewNewLeftScrollViewItemType.委托:
			m_RightZhen.SetActivate(active: true);
			m_QuestIcon.SetActivate(active: true);
			m_QuestIcon.sprite = m_QuestIcons[3];
			m_Title.SetLocalText(LocalString.weituo2);
			break;
		case MapViewNewLeftScrollViewItemType.固定NPC:
			m_RightZhen.SetActivate(active: true);
			m_NpcIcon.SetActivate(active: true);
			m_NpcIcon.sprite = m_NpcIcons[0];
			m_Title.SetLocalText(LocalString.dingnpc);
			break;
		case MapViewNewLeftScrollViewItemType.问号NPC:
			m_RightZhen.SetActivate(active: true);
			m_NpcIcon.SetActivate(active: true);
			m_NpcIcon.sprite = m_NpcIcons[3];
			m_Title.SetLocalText(LocalString.questnpc);
			break;
		case MapViewNewLeftScrollViewItemType.随机NPC:
			m_RightZhen.SetActivate(active: true);
			m_NpcIcon.SetActivate(active: true);
			m_NpcIcon.sprite = m_NpcIcons[1];
			m_Title.SetLocalText(LocalString.randomnpc);
			break;
		case MapViewNewLeftScrollViewItemType.红名NPC:
			m_RightZhen.SetActivate(active: true);
			m_NpcIcon.SetActivate(active: true);
			m_NpcIcon.sprite = m_NpcIcons[2];
			m_Title.SetLocalText(LocalString.enemynpc);
			break;
		case MapViewNewLeftScrollViewItemType.商人:
			m_RightZhen.SetActivate(active: true);
			m_Title.SetLocalText(LocalString.shangren);
			break;
		case MapViewNewLeftScrollViewItemType.宝箱:
			m_BaoXiangIcon.SetActivate(active: true);
			m_Title.SetLocalText(LocalString.box2);
			break;
		case MapViewNewLeftScrollViewItemType.悬赏接取人:
			m_RightZhen.SetActivate(active: true);
			m_Title.SetLocalText(LocalString.acceptpoint);
			break;
		case MapViewNewLeftScrollViewItemType.车夫:
			m_RightZhen.SetActivate(active: true);
			m_Title.SetLocalText(LocalString.driver);
			break;
		case MapViewNewLeftScrollViewItemType.生活:
			m_RightZhen.SetActivate(active: true);
			m_Title.SetLocalText(LocalString.title_shenghuo);
			break;
		case MapViewNewLeftScrollViewItemType.修炼点:
			m_Title.SetLocalText(LocalString.xiulianpoint);
			break;
		}
	}

	private void OnIsShowToggleChanged(bool isOn)
	{
		if (m_LastToggleIsOn != isOn)
		{
			m_LastToggleIsOn = isOn;
			MapViewNew.Instance.OnFilterToggleChange(m_MapViewNewLeftScrollViewItemType, isOn);
		}
	}
}
