using SweetPotato;
using UnityEngine;

public class ChoosedRingSFX : MonoBehaviour
{
	public GameObject _goRing;

	private Texture _texture;

	private Texture _texture1;

	private Texture _texture2;

	private MeshRenderer _meshRenderer;

	private int _type = -1;

	private void Start()
	{
		_texture = ResourceManager.Instance.GetTexture("Texture/quan/quan0");
		_texture1 = ResourceManager.Instance.GetTexture("Texture/quan/quan1");
		_texture2 = ResourceManager.Instance.GetTexture("Texture/quan/quan2");
	}

	public void Resize()
	{
		if (base.transform.parent != null)
		{
			base.transform.localPosition = new Vector3(0f, 0.15f, 0f);
			base.transform.localRotation = Quaternion.identity;
			CapsuleCollider componentInChildren = base.transform.parent.GetComponentInChildren<CapsuleCollider>();
			if (componentInChildren != null)
			{
				base.transform.localScale = Vector3.one * (componentInChildren.radius + 0.3f) * 2f;
			}
		}
	}

	public void SetRingMaterial(int type)
	{
		if (_type == type)
		{
			return;
		}
		_type = type;
		if (_meshRenderer == null)
		{
			_meshRenderer = _goRing.GetComponent<MeshRenderer>();
		}
		if (!(_meshRenderer != null))
		{
			return;
		}
		switch (type)
		{
		case 1:
			if (_texture1 == null)
			{
				_texture1 = ResourceManager.Instance.GetTexture("Texture/quan/quan1");
			}
			_meshRenderer.material.mainTexture = _texture1;
			break;
		case 2:
			if (_texture2 == null)
			{
				_texture2 = ResourceManager.Instance.GetTexture("Texture/quan/quan2");
			}
			_meshRenderer.material.mainTexture = _texture2;
			break;
		default:
			if (_texture == null)
			{
				_texture = ResourceManager.Instance.GetTexture("Texture/quan/quan0");
			}
			_meshRenderer.material.mainTexture = _texture;
			break;
		}
	}
}
