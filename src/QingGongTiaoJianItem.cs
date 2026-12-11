using SweetPotato;
using TMPro;
using UnityEngine;

public class QingGongTiaoJianItem : ScrollViewItem
{
	public TextMeshProUGUI m_ItemTypeText;

	public TextMeshProUGUI m_ItemNameText;

	public TextMeshProUGUI m_ItemCountText;

	public override void Reset()
	{
		base.Reset();
		m_ItemTypeText.SetLocalText("");
		m_ItemNameText.SetLocalText("");
		m_ItemCountText.SetLocalText("");
		QingGongTiaoJianItemData data = GetData<QingGongTiaoJianItemData>();
		if (!string.IsNullOrEmpty(data.m_StrConditionDes))
		{
			m_ItemTypeText.SetLocalText(LocalString.special);
			m_ItemNameText.SetLocalText(data.m_StrConditionDes);
			if (data.m_ConditionAchived)
			{
				m_ItemCountText.SetLocalText("1/1");
			}
			else
			{
				m_ItemCountText.SetLocalText("0/1");
			}
			return;
		}
		if (data.m_NeedItemId > 0)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.m_NeedItemId);
			if (itemPrototype != null)
			{
				m_ItemNameText.SetLocalText(ItemPrototype.GetNameStr(data.m_NeedItemId));
			}
			m_ItemTypeText.SetLocalText(LocalString.special);
			switch (itemPrototype.type)
			{
			case 3:
				switch (itemPrototype.subType)
				{
				case 5:
					m_ItemTypeText.SetLocalText(LocalString.danyao2);
					break;
				case 1:
					m_ItemTypeText.SetLocalText(LocalString.item3);
					break;
				}
				break;
			}
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(data.m_NeedItemId);
			m_ItemCountText.SetLocalText($"{itemCount}/{data.m_NeedCount}");
		}
		else if (data.m_NeedXiuWei > 0)
		{
			m_ItemTypeText.SetLocalText(LocalString.xiuwei2);
			m_ItemNameText.SetLocalText(data.m_NeedXiuWei.ToString());
			m_ItemNameText.color = new Color(0.9411765f, 0.9411765f, 0.9411765f);
		}
		else if (data.m_NeedGanWu > 0)
		{
			m_ItemTypeText.SetLocalText(LocalString.ganwu);
			m_ItemNameText.SetLocalText(data.m_NeedGanWu.ToString());
			m_ItemNameText.color = new Color(0.9411765f, 0.9411765f, 0.9411765f);
		}
		else if (!string.IsNullOrEmpty(data.m_NeedAttriName) && data.m_NeedAttriValue > 0)
		{
			m_ItemTypeText.SetLocalText($"{data.m_NeedAttriName.Trim()}：<color=#f0f0f0>{data.m_NeedAttriValue}</color>");
		}
		if (!string.IsNullOrEmpty(m_ItemNameText.text))
		{
			ResetTextSize();
		}
	}

	private void ResetTextSize()
	{
		Vector2 preferredValues = m_ItemNameText.GetPreferredValues();
		Vector3 vector = m_RectTransform.sizeDelta;
		vector.y = preferredValues.y * Mathf.Ceil(preferredValues.x / m_ItemNameText.rectTransform.sizeDelta.x) + 5f;
		m_RectTransform.sizeDelta = vector;
		MarkItemSizeDeltaChange();
	}
}
