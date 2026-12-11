using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcAnswerItemUI : UIItemSlot
{
	public NpcAnswerItemData itemData;

	public TextMeshProUGUI charText;

	public Button btn;

	public GameObject go_Current;

	public Sprite[] sprites;

	public Image btnImage;

	protected override void Update()
	{
		base.Update();
		bool flag = RectTransformUtility.RectangleContainsScreenPoint((RectTransform)base.transform, Input.mousePosition);
		Color color = Color.white;
		if (flag)
		{
			btnImage.sprite = sprites[0];
			ColorUtility.TryParseHtmlString("#141313", out color);
		}
		else
		{
			btnImage.sprite = sprites[1];
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
		}
		charText.color = color;
		go_Current?.SetActive(flag);
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<NpcAnswerItemData>();
		if (itemData != null)
		{
			if (charText != null)
			{
				charText.SetLocalText(itemData.strChat);
			}
			if (btn != null)
			{
				btn.interactable = itemData.mbInteractable;
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		MPEventArgs e = new MPEventArgs(MPETypes.NPCCHAT_ANSWER);
		e.Params.Add(itemData.configIndex);
		MPEventManager.Instance.AddNewEventImmediately(e);
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			npcChatView.OnClickClose();
		}
	}
}
