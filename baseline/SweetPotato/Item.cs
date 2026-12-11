using System;
using System.Collections.Generic;
using System.Text;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class Item : UIItemData, IEquatable<Item>
{
	public static ulong m_ItemIdGenerator = 1uL;

	public ulong m_UniqueId;

	public long m_pProtoId;

	public long equipedNpcId = -1L;

	public long m_ChuShiRandomNpcId;

	public double power_up = 1.0;

	private int m_slot;

	private int nOverlap = 1;

	public int m_Quality;

	public int m_Level;

	public int filterType;

	public int filterTypesubType;

	private int _iFighting;

	public bool m_MastBeDuoQu;

	public bool m_IsFromFabrication;

	private bool firstCreate = true;

	public bool isNewAdd;

	public bool isSetPresetWeapon;

	public bool isSetPresetBaoWu;

	public bool isIllustratedHandbook;

	public long transformItemId;

	private byte attriType = byte.MaxValue;

	public LivingType m_FabricationLivingType;

	[MemoryInclude(false)]
	private ItemPrototype m_pProto;

	private ItemEquipData _equipData;

	private ItemAuctionData _auctionData;

	private ItemCardData _cardData;

	private ItemCustomData _customData;

	public Dictionary<string, string> m_DesReplaceKV = new Dictionary<string, string>();

	public List<long> m_Correlation_NpcIds = new List<long>();

	public string Name_Entry = "";

	private static StringBuilder sb = new StringBuilder(128);

	private ItemEquipData EquipData => _equipData ?? (_equipData = new ItemEquipData());

	private ItemAuctionData AuctionData => _auctionData ?? (_auctionData = new ItemAuctionData());

	private ItemCardData CardData => _cardData ?? (_cardData = new ItemCardData());

	private ItemCustomData CustomData => _customData ?? (_customData = new ItemCustomData());

	public string Name_NOS => GetName();

	public string Name_NOSNew => GetNameNew();

	public string NameDes_NOS => Tools.GetQualityDes(m_Quality, Name_NOS);

	public string NameWithIntensify_NOS => Name_NOS + IntensifyDes_NOS;

	public string NameDesWithIntensify_NOS => Tools.GetQualityDes(m_Quality, Name_NOS + IntensifyDes_NOS);

	public string QualityDes_NOS => Tools.GetQualityDes(m_Quality);

	public string QualityDes_NOSNew => Tools.GetQualityDesNew(m_Quality);

	public string LevelDes_NOS => Tools.GetLevelDes(m_Level, GetEquip() != null);

	public string LevelDes_NOSNew => Tools.GetLevelDesNew(m_Level, GetEquip() != null);

	public string TenacityDes_NOS => $"{_equipData?.m_Tenacity ?? 0}/{MaxTenacity_NOS}";

	public string Description_NOS
	{
		get
		{
			if (_customData != null && !string.IsNullOrEmpty(_customData.m_CustomItemDes))
			{
				return _customData.m_CustomItemDes;
			}
			return DataManager.ParseString(null, Stringlang.GetStr(Proto_NOS().baseDescId), this);
		}
	}

	public string SharpDes_NOS => $"{_equipData?.m_Sharp ?? 0}";

	public string IntensifyDes_NOS
	{
		get
		{
			if (_equipData != null && _equipData.m_Intensify != 0)
			{
				return $"(+{_equipData.m_Intensify})";
			}
			return string.Empty;
		}
	}

	public string RequestDes_NOS
	{
		get
		{
			ItemPrototype._CLASS type = (ItemPrototype._CLASS)Proto_NOS().type;
			ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)Proto_NOS().subType;
			string text = string.Empty;
			if (Proto_NOS().useCondition != null)
			{
				text += LocalString.yaoqiu;
				AnswerConditions[] useCondition = Proto_NOS().useCondition;
				foreach (AnswerConditions answerConditions in useCondition)
				{
					AnswerCondition answerCondition = answerConditions.answerValue[0];
					AnswerViewNew.ExtraConditonType conditionType = answerCondition.conditionType;
					if (type == ItemPrototype._CLASS.C_USEABLE && subType == ItemPrototype._SUB_CLASS.SC_TGT_CGL && conditionType == AnswerViewNew.ExtraConditonType.ECT_UsedItemCount)
					{
						string arg = (NameDes_NOS.Contains(LocalString.title_mifa) ? LocalString.title_mifa : LocalString.mishu);
						string text2;
						if (answerConditions.answerType == 1)
						{
							text2 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.learnidentity, Tools.NumberToChinese(m_Level), arg) : ("<color=#F75A55>" + string.Format(LocalString.learnidentity, Tools.NumberToChinese(m_Level), arg) + "</color>"));
						}
						else
						{
							string str = Stringlang.GetStr(answerCondition.conditionValue1);
							text2 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.learnt, str) : ("<color=#F75A55>" + string.Format(LocalString.learnt, str) + "</color>"));
						}
						return text = LocalString.yaoqiu + text2;
					}
					switch (conditionType)
					{
					case AnswerViewNew.ExtraConditonType.ECT_UsedItemCount:
					{
						string text4 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.limitusetime, answerCondition.conditionValue2) : ("<color=#F75A55>" + string.Format(LocalString.limitusetime, answerCondition.conditionValue2) + "</color>"));
						text += text4;
						break;
					}
					case AnswerViewNew.ExtraConditonType.ECT_IsInBottleneck:
					{
						int conditionValue4 = answerCondition.conditionValue1;
						if (answerCondition.nor)
						{
							string text8 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.notopingjin, LocalStringArray.m_AttrName[conditionValue4]) : ("<color=#F75A55>" + string.Format(LocalString.notopingjin, LocalStringArray.m_AttrName[conditionValue4]) + "</color>"));
							text += text8;
						}
						else
						{
							string text8 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.topingjin, LocalStringArray.m_AttrName[conditionValue4]) : ("<color=#F75A55>" + string.Format(LocalString.topingjin, LocalStringArray.m_AttrName[conditionValue4]) + "</color>"));
							text += text8;
						}
						break;
					}
					case AnswerViewNew.ExtraConditonType.ECT_NPCATTRI:
					{
						string str2 = answerCondition.str1;
						string arg2 = LocalString.reach;
						switch (str2)
						{
						case ">":
							arg2 = LocalString.greater;
							break;
						case "=":
							arg2 = LocalString.reach;
							break;
						case "<":
							arg2 = LocalString.less;
							break;
						}
						string text6 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? $"{LocalStringArray.m_AttrName[answerCondition.conditionValue2]}{arg2}{answerCondition.conditionValue3}" : $"<color=#F75A55>{LocalStringArray.m_AttrName[answerCondition.conditionValue2]}{arg2}{answerCondition.conditionValue3}</color>");
						text += text6;
						break;
					}
					case AnswerViewNew.ExtraConditonType.ECT_IsHaveStunt:
					{
						int conditionValue2 = answerCondition.conditionValue1;
						string text5 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.learntteji, Stringlang.GetStr(StuntPrototype.mTemplateList[conditionValue2].name)) : ("<color=#F75A55>" + string.Format(LocalString.learntteji, Stringlang.GetStr(StuntPrototype.mTemplateList[conditionValue2].name)) + "</color>"));
						text += text5;
						break;
					}
					case AnswerViewNew.ExtraConditonType.ECT_IsUnLockStunt:
					{
						int conditionValue3 = answerCondition.conditionValue1;
						string text7 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.unlockidentity, Stringlang.GetStr(StuntPrototype.mTemplateList[conditionValue3].name)) : ("<color=#F75A55>" + string.Format(LocalString.unlockidentity, Stringlang.GetStr(StuntPrototype.mTemplateList[conditionValue3].name)) + "</color>"));
						text += text7;
						break;
					}
					case AnswerViewNew.ExtraConditonType.ECT_PlayerWeaponType:
					{
						int conditionValue = answerCondition.conditionValue1;
						string text3 = (AnswerViewNew.IsMatchAnswerExtraConditions(answerConditions) ? string.Format(LocalString.curweapontype, LocalStringArray.taoluDes[(TAOLU_TYPE)conditionValue]) : ("<color=#F75A55>" + string.Format(LocalString.curweapontype, LocalStringArray.taoluDes[(TAOLU_TYPE)conditionValue]) + "</color>"));
						text += text3;
						break;
					}
					}
					text = text ?? "";
				}
				return text;
			}
			if (type == ItemPrototype._CLASS.C_USEABLE && subType == ItemPrototype._SUB_CLASS.SC_PENDANT)
			{
				string miscvalue = Proto_NOS().miscvalue1;
				if (!Tools.IsStrAvailable(miscvalue))
				{
					return text;
				}
				miscvalue = miscvalue.Substring(2, miscvalue.Length - 2);
				string[] array = miscvalue.Split('|');
				AttriType attriType = (AttriType)Enum.Parse(typeof(AttriType), array[2]);
				string text9 = LocalStringArray.m_AttrName[(int)attriType];
				string text10 = int.Parse(array[3]).ToString();
				string text11 = LocalString.foregoing;
				switch (array[4])
				{
				case "==":
					text11 = string.Empty;
					break;
				case ">":
					text11 = LocalString.foregoing;
					break;
				case "<":
					text11 = LocalString.following;
					break;
				case ">=":
					text11 = LocalString.and + LocalString.foregoing;
					break;
				case "<=":
					text11 = LocalString.and + LocalString.following;
					break;
				}
				string text12 = (AnswerViewNew.IsMatchMultCondition(Proto_NOS().useCondition, null) ? $"{text9}{LocalString.yaoqiu}{text10}{text11}" : $"{text9}{LocalString.yaoqiu}<color=#F75A55>{text10}{text11}</color>");
				text = text12;
			}
			return text;
		}
	}

	public string[] BaseAttriDes_NOS
	{
		get
		{
			List<string> list = new List<string>();
			ItemPrototype itemPrototype = Proto_NOS();
			ItemPrototype._CLASS type = (ItemPrototype._CLASS)itemPrototype.type;
			ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)itemPrototype.subType;
			switch (type)
			{
			case ItemPrototype._CLASS.C_EQUIP:
				if (_equipData == null)
				{
					break;
				}
				foreach (KeyValuePair<int, int> item in _equipData.m_BaseAttri)
				{
					list.Add($"{LocalStringArray.m_AttrName[item.Key]}：+{Tools.IntensifyValue(item.Value, _equipData.m_Intensify)}");
				}
				break;
			case ItemPrototype._CLASS.C_MATERIAL:
				switch (subType)
				{
				case ItemPrototype._SUB_CLASS.SC_BELT:
					list.Add(PropItemUI.GetRateStr(ArtistryType.Fish, int.Parse(itemPrototype.miscvalue2)));
					break;
				case ItemPrototype._SUB_CLASS.SC_RING:
					list.Add(PropItemUI.GetRateStr(ArtistryType.Plant, int.Parse(itemPrototype.miscvalue2)));
					break;
				case ItemPrototype._SUB_CLASS.SC_NECKLACE:
					list.Add($"{LocalString.successratio}+{float.Parse(itemPrototype.miscvalue2) / 100f}");
					break;
				case ItemPrototype._SUB_CLASS.SC_PENDANT:
					foreach (KeyValuePair<int, int> item2 in Tools.GetItemMisvalueDic(itemPrototype.miscvalue2))
					{
						list.Add(string.Format("{0}{0} +{1}", LocalString.addcitiaoratio, WordEntryLooter.Instance.GetWordName(item2.Key), (float)item2.Value / 100f));
					}
					break;
				case ItemPrototype._SUB_CLASS.SC_TRESURE:
					list.Add($"{LocalString.addgetitemratio}+{float.Parse(itemPrototype.miscvalue2) / 100f}");
					break;
				case ItemPrototype._SUB_CLASS.SC_MA:
					list.Add($"{LocalString.addcostitemratio}+{float.Parse(itemPrototype.miscvalue2) / 100f}");
					break;
				case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
					foreach (KeyValuePair<int, int> item3 in Tools.GetItemMisvalueDic(itemPrototype.miscvalue2))
					{
						list.Add($"{LocalString.addmratio}{LocalStringArray.QualityDes[item3.Key]} +{(float)item3.Value / 100f}");
					}
					break;
				case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
					list.Add($"{LocalString.abilityvalue}{GetTianGongTuNengLiZhi()}");
					break;
				}
				break;
			case ItemPrototype._CLASS.C_USEABLE:
				switch (subType)
				{
				case ItemPrototype._SUB_CLASS.SC_BELT:
				case ItemPrototype._SUB_CLASS.SC_RING:
				case ItemPrototype._SUB_CLASS.SC_NECKLACE:
					foreach (KeyValuePair<int, int> item4 in Tools.GetItemMisvalueDic(itemPrototype.miscvalue2))
					{
						list.Add($"{LocalStringArray.m_AttrName[item4.Key]}: +{item4.Value}");
					}
					break;
				case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
					list.Add($"{LocalString.abilityvalue}{GetTianGongTuNengLiZhi()}");
					break;
				}
				break;
			}
			return list.ToArray();
		}
	}

	public string m_cardSkill1
	{
		get
		{
			return _cardData?.m_cardSkill1 ?? "";
		}
		set
		{
			if (_cardData == null)
			{
				_cardData = new ItemCardData();
			}
			_cardData.m_cardSkill1 = value;
		}
	}

	public string m_cardSkill2
	{
		get
		{
			return _cardData?.m_cardSkill2 ?? "";
		}
		set
		{
			if (_cardData == null)
			{
				_cardData = new ItemCardData();
			}
			_cardData.m_cardSkill2 = value;
		}
	}

	public string m_cardInfo
	{
		get
		{
			return _cardData?.m_cardInfo ?? "";
		}
		set
		{
			if (_cardData == null)
			{
				_cardData = new ItemCardData();
			}
			_cardData.m_cardInfo = value;
		}
	}

	public WordEntryItem m_CuiQuCiTiao
	{
		get
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			return _equipData.m_CuiQuCiTiao;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_CuiQuCiTiao = value;
		}
	}

	public Dictionary<int, int> m_BaseAttri
	{
		get
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			return _equipData.m_BaseAttri;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_BaseAttri = value;
		}
	}

	public int weaponWeiLi
	{
		get
		{
			return _equipData?.weaponWeiLi ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.weaponWeiLi = value;
		}
	}

	public int m_Sharp
	{
		get
		{
			return _equipData?.m_Sharp ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_Sharp = value;
		}
	}

	public int m_Tenacity
	{
		get
		{
			return _equipData?.m_Tenacity ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_Tenacity = value;
		}
	}

	public int m_Intensify
	{
		get
		{
			return _equipData?.m_Intensify ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_Intensify = value;
		}
	}

	public int m_Durability
	{
		get
		{
			return EquipData?.m_Durability ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_Durability = value;
		}
	}

	public int m_MaxTenacity
	{
		get
		{
			return EquipData?.m_MaxTenacity ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_MaxTenacity = value;
		}
	}

	public int m_UseTime
	{
		get
		{
			return EquipData?.m_UseTime ?? 0;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_UseTime = value;
		}
	}

	public bool m_IsCuiQu
	{
		get
		{
			return EquipData?.m_IsCuiQu ?? false;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_IsCuiQu = value;
		}
	}

	public Dictionary<int, int> m_RandomAttri
	{
		get
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			return _equipData.m_RandomAttri;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_RandomAttri = value;
		}
	}

	public List<WordEntryItem> m_WordEntryList
	{
		get
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			return _equipData.m_WordEntryList;
		}
		set
		{
			if (_equipData == null)
			{
				_equipData = new ItemEquipData();
			}
			_equipData.m_WordEntryList = value;
		}
	}

	public double m_GuaPaiShiJian
	{
		get
		{
			return _auctionData?.m_GuaPaiShiJian ?? 0.0;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_GuaPaiShiJian = value;
		}
	}

	public double m_GuaPaiChengJiaoShiJian
	{
		get
		{
			return _auctionData?.m_GuaPaiChengJiaoShiJian ?? 0.0;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_GuaPaiChengJiaoShiJian = value;
		}
	}

	public float m_GuaPaiChengJiaoRate
	{
		get
		{
			return _auctionData?.m_GuaPaiChengJiaoRate ?? 0f;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_GuaPaiChengJiaoRate = value;
		}
	}

	public int m_GuaPaiJiaGe
	{
		get
		{
			return _auctionData?.m_GuaPaiJiaGe ?? 0;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_GuaPaiJiaGe = value;
		}
	}

	public int m_ChuJiaPrice
	{
		get
		{
			return _auctionData?.m_ChuJiaPrice ?? 0;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_ChuJiaPrice = value;
		}
	}

	public bool m_IsPaiMaiItem
	{
		get
		{
			return _auctionData?.m_IsPaiMaiItem ?? false;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_IsPaiMaiItem = value;
		}
	}

	public bool m_GuaPaiChengJiao
	{
		get
		{
			return _auctionData?.m_GuaPaiChengJiao ?? false;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_GuaPaiChengJiao = value;
		}
	}

	public bool m_YiChuJia
	{
		get
		{
			return _auctionData?.m_YiChuJia ?? false;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_YiChuJia = value;
		}
	}

	public bool m_YiChengJiao
	{
		get
		{
			return _auctionData?.m_YiChengJiao ?? false;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_YiChengJiao = value;
		}
	}

	public bool m_ChengJiaoSuccess
	{
		get
		{
			return _auctionData?.m_ChengJiaoSuccess ?? false;
		}
		set
		{
			if (_auctionData == null)
			{
				_auctionData = new ItemAuctionData();
			}
			_auctionData.m_ChengJiaoSuccess = value;
		}
	}

	public bool m_cardIsAdd
	{
		get
		{
			return _cardData?.m_cardIsAdd ?? false;
		}
		set
		{
			if (_cardData == null)
			{
				_cardData = new ItemCardData();
			}
			_cardData.m_cardIsAdd = value;
		}
	}

	public string m_CustomItemName
	{
		get
		{
			return _customData?.m_CustomItemName ?? "";
		}
		set
		{
			if (_customData == null)
			{
				_customData = new ItemCustomData();
			}
			_customData.m_CustomItemName = value;
		}
	}

	public string m_CustomItemDes
	{
		get
		{
			return _customData?.m_CustomItemDes ?? "";
		}
		set
		{
			if (_customData == null)
			{
				_customData = new ItemCustomData();
			}
			_customData.m_CustomItemDes = value;
		}
	}

	public string m_CoverName
	{
		get
		{
			return _customData?.m_CoverName ?? "";
		}
		set
		{
			if (_customData == null)
			{
				_customData = new ItemCustomData();
			}
			_customData.m_CoverName = value;
		}
	}

	public bool IsEquip_NOS => GetEquip() != null;

	public bool IsEquiped_NOS
	{
		get
		{
			if (IsEquip_NOS && GetSlot() < 12)
			{
				return GetSlot() != -1;
			}
			return false;
		}
	}

	public bool CanEquip_NOS
	{
		get
		{
			if (IsEquip_NOS)
			{
				return (_equipData?.m_Durability ?? 0) > 0;
			}
			return false;
		}
	}

	public bool CanRepair_NOS
	{
		get
		{
			if (IsEquip_NOS)
			{
				return (_equipData?.m_Durability ?? 0) < Tools.GetTSDByQuaAndLvl(2, m_pProtoId);
			}
			return false;
		}
	}

	public int Amount_NOS => GetOverlap();

	public int MaxTenacity_NOS
	{
		get
		{
			if (_equipData == null || _equipData.m_MaxTenacity <= 0)
			{
				return Tools.GetTSDByQuaAndLvl(0, m_pProtoId, m_Quality, m_Level);
			}
			return _equipData.m_MaxTenacity;
		}
	}

	public int MaxSharp_NOS => Tools.GetTSDByQuaAndLvl(1, m_pProtoId, m_Quality, m_Level) + MaxTenacity_NOS;

	public int MaxDurability_NOS => Tools.GetTSDByQuaAndLvl(2, m_pProtoId);

	public float TenacityProportion_NOS => (float)(_equipData?.m_Tenacity ?? 0) / (float)MaxTenacity_NOS;

	public float SharpProportion_NOS => (float)(_equipData?.m_Sharp ?? 0) / (float)MaxSharp_NOS;

	public int Fight
	{
		get
		{
			return _iFighting;
		}
		set
		{
			_iFighting = value;
		}
	}

	private string GetName()
	{
		if (GetItemPro() == null)
		{
			return "";
		}
		if (_customData != null && !string.IsNullOrEmpty(_customData.m_CoverName))
		{
			return _customData.m_CoverName;
		}
		SetEntryTitle();
		string text = ((_customData == null || string.IsNullOrEmpty(_customData.m_CustomItemName)) ? ((Name_Entry.Equals("") ? "" : (Name_Entry + "·")) + Stringlang.GetStr(GetItemPro().nameId)) : _customData.m_CustomItemName);
		if (GetItemPro().type == 4 && GetItemPro().subType == 19 && _equipData != null && _equipData.m_WordEntryList.Count == 1)
		{
			WordEntryItem wordEntryItem = _equipData.m_WordEntryList[0];
			if (wordEntryItem != null)
			{
				WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(wordEntryItem.id);
				if (wordEntryTypeFromWordId != null)
				{
					text = GetPartTypeName((WordEntryType.PARTTYPE)wordEntryTypeFromWordId.partType) + text;
				}
			}
		}
		if (GetItemPro().type == 3 && GetItemPro().subType == 13)
		{
			text = GetPartTypeName((WordEntryType.PARTTYPE)GetItemPro().partType) + text;
		}
		if (GetItemPro().type == 6 && GetItemPro().subType > 1 && GetItemPro().subType <= 5)
		{
			text = Stringlang.GetStr(GetItemPro().nameId);
		}
		return text;
	}

	private string GetPartTypeName(WordEntryType.PARTTYPE parttype)
	{
		return parttype switch
		{
			WordEntryType.PARTTYPE.PT_WUQI => LocalString.title_wuqi + "·", 
			WordEntryType.PARTTYPE.PT_FANGJU => LocalString.title_fangju + "·", 
			WordEntryType.PARTTYPE.PT_PEISHI => LocalString.peishi + "·", 
			_ => "", 
		};
	}

	private string GetNameNew()
	{
		if (_customData != null && !string.IsNullOrEmpty(_customData.m_CoverName))
		{
			return _customData.m_CoverName;
		}
		SetEntryTitle();
		if (_customData != null && !string.IsNullOrEmpty(_customData.m_CustomItemName))
		{
			return _customData.m_CustomItemName;
		}
		if (Stringlang.GetStr(GetItemPro().nameId).Equals(""))
		{
			return Name_Entry;
		}
		return Stringlang.GetStr(GetItemPro().nameId);
	}

	public Sprite IconBGNotEquip_NOS()
	{
		return Tools.GetIconByQua(m_Quality);
	}

	public Sprite IconBGEquip_NOS()
	{
		return Tools.GetEquipBGByQua((GetEquip().partTypeId > 1) ? 1 : 0, m_Quality);
	}

	public Sprite Icon_NOS()
	{
		if (Proto_NOS().type == 1 && Proto_NOS().subType == 11)
		{
			return Tools.GetIconSprite(IconType.IT_Shangchengicon, Proto_NOS().miscvalue1);
		}
		return Tools.GetIconSprite(IconType.IT_ITEM, Proto_NOS().icon);
	}

	public Sprite QualityIcon_NOS()
	{
		return Tools.GetIconSprite(IconType.IT_QUALITY, m_Quality.ToString());
	}

	public Sprite WeaponTypeIcon_NOS()
	{
		if (IsEquip_NOS && GetEquip().partTypeId < 8)
		{
			return Tools.GetIconSprite(IconType.IT_WEAPONTYPE, GetEquip().subTypeId.ToString());
		}
		return null;
	}

	public Sprite ItemTypeIcon_NOS()
	{
		string arg = "1";
		string arg2 = Proto_NOS().type.ToString();
		string arg3 = Proto_NOS().subType.ToString();
		if (Proto_NOS().itemId >= 13001 && Proto_NOS().itemId <= 14000)
		{
			arg = "1";
		}
		else if (Proto_NOS().itemId >= 25001 && Proto_NOS().itemId <= 26000)
		{
			arg = "2";
		}
		else if (Proto_NOS().itemId >= 29001 && Proto_NOS().itemId <= 30000)
		{
			arg = "3";
		}
		else if (Proto_NOS().itemId >= 17001 && Proto_NOS().itemId <= 18000)
		{
			arg = "4";
		}
		else if (Proto_NOS().itemId >= 40001 && Proto_NOS().itemId <= 42000)
		{
			arg = "5";
		}
		else if (Proto_NOS().itemId >= 14001 && Proto_NOS().itemId <= 15000)
		{
			arg = "6";
		}
		else if (Proto_NOS().itemId >= 37001 && Proto_NOS().itemId <= 38000)
		{
			arg2 = "2";
			arg3 = "2";
			arg = "1";
		}
		else if (Proto_NOS().itemId >= 65001 && Proto_NOS().itemId <= 66000)
		{
			arg2 = "2";
			arg3 = "2";
			arg = "2";
		}
		if (Proto_NOS().type == 3 && Proto_NOS().subType != 1 && Proto_NOS().subType != 2 && Proto_NOS().subType != 3 && Proto_NOS().subType != 4 && Proto_NOS().subType != 24)
		{
			arg3 = "100";
		}
		string iconName = $"{arg2}_{arg3}_{arg}";
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_ITEMOTHER, iconName);
		if (iconSprite == null)
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_ITEMOTHER, "default");
		}
		return iconSprite;
	}

	public void InitFilterType()
	{
		if (filterType != 0)
		{
			return;
		}
		for (int i = 0; i < Tools.FilterList.Length; i++)
		{
			if (Tools.FilterList[i] == null)
			{
				continue;
			}
			for (int j = 0; j < Tools.FilterList[i].Values.Count; j++)
			{
				foreach (ItemType item in Tools.FilterList[i][j])
				{
					if (m_pProto.type == item.type && m_pProto.subType == item.subtype)
					{
						filterType = i;
						filterTypesubType = j;
						return;
					}
				}
			}
		}
	}

	public ItemPrototype Proto_NOS()
	{
		if (m_pProto == null)
		{
			m_pProto = GetItemPro();
		}
		return m_pProto;
	}

	public ItemEquip GetEquip()
	{
		if (ItemEquip.mTemplateList.ContainsKey(m_pProtoId))
		{
			return ItemEquip.mTemplateList[m_pProtoId];
		}
		return null;
	}

	public ItemPrototype GetItemPro()
	{
		if (m_pProto == null)
		{
			m_pProto = ItemPrototype.GetItemPrototype(m_pProtoId);
		}
		return m_pProto;
	}

	public Item(long id, int slot, int count)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(id);
		if (itemPrototype != null)
		{
			Create(itemPrototype);
			SetSlot(slot);
			SetOverlap(count);
		}
	}

	public Item()
	{
	}

	public int GetOverlap()
	{
		return nOverlap;
	}

	public void SetOverlap(int num)
	{
		nOverlap = num;
	}

	public void RefreshEquipWeiLi(int weili)
	{
		if (GetEquip() != null && GetEquip().partTypeId == 1)
		{
			EquipData.weaponWeiLi = ((weili == 0) ? UnityEngine.Random.Range(GetEquip().weiliMin, GetEquip().weiliMax) : weili);
		}
	}

	public int GetEquipWeaponWeiLi(int guid)
	{
		return (int)((double)(_equipData?.weaponWeiLi ?? 0) * power_up);
	}

	public void Create(ItemPrototype pItemPrototype, int weili = 0, int quality = -1)
	{
		if (pItemPrototype != null)
		{
			m_pProtoId = pItemPrototype.itemId;
			nOverlap = 1;
			RefreshEquipWeiLi(weili);
			CreateData(quality);
		}
	}

	public void CreateData(int quality, int level, Dictionary<int, int> baseAttri, List<WordEntryItem> words, Dictionary<int, int> randomAttri)
	{
		EquipData.m_BaseAttri.Clear();
		EquipData.m_RandomAttri.Clear();
		EquipData.m_WordEntryList.Clear();
		m_Quality = quality;
		m_Level = level;
		foreach (KeyValuePair<int, int> item in baseAttri)
		{
			if (item.Value != 0)
			{
				EquipData.m_BaseAttri.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<int, int> item2 in randomAttri)
		{
			if (item2.Value != 0)
			{
				EquipData.m_RandomAttri.Add(item2.Key, item2.Value);
			}
		}
		EquipData.m_WordEntryList = words;
		if (GetEquip() != null)
		{
			EquipData.m_Tenacity = MaxTenacity_NOS;
			EquipData.m_Sharp = MaxSharp_NOS;
			EquipData.m_Durability = MaxDurability_NOS;
			EquipData.m_WordEntryList = CreateOrWashWordEntry();
		}
	}

	public void CreateData(Item item)
	{
		m_UniqueId = item.m_UniqueId;
		equipedNpcId = item.equipedNpcId;
		m_pProtoId = item.m_pProtoId;
		m_Quality = item.m_Quality;
		m_Level = item.m_Level;
		nOverlap = item.GetOverlap();
		power_up = item.power_up;
		m_MastBeDuoQu = item.m_MastBeDuoQu;
		if (item._equipData != null)
		{
			EquipData.weaponWeiLi = item._equipData.weaponWeiLi;
			EquipData.m_Tenacity = item._equipData.m_Tenacity;
			EquipData.m_Sharp = item._equipData.m_Sharp;
			EquipData.m_Durability = item._equipData.m_Durability;
			EquipData.m_Intensify = item._equipData.m_Intensify;
			if (item._equipData.m_BaseAttri != null)
			{
				foreach (KeyValuePair<int, int> item2 in item._equipData.m_BaseAttri)
				{
					EquipData.m_BaseAttri[item2.Key] = item2.Value;
				}
			}
			if (item._equipData.m_RandomAttri != null)
			{
				foreach (KeyValuePair<int, int> item3 in item._equipData.m_RandomAttri)
				{
					EquipData.m_RandomAttri[item3.Key] = item3.Value;
				}
			}
			EquipData.m_WordEntryList?.Clear();
			if (item._equipData.m_WordEntryList != null)
			{
				foreach (WordEntryItem wordEntry in item._equipData.m_WordEntryList)
				{
					EquipData.m_WordEntryList.Add(wordEntry.Copy());
				}
			}
		}
		if (item._customData != null)
		{
			CustomData.m_CustomItemName = item._customData.m_CustomItemName;
			CustomData.m_CustomItemDes = item._customData.m_CustomItemDes;
			CustomData.m_CoverName = item._customData.m_CoverName;
		}
	}

	public void CreateData(int quality = -1, int level = -1)
	{
		if (_equipData != null)
		{
			_equipData.m_BaseAttri.Clear();
			_equipData.m_RandomAttri.Clear();
		}
		ItemPrototype itemPro = GetItemPro();
		if (itemPro == null)
		{
			return;
		}
		m_Quality = ((quality == -1) ? BaseProbability.GetProbabilityById(itemPro.quality) : quality);
		m_Level = ((level == -1) ? BaseProbability.GetProbabilityById(itemPro.levelPro) : level);
		Dictionary<FormulaBaseAttri, int> dictionary = new Dictionary<FormulaBaseAttri, int>();
		foreach (FormulaBaseAttri item2 in FormulaBaseAttri.GetInfoListByGroupId(itemPro.randomgroupid))
		{
			if (item2.rate == m_Quality)
			{
				dictionary.Add(item2, item2.chance);
			}
		}
		foreach (FormulaBaseAttri item3 in Tools.RandomMuti(dictionary, itemPro.randomattricount))
		{
			int num = UnityEngine.Random.Range(item3.minRandom, item3.maxRandom);
			if (num != 0)
			{
				EquipData.m_RandomAttri.Add(item3.attriType, num);
			}
		}
		int num2 = (m_Level + 1) * 10 + (m_Quality + 1);
		foreach (FormulaBaseAttri item4 in FormulaBaseAttri.GetInfoListByGroupId(itemPro.attributeId))
		{
			if (item4.rate == num2)
			{
				int num3 = UnityEngine.Random.Range(item4.minRandom, item4.maxRandom);
				if (num3 != 0)
				{
					EquipData.m_BaseAttri[item4.attriType] = num3;
				}
			}
		}
		EquipData.m_WordEntryList = CreateOrWashWordEntry();
		switch ((ItemPrototype._CLASS)itemPro.type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			if (GetEquip() != null)
			{
				EquipData.m_Tenacity = Tools.GetTSDByQuaAndLvl(0, m_pProtoId, m_Quality, m_Level);
				EquipData.m_Sharp = Tools.GetTSDByQuaAndLvl(1, m_pProtoId, m_Quality, m_Level);
				EquipData.m_Durability = Tools.GetTSDByQuaAndLvl(2, m_pProtoId);
			}
			break;
		case ItemPrototype._CLASS.C_QUEST:
		{
			if (itemPro.subType == 6 && int.TryParse(itemPro.miscvalue3, out var result) && result == 1)
			{
				m_ChuShiRandomNpcId = NpcPrototype.RandomChuShiNpc();
			}
			break;
		}
		case ItemPrototype._CLASS.C_USEABLE:
			switch ((ItemPrototype._SUB_CLASS)itemPro.subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
			case ItemPrototype._SUB_CLASS.SC_BELT:
			case ItemPrototype._SUB_CLASS.SC_RING:
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
			case ItemPrototype._SUB_CLASS.SC_MA:
			{
				if (string.IsNullOrEmpty(itemPro.miscvalue2) || itemPro.miscvalue2.Equals("0"))
				{
					break;
				}
				int[][] itemMiscvalue2Int = Tools.GetItemMiscvalue2Int3(itemPro.miscvalue2);
				for (int j = 0; j < itemMiscvalue2Int.Length; j++)
				{
					if (itemMiscvalue2Int[j].Length >= 2 && itemMiscvalue2Int[j][1] != 0)
					{
						EquipData.m_BaseAttri.TryAdd(itemMiscvalue2Int[j][0], itemMiscvalue2Int[j][1]);
					}
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				EquipData.m_Durability = Tools.GetFishRodDurability(m_Level);
				break;
			case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
			{
				string miscvalue = itemPro.miscvalue2;
				if (!Tools.IsStrAvailable(miscvalue))
				{
					break;
				}
				Mystique info = Mystique.GetInfo(int.Parse(miscvalue));
				if (info.type != 2)
				{
					break;
				}
				int[] array = Mystique.ParseMifaEffect(info);
				for (int i = 0; i < array.Length; i++)
				{
					WordEntry wordEntry = WordEntry.GetWordEntry(array[i]);
					if (wordEntry != null)
					{
						WordEntryItem item = new WordEntryItem(array[i], UnityEngine.Random.Range(wordEntry.min, wordEntry.max + 1));
						EquipData.m_WordEntryList.Add(item);
					}
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
			case ItemPrototype._SUB_CLASS.SC_SHOE:
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
			case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
			case ItemPrototype._SUB_CLASS.SC_EQUIP_END:
			case ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD:
			case ItemPrototype._SUB_CLASS.SC_SPECIAL_ATTRIVALUE:
			case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
				break;
			}
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
			break;
		}
	}

	public void SetSlot(int iSlot)
	{
		m_slot = iSlot;
	}

	public int GetSlot()
	{
		return m_slot;
	}

	public void ModTenacity(int value)
	{
		EquipData.m_Tenacity += value;
		EquipData.m_Tenacity = Mathf.Clamp(EquipData.m_Tenacity, 0, MaxTenacity_NOS);
	}

	public void ModSharp(int value)
	{
		EquipData.m_Sharp += value;
		EquipData.m_Sharp = Mathf.Clamp(EquipData.m_Sharp, 0, MaxSharp_NOS);
	}

	public void Intensify()
	{
		EquipData.m_Intensify = Mathf.Clamp(EquipData.m_Intensify + 1, 0, 9);
		ModTenacity(-20);
		ModSharp(20);
	}

	public bool Repair()
	{
		int num = Mathf.FloorToInt((float)Proto_NOS().cost * (0.3f + (float)(_equipData?.m_Intensify ?? 0) * 0.05f));
		if (num > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -num);
		EquipData.m_Durability = MaxDurability_NOS;
		return true;
	}

	public int RepairPrice()
	{
		return Mathf.FloorToInt((float)Proto_NOS().cost * (0.3f + (float)(_equipData?.m_Intensify ?? 0) * 0.05f));
	}

	public void ConsumeDurability(bool weapon = true)
	{
		if (!IsEquip_NOS)
		{
			return;
		}
		int num = -1;
		if (weapon)
		{
			num = 250;
		}
		else
		{
			ItemEquip equip = GetEquip();
			switch ((ItemEquip.EQUIP_PART)equip.partTypeId)
			{
			case ItemEquip.EQUIP_PART.EP_ARMOR:
				switch ((ItemEquip.EQUIP_SUBTYPE)equip.subTypeId)
				{
				case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START:
					num = 200;
					break;
				case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt:
				case ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe:
					num = 600;
					break;
				}
				break;
			case ItemEquip.EQUIP_PART.EP_JEWELRY:
				num = 2000;
				break;
			}
		}
		if (num >= 0)
		{
			int num2 = Mathf.CeilToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.NaijiuXiaohao, num));
			num2 += Mathf.CeilToInt(WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WuQiNaijiuXiaohao, num));
			num -= num2;
			if (num >= 0 && ++EquipData.m_UseTime >= num)
			{
				EquipData.m_Durability--;
				DebugManager.ExDebugLogErrorFormat("物品ID：{0},名字：{1},耐久度-1，当前剩余耐久度：{2}", m_pProtoId, Name_NOS, EquipData.m_Durability);
				EquipData.m_UseTime = 0;
			}
		}
	}

	private void SetEntryTitle()
	{
		bool flag = false;
		if (ItemEquip.mTemplateList.ContainsKey(m_pProtoId) || (Proto_NOS().type == 3 && Proto_NOS().subType == 13))
		{
			flag = true;
		}
		if (!flag || _equipData == null)
		{
			return;
		}
		if (firstCreate)
		{
			firstCreate = false;
		}
		string text = "";
		Dictionary<int, List<WordEntryItem>> dictionary = new Dictionary<int, List<WordEntryItem>>();
		for (int i = 0; i < _equipData.m_WordEntryList.Count; i++)
		{
			int num = 0;
			num = WordEntryLooter.Instance.GetTitle(_equipData.m_WordEntryList[i].id);
			WordEntryTitle value = new WordEntryTitle();
			if (WordEntryTitle.mTemplateList.TryGetValue(num, out value))
			{
				if (!dictionary.ContainsKey(value.type))
				{
					List<WordEntryItem> list = new List<WordEntryItem>();
					list.Add(_equipData.m_WordEntryList[i]);
					dictionary[value.type] = list;
				}
				else
				{
					dictionary[value.type].Add(_equipData.m_WordEntryList[i]);
				}
			}
		}
		long num2 = 0L;
		foreach (KeyValuePair<int, List<WordEntryItem>> item in dictionary)
		{
			if (item.Value.Count <= 1)
			{
				text += Stringlang.GetStr(WordEntryTitle.mTemplateList[WordEntryLooter.Instance.GetTitle(item.Value[0].id)].name);
				continue;
			}
			int num3 = 0;
			for (int j = 0; j < item.Value.Count; j++)
			{
				if (j == 0)
				{
					num2 = item.Value[j].id;
				}
				num2 = ((item.Value[j].Quality_NOS() >= num3) ? ((item.Value[j].Quality_NOS() > num3) ? item.Value[j].id : ((WordEntryTitle.mTemplateList[WordEntryLooter.Instance.GetTitle(item.Value[j].id)].type > WordEntryTitle.mTemplateList[WordEntryLooter.Instance.GetTitle(num2)].type) ? item.Value[j].id : num2)) : num2);
			}
			text += Stringlang.GetStr(WordEntryTitle.mTemplateList[WordEntryLooter.Instance.GetTitle(num2)].name);
		}
		Name_Entry = text;
	}

	public void ReplaceWordItem(List<WordEntryItem> words)
	{
		EquipData.m_WordEntryList.Clear();
		foreach (WordEntryItem word in words)
		{
			EquipData.m_WordEntryList.Add(word);
		}
	}

	public List<WordEntryItem> CreateOrWashWordEntry(Dictionary<long, int> m_Mod)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		int count = UnityEngine.Random.Range(GetItemPro().wordentrycountMin, GetItemPro().wordentrycountMax + 1);
		if (m_Quality == 0)
		{
			count = 0;
		}
		list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, m_Mod, WordEntryLooter.CreateHighWordEntryType.None, -1L, null, (WordEntryType.PARTTYPE)GetItemPro().partType);
		EquipData.m_WordEntryList = list;
		return list;
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int min, int max)
	{
		int count = UnityEngine.Random.Range(min, max);
		return WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.None, -1L, null, (WordEntryType.PARTTYPE)GetItemPro().partType);
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int[] controlPianXiang = null)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (m_Quality <= 0 && IsEquip_NOS)
		{
			return list;
		}
		int count = UnityEngine.Random.Range(GetItemPro().wordentrycountMin, GetItemPro().wordentrycountMax + 1);
		if (m_IsFromFabrication)
		{
			if (m_FabricationLivingType == LivingType.L_SMELT)
			{
				list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.LianQi, -1L, null, (WordEntryType.PARTTYPE)GetItemPro().partType);
			}
			else if (m_FabricationLivingType == LivingType.L_DAB)
			{
				list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.QiaoShou, -1L, null, (WordEntryType.PARTTYPE)GetItemPro().partType);
			}
			else if (m_FabricationLivingType == LivingType.L_SEW)
			{
				list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.FengRen, -1L, null, (WordEntryType.PARTTYPE)GetItemPro().partType);
			}
		}
		else
		{
			list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, GetItemPro().wordentrygroup, count, WordEntryLooter.CreateHighWordEntryType.None, -1L, controlPianXiang, (WordEntryType.PARTTYPE)GetItemPro().partType);
		}
		EquipData.m_WordEntryList = list;
		return list;
	}

	public List<WordEntryItem> CreateOrWashWordEntry(int wordGroup)
	{
		List<WordEntryItem> list = new List<WordEntryItem>();
		int count = UnityEngine.Random.Range(GetItemPro().wordentrycountMin, GetItemPro().wordentrycountMax + 1);
		list = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, wordGroup, count, WordEntryLooter.CreateHighWordEntryType.None, -1L);
		EquipData.m_WordEntryList = list;
		return list;
	}

	public override int GetHashCode()
	{
		return m_pProtoId.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Item other = obj as Item;
		return Equals(other);
	}

	public bool Equals(Item other)
	{
		if (other == null)
		{
			return base.Equals(other);
		}
		if (this == other)
		{
			return true;
		}
		return m_pProtoId == other.m_pProtoId;
	}

	public int GetPrice()
	{
		ItemPrototype itemPro = GetItemPro();
		return (int)(ItemPrototype.GetCostFactor(m_pProtoId) * (float)itemPro.cost);
	}

	public int GetSellPrice(bool isSell = true)
	{
		ItemPrototype itemPrototype = Proto_NOS();
		float num = itemPrototype.cost;
		int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
		int minimumValue2 = BaseProbability.GetMinimumValue(itemPrototype.levelPro);
		int value = Mathf.FloorToInt(num * (1f + (float)(m_Quality - minimumValue) * 0.15f) * (1f + (float)(m_Level - minimumValue2) * 0.4f));
		if (ShopViewNew.Instance != null)
		{
			value += ShopViewNew.Instance.GetNpcEntity().GetShopItemPrice(itemPrototype.itemId);
		}
		if (isSell)
		{
			PlayerController.Instance?.GetAttriGainAdditionRand(68, ref value);
		}
		else
		{
			int value2 = -value;
			PlayerController.Instance?.GetAttriConsumeReduceRand(68, ref value2);
			value = -value2;
		}
		return value;
	}

	public string GetParseName(string type, string id)
	{
		string result = string.Empty;
		switch (type)
		{
		case "1":
			result = Tools.GetItemEquipDes((ItemEquip.EQUIP_PART)int.Parse(id));
			break;
		case "2":
			result = ItemPrototype.GetNameStr(int.Parse(id), mbUseQuaColor: false);
			break;
		case "3":
			result = Stringlang.GetStr(JingMai_node_pos.GetInfoByJingMaiType(int.Parse(id)).desc);
			break;
		case "4":
			switch ((QiguanType)int.Parse(id))
			{
			case QiguanType.QT_XinZang:
				result = LocalString.xin;
				break;
			case QiguanType.QT_Pi:
				result = LocalString.pi;
				break;
			case QiguanType.QT_Fei:
				result = LocalString.fei;
				break;
			case QiguanType.QT_Gan:
				result = LocalString.gan;
				break;
			case QiguanType.QT_Shen:
				result = LocalString.shen;
				break;
			}
			break;
		case "5":
			result = JingMai_node.GetNameStr(int.Parse(id));
			break;
		case "6":
			result = LocalStringArray.taoluDes[(TAOLU_TYPE)int.Parse(id)];
			break;
		case "7":
			result = Tools.GetItemEquipDes((ItemEquip.EQUIP_PART)int.Parse(id));
			break;
		case "8":
			result = SpellPrototype.GetNameStr(int.Parse(id));
			break;
		case "9":
			result = LocalStringArray.taoluDes[(TAOLU_TYPE)int.Parse(id)];
			break;
		case "10":
			result = Stringlang.GetStr(LianZhao_node.GetInfoById(int.Parse(id)).nameId);
			break;
		}
		return result;
	}

	public StringBuilder GetLivingDes(string[] subArray, ref StringBuilder tempSb)
	{
		for (int i = 0; i < subArray.Length; i++)
		{
			if (i == subArray.Length - 1)
			{
				tempSb.AppendFormat("{0}", LocalStringArray.livingTypeDes[subArray[i]]);
			}
			else
			{
				tempSb.AppendFormat("{0}、", LocalStringArray.livingTypeDes[subArray[i]]);
			}
		}
		return tempSb;
	}

	public string GetLivingDes(string misc3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = misc3.Split('&');
		string[] array2 = array[1].Split("|");
		string key = array[0];
		string text = LocalStringArray.miscValue3Des[key];
		for (int i = 0; i < array2.Length; i++)
		{
			if (i == array2.Length - 1)
			{
				stringBuilder.AppendFormat("{0}", LocalStringArray.livingTypeDes[array2[i]]);
			}
			else
			{
				stringBuilder.AppendFormat("{0}、", LocalStringArray.livingTypeDes[array2[i]]);
			}
		}
		return text.Replace("@", stringBuilder.ToString());
	}

	public string GetSubType12And13Des(string misc3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = misc3.Split('&');
		string[] array2 = array[1].Split('|');
		string text = array[0];
		string text2 = LocalStringArray.miscValue3Des[text];
		for (int i = 0; i < array2.Length; i++)
		{
			if (i == array2.Length - 1)
			{
				stringBuilder.AppendFormat("{0}", GetParseName(text, array2[i]));
			}
			else
			{
				stringBuilder.AppendFormat("{0}、", GetParseName(text, array2[i]));
			}
		}
		return text2.Replace("@", stringBuilder.ToString());
	}

	public string GetSubType456Des(string misc2, string misc1, string misc3)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(LocalString.afterusing);
		string[] array = misc2.Split('|');
		List<int> list = new List<int> { 2, 3, 33, 83 };
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('&');
			int.TryParse(array2[0], out var result);
			string text = ((!list.Contains(result)) ? LocalString.add : LocalString.revery);
			string text2 = "";
			if (array2[2] == "1")
			{
				text2 = "%";
			}
			if (LocalStringArray.bagTypeName.ContainsKey(array2[0]))
			{
				stringBuilder.AppendFormat("{0}{1}{2}{3}", LocalStringArray.bagTypeName[array2[0]], text, array2[1], text2);
			}
			else
			{
				stringBuilder.AppendFormat("{0}{1}{2}{3}", LocalStringArray.m_AttrName[int.Parse(array2[0])], text, array2[1], text2);
			}
		}
		if (Tools.IsStrAvailable(misc1))
		{
			string[] array3 = misc1.Split("&")[1].Split("|");
			if (array3[2] == "<")
			{
				stringBuilder.AppendFormat(LocalString.limitusetime2, array3[3]);
			}
		}
		if (Tools.IsStrAvailable(misc3))
		{
			string[] array4 = misc3.Split("|");
			if (array4[0] == "0")
			{
				string[] array5 = array4[1].Split("&");
				int.TryParse(array5[0], out var result2);
				string text3 = ((!list.Contains(result2)) ? LocalString.add : LocalString.revery);
				string text4 = ((array5[2] == "0") ? "" : "%");
				if (LocalStringArray.bagTypeName.ContainsKey(array5[0]))
				{
					stringBuilder.AppendFormat("{0}{1}{2}{3}{4}", LocalString.firstuse, text3, array5[1], text4, LocalStringArray.bagTypeName[array5[0]]);
				}
				else
				{
					stringBuilder.AppendFormat("{0}{1}{2}{3}{4}", LocalString.firstuse, text3, array5[1], text4, LocalStringArray.m_AttrName[int.Parse(array5[0])]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public string GetItemMiscvaluePurpose()
	{
		ItemPrototype itemPrototype = Proto_NOS();
		ItemPrototype._CLASS type = (ItemPrototype._CLASS)itemPrototype.type;
		ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)itemPrototype.subType;
		string miscvalue = itemPrototype.miscvalue1;
		string miscvalue2 = itemPrototype.miscvalue2;
		string miscvalue3 = itemPrototype.miscvalue3;
		sb.Clear();
		switch (type)
		{
		case ItemPrototype._CLASS.C_QUEST:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				sb.Append(LocalString.infoaftershowing);
				break;
			}
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_WEAPON:
				if (Tools.IsStrAvailable(miscvalue3))
				{
					sb.Append(GetLivingDes(miscvalue3));
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_ARMOR:
				if (Tools.IsStrAvailable(miscvalue3))
				{
					sb.Append(GetLivingDes(miscvalue3));
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_SHOE:
				if (Tools.IsStrAvailable(miscvalue3))
				{
					sb.Append(GetLivingDes(miscvalue3));
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_BELT:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat("{0}{1}%", LocalString.fishratio, int.Parse(miscvalue2));
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat(LocalString.forjingmai);
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_MA:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat(LocalString.forliving2, (float)int.Parse(miscvalue2) / 100f);
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.Append(LocalString.forliving + ", ");
					string[] array = miscvalue2.Split('|');
					for (int k = 0; k < array.Length; k++)
					{
						string[] array2 = array[k].Split('&');
						if (k == array.Length - 1)
						{
							sb.AppendFormat(LocalString.ratioup, LocalStringArray.QualityDes[int.Parse(array2[0])], (float)int.Parse(array2[1]) / 100f);
						}
						else
						{
							sb.AppendFormat(LocalString.ratioup + "\n", LocalStringArray.QualityDes[int.Parse(array2[0])], (float)int.Parse(array2[1]) / 100f);
						}
					}
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_SHIZHUANG:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat(LocalString.forjingmai);
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_EQUIP_END:
				if (Tools.IsStrAvailable(miscvalue3))
				{
					sb.Append(GetSubType12And13Des(miscvalue3));
				}
				else
				{
					sb.Append(LocalString.forjingmaiwuzang);
				}
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat(LocalString.addcitiao, (float)int.Parse(miscvalue2) / 100f);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD:
				if (Tools.IsStrAvailable(miscvalue3))
				{
					sb.Append(GetSubType12And13Des(miscvalue3));
				}
				else
				{
					sb.Append(LocalString.duanzao);
				}
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.AppendFormat(LocalString.addcitiao, (float)int.Parse(miscvalue2) / 100f);
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
				sb.Append(LocalString.forlevelup);
				break;
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
				sb.Append(LocalString.forlingwu);
				break;
			case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
			{
				int num = int.Parse(miscvalue2) / 100;
				sb.Append(string.Format(LocalString.fortiangong, num));
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAO_JU:
				sb.Append(LocalString.forwuxue);
				break;
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
				sb.Append(LocalString.forwuxue);
				break;
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
				sb.Append(LocalString.forwuxue);
				break;
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
				sb.Append(LocalString.forliving3);
				break;
			case ItemPrototype._SUB_CLASS.SC_CHUILIAN:
				sb.Append(LocalString.forchuilian);
				break;
			}
			break;
		case ItemPrototype._CLASS.C_USEABLE:
			switch (subType)
			{
			case ItemPrototype._SUB_CLASS.SC_SHOE:
				sb.Append(LocalString.cangiveother);
				break;
			case ItemPrototype._SUB_CLASS.SC_BELT:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.Append(GetSubType456Des(miscvalue2, miscvalue, miscvalue3));
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_RING:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.Append(GetSubType456Des(miscvalue2, miscvalue, miscvalue3));
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_NECKLACE:
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.Append(GetSubType456Des(miscvalue2, miscvalue, miscvalue3));
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_TRESURE:
			case ItemPrototype._SUB_CLASS.SC_MIJI_UPGRADE:
			{
				string[] array;
				string[] array2;
				string add;
				if (Tools.IsStrAvailable(miscvalue2))
				{
					sb.Append(LocalString.afterusing);
					array = miscvalue2.Split('|');
					for (int i = 0; i < array.Length; i++)
					{
						array2 = array[i].Split('&');
						add = LocalString.add;
						string text = "";
						if (array2[2] == "1")
						{
							text = "%";
						}
						if (LocalStringArray.bagTypeName.ContainsKey(array2[0]))
						{
							sb.AppendFormat("{0}{1}{2}{3}\n", LocalStringArray.bagTypeName[array2[0]], add, array2[1], text);
						}
						else
						{
							int value = int.Parse(array2[1]);
							PlayerController.Instance?.GetAttriGainAdditionRand(int.Parse(array2[0]), ref value);
							sb.AppendFormat("{0}{1}{2}{3}\n", LocalStringArray.m_AttrName[int.Parse(array2[0])], add, value, text);
						}
					}
				}
				if (!Tools.IsStrAvailable(miscvalue3))
				{
					break;
				}
				array = miscvalue3.Split('|');
				add = ((array[0] == "0") ? LocalString.firstuse2 : LocalString.afterusing);
				sb.Append(add);
				array2 = array[1].Split('|');
				for (int j = 0; j < array2.Length; j++)
				{
					string[] array3 = array2[j].Split('&');
					add = LocalString.add;
					string text = "";
					if (array2[2] == "1")
					{
						text = "%";
					}
					sb.AppendFormat("{0}{1}{2}{3}\n", LocalStringArray.m_AttrName[int.Parse(array3[0])], add, array3[1], text);
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_PENDANT:
				sb.AppendFormat(LocalString.learnafterusing, DataManager.GetStringLangById(itemPrototype.nameId));
				break;
			case ItemPrototype._SUB_CLASS.SC_MA:
				sb.Append(LocalString.cangiveother);
				break;
			case ItemPrototype._SUB_CLASS.SC_CHENGHAO:
				sb.Append(string.Format(LocalString.forfishing, int.Parse(miscvalue2)));
				break;
			case ItemPrototype._SUB_CLASS.SC_QINGGONG_UPGRADE:
				sb.Append(string.Format(LocalString.forwuxue2, Name_NOS));
				break;
			case ItemPrototype._SUB_CLASS.SC_TGT_CGL:
			{
				if (Tools.IsStrAvailable(miscvalue2) && int.TryParse(miscvalue2, out var result5))
				{
					Mystique info = Mystique.GetInfo(result5);
					if (info == null)
					{
						break;
					}
					if (info.type == 1)
					{
						sb.AppendFormat(LocalString.learnafterusing2, Stringlang.GetStr(info.name), LocalStringArray.livingTypeDes[info.subtype.ToString()]);
						Mystique info2 = Mystique.GetInfo(int.Parse(info.useEffect));
						Mystique.ParseMishuEffect(info2);
						string mishuEffectResultString = Mystique.GetMishuEffectResultString(info2);
						sb.Append(LocalString.endow + mishuEffectResultString);
					}
					else if (info.type == 2)
					{
						sb.AppendFormat(LocalString.learnafterusing2, Stringlang.GetStr(info.name), LocalStringArray.livingTypeDes[info.subtype.ToString()]);
						if (!string.IsNullOrEmpty(info.useEffect2) && int.TryParse(info.useEffect2, out var result6))
						{
							Mystique info3 = Mystique.GetInfo(result6);
							sb.Append(LocalString.endow + Mystique.GetMishuEffectResultString(info3));
						}
					}
					else if (info.type == 3)
					{
						sb.AppendFormat(LocalString.learnafterusing3, Stringlang.GetStr(Mystique.GetInfo(int.Parse(miscvalue2)).name));
					}
				}
				else
				{
					sb.Append(LocalString.forliving);
				}
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
				if (_equipData == null || !_equipData.m_IsCuiQu)
				{
					sb.Append(string.Format(LocalString.destoryequip, GetTianGongTuNengLiZhi()));
				}
				else
				{
					sb.Append(string.Format(LocalString.destoryequip2, GetTianGongTuNengLiZhi()));
				}
				break;
			case ItemPrototype._SUB_CLASS.SC_MIJINODEWordEntry_MI_JUAN:
			{
				int.TryParse(Proto_NOS().miscvalue2, out var result4);
				string arg = ((result4 > LocalStringArray.taolunames.Count - 1) ? LocalStringArray.taolunames[result4] : "");
				sb.Append(string.Format(LocalString.forwuxue3, arg, Name_NOS));
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_MIFA:
			{
				int.TryParse(Proto_NOS().miscvalue2.Split("|")[1], out var result);
				int.TryParse(Proto_NOS().miscvalue2.Split("|")[0], out var result2);
				int.TryParse(Proto_NOS().miscvalue1, out var result3);
				ItemPrototype itemPrototype3 = ItemPrototype.GetItemPrototype(result3);
				sb.Append(string.Format(LocalString.forwuxue4, DataManager.GetStringLangById(itemPrototype3.nameId)) + SpellPrototype.GetNameStr(result2) + "<color=#FFDA5A>" + MiJi_node.GetNameStr(result) + "</color>");
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_CHONGWOSKILL:
			{
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(int.Parse(miscvalue2));
				sb.Append(string.Format(LocalString.getafterusing, Stringlang.GetStr(itemPrototype2.nameId)));
				break;
			}
			case ItemPrototype._SUB_CLASS.SC_MATERIAL_END:
				sb.Append(LocalString.forjingjie);
				break;
			}
			break;
		}
		return sb.ToString();
	}

	public NpcEntity GetItemFromDes()
	{
		List<NpcEntity> list = new List<NpcEntity>();
		List<ShopProto> infoListByItemId = ShopProto.GetInfoListByItemId(m_pProtoId);
		if (infoListByItemId.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < infoListByItemId.Count; i++)
		{
			string condition = infoListByItemId[i].condition;
			if (!Tools.IsStrAvailable(condition) || AnswerViewNew.IsMatchAnswerExtraConditions(condition, m_pProto.ModId))
			{
				list.AddRange(WorldManager.Instance.GetShopNpcEntityListById(infoListByItemId[i].groupId));
			}
		}
		Transform m_PlayerTransform = PlayerController.Instance.transform;
		list.Sort(delegate(NpcEntity v1, NpcEntity v2)
		{
			float num = (v1.m_DistanceSqr2Player = (v1.savePos - m_PlayerTransform.position).sqrMagnitude);
			float num2 = (v2.m_DistanceSqr2Player = (v2.savePos - m_PlayerTransform.position).sqrMagnitude);
			if (num < num2)
			{
				return 1;
			}
			return (num > num2) ? (-1) : 0;
		});
		NpcEntity result = null;
		if (list.Count > 0)
		{
			result = list[list.Count - 1];
		}
		return result;
	}

	public ulong SetUniqueId()
	{
		if (m_UniqueId == 0L)
		{
			m_UniqueId = m_ItemIdGenerator++;
		}
		return m_UniqueId;
	}

	public AttriType GetUseAttryType()
	{
		if (GetItemPro().type == 4)
		{
			if ((attriType == byte.MaxValue && GetItemPro().subType == 5) || GetItemPro().subType == 6 || GetItemPro().subType == 4)
			{
				string[] array = GetItemPro().miscvalue2.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i].Split('&')[0], out var result);
					switch (result)
					{
					case 2:
						attriType = 2;
						break;
					case 3:
						attriType = 3;
						break;
					case 33:
						attriType = 33;
						break;
					default:
						continue;
					}
					break;
				}
				if (attriType == byte.MaxValue)
				{
					attriType = 95;
				}
			}
			return (AttriType)attriType;
		}
		return AttriType.ATT_COUNT;
	}

	public float GetItemUseCD()
	{
		switch (GetUseAttryType())
		{
		case AttriType.FieldHp:
			return PlayerController.Instance.m_PlayerEntity.hpCD;
		case AttriType.FieldMp:
			return PlayerController.Instance.m_PlayerEntity.mpCD;
		case AttriType.FieldQingGong:
			return PlayerController.Instance.m_PlayerEntity.qinggongCD;
		default:
			if (GetItemPro().subType == 11)
			{
				return PlayerController.Instance.m_PlayerEntity.anqiCD;
			}
			return -1f;
		}
	}

	public float GetCurItemUseCD()
	{
		switch (GetUseAttryType())
		{
		case AttriType.FieldHp:
			return PlayerController.Instance.m_PlayerEntity.hpUseCD;
		case AttriType.FieldMp:
			return PlayerController.Instance.m_PlayerEntity.mpUseCD;
		case AttriType.FieldQingGong:
			return PlayerController.Instance.m_PlayerEntity.qinggongUseCD;
		default:
			if (GetItemPro().subType == 11)
			{
				return PlayerController.Instance.m_PlayerEntity.anqiUseCD;
			}
			return 0f;
		}
	}

	public int GetTianGongTuNengLiZhi()
	{
		if (_equipData == null || !_equipData.m_IsCuiQu)
		{
			int num = 120 + 120 * m_Level + 60 * (m_Quality - 1);
			return (num <= 120) ? 120 : num;
		}
		return GetCiTiaoNengLiZhi();
	}

	public int GetCiTiaoNengLiZhi()
	{
		int num = 0;
		if (_equipData == null)
		{
			return num;
		}
		List<WordEntryItem> list = new List<WordEntryItem>();
		list.AddRange(_equipData.m_WordEntryList);
		foreach (WordEntryItem item in list)
		{
			int num2 = item.Quality_NOS();
			if (num2 < Tools.WORD_NENGLI.Length)
			{
				num += Tools.WORD_NENGLI[num2];
			}
		}
		return num;
	}

	public float GetFuXieChengGongLv(Item addItem, Item equipItem)
	{
		float jiChuRate = GetJiChuRate();
		float xiuZhengRate = GetXiuZhengRate(equipItem);
		float eWaiRate = GetEWaiRate(addItem);
		return jiChuRate - xiuZhengRate + eWaiRate;
	}

	public float GetJiChuRate()
	{
		return 1.2f - (float)(GetCiTiaoNengLiZhi() - 100) * 0.001f;
	}

	public float GetXiuZhengRate(Item equipItem)
	{
		float num = 0f;
		if (equipItem != null)
		{
			num = equipItem.GetCiTiaoNengLiZhi();
		}
		return (float)(Mathf.RoundToInt(num / 40f) - m_Quality * m_Level * 4) * 0.005f;
	}

	public float GetEWaiRate(Item addItem = null)
	{
		if (addItem == null)
		{
			return 0f;
		}
		return float.Parse(addItem.GetItemPro().miscvalue2) / 10000f;
	}

	public WordEntryItem SuiJiFuXieCiTiao(WordEntryItem newWordEntryItem)
	{
		if (newWordEntryItem == null)
		{
			return null;
		}
		bool flag = false;
		WordEntryItem wordEntryItem = null;
		if (_equipData == null || _equipData.m_WordEntryList.Count == 0)
		{
			flag = false;
		}
		else if (_equipData.m_WordEntryList.Count >= GetItemPro().wordentrycountMax)
		{
			wordEntryItem = _equipData.m_WordEntryList[UnityEngine.Random.Range(0, _equipData.m_WordEntryList.Count)];
			flag = true;
		}
		else if (_equipData.m_WordEntryList.Count > 0 && _equipData.m_WordEntryList.Count < GetItemPro().wordentrycountMax)
		{
			flag = UnityEngine.Random.Range(0f, 1f) > 1f / 3f;
			if (flag)
			{
				wordEntryItem = _equipData.m_WordEntryList[UnityEngine.Random.Range(0, _equipData.m_WordEntryList.Count)];
			}
		}
		if (flag)
		{
			FuXieCiTiao(wordEntryItem, newWordEntryItem);
			return wordEntryItem;
		}
		EquipData.m_WordEntryList.Add(newWordEntryItem);
		return null;
	}

	public int GetWordEntryCountByType(int thewordtype)
	{
		int num = 0;
		if (_equipData == null)
		{
			return num;
		}
		for (int i = 0; i < _equipData.m_WordEntryList.Count; i++)
		{
			WordEntry wordEntry = WordEntry.GetWordEntry(_equipData.m_WordEntryList[i].id);
			if (wordEntry != null)
			{
				WordEntryType wordEntryType = WordEntryType.GetWordEntryType(wordEntry.worldType);
				if (wordEntryType != null && wordEntryType.wordtype == thewordtype)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void FuXieCiTiao(WordEntryItem originWordEntryItem, WordEntryItem newWordEntryItem)
	{
		if (_equipData == null)
		{
			return;
		}
		int index = 0;
		bool flag = false;
		for (int i = 0; i < _equipData.m_WordEntryList.Count; i++)
		{
			if (_equipData.m_WordEntryList[i] == originWordEntryItem)
			{
				flag = true;
				index = i;
			}
		}
		if (flag)
		{
			_equipData.m_WordEntryList.RemoveAt(index);
			_equipData.m_WordEntryList.Insert(index, newWordEntryItem);
		}
	}

	public void CuiQuCiTiao(WordEntryItem targetWordEntry)
	{
		if (_equipData == null || !_equipData.m_IsCuiQu)
		{
			EquipData.m_CuiQuCiTiao = targetWordEntry;
			EquipData.m_IsCuiQu = true;
			EquipData.m_WordEntryList.Add(EquipData.m_CuiQuCiTiao);
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_UniqueId != 0L)
		{
			data.WriteProperty("0", m_UniqueId);
		}
		if (m_pProtoId != 0L)
		{
			data.WriteProperty("1", m_pProtoId);
		}
		if (nOverlap != 1)
		{
			data.WriteProperty("2", nOverlap);
		}
		if (GetEquip() != null && _equipData != null)
		{
			if (_equipData.weaponWeiLi != 0)
			{
				data.WriteProperty("3", _equipData.weaponWeiLi);
			}
			if (power_up != 1.0)
			{
				data.WriteProperty("4", (float)power_up);
			}
			if (_equipData.m_Sharp != 0)
			{
				data.WriteProperty("5", _equipData.m_Sharp);
			}
			if (_equipData.m_Tenacity != 0)
			{
				data.WriteProperty("6", _equipData.m_Tenacity);
			}
			if (_equipData.m_Intensify != 0)
			{
				data.WriteProperty("7", _equipData.m_Intensify);
			}
		}
		if (_equipData != null && _equipData.m_Durability != 0)
		{
			data.WriteProperty("8", _equipData.m_Durability);
		}
		if (m_Quality != 0)
		{
			data.WriteProperty("9", m_Quality);
		}
		if (m_Level != 0)
		{
			data.WriteProperty("10", m_Level);
		}
		if (_equipData != null && _equipData.m_UseTime != 0)
		{
			data.WriteProperty("11", _equipData.m_UseTime);
		}
		if (_equipData != null && _equipData.m_BaseAttri.Count > 0)
		{
			data.WritePropertyJson("12", _equipData.m_BaseAttri);
		}
		if (_equipData != null && _equipData.m_RandomAttri.Count > 0)
		{
			data.WritePropertyJson("13", _equipData.m_RandomAttri);
		}
		if (_equipData != null && _equipData.m_WordEntryList.Count > 0)
		{
			data.WritePropertyJson("14", _equipData.m_WordEntryList);
		}
		if (m_DesReplaceKV.Count > 0)
		{
			data.WritePropertyJson("15", m_DesReplaceKV);
		}
		if (m_Correlation_NpcIds.Count > 0)
		{
			data.WritePropertyJson("16", m_Correlation_NpcIds);
		}
		if (_auctionData != null && _auctionData.m_IsPaiMaiItem)
		{
			data.WriteProperty("17", _auctionData.m_IsPaiMaiItem);
			if (_auctionData.m_GuaPaiJiaGe != 0)
			{
				data.WriteProperty("18", _auctionData.m_GuaPaiJiaGe);
			}
			if (_auctionData.m_GuaPaiChengJiaoRate != 0f)
			{
				data.WriteProperty("19", _auctionData.m_GuaPaiChengJiaoRate);
			}
			if (_auctionData.m_GuaPaiShiJian != 0.0)
			{
				data.WriteProperty("20", _auctionData.m_GuaPaiShiJian);
			}
			if (_auctionData.m_GuaPaiChengJiaoShiJian != 0.0)
			{
				data.WriteProperty("21", _auctionData.m_GuaPaiChengJiaoShiJian);
			}
			if (_auctionData.m_GuaPaiChengJiao)
			{
				data.WriteProperty("22", _auctionData.m_GuaPaiChengJiao);
			}
			if (_auctionData.m_YiChuJia)
			{
				data.WriteProperty("23", _auctionData.m_YiChuJia);
			}
			if (_auctionData.m_ChuJiaPrice != 0)
			{
				data.WriteProperty("24", _auctionData.m_ChuJiaPrice);
			}
			if (_auctionData.m_YiChengJiao)
			{
				data.WriteProperty("25", _auctionData.m_YiChengJiao);
			}
			if (_auctionData.m_ChengJiaoSuccess)
			{
				data.WriteProperty("26", _auctionData.m_ChengJiaoSuccess);
			}
		}
		if (_customData != null && Tools.IsStrAvailable(_customData.m_CustomItemName))
		{
			data.WriteProperty("27", _customData.m_CustomItemName);
		}
		if (_customData != null && Tools.IsStrAvailable(_customData.m_CustomItemDes))
		{
			data.WriteProperty("27-1", _customData.m_CustomItemDes);
		}
		if (m_MastBeDuoQu)
		{
			data.WriteProperty("28", m_MastBeDuoQu);
		}
		if (_equipData != null && _equipData.m_IsCuiQu)
		{
			data.WriteProperty("29", _equipData.m_IsCuiQu);
			data.WritePropertyJson("30", _equipData.m_CuiQuCiTiao);
		}
		if (_cardData != null && Tools.IsStrAvailable(_cardData.m_cardInfo))
		{
			data.WriteProperty("31", _cardData.m_cardInfo);
			data.WriteProperty("32", _cardData.m_cardSkill1);
			data.WriteProperty("33", _cardData.m_cardSkill2);
			data.WriteProperty("34", _cardData.m_cardIsAdd);
		}
		if (_customData != null && Tools.IsStrAvailable(_customData.m_CoverName))
		{
			data.WriteProperty("35", _customData.m_CoverName);
		}
		if (isNewAdd)
		{
			data.WriteProperty("36", isNewAdd);
		}
		if (isSetPresetWeapon)
		{
			data.WriteProperty("37", isSetPresetWeapon);
		}
		if (isSetPresetBaoWu)
		{
			data.WriteProperty("38", isSetPresetBaoWu);
		}
		if (m_ChuShiRandomNpcId > 0)
		{
			data.WriteProperty("39", m_ChuShiRandomNpcId);
		}
		if (equipedNpcId != -1)
		{
			data.WriteProperty("40", equipedNpcId);
		}
		if (transformItemId > 0)
		{
			data.WriteProperty("42", transformItemId);
		}
	}

	public void Load(JsonData data, int slot = 0)
	{
		if (data.ContainsKey("0"))
		{
			m_UniqueId = ulong.Parse(data["0"].ToString());
		}
		if (data.ContainsKey("1"))
		{
			m_pProtoId = (int)data["1"];
		}
		m_slot = slot;
		if (data.ContainsKey("2"))
		{
			nOverlap = (int)data["2"];
		}
		if (data.ContainsKey("3") || data.ContainsKey("5") || data.ContainsKey("6") || data.ContainsKey("7") || data.ContainsKey("8") || data.ContainsKey("11") || data.ContainsKey("12") || data.ContainsKey("13") || data.ContainsKey("14") || data.ContainsKey("29"))
		{
			_equipData = new ItemEquipData();
		}
		if (GetEquip() != null && _equipData != null)
		{
			if (data.ContainsKey("3"))
			{
				_equipData.weaponWeiLi = (int)data["3"];
			}
			if (data.ContainsKey("4"))
			{
				power_up = (double)data["4"];
			}
			if (data.ContainsKey("5"))
			{
				_equipData.m_Sharp = (int)data["5"];
			}
			if (data.ContainsKey("6"))
			{
				_equipData.m_Tenacity = (int)data["6"];
			}
			if (data.ContainsKey("7"))
			{
				_equipData.m_Intensify = (int)data["7"];
			}
		}
		if (data.ContainsKey("8") && _equipData != null)
		{
			_equipData.m_Durability = (int)data["8"];
		}
		if (data.ContainsKey("9"))
		{
			m_Quality = (int)data["9"];
		}
		if (data.ContainsKey("10"))
		{
			m_Level = (int)data["10"];
		}
		if (data.ContainsKey("11") && _equipData != null)
		{
			_equipData.m_UseTime = (int)data["11"];
		}
		if (data.ContainsKey("12") && _equipData != null)
		{
			_equipData.m_BaseAttri = JsonMapper.ToObject<Dictionary<int, int>>(data["12"].ToString());
			m_pProto = GetItemPro();
			if (m_pProto != null && m_pProto.type == 1 && m_pProto.subType == 4)
			{
				int value = 0;
				if (_equipData.m_BaseAttri.TryGetValue(76, out value))
				{
					if (_equipData.m_BaseAttri.ContainsKey(75))
					{
						_equipData.m_BaseAttri[75] += value;
					}
					else
					{
						_equipData.m_BaseAttri.Remove(76);
						_equipData.m_BaseAttri.Add(75, value);
					}
				}
			}
		}
		if (data.ContainsKey("13") && _equipData != null)
		{
			_equipData.m_RandomAttri = JsonMapper.ToObject<Dictionary<int, int>>(data["13"].ToString());
		}
		if (data.ContainsKey("14") && _equipData != null)
		{
			_equipData.m_WordEntryList = JsonMapper.ToObject<List<WordEntryItem>>(data["14"].ToString());
		}
		if (data.ContainsKey("15"))
		{
			m_DesReplaceKV = JsonMapper.ToObject<Dictionary<string, string>>(data["15"].ToString());
		}
		if (data.ContainsKey("16"))
		{
			m_Correlation_NpcIds = JsonMapper.ToObject<List<long>>(data["16"].ToString());
		}
		if (data.ContainsKey("17"))
		{
			_auctionData = new ItemAuctionData();
			_auctionData.m_IsPaiMaiItem = (bool)data["17"];
			if (data.ContainsKey("18"))
			{
				_auctionData.m_GuaPaiJiaGe = (int)data["18"];
			}
			if (data.ContainsKey("19"))
			{
				_auctionData.m_GuaPaiChengJiaoRate = float.Parse(data["19"].ToString());
			}
			if (data.ContainsKey("20"))
			{
				_auctionData.m_GuaPaiShiJian = double.Parse(data["20"].ToString());
			}
			if (data.ContainsKey("21"))
			{
				_auctionData.m_GuaPaiChengJiaoShiJian = double.Parse(data["21"].ToString());
			}
			if (data.ContainsKey("22"))
			{
				_auctionData.m_GuaPaiChengJiao = (bool)data["22"];
			}
			if (data.ContainsKey("23"))
			{
				_auctionData.m_YiChuJia = (bool)data["23"];
			}
			if (data.ContainsKey("24"))
			{
				_auctionData.m_ChuJiaPrice = (int)data["24"];
			}
			if (data.ContainsKey("25"))
			{
				_auctionData.m_YiChengJiao = (bool)data["25"];
			}
			if (data.ContainsKey("26"))
			{
				_auctionData.m_ChengJiaoSuccess = (bool)data["26"];
			}
		}
		if (data.ContainsKey("27") || data.ContainsKey("27-1") || data.ContainsKey("35"))
		{
			_customData = new ItemCustomData();
		}
		if (data.ContainsKey("27") && _customData != null)
		{
			_customData.m_CustomItemName = data["27"].ToString();
		}
		if (data.ContainsKey("27-1") && _customData != null)
		{
			_customData.m_CustomItemDes = data["27-1"].ToString();
		}
		if (data.ContainsKey("28"))
		{
			m_MastBeDuoQu = (bool)data["28"];
		}
		if (data.ContainsKey("29") && _equipData != null)
		{
			_equipData.m_IsCuiQu = (bool)data["29"];
		}
		if (data.ContainsKey("30") && _equipData != null)
		{
			_equipData.m_CuiQuCiTiao = JsonMapper.ToObject<WordEntryItem>(data["30"].ToString());
		}
		if (data.ContainsKey("31"))
		{
			_cardData = new ItemCardData();
			_cardData.m_cardInfo = data["31"].ToString();
			if (data.ContainsKey("32"))
			{
				_cardData.m_cardSkill1 = data["32"].ToString();
			}
			if (data.ContainsKey("33"))
			{
				_cardData.m_cardSkill2 = data["33"].ToString();
			}
			if (data.ContainsKey("34"))
			{
				_cardData.m_cardIsAdd = (bool)data["34"];
			}
		}
		if (data.ContainsKey("35") && _customData != null)
		{
			_customData.m_CoverName = data["35"].ToString();
		}
		if (data.ContainsKey("36"))
		{
			isNewAdd = (bool)data["36"];
		}
		if (data.ContainsKey("37"))
		{
			isSetPresetWeapon = (bool)data["37"];
		}
		if (data.ContainsKey("38"))
		{
			isSetPresetBaoWu = (bool)data["38"];
		}
		if (data.ContainsKey("39"))
		{
			m_ChuShiRandomNpcId = (int)data["39"];
		}
		if (data.ContainsKey("40"))
		{
			equipedNpcId = (int)data["40"];
		}
		if (data.ContainsKey("42"))
		{
			transformItemId = (long)data["42"];
		}
		GetItemPro();
	}
}
