using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AssisantXinfaItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public AssisantXinfaItemData itemData;

	public Image icon;

	public TextMeshProUGUI textName;

	public TextMeshProUGUI textDesc;

	public TextMeshProUGUI textNameHight;

	public TextMeshProUGUI textDescHight;

	public GameObject gbTipDetail;

	public UIItemGrid grid_tip;

	public GameObject gbTween;

	public GameObject gbHightHover;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<AssisantXinfaItemData>();
		if (itemData == null)
		{
			return;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
		if (spellProtype != null)
		{
			if (textName != null)
			{
				textName.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
			}
			if (textDesc != null)
			{
				textDesc.SetLocalText("");
			}
			if (textNameHight != null)
			{
				textNameHight.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
			}
			if (textDescHight != null)
			{
				textDescHight.SetLocalText("");
			}
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			icon.gameObject.SetActive(value: true);
			gbHightHover.SetActive(value: false);
			if (itemData.xinfaId == itemData.chooseItemData.xinfaId)
			{
				OnPointerEnter(null);
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
			MPEventArgs e = new MPEventArgs(MPETypes.ON_ClickAssisantXinfa);
			long num = ((itemData.xinfaId == itemData.chooseItemData.xinfaId) ? 0 : itemData.xinfaId);
			e.Params.Add(num);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(DOTween.To(() => 0f, delegate(float v)
		{
			gbTween.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(new Vector2(0f, 0f), new Vector2(-20f, 0f), v);
		}, 1f, 0.15f));
		gbTipDetail.SetActive(value: true);
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
		if (spellProtype == null)
		{
			return;
		}
		int num = 0;
		List<UIItemData> list = new List<UIItemData>();
		if (MiJi_graph.allNodeInfoDic.ContainsKey(spellProtype.id))
		{
			foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[spellProtype.id])
			{
				if (item2 != null)
				{
					item2.nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item2.nodeGroupId);
					if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.nodeId))
					{
						num++;
					}
				}
			}
		}
		if (num > 0)
		{
			foreach (WordEntry item3 in WordEntry.GetWordEntryByGroup(spellProtype.wordentrygroup))
			{
				string xjConditionSpecial = item3.xjConditionSpecial;
				if (!Tools.IsStrAvailable(xjConditionSpecial) || num == int.Parse(xjConditionSpecial))
				{
					WordEntry wordEntry = item3;
					WordEntryItem item = new WordEntryItem(wordEntry.id, Random.Range(wordEntry.min, wordEntry.max + 1));
					list.Add(item);
				}
			}
		}
		grid_tip.DataProvider = list;
		gbHightHover.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(DOTween.To(() => 0f, delegate(float v)
		{
			gbTween.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(new Vector2(-20f, 0f), new Vector2(0f, 0f), v);
		}, 1f, 0.15f));
		gbHightHover.SetActive(value: false);
	}
}
