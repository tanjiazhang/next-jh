using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.GambleGame;

public class DiceGameView : Form
{
	private static DiceGameView _instance;

	[Header("TablePanel")]
	public Image img_Npc;

	public TextMeshProUGUI txt_Money;

	public Button btn_Back;

	public GameObject go_Tips;

	public Button btn_Start;

	public GameObject go_Dice;

	public Image[] img_Dice;

	public Sprite[] sp_DicePoint;

	public GameObject go_DiceSequence;

	public Image[] img_DiceSequence;

	public Sprite[] sp_DiceSequence;

	public UIItemGrid grid_DiceItem;

	public float sequenceDuration = 2.5f;

	public float sequenceInterval = 0.05f;

	private int[] m_DiceSequenceIndex = new int[3];

	[Space]
	public BettingPanel panel_Betting;

	private int[] m_PerPoint = new int[3] { 1, 1, 1 };

	private int m_TotalPoint;

	private DiceBettingItemSlot m_CurSelectItem;

	private Dictionary<DiceBettingItemSlot, int> m_BettingMap = new Dictionary<DiceBettingItemSlot, int>();

	private List<DiceBettingItemSlot> m_DiceItems = new List<DiceBettingItemSlot>();

	private Coroutine rotateDiceCo;

	public static DiceGameView Instance => _instance;

	public DiceBettingItemSlot CurItemSlot => m_CurSelectItem;

	protected override void Awake()
	{
		base.Awake();
		_instance = this;
		m_DiceItems = base.transform.GetComponentsInChildren<DiceBettingItemSlot>().ToList();
		btn_Start.onClick.AddListener(OnBtnStartClick);
		btn_Back.onClick.AddListener(OnBtnCloseClick);
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Game);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Game);
	}

	public void OpenPanel(long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			Close();
			return;
		}
		btn_Start.SetActivate(active: false);
		go_Tips.SetActivate(active: true);
		go_DiceSequence.SetActive(value: false);
		panel_Betting.ClosePanel();
		List<UIItemData> list = new List<UIItemData>();
		UIItemData uIItemData = null;
		foreach (DiceBettingItemSlot diceItem in m_DiceItems)
		{
			_ = diceItem;
			uIItemData = new UIItemData();
			list.Add(uIItemData);
		}
		grid_DiceItem.DataProvider = list;
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
		if (iconSprite != null)
		{
			img_Npc.sprite = iconSprite;
		}
		img_Npc.SetNativeSize();
		RefreshMoney();
		RestartGame();
	}

	public override void Close()
	{
		base.Close();
		if (rotateDiceCo != null)
		{
			StopCoroutine(rotateDiceCo);
			rotateDiceCo = null;
		}
	}

	private void RefreshMoney()
	{
		float num = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		int num2 = 0;
		string text = num2 switch
		{
			1 => LocalString.wan, 
			0 => "", 
			_ => LocalString.yi, 
		};
		if (num2 == 0)
		{
			txt_Money.SetLocalText(num.ToString());
		}
		else
		{
			txt_Money.SetLocalText(num.ToString("0.0") + text);
		}
	}

	private void RestartGame()
	{
		grid_DiceItem.RefreshSlots(grid_DiceItem.DataProvider.Count);
		foreach (DiceBettingItemSlot diceItem in m_DiceItems)
		{
			diceItem.ClearItem();
		}
		m_CurSelectItem = null;
		m_BettingMap.Clear();
		go_Tips.SetActive(value: true);
		btn_Start.SetActivate(active: false);
	}

	private void OnBtnStartClick()
	{
		for (int i = 0; i < m_DiceSequenceIndex.Length; i++)
		{
			m_DiceSequenceIndex[i] = Random.Range(0, sp_DiceSequence.Length);
		}
		go_Dice.SetActivate(active: false);
		go_DiceSequence.SetActive(value: true);
		rotateDiceCo = StartCoroutine(RotateDice());
		btn_Start.SetActivate(active: false);
	}

	public override bool ProcessEscKey()
	{
		if (panel_Betting.gameObject.activeInHierarchy)
		{
			panel_Betting.ClosePanel();
			return true;
		}
		ClosePanel();
		return true;
	}

	public void ClosePanel()
	{
		SafeClose();
	}

	private void OnBtnCloseClick()
	{
		ClosePanel();
	}

	public void OnDiceBettingItemClick(DiceBettingItemSlot item)
	{
		panel_Betting.OpenPanel(item);
		m_CurSelectItem = item;
	}

	public void OnBettingButtonClick(int amount)
	{
		if (m_CurSelectItem != null)
		{
			m_BettingMap.Add(m_CurSelectItem, amount);
			m_CurSelectItem.Betting(amount);
			RefreshMoney();
			if (m_BettingMap.Count == 1)
			{
				btn_Start.SetActivate(active: true);
				go_Tips.SetActive(value: false);
			}
		}
	}

	private void CalculateResult()
	{
		m_TotalPoint = 0;
		go_Dice.SetActive(value: true);
		go_DiceSequence.SetActive(value: false);
		for (int i = 0; i < m_PerPoint.Length; i++)
		{
			m_PerPoint[i] = Random.Range(1, 7);
			m_TotalPoint += m_PerPoint[i];
		}
		for (int j = 0; j < img_Dice.Length; j++)
		{
			img_Dice[j].sprite = sp_DicePoint[m_PerPoint[j] - 1];
		}
		CalculateReward();
	}

	private void CalculateReward()
	{
		int num = 0;
		foreach (KeyValuePair<DiceBettingItemSlot, int> item in m_BettingMap)
		{
			if (IsBettingSuccess(item.Key))
			{
				num += item.Value * item.Key.winRate;
			}
		}
		string empty = string.Empty;
		empty = ((num != 0) ? (LocalString.yazhusuccess + num) : LocalString.yazhufail);
		MessageBox.Instance.Show(empty, null, confirmBtnOnly: true);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, num);
		RefreshMoney();
		RestartGame();
	}

	private bool IsBettingSuccess(DiceBettingItemSlot itemSlot)
	{
		List<int> list = m_PerPoint.ToList();
		switch (itemSlot.bettingType)
		{
		case DiceBettingType.Big:
			return m_TotalPoint > 10;
		case DiceBettingType.Small:
			return m_TotalPoint < 11;
		case DiceBettingType.TotalPoint:
			return m_TotalPoint == itemSlot.totalPoint;
		case DiceBettingType.PerPoint:
		{
			int[] pointArr = itemSlot.pointArr;
			foreach (int item in pointArr)
			{
				if (list.Contains(item))
				{
					list.Remove(item);
					continue;
				}
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	private IEnumerator RotateDice()
	{
		for (float runtime = 0f; !(runtime > sequenceDuration); runtime += sequenceInterval)
		{
			for (int i = 0; i < m_DiceSequenceIndex.Length; i++)
			{
				int num = m_DiceSequenceIndex[i];
				img_DiceSequence[i].sprite = sp_DiceSequence[num];
				num++;
				if (num >= sp_DiceSequence.Length)
				{
					num = 0;
				}
				m_DiceSequenceIndex[i] = num;
			}
			yield return new WaitForSeconds(sequenceInterval);
		}
		CalculateResult();
	}
}
