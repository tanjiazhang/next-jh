using System.Collections.Generic;
using UnityEngine;

public class STMEventInterpreter : MonoBehaviour
{
	public GameObject confetti;

	public AudioSource au;

	public AudioClip myClip;

	public STMSampleLink link;

	private List<STMSampleLink> allLinks = new List<STMSampleLink>();

	private List<SpriteRenderer> allBGs = new List<SpriteRenderer>();

	public SpriteRenderer bgPrefab;

	public void DoEvent(string s, STMTextInfo info)
	{
		Vector3 vector = info.Middle + base.transform.position;
		if (s == "printpos")
		{
			Debug.Log(vector);
			Debug.DrawLine(vector, vector + Vector3.down, Color.red, 5f, depthTest: false);
		}
		else if (s == "link")
		{
			Vector3 position = info.pos + base.transform.position + new Vector3((info.TopRightVert.x - info.pos.x) / 2f, info.size / 2f, 0f);
			STMSampleLink sTMSampleLink = Object.Instantiate(link, position, link.transform.rotation);
			sTMSampleLink.linkName = "Custom Link Address!";
			sTMSampleLink.transform.localScale = new Vector3(info.size, info.size, 0.5f);
			allLinks.Add(sTMSampleLink);
		}
		else if (s.Length >= 2 && s.Substring(0, 2) == "bg")
		{
			Vector3 position2 = info.pos + base.transform.position + new Vector3((info.TopRightVert.x - info.pos.x) / 2f, info.size / 2f, 0.2f);
			SpriteRenderer spriteRenderer = Object.Instantiate(bgPrefab, position2, bgPrefab.transform.rotation);
			spriteRenderer.color = Color.red;
			spriteRenderer.transform.localScale = new Vector3(info.size, info.size, 0.5f);
			allBGs.Add(spriteRenderer);
		}
		else if (s == "confetti")
		{
			Object.Instantiate(confetti, vector, confetti.transform.rotation);
		}
		else if (s == "playSound")
		{
			Debug.Log("Playing sound!");
			au.PlayOneShot(myClip, 1f);
		}
		else
		{
			Debug.Log("Unknown event: '" + s + "'");
		}
	}

	public void ClearLinks()
	{
		for (int i = 0; i < allLinks.Count; i++)
		{
			Object.Destroy(allLinks[i].gameObject);
		}
		allLinks.Clear();
	}

	public void ClearBGs()
	{
		for (int i = 0; i < allBGs.Count; i++)
		{
			Object.Destroy(allBGs[i].gameObject);
		}
		allBGs.Clear();
	}
}
