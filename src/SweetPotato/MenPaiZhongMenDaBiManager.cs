using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class MenPaiZhongMenDaBiManager : Singleton<MenPaiZhongMenDaBiManager>
{
	public List<ZhongMenDaBiInfo> m_ZhongMenDaBiInfos = new List<ZhongMenDaBiInfo>();

	public ZhongMenDaBiInfo m_CurrentDoingDaBi;

	private Dictionary<int, List<Item>> m_RankRewardItemsDic = new Dictionary<int, List<Item>>();

	private Vector3 m_PlayerEnterOriginPos;

	private Vector3 m_PlayerEnterCameraRotate;

	private NpcEntity m_TargetNpc;

	public void Init(int menpaiId, int shenfenLevel)
	{
		MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = (from e in MenPaiZhongMenDaBiPrototype.GetByMenPaiId(menpaiId)
			where e.shenfenLevel == shenfenLevel
			select e).FirstOrDefault();
		if (menPaiZhongMenDaBiPrototype == null)
		{
			return;
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		int gameTimeYear = playerEntity.m_GameTimeYear;
		int gameTimeMonth = playerEntity.m_GameTimeMonth;
		int gameTimeDay = playerEntity.m_GameTimeDay;
		ZhongMenDaBiInfo zhongMenDaBiInfo = new ZhongMenDaBiInfo();
		zhongMenDaBiInfo.menPaiZhongMenDaBiPrototypeId = menPaiZhongMenDaBiPrototype.id;
		zhongMenDaBiInfo.menpaiId = menPaiZhongMenDaBiPrototype.menpaiId;
		zhongMenDaBiInfo.year = gameTimeYear;
		zhongMenDaBiInfo.month = gameTimeMonth;
		zhongMenDaBiInfo.day = gameTimeDay;
		_ = menPaiZhongMenDaBiPrototype.playerPosSpawnPointId;
		int playerPosSpawnPointId = menPaiZhongMenDaBiPrototype.playerPosSpawnPointId;
		List<int> list = new List<int>();
		string[] array = menPaiZhongMenDaBiPrototype.guanzhongSpawnPointIds.Split(";");
		if (array.Length != 0)
		{
			string[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				string[] array3 = array2[num].Split("|");
				if (int.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2))
				{
					for (int num2 = result; num2 <= result2; num2++)
					{
						list.Add(num2);
					}
				}
			}
		}
		int[] targetNpcTemplateIds = menPaiZhongMenDaBiPrototype.targetNpcTemplateIds;
		List<long> list2 = new List<long>();
		for (int num3 = 0; num3 < 15; num3++)
		{
			int npcProtoId = targetNpcTemplateIds[UnityEngine.Random.Range(0, targetNpcTemplateIds.Length)];
			int num4 = RandomNpcManager.Instance.SingleRefreshByCostomNpcId(playerPosSpawnPointId, npcProtoId);
			long num5 = RandomNpcManager.Instance.GetNpcGuidListFirst(num4);
			if (num5 != 0L)
			{
				list2.Add(num5);
			}
		}
		zhongMenDaBiInfo.targetNpcIds = list2;
		list2.Sort(delegate(long a, long b)
		{
			NpcEntity obj = WorldManager.Instance.GetEntity(a) as NpcEntity;
			NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(b) as NpcEntity;
			float zhanLi = obj.GetZhanLi();
			float zhanLi2 = npcEntity2.GetZhanLi();
			if (zhanLi < zhanLi2)
			{
				return -1;
			}
			return (zhanLi > zhanLi2) ? 1 : 0;
		});
		int num6 = 1;
		foreach (long item in list2)
		{
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(item) as NpcEntity;
			npcEntity.savePos = Vector3.zero;
			npcEntity.isActive = false;
			npcEntity.sectid = -1;
			Singleton<MenPaiManager>.Instance.NpcJoinMenPai(npcEntity.guid, menpaiId, Mathf.Clamp(num6 / 4 + 1, 1, 4));
			npcEntity.sectid = (short)menpaiId;
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.SetPosition(Vector3.zero);
			}
			num6++;
		}
		List<long> list3 = new List<long>();
		foreach (int item2 in list)
		{
			long realPointId = RandomNpcManager.Instance.SingleRefresh(item2, needUpdateOnce: true);
			long num7 = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
			if (num7 != 0L)
			{
				list3.Add(num7);
			}
		}
		zhongMenDaBiInfo.guanZhongNpcIds = list3;
		List<long> list4 = new List<long>();
		list4.AddRange(list2);
		for (int num8 = 0; num8 < 7; num8++)
		{
			long num9 = list4.First();
			list4.Remove(num9);
			long num10 = list4.First();
			list4.Remove(num10);
			zhongMenDaBiInfo.duiZhanZu[num9] = num10;
		}
		zhongMenDaBiInfo.duiZhanZu[WorldManager.Instance.m_PlayerEntity.guid] = list4.First();
		list4.Clear();
		m_CurrentDoingDaBi = zhongMenDaBiInfo;
		m_ZhongMenDaBiInfos.Add(zhongMenDaBiInfo);
		GenerateRewardItems();
	}

	public void Start()
	{
		if (m_CurrentDoingDaBi != null)
		{
			m_PlayerEnterOriginPos = PlayerController.Instance.Position;
			m_PlayerEnterCameraRotate = Camera.main.transform.rotation.eulerAngles;
			m_CurrentDoingDaBi.currentRound = 0;
			WorldManager.Instance.ShowHideOtherNpc(show: false);
			ShowHideBattleWall(show: true);
			NextRound();
		}
	}

	public void Finish()
	{
		if (m_TargetNpc != null)
		{
			m_TargetNpc.m_IsZMDBNpc = false;
			m_TargetNpc = null;
		}
		AppGame.Instance.StartCoroutine(FinishIE());
	}

	private IEnumerator FinishIE()
	{
		if (m_CurrentDoingDaBi == null)
		{
			yield break;
		}
		yield return new WaitForSeconds(1f);
		BlackScreenView blackScreenView = null;
		if (m_CurrentDoingDaBi.currentRound > 1)
		{
			blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
			blackScreenView.ShowBlackScreen();
			while (blackScreenView.m_IsInShowBlackScreen)
			{
				yield return null;
			}
		}
		HideCurrentDuiZhanNpc();
		HideGuanZhongNpc();
		if (m_PlayerEnterOriginPos != Vector3.zero)
		{
			PlayerController.Instance.SetPosition(m_PlayerEnterOriginPos, findFhy: false);
		}
		WorldManager.Instance.ShowHideOtherNpc(show: true);
		ShowHideBattleWall(show: false);
		if (WorldManager.Instance.m_PlayerVMFreeCamera != null && WorldManager.Instance.m_PlayerVMFreeCamera.m_Enable)
		{
			WorldManager.Instance.m_PlayerVMFreeCamera.SetCameraRotate(Quaternion.Euler(m_PlayerEnterCameraRotate), 0.5f);
		}
		else if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.enabled)
		{
			CameraControllerNew.Instance.transform.rotation = Quaternion.Euler(m_PlayerEnterCameraRotate);
		}
		if (blackScreenView != null)
		{
			blackScreenView.HideBlackScreen();
			while (blackScreenView.m_IsInHideBlackScreen)
			{
				yield return null;
			}
		}
		int num = (int)Mathf.Pow(2f, 5 - m_CurrentDoingDaBi.currentRound) - (m_CurrentDoingDaBi.success ? 1 : 0);
		if (m_CurrentDoingDaBi.is34bi)
		{
			num = ((!m_CurrentDoingDaBi.success) ? 4 : 3);
		}
		FinishRewardItems(num);
		m_CurrentDoingDaBi = null;
		m_PlayerEnterOriginPos = Vector3.zero;
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.zongmenrank, num));
		HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.zongmenrank, num));
	}

	private void GenerateRewardItems()
	{
		if (m_CurrentDoingDaBi == null)
		{
			return;
		}
		MenPaiZhongMenDaBiPrototype byId = MenPaiZhongMenDaBiPrototype.GetById(m_CurrentDoingDaBi.menPaiZhongMenDaBiPrototypeId);
		MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_CurrentDoingDaBi.menpaiId);
		for (int num = 3; num >= 1; num--)
		{
			List<string> list = new List<string>();
			switch (num)
			{
			case 1:
				list.Add(byId.reward1);
				break;
			case 2:
				list.Add(byId.reward2);
				break;
			case 3:
				list.Add(byId.reward3);
				break;
			}
			m_RankRewardItemsDic[num] = new List<Item>();
			foreach (string item2 in list)
			{
				if (string.IsNullOrEmpty(item2))
				{
					return;
				}
				string[] array = item2.Split(";");
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split("|");
					if (array2.Length < 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
					{
						continue;
					}
					List<ShopProto> byGroupId = ShopProto.GetByGroupId(result);
					List<ShopProto> list2 = new List<ShopProto>();
					foreach (ShopProto item3 in byGroupId)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item3.itemid);
						if (itemPrototype != null && (itemPrototype.type != 0 || itemPrototype.subType != 1) && (itemPrototype.type != 4 || itemPrototype.subType != 15) && (itemPrototype.type != 4 || itemPrototype.subType != 21) && (itemPrototype.type != 3 || itemPrototype.subType != 16))
						{
							list2.Add(item3);
						}
					}
					if (list2.Count > 0)
					{
						for (int j = 0; j < result2; j++)
						{
							ShopProto shopProto = list2[UnityEngine.Random.Range(0, list2.Count)];
							Item item = new Item(shopProto.itemid, 0, shopProto.itemcount);
							m_RankRewardItemsDic[num].Add(item);
						}
					}
				}
			}
			if (num == 1 || num == 2)
			{
				m_RankRewardItemsDic[num].AddRange(m_RankRewardItemsDic[num + 1]);
			}
		}
	}

	private void FinishRewardItems(int rank)
	{
		if (m_CurrentDoingDaBi == null || !m_RankRewardItemsDic.ContainsKey(rank))
		{
			return;
		}
		foreach (Item item in m_RankRewardItemsDic[rank])
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, item.GetOverlap()).CreateData(item);
		}
		m_RankRewardItemsDic.Clear();
	}

	public Dictionary<int, List<Item>> GetRewardItems()
	{
		return m_RankRewardItemsDic;
	}

	public void NextRound()
	{
		if (m_CurrentDoingDaBi != null)
		{
			if (m_TargetNpc != null)
			{
				m_TargetNpc.m_IsZMDBNpc = false;
				m_TargetNpc = null;
			}
			AppGame.Instance.StartCoroutine(NextRoundIE());
		}
	}

	private IEnumerator NextRoundIE()
	{
		m_CurrentDoingDaBi.currentRound++;
		yield return new WaitForSeconds(1f);
		int uistate = 0;
		ZhongMenDaBiView obj = MainUILayer.Instance.FindOrElsePushForm("ZhongMenDaBiView") as ZhongMenDaBiView;
		obj.ResetUI();
		obj.m_JiXu = delegate
		{
			uistate = 1;
		};
		obj.m_TaoPao = delegate
		{
			uistate = 2;
		};
		while (uistate != 1)
		{
			if (uistate == 2)
			{
				m_CurrentDoingDaBi.success = false;
				Finish();
				yield break;
			}
			yield return null;
		}
		BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
		blackScreenView.ShowBlackScreen();
		while (blackScreenView.m_IsInShowBlackScreen)
		{
			yield return null;
		}
		HideCurrentDuiZhanNpc();
		MenPaiZhongMenDaBiPrototype byId = MenPaiZhongMenDaBiPrototype.GetById(m_CurrentDoingDaBi.menPaiZhongMenDaBiPrototypeId);
		int playerPosSpawnPointId = byId.playerPosSpawnPointId;
		int targetPosSpawnPointId = byId.targetPosSpawnPointId;
		SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(playerPosSpawnPointId);
		SpawnPointPrototype infoById2 = SpawnPointPrototype.GetInfoById(targetPosSpawnPointId);
		Vector3 pos = new Vector3(infoById.x, infoById.y, infoById.z);
		Vector3 targetPos = new Vector3(infoById2.x, infoById2.y, infoById2.z);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		long guid = m_CurrentDoingDaBi.duiZhanZu[playerEntity.guid];
		m_TargetNpc = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		m_TargetNpc.isActive = true;
		m_TargetNpc.savePos = targetPos;
		m_TargetNpc.m_IsZMDBNpc = true;
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		PlayerController.Instance.SetPosition(pos, findFhy: false);
		PlayerController.Instance.FaceTarget(targetPos);
		NpcController targetNpcController;
		while (true)
		{
			if (m_TargetNpc.m_UnitController != null)
			{
				targetNpcController = m_TargetNpc.m_UnitController as NpcController;
				if (targetNpcController != null && targetNpcController.m_LoadBodyComplete)
				{
					break;
				}
			}
			yield return null;
		}
		targetNpcController.FaceToHero(isImmil: true);
		targetNpcController.SetPosition(targetPos);
		bool flag;
		do
		{
			yield return null;
			flag = true;
			foreach (long guanZhongNpcId in m_CurrentDoingDaBi.guanZhongNpcIds)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(guanZhongNpcId) as NpcEntity;
				if (npcEntity.m_UnitController == null)
				{
					flag = false;
					break;
				}
				NpcController npcController = npcEntity.m_UnitController as NpcController;
				if (npcController != null && !npcController.m_LoadBodyComplete)
				{
					flag = false;
					break;
				}
				if (npcController != null)
				{
					npcController.FaceToHero(isImmil: true);
				}
			}
		}
		while (!flag);
		if (WorldManager.Instance.m_PlayerVMFreeCamera != null && WorldManager.Instance.m_PlayerVMFreeCamera.m_Enable)
		{
			WorldManager.Instance.m_PlayerVMFreeCamera.SetCameraLookTarget(targetPos, 1f);
		}
		else if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.enabled)
		{
			CameraControllerNew.Instance.SetCameraLookTarget(targetPos, 1f);
		}
		blackScreenView.HideBlackScreen();
		while (blackScreenView.m_IsInHideBlackScreen)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		NpcTalk(targetNpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5000147, delegate
		{
			PlayerController.Instance.m_AllowPlayerAction = false;
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			m_TargetNpc.m_UnitController.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			CommonTipView.Instance.Counter(delegate
			{
				m_TargetNpc.SetCanBeWin();
				PlayerController.Instance.m_AllowPlayerAction = true;
				playerEntity.m_CanDead = false;
			});
		});
	}

	public static void NpcTalk(NpcController targetNpc, RandomTalk.RANDOMTALKTYPE randomtalktype, int popId, Action action = null)
	{
		NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
		npcChatView.SetDialogueState();
		if (targetNpc != null)
		{
			targetNpc.EnterChat();
			npcChatView.OnDialogClose = (Action)Delegate.Remove(npcChatView.OnDialogClose, new Action(targetNpc.LeaveChat));
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, new Action(targetNpc.LeaveChat));
		}
		if (action != null)
		{
			npcChatView.OnDialogClose = (Action)Delegate.Combine(npcChatView.OnDialogClose, action);
		}
		List<Dialoguelist> list = CombineRandomDialogue(RandomTalk.GetRandomTalkIDByType(randomtalktype, popId).ToHashSet().ToList(), targetNpc.m_NpcEntity);
		if (list != null && list.Count > 0)
		{
			if (targetNpc != null)
			{
				npcChatView.ShowRandomDialogue(list, targetNpc.guid);
			}
			else
			{
				npcChatView.ShowRandomDialogue(list, 0L);
			}
		}
		else
		{
			npcChatView.OnClickClose();
		}
	}

	public static List<Dialoguelist> CombineRandomDialogue(List<int> randomTalks, NpcEntity npcEntity)
	{
		List<Dialoguelist> list = new List<Dialoguelist>();
		NpcPrototype npcPrototype = npcEntity.m_NpcPrototype;
		for (int i = 0; i < randomTalks.Count; i++)
		{
			Dialoguelist dialoguelist = new Dialoguelist();
			dialoguelist.id = Dialoguelist.virtualDialogueId++;
			list.Add(dialoguelist);
		}
		for (int j = 0; j < list.Count; j++)
		{
			int num = randomTalks[j];
			Dialoguelist dialoguelist2 = list[j];
			dialoguelist2.chattype = 0;
			dialoguelist2.nameid = ((num > 0) ? ((int)WorldManager.Instance.m_PlayerEntity.guid) : npcPrototype.nameId);
			if (npcEntity.IsRandomNpc())
			{
				dialoguelist2.nameid = -1L;
				dialoguelist2.npcId = npcEntity.guid;
			}
			dialoguelist2.chatsubtype = ((num <= 0) ? Dialoguelist.ChatSubType.talkRight : Dialoguelist.ChatSubType.talkLeft);
			dialoguelist2.chatlangid = Mathf.Abs(randomTalks[j]);
			dialoguelist2.nextid = ((j < randomTalks.Count - 1) ? list[j + 1].id : 0);
			dialoguelist2.moduleId = ((num <= 0) ? npcEntity.m_NpcPrototypeBase.modelid : 0);
		}
		return list;
	}

	public void ComputeNpcDuiZhan()
	{
		if (m_CurrentDoingDaBi == null)
		{
			return;
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		Dictionary<long, long> duiZhanZu = m_CurrentDoingDaBi.duiZhanZu;
		foreach (KeyValuePair<long, long> item in duiZhanZu)
		{
			long key = item.Key;
			long value = item.Value;
			if (key != playerEntity.guid && value != playerEntity.guid)
			{
				NpcEntity obj = WorldManager.Instance.GetEntity(key) as NpcEntity;
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(value) as NpcEntity;
				float zhanLi = obj.GetZhanLi();
				float zhanLi2 = npcEntity.GetZhanLi();
				if (zhanLi > zhanLi2)
				{
					list.Add(key);
					list2.Add(value);
				}
				else
				{
					list.Add(value);
					list2.Add(key);
				}
			}
		}
		list.Add(playerEntity.guid);
		duiZhanZu.Clear();
		int num = list.Count / 2;
		for (int i = 0; i < num; i++)
		{
			long num2 = list[UnityEngine.Random.Range(0, list.Count)];
			list.Remove(num2);
			long num3 = list[UnityEngine.Random.Range(0, list.Count)];
			list.Remove(num3);
			if (num2 == playerEntity.guid)
			{
				duiZhanZu[num2] = num3;
			}
			else if (num3 == playerEntity.guid)
			{
				duiZhanZu[num3] = num2;
			}
			else
			{
				duiZhanZu[num2] = num3;
			}
		}
		int currentRound = m_CurrentDoingDaBi.currentRound;
		List<int> list3 = (from e in MenPaiZhongMenDaBiPrototype.GetById(m_CurrentDoingDaBi.menPaiZhongMenDaBiPrototypeId).addAttris.Split("|")
			select int.Parse(e)).ToList();
		if (currentRound >= list3.Count)
		{
			return;
		}
		float num4 = (float)list3[currentRound] / 100f;
		long guid = duiZhanZu[playerEntity.guid];
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		foreach (AttriType value2 in Enum.GetValues(typeof(AttriType)))
		{
			switch (value2)
			{
			case AttriType.HpMax:
			case AttriType.MpMax:
			case AttriType.FieldHp:
			case AttriType.FieldMp:
			case AttriType.Yin:
			case AttriType.Yang:
			case AttriType.Gang:
			case AttriType.Rou:
			case AttriType.Du:
			case AttriType.Dodge:
				continue;
			}
			if ((value2 < AttriType.FuQi || value2 > AttriType.HaoShuang) && (value2 < AttriType.DaoFa || value2 > AttriType.DaoDe))
			{
				int attriResult = npcEntity2.m_AttriManager.GetAttriResult(value2, reCal: false);
				if (attriResult > 0)
				{
					npcEntity2.m_AttriManager.ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, value2, Mathf.RoundToInt((float)attriResult * num4));
				}
			}
		}
		npcEntity2.m_AttriManager.SetDirty();
		npcEntity2.m_AttriManager.RecoverHpMp();
	}

	public void HideCurrentDuiZhanNpc()
	{
		if (m_CurrentDoingDaBi == null)
		{
			return;
		}
		_ = WorldManager.Instance.m_PlayerEntity;
		foreach (long targetNpcId in m_CurrentDoingDaBi.targetNpcIds)
		{
			if (WorldManager.Instance.GetEntity(targetNpcId) is NpcEntity npcEntity)
			{
				npcEntity.isActive = false;
			}
		}
	}

	private void SetCurrentDuiZhanNpcCantAttack()
	{
		if (m_CurrentDoingDaBi != null)
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			long guid = m_CurrentDoingDaBi.duiZhanZu[playerEntity.guid];
			if (WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity)
			{
				npcEntity.SetNpcCantBeAttack();
			}
		}
	}

	public void HideGuanZhongNpc()
	{
		if (m_CurrentDoingDaBi == null)
		{
			return;
		}
		foreach (long guanZhongNpcId in m_CurrentDoingDaBi.guanZhongNpcIds)
		{
			if (WorldManager.Instance.GetEntity(guanZhongNpcId) is NpcEntity npcEntity)
			{
				npcEntity.isActive = false;
			}
		}
	}

	public static void ShowHideBattleWall(bool show)
	{
		if (WorldManager.Instance.m_SceneCustomObjDic.TryGetValue("Zongmendabi", out var value) && value != null)
		{
			value.SetActivate(show);
		}
	}

	public ZhongMenDaBiCheckResult IsCanJoin(int menpaiId)
	{
		ZhongMenDaBiInfo zhongMenDaBiInfo = m_ZhongMenDaBiInfos.Where((ZhongMenDaBiInfo e) => e.menpaiId == menpaiId).LastOrDefault();
		if (zhongMenDaBiInfo != null)
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			int gameTimeYear = playerEntity.m_GameTimeYear;
			_ = playerEntity.m_GameTimeMonth;
			_ = playerEntity.m_GameTimeDay;
			if (gameTimeYear > zhongMenDaBiInfo.year)
			{
				return ZhongMenDaBiCheckResult.CanJoin;
			}
			return ZhongMenDaBiCheckResult.Joined;
		}
		return ZhongMenDaBiCheckResult.CanJoin;
	}

	public void OnNpcWin(UnitController attacker, UnitController unitController)
	{
		AppGame.Instance.StartCoroutine(OnNpcWinIE(attacker, unitController));
	}

	private IEnumerator OnNpcWinIE(UnitController attacker, UnitController unitController)
	{
		if (attacker == null || unitController == null || m_CurrentDoingDaBi == null)
		{
			yield break;
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		long num = m_CurrentDoingDaBi.duiZhanZu[playerEntity.guid];
		if (num == unitController.guid)
		{
			SetCurrentDuiZhanNpcCantAttack();
			NpcTalk(unitController as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001500, delegate
			{
				if (m_CurrentDoingDaBi.duiZhanZu.Count == 1)
				{
					m_CurrentDoingDaBi.success = true;
					Finish();
				}
				else
				{
					ComputeNpcDuiZhan();
					NextRound();
				}
			});
		}
		else
		{
			if (attacker.guid != num)
			{
				yield break;
			}
			SetCurrentDuiZhanNpcCantAttack();
			NpcTalk(attacker as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001600, delegate
			{
				if (m_CurrentDoingDaBi.duiZhanZu.Count == 2)
				{
					m_CurrentDoingDaBi.is34bi = true;
					ComputeNpcDuiZhan();
					NextRound();
				}
				else
				{
					m_CurrentDoingDaBi.success = false;
					Finish();
				}
			});
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("MenPaiZhongMenDaBiManager");
		jsonWriterWrap.WriteObjectStart();
		if (m_ZhongMenDaBiInfos.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_ZhongMenDaBiInfos", m_ZhongMenDaBiInfos);
			jsonWriterWrap.WriteProperty("m_PlayerEnterOriginPos", m_PlayerEnterOriginPos.ToString());
			jsonWriterWrap.WriteProperty("m_PlayerEnterCameraRotate", m_PlayerEnterCameraRotate.ToString());
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		if (!jsonData.ContainsKey("MenPaiZhongMenDaBiManager"))
		{
			return;
		}
		JsonData jsonData2 = jsonData["MenPaiZhongMenDaBiManager"];
		if (jsonData2.ContainsKey("m_ZhongMenDaBiInfos"))
		{
			m_ZhongMenDaBiInfos = JsonMapper.ToObject<List<ZhongMenDaBiInfo>>(jsonData2["m_ZhongMenDaBiInfos"].ToString());
			if (m_ZhongMenDaBiInfos.Count > 0)
			{
				ZhongMenDaBiInfo zhongMenDaBiInfo = m_ZhongMenDaBiInfos.LastOrDefault();
				if (!zhongMenDaBiInfo.finished)
				{
					m_CurrentDoingDaBi = zhongMenDaBiInfo;
				}
			}
		}
		if (jsonData2.ContainsKey("m_PlayerEnterOriginPos"))
		{
			m_PlayerEnterOriginPos = Tools.StringToVector3(jsonData2["m_PlayerEnterOriginPos"].ToString());
		}
		if (jsonData2.ContainsKey("m_PlayerEnterCameraRotate"))
		{
			m_PlayerEnterCameraRotate = Tools.StringToVector3(jsonData2["m_PlayerEnterCameraRotate"].ToString());
		}
	}

	public void Clear()
	{
		m_CurrentDoingDaBi = null;
		m_ZhongMenDaBiInfos.Clear();
	}
}
