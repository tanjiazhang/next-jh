using UnityEngine;

public class LotusStepEffectTrigger : MonoBehaviour
{
	public ParticleSystem lotusParticleSystem;

	public Vector3 spawnOffset = new Vector3(0f, 0f, 0f);

	public Transform leftSetp;

	public Transform rightSetp;

	public float cooldownTime = 0.5f;

	private Vector3 lastPosition;

	private bool isleft;

	private float currentCooldown;

	protected virtual void Start()
	{
		if (lotusParticleSystem == null)
		{
			Debug.LogError("Lotus Particle System is not assigned to " + base.gameObject.name + ".");
			base.enabled = false;
		}
		else
		{
			isleft = false;
			lastPosition = base.transform.position;
			currentCooldown = 0f;
		}
	}

	public void TriggerLotusStep()
	{
		if (isleft)
		{
			lotusParticleSystem.transform.position = leftSetp.position;
			isleft = false;
		}
		else
		{
			lotusParticleSystem.transform.position = rightSetp.position;
			isleft = true;
		}
		lotusParticleSystem.Emit(1);
		currentCooldown = cooldownTime;
	}

	protected virtual void Update()
	{
		if (currentCooldown > 0f)
		{
			currentCooldown -= Time.deltaTime;
		}
		if (currentCooldown <= 0f && lastPosition != base.transform.position)
		{
			TriggerLotusStep();
			lastPosition = base.transform.position;
		}
	}
}
