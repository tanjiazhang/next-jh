using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcBagItemSlot : UIItemSlot
{
	private Item item;

	public new Text name;

	public Image icon;

	public Text dees;

	public Text count;

	public BagShuXing detailPanel;

	public Button select;

	public GameObject selecting;

	protected override void OnReset()
	{
		base.OnReset();
		item = GetItemData<Item>();
		name.text = ItemPrototype.GetNameStr(item.m_pProtoId);
		icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
		count.text = item.GetOverlap().ToString();
		using Dictionary<AttriType, int>.Enumerator enumerator = FormulaBaseAttri.GetAttriDicByGroupId((int)item.GetItemPro().attributeId).GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<AttriType, int> current = enumerator.Current;
			dees.text = current.Key.ToString() + ":" + current.Value;
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		detailPanel.ShowItem(item, isshow: true);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		detailPanel.ShowItem(item);
	}

	private void Start()
	{
	}
}
