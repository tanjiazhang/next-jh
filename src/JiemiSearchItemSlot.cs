using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JiemiSearchItemSlot : UIItemSlot, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
	public JiemiSearchItemData itemData;

	public TextMeshProUGUI textName;

	public Image icon;

	public TextMeshProUGUI selectedDescName;

	public TextMeshProUGUI selectedDesc;

	private QuestJieMi questJieMi;

	private RectTransform rectTransform;

	public JiemiZhengHe m_jiemiZhengHe;

	public bool CanDrag = true;

	protected override void OnReset()
	{
		base.OnReset();
		rectTransform = GetComponent<RectTransform>();
		itemData = GetItemData<JiemiSearchItemData>();
		if (itemData == null)
		{
			return;
		}
		questJieMi = QuestJieMi.GetInfoById(itemData.id);
		if (questJieMi == null)
		{
			return;
		}
		switch (itemData.jieMiType)
		{
		case JieMiType.ZhengCi:
		{
			if (questJieMi.roleItemId == 1)
			{
				textName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, WorldManager.Instance.m_PlayerEntity.guid.ToString());
				break;
			}
			NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcBaseByGuid(questJieMi.roleItemId);
			if (npcPrototypeBase == null)
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(questJieMi.roleItemId);
				if (infoById != null)
				{
					npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
				}
			}
			if (npcPrototypeBase != null)
			{
				textName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcPrototypeBase.headicon.ToString());
			}
			break;
		}
		case JieMiType.XianSuo:
		{
			if (questJieMi.roleItemId == 1)
			{
				textName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, WorldManager.Instance.m_PlayerEntity.guid.ToString());
				break;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.id);
			if (itemPrototype != null)
			{
				textName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			}
			break;
		}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (itemData == null || questJieMi == null || !(selectedDescName != null) || !(selectedDesc != null))
		{
			return;
		}
		switch (itemData.jieMiType)
		{
		case JieMiType.ZhengCi:
		{
			if (questJieMi.roleItemId == 1)
			{
				selectedDescName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				selectedDesc.SetLocalText(QuestJieMi.GetDescStr(questJieMi.Id));
				break;
			}
			NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcBaseByGuid(questJieMi.roleItemId);
			if (npcPrototypeBase == null)
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(questJieMi.roleItemId);
				if (infoById != null)
				{
					npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(infoById.baseId);
				}
			}
			if (npcPrototypeBase != null)
			{
				selectedDescName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				selectedDesc.SetLocalText(QuestJieMi.GetDescStr(questJieMi.Id));
			}
			break;
		}
		case JieMiType.XianSuo:
			if (questJieMi.roleItemId == 1)
			{
				selectedDescName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				selectedDesc.SetLocalText(QuestJieMi.GetDescStr(questJieMi.Id));
			}
			else if (ItemPrototype.GetItemPrototype(itemData.id) != null)
			{
				selectedDescName.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
				selectedDesc.SetLocalText(QuestJieMi.GetDescStr(questJieMi.Id));
			}
			break;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (CanDrag)
		{
			OnSelected();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (CanDrag)
		{
			RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, eventData.position, eventData.enterEventCamera, out var worldPoint);
			rectTransform.position = worldPoint;
			rectTransform.anchoredPosition += new Vector2((0f - rectTransform.sizeDelta.x) / 2f, rectTransform.sizeDelta.y / 2f);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!CanDrag)
		{
			return;
		}
		bool mbPosMatch = false;
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(eventData.position.x, eventData.position.y);
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(pointerEventData, list);
			foreach (RaycastResult item in list)
			{
				if (item.gameObject == m_jiemiZhengHe.dragTarget)
				{
					mbPosMatch = true;
					break;
				}
			}
		}
		if (m_jiemiZhengHe != null)
		{
			m_jiemiZhengHe.OnDragFinish(this, mbPosMatch);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnSelected();
	}
}
