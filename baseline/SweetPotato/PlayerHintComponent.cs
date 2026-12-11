using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato.Identity;
using UnityEngine;
using UnityEngine.AI;

namespace SweetPotato;

public class PlayerHintComponent : MonoBehaviour
{
	public static PlayerHintComponent Instance;

	public long m_QuestHintSfxHandle = -1L;

	public Vector3 m_targetPos = Vector3.zero;

	public int m_QuestHintGuid;

	private float m_UpdateCD;

	private List<Vector3> m_TargetPath = new List<Vector3>();

	private MainView.QuestHintCursorType m_targetPosType;

	public MainView.QuestHintCursorType TargetPosType => m_targetPosType;

	private void Awake()
	{
		Instance = this;
	}

	private void Update()
	{
		if (GameSaving.Instance.IsLoadingData)
		{
			return;
		}
		m_UpdateCD -= Time.deltaTime;
		if (m_UpdateCD <= 0f)
		{
			m_UpdateCD = 1f;
			m_targetPos = GetHintTargetPos();
			try
			{
				GetTargetPath();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		UpdateQuestHintSfx();
		UpdateMainViewQuestHintCursor();
	}

	private void OnDestroy()
	{
		EffectManager.Instance.RemoveEffect(m_QuestHintSfxHandle);
		m_QuestHintSfxHandle = -1L;
		m_QuestHintGuid = 0;
		m_UpdateCD = 0f;
		Instance = null;
	}

	private void UpdateQuestHintSfx()
	{
		if (m_QuestHintSfxHandle == -1 || !EffectManager.Instance.HasEffect(m_QuestHintSfxHandle) || !EffectManager.Instance.GetEffectProxy(m_QuestHintSfxHandle).name.Equals("sfx_tongyong_jiaobiao"))
		{
			if (m_targetPos != Vector3.zero)
			{
				m_QuestHintSfxHandle = EffectManager.Instance.PlayEffect(PlayerController.Instance, "sfx_tongyong_jiaobiao", PlayerController.Instance.gameObject, follow: false);
			}
		}
		else if (m_targetPos != Vector3.zero)
		{
			EffectManager.Instance.SetPosition(m_QuestHintSfxHandle, PlayerController.Instance.gameObject.transform.position);
			Vector3 vector = m_targetPos - PlayerController.Instance.transform.position;
			vector.y = 0f;
			if (vector != Vector3.zero)
			{
				Quaternion q = Quaternion.LookRotation(vector);
				EffectManager.Instance.SetRotation(m_QuestHintSfxHandle, q);
			}
			else
			{
				EffectManager.Instance.RemoveEffect(m_QuestHintSfxHandle);
				m_QuestHintSfxHandle = -1L;
			}
		}
		else
		{
			EffectManager.Instance.RemoveEffect(m_QuestHintSfxHandle);
			m_QuestHintSfxHandle = -1L;
		}
	}

	private Vector3 GetHintTargetPos()
	{
		Vector3 targetPos = Vector3.zero;
		EntrustManager needZhiYingEntrust = Singleton<EntrustGlobalManager>.Instance.GetNeedZhiYingEntrust();
		if (needZhiYingEntrust != null && needZhiYingEntrust.GetZhiYingTargetPos(out targetPos))
		{
			m_targetPosType = MainView.QuestHintCursorType.委托;
			return targetPos;
		}
		XuanShangQuest zhiYingXuanShangQuest = Singleton<XuanShangManager>.Instance.GetZhiYingXuanShangQuest();
		if (zhiYingXuanShangQuest != null && zhiYingXuanShangQuest.GetZhiYingTargetPos(out targetPos))
		{
			m_targetPosType = MainView.QuestHintCursorType.悬赏;
			return targetPos;
		}
		if (Singleton<XiangShi>.Instance != null && Singleton<XiangShi>.Instance.ClosestPoint != null)
		{
			targetPos = Singleton<XiangShi>.Instance.ClosestPoint.savePos;
			m_targetPosType = MainView.QuestHintCursorType.修炼点;
			return targetPos;
		}
		MapAreaEvent zhiYing = Singleton<MapAreaEventManager>.Instance.GetZhiYing();
		if (zhiYing != null && zhiYing.GetZhiYingTargetPos(out targetPos))
		{
			m_targetPosType = MainView.QuestHintCursorType.NONE;
			return targetPos;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_IsGuideToDaZuoPoint)
		{
			m_targetPosType = MainView.QuestHintCursorType.NONE;
			return targetPos;
		}
		QuestLog questLog = null;
		List<QuestLog> questLogByType = WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestLogByType(all: false, WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain);
		questLogByType = questLogByType.Where((QuestLog e) => e.XianShiZhuiZhong).ToList();
		questLog = questLogByType.FirstOrDefault();
		QuestLog questLog2 = questLogByType.Where((QuestLog e) => e.m_ZhuiZhongCondId > 0).FirstOrDefault();
		if (questLog2 != null)
		{
			questLog = questLog2;
		}
		if (questLog == null || !questLog.XianShiZhuiZhong)
		{
			return targetPos;
		}
		List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questLog.m_questPro.finish_condition_groupid);
		ConditionPrototype conditionPrototype = null;
		if (infoListByGroup != null)
		{
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (item.IsActiveIgnoreScript() && item.IsCanShow() && !item.IsAchievedIngoreScript() && !item.CheckAchievedState())
				{
					conditionPrototype = item;
					break;
				}
			}
		}
		if (questLog.m_ZhuiZhongCondId > 0)
		{
			ConditionPrototype conditionPrototype2 = (from e in questLog.GetFinishGroupConditions()
				where e.id == questLog.m_ZhuiZhongCondId && !e.IsAchieved()
				select e).FirstOrDefault();
			if (conditionPrototype2 != null)
			{
				conditionPrototype = conditionPrototype2;
			}
		}
		if (conditionPrototype == null)
		{
			return targetPos;
		}
		targetPos = conditionPrototype.GetTargetPos();
		if (questLog.IsMainQuest())
		{
			m_targetPosType = MainView.QuestHintCursorType.主线;
		}
		else if (questLog.IsSubQuest())
		{
			m_targetPosType = MainView.QuestHintCursorType.支线;
		}
		else if (questLog.GetQuestType() == QUEST_TYPE.QUEST_TYPE_MENPAI || questLog.GetQuestType() == QUEST_TYPE.QUEST_TYPE_GUSHI)
		{
			m_targetPosType = MainView.QuestHintCursorType.江湖故事;
		}
		return targetPos;
	}

	private List<Vector3> GetTargetPath()
	{
		m_TargetPath.Clear();
		if (m_targetPos == Vector3.zero)
		{
			return m_TargetPath;
		}
		if (PlayerController.Instance == null)
		{
			return m_TargetPath;
		}
		Vector3 position = PlayerController.Instance.Position;
		if (Physics.Raycast(new Ray(position + Vector3.up, Vector3.down), out var hitInfo, 50f, 1 << LayerManager.layerDefault, QueryTriggerInteraction.Ignore))
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMeshQueryFilter filter = new NavMeshQueryFilter
			{
				areaMask = -1
			};
			if (!NavMesh.SamplePosition(hitInfo.point, out var _, 5f, filter))
			{
				return m_TargetPath;
			}
			if (NavMesh.CalculatePath(hitInfo.point, m_targetPos, filter, navMeshPath))
			{
				float num = 0f;
				Vector3 vector = Vector3.zero;
				Vector3 zero = Vector3.zero;
				for (int i = 0; i < navMeshPath.corners.Length; i++)
				{
					zero = navMeshPath.corners[i];
					if (vector != Vector3.zero)
					{
						num += Vector3.Distance(zero, vector);
					}
					if (num >= 50f)
					{
						break;
					}
					vector = zero;
					m_TargetPath.Add(zero);
				}
			}
		}
		return m_TargetPath;
	}

	private void DrawTargetPath()
	{
	}

	private void UpdateMainViewQuestHintCursor()
	{
		if (!(MainView.instance == null))
		{
			if (m_targetPos != Vector3.zero && m_targetPosType != MainView.QuestHintCursorType.NONE && PlayerController.Instance != null && !PlayerController.Instance.m_IsInCombat && !WorldManager.Instance.m_IsInJuQing)
			{
				MainView.instance.ShowQuestHintCursor();
				MainView.instance.UpdateQuestHintCursorPos(m_targetPos + Vector3.up * 0.2f, m_targetPosType);
			}
			else
			{
				MainView.instance.HideQuestHintCursor();
			}
		}
	}

	private void OnDrawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.yellow;
		foreach (Vector3 item in m_TargetPath)
		{
			Gizmos.DrawCube(item, Vector3.one * 0.5f);
		}
		Gizmos.color = color;
	}
}
