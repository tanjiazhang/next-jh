using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class GuanQiaManager : Singleton<GuanQiaManager>
{
	private List<long> m_NpcList = new List<long>();

	private int m_Group;

	private Vector3 m_BeforePos;

	private bool m_ForceExit;

	private bool m_OneRoundFinish;

	private GuanQiaInfo m_CurGuanQiaInfo;

	private float m_EnemyAttriRate = 1f;

	private static List<long> NpcList = new List<long> { 14007L, 14008L, 14009L };

	private static List<long> NpcList_DangMo = new List<long> { 1014L, 1015L, 1016L };

	public bool IsRunning { get; private set; }

	public int RemainNpcCount => m_NpcList.Count;

	public int Round { get; private set; }

	public int MaxRound { get; private set; }

	public bool IsZhanShenTa => m_Group == 101;

	private PlayerEntity Player => WorldManager.Instance.m_PlayerEntity;

	public void InitGuanQia(int _group)
	{
		Debuger.Log("进入战神塔");
		IsRunning = true;
		m_Group = _group;
		MaxRound = GuanQiaInfo.GetInfoListByGroup(m_Group).Count;
		if (IsZhanShenTa)
		{
			Round = Player.m_ZhanShenTaFinishRound / MaxRound * MaxRound;
		}
		else
		{
			Round = 0;
		}
		m_BeforePos = PlayerController.Instance.m_PlayerEntity.savePos;
		m_EnemyAttriRate = 1f + 0.1f * (float)Round / (float)MaxRound;
		m_ForceExit = false;
		GetNextRoundInfo();
		ShowOrHideNpc(isShow: false);
		OnBeginTransport();
	}

	private void GetNextRoundInfo()
	{
		int num = Round;
		if (IsZhanShenTa)
		{
			num %= MaxRound;
		}
		m_CurGuanQiaInfo = GuanQiaInfo.GetInfoListByGroup(m_Group)[num];
	}

	public void Clear()
	{
		m_NpcList.Clear();
		Round = 0;
		IsRunning = false;
	}

	private void OnBeginTransport()
	{
		Vector3 pos = GuanQiaInfo.GetInfoListByGroup(m_Group)[0].GetPos();
		if (!(pos != Vector3.zero))
		{
			return;
		}
		string blackScreenStr = LocalString.ontransport;
		if (m_Group == 1)
		{
			blackScreenStr = LocalString.entercangjinge;
		}
		else if (m_Group == 101)
		{
			blackScreenStr = LocalString.enterzhanshenta;
		}
		AppGame.Instance.StartCoroutine(TransportPlayer(pos, blackScreenStr, delegate
		{
			MainView.instance?.m_MainViewGuanQiaTip?.OnRoundRefresh(m_CurGuanQiaInfo);
			if (IsZhanShenTa)
			{
				AppGame.Instance.StartCoroutine(NewRoundCoroutine());
			}
			else
			{
				OnNewRoundStart();
			}
		}));
	}

	private void SetPlayerPos()
	{
		Vector3 pos = m_CurGuanQiaInfo.GetPos();
		if (pos != Vector3.zero)
		{
			PlayerController.Instance.TransportSafePos(pos);
		}
	}

	private IEnumerator NewRoundCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		if (MainView.instance != null && MainView.instance.m_MainViewGuanQiaTip != null)
		{
			MainView.instance.m_MainViewGuanQiaTip.ShowCountDown(OnNewRoundStart);
		}
		else
		{
			OnNewRoundStart();
		}
	}

	private void OnNewRoundStart()
	{
		m_NpcList.Clear();
		m_OneRoundFinish = false;
		if (Round != 0)
		{
			SetPlayerPos();
		}
		List<int> npcList = m_CurGuanQiaInfo.GetNpcList();
		for (int i = 0; i < npcList.Count; i++)
		{
			GuanQiaEnemy infoById = GuanQiaEnemy.GetInfoById(npcList[i]);
			AddEnemy(infoById);
		}
		WorldManager.Instance.m_PlayerEntity.m_CanDead = false;
	}

	private void AddEnemy(GuanQiaEnemy info)
	{
		List<int> spawnPoint = info.GetSpawnPoint();
		for (int i = 0; i < spawnPoint.Count; i++)
		{
			int npc = info.npc;
			int num = RandomNpcManager.Instance.SingleRefreshByCostomNpcId(spawnPoint[i], npc, notCreateRelationShip: true, guanqia: true);
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(num);
			for (int j = 0; j < npcGuidListRef?.Count; j++)
			{
				if (WorldManager.Instance.GetEntity(npcGuidListRef[j].guid) is NpcEntity npcEntity)
				{
					ModEnemyAttri(npcEntity);
					npcEntity.SetCanBeWin();
					m_NpcList.Add(npcGuidListRef[j].guid);
				}
			}
		}
	}

	private void ModEnemyAttri(NpcEntity npcEntity)
	{
		if (!IsZhanShenTa)
		{
			return;
		}
		AttriManager attriManager = npcEntity.m_AttriManager;
		foreach (AttriType value in Enum.GetValues(typeof(AttriType)))
		{
			switch (value)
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
			if ((value < AttriType.FuQi || value > AttriType.HaoShuang) && (value < AttriType.DaoFa || value > AttriType.DaoDe))
			{
				int attriResult = attriManager.GetAttriResult(value, reCal: false);
				if (attriResult > 0)
				{
					attriManager.ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, value, Mathf.RoundToInt((float)attriResult * m_EnemyAttriRate));
				}
			}
		}
		attriManager.SetDirty();
		attriManager.RecoverHpMp();
	}

	public void CheckKillNpc(long win, long lose)
	{
		if (!IsRunning)
		{
			return;
		}
		if (lose == PlayerController.Instance.guid)
		{
			if (!m_OneRoundFinish)
			{
				OnDefeat();
			}
			return;
		}
		bool flag = false;
		if (m_NpcList.Contains(lose))
		{
			RemoveEnemy(lose);
			m_NpcList.Remove(lose);
			flag = true;
		}
		int num = 0;
		foreach (long npc in m_NpcList)
		{
			if (!(WorldManager.Instance.GetEntity(npc) is NpcEntity npcEntity) || !npcEntity.IsDead())
			{
				num++;
			}
		}
		if (flag && num <= 0)
		{
			OnRoundFinish();
		}
	}

	private void OnRoundFinish()
	{
		if (m_CurGuanQiaInfo.script > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)m_CurGuanQiaInfo.script, null, AutomatScript.ScriptType.ST_NONE);
		}
		if (m_CurGuanQiaInfo.loot > 0)
		{
			LootMgr.Instance.LootItemsByGroupId(m_CurGuanQiaInfo.loot);
		}
		MainView.instance?.m_MainViewGuanQiaTip?.ShowResult(result: true);
		m_OneRoundFinish = true;
		AppGame.Instance.WaitTimeDo(3f, delegate
		{
			if (!m_ForceExit && IsRunning)
			{
				Round++;
				if (Round % MaxRound == 0)
				{
					if (IsZhanShenTa)
					{
						ShowOrHideNpc(isShow: true);
						m_EnemyAttriRate += 0.1f;
					}
					else
					{
						IsRunning = false;
					}
					MainView.instance?.m_MainViewGuanQiaTip?.OnRoundRefresh(null);
				}
				else
				{
					GetNextRoundInfo();
					MainView.instance?.m_MainViewGuanQiaTip?.OnRoundRefresh(m_CurGuanQiaInfo);
					if (IsZhanShenTa)
					{
						AppGame.Instance.StartCoroutine(NewRoundCoroutine());
					}
					else
					{
						OnNewRoundStart();
					}
				}
			}
		});
	}

	public void OnDefeat(bool byKaSi = false)
	{
		if (byKaSi)
		{
			m_ForceExit = true;
		}
		foreach (long npc in m_NpcList)
		{
			RemoveEnemy(npc);
		}
		m_NpcList.Clear();
		MonoSingleton<UpdateBossHP>.Instance.SetBoss(0L);
		PlayerController.Instance.m_PlayerEntity.m_AttriManager.RecoverHpMp();
		PlayerController.Instance.m_AllowPlayerAction = false;
		if (!m_OneRoundFinish)
		{
			MainView.instance?.m_MainViewGuanQiaTip?.ShowResult(result: false);
			m_OneRoundFinish = true;
			AppGame.Instance.WaitTimeDo(3f, delegate
			{
				OnExitGuanQia();
			});
		}
		else
		{
			MainView.instance?.m_MainViewGuanQiaTip?.ShowResult(result: false);
			AppGame.Instance.WaitTimeDo(3f, delegate
			{
				OnExitGuanQia();
			});
		}
	}

	private void RemoveEnemy(long npcId)
	{
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			npcEntity.isActive = false;
			npcEntity.SetDead(isDead: true);
			NpcController npcController = npcEntity.m_UnitController as NpcController;
			if (npcController != null)
			{
				npcController.RemoveFlySword();
			}
			if (IsZhanShenTa)
			{
				WorldManager.Instance.RemoveEntity(npcEntity.guid);
			}
		}
	}

	private IEnumerator TransportPlayer(Vector3 pos, string blackScreenStr, Action callback = null)
	{
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(blackScreenStr);
		yield return new WaitForSeconds(1f);
		PlayerController.Instance.TransportSafePos(pos);
		yield return new WaitForSeconds(2f);
		while (MySceneManager.Instance.m_SceneLoadingCountAll > 0)
		{
			yield return null;
		}
		PlayerController.Instance.m_AllowPlayerAction = true;
		BlackScreenView.Instance.OnClickClose();
		callback?.Invoke();
	}

	public void OnExitGuanQia()
	{
		ShowOrHideNpc(isShow: false);
		MainView.instance?.m_MainViewGuanQiaTip?.OnRoundRefresh(null);
		if (IsZhanShenTa && Round > Player.m_ZhanShenTaFinishRound)
		{
			Player.m_ZhanShenTaFinishRound = Round;
		}
		string blackScreenStr = LocalString.ontransport;
		if (m_Group == 1)
		{
			blackScreenStr = LocalString.exitcangjingge;
		}
		else if (m_Group == 101)
		{
			blackScreenStr = LocalString.exitzhanshenta;
		}
		AppGame.Instance.StartCoroutine(TransportPlayer(m_BeforePos, blackScreenStr, delegate
		{
			IsRunning = false;
		}));
	}

	public void OnContinueGuanQia()
	{
		ShowOrHideNpc(isShow: false);
		GetNextRoundInfo();
		MainView.instance?.m_MainViewGuanQiaTip?.OnRoundRefresh(m_CurGuanQiaInfo);
		AppGame.Instance.StartCoroutine(NewRoundCoroutine());
	}

	private void ShowOrHideNpc(bool isShow)
	{
		if (!IsZhanShenTa)
		{
			return;
		}
		NpcEntity npcEntity = null;
		foreach (long item in AppGame.Instance.IsDangMoJiangHu ? NpcList_DangMo : NpcList)
		{
			if (!(WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity2))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"战神图录：无法找到{item}");
				}
			}
			else
			{
				npcEntity2.isActive = isShow;
			}
		}
	}
}
