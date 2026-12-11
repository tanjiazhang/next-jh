using System.Collections.Generic;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Mechanisms/Launcher")]
[HelpURL("https://traps.runemarkstudio.com/traps/trap-mechanism/trap-launcher")]
public class TrapLauncher : TrapMechanism
{
	[Min(0f)]
	public float force = 5f;

	[Min(0f)]
	public float maxDistance = 20f;

	[Min(0)]
	public int ammunition;

	public bool randomProjectile;

	public bool projectileStickOnCollision;

	public List<GameObject> projectilePrefabs;

	[Min(0)]
	public int projectilePoolSize = 10;

	private Dictionary<string, Queue<GameObject>> projectilePool = new Dictionary<string, Queue<GameObject>>();

	private int nextProjectile;

	private bool useAmmo;

	private int currAmmo;

	private void OnEnable()
	{
		currAmmo = ammunition;
		useAmmo = currAmmo > 0;
	}

	protected override bool Process()
	{
		GameObject gameObject = projectilePrefabs[nextProjectile];
		SelectNextPrefab();
		TrapProjectile component = CreateProjectile(gameObject, base.transform.position, base.transform.rotation).GetComponent<TrapProjectile>();
		component.enabled = true;
		component.force = force;
		component.distanceLeft = ((maxDistance <= 0f) ? 1000f : maxDistance);
		component.sticky = projectileStickOnCollision;
		if (useAmmo)
		{
			currAmmo--;
			if (currAmmo <= 0)
			{
				projectilePrefabs.Remove(gameObject);
				isActive = false;
				return true;
			}
		}
		return true;
	}

	protected override void ResetMechanism()
	{
		currAmmo = ammunition;
		nextProjectile = 0;
	}

	private void SelectNextPrefab()
	{
		if (randomProjectile)
		{
			nextProjectile = Random.Range(0, projectilePrefabs.Count);
			return;
		}
		nextProjectile++;
		if (nextProjectile >= projectilePrefabs.Count)
		{
			nextProjectile = 0;
		}
	}

	private GameObject CreateProjectile(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		GameObject gameObject = null;
		if (!projectilePool.ContainsKey(prefab.name))
		{
			projectilePool.Add(prefab.name, new Queue<GameObject>());
		}
		if (projectilePool[prefab.name].Count < projectilePoolSize)
		{
			gameObject = Object.Instantiate(prefab, position, rotation);
		}
		else
		{
			gameObject = projectilePool[prefab.name].Dequeue();
			gameObject.SetActive(value: false);
			gameObject.SetActive(value: true);
			gameObject.transform.position = position;
			gameObject.transform.rotation = rotation;
		}
		projectilePool[prefab.name].Enqueue(gameObject);
		return gameObject;
	}
}
