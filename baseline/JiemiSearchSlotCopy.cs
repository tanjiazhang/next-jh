using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JiemiSearchSlotCopy : MonoBehaviour
{
	public JiemiSearchItemData itemData;

	public GameObject gbZhengCi;

	public TextMeshProUGUI titleZhengCi;

	public TextMeshProUGUI nameZhengCi;

	public Image iconZhengCi;

	public GameObject gbXianSuo;

	public TextMeshProUGUI titleXianSuo;

	public TextMeshProUGUI nameXianSuo;

	public Image iconXianSuo;

	public int nIndex;

	public void Refresh(UIItemData uiItemData)
	{
		itemData = uiItemData as JiemiSearchItemData;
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
}
