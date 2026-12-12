using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using Excalibur;
using GameScript.Scripts.FLY;
using KWS;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class PlayerController : UnitController
{
	public enum PlayerActionFlag
	{
		NPC_CHAT = 1,
		NPC_Script
	}

	public struct BuKuaiInfo
	{
		public int templateId;

		public int count;

		public int level;
	}

	public static PlayerController Instance;

	public PlayerLightComponent m_PlayerLightComponent;

	public PlayerHintComponent m_PlayerHintComponent;

	public PlayerStateComponent m_PlayerStateComponent;

	public HorseComponent m_HorseComponent;

	public SpellAura m_spellEffectComponent;

	public static Vector3[] arrondDir = new Vector3[8];

	public static int arrondIndex = 0;

	public Quaternion m_NextSpellRotation = Quaternion.identity;

	public Vector3 m_NextFindTargetDir = Vector3.zero;

	public bool m_bBanMoveByScript;

	public bool isEnterHSLJ;

	public float m_NpcChatDistance;

	public HashSet<long> m_FarChatNpcIds = new HashSet<long>();

	public HashSet<long> m_CantChatNpcIds = new HashSet<long>();

	public HashSet<long> m_BubbleNotCheckDis = new HashSet<long>();

	public NpcController compareTarget;

	public bool m_WaitFirstJiaoHu = true;

	public bool m_CanCombo;

	public float m_CanComboTimeer;

	public CinemachineCollisionImpulseSource m_CinemachineCollisionImpulseSource;

	public bool m_SkipGetXiuWei;

	public QiZi m_HoldQiZi;

	public CinemachineVirtualCamera talkCamera;

	public bool forceShiQuFromScript;

	public int hitCount;

	private bool m_AllowPlayerActionP = true;

	public ulong allowPlayerActionFlag;

	public List<int> m_RecodedInput = new List<int>();

	private bool CanCastSpell = true;

	private static readonly ProfilerMarker playerUpdate = new ProfilerMarker("playerUpdate");

	private static readonly ProfilerMarker PlayerStateComponent1 = new ProfilerMarker("PlayerStateComponent");

	private static readonly ProfilerMarker PlayerScript1 = new ProfilerMarker("PlayerScript");

	private static readonly ProfilerMarker UpdateOutOfCombat1 = new ProfilerMarker("UpdateOutOfCombat");

	private static readonly ProfilerMarker UpdateRecover1 = new ProfilerMarker("UpdateRecover");

	private static readonly ProfilerMarker UpdateGetXiuWei1 = new ProfilerMarker("UpdateGetXiuWei");

	private static readonly ProfilerMarker PlayerInteractAround1 = new ProfilerMarker("PlayerInteractAround");

	private static readonly ProfilerMarker UpdateFlySwordArchor1 = new ProfilerMarker("UpdateFlySwordArchor");

	private static readonly ProfilerMarker RevengeByNpc1 = new ProfilerMarker("RevengeByNpc");

	private static readonly ProfilerMarker CompareCheck1 = new ProfilerMarker("CompareCheck");

	private static readonly ProfilerMarker AroundNpcUnitHeadState1 = new ProfilerMarker("AroundNpcUnitHeadState");

	private static readonly ProfilerMarker PlayerAutoChatArount1 = new ProfilerMarker("PlayerAutoChatArount");

	private static readonly ProfilerMarker HorseComponent = new ProfilerMarker("HorseComponent");

	private float lastCheckReachedTeleport;

	private float m_SetAttackTargetTime;

	private UnitController m_AttackTargetController;

	private UnitController m_AttackTargetHideController;

	private double lastUpdateRecoverTime;

	private double lastUpdateRecoverQingGongTime;

	private float m_fRecoverHPCD = 5f;

	private float m_fRecoverMPCD = 5f;

	private float m_fRecoverQinggongCD = 5f;

	private float m_jingliRecoverCD = 60f;

	private int m_nAttackCount;

	private List<UIItemData> aroundNpc = new List<UIItemData>();

	private MPEventArgs interactArgs = new MPEventArgs(MPETypes.InteractTip);

	private int lastSendInteractArgs;

	public bool canInteract = true;

	private float m_PerfSightUpdatePositionTimer;

	private Coroutine m_transportCoroutine;

	private static readonly ProfilerMarker sSetInSightCombat = new ProfilerMarker("PlayerController.SetInSightCombat");

	public static float OUTOFCOMBAT_TIME = 8f;

	public float m_bOutOfCombatCheckTime = OUTOFCOMBAT_TIME;

	private static readonly ProfilerMarker sUpdateOutOfCombatCheck = new ProfilerMarker("UpdateOutOfCombat.Check");

	private AssetObjectRefHolder weaponSfx;

	private bool isHideWeaponSfx;

	public List<Transform> faceNodes = new List<Transform>();

	public List<FACENODETYPE> faceNodesType = new List<FACENODETYPE>();

	public List<float> faceParams = new List<float>();

	public List<Vector3> initPostions = new List<Vector3>();

	public List<Vector3> initScales = new List<Vector3>();

	public List<Vector3> initRatations = new List<Vector3>();

	private Transform head_root;

	public Material faceMat;

	public Material eyeMat;

	public Material bodyMat;

	private GameObject m_ChoosedRingObj;

	private LocatableController oldLocatableController;

	private long m_ChoosedTargetId = -1L;

	private List<UnitController> m_DunZhenTargets = new List<UnitController>();

	private Coroutine m_DamageDunZhenIE;

	public CollisionFlags m_LastCollisionFlags;

	public NpcEntity revengerEntity;

	private float _RevengeByNpcTimer;

	private int m_AroundNpcUnitHeadStateFrameCount;

	private float m_PlayerAutoChatArountCheckTime;

	public bool IsInShiChuan;

	public ShangChengPrototype m_ShiChuan_Weapon;

	public ShangChengPrototype m_ShiChuan_Hair;

	public ShangChengPrototype m_ShiChuan_Body;

	public ShangChengPrototype m_ShiChuan_ZuoQi;

	public float cameraSpeed = 0.5f;

	private float m_LastBuKuaiZhuiShaTimeCheck;

	private float m_LastBuKuaiZhuiShaTime;

	public float m_LastDaoDeTime;

	private bool m_IsStartBuKuaiZhuiShaIE;

	private bool m_IsInCheckIsInBuKuaiZhuiSha;

	public PlayerEntity m_PlayerEntity => base.m_Entity as PlayerEntity;

	public bool DoingAction { get; set; }

	private NpcController TempInteractNpc { get; set; }

	public bool CanQianXing { get; set; }

	public bool IsQianXing
	{
		get
		{
			if (m_PlayerStateComponent != null)
			{
				return m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_QIANXING;
			}
			return false;
		}
	}

	public bool BeFound => m_PlayerStateComponent.beFound;

	public bool m_AllowPlayerAction
	{
		get
		{
			return m_AllowPlayerActionP;
		}
		set
		{
			if (m_AllowPlayerActionP != value)
			{
				m_AllowPlayerActionP = value;
			}
		}
	}

	public bool m_CanCastSpell
	{
		get
		{
			return CanCastSpell;
		}
		set
		{
			CanCastSpell = value;
		}
	}

	protected override void Awake()
	{
		Instance = this;
		if (AppGame.Instance.m_ScreenShot)
		{
			m_entity = new PlayerEntity();
			return;
		}
		base.Awake();
		m_AutomatFightScript = new AutomatScript(WorldManager.Instance.m_PlayerEntity);
		m_AutomatFightScript.LoadAutomat(10000L);
		InitArrondDir();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		if (talkCamera == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(new GameObject(), base.transform);
			gameObject.name = "TalkCamera";
			talkCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
			talkCamera.SetActivate(active: false);
		}
		hitCount = 0;
		layerBaseLayer = LayerManager.layerPlayer;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Instance = null;
		m_entity = null;
	}

	private bool OnEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.KILLED_NPC:
		{
			if (args.Params.Count <= 0 || !(args.Params[0] is NpcController))
			{
				break;
			}
			NpcController npcController = args.Params[0] as NpcController;
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			if (playerEntity != null && npcController.m_NpcEntity.spawnPointChild != null)
			{
				long id = npcController.m_NpcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.id;
				if (!playerEntity.m_KilledSpwanPointNpcCount.ContainsKey(id))
				{
					playerEntity.m_KilledSpwanPointNpcCount[id] = 1;
				}
				else
				{
					playerEntity.m_KilledSpwanPointNpcCount[id]++;
				}
				if (!playerEntity.m_KilledSpwanNpcCount.ContainsKey(npcController.m_NpcEntity.spawnPointChild.protoId))
				{
					playerEntity.m_KilledSpwanNpcCount[npcController.m_NpcEntity.spawnPointChild.protoId] = 1;
				}
				else
				{
					playerEntity.m_KilledSpwanNpcCount[npcController.m_NpcEntity.spawnPointChild.protoId]++;
				}
			}
			break;
		}
		case MPETypes.UPDATE_HEADBUFF:
			m_PlayerEntity?.m_Team?.WaitForCheckAndRemoveChongWu(m_PlayerEntity.GetCanJiaoHuChongWuGuid());
			break;
		}
		return true;
	}

	protected override void Start()
	{
		CanQianXing = false;
		if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.RongMao) >= WorldManager.Instance.m_PlayerEntity.m_AttriManager.CheckRongMao())
		{
			return;
		}
		int num = WorldManager.Instance.m_PlayerEntity.m_AttriManager.CheckRongMao() - WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.RongMao);
		if (num > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.AddAttriField(AttriType.RongMao, num);
			if (Debuger.EnableLog)
			{
				Debuger.Log($"容貌属性不足，已补充容貌属性 {num} 点");
			}
		}
	}

	public static void InitArrondDir()
	{
		arrondDir[0] = new Vector3(1f, 0f, 0f);
		arrondDir[1] = new Vector3(0.5f, 0f, 0.5f);
		arrondDir[2] = new Vector3(0f, 0f, 1f);
		arrondDir[3] = new Vector3(-0.5f, 0f, 0.5f);
		arrondDir[4] = new Vector3(-1f, 0f, 0f);
		arrondDir[5] = new Vector3(-0.5f, 0f, -0.5f);
		arrondDir[6] = new Vector3(0f, 0f, -1f);
		arrondDir[7] = new Vector3(0.5f, 0f, -0.5f);
		for (int i = 0; i < 8; i++)
		{
			arrondDir[i].Normalize();
		}
	}

	public static Vector3 GetArroundPos()
	{
		Vector3 result = arrondDir[arrondIndex++];
		if (arrondIndex >= 8)
		{
			arrondIndex = 0;
		}
		return result;
	}

	public void SetScriptFlag(PlayerActionFlag flag)
	{
		Instance.allowPlayerActionFlag |= (uint)flag;
	}

	public void RemoveScriptFlag(PlayerActionFlag flag)
	{
		if ((Instance.allowPlayerActionFlag & (uint)flag) != 0L)
		{
			Instance.allowPlayerActionFlag &= (uint)(~flag);
		}
		CheckFlag();
	}

	public void CheckFlag()
	{
		if (Instance.allowPlayerActionFlag == 0L)
		{
			Instance.m_AllowPlayerAction = true;
			Instance.m_bBanMoveByScript = false;
			Instance.canInteract = true;
			MainView.instance?.m_ActionMask.SetActivate(active: false);
		}
	}

	public void RecodeInput(int id)
	{
		if (!m_AllowPlayerAction || m_bEffectMove || m_bHurtRecover || !m_CanCastSpell || Tools.HasOtherViewOpen() || !m_PlayerStateComponent.IsInCanAttackState() || m_PlayerStateComponent.m_IsDashing)
		{
			return;
		}
		if (m_CurSpellList.Count > 0)
		{
			foreach (Spell curSpell in m_CurSpellList)
			{
				if (curSpell.m_SpellPrototype.id < 100 || curSpell.m_SpellPrototype.id > 400)
				{
					return;
				}
			}
		}
		m_RecodedInput.Add(id);
		SetInSightCombat(set: true, enterCombat: false);
		m_bOutOfCombatCheckTime = OUTOFCOMBAT_TIME;
	}

	public void ClearRecodeInput()
	{
		m_RecodedInput.Clear();
	}

	public override void SetPercentSpell(float time)
	{
	}

	public override void CharacterControllerMove(Vector3 dir, float dis, float time)
	{
		ClearRecodeInput();
		StartCoroutine(WaitCharacterControllerMove(dir, dis, time));
	}

	public void WaitFreeze(float waitTime, float freezeTime)
	{
		StartCoroutine(EWaitFreeze(waitTime, freezeTime));
	}

	public IEnumerator EWaitFreeze(float waitTime, float freezeTime)
	{
		if (waitTime > 0f)
		{
			yield return new WaitForSeconds(waitTime);
		}
		float num = (Time.timeScale = 0.001f);
		yield return new WaitForSeconds(freezeTime * num);
		Time.timeScale = 1f;
	}

	public void WaitClearRecodeInput(float time)
	{
		StartCoroutine(EWaitClearRecodeInput(time));
	}

	public IEnumerator EWaitClearRecodeInput(float time)
	{
		yield return new WaitForSeconds(time);
		ClearRecodeInput();
	}

	public override void ManagedUpdate()
	{
		using (playerUpdate.Auto())
		{
			if (LoginViewNew.Instance != null || InstantiateViewNew.Instance != null || (LoginViewNew.Instance != null && LoginViewNew.m_IsInLoginView))
			{
				return;
			}
			if (MainView.instance != null && MainView.instance.palyerBuff != null && MainView.instance.palyerBuff.m_Controller == null)
			{
				MainView.instance.palyerBuff.SetBuffOwner(Instance);
			}
			using (PlayerStateComponent1.Auto())
			{
				m_PlayerStateComponent.ManagedUpdate();
			}
			base.ManagedUpdate();
			using (PlayerScript1.Auto())
			{
				m_AutomatFightScript.Update();
			}
			using (UpdateOutOfCombat1.Auto())
			{
				UpdateOutOfCombat();
			}
			using (UpdateRecover1.Auto())
			{
				UpdateRecover();
				UpdateAttackTarget();
			}
			using (UpdateGetXiuWei1.Auto())
			{
				UpdateGetXiuWei();
			}
			using (PlayerInteractAround1.Auto())
			{
				PlayerInteractAround();
				CheckNpcInteractKey();
			}
			using (UpdateFlySwordArchor1.Auto())
			{
				UpdateFlySwordArchor();
			}
			using (RevengeByNpc1.Auto())
			{
				RevengeByNpc();
			}
			using (CompareCheck1.Auto())
			{
				CompareCheck();
			}
			using (PlayerAutoChatArount1.Auto())
			{
				PlayerAutoChatArount();
			}
			if (m_WaitFirstJiaoHu)
			{
				DoWaitFirstJiaoHu();
			}
			using (HorseComponent.Auto())
			{
				try
				{
					m_HorseComponent.ManagerUpdate();
					m_PlayerEntity?.m_Team?.ManageUpdate();
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			CheckReachedTeleport();
			Singleton<NpcBubbleChatRegulator>.Instance?.UpdateWaitShowRandomEventBubbleTalks();
			if (m_CanCombo)
			{
				m_CanComboTimeer += Time.deltaTime;
				if (m_CanComboTimeer >= 3f)
				{
					m_CanCombo = false;
				}
			}
			else
			{
				m_CanComboTimeer = 0f;
			}
			UpdateBuKuaiZhuiSha();
			if (GameSaving.Instance.autoPick && WorldManager.Instance.m_LootItemDir.Count > 0)
			{
				ShiQuWuPing();
			}
		}
	}

	private void CheckReachedTeleport()
	{
		try
		{
			if (!(Time.time - lastCheckReachedTeleport >= 3f) || !(WorldManager.Instance != null))
			{
				return;
			}
			lastCheckReachedTeleport = Time.time;
			foreach (LocatableController dir in WorldManager.Instance.m_DirList)
			{
				if (!(dir == null) && !(dir.m_DistanceSqr2Player > 100f))
				{
					if (dir is NpcController { m_NpcEntity: not null } npcController && npcController.m_NpcEntity.m_NpcPrototype != null && npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
					{
						m_PlayerEntity.AddTeleportNpc(npcController.guid);
						m_PlayerEntity.AddTeleportNpc(npcController.m_NpcEntity.m_NpcPrototype.id);
					}
					continue;
				}
				break;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void SetAttackTarget(long attackTarget)
	{
		base.SetAttackTarget(attackTarget);
		m_SetAttackTargetTime = Time.realtimeSinceStartup;
		UnitController attackTargetController = GetAttackTargetController();
		if (attackTargetController != null && AppGame.Instance.m_CameraLockSystem)
		{
			CameraControllerNew.Instance.SetCameraLookTarget(attackTargetController.transform);
			WorldManager.Instance.m_PlayerVMFreeCamera.LockTarget(attackTargetController.transform);
		}
		else
		{
			CameraControllerNew.Instance.SetCameraLookTarget(null);
			WorldManager.Instance.m_PlayerVMFreeCamera.LockTarget(null);
		}
	}

	public new long GetAttackTarget()
	{
		return m_AttackTarget;
	}

	public void ResetAttackTargetFromUnitController(UnitController unitController)
	{
		if (m_AttackTarget == unitController.m_Entity.guid)
		{
			SetAttackTarget(0L);
		}
	}

	public override void StopStun()
	{
		base.StopStun();
		Instance.ClearRecodeInput();
	}

	public void AttackTarget(long attackTarget)
	{
		if (m_AttackTarget == attackTarget)
		{
			m_SetAttackTargetTime = Time.realtimeSinceStartup;
		}
	}

	private void UpdateAttackTarget()
	{
		if (m_AttackTarget != 0L)
		{
			if (m_AttackTargetController == null || m_AttackTargetController.m_Entity.guid != m_AttackTarget)
			{
				m_AttackTargetController = GetAttackTargetController();
			}
			if ((m_AttackTargetController != null && (m_AttackTargetController.transform.position - base.transform.position).sqrMagnitude > 225f) || !WorldManager.Instance.m_Dir.ContainsKey(m_AttackTarget))
			{
				SetAttackTarget(0L);
			}
		}
		else
		{
			CameraControllerNew.Instance.SetCameraLookTarget(null);
			WorldManager.Instance.m_PlayerVMFreeCamera.LockTarget(null);
		}
		if (m_AttackTargetHide != 0L)
		{
			if (m_AttackTargetHideController == null || m_AttackTargetHideController.m_Entity.guid != m_AttackTargetHide)
			{
				UnitEntity entity = WorldManager.Instance.GetEntity(m_AttackTargetHide);
				if (entity == null)
				{
					return;
				}
				m_AttackTargetHideController = entity.m_Controller as UnitController;
			}
			if (m_AttackTargetHideController != null && (m_AttackTargetHideController.transform.position - base.transform.position).sqrMagnitude > 49f)
			{
				SetAttackTargetHide(0L);
			}
		}
		if (m_BeAttackTargets.Count <= 0)
		{
			return;
		}
		List<long> list = null;
		foreach (long beAttackTarget in m_BeAttackTargets)
		{
			bool flag = false;
			UnitEntity entity2 = WorldManager.Instance.GetEntity(beAttackTarget);
			if (entity2 == null)
			{
				flag = true;
			}
			else if (entity2 != null && entity2.m_Controller == null)
			{
				flag = true;
			}
			else if (entity2 != null && entity2.m_Controller != null && !CanAttack(entity2.m_Controller as UnitController))
			{
				flag = true;
			}
			if (flag)
			{
				if (list == null)
				{
					list = new List<long>();
				}
				list.Add(beAttackTarget);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (long item in list)
		{
			m_BeAttackTargets.Remove(item);
		}
		list.Clear();
		list = null;
	}

	private void UpdateRecover()
	{
		if (PlayerQuest.FreezeTime)
		{
			return;
		}
		float num = 0f;
		if (PlayerQuest.mainQuestTimeSecond - lastUpdateRecoverTime > 10.0 && lastUpdateRecoverTime != 0.0)
		{
			num = (float)(PlayerQuest.mainQuestTimeSecond - lastUpdateRecoverQingGongTime);
		}
		m_fRecoverQinggongCD -= Time.deltaTime + num;
		while (m_fRecoverQinggongCD < 0f)
		{
			m_fRecoverQinggongCD += 5f - 4f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.WORD_QINGONG_FREQUENCY) / 100f;
			float num2 = 25f + 5f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.FieldQingGong) / 100f * 4f;
			num2 += (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.QingGongHuiFu);
			int value = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong) + (int)(num2 * 2.5f);
			int attriResult = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, value, 0, attriResult);
		}
		lastUpdateRecoverQingGongTime = PlayerQuest.mainQuestTimeSecond;
		if (m_IsInCombat)
		{
			return;
		}
		float num3 = 0f;
		if (PlayerQuest.mainQuestTimeSecond - lastUpdateRecoverTime > 10.0 && lastUpdateRecoverTime != 0.0)
		{
			num3 = (float)(PlayerQuest.mainQuestTimeSecond - lastUpdateRecoverTime);
		}
		m_fRecoverHPCD -= Time.deltaTime + num3;
		while (m_fRecoverHPCD < 0f)
		{
			m_fRecoverHPCD += 5f - 4f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.WORD_HP_FREQUENCY) / 100f;
			float num4 = 10f + 10f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.FieldHp) / 100f * 4f;
			float num5 = 0f;
			if (!IsInSightCombat())
			{
				num5 += base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.OutBattle_smhf, num4);
			}
			num5 += base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Smhf_Speed_Up, num4);
			num5 += (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.XueLiangHuiFu) * 0.01f;
			int num6 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp) + (int)num4 + Mathf.RoundToInt(num5);
			int attriResult2 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			if (num6 >= attriResult2)
			{
				num6 = attriResult2;
			}
			base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldHp, num6, 0, attriResult2);
			DebugManager.ExDebugLog("FieldHp:" + num6);
		}
		m_fRecoverMPCD -= Time.deltaTime + num3;
		while (m_fRecoverMPCD < 0f)
		{
			m_fRecoverMPCD += 5f - 4f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.WORD_MP_FREQUENCY) / 100f;
			float num7 = 5f + 5f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.FieldMp) / 100f * 4f;
			float num8 = 0f;
			if (!IsInSightCombat())
			{
				num8 += base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.OutBattle_zqhf, num7);
			}
			num8 += base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Zqhf_Speed_Up, num7);
			num8 += (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.ZhenQiHuiFu) * 0.01f;
			int num9 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp) + (int)num7 + Mathf.RoundToInt(num8);
			int attriResult3 = base.m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
			if (num9 >= attriResult3)
			{
				num9 = attriResult3;
			}
			base.m_Entity.m_AttriManager.SetAttriField(AttriType.FieldMp, num9, 0, attriResult3);
			DebugManager.ExDebugLog("FieldMp:" + num9);
		}
		m_jingliRecoverCD -= Time.deltaTime + num3;
		while (m_jingliRecoverCD < 0f)
		{
			m_jingliRecoverCD += 60f - base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingliHuifuSpeed, 60f) - 50f * (float)base.m_Entity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.WORD_JINGLI_FREQUENCY) / 100f;
			m_jingliRecoverCD -= base.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.Jinglihuifu_Jinxi, m_jingliRecoverCD);
			OnVigorChanged(1 + base.m_Entity.m_AttriManager.GetAttriResult(AttriType.JingLiHuiFu), isNpc: true);
			DebugManager.ExDebugLogWarning("精力恢复1点");
		}
		lastUpdateRecoverTime = PlayerQuest.mainQuestTimeSecond;
	}

	private void UpdateGetXiuWei()
	{
		if (!(base.m_Entity is PlayerEntity playerEntity))
		{
			return;
		}
		if (m_SkipGetXiuWei)
		{
			playerEntity.m_LastGetXiuWeiTime = PlayerQuest.mainQuestTimeSecond;
			return;
		}
		bool flag = playerEntity.m_LastGetXiuWeiTime == 0.0 || PlayerQuest.mainQuestTimeSecond - playerEntity.m_LastGetXiuWeiTime >= (double)playerEntity.m_GetXiuWeiInterval;
		if (!flag)
		{
			return;
		}
		int num = 0;
		while (flag)
		{
			playerEntity.m_LastGetXiuWeiTime += playerEntity.m_GetXiuWeiInterval;
			flag = PlayerQuest.mainQuestTimeSecond - playerEntity.m_LastGetXiuWeiTime >= (double)playerEntity.m_GetXiuWeiInterval;
			if (playerEntity.m_LastGetXiuWeiTime > (double)PlayerQuest.m_PlayerDeadTime && PlayerQuest.m_PlayerDeadTime != -1)
			{
				playerEntity.m_Quest.SetDeadTimeBuff(isAdd: true);
			}
			float xiuWei = GetXiuWei();
			num += (int)xiuWei;
		}
		if (!IsGetXiuWeiShangXian())
		{
			int b = (int)((float)num * CheckGetXiuWeiMut());
			b = Mathf.Max(0, b);
			if (Instance.HasSpellAuraById(9990))
			{
				b = 1;
			}
			b = playerEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, b, mbShowMsg: false, 0, -1, checkTeJi: true, calGainConsume: true, mbIgnorePingJing: false, mbSetDirty: true, fromDaZuo: true);
			playerEntity.m_TotalGetXiuWei += b;
			string msg = $"{LocalStringArray.m_AttrName[69]} x {b}";
			HintUILayer.Instance.PopGetItemMsg(msg, LocalString.yunzhuan);
		}
	}

	public float GetXiuWei()
	{
		PlayerEntity playerEntity = m_PlayerEntity;
		List<long> equipSpell = playerEntity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, playerEntity.m_SpellManager.curTaoluType);
		int num = 1;
		if (equipSpell.Count > 0)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(equipSpell.First());
			if (spellProtype != null)
			{
				_ = spellProtype.m_Quality;
				if (MiJi_graph.allNodeInfoDic.ContainsKey(spellProtype.id))
				{
					num = 0;
					foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[spellProtype.id])
					{
						long nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item.nodeGroupId);
						bool flag = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(nodeId);
						item.nodeId = nodeId;
						item.isActive = flag;
						if (flag)
						{
							num++;
						}
					}
				}
			}
		}
		int costTotalZhenLiValue = WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.GetCostTotalZhenLiValue();
		return 80f * Mathf.Pow(1.25f, (float)costTotalZhenLiValue / 110f / 5f) / 5f * 2f;
	}

	public bool IsGetXiuWeiShangXian()
	{
		PlayerEntity playerEntity = base.m_Entity as PlayerEntity;
		return playerEntity.m_TotalGetXiuWei >= playerEntity.m_XiuXingAddXiuWei;
	}

	private float CheckGetXiuWeiMut()
	{
		return 1f;
	}

	public void OnAttackSuc()
	{
		m_nAttackCount++;
		_ = m_nAttackCount;
		_ = 5;
	}

	private void PlayerInteractAround()
	{
		if (MainView.instance == null)
		{
			return;
		}
		if (interactArgs.Params.Count > 0)
		{
			interactArgs.Params.Clear();
		}
		if (aroundNpc.Count > 0)
		{
			aroundNpc.Clear();
		}
		RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
		if ((WorldManager.Instance.m_CurMapinfo != null && WorldManager.Instance.m_CurMapinfo.type == 3) || Tools.HasOtherViewOpen() || !MainView.instance.CheckWorldPointInScreen(base.Position + m_PosOffsetTop) || !canInteract || (roleInteract != null && (roleInteract.IsInteracting || roleInteract.otherInteract.IsInteracting())) || (m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_IDLE && m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_RUN && m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_MA_IDLE))
		{
			if (Instance.IsQiMa())
			{
				aroundNpc.Add(new InteractTipData
				{
					horseController = m_HorseComponent.m_HorseController
				});
			}
			interactArgs.Params.Add(aroundNpc);
			MainView.instance.onInteractHandle(interactArgs);
			return;
		}
		if (m_IsInCombat || compareTarget != null || m_AttackTarget != 0L)
		{
			if (m_AttackTargetController != null && m_AttackTargetController.IsDead() && CameraControllerNew.Instance.target == m_AttackTargetController.transform)
			{
				if (m_AttackTargetController.m_Entity.guid != m_AttackTarget)
				{
					m_AttackTargetController = GetAttackTargetController();
				}
				else
				{
					CameraControllerNew.Instance.SetCameraLookTarget(null);
					WorldManager.Instance.m_PlayerVMFreeCamera.LockTarget(null);
				}
			}
			if (m_HorseComponent != null && m_HorseComponent.m_HorseController != null && m_HorseComponent.m_HorseController.m_DistanceSqr2Player <= 2.25f && (Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE || Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE) && m_HorseComponent.m_HorseController.m_AnimationComponent.m_curState == STATE_ID.ACTION_STATE_IDLE)
			{
				aroundNpc.Clear();
				aroundNpc.Add(new InteractTipData
				{
					horseController = m_HorseComponent.m_HorseController
				});
			}
			if (WorldManager.Instance.m_LootItemDir.Count > 0)
			{
				if (WorldManager.Instance.m_LootItemDir[0].m_DistanceSqr2Player < 1f)
				{
					aroundNpc.Add(new InteractTipData
					{
						guid = 0L,
						isLoot = true
					});
				}
				interactArgs.Params.Add(aroundNpc);
				MainView.instance.onInteractHandle(interactArgs);
			}
			else
			{
				interactArgs.Params.Add(aroundNpc);
				MainView.instance.onInteractHandle(interactArgs);
			}
			return;
		}
		if (forceShiQuFromScript)
		{
			bool flag = false;
			if (WorldManager.Instance.m_LootItemDir.Count > 0)
			{
				flag = false;
				if (WorldManager.Instance.m_LootItemDir[0].m_DistanceSqr2Player < 900f)
				{
					aroundNpc.Add(new InteractTipData
					{
						guid = 0L,
						isLoot = true
					});
					flag = true;
				}
				interactArgs.Params.Add(aroundNpc);
				MainView.instance.onInteractHandle(interactArgs);
				return;
			}
			if (!flag)
			{
				forceShiQuFromScript = false;
			}
		}
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir == null || !(dir is NpcController npcController))
			{
				continue;
			}
			if (npcController.m_DistanceSqr2Player > 100f)
			{
				break;
			}
			if (!npcController.m_MeshComponent.IsLoadComplete() || npcController.m_Entity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED || npcController.m_Entity.m_NpcPrototype == null)
			{
				continue;
			}
			NpcPrototype.NPC_SUB_TYPE npcSubType = npcController.m_Entity.m_NpcPrototype.NpcSubType;
			if ((npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH) || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FuBen)
			{
				continue;
			}
			float num = 0f;
			if (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
			{
				num += 1f;
			}
			if (npcController.m_Entity.m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Jail)
			{
				if (!Singleton<JailManager>.Instance.CanJailInteract(npcController.m_Entity.guid))
				{
					continue;
				}
				if (AppGame.Instance.m_JailTest)
				{
					num += AppGame.Instance.m_JailFDis;
				}
				else if (JailInfo.GetInfoById(npcController.m_Entity.guid) != null)
				{
					num += JailInfo.GetInfoById(npcController.m_Entity.guid).range;
				}
			}
			InteractTipData interactTipData = null;
			if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT && npcController.m_DistanceSqr2Player <= (float)(npcController.m_NpcEntity.m_NpcPrototype.miscValue * npcController.m_NpcEntity.m_NpcPrototype.miscValue) && !WorldManager.IsOnWater(base.transform.position))
			{
				interactTipData = new InteractTipData
				{
					guid = dir.guid
				};
			}
			if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX && (npcController.m_Entity as TreasureEntity).m_nOpenedTimes > 0)
			{
				continue;
			}
			if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Build)
			{
				BuildPrototype buildPrototype = (npcController.m_Entity as BuildEntity).GetBuildPrototype();
				if (buildPrototype == null || buildPrototype.type == -1)
				{
					continue;
				}
				num += (float)buildPrototype.interactRange;
			}
			float num2 = 1.5f;
			if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH)
			{
				int chatScript = npcController.m_Entity.m_NpcPrototype.chatScript;
				if (!(npcController.m_DistanceSqr2Player <= (num2 + num) * (num2 + num) * npcController.m_Entity.m_NpcPrototype.scale * npcController.m_Entity.m_NpcPrototype.scale) || !(Mathf.Abs(Vector3.Angle(base.transform.forward, npcController.m_DirToPlayer)) < 140f) || (npcController.m_Entity.m_NpcPrototype.miscValue == 0 && chatScript == 0))
				{
					continue;
				}
				interactTipData = new InteractTipData
				{
					guid = dir.guid
				};
			}
			else if (TeamManager.Instance.IsPlayerTeamID(npcController.m_Entity.m_TeamId))
			{
				num2 = 1f;
			}
			bool flag2 = !npcController.m_Entity.IsJiaohuNormalNpc() || npcController.m_DistanceSqr2Player >= 0.03f;
			if (interactTipData == null && npcController.m_DistanceSqr2Player <= (num2 + num) * (num2 + num) && Mathf.Abs(Vector3.Angle(base.transform.forward, npcController.m_DirToPlayer)) < 140f && flag2)
			{
				interactTipData = new InteractTipData
				{
					guid = dir.guid
				};
			}
			if (m_FarChatNpcIds.Count > 0)
			{
				long? num3 = npcController.m_NpcEntity?.m_NpcPrototype?.id;
				if (num3.HasValue && m_NpcChatDistance > 0f && m_FarChatNpcIds.Contains(num3.Value) && interactTipData == null && (npcController.Position - base.transform.position).sqrMagnitude <= m_NpcChatDistance * m_NpcChatDistance)
				{
					interactTipData = new InteractTipData
					{
						guid = dir.guid
					};
				}
			}
			if (m_CantChatNpcIds.Count > 0 && interactTipData != null)
			{
				long? num4 = npcController.m_NpcEntity?.m_NpcPrototype?.id;
				if (num4.HasValue && m_CantChatNpcIds.Contains(num4.Value))
				{
					interactTipData = null;
				}
			}
			if (interactTipData != null && (npcController == null || DoingAction || !npcController.m_Entity.m_CanInteract || npcController.m_Entity.IsDead() || WorldManager.Instance.m_WillRemoveId.Contains(dir.guid) || (npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION && npcController.m_AutomatChatScript.m_Loaded) || !npcController.m_NpcEntity.IsJiaoHuNpc() || CanAttack(npcController) || !CanMove() || Singleton<JailManager>.Instance.IsJailNpc(dir.guid)))
			{
				interactTipData = null;
			}
			if (interactTipData != null)
			{
				aroundNpc.Add(interactTipData);
			}
		}
		if (m_HorseComponent != null && m_HorseComponent.m_HorseController != null && m_HorseComponent.m_HorseController.m_DistanceSqr2Player <= 2.25f && (Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE || Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE) && m_HorseComponent.m_HorseController.m_AnimationComponent.m_curState == STATE_ID.ACTION_STATE_IDLE)
		{
			aroundNpc.Clear();
			aroundNpc.Add(new InteractTipData
			{
				horseController = m_HorseComponent.m_HorseController
			});
		}
		bool flag3 = false;
		if (m_HoldQiZi != null)
		{
			aroundNpc.Clear();
			aroundNpc.Add(new InteractTipData
			{
				isHoldQiZi = true
			});
			flag3 = true;
		}
		if (WorldManager.Instance.m_LootItemDir.Count > 0 && WorldManager.Instance.m_LootItemDir[0].m_DistanceSqr2Player < 1f)
		{
			aroundNpc.Add(new InteractTipData
			{
				guid = 0L,
				isLoot = true
			});
		}
		if (MainViewSettings.Instance != null && MainViewSettings.Instance.ActiveSelf)
		{
			MainView.instance.cg_GridInteract.alpha = 0f;
			aroundNpc.Clear();
			lastSendInteractArgs = aroundNpc.Count;
		}
		else if (lastSendInteractArgs != aroundNpc.Count || (aroundNpc.Count != 0 && MainView.instance.cg_GridInteract.alpha <= 0f) || flag3)
		{
			interactArgs.Params.Add(aroundNpc);
			lastSendInteractArgs = aroundNpc.Count;
			MainView.instance.onInteractHandle(interactArgs);
		}
	}

	private void CheckNpcInteractKey()
	{
		if (!Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.NpcInteract) && (!WorldManager.Instance.IsEnabledMainShouBing() || WorldManager.Instance.m_PlayerInputAction.Main.JiNeng3.WasPerformedThisFrame() || !WorldManager.Instance.m_PlayerInputAction.Main.Intereact.WasPerformedThisFrame()))
		{
			return;
		}
		if (aroundNpc.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("CheckNpcInteractKey 1");
			}
			return;
		}
		if (MySceneManager.Instance != null && MySceneManager.Instance.IsLoading())
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("CheckNpcInteractKey 2:" + MySceneManager.Instance.m_SceneLoadingCountAll + ":" + MySceneManager.Instance.m_SceneLoadingCount);
			}
			return;
		}
		int num = 0;
		if (MainView.instance != null)
		{
			num = MainView.instance.currentInteractSelectIndex;
		}
		if (aroundNpc.Count <= num)
		{
			num = 0;
		}
		WayPointEventManager.Instance.Remove((aroundNpc[num] as InteractTipData).guid);
		NpcController npc = WorldManager.Instance.GetNpc((aroundNpc[num] as InteractTipData).guid);
		if (npc != null && npc.m_NpcXiuXianAnimComponent != null)
		{
			npc.m_NpcXiuXianAnimComponent.ExitXiuXian();
		}
		MPEventArgs e = new MPEventArgs(MPETypes.InteractWithTarget);
		e.Params.Add(aroundNpc[num]);
		onPlayerInteract(e);
	}

	public bool onPlayerInteract(MPEventArgs args)
	{
		if (args.Type != MPETypes.InteractWithTarget)
		{
			return false;
		}
		InteractTipData obj = args.Params[0] as InteractTipData;
		long num = obj.guid;
		bool isLoot = obj.isLoot;
		bool isHoldQiZi = obj.isHoldQiZi;
		HorseController horseController = obj.horseController;
		if (!isLoot && WorldManager.Instance.m_Dir.ContainsKey(num))
		{
			TempInteractNpc = WorldManager.Instance.GetNpc(num);
			NpcPrototype.NPC_SUB_TYPE npcSubType = TempInteractNpc.m_Entity.m_NpcPrototype.NpcSubType;
			switch (npcSubType)
			{
			case NpcPrototype.NPC_SUB_TYPE.NST_NPC:
			case NpcPrototype.NPC_SUB_TYPE.NST_XIULIANDIAN:
			case NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH:
			case NpcPrototype.NPC_SUB_TYPE.NST_ChuShi_Group:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_MENPAI:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_WANJIA:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT:
			case NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW:
			case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI:
			case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG:
			case NpcPrototype.NPC_SUB_TYPE.NST_SPECIALSHOP:
			case NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT:
				if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH && TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue > 0)
				{
					int miscValue = TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue;
					(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(miscValue, TempInteractNpc.guid, showInteract: false, useNpcName: true);
					break;
				}
				if (TempInteractNpc.m_NpcEntity.m_EntrustManager != null && TempInteractNpc.m_NpcEntity.m_EntrustManager.m_CurrentEntrustEventId > 0 && TempInteractNpc.m_NpcEntity.m_EntrustManager.CanFinishEntrust(TempInteractNpc.m_NpcEntity.m_EntrustManager.m_CurrentEntrustEventId))
				{
					TempInteractNpc.m_NpcEntity.m_EntrustManager.OnNpcChatEntrust();
					break;
				}
				if (WorldManager.Instance.m_PlayerEntity.m_Quest.CheckCurrentConditionIsFinishMainOrSubQuest(TempInteractNpc.guid))
				{
					AppGame.Instance.WaitFrameDo(1, delegate
					{
						Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT);
						if (form != null && !form.IsClosed() && TempInteractNpc.m_AnimationComponent != null && !TempInteractNpc.m_AnimationComponent.GetCurAnim().Contains("dead"))
						{
							TempInteractNpc?.FaceToHero(isImmil: true);
						}
					});
				}
				else
				{
					if (TempInteractNpc.m_NpcEntity.m_EntrustManager != null && TempInteractNpc.m_NpcEntity.m_EntrustManager.m_DirectChatWeituo)
					{
						if (!TempInteractNpc.m_NpcEntity.m_EntrustManager.DoEntrustTargetActionCheck())
						{
							TempInteractNpc.m_NpcEntity.m_EntrustManager.OnNpcChatEntrust();
						}
						break;
					}
					if (TempInteractNpc.m_NpcEntity.m_EntrustManager != null && TempInteractNpc.m_NpcEntity.m_EntrustManager.DoEntrustTargetActionCheck())
					{
						break;
					}
				}
				DoAction(TempInteractNpc);
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
				if (TempInteractNpc.m_Entity.m_NpcPrototype.miscValue > 0)
				{
					FabricationView.Instance.OpenFabrication(TempInteractNpc.guid, (LivingType)TempInteractNpc.m_Entity.m_NpcPrototype.miscValue);
				}
				else
				{
					DoAction(TempInteractNpc);
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_FISH_POINT:
				Singleton<ArtistrySystem>.Instance.OpenFish(TempInteractNpc.m_NpcEntity.m_NpcPrototype.id);
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_MINE:
				DoAction(TempInteractNpc, LocalString.caiji, "caiji");
				if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.baseId == 3052)
				{
					AudioController.PlayBtn("system_caijiks");
				}
				else
				{
					AudioController.PlayBtn("system_caijicy");
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX:
				if (!(TempInteractNpc.m_Entity is TreasureEntity { m_nOpenedTimes: <=0 }))
				{
					return false;
				}
				if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.chatScript > 0)
				{
					DoAction(TempInteractNpc);
				}
				else
				{
					DoAction(TempInteractNpc, LocalString.opening, "caiji");
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat:
			{
				TempInteractNpc.m_Entity.m_Type13IsJiaoHuGuo++;
				if (TempInteractNpc.m_Entity.m_Type13IsJiaoHuGuo > 0)
				{
					MainView.instance?.m_MapPart?.m_MarkUnActiveChangedNpcIds.Add(TempInteractNpc.guid);
				}
				if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.chatScript > 0)
				{
					TempInteractNpc.OnClickNpc();
					break;
				}
				int miscValue2 = TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue2;
				if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue > 0)
				{
					int miscValue3 = TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue;
					if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(miscValue3))
					{
						int miscValue4 = TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue3;
						if (miscValue4 > 0)
						{
							int num2 = miscValue4;
							(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView).ShowNpcTalk(num2, 0L);
						}
						else
						{
							TempInteractNpc.SetObjectActive(active: false);
						}
						break;
					}
					int num3 = miscValue3;
					NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_CHAT, "NpcChatView") as NpcChatView;
					obj2.ShowNpcTalk(num3, 0L);
					obj2.OnDialogClose = delegate
					{
						if (miscValue2 > 0)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(miscValue2, 1);
						}
					};
					List<long> list = NpcPrototype.GetlootGroupIds(TempInteractNpc.m_NpcEntity.m_NpcPrototype.id);
					if (list.Count > 0 && list[0] > 0)
					{
						LootMgr.Instance.LootItemsByGroupId(list[0]);
					}
					if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.equipValue != null)
					{
						int[] equipValue = TempInteractNpc.m_NpcEntity.m_NpcPrototype.equipValue;
						foreach (int num5 in equipValue)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num5, 1);
						}
					}
					if (TempInteractNpc.m_NpcEntity.m_NpcPrototype.miscValue3 <= 0)
					{
						TempInteractNpc.SetObjectActive(active: false);
					}
				}
				else if (miscValue2 > 0)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(miscValue2, 1);
					TempInteractNpc.SetObjectActive(active: false);
				}
				break;
			}
			case NpcPrototype.NPC_SUB_TYPE.NST_XUANSHANGBANG:
				Handle_NST_XUANSHANGBANG(TempInteractNpc.m_Entity);
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_DaZuo:
			{
				if (Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_IDLE)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantdazuo2);
					break;
				}
				MainView.instance.OnDaZuoBtnClick();
				DaZuoView daZuoView = FormManager.Instance.Find("DaZuoView") as DaZuoView;
				if (daZuoView != null)
				{
					daZuoView.SetInfo(TempInteractNpc.guid);
				}
				break;
			}
			case NpcPrototype.NPC_SUB_TYPE.NST_Jail:
				if (Singleton<JailManager>.Instance.HaveNpc(TempInteractNpc.guid))
				{
					JailInfo infoById = JailInfo.GetInfoById(TempInteractNpc.guid);
					JailView jailView = MainUILayer.Instance.FindOrElsePushForm("JailView") as JailView;
					if (infoById.group == 1 || infoById.group == 2)
					{
						jailView.OnOpen(TempInteractNpc.guid, isKaoWen: true);
					}
					else
					{
						jailView.OnOpen(TempInteractNpc.guid);
					}
				}
				else
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noguanya);
				}
				break;
			case NpcPrototype.NPC_SUB_TYPE.NST_Build:
				(TempInteractNpc.m_NpcEntity as BuildEntity).OnInteractHandler();
				break;
			}
		}
		else if (isLoot && num >= 0 && num < WorldManager.Instance.m_LootItemDir.Count)
		{
			LootItem lootItem = WorldManager.Instance.m_LootItemDir[(int)num];
			if (lootItem != null)
			{
				lootItem.PickUp();
				WorldManager.Instance.m_LootItemDir.Remove(lootItem);
			}
			List<LootItem> list2 = new List<LootItem>();
			foreach (LootItem item in WorldManager.Instance.m_LootItemDir)
			{
				if (item != null)
				{
					PlayerPrototype playerPrototype = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype;
					if (playerPrototype != null && (float)playerPrototype.pickupDisSqr >= item.m_DistanceSqr2Player)
					{
						item.PickUp();
						list2.Add(item);
					}
				}
			}
			foreach (LootItem item2 in list2)
			{
				WorldManager.Instance.m_LootItemDir.Remove(item2);
			}
		}
		else if (horseController != null)
		{
			if (!IsQiMa())
			{
				m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_CALL_SHANG_MA);
			}
			else
			{
				m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_CALL_XIA_MA);
			}
		}
		else if (isHoldQiZi && m_HoldQiZi != null)
		{
			m_HoldQiZi.FangXia();
		}
		return true;
	}

	public override float GetSpeedMultiExt()
	{
		return 1f + (float)base.m_Entity.m_AttriManager.GetAttriResult(AttriType.QingGongPoint) * 0.0008f + WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.YiDongSudu, 1f) * 0.0002f;
	}

	public void DoAction(NpcController npcController, string description = "", string animName = "")
	{
		bool isMine = npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MINE;
		if (!isMine)
		{
			FaceTarget(npcController.Position);
		}
		if (!string.IsNullOrEmpty(description) && !string.IsNullOrEmpty(animName))
		{
			if (isMine && !Tools.IsPlayerVigorEng(1))
			{
				Tools.ShowItemUsedPop(LocalString.nojingli5);
				return;
			}
			if (isMine)
			{
				// 采集物按 F 同帧结算，不进读条 / 待机 / 采集动画，走路不中断
				npcController.OnMouseClick();
			}
			else
			{
				MainView.instance.DoAction(1f, description, animName, delegate
				{
					if (npcController != null)
					{
						npcController.OnMouseClick();
					}
				});
			}
		}
		else
		{
			npcController.OnClickNpc();
		}
		StartCoroutine(WaitForDo(delegate
		{
			if (base.m_Entity is PlayerEntity && npcController != null && npcController.m_NpcEntity != null && npcController.m_NpcEntity.m_NpcPrototype != null)
			{
				PlayerEntity playerEntity = base.m_Entity as PlayerEntity;
				long item = npcController.m_NpcEntity.guid;
				if (!playerEntity.m_JaoHuGuoNpcIds.Contains(item))
				{
					playerEntity.m_JaoHuGuoNpcIds.Add(item);
				}
				if (npcController.m_NpcEntity.guid != npcController.m_NpcEntity.m_NpcPrototype.id)
				{
					item = npcController.m_NpcEntity.m_NpcPrototype.id;
					if (!playerEntity.m_JaoHuGuoNpcIds.Contains(item))
					{
						playerEntity.m_JaoHuGuoNpcIds.Add(item);
					}
				}
				MPEventArgs args = new MPEventArgs(MPETypes.JIAOHU_NPC)
				{
					Params = { (object)npcController.m_NpcEntity }
				};
				MPEventManager.Instance.AddNewEvent(args);
				playerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.npcJiaoHuGuo, npcController.m_NpcEntity.m_NpcPrototype.id);
				playerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.npcJiaoHuGuo, npcController.m_NpcEntity.m_NpcPrototype.id, NewConditionType.NpcJiaoHuGuo);
			}
		}, 2));
	}

	public static IEnumerator WaitForDo(Action action, int frame = 1)
	{
		for (int i = 0; i < frame; i++)
		{
			yield return new WaitForEndOfFrame();
		}
		action?.Invoke();
	}

	public void FaceTarget(Vector3 target)
	{
		if (!(Instance == null) && !(Instance.transform == null))
		{
			target.y = Instance.transform.position.y;
			Instance.transform.LookAt(target);
		}
	}

	public void Move(Vector3 delta)
	{
		if (CameraControllerNew.Instance.GetCameraCtrlType() != CameraCtrlType.Camera_Anim)
		{
			ResetSlot();
			m_PlayerStateComponent.StartMove(delta);
		}
	}

	public void RefreshPosition()
	{
		WorldManager.Instance.SetSpherePosition(base.transform.position, m_Index);
		base.m_Entity.savePos = base.transform.position;
		if (m_PerfSightUpdatePositionTimer <= 0f)
		{
			m_PerfSightUpdatePositionTimer = 5f;
		}
		else
		{
			m_PerfSightUpdatePositionTimer -= Time.deltaTime;
		}
	}

	public override void StopMove(bool playAnim = true)
	{
		WorldManager.Instance.m_bHasDirectionInputed = false;
		m_PlayerStateComponent.IsMoving = false;
		if (playAnim)
		{
			m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE, playAnim: false);
		}
	}

	public override void SetChargingSpell(Spell chargeSpell)
	{
		m_ChargingSpell = chargeSpell;
		if (chargeSpell != null)
		{
			CameraControllerNew.Instance.m_EnableYRotate = false;
		}
		else
		{
			CameraControllerNew.Instance.m_EnableYRotate = true;
		}
	}

	public override void StopCharge(bool suc)
	{
		m_ChargingSpell.EndCharge(suc: false);
	}

	public override Spell CastSpell(long spellId, long targetguid = 0L, bool doEffect = false, bool checkIsActive = true, bool changePianXiang = false, bool isLianZhao = false)
	{
		Spell spell = base.CastSpell(spellId, targetguid, doEffect, checkIsActive, changePianXiang, isLianZhao);
		if (spell != null)
		{
			StopMove(playAnim: false);
			SetInSightCombat(set: true, enterCombat: false);
		}
		return spell;
	}

	public override void OnDead(UnitController attacker, bool pkResult = false)
	{
		if (m_PlayerEntity.m_IsInBuKuaiZhuiSha && m_PlayerEntity.m_BuKuaiNpcIds.Contains(attacker.guid))
		{
			BeiBuKuaiJiSha();
			return;
		}
		if (Singleton<BuYeJingManager>.Instance != null && Singleton<BuYeJingManager>.Instance.m_ZhengDuoLeiDoing)
		{
			Singleton<BuYeJingManager>.Instance.SetLeiTaiPlayerIsDead();
			return;
		}
		if (MenPaiWarManager.PLAYER_IN_WAR)
		{
			Singleton<MenPaiWarManager>.Instance.OnPlayerDead();
			Recover10PercentHpMp();
			MenPaiWarManager.PLAYER_IN_WAR = false;
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_CanDead)
		{
			base.m_Entity.SetDead(isDead: true);
			AutomatScriptManager.Instance.ClearScript();
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_DEAD);
			m_PlayerStateComponent.SetEnable(enable: false);
			AppGame.Instance.GameOver(1);
			return;
		}
		if (compareTarget != null)
		{
			compareTarget.OnDead(null);
			if (!WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(compareTarget.guid))
			{
				WorldManager.Instance.m_PlayerEntity.AddCompareRecord(victory: false, compareTarget.guid);
				if (attacker != null)
				{
					if (!pkResult)
					{
						Singleton<XuanShangManager>.Instance.OnQieCuoFinished(attacker.m_Entity.guid, base.guid);
					}
					else
					{
						Singleton<XuanShangManager>.Instance.OnQieCuoFinished(base.guid, attacker.m_Entity.guid);
					}
				}
			}
		}
		Recover10PercentHpMp();
		if (attacker != null && attacker != this)
		{
			try
			{
				Singleton<MenPaiZhongMenDaBiManager>.Instance?.OnNpcWin(attacker, this);
				Singleton<GuanQiaManager>.Instance?.CheckKillNpc(attacker.guid, base.guid);
				Singleton<MenPaiManager>.Instance?.OnNpcWin(attacker, this);
				Recover10PercentHpMp(1f);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		else if (Singleton<GuanQiaManager>.Instance != null && Singleton<GuanQiaManager>.Instance.IsRunning)
		{
			try
			{
				Singleton<GuanQiaManager>.Instance.CheckKillNpc(Instance.guid, Instance.guid);
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
		WorldManager.Instance.m_PlayerEntity.SetCanBeKill();
	}

	public void TransportSafePos(Vector3 pos)
	{
		if (m_transportCoroutine != null)
		{
			StopCoroutine(m_transportCoroutine);
		}
		m_transportCoroutine = StartCoroutine(_TransportSafePos(pos));
	}

	private IEnumerator _TransportSafePos(Vector3 pos)
	{
		SetPosition(pos);
		m_AllowPlayerAction = false;
		m_CharacterController.enabled = false;
		MySceneManager.Instance.Update();
		while (MySceneManager.Instance.IsLoading())
		{
			yield return null;
		}
		m_CharacterController.enabled = true;
		SetPosition(pos);
		m_AllowPlayerAction = true;
	}

	public void Recover10PercentHpMp(float percent = 0.1f)
	{
		try
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			if (playerEntity != null)
			{
				int attriResult = playerEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				int attriResult2 = playerEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
				int attriResult3 = playerEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
				int attriResult4 = playerEntity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
				attriResult3 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult3 + (float)attriResult * percent), 1, attriResult);
				attriResult4 = Mathf.Clamp(Mathf.RoundToInt((float)attriResult4 + (float)attriResult2 * percent), 1, attriResult2);
				playerEntity.m_AttriManager.SetAttriField(AttriType.FieldHp, attriResult3);
				playerEntity.m_AttriManager.SetAttriField(AttriType.FieldMp, attriResult4);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void CancelCurSpell()
	{
		m_bMatchTarget = false;
		m_CanCombo = false;
		ForceExitDamageDunZhen();
		base.CancelCurSpell();
	}

	public override Spell CastSpellDirect(long spellId, long targetguid = 0L, bool doEffect = false, Transform anchor = null, bool changePianXiang = false, bool notEnterCombat = false, Vector3? anchorPos = null, List<EffectAdditionalParam> effectAdditionalParams = null)
	{
		if (m_PlayerStateComponent.m_IsDashing)
		{
			return null;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype != null && (spellProtype.totalTime > 0 || Tools.IsStrAvailable(spellProtype.spellcastAnim)))
		{
			StopMove(playAnim: false);
		}
		if (!notEnterCombat)
		{
			SetInSightCombat(set: true, enterCombat: false);
		}
		if (spellId < 1000)
		{
			base.m_Entity.m_AttackCount++;
			WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiYuConditionCheck(NewConditionType.PlayerAttackCount);
			base.m_Entity.m_IsWanZhongGongJiLe = true;
		}
		return base.CastSpellDirect(spellId, targetguid, doEffect, anchor, changePianXiang, notEnterCombat, anchorPos, effectAdditionalParams);
	}

	public void FinishMove()
	{
		ResetSlot();
		m_PlayerStateComponent.EndMove();
		CameraControllerNew.Instance.EndAutoFollowDirection();
	}

	public void SetTeamInCombat(bool set)
	{
		TeamManager.Instance.SetTeamInCombat(set);
	}

	public override void SetInSightCombat(bool set, bool enterCombat = true)
	{
		using (sSetInSightCombat.Auto())
		{
			if (IsQianXing)
			{
				ExitQianXingState();
			}
			if (set && enterCombat && set != m_IsInCombat)
			{
				m_IsInCombat = set;
			}
			if (set != m_IsInSightCombat)
			{
				m_IsInSightCombat = set;
				SetTeamInCombat(set);
				if (m_IsInSightCombat)
				{
					if (enterCombat)
					{
						m_IsInCombat = set;
					}
					if (!AppGame.Instance.m_MobileTest)
					{
						CameraControllerNew.Instance.ScrollOut();
					}
					else
					{
						MainView.instance?.PlayerBattling(show: true);
					}
					m_bOutOfCombatCheckTime = OUTOFCOMBAT_TIME;
					if (m_AnimationComponent.GetCurAnim() == "run")
					{
						m_AnimationComponent.PlayQueueAnim(GetRunToCombatRunAnim(), GetCombatRunAnim(), 0.2f, 0.2f);
					}
					else if (m_AnimationComponent.GetCurAnim() == "idle")
					{
						m_AnimationComponent.PlayQueueAnim(GetIdleToCombatIdleAnim(), GetCombatIdleAnim(), 0.2f, 0.2f);
					}
				}
				else
				{
					m_IsInCombat = set;
					if (!AppGame.Instance.m_MobileTest)
					{
						CameraControllerNew.Instance.ScrollIn();
					}
					else
					{
						MainView.instance?.PlayerBattling(show: false);
					}
					if (m_AnimationComponent.GetCurAnim().Contains("combatrun"))
					{
						m_AnimationComponent.PlayQueueAnim(GetCombatRunToRunAnims(), "run");
					}
					else if (m_AnimationComponent.GetCurAnim().Contains("combatidle"))
					{
						m_AnimationComponent.PlayQueueAnim(GetCombatIdleToIdleAnims(), "idle", 0.2f, 0.2f);
					}
					if (WorldManager.Instance.mbPlayFightMusic && !WorldManager.Instance.mbPlayYouYinMusic)
					{
						WorldManager.Instance.mbPlayFightMusic = false;
						WorldManager.Instance.mbPlayMusicByJuQing = false;
						List<MapAreaPrototype> value;
						if (Tools.IsStrAvailable(GameSaving.Instance.specialMapMusic))
						{
							AudioController.PlayMusic(GameSaving.Instance.specialMapMusic);
						}
						else if (MapAreaPrototype.mTemplateListByGroupId.TryGetValue(MapManager.Instance.m_CurrentInsedeAreaGroupId, out value) && value.Count > 0)
						{
							MapAreaPrototype mapAreaPrototype = value.FirstOrDefault();
							if (mapAreaPrototype != null)
							{
								MapManager.Instance.PlayMapAreaMusic(mapAreaPrototype);
							}
						}
					}
				}
			}
			if (WorldManager.Instance.IsPlayer(base.guid))
			{
				if (m_IsInCombat)
				{
					RoleInteract.Instance?.DisableInteract();
					Physics.IgnoreLayerCollision(LayerManager.layerCharactor, LayerManager.layerZhanDouWall, ignore: false);
				}
				else
				{
					Physics.IgnoreLayerCollision(LayerManager.layerCharactor, LayerManager.layerZhanDouWall, ignore: true);
				}
			}
			if (!m_IsInCombat && !m_IsInSightCombat && m_PlayerEntity != null)
			{
				m_PlayerEntity.m_Quest.m_CantAutoSave = false;
			}
		}
	}

	public void UpdateOutOfCombat()
	{
		if (!m_IsInSightCombat)
		{
			return;
		}
		m_bOutOfCombatCheckTime -= Time.deltaTime;
		if (m_bOutOfCombatCheckTime > 0f)
		{
			return;
		}
		m_bOutOfCombatCheckTime = OUTOFCOMBAT_TIME;
		bool flag = false;
		using (sUpdateOutOfCombatCheck.Auto())
		{
			foreach (LocatableController dir in WorldManager.Instance.m_DirList)
			{
				NpcController npcController = dir as NpcController;
				if (!(npcController == null))
				{
					if (npcController.m_DistanceSqr2Player > 900f)
					{
						break;
					}
					if (!npcController.IsDead() && CanAttack(npcController) && npcController.IsInSightCombat())
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			SetInSightCombat(set: false);
		}
	}

	public void CheckAndOutOfCombat()
	{
		bool flag = false;
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			NpcController npcController = dir as NpcController;
			if (!(npcController == null))
			{
				if (npcController.m_DistanceSqr2Player > 225f)
				{
					break;
				}
				if (!npcController.IsDead() && CanAttack(npcController) && npcController.IsInSightCombat() && npcController.GetAttackTarget() == base.guid)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			m_IsInCombat = false;
		}
	}

	public override void InitCharacterController()
	{
		base.InitCharacterController();
		m_CharacterController.radius = 0.2f;
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		Init(WorldManager.Instance.m_PlayerEntity);
		InitCharacterController();
		m_PlayerLightComponent = Tools.ExtAddComp<PlayerLightComponent>(base.gameObject);
		m_PlayerHintComponent = Tools.ExtAddComp<PlayerHintComponent>(base.gameObject);
		m_PlayerStateComponent = Tools.ExtAddComp<PlayerStateComponent>(base.gameObject);
		m_HorseComponent = Tools.ExtAddComp<HorseComponent>(base.gameObject);
		Tools.ExtAddComp<KW_InteractWithWater>(base.gameObject);
		if (m_CinemachineCollisionImpulseSource == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/ImpulseSource.prefab"), base.transform);
			gameObject.transform.localPosition = Vector3.zero;
			m_CinemachineCollisionImpulseSource = gameObject.GetOrAddComponent<CinemachineCollisionImpulseSource>();
		}
		InitFromEntity(WorldManager.Instance.m_PlayerEntity);
		base.m_Entity.ApplyTalents();
		WorldManager.Instance.m_PlayerEntity.InitLoad();
		switch (GameSaving.Instance.m_GameDiff)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
			CastEffect(900L, null, 0L);
			break;
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			CastEffect(920L, null, 0L);
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			CastEffect(940L, null, 0L);
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			CastEffect(960L, null, 0L);
			break;
		}
		ConfigMesh();
		if (!(base.m_Entity is PlayerEntity))
		{
			return;
		}
		PlayerEntity playerEntity = base.m_Entity as PlayerEntity;
		if (playerEntity.m_ConditionSavedScript.Count <= 0)
		{
			return;
		}
		foreach (int item in playerEntity.m_ConditionSavedScript.Keys.ToList())
		{
			if (!AutomatScriptManager.Instance.IsExeScript(item) && !string.IsNullOrEmpty(playerEntity.m_ConditionSavedScript[item]))
			{
				AutomatScriptManager.Instance.ExeScript((uint)item, playerEntity, AutomatScript.ScriptType.ST_NONE).JumpState(playerEntity.m_ConditionSavedScript[item]);
				playerEntity.m_ConditionSavedScript[item] = "";
			}
		}
	}

	public void ConfigMesh()
	{
		bool flag = false;
		for (int i = 0; i < 12; i++)
		{
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i);
			if (item != null && item.GetEquip() != null && item.GetEquip().partTypeId == 1)
			{
				Item transformItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetTransformItem(item);
				if (transformItem != null)
				{
					item = transformItem;
				}
				bool flag2 = false;
				if (Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo != null && Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId > 0 && Singleton<ShangChengManager>.Instance.IsUnLock(Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId))
				{
					ShangChengPrototype infoById = ShangChengPrototype.GetInfoById(Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId);
					if (infoById != null && infoById.subtype == item.GetEquip().subTypeId + 1)
					{
						flag2 = true;
						LoadShiZhuangOfWeapon(infoById);
					}
				}
				if (!flag2)
				{
					ItemEquip equip = item.GetEquip();
					bool flag3 = (base.m_Entity.IsFemale() || base.m_Entity.IsRandomNpc()) && base.guid != Instance.guid;
					if (equip.subTypeId == 3 && flag3)
					{
						base.m_Entity.m_UnitController.m_MeshComponent.LoadWeapon(0u);
					}
					else
					{
						base.m_Entity.m_UnitController.m_MeshComponent.LoadWeapon(item.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine), item.GetEquip().dummyPoint);
						m_FashionComponent.SetWeaponAttach((uint)item.GetEquip().attachment, null, "BingQifushou_bone001");
					}
				}
			}
			if (item != null && item.GetEquip() != null && item.GetEquip().partTypeId == 7)
			{
				ApplyShiZhuangFromItemEquip(item);
				flag = true;
			}
		}
		if (!flag)
		{
			m_PlayerEntity.modelClothesId = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId;
			m_MeshComponent.LoadMesh((uint)WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId);
		}
	}

	public override void LoadWeaponComplete(UnityEngine.Object obj)
	{
		base.LoadWeaponComplete(obj);
		if (IsInShiChuan)
		{
			UnityHelper.SetPlayerLayer(base.gameObject);
			m_AnimationComponent.BreakPrimAnm();
			m_AnimationComponent.PlayAnim(m_AnimationComponent.GetCurAnim());
			return;
		}
		m_AnimationComponent.ReInit(STATE_ID.STATE_ID_NONE);
		m_AnimationComponent.BreakPrimAnm(clearSecondQueue: false);
		if (m_AnimationComponent.GetCurAnim().Contains("idle") || string.IsNullOrEmpty(m_AnimationComponent.GetCurAnim()))
		{
			m_AnimationComponent.PlayAnim("idle");
		}
		else if (m_AnimationComponent.GetCurAnim().Contains("walk"))
		{
			m_AnimationComponent.PlayAnim("walk");
		}
		else if (m_AnimationComponent.GetCurAnim().Contains("run"))
		{
			m_AnimationComponent.PlayAnim("run");
		}
		else
		{
			m_AnimationComponent.PlayAnim(m_AnimationComponent.GetCurAnim());
		}
		SetAnimatorInfo();
		if (m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN)
		{
			m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN);
		}
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(0);
		if (item != null && item.GetEquip() != null && item.GetEquip().partTypeId == 1)
		{
			Item transformItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetTransformItem(item);
			if (transformItem != null)
			{
				item = transformItem;
			}
			bool flag = false;
			if (Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo != null && Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId > 0 && Singleton<ShangChengManager>.Instance.IsUnLock(Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId))
			{
				ShangChengPrototype infoById = ShangChengPrototype.GetInfoById(Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo.weaponShangChengId);
				if (infoById != null && infoById.subtype == item.GetEquip().subTypeId + 1)
				{
					flag = true;
					LoadShiZhuangOfWeaponAttach(infoById);
				}
			}
			if (!flag)
			{
				m_FashionComponent.SetWeaponAttach((uint)item.GetEquip().attachment, delegate
				{
					UnityHelper.SetPlayerLayer(base.gameObject);
				}, "BingQifushou_bone001");
			}
			if (isHideWeaponSfx)
			{
				DestoryWeaponSfx();
			}
			else
			{
				LoadWeaponSfx();
			}
		}
		else
		{
			m_FashionComponent.SetWeaponAttach(0u);
		}
		UnityHelper.SetPlayerLayer(base.gameObject);
	}

	public override void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		base.LoadBodyComplete(obj, _customParams);
		m_AfterImageEffectsComponent = base.transform.GetOrAddComponent<AfterImageEffectsComponent>();
		m_AfterImageEffectsComponent.RefreshSkinnedMeshRenderers();
		string curAnim = m_AnimationComponent.GetCurAnim();
		m_AnimationComponent.ReInit(STATE_ID.STATE_ID_NONE);
		m_AnimationComponent.PlayAnim(curAnim);
		SetAnimatorInfo();
		SetCameraFollow();
		GangMgr.Instance.JoinGang(WorldManager.Instance.m_PlayerEntity.m_gang, WorldManager.Instance.m_PlayerEntity.m_GangName);
		UnityHelper.SetPlayerLayer(base.gameObject);
		if (base.m_Entity.m_SpellManager != null)
		{
			base.m_Entity.m_SpellManager.OnLoadCompleteSpellAvaiable();
		}
		SetMagicaCloth(GameSaving.Instance.m_OpenMagicCloth == 1);
		if (base.m_Entity is PlayerEntity playerEntity)
		{
			playerEntity.m_Team?.ResetFollowPlayerNpc();
		}
		SetFaceInfo();
		StartCoroutine(WaitPostLoadComplete());
	}

	public void HideWeaponSfx()
	{
		isHideWeaponSfx = true;
	}

	public void DestoryWeaponSfx()
	{
		if (weaponSfx != null)
		{
			weaponSfx.Clear();
		}
		weaponSfx = null;
	}

	public void ShowWeaponSfx()
	{
		isHideWeaponSfx = false;
	}

	public void LoadWeaponSfx()
	{
		int num = (int)(Instance.m_Entity.m_SpellManager.curTaoluType + 2);
		if (WorldManager.Instance.m_CustomWeaponSfx == null || WorldManager.Instance.m_CustomWeaponSfx.Count == 0)
		{
			DestoryWeaponSfx();
		}
		else
		{
			if (!WorldManager.Instance.m_CustomWeaponSfx.TryGetValue(num, out var value))
			{
				return;
			}
			GameObject partGameObject = m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Weapon);
			if (!(m_FashionComponent != null) || !(partGameObject != null))
			{
				return;
			}
			DestoryWeaponSfx();
			ItemPrototype item = ItemPrototype.GetItemPrototype(value);
			string miscvalue = item.miscvalue1;
			string fileName = ResourcePath.SFXDir + miscvalue;
			LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
			loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
			{
				UnityHelper.SetPlayerLayer(obj as GameObject);
				float result = 0f;
				float.TryParse(item.miscvalue2, out result);
				result = ((result == 0f) ? 1f : result);
				(obj as GameObject).name = item.miscvalue1;
				(obj as GameObject).transform.localScale = Vector3.one * result;
				weaponSfx = new AssetObjectRefHolder(obj as GameObject, loadFinishedProcessor.assetObjectRef);
			};
			if (num == 5)
			{
				Transform transform = partGameObject.transform.FindChildRecursively("Bip001 R Forearm");
				if (transform != null)
				{
					loadFinishedProcessor.parentGameObject = transform.gameObject;
				}
				else
				{
					loadFinishedProcessor.parentGameObject = partGameObject;
				}
			}
			else
			{
				loadFinishedProcessor.parentGameObject = partGameObject;
			}
			ResourceManager.Instance.LoadAssetAsync<GameObject>(fileName, loadFinishedProcessor);
		}
	}

	public IEnumerator WaitPostLoadComplete()
	{
		yield return null;
		if (!(Tools.FindChildRecursive(Instance.transform, "head_root") != null))
		{
			yield break;
		}
		Item item = m_PlayerEntity.m_itemStorage.m_ItemLocker[10];
		if (item != null)
		{
			ItemPrototype itemPro = item.GetItemPro();
			m_PlayerEntity.m_itemStorage.CheckSetTitle(itemPro);
		}
		foreach (SpellAura applyedAura in m_ApplyedAuras)
		{
			if (applyedAura != null && applyedAura.m_SfxId != -1)
			{
				EffectManager.Instance.RemoveEffect(applyedAura.m_SfxId);
				applyedAura.PlayerAuraSfx();
			}
		}
	}

	public void GetMat()
	{
		Transform transform = null;
		int num = 0;
		for (int i = 0; i < m_MeshComponent.m_MeshObject.transform.childCount; i++)
		{
			if (m_MeshComponent.m_MeshObject.transform.GetChild(i).name.Contains("main_hero"))
			{
				num++;
			}
		}
		if (num > 1)
		{
			head_root = null;
			return;
		}
		for (int j = 0; j < m_MeshComponent.m_MeshObject.transform.childCount; j++)
		{
			if (m_MeshComponent.m_MeshObject.transform.GetChild(j).name.Contains(m_PlayerEntity.modelClothesId.ToString()))
			{
				transform = m_MeshComponent.m_MeshObject.transform.GetChild(j);
			}
		}
		if (transform == null)
		{
			head_root = null;
			return;
		}
		head_root = Tools.FindChildRecursive(transform, "head_root");
		ResourceManager.Instance.GetAsset<FaceParamCollection>("MyAssets/myasset", "Assets/MyAssets", "FaceParamCollection");
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Face"))
			{
				faceMat = skinnedMeshRenderer.sharedMaterial;
			}
			else if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Eye"))
			{
				eyeMat = skinnedMeshRenderer.sharedMaterial;
			}
			else if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Skin"))
			{
				bodyMat = skinnedMeshRenderer.sharedMaterial;
			}
		}
	}

	public bool CheckWaitRefreshInfo()
	{
		if (head_root == null || faceMat == null || eyeMat == null)
		{
			return false;
		}
		if (!faceMat.name.Contains(m_PlayerEntity.modelClothesId.ToString()))
		{
			return false;
		}
		return true;
	}

	public void SetFaceInfo()
	{
		GetMat();
		if (!CheckWaitRefreshInfo())
		{
			return;
		}
		FaceParamCollection asset = ResourceManager.Instance.GetAsset<FaceParamCollection>("MyAssets/myasset", "Assets/MyAssets", "FaceParamCollection");
		faceNodes.Clear();
		ClearList();
		if (asset != null && head_root != null)
		{
			for (int i = 0; i < asset.faceNodes.Length; i++)
			{
				Transform item = Tools.FindChildRecursive(head_root, asset.faceNodes[i]);
				faceNodes.Add(item);
			}
			faceNodesType.Clear();
			faceNodesType = asset.faceNodesType.ToList();
		}
		for (int j = 0; j < faceNodes.Count; j++)
		{
			faceParams.Add(0f);
		}
		if (initPostions.Count <= 0)
		{
			for (int k = 0; k < faceNodes.Count; k++)
			{
				initPostions.Add(faceNodes[k].localPosition);
				initScales.Add(faceNodes[k].localScale);
				initRatations.Add(faceNodes[k].localEulerAngles);
			}
		}
		if (!m_PlayerEntity.m_BaseFaceInfoDir.ContainsKey(m_PlayerEntity.modelClothesId) && faceMat.name.Contains(m_PlayerEntity.modelClothesId.ToString()))
		{
			if (m_PlayerEntity.m_PlayerPrototype.groupId == 3 || m_PlayerEntity.m_PlayerPrototype.groupId == 4 || m_PlayerEntity.m_PlayerPrototype.groupId == 5)
			{
				CustomFaceInfo playerBaseFace = AppGame.Instance.GetPlayerBaseFace();
				if (playerBaseFace != null)
				{
					SetFaceScale(playerBaseFace);
					SetFaceInfoByZhuangRong(playerBaseFace);
				}
			}
			CustomFaceInfo customFaceInfo = SaveCurFaceInfo();
			m_PlayerEntity.m_BaseFaceInfoDir.Add(m_PlayerEntity.modelClothesId, customFaceInfo);
			if (m_PlayerEntity.m_CurFaceInfoDir.TryGetValue(m_PlayerEntity.modelClothesId, out var value))
			{
				if (value.hairId == 0)
				{
					m_PlayerEntity.m_CurFaceInfoDir.Remove(m_PlayerEntity.modelClothesId);
				}
			}
			else
			{
				m_PlayerEntity.SetCurFaceInfo(customFaceInfo.Clone());
			}
		}
		CustomFaceInfo curFaceInfo = m_PlayerEntity.GetCurFaceInfo();
		if (curFaceInfo != null)
		{
			if (curFaceInfo.faceNodes.Count > 0)
			{
				SetFaceScale(curFaceInfo);
			}
			SetFaceInfoByZhuangRong(curFaceInfo);
		}
	}

	public void SetFaceScale(CustomFaceInfo info)
	{
		for (int i = 0; i < info.faceNodes.Count; i++)
		{
			CustomFaceNode customFaceNode = info.faceNodes[i];
			for (int j = 0; j < faceNodes.Count; j++)
			{
				if (faceNodes[j].name == customFaceNode.faceNodeName && faceNodesType[j] == customFaceNode.faceNodeType)
				{
					faceParams[j] = customFaceNode.faceParam;
				}
			}
		}
		for (int k = 0; k < faceNodes.Count; k++)
		{
			Vector3 vector = initPostions[k];
			Vector3 vector2 = initScales[k];
			Vector3 vector3 = initRatations[k];
			if (faceParams[k] != 0f)
			{
				if (faceNodesType[k] == FACENODETYPE.X)
				{
					vector.x += faceParams[k];
					faceNodes[k].localPosition = new Vector3(vector.x, faceNodes[k].localPosition.y, faceNodes[k].localPosition.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.Y)
				{
					vector.y += faceParams[k];
					faceNodes[k].localPosition = new Vector3(faceNodes[k].localPosition.x, vector.y, faceNodes[k].localPosition.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.Z)
				{
					vector.z += faceParams[k];
					faceNodes[k].localPosition = new Vector3(faceNodes[k].localPosition.x, faceNodes[k].localPosition.y, vector.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.SCALE_X)
				{
					vector2.x += faceParams[k];
					faceNodes[k].localScale = new Vector3(vector2.x, faceNodes[k].localScale.y, faceNodes[k].localScale.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.SCALE_Y)
				{
					vector2.y += faceParams[k];
					faceNodes[k].localScale = new Vector3(faceNodes[k].localScale.x, vector2.y, faceNodes[k].localScale.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.SCALE_Z)
				{
					vector2.z += faceParams[k];
					faceNodes[k].localScale = new Vector3(faceNodes[k].localScale.x, faceNodes[k].localScale.y, vector2.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.ROTATE_X)
				{
					vector3.x += faceParams[k];
					faceNodes[k].localEulerAngles = new Vector3(vector3.x, faceNodes[k].localEulerAngles.y, faceNodes[k].localEulerAngles.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.ROTATE_Y)
				{
					vector3.y += faceParams[k];
					faceNodes[k].localEulerAngles = new Vector3(faceNodes[k].localEulerAngles.x, vector3.y, faceNodes[k].localEulerAngles.z);
				}
				else if (faceNodesType[k] == FACENODETYPE.ROTATE_Z)
				{
					vector3.z += faceParams[k];
					faceNodes[k].localEulerAngles = new Vector3(faceNodes[k].localEulerAngles.x, faceNodes[k].localEulerAngles.y, vector3.z);
				}
			}
		}
	}

	public CustomFaceInfo SaveCurFaceInfo()
	{
		CustomFaceInfo customFaceInfo = new CustomFaceInfo();
		customFaceInfo.hairId = m_MeshComponent.GetHairIdByPlayer();
		if (faceMat != null)
		{
			if (faceMat.GetTexture("_EyelidMap") != null && faceMat.GetTexture("_EyelidMap").name.Split("_").Length != 0)
			{
				customFaceInfo.eyelid = int.Parse(faceMat.GetTexture("_EyelidMap").name.Split("_")[0]);
			}
			if (faceMat.GetTexture("_EyebrowMask") != null && faceMat.GetTexture("_EyebrowMask").name.Split("_").Length != 0)
			{
				customFaceInfo.Eye_Brow = int.Parse(faceMat.GetTexture("_EyebrowMask").name.Split("_")[0]);
			}
			Vector4 vector = faceMat.GetVector("_EyebrowSizeBias");
			customFaceInfo.EyebrowSizeBias_X = vector.x;
			customFaceInfo.EyebrowSizeBias_Y = vector.y;
			customFaceInfo.EyebrowSizeBias_Z = vector.z;
			customFaceInfo.EyebrowSizeBias_W = vector.w;
			Vector3 vector2 = faceMat.GetVector("_EyebrowScaleRotator");
			customFaceInfo.EyebrowScaleRotator_X = vector2.x;
			customFaceInfo.EyebrowScaleRotator_Y = vector2.y;
			customFaceInfo.EyebrowScaleRotator_Z = vector2.z;
			customFaceInfo.EyelidTopColorTint_W = faceMat.GetVector("_EyelidTopColorTint").w;
			Vector2 vector3 = faceMat.GetVector("_EyebrowColorLevel");
			customFaceInfo.EyebrowColorLevel_X = vector3.x;
			customFaceInfo.EyebrowColorLevel_Y = vector3.y;
			Color color = faceMat.GetColor("_EyebrowBottomColor");
			customFaceInfo.color_R = color.r;
			customFaceInfo.color_G = color.g;
			customFaceInfo.color_B = color.b;
			if (faceMat.GetTexture("_EyelinerMask") != null && faceMat.GetTexture("_EyelinerMask").name.Split("_").Length != 0)
			{
				customFaceInfo.Eyeliner = int.Parse(faceMat.GetTexture("_EyelinerMask").name.Split("_")[0]);
			}
			vector = faceMat.GetVector("_EyelinerSizeBias");
			customFaceInfo.EyelinerSizeBias_X = vector.x;
			customFaceInfo.EyelinerSizeBias_Y = vector.y;
			customFaceInfo.EyelinerSizeBias_Z = vector.z;
			customFaceInfo.EyelinerSizeBias_W = vector.w;
			if (faceMat.GetTexture("_EyeshadowMap") != null && faceMat.GetTexture("_EyeshadowMap").name.Split("_").Length != 0)
			{
				customFaceInfo.Eyeshadow = int.Parse(faceMat.GetTexture("_EyeshadowMap").name.Split("_")[0]);
			}
			vector = faceMat.GetVector("_EyeshadowSizeBias");
			customFaceInfo.EyeshadowSizeBias_X = vector.x;
			customFaceInfo.EyeshadowSizeBias_Y = vector.y;
			customFaceInfo.EyeshadowSizeBias_Z = vector.z;
			customFaceInfo.EyeshadowSizeBias_W = vector.w;
			vector = faceMat.GetVector("_EyeshadowColorTint");
			customFaceInfo.EyeshadowColorTint_X = vector.x;
			customFaceInfo.EyeshadowColorTint_Y = vector.y;
			customFaceInfo.EyeshadowColorTint_Z = vector.z;
			customFaceInfo.EyeshadowColorTint_W = vector.w;
			if (faceMat.GetTexture("_LipsMask") != null && faceMat.GetTexture("_LipsMask").name.Split("_").Length != 0)
			{
				customFaceInfo.Lips = int.Parse(faceMat.GetTexture("_LipsMask").name.Split("_")[0]);
			}
			vector = faceMat.GetVector("_LipsSizeBias");
			customFaceInfo.LipsSizeBias_X = vector.x;
			customFaceInfo.LipsSizeBias_Y = vector.y;
			customFaceInfo.LipsSizeBias_Z = vector.z;
			customFaceInfo.LipsSizeBias_W = vector.w;
			vector = faceMat.GetVector("_LipsColorTint");
			customFaceInfo.LipsColorTint_X = vector.x;
			customFaceInfo.LipsColorTint_Y = vector.y;
			customFaceInfo.LipsColorTint_Z = vector.z;
			customFaceInfo.LipsColorTint_W = vector.w;
			if (faceMat.GetTexture("_MainTex") != null && faceMat.GetTexture("_MainTex").name.Split("_").Length != 0)
			{
				customFaceInfo.Face = int.Parse(faceMat.GetTexture("_MainTex").name.Split("_")[0]);
			}
			if (faceMat.GetTexture("_TattooMap") != null && faceMat.GetTexture("_TattooMap").name.Split("_").Length != 0)
			{
				customFaceInfo.TattooMap = int.Parse(faceMat.GetTexture("_TattooMap").name.Split("_")[0]);
			}
			vector2 = faceMat.GetVector("_TattooScaleRotator");
			customFaceInfo.TattooScaleRotator_X = vector2.x;
			customFaceInfo.TattooScaleRotator_Y = vector2.y;
			customFaceInfo.TattooScaleRotator_Z = vector2.z;
			vector = faceMat.GetVector("_TattooSizeBias");
			customFaceInfo.TattooSizeBias_X = vector.x;
			customFaceInfo.TattooSizeBias_Y = vector.y;
			customFaceInfo.TattooSizeBias_Z = vector.z;
			customFaceInfo.TattooSizeBias_W = vector.w;
			vector = faceMat.GetVector("_TattooColorTint");
			customFaceInfo.TattooColorTint_X = vector.x;
			customFaceInfo.TattooColorTint_Y = vector.y;
			customFaceInfo.TattooColorTint_Z = vector.z;
			customFaceInfo.TattooColorTint_W = vector.w;
			color = faceMat.GetColor("_MainColor");
			customFaceInfo.MainColor_R = color.r;
			customFaceInfo.MainColor_G = color.g;
			customFaceInfo.MainColor_B = color.b;
			customFaceInfo.LobeMix = faceMat.GetFloat("Vector1_7EF5CC46");
		}
		if (bodyMat != null)
		{
			Color color = bodyMat.GetColor("_MainColor");
			customFaceInfo.MainColor_R = color.r;
			customFaceInfo.MainColor_G = color.g;
			customFaceInfo.MainColor_B = color.b;
			customFaceInfo.LobeMix = bodyMat.GetFloat("Vector1_7EF5CC46");
		}
		if (eyeMat != null)
		{
			if (eyeMat.GetTexture("_IrisColor") != null && eyeMat.GetTexture("_IrisColor") != null && eyeMat.GetTexture("_IrisColor").name.Split("_").Length != 0)
			{
				customFaceInfo.Eye_lris = int.Parse(eyeMat.GetTexture("_IrisColor").name.Split("_")[0]);
			}
			customFaceInfo.IrisUVRadius = eyeMat.GetFloat("_IrisUVRadius");
			customFaceInfo.PupilScale = eyeMat.GetFloat("_PupilScale");
			customFaceInfo.IrisBrightness = eyeMat.GetFloat("_IrisBrightness");
		}
		List<Material> list = m_MeshComponent.LoadHairMat();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null && list[i].GetTexture("_BaseTex") != null && list[i].GetTexture("_BaseTex").name.Split("_").Length != 0)
				{
					customFaceInfo.hairColor = int.Parse(list[i].GetTexture("_BaseTex").name.Split("_")[0]);
				}
			}
		}
		for (int j = 0; j < faceNodes.Count; j++)
		{
			CustomFaceNode customFaceNode = new CustomFaceNode();
			customFaceNode.faceNodeName = faceNodes[j].name.ToString();
			customFaceNode.faceNodeType = faceNodesType[j];
			customFaceNode.faceParam = faceParams[j];
			customFaceInfo.faceNodes.Add(customFaceNode);
		}
		if (m_PlayerEntity.m_PlayerPrototype.sex == 8 && customFaceInfo.Face == 8 && customFaceInfo.TattooMap == 1)
		{
			customFaceInfo.Face = 1;
			customFaceInfo.TattooMap = 8;
		}
		return customFaceInfo;
	}

	public static void ReplaceTexture(Material mat, string name, string texturePath, GoPrefabAssetObjectRef objRef)
	{
		Texture texture = ResourceManager.Instance.GetTexture(texturePath);
		if (!(texture == null))
		{
			Texture texture2 = mat.GetTexture(name);
			mat.SetTexture(name, texture);
			if (texture != texture2)
			{
				objRef?.Swap(texture2, texture);
			}
		}
	}

	public void SetFaceInfoByZhuangRong(CustomFaceInfo _info)
	{
		string text = "";
		if (m_PlayerEntity.m_PlayerPrototype.sex == 4)
		{
			text = "man";
		}
		else if (m_PlayerEntity.m_PlayerPrototype.sex == 8)
		{
			text = "woman";
		}
		m_MeshComponent.LoadHairByPlayer(_info.hairId);
		GoPrefabAssetObjectRef objRef = null;
		if (faceMat != null)
		{
			ReplaceTexture(faceMat, "_EyelidMap", $"MakeUp/{text}_Eyelid/{_info.eyelid}_{text}_Eyeliner", objRef);
			ReplaceTexture(faceMat, "_EyebrowMask", $"MakeUp/{text}_Eyebrow/{_info.Eye_Brow}_{text}_Eyebrow", objRef);
			faceMat.SetVector("_EyebrowSizeBias", new Vector4(_info.EyebrowSizeBias_X, _info.EyebrowSizeBias_Y, _info.EyebrowSizeBias_Z, _info.EyebrowSizeBias_W));
			faceMat.SetVector("_EyebrowScaleRotator", new Vector3(_info.EyebrowScaleRotator_X, _info.EyebrowScaleRotator_Y, _info.EyebrowScaleRotator_Z));
			faceMat.SetVector("_EyelidTopColorTint", new Vector4(0f, 0f, 0f, _info.EyelidTopColorTint_W));
			faceMat.SetVector("_EyebrowColorLevel", new Vector2(_info.EyebrowColorLevel_X, _info.EyebrowColorLevel_Y));
			faceMat.SetColor("_EyebrowBottomColor", new Color(_info.color_R, _info.color_G, _info.color_B));
			ReplaceTexture(faceMat, "_EyelinerMask", $"MakeUp/{text}_Eyeliner/{_info.Eyeliner}_{text}_Eyeliner", objRef);
			faceMat.SetVector("_EyelinerSizeBias", new Vector4(_info.EyelinerSizeBias_X, _info.EyelinerSizeBias_Y, _info.EyelinerSizeBias_Z, _info.EyelinerSizeBias_W));
			ReplaceTexture(faceMat, "_EyeshadowMap", $"MakeUp/{text}_Eyeshadow/{_info.Eyeshadow}_{text}_Eyeshadow", objRef);
			faceMat.SetVector("_EyeshadowSizeBias", new Vector4(_info.EyeshadowSizeBias_X, _info.EyeshadowSizeBias_Y, _info.EyeshadowSizeBias_Z, _info.EyeshadowSizeBias_W));
			faceMat.SetVector("_EyeshadowColorTint", new Vector4(_info.EyeshadowColorTint_X, _info.EyeshadowColorTint_Y, _info.EyeshadowColorTint_Z, _info.EyeshadowColorTint_W));
			ReplaceTexture(faceMat, "_LipsMask", $"MakeUp/{text}_lips/{_info.Lips}_{text}_Lips", objRef);
			faceMat.SetVector("_LipsSizeBias", new Vector4(_info.LipsSizeBias_X, _info.LipsSizeBias_Y, _info.LipsSizeBias_Z, _info.LipsSizeBias_W));
			faceMat.SetVector("_LipsColorTint", new Vector4(_info.LipsColorTint_X, _info.LipsColorTint_Y, _info.LipsColorTint_Z, _info.LipsColorTint_W));
			ReplaceTexture(faceMat, "_MainTex", $"MakeUp/{text}_Tattoo/{_info.Face}_{text}_Tattoo", objRef);
			ReplaceTexture(faceMat, "_TattooMap", $"MakeUp/{text}_Tattoo/{_info.TattooMap}_{text}_Tattoo", objRef);
			faceMat.SetVector("_TattooScaleRotator", new Vector3(_info.TattooScaleRotator_X, _info.TattooScaleRotator_Y, _info.TattooScaleRotator_Z));
			faceMat.SetVector("_TattooSizeBias", new Vector4(_info.TattooSizeBias_X, _info.TattooSizeBias_Y, _info.TattooSizeBias_Z, _info.TattooSizeBias_W));
			faceMat.SetVector("_TattooColorTint", new Vector4(_info.TattooColorTint_X, _info.TattooColorTint_Y, _info.TattooColorTint_Z, _info.TattooColorTint_W));
			faceMat.SetColor("_MainColor", new Color(_info.MainColor_R, _info.MainColor_G, _info.MainColor_B));
			faceMat.SetFloat("Vector1_7EF5CC46", _info.LobeMix);
		}
		if (bodyMat != null)
		{
			bodyMat.SetColor("_MainColor", new Color(_info.MainColor_R, _info.MainColor_G, _info.MainColor_B));
			bodyMat.SetFloat("Vector1_7EF5CC46", _info.LobeMix);
		}
		if (eyeMat != null)
		{
			ReplaceTexture(eyeMat, "_IrisColor", $"MakeUp/Eye_lris/{_info.Eye_lris}_Eye_lris", objRef);
			eyeMat.SetFloat("_IrisUVRadius", _info.IrisUVRadius);
			eyeMat.SetFloat("_PupilScale", _info.PupilScale);
			eyeMat.SetFloat("_IrisBrightness", _info.IrisBrightness);
		}
		if (string.IsNullOrEmpty(m_MeshComponent.GetHairAssetName()))
		{
			return;
		}
		List<Material> list = m_MeshComponent.LoadHairMat();
		GoPrefabAssetObjectRef objRef2 = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				ReplaceTexture(list[i], "_BaseTex", $"MakeUp/zhujue_hair/{_info.hairColor}_hair", objRef2);
			}
		}
	}

	private void ClearList()
	{
		faceParams.Clear();
	}

	public override void SetPosition(Vector3 pos, bool findFhy = true, bool savePos = false, bool filterHigher = true)
	{
		m_CharacterController.enabled = false;
		base.SetPosition(pos, findFhy);
		m_CharacterController.enabled = true;
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir.m_DistanceSqr2Player >= 400f)
			{
				break;
			}
			if (dir is NpcController npcController && Vector3.Distance(pos, npcController.Position) >= 10f && npcController.m_NpcEntity.m_Following && WorldManager.Instance.IsPlayer(npcController.m_NpcEntity.m_FollowNpcId))
			{
				npcController.SetPosition(pos, findFhy: false, savePos: true);
			}
		}
	}

	public override bool UpdateMeshShow()
	{
		return false;
	}

	public void InitFromEntity(PlayerEntity playerEntity)
	{
		playerEntity.m_Controller = this;
		m_MeshComponent.SetObjectActive(playerEntity.isActive);
		playerEntity.m_itemStorage.InitCurSavedEquipItem();
		if (playerEntity.m_bTelePos)
		{
			SetPosition(playerEntity.savePos, findFhy: false);
			base.Rotation = Quaternion.Euler(base.Rotation.eulerAngles.x, playerEntity.saveAngleY, base.Rotation.eulerAngles.z);
		}
	}

	public void SetCameraFollow(bool revertDistance = true)
	{
		if (CameraControllerNew.Instance == null || WorldManager.Instance.m_CurMapinfo.type == 3)
		{
			return;
		}
		CameraControllerNew.Instance.InitFromTarget(base.transform);
		CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Follow);
		if (!AppGame.Instance.m_bNewGameLoad)
		{
			CameraControllerNew.Instance.RotateToLookNpcPos(base.Position + base.transform.forward * 5f);
			if (revertDistance)
			{
				CameraControllerNew.Instance?.RevertToCustomDistance();
				WorldManager.Instance.m_PlayerVMFreeCamera?.RevertToCustomScale();
			}
		}
		CameraControllerNew.Instance?.LockCameraRotateYAndDistance(islock: false);
	}

	public void EnterHSLJ()
	{
		AppGame.Instance.m_LockCameraView = false;
		CameraControllerNew.Instance?.LockCameraRotateY(isLock: true);
		CameraControllerNew.Instance.RotateToLookNpcPos(base.Position + base.transform.forward * 5f);
		CameraControllerNew.Instance.SetDistance(10f);
		m_AllowPlayerAction = false;
		m_bBanMoveByScript = true;
		isEnterHSLJ = true;
		base.gameObject.SetActivate(active: false);
	}

	public void ExitHSLJ()
	{
		AppGame.Instance.m_LockCameraView = GameSaving.Instance.m_LockCameraView;
		CameraControllerNew.Instance?.LockCameraRotateY(isLock: false);
		m_AllowPlayerAction = true;
		m_bBanMoveByScript = false;
		isEnterHSLJ = false;
		base.gameObject.SetActivate(active: true);
	}

	public void ShowChoosedEffect(long guid, bool display, bool force)
	{
		m_ChoosedTargetId = guid;
		if (m_ChoosedRingObj == null)
		{
			GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/sfx_choosed_ring.prefab");
			m_ChoosedRingObj = UnityEngine.Object.Instantiate(prefabMix);
			m_ChoosedRingObj.transform.parent = base.gameObject.transform;
			if (!m_ChoosedRingObj.activeSelf)
			{
				m_ChoosedRingObj.SetActive(display);
			}
		}
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (!(unit == null))
		{
			NpcController npcController = unit as NpcController;
			if (display && npcController != null)
			{
				m_ChoosedRingObj.transform.parent = npcController.transform;
				m_ChoosedRingObj.transform.localPosition = new Vector3(0f, 0.15f, 0f);
				m_ChoosedRingObj.transform.localRotation = Quaternion.identity;
			}
			CapsuleCollider componentInChildren = npcController.GetComponentInChildren<CapsuleCollider>();
			if (componentInChildren != null)
			{
				m_ChoosedRingObj.transform.localScale = Vector3.one * (componentInChildren.radius + 0.3f) * 2f;
			}
			m_ChoosedRingObj.SetActive(display);
			ChoosedRingSFX component = m_ChoosedRingObj.GetComponent<ChoosedRingSFX>();
			if (component != null)
			{
				component.SetRingMaterial(0);
			}
		}
	}

	public void EnterDamageDunZhen(UnitController target, float dunZhenTime = 0f)
	{
		m_DamageDunZhenIE = StartCoroutine(EnterDamageDunZhenIE(target, dunZhenTime));
	}

	public IEnumerator EnterDamageDunZhenIE(UnitController target, float dunZhenTime)
	{
		AppGame.Instance.m_CinemachineCoreTimeScale = 1f;
		if (m_PlayerStateComponent.m_PlayerStateData == null)
		{
			m_PlayerStateComponent.m_PlayerStateData = ResourceManager.Instance.GetPrefabMix<PlayerStateData>("Prefab/PlayerStateData.asset");
		}
		float dunZhenAnimSpeed = m_PlayerStateComponent.m_PlayerStateData.m_DunZhenAnimSpeed;
		float time = m_PlayerStateComponent.m_PlayerStateData.m_DunZhenTime;
		float dunZhenCameraInpuseTimeScale = m_PlayerStateComponent.m_PlayerStateData.m_DunZhenCameraInpuseTimeScale;
		if (dunZhenTime != 0f)
		{
			time = dunZhenTime;
		}
		m_DunZhenTimeScale = dunZhenAnimSpeed;
		target.m_DunZhenTimeScale = dunZhenAnimSpeed;
		AppGame.Instance.m_CinemachineCoreTimeScale = dunZhenCameraInpuseTimeScale;
		m_AnimationComponent?.SetSpeed(dunZhenAnimSpeed);
		target.m_AnimationComponent?.SetSpeed(dunZhenAnimSpeed);
		if (m_nSpellSfx1 != -1)
		{
			EffectManager.Instance.GetEffectProxy(m_nSpellSfx1)?.SetSpeed(dunZhenAnimSpeed);
		}
		m_DunZhenTargets.Add(target);
		yield return new WaitForSecondsRealtime(time);
		m_DunZhenTimeScale = 1f;
		target.m_DunZhenTimeScale = 1f;
		m_AnimationComponent?.SetSpeed(1f);
		target.m_AnimationComponent?.SetSpeed(1f);
		if (m_nSpellSfx1 != -1)
		{
			EffectManager.Instance.GetEffectProxy(m_nSpellSfx1)?.SetSpeed(1f);
		}
		m_DunZhenTargets.Remove(target);
		m_DamageDunZhenIE = null;
		AppGame.Instance.m_CinemachineCoreTimeScale = 1f;
	}

	public void ForceExitDamageDunZhen()
	{
		if (m_DamageDunZhenIE == null)
		{
			return;
		}
		StopCoroutine(m_DamageDunZhenIE);
		m_DamageDunZhenIE = null;
		m_DunZhenTimeScale = 1f;
		m_AnimationComponent.SetSpeed(1f);
		foreach (UnitController dunZhenTarget in m_DunZhenTargets)
		{
			dunZhenTarget.m_DunZhenTimeScale = 1f;
			dunZhenTarget.m_AnimationComponent.SetSpeed(1f);
		}
		m_DunZhenTargets.Clear();
		if (m_nSpellSfx1 != -1)
		{
			EffectManager.Instance.GetEffectProxy(m_nSpellSfx1)?.SetSpeed(1f);
		}
	}

	public override void OnAnimatorMoveing(RootMotionRedirect rootMotionRedirect)
	{
		if (!((double)rootMotionRedirect.m_animator.deltaPosition.sqrMagnitude < 0.0001) && m_EnableRootMove)
		{
			Vector3 deltaPosition = rootMotionRedirect.m_animator.deltaPosition;
			deltaPosition += deltaPosition * m_RootMoveSpeed;
			if (m_PlayerStateComponent != null)
			{
				PlayerStateComponent.MoveState moveState = m_PlayerStateComponent.m_MoveState;
				if (moveState == PlayerStateComponent.MoveState.MS_DASH_FRONT || moveState == PlayerStateComponent.MoveState.MS_DASH_BACK || moveState == PlayerStateComponent.MoveState.MS_DASH_LEFT || moveState == PlayerStateComponent.MoveState.MS_DASH_RIGHT)
				{
					deltaPosition.y = 0f;
					// dash 水平位移倍率：2 倍速度配合 0.5 倍时长，总位移不变
					deltaPosition.x *= 2f;
					deltaPosition.z *= 2f;
				}
			}
			if (m_EnableRootMoveGravity)
			{
				deltaPosition -= new Vector3(0f, 9.81f * Time.deltaTime, 0f);
			}
			m_LastCollisionFlags = m_CharacterController.Move(deltaPosition);
			Instance.RefreshPosition();
		}
	}

	public override bool CanMove()
	{
		if (m_bBanMoveByScript || m_bEffectMove)
		{
			return false;
		}
		return !IsOutOfControl();
	}

	public NpcController GetTempInteractNpc()
	{
		return TempInteractNpc;
	}

	public void EnterRobState(NpcController controller)
	{
		StartCoroutine(RobCompareRoutine(controller, rob: true));
	}

	public void EnterCompareState(NpcController controller, bool anima = true, NpcInteract.QieCuo_Type fromType = NpcInteract.QieCuo_Type.Nomal)
	{
		WorldManager.Instance.m_PlayerEntity.SetCanBeWin();
		StartCoroutine(RobCompareRoutine(controller, rob: false, anima));
		compareTarget = controller;
		m_PlayerEntity.qiecuoFromType = fromType;
	}

	public void EnterTiaoZhanState(List<NpcController> conList)
	{
		StartCoroutine(TiaoZhanRoutine(conList));
	}

	private void CompareCheck()
	{
		if (compareTarget != null && Vector3.Distance(compareTarget.Position, base.Position) > 12f)
		{
			compareTarget.OnDead(this, pkResult: true);
			WorldManager.Instance.m_PlayerEntity.SetCanBeKill();
			compareTarget = null;
		}
	}

	private IEnumerator RobCompareRoutine(NpcController controller, bool rob, bool anima = true)
	{
		m_CanCastSpell = false;
		if (rob)
		{
			controller.EnterRobbed();
		}
		else
		{
			controller.EnterCompare();
		}
		yield return controller.m_AnimationComponent.IsFinishedCurAnim();
		if (rob)
		{
			controller.m_NpcEntity.SetCanBeKill();
			m_CanCastSpell = true;
			yield break;
		}
		LookAtTarget(controller);
		if (WayPointEventManager.Instance.IsSpecialQieCuoEventNpc(controller.guid))
		{
			controller.m_NpcEntity.SetCanBeKill();
		}
		else if (anima)
		{
			controller.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			SetHurtRecover("shaoxiang", 1f);
			if (CommonTipView.NoCreateInstance == null)
			{
				HintUILayer.Instance.PushForm("CommonTipView");
			}
			Instance.m_AllowPlayerAction = false;
			CommonTipView.Instance.Counter(delegate
			{
				controller.m_NpcEntity.SetCanBeWin();
				Instance.m_AllowPlayerAction = true;
			});
		}
		else
		{
			controller.m_NpcEntity.SetCanBeWin();
			Instance.m_AllowPlayerAction = true;
		}
		m_CanCastSpell = true;
	}

	private IEnumerator TiaoZhanRoutine(List<NpcController> conList)
	{
		m_CanCastSpell = false;
		foreach (NpcController con in conList)
		{
			con.EnterCompare(isTiaoZhan: true);
		}
		yield return conList[0].m_AnimationComponent.IsFinishedCurAnim();
		LookAtTarget(conList[0]);
		foreach (NpcController con2 in conList)
		{
			con2.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
		}
		m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
		SetHurtRecover("shaoxiang", 1f);
		if (CommonTipView.NoCreateInstance == null)
		{
			HintUILayer.Instance.PushForm("CommonTipView");
		}
		m_AllowPlayerAction = false;
		CommonTipView.Instance.Counter(delegate
		{
			foreach (NpcController con3 in conList)
			{
				con3.m_NpcEntity.SetCanBeWin();
			}
			m_AllowPlayerAction = true;
		});
	}

	private void RevengeByNpc()
	{
		if (Time.time - _RevengeByNpcTimer < 5f)
		{
			return;
		}
		_RevengeByNpcTimer = Time.time;
		PlayerEntity playerEntity = base.m_Entity as PlayerEntity;
		if (!playerEntity.RevengeState || playerEntity.Revenging || WorldManager.Instance.m_bEnterEditMode || WorldManager.Instance.m_bLoadingSceneMain || WorldManager.Instance.m_bLoadingScene || WayPointEventManager.Instance.wayPointEventGuidList.Contains(base.guid) || WorldManager.Instance.m_IsInJuQing)
		{
			return;
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if ((npcChatView != null && !npcChatView.IsClosed()) || !m_AllowPlayerAction || !canInteract || m_bBanMoveByScript || !m_CanCastSpell || WorldManager.Instance.m_IsConditionAnim)
		{
			return;
		}
		Form form = MainUILayer.Instance.TopForm();
		if (form != null && !form.IsClosed())
		{
			if (AppGame.Instance.m_MobileTest)
			{
				if (form.GetFormType() != FormType.FORM_TYPE_JOYSTICK)
				{
					return;
				}
			}
			else if (form.GetFormType() != FormType.FORM_TYPE_MAINVIEW)
			{
				return;
			}
		}
		if (IsInSightCombat())
		{
			if (revengerEntity == null)
			{
				long num = playerEntity.m_RobKillNpc[UnityEngine.Random.Range(0, playerEntity.RobCount())];
				List<long> positiveOrNegativeRealRelation = RelationShipManager.Instance.GetPositiveOrNegativeRealRelation(num, positive: true, dead: false, mbForRevenge: true);
				if (positiveOrNegativeRealRelation.Count <= 0)
				{
					playerEntity.m_RobKillNpc.Remove(num);
					RelationShipManager.Instance.RemoveNpcData(num);
					return;
				}
				long num2 = positiveOrNegativeRealRelation[UnityEngine.Random.Range(0, positiveOrNegativeRealRelation.Count)];
				revengerEntity = WorldManager.Instance.GetEntity(num2) as NpcEntity;
				if (revengerEntity != null)
				{
					if (Singleton<JailManager>.Instance.IsJailNpc(revengerEntity.guid))
					{
						return;
					}
					if (!MoveComponent.GetPositionOnNavMesh(Tools.GetForwardPostionWithinAngleDistance(this), out var hitPos, 1f))
					{
						revengerEntity = null;
						return;
					}
					revengerEntity.savePos = hitPos;
					playerEntity.Revenging = true;
				}
			}
			if (playerEntity.Revenging && revengerEntity != null)
			{
				StartCoroutine(WaitToRevenge());
			}
			return;
		}
		long num3 = playerEntity.m_RobKillNpc[UnityEngine.Random.Range(0, playerEntity.RobCount())];
		List<long> positiveOrNegativeRealRelation2 = RelationShipManager.Instance.GetPositiveOrNegativeRealRelation(num3, positive: true, dead: false, mbForRevenge: true);
		if (positiveOrNegativeRealRelation2.Count > 0)
		{
			long num4 = positiveOrNegativeRealRelation2[UnityEngine.Random.Range(0, positiveOrNegativeRealRelation2.Count)];
			if (num4 <= 0)
			{
				return;
			}
			revengerEntity = WorldManager.Instance.GetEntity(num4) as NpcEntity;
			if (revengerEntity == null || Singleton<JailManager>.Instance.IsJailNpc(revengerEntity.guid))
			{
				return;
			}
			NpcController revengerController = WorldManager.Instance.GetUnit(num4) as NpcController;
			if (revengerController != null)
			{
				if (UnityEngine.Random.Range(0, 10000) <= 3000)
				{
					revengerEntity.m_CanRevenge = true;
					playerEntity.Revenging = true;
					revengerController.m_MoveComponent.AutoFindWay(Tools.GetForwardPostionWithinAngleDistance(this), 0.5f, 1.5f, delegate
					{
						revengerController.EnterRevenge();
					});
				}
			}
			else if (UnityEngine.Random.Range(0, 10000) <= 1500)
			{
				if (MoveComponent.GetPositionOnNavMesh(Tools.GetForwardPostionWithinAngleDistance(this), out var hitPos2, 1f))
				{
					revengerEntity.savePos = hitPos2;
					revengerEntity.m_CanRevenge = true;
					playerEntity.Revenging = true;
					StartCoroutine(WaitToRevenge());
				}
				else
				{
					revengerEntity = null;
				}
			}
		}
		else
		{
			playerEntity.m_RobKillNpc.Remove(num3);
			RelationShipManager.Instance.RemoveNpcData(num3);
		}
	}

	private IEnumerator WaitToRevenge()
	{
		yield return new WaitForSeconds(5f);
		if (WorldManager.Instance.m_bEnterEditMode || WorldManager.Instance.m_bLoadingSceneMain || WorldManager.Instance.m_bLoadingScene || WayPointEventManager.Instance.wayPointEventGuidList.Contains(base.guid) || WorldManager.Instance.m_IsInJuQing)
		{
			yield break;
		}
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if ((npcChatView != null && !npcChatView.IsClosed()) || !m_AllowPlayerAction || !canInteract || m_bBanMoveByScript || !m_CanCastSpell || WorldManager.Instance.m_IsConditionAnim)
		{
			yield break;
		}
		Form form = MainUILayer.Instance.TopForm();
		if (form != null && !form.IsClosed())
		{
			if (AppGame.Instance.m_MobileTest)
			{
				if (form.GetFormType() != FormType.FORM_TYPE_JOYSTICK)
				{
					yield break;
				}
			}
			else if (form.GetFormType() != FormType.FORM_TYPE_MAINVIEW)
			{
				yield break;
			}
		}
		if (revengerEntity != null && !Singleton<JailManager>.Instance.IsJailNpc(revengerEntity.guid))
		{
			revengerEntity.m_CanInteract = false;
			if (revengerEntity.m_UnitController != null)
			{
				(revengerEntity.m_Controller as NpcController).EnterRevenge();
			}
		}
	}

	private void AroundNpcUnitHeadState()
	{
		bool flag = false;
		int count = WorldManager.Instance.m_DirList.Count;
		m_AroundNpcUnitHeadStateFrameCount++;
		if (m_AroundNpcUnitHeadStateFrameCount >= 10)
		{
			m_AroundNpcUnitHeadStateFrameCount = 0;
		}
		for (int i = 0; i < count; i++)
		{
			if (i % 10 != m_AroundNpcUnitHeadStateFrameCount)
			{
				continue;
			}
			LocatableController locatableController = WorldManager.Instance.m_DirList[i];
			if (!(locatableController is NpcController))
			{
				continue;
			}
			NpcController npcController = locatableController as NpcController;
			if (npcController.m_UnitHead == null)
			{
				continue;
			}
			int npcAttribute = npcController.m_NpcEntity.m_NpcPrototype.npcAttribute;
			if (!npcController.m_NpcEntity.IsJiaoHuNpc())
			{
				continue;
			}
			if (npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH || npcController.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TREASURE_BOX)
			{
				npcController.m_UnitHead.ShowName(mbShow: false, forceShowName: false);
				npcController.m_UnitHead.SetHideHpBar(hideHpbar: true);
				continue;
			}
			float a = 10f;
			if (npcController.m_NpcEntity != null && npcController.m_NpcEntity.m_NpcFight != null)
			{
				a = npcController.m_NpcEntity.m_NpcFight.WarnRangeFront + 5f;
			}
			a = Mathf.Max(a, NpcController.nameremovedis);
			if (npcController.m_DistanceSqr2Player > a * a)
			{
				npcController.m_UnitHead.ShowName(mbShow: false, forceShowName: false);
				npcController.m_UnitHead.SetHideHpBar(hideHpbar: true);
				if (MonoSingleton<UpdateBossHP>.Instance.guid == npcController.guid)
				{
					MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
				}
			}
			else if (CanAttack(npcController))
			{
				if (npcController.m_DistanceSqr2Player <= a * a)
				{
					if ((npcAttribute & 0x10) != 0)
					{
						if (!flag)
						{
							flag = true;
							MonoSingleton<UpdateBossHP>.Instance.SetBoss(npcController.guid);
						}
						npcController.m_UnitHead.ShowName(mbShow: true, forceShowName: false);
						npcController.m_UnitHead.SetHideHpBar(hideHpbar: true);
					}
					else
					{
						npcController.m_UnitHead.ShowName(mbShow: true, forceShowName: false);
						npcController.m_UnitHead.SetHideHpBar(hideHpbar: false);
						if (MonoSingleton<UpdateBossHP>.Instance.guid == npcController.guid)
						{
							MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
						}
					}
				}
				else
				{
					npcController.m_UnitHead.ShowName(mbShow: false, forceShowName: false);
					npcController.m_UnitHead.SetHideHpBar(hideHpbar: true);
					if (MonoSingleton<UpdateBossHP>.Instance.guid == npcController.guid)
					{
						MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
					}
				}
			}
			else if (!npcController.m_Entity.m_bDead)
			{
				bool mbShow = npcController.m_DistanceSqr2Player < (float)(NpcController.nameremovedis * NpcController.nameremovedis);
				npcController.m_UnitHead.ShowName(mbShow, forceShowName: false);
				npcController.m_UnitHead.SetHideHpBar(hideHpbar: true);
				if (MonoSingleton<UpdateBossHP>.Instance.guid == npcController.guid)
				{
					MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
				}
			}
		}
	}

	private void PlayerAutoChatArount()
	{
		if (m_PlayerAutoChatArountCheckTime > 0f)
		{
			m_PlayerAutoChatArountCheckTime -= Time.deltaTime;
			return;
		}
		m_PlayerAutoChatArountCheckTime = 1f;
		NpcAutoChatView npcAutoChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_AUTO_CHAT) as NpcAutoChatView;
		if (npcAutoChatView != null)
		{
			return;
		}
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			NpcController npcController = dir as NpcController;
			if (npcController == null || npcController.m_NpcEntity.isPlayerTemplate)
			{
				continue;
			}
			if (npcController.m_DistanceSqr2Player > 100f)
			{
				break;
			}
			if (!Tools.IsInScreen(dir.m_DelayPosition))
			{
				continue;
			}
			if (Dialoguelist.mTemplateListCameraTarget.TryGetValue(npcController.guid, out var value) && value.Count > 0)
			{
				foreach (Dialoguelist item in value)
				{
					if (item.chattype == 8)
					{
						Dialoguelist firstDialoguelist = Dialoguelist.GetFirstDialoguelist(item, value);
						AnswerConditions[] talkAutoDisableCondition = Dialoguelist.GetTalkAutoDisableCondition(firstDialoguelist);
						if ((talkAutoDisableCondition == null || !AnswerViewNew.IsMatchMultCondition(talkAutoDisableCondition, null)) && Tools.IsStrAvailable(Dialoguelist.GetTalkAutoCondition(firstDialoguelist)) && AnswerViewNew.IsMatchMultCondition(Dialoguelist.GetTalkAutoCondition(firstDialoguelist), 0))
						{
							npcAutoChatView = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_NPC_AUTO_CHAT, "NpcAutoChatView") as NpcAutoChatView;
							npcAutoChatView.ShowAutoDialog(firstDialoguelist.id);
							break;
						}
					}
				}
				if (npcAutoChatView != null)
				{
					break;
				}
			}
			if (npcController.m_NpcEntity.m_EntrustManager != null)
			{
				npcController.m_NpcEntity.m_EntrustManager.ForceRefreshGuDing();
			}
		}
	}

	private void DoWaitFirstJiaoHu()
	{
		if (WorldManager.Instance?.GetEntity(2025L) != null)
		{
			RoleInteract roleInteract = MainUILayer.Instance.TopForm() as RoleInteract;
			if (roleInteract != null)
			{
				roleInteract.OnInit(null, RoleInteract.Instance.GetNpcInteracts(2025L));
				roleInteract.DisableInteract();
			}
		}
		m_WaitFirstJiaoHu = false;
	}

	public void HideMesh()
	{
		Tools.FindChildRecursive(Instance.transform, "Mesh").SetActivate(active: false);
	}

	public void ShowMesh()
	{
		Tools.FindChildRecursive(Instance.transform, "Mesh").SetActivate(active: true);
	}

	private void Handle_NST_XUANSHANGBANG(NpcEntity npcEntity)
	{
		if (npcEntity != null)
		{
			if (MenPaiPaiBie.m_MenPaiPaiBieDic.ContainsKey(npcEntity.sectid) && WorldManager.Instance.m_PlayerEntity.GetMenPai() != null && WorldManager.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId == npcEntity.sectid)
			{
				(MainUILayer.Instance.FindOrElsePushForm("PaiBieXuanShangView") as PaiBieXuanShangView).SetData(npcEntity.guid, npcEntity.sectid);
			}
			else
			{
				(MainUILayer.Instance.FindOrElsePushForm("XuanShangBangView") as XuanShangBangView).RefreshXuanShangBang(npcEntity.guid);
			}
		}
	}

	public void SetShiZhuangShiChuan(ShangChengPrototype shangChengPrototype)
	{
		IsInShiChuan = true;
		switch (shangChengPrototype.type)
		{
		case 1:
			m_ShiChuan_Weapon = shangChengPrototype;
			LoadShiZhuangOfWeapon(shangChengPrototype);
			break;
		case 2:
			if (shangChengPrototype.subtype == 50)
			{
				m_ShiChuan_Hair = shangChengPrototype;
				LoadShiZhuangOfHair(shangChengPrototype);
			}
			else if (shangChengPrototype.subtype == 51)
			{
				m_ShiChuan_Body = shangChengPrototype;
				LoadShiZhuangOfBody(shangChengPrototype);
			}
			break;
		case 3:
			m_ShiChuan_ZuoQi = shangChengPrototype;
			break;
		case 4:
			break;
		}
	}

	public void ClearShiZhuangShiChuan()
	{
		if (m_ShiChuan_Weapon != null)
		{
			m_ShiChuan_Weapon = null;
			ResetWeaponAppearance();
		}
		if (m_ShiChuan_Hair != null)
		{
			m_ShiChuan_Hair = null;
			ResetHairAppearance();
		}
		if (m_ShiChuan_Body != null)
		{
			m_ShiChuan_Body = null;
			ResetBodyAppearance();
		}
		IsInShiChuan = false;
	}

	public void ResetWeaponAppearance()
	{
		for (int i = 0; i < 12; i++)
		{
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i);
			if (item != null && item.GetEquip() != null && item.GetEquip().partTypeId == 1)
			{
				Item transformItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetTransformItem(item);
				if (transformItem != null)
				{
					item = transformItem;
				}
				m_MeshComponent.LoadWeapon(item.GetItemPro().GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine), item.GetEquip().dummyPoint);
				m_FashionComponent.SetWeaponAttach((uint)item.GetEquip().attachment, delegate(GameObject obj)
				{
					UnityHelper.SetPlayerLayer(obj);
				}, "BingQifushou_bone001");
			}
		}
	}

	public void ResetHairAppearance()
	{
		Instance.m_MeshComponent.LoadHair(0u);
	}

	public void ResetHeadAppearance()
	{
		Instance.m_MeshComponent.LoadHead(0u);
	}

	public void ResetBodyAppearance()
	{
		if (base.m_Entity is PlayerEntity { m_PlayerPrototype: not null } playerEntity)
		{
			Instance.m_MeshComponent.LoadMesh((uint)playerEntity.m_PlayerPrototype.clothesId);
		}
	}

	public void ResetBodyAppearanceNew(bool clear = false)
	{
		ConfigMesh();
		StartCoroutine(WaitRefreshFaceInfo(clear));
	}

	public void ApplyShiZhuang()
	{
		IsInShiChuan = false;
		ShangChengYuLanInfo playerEquipedShiZhuangInfo = Singleton<ShangChengManager>.Instance.m_PlayerEquipedShiZhuangInfo;
		if (playerEquipedShiZhuangInfo.weaponShangChengId > 0)
		{
			Item equipedWeapon = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipedWeapon();
			ShangChengPrototype infoById = ShangChengPrototype.GetInfoById(playerEquipedShiZhuangInfo.weaponShangChengId);
			if (infoById != null && equipedWeapon != null && equipedWeapon.GetEquip() != null && equipedWeapon.GetEquip().subTypeId + 1 == infoById.subtype)
			{
				LoadShiZhuangOfWeapon(infoById);
			}
		}
		else
		{
			ResetWeaponAppearance();
		}
		if (playerEquipedShiZhuangInfo.toufaShangChengId > 0)
		{
			ShangChengPrototype infoById2 = ShangChengPrototype.GetInfoById(playerEquipedShiZhuangInfo.toufaShangChengId);
			LoadShiZhuangOfHair(infoById2);
		}
		else
		{
			ResetHairAppearance();
		}
		if (playerEquipedShiZhuangInfo.shentiShangChengId > 0)
		{
			ShangChengPrototype infoById3 = ShangChengPrototype.GetInfoById(playerEquipedShiZhuangInfo.shentiShangChengId);
			LoadShiZhuangOfBody(infoById3);
		}
		else
		{
			ResetBodyAppearance();
		}
	}

	public void ApplyShiZhuangFromItemEquip(Item item)
	{
		NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(int.Parse(item.GetItemPro().miscvalue1));
		if (npcPrototypeBase != null)
		{
			uint hair = (uint)NpcPrototypeBase.GetHair(npcPrototypeBase.id);
			uint head = (uint)NpcPrototypeBase.GetHead(npcPrototypeBase.id);
			uint modelid = (uint)npcPrototypeBase.modelid;
			m_PlayerEntity.modelClothesId = npcPrototypeBase.modelid;
			Instance.m_MeshComponent.LoadHair(hair);
			Instance.m_MeshComponent.LoadHead(head);
			Instance.m_MeshComponent.LoadMesh(modelid);
			StartCoroutine(WaitRefreshFaceInfo());
		}
	}

	public IEnumerator WaitRefreshFaceInfo(bool clearPos = false)
	{
		if (clearPos)
		{
			WorldManager.Instance.m_PlayerEntity.m_BaseFaceInfoDir.Clear();
			WorldManager.Instance.m_PlayerEntity.m_CurFaceInfoDir.Clear();
			initPostions.Clear();
			initScales.Clear();
			initRatations.Clear();
		}
		GetMat();
		while (!CheckWaitRefreshInfo())
		{
			GetMat();
			yield return null;
		}
		SetFaceInfo();
		m_MeshComponent.RefreshWeapon();
	}

	public void ApplyShiZhuangFromItemEquipFromShangCheng(Item item)
	{
		Instance.ApplyShiZhuangFromItemEquip(item);
		ItemPrototype itemPro = item.GetItemPro();
		Instance.m_PlayerEntity.modelClothesId = int.Parse(itemPro.miscvalue1);
	}

	public void ClearShiZhuangFromItemEquip()
	{
		ResetHairAppearance();
		ResetHeadAppearance();
		ResetBodyAppearance();
		AppGame.Instance.WaitFrameDo(10, delegate
		{
			m_AfterImageEffectsComponent.RefreshSkinnedMeshRenderers();
			SetFaceInfo();
			m_MeshComponent.RefreshWeapon();
		});
	}

	private void LoadShiZhuangOfHair(ShangChengPrototype shangChengPrototype)
	{
		if (shangChengPrototype != null)
		{
			int value = shangChengPrototype.value1;
			Instance.m_MeshComponent.LoadHair((uint)value);
		}
	}

	private void LoadShiZhuangOfHead(ShangChengPrototype shangChengPrototype)
	{
		if (shangChengPrototype != null)
		{
			int value = shangChengPrototype.value1;
			Instance.m_MeshComponent.LoadHead((uint)value);
		}
	}

	private void LoadShiZhuangOfBody(ShangChengPrototype shangChengPrototype)
	{
		if (shangChengPrototype != null)
		{
			int value = shangChengPrototype.value1;
			Instance.m_MeshComponent.LoadMesh((uint)value);
		}
	}

	private void LoadShiZhuangOfWeapon(ShangChengPrototype shangChengPrototype)
	{
		if (shangChengPrototype != null)
		{
			int value = shangChengPrototype.value1;
			string valueStr = shangChengPrototype.valueStr1;
			Instance.m_MeshComponent.LoadWeapon((uint)value, valueStr);
			LoadShiZhuangOfWeaponAttach(shangChengPrototype);
		}
	}

	private void LoadShiZhuangOfWeaponAttach(ShangChengPrototype shangChengPrototype)
	{
		int value = shangChengPrototype.value2;
		string valueStr = shangChengPrototype.valueStr2;
		Instance.m_FashionComponent.SetWeaponAttach((uint)value, LoadShiZhuangOfWeaponAttachComplete, valueStr);
	}

	private void LoadShiZhuangOfWeaponAttachComplete(UnityEngine.Object obj)
	{
		UnityHelper.SetPlayerLayer(obj as GameObject);
	}

	public override bool IsQiMa()
	{
		if (m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_RUN || m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_MA_IDLE)
		{
			return true;
		}
		return false;
	}

	public void EnterTalk()
	{
		CameraControllerNew.Instance._CinemachineVirtualCamera.enabled = true;
	}

	public void LeaveTalk()
	{
		WorldManager.Instance.m_PlayerEntity.m_EnterChat = false;
		talkCamera.SetActivate(active: false);
		talkCamera.SetActivate(active: false);
	}

	public void HideTalk()
	{
		talkCamera.SetActivate(active: false);
	}

	public void UpdateBuKuaiZhuiSha(bool isForce = false)
	{
		if (!isForce)
		{
			if (Time.time - m_LastDaoDeTime >= 300f)
			{
				m_LastDaoDeTime = Time.time;
				m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.DaoDe);
				_ = 100;
			}
			if (Time.time - m_LastBuKuaiZhuiShaTimeCheck < 300f)
			{
				return;
			}
			m_LastBuKuaiZhuiShaTimeCheck = Time.time;
			if (m_PlayerEntity.m_IsInBuKuaiZhuiSha || WorldManager.Instance.m_PlayerEntity.m_BuKuaiNpcIds.Count > 0)
			{
				StartCoroutine(CheckIsInBuKuaiZhuiSha());
				return;
			}
			if (Time.time - m_LastBuKuaiZhuiShaTime < 300f)
			{
				return;
			}
		}
		if (WorldManager.Instance.m_IsInJuQing || Tools.HasOtherViewOpen())
		{
			return;
		}
		float num = 0f;
		int removeItemCount = 0;
		int attriResult = m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.DaoDe);
		List<BuKuaiInfo> list = new List<BuKuaiInfo>();
		if (attriResult >= 60 && attriResult <= 70)
		{
			num = 0.1f;
			removeItemCount = 1;
			foreach (int item in new List<int> { 55300, 55301, 55302, 55303 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item,
					count = 1,
					level = 3
				});
			}
		}
		if (attriResult >= 50 && attriResult <= 59)
		{
			num = 0.2f;
			removeItemCount = 2;
			foreach (int item2 in new List<int> { 55304, 55305, 55306, 55307 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item2,
					count = 1,
					level = 5
				});
			}
		}
		if (attriResult >= 40 && attriResult <= 49)
		{
			num = 0.3f;
			removeItemCount = 4;
			foreach (int item3 in new List<int> { 55308, 55309, 55310, 55311 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item3,
					count = 1,
					level = 7
				});
			}
		}
		if (attriResult >= 30 && attriResult <= 39)
		{
			num = 0.4f;
			removeItemCount = 8;
			foreach (int item4 in new List<int> { 55312, 55313, 55314, 55315 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item4,
					count = 1,
					level = 8
				});
			}
		}
		if (attriResult >= 20 && attriResult <= 29)
		{
			num = 0.5f;
			removeItemCount = 10;
			foreach (int item5 in new List<int> { 55316, 55317, 55318, 55319 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item5,
					count = 1,
					level = 9
				});
			}
		}
		if (attriResult >= 10 && attriResult <= 19)
		{
			num = 0.5f;
			removeItemCount = 10;
			foreach (int item6 in new List<int> { 55320, 55321, 55322, 55323 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item6,
					count = 1,
					level = 10
				});
			}
		}
		if (attriResult >= 5 && attriResult <= 9)
		{
			num = 0.8f;
			removeItemCount = 15;
			foreach (int item7 in new List<int> { 55324, 55325, 55326, 55327 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item7,
					count = 1,
					level = 11
				});
			}
		}
		if (attriResult <= 4)
		{
			num = 1f;
			removeItemCount = 20;
			foreach (int item8 in new List<int> { 55328, 55329, 55330, 55331 })
			{
				list.Add(new BuKuaiInfo
				{
					templateId = item8,
					count = 1,
					level = 12
				});
			}
		}
		if (num != 0f)
		{
			m_LastBuKuaiZhuiShaTime = Time.time;
			StartCoroutine(StartBuKuaiZhuiShaIE(num, removeItemCount, list));
		}
	}

	private IEnumerator StartBuKuaiZhuiShaIE(float removeMoneyRate, int removeItemCount, List<BuKuaiInfo> buKuaiInfos)
	{
		m_IsStartBuKuaiZhuiShaIE = true;
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		foreach (long buKuaiNpcId in playerEntity.m_BuKuaiNpcIds)
		{
			if (WorldManager.Instance.GetEntity(buKuaiNpcId) is NpcEntity npcEntity)
			{
				WorldManager.Instance.RemoveEntity(npcEntity.guid);
			}
			yield return null;
		}
		playerEntity.m_BuKuaiNpcIds.Clear();
		yield return null;
		Vector3 playerpos = playerEntity.m_UnitController.Position;
		int jsq = 0;
		WayPoint nearestOne = null;
		foreach (KeyValuePair<long, WayPoint> mTemplate in WayPoint.mTemplateList)
		{
			WayPoint value = mTemplate.Value;
			if (nearestOne == null)
			{
				nearestOne = value;
			}
			else if (Vector3.Distance(playerpos, value.position) < Vector3.Distance(playerpos, nearestOne.position))
			{
				nearestOne = value;
			}
			jsq++;
			if (jsq >= 1000)
			{
				jsq = 0;
				yield return null;
			}
		}
		if (Vector3.Distance(playerpos, nearestOne.position) >= 15f)
		{
			m_IsStartBuKuaiZhuiShaIE = false;
			yield break;
		}
		yield return null;
		foreach (BuKuaiInfo buKuaiInfo in buKuaiInfos)
		{
			for (int i = 0; i < buKuaiInfo.count; i++)
			{
				Vector3 position = nearestOne.position;
				long realPointId = RandomNpcManager.Instance.SingleRefresh(400017L, needUpdateOnce: true, buKuaiInfo.templateId);
				List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(realPointId);
				for (int j = 0; j < npcGuidListRef?.Count; j++)
				{
					playerEntity.m_BuKuaiNpcIds.Add(npcGuidListRef[j].guid);
				}
				if (npcGuidListRef != null && npcGuidListRef.Count > 0 && WorldManager.Instance.GetEntity(npcGuidListRef[0].guid) is NpcEntity npcEntity2)
				{
					npcEntity2.InitRandomNpc((sbyte)buKuaiInfo.level);
					npcEntity2.m_JingJieGraphMgr.ActiveByGangLevel();
					npcEntity2.SetNpcCantBeAttack(withInit: true);
					npcEntity2.savePos = position;
					npcEntity2.m_NotChangeHaogan = true;
					if (npcEntity2.m_UnitController != null)
					{
						npcEntity2.m_UnitController.SetPosition(position);
					}
				}
				yield return null;
			}
		}
		yield return null;
		float loadTime = 0f;
		bool loadFail = false;
		while (true)
		{
			bool flag = true;
			foreach (long buKuaiNpcId2 in playerEntity.m_BuKuaiNpcIds)
			{
				if (!(WorldManager.Instance.GetEntity(buKuaiNpcId2) is NpcEntity npcEntity3))
				{
					loadFail = true;
					break;
				}
				if (npcEntity3.m_UnitController == null || npcEntity3.m_UnitController is NpcController { m_LoadBodyComplete: false })
				{
					flag = false;
				}
			}
			if (flag)
			{
				break;
			}
			loadTime += Time.deltaTime;
			yield return null;
			if (loadTime >= 20f)
			{
				loadFail = true;
				break;
			}
		}
		if (loadFail)
		{
			m_IsStartBuKuaiZhuiShaIE = false;
			yield break;
		}
		yield return null;
		float zuijiTime = 0f;
		bool timeOver = false;
		while (true)
		{
			if (zuijiTime >= 60f || WorldManager.Instance.m_IsInJuQing)
			{
				playerEntity.m_IsInBuKuaiZhuiSha = false;
				foreach (long buKuaiNpcId3 in playerEntity.m_BuKuaiNpcIds)
				{
					if (WorldManager.Instance.GetEntity(buKuaiNpcId3) is NpcEntity npcEntity4 && npcEntity4.m_UnitController != null && npcEntity4.m_UnitController.m_MoveComponent.ispathfinding)
					{
						npcEntity4.m_UnitController.StopMove();
					}
				}
				timeOver = true;
				break;
			}
			bool flag2 = true;
			foreach (long buKuaiNpcId4 in playerEntity.m_BuKuaiNpcIds)
			{
				if (WorldManager.Instance.GetEntity(buKuaiNpcId4) is NpcEntity npcEntity5 && npcEntity5.m_UnitController != null && Vector3.Distance(Instance.Position, npcEntity5.m_UnitController.Position) >= 5f)
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				break;
			}
			if (!flag2)
			{
				int num = 0;
				foreach (long buKuaiNpcId5 in playerEntity.m_BuKuaiNpcIds)
				{
					if (WorldManager.Instance.GetEntity(buKuaiNpcId5) is NpcEntity npcEntity6 && npcEntity6.m_UnitController != null && !npcEntity6.m_UnitController.m_MoveComponent.ispathfinding)
					{
						if (num == 0)
						{
							npcEntity6.m_UnitController.AutoFindWay(Instance.Position, 0.2f);
						}
						else
						{
							npcEntity6.m_UnitController.AutoFindWay(Instance.Position, 0.5f * (float)num);
						}
					}
					num++;
				}
			}
			zuijiTime += Time.deltaTime;
			yield return null;
		}
		if (timeOver)
		{
			m_IsStartBuKuaiZhuiShaIE = false;
			yield break;
		}
		NpcController firstNpc = null;
		while (firstNpc == null)
		{
			foreach (long buKuaiNpcId6 in playerEntity.m_BuKuaiNpcIds)
			{
				NpcEntity npcEntity7 = WorldManager.Instance.GetEntity(buKuaiNpcId6) as NpcEntity;
				firstNpc = npcEntity7.m_UnitController as NpcController;
				if (firstNpc != null)
				{
					break;
				}
			}
			yield return null;
		}
		Instance.m_AllowPlayerAction = false;
		Instance.m_bBanMoveByScript = true;
		Instance.m_CanCastSpell = false;
		Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		yield return null;
		AutomatScriptManager.Instance.ExeScript(5379L, firstNpc.m_NpcEntity, AutomatScript.ScriptType.ST_NONE);
		yield return null;
		while (AutomatScriptManager.Instance.IsExeScript(5379L, firstNpc.m_NpcEntity))
		{
			yield return null;
		}
		playerEntity.m_IsInBuKuaiZhuiSha = true;
		playerEntity.m_BuKuaiMoneyRate = removeMoneyRate;
		playerEntity.m_BuKuaiItemCount = removeItemCount;
		Instance.m_AllowPlayerAction = true;
		Instance.m_bBanMoveByScript = false;
		Instance.m_CanCastSpell = true;
		Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		m_IsStartBuKuaiZhuiShaIE = false;
	}

	public IEnumerator CheckIsInBuKuaiZhuiSha()
	{
		if (m_IsInCheckIsInBuKuaiZhuiSha || m_IsStartBuKuaiZhuiShaIE)
		{
			yield break;
		}
		m_IsInCheckIsInBuKuaiZhuiSha = true;
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (playerEntity.m_BuKuaiNpcIds.Count <= 0)
		{
			playerEntity.m_IsInBuKuaiZhuiSha = false;
			m_IsInCheckIsInBuKuaiZhuiSha = false;
			yield break;
		}
		bool haveBuKuaiZhuiSha = false;
		List<long> needRemoveIds = new List<long>();
		foreach (long buKuaiNpcId in playerEntity.m_BuKuaiNpcIds)
		{
			if (!(WorldManager.Instance.GetEntity(buKuaiNpcId) is NpcEntity npcEntity))
			{
				needRemoveIds.Add(buKuaiNpcId);
				continue;
			}
			if (npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_IsInCombat)
			{
				haveBuKuaiZhuiSha = true;
				break;
			}
			if (npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_MoveComponent.ispathfinding)
			{
				haveBuKuaiZhuiSha = true;
				break;
			}
			if (!(npcEntity.m_UnitController != null) || !AutomatScriptManager.Instance.IsExeScript(5379L, npcEntity))
			{
				continue;
			}
			haveBuKuaiZhuiSha = true;
			break;
		}
		yield return new WaitForSeconds(0.5f);
		if (needRemoveIds.Count > 0)
		{
			foreach (long item in needRemoveIds)
			{
				playerEntity.m_BuKuaiNpcIds.Remove(item);
			}
		}
		if (haveBuKuaiZhuiSha)
		{
			playerEntity.m_IsInBuKuaiZhuiSha = true;
		}
		else
		{
			playerEntity.m_IsInBuKuaiZhuiSha = false;
		}
		m_IsInCheckIsInBuKuaiZhuiSha = false;
	}

	private void BeiBuKuaiJiSha(bool isTouXiang = false)
	{
		StartCoroutine(BeiBuKuaiJiShaIE(isTouXiang));
	}

	private IEnumerator BeiBuKuaiJiShaIE(bool isTouXiang = false)
	{
		m_bBanMoveByScript = true;
		m_AllowPlayerAction = false;
		base.m_Entity.SetDead(isDead: true);
		m_AnimationComponent.BreakPrimAnm();
		m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_DEAD);
		yield return new WaitForSeconds(2f);
		BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
		blackScreenView.ShowBlackScreen();
		while (blackScreenView.m_IsInShowBlackScreen)
		{
			yield return null;
		}
		Recover10PercentHpMp(1f);
		Vector3 pos = new Vector3(939.3388f, 231.25009f, 390.8508f);
		SetPosition(pos);
		base.Rotation = Quaternion.Euler(0f, -7.061f, 0f);
		m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE);
		base.m_Entity.SetDead(isDead: false);
		yield return new WaitForSeconds(1f);
		while (MySceneManager.Instance.IsLoading())
		{
			yield return null;
		}
		SetPosition(pos);
		blackScreenView.HideBlackScreen();
		m_bBanMoveByScript = false;
		m_AllowPlayerAction = true;
		foreach (long buKuaiNpcId in m_PlayerEntity.m_BuKuaiNpcIds)
		{
			WorldManager.Instance.RemoveEntity(buKuaiNpcId);
		}
		m_PlayerEntity.m_BuKuaiNpcIds.Clear();
		int attriResult = m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		float num = m_PlayerEntity.m_BuKuaiMoneyRate;
		if (isTouXiang)
		{
			num /= 2f;
		}
		int num2 = Mathf.RoundToInt((float)attriResult * (1f - num));
		m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -num2);
		int buKuaiItemCount = m_PlayerEntity.m_BuKuaiItemCount;
		if (isTouXiang)
		{
			_ = buKuaiItemCount / 2;
		}
		int attriResult2 = m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.DaoDe);
		int change = 100 - attriResult2;
		m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, change);
	}

	public void StopBuKuaiJiSha()
	{
		WorldManager.Instance.m_PlayerEntity.m_IsInBuKuaiZhuiSha = false;
	}

	public void StopBuKuaiJiShaTouXiang()
	{
		WorldManager.Instance.m_PlayerEntity.m_IsInBuKuaiZhuiSha = false;
		BeiBuKuaiJiSha(isTouXiang: true);
	}

	public void StopBuKuaiJiSha_BianHongMing()
	{
		foreach (long buKuaiNpcId in m_PlayerEntity.m_BuKuaiNpcIds)
		{
			(WorldManager.Instance.GetEntity(buKuaiNpcId) as NpcEntity)?.SetCanBeKill();
		}
	}

	public void ShiQuWuPing()
	{
		List<LootItem> list = new List<LootItem>();
		foreach (LootItem item in WorldManager.Instance.m_LootItemDir)
		{
			if (item != null && item.m_DistanceSqr2Player <= 900f)
			{
				item.PickUp();
				list.Add(item);
			}
		}
		foreach (LootItem item2 in list)
		{
			WorldManager.Instance.m_LootItemDir.Remove(item2);
		}
	}

	public void ExitQianXingState()
	{
		if (IsQianXing)
		{
			m_PlayerStateComponent.ForceExitQianXingState();
		}
	}

	public override bool CanHideLayer()
	{
		return false;
	}
}
