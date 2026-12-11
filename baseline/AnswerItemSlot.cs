using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnswerItemSlot : UIItemSlot
{
	public AnswerItemData itemData;

	public TextMeshProUGUI charText;

	public Button btn;

	public GameObject go_Select;

	public Image bg;

	public Sprite[] sprites;

	public Color[] colors;

	private new void Awake()
	{
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowTip;
		orAddComponent.On_MouseOut = OnHideTip;
		bg.sprite = sprites[0];
		charText.color = colors[0];
	}

	private void OnHideTip(PointerEventData obj)
	{
		go_Select.SetActivate(active: false);
		bg.sprite = sprites[0];
		charText.color = colors[0];
	}

	private void OnShowTip(PointerEventData obj)
	{
		go_Select.SetActivate(active: true);
		bg.sprite = sprites[1];
		charText.color = colors[1];
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<AnswerItemData>();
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
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
		if (answerViewNew != null)
		{
			if (itemData.mbAnswerExtra)
			{
				answerViewNew.OnClickAnswerExtra(itemData.configIndex);
			}
			else
			{
				answerViewNew.OnClickAnswer(itemData.configIndex);
			}
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			npcChatView.OnClickClose();
		}
	}
}
