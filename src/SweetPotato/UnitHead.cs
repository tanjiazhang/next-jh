using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class UnitHead
{
	private UnitController m_UnitController;

	private GameObject titleAndName;

	private GameObject title;

	private GameObject jingjieText;

	private MeshRenderer jingjieBg;

	private GameObject gangName;

	public GameObject parent;

	private bool m_NameShowed;

	private bool m_hideHpBar;

	private bool m_hideHpBarByScript;

	private GameObject hp;

	private GameObject hpTitleAndName;

	private GameObject hpfill;

	private Slider hpslider;

	private bool m_hideQiDunBar;

	private bool m_hideQiDunBarByScript;

	private GameObject qidun;

	private GameObject qidunfill;

	private BuffContainer buff_npc;

	private MeshRenderer mr_ShopIcon;

	private MeshRenderer mr_QianXingIcon;

	private MeshRenderer mr_TaskIcon;

	private static Dictionary<int, Texture2D> _texture2Ds = new Dictionary<int, Texture2D>();

	private static Dictionary<string, Texture2D> m_QuestTexture2DDic = new Dictionary<string, Texture2D>();

	private bool alwaysHide;

	private MeshRenderer m_QuestIcon;

	private MeshRenderer m_QuestIconQuan;

	private MeshRenderer m_QuestTargetIcon;

	private GameObject go_OutOfCombat;

	private MeshRenderer mr_OutOfCombatIcon;

	private MeshRenderer mr_CountdownCircle;

	private bool m_IsShowOutOfCombat = true;

	private float m_ShowOutOfCombatTimer;

	private float m_OutOfCombatShowTime = 6f;

	private float m_LastRefreshQuestIconTime;

	private bool m_Is3061Npc;

	private MeshRenderer m_SelectedIcon;

	private bool m_EventAdded;

	private GameObject nanBattleLevel;

	private GameObject weiBattleLevel;

	private static List<GameObject> m_Pools = new List<GameObject>();

	private float m_LastEventTime = -1f;

	private Coroutine m_WaitDoForceRefreshQuestIconCoroutine;

	private bool m_taskShow;

	private bool titleAndNameActive;

	private string titleAndNameColor = "";

	private bool multiLine;

	private Vector3 jingjieOffset = new Vector3(0f, 1f, 0f);

	private SuperTextMesh jingjieSuperText;

	private Vector3 offset = new Vector3(0f, 0.2f, 0f);

	private static readonly Color HostileColor = new Color(1f, 0f, 0f, 1f);

	private static readonly Color FriendColor = new Color(0.5f, 1f, 0f, 1f);

	private static readonly Color NormalColor = new Color(1f, 1f, 0.6f, 1f);

	private List<Texture> textures = new List<Texture>();

	public Transform Target;

	public Vector3 offSet = Vector3.zero;

	private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

	private List<Image> images = new List<Image>();

	private List<TextMeshProUGUI> texts = new List<TextMeshProUGUI>();

	private GameObject TitleAndName
	{
		get
		{
			if (m_UnitController != null && (m_UnitController.m_Entity.m_CompareWithPlayer || m_UnitController.m_Entity.m_RobbedByPlayer || PlayerController.Instance.CanAttack(m_UnitController)))
			{
				return hpTitleAndName;
			}
			return titleAndName;
		}
	}

	public bool IsShowOutOfCombatIcon => m_IsShowOutOfCombat;

	public static void PushPool(GameObject go)
	{
		m_Pools.Add(go);
		go.SetActive(value: false);
	}

	private static GameObject GetPool()
	{
		if (m_Pools.Count > 0)
		{
			GameObject gameObject = m_Pools[m_Pools.Count - 1];
			m_Pools.RemoveAt(m_Pools.Count - 1);
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
				return gameObject;
			}
		}
		GameObject gameObject2 = null;
		gameObject2 = ((!AppGame.Instance.use2dHPBar) ? ResourceManager.Instance.SyncLoadAsset<GameObject>("Gui/gui", "Gui/UnitHead") : ResourceManager.Instance.SyncLoadAsset<GameObject>("Gui/gui", "Gui/UnitHead2D"));
		return UnityEngine.Object.Instantiate(gameObject2);
	}

	public void Init(UnitController unitController)
	{
		if (!m_EventAdded)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEventHandle));
			m_EventAdded = true;
		}
		m_UnitController = unitController;
		parent = GetPool();
		parent.name = "(unithead)" + unitController.name;
		Target = unitController.transform;
		parent.transform.SetParent(m_UnitController.transform);
		PushSelf();
		SetPos();
		titleAndName = Tools.GetGameobjectByName(parent.transform, "titleAndName");
		title = Tools.GetGameobjectByName(parent.transform, "Title");
		jingjieText = Tools.GetGameobjectByName(parent.transform, "jingjieText");
		jingjieBg = Tools.GetGameobjectByName(parent.transform, "jingjieBg").GetComponent<MeshRenderer>();
		gangName = Tools.GetGameobjectByName(parent.transform, "gangName");
		hp = Tools.GetGameobjectByName(parent.transform, "hp");
		hpTitleAndName = Tools.GetGameobjectByName(parent.transform, "hptitleAndName");
		if (AppGame.Instance.use2dHPBar)
		{
			hpslider = Tools.GetGameobjectByName(parent.transform, "hpslider").GetComponent<Slider>();
		}
		else
		{
			hpfill = Tools.GetGameobjectByName(parent.transform, "hpfill");
		}
		hp.gameObject.SetActive(value: false);
		qidun = Tools.GetGameobjectByName(parent.transform, "qidun");
		qidunfill = Tools.GetGameobjectByName(parent.transform, "qidunfill");
		qidun.gameObject.SetActive(value: false);
		if (mr_TaskIcon == null)
		{
			mr_TaskIcon = Tools.GetGameobjectByName(parent.transform, "tasktype").GetComponent<MeshRenderer>();
			mr_TaskIcon.gameObject.SetActivate(active: false);
		}
		if (nanBattleLevel == null)
		{
			nanBattleLevel = Tools.GetGameobjectByName(parent.transform, "nanBattleLevel");
			nanBattleLevel.gameObject.SetActivate(active: false);
		}
		if (weiBattleLevel == null)
		{
			weiBattleLevel = Tools.GetGameobjectByName(parent.transform, "weiBattleLevel");
			weiBattleLevel.gameObject.SetActivate(active: false);
		}
		if (mr_ShopIcon == null)
		{
			mr_ShopIcon = Tools.GetGameobjectByName(parent.transform, "shoptype").GetComponent<MeshRenderer>();
			mr_ShopIcon.gameObject.SetActive(value: false);
			if (m_UnitController is NpcController)
			{
				NpcEntity entity = (m_UnitController as NpcController).m_Entity;
				List<NpcInteract> value = new List<NpcInteract>();
				if ((entity != null && NpcInteract.mTemplateListOfKeyNpcId.TryGetValue(m_UnitController.guid, out value)) || entity.IsHaveLiveType())
				{
					if (value == null)
					{
						value = new List<NpcInteract>();
					}
					for (int i = 0; i < value.Count; i++)
					{
						if (value[i].type == NpcInteract.INTERACT_TYPE.IT_SHOP && value[i].param0 > 0)
						{
							entity.shopType = value[i].param0;
						}
						if (value[i].type == NpcInteract.INTERACT_TYPE.IT_TELEPORT)
						{
							entity.shopType = 19;
						}
						else if (value[i].type == NpcInteract.INTERACT_TYPE.IT_XUANSHANG_FUZEREN)
						{
							entity.shopType = 20;
						}
						else if (value[i].type == NpcInteract.INTERACT_TYPE.IT_MENPAIXUANSHANG)
						{
							entity.shopType = 20;
						}
					}
					CheckShopType(entity);
				}
			}
		}
		if (mr_QianXingIcon == null)
		{
			mr_QianXingIcon = Tools.GetGameobjectByName(parent.transform, "QianXingEye").GetComponent<MeshRenderer>();
			mr_QianXingIcon.SetActivate(active: false);
			mr_QianXingIcon.material.SetFloat("_PosOffsetX", 0f);
			mr_QianXingIcon.material.SetFloat("_PosOffsetY", 0.375f);
			mr_QianXingIcon.material.SetFloat("_ScaleX", 0.1f);
			mr_QianXingIcon.material.SetFloat("_ScaleY", 0.055f);
		}
		go_OutOfCombat = Tools.GetGameobjectByName(parent.transform, "OutOfCombat");
		mr_OutOfCombatIcon = Tools.GetGameobjectByName(parent.transform, "OutOfCombatIcon").GetComponent<MeshRenderer>();
		mr_CountdownCircle = Tools.GetGameobjectByName(parent.transform, "OutOfCombatCircle").GetComponent<MeshRenderer>();
		bool flag = WorldManager.Instance.IsPlayer(m_UnitController.guid);
		if (flag)
		{
			SetHideHpBar(hideHpbar: true);
			SetHideQiDunBar(hideQiDunbar: true);
			ShowName(mbShow: false);
			ShowOrHideOutOfCombatIcon(isShow: false);
			return;
		}
		if (m_UnitController.m_Entity == null || m_UnitController.m_Entity.m_NpcPrototype == null)
		{
			SetHideHpBar(hideHpbar: true);
			SetHideQiDunBar(hideQiDunbar: true);
			ShowName(mbShow: false);
			ShowOrHideOutOfCombatIcon(isShow: false);
			return;
		}
		if (m_UnitController.m_Entity.m_NpcPrototype.baseId == 3061)
		{
			m_Is3061Npc = true;
		}
		if (m_UnitController.m_Entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION)
		{
			m_Is3061Npc = true;
		}
		int npcAttribute = m_UnitController.m_Entity.m_NpcPrototype.npcAttribute;
		m_UnitController.m_Entity.IsJiaoHuNpc();
		_ = m_UnitController.m_Entity.m_NpcPrototype.NpcSubType;
		if (!flag && (npcAttribute & 0x10) == 0)
		{
			buff_npc = Tools.GetGameobjectByName(parent.transform, "buff").GetComponent<BuffContainer>();
			if (buff_npc != null)
			{
				buff_npc.SetBuffOwner(unitController);
			}
		}
		ShowName(mbShow: false);
		SetHideHpBar(hideHpbar: true);
		SetHideQiDunBar(hideQiDunbar: true);
		RefreshSelectedIcon(show: false);
		ShowOrHideOutOfCombatIcon(isShow: false);
	}

	private void CheckShopType(NpcEntity entity)
	{
		if (entity.shopType > 0 || entity.IsHaveLiveType())
		{
			Sprite sprite = null;
			string text = "";
			if (entity.shopType > 0)
			{
				text = (m_UnitController as NpcController).m_Entity.shopType.ToString();
			}
			else
			{
				text = $"live_{entity.m_NpcPrototype.miscValue}";
				Tools.GetGameobjectByName(parent.transform, "shoptype").transform.localPosition = new Vector3(0f, 5f, 0f);
			}
			sprite = Tools.GetIconSprite(IconType.IT_SHOP, text);
			if (AppGame.Instance.use2dHPBar)
			{
				mr_ShopIcon.GetComponent<Image>().sprite = sprite;
				return;
			}
			Texture texture = sprite.texture;
			Vector4 value = new Vector4(sprite.textureRect.width / (float)sprite.texture.width, sprite.textureRect.height / (float)sprite.texture.height, sprite.textureRect.x / (float)sprite.texture.width, sprite.textureRect.y / (float)sprite.texture.height);
			mr_ShopIcon.material.SetFloat("_PosOffsetX", 0f);
			mr_ShopIcon.material.SetFloat("_PosOffsetY", 0.115f);
			mr_ShopIcon.material.SetFloat("_ScaleX", 0.085f);
			mr_ShopIcon.material.SetFloat("_ScaleY", 0.085f);
			mr_ShopIcon.material.SetTexture("_MainTex", texture);
			mr_ShopIcon.material.SetVector("_MainTex_ST", value);
		}
	}

	private bool OnMpEventHandle(MPEventArgs args)
	{
		if (parent == null || parent.transform == null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEventHandle));
			return true;
		}
		if (args.Type == MPETypes.QUEST_FINISH || args.Type == MPETypes.BAG_ADD_ITEM || args.Type == MPETypes.BUBBLE_TALK || args.Type == MPETypes.ON_NPCCHATVIEW_CLOSE || args.Type == MPETypes.CHAT_ONE_WORDS || args.Type == MPETypes.InteractButtonClick || args.Type == MPETypes.WINED_NPC || args.Type == MPETypes.KILLED_NPC || args.Type == MPETypes.SceneStateChanged)
		{
			if (Time.time - m_LastEventTime <= 1f)
			{
				if (m_WaitDoForceRefreshQuestIconCoroutine != null)
				{
					AppGame.Instance.StopCoroutine(m_WaitDoForceRefreshQuestIconCoroutine);
					m_WaitDoForceRefreshQuestIconCoroutine = AppGame.Instance.StartCoroutine(WaitDoForceRefreshQuestIcon());
				}
				return true;
			}
			m_LastEventTime = Time.time;
			ForceRefreshQuestIcon();
		}
		return true;
	}

	private IEnumerator WaitDoForceRefreshQuestIcon()
	{
		yield return new WaitForSecondsRealtime(1f);
		m_LastEventTime = Time.time;
		ForceRefreshQuestIcon();
	}

	public void RefreshQuestIcon(bool show, bool refreshInfo = true)
	{
		if (m_QuestIcon == null)
		{
			GameObject gameobjectByName = Tools.GetGameobjectByName(parent.transform, "questIcon");
			if (gameobjectByName != null)
			{
				m_QuestIcon = gameobjectByName.GetComponent<MeshRenderer>();
			}
		}
		if (m_QuestIconQuan == null)
		{
			GameObject gameobjectByName2 = Tools.GetGameobjectByName(parent.transform, "questIconQuan");
			if (gameobjectByName2 != null)
			{
				m_QuestIconQuan = gameobjectByName2.GetComponent<MeshRenderer>();
			}
		}
		if (m_QuestTargetIcon == null)
		{
			GameObject gameobjectByName3 = Tools.GetGameobjectByName(parent.transform, "questTargetIcon");
			if (gameobjectByName3 != null)
			{
				m_QuestTargetIcon = gameobjectByName3.GetComponent<MeshRenderer>();
			}
		}
		if (m_QuestIcon == null || m_QuestTargetIcon == null || m_QuestIconQuan == null)
		{
			return;
		}
		if (m_UnitController == null || m_UnitController.m_Entity == null)
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: false);
			return;
		}
		if (!show)
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: false);
			return;
		}
		if (refreshInfo)
		{
			RefreshUnitHeadQuestInfo();
		}
		UnitHeadQuestInfo unitHeadQuestInfo = m_UnitController.m_Entity.m_UnitHeadQuestInfo;
		if (unitHeadQuestInfo == null)
		{
			return;
		}
		float num = m_UnitController.m_Entity.GetNpcName().Length;
		num = ((Singleton<LocalMgr>.Instance.curLanguage == Language.zh_TC || Singleton<LocalMgr>.Instance.curLanguage == Language.zh_CN) ? num : (num / 2f));
		num = 5f;
		float num2 = 0f;
		if (!m_hideHpBar)
		{
			num2 = 0.05f;
		}
		if (!AppGame.Instance.use2dHPBar)
		{
			m_QuestIcon.material?.SetFloat("_PosOffsetX", 0.035f + num2 + 0.02f * (num - 1f));
			m_QuestIconQuan.material?.SetFloat("_PosOffsetX", 0.035f + num2 + 0.02f * (num - 1f));
			m_QuestTargetIcon.material?.SetFloat("_PosOffsetX", 0f - (0.035f + num2 + 0.02f * (num - 1f)));
		}
		if (unitHeadQuestInfo.m_MainQuest)
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: true);
			GetQuestIconNew("1zhuxianbiao", m_QuestTargetIcon);
		}
		else if (unitHeadQuestInfo.m_BranchQuest)
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: true);
			GetQuestIconNew("1zhixianbiao", m_QuestTargetIcon);
		}
		else if (unitHeadQuestInfo.m_QiYuQuest)
		{
			m_QuestIcon.SetActivate(active: true);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: false);
			GetQuestIconNew("1qiyu", m_QuestIcon);
		}
		else if (unitHeadQuestInfo.m_WeiTuoQuestWaitAccept || unitHeadQuestInfo.m_WeiTuoQuestAccepted || unitHeadQuestInfo.m_WeiTuoQuestCanFinish || unitHeadQuestInfo.m_IsWeiTuoQuestTarget)
		{
			if (unitHeadQuestInfo.m_IsWeiTuoQuestTarget)
			{
				m_QuestTargetIcon.SetActivate(active: true);
				GetQuestIconNew("1weituobiao", m_QuestTargetIcon);
			}
			else
			{
				m_QuestTargetIcon.SetActivate(active: false);
			}
			if (unitHeadQuestInfo.m_WeiTuoQuestCanFinish)
			{
				m_QuestIcon.SetActivate(active: true);
				m_QuestIconQuan.SetActivate(active: true);
				GetQuestIconNew("wenhao", m_QuestIcon);
				GetQuestIconNew("kuangweituo", m_QuestIconQuan);
			}
			else if (unitHeadQuestInfo.m_WeiTuoQuestAccepted)
			{
				m_QuestIcon.SetActivate(active: false);
				m_QuestIconQuan.SetActivate(active: false);
			}
			else if (unitHeadQuestInfo.m_WeiTuoQuestWaitAccept)
			{
				m_QuestIcon.SetActivate(active: true);
				m_QuestIconQuan.SetActivate(active: true);
				GetQuestIconNew("gantanhao", m_QuestIcon);
				GetQuestIconNew("kuangweituo", m_QuestIconQuan);
			}
		}
		else if (unitHeadQuestInfo.m_IsXuanShangQuestTarget)
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: true);
			GetQuestIconNew("1xuanshangbiao", m_QuestTargetIcon);
		}
		else
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: false);
		}
		if (m_UnitController != null && TeamManager.Instance.IsInPlayerTeam(m_UnitController.guid))
		{
			m_QuestIcon.SetActivate(active: false);
			m_QuestIconQuan.SetActivate(active: false);
			m_QuestTargetIcon.SetActivate(active: false);
		}
	}

	public void RefreshUnitHeadQuestInfo()
	{
		UnitHeadQuestInfo unitHeadQuestInfo = m_UnitController.m_Entity.m_UnitHeadQuestInfo;
		NpcEntity entity = m_UnitController.m_Entity;
		unitHeadQuestInfo.Reset();
		List<QuestLog> doingMainBranchQuest = WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingMainBranchQuest();
		for (int i = 0; i < doingMainBranchQuest.Count; i++)
		{
			QuestPrototype questPro = doingMainBranchQuest[i].m_questPro;
			if (questPro.questType != QUEST_TYPE.QUEST_TYPE_MAIN && questPro.questType != QUEST_TYPE.QUEST_TYPE_BRANCH)
			{
				continue;
			}
			bool flag = false;
			if (questPro.finish_condition_groupid <= 0)
			{
				continue;
			}
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questPro.finish_condition_groupid);
			for (int j = 0; j < infoListByGroup?.Count; j++)
			{
				ConditionPrototype conditionPrototype = infoListByGroup[j];
				if (!conditionPrototype.IsActiveIgnoreScript() || !conditionPrototype.IsCanShow() || conditionPrototype.IsAchievedIngoreScript())
				{
					continue;
				}
				switch (conditionPrototype.type)
				{
				case conditiontype.talktonpc:
					if (conditionPrototype.conditionData.npcIdData.npcId == entity.guid)
					{
						flag = true;
					}
					break;
				}
			}
			if (flag)
			{
				if (questPro.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
				{
					unitHeadQuestInfo.m_MainQuest = true;
				}
				else if (questPro.questType == QUEST_TYPE.QUEST_TYPE_BRANCH)
				{
					unitHeadQuestInfo.m_BranchQuest = true;
				}
			}
		}
		if (entity != null && (from e in NpcInteract.GetNpcInteractsByNpcID(entity.guid)
			where e.@group == 1 && e.type == NpcInteract.INTERACT_TYPE.IT_SCRIPT
			select e).Where(delegate(NpcInteract e)
		{
			if (e.condition2 != null && AnswerViewNew.IsMatchAnswerExtraConditions(e.condition2))
			{
				return false;
			}
			return (e.condition == null || AnswerViewNew.IsMatchAnswerExtraConditions(e.condition)) ? true : false;
		}).ToList().Count > 0)
		{
			unitHeadQuestInfo.m_QiYuQuest = true;
		}
		if (entity != null && entity.m_EntrustManager != null)
		{
			entity.m_EntrustManager.CheckGroup();
			unitHeadQuestInfo.m_WeiTuoQuestWaitAccept = Singleton<EntrustGlobalManager>.Instance.IsNpcHaveWaitEntrust(entity);
			unitHeadQuestInfo.m_WeiTuoQuestAccepted = Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(entity.m_EntrustManager);
			unitHeadQuestInfo.m_WeiTuoQuestCanFinish = Singleton<EntrustGlobalManager>.Instance.IsEntrustCanFinish(entity.m_EntrustManager);
			unitHeadQuestInfo.m_IsWeiTuoQuestTarget = Singleton<EntrustGlobalManager>.Instance.CheckNpcIsEntrustTarget(entity);
			if (unitHeadQuestInfo.m_WeiTuoQuestWaitAccept)
			{
				bool flag2 = false;
				foreach (NpcInteract item in NpcInteract.GetNpcInteractsByNpcID(entity.guid))
				{
					if (item.type == NpcInteract.INTERACT_TYPE.IT_ENTRUST)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					unitHeadQuestInfo.m_WeiTuoQuestWaitAccept = false;
				}
			}
		}
		if (entity != null)
		{
			unitHeadQuestInfo.m_IsXuanShangQuestTarget = Singleton<XuanShangManager>.Instance.CheckNpcIsXuanShangQuestTarget(entity);
		}
	}

	private Texture2D GetQuestIcon(string key)
	{
		if (!m_QuestTexture2DDic.TryGetValue(key, out var value))
		{
			value = Tools.GetIconSprite(IconType.IT_HEAD_QUEST_ICON, key).texture;
			m_QuestTexture2DDic[key] = value;
		}
		return value;
	}

	private void GetQuestIconNew(string key, MeshRenderer renderer)
	{
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_MAPICON, key);
		if (AppGame.Instance.use2dHPBar)
		{
			renderer.GetComponent<Image>().sprite = iconSprite;
		}
		else if (renderer != null)
		{
			Vector4 value = new Vector4(iconSprite.textureRect.width / (float)iconSprite.texture.width, iconSprite.textureRect.height / (float)iconSprite.texture.height, iconSprite.textureRect.x / (float)iconSprite.texture.width, iconSprite.textureRect.y / (float)iconSprite.texture.height);
			renderer.material.SetTexture("_MainTex", iconSprite.texture);
			renderer.material.SetVector("_MainTex_ST", value);
		}
	}

	public void RefreshSelectedIcon(bool show)
	{
		if (m_SelectedIcon == null)
		{
			GameObject gameobjectByName = Tools.GetGameobjectByName(parent.transform, "selectedIcon");
			if (gameobjectByName != null)
			{
				m_SelectedIcon = gameobjectByName.GetComponent<MeshRenderer>();
			}
		}
		if (m_UnitController == null || m_UnitController.m_Entity == null)
		{
			m_SelectedIcon.SetActivate(active: false);
		}
		else
		{
			m_SelectedIcon.SetActivate(show);
		}
	}

	public void SetPos()
	{
		offSet = m_UnitController.m_PosOffsetTop + new Vector3(0f, 0.05f, 0f);
		parent.transform.position = m_UnitController.transform.position + m_UnitController.m_PosOffsetTop + new Vector3(0f, 0.05f, 0f);
		parent.transform.localRotation = Quaternion.identity;
	}

	public void Init(LocatableController root, string name, Vector3 offset, string color = "")
	{
		if (!m_EventAdded)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEventHandle));
			m_EventAdded = true;
		}
		parent = GetPool();
		parent.name = "(unithead)" + root.name;
		parent.transform.SetParent(root.transform);
		parent.transform.position = root.transform.position + offset;
		parent.transform.localRotation = Quaternion.identity;
		offSet = offset;
		Target = root.transform;
		PushSelf();
		titleAndName = Tools.GetGameobjectByName(parent.transform, "titleAndName");
		title = Tools.GetGameobjectByName(parent.transform, "Title");
		jingjieText = Tools.GetGameobjectByName(parent.transform, "jingjieText");
		jingjieBg = Tools.GetGameobjectByName(parent.transform, "jingjieBg").GetComponent<MeshRenderer>();
		gangName = Tools.GetGameobjectByName(parent.transform, "gangName");
		hp = Tools.GetGameobjectByName(parent.transform, "hp");
		hpTitleAndName = Tools.GetGameobjectByName(parent.transform, "hptitleAndName");
		if (AppGame.Instance.use2dHPBar)
		{
			hpslider = Tools.GetGameobjectByName(parent.transform, "hpslider").GetComponent<Slider>();
		}
		else
		{
			hpfill = Tools.GetGameobjectByName(parent.transform, "hpfill");
		}
		hp.gameObject.SetActive(value: false);
		Color color2 = Color.white;
		ColorUtility.TryParseHtmlString(color, out color2);
		if (AppGame.Instance.use2dHPBar)
		{
			TitleAndName.GetComponent<TextMeshProUGUI>().color = color2;
			TitleAndName.GetComponent<TextMeshProUGUI>().text = name;
		}
		else
		{
			TitleAndName.GetComponent<SuperTextMesh>().color = color2;
			TitleAndName.GetComponent<SuperTextMesh>().text = name;
		}
		if (m_UnitController != null && !WorldManager.Instance.IsPlayer(m_UnitController.guid) && (m_UnitController.m_Entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_NPC || m_UnitController.m_Entity.IsRandomNpc() || m_UnitController.m_Entity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG) && ((m_UnitController.m_Entity.m_NpcPrototype.npcAttribute & 2) != 0 || (m_UnitController.m_Entity.m_NpcPrototype.npcAttribute & 0x10) != 0))
		{
			SetHideHpBar(hideHpbar: true);
			SetHideQiDunBar(hideQiDunbar: true);
			ShowName(mbShow: false);
		}
		RefreshSelectedIcon(show: false);
	}

	public void ForceRefreshQuestIcon()
	{
		if (m_NameShowed)
		{
			RefreshQuestIcon(show: true);
		}
	}

	public void ShowTask(bool show)
	{
		if (mr_TaskIcon != null && mr_TaskIcon.gameObject != null)
		{
			mr_TaskIcon?.gameObject.SetActivate(show);
		}
		m_taskShow = show;
	}

	public void ShowName(bool mbShow, bool forceShowName = true)
	{
		mr_TaskIcon?.gameObject.SetActivate(m_taskShow && mbShow);
		mbShow = !m_taskShow && mbShow;
		if (m_Is3061Npc)
		{
			NpcController npcController = m_UnitController as NpcController;
			mr_ShopIcon.SetActivate((npcController.m_Entity.shopType > 0 || npcController.m_Entity.IsHaveLiveType()) && mbShow && !TeamManager.Instance.IsInPlayerTeam(npcController.guid));
			mbShow = false;
		}
		if (m_NameShowed == mbShow && !forceShowName)
		{
			SetNameColor(m_NameShowed);
			return;
		}
		m_NameShowed = mbShow;
		RefreshQuestIcon(mbShow);
		TitleAndName.SetActivate(mbShow);
		title.SetActivate(mbShow);
		jingjieText.SetActivate(mbShow);
		ShowJingjieBg();
		titleAndNameActive = mbShow;
		gangName.SetActivate(mbShow);
		if (mr_ShopIcon != null && m_UnitController != null && m_UnitController is NpcController npcController2)
		{
			mr_ShopIcon.SetActivate((npcController2.m_Entity.shopType > 0 || npcController2.m_Entity.IsHaveLiveType()) && mbShow && !TeamManager.Instance.IsInPlayerTeam(npcController2.guid));
			if (npcController2.m_NpcEntity != null && npcController2.m_NpcEntity.m_NpcPrototype != null && npcController2.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MINE && EffectManager.Instance != null)
			{
				Transform effectTransform = EffectManager.Instance.GetEffectTransform(npcController2.m_nSfxEffect);
				if (effectTransform != null)
				{
					effectTransform.gameObject.SetActivate(mbShow);
				}
			}
		}
		SetText(jingjieText);
		if (!mbShow || m_UnitController == null || WorldManager.Instance.IsPlayer(m_UnitController.guid))
		{
			return;
		}
		NpcController npcController3 = m_UnitController as NpcController;
		if (!(npcController3 != null))
		{
			return;
		}
		NpcPrototype npcPrototype = npcController3.m_NpcEntity.m_NpcPrototype;
		if (npcPrototype == null)
		{
			return;
		}
		if (npcPrototype.titleId != -1)
		{
			string npcName = npcController3.m_NpcEntity.GetNpcName();
			SetNameColor(mbShow);
			if (NpcPrototype.GetTitleStr(npcController3.m_NpcEntity.m_NpcPrototype) != "")
			{
				multiLine = false;
				if (string.IsNullOrEmpty(npcName))
				{
					SetText(TitleAndName);
					SetText(title);
				}
				else
				{
					SetText(title);
					multiLine = false;
					SetText(TitleAndName, (npcController3.m_NpcEntity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED) ? "" : ("[" + NpcPrototype.GetTitleStr(npcController3.m_NpcEntity.m_NpcPrototype) + "]" + npcName));
				}
			}
			else
			{
				SetText(TitleAndName, npcName);
			}
		}
		string str = "";
		if (!npcController3.m_NpcEntity.IsHumanOrAnimal())
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_StuntManager.IsEquiped(10305L))
		{
			if (jingjieText != null)
			{
				int jingjieGangLevel = npcController3.m_NpcEntity.jingjieGangLevel;
				ColorUtility.TryParseHtmlString("f0f0f0", out var color);
				if (jingjieGangLevel == 0 || jingjieGangLevel > 13)
				{
					str = "";
				}
				else if (jingjieGangLevel == 13)
				{
					ShowJingjieBg(isShow: true);
					SetText(jingjieText);
				}
				else
				{
					str = LocalStringArray.JingJieMiaoShu[jingjieGangLevel - 1] ?? "";
					color = Tools.GetRealmColor(jingjieGangLevel);
				}
				SetText(jingjieText, str);
				SetTextColor(jingjieText, color);
			}
		}
		else
		{
			Npc_ColorTitle npc_ColorTitle = Npc_ColorTitle.GetTitle(npcController3.m_NpcEntity.m_NpcPrototype.id);
			if (npc_ColorTitle != null)
			{
				ColorUtility.TryParseHtmlString("#" + npc_ColorTitle.color, out var color2);
				SetText(jingjieText, Stringlang.GetStr(npc_ColorTitle.title));
				SetTextColor(jingjieText, color2);
			}
		}
		float num = 0f;
		float num2 = 0f;
		if (!multiLine)
		{
			num = 0.06f;
			num2 = 0.11f;
		}
		else
		{
			num = 0.1f;
			num2 = 0.18f;
		}
		if (!AppGame.Instance.use2dHPBar)
		{
			SuperTextMesh component = jingjieText.GetComponent<SuperTextMesh>();
			component.baseOffset = new Vector3(0f, num, 0f);
			jingjieBg.material.SetFloat("_PosOffsetY", num2);
			if (!string.IsNullOrEmpty(component.text))
			{
				component.Rebuild();
			}
		}
	}

	public void SetText(GameObject gameObject, string str = "")
	{
		if (gameObject == null)
		{
			return;
		}
		try
		{
			if (AppGame.Instance.use2dHPBar)
			{
				TextMeshProUGUI component = gameObject.GetComponent<TextMeshProUGUI>();
				if (component != null)
				{
					component.text = str;
				}
			}
			else
			{
				SuperTextMesh component2 = gameObject.GetComponent<SuperTextMesh>();
				if (component2 != null)
				{
					component2.text = str;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("SetText error:" + ex.Message);
		}
	}

	public void SetTextColor(GameObject gameObject, Color color)
	{
		if (AppGame.Instance.use2dHPBar)
		{
			gameObject.GetComponent<TextMeshProUGUI>().color = color;
		}
		else
		{
			gameObject.GetComponent<SuperTextMesh>().color = color;
		}
	}

	private void SetNameColor(bool show)
	{
		if (!show)
		{
			if (titleAndNameActive)
			{
				titleAndNameActive = false;
				TitleAndName.SetActivate(active: false);
				title.SetActivate(active: false);
			}
			return;
		}
		if (m_UnitController != null && m_UnitController.m_Entity != null && (PlayerController.Instance.CanAttack(m_UnitController) || TeamManager.Instance.IsInTeam(m_UnitController.guid) || Tools.HasAttribute(m_UnitController.m_Entity.NpcGender(), 2)))
		{
			hp.SetActivate(active: true);
			m_hideHpBar = false;
		}
		SetHpTex();
		SetJingjiePos();
		if (Tools.HasAttribute(m_UnitController.m_Entity.NpcGender(), 2))
		{
			SetEnemyBattleLevel();
		}
	}

	public void SetEnemyBattleLevel()
	{
		NpcController npcController = m_UnitController as NpcController;
		if (!(npcController == null) && !(PlayerController.Instance == null))
		{
			float playerZhanLi = WorldManager.Instance.m_PlayerEntity.GetPlayerZhanLi();
			float zhanLi = npcController.m_NpcEntity.GetZhanLi();
			if (playerZhanLi / zhanLi <= 0.9f && playerZhanLi / zhanLi > 0.6f)
			{
				nanBattleLevel.SetActive(value: true);
				weiBattleLevel.SetActive(value: false);
			}
			else if (playerZhanLi / zhanLi <= 0.6f)
			{
				weiBattleLevel.SetActive(value: true);
				nanBattleLevel.SetActive(value: false);
			}
			else
			{
				weiBattleLevel.SetActive(value: false);
				nanBattleLevel.SetActive(value: false);
			}
		}
	}

	private void SetJingjiePos()
	{
		if (!AppGame.Instance.use2dHPBar)
		{
			if (jingjieSuperText == null)
			{
				jingjieSuperText = jingjieText.GetComponent<SuperTextMesh>();
			}
			int num = ((!multiLine) ? 1 : 2);
			num += ((!string.IsNullOrEmpty(jingjieSuperText.text)) ? 1 : 0);
			mr_ShopIcon.material.SetFloat("_PosOffsetY", 0.115f + 0.065f * (float)num);
		}
	}

	private void ShowJingjieBg(bool isShow = false)
	{
		jingjieBg.SetActivate(isShow);
	}

	public void DebugShowNameMeshPoints()
	{
		if (!AppGame.Instance.use2dHPBar)
		{
			SuperTextMesh component = titleAndName.GetComponent<SuperTextMesh>();
			Vector3 vector = titleAndName.transform.position + (component.topLeftBounds + component.bottomLeftBounds) / 2f;
			Debug.DrawLine(vector, vector + titleAndName.transform.forward);
		}
	}

	public void RefreshHp(bool mbShow = true, float hpPct = 1f, bool mbEnterFight = false)
	{
		if (m_UnitController == null || WorldManager.Instance.IsPlayer(m_UnitController.guid))
		{
			return;
		}
		if (mbShow && (mbEnterFight || !m_hideHpBar))
		{
			if (!WorldManager.Instance.IsPlayer(m_UnitController.guid) && PlayerController.Instance.CanAttack(m_UnitController))
			{
				hp.gameObject.SetActive(value: true);
				RefreshQuestIcon(show: true, refreshInfo: false);
			}
		}
		else
		{
			hp.gameObject.SetActive(value: false);
		}
		if (AppGame.Instance.use2dHPBar)
		{
			hpslider.value = hpPct;
		}
		else
		{
			hpfill.GetComponent<MeshRenderer>().material.SetFloat("_ShowPct", hpPct);
		}
	}

	public void SetHideHpBar(bool hideHpbar)
	{
		bool flag = hideHpbar;
		if (!flag && (m_hideHpBarByScript || (m_UnitController != null && m_UnitController.m_Entity != null && m_UnitController.m_Entity.m_hideHpBarByScript)))
		{
			flag = true;
		}
		if (TeamManager.Instance.IsInPlayerTeam(m_UnitController.guid) && !m_UnitController.IsDead())
		{
			flag = false;
		}
		m_hideHpBar = flag;
		if (hp.activeInHierarchy != !m_hideHpBar)
		{
			hp.SetActive(!m_hideHpBar);
			if (!m_hideHpBar)
			{
				RefreshQuestIcon(show: true, refreshInfo: false);
			}
		}
	}

	public void SetHideHpBarByScript(bool hideHpbar)
	{
		m_hideHpBarByScript = hideHpbar;
		hp.gameObject.SetActive(!hideHpbar);
		if (!m_hideHpBar)
		{
			RefreshQuestIcon(show: true, refreshInfo: false);
		}
		if (m_UnitController != null && m_UnitController.m_Entity != null)
		{
			m_UnitController.m_Entity.m_hideHpBarByScript = true;
		}
	}

	private void SetHpTex()
	{
		if (textures.Count == 0)
		{
			textures.Add(ResourceManager.Instance.GetTexture("Texture/blood/monster3"));
			textures.Add(ResourceManager.Instance.GetTexture("Texture/blood/monster"));
			textures.Add(ResourceManager.Instance.GetTexture("Texture/blood/monster2"));
		}
		Texture value = textures[1];
		Color color = NormalColor;
		if (m_UnitController != null && PlayerController.Instance != null && PlayerController.Instance != m_UnitController)
		{
			if (m_UnitController.IsFriend(PlayerController.Instance))
			{
				color = FriendColor;
				value = textures[0];
				SetTextColor(TitleAndName, FriendColor);
				TitleAndName.SetActivate(active: true);
				title.SetActivate(active: true);
				titleAndNameActive = true;
			}
			else if (m_UnitController.IsHostile(PlayerController.Instance))
			{
				color = HostileColor;
				value = textures[1];
				SetTextColor(TitleAndName, HostileColor);
				TitleAndName.SetActivate(active: true);
				title.SetActivate(active: true);
				titleAndNameActive = true;
			}
			else
			{
				color = NormalColor;
				value = textures[2];
				SetTextColor(TitleAndName, NormalColor);
				TitleAndName.SetActivate(active: true);
				title.SetActivate(active: true);
				titleAndNameActive = true;
			}
		}
		if (AppGame.Instance.use2dHPBar)
		{
			hpslider.fillRect.GetComponent<Image>().color = color;
		}
		else
		{
			hpfill.GetComponent<MeshRenderer>().material.SetTexture("_MainTex", value);
		}
	}

	public void RefreshQiDun(bool mbShow = true, float hpPct = 0f)
	{
		if (m_UnitController == null)
		{
			return;
		}
		if (mbShow && !m_hideQiDunBar)
		{
			qidun.SetActivate(active: true);
			if (AppGame.Instance.use2dHPBar)
			{
				qidunfill.GetComponent<Image>().fillAmount = hpPct;
			}
			else
			{
				qidunfill.GetComponent<MeshRenderer>().material.SetFloat("_ShowPct", hpPct);
			}
		}
		else
		{
			qidun.SetActivate(active: false);
		}
	}

	public void SetHideQiDunBar(bool hideQiDunbar)
	{
		m_hideQiDunBar = hideQiDunbar;
		qidun.gameObject.SetActive(!hideQiDunbar);
		if (m_hideQiDunBarByScript)
		{
			qidun.gameObject.SetActive(!m_hideQiDunBarByScript);
		}
	}

	public void SetHideQiDunBarByScript(bool hideQiDunbar)
	{
		m_hideQiDunBarByScript = hideQiDunbar;
		qidun.gameObject.SetActive(!hideQiDunbar);
	}

	public void ShowOrHideOutOfCombatIcon(bool isShow, float showTime = 8f)
	{
		if (!isShow)
		{
			if (m_IsShowOutOfCombat)
			{
				go_OutOfCombat.SetActive(value: false);
				if (AppGame.Instance.use2dHPBar)
				{
					mr_CountdownCircle.GetComponent<Image>().fillAmount = 1f;
				}
				else
				{
					mr_CountdownCircle.material.SetFloat("_ShowPct", 1f);
				}
				m_IsShowOutOfCombat = false;
			}
		}
		else
		{
			if (m_IsShowOutOfCombat)
			{
				return;
			}
			if (!AppGame.Instance.use2dHPBar)
			{
				if (m_QuestIcon != null && m_QuestIcon.gameObject.activeInHierarchy)
				{
					mr_OutOfCombatIcon.material.SetFloat("_PosOffsetX", m_QuestIcon.material.GetFloat("_PosOffsetX") + 0.045f);
					mr_CountdownCircle.material.SetFloat("_PosOffsetX", m_QuestIcon.material.GetFloat("_PosOffsetX") + 0.045f);
				}
				else
				{
					mr_OutOfCombatIcon.material.SetFloat("_PosOffsetX", 0.135f);
					mr_CountdownCircle.material.SetFloat("_PosOffsetX", 0.135f);
				}
			}
			m_ShowOutOfCombatTimer = 0f;
			m_OutOfCombatShowTime = showTime;
			go_OutOfCombat.SetActive(value: true);
			m_IsShowOutOfCombat = true;
		}
	}

	public void UpdateOutOfCombatIcon()
	{
		if (!m_IsShowOutOfCombat)
		{
			return;
		}
		m_ShowOutOfCombatTimer += Time.smoothDeltaTime;
		if (mr_CountdownCircle == null)
		{
			return;
		}
		if (AppGame.Instance.use2dHPBar)
		{
			mr_CountdownCircle.GetComponent<Image>().fillAmount = 1f - m_ShowOutOfCombatTimer / m_OutOfCombatShowTime;
		}
		else
		{
			if (m_QuestIcon != null && m_QuestIcon.gameObject.activeInHierarchy)
			{
				mr_OutOfCombatIcon.material.SetFloat("_PosOffsetX", m_QuestIcon.material.GetFloat("_PosOffsetX") + 0.045f);
				mr_CountdownCircle.material.SetFloat("_PosOffsetX", m_QuestIcon.material.GetFloat("_PosOffsetX") + 0.045f);
			}
			else
			{
				mr_OutOfCombatIcon.material.SetFloat("_PosOffsetX", 0.135f);
				mr_CountdownCircle.material.SetFloat("_PosOffsetX", 0.135f);
			}
			mr_CountdownCircle.material.SetFloat("_ShowPct", 1f - m_ShowOutOfCombatTimer / m_OutOfCombatShowTime);
		}
		if (m_ShowOutOfCombatTimer > m_OutOfCombatShowTime)
		{
			ShowOrHideOutOfCombatIcon(isShow: false);
		}
	}

	public void ShowOrHideQianXingIcon(bool isShow)
	{
		mr_QianXingIcon.gameObject.SetActive(isShow);
	}

	public void PushSelf()
	{
		if (AppGame.Instance.use2dHPBar)
		{
			UnitIcon2DView unitIcon2DView = FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView;
			if (unitIcon2DView != null && parent != null)
			{
				unitIcon2DView.Push(this);
				parent.transform.localRotation = Quaternion.identity;
				parent.transform.localScale = Vector3.one;
			}
		}
	}

	public Vector3 GetPos()
	{
		return Target.position + offSet;
	}

	public void SetMeshActive(bool show)
	{
		if (!AppGame.Instance.use2dHPBar)
		{
			return;
		}
		if (meshRenderers.Count == 0)
		{
			meshRenderers = parent.GetComponentsInChildren<MeshRenderer>().ToList();
		}
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			if (meshRenderer != null)
			{
				meshRenderer.enabled = show;
			}
		}
		if (texts.Count == 0)
		{
			texts = parent.GetComponentsInChildren<TextMeshProUGUI>().ToList();
		}
		foreach (TextMeshProUGUI text in texts)
		{
			if (text != null)
			{
				text.enabled = show;
			}
		}
		if (images.Count == 0)
		{
			images = parent.GetComponentsInChildren<Image>().ToList();
		}
		foreach (Image image in images)
		{
			if (image != null)
			{
				image.enabled = show;
			}
		}
	}
}
