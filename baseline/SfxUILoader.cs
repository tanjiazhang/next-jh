using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class SfxUILoader : MonoBehaviour
{
	public string m_sfx_name;

	public Vector3 m_scale = new Vector3(320f, 320f, 320f);

	public int m_index;

	private int m_x;

	private int m_z;

	public List<AssetObjectRefHolder> m_lst = new List<AssetObjectRefHolder>();

	public int m_width = 10;

	private float m_lastupdatetime;

	private void Awake()
	{
		m_index = 0;
		m_lst.Clear();
		SetSfxName(m_sfx_name);
	}

	public void OnDestroy()
	{
		foreach (AssetObjectRefHolder item in m_lst)
		{
			item.Clear();
		}
	}

	private void LoadSfx(string sfxName)
	{
		m_sfx_name = sfxName;
		if (string.IsNullOrEmpty(m_sfx_name))
		{
			return;
		}
		LoadFinishedCreateObject loadFinishedCreateObject = new LoadFinishedCreateObject();
		loadFinishedCreateObject.parentGameObject = base.gameObject;
		loadFinishedCreateObject.callBack = delegate(Object obj, LoadFinishedProcessor _customParams)
		{
			GameObject gameObject = null;
			gameObject = obj as GameObject;
			if (gameObject != null)
			{
				m_index++;
				m_x = m_index % 20;
				if (m_x == 1 && m_index != 1)
				{
					m_z++;
				}
				gameObject.transform.position = new Vector3(m_width * m_x, 0f, m_z * m_width);
				AssetObjectRefHolder item = new AssetObjectRefHolder
				{
					gameObject = gameObject,
					assetObjectRef = loadFinishedCreateObject.assetObjectRef
				};
				m_lst.Add(item);
				gameObject.transform.localScale = m_scale;
				int layer = base.gameObject.layer;
				Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = layer;
				}
				Animation[] componentsInChildren2 = gameObject.GetComponentsInChildren<Animation>(includeInactive: true);
				for (int j = 0; j < componentsInChildren2.Length; j++)
				{
					componentsInChildren2[j].cullingType = AnimationCullingType.AlwaysAnimate;
				}
			}
		};
		if ((bool)ResourceManager.Instance)
		{
			ResourceManager.Instance.LoadAssetAsync<GameObject>("SFX/" + sfxName, loadFinishedCreateObject);
		}
	}

	private void Update()
	{
		if (!(Time.time > m_lastupdatetime + 5f))
		{
			return;
		}
		for (int i = 0; i < m_lst.Count; i++)
		{
			m_lst[i].gameObject.SetActive(value: false);
		}
		if (Time.time > m_lastupdatetime + 6f)
		{
			m_lastupdatetime = Time.time;
			for (int j = 0; j < m_lst.Count; j++)
			{
				m_lst[j].gameObject.SetActive(value: true);
			}
		}
	}

	public void SetSfxName(string name)
	{
	}
}
