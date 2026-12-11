using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NpcAttributeNodeNew : NpcBaseNode
{
	[SerializeField]
	private Toggle[] togs_Attri1;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attri1;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attri2;

	[SerializeField]
	private GameObject[] gos_Title;

	[SerializeField]
	private TextMeshProUGUI[] txt_SpellDes;

	[SerializeField]
	private UIItemGrid grid_Spell;

	[SerializeField]
	private UIItemGrid grid_AoYi;

	[SerializeField]
	private Image img_Selected;

	[SerializeField]
	private TextMeshProUGUI txt_Selected;

	[SerializeField]
	private GameObject[] go_NoSpell;

	[SerializeField]
	private GameObject[] go_Detail;

	private AttriManager npc_Attr;

	private SpellManager npc_Spell;

	private static AttriType[] SHOWATTR = new AttriType[5]
	{
		AttriType.Yin,
		AttriType.Yang,
		AttriType.Gang,
		AttriType.Rou,
		AttriType.Du
	};

	private void Awake()
	{
		for (int i = 0; i < togs_Attri1.Length; i++)
		{
			togs_Attri1[i].onValueChanged.AddListener(OnChooseAttri);
		}
	}

	private void Update()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		List<RaycastResult> list = new List<RaycastResult>();
		SpellItemSlotNew spellItemSlotNew = null;
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(pointerEventData, list);
			foreach (RaycastResult item in list)
			{
				spellItemSlotNew = item.gameObject.GetComponent<SpellItemSlotNew>();
				if (spellItemSlotNew != null)
				{
					break;
				}
			}
		}
		if (spellItemSlotNew != null && spellItemSlotNew.itemData != null)
		{
			(HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView).SuspendSmallTip(spellItemSlotNew.GetComponent<RectTransform>(), SpellPrototype.GetNameStr(spellItemSlotNew.itemData.spellId, mbUseQualityColor: true, mbShowSpellJingJie: true), SpellPrototype.GetDescStr(spellItemSlotNew.itemData.spellId));
		}
		else
		{
			(HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView).SuspendSmallTip(null);
		}
	}

	private void OnChooseAttri(bool arg0)
	{
		if (npc_Attr == null)
		{
			npc_Attr = base._NpcEntity.m_AttriManager;
		}
		if (npc_Spell == null)
		{
			npc_Spell = base._NpcEntity.m_SpellManager;
		}
		int[] array = null;
		for (int i = 0; i < togs_Attri1.Length; i++)
		{
			if (togs_Attri1[i].isOn)
			{
				switch (i)
				{
				case 0:
					array = InstantiateView.GetAttris(0, 2);
					break;
				case 1:
					array = InstantiateView.GetAttris(1, 0);
					break;
				case 2:
					array = InstantiateView.GetAttris(1, 1);
					break;
				case 3:
					array = InstantiateView.GetAttris(1, 2);
					break;
				case 4:
					array = new int[6] { 74, 75, 24, 25, 26, 27 };
					break;
				}
				break;
			}
		}
		if (array == null)
		{
			return;
		}
		for (int j = 0; j < txts_Attri1.Length; j++)
		{
			if (j < array.Length)
			{
				txts_Attri1[j].SetLocalText($"{LocalStringArray.m_AttrName[array[j]]}：{npc_Attr.GetAttriResult((AttriType)array[j]).ToString()}");
			}
			txts_Attri1[j].transform.parent.gameObject.SetActive(j < array.Length);
		}
	}

	protected override void Show()
	{
		base.Show();
		if (npc_Attr == null)
		{
			npc_Attr = base._NpcEntity.m_AttriManager;
		}
		if (npc_Spell == null)
		{
			npc_Spell = base._NpcEntity.m_SpellManager;
		}
		togs_Attri1[0].onValueChanged.Invoke(arg0: true);
		for (int i = 0; i < SHOWATTR.Length; i++)
		{
			txts_Attri2[i].SetLocalText(npc_Attr.GetAttriResult(SHOWATTR[i]).ToString());
		}
		ShowNpcSpell();
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
	}

	public void ShowNpcSpell()
	{
		List<UIItemData> list = new List<UIItemData>();
		for (TAOLU_TYPE tAOLU_TYPE = TAOLU_TYPE.TAOLU_JIAN; tAOLU_TYPE < TAOLU_TYPE.TAOLU_ANQI; tAOLU_TYPE++)
		{
			List<long> equipSpell = npc_Spell.GetEquipSpell(SpellType.ST_ZHAOSHI, tAOLU_TYPE);
			for (int i = 0; i < equipSpell.Count; i++)
			{
				SpellItemDataNew spellItemDataNew = new SpellItemDataNew();
				spellItemDataNew.taoluType = tAOLU_TYPE;
				spellItemDataNew.spellType = SpellType.ST_ZHAOSHI;
				spellItemDataNew.spellId = equipSpell[i];
				spellItemDataNew.guid = base._NpcEntity.guid;
				list.Add(spellItemDataNew);
			}
		}
		grid_Spell.AutoSelect = true;
		grid_Spell.DataProvider = list;
		go_NoSpell[0].SetActive(list.Count <= 0);
		list = new List<UIItemData>();
		for (TAOLU_TYPE tAOLU_TYPE2 = TAOLU_TYPE.TAOLU_JIAN; tAOLU_TYPE2 < TAOLU_TYPE.TAOLU_ANQI; tAOLU_TYPE2++)
		{
			List<long> equipSpell2 = npc_Spell.GetEquipSpell(SpellType.ST_AOYI, tAOLU_TYPE2);
			for (int j = 0; j < equipSpell2.Count; j++)
			{
				SpellItemDataNew spellItemDataNew2 = new SpellItemDataNew();
				spellItemDataNew2.taoluType = tAOLU_TYPE2;
				spellItemDataNew2.spellType = SpellType.ST_AOYI;
				spellItemDataNew2.spellId = equipSpell2[j];
				spellItemDataNew2.guid = base._NpcEntity.guid;
				list.Add(spellItemDataNew2);
			}
		}
		grid_AoYi.AutoSelect = true;
		grid_AoYi.DataProvider = list;
		go_NoSpell[1].SetActive(list.Count <= 0);
		list = new List<UIItemData>();
		for (TAOLU_TYPE tAOLU_TYPE3 = TAOLU_TYPE.TAOLU_JIAN; tAOLU_TYPE3 < TAOLU_TYPE.TAOLU_ANQI; tAOLU_TYPE3++)
		{
			List<long> equipSpell3 = npc_Spell.GetEquipSpell(SpellType.ST_GONGTI, tAOLU_TYPE3);
			for (int k = 0; k < equipSpell3.Count; k++)
			{
				SpellItemDataNew spellItemDataNew3 = new SpellItemDataNew();
				spellItemDataNew3.taoluType = tAOLU_TYPE3;
				spellItemDataNew3.spellType = SpellType.ST_GONGTI;
				spellItemDataNew3.spellId = equipSpell3[k];
				spellItemDataNew3.guid = base._NpcEntity.guid;
				list.Add(spellItemDataNew3);
			}
		}
		go_NoSpell[2].SetActive(list.Count <= 0);
		for (int l = 0; l < go_Detail.Length; l++)
		{
			go_Detail[l].SetActive(list.Count > 0);
		}
		if (list.Count <= 0)
		{
			return;
		}
		SpellItemDataNew spellItemDataNew4 = list[0] as SpellItemDataNew;
		List<long> equipSpell4 = npc_Spell.GetEquipSpell(spellItemDataNew4.spellType, spellItemDataNew4.taoluType);
		SpellPrototype spellPrototype = null;
		if (equipSpell4.Count > 0)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(equipSpell4[0]);
			if (spellPrototype != null)
			{
				img_Selected.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
				txt_Selected.SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id, mbUseQualityColor: true, mbShowSpellJingJie: true));
			}
		}
		gos_Title[0].SetActive(spellPrototype != null);
		if (spellPrototype == null)
		{
			return;
		}
		List<UIItemData> list2 = new List<UIItemData>();
		List<MiJi_node> classifyNodeList = MiJi_graph.GetClassifyNodeList(base._NpcEntity.guid, spellPrototype.id);
		foreach (MiJi_node item in classifyNodeList)
		{
			if (item.type != 5)
			{
				continue;
			}
			SimpleItemData simpleItemData = new SimpleItemData();
			if (!base._NpcEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.id))
			{
				continue;
			}
			List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
			if (spellEffectIdList.Count == 1)
			{
				if (SpellEffect.GetInfoById(spellEffectIdList[0]) != null)
				{
					simpleItemData.textStr = SpellEffect.GetNameStr(spellEffectIdList[0]) + ":" + SpellEffect.GetDescStr(spellEffectIdList[0]);
					simpleItemData.mbMiJiActive = true;
					list2.Add(simpleItemData);
				}
			}
			else if (spellEffectIdList.Count > 1 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item.id);
			}
		}
		List<UIItemData> list3 = new List<UIItemData>();
		foreach (MiJi_node item2 in classifyNodeList)
		{
			if (item2.type != 5)
			{
				continue;
			}
			SimpleItemData simpleItemData2 = new SimpleItemData();
			List<int> spellEffectIdList2 = MiJi_node.GetSpellEffectIdList(item2.id, MiJiBuffType.TiaoXi);
			if (spellEffectIdList2.Count == 1)
			{
				if (SpellEffect.GetInfoById(spellEffectIdList2[0]) != null)
				{
					simpleItemData2.textStr = Tools.NumberToChinese(list3.Count + 1) + LocalString.seg;
					if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.id))
					{
						simpleItemData2.valueStr = SpellEffect.GetDescStr(spellEffectIdList2[0]);
					}
					else
					{
						simpleItemData2.valueStr = $"<color=#141313>{SpellEffect.GetDescStr(spellEffectIdList2[0])}</color>";
					}
					list3.Add(simpleItemData2);
				}
			}
			else if (spellEffectIdList2.Count > 1 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item2.id);
			}
		}
		for (int m = 0; m < txt_SpellDes.Length; m++)
		{
			txt_SpellDes[m].SetLocalText(string.Empty);
		}
		for (int n = 0; n < list3.Count; n++)
		{
			SimpleItemData simpleItemData3 = list3[n] as SimpleItemData;
			if (n < list3.Count - 1)
			{
				txt_SpellDes[0].SetLocalText($"{simpleItemData3.textStr}：{simpleItemData3.valueStr}\n");
			}
			else
			{
				txt_SpellDes[0].SetLocalText($"{simpleItemData3.textStr}：{simpleItemData3.valueStr}");
			}
		}
		for (int num = 0; num < list2.Count; num++)
		{
			SimpleItemData simpleItemData4 = list2[num] as SimpleItemData;
			if (num < list2.Count - 1)
			{
				txt_SpellDes[1].SetLocalText($"{simpleItemData4.valueStr}\n");
			}
			else
			{
				txt_SpellDes[1].SetLocalText($"{simpleItemData4.valueStr}");
			}
		}
		if (list2.Count <= 0)
		{
			txt_SpellDes[1].SetLocalText(LocalString.WU);
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellPrototype.xinfaSpell);
		if (spellProtype != null)
		{
			gos_Title[2].SetActive(value: true);
			txt_SpellDes[2].SetLocalText(SpellPrototype.GetDescStr(spellProtype.id));
		}
		else
		{
			gos_Title[2].SetActive(value: false);
		}
	}
}
