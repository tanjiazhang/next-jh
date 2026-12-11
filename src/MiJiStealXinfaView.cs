using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiStealXinfaView : MonoBehaviour
{
	public Image iconQualitybg;

	public Image iconQuality;

	public Image icon;

	public Image iconPianXiang;

	public TextMeshProUGUI spellName;

	public TextMeshProUGUI spellDesc;

	public UIItemGrid gridXinfaAttri;

	public UIItemGrid gridEffectXinfa;

	public UIItemGrid gridTipXinfa;

	public UIItemGrid gridTiaoXi;

	public GameObject gbYunDong;

	public TextMeshProUGUI descYunDong;

	public TextMeshProUGUI xinfa_lingwuDesc;

	public Button xinfa_btnLingWu;

	public GameObject xinfa_gb_yilingwu;

	public TextMeshProUGUI xinfa_progressText;

	private TextMeshProUGUI lingwuDesc;

	private Button btnLingWu;

	private GameObject gb_yilingwu;

	private TextMeshProUGUI progressText;

	public MiJiPage curMiJiPage;

	public SpellPrototype spellPrototype;

	public void OnOpen(MiJiPage mijiPage)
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
			lingwuDesc = xinfa_lingwuDesc;
			btnLingWu = xinfa_btnLingWu;
			gb_yilingwu = xinfa_gb_yilingwu;
			progressText = xinfa_progressText;
			gridXinfaAttri.gameObject.SetActive(value: true);
			List<NodeAttriItemData> attri = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetAttri(spellPrototype.id);
			gridXinfaAttri.DataProvider = GetItemAttrDatas(attri);
			OnRefresh();
		}
	}

	public void OnRefresh()
	{
		if (spellPrototype != null)
		{
			bool flag = WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(spellPrototype.id);
			btnLingWu.gameObject.SetActive(!flag);
			gb_yilingwu.gameObject.SetActive(flag);
			if (!flag)
			{
				btnLingWu.interactable = true;
			}
		}
	}

	public void OnClickLingWu()
	{
		if (spellPrototype != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(spellPrototype.id);
			btnLingWu.gameObject.SetActive(value: false);
			gb_yilingwu.gameObject.SetActive(value: true);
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
				if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeGroupActive(item.nodeGroupId))
				{
					num++;
				}
			}
		}
		progressText.SetLocalText(num + "/" + num2);
	}

	public void OnRefresh(MiJiPage tempMiJiPage, SpellPrototype _spellPrototype)
	{
		ShowProgress(tempMiJiPage);
		if (_spellPrototype == null)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		List<UIItemData> list2 = new List<UIItemData>();
		List<MiJi_node> classifyNodeList = MiJi_graph.GetClassifyNodeList(WorldManager.Instance.m_PlayerEntity.guid, _spellPrototype.id);
		foreach (MiJi_node item in classifyNodeList)
		{
			if (item.type != 5)
			{
				continue;
			}
			SimpleItemData simpleItemData = new SimpleItemData();
			if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.id))
			{
				List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
				if (spellEffectIdList.Count == 1)
				{
					if (SpellEffect.GetInfoById(spellEffectIdList[0]) != null)
					{
						simpleItemData.textStr = SpellEffect.GetNameStr(spellEffectIdList[0]) + "   " + SpellEffect.GetDescStr(spellEffectIdList[0]);
						simpleItemData.mbMiJiActive = true;
						list.Add(simpleItemData);
					}
				}
				else if (spellEffectIdList.Count > 1 && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item.id);
				}
				continue;
			}
			List<int> spellEffectIdList2 = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TeJi);
			if (spellEffectIdList2.Count == 1)
			{
				if (SpellEffect.GetInfoById(spellEffectIdList2[0]) != null)
				{
					simpleItemData.mbMiJiActive = false;
					simpleItemData.textStr = string.Format(LocalString.chongji, MiJi_node.GetNameStr(item.id));
					list2.Add(simpleItemData);
				}
			}
			else if (spellEffectIdList2.Count > 1 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item.id);
			}
		}
		if (tempMiJiPage.type != 6)
		{
			return;
		}
		gridEffectXinfa.gameObject.SetActive(list.Count > 0);
		gridEffectXinfa.DataProvider = list;
		gridTipXinfa.DataProvider = list2;
		List<UIItemData> list3 = new List<UIItemData>();
		foreach (MiJi_node item2 in classifyNodeList)
		{
			if (item2.type != 5)
			{
				continue;
			}
			SimpleItemData simpleItemData2 = new SimpleItemData();
			List<int> spellEffectIdList3 = MiJi_node.GetSpellEffectIdList(item2.id, MiJiBuffType.TiaoXi);
			if (spellEffectIdList3.Count == 1)
			{
				if (SpellEffect.GetInfoById(spellEffectIdList3[0]) != null)
				{
					simpleItemData2.textStr = Tools.NumberToChinese(list3.Count + 1) + LocalString.seg;
					if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.id))
					{
						simpleItemData2.valueStr = SpellEffect.GetDescStr(spellEffectIdList3[0]);
					}
					else
					{
						simpleItemData2.valueStr = SpellEffect.GetDescStr(spellEffectIdList3[0]);
						simpleItemData2.alpha = 170;
					}
					list3.Add(simpleItemData2);
				}
			}
			else if (spellEffectIdList3.Count > 1 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item2.id);
			}
		}
		gridTiaoXi.DataProvider = list3;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(_spellPrototype.xinfaSpell);
		if (spellProtype != null)
		{
			gbYunDong.SetActive(value: true);
			descYunDong.SetLocalText(SpellPrototype.GetDescStr(spellProtype.id));
		}
		else
		{
			gbYunDong.SetActive(value: false);
		}
	}
}
