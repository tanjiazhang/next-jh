using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiSpellPassiveView : MonoBehaviour
{
	public Image iconQualitybg;

	public Image iconQuality;

	public Image icon;

	public Image iconPianXiang;

	public TextMeshProUGUI spellName;

	public TextMeshProUGUI spellDesc;

	public TextMeshProUGUI effectName;

	public TextMeshProUGUI effectDesc;

	public UIItemGrid effectGrid;

	public UIItemGrid grid_conditionJingmai;

	public GameObject gbTip;

	public TextMeshProUGUI ganwuCost;

	public Button btnLingWu;

	public GameObject gb_yilingwu;

	public MiJiPage curMiJiPage;

	public SpellPrototype spellPrototype;

	private NpcEntity m_Entity;

	public void OnOpen(MiJiPage mijiPage)
	{
		if (mijiPage == null)
		{
			return;
		}
		curMiJiPage = mijiPage;
		long misvalue = mijiPage.misvalue;
		spellPrototype = SpellPrototype.GetSpellProtype(misvalue);
		if (spellPrototype == null)
		{
			return;
		}
		if (LearnViewNew.Instance.isShowNpc)
		{
			m_Entity = LearnViewNew.Instance.npcEntity;
		}
		else
		{
			m_Entity = WorldManager.Instance.m_PlayerEntity;
		}
		iconQualitybg.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "quality_" + spellPrototype.m_QianLi + "_bg");
		iconQuality.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "quality_" + spellPrototype.m_QianLi);
		icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
		iconPianXiang.SetActivate(active: true);
		switch ((PIANXIANG_STATE)spellPrototype.pianxiang)
		{
		case PIANXIANG_STATE.PV_NULL:
			iconPianXiang.SetActivate(active: false);
			break;
		case PIANXIANG_STATE.PV_YANG:
			iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
			break;
		case PIANXIANG_STATE.PV_YIN:
			iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
			break;
		case PIANXIANG_STATE.PV_ROU:
			iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
			break;
		case PIANXIANG_STATE.PV_GANG:
			iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
			break;
		case PIANXIANG_STATE.PV_DU:
			iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
			break;
		}
		spellName.SetLocalText(SpellPrototype.GetNameStr(misvalue, mbUseQualityColor: false));
		spellDesc.SetLocalText(SpellPrototype.GetDescStr(misvalue));
		List<UIItemData> list = new List<UIItemData>();
		int i;
		for (i = 0; i < spellPrototype.effectValue.Length; i++)
		{
			if (SpellEffect.GetInfoById(spellPrototype.effectValue[i]) != null && !list.Exists((UIItemData p) => p is SimpleItemDataNew && (p as SimpleItemDataNew).id == spellPrototype.effectValue[i]))
			{
				SimpleItemDataNew simpleItemDataNew = new SimpleItemDataNew();
				simpleItemDataNew.textStr = SpellEffect.GetNameStr(spellPrototype.effectValue[i]);
				simpleItemDataNew.valueStr = SpellEffect.GetDescStr(spellPrototype.effectValue[i]);
				simpleItemDataNew.id = spellPrototype.effectValue[i];
				if (!string.IsNullOrEmpty(simpleItemDataNew.valueStr))
				{
					list.Add(simpleItemDataNew);
				}
			}
		}
		effectGrid.DataProvider = list;
		StartCoroutine(ForceLayour());
		ganwuCost.SetLocalText(LocalString.costganwu2, spellPrototype.needGanWu.ToString());
		OnRefresh();
	}

	private IEnumerator ForceLayour()
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(effectGrid.transform as RectTransform);
		for (int i = 0; i < effectGrid.transform.childCount; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(effectGrid.transform.GetChild(i) as RectTransform);
		}
	}

	public void OnRefresh()
	{
		if (spellPrototype == null)
		{
			return;
		}
		bool flag = true;
		gbTip.SetActive(MiJiPage.IsVirtualMiJiPage(curMiJiPage.id));
		grid_conditionJingmai.gameObject.SetActive(value: true);
		List<UIItemData> list = new List<UIItemData>();
		if (!MiJiPage.IsVirtualMiJiPage(curMiJiPage.id))
		{
			if (spellPrototype.condJingmai != 0)
			{
				MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData = new MiJiSpellPassiveConditionItemData();
				miJiSpellPassiveConditionItemData.value = spellPrototype.condJingmai;
				miJiSpellPassiveConditionItemData.activeCondType = ActiveCondType.JingMai;
				list.Add(miJiSpellPassiveConditionItemData);
				if (flag && m_Entity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count < spellPrototype.condJingmai)
				{
					flag = false;
				}
			}
			if (Tools.IsStrAvailable(spellPrototype.condJingMaiNode))
			{
				string[] array = spellPrototype.condJingMaiNode.Split('&');
				if (array.Length >= 2)
				{
					string[] array2 = array[1].Split(';');
					for (int i = 0; i < array2.Length; i++)
					{
						int num = int.Parse(array2[i].Split('|')[1]);
						MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData2 = new MiJiSpellPassiveConditionItemData();
						miJiSpellPassiveConditionItemData2.value = num;
						miJiSpellPassiveConditionItemData2.activeCondType = ActiveCondType.JingMaiNode;
						list.Add(miJiSpellPassiveConditionItemData2);
						if (flag && !m_Entity.m_JingMaiGraphMgr.IsNodeActive(num))
						{
							flag = false;
						}
					}
				}
			}
			if (spellPrototype.condWuZang != 0)
			{
				MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData3 = new MiJiSpellPassiveConditionItemData();
				miJiSpellPassiveConditionItemData3.value = spellPrototype.condWuZang;
				miJiSpellPassiveConditionItemData3.activeCondType = ActiveCondType.WuZang;
				list.Add(miJiSpellPassiveConditionItemData3);
				if (flag && m_Entity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count < spellPrototype.condWuZang)
				{
					flag = false;
				}
			}
			if (Tools.IsStrAvailable(spellPrototype.condNeedItem))
			{
				string[] array3 = spellPrototype.condNeedItem.Split('|');
				if (array3.Length == 2)
				{
					MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData4 = new MiJiSpellPassiveConditionItemData();
					miJiSpellPassiveConditionItemData4.id = int.Parse(array3[0]);
					miJiSpellPassiveConditionItemData4.value = int.Parse(array3[1]);
					miJiSpellPassiveConditionItemData4.activeCondType = ActiveCondType.Item;
					list.Add(miJiSpellPassiveConditionItemData4);
					if (flag && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJiSpellPassiveConditionItemData4.id) < miJiSpellPassiveConditionItemData4.value)
					{
						flag = false;
					}
				}
			}
			if (Tools.IsStrAvailable(spellPrototype.condNeedAttri))
			{
				string[] array4 = spellPrototype.condNeedAttri.Split(';');
				for (int j = 0; j < array4.Length; j++)
				{
					string[] array5 = array4[j].Split('|');
					if (array5.Length == 2)
					{
						MiJiSpellPassiveConditionItemData miJiSpellPassiveConditionItemData5 = new MiJiSpellPassiveConditionItemData();
						miJiSpellPassiveConditionItemData5.id = int.Parse(array5[0]);
						miJiSpellPassiveConditionItemData5.value = int.Parse(array5[1]);
						miJiSpellPassiveConditionItemData5.activeCondType = ActiveCondType.Attri;
						list.Add(miJiSpellPassiveConditionItemData5);
						if (flag && m_Entity.m_AttriManager.GetAttriResult((AttriType)miJiSpellPassiveConditionItemData5.id) < miJiSpellPassiveConditionItemData5.value)
						{
							flag = false;
						}
					}
				}
			}
			if (flag && WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu) < spellPrototype.needGanWu)
			{
				flag = false;
			}
		}
		grid_conditionJingmai.DataProvider = list;
		bool flag2 = m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id);
		ganwuCost.gameObject.SetActive(!flag2);
		btnLingWu.gameObject.SetActive(!flag2);
		grid_conditionJingmai.transform.parent.SetActivate(!flag2);
		gb_yilingwu.gameObject.SetActive(flag2);
		if (!flag2)
		{
			btnLingWu.interactable = flag;
		}
	}

	public void OnClickLingWu()
	{
		if (spellPrototype != null)
		{
			m_Entity.m_SpellManager.LearnSpell(spellPrototype.id);
			btnLingWu.gameObject.SetActive(value: false);
			gb_yilingwu.gameObject.SetActive(value: true);
			ganwuCost.gameObject.SetActive(value: false);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.GanWu, -spellPrototype.needGanWu, mbShowMsg: false);
		}
	}
}
