using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class AfterImageEffectsComponent : MonoBehaviour
{
	private bool m_isOpen;

	public Color _AfterImageColor = Color.black;

	public float _SurvivalTime = 0.5f;

	public float _IntervalTime = 0.05f;

	public float _CloseTime;

	public bool _NeedSetOriginMatTexture;

	public Gradient _ColorGradient;

	private float _Time;

	[Range(0.1f, 1f)]
	public float _InitialAlpha = 1f;

	private List<AfterImage> _AfterImageList;

	private List<SkinnedMeshRenderer> _SkinnedMeshRenderers;

	public Material _LoadMat;

	public Material _LoadMatNiuQu;

	private bool _CreatedCurrentFrame;

	private bool m_bEmptyList;

	private static int MAX_SIZE = 10;

	private Queue<Mesh> _MeshPoll;

	private Queue<Material> _LoadMatInstanceQueue;

	private Queue<Material> _LoadMatNiuQuInstanceQueue;

	private bool isInit;

	private string m_LoadMatPath = "Materials/MotionTrail/CanYing_Trail_new";

	public bool OpenAfterImage
	{
		get
		{
			return m_isOpen;
		}
		set
		{
			if (m_isOpen != value)
			{
				if (value)
				{
					Init();
				}
				m_isOpen = value;
			}
		}
	}

	private void Awake()
	{
	}

	private void Init()
	{
		if (!isInit)
		{
			isInit = true;
			_MeshPoll = new Queue<Mesh>();
			_LoadMatInstanceQueue = new Queue<Material>();
			_LoadMatNiuQuInstanceQueue = new Queue<Material>();
			_AfterImageList = new List<AfterImage>();
			_SkinnedMeshRenderers = new List<SkinnedMeshRenderer>();
			_LoadMat = Resources.Load<Material>(m_LoadMatPath);
			_LoadMatNiuQu = Resources.Load<Material>("Materials/MotionTrail/CanYing_Re_Trail");
			RefreshSkinnedMeshRenderers();
		}
	}

	public void SetNpcLoadMat(string path)
	{
		_LoadMat = Resources.Load<Material>(path);
	}

	public void ManagedUpdate()
	{
		if (_AfterImageList == null)
		{
			return;
		}
		m_bEmptyList = _AfterImageList.Count == 0;
		if (m_bEmptyList && !OpenAfterImage)
		{
			return;
		}
		if (_CloseTime != 0f && Time.time >= _CloseTime)
		{
			OpenAfterImage = false;
			_CloseTime = 0f;
		}
		_CreatedCurrentFrame = false;
		if (OpenAfterImage && _AfterImageList != null)
		{
			if (_SkinnedMeshRenderers == null || _SkinnedMeshRenderers.Count == 0)
			{
				OpenAfterImage = false;
				return;
			}
			_Time += Time.deltaTime;
			CreateAfterImage();
		}
		if (_AfterImageList.Count > 0)
		{
			UpdateAfterImage();
		}
	}

	public void RefreshSkinnedMeshRenderers()
	{
		if (_SkinnedMeshRenderers != null)
		{
			_SkinnedMeshRenderers.Clear();
			List<SkinnedMeshRenderer> collection = base.transform.FindAllComponentsInChildren<SkinnedMeshRenderer>();
			_SkinnedMeshRenderers.AddRange(collection);
		}
	}

	public void ReplaceCanYingMat(string matName = "")
	{
		if (matName.Equals(string.Empty))
		{
			m_LoadMatPath = "Materials/MotionTrail/CanYing_Trail_new";
		}
		else
		{
			m_LoadMatPath = "Materials/MotionTrail/" + matName;
		}
		_LoadMat = Resources.Load<Material>(m_LoadMatPath);
	}

	public void CreateAfterImage(bool force = false, float fadeStartTime = 0f)
	{
		if (_CreatedCurrentFrame || !(_Time >= _IntervalTime || force))
		{
			return;
		}
		_Time = 0f;
		_CreatedCurrentFrame = true;
		if (_SkinnedMeshRenderers.Count == 0 || _SkinnedMeshRenderers[0] == null)
		{
			RefreshSkinnedMeshRenderers();
		}
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in _SkinnedMeshRenderers)
		{
			if (skinnedMeshRenderer == null)
			{
				RefreshSkinnedMeshRenderers();
				break;
			}
		}
		foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in _SkinnedMeshRenderers)
		{
			if (_AfterImageList.Count > 60)
			{
				RemoveAfterImage(0);
			}
			Mesh result = null;
			if (!_MeshPoll.TryDequeue(out result))
			{
				result = new Mesh();
			}
			skinnedMeshRenderer2.BakeMesh(result, useScale: true);
			Material material = null;
			if (_LoadMatInstanceQueue.Count > 0 && _LoadMatInstanceQueue.Peek() != null)
			{
				material = _LoadMatInstanceQueue.Dequeue();
			}
			if (material == null)
			{
				material = new Material(_LoadMat);
			}
			if (_NeedSetOriginMatTexture)
			{
				Material material2 = skinnedMeshRenderer2.material;
				Texture texture = null;
				if (material2 != null)
				{
					if (material2.HasProperty("_MainTex"))
					{
						texture = material2.GetTexture("_MainTex");
					}
					else if (material2.HasProperty("_BaseTex"))
					{
						texture = material2.GetTexture("_BaseTex");
					}
				}
				if (texture != null)
				{
					if (material.HasProperty("_MainTex"))
					{
						material.SetTexture("_MainTex", texture);
					}
					else if (material.HasProperty("_Texture"))
					{
						material.SetTexture("_Texture", texture);
					}
					else if (material.HasProperty("_MainTexture"))
					{
						material.SetTexture("_MainTexture", texture);
					}
				}
			}
			float alpha = _InitialAlpha;
			if (_LoadMatNiuQu != null)
			{
				if (_LoadMatNiuQu.HasProperty("_Color"))
				{
					alpha = _LoadMatNiuQu.GetColor("_Color").a;
				}
				else if (_LoadMatNiuQu.HasProperty("_MainColor"))
				{
					alpha = _LoadMatNiuQu.GetColor("_MainColor").a;
				}
			}
			_AfterImageList.Add(new AfterImage(result, material, skinnedMeshRenderer2.transform.localToWorldMatrix, alpha, Time.time, _SurvivalTime, fadeStartTime, _ColorGradient));
			m_bEmptyList = false;
		}
		if (!(_LoadMatNiuQu != null))
		{
			return;
		}
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale *= 1.2f;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in _SkinnedMeshRenderers)
		{
			Mesh result2 = null;
			if (!_MeshPoll.TryDequeue(out result2))
			{
				result2 = new Mesh();
			}
			skinnedMeshRenderer3.BakeMesh(result2, useScale: true);
			Material material3 = null;
			if (_LoadMatNiuQuInstanceQueue.Count > 0 && _LoadMatNiuQuInstanceQueue.Peek() != null)
			{
				material3 = _LoadMatNiuQuInstanceQueue.Dequeue();
			}
			if (material3 == null)
			{
				material3 = new Material(_LoadMatNiuQu);
			}
			float alpha2 = _InitialAlpha;
			if (_LoadMatNiuQu.HasProperty("_Color"))
			{
				alpha2 = _LoadMatNiuQu.GetColor("_Color").a;
			}
			else if (_LoadMatNiuQu.HasProperty("_MainColor"))
			{
				alpha2 = _LoadMatNiuQu.GetColor("_MainColor").a;
			}
			_AfterImageList.Add(new AfterImage(result2, material3, skinnedMeshRenderer3.transform.localToWorldMatrix, alpha2, Time.time, _SurvivalTime, fadeStartTime, _ColorGradient));
			m_bEmptyList = false;
		}
		base.transform.localScale = localScale;
	}

	private void RemoveAfterImage(int index)
	{
		if (_MeshPoll.Count < MAX_SIZE)
		{
			_MeshPoll.Enqueue(_AfterImageList[index]._Mesh);
		}
		else
		{
			Object.Destroy(_AfterImageList[index]._Mesh);
			_AfterImageList[index]._Mesh = null;
		}
		Material material = _AfterImageList[index]._Material;
		if (material.shader == _LoadMat.shader)
		{
			if (_LoadMatInstanceQueue.Count < MAX_SIZE)
			{
				_LoadMatInstanceQueue.Enqueue(material);
			}
			else
			{
				Object.Destroy(material);
			}
		}
		else if (_LoadMatNiuQu != null && material.shader == _LoadMatNiuQu.shader)
		{
			if (_LoadMatNiuQuInstanceQueue.Count < MAX_SIZE)
			{
				_LoadMatNiuQuInstanceQueue.Enqueue(material);
			}
			else
			{
				Object.Destroy(material);
			}
		}
		Object.Destroy(_AfterImageList[index]);
		_AfterImageList.RemoveAt(index);
	}

	private void UpdateAfterImage()
	{
		for (int num = _AfterImageList.Count - 1; num >= 0; num--)
		{
			float num2 = Time.time - _AfterImageList[num]._StartTime;
			if (num2 > _AfterImageList[num]._Duration)
			{
				RemoveAfterImage(num);
			}
			else
			{
				if (num2 >= _AfterImageList[num]._FadeStartTime)
				{
					string text = "_Color";
					if (_AfterImageList[num]._Material.HasProperty("_Color"))
					{
						text = "_Color";
					}
					else if (_AfterImageList[num]._Material.HasProperty("_MainColor"))
					{
						text = "_MainColor";
					}
					float num3 = 1f - (num2 - _AfterImageList[num]._FadeStartTime) / _AfterImageList[num]._Duration;
					float alpha = _AfterImageList[num]._Alpha;
					alpha = ((_AfterImageList[num]._ColorGradient == null) ? (_AfterImageList[num]._Alpha * num3) : _AfterImageList[num]._ColorGradient.Evaluate(1f - num3).a);
					if (_AfterImageList[num]._Material.HasProperty(text))
					{
						Color color = _AfterImageList[num]._Material.GetColor(text);
						color.a = alpha;
						_AfterImageList[num]._Material.SetColor(text, color);
					}
				}
				Graphics.DrawMesh(_AfterImageList[num]._Mesh, _AfterImageList[num]._Matrix, _AfterImageList[num]._Material, base.gameObject.layer);
			}
		}
	}
}
