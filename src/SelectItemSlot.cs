using SweetPotato;
using UnityEngine.UI;

public class SelectItemSlot : UIItemSlot
{
	private Item data;

	public SelectPanel panel;

	private void Start()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<Item>();
		GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_ITEM, ItemPrototype.mTemplateList[data.m_pProtoId].icon);
		base.transform.Find("count").GetComponent<Text>().text = data.GetOverlap().ToString();
		base.transform.Find("name").GetComponent<Text>().text = ItemPrototype.GetNameStr(data.m_pProtoId).ToString();
		GetComponent<Button>().onClick.AddListener(delegate
		{
			if (data.GetOverlap() != 0)
			{
				if (panel.OnSelect != null)
				{
					panel.OnSelect(data);
				}
				panel.closePanel();
			}
		});
	}
}
