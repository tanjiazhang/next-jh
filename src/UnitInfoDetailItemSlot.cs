using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class UnitInfoDetailItemSlot : UIItemSlot
{
	public UnitInfoItemData itemData;

	public UIItemGrid gridEquip;

	public UIItemGrid gridBag;

	public Text[] attValue;

	public Text txtName;

	private List<UIItemData> m_equipItemList = new List<UIItemData>();

	private List<UIItemData> m_attrLst = new List<UIItemData>();

	public RawImage rttImage;

	public Transform _JinengPart;

	public Transform _BagPart;

	public Transform jinengToggle;

	public Transform bagToggle;

	public Transform spellToggle;

	public Transform spellHighLight;

	public Transform xinfaToggle;

	public Transform xinfaHighLight;

	public Transform _SpellPart;

	public Text txtJingTongValue;

	public UIItemGrid gridSpell;

	public Transform _XinfaPart;

	public UIItemGrid gridXinfa;

	public Transform xinfaDetailPos;

	protected override void Awake()
	{
		base.Awake();
		gridEquip.AutoSelect = true;
		spellHighLight.gameObject.SetActive(value: false);
		xinfaHighLight.gameObject.SetActive(value: false);
		_SpellPart.gameObject.SetActive(value: false);
		_XinfaPart.gameObject.SetActive(value: false);
		_JinengPart.gameObject.SetActive(value: false);
		_BagPart.gameObject.SetActive(value: false);
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	public void OnShowJiNengPart()
	{
		OnShowSpellPart();
	}

	public void OnShowBagPart()
	{
		if (itemData == null || !(WorldManager.Instance.GetEntity(itemData.guid) is NpcEntity npcEntity))
		{
			return;
		}
		_JinengPart.gameObject.SetActive(value: false);
		_BagPart.gameObject.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		list = npcEntity.m_itemStorage.GetAllItems(IncEqu: false);
		int constraintCount = gridBag.GetComponent<GridLayoutGroup>().constraintCount;
		int maxViewCount = gridBag.maxViewCount;
		int num = constraintCount * maxViewCount;
		if (list.Count < num)
		{
			for (int i = list.Count; i < num; i++)
			{
				Item item = new Item();
				list.Add(item);
			}
		}
		gridBag.DataProvider = list;
	}

	public void OnShowSpellPart()
	{
	}

	public void OnShowXinfaPart()
	{
	}

	public void OnShowEye()
	{
		if (itemData != null && WorldManager.Instance.GetEntity(itemData.guid) is NpcEntity)
		{
			StartCoroutine(ShowEyeRoutine());
		}
	}

	private IEnumerator ShowEyeRoutine()
	{
		if (itemData == null)
		{
			yield return null;
		}
		if (!(xinfaDetailPos == null))
		{
			SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
			yield return null;
			tips.ShowEye(itemData.guid, xinfaDetailPos.position);
		}
	}

	private void ShowGridAttri()
	{
	}

	private void ShowEquipedItem()
	{
		if (itemData != null && WorldManager.Instance.GetEntity(itemData.guid) is NpcEntity npcEntity)
		{
			m_equipItemList.Clear();
			for (int i = 0; i <= 11; i++)
			{
				EquipedItemData equipedItemData = new EquipedItemData();
				Item item = npcEntity.m_itemStorage.GetItem(i);
				equipedItemData.guid = WorldManager.Instance.m_PlayerEntity.guid;
				equipedItemData.item = item;
				m_equipItemList.Add(equipedItemData);
			}
			gridEquip.DataProvider = m_equipItemList;
		}
	}

	private void CloseSpellTip()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}
}
