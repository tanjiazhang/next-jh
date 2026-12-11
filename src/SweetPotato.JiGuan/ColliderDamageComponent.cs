using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato.JiGuan;

public class ColliderDamageComponent : MonoBehaviour
{
	private float m_DamageIntervel = 1f;

	private float m_LastCheckDamageTime;

	private Collider _collider;

	private Rigidbody _rigidbody;

	private List<GameObject> collisionObjs = new List<GameObject>();

	private Dictionary<GameObject, float> damageTimeDic = new Dictionary<GameObject, float>();

	private int _Damage = 100;

	private GameObjectDamagePrototype _damagePrototype;

	private XueQiuComponent _XueQiuComponent;

	private Dictionary<GameObject, float> tempDic = new Dictionary<GameObject, float>();

	private void Awake()
	{
		_collider = GetComponent<Collider>();
		_rigidbody = GetComponent<Rigidbody>();
		if (_rigidbody == null && _collider != null && !_collider.isTrigger)
		{
			_rigidbody = base.transform.GetOrAddComponent<Rigidbody>();
			_rigidbody.useGravity = false;
			_rigidbody.constraints |= RigidbodyConstraints.FreezeAll;
		}
		base.gameObject.layer = LayerManager.layerWall;
		_XueQiuComponent = GetComponent<XueQiuComponent>();
	}

	private void Start()
	{
		if (_damagePrototype != null)
		{
			return;
		}
		List<string> list = new List<string>();
		GameObject gameObject = base.gameObject;
		while (gameObject != null)
		{
			list.Add(gameObject.name);
			gameObject = ((!(gameObject.transform.parent != null)) ? null : gameObject.transform.parent.gameObject);
		}
		foreach (KeyValuePair<int, GameObjectDamagePrototype> mTemplate in GameObjectDamagePrototype.mTemplateList)
		{
			if (list.Contains(mTemplate.Value.objname))
			{
				_damagePrototype = mTemplate.Value;
				break;
			}
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<GameObject, float> item in damageTimeDic)
		{
			if (item.Key != null)
			{
				DoDamage(item.Key.transform);
			}
		}
		foreach (KeyValuePair<GameObject, float> item2 in tempDic)
		{
			if (damageTimeDic.ContainsKey(item2.Key))
			{
				damageTimeDic[item2.Key] = item2.Value;
			}
		}
		tempDic.Clear();
	}

	private void OnCollisionEnter(Collision collision)
	{
		collisionObjs.Add(collision.transform.gameObject);
		DoDamage(collision.transform);
	}

	private void OnCollisionExit(Collision collision)
	{
		collisionObjs.Remove(collision.transform.gameObject);
		damageTimeDic.Remove(collision.transform.gameObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		collisionObjs.Add(other.transform.gameObject);
		DoDamage(other.transform);
	}

	private void OnTriggerExit(Collider other)
	{
		collisionObjs.Remove(other.transform.gameObject);
		damageTimeDic.Remove(other.transform.gameObject);
	}

	private void DoDamage(Transform target)
	{
		UnitController component = target.GetComponent<UnitController>();
		if (component == null || component != PlayerController.Instance)
		{
			return;
		}
		if (damageTimeDic.ContainsKey(target.gameObject))
		{
			if (Time.time - damageTimeDic[target.gameObject] < m_DamageIntervel)
			{
				return;
			}
		}
		else
		{
			damageTimeDic[target.gameObject] = Time.time;
		}
		tempDic[target.gameObject] = Time.time;
		float num = -_Damage;
		if (_damagePrototype != null)
		{
			if (_damagePrototype.damagetype == 0)
			{
				num = -_damagePrototype.damage;
			}
			else if (component.m_Entity.m_AttriManager != null)
			{
				num = (float)(-component.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax) * _damagePrototype.damage) / 100f;
			}
		}
		component.OnHPChanged((int)num, null);
		if (_XueQiuComponent != null)
		{
			_XueQiuComponent.OnXueQiuPengZhuang();
		}
	}

	private void SetDamage(int damage)
	{
		_Damage = damage;
	}
}
