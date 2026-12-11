using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class EffectManager : MonoBehaviour
{
	private Dictionary<string, List<EffectProxy>> m_sfxCache = new Dictionary<string, List<EffectProxy>>();

	private Dictionary<long, EffectProxy> m_Effects = new Dictionary<long, EffectProxy>();

	private static EffectManager m_Instance;

	private long m_curSfxId;

	private List<long> m_TmpKeys = new List<long>();

	private long sfx2_id;

	public static EffectManager Instance => m_Instance;

	private EffectManager()
	{
		m_curSfxId = 0L;
		m_Effects.Clear();
	}

	private void Awake()
	{
		m_Instance = this;
	}

	public Transform GetEffectTransform(long id)
	{
		if (m_Effects.ContainsKey(id))
		{
			return m_Effects[id].gameObject.transform;
		}
		return null;
	}

	public bool HasEffect(long id)
	{
		return m_Effects.ContainsKey(id);
	}

	public EffectProxy GetEffectProxy(long id)
	{
		EffectProxy value = null;
		m_Effects.TryGetValue(id, out value);
		return value;
	}

	public bool SetPosition(long id, Vector3 position)
	{
		if (m_Effects.ContainsKey(id))
		{
			m_Effects[id].gameObject.transform.position = position;
			return true;
		}
		return false;
	}

	public bool SetRotation(long id, Quaternion q)
	{
		if (m_Effects.ContainsKey(id))
		{
			m_Effects[id].gameObject.transform.rotation = q;
			return true;
		}
		return false;
	}

	public void SetPlaySpeed(long id, float playSpeed)
	{
		EffectProxy effectProxy = GetEffectProxy(id);
		if (!(effectProxy != null))
		{
			return;
		}
		effectProxy.playSpeed = 1f;
		ParticleSystem[] componentsInChildren = effectProxy.gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].playbackSpeed = playSpeed;
		}
		Animation[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Animation>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			foreach (AnimationState item in componentsInChildren2[j])
			{
				item.speed = playSpeed;
			}
		}
	}

	public bool SetlocalScale(long id, Vector3 scale)
	{
		if (m_Effects.ContainsKey(id))
		{
			m_Effects[id].gameObject.transform.localScale = scale;
			return true;
		}
		return false;
	}

	public void RemoveEffect(long id)
	{
		if (id != -1)
		{
			EffectProxy value = null;
			if (m_Effects != null && m_Effects.TryGetValue(id, out value))
			{
				Object.Destroy(value.gameObject);
				m_Effects.Remove(id);
			}
		}
	}

	public void RemoveEffect(string name)
	{
		foreach (KeyValuePair<long, EffectProxy> effect in m_Effects)
		{
			if (effect.Value.effectName == name)
			{
				m_Effects.Remove(effect.Key);
				break;
			}
		}
	}

	public bool IsEffectPlaying(long id)
	{
		if (id == -1)
		{
			return false;
		}
		EffectProxy value = null;
		if (m_Effects != null && m_Effects.TryGetValue(id, out value))
		{
			return value.IsPlaying();
		}
		return false;
	}

	public void DeInit()
	{
		List<EffectProxy> list = new List<EffectProxy>();
		Dictionary<long, EffectProxy>.Enumerator enumerator = m_Effects.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				list.Add(enumerator.Current.Value);
			}
		}
		enumerator.Dispose();
		m_Effects.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].IsHasLoadEffect = false;
			Object.DestroyImmediate(list[i].gameObject);
		}
		Dictionary<string, List<EffectProxy>>.Enumerator enumerator2 = m_sfxCache.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			for (int j = 0; j < enumerator2.Current.Value.Count; j++)
			{
				Object.DestroyImmediate(enumerator2.Current.Value[j].gameObject);
			}
		}
		enumerator2.Dispose();
		m_sfxCache.Clear();
	}

	public bool FindEffect(string _name)
	{
		return (from e in m_Effects.Values.ToList()
			where e.effectName.Contains(_name)
			select e).ToList().Count > 0;
	}

	public long PlayEffect(MonoBehaviour holder, string effectName, GameObject target, bool follow, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, float speed = 1f)
	{
		if (effectName.Length <= 1)
		{
			return -1L;
		}
		Vector3 targetPos = Vector3.zero;
		Quaternion targetRot = Quaternion.identity;
		if (!follow)
		{
			targetPos = target.transform.position;
			targetRot = target.transform.rotation;
		}
		return PlayEffect(holder, effectName, target, follow, targetPos, targetRot, Vector3.one, isFlush, loadFinishedCallback, isUI: false, 1f, speed);
	}

	public long PlayEffect2(MonoBehaviour holder, string effectName, GameObject target, bool follow, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null)
	{
		Vector3 targetPos = Vector3.zero;
		Quaternion targetRot = Quaternion.identity;
		if (!follow)
		{
			targetPos = target.transform.position;
			targetRot = target.transform.rotation;
		}
		sfx2_id = PlayEffect(holder, effectName, target, follow, targetPos, targetRot, new Vector3(1f, 1f, 1f), isFlush, loadFinishedCallback);
		return sfx2_id;
	}

	public long PlayEffectForUI(MonoBehaviour holder, string effectName, GameObject target, bool follow, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, float SFXscale = 1f)
	{
		Vector3 targetPos = Vector3.zero;
		Quaternion targetRot = Quaternion.identity;
		if (!follow)
		{
			targetPos = target.transform.position;
			targetRot = target.transform.rotation;
		}
		return PlayEffect(holder, effectName, target, follow, targetPos, targetRot, Vector3.one, isFlush, loadFinishedCallback, isUI: true, SFXscale);
	}

	public long PlayEffect(MonoBehaviour holder, string effectName, GameObject target, bool follow, Vector3 targetPos, Quaternion targetRot, Vector3 targetScale, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, bool isUI = false, float SFXscale = 1f, float speed = 1f)
	{
		if (effectName.Length <= 1)
		{
			return -1L;
		}
		PlayEffectFromAssert(holder, effectName, target, follow, targetPos, targetRot, targetScale, m_curSfxId, isFlush, loadFinishedCallback, isUI, SFXscale, speed);
		m_curSfxId++;
		return m_curSfxId - 1;
	}

	public long PlayEffect(MonoBehaviour holder, string effectName, GameObject target, bool follow, Vector3 targetPos, Quaternion targetRot, Vector3 targetScale, int layer, float ftime, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, bool isUI = false, float SFXscale = 1f, float speed = 1f)
	{
		if (effectName.Length <= 1)
		{
			return -1L;
		}
		PlayEffectFromAssert(holder, effectName, target, follow, targetPos, targetRot, targetScale, m_curSfxId, isFlush, loadFinishedCallback, isUI, SFXscale, speed, layer, ftime);
		m_curSfxId++;
		return m_curSfxId - 1;
	}

	public long PlayEffectInLocal(MonoBehaviour holder, string effectName, GameObject target, Vector3 localPos, Quaternion localRot, Vector3 localScale, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, bool isUI = false, float SFXscale = 1f, float speed = 1f)
	{
		if (effectName.Length <= 1)
		{
			return -1L;
		}
		PlayEffectFromAssertInLocal(holder, effectName, target, localPos, localRot, localScale, m_curSfxId, isFlush, loadFinishedCallback, isUI, SFXscale, speed);
		m_curSfxId++;
		return m_curSfxId - 1;
	}

	private void PlayEffectFromAssert(MonoBehaviour holder, string effectName, GameObject target, bool follow, Vector3 targetPos, Quaternion targetRot, Vector3 targetScale, long sfxId, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, bool isUI = false, float SFXscale = 1f, float speed = 1f, int layer = 0, float ftime = -1f)
	{
		if (effectName.Length > 1 && (!follow || !(target == null)))
		{
			EffectProxy effectProxy = CreateEffectProxy(effectName);
			effectProxy.follow = follow;
			effectProxy.playSpeed = speed;
			effectProxy.ftime = ftime;
			if (follow)
			{
				effectProxy.transform.parent = target.transform;
				effectProxy.transform.localPosition = Vector3.zero;
				effectProxy.transform.localRotation = Quaternion.identity;
				effectProxy.transform.localScale = targetScale;
			}
			else
			{
				effectProxy.transform.position = targetPos;
				effectProxy.transform.rotation = targetRot;
				effectProxy.transform.localScale = targetScale;
			}
			effectProxy.sfxId = sfxId;
			m_Effects.Add(m_curSfxId, effectProxy);
			effectProxy.gameObject.SetActive(value: true);
			if (!effectProxy.IsHasLoadEffect)
			{
				string fileName = ResourcePath.SFXDir + effectName;
				LoadEffectFinishedProcessor loadEffectFinishedProcessor = new LoadEffectFinishedProcessor();
				loadEffectFinishedProcessor.callBack = loadFinishedCallback;
				loadEffectFinishedProcessor.isUIEffect = isUI;
				loadEffectFinishedProcessor.sfxId = sfxId;
				loadEffectFinishedProcessor.sfxScale = SFXscale;
				loadEffectFinishedProcessor.holder = holder;
				loadEffectFinishedProcessor.layer = layer;
				ResourceManager.Instance.LoadEffectAsync<GameObject>(fileName, loadEffectFinishedProcessor);
			}
			else
			{
				effectProxy.Play();
			}
		}
	}

	private void PlayEffectFromAssertInLocal(MonoBehaviour holder, string effectName, GameObject target, Vector3 targetPos, Quaternion targetRot, Vector3 targetScale, long sfxId, bool isFlush = false, LoadFinishedProcessor.LoadFinishedCallback loadFinishedCallback = null, bool isUI = false, float SFXscale = 1f, float speed = 1f, int layer = 0, float ftime = -1f)
	{
		if (effectName.Length > 1 && !(target == null))
		{
			EffectProxy effectProxy = CreateEffectProxy(effectName);
			effectProxy.follow = true;
			effectProxy.playSpeed = speed;
			effectProxy.ftime = ftime;
			effectProxy.transform.parent = target.transform;
			effectProxy.transform.localPosition = targetPos;
			effectProxy.transform.localRotation = targetRot;
			effectProxy.transform.localScale = targetScale;
			effectProxy.sfxId = sfxId;
			m_Effects.Add(m_curSfxId, effectProxy);
			effectProxy.gameObject.SetActive(value: true);
			if (!effectProxy.IsHasLoadEffect)
			{
				string fileName = ResourcePath.SFXDir + effectName;
				LoadEffectFinishedProcessor loadEffectFinishedProcessor = new LoadEffectFinishedProcessor();
				loadEffectFinishedProcessor.callBack = loadFinishedCallback;
				loadEffectFinishedProcessor.isUIEffect = isUI;
				loadEffectFinishedProcessor.sfxId = sfxId;
				loadEffectFinishedProcessor.sfxScale = SFXscale;
				loadEffectFinishedProcessor.holder = holder;
				loadEffectFinishedProcessor.layer = layer;
				ResourceManager.Instance.LoadAssetAsync<GameObject>(fileName, loadEffectFinishedProcessor);
			}
			else
			{
				effectProxy.Play();
			}
		}
	}

	public EffectProxy CreateEffectProxy(string effectName)
	{
		EffectProxy effectProxy = null;
		if (effectProxy == null)
		{
			GameObject gameObject = new GameObject(effectName);
			if (AppGame.Instance != null && AppGame.Instance._SfxRoot != null)
			{
				gameObject.transform.parent = AppGame.Instance._SfxRoot.transform;
			}
			effectProxy = gameObject.AddComponent<EffectProxy>();
		}
		effectProxy.effectName = effectName;
		return effectProxy;
	}

	public void FreeEffectProxy(EffectProxy effectProxy)
	{
	}

	public void SetEffectFixedRotation(long id)
	{
		if (m_Effects.ContainsKey(id))
		{
			m_Effects[id].m_Fixed = true;
		}
	}
}
