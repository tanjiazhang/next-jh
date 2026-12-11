using System.Collections;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class FuBenManager : Singleton<FuBenManager>
{
	public class FuBenMapInfo
	{
		public FuBen m_FuBen;

		public NpcEntity m_NpcEntity;
	}

	[GameSaveKey("1")]
	public List<FuBen> m_CreatedFuBen = new List<FuBen>();

	[GameSaveKey("2")]
	public ulong m_FuBenIdGenerator;

	public List<FuBen> m_NeedRemove = new List<FuBen>();

	private List<FuBenMapInfo> m_CachedFuBenMapInfos = new List<FuBenMapInfo>();

	private float m_CacheTime;

	public void ManagerUpdate()
	{
		if (m_NeedRemove.Count > 0)
		{
			foreach (FuBen item in m_NeedRemove)
			{
				m_CreatedFuBen.Remove(item);
			}
			m_NeedRemove.Clear();
		}
		if (m_CreatedFuBen.Count <= 0)
		{
			return;
		}
		foreach (FuBen item2 in m_CreatedFuBen)
		{
			item2.Update();
		}
	}

	public void RemoveFuBen(FuBen fuBen)
	{
		if (!m_NeedRemove.Contains(fuBen))
		{
			fuBen.OnRemove();
			m_NeedRemove.Add(fuBen);
		}
		if (MainView.instance?.m_MainViewFuBenTip?.m_CurrentFuBen == fuBen)
		{
			MainView.instance?.m_MainViewFuBenTip?.SetCurrentFuBen(null);
		}
	}

	public void AddFuBen(FuBen fuBen)
	{
		if (!m_CreatedFuBen.Contains(fuBen))
		{
			m_CreatedFuBen.Add(fuBen);
		}
	}

	public void OnFuBenExpire(FuBen fuBen)
	{
		fuBen.OnExpire();
		RemoveFuBen(fuBen);
	}

	public void OnFuBenFinish(FuBen fuBen)
	{
		fuBen.OnFinish();
		RemoveFuBen(fuBen);
	}

	public void OnNpcCreateFuBen(NpcEntity npcEntity)
	{
		AppGame.Instance.StartCoroutine(OnNpcCreateFuBenIE(npcEntity));
	}

	private IEnumerator OnNpcCreateFuBenIE(NpcEntity npcEntity)
	{
		yield return new WaitForEndOfFrame();
		if (m_CreatedFuBen.Count >= 5)
		{
			WorldManager.Instance.RemoveEntityEndOfFrame(npcEntity.guid);
			yield break;
		}
		FuBen fuBen = new FuBen();
		fuBen.Init(npcEntity);
		fuBen.OnStart();
		AddFuBen(fuBen);
	}

	public void OnNpcEnterFuBen(NpcEntity npcEntity)
	{
		FuBen npcFuBen = GetNpcFuBen(npcEntity.guid);
		if (npcFuBen != null)
		{
			MainView.instance?.m_MainViewFuBenTip?.SetCurrentFuBen(npcFuBen);
		}
	}

	public void OnNpcExitFuBen(NpcEntity npcEntity)
	{
		if (MainView.instance?.m_MainViewFuBenTip?.m_CurrentFuBen?.m_NpcId == npcEntity.guid)
		{
			MainView.instance?.m_MainViewFuBenTip?.SetCurrentFuBen(null);
		}
	}

	public void OnNpcDead(NpcEntity npcEntity)
	{
		foreach (FuBen item in m_CreatedFuBen)
		{
			item.OnNpcDead(npcEntity);
		}
		NotityUI();
	}

	public void OnEntityRemove(NpcEntity npcEntity)
	{
		if (m_CreatedFuBen.Count <= 0)
		{
			return;
		}
		foreach (FuBen item in m_CreatedFuBen)
		{
			if (item.m_NpcId == npcEntity.guid)
			{
				RemoveFuBen(item);
				break;
			}
		}
	}

	public void NotityUI()
	{
	}

	public FuBen GetNpcFuBen(long npcGuid)
	{
		foreach (FuBen item in m_CreatedFuBen)
		{
			if (item.m_NpcId == npcGuid)
			{
				return item;
			}
		}
		return null;
	}

	public List<FuBenMapInfo> GetFuBenInfoForMap(bool fromCache = false)
	{
		if (Time.time - m_CacheTime <= 2f && fromCache)
		{
			return m_CachedFuBenMapInfos;
		}
		m_CachedFuBenMapInfos.Clear();
		m_CacheTime = Time.time;
		foreach (FuBen item in m_CreatedFuBen)
		{
			FuBenMapInfo fuBenMapInfo = FuBenToInfo(item);
			if (fuBenMapInfo.m_NpcEntity != null)
			{
				m_CachedFuBenMapInfos.Add(fuBenMapInfo);
			}
		}
		return m_CachedFuBenMapInfos;
	}

	public FuBenMapInfo FuBenToInfo(FuBen fuBen)
	{
		return new FuBenMapInfo
		{
			m_FuBen = fuBen,
			m_NpcEntity = (WorldManager.Instance.GetEntity(fuBen.m_NpcId) as NpcEntity)
		};
	}

	public void Save(JsonWriterWrap baseData)
	{
		JsonWriterWrap jsonWriterWrap = baseData.NewJsonData("啊波吃的饿佛哥");
		jsonWriterWrap.WriteObjectStart();
		if (m_CreatedFuBen.Count > 0)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_CreatedFuBen") + "_C", m_CreatedFuBen.Count);
			for (int i = 0; i < m_CreatedFuBen.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(Tools.GetGameSaveKey(this, "m_CreatedFuBen") + "_" + i);
				jsonWriterWrap2.WriteObjectStart();
				m_CreatedFuBen[i].Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_FuBenIdGenerator"), m_FuBenIdGenerator);
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData baseData)
	{
		m_CreatedFuBen.Clear();
		if (!baseData.ContainsKey("啊波吃的饿佛哥"))
		{
			return;
		}
		JsonData jsonData = baseData["啊波吃的饿佛哥"];
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_CreatedFuBen") + "_C"))
		{
			int num = (int)jsonData[Tools.GetGameSaveKey(this, "m_CreatedFuBen") + "_C"];
			for (int i = 0; i < num; i++)
			{
				FuBen fuBen = new FuBen();
				fuBen.Load(jsonData[Tools.GetGameSaveKey(this, "m_CreatedFuBen") + "_" + i]);
				m_CreatedFuBen.Add(fuBen);
			}
		}
		if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FuBenIdGenerator")))
		{
			m_FuBenIdGenerator = ulong.Parse(jsonData[Tools.GetGameSaveKey(this, "m_FuBenIdGenerator")].ToString());
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}
}
