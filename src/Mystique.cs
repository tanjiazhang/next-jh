using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class Mystique
{
	public enum MystiqueType
	{
		Mishu = 1,
		Mifa = 2,
		TG_TeJi = 3,
		NpcConfig = 10,
		MishuEffect = 20
	}

	public enum TianGongTeJiEffect
	{
		CiTiaoZiXuan
	}

	public enum MishuEffect
	{
		TiGaoChengGongLv = 1,
		JianShaoCaiLiaoXiaoHao = 2,
		JiangDiJinQianXiaoHao = 3,
		JiangDiJingLiXiaoHao = 4,
		JiangDiShiJianXiaoHao = 5,
		TiShengChengPinNaiJiu = 6,
		TiShengChengPinJianRen = 7,
		TiShengChengPinFengRui = 8,
		TiShengCiTiaoChuXianGaiLv = 9,
		BuXiaoHaoJingLi = 10,
		ZengJiaChanLiang = 11,
		BenCiDaZaoEWaiZengZhangDaZaoLeiXingDuiYingShuXing = 12,
		ChanWuGuDingDengJi = 13,
		ChanWuGuDingPinZhi = 14,
		TiGaoGaoDengJiChuXianGaiLv = 15,
		TiGaoGaoPinZhiChuXianGaiLv = 16,
		TiShengZhuYaoCaiLiaoJianRen = 17,
		TiShengZhuYaoShiYongCaiFengRui = 18,
		TiShengSuoYouShiYongCaiLiaoFengRui = 19,
		TiShengSuoYouShiYongCaiLiaoJianRen = 20,
		JiangDiPeiFangZuiDiJianRenZongZhiYaoQiu = 21,
		ShiMouLeiHuoMouGeCiTiaoJiaRuChengPinSuiJiCiTiaoKu = 101,
		ShiChengPinDeFengRuiEWaiZengJia = 102,
		XiaoFuDuTiShengTouRuCaiLiaoKeYiNaRuJiSuanDeZongJianRenZhiShangXian = 103,
		MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongYiDingChengGong = 104,
		MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongYiDingGaoPinZhi = 105,
		MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongYiDingShuangBeiChanWu = 106,
		CunZaiJiDianShi_ShiYongCiMishi_KouChu1JiDian_TiShengZhuangBeiShuXing = 107,
		MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongDaZaoBuXiaoHaoCaiLiao = 108,
		ShiYongChaoGuoYiDingCiShuHou_ZaiXianRuPingJingHouKeYiYongYuChongPoYiCiPingJing = 109,
		End = 110
	}

	public static Dictionary<long, Mystique> mTemplateList = new Dictionary<long, Mystique>();

	public static Dictionary<long, List<int>> mDefaultNpcMystique = new Dictionary<long, List<int>>();

	public int id;

	public int type;

	public int subtype;

	public long name;

	public string icon;

	public long des;

	public int level;

	public string useEffect;

	public string cost;

	public string condition;

	public string useEffect2;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		int num = 0;
		Mystique mystique = new Mystique();
		int.TryParse(array[num++], out mystique.id);
		int.TryParse(array[num++], out mystique.type);
		int.TryParse(array[num++], out mystique.subtype);
		long.TryParse(array[num++], out mystique.name);
		mystique.icon = array[num++];
		long.TryParse(array[num++], out mystique.des);
		int.TryParse(array[num++], out mystique.level);
		mystique.useEffect = array[num++];
		mystique.cost = array[num++];
		mystique.condition = array[num++];
		mystique.useEffect2 = array[num++];
		mTemplateList[mystique.id] = mystique;
		if (mystique.type != 10 || !Tools.IsStrAvailable(mystique.icon))
		{
			return;
		}
		List<int> list = new List<int>();
		string[] array2 = mystique.icon.Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			list.Add(int.Parse(array2[i]));
		}
		string[] array3 = Stringlang.GetStr(mystique.name).Split('&');
		for (int j = 0; j < array3.Length; j++)
		{
			if (!string.IsNullOrEmpty(array3[j]) && long.TryParse(array3[j], out var result))
			{
				mDefaultNpcMystique[result] = list;
			}
		}
	}

	public static string GetTableName()
	{
		return "mystique";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.des);
			}
		}
	}

	public static Mystique GetInfo(long id)
	{
		mTemplateList.TryGetValue(id, out var value);
		if (value == null)
		{
			DebugManager.ExDebugLogErrorFormat("mystique中没有配{0}id的数据", id);
		}
		return value;
	}

	public static Sprite GetIcon(int id)
	{
		return Tools.GetIconSprite(IconType.IT_MYSTIQUE, GetInfo(id).icon);
	}

	public static Sprite GetIcon(Mystique info)
	{
		return Tools.GetIconSprite(IconType.IT_MYSTIQUE, info.icon);
	}

	public static int GetCostMoney(Mystique info)
	{
		if (info == null)
		{
			return 0;
		}
		if (!Tools.IsStrAvailable(info.cost))
		{
			return 0;
		}
		string text = info.cost.Split('+')[0];
		int result = 0;
		if (text.Contains('&'))
		{
			int.TryParse(text.Split('&')[1], out result);
		}
		return result;
	}

	public static int GetCostMoney(int id)
	{
		return GetCostMoney(GetInfo(id));
	}

	public static List<FabricationView.FabricateMaterialData> GetCostMaterial(Mystique info)
	{
		List<FabricationView.FabricateMaterialData> list = new List<FabricationView.FabricateMaterialData>();
		if (info == null || !Tools.IsStrAvailable(info.cost) || !info.cost.Contains('+'))
		{
			return list;
		}
		string text = info.cost.Split('+')[1];
		if (text.Contains('&'))
		{
			string[] array = text.Split('&');
			for (int i = 1; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				list.Add(new FabricationView.FabricateMaterialData(int.Parse(array2[0]), int.Parse(array2[1])));
			}
		}
		return list;
	}

	public static List<FabricationView.FabricateMaterialData> GetCostMaterial2(Mystique info)
	{
		List<FabricationView.FabricateMaterialData> list = new List<FabricationView.FabricateMaterialData>();
		if (info == null || !Tools.IsStrAvailable(info.cost) || !info.cost.Contains('+'))
		{
			return list;
		}
		string[] array = info.cost.Split('+');
		foreach (string text in array)
		{
			if (text.Contains('&'))
			{
				string[] array2 = text.Split('&');
				for (int j = 1; j < array2.Length; j++)
				{
					string[] array3 = array2[j].Split('|');
					list.Add(new FabricationView.FabricateMaterialData(int.Parse(array3[0]), int.Parse(array3[1])));
				}
			}
		}
		return list;
	}

	public static int[] ParseMishuEffect(Mystique info)
	{
		int[] array = new int[4];
		if (!Tools.IsStrAvailable(info.useEffect))
		{
			return array;
		}
		string[] array2 = info.useEffect.Split('|');
		array[3] = ((array2.Length > 1) ? int.Parse(array2[1]) : 100);
		array2 = array2[0].Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			array[i] = int.Parse(array2[i]);
		}
		return array;
	}

	public static int[] ParseMifaEffect(long id)
	{
		return ParseMifaEffect(GetInfo(id));
	}

	public static int[] ParseMifaEffect(Mystique info)
	{
		if (string.IsNullOrEmpty(info.useEffect))
		{
			return new int[0];
		}
		string[] array = info.useEffect.Split('&');
		string[] array2 = null;
		if (array.Length > 1)
		{
			array2 = array[1].Split('|');
		}
		int[] array3 = ((array2 != null) ? new int[array2.Length] : new int[1]);
		array3[0] = int.Parse(array[0]);
		if (array2 != null)
		{
			for (int i = 0; i < array2.Length; i++)
			{
				array3[i] = int.Parse(array2[i]);
			}
		}
		return array3;
	}

	public static bool GetMishuEffectResult(int[] mishuEffect, ref float original)
	{
		if (mishuEffect.Length < 4)
		{
			return false;
		}
		if (Random.Range(0, 100) > mishuEffect[3])
		{
			return false;
		}
		float num = original;
		float num2 = ((mishuEffect[2] == 1) ? mishuEffect[0] : (-mishuEffect[0]));
		float num3 = num2;
		num2 = ((mishuEffect[1] != 1) ? (original + original * (num2 / 100f)) : (original + num2));
		original = num2;
		string text = ((mishuEffect[1] == 1) ? "数值" : "比例");
		DebugManager.ExDebugLogWarningFormat("秘术效果：基本值：{0}，变化量：{1}，变化类型：{2}，最终值：{3}", num, num3, text, original);
		return true;
	}

	public static bool GetMishuEffectResult(int[] mishuEffect, ref int original)
	{
		float original2 = original;
		bool mishuEffectResult = GetMishuEffectResult(mishuEffect, ref original2);
		original = Mathf.RoundToInt(original2);
		return mishuEffectResult;
	}

	public static string GetMishuEffectResultString(Mystique effectInfo)
	{
		MishuEffect mishuEffect = (MishuEffect)effectInfo.subtype;
		string text = "";
		int[] array = ParseMishuEffect(effectInfo);
		switch (mishuEffect)
		{
		case MishuEffect.ChanWuGuDingDengJi:
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", Tools.GetLevelDes(array[0], equip: true));
			break;
		case MishuEffect.ChanWuGuDingPinZhi:
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", Tools.GetQualityDes(array[0]));
			break;
		case MishuEffect.TiGaoGaoDengJiChuXianGaiLv:
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", Tools.GetLevelDes(array[0], equip: true));
			text = text.Replace("{Y}", (float)array[1] / 100f + "%");
			break;
		case MishuEffect.TiGaoGaoPinZhiChuXianGaiLv:
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", Tools.GetQualityDes(array[0]));
			text = text.Replace("{Y}", (float)array[1] / 100f + "%");
			break;
		case MishuEffect.MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongDaZaoBuXiaoHaoCaiLiao:
			text = ((array[1] == 1) ? array[0].ToString() : $"{array[0]}%");
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", text);
			text = text.Replace("{curjidian}", WorldManager.Instance.m_PlayerEntity.GetMystiqueEffectPoint(effectInfo.id).ToString());
			text = text.Replace("{maxjidian}", 5.ToString());
			break;
		default:
			text = ((array[1] == 1) ? array[0].ToString() : $"{array[0]}%");
			text = Stringlang.GetStr(effectInfo.des).Replace("{X}", text);
			break;
		}
		if (mishuEffect >= MishuEffect.MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongYiDingChengGong || mishuEffect <= MishuEffect.ShiYongChaoGuoYiDingCiShuHou_ZaiXianRuPingJingHouKeYiYongYuChongPoYiCiPingJing)
		{
			text = text.Replace("{curjidian}", WorldManager.Instance.m_PlayerEntity.GetMystiqueEffectPoint(effectInfo.id).ToString());
			text = text.Replace("{maxjidian}", 5.ToString());
		}
		return text;
	}

	public static bool GetMishuEffectResult(Mystique effectInfo, ref int original)
	{
		return GetMishuEffectResult(ParseMishuEffect(effectInfo), ref original);
	}

	public static int ParseMiFaCondition1(int mifa)
	{
		return ParseMiFaCondition1(GetInfo(mifa));
	}

	public static int ParseMiFaCondition1(Mystique info)
	{
		if (info == null)
		{
			return 0;
		}
		if (info.type != 2)
		{
			return 0;
		}
		string text = info.condition;
		if (!Tools.IsStrAvailable(text))
		{
			return 0;
		}
		string[] array = text.Split('+');
		if (array.Length == 0)
		{
			return 0;
		}
		string[] array2 = array[0].Split('|');
		if (array2.Length < 2)
		{
			return 0;
		}
		if (int.TryParse(array2[1], out var result))
		{
			return result;
		}
		return 0;
	}

	public static int[] ParseMiFaCondition2(int mifa)
	{
		return ParseMiFaCondition2(GetInfo(mifa));
	}

	public static int[] ParseMiFaCondition2(Mystique info)
	{
		if (info == null)
		{
			return new int[2];
		}
		if (info.type != 2)
		{
			return new int[2];
		}
		string text = info.condition;
		if (!Tools.IsStrAvailable(text))
		{
			return new int[2];
		}
		int[] array = new int[2];
		string[] array2 = text.Split('+');
		if (array2.Length > 1)
		{
			string[] array3 = array2[1].Split('|');
			array[0] = int.Parse(array3[1].Split('&')[0]);
			array[1] = int.Parse(array3[1].Split('&')[1]);
		}
		else
		{
			array[0] = 0;
		}
		return array;
	}
}
