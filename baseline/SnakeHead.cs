using UnityEngine;

public class SnakeHead : MonoBehaviour
{
	public Snake body;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		switch (collision.gameObject.GetComponent<snakefood>().type)
		{
		case snakefoodtype.food:
			body.Eat();
			Object.Destroy(collision.gameObject);
			break;
		case snakefoodtype.death:
			body.Dead();
			Object.Destroy(collision.gameObject);
			break;
		case snakefoodtype.badfood:
			body.EatBadFood();
			Object.Destroy(collision.gameObject);
			break;
		}
	}
}
