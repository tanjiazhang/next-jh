using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class RefreshManager : MonoBehaviour
{
	public Dictionary<long, SpawnPointEntity> m_SpawnPointEntityDir = new Dictionary<long, SpawnPointEntity>();

	public int g_nGuid = 10000000;

	private float m_LastUpdateTime = float.MinValue;

	private float m_UpdateInterval = 1f;

	private static RefreshManager mInstance;

	public Dictionary<int, int> m_SpawnedNpcCount = new Dictionary<int, int>();

	private bool m_IsInUpdateReal;

	private Coroutine m_UpdateRealIE;

	public static RefreshManager Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	private void Start()
	{
	}

	public void ClearData()
	{
		m_SpawnPointEntityDir.Clear();
		m_LastUpdateTime = float.MinValue;
		m_UpdateInterval = 1f;
		m_SpawnedNpcCount.Clear();
	}

	public void Init()
	{
		m_SpawnPointEntityDir.Clear();
		foreach (SpawnPointPrototype mRefreshId in SpawnPointPrototype.mRefreshIdList)
		{
			SpawnPointPrototype spawnPointPrototype = mRefreshId;
			if (spawnPointPrototype != null && spawnPointPrototype.isActive != 0)
			{
				SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
				spawnPointEntity.IsRefreshManagerFrom = true;
				spawnPointEntity.m_SpawnPointPrototype = spawnPointPrototype;
				spawnPointEntity.Init();
				m_SpawnPointEntityDir.Add(mRefreshId.id, spawnPointEntity);
			}
		}
	}

	public void RefreshNewGame()
	{
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if (item.Value.m_SpawnPointPrototype.refreshType == 1 && item.Value.isActive)
			{
				item.Value.Refresh();
			}
		}
	}

	public void SplitGrid()
	{
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if (item.Value.m_SpawnPointPrototype.refreshType == 1)
			{
				item.Value.SplitGrid();
			}
		}
	}

	public void RefreshInterval()
	{
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if (item.Value.m_SpawnPointPrototype.refreshType == 2 && item.Value.isActive)
			{
				item.Value.Refresh();
			}
		}
	}

	public void LoadFinished()
	{
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if (item.Value.m_SpawnPointPrototype.refreshType == 2)
			{
				item.Value.m_SpawnPointChildList.Clear();
			}
		}
		SplitGrid();
		RefreshInterval();
	}

	private void Update()
	{
		if (!(WorldManager.Instance == null) && !WorldManager.Instance.m_bLoadingScene && !GameSaving.Instance.IsLoadingData && !(Time.time - m_LastUpdateTime <= m_UpdateInterval))
		{
			Singleton<SpawnPonitGrid>.Instance.ManagedUpdate();
			if (m_UpdateRealIE == null)
			{
				m_UpdateRealIE = StartCoroutine(UpdateRealIE());
			}
		}
	}

	public void StopUpdateRealIE()
	{
		if (m_UpdateRealIE != null)
		{
			StopCoroutine(m_UpdateRealIE);
			m_UpdateRealIE = null;
		}
	}

	public void UpdateReal()
	{
		m_LastUpdateTime = Time.time;
		Dictionary<long, SpawnPointEntity>.Enumerator enumerator = m_SpawnPointEntityDir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.isActive)
			{
				enumerator.Current.Value.ManagedUpdate();
			}
		}
	}

	private IEnumerator UpdateRealIE()
	{
		m_LastUpdateTime = Time.time;
		m_IsInUpdateReal = true;
		int count = 0;
		Dictionary<long, SpawnPointEntity>.Enumerator dictEnumerator = m_SpawnPointEntityDir.GetEnumerator();
		while (true)
		{
			bool flag = false;
			try
			{
				if (dictEnumerator.MoveNext())
				{
					if (dictEnumerator.Current.Value.isActive)
					{
						flag = dictEnumerator.Current.Value.ManagedUpdate();
					}
					goto IL_00b2;
				}
			}
			catch (Exception)
			{
				m_IsInUpdateReal = false;
				m_UpdateRealIE = null;
				yield break;
			}
			break;
			IL_00b2:
			if (flag)
			{
				count = 0;
				yield return null;
				continue;
			}
			count++;
			if (count >= 5)
			{
				count = 0;
				yield return null;
			}
		}
		m_IsInUpdateReal = false;
		m_UpdateRealIE = null;
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("refreshEntitys");
		jsonWriterWrap.WriteObjectStart();
		new List<long>();
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if ((item.Value.m_SpawnPointPrototype.refreshType == 1 || item.Value.m_SpawnPointPrototype.refreshType == 2) && item.Value.m_SpawnPointChildList.Count != 0)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(item.Key.ToString());
				jsonWriterWrap2.WriteObjectStart();
				item.Value.Save(jsonWriterWrap);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		jsonWriterWrap.WriteEndObject();
		data.WritePropertyJson("m_SpawnedNpcCount", m_SpawnedNpcCount);
		data.WriteProperty("g_nGuid", g_nGuid);
	}

	public void Load(JsonData data)
	{
		Init();
		if (data.ContainsKey("refreshEntitys"))
		{
			foreach (string key in data["refreshEntitys"].Keys)
			{
				if (!m_SpawnPointEntityDir.TryGetValue(int.Parse(key), out var value))
				{
					continue;
				}
				value.Load(data["refreshEntitys"][key]);
				for (int i = 0; i < value.m_SpawnPointChildList.Count; i++)
				{
					value.m_SpawnPointChildList[i].m_SpawnPointEntity_NOS = value;
					if (value.m_SpawnPointChildList[i].guid != 0)
					{
						value.m_SpawnPointChildList[i].SetRefresh(0f);
					}
				}
			}
		}
		if (data.ContainsKey("m_SpawnedNpcCount"))
		{
			m_SpawnedNpcCount = JsonMapper.ToObject<Dictionary<int, int>>(data["m_SpawnedNpcCount"].ToString());
		}
		if (data.Keys.Contains("g_nGuid"))
		{
			g_nGuid = int.Parse(data["g_nGuid"].ToString());
		}
	}
}
