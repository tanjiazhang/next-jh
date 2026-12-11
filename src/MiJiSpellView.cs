using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiSpellView : MonoBehaviour
{
	public GraphNodeView m_GraphNodeView;

	public Image iconQualitybg;

	public Image iconQuality;

	public Image icon;

	public Image iconPianXiang;

	public TextMeshProUGUI spellName;

	public TextMeshProUGUI spellDesc;

	public GameObject gbSpell;

	public GameObject gbwaigong;

	public GameObject gbneigong;

	public GameObject gbcd;

	public GameObject gbrange;

	public TextMeshProUGUI waigongValue;

	public TextMeshProUGUI neigongValue;

	public TextMeshProUGUI cdValue;

	public TextMeshProUGUI rangeValue;

	public UIItemGrid gridEffectSpell;

	public UIItemGrid gridTipSpell;

	public GameObject gbXinfa;

	public UIItemGrid gridXinfaAttri;

	public UIItemGrid gridEffectXinfa;

	public UIItemGrid gridTipXinfa;

	public UIItemGrid gridTiaoXi;

	public GameObject gbYunDong;

	public TextMeshProUGUI descYunDong;

	public TextMeshProUGUI spell_progressText;

	public TextMeshProUGUI xinfa_progressText;

	private TextMeshProUGUI progressText;

	public MiJiPage curMiJiPage;

	public SpellPrototype spellPrototype;

	private NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	public void OnOpen(MiJiPage mijiPage, bool isFromNpc = false)
	{
		if (mijiPage == null)
		{
			return;
		}
		curMiJiPage = mijiPage;
		long misvalue = mijiPage.misvalue;
		spellPrototype = SpellPrototype.GetSpellProtype(misvalue);
		if (spellPrototype != null)
		{
			gbSpell.SetActive(value: false);
			gbXinfa.SetActive(value: false);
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
			switch ((MiJiPageType)curMiJiPage.type)
			{
			case MiJiPageType.PT_Spell:
			{
				progressText = spell_progressText;
				gbSpell.SetActive(value: true);
				gbwaigong.SetActive(value: true);
				gbneigong.SetActive(value: true);
				gbcd.SetActive(value: true);
				gbrange.SetActive(value: true);
				gridXinfaAttri.gameObject.SetActive(value: false);
				int waiGongWeiLi = 0;
				int neiGongWeiLi = 0;
				SpellPrototype.GetNeiGongWaiGongWeiLi(misvalue, ref waiGongWeiLi, ref neiGongWeiLi);
				waigongValue.SetLocalText(waiGongWeiLi.ToString());
				neigongValue.SetLocalText(neiGongWeiLi.ToString());
				cdValue.SetLocalText((float)(spellPrototype.GetCoolDown(PlayerController.Instance) / 100) / 10f + LocalString.second);
				rangeValue.SetLocalText(SpellPrototype.GetRangeDescStr(misvalue));
				break;
			}
			case MiJiPageType.PT_SpellXinfa:
			{
				progressText = xinfa_progressText;
				gbXinfa.SetActive(value: true);
				gbwaigong.SetActive(value: false);
				gbneigong.SetActive(value: false);
				gbcd.SetActive(value: false);
				gbrange.SetActive(value: false);
				gridXinfaAttri.gameObject.SetActive(value: true);
				List<NodeAttriItemData> attri = m_Entity.m_MiJiMgr.m_graphMgr.GetAttri(spellPrototype.id);
				gridXinfaAttri.DataProvider = GetItemAttrDatas(attri);
				break;
			}
			}
			if (LearnViewNew.Instance.isShowNpc)
			{
				OnRefresh(curMiJiPage, spellPrototype, isFromNpc);
			}
			else
			{
				OnRefresh(curMiJiPage, spellPrototype, isFromNpc);
			}
		}
	}

	public void OnClickLingWu()
	{
		if (spellPrototype != null)
		{
			m_Entity.m_SpellManager.LearnSpell(spellPrototype.id);
			MPEventArgs e = new MPEventArgs(MPETypes.MJ_REFRESH_RIGHTNEXT);
			e.Params.Add((int)m_GraphNodeView.curNodePageNameType);
			e.Params.Add((int)m_GraphNodeView.targerNodeInfoPageNameType);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	private List<UIItemData> GetItemAttrDatas(List<NodeAttriItemData> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (NodeAttriItemData JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	private void ShowProgress(MiJiPage tempMiJiPage)
	{
		int num = 0;
		int num2 = 0;
		long misvalue = tempMiJiPage.misvalue;
		if (MiJi_graph.allNodeInfoDic.ContainsKey(misvalue))
		{
			num2 = MiJi_graph.allNodeInfoDic[misvalue].Count;
			new List<UIItemData>();
			foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[misvalue])
			{
				if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeGroupActive(item.nodeGroupId))
				{
					num++;
				}
			}
		}
		switch ((MiJiPageType)tempMiJiPage.type)
		{
		case MiJiPageType.PT_Spell:
			progressText = spell_progressText;
			break;
		case MiJiPageType.PT_SpellXinfa:
			progressText = xinfa_progressText;
			break;
		}
		progressText.SetLocalText(num + "/" + num2);
	}

	public void OnRefresh(MiJiPage tempMiJiPage, SpellPrototype _spellPrototype, bool isFromNpc = false)
	{
		if (_spellPrototype == null)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = new List<UIItemData>();
		List<MiJi_node> classifyNodeList = MiJi_graph.GetClassifyNodeList(m_Entity.guid, _spellPrototype.id);
		if (isFromNpc)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(_spellPrototype.xinfaSpell);
			if (spellProtype != null)
			{
				long[] effectValue = spellProtype.effectValue;
				foreach (long num in effectValue)
				{
					SpellEffect infoById = SpellEffect.GetInfoById(num);
					if (infoById != null && Tools.IsStrAvailable(infoById.bufficon))
					{
						SimpleItemData simpleItemData = new SimpleItemData();
						SpellEffect infoById2 = SpellEffect.GetInfoById(num);
						simpleItemData.textStr = SpellEffect.GetNameStr(num) + "   " + SpellEffect.GetDescStr(num);
						simpleItemData.valueStr = SpellEffect.GetNameStr(num, mbUseQualityColor: false);
						simpleItemData.mbMiJiActive = true;
						simpleItemData.mbMiJiBuffActiveSelf = infoById2.effectTargetType == 0;
						list.Add(simpleItemData);
					}
				}
				progressText.SetLocalText(list.Count + "/" + list.Count);
			}
			else
			{
				long[] effectValue = _spellPrototype.effectValue;
				foreach (long num2 in effectValue)
				{
					SpellEffect infoById3 = SpellEffect.GetInfoById(num2);
					if (infoById3 != null && Tools.IsStrAvailable(infoById3.bufficon))
					{
						SimpleItemData simpleItemData2 = new SimpleItemData();
						SpellEffect infoById4 = SpellEffect.GetInfoById(num2);
						simpleItemData2.textStr = SpellEffect.GetNameStr(num2) + "   " + SpellEffect.GetDescStr(num2);
						simpleItemData2.valueStr = SpellEffect.GetNameStr(num2, mbUseQualityColor: false);
						simpleItemData2.mbMiJiActive = true;
						simpleItemData2.mbMiJiBuffActiveSelf = infoById4.effectTargetType == 0;
						list.Add(simpleItemData2);
					}
				}
				progressText.SetLocalText(list.Count + "/" + list.Count);
			}
		}
		else
		{
			ShowProgress(tempMiJiPage);
			foreach (MiJi_node item in classifyNodeList)
			{
				if (item.type != 5)
				{
					continue;
				}
				SimpleItemData simpleItemData3 = new SimpleItemData();
				if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.id))
				{
					List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
					if (spellEffectIdList.Count >= 1)
					{
						SpellEffect infoById5 = SpellEffect.GetInfoById(spellEffectIdList[0]);
						if (infoById5 != null)
						{
							simpleItemData3.textStr = SpellEffect.GetNameStr(spellEffectIdList[0]) + "   " + SpellEffect.GetDescStr(spellEffectIdList[0]);
							simpleItemData3.valueStr = SpellEffect.GetNameStr(spellEffectIdList[0], mbUseQualityColor: false);
							simpleItemData3.mbMiJiActive = true;
							simpleItemData3.mbMiJiBuffActiveSelf = infoById5.effectTargetType == 0;
							list.Add(simpleItemData3);
						}
					}
				}
				else
				{
					List<int> spellEffectIdList2 = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
					if (spellEffectIdList2.Count >= 1 && SpellEffect.GetInfoById(spellEffectIdList2[0]) != null)
					{
						simpleItemData3.mbMiJiActive = false;
						simpleItemData3.textStr = string.Format(LocalString.chongji, MiJi_node.GetNameStr(item.id));
						simpleItemData3.valueStr = "";
						list2.Add(simpleItemData3);
					}
				}
			}
		}
		switch ((MiJiPageType)tempMiJiPage.type)
		{
		case MiJiPageType.PT_Spell:
		case MiJiPageType.PT_GraphNodeSpell:
			gridEffectSpell.gameObject.SetActive(list.Count > 0);
			gridEffectSpell.DataProvider = list;
			gridTipSpell.DataProvider = list2;
			break;
		case MiJiPageType.PT_SpellXinfa:
		case MiJiPageType.PT_GraphNodeSpellXinfa:
		{
			gridEffectXinfa.gameObject.SetActive(list.Count > 0);
			gridEffectXinfa.DataProvider = list;
			gridTipXinfa.DataProvider = list2;
			List<UIItemData> list3 = new List<UIItemData>();
			if (isFromNpc)
			{
				long[] effectValue = spellPrototype.effectValue;
				foreach (long num3 in effectValue)
				{
					SimpleItemData simpleItemData4 = new SimpleItemData();
					if (SpellEffect.GetInfoById(num3) != null)
					{
						simpleItemData4.textStr = string.Format(LocalString.duan, Tools.NumberToChinese(list3.Count + 1));
						simpleItemData4.valueStr = SpellEffect.GetDescStr(num3);
						list3.Add(simpleItemData4);
					}
				}
			}
			else
			{
				foreach (MiJi_node item2 in classifyNodeList)
				{
					if (item2.type != 5)
					{
						continue;
					}
					SimpleItemData simpleItemData5 = new SimpleItemData();
					List<int> spellEffectIdList3 = MiJi_node.GetSpellEffectIdList(item2.id, MiJiBuffType.TiaoXi);
					if (spellEffectIdList3.Count >= 1 && SpellEffect.GetInfoById(spellEffectIdList3[0]) != null)
					{
						simpleItemData5.textStr = string.Format(LocalString.duan, Tools.NumberToChinese(list3.Count + 1));
						if (m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.id))
						{
							simpleItemData5.valueStr = SpellEffect.GetDescStr(spellEffectIdList3[0]);
						}
						else
						{
							simpleItemData5.valueStr = SpellEffect.GetDescStr(spellEffectIdList3[0]);
							simpleItemData5.alpha = 170;
						}
						list3.Add(simpleItemData5);
					}
				}
			}
			gridTiaoXi.DataProvider = list3;
			SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(_spellPrototype.xinfaSpell);
			if (spellProtype2 != null)
			{
				gbYunDong.SetActive(value: true);
				descYunDong.SetLocalText(SpellPrototype.GetDescStr(spellProtype2.id));
			}
			else
			{
				gbYunDong.SetActive(value: false);
			}
			break;
		}
		}
	}
}
