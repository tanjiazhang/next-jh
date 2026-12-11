using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using SweetPotato;
using UnityEngine;

public class MenPaiBuildTitleGroup : MonoBehaviour
{
	[SerializeField]
	private BuildTitlePrefab _Prefab;

	[SerializeField]
	private RectTransform _PoolRoot;

	[SerializeField]
	private RectTransform _Content;

	private Dictionary<long, BuildTitlePrefab> m_ActiveTitle = new Dictionary<long, BuildTitlePrefab>();

	private Coroutine m_InitCo;

	private void Awake()
	{
		_Prefab.SetActivate(active: false);
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdateTitlePos);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdateTitlePos);
	}

	private void UpdateTitlePos(CinemachineBrain brain)
	{
		foreach (KeyValuePair<long, BuildTitlePrefab> item in m_ActiveTitle)
		{
			item.Value.SetPosition();
		}
	}

	public void OpenPanel()
	{
		base.gameObject.SetActivate(active: true);
		ClearTitle();
		StartCoroutine(InitTitle());
	}

	public void ClosePanel()
	{
		base.gameObject.SetActivate(active: false);
	}

	private IEnumerator InitTitle()
	{
		List<BuildEntity> buildEntityByType = MenPaiView.MenPaiEntity.GetBuildEntityByType(BuildType.宗门考核);
		if (buildEntityByType.Count == 0)
		{
			yield break;
		}
		BuildEntity buildEntity = buildEntityByType[0];
		if (buildEntity != null)
		{
			while (buildEntity.m_UnitController == null)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		RefreshTitle();
	}

	public void RefreshTitle()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, BuildEntity> item in WorldManager.Instance.m_BuildEntityDir)
		{
			if (item.Value.m_UnitController != null && item.Value.GetBuildPrototype().type != -1)
			{
				list.Add(item.Key);
				if (m_ActiveTitle.ContainsKey(item.Key))
				{
					m_ActiveTitle[item.Key].SetActivate(active: true);
				}
				else
				{
					AddTitle(item.Value);
				}
			}
		}
		List<long> list2 = new List<long>();
		foreach (KeyValuePair<long, BuildTitlePrefab> item2 in m_ActiveTitle)
		{
			if (!list.Contains(item2.Key))
			{
				list2.Add(item2.Key);
			}
		}
		foreach (long item3 in list2)
		{
			RemoveTitle(item3);
		}
	}

	private void AddTitle(BuildEntity buildEntity)
	{
		BuildTitlePrefab buildTitlePrefab = null;
		buildTitlePrefab = ((_PoolRoot.childCount <= 0) ? Object.Instantiate(_Prefab, _PoolRoot) : _PoolRoot.GetChild(0).GetComponent<BuildTitlePrefab>());
		buildTitlePrefab.transform.SetParent(_Content);
		buildTitlePrefab.SetActivate(active: true);
		buildTitlePrefab.Init(buildEntity);
		m_ActiveTitle.Add(buildEntity.guid, buildTitlePrefab);
	}

	private void RemoveTitle(long buildId)
	{
		Transform obj = m_ActiveTitle[buildId].transform;
		obj.SetParent(_PoolRoot);
		obj.SetActivate(active: false);
		m_ActiveTitle.Remove(buildId);
	}

	private void ClearTitle()
	{
		while (_Content.childCount > 0)
		{
			Transform child = _Content.GetChild(0);
			child.SetActivate(active: false);
			child.SetParent(_PoolRoot);
		}
		m_ActiveTitle.Clear();
	}
}
