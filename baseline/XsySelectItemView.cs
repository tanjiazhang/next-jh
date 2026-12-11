using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XsySelectItemView : MonoBehaviour
{
	private long npcid;

	[SerializeField]
	private RectTransform m_itemContent;

	public GameObject m_prefab;

	[SerializeField]
	private Button m_returnButton;

	[SerializeField]
	private Button m_showButton;

	[SerializeField]
	private TextMeshProUGUI txt_BtnDes;

	public XsySelectItemType m_XsySelectItemType;

	public Item m_item;

	private int chessVigor = 10;

	private int qiaoqvVigor = 10;

	private float baseQiaoQv = 0.5f;

	private List<XsySelectItem> allItems = new List<XsySelectItem>();

	private void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Select);
	}

	private void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	private void Awake()
	{
		m_returnButton.onClick.AddListener(OnClickReturn);
		m_showButton.onClick.AddListener(OnShow);
		m_prefab.SetActivate(active: false);
	}

	private void Update()
	{
		if (WorldManager.Instance.IsClickEscape())
		{
			OnCloseView();
		}
	}

	private IEnumerator SetNpcState(bool chat)
	{
		NpcController npcController = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_Controller as NpcController;
		if (chat)
		{
			npcController.EnterChat();
			yield return new WaitForSeconds(0.5f);
			PlayerController.Instance.m_bBanMoveByScript = true;
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_CanCastSpell = false;
		}
		else
		{
			npcController.LeaveChat();
			PlayerController.Instance.m_bBanMoveByScript = false;
			PlayerController.Instance.m_CanCastSpell = true;
		}
	}

	public void OnOpenView(long id, XsySelectItemType type)
	{
		this.SetActivate(active: true);
		npcid = id;
		m_item = null;
		m_XsySelectItemType = type;
		OpenShowItemRoot();
	}

	private void OpenShowItemRoot()
	{
		OnRefrehshShowItemView();
	}

	private void OnClearList()
	{
		allItems.Clear();
	}

	private void OnRefrehshShowItemView()
	{
		for (int i = 0; i < m_itemContent.childCount; i++)
		{
			m_itemContent.GetChild(i).name = "Item(Clone)";
			m_itemContent.GetChild(i).SetActivate(active: false);
			m_itemContent.GetChild(i).GetComponent<XsySelectItem>().m_select.enabled = false;
		}
		OnClearList();
		OnRefreshItem();
	}

	private int[] GetItemType()
	{
		int[] array = new int[2];
		switch (m_XsySelectItemType)
		{
		case XsySelectItemType.ChongWuEat:
			txt_BtnDes.SetLocalText(LocalString.feed);
			array[0] = 3;
			array[1] = 22;
			break;
		case XsySelectItemType.ChongWuSkill:
			txt_BtnDes.SetLocalText(LocalString.guanzhu);
			array[0] = 3;
			array[1] = 23;
			break;
		case XsySelectItemType.Wine:
			txt_BtnDes.SetLocalText(LocalString.duiyin);
			array[0] = 4;
			array[1] = 6;
			break;
		}
		return array;
	}

	private void OnRefreshItem()
	{
		OnClearList();
		int[] itemType = GetItemType();
		List<UIItemData> itemByType = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemByType(itemType[0], itemType[1]);
		if (itemByType.Count == 0)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nouseitem);
			return;
		}
		for (int i = 0; i < itemByType.Count; i++)
		{
			GameObject obj = (m_itemContent.Find("Item(Clone)") ? m_itemContent.Find("Item(Clone)").gameObject : Object.Instantiate(m_prefab, m_itemContent));
			obj.name = "Item(Used)";
			XsySelectItem component = obj.GetComponent<XsySelectItem>();
			component.OnRefresh(itemByType[i] as Item);
			obj.SetActivate(active: true);
			allItems.Add(component);
		}
	}

	private void OnShow()
	{
		if (m_item == null)
		{
			return;
		}
		switch (m_XsySelectItemType)
		{
		case XsySelectItemType.ChongWuEat:
		{
			string[] array = m_item.Proto_NOS().miscvalue2.Split("&");
			int change = int.Parse(array[1]);
			AttriType attritype = (AttriType)int.Parse(array[0]);
			(WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_AttriManager.ModAttriField(attritype, change);
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.feedsuccess);
			break;
		}
		case XsySelectItemType.ChongWuSkill:
		{
			int num = int.Parse(m_item.Proto_NOS().miscvalue2);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcid) as NpcEntity;
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
			if (spellProtype != null)
			{
				npcEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, 0, num);
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.guanzhusuccess);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_item, 1);
			}
			break;
		}
		case XsySelectItemType.Wine:
			WineGameView.Instance.OnAddWine(m_item);
			OnCloseView();
			break;
		}
		OnRefrehshShowItemView();
	}

	public void OnItemClick(Item item)
	{
		m_item = item;
		for (int i = 0; i < allItems.Count; i++)
		{
			allItems[i].OnRefresh(allItems[i].m_item);
			allItems[i].m_select.enabled = false;
		}
	}

	public void OnCloseView()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnClickReturn()
	{
		m_item = null;
		OnCloseView();
	}
}
