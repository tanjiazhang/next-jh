using UnityEngine;

namespace SweetPotato.JiGuan;

public class XueQiuComponent : MonoBehaviour
{
	public string pengzhuangEffectName;

	private Animator _animator;

	public GameObject pengzhuangEffect;

	public GameObject xueTrail;

	public Vector3 pengzhuangEffectPosOffset;

	public Vector3 xueTrailPosOffset;

	private float lastTime;

	private Vector3 lastPos;

	private GameObject createdObj;

	private GameObject createdTrailObj;

	private void Awake()
	{
		_animator = GetComponent<Animator>();
		createdTrailObj = Object.Instantiate(xueTrail);
	}

	private void OnDestroy()
	{
		if (createdObj != null)
		{
			Object.Destroy(createdObj);
		}
		if (createdTrailObj != null)
		{
			Object.Destroy(createdTrailObj);
		}
	}

	public void OnXueQiuPengZhuang()
	{
	}

	public void Update()
	{
		if (!(_animator != null))
		{
			return;
		}
		if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f < lastTime)
		{
			if (Tools.IsStrAvailable(pengzhuangEffectName))
			{
				Vector3 position = base.transform.position;
				EffectManager.Instance.PlayEffect(this, pengzhuangEffectName, null, follow: false, position, Quaternion.identity, Vector3.one);
			}
			if (createdObj != null)
			{
				Object.Destroy(createdObj);
			}
			if (createdTrailObj != null)
			{
				Object.Destroy(createdTrailObj, 2f);
				createdTrailObj = Object.Instantiate(xueTrail);
			}
			if (pengzhuangEffect != null)
			{
				createdObj = Object.Instantiate(pengzhuangEffect, lastPos + pengzhuangEffectPosOffset, pengzhuangEffect.transform.rotation);
			}
		}
		lastTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f;
		lastPos = base.transform.position;
		if (createdTrailObj != null)
		{
			createdTrailObj.transform.position = base.transform.position + xueTrailPosOffset;
		}
	}
}
