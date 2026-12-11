using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnqiFabSlot : VirtualSlot
{
	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private Image line;

	[SerializeField]
	private Image mask;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private RectTransform lockImg;

	[SerializeField]
	private AnqiResearchView view;

	[SerializeField]
	private List<Sprite> sprites;

	public Anqi_Learn data;

	private ItemPrototype proto;

	private ItemEquip entry;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnRefresh()
	{
		data = GetItemData<Anqi_Learn>();
		if (data != null)
		{
			lockImg.SetActivate(!WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(data.peifangId));
			proto = ItemPrototype.GetItemPrototype(data.peifangId);
			iconImg.sprite = ItemPrototype.GetIcon(data.itemId);
			bool flag = IsEnough();
			mask.SetActivate(!flag);
			nameText.SetLocalText(ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false));
			line.sprite = sprites[data.level - 1];
		}
	}

	private bool IsEnough()
	{
		Anqi_Dazao infoByItemId = Anqi_Dazao.GetInfoByItemId(data.itemId);
		string[] array = infoByItemId.costItem.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num);
			if (num2 > itemCount)
			{
				return false;
			}
		}
		if (infoByItemId.costJingli != 0 && WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) < infoByItemId.costJingli)
		{
			return false;
		}
		return true;
	}

	protected override void OnSelectedHandler()
	{
		AudioController.PlayBtn("system_tongyongdj");
		base.OnSelectedHandler();
		view?.ShowFabInfo(this);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
	}
}
