using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class RenderSFXComponent : MonoBehaviour
{
	private Dictionary<GameObject, Material[]> m_OldMaterials = new Dictionary<GameObject, Material[]>();

	private Dictionary<GameObject, Material[]> m_OutRedMaterials = new Dictionary<GameObject, Material[]>();

	private Dictionary<GameObject, Material[]> m_DissolveMaterials = new Dictionary<GameObject, Material[]>();

	private Dictionary<GameObject, Material[]> m_UnvisibleMaterials = new Dictionary<GameObject, Material[]>();

	public static int m_HeroRenderOder = 2460;

	private bool m_bIsDissolve;

	private Coroutine theCoroutine;

	private Coroutine theCoroutine2;

	private Coroutine theCoroutine3;

	private void OnDestroy()
	{
		DestroyMaterial(m_UnvisibleMaterials);
		DestroyMaterial(m_OutRedMaterials);
		DestroyMaterial(m_DissolveMaterials);
	}

	private void DestroyMaterial(Dictionary<GameObject, Material[]> materialMap)
	{
		Dictionary<GameObject, Material[]>.Enumerator enumerator = materialMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			for (int i = 0; i < enumerator.Current.Value.Length; i++)
			{
				Object.Destroy(enumerator.Current.Value[i]);
			}
		}
		enumerator.Dispose();
		materialMap.Clear();
	}

	public static void SetHeroMaterial(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			for (int j = 0; j < componentsInChildren[i].materials.Length; j++)
			{
				if (componentsInChildren[i].materials[j].renderQueue == m_HeroRenderOder + 20)
				{
					continue;
				}
				Shader shader = ResourceManager.Instance.GetShader(componentsInChildren[i].materials[j].shader.name);
				if (shader != null)
				{
					componentsInChildren[i].materials[j].shader = shader;
					if (componentsInChildren[i].materials[j].renderQueue < m_HeroRenderOder)
					{
						componentsInChildren[i].materials[j].renderQueue = m_HeroRenderOder;
					}
				}
			}
		}
	}

	public static void SetMaterialDiffuseColor(GameObject go, Color diffuseColor)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			for (int j = 0; j < componentsInChildren[i].materials.Length; j++)
			{
				componentsInChildren[i].materials[j].SetColor("_DiffuseColor", diffuseColor);
			}
		}
	}

	public void InitMaterials()
	{
	}

	private IEnumerator UnvisibleFadeGameObject(GameObject gameobject, float thetimeall, bool up)
	{
		Renderer[] renders = base.gameObject.GetComponentsInChildren<Renderer>();
		float time = 0f;
		while (time < thetimeall)
		{
			for (int i = 0; i < renders.Length; i++)
			{
				if (renders[i] == null)
				{
					continue;
				}
				Material[] materials = renders[i].materials;
				for (int j = 0; j < materials.Length; j++)
				{
					if (up)
					{
						materials[j].SetFloat("_DissolveFactor", time / thetimeall);
					}
					else
					{
						materials[j].SetFloat("_DissolveFactor", 1f - time / thetimeall);
					}
				}
			}
			time += Time.deltaTime;
			yield return new WaitForSeconds(0f);
		}
		if (!up)
		{
			yield break;
		}
		foreach (KeyValuePair<GameObject, Material[]> oldMaterial in m_OldMaterials)
		{
			if (!(oldMaterial.Key == null))
			{
				oldMaterial.Key.GetComponent<Renderer>().materials = oldMaterial.Value;
			}
		}
	}

	public void StartRed(int time)
	{
		Color oldColor = Color.white;
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren[i].materials.Length; i++)
		{
			oldColor = componentsInChildren[i].material.GetColor("_DiffuseColor");
			componentsInChildren[i].material.SetColor("_DiffuseColor", Color.red);
		}
		if ((float)time > 0f)
		{
			StartCoroutine(EndRed(time, oldColor));
		}
	}

	private IEnumerator EndRed(int time, Color oldColor)
	{
		yield return new WaitForSeconds(time);
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren[i].materials.Length; i++)
		{
			componentsInChildren[i].material.SetColor("_DiffuseColor", oldColor);
		}
	}

	public void StartUnvisible()
	{
		foreach (KeyValuePair<GameObject, Material[]> unvisibleMaterial in m_UnvisibleMaterials)
		{
			if (!(unvisibleMaterial.Key == null))
			{
				unvisibleMaterial.Key.GetComponent<Renderer>().materials = unvisibleMaterial.Value;
				for (int i = 0; i < unvisibleMaterial.Key.GetComponent<Renderer>().materials.Length; i++)
				{
					unvisibleMaterial.Key.GetComponent<Renderer>().materials[i].shader = ResourceManager.Instance.GetShader("Custom/UnVisible");
				}
			}
		}
		StartCoroutine(UnvisibleFadeGameObject(base.gameObject, 0.5f, up: false));
	}

	public void EndUnvisible(bool isNeedRemove)
	{
		StartCoroutine(UnvisibleFadeGameObject(base.gameObject, 0.5f, up: true));
	}

	private void StartOutlineRed()
	{
		foreach (KeyValuePair<GameObject, Material[]> outRedMaterial in m_OutRedMaterials)
		{
			if (!(outRedMaterial.Key == null))
			{
				Color white = Color.white;
				if (outRedMaterial.Key.GetComponent<Renderer>().materials[0].HasProperty("_DiffuseColor"))
				{
					outRedMaterial.Key.GetComponent<Renderer>().materials[0].GetColor("_DiffuseColor");
				}
				outRedMaterial.Key.GetComponent<Renderer>().materials = outRedMaterial.Value;
				for (int i = 0; i < outRedMaterial.Key.GetComponent<Renderer>().materials.Length; i++)
				{
					outRedMaterial.Key.GetComponent<Renderer>().materials[i].shader = ResourceManager.Instance.GetShader("Custom/Unlit/MyOutline");
					outRedMaterial.Key.GetComponent<Renderer>().materials[i].SetColor("_RimColor", new Color(1f, 0.85f, 0.85f, 1f));
					outRedMaterial.Key.GetComponent<Renderer>().materials[i].SetColor("_DiffuseColor", white);
					outRedMaterial.Key.GetComponent<Renderer>().materials[i].SetFloat("_RimFactor", 1f);
				}
			}
		}
	}

	private void StartDissolveFade()
	{
		foreach (KeyValuePair<GameObject, Material[]> dissolveMaterial in m_DissolveMaterials)
		{
			if (dissolveMaterial.Key == null)
			{
				continue;
			}
			dissolveMaterial.Key.GetComponent<Renderer>().materials = dissolveMaterial.Value;
			for (int i = 0; i < dissolveMaterial.Key.GetComponent<Renderer>().materials.Length; i++)
			{
				if (dissolveMaterial.Key.GetComponent<Renderer>().materials[i].shader.name.Contains("Dissolve"))
				{
					dissolveMaterial.Key.GetComponent<Renderer>().materials[i].SetFloat("_DissolveFactor", 1f);
				}
			}
		}
		m_bIsDissolve = true;
	}

	public void EndOutlineRed(bool isNeedRemove)
	{
		foreach (KeyValuePair<GameObject, Material[]> oldMaterial in m_OldMaterials)
		{
			if (!(oldMaterial.Key == null))
			{
				oldMaterial.Key.GetComponent<Renderer>().materials = oldMaterial.Value;
			}
		}
	}

	public void EndDissolveFade(bool isNeedRemove)
	{
		m_bIsDissolve = false;
		if (isNeedRemove)
		{
			UnitController component = GetComponent<UnitController>();
			if (component != null)
			{
				WorldManager.Instance.RemoveObject(component.m_Entity.guid);
			}
		}
	}

	public void StopAllCor()
	{
		if (theCoroutine != null)
		{
			StopCoroutine(theCoroutine);
		}
		if (theCoroutine2 != null)
		{
			StopCoroutine(theCoroutine2);
		}
		if (theCoroutine3 != null)
		{
			StopCoroutine(theCoroutine3);
		}
		theCoroutine = null;
		theCoroutine2 = null;
		theCoroutine3 = null;
	}

	public void DissolveFade(float time)
	{
		StopAllCor();
		EndOutlineRed(isNeedRemove: true);
		StartDissolveFade();
		theCoroutine2 = StartCoroutine(DissolveFadeGameObject(base.gameObject, time));
	}

	public void OutlineRed(float time)
	{
		if (!m_bIsDissolve)
		{
			StartOutlineRed();
			theCoroutine3 = StartCoroutine(OutlineRedGameObject(base.gameObject, time));
		}
	}

	private IEnumerator OutlineRedGameObject(GameObject gameobject, float time)
	{
		float timeall = time;
		Renderer[] renders = base.gameObject.GetComponentsInChildren<Renderer>();
		while (time > 0f)
		{
			_ = time / timeall * 2f;
			_ = 1f;
			for (int i = 0; i < renders.Length; i++)
			{
				if (!(renders[i] == null))
				{
					_ = renders[i].materials;
				}
			}
			time -= Time.deltaTime;
			yield return new WaitForSeconds(0f);
		}
		EndOutlineRed(isNeedRemove: true);
	}

	private IEnumerator DissolveFadeGameObject(GameObject gameobject, float time)
	{
		float timeall = time;
		Renderer[] renders = base.gameObject.GetComponentsInChildren<Renderer>();
		while (time > 0f)
		{
			for (int i = 0; i < renders.Length; i++)
			{
				if (!(renders[i] == null))
				{
					Material[] materials = renders[i].materials;
					for (int j = 0; j < materials.Length; j++)
					{
						materials[j].SetFloat("_DissolveFactor", time / timeall);
					}
				}
			}
			time -= Time.deltaTime;
			yield return new WaitForSeconds(0f);
		}
		EndDissolveFade(isNeedRemove: true);
	}

	public void SetRenderQueue(GameObject go, int addQueue)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] materials = componentsInChildren[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				if (materials[j].renderQueue < m_HeroRenderOder)
				{
					materials[j].renderQueue = m_HeroRenderOder + addQueue;
				}
			}
		}
	}

	private void StartAlphaFade()
	{
		Transform transform = Tools.FindChildRecursive(base.gameObject.transform, "Mesh");
		if (!(transform != null))
		{
			return;
		}
		Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] array = new Material[componentsInChildren[i].materials.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new Material(componentsInChildren[i].materials[j]);
				array[j].shader = ResourceManager.Instance.GetShader("Custom/Character/AlphaFade");
			}
			componentsInChildren[i].materials = array;
		}
	}

	private void AlphaEndFade()
	{
		foreach (KeyValuePair<GameObject, Material[]> oldMaterial in m_OldMaterials)
		{
			if (oldMaterial.Key != null && oldMaterial.Key.GetComponent<Renderer>() != null)
			{
				oldMaterial.Key.GetComponent<Renderer>().materials = oldMaterial.Value;
			}
		}
		UnitController component = GetComponent<UnitController>();
		if (component != null)
		{
			WorldManager.Instance.RemoveObject(component.m_Entity.guid);
		}
	}

	public void AlphaFade(float time)
	{
		StartAlphaFade();
		theCoroutine = StartCoroutine(AlphaFadeGameObject(base.gameObject, time));
	}

	private IEnumerator AlphaFadeGameObject(GameObject gameobject, float time)
	{
		float timeall = time;
		Transform transform = Tools.FindChildRecursive(base.gameObject.transform, "Mesh");
		Renderer[] renders = base.gameObject.GetComponentsInChildren<Renderer>();
		if (transform != null)
		{
			renders = transform.GetComponentsInChildren<Renderer>();
		}
		while (time > 0f)
		{
			for (int i = 0; i < renders.Length; i++)
			{
				if (renders[i] != null)
				{
					Material[] materials = renders[i].materials;
					for (int j = 0; j < materials.Length; j++)
					{
						materials[j].SetFloat("_Alpha", time / timeall);
					}
				}
			}
			yield return new WaitForSeconds(0f);
			time -= Time.deltaTime;
		}
		AlphaEndFade();
	}
}
