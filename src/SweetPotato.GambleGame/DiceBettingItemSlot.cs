using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SweetPotato.GambleGame;

public class DiceBettingItemSlot : UIItemSlot
{
	[Header("Attr")]
	public DiceBettingType bettingType;

	public int totalPoint;

	public int[] pointArr;

	public int winRate = 1;

	public GameObject go_Amount;

	public TextMeshProUGUI txt_Amount;

	private bool m_IsBet;

	protected override void Awake()
	{
		base.Awake();
		mSelectSprite.SetActivate(active: false);
		go_Amount.SetActivate(active: false);
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
		orAddComponent.On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	public void ClearItem()
	{
		mSelectSprite.SetActivate(active: false);
		go_Amount.SetActivate(active: false);
		m_IsBet = false;
	}

	public void Betting(int amount)
	{
		go_Amount.SetActivate(active: true);
		float num = amount;
		int num2 = 0;
		string text = num2 switch
		{
			1 => LocalString.wan, 
			0 => "", 
			_ => LocalString.yi, 
		};
		if (num2 == 0)
		{
			txt_Amount.SetLocalText(num.ToString());
		}
		else
		{
			txt_Amount.SetLocalText(num.ToString("0.0") + text);
		}
		m_IsBet = true;
	}

	private void OnPointerEnter(PointerEventData eventData)
	{
		if (!m_IsBet)
		{
			mSelectSprite.SetActivate(active: true);
		}
	}

	private void OnPointerExit(PointerEventData eventData)
	{
		if (!m_IsBet && !(DiceGameView.Instance.CurItemSlot == this))
		{
			mSelectSprite.SetActivate(active: false);
		}
	}

	public override void OnClickItem()
	{
		if (!m_IsBet)
		{
			base.OnClickItem();
			DiceGameView.Instance.OnDiceBettingItemClick(this);
		}
	}
}
