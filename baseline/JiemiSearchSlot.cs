using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JiemiSearchSlot : UIItemSlot
{
	public JiemiSearchItemData itemData;

	public TextMeshProUGUI desc;

	public GameObject gbZhengCi;

	public TextMeshProUGUI titleZhengCi;

	public TextMeshProUGUI nameZhengCi;

	public Image iconZhengCi;

	public GameObject gbXianSuo;

	public TextMeshProUGUI titleXianSuo;

	public TextMeshProUGUI nameXianSuo;

	public Image iconXianSuo;

	public RectTransform content1;

	public JiemiSearch JiemiSearch;

	protected override void OnReset()
	{
		base.OnReset();
		Refresh();
	}

	private void Refresh()
	{
		itemData = GetItemData<JiemiSearchItemData>();
		if (itemData == null)
		{
			return;
		}
		QuestJieMi infoById = QuestJieMi.GetInfoById(itemData.id);
		if (infoById == null)
		{
			return;
		}
		gbZhengCi.SetActive(itemData.jieMiType == JieMiType.ZhengCi);
		gbXianSuo.SetActive(itemData.jieMiType == JieMiType.XianSuo);
		switch (itemData.jieMiType)
		{
		case JieMiType.ZhengCi:
		{
			if (gbZhengCi.transform.GetChild(0).TryGetComponent<TextMeshProUGUI>(out var component2))
			{
				component2.SetLocalText(LocalString.zhengci2 + Tools.NumberToChinese(itemData.index + 1));
			}
			titleZhengCi.SetLocalText("");
			nameZhengCi.SetLocalText(QuestJieMi.GetNameStr(itemData.id));
			iconZhengCi.sprite = Tools.GetIconSprite(IconType.IT_HEAD, infoById.roleItemId.ToString());
			break;
		}
		case JieMiType.XianSuo:
		{
			if (gbXianSuo.transform.GetChild(0).TryGetComponent<TextMeshProUGUI>(out var component))
			{
				component.SetLocalText(LocalString.xiansuo2 + Tools.NumberToChinese(itemData.index + 1));
			}
			titleXianSuo.SetLocalText("");
			nameXianSuo.SetLocalText(QuestJieMi.GetNameStr(itemData.id));
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.id);
			if (itemPrototype != null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log(itemData.id);
				}
				iconXianSuo.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			}
			break;
		}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (content1 == null || !(desc != null))
		{
			return;
		}
		desc.transform.parent.gameObject.SetActive(value: true);
		desc.SetLocalText(QuestJieMi.GetDescStr(itemData.id));
		if (JiemiSearch.m_selectedScaledSlot != null)
		{
			JiemiSearch.m_selectedScaledSlot.gbZhengCi.GetComponent<RectTransform>().localScale = Vector3.one;
			JiemiSearch.m_selectedScaledSlot.gbXianSuo.GetComponent<RectTransform>().localScale = Vector3.one;
			JiemiSearch.m_selectedScaledSlot.gameObject.SetActive(value: false);
			JiemiSearch.m_selectedScaledSlot = null;
		}
		if (JiemiSearch.m_selectedSequence != null)
		{
			JiemiSearch.m_selectedSequence.Kill();
			JiemiSearch.m_selectedSequence = null;
		}
		content1.gameObject.SetActive(value: true);
		int index = itemData.index % 4;
		JiemiSearchSlotCopy component = content1.GetChild(index).GetComponent<JiemiSearchSlotCopy>();
		component.gameObject.SetActive(value: true);
		component.Refresh(itemData);
		component.GetComponent<RectTransform>().localScale = Vector3.one;
		component.gbZhengCi.GetComponent<RectTransform>().localScale = Vector3.one;
		component.gbXianSuo.GetComponent<RectTransform>().localScale = Vector3.one;
		JiemiSearch.m_selectedScaledSlot = component;
		switch (itemData.jieMiType)
		{
		case JieMiType.ZhengCi:
			JiemiSearch.m_selectedSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(JiemiSearch.m_selectedScaledSlot.gbZhengCi.GetComponent<RectTransform>().DOScale(1.2f, 0.25f))
				.AppendCallback(delegate
				{
					JiemiSearch.m_selectedSequence = null;
				});
			break;
		case JieMiType.XianSuo:
			JiemiSearch.m_selectedSequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(JiemiSearch.m_selectedScaledSlot.gbXianSuo.GetComponent<RectTransform>().DOScale(1.2f, 0.25f))
				.AppendCallback(delegate
				{
					JiemiSearch.m_selectedSequence = null;
				});
			break;
		}
	}
}
