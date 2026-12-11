using System.Collections.Generic;
using SweetPotato;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MapFuBenDetailPanel : MonoBehaviour
{
	public CanvasGroup m_CanvasGroup;

	public TextMeshProUGUI m_Title;

	public TextMeshProUGUI m_RemainTime;

	public TextMeshProUGUI m_FuBenDes;

	public TextMeshProUGUI m_NanDu;

	public RectTransform m_DiRen1;

	public RectTransform m_DiRen2;

	public RectTransform m_DiRen3;

	public TextMeshProUGUI m_KeNengDiaoLuoBaoWuDes;

	public RectTransform m_DiaoLuoContentList;

	public RectTransform m_DiaoLuoPrefab;

	private List<RectTransform> m_CreatedDiaoLuoPrefab = new List<RectTransform>();

	private FuBenManager.FuBenMapInfo m_FuBenMapInfo;

	public bool isOpen;

	private void Awake()
	{
		m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		m_DiaoLuoPrefab.SetActivate(active: false);
	}

	public void Open()
	{
		isOpen = true;
		this.SetActivate(active: true);
		m_CanvasGroup.alpha = 1f;
		m_CanvasGroup.blocksRaycasts = true;
	}

	public void Close()
	{
		isOpen = false;
		this.SetActivate(active: true);
		m_CanvasGroup.alpha = 0f;
		m_CanvasGroup.blocksRaycasts = false;
	}

	public void Update()
	{
		if (m_CanvasGroup.alpha == 1f && m_FuBenMapInfo != null)
		{
			float fuBenRemainTime = m_FuBenMapInfo.m_FuBen.GetFuBenRemainTime();
			if (fuBenRemainTime >= 0f)
			{
				m_RemainTime.SetLocalText(Tools.GetHMSTime(fuBenRemainTime));
			}
			else
			{
				m_RemainTime.SetLocalText("");
			}
		}
	}

	public void SetData(FuBenManager.FuBenMapInfo data)
	{
		m_FuBenMapInfo = data;
		Refresh();
	}

	public void Refresh()
	{
		if (m_FuBenMapInfo == null)
		{
			Close();
		}
		FuBenPrototype byId = FuBenPrototype.GetById(m_FuBenMapInfo.m_FuBen.m_FuBenId);
		m_Title.SetLocalText(Stringlang.GetStr(byId.title));
		m_FuBenDes.SetLocalText(Stringlang.GetStr(byId.des));
		int num = 1;
		int num2 = 2;
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<long> hashSet2 = new HashSet<long>();
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (FuBenPrototype.NpcTemplateAndCount npcTemplateAndCount in byId.NpcTemplateAndCountList)
		{
			List<int> npcTemplateIds = npcTemplateAndCount.npcTemplateIds;
			hashSet.AddRange(npcTemplateIds);
			foreach (int item in npcTemplateIds)
			{
				int[] sectGenreValue = NpcPrototype.GetInfoById(item).sectGenreValue;
				if (sectGenreValue != null)
				{
					int num3 = 0;
					int sectid = sectGenreValue[0];
					if (sectGenreValue.Length == 2)
					{
						num3 = sectGenreValue[1];
					}
					if (num3 == 0)
					{
						num3 = MenPaiRdm.GetRdmGenreID(sectid);
					}
					int rdmMaxJingJie = MenPaiRdm.GetRdmMaxJingJie(num3);
					num = Mathf.Max(num, rdmMaxJingJie);
					dictionary[item] = rdmMaxJingJie;
				}
				List<long> items = NpcPrototype.GetlootGroupIds(item);
				hashSet2.AddRange(items);
			}
		}
		num2 = Mathf.Clamp(WorldManager.Instance.m_PlayerEntity.jingjieGangLevel - num, -2, 2);
		m_NanDu.SetLocalText(DataManager.Color(LocalStringArray.fubennanduDesDic[num2], Tools.GetQualityColor(num2 + 2).Replace("#", "")));
		NpcPrototype npcPrototype = null;
		NpcPrototype npcPrototype2 = null;
		NpcPrototype npcPrototype3 = null;
		foreach (int item2 in hashSet)
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(item2);
			if (infoById.IsBoss())
			{
				npcPrototype = infoById;
			}
			else if (infoById.IsJingYing())
			{
				npcPrototype2 = infoById;
			}
			else
			{
				npcPrototype3 = infoById;
			}
		}
		m_DiRen1.SetActivate(npcPrototype != null);
		m_DiRen2.SetActivate(npcPrototype2 != null);
		m_DiRen3.SetActivate(npcPrototype3 != null);
		if (npcPrototype != null)
		{
			SetDiRen(m_DiRen1, npcPrototype, byId, dictionary[npcPrototype.id]);
		}
		if (npcPrototype2 != null)
		{
			SetDiRen(m_DiRen2, npcPrototype2, byId, dictionary[npcPrototype2.id]);
		}
		if (npcPrototype3 != null)
		{
			SetDiRen(m_DiRen3, npcPrototype3, byId, dictionary[npcPrototype3.id]);
		}
		List<ItemPrototype> list = new List<ItemPrototype>();
		foreach (long item3 in hashSet2)
		{
			foreach (Loot_items item4 in Loot_items.GetInfoByGroupID(item3))
			{
				int loottype = item4.loottype;
				if (loottype > 0)
				{
					_ = 68;
					_ = 69;
					_ = 70;
				}
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item4.lootItemid);
				if (itemPrototype != null)
				{
					list.Add(itemPrototype);
				}
			}
		}
		Dictionary<ItemPrototype._CLASS, Dictionary<ItemPrototype._SUB_CLASS, int>> dictionary2 = new Dictionary<ItemPrototype._CLASS, Dictionary<ItemPrototype._SUB_CLASS, int>>();
		foreach (ItemPrototype item5 in list)
		{
			int minOrMaxLevelProbabilityByID = BaseProbability.GetMinOrMaxLevelProbabilityByID(item5.levelPro, min: false);
			if (!dictionary2.ContainsKey((ItemPrototype._CLASS)item5.type))
			{
				dictionary2[(ItemPrototype._CLASS)item5.type] = new Dictionary<ItemPrototype._SUB_CLASS, int>();
			}
			if (!dictionary2[(ItemPrototype._CLASS)item5.type].ContainsKey((ItemPrototype._SUB_CLASS)item5.subType))
			{
				dictionary2[(ItemPrototype._CLASS)item5.type][(ItemPrototype._SUB_CLASS)item5.subType] = 0;
			}
			dictionary2[(ItemPrototype._CLASS)item5.type][(ItemPrototype._SUB_CLASS)item5.subType] = Mathf.Max(minOrMaxLevelProbabilityByID, dictionary2[(ItemPrototype._CLASS)item5.type][(ItemPrototype._SUB_CLASS)item5.subType]);
		}
		List<string> list2 = new List<string>();
		string color = "ffc170";
		if (dictionary2.TryGetValue(ItemPrototype._CLASS.C_USEABLE, out var value))
		{
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_SHOE, out var value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenpresent, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_BELT, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenfood, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_RING, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubendanyao, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_NECKLACE, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenwine, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_PENDANT, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenpenfang, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_TRESURE, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenbook, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MA, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubendu, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_CHENGHAO, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenbait, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenmine, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_SPECIAL_ATTRIVALUE, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenplate, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenhandbook, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_TGT_CGL, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenmishu, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAO_JU, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenwuxue, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubentiangong, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenmiji, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenmijuan, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_WEISHI, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenyanji, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_CHONGWOSKILL, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenwujuan, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_CHUILIAN, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenshoumindan, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_MATERIAL_END, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenjingjiedan, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_PROP_BOXMAP, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubencangbaotu, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_PROP_REPEATABLE_BOXMAP, out value2) && value2 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubencangbaotu, DataManager.Color(Tools.GetLevelDes(value2, equip: false), color)));
			}
		}
		if (dictionary2.TryGetValue(ItemPrototype._CLASS.C_MATERIAL, out value))
		{
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_ARMOR, out var value3) && value3 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenmine, DataManager.Color(Tools.GetLevelDes(value3, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_SHOE, out value3) && value3 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenherb, DataManager.Color(Tools.GetLevelDes(value3, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_BELT, out value3) && value3 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenrob, DataManager.Color(Tools.GetLevelDes(value3, equip: false), color)));
			}
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_RING, out value3) && value3 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenseed, DataManager.Color(Tools.GetLevelDes(value3, equip: false), color)));
			}
			int num4 = -1;
			for (int i = 6; i < 25; i++)
			{
				if (value.TryGetValue((ItemPrototype._SUB_CLASS)i, out value3))
				{
					num4 = Mathf.Max(num4, value3);
				}
			}
			if (num4 != -1)
			{
				list2.Add(string.Format(LocalString.fubenmaterial, DataManager.Color(Tools.GetLevelDes(value3, equip: false), color)));
			}
		}
		if (dictionary2.TryGetValue(ItemPrototype._CLASS.C_EQUIP, out value))
		{
			if (value.TryGetValue(ItemPrototype._SUB_CLASS.SC_WEAPON, out var value4) && value4 < LocalStringArray.RarityDes.Length)
			{
				list2.Add(string.Format(LocalString.fubenweapon, DataManager.Color(Tools.GetLevelDes(value4, equip: false), color)));
			}
			int num5 = -1;
			for (int j = 2; j < 12; j++)
			{
				if (value.TryGetValue((ItemPrototype._SUB_CLASS)j, out value4))
				{
					num5 = Mathf.Max(num5, value4);
				}
			}
			if (num5 != -1)
			{
				list2.Add(string.Format(LocalString.fubenzhuangbei, DataManager.Color(Tools.GetLevelDes(value4, equip: false), color)));
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			string text = list2[k];
			RectTransform rectTransform = null;
			if (k < m_CreatedDiaoLuoPrefab.Count)
			{
				rectTransform = m_CreatedDiaoLuoPrefab[k];
			}
			if (rectTransform == null)
			{
				rectTransform = Object.Instantiate(m_DiaoLuoPrefab, m_DiaoLuoContentList);
				m_CreatedDiaoLuoPrefab.Add(rectTransform);
			}
			rectTransform.SetActivate(active: true);
			rectTransform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(text);
		}
		for (int l = list2.Count; l < m_CreatedDiaoLuoPrefab.Count; l++)
		{
			m_CreatedDiaoLuoPrefab[l].SetActivate(active: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_DiaoLuoContentList);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_DiaoLuoContentList.parent.GetComponent<RectTransform>());
	}

	private void SetDiRen(RectTransform rectTransform, NpcPrototype npcPrototype, FuBenPrototype fuBenPrototype, int jingjielevel)
	{
		Image image = rectTransform.FindChildCustom<Image>("touxiang");
		TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("name");
		string iconName = NpcPrototypeBase.GetNpcPrototypeBase(npcPrototype.baseId).headicon.ToString();
		image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, iconName);
		text.SetLocalText(LocalStringArray.JingJieMiaoShu[Mathf.Clamp(jingjielevel, 0, LocalStringArray.JingJieMiaoShu.Length - 1)] ?? "");
	}
}
