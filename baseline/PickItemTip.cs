using SweetPotato;
using UnityEngine;

public class PickItemTip : Form
{
	public TextMesh m_TextMesh;

	public Color m_color;

	private float _lastTime;

	private float _posTime;

	private float _alphaTime;

	protected override void Update()
	{
		base.Update();
		if (RealTime.time - _lastTime + 1f > _posTime)
		{
			float num = 1f - (RealTime.time - _lastTime + 1f - _posTime) / (_alphaTime + 1f);
			MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material.SetFloat("_Alpha", num);
			}
			if (num < 0.01f)
			{
				HintUILayer.Instance._ObjectPickItemTip.FreeObj(this);
			}
		}
		Vector3 forward = Camera.main.transform.forward;
		base.transform.rotation = Quaternion.LookRotation(forward);
	}

	public void Begin(Vector3 to, float alphaTime, float posTime)
	{
		_lastTime = RealTime.time;
		_alphaTime = alphaTime;
		_posTime = posTime;
	}
}
