using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.GambleGame;

public class BettingPanel : MonoBehaviour
{
	public TextMeshProUGUI txt_Area;

	public TMP_InputField input_Amount;

	public Button btn_Confirm;

	public Button btn_Cancel;

	private void Awake()
	{
		input_Amount.text = string.Empty;
		txt_Area.SetLocalText(string.Empty);
		btn_Confirm.onClick.AddListener(OnBtnConfirmClick);
		btn_Cancel.onClick.AddListener(OnBtnCancelClick);
		input_Amount.onValueChanged.AddListener(OnInputValueChange);
		input_Amount.onEndEdit.AddListener(OnEndEditAmount);
		input_Amount.onDeselect.AddListener(OnEndEditAmount);
	}

	public void OpenPanel(DiceBettingItemSlot itemSlot)
	{
		base.gameObject.SetActive(value: true);
		string text = string.Empty;
		switch (itemSlot.bettingType)
		{
		case DiceBettingType.Big:
			text = LocalString.bigpoint;
			break;
		case DiceBettingType.Small:
			text = LocalString.smallpoint;
			break;
		case DiceBettingType.TotalPoint:
			text = string.Format(LocalString.points, Tools.NumberToChinese(itemSlot.totalPoint));
			break;
		case DiceBettingType.PerPoint:
		{
			for (int i = 0; i < itemSlot.pointArr.Length - 1; i++)
			{
				text = text + Tools.NumberToChinese(itemSlot.pointArr[i]) + " ";
			}
			text += Tools.NumberToChinese(itemSlot.pointArr[itemSlot.pointArr.Length - 1]);
			break;
		}
		}
		txt_Area.SetLocalText(text);
		input_Amount.text = string.Empty;
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnBtnConfirmClick()
	{
		int num = int.Parse(input_Amount.text);
		if (num <= 0)
		{
			Tools.ShowItemUsedPop(LocalString.biggerthan0);
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -num);
		DiceGameView.Instance.OnBettingButtonClick(num);
		ClosePanel();
	}

	private void OnBtnCancelClick()
	{
		ClosePanel();
	}

	private void OnInputValueChange(string text)
	{
		if (!text.Equals(string.Empty) && int.Parse(text) > 1000000)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.betlessthan100w);
			input_Amount.text = "1000000";
		}
	}

	private void OnEndEditAmount(string text)
	{
		if (!text.Equals(string.Empty))
		{
			int num = int.Parse(text);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
			if (num > attriResult)
			{
				input_Amount.text = attriResult.ToString();
			}
		}
	}
}
