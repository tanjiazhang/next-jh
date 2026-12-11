using SweetPotato.MiniGames.GeZi1;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GeZiViewItem : MonoBehaviour
{
	public GeZiCell m_GeZiCell;

	public Image m_Image;

	public int x;

	public int y;

	public bool isPlayer;

	public bool isMoveing;

	public bool isXiaochu;

	public float speed = 1f;

	public float amplitude = 0.1f;

	private float time;

	private Image guang;

	private void Awake()
	{
		m_Image = GetComponent<Image>();
		speed = 3f;
	}

	public void InitGuang(Sprite sprite)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (guang == null)
			{
				GameObject gameObject = new GameObject();
				gameObject.transform.SetParent(base.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				guang = gameObject.GetOrAddComponent<Image>();
				guang.sprite = sprite;
				guang.SetNativeSize();
			}
			guang.SetActivate(active: false);
		}
	}

	public void ShowPlayerGuuang(bool isShow)
	{
		guang.SetActivate(isShow);
	}

	public void InitView()
	{
		m_Image.sprite = m_GeZiCell.sprite;
		x = m_GeZiCell.x;
		y = m_GeZiCell.y;
		isPlayer = m_GeZiCell.isPlayer;
		if (m_Image.sprite == null)
		{
			m_Image.color = new Color(1f, 1f, 1f, 0f);
		}
		isXiaochu = false;
	}

	public void SetXiaochu(bool xiaochu)
	{
		isXiaochu = xiaochu;
		if (isXiaochu)
		{
			m_Image.color = new Color(1f, 1f, 1f, 0f);
		}
		else
		{
			m_Image.color = new Color(1f, 1f, 1f, 1f);
		}
	}

	private void Update()
	{
		if (m_GeZiCell != null && m_GeZiCell.isPlayer)
		{
			time += Time.deltaTime * speed;
			float num = 0.9f + amplitude * Mathf.Sin(time);
			base.transform.localScale = new Vector3(num, num, 1f);
		}
	}
}
