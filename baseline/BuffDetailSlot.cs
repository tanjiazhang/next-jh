using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BuffDetailSlot : UIItemSlot
{
	public BuffDetailItemData itemData;

	public Image icon;

	public Text nameText;

	public Text[] amountText;

	public Text descText;

	public Image typeIcon;

	public GameObject gbMeng;

	public Text diejiaText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<BuffDetailItemData>();
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (itemData != null)
		{
			_ = WorldManager.Instance.GetUnit(itemData.guid) == null;
		}
	}

	private IEnumerator ChangeBuffDetailBgYRoutine(int amountSingleBuffCount)
	{
		yield return null;
		if (!(descText == null) && !(GetComponent<RectTransform>() == null))
		{
			float num = descText.GetComponent<RectTransform>().sizeDelta.y + 60f;
			num += 25f * (float)amountSingleBuffCount;
			GetComponent<RectTransform>().sizeDelta = new Vector2(GetComponent<RectTransform>().sizeDelta.x, num);
		}
	}
}
