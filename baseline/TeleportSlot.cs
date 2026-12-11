using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeleportSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Image bgImg;

	[SerializeField]
	private Image selectImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private GameObject lockGO;

	[SerializeField]
	private TextMeshProUGUI txt_Destination;

	[SerializeField]
	private TextMeshProUGUI txt_Cost;

	private Button btn_This;

	public TeleportTrans data { get; set; }

	protected override void Awake()
	{
		btn_This = GetComponent<Button>();
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<TeleportTrans>();
		if (data == null)
		{
			return;
		}
		bgImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.normal);
		selectImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.selected);
		Color color = Tools.GetColor(203f, 203f, 203f);
		txt_Cost.color = color;
		txt_Destination.color = color;
		txt_Destination.SetLocalText(Stringlang.GetStr(data.detination));
		string[] array = data.cost.Split('&');
		int value = -int.Parse(array[0]);
		PlayerController.Instance?.GetAttriConsumeReduceRand(68, ref value);
		string text = "";
		if (AppGame.Instance.m_MobileTest)
		{
			text = LocalString.cost7 + -value;
			if (array.Length > 1)
			{
				int num = int.Parse(array[1].Split('|')[0]);
				iconImg.sprite = ItemPrototype.GetIcon(num);
				text += string.Format(LocalString.cost8, array[1].Split('|')[1]);
			}
		}
		else
		{
			text = LocalString.cost9 + -value;
			if (array.Length > 1)
			{
				int num2 = int.Parse(array[1].Split('|')[0]);
				iconImg.sprite = ItemPrototype.GetIcon(num2);
				text += string.Format(LocalString.cost10, array[1].Split('|')[1]);
			}
		}
		txt_Cost.SetLocalText(text);
		iconImg.SetActivate(array.Length > 1);
		btn_This.interactable = true;
		lockGO.SetActivate(active: false);
		if (btn_This != null && data.paramTeleportStr != null)
		{
			btn_This.interactable = AnswerViewNew.IsMatchAnswerExtraConditions(data.paramTeleportStr);
			lockGO.SetActivate(!btn_This.interactable);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		bgImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.selected);
		Color color = Tools.GetColor(20f, 19f, 19f);
		txt_Cost.color = color;
		txt_Destination.color = color;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		bgImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.normal);
		Color color = Tools.GetColor(203f, 203f, 203f);
		if (InteractOther.Instance.teleportData == data)
		{
			color = Tools.GetColor(20f, 19f, 19f);
		}
		txt_Cost.color = color;
		txt_Destination.color = color;
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		bgImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.selected);
		Color color = Tools.GetColor(20f, 19f, 19f);
		txt_Cost.color = color;
		txt_Destination.color = color;
		if (!(MapViewNew.Instance != null))
		{
			return;
		}
		if (!(WorldManager.Instance.GetEntity(data.teleportTarget) is NpcEntity npcEntity))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"npcid={data.teleportTarget}的npc不存在！");
			}
		}
		else
		{
			MapManager.Instance.OpenMapViewAndSetMapShowPosByTeleport(npcEntity.savePos, npcEntity.guid);
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		bgImg.sprite = Tools.GetIconSprite(IconType.IT_TELEPORT, data.normal);
		Color color = Tools.GetColor(203f, 203f, 203f);
		txt_Cost.color = color;
		txt_Destination.color = color;
	}
}
