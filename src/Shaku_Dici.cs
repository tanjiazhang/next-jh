using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;

public class Shaku_Dici : MonoBehaviour
{
	public Animator animator;

	public bool attacking;

	public float attackingInterval = 2f;

	public float lastAttackTime;

	public List<UnitController> m_UnitInRect = new List<UnitController>();

	private List<UnitController> m_LastAttackUnit = new List<UnitController>();

	public UnitController attacker;

	public int damage;

	public Vector3 originPos;

	private float uptime = 0.25f;

	private float downtime = 0.5f;

	private float delay;

	private float updistance = 1.2f;

	private void Awake()
	{
		animator = base.gameObject.AddComponent<Animator>();
		originPos = base.transform.position;
	}

	private void Update()
	{
		if (PlayerController.Instance == null)
		{
			return;
		}
		if (Time.time - lastAttackTime >= attackingInterval)
		{
			attacking = false;
		}
		if (attacking)
		{
			return;
		}
		m_UnitInRect.Clear();
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController = item.Value as UnitController;
			if (!(unitController == null))
			{
				Vector3 vector = base.transform.InverseTransformPoint(unitController.Position);
				if (Mathf.Abs(vector.x) <= 0.6f && Mathf.Abs(vector.z) <= 0.6f && unitController.Position.y < base.transform.position.y + 0.5f + updistance)
				{
					m_UnitInRect.Add(unitController);
				}
			}
		}
		if (m_UnitInRect.Count > 0 && m_LastAttackUnit.Count == 0)
		{
			Vector3 localPosition = base.transform.localPosition;
			Vector3 endValue = base.transform.localPosition + Vector3.up * updistance;
			lastAttackTime = Time.time;
			attacking = true;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(delay)
				.Append(base.transform.DOLocalMove(endValue, uptime))
				.AppendCallback(delegate
				{
					DoUnitDamage();
				})
				.AppendInterval(uptime)
				.Append(base.transform.DOLocalMove(localPosition, downtime));
		}
		m_LastAttackUnit.Clear();
		m_LastAttackUnit.AddRange(m_UnitInRect);
	}

	public void Init(string animController, int attackerUnitId, int damage = 100, float uptime = 0.25f, float downtime = 0.5f, float delay = 0f, float updistance = 1.2f)
	{
		animator.runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load(string.IsNullOrEmpty(animController) ? "Anim/SceneAction/mobeishaku/DiciAnimatorController" : animController);
		animator.Play("close", 0, 1f);
		attacker = WorldManager.Instance.GetUnit(attackerUnitId);
		this.damage = damage;
		this.uptime = uptime;
		this.downtime = downtime;
		this.delay = delay;
		this.updistance = updistance;
	}

	public void DoUnitDamage()
	{
		foreach (UnitController item in m_UnitInRect)
		{
			item.OnHPChanged(-damage, attacker);
		}
	}
}
