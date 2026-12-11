using System.Collections;
using SweetPotato;
using UnityEngine;

public class SnakeView : Form
{
	public static int timelimmit = 60;

	public GameObject snake;

	public int initfoodcount = 10;

	public int initdeadfoodcount = 5;

	public int initbadfood = 6;

	public int foodscore;

	public GameObject goodfood;

	public GameObject badfood;

	public GameObject deadfood;

	public void StartGame()
	{
		base.transform.Find("startbtn").gameObject.SetActive(value: false);
		StartCoroutine(CountTime());
		foodscore = 0;
		for (int i = 0; i < initfoodcount; i++)
		{
			int num = Random.Range(-900, 900);
			int num2 = Random.Range(-500, 500);
			GameObject obj = Object.Instantiate(goodfood, base.transform);
			obj.SetActive(value: true);
			obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(num, num2);
		}
		for (int j = 0; j < initbadfood; j++)
		{
			int num3 = Random.Range(-900, 900);
			int num4 = Random.Range(-500, 500);
			GameObject obj2 = Object.Instantiate(badfood, base.transform);
			obj2.SetActive(value: true);
			obj2.GetComponent<RectTransform>().anchoredPosition = new Vector2(num3, num4);
		}
		for (int k = 0; k < initdeadfoodcount; k++)
		{
			int num5 = Random.Range(-900, 900);
			int num6 = Random.Range(-500, 500);
			GameObject obj3 = Object.Instantiate(deadfood, base.transform);
			obj3.SetActive(value: true);
			obj3.GetComponent<RectTransform>().anchoredPosition = new Vector2(num5, num6);
		}
		snake.GetComponent<Snake>().StartGame();
	}

	protected override void Update()
	{
		base.Update();
	}

	private IEnumerator CountTime()
	{
		for (int i = 1000; i > 0; i--)
		{
			timelimmit--;
			yield return new WaitForSeconds(1f);
			if (timelimmit < 0)
			{
				EndGame();
				break;
			}
		}
	}

	private void EndGame()
	{
		snake.GetComponent<Snake>().EndGame();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SNAKEVIEW;
	}
}
