using UnityEngine;

namespace ZenFulcrum.EmbeddedBrowser;

[RequireComponent(typeof(Browser))]
public class BallBrowserSpawner : MonoBehaviour, INewWindowHandler
{
	public Transform spawnPosition;

	public float size;

	public void Start()
	{
		GetComponent<Browser>().NewWindowHandler = this;
	}

	public Browser CreateBrowser(Browser parent)
	{
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		obj.AddComponent<Rigidbody>();
		obj.transform.localScale = new Vector3(size, size, size);
		obj.transform.position = spawnPosition.position + Vector3.one * Random.value * 0.01f;
		Browser browser = obj.AddComponent<Browser>();
		browser.UIHandler = null;
		browser.Resize(110, 110);
		return browser;
	}
}
