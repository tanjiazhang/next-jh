using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpellHoverTipMain : MonoBehaviour
{
	public Image spellIcon;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI neigongValue;

	public TextMeshProUGUI waigongValue;

	public TextMeshProUGUI rangeValue;

	public TextMeshProUGUI costValue;

	public TextMeshProUGUI cdValue;

	public TextMeshProUGUI desc;

	public TextMeshProUGUI fujia;

	public UIItemGrid gridGongti;

	public UIItemGrid gridBuff;

	private long spellid;

	public UIItemGrid gridCiTiao;

	public XOtherTool gbYunDong;

	public GameObject buffTitle;

	public GameObject citiaoTitle;

	public Image spType;

	public Sprite[] sp_type;

	public RectTransform root;

	public Image pianxiangIcon;

	public RectTransform topPoint;

	public RectTransform Root2;

	public UIItemGrid gridCiTiao2;

	public GameObject citiaoTitle2;

	public Image spType2;

	public CanvasGroup canvasGroup;

	public RectTransform bottomPoint;

	public Button btn_Equip;

	public Image img_Lock;

	public Image img_Quality;

	public TextMeshProUGUI spellType;

	public RectTransform scrollview;

	public RectTransform content;

	public RectTransform arrow;

	private bool isEquip;

	private void Awake()
	{
		if (btn_Equip != null)
		{
			btn_Equip.onClick.AddListener(OnClickEquip);
		}
		if (scrollview != null)
		{
			scrollview.GetOrAddComponent<ScrollViewDebug>();
		}
	}

	private void OnClickEquip()
	{
		if (isEquip)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.EQUIP_SPELLFROMTIP);
			e.Params.Add(spellid);
			MPEventManager.Instance.AddNewEvent(e);
		}
		else
		{
			MPEventArgs e2 = new MPEventArgs(MPETypes.UNEQUIP_SPELLFROMTIP);
			e2.Params.Add(spellid);
			MPEventManager.Instance.AddNewEvent(e2);
		}
		Close();
		CommonTipView.Instance.CloseAllTips();
	}

	private bool IsLearnt(long spellid, long guid)
	{
		if (!(WorldManager.Instance.GetEntity(guid, mbFromUI: true) is NpcEntity npcEntity))
		{
			return false;
		}
		return npcEntity.m_SpellManager.IsLearntSpell(spellid);
	}

	private void RefreshScroll()
	{
		if (AppGame.Instance.m_MobileTest && !(scrollview == null) && !(content == null))
		{
			bool flag = scrollview.sizeDelta.y < content.sizeDelta.y;
			content.anchoredPosition = Vector2.zero;
			scrollview.GetComponent<ScrollRect>().vertical = flag;
			arrow.SetActivate(flag);
		}
	}

	public void SpellOnHoverByNpc(long spellid, long guid)
	{
		base.gameObject.SetActivate(active: true);
		btn_Equip.SetActivate(active: false);
		if (spellid <= 0)
		{
			Close();
		}
		else
		{
			if (this.spellid == spellid)
			{
				return;
			}
			this.spellid = spellid;
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellid);
			if (spellProtype == null)
			{
				Close();
				return;
			}
			pianxiangIcon.SetActivate(active: true);
			switch ((PIANXIANG_STATE)spellProtype.pianxiang)
			{
			case PIANXIANG_STATE.PV_NULL:
				pianxiangIcon.SetActivate(active: false);
				break;
			case PIANXIANG_STATE.PV_YANG:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
				break;
			case PIANXIANG_STATE.PV_YIN:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
				break;
			case PIANXIANG_STATE.PV_ROU:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
				break;
			case PIANXIANG_STATE.PV_GANG:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
				break;
			case PIANXIANG_STATE.PV_DU:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
				break;
			}
			spellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			nameText.SetLocalText(SpellPrototype.GetNameStr(spellProtype, mbUseQualityColor: true, mbShowSpellJingJie: true));
			if (AppGame.Instance.m_MobileTest)
			{
				string text = "";
				switch ((SpellType)spellProtype.spellType)
				{
				case SpellType.ST_ZHAOSHI:
					text = LocalString.zhaoshi;
					break;
				case SpellType.ST_AOYI:
					text = LocalString.beidong;
					break;
				case SpellType.ST_GONGTI:
					text = LocalString.xinfa;
					break;
				}
				spellType.SetLocalText(text);
				img_Quality.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "SkillQuality_" + spellProtype.m_Quality);
			}
			desc.SetLocalText(Stringlang.GetStr(spellProtype.desc));
			int waiGongWeiLi = 0;
			int neiGongWeiLi = 0;
			SpellPrototype.GetNeiGongWaiGongWeiLi(spellid, ref waiGongWeiLi, ref neiGongWeiLi);
			waigongValue.SetLocalText(waiGongWeiLi.ToString());
			neigongValue.SetLocalText(neiGongWeiLi.ToString());
			rangeValue.SetLocalText(SpellPrototype.GetRangeDescStr(spellid).ToString());
			costValue.SetLocalText(SpellPrototype.GetCost(spellid, guid).ToString());
			cdValue.SetLocalText((float)(spellProtype.GetCoolDown(PlayerController.Instance) / 100) / 10f + LocalString.second);
			gridGongti.SetActivate(active: false);
			gbYunDong.SetActivate(active: false);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
			List<UIItemData> list = new List<UIItemData>();
			switch ((SpellType)spellProtype.spellType)
			{
			case SpellType.ST_ZHAOSHI:
			case SpellType.ST_AOYI:
			{
				long[] effectValue = spellProtype.effectValue;
				foreach (long num in effectValue)
				{
					SpellEffect infoById3 = SpellEffect.GetInfoById(num);
					if (infoById3 != null && Tools.IsStrAvailable(infoById3.bufficon))
					{
						SpellTipBuffItemData spellTipBuffItemData2 = new SpellTipBuffItemData();
						spellTipBuffItemData2.buffId = num;
						list.Add(spellTipBuffItemData2);
					}
				}
				gridBuff.DataProvider = list;
				break;
			}
			case SpellType.ST_GONGTI:
			{
				gridGongti.SetActivate(active: true);
				List<UIItemData> list2 = new List<UIItemData>();
				for (int i = 0; i < SpellPrototype.xinfaEffectTiaoXiCount; i++)
				{
					SpellEffect infoById = SpellEffect.GetInfoById(spellProtype.effectValue[i]);
					if (infoById != null)
					{
						SimpleItemData simpleItemData = new SimpleItemData();
						if (list2.Count == 0)
						{
							simpleItemData.title = LocalString.tiaoxi;
						}
						simpleItemData.textStr = Tools.NumberToChinese(list2.Count + 1) + LocalString.seg;
						simpleItemData.valueStr = SpellEffect.GetDescStr(infoById.id);
						list2.Add(simpleItemData);
					}
				}
				gridGongti.AutoSelect = false;
				gridGongti.DataProvider = list2;
				SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(spellProtype.xinfaSpell);
				if (spellProtype2 != null)
				{
					gbYunDong.SetActivate(active: true);
					gbYunDong._Text.SetLocalText(LocalString.yungong);
					SpellEffect infoById2 = SpellEffect.GetInfoById(spellProtype2.effectValue[0]);
					if (infoById2 != null && Tools.IsStrAvailable(Stringlang.GetStr(infoById2.buffdescription)))
					{
						gbYunDong._TextOther.SetLocalText(Stringlang.GetStr(infoById2.buffdescription));
					}
					else
					{
						gbYunDong.SetActivate(active: false);
					}
				}
				else
				{
					gbYunDong.SetActivate(active: false);
				}
				foreach (MiJi_node classifyNode in MiJi_graph.GetClassifyNodeList(WorldManager.Instance.m_PlayerEntity.guid, spellid))
				{
					if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(classifyNode.id) && classifyNode.type == 5)
					{
						List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(classifyNode.id, MiJiBuffType.TeJi);
						if (spellEffectIdList.Count >= 1 && SpellEffect.GetInfoById(spellEffectIdList[0]) != null)
						{
							SpellTipBuffItemData spellTipBuffItemData = new SpellTipBuffItemData();
							spellTipBuffItemData.buffId = spellEffectIdList[0];
							list.Add(spellTipBuffItemData);
						}
					}
				}
				break;
			}
			}
			spType2.sprite = sp_type[spellProtype.spellType];
			spType.sprite = sp_type[spellProtype.spellType];
			buffTitle.SetActivate(list.Count != 0);
			gridBuff.AutoSelect = false;
			gridBuff.DataProvider = list;
			citiaoTitle.SetActivate(active: false);
			List<UIItemData> citiaoList = new List<UIItemData>();
			if (npcEntity != null && npcEntity.m_SpellManager != null)
			{
				VirtualSpell virtualSpell = null;
				foreach (VirtualSpell virtualSpell2 in npcEntity.m_SpellManager.virtualSpells)
				{
					if (virtualSpell2.spellId == spellid)
					{
						virtualSpell = virtualSpell2;
						break;
					}
				}
				if (virtualSpell != null)
				{
					citiaoList = GetItemAttrDatas(virtualSpell.m_WordEntryList_NOS);
				}
			}
			Root2.SetActivate(active: false);
			gridCiTiao.SetActivate(active: true);
			citiaoTitle.SetActivate(citiaoList.Count != 0);
			gridCiTiao.DataProvider = citiaoList;
			if (AppGame.Instance.m_MobileTest)
			{
				bool flag = IsLearnt(spellid, guid);
				img_Lock.SetActivate(!flag);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
			AppGame.Instance.WaitFrameDo(1, delegate
			{
				if (AppGame.Instance.m_MobileTest)
				{
					RefreshScroll();
				}
				else
				{
					if (topPoint.position.y >= CommonTipView.Instance.topPoint.position.y || bottomPoint.transform.position.y <= CommonTipView.Instance.bottomPoint.position.y)
					{
						Root2.SetActivate(active: true);
						gridCiTiao.SetActivate(active: false);
						citiaoTitle.SetActive(value: false);
						gridCiTiao2.DataProvider = citiaoList;
						citiaoTitle2.SetActivate(citiaoList.Count != 0);
					}
					else
					{
						Root2.SetActivate(active: false);
						gridCiTiao.SetActivate(active: true);
						citiaoTitle.SetActivate(citiaoList.Count != 0);
						gridCiTiao.DataProvider = citiaoList;
					}
					LayoutRebuilder.ForceRebuildLayoutImmediate(root);
				}
			});
		}
	}

	public void SpellOnHoverBySelf(long spellid, long guid)
	{
		base.gameObject.SetActivate(active: true);
		btn_Equip.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			bool flag = IsLearnt(spellid, guid);
			img_Lock.SetActivate(!flag);
		}
		if (spellid <= 0)
		{
			Close();
			return;
		}
		this.spellid = spellid;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellid);
		if (spellProtype == null)
		{
			Close();
			return;
		}
		pianxiangIcon.SetActivate(active: true);
		switch ((PIANXIANG_STATE)spellProtype.pianxiang)
		{
		case PIANXIANG_STATE.PV_NULL:
			pianxiangIcon.SetActivate(active: false);
			break;
		case PIANXIANG_STATE.PV_YANG:
			pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
			break;
		case PIANXIANG_STATE.PV_YIN:
			pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
			break;
		case PIANXIANG_STATE.PV_ROU:
			pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
			break;
		case PIANXIANG_STATE.PV_GANG:
			pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
			break;
		case PIANXIANG_STATE.PV_DU:
			pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
			break;
		}
		spellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
		nameText.SetLocalText(SpellPrototype.GetNameStr(spellid, mbUseQualityColor: true, mbShowSpellJingJie: true));
		if (AppGame.Instance.m_MobileTest)
		{
			string text = "";
			switch ((SpellType)spellProtype.spellType)
			{
			case SpellType.ST_ZHAOSHI:
				text = LocalString.zhaoshi;
				break;
			case SpellType.ST_AOYI:
				text = LocalString.beidong;
				break;
			case SpellType.ST_GONGTI:
				text = LocalString.xinfa;
				break;
			}
			spellType.SetLocalText(text);
			img_Quality.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "SkillQuality_" + spellProtype.m_Quality);
		}
		desc.SetLocalText(SpellPrototype.GetDescStr(spellid));
		int waiGongWeiLi = 0;
		int neiGongWeiLi = 0;
		SpellPrototype.GetNeiGongWaiGongWeiLi(spellid, ref waiGongWeiLi, ref neiGongWeiLi);
		waigongValue.SetLocalText(waiGongWeiLi.ToString());
		neigongValue.SetLocalText(neiGongWeiLi.ToString());
		rangeValue.SetLocalText(SpellPrototype.GetRangeDescStr(spellid).ToString());
		costValue.SetLocalText(SpellPrototype.GetCost(spellid, guid).ToString());
		cdValue.SetLocalText((float)(spellProtype.GetCoolDown(PlayerController.Instance) / 100) / 10f + LocalString.second);
		gridGongti.SetActivate(active: false);
		gbYunDong.SetActivate(active: false);
		List<UIItemData> list = new List<UIItemData>();
		switch ((SpellType)spellProtype.spellType)
		{
		case SpellType.ST_ZHAOSHI:
		case SpellType.ST_AOYI:
		{
			long[] effectValue = spellProtype.effectValue;
			foreach (long num in effectValue)
			{
				SpellEffect infoById = SpellEffect.GetInfoById(num);
				if (infoById != null && Tools.IsStrAvailable(infoById.bufficon))
				{
					SpellTipBuffItemData spellTipBuffItemData = new SpellTipBuffItemData();
					spellTipBuffItemData.buffId = num;
					list.Add(spellTipBuffItemData);
				}
			}
			break;
		}
		case SpellType.ST_GONGTI:
		{
			gridGongti.SetActivate(active: true);
			new List<UIItemData>();
			List<MiJi_node> classifyNodeList = MiJi_graph.GetClassifyNodeList(WorldManager.Instance.m_PlayerEntity.guid, spellProtype.id);
			List<UIItemData> list2 = new List<UIItemData>();
			foreach (MiJi_node item in classifyNodeList)
			{
				if (item.type != 5)
				{
					continue;
				}
				SimpleItemData simpleItemData = new SimpleItemData();
				List<int> spellEffectIdList = MiJi_node.GetSpellEffectIdList(item.id, MiJiBuffType.TiaoXi);
				if (spellEffectIdList.Count == 1)
				{
					if (SpellEffect.GetInfoById(spellEffectIdList[0]) != null)
					{
						if (list2.Count == 0)
						{
							simpleItemData.title = LocalString.tiaoxi;
						}
						simpleItemData.textStr = Tools.NumberToChinese(list2.Count + 1) + LocalString.seg;
						if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.id))
						{
							simpleItemData.valueStr = SpellEffect.GetDescStr(spellEffectIdList[0]);
						}
						else
						{
							simpleItemData.textStr = $"<color=#7D7D7D>{simpleItemData.textStr}</color>";
							simpleItemData.valueStr = $"<color=#7D7D7D>{SpellEffect.GetDescStr(spellEffectIdList[0])}</color>";
						}
						list2.Add(simpleItemData);
					}
				}
				else if (spellEffectIdList.Count > 1 && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("设计时要求只能有1个buff效果，但实际不是，nodeId:{0}", item.id);
				}
			}
			SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(spellProtype.xinfaSpell);
			if (spellProtype2 != null)
			{
				gbYunDong.SetActivate(active: true);
				gbYunDong._Text.SetLocalText(LocalString.yungong);
				if (Tools.IsStrAvailable(Stringlang.GetStr(spellProtype2.desc)))
				{
					gbYunDong._TextOther.SetLocalText(Stringlang.GetStr(spellProtype2.desc));
				}
				else
				{
					gbYunDong.SetActivate(active: false);
				}
			}
			else
			{
				gbYunDong.SetActivate(active: false);
			}
			gridGongti.AutoSelect = false;
			gridGongti.DataProvider = list2;
			break;
		}
		}
		foreach (MiJi_node classifyNode in MiJi_graph.GetClassifyNodeList(WorldManager.Instance.m_PlayerEntity.guid, spellid))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(classifyNode.id) && classifyNode.type == 5)
			{
				List<int> spellEffectIdList2 = MiJi_node.GetSpellEffectIdList(classifyNode.id, MiJiBuffType.TeJi);
				if (spellEffectIdList2.Count >= 1 && SpellEffect.GetInfoById(spellEffectIdList2[0]) != null)
				{
					SpellTipBuffItemData spellTipBuffItemData2 = new SpellTipBuffItemData();
					spellTipBuffItemData2.buffId = spellEffectIdList2[0];
					list.Add(spellTipBuffItemData2);
				}
			}
		}
		spType2.sprite = sp_type[spellProtype.spellType];
		spType.sprite = sp_type[spellProtype.spellType];
		buffTitle.SetActivate(list.Count != 0);
		gridBuff.AutoSelect = false;
		gridBuff.DataProvider = list;
		List<WordEntryItem> list3 = new List<WordEntryItem>();
		if (MiJi_graph.allNodeInfoDic.ContainsKey(spellid))
		{
			foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[spellid])
			{
				if (item2 != null)
				{
					item2.nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item2.nodeGroupId);
					MiJi_node infoById2 = MiJi_node.GetInfoById(item2.nodeId);
					if (infoById2 != null && WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.nodeId))
					{
						List<WordEntryItem> wordEntry = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetWordEntry(infoById2.id, new List<Item>());
						list3.AddRange(wordEntry);
					}
				}
			}
		}
		List<UIItemData> itemAttrDatas = GetItemAttrDatas(list3);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (playerEntity != null && playerEntity.m_SpellManager != null)
		{
			VirtualSpellPlayerSteal virtualSpellPlayerSteal = null;
			foreach (VirtualSpellPlayerSteal item3 in playerEntity.m_SpellManager.virtualSpellsPlayerSteal)
			{
				if (item3.spellId == spellid)
				{
					virtualSpellPlayerSteal = item3;
					break;
				}
			}
			if (virtualSpellPlayerSteal != null)
			{
				itemAttrDatas = GetItemAttrDatas(virtualSpellPlayerSteal.m_WordEntryList);
			}
		}
		Root2.SetActivate(active: false);
		gridCiTiao.SetActivate(active: true);
		citiaoTitle.SetActivate(itemAttrDatas.Count != 0);
		gridCiTiao.DataProvider = itemAttrDatas;
		LayoutRebuilder.ForceRebuildLayoutImmediate(root);
		StartCoroutine(WaitRefresh(itemAttrDatas));
	}

	private IEnumerator WaitRefresh(List<UIItemData> citiaoList)
	{
		yield return null;
		if (AppGame.Instance.m_MobileTest)
		{
			RefreshScroll();
			yield break;
		}
		if (topPoint.position.y >= CommonTipView.Instance.topPoint.position.y || bottomPoint.transform.position.y <= CommonTipView.Instance.bottomPoint.position.y)
		{
			Root2.SetActivate(active: true);
			gridCiTiao.SetActivate(active: false);
			citiaoTitle.SetActive(value: false);
			gridCiTiao2.DataProvider = citiaoList;
			citiaoTitle2.SetActivate(citiaoList.Count != 0);
		}
		else
		{
			Root2.SetActivate(active: false);
			gridCiTiao.SetActivate(active: true);
			citiaoTitle.SetActivate(citiaoList.Count != 0);
			gridCiTiao.DataProvider = citiaoList;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(root);
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (JingMaiAttriItemDatas == null)
		{
			return list;
		}
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	public void Close()
	{
		if (spellid != 0L)
		{
			spellid = 0L;
		}
		if (base.gameObject != null)
		{
			base.gameObject.SetActivate(active: false);
			Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
	}

	public void SetLeftDownPosition(Vector2 position)
	{
		RectTransform component = GetComponent<RectTransform>();
		if (component != null)
		{
			_ = component.rect.height;
			float num = root.rect.width - 100f;
			component.anchoredPosition = new Vector2(position.x - num, 0f);
		}
	}

	public void SetRightDownPosition(Vector2 position)
	{
		RectTransform component = GetComponent<RectTransform>();
		if (component != null)
		{
			_ = component.rect.height;
			_ = root.rect.width;
			component.anchoredPosition = new Vector2(position.x + 200f, 0f);
		}
	}

	public void SetRightUpPosition(Vector2 position)
	{
		GetComponent<RectTransform>().anchoredPosition = position + new Vector2(30f, root.rect.height);
	}

	public void SetLeftUpPosition(Vector2 position)
	{
		float num = root.rect.width + 40f;
		GetComponent<RectTransform>().anchoredPosition = position + new Vector2(0f - num, root.rect.height);
	}

	internal void ShowEquipBtn(bool isEquip)
	{
		btn_Equip.SetActivate(active: true);
		if (btn_Equip != null)
		{
			this.isEquip = isEquip;
			btn_Equip.GetComponentInChildren<TextMeshProUGUI>().SetLocalText((!isEquip) ? LocalString.xiexia : LocalString.tags_zhuangbei);
		}
	}
}
