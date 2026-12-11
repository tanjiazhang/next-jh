using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardItem : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	public Image image;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI ratioText;

	public Image _;

	private Texture2D _maskTexture;

	private int _pixelsCleared;

	public int type;

	public int color;

	public int ratio;

	public int brushSize = 30;

	[Range(0f, 1f)]
	public float revealThreshold = 0.6f;

	public bool hasScratched;

	private Sprite Sprite;

	private ScratchCardView view;

	private Sprite orginSprite;

	private PointerInOutClickComponnet pointer;

	private List<Color> colors = new List<Color>
	{
		new Color(1f, 0.25f, 0.2f, 1f),
		new Color(0.8f, 0.8f, 0f, 1f),
		new Color(0f, 0.5f, 1f, 1f)
	};

	public bool HasScratched
	{
		get
		{
			return hasScratched;
		}
		set
		{
			hasScratched = true;
			if (hasScratched)
			{
				view.Check();
			}
		}
	}

	private void Awake()
	{
		if (image != null)
		{
			orginSprite = image.sprite;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void Init(int type, int color, Sprite sprite, ScratchCardView view, bool isShow = true)
	{
		this.view = view;
		hasScratched = false;
		this.type = type;
		this.color = color;
		Sprite = sprite;
		if (image != null)
		{
			image.sprite = sprite;
			image.color = colors[color];
		}
		if (isShow)
		{
			ShowImage(isShow: false);
			ShowName(isShow: false);
			ShowRatio(isShow: false);
			if (image != null)
			{
				pointer = this.GetOrAddComponent<PointerInOutClickComponnet>();
				pointer.enabled = true;
				pointer.On_MouseClick = delegate
				{
					if (!hasScratched)
					{
						view.Show(this);
						pointer.enabled = false;
					}
				};
			}
		}
		if (nameText != null)
		{
			nameText.SetLocalText(LocalStringArray.cardnames[type]);
		}
		Show(isShow);
	}

	public void InitRatio(int ratio)
	{
		this.ratio = ratio;
		ratioText.SetLocalText($"X{ratio}");
	}

	private void Show(bool isShow)
	{
	}

	public void Skip()
	{
		Show(isShow: false);
		ShowName(isShow: true);
		ShowRatio(isShow: true);
		ShowImage(isShow: true);
		pointer.enabled = false;
	}

	public void ShowRatio(bool isShow)
	{
		ratioText.SetActivate(isShow);
	}

	public void ShowName(bool isShow)
	{
		nameText.SetActivate(isShow);
	}

	public void ShowImage(bool isShow)
	{
		image.transform.parent.SetActivate(isShow);
		_.SetActivate(!isShow);
	}
}
