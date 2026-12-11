using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato.Identity;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class NpcEntity : UnitEntity
{
	public long protoGuid;

	public long titleId;

	public int sectid;

	public int genreid;

	public int introduceid;

	private List<int> anqiLearntId;

	public volatile HOSTILE_COLOR m_nHostileColor;

	public WaitingForRedColor waitingForHostileColorChange;

	public float saveMovingSpeed;

	public STATE_ID saveMovingState;

	public Vector3 saveMovingPos = Vector3.zero;

	public string saveAnim = "";

	public float saveAnimSpeed = 1f;

	public Vector3 m_EnterFighgPos;

	public long m_XiulianDianSfxId = -1L;

	public string m_WoDianObjName = "";

	public long m_MineGetItemId;

	public UnitHeadQuestInfo m_UnitHeadQuestInfo = new UnitHeadQuestInfo();

	public int firstNameId;

	public string randomName = "";

	public sbyte jingjieGangLevel;

	public int shopType;

	public ItemStorage m_itemStorage;

	public SocialManager m_SocialManager;

	public AttriManager m_AttriManager;

	public JingMaiGraphMgr m_JingMaiGraphMgr;

	public JingMaiWuZhangManager m_JingMaiWuZhangManager;

	public JingMaiEditManager m_JingMaiEditManager;

	public GuanTongManager m_GuanTongManager;

	public JingJieGraphMgr m_JingJieGraphMgr;

	public MiJiMgr m_MiJiMgr;

	public SpellManager m_SpellManager;

	public LianZhaoGraphMgr m_LianZhaoGraphMgr;

	public WordEntryManager m_WordEntryManager;

	public QingGongGraphMgr m_QingGongGraphMgr;

	public StuntManager m_StuntManager;

	public EntrustManager m_EntrustManager;

	[MemoryInclude(false)]
	public NpcPrototype m_NpcPrototype;

	[MemoryInclude(false)]
	public NpcPrototypeBase m_NpcPrototypeBase;

	[MemoryInclude(false)]
	public NpcChongWuPrototype m_NpcChongWuPrototype;

	[MemoryInclude(false)]
	public NpcFight m_NpcFight;

	protected List<long> m_KeepRunScript;

	public long targetOfRandomNpc;

	public VirtualEvent targetOfRandomVirtualEvent;

	public int m_AttackCount;

	protected List<int> m_TalentList;

	protected List<long> m_Recipes;

	protected List<int> m_Mystiques;

	protected Dictionary<long, int> m_MystiqueUsePoint;

	protected List<long> m_InreactedIds;

	public long m_JailNpcId;

	public int m_JailValue;

	public Vector3 m_JailPos;

	public long m_FollowNpcId;

	private long _teamId;

	public ItemEquip.EQUIP_SUBTYPE weaponLimitType = ItemEquip.EQUIP_SUBTYPE.ES_NONE;

	protected Dictionary<long, int> m_NpcUsedItemCount;

	protected Dictionary<long, int> m_ShopItemPriceDir;

	public int m_SendMailTime;

	private bool needRefreshNpcItemSpecial;

	private int _DaZuoTime;

	public List<int> m_MenPaiTalentList;

	public double m_DaTiTime;

	public long m_curNpcTalkID;

	public long m_curXiaYunLuID;

	public int m_rdmFriendCount;

	public int m_rdmEnemyCount;

	public double enterGameTime;

	public int m_Type13IsJiaoHuGuo;

	public int m_LastSpellPianXiang = -1;

	public long biaoGroupId;

	public string m_CoverName;

	public int modelClothesId;

	private static readonly ProfilerMarker xxx2 = new ProfilerMarker("22222");

	private static readonly ProfilerMarker xxx = new ProfilerMarker("11111");

	private static readonly ProfilerMarker xxx1 = new ProfilerMarker("1");

	private static readonly ProfilerMarker xxx21 = new ProfilerMarker("2");

	private static readonly ProfilerMarker xxx22 = new ProfilerMarker("21");

	private static readonly ProfilerMarker m_CreateObject1 = new ProfilerMarker("InitComponent");

	private static readonly ProfilerMarker xxx111 = new ProfilerMarker("C1");

	private static readonly ProfilerMarker xxx222 = new ProfilerMarker("C2");

	private static readonly ProfilerMarker xxx333 = new ProfilerMarker("C3");

	private static readonly ProfilerMarker xxx444 = new ProfilerMarker("C4");

	private static readonly ProfilerMarker xxx555 = new ProfilerMarker("C5");

	private static readonly ProfilerMarker xxx666 = new ProfilerMarker("C6");

	private static readonly ProfilerMarker xxx777 = new ProfilerMarker("C7");

	private static readonly ProfilerMarker xxx888 = new ProfilerMarker("C8");

	private static readonly ProfilerMarker xxx999 = new ProfilerMarker("C9");

	private static readonly ProfilerMarker xxx1222 = new ProfilerMarker("C10");

	private static readonly ProfilerMarker xxx1223 = new ProfilerMarker("C11");

	private static readonly ProfilerMarker xxx1224 = new ProfilerMarker("C12");

	private static Dictionary<AttriType, int> npcAttri_Dir = new Dictionary<AttriType, int>();

	public float tmpZhanli;

	public List<int> m_ShuanMingBuffIds = new List<int>();

	public UnitController m_UnitController => m_Controller as UnitController;

	public bool m_bInitLoad
	{
		get
		{
			return GetFlag(NpcFlags.InitLoad);
		}
		set
		{
			SetFlag(NpcFlags.InitLoad, value);
		}
	}

	public bool m_bDead
	{
		get
		{
			return GetFlag(NpcFlags.Dead);
		}
		set
		{
			SetFlag(NpcFlags.Dead, value);
		}
	}

	public bool m_CanDead
	{
		get
		{
			return GetFlag(NpcFlags.CanDead);
		}
		set
		{
			SetFlag(NpcFlags.CanDead, value);
		}
	}

	public bool m_lockHp
	{
		get
		{
			return GetFlag(NpcFlags.LockHp);
		}
		set
		{
			SetFlag(NpcFlags.LockHp, value);
		}
	}

	public bool m_hideVictimSfx
	{
		get
		{
			return GetFlag(NpcFlags.HideVictimSfx);
		}
		set
		{
			SetFlag(NpcFlags.HideVictimSfx, value);
		}
	}

	public bool m_hideHpBarByScript
	{
		get
		{
			return GetFlag(NpcFlags.HideHpBarByScript);
		}
		set
		{
			SetFlag(NpcFlags.HideHpBarByScript, value);
		}
	}

	public bool m_ForceQingJiao
	{
		get
		{
			return GetFlag(NpcFlags.ForceQingJiao);
		}
		set
		{
			SetFlag(NpcFlags.ForceQingJiao, value);
		}
	}

	public bool m_ForceBiDou
	{
		get
		{
			return GetFlag(NpcFlags.ForceBiDou);
		}
		set
		{
			SetFlag(NpcFlags.ForceBiDou, value);
		}
	}

	public bool m_ForceZhiDian
	{
		get
		{
			return GetFlag(NpcFlags.ForceZhiDian);
		}
		set
		{
			SetFlag(NpcFlags.ForceZhiDian, value);
		}
	}

	public bool m_NeedSave
	{
		get
		{
			return GetFlag(NpcFlags.NeedSave);
		}
		set
		{
			SetFlag(NpcFlags.NeedSave, value);
		}
	}

	public bool ispathfinding
	{
		get
		{
			return GetFlag(NpcFlags.PathFinding);
		}
		set
		{
			SetFlag(NpcFlags.PathFinding, value);
		}
	}

	public bool isInTheInteract
	{
		get
		{
			return GetFlag(NpcFlags.InTheInteract);
		}
		set
		{
			SetFlag(NpcFlags.InTheInteract, value);
		}
	}

	public bool iskill
	{
		get
		{
			return GetFlag(NpcFlags.IsKill);
		}
		set
		{
			SetFlag(NpcFlags.IsKill, value);
		}
	}

	public bool m_CanInteract
	{
		get
		{
			return GetFlag(NpcFlags.CanInteract);
		}
		set
		{
			SetFlag(NpcFlags.CanInteract, value);
		}
	}

	public bool m_CompareWithPlayer
	{
		get
		{
			return GetFlag(NpcFlags.CompareWithPlayer);
		}
		set
		{
			SetFlag(NpcFlags.CompareWithPlayer, value);
		}
	}

	public bool m_TiaoZhanByPlayer
	{
		get
		{
			return GetFlag(NpcFlags.TiaoZhanByPlayer);
		}
		set
		{
			SetFlag(NpcFlags.TiaoZhanByPlayer, value);
		}
	}

	public bool m_RobbedByPlayer
	{
		get
		{
			return GetFlag(NpcFlags.RobbedByPlayer);
		}
		set
		{
			SetFlag(NpcFlags.RobbedByPlayer, value);
		}
	}

	public bool m_Revenge
	{
		get
		{
			return GetFlag(NpcFlags.Revenge);
		}
		set
		{
			SetFlag(NpcFlags.Revenge, value);
		}
	}

	public bool m_CanRevenge
	{
		get
		{
			return GetFlag(NpcFlags.CanRevenge);
		}
		set
		{
			SetFlag(NpcFlags.CanRevenge, value);
		}
	}

	public bool m_RevengeChangeHaogan
	{
		get
		{
			return GetFlag(NpcFlags.RevengeChangeHaogan);
		}
		set
		{
			SetFlag(NpcFlags.RevengeChangeHaogan, value);
		}
	}

	public bool m_IsWanZhongGongJiLe
	{
		get
		{
			return GetFlag(NpcFlags.IsWanZhongGongJiLe);
		}
		set
		{
			SetFlag(NpcFlags.IsWanZhongGongJiLe, value);
		}
	}

	public bool m_EnterChat
	{
		get
		{
			return GetFlag(NpcFlags.EnterChat);
		}
		set
		{
			SetFlag(NpcFlags.EnterChat, value);
		}
	}

	public bool m_haveMale
	{
		get
		{
			return GetFlag(NpcFlags.HaveMale);
		}
		set
		{
			SetFlag(NpcFlags.HaveMale, value);
		}
	}

	public bool m_haveShiTu
	{
		get
		{
			return GetFlag(NpcFlags.HaveShiTu);
		}
		set
		{
			SetFlag(NpcFlags.HaveShiTu, value);
		}
	}

	public bool m_MastCanQieCuo
	{
		get
		{
			return GetFlag(NpcFlags.MastCanQieCuo);
		}
		set
		{
			SetFlag(NpcFlags.MastCanQieCuo, value);
		}
	}

	public bool m_MastCanJueDou
	{
		get
		{
			return GetFlag(NpcFlags.MastCanJueDou);
		}
		set
		{
			SetFlag(NpcFlags.MastCanJueDou, value);
		}
	}

	public bool m_CannotJueDou
	{
		get
		{
			return GetFlag(NpcFlags.CannotJueDou);
		}
		set
		{
			SetFlag(NpcFlags.CannotJueDou, value);
		}
	}

	public bool mbCanJoinGrowDeadEvent
	{
		get
		{
			return GetFlag(NpcFlags.CanJoinGrowDeadEvent);
		}
		set
		{
			SetFlag(NpcFlags.CanJoinGrowDeadEvent, value);
		}
	}

	public bool m_NotChangeHaogan
	{
		get
		{
			return GetFlag(NpcFlags.NotChangeHaogan);
		}
		set
		{
			SetFlag(NpcFlags.NotChangeHaogan, value);
		}
	}

	public bool m_NotChangeDaode
	{
		get
		{
			return GetFlag(NpcFlags.NotChangeDaode);
		}
		set
		{
			SetFlag(NpcFlags.NotChangeDaode, value);
		}
	}

	public bool m_InitCantBeAttack
	{
		get
		{
			return GetFlag(NpcFlags.InitCantBeAttack);
		}
		set
		{
			SetFlag(NpcFlags.InitCantBeAttack, value);
		}
	}

	public bool m_NeedUpdateUnitheadMatk
	{
		get
		{
			return GetFlag(NpcFlags.NeedUpdateUnitheadMatk);
		}
		set
		{
			SetFlag(NpcFlags.NeedUpdateUnitheadMatk, value);
		}
	}

	public bool isTeamFlag
	{
		get
		{
			return GetFlag(NpcFlags.IsTeamFlag);
		}
		set
		{
			SetFlag(NpcFlags.IsTeamFlag, value);
		}
	}

	public bool isHSLJNpc
	{
		get
		{
			return GetFlag(NpcFlags.IsHSLJNpc);
		}
		set
		{
			SetFlag(NpcFlags.IsHSLJNpc, value);
		}
	}

	public bool isPlayerTemplate
	{
		get
		{
			return GetFlag(NpcFlags.IsPlayerTemplate);
		}
		set
		{
			SetFlag(NpcFlags.IsPlayerTemplate, value);
		}
	}

	public bool m_InitComponent
	{
		get
		{
			return GetFlag(NpcFlags.InitComponent);
		}
		set
		{
			SetFlag(NpcFlags.InitComponent, value);
		}
	}

	public bool m_IsZMDBNpc
	{
		get
		{
			return GetFlag(NpcFlags.IsZMDBNpc);
		}
		set
		{
			SetFlag(NpcFlags.IsZMDBNpc, value);
		}
	}

	public bool needRandomRefresh
	{
		get
		{
			return GetFlag(NpcFlags.NeedRandomRefresh);
		}
		set
		{
			SetFlag(NpcFlags.NeedRandomRefresh, value);
		}
	}

	public bool saveMoving
	{
		get
		{
			return GetFlag(NpcFlags.saveMoving);
		}
		set
		{
			SetFlag(NpcFlags.saveMoving, value);
		}
	}

	public bool m_Following
	{
		get
		{
			bool flag = GetFlag(NpcFlags.Following);
			if (!flag)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.ContainsKey(guid))
				{
					WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.Remove(guid);
					return flag;
				}
			}
			else if (!WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.ContainsKey(guid))
			{
				WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.Add(guid, 0);
			}
			return flag;
		}
		set
		{
			SetFlag(NpcFlags.Following, value);
			lock (WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir)
			{
				if (!value)
				{
					if (WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.ContainsKey(guid))
					{
						WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.Remove(guid);
					}
				}
				else if (!WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.ContainsKey(guid))
				{
					WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.Add(guid, 0);
				}
			}
		}
	}

	public long m_TeamId
	{
		get
		{
			if (_teamId != 0L)
			{
				return _teamId;
			}
			if (sectid != 0)
			{
				return TeamManager.Instance.GetTeamIdBySectId(sectid);
			}
			return 0L;
		}
		set
		{
			_teamId = value;
			if (TeamManager.Instance.IsPlayerTeamID(_teamId))
			{
				isTeamFlag = true;
			}
		}
	}

	public int m_DaZuoTime
	{
		get
		{
			return _DaZuoTime;
		}
		set
		{
			_DaZuoTime = value;
			if (DaZuoInfo.GetInfoById(guid).max - _DaZuoTime <= 0)
			{
				base.isActive = false;
				if (Singleton<XiangShi>.Instance != null)
				{
					Singleton<XiangShi>.Instance.DaZuoCompleted(guid);
				}
			}
		}
	}

	public string SectNameAll_NOS
	{
		get
		{
			if (guid == PlayerController.Instance.guid)
			{
				if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(this).m_MenPaiId != 0)
				{
					return Singleton<MenPaiManager>.Instance.GetNpcMenPai(this).m_MenPaiProptype.name;
				}
				return LocalString.WU;
			}
			string text;
			if (MenPai.GetInfoById(sectid) == null)
			{
				text = LocalString.unknown2;
			}
			else if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(this) == null)
			{
				text = MenPai.GetInfoById(sectid).name;
			}
			else
			{
				int menPaiId = Singleton<MenPaiManager>.Instance.GetNpcMenPai(this).m_MenPaiId;
				text = ((menPaiId == 0) ? MenPai.GetInfoById(sectid).name : MenPai.GetInfoById(menPaiId).name);
			}
			if (!Tools.IsStrAvailable(text) || text.Equals(LocalString.yanguoren))
			{
				return LocalString.yanguo;
			}
			return text;
		}
	}

	public string SectNameExpect0_NOS
	{
		get
		{
			if (sectid >= 0)
			{
				return SectNameAll_NOS;
			}
			return string.Empty;
		}
	}

	public string GenrePostName_NOS
	{
		get
		{
			if (sectid >= 0)
			{
				if (MenPaiRdm.GetInfoById(genreid) != null)
				{
					return Stringlang.GetStr(MenPaiRdm.GetInfoById(genreid).postStr);
				}
				return LocalString.unknown2;
			}
			return LocalString.unknown2;
		}
	}

	public string SectPostName_NOS => SectNameExpect0_NOS + GenrePostName_NOS;

	public string NpcIntroduce_NOS
	{
		get
		{
			if (introduceid <= 0)
			{
				return string.Empty;
			}
			return Stringlang.GetStr(introduceid);
		}
	}

	public bool IsMerchant_NOS => shopType > 0;

	public bool IsEntrustTarget
	{
		get
		{
			if (m_EntrustManager != null)
			{
				return m_EntrustManager.HaveEntrust;
			}
			return false;
		}
	}

	public int NpcGender()
	{
		if (m_NpcPrototype == null)
		{
			return 0;
		}
		return m_NpcPrototype.npcAttribute;
	}

	public List<long> GetRecipes()
	{
		return m_Recipes;
	}

	public List<long> GetInreactedIds()
	{
		return m_InreactedIds;
	}

	public bool AddInreactedIds(long id)
	{
		if (m_InreactedIds == null)
		{
			m_InreactedIds = new List<long>();
		}
		if (!m_InreactedIds.Contains(id))
		{
			m_InreactedIds.Add(id);
			return true;
		}
		return false;
	}

	public bool AddMystiques(int id)
	{
		if (m_Mystiques == null)
		{
			m_Mystiques = new List<int>();
		}
		if (!m_Mystiques.Contains(id))
		{
			m_Mystiques.Add(id);
			return true;
		}
		return false;
	}

	public bool RemoveMystiques(int id)
	{
		if (m_Mystiques == null)
		{
			return true;
		}
		if (m_Mystiques.Contains(id))
		{
			m_Mystiques.Remove(id);
			return true;
		}
		return false;
	}

	public bool AddKeepRunScript(long id)
	{
		if (m_KeepRunScript == null)
		{
			m_KeepRunScript = new List<long>();
		}
		if (!m_KeepRunScript.Contains(id))
		{
			m_KeepRunScript.Add(id);
			return true;
		}
		return false;
	}

	public List<long> GetKeepRunScript()
	{
		return m_KeepRunScript;
	}

	public List<int> GetMystiques()
	{
		return m_Mystiques;
	}

	public virtual bool IsMale()
	{
		NpcPrototypeBase npcPrototypeBase = m_NpcPrototypeBase;
		if (guid == 1)
		{
			npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(WorldManager.Instance.m_PlayerEntity.modelClothesId);
		}
		if (npcPrototypeBase == null)
		{
			return false;
		}
		return Tools.HasAttribute(npcPrototypeBase.type, 4);
	}

	public virtual bool IsFemale()
	{
		NpcPrototypeBase npcPrototypeBase = m_NpcPrototypeBase;
		if (guid == 1)
		{
			npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(WorldManager.Instance.m_PlayerEntity.modelClothesId);
		}
		if (npcPrototypeBase == null)
		{
			return false;
		}
		return Tools.HasAttribute(npcPrototypeBase.type, 8);
	}

	public virtual bool IsChild()
	{
		if (m_NpcPrototypeBase == null)
		{
			return false;
		}
		return Tools.HasAttribute(m_NpcPrototypeBase.type, 16);
	}

	public MenPaiEntity GetMenPai()
	{
		return Singleton<MenPaiManager>.Instance.GetNpcMenPai(this);
	}

	public bool IsBaiXingType()
	{
		return sectid >= 1000;
	}

	public bool IsHaveLiveType()
	{
		if (m_NpcPrototype == null)
		{
			return false;
		}
		return m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION;
	}

	private void InitFlag()
	{
		mbCanJoinGrowDeadEvent = true;
		needRandomRefresh = true;
		m_CanRevenge = true;
		m_RevengeChangeHaogan = true;
		m_CanInteract = true;
		m_CanDead = true;
	}

	public NpcEntity()
	{
		InitFlag();
	}

	~NpcEntity()
	{
	}

	public NpcEntity(long id, NpcPrototype npcProtoType)
	{
		InitFlag();
		guid = id;
		protoGuid = npcProtoType.id;
		m_NpcPrototype = npcProtoType;
		m_NpcChongWuPrototype = NpcChongWuPrototype.GetByNpcId(protoGuid);
	}

	public bool InitMenPai()
	{
		using (xxx2.Auto())
		{
			if (m_NpcPrototype.menpaiinfo != null && m_NpcPrototype.menpaiinfo.Length > 1)
			{
				sectid = (short)m_NpcPrototype.menpaiinfo[0];
				genreid = (short)m_NpcPrototype.menpaiinfo[1];
				return true;
			}
			return false;
		}
	}

	public virtual void Init(long id, NpcPrototype npcProtoType, bool notCreateRelationShip = false, bool notAddMenPai = false)
	{
		m_bInitLoad = true;
		enterGameTime = PlayerQuest.mainQuestTimeSecond;
		guid = id;
		protoGuid = npcProtoType.id;
		m_NpcPrototype = npcProtoType;
		m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcPrototype.baseId);
		base.mbSaveMapPos = IsRandomNpc();
		base.isActive = npcProtoType.isactive == 1;
		if (!base.isActive && activeByScript)
		{
			base.isActive = true;
		}
		titleId = m_NpcPrototype.titleId;
		m_EntityType = EntityType.P_NPC;
		introduceid = m_NpcPrototype.introduceId;
		if (!IsHumanOrAnimal() && !IsMuRenZhuang())
		{
			m_InitComponent = true;
			return;
		}
		saveAnim = m_NpcPrototype.defaultAnim;
		int[] sectGenreValue = m_NpcPrototype.sectGenreValue;
		if (sectGenreValue != null && !notAddMenPai)
		{
			sectid = (short)sectGenreValue[0];
			if (sectGenreValue.Length == 2)
			{
				genreid = sectGenreValue[1];
			}
		}
		bool flag = InitMenPai();
		NpcAttriDynamic info = NpcAttriDynamic.GetInfo(this);
		if (info != null)
		{
			jingjieGangLevel = info.attrrijingjie;
			if (IsNotRandomNpcRandomSpellAndNoNpcFight() && info.attrrijingjie == 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("魏琦锐，m_NpcPrototype.id:{0}这种NPC_ATTRI属性中含有8的Npc没有配置对应的境界", protoGuid);
			}
		}
		else if (IsNotRandomNpcRandomSpellAndNoNpcFight() && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("魏琦锐，m_NpcPrototype.id:{0}这种NPC_ATTRI属性中含有8的Npc没有配置对应的境界", protoGuid);
		}
		NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcPrototype.NpcSubType;
		using (xxx.Auto())
		{
			NpcPrototype.NPC_SUB_TYPE nPC_SUB_TYPE = npcSubType;
			if (nPC_SUB_TYPE != NpcPrototype.NPC_SUB_TYPE.NST_NPC && (uint)(nPC_SUB_TYPE - 200) > 1u && IsRandomNpc())
			{
				if (IsAnimal() && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("guid:{0},proguid:{1}配置的是动物，但是又错误配置成了随机Npc", guid, protoGuid);
				}
				using (xxx1.Auto())
				{
					if (sectid <= 0 && !notAddMenPai)
					{
						sectid = (short)((npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_MENPAI) ? MenPai.GetNpcRandomSect() : ((UnityEngine.Random.Range(1, 101) > 30) ? MenPai.GetNpcRandomSect() : 1004));
						if (sectid == 1 && Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("随机角色guid:{0},protoGuid:{1}的门派随到了“不夜京”，错误", guid, protoGuid);
						}
					}
					if (genreid == 0)
					{
						genreid = MenPaiRdm.GetRdmGenreID(sectid);
					}
					titleId = MenPaiRdm.GetRdmTitleId(genreid);
					jingjieGangLevel = (sbyte)MenPaiRdm.GetRdmJingjie(genreid);
				}
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = true;
				if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_MENPAI || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_WANJIA || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW)
				{
					using (xxx21.Auto())
					{
						string nameStr = NpcPrototype.GetNameStr(m_NpcPrototype.id);
						randomName = m_NpcPrototype.nameId.ToString();
						if (Tools.IsStrAvailable(nameStr) && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT)
						{
							flag2 = false;
						}
					}
				}
				if (m_NpcPrototype.baseId != 0 && m_NpcPrototypeBase != null)
				{
					flag3 = false;
				}
				if (flag3)
				{
					int num = NpcPrototypeBaseRandom.GetNpcRandomBaseId(sectid, jingjieGangLevel);
					if (num == -1)
					{
						num = 3061;
					}
					m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(num);
				}
				if (m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU)
				{
					flag4 = false;
				}
				if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT)
				{
					flag4 = false;
				}
				if (flag2)
				{
					if (IsMale())
					{
						firstNameId = RandomName.RandomNameStr(NpcProBaseType.NPBT_MALE, ref randomName);
					}
					else if (IsFemale())
					{
						firstNameId = RandomName.RandomNameStr(NpcProBaseType.NPBT_FEMAL, ref randomName);
					}
				}
				using (xxx22.Auto())
				{
					if (flag4 && !notCreateRelationShip && !isHSLJNpc)
					{
						RelationShipManager.Instance.InitRandomVirtualRelationShip(this, firstNameId);
						RelationShipManager.Instance.InitRandomRealRelationShip(this);
					}
				}
			}
		}
		introduceid = ((introduceid > 0) ? introduceid : MenPai.GetNpcRandomIntroduce(sectid));
		InitManager();
		if (flag)
		{
			InitComponent();
		}
		if (IsRandomNpc() && (m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_RANDOM_ORDER || npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT) && (m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_RANDOM || npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW) && m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU && !IsBaiXingType())
		{
			InitComponent();
			m_AttriManager.SetXiuWeiByJingjie();
			GrowManager.Instance.AddGrowInfo(this);
		}
		if (IsHumanOrAnimal() && !IsAnimal())
		{
			MenPaiRdm infoById = MenPaiRdm.GetInfoById(genreid);
			if (infoById != null && !notAddMenPai)
			{
				Singleton<MenPaiManager>.Instance.NpcJoinMenPai(guid, sectid, infoById.post);
			}
		}
		GetWeaponType();
	}

	public void InitComponent()
	{
		using (m_CreateObject1.Auto())
		{
			if (!m_InitComponent && m_NpcPrototype != null && isInitManager())
			{
				m_InitComponent = true;
				using (xxx111.Auto())
				{
					InitNpcStorage();
				}
				using (xxx222.Auto())
				{
					InitNpcBag();
				}
				using (xxx333.Auto())
				{
					InitNpcEquip();
				}
				using (xxx444.Auto())
				{
					InitNpcSpell();
				}
				using (xxx555.Auto())
				{
					InitNpcFight();
				}
				using (xxx666.Auto())
				{
					InitChongWuFightSpell();
				}
				using (xxx777.Auto())
				{
					InitNpcAtt();
				}
				using (xxx888.Auto())
				{
					InitNpcSpawnPointShenBing();
				}
				using (xxx999.Auto())
				{
					InitNpcStunt();
				}
				using (xxx1222.Auto())
				{
					InitNpcEntrust();
				}
				using (xxx1223.Auto())
				{
					InitNpcTalents();
				}
				using (xxx1224.Auto())
				{
					InitNpcMystique();
				}
				if (m_AttriManager != null)
				{
					m_AttriManager.ResetFieldFull();
				}
				if (IsRandomNpc())
				{
					needRandomRefresh = false;
				}
			}
		}
	}

	public virtual void DoAfterInitAction(bool fromRefreshManager = false)
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FuBen && fromRefreshManager && Singleton<FuBenManager>.Instance.GetNpcFuBen(guid) == null)
		{
			Singleton<FuBenManager>.Instance.OnNpcCreateFuBen(this);
		}
	}

	public void InitNpcSpell()
	{
		if (m_SpellManager == null)
		{
			return;
		}
		if (IsRandomNpc())
		{
			if (needRandomRefresh)
			{
				NpcSpellDynamic.InitNpcSpell(this);
			}
		}
		else
		{
			if (!IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				return;
			}
			NpcSpellDynamic.InitNpcSpell(this);
			if (!AppGame.Instance.debug)
			{
				return;
			}
			NpcFight npcFight = NpcFight.GetNpcFight(protoGuid);
			if (npcFight != null)
			{
				if (npcFight.spellContainer == null)
				{
					return;
				}
				int[] spellContainer = npcFight.spellContainer;
				NpcSpellContainer infoById = NpcSpellContainer.GetInfoById(spellContainer[UnityEngine.Random.Range(0, spellContainer.Length)]);
				if (infoById == null || infoById.spellIdList == null)
				{
					return;
				}
				for (int i = 0; i < infoById.spellIdList.Length; i++)
				{
					int num = infoById.spellIdList[i];
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
					if (spellProtype != null && spellProtype.taoluType != (int)m_SpellManager.curTaoluType)
					{
						DebugManager.ExDebugLogErrorFormat("角色proGuid:{0}的m_NpcFight.spellContainer中技能id:{1}套路与角色套路:{2}不符合", protoGuid, num, m_SpellManager.curTaoluType);
					}
				}
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("角色proGuid:{0}的m_NpcFight没有或者没配置m_NpcFight.spellContainer", protoGuid);
			}
		}
	}

	public void InitNpcFight()
	{
		if (m_SpellManager == null)
		{
			return;
		}
		m_NpcFight = NpcFight.GetNpcFight(protoGuid);
		if (m_NpcFight == null)
		{
			switch (m_SpellManager.curTaoluType)
			{
			case TAOLU_TYPE.TAOLU_JIAN:
				m_NpcFight = NpcFight.GetNpcFight(100L);
				break;
			case TAOLU_TYPE.TAOLU_DAO:
				m_NpcFight = NpcFight.GetNpcFight(101L);
				break;
			case TAOLU_TYPE.TAOLU_QIANG:
				m_NpcFight = NpcFight.GetNpcFight(102L);
				break;
			case TAOLU_TYPE.TAOLU_QUAN:
				m_NpcFight = NpcFight.GetNpcFight(103L);
				break;
			}
		}
	}

	public void InitChongWuFightSpell()
	{
		if (!IsChongWu() || m_SpellManager == null || m_NpcFight == null)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			List<long> npcSpell = NpcFight.GetNpcSpell(m_NpcFight, (SpellType)i);
			for (int j = 0; j < npcSpell.Count; j++)
			{
				m_SpellManager.EquipSpell((SpellType)i, m_SpellManager.curTaoluType, j, npcSpell[j]);
			}
		}
	}

	public ShengFenType GetShengFen()
	{
		ShengFenType shengFenType = ShengFenType.SFT_MIN;
		shengFenType = ((sectid <= 0) ? ShengFenType.SFT_MIN : ShengFenType.SFT_XIA);
		NpcInteract.mTemplateListOfKeyNpcId.TryGetValue(guid, out var value);
		bool flag = false;
		bool flag2 = false;
		if (value != null && value.Count != 0)
		{
			for (int i = 0; i < value.Count; i++)
			{
				NpcInteract.INTERACT_TYPE type = value[i].type;
				if (!flag && (type == NpcInteract.INTERACT_TYPE.IT_SHOP || type == NpcInteract.INTERACT_TYPE.IT_MENPAISHANGDIAN))
				{
					flag = true;
				}
				if (!flag2 && type >= NpcInteract.INTERACT_TYPE.IT_ELIXIR && type <= NpcInteract.INTERACT_TYPE.IT_COOK)
				{
					flag2 = true;
				}
			}
		}
		if (flag)
		{
			shengFenType = ShengFenType.SFT_SHANG;
		}
		if (flag2)
		{
			shengFenType = ShengFenType.SFT_JIANG;
		}
		int miscValue = m_NpcPrototype.miscValue;
		if (miscValue > 0)
		{
			shengFenType = (ShengFenType)miscValue;
		}
		return shengFenType;
	}

	public void InitNpcEntrust()
	{
		if (m_EntrustManager != null)
		{
			m_EntrustManager.Init();
		}
	}

	public void InitNpcStunt()
	{
		if (m_StuntManager == null || m_NpcPrototype == null)
		{
			return;
		}
		int[] stuntValue = m_NpcPrototype.stuntValue;
		if (stuntValue != null)
		{
			int[] array = stuntValue;
			foreach (int num in array)
			{
				m_StuntManager.AddStunt(num, showPop: false);
			}
		}
	}

	public void InitNpcSpawnPointShenBing()
	{
		if (IsRandomNpc() && (!IsRandomNpc() || needRandomRefresh) && spawnPointChild != null && spawnPointChild.m_SpawnPointEntity_NOS != null && spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype != null)
		{
			int shenBingId = spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointPrototype.shenBingId;
			if (shenBingId != 0)
			{
				m_itemStorage.CreateAndAddByItemId(shenBingId, 1);
			}
		}
	}

	public void InitNpcBag()
	{
		if (m_itemStorage == null || m_NpcPrototype == null || m_NpcPrototype.bagValue == 0L || (IsRandomNpc() && !needRandomRefresh))
		{
			return;
		}
		int num = 0;
		List<Loot_items> list = Loot_items.GetInfoByGroupID(m_NpcPrototype.bagValue);
		if (list == null)
		{
			return;
		}
		Tools.ShuffleList(ref list);
		foreach (Loot_items item in list)
		{
			if (item.lootItemid <= 0)
			{
				continue;
			}
			int amount = UnityEngine.Random.Range(item.countMin, item.countMax + 1);
			if (ItemPrototype.GetItemPrototype(item.lootItemid) == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("角色m_NpcPrototype.id:{0}背包初始化lootGroupId:{1}中表物品id:{2}的ItemPrototype==null", m_NpcPrototype.id, m_NpcPrototype.bagValue, item.lootItemid);
				}
			}
			else
			{
				m_itemStorage.CreateAndAddByItemId(item.lootItemid, amount);
				num++;
				if (num >= 10)
				{
					break;
				}
			}
		}
	}

	public void InitNpcEquip()
	{
		if (m_itemStorage == null || m_NpcPrototype == null || (IsRandomNpc() && !needRandomRefresh))
		{
			return;
		}
		NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcPrototype.NpcSubType;
		if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_DEMOLISH || npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat)
		{
			return;
		}
		int[] array = m_NpcPrototype.equipValue;
		if (array == null)
		{
			array = MenPaiRdm.GetRdmEquip(genreid);
		}
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == 0)
			{
				continue;
			}
			Item item = m_itemStorage.CreateAndAddByItemId(array[i], 1);
			if (item == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcPrototype:{0}的Equip字段中装备id\"{1}\"创建物品失败", m_NpcPrototype.id, array[i]);
				}
				continue;
			}
			item.CreateData();
			ItemEquip entry = ItemEquip.GetEntry(array[i]);
			if (entry == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NpcPrototype:{0}的Equip字段中装备id\"{1}\"在ItemEquip表中没有配置对应数据", m_NpcPrototype.id, array[i]);
				}
			}
			else
			{
				int equipSlotByPart = (int)ItemStorage.GetEquipSlotByPart(entry.partTypeId, (int)entry.subTypeId);
				m_itemStorage.EquipItem(item, bOn: true, equipSlotByPart, mbRemove: false, 0L);
			}
		}
		if (m_SpellManager == null)
		{
			return;
		}
		Item item2 = null;
		if (m_itemStorage != null)
		{
			item2 = m_itemStorage.GetItem(0);
		}
		if (item2 != null)
		{
			ItemEquip entry2 = ItemEquip.GetEntry(item2.GetItemPro().itemId);
			if (entry2 != null)
			{
				switch ((ItemEquip.EQUIP_SUBTYPE)entry2.subTypeId)
				{
				case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
					m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_JIAN;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
					m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_DAO;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
					m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QIANG;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
					m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QUAN;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
					m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_ANQI;
					break;
				case (ItemEquip.EQUIP_SUBTYPE)4:
					break;
				}
			}
		}
		else
		{
			m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QUAN;
		}
	}

	public void InitNpcTalents()
	{
		if (IsRandomNpc() && !needRandomRefresh)
		{
			return;
		}
		int[] array = m_NpcPrototype.talentValue;
		if (array == null)
		{
			array = MenPaiRdm.GetRdmTalent(genreid);
		}
		if (array == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		InitTalentlist();
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] != 0)
			{
				m_TalentList.Add(array[j]);
			}
		}
	}

	public void InitNpcMystique()
	{
		if (Mystique.mDefaultNpcMystique.TryGetValue(guid, out var value))
		{
			m_Mystiques = value;
		}
	}

	public List<int> GetNpcTalents()
	{
		return m_TalentList;
	}

	public void SetNpcTalnets(List<int> talentlist)
	{
		m_TalentList = talentlist;
	}

	public List<MenPaiTalent> GetNpcMenPaiTalents()
	{
		List<int> menPaiTalentList = m_MenPaiTalentList;
		if (menPaiTalentList != null && menPaiTalentList.Count == 0)
		{
			if (m_NpcPrototype != null && m_NpcPrototype.menpaitalentValue != null)
			{
				for (int i = 0; i < m_NpcPrototype.menpaitalentValue.Length; i++)
				{
					if (m_NpcPrototype.menpaitalentValue[i] != 0)
					{
						AddMenPaiTalent(m_NpcPrototype.menpaitalentValue[i]);
					}
				}
			}
			else
			{
				AddMenPaiTalentByJingJie();
			}
		}
		List<MenPaiTalent> list = new List<MenPaiTalent>();
		for (int j = 0; j < m_MenPaiTalentList?.Count; j++)
		{
			list.Add(MenPaiTalent.GetInfoByID(m_MenPaiTalentList[j]));
		}
		return list;
	}

	public void AddMenPaiTalent(int id)
	{
		string[] array = MenPaiTalentGroup.GetInfoByID(id).list.Split("|");
		int num = UnityEngine.Random.Range(0, array.Length);
		int.TryParse(array[num], out var result);
		if (m_MenPaiTalentList == null)
		{
			m_MenPaiTalentList = new List<int>();
		}
		m_MenPaiTalentList.Add(result);
	}

	public void AddMenPaiTalentByJingJie()
	{
		int num = 1;
		int num2 = 0;
		if (jingjieGangLevel <= 4)
		{
			num = UnityEngine.Random.Range(0, 3);
			num2 = 2;
		}
		else if (jingjieGangLevel <= 8)
		{
			num = UnityEngine.Random.Range(1, 4);
			num2 = 3;
		}
		else
		{
			num = UnityEngine.Random.Range(2, 4);
			num2 = 4;
		}
		for (int i = 0; i < num; i++)
		{
			List<MenPaiTalentGroup> listByGroup = MenPaiTalentGroup.GetListByGroup(UnityEngine.Random.Range(0, num2 + 1));
			AddMenPaiTalent(listByGroup[UnityEngine.Random.Range(0, listByGroup.Count)].id);
		}
	}

	public void InitNpcStorage()
	{
		if (m_itemStorage == null)
		{
			return;
		}
		if (IsRandomNpc())
		{
			if (!needRandomRefresh)
			{
				return;
			}
			m_itemStorage.CreateRandomNpcItems();
			if (!Singleton<BuYeJingManager>.Instance.NeedAddAuctionRobQuestItem(guid, out var itemList))
			{
				return;
			}
			foreach (Item item in itemList)
			{
				m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, 1).CreateData(item);
				Singleton<BuYeJingManager>.Instance.OnAuctionRobQuestItemCreate(guid, item.m_pProtoId);
			}
			Singleton<BuYeJingManager>.Instance.OnAuctionRobQuestItemAddFinish(guid);
		}
		else
		{
			int maxCount = 10;
			int normalZhongLeiCount = 0;
			int specialZhongLeiCount = 0;
			if (ItemPrototype.mTemplateListRandomSpecial.ContainsKey(protoGuid))
			{
				m_itemStorage.CreateRandomNpcItems(ItemPrototype.mTemplateListRandomSpecial[protoGuid], ref maxCount, ref normalZhongLeiCount, ref specialZhongLeiCount, isFromSepcial: true);
			}
		}
	}

	public void RefreshExtralAttr(bool isAdd)
	{
		Dictionary<short, int> dictionary = new Dictionary<short, int>();
		foreach (KeyValuePair<AttriType, int> item in NpcAttriDynamic.GetExtralValueDir(NpcAttriDynamic.GetInfo(this), this))
		{
			if (dictionary.ContainsKey((short)item.Key))
			{
				dictionary[(short)item.Key] += item.Value;
			}
			else
			{
				dictionary.Add((short)item.Key, item.Value);
			}
		}
		int num = (isAdd ? 1 : (-1));
		foreach (KeyValuePair<short, int> item2 in dictionary)
		{
			m_AttriManager.ModAttriField((AttriType)item2.Key, num * item2.Value, mbShowMsg: false, -1, -1, checkTeJi: false, calGainConsume: false, mbIgnorePingJing: true, mbSetDirty: false);
		}
	}

	public void ChangeAttriEnterHSLJ(bool isAdd)
	{
		Dictionary<short, int> dictionary = new Dictionary<short, int>();
		KeyValuePair[] extral = NpcAttriDynamicExtralJingYingBossTemplete.GetExtral(2, jingjieGangLevel);
		KeyValuePair[] extral2 = NpcAttriDynamicExtralJingYingBossTemplete.GetExtral(3, jingjieGangLevel);
		if (extral2 != null)
		{
			KeyValuePair[] array = extral2;
			foreach (KeyValuePair keyValuePair in array)
			{
				int num = (isAdd ? keyValuePair.value : (-keyValuePair.value));
				if (dictionary.ContainsKey((short)keyValuePair.key))
				{
					dictionary[(short)keyValuePair.key] += num;
				}
				else
				{
					dictionary.Add((short)keyValuePair.key, num);
				}
			}
			if (extral != null)
			{
				array = extral;
				foreach (KeyValuePair keyValuePair2 in array)
				{
					int num2 = (isAdd ? (-keyValuePair2.value) : keyValuePair2.value);
					if (dictionary.ContainsKey((short)keyValuePair2.key))
					{
						dictionary[(short)keyValuePair2.key] += num2;
					}
					else
					{
						dictionary.Add((short)keyValuePair2.key, num2);
					}
				}
			}
		}
		foreach (KeyValuePair<short, int> item in dictionary)
		{
			m_AttriManager.ModAttriField((AttriType)item.Key, item.Value, mbShowMsg: false, -1, -1, checkTeJi: false, calGainConsume: false, mbIgnorePingJing: true, mbSetDirty: false);
		}
		m_AttriManager.SetDirty();
	}

	public void ChangeAttriByTeam(bool isAdd)
	{
		npcAttri_Dir.Clear();
		KeyValuePair[] array = null;
		if (NpcAttriDynamic.GetInfoSpecial(this) == null)
		{
			array = NpcAttriDynamicExtralJingYingBossTemplete.GetExtralValueDir(this, isCheckTeam: false);
		}
		KeyValuePair[] extral = NpcAttriDynamicExtralJingYingBossTemplete.GetExtral(2, jingjieGangLevel);
		if (extral != null)
		{
			KeyValuePair[] array2 = extral;
			foreach (KeyValuePair keyValuePair in array2)
			{
				int num = (isAdd ? keyValuePair.value : (-keyValuePair.value));
				if (npcAttri_Dir.ContainsKey((AttriType)keyValuePair.key))
				{
					npcAttri_Dir[(AttriType)keyValuePair.key] += num;
				}
				else
				{
					npcAttri_Dir.Add((AttriType)keyValuePair.key, num);
				}
			}
			if (array != null)
			{
				array2 = array;
				foreach (KeyValuePair keyValuePair2 in array2)
				{
					int num2 = (isAdd ? (-keyValuePair2.value) : keyValuePair2.value);
					if (npcAttri_Dir.ContainsKey((AttriType)keyValuePair2.key))
					{
						npcAttri_Dir[(AttriType)keyValuePair2.key] += num2;
					}
					else
					{
						npcAttri_Dir.Add((AttriType)keyValuePair2.key, num2);
					}
				}
			}
		}
		foreach (KeyValuePair<AttriType, int> item in npcAttri_Dir)
		{
			m_AttriManager.ModAttriField(item.Key, item.Value, mbShowMsg: false, -1, -1, checkTeJi: false, calGainConsume: false, mbIgnorePingJing: true, mbSetDirty: false);
		}
		m_AttriManager.SetDirty();
	}

	public void InitNpcAtt()
	{
		if (m_AttriManager == null || (IsRandomNpc() && !needRandomRefresh))
		{
			return;
		}
		m_AttriManager.Clear();
		npcAttri_Dir.Clear();
		if (m_NpcPrototype == null || m_NpcPrototypeBase == null)
		{
			return;
		}
		int[] formulaBaseAttri = m_NpcPrototypeBase.formulaBaseAttri;
		if (formulaBaseAttri != null)
		{
			for (int i = 0; i < formulaBaseAttri.Length; i++)
			{
				npcAttri_Dir = FormulaBaseAttri.GetAttriDicByGroupId(formulaBaseAttri[i], byChance: false, null, IsNormalNpc(), mbOrder: false, npcAttri_Dir);
				if (IsRandomNpc() && (!npcAttri_Dir.ContainsKey(AttriType.JingliMax) || npcAttri_Dir[AttriType.JingliMax] == 0) && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("guid:{0},m_NpcPrototypeId:{1},NpcPrototypeBaseId:{2},prfomulaBaseID:{3}的精力最大值为0", guid, m_NpcPrototype.id, m_NpcPrototypeBase.id, formulaBaseAttri[i]);
				}
			}
		}
		NpcAttriDynamic info = NpcAttriDynamic.GetInfo(this);
		if (info != null)
		{
			if (m_JingJieGraphMgr != null)
			{
				m_JingJieGraphMgr.ActiveByGangLevel(info.attrrijingjie, mbInit: true);
			}
			if (m_JingMaiGraphMgr != null)
			{
				NpcAttriDynamic.JingMailData jingmaiNormal = info.jingmaiNormal;
				if (jingmaiNormal != null)
				{
					switch (jingmaiNormal.jingmaiType)
					{
					case NpcAttriDynamic.JingMaiDataType.RandomJingMaiTiao:
						m_JingMaiGraphMgr.ForceActiveJingMaiTiaoRandomCount(jingmaiNormal.jingmaiValue[0], mbInit: true);
						break;
					case NpcAttriDynamic.JingMaiDataType.JingMaiTiao:
					{
						int[] jingmaiValue = jingmaiNormal.jingmaiValue;
						foreach (int graphGroupId in jingmaiValue)
						{
							m_JingMaiGraphMgr.ForceActiveJingMaiTiao(graphGroupId, mbInit: true);
						}
						break;
					}
					case NpcAttriDynamic.JingMaiDataType.JingMaiNode:
					{
						int[] jingmaiValue = jingmaiNormal.jingmaiValue;
						for (int j = 0; j < jingmaiValue.Length; j++)
						{
							JingMai_node infoById = JingMai_node.GetInfoById(jingmaiValue[j]);
							if (infoById != null)
							{
								m_JingMaiGraphMgr.UpGradeNode(infoById.group, bForceUpdate: true, mbInit: true, 0L);
							}
						}
						break;
					}
					}
				}
				NpcAttriDynamic.JingMailData jingmaiWuZang = info.jingmaiWuZang;
				if (jingmaiWuZang != null)
				{
					switch (jingmaiWuZang.jingmaiType)
					{
					case NpcAttriDynamic.JingMaiDataType.RandomJingMaiTiao:
						m_JingMaiGraphMgr.ForceActiveWuZangTiaoRandomCount(jingmaiWuZang.jingmaiValue[0], mbInit: true);
						break;
					case NpcAttriDynamic.JingMaiDataType.JingMaiTiao:
					{
						int[] jingmaiValue = jingmaiWuZang.jingmaiValue;
						foreach (int graphGroupId2 in jingmaiValue)
						{
							m_JingMaiGraphMgr.ForceActiveWuZangTiao(graphGroupId2, mbInit: true);
						}
						break;
					}
					case NpcAttriDynamic.JingMaiDataType.JingMaiNode:
					{
						int[] jingmaiValue = jingmaiWuZang.jingmaiValue;
						for (int j = 0; j < jingmaiValue.Length; j++)
						{
							JingMai_node infoById2 = JingMai_node.GetInfoById(jingmaiValue[j]);
							if (infoById2 != null)
							{
								m_JingMaiGraphMgr.UpGradeNode(infoById2.group, bForceUpdate: true, mbInit: true, 0L);
							}
						}
						break;
					}
					}
				}
			}
			foreach (KeyValuePair<AttriType, int> item in NpcAttriDynamic.GetExtralValueDir(info, this))
			{
				if (npcAttri_Dir.ContainsKey(item.Key))
				{
					npcAttri_Dir[item.Key] += item.Value;
				}
				else
				{
					npcAttri_Dir.Add(item.Key, item.Value);
				}
			}
		}
		if (NpcAttriDynamic.GetInfoSpecial(this) == null)
		{
			ModAttriByExtral(npcAttri_Dir);
		}
		m_AttriManager.RefreshHpMpQingGongAttri(mbInit: true);
		InitAttBase(npcAttri_Dir);
	}

	private void ModAttriByExtral(Dictionary<AttriType, int> npcAttri_Dir, bool add = true)
	{
		KeyValuePair[] extralValueDir = NpcAttriDynamicExtralJingYingBossTemplete.GetExtralValueDir(this);
		if (extralValueDir == null)
		{
			return;
		}
		KeyValuePair[] array = extralValueDir;
		foreach (KeyValuePair keyValuePair in array)
		{
			int num = (add ? keyValuePair.value : (-keyValuePair.value));
			if (npcAttri_Dir.ContainsKey((AttriType)keyValuePair.key))
			{
				npcAttri_Dir[(AttriType)keyValuePair.key] += num;
			}
			else
			{
				npcAttri_Dir.Add((AttriType)keyValuePair.key, num);
			}
		}
	}

	public void InitAttBase(Dictionary<AttriType, int> mDicValues)
	{
		if (m_AttriManager == null)
		{
			return;
		}
		foreach (KeyValuePair<AttriType, int> mDicValue in mDicValues)
		{
			if (mDicValue.Value != 0 && Tools.IsFixAttri(mDicValue.Key))
			{
				if (mDicValue.Key >= AttriType.ATTRI_PCT_START && mDicValue.Value < -100 && Debuger.EnableLog)
				{
					Debuger.Log("InitAttBase 负数百分比 ： " + guid);
				}
				m_AttriManager.ModAttriField(mDicValue.Key, mDicValue.Value, mbShowMsg: true, -1, -1, checkTeJi: false, calGainConsume: false, mbIgnorePingJing: true, mbSetDirty: false);
			}
		}
		m_AttriManager.SetDirty();
	}

	public bool isInitManager()
	{
		if (!IsHumanOrAnimal() && !IsMuRenZhuang())
		{
			return true;
		}
		if ((IsHumanOrAnimal() && (IsJiaoHuNpc() || Tools.HasAttribute(NpcGender(), 4))) || IsMuRenZhuang())
		{
			return m_AttriManager != null;
		}
		return true;
	}

	public void InitManager()
	{
		if (IsHumanOrAnimal() && (IsJiaoHuNpc() || Tools.HasAttribute(NpcGender(), 4)))
		{
			if (WorldManager.Instance.IsPlayer(guid))
			{
				m_itemStorage = new ItemStorage(this);
				m_SocialManager = new SocialManager(this);
				m_AttriManager = new AttriManager(this);
				m_JingMaiGraphMgr = new JingMaiGraphMgr(this);
				m_JingMaiWuZhangManager = new JingMaiWuZhangManager(this);
				m_JingJieGraphMgr = new JingJieGraphMgr(this);
				m_SpellManager = new SpellManager(this);
				m_WordEntryManager = new WordEntryManager(this);
				m_EntrustManager = new EntrustManager(this);
				m_MiJiMgr = new MiJiMgr(this);
				m_LianZhaoGraphMgr = new LianZhaoGraphMgr(this);
				m_QingGongGraphMgr = new QingGongGraphMgr(this);
				m_StuntManager = new StuntManager(this);
				m_JingMaiEditManager = new JingMaiEditManager(this);
				m_GuanTongManager = new GuanTongManager(this);
			}
			else if (IsAnimal())
			{
				m_AttriManager = new AttriManager(this);
				m_JingMaiGraphMgr = new JingMaiGraphMgr(this);
				m_JingMaiWuZhangManager = new JingMaiWuZhangManager(this);
				m_JingJieGraphMgr = new JingJieGraphMgr(this);
				m_SpellManager = new SpellManager(this);
				m_WordEntryManager = new WordEntryManager(this);
			}
			else
			{
				m_itemStorage = new ItemStorage(this);
				m_AttriManager = new AttriManager(this);
				m_JingMaiGraphMgr = new JingMaiGraphMgr(this);
				m_JingMaiWuZhangManager = new JingMaiWuZhangManager(this);
				m_JingJieGraphMgr = new JingJieGraphMgr(this);
				m_SpellManager = new SpellManager(this);
				m_WordEntryManager = new WordEntryManager(this);
				m_EntrustManager = new EntrustManager(this);
				m_MiJiMgr = new MiJiMgr(this);
				m_GuanTongManager = new GuanTongManager(this);
				m_JingMaiEditManager = new JingMaiEditManager(this);
			}
		}
		else if (IsMuRenZhuang())
		{
			m_AttriManager = new AttriManager(this);
			m_SpellManager = new SpellManager(this);
			m_WordEntryManager = new WordEntryManager(this);
		}
	}

	public virtual void SetCanBeKill()
	{
		m_CanInteract = false;
		NpcController npcController = m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.EnterHostileRed(delegate
			{
				SetHostileRedCallback(canDead: true);
			}, canDead: true);
		}
		else
		{
			m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_RED;
		}
	}

	public virtual void SetCanBeWin()
	{
		m_CanInteract = false;
		NpcController npcController = m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.EnterHostileRed(delegate
			{
				SetHostileRedCallback(canDead: false);
			}, canDead: false);
		}
		else
		{
			m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_RED;
			m_CanDead = false;
		}
	}

	private void SetHostileRedCallback(bool canDead)
	{
		m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_RED;
		m_CanDead = canDead;
		NpcController npcController = m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.EnterFight();
		}
	}

	public void SetNpcCantBeAttack(bool withInit = false)
	{
		m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
		m_CanDead = true;
		NpcController npcController = m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.ExitFight();
		}
		m_CanInteract = true;
		if (withInit)
		{
			SetNpcCantBeAttackOnInit();
		}
	}

	public void SetNpcCantBeAttackOnInit()
	{
		m_InitCantBeAttack = true;
	}

	public void SetCanBeAttack(bool showHpBar = true, bool lockHp = false, bool showTip = true, bool hideVictimSfx = false)
	{
		m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_RED;
		m_CanDead = false;
		if (m_UnitController != null)
		{
			m_UnitController.m_UnitHead.SetHideHpBar(!showHpBar);
			m_UnitController.m_tipType = (showTip ? TipType.WITH_IMAGE : TipType.NO_TIP);
			m_hideVictimSfx = hideVictimSfx;
		}
		m_lockHp = lockHp;
		m_CanInteract = false;
	}

	public void OnHPChanged(int _change)
	{
		if (m_UnitController != null)
		{
			m_UnitController.OnHPChanged(_change, m_UnitController);
			return;
		}
		int num = m_AttriManager.GetAttriResult(AttriType.FieldHp) + _change;
		int attriResult = m_AttriManager.GetAttriResult(AttriType.HpMax);
		if (num >= attriResult)
		{
			num = attriResult;
		}
		m_AttriManager.ModAttriField(AttriType.FieldHp, num);
	}

	public void OnMPChanged(int _change)
	{
		if (m_UnitController != null)
		{
			m_UnitController.OnMPChanged(_change, m_UnitController);
			return;
		}
		int num = m_AttriManager.GetAttriResult(AttriType.FieldMp) + _change;
		int attriResult = m_AttriManager.GetAttriResult(AttriType.MpMax);
		if (num >= attriResult)
		{
			num = attriResult;
		}
		m_AttriManager.ModAttriField(AttriType.FieldMp, num);
	}

	private void SaveGlobal(JsonWriterWrap subData)
	{
		base.Save(subData);
		subData.WriteProperty("m_InitCom", m_InitComponent);
		if (m_bDead)
		{
			subData.WriteProperty("dead", m_bDead);
		}
		if (m_Following && TeamManager.Instance.IsPlayerTeamID(m_TeamId))
		{
			subData.WriteProperty("m_Following", v: false);
			subData.WriteProperty("m_FollowNpcId", 0);
		}
		else
		{
			subData.WriteProperty("m_Following", m_Following);
			subData.WriteProperty("m_FollowNpcId", m_FollowNpcId);
		}
		Dictionary<long, int> npcUsedItemCount = m_NpcUsedItemCount;
		if (npcUsedItemCount != null && npcUsedItemCount.Count > 0)
		{
			subData.WritePropertyJson("m_NpcUsedItemCount", m_NpcUsedItemCount);
		}
		Dictionary<long, int> shopItemPriceDir = m_ShopItemPriceDir;
		if (shopItemPriceDir != null && shopItemPriceDir.Count > 0)
		{
			subData.WritePropertyJson("m_ShopItemPriceDir", m_ShopItemPriceDir);
		}
		if (m_JailNpcId != 0L)
		{
			subData.WriteProperty("m_JailNpcId", m_JailNpcId);
		}
		if (m_JailValue != 0)
		{
			subData.WriteProperty("m_JailValue", m_JailValue);
		}
		if (!mbCanJoinGrowDeadEvent)
		{
			subData.WriteProperty("mbCanJoinGrowDeadEvent", mbCanJoinGrowDeadEvent);
		}
		if (Tools.IsStrAvailable(saveAnim))
		{
			subData.WriteProperty("saveAnim", saveAnim);
			subData.WriteProperty("saveAnimSpeed", saveAnimSpeed);
		}
		if (Tools.IsStrAvailable(m_CoverName))
		{
			subData.WriteProperty("m_CoverName", m_CoverName);
		}
		if (IsRandomNpc())
		{
			if (firstNameId != 0)
			{
				subData.WriteProperty("firstNameId", firstNameId);
			}
			if (Tools.IsStrAvailable(randomName))
			{
				subData.WriteProperty("randomName", randomName);
			}
			if (m_haveShiTu)
			{
				subData.WriteProperty("m_haveShiTu", m_haveShiTu);
			}
			if (m_rdmFriendCount != 0)
			{
				subData.WriteProperty("m_rdmFriendCount", m_rdmFriendCount);
			}
			if (m_rdmEnemyCount != 0)
			{
				subData.WriteProperty("m_rdmEnemyCount", m_rdmEnemyCount);
			}
		}
		if (jingjieGangLevel != 0)
		{
			subData.WriteProperty("jingjieGangLevel", jingjieGangLevel);
		}
		if (m_nHostileColor != HOSTILE_COLOR.HOS_COLOR_NO)
		{
			subData.WriteProperty("m_nHostileColor", (int)m_nHostileColor);
		}
		if (waitingForHostileColorChange != WaitingForRedColor.None)
		{
			subData.WriteProperty("waitingForHostileColorChange", (int)waitingForHostileColorChange);
		}
		if (!m_CanDead)
		{
			subData.WriteProperty("m_CanDead", m_CanDead);
		}
		if (saveMoving)
		{
			subData.WriteProperty("saveMoving", saveMoving);
			subData.WriteProperty("saveMovingSpeed", saveMovingSpeed.ToString("F1"));
			subData.WriteProperty("saveMovingState", (int)saveMovingState);
			subData.WriteProperty("saveMovingx", (saveMovingPos.x == float.PositiveInfinity) ? "0" : saveMovingPos.x.ToString("F1"));
			subData.WriteProperty("saveMovingy", (saveMovingPos.y == float.PositiveInfinity) ? "0" : saveMovingPos.y.ToString("F1"));
			subData.WriteProperty("saveMovingz", (saveMovingPos.z == float.PositiveInfinity) ? "0" : saveMovingPos.z.ToString("F1"));
		}
		if (m_JailPos != Vector3.zero)
		{
			subData.WriteProperty("m_JailPosX", m_JailPos.x);
			subData.WriteProperty("m_JailPosY", m_JailPos.y);
			subData.WriteProperty("m_JailPosZ", m_JailPos.z);
		}
		List<long> keepRunScript = m_KeepRunScript;
		if (keepRunScript != null && keepRunScript.Count > 0)
		{
			subData.WritePropertyJson("m_KeepRunScript", m_KeepRunScript);
		}
		if (Tools.IsStrAvailable(m_WoDianObjName))
		{
			subData.WriteProperty("m_WoDianObjName", m_WoDianObjName);
		}
		if (!needRandomRefresh)
		{
			subData.WriteProperty("needRandomRefresh", v: false);
		}
		else if (m_TeamId > 0 && TeamManager.Instance.IsPlayerTeamID(m_TeamId) && TeamManager.Instance.IsInPlayerTeam(guid))
		{
			subData.WriteProperty("needRandomRefresh", v: false);
		}
		else if (!IsRandomNpc())
		{
			subData.WriteProperty("needRandomRefresh", v: false);
		}
		if (m_AttriManager != null)
		{
			m_AttriManager.Save(subData);
		}
		if (m_itemStorage != null)
		{
			m_itemStorage.Save(subData);
		}
		if (m_SocialManager != null)
		{
			m_SocialManager.Save(subData);
		}
		if (m_JingMaiGraphMgr != null)
		{
			m_JingMaiGraphMgr.Save(subData);
		}
		if (m_JingMaiEditManager != null)
		{
			m_JingMaiEditManager.Save(subData);
		}
		if (m_GuanTongManager != null)
		{
			m_GuanTongManager.Save(subData);
		}
		if (m_JingJieGraphMgr != null)
		{
			m_JingJieGraphMgr.Save(subData);
		}
		if (m_SpellManager != null)
		{
			m_SpellManager.Save(subData);
		}
		if (m_EntrustManager != null)
		{
			m_EntrustManager.Save(subData);
		}
		if (m_MiJiMgr != null)
		{
			m_MiJiMgr.Save(subData);
		}
		List<int> talentList = m_TalentList;
		if (talentList != null && talentList.Count > 0)
		{
			subData.WritePropertyJson("talents", m_TalentList);
		}
		List<long> recipes = m_Recipes;
		if (recipes != null && recipes.Count > 0)
		{
			subData.WritePropertyJson("learnedpeifang", m_Recipes);
		}
		if (m_hideHpBarByScript)
		{
			subData.WriteProperty("m_hideHpBarByScript", m_hideHpBarByScript);
		}
		if (m_FollowNpcId != 0L)
		{
			subData.WriteProperty("m_FollowNpcId", m_FollowNpcId);
		}
		if (m_DaZuoTime != 0)
		{
			subData.WriteProperty("m_DaZuoTime", m_DaZuoTime);
		}
		List<int> mystiques = m_Mystiques;
		if (mystiques != null && mystiques.Count > 0)
		{
			subData.WritePropertyJson("m_Mystiques", m_Mystiques);
		}
		List<int> menPaiTalentList = m_MenPaiTalentList;
		if (menPaiTalentList != null && menPaiTalentList.Count > 0)
		{
			subData.WritePropertyJson("m_MenPaiTalentList", m_MenPaiTalentList);
		}
		if (m_AttackCount != 0)
		{
			subData.WriteProperty("m_AttackCount", m_AttackCount);
		}
		if (m_DaTiTime != 0.0)
		{
			subData.WriteProperty("m_DaTiTime", m_DaTiTime);
		}
		Dictionary<long, int> mystiqueUsePoint = m_MystiqueUsePoint;
		if (mystiqueUsePoint != null && mystiqueUsePoint.Count > 0)
		{
			subData.WritePropertyJson("m_MystiqueUsePoint", m_MystiqueUsePoint);
		}
		if (m_ForceQingJiao)
		{
			subData.WriteProperty("m_ForceQingJiao", m_ForceQingJiao);
		}
		if (m_ForceBiDou)
		{
			subData.WriteProperty("m_ForceBiDou", m_ForceBiDou);
		}
		if (m_ForceZhiDian)
		{
			subData.WriteProperty("m_ForceZhiDian", m_ForceZhiDian);
		}
		if (m_Revenge)
		{
			subData.WriteProperty("m_Revenge", m_Revenge);
		}
		if (m_NeedSave)
		{
			subData.WriteProperty("m_NeedSave", m_NeedSave);
		}
		if (m_MineGetItemId != 0L)
		{
			subData.WriteProperty("m_MineGetItemId", m_MineGetItemId);
		}
		List<long> inreactedIds = m_InreactedIds;
		if (inreactedIds != null && inreactedIds.Count > 0)
		{
			subData.WritePropertyJson("m_InreactedIds", m_InreactedIds);
		}
		if (m_lockHp)
		{
			subData.WriteProperty("m_lockHp", m_lockHp);
		}
		if (m_Type13IsJiaoHuGuo > 0)
		{
			subData.WriteProperty("m_Type13IsJiaoHuGuo", m_Type13IsJiaoHuGuo);
		}
		if (m_MastCanQieCuo)
		{
			subData.WriteProperty("m_MastCanQieCuo", m_MastCanQieCuo);
		}
		if (m_MastCanJueDou)
		{
			subData.WriteProperty("m_MastCanJueDou", m_MastCanJueDou);
		}
		if (m_ShuanMingBuffIds.Count > 0)
		{
			subData.WritePropertyJson("m_ShuanMingBuffIds", m_ShuanMingBuffIds);
		}
		subData.WriteProperty("teamflag", isTeamFlag);
		subData.WriteProperty("m_NotChangeHaogan", m_NotChangeHaogan);
		subData.WriteProperty("needRefreshNpcItemSpecial", needRefreshNpcItemSpecial);
		if (modelClothesId > 0)
		{
			subData.WriteProperty("modelClothesId", modelClothesId);
		}
	}

	public override bool IsNeedSave()
	{
		if (!AppGame.Instance.mbRandomNpc && IsRandomNpc())
		{
			return false;
		}
		if (!base.m_bNeedSave || m_bDead)
		{
			return false;
		}
		if (m_NpcPrototype != null && m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_TEMPLATE && !m_NeedSave)
		{
			return false;
		}
		if ((m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL || m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL) && m_NpcPrototype.isactive == 0 && !base.isActive && !m_InitComponent)
		{
			return false;
		}
		return base.IsNeedSave();
	}

	public override void Save(JsonWriterWrap subData)
	{
		if (m_NpcPrototypeBase != null && m_NpcPrototypeBase.id != m_NpcPrototype.baseId)
		{
			subData.WriteProperty("proBaseId", m_NpcPrototypeBase.id);
		}
		if (m_NpcPrototype != null && m_NpcPrototype.NpcType != NpcPrototype.NPC_TYPE.NT_LOCAL)
		{
			subData.WriteProperty("npcType", (int)m_NpcPrototype.NpcType);
		}
		if (titleId != 0L)
		{
			subData.WriteProperty("titleId", titleId);
		}
		if (sectid != 0)
		{
			subData.WriteProperty("sectid", sectid);
		}
		if (genreid != 0)
		{
			subData.WriteProperty("genreid", genreid);
		}
		if (introduceid != 0)
		{
			subData.WriteProperty("introduceid", introduceid);
		}
		List<int> list = anqiLearntId;
		if (list != null && list.Count > 0)
		{
			subData.WritePropertyJson("anqiLearntId", anqiLearntId);
		}
		SaveGlobal(subData);
	}

	public void LoadGlobal(JsonData data)
	{
		if (!AppGame.Instance.mbRandomNpc && IsRandomNpc())
		{
			return;
		}
		base.Load(data);
		if (m_EntityType == EntityType.P_NPC)
		{
			Vector3 zero = Vector3.zero;
			float num = 0f;
			if (spawnPointChild != null)
			{
				zero = new Vector3(spawnPointChild.x, spawnPointChild.y, spawnPointChild.z);
			}
			else
			{
				zero = new Vector3(m_NpcPrototype.x, m_NpcPrototype.y, m_NpcPrototype.z);
				num = m_NpcPrototype.o;
			}
			if (Mathf.Abs(zero.x - base.savePos.x) < 0.1f && Mathf.Abs(zero.z - base.savePos.z) < 0.1f)
			{
				base.savePos = zero;
				saveAngleY = num;
			}
			if (m_NpcPrototype.checkPos && !TeamManager.Instance.IsInPlayerTeam(guid) && !isHSLJNpc)
			{
				base.savePos = zero;
			}
		}
		if (data.ContainsKey("m_InitCom"))
		{
			m_InitComponent = (bool)data["m_InitCom"];
		}
		if (data.ContainsKey("teamflag"))
		{
			isTeamFlag = (bool)data["teamflag"];
		}
		if (data.ContainsKey("dead"))
		{
			m_bDead = (bool)data["dead"];
		}
		if (data.ContainsKey("m_Following"))
		{
			m_Following = (bool)data["m_Following"];
			m_FollowNpcId = (int)data["m_FollowNpcId"];
		}
		if (data.ContainsKey("m_NpcUsedItemCount"))
		{
			m_NpcUsedItemCount = JsonMapper.ToObject<Dictionary<long, int>>(data["m_NpcUsedItemCount"].ToString());
		}
		if (data.ContainsKey("m_ShopItemPriceDir"))
		{
			m_ShopItemPriceDir = JsonMapper.ToObject<Dictionary<long, int>>(data["m_ShopItemPriceDir"].ToString());
		}
		if (data.ContainsKey("m_JailNpcId"))
		{
			m_JailNpcId = (int)data["m_JailNpcId"];
		}
		if (data.ContainsKey("m_JailValue"))
		{
			m_JailValue = (int)data["m_JailValue"];
		}
		if (data.ContainsKey("mbCanJoinGrowDeadEvent"))
		{
			mbCanJoinGrowDeadEvent = (bool)data["mbCanJoinGrowDeadEvent"];
		}
		if (data.ContainsKey("saveAnim"))
		{
			saveAnim = data["saveAnim"].ToString();
		}
		if (data.ContainsKey("saveAnimSpeed"))
		{
			saveAnimSpeed = float.Parse(data["saveAnimSpeed"].ToString());
		}
		if (data.ContainsKey("m_CoverName"))
		{
			m_CoverName = data["m_CoverName"].ToString();
		}
		if (data.ContainsKey("firstNameId"))
		{
			firstNameId = int.Parse(data["firstNameId"].ToString());
		}
		if (data.ContainsKey("randomName"))
		{
			randomName = data["randomName"].ToString();
		}
		if (data.ContainsKey("m_haveShiTu"))
		{
			m_haveShiTu = (bool)data["m_haveShiTu"];
		}
		if (data.ContainsKey("m_rdmFriendCount"))
		{
			m_rdmFriendCount = int.Parse(data["m_rdmFriendCount"].ToString());
		}
		if (data.ContainsKey("m_rdmEnemyCount"))
		{
			m_rdmEnemyCount = int.Parse(data["m_rdmEnemyCount"].ToString());
		}
		if (data.ContainsKey("jingjieGangLevel"))
		{
			jingjieGangLevel = sbyte.Parse(data["jingjieGangLevel"].ToString());
		}
		if (data.ContainsKey("m_nHostileColor"))
		{
			m_nHostileColor = (HOSTILE_COLOR)(int)data["m_nHostileColor"];
		}
		if (data.ContainsKey("waitingForHostileColorChange"))
		{
			waitingForHostileColorChange = (WaitingForRedColor)(int)data["waitingForHostileColorChange"];
		}
		if (data.ContainsKey("m_CanDead"))
		{
			m_CanDead = (bool)data["m_CanDead"];
		}
		if (data.ContainsKey("saveMoving"))
		{
			saveMoving = (bool)data["saveMoving"];
			saveMovingSpeed = float.Parse(data["saveMovingSpeed"].ToString());
			if (data.ContainsKey("saveMovingState"))
			{
				saveMovingState = (STATE_ID)(int)data["saveMovingState"];
			}
			float x = float.Parse(data["saveMovingx"].ToString());
			float y = float.Parse(data["saveMovingy"].ToString());
			float z = float.Parse(data["saveMovingz"].ToString());
			saveMovingPos = new Vector3(x, y, z);
		}
		if (data.ContainsKey("m_JailPosX"))
		{
			float x2 = float.Parse(data["m_JailPosX"].ToString());
			float y2 = float.Parse(data["m_JailPosY"].ToString());
			float z2 = float.Parse(data["m_JailPosZ"].ToString());
			m_JailPos = new Vector3(x2, y2, z2);
		}
		if (data.ContainsKey("m_KeepRunScript"))
		{
			m_KeepRunScript = JsonMapper.ToObject<List<long>>(data["m_KeepRunScript"].ToString());
		}
		if (data.ContainsKey("m_WoDianObjName"))
		{
			m_WoDianObjName = data["m_WoDianObjName"].ToString();
		}
		if (data.ContainsKey("needRandomRefresh"))
		{
			needRandomRefresh = false;
		}
		InitManager();
		if (m_AttriManager != null)
		{
			if (VersionChangeManager.Instance.WillModDataNpcAttriDynamic(this))
			{
				InitNpcAtt();
			}
			else
			{
				m_AttriManager.Load(data);
			}
		}
		if (m_itemStorage != null)
		{
			m_itemStorage.Load(data);
		}
		if (m_SocialManager != null)
		{
			m_SocialManager.Load(data);
		}
		if (m_JingMaiGraphMgr != null)
		{
			m_JingMaiGraphMgr.Load(data);
		}
		if (m_JingMaiEditManager != null)
		{
			m_JingMaiEditManager.Load(data);
		}
		if (m_GuanTongManager != null)
		{
			m_GuanTongManager.Load(data);
			m_GuanTongManager.CheckYunGongXinFa();
		}
		if (m_JingJieGraphMgr != null)
		{
			m_JingJieGraphMgr.Load(data);
		}
		if (m_SpellManager != null)
		{
			m_SpellManager.Load(data);
		}
		if (m_EntrustManager != null)
		{
			m_EntrustManager.Load(data);
		}
		InitNpcFight();
		if (m_MiJiMgr != null)
		{
			m_MiJiMgr.Load(data);
		}
		if (data.ContainsKey("talents"))
		{
			m_TalentList = JsonMapper.ToObject<List<int>>(data["talents"].ToString());
		}
		if (data.ContainsKey("learnedpeifang"))
		{
			m_Recipes = JsonMapper.ToObject<List<long>>(data["learnedpeifang"].ToString());
		}
		if (data.ContainsKey("m_hideHpBarByScript"))
		{
			m_hideHpBarByScript = (bool)data["m_hideHpBarByScript"];
		}
		if (data.ContainsKey("m_FollowNpcId"))
		{
			m_FollowNpcId = (int)data["m_FollowNpcId"];
		}
		if (data.ContainsKey("m_DaZuoTime"))
		{
			m_DaZuoTime = (int)data["m_DaZuoTime"];
		}
		if (data.ContainsKey("m_Mystiques"))
		{
			m_Mystiques = JsonMapper.ToObject<List<int>>(data["m_Mystiques"].ToString());
		}
		if (data.ContainsKey("m_AttackCount"))
		{
			m_AttackCount = (int)data["m_AttackCount"];
		}
		if (data.ContainsKey("m_DaTiTime"))
		{
			m_DaTiTime = (double)data["m_DaTiTime"];
		}
		if (data.ContainsKey("m_MystiqueUsePoint"))
		{
			m_MystiqueUsePoint = JsonMapper.ToObject<Dictionary<long, int>>(data["m_MystiqueUsePoint"].ToString());
		}
		if (data.ContainsKey("m_ForceQingJiao"))
		{
			m_ForceQingJiao = (bool)data["m_ForceQingJiao"];
		}
		if (data.ContainsKey("m_ForceBiDou"))
		{
			m_ForceBiDou = (bool)data["m_ForceBiDou"];
		}
		if (data.ContainsKey("m_ForceZhiDian"))
		{
			m_ForceZhiDian = (bool)data["m_ForceZhiDian"];
		}
		if (data.ContainsKey("m_Revenge"))
		{
			m_Revenge = (bool)data["m_Revenge"];
		}
		if (data.ContainsKey("m_NeedSave"))
		{
			m_NeedSave = (bool)data["m_NeedSave"];
		}
		if (data.ContainsKey("m_MineGetItemId"))
		{
			m_MineGetItemId = (int)data["m_MineGetItemId"];
		}
		if (data.ContainsKey("m_MenPaiTalentList"))
		{
			m_MenPaiTalentList = JsonMapper.ToObject<List<int>>(data["m_MenPaiTalentList"].ToString());
		}
		if (data.ContainsKey("m_InreactedIds"))
		{
			m_InreactedIds = JsonMapper.ToObject<List<long>>(data["m_InreactedIds"].ToString());
		}
		if (m_AttriManager != null)
		{
			m_AttriManager.ResetFieldFull();
		}
		m_lockHp = false;
		if (data.ContainsKey("m_Type13IsJiaoHuGuo"))
		{
			m_Type13IsJiaoHuGuo = (int)data["m_Type13IsJiaoHuGuo"];
		}
		if (data.ContainsKey("m_MastCanQieCuo"))
		{
			m_MastCanQieCuo = (bool)data["m_MastCanQieCuo"];
		}
		if (data.ContainsKey("m_MastCanJueDou"))
		{
			m_MastCanJueDou = (bool)data["m_MastCanJueDou"];
		}
		if (data.ContainsKey("m_ShuanMingBuffIds"))
		{
			m_ShuanMingBuffIds = JsonMapper.ToObject<List<int>>(data["m_ShuanMingBuffIds"].ToString());
		}
		if (data.ContainsKey("m_NotChangeHaogan"))
		{
			m_NotChangeHaogan = (bool)data["m_NotChangeHaogan"];
		}
		needRefreshNpcItemSpecial = true;
		if (data.ContainsKey("needRefreshNpcItemSpecial"))
		{
			needRefreshNpcItemSpecial = (bool)data["needRefreshNpcItemSpecial"];
		}
		if (data.ContainsKey("modelClothesId"))
		{
			modelClothesId = (int)data["modelClothesId"];
		}
	}

	public override void Load(JsonData data)
	{
		if (!AppGame.Instance.mbRandomNpc && IsRandomNpc())
		{
			return;
		}
		m_NpcPrototype = NpcPrototype.GetInfoById(protoGuid);
		m_IsZMDBNpc = false;
		if (m_NpcPrototype != null)
		{
			if (data.ContainsKey("proBaseId"))
			{
				int.TryParse(data["proBaseId"].ToString(), out var result);
				m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(result);
			}
			else
			{
				m_NpcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(m_NpcPrototype.baseId);
			}
			if (data.ContainsKey("titleId"))
			{
				long.TryParse(data["titleId"].ToString(), out titleId);
			}
			if (data.ContainsKey("sectid"))
			{
				int.TryParse(data["sectid"].ToString(), out sectid);
			}
			if (data.ContainsKey("genreid"))
			{
				int.TryParse(data["genreid"].ToString(), out genreid);
			}
			if (data.ContainsKey("introduceid"))
			{
				int.TryParse(data["introduceid"].ToString(), out introduceid);
			}
			LoadGlobal(data);
			if (m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT)
			{
				base.isActive = true;
			}
			if (data.ContainsKey("anqiLearntId"))
			{
				anqiLearntId = JsonMapper.ToObject<List<int>>(data["anqiLearntId"].ToString());
			}
			if (weaponLimitType == ItemEquip.EQUIP_SUBTYPE.ES_NONE)
			{
				GetWeaponType();
			}
		}
	}

	public override void Remove(bool bSaveDeadEntity = true)
	{
		bool flag = true;
		if (bSaveDeadEntity)
		{
			flag = WorldManager.Instance.AddDeadEntityInfo(this);
		}
		if (!flag)
		{
			WorldManager.Instance.m_PlayerEntity.m_MailManager.RemoveMailByGuid(guid);
		}
		if (spawnPointChild != null)
		{
			spawnPointChild.m_SpawnPointEntity_NOS.RemoveUnitEntity(guid, protoGuid);
		}
		Singleton<FuBenManager>.Instance?.OnEntityRemove(this);
		Singleton<XuanShangManager>.Instance?.OnEntityRemove(this);
		GrowManager.Instance.Remove(guid);
		XunWenManager.Instance.Remove(guid);
		if (!WorldManager.Instance.m_PlayerEntity.m_RobKillNpc.Contains(guid))
		{
			RelationShipManager.Instance.RemoveNpcData(guid);
		}
		WorldManager.Instance.RemoveObject(guid);
		MPEventArgs e = new MPEventArgs(MPETypes.ENTITY_REMOVED);
		e.Params.Add(this);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public bool IsDead()
	{
		return m_bDead;
	}

	public void LearnAnqi(int peifangId)
	{
		if (!IsLearntAnqi(peifangId))
		{
			if (anqiLearntId == null)
			{
				anqiLearntId = new List<int>();
			}
			anqiLearntId.Add(peifangId);
		}
	}

	public bool IsLearntAnqi(int peifangId)
	{
		if (anqiLearntId == null)
		{
			return false;
		}
		return anqiLearntId.Contains(peifangId);
	}

	public bool CheckSendMail()
	{
		return (float)m_SendMailTime <= AppGame.Instance.GetRealGamePassTime();
	}

	public void OnSendMail(int time)
	{
		m_SendMailTime = (int)AppGame.Instance.GetRealGamePassTime() + time;
	}

	public bool LearnPeifang(long recipeid, bool showTip = true)
	{
		bool result = false;
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(recipeid);
		if (itemPrototype == null)
		{
			DebugManager.ExDebugLogError($"不存在id为{recipeid}的配方");
			return false;
		}
		if (m_Recipes == null)
		{
			m_Recipes = new List<long>();
		}
		if (!m_Recipes.Contains(recipeid))
		{
			m_Recipes.Add(recipeid);
			result = true;
			if (showTip)
			{
				HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.learnt6, Stringlang.GetStr(itemPrototype.nameId)));
				Tools.ShowItemUsedPop(string.Format(LocalString.learnt6, Stringlang.GetStr(itemPrototype.nameId)));
			}
		}
		else if (showTip)
		{
			HintUILayer.Instance.PopGetItemMsg(LocalString.peifanglearnt);
			Tools.ShowItemUsedPop(LocalString.peifanglearnt);
		}
		return result;
	}

	public bool IsRandomNpc()
	{
		return IsRandomNpcInternal();
	}

	private bool IsRandomNpcInternal()
	{
		if (m_NpcPrototype != null)
		{
			NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcPrototype.NpcSubType;
			if (npcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_START && npcSubType < NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_END)
			{
				return true;
			}
			if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FuBen)
			{
				return true;
			}
		}
		return false;
	}

	public void InitRandomNpc(sbyte level)
	{
		jingjieGangLevel = level;
	}

	public int GetHeadIcon()
	{
		if (modelClothesId > 0)
		{
			NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(modelClothesId);
			if (npcPrototypeBase != null)
			{
				return npcPrototypeBase.headicon;
			}
		}
		if (m_NpcPrototypeBase != null)
		{
			return m_NpcPrototypeBase.headicon;
		}
		return 0;
	}

	public string GetNpcName()
	{
		if (this is PlayerEntity playerEntity)
		{
			return playerEntity.m_name;
		}
		if (WorldManager.Instance.IsPlayer(guid))
		{
			return (this as PlayerEntity).m_name;
		}
		string text = "";
		if (m_NpcPrototype != null)
		{
			if (!string.IsNullOrEmpty(m_CoverName))
			{
				return m_CoverName;
			}
			NpcPrototype.NPC_SUB_TYPE npcSubType = m_NpcPrototype.NpcSubType;
			if (m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL && npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MENPAI)
			{
				text = ((MenPai.GetInfoById(sectid) != null) ? MenPai.GetInfoById(sectid).name : LocalString.unknown2);
			}
			else if (npcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MINE)
			{
				text = NpcPrototype.GetNameStr(m_NpcPrototype.id);
				if (IsRandomNpc())
				{
					text = randomName;
					if (long.TryParse(randomName, out var result))
					{
						text = Stringlang.GetStr(result);
					}
				}
				if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(4900L))
				{
					int num = Tools.GetSkillLevel(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.NongXue)) + 2;
					if (num < m_NpcPrototype.miscValue && num < 6)
					{
						text = (IsCaoYao() ? Stringlang.GetStr(13000L) : text);
						text = (IsKuangShi() ? Stringlang.GetStr(9000L) : text);
					}
				}
			}
			else
			{
				text = NpcPrototype.GetNameStr(m_NpcPrototype.id);
				if (IsRandomNpc())
				{
					text = randomName;
					if (long.TryParse(randomName, out var result2))
					{
						text = Stringlang.GetStr(result2);
					}
				}
			}
		}
		return text;
	}

	public void SetNpcName(string setname)
	{
		m_CoverName = setname;
	}

	public bool IsHumanOrAnimal()
	{
		return IsHumanOrAnimalInternal();
	}

	private bool IsHumanOrAnimalInternal()
	{
		if (WorldManager.Instance.IsPlayer(guid))
		{
			return true;
		}
		if (m_NpcPrototype != null)
		{
			switch (m_NpcPrototype.NpcType)
			{
			case NpcPrototype.NPC_TYPE.NT_LOCAL:
			case NpcPrototype.NPC_TYPE.NT_GLOBAL:
			case NpcPrototype.NPC_TYPE.NT_TEMPLATE:
				switch (m_NpcPrototype.NpcSubType)
				{
				case NpcPrototype.NPC_SUB_TYPE.NST_NPC:
				case NpcPrototype.NPC_SUB_TYPE.NST_FUCTION:
				case NpcPrototype.NPC_SUB_TYPE.NST_ChuShi_Group:
				case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI:
				case NpcPrototype.NPC_SUB_TYPE.NST_MENPAI_GONGNENG:
				case NpcPrototype.NPC_SUB_TYPE.NST_SPECIALSHOP:
				case NpcPrototype.NPC_SUB_TYPE.NST_TELEPORT:
					return true;
				}
				break;
			case NpcPrototype.NPC_TYPE.NT_RANDOM:
			case NpcPrototype.NPC_TYPE.NT_RANDOM_ORDER:
			case NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU:
				return IsRandomNpc();
			}
		}
		return false;
	}

	public bool IsMuRenZhuang()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL && m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_ARCHITECTURE)
		{
			return true;
		}
		return false;
	}

	public bool IsAnimal()
	{
		return IsAnimalInternal();
	}

	private bool IsAnimalInternal()
	{
		if (m_NpcPrototypeBase == null)
		{
			return false;
		}
		return Tools.HasAttribute(m_NpcPrototypeBase.type, 256);
	}

	public bool IsJiaoHuNpc()
	{
		if (!Tools.HasAttribute(NpcGender(), 32))
		{
			return !Tools.HasAttribute(NpcGender(), 4);
		}
		return false;
	}

	public bool IsPatrolNpc()
	{
		return Tools.HasAttribute(NpcGender(), 4096);
	}

	public bool IsNotRandomNpcRandomSpellAndNoNpcFight()
	{
		return Tools.HasAttribute(NpcGender(), 8);
	}

	public bool IsJiaohuNormalNpc()
	{
		if (m_NpcPrototype != null)
		{
			if (m_NpcPrototype.NpcSubType <= NpcPrototype.NPC_SUB_TYPE.NST_FUCTION || m_NpcPrototype.NpcSubType >= NpcPrototype.NPC_SUB_TYPE.NST_FuBen)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public bool HasReadJISHUSHU(Item item)
	{
		ItemPrototype itemPrototype = item.Proto_NOS();
		if (itemPrototype.type != 4 && itemPrototype.subType != 8)
		{
			return false;
		}
		if (m_NpcUsedItemCount != null && m_NpcUsedItemCount.ContainsKey(item.m_pProtoId))
		{
			Tools.ShowItemUsedPop(LocalString.read);
			return true;
		}
		return false;
	}

	public Dictionary<long, int> GetNpcUsedItemCount()
	{
		return m_NpcUsedItemCount;
	}

	public void AddNpcUsedItemCount(long itemId, int num)
	{
		if (m_NpcUsedItemCount == null)
		{
			m_NpcUsedItemCount = new Dictionary<long, int>();
		}
		if (!m_NpcUsedItemCount.ContainsKey(itemId))
		{
			m_NpcUsedItemCount[itemId] = 0;
		}
		m_NpcUsedItemCount[itemId] += num;
	}

	public bool IsNormalNpc()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL)
		{
			return true;
		}
		return false;
	}

	public void CalTMPZhanli()
	{
		tmpZhanli = GetZhanLi();
	}

	public float GetZhanLi()
	{
		float num = 0f;
		if (m_AttriManager != null)
		{
			int num2 = m_AttriManager.GetAttriResult(AttriType.HpMax);
			int attriResult = m_AttriManager.GetAttriResult(AttriType.MpMax);
			if (Tools.HasAttribute(NpcGender(), 16) || Tools.HasAttribute(NpcGender(), 64))
			{
				NpcAttriDynamic info = NpcAttriDynamic.GetInfo(this);
				if (info != null)
				{
					Dictionary<AttriType, int> extralValueDir = NpcAttriDynamic.GetExtralValueDir(info, this);
					if (extralValueDir.ContainsKey(AttriType.ATTRI_PCT_START))
					{
						num2 = (int)((float)num2 / ((float)(100 + extralValueDir[AttriType.ATTRI_PCT_START]) / 100f));
					}
					if (extralValueDir.ContainsKey((AttriType)1001))
					{
						num2 = (int)((float)num2 / ((float)(100 + extralValueDir[(AttriType)1001]) / 100f));
					}
				}
			}
			num += (float)num2;
			num += (float)(attriResult * 3);
			num += (float)(m_AttriManager.GetAttriResult(AttriType.WaiAttack) * 8);
			num += (float)(m_AttriManager.GetAttriResult(AttriType.NeiAttack) * 8);
			num += (float)m_AttriManager.GetAttriResult(AttriType.WaiDefence) * 7.2f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.NeiDefence) * 7.2f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Hit) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Dodge) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.ZhuXin) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.YuXin) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.YaoHai) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.HuaJie) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Yin) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Yang) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Gang) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Rou) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Du) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.QingGongMax) * 10f;
		}
		return num;
	}

	public float GetPlayerZhanLi()
	{
		float num = 0f;
		if (m_AttriManager != null)
		{
			int attriResult = m_AttriManager.GetAttriResult(AttriType.HpMax);
			int attriResult2 = m_AttriManager.GetAttriResult(AttriType.MpMax);
			num += (float)attriResult / 100f;
			num += (float)(attriResult2 * 3) / 100f;
			num += (float)(m_AttriManager.GetAttriResult(AttriType.WaiAttack) * 8);
			num += (float)(m_AttriManager.GetAttriResult(AttriType.NeiAttack) * 8);
			num += (float)m_AttriManager.GetAttriResult(AttriType.WaiDefence) * 7.2f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.NeiDefence) * 7.2f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Hit) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Dodge) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.ZhuXin) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.YuXin) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.YaoHai) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.HuaJie) * 10f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Yin) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Yang) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Gang) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Rou) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.Du) * 4f;
			num += (float)m_AttriManager.GetAttriResult(AttriType.QingGongMax) * 10f;
		}
		return num;
	}

	public int GetMystiqueEffectPoint(long id)
	{
		if (m_MystiqueUsePoint == null)
		{
			return 0;
		}
		m_MystiqueUsePoint.TryGetValue(id, out var value);
		return value;
	}

	public void SetMystiqueEffectPoint(long id, int point)
	{
		if (m_MystiqueUsePoint == null)
		{
			m_MystiqueUsePoint = new Dictionary<long, int>();
		}
		m_MystiqueUsePoint[id] = point;
	}

	public void ModifyMystiqueEffectPoint(long id, int point)
	{
		if (m_MystiqueUsePoint == null)
		{
			m_MystiqueUsePoint = new Dictionary<long, int>();
		}
		if (!m_MystiqueUsePoint.ContainsKey(id))
		{
			m_MystiqueUsePoint.Add(id, 0);
		}
		m_MystiqueUsePoint[id] = Mathf.Max(m_MystiqueUsePoint[id] + point, 0);
	}

	public long GetMaxMystique()
	{
		if (m_MystiqueUsePoint == null || m_MystiqueUsePoint.Count == 0)
		{
			return -1L;
		}
		long num = -1L;
		foreach (long key in m_MystiqueUsePoint.Keys)
		{
			if (m_MystiqueUsePoint[key] <= 0)
			{
				continue;
			}
			if (num == -1)
			{
				num = key;
			}
			if (m_MystiqueUsePoint[key] <= 0)
			{
				continue;
			}
			if (m_MystiqueUsePoint[key] > m_MystiqueUsePoint[num])
			{
				num = key;
			}
			else if (m_MystiqueUsePoint[key] == m_MystiqueUsePoint[num])
			{
				if (Mystique.GetInfo(key).level > Mystique.GetInfo(num).level)
				{
					num = key;
				}
				else if (Mystique.GetInfo(key).level == Mystique.GetInfo(num).level)
				{
					num = ((num < key) ? num : key);
				}
			}
		}
		if (num != -1)
		{
			return num;
		}
		return -1L;
	}

	public NpcSpellContainer GetNpcSpellContainer()
	{
		NpcSpellContainer result = null;
		if (IsRandomNpc())
		{
			MenPaiRdm infoById = MenPaiRdm.GetInfoById(genreid);
			if (infoById != null && infoById.spellContainerRdm != 0)
			{
				result = NpcSpellContainer.GetInfoById(infoById.spellContainerRdm);
			}
		}
		else if (m_NpcFight != null && m_NpcFight.spellContainer != null)
		{
			result = NpcSpellContainer.GetInfoById(m_NpcFight.spellContainer[0]);
		}
		return result;
	}

	public bool HavePingJing()
	{
		for (int i = 34; i <= 65; i++)
		{
			int attriResult = m_AttriManager.GetAttriResult((AttriType)i);
			if (Tools.LVL_GRADE.Contains(attriResult) && attriResult != Tools.LVL_GRADE.Last())
			{
				return true;
			}
		}
		return false;
	}

	public int GetPingJingAttritype()
	{
		for (int i = 34; i <= 65; i++)
		{
			int attriResult = m_AttriManager.GetAttriResult((AttriType)i);
			if (Tools.LVL_GRADE.Contains(attriResult) && attriResult != Tools.LVL_GRADE.Last())
			{
				return i;
			}
		}
		return -1;
	}

	public void TuPoPingJing(int attritype)
	{
		int attriResult = m_AttriManager.GetAttriResult((AttriType)attritype);
		if (attriResult < Tools.LVL_GRADE.Last() && Tools.LVL_GRADE.Contains(attriResult))
		{
			attriResult++;
			m_AttriManager.SetAttriField((AttriType)attritype, attriResult, 0, Tools.LVL_GRADE.Last());
		}
	}

	public void InitLoad()
	{
		if (m_bInitLoad)
		{
			return;
		}
		m_bInitLoad = true;
		if (WorldManager.Instance.IsPlayer(guid))
		{
			if (m_StuntManager != null)
			{
				m_StuntManager.InitLoad();
			}
			if (m_MiJiMgr != null)
			{
				m_MiJiMgr.InitLoad();
			}
		}
		else if (TeamManager.Instance != null && TeamManager.Instance.IsInPlayerTeam(guid) && m_MiJiMgr != null)
		{
			m_MiJiMgr.InitLoad();
		}
		if (IsNormalNpc() && !isTeamFlag)
		{
			InitNpcAtt();
		}
		if (m_SpellManager != null)
		{
			m_SpellManager.InitLoad();
		}
		if (m_itemStorage != null)
		{
			m_itemStorage.InitLoad();
			if (!m_itemStorage.HasItem() && m_NpcPrototype != null)
			{
				InitNpcStorage();
				InitNpcBag();
				InitNpcEquip();
				InitNpcSpawnPointShenBing();
			}
			if (!IsRandomNpc() && m_InitComponent && needRefreshNpcItemSpecial && ItemPrototype.mTemplateListRandomSpecial.ContainsKey(protoGuid))
			{
				Dictionary<long, int> dictionary = new Dictionary<long, int>();
				foreach (KeyValuePair<long, int> item in ItemPrototype.mTemplateListRandomSpecial[protoGuid])
				{
					if (m_itemStorage.GetItemCount(item.Key) <= 0 && !ItemStorage.m_itemRandomCreateCount.ContainsKey(item.Key))
					{
						dictionary.Add(item.Key, item.Value);
					}
				}
				if (dictionary.Count > 0)
				{
					int maxCount = 10;
					int normalZhongLeiCount = 0;
					int specialZhongLeiCount = 0;
					m_itemStorage.CreateRandomNpcItems(dictionary, ref maxCount, ref normalZhongLeiCount, ref specialZhongLeiCount, isFromSepcial: true);
				}
			}
			needRefreshNpcItemSpecial = false;
		}
		if (m_AttriManager != null)
		{
			m_AttriManager.InitLoad();
			m_AttriManager.SetDirty();
		}
		if (m_WordEntryManager != null)
		{
			m_WordEntryManager.ReCalWordEntry();
			m_AttriManager.SetDirty();
		}
		if (m_SpellManager != null)
		{
			m_SpellManager.RefreshVirtualSpellPianXiang();
		}
		if (m_GuanTongManager != null)
		{
			m_GuanTongManager.InitLoad();
			if (m_JingMaiEditManager != null)
			{
				m_JingMaiEditManager.InitLoad();
			}
		}
	}

	public void RemoveTalent(int talentId)
	{
		if (m_TalentList != null)
		{
			m_TalentList.Remove(talentId);
			m_UnitController.RemoveSpellAuraBySpellEffectId(talentId);
		}
	}

	public void InitTalentlist()
	{
		if (m_TalentList == null)
		{
			m_TalentList = new List<int>();
		}
	}

	public void AddTalent(int talentId)
	{
		if (m_TalentList != null && m_TalentList.Contains(talentId))
		{
			return;
		}
		InitTalentlist();
		m_TalentList.Add(talentId);
		Talentprotype infoById = Talentprotype.GetInfoById(talentId);
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage != null && infoById.addItemId != null)
		{
			int num = new System.Random().Next(0, infoById.addItemId.Length);
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(infoById.addItemId[num]);
			if (itemPrototype != null)
			{
				new Item().Create(itemPrototype);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, infoById.addItemCount);
			}
		}
		ApplyTalents();
	}

	public void ApplyTalents()
	{
		if (m_AttriManager == null || m_SpellManager == null || m_itemStorage == null || !(m_UnitController != null) || m_TalentList == null)
		{
			return;
		}
		foreach (int talent in m_TalentList)
		{
			Talentprotype infoById = Talentprotype.GetInfoById(talent);
			if (infoById != null)
			{
				m_UnitController.CastEffect(infoById.effectId, null, 0L);
			}
		}
	}

	public PIANXIANG_STATE GetMaxPianXiangState()
	{
		PIANXIANG_STATE result = PIANXIANG_STATE.PV_YIN;
		if (m_AttriManager != null)
		{
			new Dictionary<int, int>();
			int num = m_AttriManager.GetAttriResult(AttriType.Yin);
			AttriType attriType = AttriType.Yin;
			for (int i = 29; i <= 32; i++)
			{
				int attriResult = m_AttriManager.GetAttriResult((AttriType)i);
				if (attriResult > num)
				{
					num = attriResult;
					attriType = (AttriType)i;
				}
			}
			switch (attriType)
			{
			case AttriType.Yin:
				result = PIANXIANG_STATE.PV_YIN;
				break;
			case AttriType.Yang:
				result = PIANXIANG_STATE.PV_YANG;
				break;
			case AttriType.Gang:
				result = PIANXIANG_STATE.PV_GANG;
				break;
			case AttriType.Rou:
				result = PIANXIANG_STATE.PV_ROU;
				break;
			case AttriType.Du:
				result = PIANXIANG_STATE.PV_DU;
				break;
			}
		}
		return result;
	}

	public void FollowNpc(long npcId, bool follow = true)
	{
		if (follow)
		{
			if (WorldManager.Instance.GetUnit(npcId) != null)
			{
				m_FollowNpcId = npcId;
				m_Following = true;
			}
		}
		else
		{
			m_FollowNpcId = 0L;
			m_Following = false;
		}
	}

	public bool IsChongWu()
	{
		return m_NpcChongWuPrototype != null;
	}

	public bool IsCaoYao()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MINE && (m_NpcPrototype.npcAttribute & 0x400) != 0)
		{
			return true;
		}
		return false;
	}

	public bool IsKuangShi()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_MINE && (m_NpcPrototype.npcAttribute & 0x800) != 0)
		{
			return true;
		}
		return false;
	}

	public bool IsKeJiaoHuWuTi()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_JustDoChat)
		{
			return true;
		}
		return false;
	}

	public void SetDead(bool isDead)
	{
		m_bDead = isDead;
	}

	public void AddShuanMingBuffId(int buffid)
	{
		if (!m_ShuanMingBuffIds.Contains(buffid))
		{
			m_ShuanMingBuffIds.Add(buffid);
		}
	}

	public bool HaveShuanMingBuffId()
	{
		if (m_UnitController != null && m_ShuanMingBuffIds.Count > 0 && m_UnitController.m_ApplyedAuras.Where((SpellAura e) => e != null && e.m_SpellEffect != null && m_ShuanMingBuffIds.Contains(e.m_SpellEffect.id)).Count() > 0)
		{
			return true;
		}
		return false;
	}

	public void GMLingWuMiJi(int _itemId, int _index)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(_itemId);
		if (itemPrototype != null)
		{
			Item item = new Item();
			item.m_pProtoId = _itemId;
			item.Create(itemPrototype);
			m_MiJiMgr.Add(item);
			List<long> list = (from e in MiJiPage.GetPageListByGroupId(itemPrototype.GetMijiGroupId())
				select e.misvalue).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				LingWuMiJi(list[num], _index);
			}
		}
	}

	public void LingWuMiJi(long _spellId, int _index)
	{
		MiJi_graph.allNodeInfoDic.TryGetValue(_spellId, out var value);
		if (value == null)
		{
			return;
		}
		MiJiNodeInfo miJiNodeInfo = value[_index];
		if (m_MiJiMgr.m_graphMgr.UpGradeNode(miJiNodeInfo.graphGroupId, miJiNodeInfo.nodeGroupId, bCheck: false, bForceUpdate: false, bForceFromScript: true))
		{
			if (_index == 0)
			{
				m_SpellManager.LearnSpell(_spellId);
			}
			for (int i = 0; i < MiJi_graph.allNodeInfoDic[_spellId].Count; i++)
			{
				MiJiNodeInfo miJiNodeInfo2 = MiJi_graph.allNodeInfoDic[_spellId][i];
				long nodeId = m_MiJiMgr.m_graphMgr.GetNodeId(miJiNodeInfo2.nodeGroupId);
				m_MiJiMgr.m_graphMgr.UpGradeNodeAddEffect(_spellId, nodeId);
			}
		}
	}

	public bool IsHongMingGuai()
	{
		return (m_NpcPrototype.npcAttribute & 2) != 0;
	}

	public bool IsRandomWuGuanNpc()
	{
		return m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_RANDOM_NOJUEDOU;
	}

	public bool IsJailNpc()
	{
		if (m_NpcPrototype != null && m_NpcPrototype.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL)
		{
			return m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_Jail;
		}
		return false;
	}

	public void AddJailNpc(long _guid)
	{
		m_JailNpcId = _guid;
	}

	public void LeaveJailNpc()
	{
		m_JailNpcId = 0L;
	}

	public List<long> GetCanStealLearnSpellList()
	{
		List<long> learntSpellByType = m_SpellManager.GetLearntSpellByType(SpellType.ST_AOYI);
		learntSpellByType.AddRange(m_SpellManager.GetLearntSpellByType(SpellType.ST_ZHAOSHI));
		if (m_NpcFight != null)
		{
			learntSpellByType.AddRange(NpcFight.GetNpcSpell(m_NpcFight, SpellType.ST_AOYI));
			learntSpellByType.AddRange(NpcFight.GetNpcSpell(m_NpcFight, SpellType.ST_ZHAOSHI));
		}
		return learntSpellByType;
	}

	public List<long> GetLearntSpellByType(SpellType spellType, TAOLU_TYPE taoluType)
	{
		List<long> list = null;
		if (m_SpellManager != null)
		{
			list = m_SpellManager.GetLearntSpellByType(spellType, taoluType);
		}
		if (m_NpcFight != null)
		{
			if (list == null)
			{
				list = new List<long>();
			}
			foreach (long item in NpcFight.GetNpcSpell(m_NpcFight, SpellType.ST_GONGTI))
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item);
				if (spellProtype != null)
				{
					if (taoluType == TAOLU_TYPE.TAOLU_NULL)
					{
						list.Add(item);
					}
					else if (spellProtype.taoluType == (int)taoluType)
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	public int GetMaxSoldierNumer()
	{
		return GetMenPai().GetMaxSoldierNumberByNpc(guid);
	}

	public void GetWeaponType()
	{
		if (IsAnimal())
		{
			return;
		}
		if (!IsRandomNpc())
		{
			ItemEquip value = null;
			if (m_NpcPrototype.equipValue != null && m_NpcPrototype.equipValue.Length != 0)
			{
				for (int i = 0; i < m_NpcPrototype.equipValue.Length; i++)
				{
					if (ItemEquip.mTemplateList.TryGetValue(m_NpcPrototype.equipValue[i], out value) && value.partTypeId == 1)
					{
						weaponLimitType = (ItemEquip.EQUIP_SUBTYPE)value.subTypeId;
						if (weaponLimitType >= ItemEquip.EQUIP_SUBTYPE.ES_YIN_LV || weaponLimitType < ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START)
						{
							weaponLimitType = ItemEquip.EQUIP_SUBTYPE.ES_BO_JI;
						}
						return;
					}
				}
			}
			weaponLimitType = ItemEquip.EQUIP_SUBTYPE.ES_BO_JI;
		}
		else if (m_SpellManager != null)
		{
			TAOLU_TYPE curTaoluType = m_SpellManager.curTaoluType;
			if (curTaoluType == TAOLU_TYPE.TAOLU_NULL || curTaoluType == TAOLU_TYPE.TAOLU_TONGYONG)
			{
				weaponLimitType = ItemEquip.EQUIP_SUBTYPE.ES_BO_JI;
			}
			else
			{
				weaponLimitType = (ItemEquip.EQUIP_SUBTYPE)curTaoluType;
			}
		}
		else
		{
			weaponLimitType = ItemEquip.EQUIP_SUBTYPE.ES_BO_JI;
		}
	}

	public void SetShopItemPriceBuy(long itemid, int value, int type)
	{
		foreach (ShopStoreItemData item in Singleton<ShopStoreSystem>.Instance.OnEnterShopMode(guid, m_NpcPrototype.shopID))
		{
			if (item.itemid == itemid)
			{
				switch (type)
				{
				case 0:
					item.price += value;
					break;
				case 1:
					item.price = value;
					break;
				}
			}
		}
	}

	public void SetShopItemPriceSell(long itemid, int value, int type)
	{
		if (m_ShopItemPriceDir == null)
		{
			m_ShopItemPriceDir = new Dictionary<long, int>();
		}
		if (!m_ShopItemPriceDir.ContainsKey(itemid))
		{
			m_ShopItemPriceDir.Add(itemid, 0);
		}
		switch (type)
		{
		case 0:
			m_ShopItemPriceDir[itemid] += value;
			break;
		case 1:
			m_ShopItemPriceDir[itemid] = value;
			break;
		}
	}

	public int GetShopItemPrice(long itemid)
	{
		if (m_ShopItemPriceDir == null)
		{
			return 0;
		}
		if (m_ShopItemPriceDir.ContainsKey(itemid))
		{
			return m_ShopItemPriceDir[itemid];
		}
		return 0;
	}

	public void RemoveEntrust()
	{
		m_EntrustManager.FailEntrust();
	}
}
