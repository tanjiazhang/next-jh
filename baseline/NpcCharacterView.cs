using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcCharacterView : Form
{
	public UIItemGrid gridEquip;

	public Text[] attValue;

	public Text[] valuePianxiang = new Text[5];

	public Text txtName;

	public Text txtTitle;

	private List<UIItemData> m_equipItemList = new List<UIItemData>();

	private List<UIItemData> m_attrLst = new List<UIItemData>();

	public RawImage rttImage;

	public GameObject gbTaoluPart;

	public GameObject gbXinfaPart;

	public Transform xinfaEyePos;

	public GameObject gbBagPart;

	public ToggleEx togTaolu;

	public ToggleEx togXinfa;

	public ToggleEx togBag;

	public Text txtJingTongValue;

	public UIItemGrid gridSpell;

	public UIItemGrid gridXinfa;

	public UIItemGrid gridBag;

	private NpcController curNpc;

	public NpcController CurNpc
	{
		get
		{
			return curNpc;
		}
		set
		{
			curNpc = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		gbTaoluPart.SetActive(value: false);
		gbXinfaPart.SetActive(value: false);
		gbBagPart.SetActive(value: false);
	}

	public void OnShowView()
	{
		if (CurNpc == null || curNpc.m_Entity == null)
		{
			return;
		}
		if (!(WorldManager.Instance.GetEntity(curNpc.m_Entity.guid) is NpcEntity))
		{
			DebugManager.ExDebugLogError("m_Entity is null！！！");
		}
		if (txtName != null)
		{
			if (WorldManager.Instance.IsPlayer(curNpc.m_Entity.guid))
			{
				txtName.text = WorldManager.Instance.m_PlayerEntity.m_name;
			}
			else
			{
				txtName.text = NpcPrototype.GetNameStr(curNpc.m_Entity.guid);
			}
		}
		if (rttImage != null)
		{
			int modelId = ((!WorldManager.Instance.IsPlayer(curNpc.m_Entity.guid)) ? curNpc.m_Entity.m_NpcPrototypeBase.modelid : 0);
			RTTManager.Instance.DrawImage(this, rttImage, modelId);
		}
		ShowGridAttri();
		ShowEquipedItem();
		togBag.gameObject.SetActive(HasBagItems());
		togTaolu.group.SetAllToggleExsOff();
		togTaolu.isOn = true;
	}

	private bool HasBagItems()
	{
		if (CurNpc == null || CurNpc.m_Entity == null)
		{
			return false;
		}
		new List<UIItemData>();
		return curNpc.m_Entity.m_itemStorage.GetAllItems(IncEqu: false).Count > 0;
	}

	public void OnShowBagPart()
	{
		if (!togBag.isOn || CurNpc == null || CurNpc.m_Entity == null)
		{
			return;
		}
		CloseSpellTip();
		NpcEntity entity = CurNpc.m_Entity;
		gbTaoluPart.SetActive(value: false);
		gbXinfaPart.SetActive(value: false);
		gbBagPart.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		list = entity.m_itemStorage.GetAllItems(IncEqu: false);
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

	public void OnShowTaoluPart()
	{
	}

	public void OnShowXinfaPart()
	{
	}

	public void OnShowAttriDetail()
	{
		CloseSpellTip();
		MainUILayer.Instance.PushForm("AttriDetailView");
	}

	private void OnShowEye()
	{
		if (!(CurNpc == null) && curNpc.m_Entity != null)
		{
			_ = curNpc.m_Entity;
			StartCoroutine(ShowEyeRoutine());
		}
	}

	private IEnumerator ShowEyeRoutine()
	{
		if (!(CurNpc == null) && curNpc.m_Entity != null)
		{
			_ = curNpc.m_Entity;
			SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
			yield return null;
			if (!(xinfaEyePos == null))
			{
				tips.ShowEye(curNpc.m_Entity.guid, xinfaEyePos.position);
			}
		}
	}

	private void ShowGridAttri()
	{
	}

	private void ShowEquipedItem()
	{
		if (!(CurNpc == null) && curNpc.m_Entity != null)
		{
			NpcEntity entity = curNpc.m_Entity;
			m_equipItemList.Clear();
			for (int i = 0; i <= 11; i++)
			{
				EquipedItemData equipedItemData = new EquipedItemData();
				Item item = entity.m_itemStorage.GetItem(i);
				equipedItemData.guid = WorldManager.Instance.m_PlayerEntity.guid;
				equipedItemData.item = item;
				m_equipItemList.Add(equipedItemData);
			}
			gridEquip.AutoSelect = false;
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

	public void OnClickScreen()
	{
		CloseSpellTip();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPC_CHARACTER;
	}

	public void OnClickClose()
	{
		CloseSpellTip();
		Form.SafeClose(FormType.FORM_TYPE_NPC_CHARACTER);
	}
}
