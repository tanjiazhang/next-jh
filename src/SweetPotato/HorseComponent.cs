using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class HorseComponent : MonoBehaviour
{
	public HorseController m_HorseController;

	public List<int> m_Loading = new List<int>();

	private Vector3 m_MaLastPos;

	private float lastCheckTime;

	private Vector3 m_CallSetRandomPos = Vector3.zero;

	private Coroutine m_coroutine;

	public void CallHorse()
	{
		if (m_HorseController == null)
		{
			return;
		}
		if (PlayerController.Instance != null)
		{
			PlayerStateComponent.MoveState moveState = PlayerController.Instance.m_PlayerStateComponent.m_MoveState;
			if ((uint)(moveState - 27) <= 1u || (uint)(moveState - 40) <= 1u || (PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_IDLE && PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_RUN && PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_RUN2 && PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_CALL_MA))
			{
				return;
			}
		}
		Vector3 vector = m_HorseController.Position;
		if (Physics.Raycast(vector + Vector3.up * 50f, Vector3.down, out var hitInfo, 500f, LayerManager.layerDefault, QueryTriggerInteraction.Ignore))
		{
			vector = hitInfo.point;
		}
		if (m_CallSetRandomPos != Vector3.zero)
		{
			vector = m_CallSetRandomPos;
			m_HorseController.transform.position = vector;
			m_CallSetRandomPos = Vector3.zero;
		}
		if (!MoveComponent.GetPositionOnNavMesh(vector, out var _, 0.2f))
		{
			m_HorseController.transform.position = PlayerController.Instance.Position;
		}
		if (Vector3.Distance(PlayerController.Instance.Position, m_HorseController.transform.position) > 2f)
		{
			m_MaLastPos = m_HorseController.Position;
			float value = 4f;
			if (PlayerController.Instance.m_PlayerStateComponent.m_RunSpeed < 3f)
			{
				value = 4f;
			}
			if (PlayerController.Instance.m_PlayerStateComponent.m_RunSpeed > 4f)
			{
				value = PlayerController.Instance.m_PlayerStateComponent.m_RunSpeed * 1.5f;
			}
			value = Mathf.Clamp(value, 0f, 6f);
			m_HorseController.m_MoveComponent.AutoFindWay(PlayerController.Instance.Position, 1f, value * 2f);
			if (m_coroutine != null)
			{
				StopCoroutine(m_coroutine);
			}
			m_coroutine = StartCoroutine(WaitForCheckMaKaPos());
		}
		if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_CALL_MA)
		{
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_CALL_MA);
		}
	}

	public void CreateHorseThenCall(int modelId = 3117)
	{
		if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_CALL_MA)
		{
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_CALL_MA);
		}
		Vector3 maRandomPos = GetMaRandomPos();
		LoadMaModel(modelId, delegate
		{
			AppGame.Instance.WaitFrameDo(3, delegate
			{
				CallHorse();
			});
		}, maRandomPos);
	}

	public void LoadMaModel(int modelId, Action action, Vector3 prePos)
	{
		if (!m_Loading.Contains(modelId))
		{
			if (m_HorseController != null)
			{
				UnityEngine.Object.Destroy(m_HorseController.gameObject);
				m_HorseController = null;
			}
			m_Loading.Add(modelId);
			GameObject horseControllerObj = new GameObject("HorseController_" + modelId);
			horseControllerObj.transform.SetParent(PlayerController.Instance.transform.parent.transform);
			string text = "Prefab/Creature/" + ResoureNode.GetPathById(modelId);
			if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
			{
				text += "_sub";
			}
			LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
			loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
			{
				(obj as GameObject).transform.position = Vector3.zero;
				Tools.SetLayer(horseControllerObj, LayerManager.layerPlayer);
				m_HorseController = horseControllerObj.GetOrAddComponent<HorseController>();
				m_HorseController.m_HorseId = modelId;
				m_HorseController.transform.position = prePos;
				m_HorseController.m_Owner = PlayerController.Instance;
				m_HorseController.assetObjectRef = loadFinishedProcessor.assetObjectRef;
				m_HorseController.ConfigComponent();
				m_Loading.Remove(modelId);
				action?.Invoke();
			};
			loadFinishedProcessor.parentGameObject = horseControllerObj;
			ResourceManager.Instance.LoadAssetAsync<GameObject>(text, loadFinishedProcessor);
		}
	}

	public void Destroy()
	{
		if (!(m_HorseController == null))
		{
			UnityEngine.Object.Destroy(m_HorseController.gameObject);
			m_HorseController = null;
		}
	}

	public void ManagerUpdate()
	{
		if (!(m_HorseController != null))
		{
			return;
		}
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(9);
		if (item == null)
		{
			UnityEngine.Object.Destroy(m_HorseController.gameObject);
			m_HorseController = null;
			return;
		}
		if (int.TryParse(item.Proto_NOS().miscvalue1, out var result))
		{
			ItemMaPrototype infoById = ItemMaPrototype.GetInfoById(result);
			if (infoById != null && m_HorseController.m_HorseId != infoById.value1)
			{
				UnityEngine.Object.Destroy(m_HorseController.gameObject);
				m_HorseController = null;
				PlayerController.Instance.m_HorseComponent.CreateHorseThenCall(infoById.value1);
				return;
			}
		}
		CheckMaDistance();
		m_HorseController?.ManagedUpdate();
	}

	public void CheckMaDistance()
	{
		if (Time.time - lastCheckTime > 0.25f)
		{
			lastCheckTime = Time.time;
			m_HorseController.m_DirToPlayer = PlayerController.Instance.Position - m_HorseController.Position;
			m_HorseController.m_DistanceSqr2Player = m_HorseController.m_DirToPlayer.sqrMagnitude;
			if (m_HorseController.m_DistanceSqr2Player >= 900f)
			{
				Destroy();
			}
		}
	}

	private IEnumerator WaitForCheckMaKaPos()
	{
		float time = 0f;
		while (Vector3.Distance(PlayerController.Instance.Position, m_HorseController.transform.position) > 2f)
		{
			yield return null;
			time += Time.deltaTime;
			if (time >= 5f)
			{
				m_HorseController.transform.position = PlayerController.Instance.Position;
			}
		}
	}

	private Vector3 GetMaRandomPos()
	{
		Vector3 playerPos = PlayerController.Instance.Position;
		List<WayPoint> list = (from e in WayPoint.mTemplateList
			where Vector3.Distance(e.Value.position, playerPos) <= 20f
			select e.Value).ToList();
		Vector3 vector = Vector3.zero;
		if (list.Count > 0)
		{
			vector = list[UnityEngine.Random.Range(0, list.Count)].position;
		}
		Vector3 zero = Vector3.zero;
		zero = ((!(vector != Vector3.zero)) ? MapAreaEvent.GetPlayerBackRandomPos(10f, 20f) : vector);
		if (Physics.Raycast(zero + Vector3.up * 50f, Vector3.down, out var hitInfo, 500f, LayerManager.layerDefault, QueryTriggerInteraction.Ignore))
		{
			zero = hitInfo.point;
		}
		Vector3 hitPos = zero;
		int num = 10;
		while (!MoveComponent.GetPositionOnNavMesh(zero, out hitPos, (float)num / 10f))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("pos:{0} can not nav", zero);
			}
			zero = MapAreaEvent.GetPlayerBackRandomPos(10f, 20f);
			num++;
			if (num > 1000)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("pos:{0} can not find nav pos", zero);
				}
				return zero;
			}
		}
		return zero;
	}

	public void HideHorse()
	{
		if (m_HorseController != null)
		{
			UnityEngine.Object.Destroy(m_HorseController.gameObject);
			m_HorseController = null;
		}
	}
}
