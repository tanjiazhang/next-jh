using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UITejiItem : MonoBehaviour
{
	public StuntPrototype stuntPrototype;

	public TeJiPartView teJiPartView;

	public Image jihuo;

	public Image xuanzhong;

	public Image icon;

	private Form mapTipView;

	private Sequence sequence;

	private void Awake()
	{
		jihuo = base.transform.Find("jihuo").GetComponent<Image>();
		xuanzhong = base.transform.Find("xuanzhong").GetComponent<Image>();
		icon = base.transform.Find("icon").GetComponent<Image>();
		xuanzhong.gameObject.SetActive(value: true);
		Color color = xuanzhong.color;
		color.a = 0f;
		xuanzhong.color = color;
		Button button = GetComponent<Button>();
		if (button == null)
		{
			button = base.gameObject.AddComponent<Button>();
		}
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(OnClick);
		PointerInOutClickComponnet pointerInOutClickComponnet = GetComponent<PointerInOutClickComponnet>();
		if (pointerInOutClickComponnet == null)
		{
			pointerInOutClickComponnet = base.gameObject.AddComponent<PointerInOutClickComponnet>();
		}
		pointerInOutClickComponnet.On_MouseIn = OnMouseIn;
		pointerInOutClickComponnet.On_MouseOut = OnMouseOut;
	}

	public void SetData(TeJiPartView teJiPartView, StuntPrototype stuntPrototype, NpcEntity npcEntity = null)
	{
		this.stuntPrototype = stuntPrototype;
		this.teJiPartView = teJiPartView;
		jihuo.gameObject.SetActive(value: false);
		icon.gameObject.SetActive(value: false);
		if (!string.IsNullOrEmpty(stuntPrototype.icon))
		{
			icon.gameObject.SetActive(value: true);
			if (PlayerController.Instance.m_Entity.m_StuntManager.HaveStunt(stuntPrototype.id))
			{
				icon.sprite = GetIcon(stuntPrototype.icon);
			}
			else
			{
				icon.sprite = GetIcon(stuntPrototype.inactiveIcon);
			}
		}
		if (npcEntity != null && npcEntity.m_StuntManager.HaveStunt(stuntPrototype.id))
		{
			jihuo.gameObject.SetActive(value: true);
		}
	}

	private Sprite GetIcon(string iconName)
	{
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_TEJI, iconName);
		if (iconSprite == null)
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_SPELL, iconName);
		}
		return iconSprite;
	}

	public void OnClick()
	{
		if (teJiPartView != null)
		{
			teJiPartView.OnTejiItemClick(this);
			DoSelectAnim(selected: true);
		}
	}

	public void OnUnClick()
	{
		DoSelectAnim(selected: false);
	}

	public void OnClose()
	{
		if (mapTipView != null)
		{
			mapTipView.SafeClose();
			mapTipView = null;
		}
	}

	private void OnMouseIn(PointerEventData pointerEventData)
	{
		if (mapTipView != null)
		{
			if (!mapTipView.SafeClose())
			{
				mapTipView.Close();
			}
			mapTipView = null;
		}
		if (sequence != null)
		{
			sequence.Kill();
			sequence = null;
		}
		if (stuntPrototype != null)
		{
			mapTipView = HintUILayer.Instance.PushForm("MapTipView");
			(mapTipView as MapTipView).Init(Stringlang.GetStr(stuntPrototype.name));
			DoSelectAnim(selected: true);
		}
	}

	private void OnMouseOut(PointerEventData pointerEventData)
	{
		if (mapTipView != null)
		{
			if (!mapTipView.SafeClose())
			{
				mapTipView.Close();
			}
			mapTipView = null;
		}
		if (teJiPartView != null && teJiPartView.m_SelectedUITeJiItem != this)
		{
			DoSelectAnim(selected: false);
		}
	}

	public void DoSelectAnim(bool selected)
	{
		if (sequence != null)
		{
			sequence.Kill();
			sequence = null;
		}
		Color color = xuanzhong.color;
		if (selected)
		{
			color.a = 1f;
		}
		else
		{
			color.a = 0f;
		}
		xuanzhong.gameObject.SetActive(value: true);
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Append(xuanzhong.DOColor(color, 0.25f));
	}
}
