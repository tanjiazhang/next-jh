using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class TutorialManager : MonoBehaviour
{
	private static TutorialManager m_Instance;

	private Dictionary<Button, bool> m_ButtonTmp = new Dictionary<Button, bool>();

	public GameObject tuto;

	public bool isinTuto;

	public static TutorialManager Instance => m_Instance;

	private TutorialManager()
	{
	}

	private void Awake()
	{
		m_Instance = this;
	}

	public bool ActiveTuto(string target, string tutopath)
	{
		string[] array = target.Split('&');
		GameObject gameObject = GameObject.Find(array[0]);
		if (gameObject != null)
		{
			int i;
			for (i = 1; i < array.Length; i++)
			{
				gameObject = Tools.GetGameobjectByName(gameObject.transform, array[i]);
			}
			if (i == array.Length && gameObject != null)
			{
				ActiveTutoOnTarget(gameObject, tutopath);
				return true;
			}
		}
		return false;
	}

	public void ActiveTutoOnTarget(GameObject target, string tutopath)
	{
		tuto = new GameObject("tuto");
		tuto.transform.parent = target.transform;
		Image image = tuto.AddComponent<Image>();
		Texture2D texture2D = Resources.Load("Texture/tutorial/" + tutopath) as Texture2D;
		image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
		tuto.transform.localPosition = Vector3.zero;
		tuto.transform.localScale = Vector3.one;
		m_ButtonTmp.Clear();
		Button[] array = Object.FindObjectsOfType<Button>();
		Button[] array2 = array;
		foreach (Button button in array2)
		{
			m_ButtonTmp.Add(button, button.enabled);
		}
		array2 = array;
		foreach (Button button2 in array2)
		{
			if (button2.gameObject != target)
			{
				button2.enabled = false;
			}
		}
		isinTuto = true;
		Button component = target.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(delegate
			{
				OnTutorialClick(target);
			});
		}
	}

	private void OnTutorialClick(GameObject btnObj)
	{
		if (btnObj != null)
		{
			Button component = btnObj.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.RemoveListener(delegate
				{
					OnTutorialClick(null);
				});
				foreach (KeyValuePair<Button, bool> item in m_ButtonTmp)
				{
					item.Key.enabled = item.Value;
				}
				Object.Destroy(tuto);
				tuto = null;
				m_ButtonTmp.Clear();
			}
		}
		isinTuto = false;
		if (Debuger.EnableLog)
		{
			Debuger.Log("0000");
		}
	}
}
