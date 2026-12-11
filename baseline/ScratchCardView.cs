using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScratchCardView : Form
{
	public TextMeshProUGUI moneyText;

	public TextMeshProUGUI tip;

	public List<Sprite> sprites;

	public List<CardItem> showItems;

	public Image image;

	public RectTransform box;

	public Button btnOk;

	public TMP_InputField inputField;

	public RectTransform cardParent;

	public List<CardItem> cards;

	public Button btn_Skip;

	public Button btnQueren;

	public RectTransform first;

	public RectTransform mask;

	public RectTransform hand;

	private bool startGame;

	private bool hasCard;

	private int types = 3;

	private CardItem selectItem;

	private Dictionary<int, int> successRatio = new Dictionary<int, int>
	{
		{ 1, 50 },
		{ 2, 20 },
		{ 5, 20 },
		{ 10, 9 },
		{ 20, 1 }
	};

	private Dictionary<int, int> failRatio = new Dictionary<int, int>
	{
		{ 1, 40 },
		{ 2, 25 },
		{ 5, 20 },
		{ 10, 10 },
		{ 20, 5 }
	};

	private Vector2 handPos;

	private Animator animator;

	private bool isPlaying;

	private List<float> handPoss = new List<float> { 122.6f, -17.3f, -100.6f, -182.6f };

	protected override void Awake()
	{
		base.Awake();
		cardParent.SetActivate(active: false);
		inputField.SetTextWithoutNotify("0");
		inputField.onValueChanged.AddListener(delegate(string value)
		{
			if (!string.IsNullOrEmpty(value) && value.StartsWith("0"))
			{
				value = value.TrimStart('0');
				inputField.SetTextWithoutNotify(value);
			}
			int.TryParse(value, out var result);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			if (attriResult < result)
			{
				Tools.ShowItemUsedPop(LocalString.nomoney4);
				inputField.SetTextWithoutNotify($"{attriResult}");
			}
		});
		btnOk.onClick.AddListener(delegate
		{
			if (!isPlaying)
			{
				int.TryParse(inputField.text, out var result);
				if (result <= 0)
				{
					Tools.ShowItemUsedPop(LocalString.notzero);
					if (Debuger.EnableLog)
					{
						Debuger.LogError("不能小余0");
					}
				}
				else
				{
					int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
					if (attriResult < result)
					{
						Tools.ShowItemUsedPop(LocalString.nomoney4);
						inputField.SetTextWithoutNotify($"{attriResult}");
					}
					else
					{
						startGame = true;
						animator.enabled = true;
						animator.Play("scratchcard", 0);
						isPlaying = true;
						inputField.interactable = false;
						AppGame.Instance.WaitTimeDo(1.5f, delegate
						{
							animator.enabled = false;
							isPlaying = false;
							inputField.interactable = true;
							OnPointerClick(null);
						});
					}
				}
			}
		});
		btnQueren.onClick.AddListener(delegate
		{
			if (selectItem != null)
			{
				selectItem.Skip();
				Reverse();
			}
		});
		btn_Skip.onClick.AddListener(delegate
		{
			for (int i = 0; i < cards.Count; i++)
			{
				cards[i].Skip();
			}
			OnRewards();
			btn_Skip.SetActivate(active: false);
			btnOk.SetActivate(active: true);
			inputField.SetActivate(active: true);
			hasCard = false;
		});
		RandomWinItems();
		startGame = false;
		first.SetActivate(active: true);
		mask.SetActivate(active: false);
		hand.SetActivate(active: false);
		handPos = hand.localPosition;
		ModifyMoney();
		animator = box.GetComponent<Animator>();
		animator.enabled = false;
	}

	private void ModifyMoney()
	{
		moneyText.SetLocalText($"{WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money)}");
	}

	private void RandomWinItems()
	{
		List<int> list = Enumerable.Range(0, sprites.Count).ToList();
		for (int i = 0; i < showItems.Count; i++)
		{
			int index = Random.Range(0, list.Count);
			int color = Random.Range(0, types);
			showItems[i].Init(list[index], color, sprites[list[index]], this, isShow: false);
			list.RemoveAt(index);
		}
		tip.SetLocalText(LocalString.scratchbonus, LocalStringArray.cardnames[showItems[0].type], LocalStringArray.cardnames[showItems[1].type]);
	}

	public int GetRandomKeyByWeight(Dictionary<int, int> ratios)
	{
		int maxExclusive = ratios.Values.Sum();
		int num = Random.Range(0, maxExclusive);
		int num2 = 0;
		foreach (KeyValuePair<int, int> ratio in ratios)
		{
			num2 += ratio.Value;
			if (num < num2)
			{
				return ratio.Key;
			}
		}
		return ratios.First().Key;
	}

	private void OnPointerClick(PointerEventData e)
	{
		first.SetActivate(active: false);
		cardParent.SetActivate(active: true);
		btnOk.SetActivate(active: false);
		btnQueren.SetActivate(active: false);
		btn_Skip.SetActivate(active: true);
		for (int i = 0; i < cards.Count; i++)
		{
			int num = Random.Range(0, sprites.Count);
			int color = Random.Range(0, types);
			cards[i].Init(num, color, sprites[num], this);
			if (IsWin(cards[i]))
			{
				int randomKeyByWeight = GetRandomKeyByWeight(successRatio);
				cards[i].InitRatio(randomKeyByWeight);
			}
			else
			{
				int randomKeyByWeight2 = GetRandomKeyByWeight(failRatio);
				cards[i].InitRatio(randomKeyByWeight2);
			}
		}
	}

	private void OnRewards()
	{
		int.TryParse(inputField.text, out var result);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -result);
		int num = 0;
		for (int i = 0; i < cards.Count; i++)
		{
			if (IsWin(cards[i]))
			{
				num += cards[i].ratio;
			}
		}
		if (num != 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"中奖{num}");
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, result * num);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("未中奖");
		}
		ModifyMoney();
		StartCoroutine(Wait());
	}

	private IEnumerator Wait()
	{
		yield return new WaitForSeconds(2f);
		first.SetActivate(active: true);
		cardParent.SetActivate(active: false);
		mask.SetActivate(active: false);
		RandomWinItems();
	}

	private bool IsWin(CardItem item)
	{
		for (int i = 0; i < showItems.Count; i++)
		{
			CardItem cardItem = showItems[i];
			if (item.type == cardItem.type && item.color == cardItem.color)
			{
				return true;
			}
		}
		return false;
	}

	public void OnClickClose()
	{
		if (!cardParent.gameObject.activeSelf && !SafeClose())
		{
			Close();
		}
	}

	internal void Check()
	{
		for (int i = 0; i < cards.Count; i++)
		{
			if (!cards[i].hasScratched)
			{
				return;
			}
		}
		OnRewards();
		btn_Skip.SetActivate(active: false);
		btnQueren.SetActivate(active: false);
		btnOk.SetActivate(active: true);
		inputField.SetActivate(active: true);
		hasCard = false;
	}

	internal void Show(CardItem cardItem)
	{
		selectItem = cardItem;
		Transform child = cardParent.GetChild(1);
		btnQueren.SetActivate(active: true);
		btn_Skip.SetActivate(active: false);
		child.SetActivate(active: false);
		mask.SetActivate(active: true);
		cardItem.transform.SetParent(mask);
		cardItem.transform.localPosition = Vector3.zero;
		hand.SetActivate(active: true);
		hand.SetAsLastSibling();
		hand.localPosition = new Vector2(217.3f, handPoss[0]);
		PointerInOutClickComponnet orAddComponent = hand.GetOrAddComponent<PointerInOutClickComponnet>();
		int time = 0;
		orAddComponent.On_MouseClick = delegate
		{
			time++;
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"刮了{time}次");
			}
			if (time == 4)
			{
				selectItem.Skip();
				Reverse();
			}
			else
			{
				if (time == 1)
				{
					selectItem.ShowName(isShow: true);
				}
				if (time == 2)
				{
					selectItem.ShowImage(isShow: true);
				}
				if (time == 3)
				{
					selectItem.ShowRatio(isShow: true);
				}
				hand.localPosition = new Vector2(217.3f, handPoss[time]);
			}
		};
	}

	private void Reverse()
	{
		if (selectItem != null)
		{
			hand.SetActivate(active: false);
			mask.SetActivate(active: false);
			btnQueren.SetActivate(active: false);
			btn_Skip.SetActivate(active: true);
			cardParent.GetChild(1).SetActivate(active: true);
			selectItem.transform.SetParent(cardParent.GetChild(1));
			selectItem.transform.SetSiblingIndex(cards.IndexOf(selectItem));
			selectItem.HasScratched = true;
			mask.SetActivate(active: false);
		}
	}
}
