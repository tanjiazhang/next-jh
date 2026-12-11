using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Effect Handlers/Ray", 1)]
[HelpURL("https://traps.runemarkstudio.com/traps/effect-handlers/ray-handler")]
public class RayHandler : EffectHandler
{
	[SerializeField]
	private bool playOnAwake;

	[Space]
	[SerializeField]
	private LineRenderer lineRenderer;

	[SerializeField]
	private Transform sparkParticle;

	[Space]
	[SerializeField]
	private float maxDistance = 10f;

	[SerializeField]
	private LayerMask obstacleLayerMask;

	private bool isActive
	{
		get
		{
			return sparkParticle.gameObject.activeSelf;
		}
		set
		{
			sparkParticle.gameObject.SetActive(value);
			lineRenderer.gameObject.SetActive(value);
		}
	}

	private void Awake()
	{
		lineRenderer = GetComponentInChildren<LineRenderer>();
		lineRenderer.SetPositions(new Vector3[2]);
		lineRenderer.SetPosition(0, Vector3.zero);
		SetEndPoint(maxDistance);
		if (playOnAwake)
		{
			Play();
		}
	}

	private void Update()
	{
		if (isActive)
		{
			if (Physics.Raycast(new Ray(base.transform.position, base.transform.forward), out var hitInfo, maxDistance, obstacleLayerMask, QueryTriggerInteraction.Ignore))
			{
				float magnitude = (hitInfo.point - base.transform.position).magnitude;
				SetEndPoint(magnitude);
			}
			else
			{
				SetEndPoint(maxDistance);
			}
		}
	}

	private void SetEndPoint(float distance)
	{
		Vector3 vector = new Vector3(0f, 0f, distance);
		lineRenderer.SetPosition(1, vector);
		sparkParticle.position = base.transform.position + base.transform.TransformDirection(vector);
	}

	public override bool IsCommandValid(EffectHandlerCommand command, out string error)
	{
		if (command == EffectHandlerCommand.PlayOnce)
		{
			error = "Play Once is not valid for Ray Handler";
			return false;
		}
		return base.IsCommandValid(command, out error);
	}

	public override void PlayOnce()
	{
	}

	public override void Play()
	{
		isActive = true;
	}

	public override void Pause()
	{
		isActive = false;
	}

	public override void Stop()
	{
		isActive = false;
	}
}
