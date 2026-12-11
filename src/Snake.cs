using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Snake : Image
{
	public RectTransform head;

	public int length;

	public Vector2 direction;

	private int speed = 5;

	private int height = 20;

	private List<Vector2> poss = new List<Vector2>();

	private bool isgamestart;

	protected override void Awake()
	{
	}

	public void StartGame()
	{
		isgamestart = true;
		head = base.transform.parent.Find("head") as RectTransform;
		head.anchoredPosition = Vector2.zero;
		length = 1;
		poss.Clear();
		direction = Vector2.right;
		poss.Add(head.anchoredPosition + Vector2.up * height);
		poss.Add(head.anchoredPosition - Vector2.up * height);
		poss.Add(poss[0] - direction.normalized * speed);
		poss.Add(poss[1] - direction.normalized * speed);
		poss.Add(poss[2] - direction.normalized * speed);
		poss.Add(poss[3] - direction.normalized * speed);
		poss.Add(poss[4] - direction.normalized * speed);
		poss.Add(poss[5] - direction.normalized * speed);
		poss.Add(poss[6] - direction.normalized * speed);
		poss.Add(poss[7] - direction.normalized * speed);
		poss.Add(poss[8] - direction.normalized * speed);
		poss.Add(poss[9] - direction.normalized * speed);
	}

	public void Eat()
	{
		for (int i = 0; i < 10; i++)
		{
			poss.Add(poss[poss.Count - 2] - direction * speed);
		}
		length++;
		height++;
		head.localScale = new Vector3(1f + (float)length * 0.1f, 1f + (float)length * 0.1f, 1f + (float)length * 0.1f);
	}

	public void EatBadFood()
	{
		if (length > 2)
		{
			poss.RemoveRange(poss.Count - 11, 10);
		}
		length--;
		height--;
		head.localScale = new Vector3(1f + (float)length * 0.1f, 1f + (float)length * 0.1f, 1f + (float)length * 0.1f);
	}

	public void Dead()
	{
		EndGame();
	}

	public void EndGame()
	{
		isgamestart = false;
	}

	public void ChangeDir()
	{
		float num = (Input.GetKeyDown(KeyCode.W) ? 1 : 0);
		float num2 = (Input.GetKeyDown(KeyCode.S) ? 1 : 0);
		float num3 = (Input.GetKeyDown(KeyCode.A) ? 1 : 0);
		float num4 = (Input.GetKeyDown(KeyCode.D) ? 1 : 0);
		if (num == 0f && num2 == 0f && num3 == 0f && num4 == 0f)
		{
			return;
		}
		Vector2 vector = new Vector2(num4 - num3, num2 - num);
		if (vector != Vector2.zero)
		{
			if (direction.x * vector.y + direction.y * vector.x > 0.01f)
			{
				head.Rotate(0f, 0f, -10f);
			}
			else
			{
				head.Rotate(0f, 0f, 10f);
			}
			direction = head.right;
		}
	}

	public void Move()
	{
		head.anchoredPosition += (Vector2)head.right * (float)speed;
		poss.RemoveAt(poss.Count - 1);
		poss.RemoveAt(poss.Count - 1);
		List<Vector2> list = new List<Vector2>();
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (Debuger.EnableLog)
		{
			Vector2 vector = direction;
			Debuger.Log("dir:" + vector.ToString());
		}
		num = 0f - direction.y;
		num3 = direction.x;
		num2 = direction.y;
		num4 = 0f - direction.x;
		list.Add(head.anchoredPosition + new Vector2(num, num3) * height);
		list.Add(head.anchoredPosition + new Vector2(num2, num4).normalized * height);
		if (Debuger.EnableLog)
		{
			Debuger.Log("newposs0:" + list[0].ToString() + "newposs1:" + list[1].ToString());
		}
		list.AddRange(poss);
		poss = list;
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		for (int i = 0; i < poss.Count; i++)
		{
			float x = 1f - (float)(i - i % 2) / (float)(poss.Count - 2);
			float y = i % 2;
			vh.AddVert(poss[i], Color.white, new Vector2(x, y));
		}
		for (int j = 0; j < poss.Count - 2; j += 2)
		{
			if (poss[j + 1].x * poss[j + 3].y - poss[j + 1].y * poss[j + 3].x > 0f)
			{
				vh.AddTriangle(j, j + 1, j + 3);
				vh.AddTriangle(j, j + 3, j + 2);
			}
			else
			{
				vh.AddTriangle(j + 3, j + 1, j);
				vh.AddTriangle(j + 2, j + 3, j);
			}
		}
	}

	private void Update()
	{
		if (isgamestart)
		{
			ChangeDir();
			Move();
			SetVerticesDirty();
		}
	}
}
