using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class XBtn : MonoBehaviour
{
	public Button btn;

	public Image img;

	public Sprite[] sprites;

	public TextMeshProUGUI text;

	public List<TextMeshProUGUI> texts;

	public Color[] colors;

	public bool m_Move;

	public RectTransform root;

	public int m_MoveDistance = 100;

	public bool interactable = true;

	private void Awake()
	{
		if (btn == null)
		{
			btn = base.transform.GetComponent<Button>();
			img = btn.image;
		}
		if (text == null)
		{
			text = base.transform.GetComponentInChildren<TextMeshProUGUI>();
		}
		if (sprites.Length == 0)
		{
			sprites = new Sprite[2];
			sprites[0] = ResourceManager.Instance.GetSprite("Prefab/UISprite/UI_BtnSprite/blackbtn");
			sprites[1] = ResourceManager.Instance.GetSprite("Prefab/UISprite/UI_BtnSprite/whitebtn");
		}
		if (colors.Length < 2)
		{
			colors = new Color[2]
			{
				new Color(0.9411f, 0.9411f, 0.9411f),
				new Color(0.0784f, 0.0745f, 0.0745f)
			};
		}
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
	}

	public void SetButtonInteractable(bool isInteractable)
	{
		interactable = isInteractable;
		text.color = (isInteractable ? colors[0] : colors[(colors.Count() <= 2) ? 1 : 2]);
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (!interactable)
		{
			return;
		}
		if (text != null)
		{
			text.color = colors[0];
		}
		if (texts != null)
		{
			foreach (TextMeshProUGUI text in texts)
			{
				text.color = colors[0];
			}
		}
		img.sprite = sprites[0];
		if (m_Move)
		{
			root.DOLocalMoveX(0f, 0.2f);
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (!interactable)
		{
			return;
		}
		if (text != null)
		{
			text.color = colors[1];
		}
		if (texts != null)
		{
			foreach (TextMeshProUGUI text in texts)
			{
				text.color = colors[1];
			}
		}
		img.sprite = sprites[1];
		if (m_Move)
		{
			root.DOLocalMoveX(m_MoveDistance, 0.2f);
		}
	}
}
