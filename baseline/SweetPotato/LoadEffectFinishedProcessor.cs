using UnityEngine;

namespace SweetPotato;

internal class LoadEffectFinishedProcessor : LoadFinishedProcessor
{
	public long sfxId;

	public float sfxScale = 1f;

	public bool isUIEffect;

	public int layer;

	public override void OnLoadAssetFinishedFailed(Object prefabObject)
	{
		if (EffectManager.Instance.HasEffect(sfxId) && prefabObject == null)
		{
			EffectManager.Instance.RemoveEffect(sfxId);
		}
	}

	public override bool OnLoadAssetFinished(Object prefabObject)
	{
		if (!EffectManager.Instance.HasEffect(sfxId))
		{
			return false;
		}
		if (prefabObject == null)
		{
			EffectManager.Instance.RemoveEffect(sfxId);
			base.OnLoadAssetFail();
			return false;
		}
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(sfxId);
		if (effectProxy == null)
		{
			return false;
		}
		GameObject gameObject = null;
		gameObject = Object.Instantiate(prefabObject, Vector3.zero, Quaternion.identity) as GameObject;
		gameObject.transform.parent = effectProxy.gameObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale *= sfxScale;
		UnityHelper.SetGameObjectLayer(effectProxy.gameObject, layer, mbIncludeSfx: true);
		if (isUIEffect)
		{
			gameObject.transform.localPosition += new Vector3(0f, 0f, -10f);
			Form component = holder.GetComponent<Form>();
			if (component != null)
			{
				Transform[] componentsInChildren = effectProxy.gameObject.GetComponentsInChildren<Transform>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = LayerManager.GetLayerUI();
					Renderer component2 = componentsInChildren[i].GetComponent<Renderer>();
					if (component2 != null)
					{
						component2.sortingOrder += component.Depth;
					}
				}
			}
		}
		_ = sfxScale;
		_ = 1f;
		effectProxy.assetObjectRef = assetObjectRef;
		effectProxy.IsHasLoadEffect = true;
		effectProxy.Play();
		return base.OnLoadAssetFinished(gameObject);
	}
}
