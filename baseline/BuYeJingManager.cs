using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class BuYeJingManager : Singleton<BuYeJingManager>
{
	public enum AuctionType
	{
		NONE,
		FULL,
		PARTIAL,
		ENTRUST
	}

	public static int m_YunYanNpcId = 45295;

	public static int m_JingYuZhuId = 37148;

	public static int m_LongJiaoLingItemId = 65001;

	public double m_JingYuZhuRefreshTime;

	public bool m_IsJingYuZhuEventRuning;

	public float m_JingYuZhuRefreshInterval = 21600f;

	public bool m_initcheck;

	private bool m_Inited;

	private float m_ManagerUpdateInterval = 1f;

	private float m_ManagerLastUpdateTime;

	public List<long> m_UsedJingYuZhuPoint = new List<long>();

	public List<long> m_UsedNpcSpawnPoint = new List<long>();

	public List<JingYuZhuInfo> m_JingYuZhuInfos = new List<JingYuZhuInfo>();

	private double m_LastZhengDuoLeiDidTime;

	public bool m_ZhengDuoLeiDoing;

	public int m_ZhengDuoLeiShengLi;

	public bool m_PKViewContinue;

	public bool m_ZhengDuoLeiPlayerDead;

	public UnitEntity m_ZhengDuoLeiScriptEntity = new UnitEntity();

	public List<long> m_ZhengDuoLeiRefreshRandomNpcIds = new List<long>();

	public List<long> m_ZhengDuoLeiShowedNpc = new List<long>();

	public bool m_PaiMaiHangDoing;

	public int m_LastPaiMaiHangStartMonth;

	public int m_LastPaiMaiHangStartDay;

	public int m_LastPaiMaiHangStartYear;

	public List<Item> m_ListingItems = new List<Item>();

	public List<Item> m_PaiMaiHangJingPaiItems = new List<Item>();

	public bool hasChecked;

	public List<long> m_PaiMaiHangShoedNpc = new List<long>();

	public int m_PaiMaiHangRefreshTime;

	public double m_PaiMaiHangCurrentLunCiStartTime;

	public int m_PaiMaiHangCurrentLunCi;

	public static int HuaFeiMoney = 0;

	public static int HuaFeiLongJiaoLing = 0;

	private List<PaiMaiHangPaoPaoInfo> m_PaiMaiHangPaoPaoInfos = new List<PaiMaiHangPaoPaoInfo>();

	private List<long> m_IsDoingPopNpcIds = new List<long>();

	private Dictionary<long, float> m_IsDoingPopNpcIdAndTime = new Dictionary<long, float>();

	public Dictionary<int, int> m_JueYingLouShaShouGuYongCiShu = new Dictionary<int, int>();

	private bool m_IsResetJingYuZhuNpcPos;

	public bool needRefreshBox;

	public bool isFirstAuctionNew = true;

	public bool isFirstAuctionNewTalk = true;

	public AuctionType auctionType;

	public List<Item> auctionItemList = new List<Item>();

	public Item finalAuctionItem;

	private Dictionary<long, long> auctionNpcSpawnDict = new Dictionary<long, long>();

	public Dictionary<long, List<Item>> npcItemDict = new Dictionary<long, List<Item>>();

	public Dictionary<long, List<long>> npcRobQuestDict = new Dictionary<long, List<long>>();

	public List<ListingItemDealData> listingItemDealInfos = new List<ListingItemDealData>();

	public static int MAX_LISTING_COUNT = 12;

	public static int[] HaoGanCheck = new int[3] { 15, 25, 50 };

	public static int[] PointCheck = new int[3] { 20, 30, 45 };

	public static int[] MoneyCheck = new int[3] { 0, 500, 1000 };

	public static int[] LongJiaoLingCheck = new int[3] { 0, 10, 15 };

	private bool IsLoadComplete;

	public bool InAuctionProgress { get; private set; }

	public new void Init()
	{
		m_Inited = true;
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public void CheckBuYeJi(UnitEntity entity)
	{
		bool flag = false;
		foreach (JingYuZhuInfo jingYuZhuInfo in m_JingYuZhuInfos)
		{
			if (jingYuZhuInfo.npcId == entity.guid)
			{
				if (jingYuZhuInfo.posId != 0L)
				{
					m_UsedJingYuZhuPoint.Remove(jingYuZhuInfo.posId);
				}
				else if (jingYuZhuInfo.spawnPointId != 0L)
				{
					m_UsedNpcSpawnPoint.Remove(jingYuZhuInfo.spawnPointId);
					RandomNpcManager.Instance.RemoveSpawnPointEntity(jingYuZhuInfo.spawnPointId);
				}
				flag = true;
				break;
			}
		}
		if (flag && entity is TreasureEntity)
		{
			needRefreshBox = true;
		}
	}

	public void ManagerUpdate()
	{
		if (WorldManager.Instance.isInRefreshJingYuZhuInfosEnum || WorldManager.Instance.isInCheckJingYuZhuRefreshEnum || WorldManager.Instance.m_PlayerEntity == null || MySceneManager.Instance.IsLoading())
		{
			return;
		}
		if (!m_Inited)
		{
			Init();
		}
		if (Time.time - m_ManagerLastUpdateTime < m_ManagerUpdateInterval)
		{
			return;
		}
		m_ManagerLastUpdateTime = Time.time;
		LoadComplete();
		if (!m_initcheck && m_JingYuZhuInfos.Count + WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) < 5)
		{
			CheckJingYuZhuRefresh();
		}
		else
		{
			RefreshJingYuZhuInfos();
		}
		if (needRefreshBox)
		{
			RefreshOneJingYuZhuBaoXiangNpc();
			needRefreshBox = false;
		}
		if (m_JingYuZhuInfos.Count > 0)
		{
			m_initcheck = true;
		}
		CheckZhengDuoLeiPopNpcIsCreatedAndPop();
		if (m_PaiMaiHangDoing || InAuctionProgress)
		{
			if (WorldManager.Instance.GetEntity(m_YunYanNpcId) != null && PlayerController.Instance != null && Vector3.Distance(PlayerController.Instance.Position, WorldManager.Instance.GetEntity(m_YunYanNpcId).savePos) <= 15f)
			{
				AudioController.PlayMusic("bgm_juqing_pinghe");
			}
			if (!AppGame.Instance.UseNewAuctionHouse)
			{
				CheckLunCi();
			}
			CheckRandomNpcPaoPao();
		}
		if (!m_IsResetJingYuZhuNpcPos)
		{
			SetJingYuZhuNpcPos();
		}
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.QUEST_FINISH:
			if (args.Params.Count > 0 && args.Params[0] is QuestLog && AppGame.Instance.mbRandomNpc)
			{
				CheckJingYuZhuRefresh();
			}
			break;
		case MPETypes.ENTITY_REMOVED:
			if (args.Params.Count > 0 && args.Params[0] is NpcEntity)
			{
				NpcEntity npcEntity = args.Params[0] as NpcEntity;
				if (npcEntity.IsRandomNpc() && npcEntity.m_itemStorage != null && npcEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) > 0)
				{
					RefreshJingYuZhuInfos();
				}
			}
			break;
		case MPETypes.BAG_ADD_ITEM:
			if (args.Params.Count >= 2 && args.Params[0] is Item && args.Params[1] is NpcEntity)
			{
				Item item = args.Params[0] as Item;
				if ((args.Params[1] as NpcEntity).IsRandomNpc() && item.m_pProtoId == m_JingYuZhuId)
				{
					RefreshJingYuZhuInfos();
				}
			}
			break;
		}
		return true;
	}

	private void CheckJingYuZhuRefresh()
	{
		List<EntrustEventPrototype> value = null;
		if (EntrustEventPrototype.mTemplateList_GroupByType.TryGetValue(4, out value))
		{
			List<EntrustEventPointPrototype> value2 = null;
			if (EntrustEventPointPrototype.mTemplateListByType.TryGetValue(234, out value2) && m_JingYuZhuInfos.Count + WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) < 5 && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
			{
				WorldManager.Instance.CheckJingYuZhuRefresh();
				m_initcheck = true;
			}
		}
	}

	public bool RefreshOneJingYuZhuBaoXiangNpc()
	{
		List<EntrustEventPointPrototype> value = null;
		if (!EntrustEventPointPrototype.mTemplateListByType.TryGetValue(234, out value))
		{
			return false;
		}
		if (value.Count < 3)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("随机找3个点type为233 EEPT_BUYEJING_JINGYUZHU 刷宝箱，点不够");
			}
			return false;
		}
		bool result = false;
		for (int i = 0; i < 1; i++)
		{
			EntrustEventPointPrototype entrustEventPointPrototype = value[UnityEngine.Random.Range(0, value.Count)];
			if (m_UsedJingYuZhuPoint.Contains(entrustEventPointPrototype.id))
			{
				i--;
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) < 5)
			{
				long realPointId = RandomNpcManager.Instance.SingleRefresh(400007L, needUpdateOnce: true);
				long num = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(num) as NpcEntity;
				npcEntity.savePos = entrustEventPointPrototype.GetPos();
				npcEntity.SetUnitEntityActive(active: true);
				if (npcEntity.m_UnitController != null && npcEntity.m_UnitController is NpcController)
				{
					(npcEntity.m_UnitController as NpcController).SetPosition(entrustEventPointPrototype.GetPos(), findFhy: false, savePos: true);
				}
				JingYuZhuInfo jingYuZhuInfo = new JingYuZhuInfo();
				jingYuZhuInfo.npcId = num;
				jingYuZhuInfo.isRandomNpc = false;
				m_JingYuZhuInfos.Add(jingYuZhuInfo);
				m_UsedJingYuZhuPoint.Add(entrustEventPointPrototype.id);
				result = true;
			}
		}
		return result;
	}

	public void ShowJingYuZhuFeige()
	{
		UnitEntity item = null;
		UnitEntity item2 = null;
		UnitEntity item3 = null;
		UnitEntity item4 = null;
		UnitEntity item5 = null;
		List<UnitEntity> list = new List<UnitEntity> { item, item2, item3, item4, item5 };
		bool flag = false;
		int num = 0;
		for (int num2 = m_JingYuZhuInfos.Count - 1; num2 >= 0; num2--)
		{
			JingYuZhuInfo jingYuZhuInfo = m_JingYuZhuInfos[num2];
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat($"jingYuZhuInfo {jingYuZhuInfo.npcId} {jingYuZhuInfo.isRandomNpc}");
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					continue;
				}
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(jingYuZhuInfo.npcId) as NpcEntity;
				TreasureEntity treasureEntity = npcEntity as TreasureEntity;
				if (npcEntity == null)
				{
					m_JingYuZhuInfos.Remove(jingYuZhuInfo);
					flag = true;
				}
				else if (npcEntity.IsDead() || WorldManager.Instance.IsPlayerTeamMember(jingYuZhuInfo.npcId) || npcEntity.savePos.x >= 2500f || npcEntity.savePos.z >= 2500f || npcEntity.IsHongMingGuai())
				{
					flag = true;
					Item firstItem = npcEntity.m_itemStorage.GetFirstItem(m_JingYuZhuId);
					npcEntity.m_itemStorage.RemoveItem(firstItem, firstItem.Amount_NOS);
					m_JingYuZhuInfos.Remove(jingYuZhuInfo);
					if (jingYuZhuInfo.spawnPointId > 0)
					{
						WorldManager.Instance.RemoveEntity(jingYuZhuInfo.npcId);
					}
				}
				else if (treasureEntity != null && !treasureEntity.bWaitForOpen)
				{
					flag = true;
					m_JingYuZhuInfos.Remove(jingYuZhuInfo);
					WorldManager.Instance.RemoveEntity(jingYuZhuInfo.npcId);
				}
				else if (treasureEntity != null)
				{
					list[i] = npcEntity;
					num++;
				}
				else if (!jingYuZhuInfo.isStolen)
				{
					list[i] = npcEntity;
					num++;
					if (npcEntity.m_itemStorage != null && npcEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) <= 0)
					{
						npcEntity.m_itemStorage.CreateAndAddByItemId(m_JingYuZhuId, 1);
					}
				}
				break;
			}
		}
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) + num < 5)
		{
			flag = true;
		}
		if (flag)
		{
			RefreshJingYuZhuInfos();
			ShowJingYuZhuFeige();
			return;
		}
		List<long> list2 = new List<long>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(LocalString.jingyuzhuprefix);
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != null)
			{
				string text = new Vector2(list[j].savePos.x, list[j].savePos.z).ToString("F0");
				if (list[j] is TreasureEntity)
				{
					stringBuilder.Append(LocalString.box + " " + text + "  ");
				}
				else if (list[j] is NpcEntity npcEntity2)
				{
					stringBuilder.Append(npcEntity2.GetNpcName() + " : " + text + "  ");
				}
				else
				{
					stringBuilder.Append(text + "，");
				}
				list[j].isActive = true;
				num++;
				list2.Add(list[j].guid);
			}
		}
		stringBuilder.Append(LocalString.jingyuzhusuffix);
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) + num < 5)
		{
			stringBuilder.Clear();
			stringBuilder.Append(LocalString.jingyuzhuxiaoxi);
			list2.Insert(0, -1L);
		}
		else if (num == 0)
		{
			stringBuilder.Clear();
			stringBuilder.Append(LocalString.jingyuzhuxiaoxi2);
			list2.Insert(0, -2L);
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(45858L, MailType.MT_INCOMEMAIL, MailSubType.INCOME_京谕珠散落至天下各处, -1, stringBuilder.ToString(), 0, 0f, null, list2);
	}

	public int GetRemainJingYuZhuCount()
	{
		int num = 0;
		foreach (JingYuZhuInfo jingYuZhuInfo in m_JingYuZhuInfos)
		{
			if (jingYuZhuInfo.isRandomNpc)
			{
				if (!jingYuZhuInfo.isStolen)
				{
					num++;
				}
			}
			else if (WorldManager.Instance.GetEntity(jingYuZhuInfo.npcId) as NpcEntity is TreasureEntity { bWaitForOpen: not false })
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshJingYuZhuInfos()
	{
		WorldManager.Instance.RefreshJingYuZhuInfos();
	}

	public void OnJingYuZhuEventFinished()
	{
		m_UsedJingYuZhuPoint.Clear();
		m_UsedNpcSpawnPoint.Clear();
		foreach (JingYuZhuInfo jingYuZhuInfo in m_JingYuZhuInfos)
		{
			WorldManager.Instance.RemoveEntity(jingYuZhuInfo.npcId);
			if (jingYuZhuInfo.spawnPointId != 0L)
			{
				RandomNpcManager.Instance.RemoveSpawnPointEntity(jingYuZhuInfo.spawnPointId);
			}
		}
		m_JingYuZhuInfos.Clear();
		m_JingYuZhuRefreshTime = PlayerQuest.mainQuestTimeSecond;
		m_IsJingYuZhuEventRuning = false;
		m_IsResetJingYuZhuNpcPos = false;
		MPEventManager.Instance.AddNewEvent(MPETypes.JingYuZhuEnd);
	}

	private void SetJingYuZhuNpcPos()
	{
		UnitEntity unitEntity = null;
		long num = -1L;
		foreach (JingYuZhuInfo jingYuZhuInfo in m_JingYuZhuInfos)
		{
			unitEntity = WorldManager.Instance.GetEntity(jingYuZhuInfo.npcId);
			if (unitEntity == null)
			{
				continue;
			}
			num = WayPoint.GetClosestPointIndex(unitEntity.savePos);
			WayPoint value;
			if (num == -1)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"京谕珠相关Npc{unitEntity.guid}在其所在位置{unitEntity.savePos}附近找不到合适的wayPoint点");
				}
			}
			else if (WayPoint.mTemplateList.TryGetValue(num, out value))
			{
				if (unitEntity.m_Controller != null)
				{
					unitEntity.m_Controller.SetPosition(value.position);
				}
				else
				{
					unitEntity.savePos = value.position;
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"查找不到Id为{num}的WayPoint点");
			}
		}
		m_IsResetJingYuZhuNpcPos = true;
	}

	public void OnJingYuZhuStolen(long npcId)
	{
		foreach (JingYuZhuInfo jingYuZhuInfo in m_JingYuZhuInfos)
		{
			if (jingYuZhuInfo.npcId == npcId)
			{
				jingYuZhuInfo.isStolen = true;
				break;
			}
		}
	}

	public bool CheckCurrentMonthZhengDuoLeiDid()
	{
		double mainQuestTimeSecond = PlayerQuest.mainQuestTimeSecond;
		int gameTimeMonth = Tools.GetGameTimeMonth(mainQuestTimeSecond);
		Tools.GetGameTimeDay(mainQuestTimeSecond);
		int gameTimeMonth2 = Tools.GetGameTimeMonth(m_LastZhengDuoLeiDidTime);
		int gameTimeDay = Tools.GetGameTimeDay(m_LastZhengDuoLeiDidTime);
		if (gameTimeMonth == gameTimeMonth2 && gameTimeDay >= 14 && gameTimeDay < 20)
		{
			return true;
		}
		return false;
	}

	public bool CheckIsCanDoZhengDuoLei()
	{
		if (AppGame.Instance.skipZhengDuoLeiCheck)
		{
			return true;
		}
		_ = WorldManager.Instance.m_PlayerEntity.m_GameTimeMonth;
		int gameTimeDay = WorldManager.Instance.m_PlayerEntity.m_GameTimeDay;
		if (CheckCurrentMonthZhengDuoLeiDid())
		{
			return false;
		}
		if (gameTimeDay >= 14 && gameTimeDay < 20)
		{
			return true;
		}
		return false;
	}

	public void StartZhengDuoLei()
	{
		m_ZhengDuoLeiDoing = true;
		m_ZhengDuoLeiPlayerDead = false;
		m_ZhengDuoLeiShengLi = 0;
		m_LastZhengDuoLeiDidTime = PlayerQuest.mainQuestTimeSecond;
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -1000);
	}

	public void FinishZhengDuoLei()
	{
		m_ZhengDuoLeiDoing = false;
		m_ZhengDuoLeiPlayerDead = false;
		m_ZhengDuoLeiShengLi = 0;
	}

	public void CreateLeiTaiNpc(int spwanPointId, int jingjie)
	{
		int num = ((m_ZhengDuoLeiShengLi % 2 == 0) ? spwanPointId : (spwanPointId + 1));
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>
		{
			{
				0,
				new List<int> { 87564, 87565, 87566, 87567 }
			},
			{
				1,
				new List<int> { 87568, 87569, 87570, 87571 }
			},
			{
				2,
				new List<int> { 87500, 87502, 87504, 87506 }
			},
			{
				3,
				new List<int> { 87508, 87510, 87512, 87514 }
			},
			{
				4,
				new List<int> { 87516, 87518, 87520, 87522 }
			},
			{
				5,
				new List<int> { 87524, 87526, 87528, 87530 }
			},
			{
				6,
				new List<int> { 87532, 87534, 87536, 87538 }
			},
			{
				7,
				new List<int> { 87540, 87542, 87544, 87546 }
			},
			{
				8,
				new List<int> { 87556, 87558, 87560, 87562 }
			},
			{
				9,
				new List<int> { 87572, 87573, 87574, 87575 }
			}
		};
		Dictionary<int, int> obj = new Dictionary<int, int>
		{
			{ 0, 1 },
			{ 1, 2 },
			{ 2, 3 },
			{ 3, 4 },
			{ 4, 5 },
			{ 5, 6 },
			{ 6, 7 },
			{ 7, 8 },
			{ 8, 10 },
			{ 9, 12 }
		};
		int presetId = 0;
		if (dictionary.TryGetValue(m_ZhengDuoLeiShengLi, out var value))
		{
			presetId = value[UnityEngine.Random.Range(0, value.Count)];
		}
		int value2 = (sbyte)Mathf.Min(jingjie + m_ZhengDuoLeiShengLi, 13);
		obj.TryGetValue(m_ZhengDuoLeiShengLi, out value2);
		m_ZhengDuoLeiRefreshRandomNpcIds.Clear();
		long spwanId = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true, presetId);
		List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(spwanId);
		if (npcGuidListRef == null || npcGuidListRef.Count <= 0 || WorldManager.Instance.GetEntity(npcGuidListRef[0].guid) == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"创建水机npc时 npc模板id {presetId} 创建不出来npc");
			}
			spwanId = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true);
			npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(spwanId);
		}
		AppGame.Instance.WaitTimeDo(1f, delegate
		{
			List<SpawnPointChild> npcGuidListRef2 = RandomNpcManager.Instance.GetNpcGuidListRef(spwanId);
			if ((npcGuidListRef2 == null || npcGuidListRef2.Count <= 0 || WorldManager.Instance.GetEntity(npcGuidListRef2[0].guid) == null) && Debuger.EnableLog)
			{
				Debuger.LogError($"创建水机npc时 npc模板id {presetId} 创建不出来npc");
			}
		});
		for (int num2 = 0; num2 < npcGuidListRef?.Count; num2++)
		{
			m_ZhengDuoLeiRefreshRandomNpcIds.Add(npcGuidListRef[num2].guid);
		}
		if (npcGuidListRef == null)
		{
			return;
		}
		foreach (SpawnPointChild item in npcGuidListRef)
		{
			if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity)
			{
				npcEntity.InitRandomNpc((sbyte)value2);
				npcEntity.m_JingJieGraphMgr.ActiveByGangLevel();
			}
		}
	}

	public void SetLeiTaiNpcPos(int index, Vector3 pos, float angleY = 0f)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count <= index)
		{
			return;
		}
		long guid = m_ZhengDuoLeiRefreshRandomNpcIds[index];
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			npcEntity.savePos = pos;
			if (npcEntity.m_UnitController != null && npcEntity.m_UnitController is NpcController)
			{
				NpcController obj = npcEntity.m_UnitController as NpcController;
				obj.SetPosition(pos, findFhy: true, savePos: true);
				obj.SetDirectionY(angleY);
			}
		}
	}

	public void SetLeiTaiNpcCanBeAttack(int index, bool isKill)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count <= index)
		{
			return;
		}
		long guid = m_ZhengDuoLeiRefreshRandomNpcIds[index];
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			if (isKill)
			{
				npcEntity.SetCanBeKill();
			}
			else
			{
				npcEntity.SetCanBeWin();
			}
		}
	}

	public void SetLeiTaiNpcCanNotBeAttack(int index)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count > index)
		{
			long guid = m_ZhengDuoLeiRefreshRandomNpcIds[index];
			if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
			{
				npcEntity.SetNpcCantBeAttack();
			}
		}
	}

	public bool CheckLeiTaiNpcIsDead(int index)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count > index)
		{
			long guid = m_ZhengDuoLeiRefreshRandomNpcIds[index];
			if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity && !npcEntity.IsDead())
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckLeiTaiPlayerIsDead()
	{
		if (m_ZhengDuoLeiPlayerDead)
		{
			return true;
		}
		return false;
	}

	public void SetLeiTaiPlayerIsDead()
	{
		m_ZhengDuoLeiPlayerDead = true;
		PlayerController.Instance.Recover10PercentHpMp(1f);
	}

	public void ZhengDuoLeiShengLiYiBa()
	{
		m_ZhengDuoLeiShengLi++;
		new Dictionary<int, int>
		{
			{ 0, 5 },
			{ 1, 5 },
			{ 2, 10 },
			{ 3, 10 },
			{ 4, 15 },
			{ 5, 15 },
			{ 6, 25 },
			{ 7, 35 },
			{ 8, 55 },
			{ 9, 75 }
		};
		int num = 0;
		int num2 = 0;
		if (m_ZhengDuoLeiShengLi <= 9)
		{
			num = 200;
			num2 += 10;
		}
		else
		{
			num = 2000;
			num2 = 50;
		}
		if (num > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, num);
		}
		if (num2 > 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(m_LongJiaoLingItemId, num2);
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.BuYeJingPoint, 1);
	}

	public bool CheckLeiTaiNpcIsLoadComplete(int index)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count > index)
		{
			long guid = m_ZhengDuoLeiRefreshRandomNpcIds[index];
			if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity && npcEntity.m_UnitController != null && npcEntity.m_UnitController is NpcController)
			{
				return (npcEntity.m_UnitController as NpcController).m_LoadBodyComplete;
			}
		}
		return false;
	}

	public void OpenLeiTaiPKView(AutomatScript script)
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count <= 0)
		{
			return;
		}
		long guid = m_ZhengDuoLeiRefreshRandomNpcIds[0];
		if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
		{
			AutomatScriptManager.Instance.PauseScript(script.m_nScriptID, script.entity);
			Singleton<BuYeJingManager>.Instance.m_PKViewContinue = false;
			(MainUILayer.Instance.FindOrElsePushForm("LeiTaiPKView") as LeiTaiPKView).SetLeiTaiTarget(npcEntity, 1 + m_ZhengDuoLeiShengLi, delegate
			{
				AutomatScriptManager.Instance.StartScript(script.m_nScriptID, script.entity);
			});
		}
	}

	public void RemoveLeiTaiNpc()
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count <= 0)
		{
			return;
		}
		foreach (long zhengDuoLeiRefreshRandomNpcId in m_ZhengDuoLeiRefreshRandomNpcIds)
		{
			WorldManager.Instance.RemoveEntity(zhengDuoLeiRefreshRandomNpcId);
		}
		m_ZhengDuoLeiRefreshRandomNpcIds.Clear();
	}

	public void CheckZhengDuoLeiPopNpcIsCreatedAndPop()
	{
		int gameTimeDay = WorldManager.Instance.m_PlayerEntity.m_GameTimeDay;
		if (gameTimeDay >= 15 && gameTimeDay < 20)
		{
			if (m_ZhengDuoLeiShowedNpc.Count <= 0)
			{
				List<int> list = new List<int>();
				for (int i = 45361; i <= 45374; i++)
				{
					list.Add(i);
				}
				foreach (int item in list)
				{
					(WorldManager.Instance.GetEntity(item) as NpcEntity)?.SetUnitEntityActive(active: false);
				}
				int count = ((list.Count >= 5) ? 5 : list.Count);
				List<int> range = Tools.RandomSortList(list).GetRange(0, count);
				m_ZhengDuoLeiShowedNpc.Clear();
				foreach (int item2 in range)
				{
					NpcEntity npcEntity = WorldManager.Instance.GetEntity(item2) as NpcEntity;
					npcEntity?.SetUnitEntityActive(active: true);
					if (npcEntity != null)
					{
						m_ZhengDuoLeiShowedNpc.Add(npcEntity.guid);
					}
				}
			}
			if (m_ZhengDuoLeiShowedNpc.Count > 0)
			{
				CheckZhengDuoLeiNpcPaoPao();
			}
		}
		else
		{
			if (m_ZhengDuoLeiShowedNpc.Count <= 0)
			{
				return;
			}
			foreach (long item3 in m_ZhengDuoLeiShowedNpc)
			{
				(WorldManager.Instance.GetEntity(item3) as NpcEntity)?.SetUnitEntityActive(active: false);
			}
			m_ZhengDuoLeiShowedNpc.Clear();
		}
	}

	private void CheckZhengDuoLeiNpcPaoPao()
	{
		if (m_ZhengDuoLeiShowedNpc.Count <= 0)
		{
			return;
		}
		int popid = 1002;
		long randomNpcId = m_ZhengDuoLeiShowedNpc[UnityEngine.Random.Range(0, m_ZhengDuoLeiShowedNpc.Count)];
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(randomNpcId) as NpcEntity;
		if (!m_IsDoingPopNpcIdAndTime.ContainsKey(randomNpcId))
		{
			m_IsDoingPopNpcIdAndTime[randomNpcId] = 0f;
		}
		if (npcEntity.isActive && npcEntity.m_UnitController != null && !m_IsDoingPopNpcIds.Contains(randomNpcId) && npcEntity != null && npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_DistanceSqr2Player <= 25f && Time.time - m_IsDoingPopNpcIdAndTime[randomNpcId] >= 6f)
		{
			m_IsDoingPopNpcIds.Add(randomNpcId);
			m_IsDoingPopNpcIdAndTime[randomNpcId] = Time.time;
			Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(randomNpcId, popid, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, delegate
			{
				m_IsDoingPopNpcIds.Remove(randomNpcId);
				m_IsDoingPopNpcIdAndTime[randomNpcId] = 0f;
			});
		}
	}

	public void OpenLeiTaiRewardSelectView()
	{
		if (m_ZhengDuoLeiRefreshRandomNpcIds.Count > 0)
		{
			long num = m_ZhengDuoLeiRefreshRandomNpcIds[0];
			if (WorldManager.Instance.GetEntity(num) is NpcEntity)
			{
				(MainUILayer.Instance.FindOrElsePushForm("QuestRewardSelectViewNew") as QuestRewardSelectViewNew).InitNpcBag(num);
			}
		}
	}

	public void EnterNewDay(int year, int month, int day)
	{
		if (AppGame.Instance.UseNewAuctionHouse)
		{
			if (isFirstAuctionNew)
			{
				if (InAuctionProgress)
				{
					OnAuctionFinish();
				}
			}
			else if (day == 0)
			{
				int num = 0;
				num = ((month >= m_LastPaiMaiHangStartMonth) ? (month - m_LastPaiMaiHangStartMonth) : (month + 12 - m_LastPaiMaiHangStartMonth));
				if (num == 3)
				{
					m_LastPaiMaiHangStartMonth = month;
					OnAuctionStart();
				}
				else if (num > 3)
				{
					int num2 = num / 3;
					m_LastPaiMaiHangStartMonth += 3 * num2;
					m_LastPaiMaiHangStartMonth %= 12;
				}
			}
			else if (InAuctionProgress)
			{
				OnAuctionFinish();
			}
		}
		else
		{
			CheckPaiMaiHang(year, month, day);
		}
	}

	public void EnterNewHour(int year, int month, int day)
	{
		if (!AppGame.Instance.UseNewAuctionHouse)
		{
			CheckPaiMaiHang(year, month, day);
		}
	}

	public void CheckPaiMaiHang(int year, int month, int day)
	{
		if (m_PaiMaiHangDoing && (m_LastPaiMaiHangStartMonth != month || m_LastPaiMaiHangStartYear != year))
		{
			PaiMaiHangFinish();
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		_ = playerEntity.m_Quest;
		_ = playerEntity.m_GameTimeHour;
		if (day == 0)
		{
			if (!m_PaiMaiHangDoing)
			{
				m_LastPaiMaiHangStartDay = day;
				m_LastPaiMaiHangStartMonth = month;
				m_LastPaiMaiHangStartYear = year;
				PaiMaiHangStart();
			}
		}
		else if (day == 1)
		{
			if (!m_PaiMaiHangDoing)
			{
				m_LastPaiMaiHangStartDay = day - 1;
				m_LastPaiMaiHangStartMonth = month;
				m_LastPaiMaiHangStartYear = year;
				PaiMaiHangStart();
			}
		}
		else if (day == 2)
		{
			if (!m_PaiMaiHangDoing)
			{
				m_LastPaiMaiHangStartDay = day - 2;
				m_LastPaiMaiHangStartMonth = month;
				m_LastPaiMaiHangStartYear = year;
				PaiMaiHangStart();
			}
		}
		else if (day == 3)
		{
			if (!m_PaiMaiHangDoing)
			{
				m_LastPaiMaiHangStartDay = day - 3;
				m_LastPaiMaiHangStartMonth = month;
				m_LastPaiMaiHangStartYear = year;
				PaiMaiHangStart();
			}
		}
		else if (day >= 4 && m_PaiMaiHangDoing)
		{
			PaiMaiHangFinish();
		}
	}

	public void PaiMaiHangStart()
	{
		m_PaiMaiHangDoing = true;
		m_PaiMaiHangRefreshTime = 3;
		m_PaiMaiHangCurrentLunCi = 0;
		ShowPaiMaiHangNpc();
	}

	private void ShowPaiMaiHangNpc()
	{
		List<int> list = new List<int>();
		for (int i = 20483; i <= 20493; i++)
		{
			list.Add(i);
		}
		foreach (int item in list)
		{
			(WorldManager.Instance.GetEntity(item) as NpcEntity)?.SetUnitEntityActive(active: false);
		}
		int count = ((list.Count >= 5) ? 5 : list.Count);
		List<int> range = Tools.RandomSortList(list).GetRange(0, count);
		m_PaiMaiHangShoedNpc.Clear();
		foreach (int item2 in range)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(item2) as NpcEntity;
			npcEntity?.SetUnitEntityActive(active: true);
			if (npcEntity != null)
			{
				m_PaiMaiHangShoedNpc.Add(npcEntity.guid);
			}
		}
	}

	public void PaiMaiHangFinish()
	{
		DoLunCiPaiMaiItemSendFeiGe();
		FinishLunCi();
		m_PaiMaiHangDoing = false;
		m_PaiMaiHangRefreshTime = 0;
		m_PaiMaiHangJingPaiItems.Clear();
		foreach (Item listingItem in m_ListingItems)
		{
			listingItem.m_GuaPaiChengJiaoShiJian = PlayerQuest.mainQuestTimeSecond;
			float guaPaiChengJiaoRate = listingItem.m_GuaPaiChengJiaoRate;
			guaPaiChengJiaoRate += PlayerController.Instance.m_Entity.m_StuntManager.GetStuntEffectValue(StuntCustomType.PaiMaiChengGongRate, guaPaiChengJiaoRate);
			if (guaPaiChengJiaoRate >= UnityEngine.Random.Range(0f, 1f))
			{
				listingItem.m_GuaPaiChengJiao = true;
			}
			else
			{
				listingItem.m_GuaPaiChengJiao = false;
			}
		}
	}

	public void StartNewLunCi()
	{
		m_PaiMaiHangCurrentLunCi = 1;
		m_PaiMaiHangCurrentLunCiStartTime = PlayerQuest.mainQuestTimeSecond;
		CreatePaiMaiHangJingPaiItems();
		m_PaiMaiHangPaoPaoInfos.Clear();
		List<int> list = new List<int>();
		list.Add(1001);
		SetNpcPopBubbleDialogue(new List<int>(), list, isReplacePaiMaiItem: false);
	}

	public void CheckLunCi()
	{
		_ = WorldManager.Instance.m_PlayerEntity.m_GameTimeHour;
		int gameTimeDay = WorldManager.Instance.m_PlayerEntity.m_GameTimeDay;
		if (m_PaiMaiHangCurrentLunCi == 0)
		{
			StartNewLunCi();
		}
		else if (m_PaiMaiHangCurrentLunCi == 1 && gameTimeDay >= 2)
		{
			DoLunCiPaiMaiItemSendFeiGe();
			DoNextLunCi();
		}
		else if (m_PaiMaiHangCurrentLunCi == 2 && gameTimeDay >= 4)
		{
			DoLunCiPaiMaiItemSendFeiGe();
			FinishLunCi();
		}
	}

	public void DoNextLunCi()
	{
		m_PaiMaiHangCurrentLunCi++;
		m_PaiMaiHangCurrentLunCiStartTime = PlayerQuest.mainQuestTimeSecond;
		CreatePaiMaiHangJingPaiItems();
	}

	public void FinishLunCi()
	{
		m_PaiMaiHangCurrentLunCi++;
		m_PaiMaiHangCurrentLunCiStartTime = PlayerQuest.mainQuestTimeSecond;
		m_PaiMaiHangJingPaiItems.Clear();
		m_IsDoingPopNpcIds.Clear();
	}

	public void CheckRandomNpcPaoPao()
	{
		if (m_PaiMaiHangShoedNpc.Count <= 0 || m_PaiMaiHangPaoPaoInfos.Count <= 0)
		{
			return;
		}
		List<PaiMaiHangPaoPaoInfo> list = m_PaiMaiHangPaoPaoInfos.Where((PaiMaiHangPaoPaoInfo e) => !e.isReplacePaiMaiItem).ToList();
		if (list.Count <= 0)
		{
			return;
		}
		PaiMaiHangPaoPaoInfo paiMaiHangPaoPaoInfo = list[UnityEngine.Random.Range(0, list.Count)];
		if (paiMaiHangPaoPaoInfo.popIds.Count <= 0)
		{
			return;
		}
		int popid = paiMaiHangPaoPaoInfo.popIds[UnityEngine.Random.Range(0, paiMaiHangPaoPaoInfo.popIds.Count)];
		long randomNpcId = m_PaiMaiHangShoedNpc[UnityEngine.Random.Range(0, m_PaiMaiHangShoedNpc.Count)];
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(randomNpcId) as NpcEntity;
		if (!m_IsDoingPopNpcIdAndTime.ContainsKey(randomNpcId))
		{
			m_IsDoingPopNpcIdAndTime[randomNpcId] = 0f;
		}
		if (npcEntity != null && npcEntity.isActive && npcEntity.m_UnitController != null && !m_IsDoingPopNpcIds.Contains(randomNpcId) && npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_DistanceSqr2Player <= 25f && Time.time - m_IsDoingPopNpcIdAndTime[randomNpcId] >= 6f)
		{
			m_IsDoingPopNpcIds.Add(randomNpcId);
			m_IsDoingPopNpcIdAndTime[randomNpcId] = Time.time;
			Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(randomNpcId, popid, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, delegate
			{
				m_IsDoingPopNpcIds.Remove(randomNpcId);
				m_IsDoingPopNpcIdAndTime[randomNpcId] = 0f;
			});
		}
	}

	public void DoLunCiPaiMaiItemSendFeiGe()
	{
		new List<Item>();
		foreach (Item paiMaiHangJingPaiItem in m_PaiMaiHangJingPaiItems)
		{
			if (!paiMaiHangJingPaiItem.m_YiChuJia || paiMaiHangJingPaiItem.m_YiChengJiao)
			{
				continue;
			}
			paiMaiHangJingPaiItem.m_YiChengJiao = true;
			int chuJiaPrice = paiMaiHangJingPaiItem.m_ChuJiaPrice;
			if (chuJiaPrice >= paiMaiHangJingPaiItem.GetPrice())
			{
				float num = 0f;
				num = ((paiMaiHangJingPaiItem.m_Level > 5) ? 0.1f : 0.2f);
				float t = 1f * (float)(chuJiaPrice - paiMaiHangJingPaiItem.GetPrice()) / ((float)paiMaiHangJingPaiItem.GetPrice() * 9f);
				float num2 = Mathf.Lerp(num, 0.99f, t);
				if (UnityEngine.Random.Range(0f, 1f) <= num2)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("成功的拍下");
					}
					paiMaiHangJingPaiItem.m_ChengJiaoSuccess = true;
					string text = string.Format(LocalString.paixia, WorldManager.Instance.m_PlayerEntity.GetNpcName(), chuJiaPrice.ToString(), paiMaiHangJingPaiItem.Name_NOS);
					WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(m_YunYanNpcId, MailType.MT_INCOMEMAIL, MailSubType.INCOME_PAIMAIHANG_GETITEM, 0, text, 0, 1f, new List<Item> { paiMaiHangJingPaiItem }, new List<long> { -547L, -1L, 1L, chuJiaPrice, paiMaiHangJingPaiItem.m_pProtoId });
					Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(m_YunYanNpcId, 1000, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, null, repeat: false, text);
					continue;
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("失败的拍下");
				}
				string randomName = "";
				RandomName.RandomNameStr(NpcProBaseType.NPBT_MALE, ref randomName);
				int num3 = chuJiaPrice + (int)((float)chuJiaPrice * UnityEngine.Random.Range(0.1f, 0.2f));
				string text2 = string.Format(LocalString.paixia2, randomName, num3.ToString(), paiMaiHangJingPaiItem.Name_NOS);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(m_YunYanNpcId, MailType.MT_INCOMEMAIL, MailSubType.INCOME_PAIMAIHANG_GETITEM, 0, text2, 0, 1f, new List<Item> { paiMaiHangJingPaiItem }, new List<long> { -548L, 4L, 0L, num3, paiMaiHangJingPaiItem.m_pProtoId });
				Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(m_YunYanNpcId, 1000, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, null, repeat: false, text2);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogFormat("失败的拍下");
			}
		}
	}

	public void SetNpcPopBubbleDialogue(List<int> npcIds, List<int> popIds, bool isReplacePaiMaiItem)
	{
		m_PaiMaiHangPaoPaoInfos.Add(new PaiMaiHangPaoPaoInfo
		{
			npcIds = npcIds,
			popIds = popIds,
			isReplacePaiMaiItem = isReplacePaiMaiItem
		});
	}

	public void CreatePaiMaiHangJingPaiItems()
	{
		m_PaiMaiHangJingPaiItems = m_PaiMaiHangJingPaiItems.Where((Item e) => e.m_GuaPaiShiJian > 0.0 || (e.m_YiChuJia && !e.m_YiChengJiao)).ToList();
		List<Item> list = new List<Item>();
		foreach (KeyValuePair<int, DaTingItems> mTemplate in DaTingItems.mTemplateList)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(mTemplate.Value.itemId);
			if (itemPrototype != null)
			{
				int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.levelPro);
				if (minimumValue >= 6 && minimumValue <= 7)
				{
					Item item = new Item();
					item.Create(itemPrototype);
					item.SetUniqueId();
					item.m_IsPaiMaiItem = true;
					list.Add(item);
				}
			}
		}
		list = Tools.RandomSortList(list);
		if (list.Count > 12)
		{
			list = list.GetRange(0, 12);
		}
		m_PaiMaiHangJingPaiItems.AddRange(list);
		if (m_PaiMaiHangJingPaiItems.Count > 12)
		{
			m_PaiMaiHangJingPaiItems = m_PaiMaiHangJingPaiItems.GetRange(0, 12);
		}
	}

	public void RefreshPaiMaiHangJingPaiItems()
	{
		if (m_PaiMaiHangRefreshTime > 0)
		{
			m_PaiMaiHangRefreshTime--;
			CreatePaiMaiHangJingPaiItems();
		}
	}

	public void OnAuctionStart(bool isFirst = false)
	{
		if (isFirst)
		{
			m_LastPaiMaiHangStartMonth = WorldManager.Instance.m_PlayerEntity.m_GameTimeMonth;
		}
		ShowPaiMaiHangNpc();
		RefreshAuctionItems();
	}

	public void RefreshAuctionItems()
	{
		auctionItemList.Clear();
		finalAuctionItem = null;
		InAuctionProgress = true;
		List<long> list = new List<long>();
		GetAuctionItemIds(1, 3, ref list);
		GetAuctionItemIds(2, 2, ref list);
		Item item = null;
		foreach (long item2 in list)
		{
			item = CreateAuctionItem(item2);
			if (item != null)
			{
				auctionItemList.Add(item);
			}
		}
		list.Clear();
		GetAuctionItemIds(3, 1, ref list);
		if (list.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Auction Error：can not get final auction item, check db");
			}
		}
		else
		{
			finalAuctionItem = CreateAuctionItem(list[0]);
		}
	}

	private void GetAuctionItemIds(int auctionGrade, int count, ref List<long> list)
	{
		List<long> itemIdsByGrade = AuctionItemPrototype.GetItemIdsByGrade(auctionGrade);
		itemIdsByGrade = Tools.RandomSortList(itemIdsByGrade);
		if (itemIdsByGrade.Count > count)
		{
			list.AddRange(itemIdsByGrade.GetRange(0, count));
		}
		else
		{
			list.AddRange(itemIdsByGrade);
		}
	}

	private Item CreateAuctionItem(long itemId)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"拍卖行：{itemId}物品不存在，无法创建");
			}
			return null;
		}
		Item item = new Item();
		item.Create(itemPrototype);
		item.SetUniqueId();
		item.m_IsPaiMaiItem = true;
		return item;
	}

	public void OnAuctionTypeSelect(AuctionType type)
	{
		auctionType = type;
		if (auctionType == AuctionType.ENTRUST)
		{
			return;
		}
		List<long> obj = new List<long>
		{
			UnityEngine.Random.Range(800116, 800118),
			UnityEngine.Random.Range(800118, 800120),
			UnityEngine.Random.Range(800120, 800122),
			UnityEngine.Random.Range(800122, 800124)
		};
		SpawnPointPrototype spawnPointPrototype = null;
		foreach (long item in obj)
		{
			spawnPointPrototype = SpawnPointPrototype.GetInfoById(item);
			if (spawnPointPrototype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"Auction Error: spawn point {item} not exist");
				}
				continue;
			}
			long num = RandomNpcManager.Instance.SingleRefresh(spawnPointPrototype.id, needUpdateOnce: true);
			SpawnPointEntity spawnPointEntity = RandomNpcManager.Instance.GetSpawnPointEntity(num);
			SpawnPointChild spawnPointChild = null;
			while (spawnPointEntity.m_SpawnPointChildList.Count > 1)
			{
				spawnPointChild = spawnPointEntity.m_SpawnPointChildList[spawnPointEntity.m_SpawnPointChildList.Count - 1];
				WorldManager.Instance.RemoveEntity(spawnPointChild.guid);
				spawnPointEntity.RemoveSpawnPointChild(spawnPointChild);
			}
			auctionNpcSpawnDict[spawnPointEntity.m_SpawnPointChildList[0].guid] = num;
		}
	}

	public List<long> GetTalkNpcList()
	{
		List<long> list = auctionNpcSpawnDict.Keys.ToList();
		int index = UnityEngine.Random.Range(0, list.Count);
		list.RemoveAt(index);
		return list;
	}

	public void NpcAddItemFailed(long npcId, Item item)
	{
		if (!npcItemDict.ContainsKey(npcId))
		{
			npcItemDict[npcId] = new List<Item>();
		}
		npcItemDict[npcId].Add(item);
	}

	public bool NeedAddAuctionRobQuestItem(long npcId, out List<Item> itemList)
	{
		if (npcItemDict.ContainsKey(npcId))
		{
			itemList = npcItemDict[npcId];
			return true;
		}
		itemList = null;
		return false;
	}

	public void OnAuctionRobQuestItemAddFinish(long npcId)
	{
		npcItemDict.Remove(npcId);
	}

	public void OnAuctionFinish()
	{
		if (isFirstAuctionNew)
		{
			m_LastPaiMaiHangStartMonth++;
			m_LastPaiMaiHangStartMonth %= 12;
			isFirstAuctionNew = false;
		}
		if (auctionType == AuctionType.ENTRUST)
		{
			DoAuctionFinishFeiGe();
		}
		auctionItemList.Clear();
		finalAuctionItem = null;
		auctionType = AuctionType.NONE;
		foreach (KeyValuePair<long, long> item in auctionNpcSpawnDict)
		{
			RandomNpcManager.Instance.RemoveSpawnPointEntity(item.Value);
		}
		InAuctionProgress = false;
		auctionNpcSpawnDict.Clear();
	}

	private void DoAuctionFinishFeiGe()
	{
		new List<Item>();
		foreach (Item auctionItem in auctionItemList)
		{
			if (!auctionItem.m_YiChuJia || auctionItem.m_YiChengJiao)
			{
				continue;
			}
			auctionItem.m_YiChengJiao = true;
			int chuJiaPrice = auctionItem.m_ChuJiaPrice;
			int price = auctionItem.GetPrice();
			if (chuJiaPrice >= price)
			{
				float a = 0f;
				if (auctionItem.m_Level == 5)
				{
					a = 0.2f;
				}
				else if (auctionItem.m_Level == 6)
				{
					a = 0.1f;
				}
				float t = 1f * (float)(chuJiaPrice - price) / ((float)price * 9f);
				float num = Mathf.Lerp(a, 0.99f, t);
				if (UnityEngine.Random.Range(0f, 1f) <= num)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("成功的拍下");
					}
					auctionItem.m_ChengJiaoSuccess = true;
					string text = string.Format(LocalString.paixia, WorldManager.Instance.m_PlayerEntity.GetNpcName(), chuJiaPrice.ToString(), auctionItem.Name_NOS);
					WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(m_YunYanNpcId, MailType.MT_INCOMEMAIL, MailSubType.INCOME_PAIMAIHANG_GETITEM, 0, text, 0, 1f, new List<Item> { auctionItem }, new List<long> { -547L, -1L, 1L, chuJiaPrice, auctionItem.m_pProtoId });
					Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(m_YunYanNpcId, 1000, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, null, repeat: false, text);
					continue;
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("失败的拍下");
				}
				string randomName = "";
				RandomName.RandomNameStr(NpcProBaseType.NPBT_MALE, ref randomName);
				int num2 = chuJiaPrice + (int)((float)chuJiaPrice * UnityEngine.Random.Range(0.1f, 0.2f));
				string text2 = string.Format(LocalString.paixia2, randomName, num2.ToString(), auctionItem.Name_NOS);
				WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(m_YunYanNpcId, MailType.MT_INCOMEMAIL, MailSubType.INCOME_PAIMAIHANG_GETITEM, 0, text2, 0, 1f, new List<Item> { auctionItem }, new List<long> { -548L, 4L, 0L, num2, auctionItem.m_pProtoId });
				Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(m_YunYanNpcId, 1000, RandomTalk.RANDOMTALKTYPE.RT_PaiMaiHangXianLiao, null, repeat: false, text2);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogFormat("失败的拍下");
			}
		}
	}

	public void OnAuctionRobQuestItemCreate(long npcId, long itemId)
	{
		if (!npcRobQuestDict.ContainsKey(npcId))
		{
			npcRobQuestDict[npcId] = new List<long>();
		}
		npcRobQuestDict[npcId].Add(itemId);
	}

	public bool IsAuctionRobQuestNpc(long npcId)
	{
		return npcRobQuestDict.ContainsKey(npcId);
	}

	public bool IsAuctionRobQuestItem(long npcId, long itemId)
	{
		if (npcRobQuestDict.TryGetValue(npcId, out var value))
		{
			return value.Contains(itemId);
		}
		return false;
	}

	public List<long> GetAuctionRobQuestItems(long npcId)
	{
		if (npcRobQuestDict.TryGetValue(npcId, out var value))
		{
			return value;
		}
		return null;
	}

	public void RemoveAuctionRobQuestNpc(long npcId)
	{
		npcRobQuestDict.Remove(npcId);
	}

	public void OnAuctionQuestItemStolen(long npcId, long itemId)
	{
		if (!npcRobQuestDict.TryGetValue(npcId, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			if (item == itemId)
			{
				npcRobQuestDict[npcId].Remove(itemId);
				if (npcRobQuestDict[npcId].Count <= 0)
				{
					RemoveAuctionRobQuestNpc(npcId);
				}
				break;
			}
		}
	}

	public void OnAuctionRobQuestFinish(long npcId)
	{
		if (npcItemDict.ContainsKey(npcId))
		{
			npcItemDict.Remove(npcId);
		}
	}

	public void OnListingItemStateChange(Item item, DealType type)
	{
		if (type == DealType.Listing)
		{
			m_ListingItems.Add(item);
		}
		else
		{
			m_ListingItems.Remove(item);
		}
		ListingItemDealData listingItemDealData = new ListingItemDealData();
		listingItemDealData.itemName = item.NameDesWithIntensify_NOS;
		listingItemDealData.dealType = type;
		listingItemDealData.price = item.m_GuaPaiJiaGe;
		listingItemDealInfos.Insert(0, listingItemDealData);
		if (listingItemDealInfos.Count > 20)
		{
			listingItemDealInfos.RemoveAt(listingItemDealInfos.Count - 1);
		}
		hasChecked = false;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("m_JingYuZhuRefreshTime", m_JingYuZhuRefreshTime);
		data.WriteProperty("m_IsJingYuZhuEventRuning", m_IsJingYuZhuEventRuning);
		data.WritePropertyJson("m_UsedJingYuZhuPoint", m_UsedJingYuZhuPoint);
		data.WritePropertyJson("m_UsedNpcSpawnPoint", m_UsedNpcSpawnPoint);
		data.WriteProperty("m_JingYuZhuInfos_Count", m_JingYuZhuInfos.Count);
		for (int i = 0; i < m_JingYuZhuInfos.Count; i++)
		{
			JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_JingYuZhuInfos_" + i);
			jsonWriterWrap.WriteObjectStart();
			m_JingYuZhuInfos[i].Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		if (m_ZhengDuoLeiScriptEntity != null)
		{
			foreach (int item in m_ZhengDuoLeiScriptEntity.m_NeedSaveScript.Keys.ToList())
			{
				int id = item;
				AutomatScript script = AutomatScriptManager.Instance.GetScript((uint)id, m_ZhengDuoLeiScriptEntity);
				if (script == null)
				{
					m_ZhengDuoLeiScriptEntity.m_NeedSaveScript[item] = "";
				}
				else
				{
					m_ZhengDuoLeiScriptEntity.m_NeedSaveScript[item] = script.GetCurrentStateName();
				}
			}
			data.WritePropertyJson("m_NeedSaveScript", m_ZhengDuoLeiScriptEntity.m_NeedSaveScript);
		}
		data.WriteProperty("m_ZhengDuoLeiDoing", m_ZhengDuoLeiDoing);
		data.WriteProperty("m_LastPaiMaiHangStartMonth", m_LastPaiMaiHangStartMonth);
		data.WriteProperty("m_LastPaiMaiHangStartDay", m_LastPaiMaiHangStartDay);
		data.WriteProperty("m_LastPaiMaiHangStartYear", m_LastPaiMaiHangStartYear);
		data.WritePropertyJson("m_ZhengDuoLeiRefreshRandomNpcIds", m_ZhengDuoLeiRefreshRandomNpcIds);
		data.WriteProperty("m_PaiMaiHangDoing", m_PaiMaiHangDoing);
		data.WriteProperty("m_PaiMaiHangGuaPaiItems_Count", m_ListingItems.Count);
		for (int j = 0; j < m_ListingItems.Count; j++)
		{
			string name = "m_PaiMaiHangGuaPaiItems_" + j;
			JsonWriterWrap jsonWriterWrap2 = data.NewJsonData(name);
			jsonWriterWrap2.WriteObjectStart();
			m_ListingItems[j].Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		data.WriteProperty("m_PaiMaiHangJingPaiItems_Count", m_PaiMaiHangJingPaiItems.Count);
		for (int k = 0; k < m_PaiMaiHangJingPaiItems.Count; k++)
		{
			string name2 = "m_PaiMaiHangJingPaiItems_" + k;
			JsonWriterWrap jsonWriterWrap3 = data.NewJsonData(name2);
			jsonWriterWrap3.WriteObjectStart();
			m_PaiMaiHangJingPaiItems[k].Save(jsonWriterWrap3);
			jsonWriterWrap3.WriteEndObject();
		}
		data.WriteProperty("m_PaiMaiHangHasChecked", hasChecked);
		data.WriteProperty("m_PaiMaiHangRefreshTime", m_PaiMaiHangRefreshTime);
		data.WriteProperty("m_PaiMaiHangCurrentLunCiStartTime", m_PaiMaiHangCurrentLunCiStartTime.ToString());
		data.WriteProperty("m_PaiMaiHangCurrentLunCi", m_PaiMaiHangCurrentLunCi);
		data.WritePropertyJson("m_PaiMaiHangShoedNpc", m_PaiMaiHangShoedNpc);
		data.WriteProperty("m_HuaFeiMoney", HuaFeiMoney);
		data.WriteProperty("m_HuaFeiLongJiaoLing", HuaFeiLongJiaoLing);
		data.WritePropertyJson("m_ZhengDuoLeiShowedNpc", m_ZhengDuoLeiShowedNpc);
		data.WritePropertyJson("m_JueYingLouShaShouGuYongCiShu", m_JueYingLouShaShouGuYongCiShu);
		data.WriteProperty("m_IsResetJingYuZhuNpcPos", m_IsResetJingYuZhuNpcPos);
		data.WriteProperty("isFirstAuctionNew", isFirstAuctionNew);
		data.WriteProperty("isFirstAuctionNewTalk", isFirstAuctionNewTalk);
		data.WriteProperty("auctionType", (int)auctionType);
		if (auctionItemList.Count > 0)
		{
			data.WriteProperty("auctionItemListCount", auctionItemList.Count);
			for (int l = 0; l < auctionItemList.Count; l++)
			{
				string name3 = "auctionItemList_" + l;
				JsonWriterWrap jsonWriterWrap4 = data.NewJsonData(name3);
				jsonWriterWrap4.WriteObjectStart();
				auctionItemList[l].Save(jsonWriterWrap4);
				jsonWriterWrap4.WriteEndObject();
			}
		}
		if (finalAuctionItem != null)
		{
			JsonWriterWrap jsonWriterWrap5 = data.NewJsonData("finalAuctionItem");
			jsonWriterWrap5.WriteObjectStart();
			finalAuctionItem.Save(jsonWriterWrap5);
			jsonWriterWrap5.WriteEndObject();
		}
		if (npcItemDict.Count > 0)
		{
			Dictionary<long, int> dictionary = new Dictionary<long, int>();
			foreach (KeyValuePair<long, List<Item>> item2 in npcItemDict)
			{
				dictionary[item2.Key] = item2.Value.Count;
			}
			data.WritePropertyJson("npcItemCount", dictionary);
			foreach (KeyValuePair<long, List<Item>> item3 in npcItemDict)
			{
				int num = 0;
				foreach (Item item4 in item3.Value)
				{
					string name4 = item3.Key + "_" + num;
					JsonWriterWrap jsonWriterWrap6 = data.NewJsonData(name4);
					jsonWriterWrap6.WriteObjectStart();
					item4.Save(jsonWriterWrap6);
					jsonWriterWrap6.WriteEndObject();
				}
			}
		}
		if (npcRobQuestDict.Count > 0)
		{
			data.WritePropertyJson("npcRobQuestDict", npcRobQuestDict);
		}
		data.WriteProperty("InAuctionProgress", InAuctionProgress);
		if (listingItemDealInfos.Count > 0)
		{
			data.WriteProperty("listingItemDealInfosCount", listingItemDealInfos.Count);
			for (int m = 0; m < listingItemDealInfos.Count; m++)
			{
				string name5 = "listingItemDealInfos_" + m;
				JsonWriterWrap jsonWriterWrap7 = data.NewJsonData(name5);
				jsonWriterWrap7.WriteObjectStart();
				listingItemDealInfos[m].Save(jsonWriterWrap7);
				jsonWriterWrap7.WriteEndObject();
			}
		}
	}

	public void Load(JsonData data)
	{
		IsLoadComplete = false;
		m_ZhengDuoLeiScriptEntity = new UnitEntity();
		if (data.ContainsKey("m_JingYuZhuRefreshTime"))
		{
			m_JingYuZhuRefreshTime = double.Parse(data["m_JingYuZhuRefreshTime"].ToString());
		}
		if (data.ContainsKey("m_IsJingYuZhuEventRuning"))
		{
			m_IsJingYuZhuEventRuning = (bool)data["m_IsJingYuZhuEventRuning"];
		}
		m_UsedJingYuZhuPoint.Clear();
		if (data.ContainsKey("m_UsedJingYuZhuPoint"))
		{
			m_UsedJingYuZhuPoint = JsonMapper.ToObject<List<long>>(data["m_UsedJingYuZhuPoint"].ToString());
		}
		m_UsedNpcSpawnPoint.Clear();
		if (data.ContainsKey("m_UsedNpcSpawnPoint"))
		{
			m_UsedNpcSpawnPoint = JsonMapper.ToObject<List<long>>(data["m_UsedNpcSpawnPoint"].ToString());
		}
		m_JingYuZhuInfos.Clear();
		if (data.ContainsKey("m_JingYuZhuInfos_Count"))
		{
			int num = (int)data["m_JingYuZhuInfos_Count"];
			for (int i = 0; i < num; i++)
			{
				if (!data.ContainsKey("m_JingYuZhuInfos_" + i))
				{
					continue;
				}
				JingYuZhuInfo jingYuZhuInfo = new JingYuZhuInfo();
				jingYuZhuInfo.Load(data["m_JingYuZhuInfos_" + i]);
				if (jingYuZhuInfo.isRandomNpc)
				{
					if (!(WorldManager.Instance.GetEntity(jingYuZhuInfo.npcId) is NpcEntity { isActive: not false } npcEntity) || npcEntity.m_itemStorage.GetItemCount(m_JingYuZhuId) == 0)
					{
						continue;
					}
					bool flag = false;
					foreach (JingYuZhuInfo jingYuZhuInfo2 in m_JingYuZhuInfos)
					{
						if (jingYuZhuInfo2.npcId == jingYuZhuInfo.npcId)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
				}
				m_JingYuZhuInfos.Add(jingYuZhuInfo);
			}
		}
		if (data.ContainsKey("m_NeedSaveScript"))
		{
			m_ZhengDuoLeiScriptEntity.m_NeedSaveScript = JsonMapper.ToObject<Dictionary<int, string>>(data["m_NeedSaveScript"].ToString());
		}
		if (data.ContainsKey("m_ZhengDuoLeiDoing"))
		{
			m_ZhengDuoLeiDoing = (bool)data["m_ZhengDuoLeiDoing"];
		}
		if (data.ContainsKey("m_ZhengDuoLeiRefreshRandomNpcIds"))
		{
			m_ZhengDuoLeiRefreshRandomNpcIds = JsonMapper.ToObject<List<long>>(data["m_ZhengDuoLeiRefreshRandomNpcIds"].ToString());
		}
		if (data.ContainsKey("m_PaiMaiHangDoing"))
		{
			m_PaiMaiHangDoing = (bool)data["m_PaiMaiHangDoing"];
		}
		if (data.ContainsKey("m_LastPaiMaiHangStartMonth"))
		{
			m_LastPaiMaiHangStartMonth = (int)data["m_LastPaiMaiHangStartMonth"];
		}
		if (data.ContainsKey("m_LastPaiMaiHangStartDay"))
		{
			m_LastPaiMaiHangStartDay = (int)data["m_LastPaiMaiHangStartDay"];
		}
		if (data.ContainsKey("m_LastPaiMaiHangStartYear"))
		{
			m_LastPaiMaiHangStartYear = (int)data["m_LastPaiMaiHangStartYear"];
		}
		if (data.ContainsKey("m_PaiMaiHangGuaPaiItems_Count"))
		{
			int num2 = (int)data["m_PaiMaiHangGuaPaiItems_Count"];
			for (int j = 0; j < num2; j++)
			{
				string text = "m_PaiMaiHangGuaPaiItems_" + j;
				if (data.ContainsKey(text))
				{
					Item item = new Item();
					item.Load(data[text]);
					if (item.GetItemPro() != null)
					{
						m_ListingItems.Add(item);
					}
				}
			}
		}
		if (data.ContainsKey("m_PaiMaiHangJingPaiItems_Count"))
		{
			int num3 = (int)data["m_PaiMaiHangJingPaiItems_Count"];
			for (int k = 0; k < num3; k++)
			{
				string text2 = "m_PaiMaiHangJingPaiItems_" + k;
				if (data.ContainsKey(text2))
				{
					Item item2 = new Item();
					item2.Load(data[text2]);
					if (item2.GetItemPro() != null)
					{
						m_PaiMaiHangJingPaiItems.Add(item2);
					}
				}
			}
		}
		if (data.ContainsKey("m_PaiMaiHangHasChecked"))
		{
			hasChecked = (bool)data["m_PaiMaiHangHasChecked"];
		}
		if (data.ContainsKey("m_PaiMaiHangRefreshTime"))
		{
			m_PaiMaiHangRefreshTime = (int)data["m_PaiMaiHangRefreshTime"];
		}
		if (data.ContainsKey("m_PaiMaiHangCurrentLunCiStartTime"))
		{
			m_PaiMaiHangCurrentLunCiStartTime = double.Parse(data["m_PaiMaiHangCurrentLunCiStartTime"].ToString());
		}
		if (data.ContainsKey("m_PaiMaiHangCurrentLunCi"))
		{
			m_PaiMaiHangCurrentLunCi = (int)data["m_PaiMaiHangCurrentLunCi"];
		}
		if (data.ContainsKey("m_PaiMaiHangShoedNpc"))
		{
			m_PaiMaiHangShoedNpc = JsonMapper.ToObject<List<long>>(data["m_PaiMaiHangShoedNpc"].ToString());
		}
		if (data.ContainsKey("m_HuaFeiMoney"))
		{
			HuaFeiMoney = (int)data["m_HuaFeiMoney"];
		}
		if (data.ContainsKey("m_HuaFeiLongJiaoLing"))
		{
			HuaFeiLongJiaoLing = (int)data["m_HuaFeiLongJiaoLing"];
		}
		if (data.ContainsKey("m_ZhengDuoLeiShowedNpc"))
		{
			m_ZhengDuoLeiShowedNpc = JsonMapper.ToObject<List<long>>(data["m_ZhengDuoLeiShowedNpc"].ToString());
		}
		if (data.ContainsKey("m_JueYingLouShaShouGuYongCiShu"))
		{
			m_JueYingLouShaShouGuYongCiShu = JsonMapper.ToObject<Dictionary<int, int>>(data["m_JueYingLouShaShouGuYongCiShu"].ToString());
		}
		if (data.ContainsKey("m_IsResetJingYuZhuNpcPos"))
		{
			m_IsResetJingYuZhuNpcPos = (bool)data["m_IsResetJingYuZhuNpcPos"];
		}
		else
		{
			m_IsResetJingYuZhuNpcPos = false;
		}
		if (m_JingYuZhuInfos.Count() > 0)
		{
			NpcEntity npcEntity2 = null;
			EntrustEventPointPrototype value = null;
			foreach (JingYuZhuInfo jingYuZhuInfo3 in m_JingYuZhuInfos)
			{
				if (m_UsedJingYuZhuPoint.Contains(jingYuZhuInfo3.posId) && WorldManager.Instance.GetEntity(jingYuZhuInfo3.npcId) is NpcEntity npcEntity3 && EntrustEventPointPrototype.mTemplateList.TryGetValue(jingYuZhuInfo3.posId, out value))
				{
					npcEntity3.savePos = value.GetPos();
				}
			}
		}
		if (data.ContainsKey("isFirstAuctionNew"))
		{
			isFirstAuctionNew = (bool)data["isFirstAuctionNew"];
		}
		if (data.ContainsKey("isFirstAuctionNewTalk"))
		{
			isFirstAuctionNewTalk = (bool)data["isFirstAuctionNewTalk"];
		}
		if (data.ContainsKey("auctionType"))
		{
			auctionType = (AuctionType)(int)data["auctionType"];
		}
		if (data.ContainsKey("auctionItemListCount"))
		{
			int num4 = (int)data["auctionItemListCount"];
			for (int l = 0; l < num4; l++)
			{
				string text3 = "auctionItemList_" + l;
				if (data.ContainsKey(text3))
				{
					Item item3 = new Item();
					item3.Load(data[text3]);
					if (item3.GetItemPro() != null)
					{
						auctionItemList.Add(item3);
					}
				}
			}
		}
		if (data.ContainsKey("finalAuctionItem"))
		{
			Item item4 = new Item();
			item4.Load(data["finalAuctionItem"]);
			if (item4.GetItemPro() != null)
			{
				finalAuctionItem = item4;
			}
		}
		if (data.ContainsKey("npcItemCount"))
		{
			foreach (KeyValuePair<long, int> item6 in JsonMapper.ToObject<Dictionary<long, int>>(data["npcItemCount"].ToString()))
			{
				for (int m = 0; m < item6.Value; m++)
				{
					string text4 = item6.Key + "_" + m;
					if (data.ContainsKey(text4))
					{
						Item item5 = new Item();
						item5.Load(data[text4]);
						if (item5.GetItemPro() != null)
						{
							NpcAddItemFailed(item6.Key, item5);
						}
					}
				}
			}
		}
		if (data.ContainsKey("npcRobQuestDict"))
		{
			npcRobQuestDict = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["npcRobQuestDict"].ToString());
		}
		if (data.ContainsKey("InAuctionProgress"))
		{
			InAuctionProgress = (bool)data["InAuctionProgress"];
		}
		if (!data.ContainsKey("listingItemDealInfosCount"))
		{
			return;
		}
		int num5 = (int)data["listingItemDealInfosCount"];
		for (int n = 0; n < num5; n++)
		{
			string text5 = "listingItemDealInfos_" + n;
			if (data.ContainsKey(text5))
			{
				ListingItemDealData listingItemDealData = new ListingItemDealData();
				listingItemDealData.Load(data[text5]);
				listingItemDealInfos.Add(listingItemDealData);
			}
		}
	}

	public void Clear()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		m_ListingItems.Clear();
		m_PaiMaiHangJingPaiItems.Clear();
	}

	public void LoadComplete()
	{
		if (IsLoadComplete)
		{
			return;
		}
		IsLoadComplete = true;
		if (m_ZhengDuoLeiScriptEntity == null)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in m_ZhengDuoLeiScriptEntity.m_NeedSaveScript.Where((KeyValuePair<int, string> e) => !string.IsNullOrEmpty(e.Value)))
		{
			AutomatScriptManager.Instance.ExeScript(item.Key, m_ZhengDuoLeiScriptEntity, AutomatScript.ScriptType.ST_NONE)?.JumpState(item.Value);
		}
	}
}
